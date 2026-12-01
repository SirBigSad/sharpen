namespace Sharpen.Core.Compilation;

/// <summary>The outcome of compiling a set of source files.</summary>
public sealed class CompileResult
{
    private CompileResult(byte[]? image, IReadOnlyList<CodeDiagnostic> diagnostics, TimeSpan elapsed)
    {
        Image = image;
        Diagnostics = diagnostics;
        Elapsed = elapsed;
    }

    /// <summary>The compiled program, ready to run. <see langword="null"/> when compilation failed.</summary>
    public byte[]? Image { get; }

    /// <summary>Errors first, then warnings, each sorted by file and line.</summary>
    public IReadOnlyList<CodeDiagnostic> Diagnostics { get; }

    public TimeSpan Elapsed { get; }

    public bool Succeeded => Image is not null;

    public int ErrorCount => Diagnostics.Count(d => d.Severity == IssueSeverity.Error);

    public int WarningCount => Diagnostics.Count(d => d.Severity == IssueSeverity.Warning);

    internal static CompileResult Success(byte[] image, IReadOnlyList<CodeDiagnostic> diagnostics, TimeSpan elapsed) =>
        new(image, diagnostics, elapsed);

    internal static CompileResult Failure(IReadOnlyList<CodeDiagnostic> diagnostics, TimeSpan elapsed) =>
        new(null, diagnostics, elapsed);
}
