using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;
using Sharpen.Core.Projects;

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
public sealed class RunCoordinator(ICSharpCompiler compiler, IProgramRunner runner)
{
    private RunSession? _session;

    public event Action? Changed;

    public RunPhase Phase { get; private set; } = RunPhase.Idle;

    public string? ProjectId { get; private set; }

    public string? ProjectName { get; private set; }

    public CompileResult? LastCompile { get; private set; }

    public RunSession? Session => _session;

    /// <summary>Why the program couldn't start, if it compiled but another program was running.</summary>
    public string? StartError { get; private set; }

    public bool IsActive => Phase is RunPhase.Compiling or RunPhase.Running;

    /// <summary>Everything the current or last program printed, and everything typed into it.</summary>
    public string OutputText => _session is null ? string.Empty : string.Concat(_session.Chunks.Select(c => c.Text));

    /// <summary>Whether the current or last run belongs to this project, so its output is the one to show.</summary>
    public bool HasRunFor(string projectId) => ProjectId == projectId && Phase != RunPhase.Idle;

    public async Task RunAsync(CodeProject project)
    {
        ArgumentNullException.ThrowIfNull(project);

        if (_session is { IsRunning: true } previous)
        {
            previous.Stop();
            await previous.Completion.ConfigureAwait(false);
        }

        Detach();
        ProjectId = project.Id;
        ProjectName = project.Name;
        LastCompile = null;
        StartError = null;
        Phase = RunPhase.Compiling;
        Notify();

        var sources = project.ToSources();
        CompileResult compiled;
        try
        {
            compiled = await Task.Run(() => compiler.Compile(sources)).ConfigureAwait(false);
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

        try
        {
            _session = runner.Start(compiled.Image!);
        }
        catch (Exception exception)
        {
            StartError = exception.Message;
            Phase = RunPhase.Finished;
            Notify();
            return;
        }

        _session.OutputWritten += OnOutput;
        _session.Changed += Notify;
        Phase = RunPhase.Running;
        Notify();

        await _session.Completion.ConfigureAwait(false);
        Phase = RunPhase.Finished;
        Notify();
    }

    public void Stop() => _session?.Stop();

    public void SendInput(string line) => _session?.SendInput(line);

    /// <summary>The last compile's diagnostics for one file of a project, for the editor's gutter.</summary>
    public IReadOnlyList<CodeDiagnostic> DiagnosticsFor(string projectId, string fileName) =>
        ProjectId == projectId && LastCompile is { } compile
            ? compile.Diagnostics.Where(d => d.FileName == fileName && d.HasLocation).ToList()
            : [];

    private void OnOutput(OutputChunk chunk) => Notify();

    private void Detach()
    {
        if (_session is not null)
        {
            _session.OutputWritten -= OnOutput;
            _session.Changed -= Notify;
            _session = null;
        }
    }

    private void Notify() => Changed?.Invoke();
}
