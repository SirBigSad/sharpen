using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;

namespace Sharpen.Core.Execution;

public enum RunState
{
    Running,
    Completed,
    Failed,
    Stopped,
    TimedOut,
}

public enum OutputKind
{
    Standard,
    Error,
    Input,
    System,
}

/// <summary>One piece of console text, tagged so the UI can colour it.</summary>
public sealed record OutputChunk(string Text, OutputKind Kind);

/// <summary>
/// A single run of a learner's program: its console output, its input queue and how it ended.
/// Events fire on the program's thread, so UI code must marshal back to its own thread.
/// </summary>
public sealed class RunSession
{
    /// <summary>Output beyond this many characters is dropped, so a runaway print loop can't exhaust memory.</summary>
    public const int MaxOutputLength = 200_000;

    private readonly object _gate = new();
    private readonly List<OutputChunk> _chunks = [];
    private readonly StringBuilder _standardOutput = new();
    private readonly BlockingCollection<string> _input = new(new ConcurrentQueue<string>());
    private readonly CancellationTokenSource _stop = new();
    private readonly TaskCompletionSource<RunState> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private int _outputLength;
    private bool _truncated;
    private bool _waitingForInput;

    internal RunSession(IEnumerable<string> presetInput, bool interactive)
    {
        foreach (var line in presetInput)
        {
            _input.Add(line);
        }

        if (!interactive)
        {
            _input.CompleteAdding();
        }
    }

    /// <summary>Raised whenever new output arrives.</summary>
    public event Action<OutputChunk>? OutputWritten;

    /// <summary>Raised when the state, the elapsed time or the waiting-for-input flag changes.</summary>
    public event Action? Changed;

    public RunState State { get; private set; } = RunState.Running;

    public bool IsRunning => State == RunState.Running;

    /// <summary>A short description of the exception that ended the program, if it crashed.</summary>
    public string? FailureMessage { get; private set; }

    /// <summary>The number the program's entry point returned (<c>return 3;</c> or <c>int Main</c>), if it returned one.</summary>
    public int? ExitCode { get; internal set; }

    public TimeSpan Elapsed => _stopwatch.Elapsed;

    public bool IsWaitingForInput
    {
        get { lock (_gate) { return _waitingForInput; } }
    }

    public Task<RunState> Completion => _completion.Task;

    internal CancellationToken StopToken => _stop.Token;

    internal Action? StopHook { get; set; }

    public IReadOnlyList<OutputChunk> Chunks
    {
        get { lock (_gate) { return _chunks.ToArray(); } }
    }

    /// <summary>Everything the program wrote to standard output, without echoed input.</summary>
    public string StandardOutput
    {
        get { lock (_gate) { return _standardOutput.ToString(); } }
    }

    /// <summary>Queues a line for the program's next <c>Console.ReadLine()</c>.</summary>
    public void SendInput(string line)
    {
        ArgumentNullException.ThrowIfNull(line);
        try
        {
            _input.Add(line);
        }
        catch (InvalidOperationException)
        {
            // The program has already finished or doesn't accept input; nothing to deliver.
        }
    }

    /// <summary>Asks the program to stop. Loops, console reads and writes all notice within moments.</summary>
    public void Stop() => RequestStop(RunState.Stopped);

    internal void RequestStop(RunState reason)
    {
        lock (_gate)
        {
            if (State != RunState.Running || _stop.IsCancellationRequested)
            {
                return;
            }

            PendingStopReason = reason;
        }

        StopHook?.Invoke();
        _stop.Cancel();
    }

    internal RunState PendingStopReason { get; private set; } = RunState.Stopped;

    internal void Append(string text, OutputKind kind)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        OutputChunk chunk;
        lock (_gate)
        {
            if (_truncated)
            {
                return;
            }

            if (_outputLength + text.Length > MaxOutputLength)
            {
                _truncated = true;
                chunk = new OutputChunk($"\n[Output stopped after {MaxOutputLength:N0} characters.]\n", OutputKind.System);
            }
            else
            {
                _outputLength += text.Length;
                chunk = new OutputChunk(text, kind);
                if (kind == OutputKind.Standard)
                {
                    _standardOutput.Append(text);
                }
            }

            _chunks.Add(chunk);
        }

        RaiseOutputWritten(chunk);
    }

    /// <summary>Blocks until a line of input arrives, returning <see langword="null"/> at end of input.</summary>
    internal string? ReadLine()
    {
        SetWaiting(true);
        try
        {
            if (_input.TryTake(out var line, Timeout.Infinite, _stop.Token))
            {
                Append(line + Environment.NewLine, OutputKind.Input);
                return line;
            }

            return null;
        }
        catch (OperationCanceledException)
        {
            throw new OperationCanceledException("The program was stopped.");
        }
        finally
        {
            SetWaiting(false);
        }
    }

    internal void Finish(RunState state, string? failureMessage = null)
    {
        lock (_gate)
        {
            if (State != RunState.Running)
            {
                return;
            }

            State = state;
            FailureMessage = failureMessage;
        }

        _stopwatch.Stop();
        _input.CompleteAdding();
        RaiseChanged();
        _completion.TrySetResult(state);
    }

    // Handlers belong to the UI. If one throws, the program and the app must carry on regardless.
    private void RaiseOutputWritten(OutputChunk chunk)
    {
        try
        {
            OutputWritten?.Invoke(chunk);
        }
        catch (Exception exception)
        {
            Debug.WriteLine($"An output handler failed: {exception}");
        }
    }

    private void RaiseChanged()
    {
        try
        {
            Changed?.Invoke();
        }
        catch (Exception exception)
        {
            Debug.WriteLine($"A state handler failed: {exception}");
        }
    }

    private void SetWaiting(bool waiting)
    {
        lock (_gate)
        {
            _waitingForInput = waiting;
        }

        RaiseChanged();
    }
}
