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

        var session = runs.Session;
        if (runs.IsTestRun && session?.Tests is { } tests)
        {
            return ForTests(session, tests.Count);
        }

        var warnings = compile.WarningCount > 0 ? $" · {Display.Plural(compile.WarningCount, "warning")}" : string.Empty;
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

    /// <summary>"Testing · 3 of 12" while tests run, then a count of each outcome.</summary>
    private static RunStatus ForTests(RunSession session, int total)
    {
        var results = session.TestResults;
        if (session.State == RunState.Running)
        {
            return new RunStatus($"Testing · {Math.Min(results.Count + 1, total)} of {total}", "busy");
        }

        if (session.State != RunState.Completed)
        {
            return new RunStatus(session.State == RunState.Stopped ? "Testing stopped" : "Testing crashed", session.State == RunState.Stopped ? "warn" : "error");
        }

        var failed = results.Count(r => r.Outcome == TestOutcome.Failed);
        var skipped = results.Count(r => r.Outcome == TestOutcome.Skipped);
        var parts = new List<string> { $"{results.Count(r => r.Outcome == TestOutcome.Passed)} passed" };
        if (failed > 0)
        {
            parts.Add($"{failed} failed");
        }

        if (skipped > 0)
        {
            parts.Add($"{skipped} skipped");
        }

        return new RunStatus(string.Join(" · ", parts), failed > 0 ? "error" : "good");
    }
}
