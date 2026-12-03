using System.Diagnostics;
using Sharpen.Core.Compilation;

namespace Sharpen.Core.Execution;

/// <summary>Where a program has stopped under the debugger, the statement about to run, and the variables there with their values.</summary>
public sealed record DebugStop(string FileName, int Line, int Column, string Code, IReadOnlyList<DebugVariable> Variables);

public sealed record DebugVariable(string Name, string Value);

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
/// The debugger for one run: where to stop, by breakpoint lines, and how to go on from a stop. The program waits at a
/// stop on its own thread until <see cref="Resume"/>, or until it's stopped altogether.
/// </summary>
public sealed class DebugSession
{
    private readonly IReadOnlyList<DebugPoint> _points;
    private readonly SemaphoreSlim _resume = new(0, 1);
    private bool[] _breakAt;
    private DebugStop? _stopped;
    private volatile DebugStep _step = DebugStep.Continue;

    // How deep the stack was at the last stop, measured the same way every time, so stepping over and out can compare.
    private int _stopDepth;
    private int _candidateDepth;

    public DebugSession(IReadOnlyList<DebugPoint> points, IEnumerable<(string FileName, int Line)> breakpoints)
    {
        ArgumentNullException.ThrowIfNull(points);
        _points = points;
        _breakAt = BreakAt(breakpoints);
    }

    /// <summary>Where the program is stopped, or null while it runs.</summary>
    public DebugStop? Stopped => Volatile.Read(ref _stopped);

    /// <summary>Raised on the program's thread when it stops and when it goes on.</summary>
    public event Action? Changed;

    /// <summary>Changes the breakpoints while the program runs. A line with several statements stops at the first.</summary>
    public void SetBreakpoints(IEnumerable<(string FileName, int Line)> breakpoints) =>
        Volatile.Write(ref _breakAt, BreakAt(breakpoints));

    /// <summary>Goes on from a stop. Does nothing while the program is running.</summary>
    public void Resume(DebugStep step)
    {
        if (Stopped is null)
        {
            return;
        }

        _step = step;
        if (_resume.CurrentCount == 0)
        {
            _resume.Release();
        }
    }

    /// <summary>For the program, before each statement: whether to stop there.</summary>
    internal bool ShouldStop(int point)
    {
        var breakAt = Volatile.Read(ref _breakAt);
        var breakHere = point < breakAt.Length && breakAt[point];
        var step = _step;
        if (!breakHere && step == DebugStep.Continue)
        {
            return false;
        }

        var depth = new StackTrace(fNeedFileInfo: false).FrameCount;
        var stop = breakHere || step switch
        {
            DebugStep.Into => true,
            DebugStep.Over => depth <= _stopDepth,
            DebugStep.Out => depth < _stopDepth,
            _ => false,
        };
        if (stop)
        {
            _candidateDepth = depth;
        }

        return stop;
    }

    /// <summary>For the program, at a stop: shows where it is and waits until the learner goes on.</summary>
    internal void Stop(int point, object?[] values, CancellationToken stopToken)
    {
        var where = _points[point - 1];
        Volatile.Write(ref _stopped, new DebugStop(where.FileName, where.Line, where.Column, where.Code, Variables(where.Variables, values)));
        _stopDepth = _candidateDepth;
        Changed?.Invoke();
        try
        {
            _resume.Wait(stopToken);
        }
        finally
        {
            Volatile.Write(ref _stopped, null);
            Changed?.Invoke();
        }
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

    // By point id: whether it's the first point on a breakpoint's line.
    private bool[] BreakAt(IEnumerable<(string FileName, int Line)> breakpoints)
    {
        ArgumentNullException.ThrowIfNull(breakpoints);
        var lines = breakpoints.ToHashSet();
        var breakAt = new bool[_points.Count + 1];
        foreach (var first in _points.GroupBy(p => (p.FileName, p.Line)).Where(g => lines.Contains(g.Key)).Select(g => g.First()))
        {
            breakAt[first.Id] = true;
        }

        return breakAt;
    }
}
