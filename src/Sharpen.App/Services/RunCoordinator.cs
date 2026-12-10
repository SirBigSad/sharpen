using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;
using Sharpen.Core.Packages;
using Sharpen.Core.Projects;
using Sharpen.Core.Publishing;

namespace Sharpen.App.Services;

public enum RunPhase
{
    Idle,
    Compiling,
    Running,
    Finished,
}

/// <summary>
/// Owns the current project run, so its output survives moving between screens.
/// <see cref="Changed"/> fires on background threads; components marshal with InvokeAsync.
/// </summary>
public sealed class RunCoordinator
{
    private readonly ICSharpCompiler _compiler;
    private readonly IProgramRunner _runner;
    private readonly ProgramFolders _folders;
    private readonly PackageRestorer _restorer;
    private readonly BreakpointStore _breakpoints;
    private readonly WatchStore _watches;

    public RunCoordinator(
        ICSharpCompiler compiler,
        IProgramRunner runner,
        ProgramFolders folders,
        PackageRestorer restorer,
        BreakpointStore breakpoints,
        WatchStore watches)
    {
        _compiler = compiler;
        _runner = runner;
        _folders = folders;
        _restorer = restorer;
        _breakpoints = breakpoints;
        _watches = watches;

        // Breakpoints and watches changed while a program runs take effect straight away.
        breakpoints.Changed += projectId =>
        {
            if (projectId == ProjectId && Debugger is { } debugger)
            {
                debugger.SetBreakpoints(breakpoints.All(projectId));
            }
        };
        watches.Changed += projectId =>
        {
            if (projectId == ProjectId && Debugger is { } debugger)
            {
                debugger.SetWatches(watches.In(projectId));
            }
        };
    }

    /// <summary>The project id an exported game's run goes under, as it has no project of its own.</summary>
    public const string GameProjectId = "exported-game";

    private RunSession? _session;

    public event Action? Changed;

    /// <summary>The program beeped: the frequency in hertz and the length in milliseconds.</summary>
    public event Action<int, int>? Beeped;

    public RunPhase Phase { get; private set; } = RunPhase.Idle;

    public string? ProjectId { get; private set; }

    public string? ProjectName { get; private set; }

    public CompileResult? LastCompile { get; private set; }

    public RunSession? Session => _session;

    /// <summary>Why the program couldn't start: its packages couldn't be restored, or another program was running.</summary>
    public string? StartError { get; private set; }

    public bool IsActive => Phase is RunPhase.Compiling or RunPhase.Running;

    /// <summary>Whether the current or last run is running tests rather than the program.</summary>
    public bool IsTestRun { get; private set; }

    /// <summary>The debugger, when the current or last run had breakpoints.</summary>
    public DebugSession? Debugger => _session?.Debugger;

    /// <summary>What the current or last program's console shows.</summary>
    public string OutputText => _session?.ScreenText ?? string.Empty;

    /// <summary>Whether the current or last run belongs to this project, so its output is the one to show.</summary>
    public bool HasRunFor(string projectId) => ProjectId == projectId && Phase != RunPhase.Idle;

    /// <summary>Compiles and starts the project in its own folder, with its data files there and the console the given size.</summary>
    public Task RunAsync(CodeProject project, (int Width, int Height) windowSize) => StartAsync(project, windowSize, runTests: false);

    /// <summary>Compiles the project and runs its [Fact] and [Theory] tests instead of the program.</summary>
    public Task TestAsync(CodeProject project, (int Width, int Height) windowSize) => StartAsync(project, windowSize, runTests: true);

    /// <summary>
    /// Plays an exported game window's game. Its program was compiled when it was exported, so it starts straight away,
    /// in the game's own folder, where its data files are and its saves go.
    /// </summary>
    public async Task PlayAsync(PlayManifest manifest, string folder, (int Width, int Height) windowSize)
    {
        ArgumentNullException.ThrowIfNull(manifest);

        await BeginAsync(GameProjectId, manifest.Title, runTests: false).ConfigureAwait(false);
        var program = await File.ReadAllBytesAsync(Path.Combine(folder, manifest.Program)).ConfigureAwait(false);
        await LaunchAsync(program, new RunOptions
        {
            WorkingDirectory = folder,
            WindowSize = windowSize,
            Packages = manifest.Packages(folder),
        }).ConfigureAwait(false);
    }

    private async Task StartAsync(CodeProject project, (int Width, int Height) windowSize, bool runTests)
    {
        ArgumentNullException.ThrowIfNull(project);

        await BeginAsync(project.Id, project.Name, runTests).ConfigureAwait(false);
        var sources = project.ToSources();
        var restore = await _restorer.RestoreAsync([.. project.Packages]).ConfigureAwait(false);
        if (restore.Packages is not { } packages)
        {
            StartError = restore.Error;
            Phase = RunPhase.Finished;
            Notify();
            return;
        }

        var options = new RunOptions
        {
            Input = runTests ? [] : project.InputForRun(),
            WorkingDirectory = _folders.For(project.Id),
            Files = project.DataFiles(),
            WindowSize = windowSize,
            Packages = packages,
        };
        var debugging = !runTests && _breakpoints.HasAny(project.Id);
        CompileResult compiled;
        try
        {
            compiled = await Task.Run(() => debugging ? _compiler.CompileForDebugging(sources, packages) : _compiler.Compile(sources, packages)).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            CrashReporter.Record(exception, "Compiler failure");
            StartError = $"The compiler itself failed ({exception.GetType().Name}: {exception.Message}). This is a bug in Sharpen, not in your code.";
            Phase = RunPhase.Finished;
            Notify();
            return;
        }

        LastCompile = compiled;

        if (!compiled.Succeeded)
        {
            Phase = RunPhase.Finished;
            Notify();
            return;
        }

        if (runTests && compiled.Tests.Count == 0)
        {
            StartError = "There are no tests yet. Put [Fact] above a method to make it a test.";
            Phase = RunPhase.Finished;
            Notify();
            return;
        }

        if (runTests)
        {
            options = options with { Tests = compiled.Tests };
        }
        else if (debugging && compiled.DebugPoints.Count > 0)
        {
            var debugger = new DebugSession(compiled.DebugPoints, compiled.DebugLines, _breakpoints.All(project.Id), _watches.In(project.Id));
            options = options with { Debugger = debugger };
        }

        await LaunchAsync(compiled.Image!, options).ConfigureAwait(false);
    }

    /// <summary>Stops whatever is running and clears the last run's results, ready for a new one.</summary>
    private async Task BeginAsync(string projectId, string projectName, bool runTests)
    {
        if (_session is { IsRunning: true } previous)
        {
            previous.Stop();
            await previous.Completion.ConfigureAwait(false);
        }

        Detach();
        ProjectId = projectId;
        ProjectName = projectName;
        IsTestRun = runTests;
        LastCompile = null;
        StartError = null;
        Phase = RunPhase.Compiling;
        Notify();
    }

    /// <summary>Starts a compiled program and follows it until it finishes.</summary>
    private async Task LaunchAsync(byte[] program, RunOptions options)
    {
        try
        {
            _session = _runner.Start(program, options);
        }
        catch (Exception exception)
        {
            StartError = exception.Message;
            Phase = RunPhase.Finished;
            Notify();
            return;
        }

        _session.ScreenChanged += Notify;
        _session.Changed += Notify;
        _session.Ui.Changed += Notify;
        _session.Beeped += OnBeeped;
        if (_session.Debugger is { } debugger)
        {
            debugger.Changed += Notify;
        }

        Phase = RunPhase.Running;
        Notify();

        await _session.Completion.ConfigureAwait(false);
        Phase = RunPhase.Finished;
        Notify();
    }

    public void Stop() => _session?.Stop();

    public void SendInput(string line) => _session?.SendInput(line);

    /// <summary>Passes a key press to the program, named as the browser names it ("ArrowUp", "w"). Other keys are ignored.</summary>
    public void SendKey(string name, bool shift, bool alt, bool control)
    {
        if (_session is { } session && ConsoleKeys.TryCreate(name, shift, alt, control, out var key))
        {
            session.SendKey(key);
        }
    }

    /// <summary>The last compile's diagnostics for one file of a project, for the editor's gutter.</summary>
    public IReadOnlyList<CodeDiagnostic> DiagnosticsFor(string projectId, string fileName) =>
        ProjectId == projectId && LastCompile is { } compile
            ? compile.Diagnostics.Where(d => d.FileName == fileName && d.HasLocation).ToList()
            : [];

    private void OnBeeped(int frequency, int duration) => Beeped?.Invoke(frequency, duration);

    private void Detach()
    {
        if (_session is not null)
        {
            _session.ScreenChanged -= Notify;
            _session.Changed -= Notify;
            _session.Ui.Changed -= Notify;
            _session.Beeped -= OnBeeped;
            if (_session.Debugger is { } debugger)
            {
                debugger.Changed -= Notify;
            }

            _session = null;
        }
    }

    private void Notify() => Changed?.Invoke();
}
