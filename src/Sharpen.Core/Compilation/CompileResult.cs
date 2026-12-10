namespace Sharpen.Core.Compilation;

/// <summary>The outcome of compiling a set of source files.</summary>
public sealed class CompileResult
{
    private CompileResult(
        byte[]? image,
        IReadOnlyList<CodeDiagnostic> diagnostics,
        TimeSpan elapsed,
        IReadOnlyList<TestCase> tests,
        IReadOnlyList<DebugPoint> debugPoints,
        DebugLines debugLines)
    {
        Image = image;
        Diagnostics = diagnostics;
        Elapsed = elapsed;
        Tests = tests;
        DebugPoints = debugPoints;
        DebugLines = debugLines;
    }

    /// <summary>The compiled program, ready to run. <see langword="null"/> when compilation failed.</summary>
    public byte[]? Image { get; }

    /// <summary>Errors first, then warnings, each sorted by file and line.</summary>
    public IReadOnlyList<CodeDiagnostic> Diagnostics { get; }

    public TimeSpan Elapsed { get; }

    /// <summary>The program's [Fact] and [Theory] tests, one per [InlineData] row, in the order they're written.</summary>
    public IReadOnlyList<TestCase> Tests { get; }

    /// <summary>Where a program built for the debugger can stop, by id. Empty for a program built to just run.</summary>
    public IReadOnlyList<DebugPoint> DebugPoints { get; }

    /// <summary>Which line each method's instructions came from, for the call stack. Empty for a program built to just run.</summary>
    public DebugLines DebugLines { get; }

    public bool Succeeded => Image is not null;

    public int ErrorCount => Diagnostics.Count(d => d.Severity == IssueSeverity.Error);

    public int WarningCount => Diagnostics.Count(d => d.Severity == IssueSeverity.Warning);

    internal static CompileResult Success(
        byte[] image,
        IReadOnlyList<CodeDiagnostic> diagnostics,
        TimeSpan elapsed,
        IReadOnlyList<TestCase> tests,
        DebugLines debugLines) =>
        new(image, diagnostics, elapsed, tests, [], debugLines);

    internal static CompileResult Failure(IReadOnlyList<CodeDiagnostic> diagnostics, TimeSpan elapsed) =>
        new(null, diagnostics, elapsed, [], [], DebugLines.None);

    internal CompileResult WithDebugPoints(IReadOnlyList<DebugPoint> points) => new(Image, Diagnostics, Elapsed, Tests, points, DebugLines);
}
