using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Learning;

public enum CheckVerdict
{
    Passed,
    WrongOutput,
    MissingRequirement,
    CompileError,
    Crashed,
    TimedOut,
    Busy,

    /// <summary>The lesson's packages couldn't be downloaded, usually because there's no internet the first time.</summary>
    PackagesUnavailable,
}

/// <summary>What happened when an exercise, drill or example was run.</summary>
public sealed record CheckResult(
    CheckVerdict Verdict,
    string Message,
    string Output,
    IReadOnlyList<CodeDiagnostic> Diagnostics)
{
    public bool Passed => Verdict == CheckVerdict.Passed;
}

/// <summary>
/// Compiles and runs learner code for lessons, and decides whether an exercise is solved. Every method takes the
/// lesson's packages (see <see cref="LessonContent.Packages"/>), which most lessons don't have. Code with tests runs its
/// tests instead, as the Test button does, and its output is their report: a line for each test, in the order they're
/// written, such as <c>Passed: DamageTests.Armour_reduces_damage</c>.
/// </summary>
public sealed class ExerciseChecker(ICSharpCompiler compiler, IProgramRunner runner, PackageRestorer restorer)
{
    /// <summary>Runs code and reports its output, with no expectations. Used for "Run" on examples.</summary>
    public Task<CheckResult> RunAsync(string code, IReadOnlyList<PackageReference> packages, CancellationToken cancellationToken = default) =>
        ExecuteAsync(code, packages, [], expectedOutput: null, [], [], cancellationToken);

    public Task<CheckResult> CheckAsync(Exercise exercise, string code, IReadOnlyList<PackageReference> packages, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        return ExecuteAsync(code, packages, exercise.Input, exercise.ExpectedOutput, exercise.MustContain, exercise.MustNotContain, cancellationToken);
    }

    public Task<CheckResult> CheckAsync(DebugDrill drill, string code, IReadOnlyList<PackageReference> packages, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(drill);
        return ExecuteAsync(code, packages, drill.Input, drill.ExpectedOutput, [], [], cancellationToken);
    }

    /// <summary>Normalises line endings and trailing spaces so only real differences count.</summary>
    public static string NormalizeOutput(string output) =>
        string.Join("\n", output.Replace("\r\n", "\n").Split('\n').Select(line => line.TrimEnd())).TrimEnd('\n');

    private async Task<CheckResult> ExecuteAsync(
        string code,
        IReadOnlyList<PackageReference> packages,
        IReadOnlyList<string> input,
        string? expectedOutput,
        IReadOnlyList<string> mustContain,
        IReadOnlyList<string> mustNotContain,
        CancellationToken cancellationToken)
    {
        var missing = mustContain.FirstOrDefault(snippet => !code.Contains(snippet, StringComparison.Ordinal));
        if (missing is not null)
        {
            return new CheckResult(CheckVerdict.MissingRequirement, $"This exercise asks you to use `{missing}`.", string.Empty, []);
        }

        var forbidden = mustNotContain.FirstOrDefault(snippet => code.Contains(snippet, StringComparison.Ordinal));
        if (forbidden is not null)
        {
            return new CheckResult(CheckVerdict.MissingRequirement, $"Try solving it without `{forbidden}`.", string.Empty, []);
        }

        var restore = await restorer.RestoreAsync(packages, cancellationToken).ConfigureAwait(false);
        if (restore.Packages is not { } resolved)
        {
            return new CheckResult(CheckVerdict.PackagesUnavailable, restore.Error ?? "The lesson's packages couldn't be restored.", string.Empty, []);
        }

        CompileResult compiled;
        try
        {
            compiled = await Task.Run(() => compiler.Compile([new SourceFile("Program.cs", code)], resolved, cancellationToken), cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return new CheckResult(
                CheckVerdict.Crashed,
                $"The compiler itself failed ({exception.GetType().Name}: {exception.Message}). This is a bug in Sharpen, not in your code.",
                string.Empty,
                []);
        }
        if (!compiled.Succeeded)
        {
            var errors = compiled.ErrorCount;
            return new CheckResult(
                CheckVerdict.CompileError,
                errors == 1 ? "The code has 1 error." : $"The code has {errors} errors.",
                string.Empty,
                compiled.Diagnostics);
        }

        RunSession session;
        try
        {
            var tests = compiled.Tests.Count > 0 ? compiled.Tests : null;
            session = runner.Start(compiled.Image!, RunOptions.Check(input) with { Packages = resolved, Tests = tests });
        }
        catch (InvalidOperationException exception)
        {
            return new CheckResult(CheckVerdict.Busy, exception.Message, string.Empty, compiled.Diagnostics);
        }

        RunState state;
        using (cancellationToken.Register(session.Stop))
        {
            state = await session.Completion.ConfigureAwait(false);
        }

        var transcript = session.IsTestRun ? TestReport(session.TestResults, withMessages: true) : string.Concat(session.Chunks.Select(c => c.Text));
        var output = session.IsTestRun ? TestReport(session.TestResults, withMessages: false) : session.StandardOutput;

        return state switch
        {
            RunState.TimedOut => new CheckResult(CheckVerdict.TimedOut, "The program ran for over 10 seconds. Is there a loop that never ends?", transcript, compiled.Diagnostics),
            RunState.Failed => new CheckResult(CheckVerdict.Crashed, session.FailureMessage ?? "The program crashed.", transcript, compiled.Diagnostics),
            RunState.Stopped => new CheckResult(CheckVerdict.Crashed, "The program was stopped.", transcript, compiled.Diagnostics),
            _ when expectedOutput is null => new CheckResult(CheckVerdict.Passed, "Ran successfully.", transcript, compiled.Diagnostics),
            _ when NormalizeOutput(output) == NormalizeOutput(expectedOutput) => new CheckResult(CheckVerdict.Passed, "Correct!", transcript, compiled.Diagnostics),
            _ => new CheckResult(CheckVerdict.WrongOutput, DescribeDifference(output, expectedOutput), transcript, compiled.Diagnostics),
        };
    }

    /// <summary>A line for each test, such as "Failed: DamageTests.Crit", and with messages, why each failure failed.</summary>
    private static string TestReport(IReadOnlyList<TestResult> results, bool withMessages)
    {
        var lines = new List<string>();
        foreach (var result in results)
        {
            lines.Add($"{result.Outcome}: {result.Test.DisplayName}");
            if (withMessages && result.Outcome == TestOutcome.Failed && result.Message is { } message)
            {
                lines.AddRange(message.ReplaceLineEndings("\n").Split('\n').Select(line => "    " + line));
            }
        }

        return string.Join('\n', lines);
    }

    private static string DescribeDifference(string actual, string expected)
    {
        var actualLines = NormalizeOutput(actual).Split('\n');
        var expectedLines = NormalizeOutput(expected).Split('\n');
        for (var i = 0; i < Math.Max(actualLines.Length, expectedLines.Length); i++)
        {
            var got = i < actualLines.Length ? actualLines[i] : null;
            var want = i < expectedLines.Length ? expectedLines[i] : null;
            if (got == want)
            {
                continue;
            }

            return (got, want) switch
            {
                (null, _) => $"Line {i + 1} is missing. Expected: {want}",
                (_, null) => $"There's an extra line {i + 1}: {got}",
                _ => $"Line {i + 1} doesn't match.\nExpected: {want}\nYours:    {got}",
            };
        }

        return "The output doesn't match.";
    }
}
