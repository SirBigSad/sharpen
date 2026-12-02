namespace Sharpen.Core.Compilation;

/// <summary>The outcome of compiling a set of source files.</summary>
public sealed class CompileResult
{
    private CompileResult(byte[]? image, IReadOnlyList<CodeDiagnostic> diagnostics, TimeSpan elapsed, IReadOnlyList<TestCase> tests)
    {
        Image = image;
        Diagnostics = diagnostics;
        Elapsed = elapsed;
        Tests = tests;
    }

    /// <summary>The compiled program, ready to run. <see langword="null"/> when compilation failed.</summary>
    public byte[]? Image { get; }

    /// <summary>Errors first, then warnings, each sorted by file and line.</summary>
    public IReadOnlyList<CodeDiagnostic> Diagnostics { get; }

    public TimeSpan Elapsed { get; }

    /// <summary>The program's [Fact] and [Theory] tests, one per [InlineData] row, in the order they're written.</summary>
    public IReadOnlyList<TestCase> Tests { get; }

    public bool Succeeded => Image is not null;

    public int ErrorCount => Diagnostics.Count(d => d.Severity == IssueSeverity.Error);

    public int WarningCount => Diagnostics.Count(d => d.Severity == IssueSeverity.Warning);

    internal static CompileResult Success(byte[] image, IReadOnlyList<CodeDiagnostic> diagnostics, TimeSpan elapsed, IReadOnlyList<TestCase> tests) =>
        new(image, diagnostics, elapsed, tests);

    internal static CompileResult Failure(IReadOnlyList<CodeDiagnostic> diagnostics, TimeSpan elapsed) =>
        new(null, diagnostics, elapsed, []);
}
