namespace Sharpen.Core.Compilation;

public enum IssueSeverity
{
    Info,
    Warning,
    Error,
}

/// <summary>
/// A compiler message, mapped back to the learner's own file.
/// <see cref="Line"/> and <see cref="Column"/> are 1-based; both are 0 when the message has no location.
/// </summary>
public sealed record CodeDiagnostic(
    string Id,
    IssueSeverity Severity,
    string Message,
    string FileName,
    int Line,
    int Column)
{
    public bool HasLocation => Line > 0;
}
