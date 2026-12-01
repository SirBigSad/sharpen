using System.Collections.Frozen;

namespace Sharpen.Core.Diagnostics;

/// <summary>A compiler message or crash, retold in plain English with a fix and the lesson that covers it.</summary>
public sealed record ErrorExplanation(
    string Code,
    string Title,
    string PlainEnglish,
    string HowToFix,
    string? LessonId);

/// <summary>Turns compiler error codes and runtime exceptions into explanations a beginner can act on.</summary>
public sealed class ErrorExplainer
{
    private static readonly FrozenDictionary<string, ErrorExplanation> Compiler =
        ExplanationCatalog.CompilerMessages.ToFrozenDictionary(e => e.Code, StringComparer.OrdinalIgnoreCase);

    private static readonly FrozenDictionary<string, ErrorExplanation> Runtime =
        ExplanationCatalog.RuntimeExceptions.ToFrozenDictionary(e => e.Code, StringComparer.Ordinal);

    public static IReadOnlyCollection<string> KnownCompilerCodes => Compiler.Keys;

    /// <summary>Explains a compiler code such as <c>CS1002</c>, or returns null if it isn't in the catalog yet.</summary>
    public ErrorExplanation? Explain(string code) =>
        Compiler.TryGetValue(code, out var explanation) ? explanation : null;

    /// <summary>
    /// Explains a crash. Accepts either an exception type name (<c>NullReferenceException</c>)
    /// or a failure message that starts with one (<c>NullReferenceException: Object reference…</c>).
    /// </summary>
    public ErrorExplanation? ExplainException(string exceptionTypeOrMessage)
    {
        ArgumentNullException.ThrowIfNull(exceptionTypeOrMessage);
        var typeName = exceptionTypeOrMessage.Split(':', 2)[0].Trim();
        return Runtime.TryGetValue(typeName, out var explanation) ? explanation : null;
    }
}
