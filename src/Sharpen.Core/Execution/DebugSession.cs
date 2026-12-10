using System.Diagnostics;
using System.Reflection;
using Sharpen.Core.Compilation;

namespace Sharpen.Core.Execution;

/// <summary>A line to stop at, and, if it has one, the condition that must be true for it to stop there.</summary>
public sealed record Breakpoint(string FileName, int Line, string? Condition = null)
{
    public bool HasCondition => !string.IsNullOrWhiteSpace(Condition);
}

/// <summary>
/// Where a program has stopped under the debugger: the statement about to run, the variables there with their values,
/// the watches worked out there, and the call stack, newest first. <see cref="Number"/> counts the stops, so a stop
/// shown again with new watch values can be told from the next one. <see cref="Note"/> says why it stopped, when
/// that's worth knowing, such as a breakpoint's condition that couldn't be worked out.
/// </summary>
public sealed record DebugStop(
    int Number,
    string FileName,
    int Line,
    int Column,
    string Code,
    IReadOnlyList<DebugVariable> Variables,
    IReadOnlyList<DebugWatch> Watches,
    IReadOnlyList<DebugFrame> CallStack,
    string? Note = null);

public sealed record DebugVariable(string Name, string Value);

/// <summary>A watch at a stop: what was asked, and its value, or why it has none.</summary>
public sealed record DebugWatch(string Expression, string Value, bool Failed);

/// <summary>A method on the call stack, by the name the learner wrote, and the line it has reached.</summary>
public sealed record DebugFrame(string Function, string FileName, int Line);

/// <summary>How to go on from a stop, as in Visual Studio.</summary>
public enum DebugStep
{
    /// <summary>Run until the next breakpoint.</summary>
    Continue,

    /// <summary>Stop at the next statement, running any method this one calls without stopping in it.</summary>
    Over,

    /// <summary>Stop at the very next statement, inside a method this one calls if it calls one.</summary>
    Into,

    /// <summary>Run the rest of this method, and stop back in the one that called it.</summary>
    Out,
}

/// <summary>
/// The debugger for one run: where to stop, by breakpoints, which may have conditions; what to watch; and how to go on
/// from a stop. The program waits at a stop on its own thread until <see cref="Resume"/>, or until it's stopped
/// altogether. Conditions and watches are worked out on that thread too, where the program's objects live.
/// </summary>
public sealed class DebugSession
{
    private readonly IReadOnlyList<DebugPoint> _points;
    private readonly DebugLines _lines;
    private readonly SemaphoreSlim _wake = new(0);
    private Breakpoint?[] _breakAt;
    private string[] _watches;
    private DebugStop? _stopped;
    private Assembly? _program;
    private int _stops;
    private volatile DebugStep _step = DebugStep.Continue;
    private volatile bool _resumeAsked;
    private volatile bool _watchesChanged;

    // How deep the stack was at the last stop, measured the same way every time, so stepping over and out can compare.
    private int _stopDepth;
    private int _candidateDepth;

    // Whether the stop about to happen comes from stepping, which stops whatever a breakpoint's condition says.
    private bool _candidateStepped;

    public DebugSession(IReadOnlyList<DebugPoint> points, DebugLines lines, IEnumerable<Breakpoint> breakpoints, IEnumerable<string>? watches = null)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentNullException.ThrowIfNull(lines);
        _points = points;
        _lines = lines;
        _breakAt = BreakAt(breakpoints);
        _watches = [.. watches ?? []];
    }

    /// <summary>Where the program is stopped, or null while it runs.</summary>
    public DebugStop? Stopped => Volatile.Read(ref _stopped);

    /// <summary>Raised on the program's thread when it stops, when it goes on, and when a stop's watches change.</summary>
    public event Action? Changed;

    /// <summary>Changes the breakpoints while the program runs. A line with several statements stops at the first.</summary>
    public void SetBreakpoints(IEnumerable<Breakpoint> breakpoints) =>
        Volatile.Write(ref _breakAt, BreakAt(breakpoints));

    /// <summary>Changes what's watched. At a stop, the watches are worked out again there.</summary>
    public void SetWatches(IEnumerable<string> watches)
    {
        ArgumentNullException.ThrowIfNull(watches);
        Volatile.Write(ref _watches, [.. watches]);
        _watchesChanged = true;
        if (Stopped is not null)
        {
            _wake.Release();
        }
    }

    /// <summary>Goes on from a stop. Does nothing while the program is running.</summary>
    public void Resume(DebugStep step)
    {
        if (Stopped is null)
        {
            return;
        }

        _step = step;
        _resumeAsked = true;
        _wake.Release();
    }

    /// <summary>For the program as it starts: the program itself, whose types watches can name.</summary>
    internal void Attach(Assembly program) => _program = program;

    /// <summary>For the program, before each statement: whether to stop there.</summary>
    internal bool ShouldStop(int point)
    {
        var breakAt = Volatile.Read(ref _breakAt);
        var breakHere = point < breakAt.Length && breakAt[point] is not null;
        var step = _step;
        if (!breakHere && step == DebugStep.Continue)
        {
            return false;
        }

        var depth = new StackTrace(fNeedFileInfo: false).FrameCount;
        var stepped = step switch
        {
            DebugStep.Into => true,
            DebugStep.Over => depth <= _stopDepth,
            DebugStep.Out => depth < _stopDepth,
            _ => false,
        };
        if (!stepped && !breakHere)
        {
            return false;
        }

        _candidateDepth = depth;
        _candidateStepped = stepped;
        return true;
    }

    /// <summary>
    /// For the program, at a stop: unless the breakpoint's condition is false, shows where it is and waits until the
    /// learner goes on, working the watches out again whenever they change.
    /// </summary>
    internal void Stop(int point, object?[] values, CancellationToken stopToken)
    {
        var where = _points[point - 1];
        var scope = Scope(where.Variables, values);
        string? note = null;
        if (!_candidateStepped && BreakpointAt(point) is { HasCondition: true } breakpoint)
        {
            var condition = DebugExpression.Evaluate(breakpoint.Condition!, scope);
            switch (condition)
            {
                case { Error: { } error }:
                    note = $"The condition {breakpoint.Condition} couldn't be worked out, so the program stopped anyway. {error}";
                    break;
                case { Value: false }:
                    return;
                case { Value: not true }:
                    note = $"The condition {breakpoint.Condition} gave {ValueText.Describe(condition.Value)}, not true or false, so the program stopped anyway.";
                    break;
            }
        }

        var number = ++_stops;
        var variables = Variables(where.Variables, values);
        var callStack = CallStack.Read(_lines, where);
        _stopDepth = _candidateDepth;
        _resumeAsked = false;
        _watchesChanged = false;
        Publish(new DebugStop(number, where.FileName, where.Line, where.Column, where.Code, variables, EvaluateWatches(scope), callStack, note));
        try
        {
            while (!_resumeAsked)
            {
                _wake.Wait(stopToken);
                if (_watchesChanged && !_resumeAsked)
                {
                    _watchesChanged = false;
                    Publish(Stopped! with { Watches = EvaluateWatches(scope) });
                }
            }
        }
        finally
        {
            Publish(null);
        }
    }

    private void Publish(DebugStop? stop)
    {
        Volatile.Write(ref _stopped, stop);
        Changed?.Invoke();
    }

    private Breakpoint? BreakpointAt(int point)
    {
        var breakAt = Volatile.Read(ref _breakAt);
        return point < breakAt.Length ? breakAt[point] : null;
    }

    private List<DebugWatch> EvaluateWatches(DebugScope scope) =>
        [.. Volatile.Read(ref _watches).Select(expression => DebugExpression.Evaluate(expression, scope) switch
        {
            { Error: { } error } => new DebugWatch(expression, error, Failed: true),
            var result => new DebugWatch(expression, ValueText.Describe(result.Value), Failed: false),
        })];

    private DebugScope Scope(IReadOnlyList<string> names, object?[] values)
    {
        var variables = new Dictionary<string, object?>(StringComparer.Ordinal);
        object? self = null;
        for (var i = 0; i < names.Count && i < values.Length; i++)
        {
            if (names[i] == "this")
            {
                self = values[i];
            }
            else
            {
                variables[names[i]] = values[i];
            }
        }

        return new DebugScope(variables, self, _program);
    }

    // Each variable by name; "this" as the fields of the object, each named this.field.
    private static List<DebugVariable> Variables(IReadOnlyList<string> names, object?[] values)
    {
        var variables = new List<DebugVariable>();
        for (var i = 0; i < names.Count && i < values.Length; i++)
        {
            if (names[i] == "this" && values[i] is { } target)
            {
                variables.AddRange(ValueText.Fields(target).Select(field => new DebugVariable($"this.{field.Name}", field.Value)));
            }
            else
            {
                variables.Add(new DebugVariable(names[i], ValueText.Describe(values[i])));
            }
        }

        return variables;
    }

    // By point id: the breakpoint whose line it's the first point on.
    private Breakpoint?[] BreakAt(IEnumerable<Breakpoint> breakpoints)
    {
        ArgumentNullException.ThrowIfNull(breakpoints);
        var byLine = breakpoints.GroupBy(b => (b.FileName, b.Line)).ToDictionary(g => g.Key, g => g.Last());
        var breakAt = new Breakpoint?[_points.Count + 1];
        foreach (var line in _points.GroupBy(p => (p.FileName, p.Line)))
        {
            if (byLine.TryGetValue(line.Key, out var breakpoint))
            {
                breakAt[line.First().Id] = breakpoint;
            }
        }

        return breakAt;
    }
}
