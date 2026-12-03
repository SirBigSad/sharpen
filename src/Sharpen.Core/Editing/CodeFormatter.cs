using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Formatting;
using Sharpen.Core.Compilation;

namespace Sharpen.Core.Editing;

/// <summary>
/// Tidy my code: lays code out the way Visual Studio does, with Roslyn's own formatter: indents, spaces and where
/// braces go. Only the spacing changes, never the code, and the file keeps its kind of line endings.
/// </summary>
public sealed class CodeFormatter
{
    /// <summary>The tidied text, which is the same text when it was tidy already.</summary>
    public string Format(string text, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);

        var root = CSharpSyntaxTree.ParseText(text, CompilationFactory.ParseOptions, cancellationToken: cancellationToken).GetRoot(cancellationToken);
        using var workspace = new AdhocWorkspace();
        var newLine = text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var options = workspace.CurrentSolution.Options.WithChangedOption(FormattingOptions.NewLine, LanguageNames.CSharp, newLine);
        return Formatter.Format(root, workspace, options, cancellationToken).ToFullString();
    }
}
