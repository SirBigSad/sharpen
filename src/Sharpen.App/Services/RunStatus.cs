using Sharpen.Core.Execution;

namespace Sharpen.App.Services;

/// <summary>
/// A one-line summary of a project's latest run, like "Finished in 0.4s", and the tone of the dot beside it:
/// good, busy, warn or error.
/// </summary>
public readonly record struct RunStatus(string Text, string Tone)
{
    public static RunStatus For(RunCoordinator runs, string projectId)
    {
        ArgumentNullException.ThrowIfNull(runs);

        if (!runs.HasRunFor(projectId))
        {
            return new RunStatus("Ready", "good");
        }

        if (runs.Phase == RunPhase.Compiling)
        {
            return new RunStatus("Compiling…", "busy");
        }

        if (runs.LastCompile is not { } compile)
        {
            return runs.StartError is null ? new RunStatus("Ready", "good") : new RunStatus("Couldn't run", "error");
        }

        if (!compile.Succeeded)
        {
            return new RunStatus($"Build failed · {Display.Plural(compile.ErrorCount, "error")}", "error");
        }

        var warnings = compile.WarningCount > 0 ? $" · {Display.Plural(compile.WarningCount, "warning")}" : string.Empty;
        var session = runs.Session;
        var exitCode = session?.ExitCode is int code and not 0 ? $" · exit code {code}" : string.Empty;
        var activity = session switch
        {
            { IsWaitingForInput: true } => "Waiting for input",
            { IsWaitingForKey: true } => "Waiting for a key",
            _ => "Running",
        };
        var title = session?.Title is { Length: > 0 } named ? $"{named} · " : string.Empty;
        return session?.State switch
        {
            RunState.Running => new RunStatus($"{title}{activity}{warnings}", "good"),
            RunState.Completed => new RunStatus($"Finished in {session.Elapsed.TotalSeconds:0.0}s{exitCode}{warnings}", "good"),
            RunState.Failed => new RunStatus("Crashed", "error"),
            RunState.Stopped => new RunStatus("Stopped", "warn"),
            RunState.TimedOut => new RunStatus("Timed out", "error"),
            _ => new RunStatus($"Built{warnings}", "good"),
        };
    }
}
