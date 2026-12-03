using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using Sharpen.Core.Compilation;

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

/// <summary>One piece of the run's transcript, tagged with where it came from.</summary>
public sealed record OutputChunk(string Text, OutputKind Kind);

/// <summary>
/// A single run of a learner's program: what its console shows, a transcript of everything written and typed,
/// its input and how it ended. Events fire on the program's thread, so UI code must marshal back to its own thread.
/// </summary>
public sealed class RunSession
{
    /// <summary>The transcript keeps this many characters, so a runaway print loop can't exhaust memory. The screen keeps going.</summary>
    public const int MaxOutputLength = 200_000;

    /// <summary>Key presses waiting beyond this are dropped, so holding a key down can't pile up minutes of input.</summary>
    public const int MaxQueuedKeys = 32;

    private readonly object _gate = new();
    private readonly List<OutputChunk> _chunks = [];
    private readonly List<TestResult> _testResults = [];
    private readonly List<string> _linesRead = [];
    private readonly StringBuilder _standardOutput = new();
    private readonly ConsoleScreen _screen = new();
    private readonly BlockingCollection<string> _input = new(new ConcurrentQueue<string>());
    private readonly BlockingCollection<ConsoleKeyInfo> _keys = new(new ConcurrentQueue<ConsoleKeyInfo>(), MaxQueuedKeys);
    private readonly bool _interactive;
    private readonly CancellationTokenSource _stop = new();
    private readonly TaskCompletionSource<RunState> _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private int _transcriptLength;
    private bool _transcriptFull;
    private InputRequest _waitingFor;
    private bool _usesKeys;
    private ConsoleColor _foreground = CellStyle.DefaultForeground;
    private ConsoleColor _background = CellStyle.DefaultBackground;
    private string _title = string.Empty;

    internal RunSession(RunOptions options)
    {
        foreach (var line in options.Input)
        {
            _input.Add(line);
        }

        _interactive = options.Interactive;
        if (!_interactive)
        {
            _input.CompleteAdding();
        }

        WindowSize = options.WindowSize;
        Tests = options.Tests;
        Debugger = options.Debugger;
        Ui = new ProgramUi(_stop.Token);
    }

    private enum InputRequest
    {
        None,
        Line,
        Key,
    }

    /// <summary>Raised whenever what the console shows changes: new text, or a cleared screen.</summary>
    public event Action? ScreenChanged;

    /// <summary>Raised when the state, the title, what the program is waiting for, or a test's result changes.</summary>
    public event Action? Changed;

    /// <summary>Raised when the program beeps (<c>Console.Beep</c>), with the frequency in hertz and the length in milliseconds.</summary>
    public event Action<int, int>? Beeped;

    public RunState State { get; private set; } = RunState.Running;

    public bool IsRunning => State == RunState.Running;

    /// <summary>A short description of the exception that ended the program, if it crashed.</summary>
    public string? FailureMessage { get; private set; }

    /// <summary>The number the program's entry point returned (<c>return 3;</c> or <c>int Main</c>), if it returned one.</summary>
    public int? ExitCode { get; internal set; }

    public TimeSpan Elapsed => _stopwatch.Elapsed;

    /// <summary>The console's size in characters, which the program reads as <c>Console.WindowWidth</c> and <c>WindowHeight</c>.</summary>
    public (int Width, int Height) WindowSize { get; }

    /// <summary>The tests this run is running instead of the program, or <see langword="null"/> for a normal run.</summary>
    public IReadOnlyList<TestCase>? Tests { get; }

    public bool IsTestRun => Tests is not null;

    /// <summary>The pages the program shows with Sharpen UI, on interactive runs.</summary>
    public ProgramUi Ui { get; }

    /// <summary>The debugger, when the program runs under it.</summary>
    public DebugSession? Debugger { get; }

    /// <summary>The game objects of a Sharpen Engine game, on interactive runs.</summary>
    public EngineHierarchy Engine { get; } = new();

    /// <summary>Whether someone can answer the program as it runs, rather than it reading preset input.</summary>
    internal bool IsInteractive => _interactive;

    /// <summary>How each test went so far, in the order they ran.</summary>
    public IReadOnlyList<TestResult> TestResults
    {
        get { lock (_gate) { return _testResults.ToArray(); } }
    }

    /// <summary>Waiting in <c>Console.ReadLine()</c> for a line of input.</summary>
    public bool IsWaitingForInput
    {
        get { lock (_gate) { return _waitingFor == InputRequest.Line; } }
    }

    /// <summary>Waiting in <c>Console.ReadKey()</c> for a key press.</summary>
    public bool IsWaitingForKey
    {
        get { lock (_gate) { return _waitingFor == InputRequest.Key; } }
    }

    /// <summary>The program reads single key presses (<c>Console.ReadKey</c> or <c>Console.KeyAvailable</c>), so the app should send them.</summary>
    public bool UsesKeys
    {
        get { lock (_gate) { return _usesKeys; } }
    }

    /// <summary>What the program set <c>Console.Title</c> to, or empty.</summary>
    public string Title
    {
        get { lock (_gate) { return _title; } }
    }

    public Task<RunState> Completion => _completion.Task;

    internal CancellationToken StopToken => _stop.Token;

    internal Action? StopHook { get; set; }

    /// <summary>The transcript: everything written and typed, in order, even what has since been cleared from the screen.</summary>
    public IReadOnlyList<OutputChunk> Chunks
    {
        get { lock (_gate) { return _chunks.ToArray(); } }
    }

    /// <summary>Everything the program wrote to standard output, without echoed input.</summary>
    public string StandardOutput
    {
        get { lock (_gate) { return _standardOutput.ToString(); } }
    }

    /// <summary>What the console shows now, as runs of same-looking text.</summary>
    public IReadOnlyList<ScreenRun> Screen
    {
        get { lock (_gate) { return _screen.ToRuns(); } }
    }

    /// <summary>What the console shows now, as plain text.</summary>
    public string ScreenText
    {
        get { lock (_gate) { return _screen.ToString(); } }
    }

    /// <summary>The colour the program filled the screen with when it last cleared it.</summary>
    public ConsoleColor ScreenBackground
    {
        get { lock (_gate) { return _screen.Background; } }
    }

    /// <summary>Every line the program has read with <c>Console.ReadLine()</c>, in order, preset and typed alike.</summary>
    public IReadOnlyList<string> LinesRead
    {
        get { lock (_gate) { return [.. _linesRead]; } }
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

    /// <summary>Queues a key press for the program's next <c>Console.ReadKey()</c>.</summary>
    public void SendKey(ConsoleKeyInfo key)
    {
        try
        {
            _keys.TryAdd(key);
        }
        catch (InvalidOperationException)
        {
            // The program has already finished; nothing to deliver.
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

        lock (_gate)
        {
            var style = kind is OutputKind.Standard or OutputKind.Error
                ? new CellStyle(kind, _foreground, _background)
                : CellStyle.Plain(kind);
            _screen.Write(text, style);
            Record(text, kind);
        }

        RaiseScreenChanged();
    }

    internal void SetColors(ConsoleColor foreground, ConsoleColor background)
    {
        lock (_gate)
        {
            _foreground = foreground;
            _background = background;
        }
    }

    internal void ClearScreen(ConsoleColor background)
    {
        _stop.Token.ThrowIfCancellationRequested();
        lock (_gate)
        {
            _screen.Clear(background);
        }

        RaiseScreenChanged();
    }

    internal (int Left, int Top) GetCursor()
    {
        lock (_gate)
        {
            return _screen.Cursor;
        }
    }

    internal void MoveCursor(int left, int top)
    {
        lock (_gate)
        {
            _screen.MoveCursor(left, top);
        }
    }

    internal void SetTitle(string title)
    {
        lock (_gate)
        {
            _title = title;
        }

        RaiseChanged();
    }

    internal void Beep(int frequency, int duration)
    {
        // The same limits as Console.Beep on Windows.
        ArgumentOutOfRangeException.ThrowIfLessThan(frequency, 37);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(frequency, 32767);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(duration);
        try
        {
            Beeped?.Invoke(frequency, duration);
        }
        catch (Exception exception)
        {
            Debug.WriteLine($"A beep handler failed: {exception}");
        }
    }

    /// <summary>Blocks until a line of input arrives, returning <see langword="null"/> at end of input.</summary>
    internal string? ReadLine()
    {
        SetWaiting(InputRequest.Line);
        try
        {
            if (_input.TryTake(out var line, Timeout.Infinite, _stop.Token))
            {
                lock (_gate)
                {
                    _linesRead.Add(line);
                }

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
            SetWaiting(InputRequest.None);
        }
    }

    /// <summary>Blocks until a key is pressed, showing it unless <paramref name="intercept"/> is true, as Console.ReadKey does.</summary>
    internal ConsoleKeyInfo ReadKey(bool intercept)
    {
        UseKeys();
        SetWaiting(InputRequest.Key);
        try
        {
            var key = _interactive ? TakeKey() : PresetKey();
            if (!intercept)
            {
                Echo(key);
            }

            return key;
        }
        finally
        {
            SetWaiting(InputRequest.None);
        }
    }

    internal bool IsKeyAvailable()
    {
        UseKeys();
        _stop.Token.ThrowIfCancellationRequested();
        return _interactive ? _keys.Count > 0 : _input.Count > 0;
    }

    internal void AddTestResult(TestResult result)
    {
        lock (_gate)
        {
            _testResults.Add(result);
        }

        RaiseChanged();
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
        _keys.CompleteAdding();
        Ui.Complete();
        RaiseChanged();
        _completion.TrySetResult(state);
    }

    /// <summary>Adds to the transcript, until it's full.</summary>
    private void Record(string text, OutputKind kind)
    {
        if (_transcriptFull)
        {
            return;
        }

        if (_transcriptLength + text.Length > MaxOutputLength)
        {
            _transcriptFull = true;
            _chunks.Add(new OutputChunk($"\n[Only the first {MaxOutputLength:N0} characters were kept.]\n", OutputKind.System));
            return;
        }

        _transcriptLength += text.Length;
        _chunks.Add(new OutputChunk(text, kind));
        if (kind == OutputKind.Standard)
        {
            _standardOutput.Append(text);
        }
    }

    private ConsoleKeyInfo TakeKey()
    {
        try
        {
            if (_keys.TryTake(out var key, Timeout.Infinite, _stop.Token))
            {
                return key;
            }
        }
        catch (OperationCanceledException)
        {
            throw new OperationCanceledException("The program was stopped.");
        }

        throw new InvalidOperationException("The program asked for a key press after it had finished.");
    }

    /// <summary>Automatic checks have no keyboard: each line of their input is one key press, like "w" or "UpArrow".</summary>
    private ConsoleKeyInfo PresetKey()
    {
        if (!_input.TryTake(out var line))
        {
            throw new InvalidOperationException("The program asked for a key press, but there are none left to give it.");
        }

        return ConsoleKeys.TryParse(line, out var key)
            ? key
            : throw new InvalidOperationException($"\"{line}\" isn't a key press. Use one character, like w, or a key name, like UpArrow.");
    }

    private void Echo(ConsoleKeyInfo key)
    {
        if (key.Key == ConsoleKey.Enter)
        {
            Append(Environment.NewLine, OutputKind.Input);
        }
        else if (key.KeyChar != '\0' && !char.IsControl(key.KeyChar))
        {
            Append(key.KeyChar.ToString(), OutputKind.Input);
        }
    }

    private void UseKeys()
    {
        lock (_gate)
        {
            if (_usesKeys)
            {
                return;
            }

            _usesKeys = true;
        }

        RaiseChanged();
    }

    // Handlers belong to the UI. If one throws, the program and the app must carry on regardless.
    private void RaiseScreenChanged()
    {
        try
        {
            ScreenChanged?.Invoke();
        }
        catch (Exception exception)
        {
            Debug.WriteLine($"A screen handler failed: {exception}");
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

    private void SetWaiting(InputRequest request)
    {
        lock (_gate)
        {
            _waitingFor = request;
        }

        RaiseChanged();
    }
}
