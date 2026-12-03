using Sharpen.Core.Compilation;
using Sharpen.Core.Editing;
using Sharpen.Core.Packages;

namespace Sharpen.App.Services;

/// <summary>
/// Suggestions, parameter hints, quick fixes, what a name is, Go to definition, Rename, Tidy my code and live error
/// checking for the editors. They run on a background thread, because even a fast analysis would make typing stutter if it ran on the
/// UI thread. A project's packages are included once they've been restored; until then the code is checked without them.
/// </summary>
public sealed class CodeAssist(
    CompletionEngine completion,
    ParameterHints hints,
    QuickFixes fixes,
    ICSharpCompiler compiler,
    DefinitionFinder definitions,
    Renamer renamer,
    CodeFormatter formatter,
    PackageRestorer restorer)
{
    /// <summary>The name single-file editors (exercises and drills) give their code.</summary>
    public const string SingleFileName = "Program.cs";

    public Task<CompletionList> CompleteAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        string fileName,
        int caret,
        CancellationToken cancellationToken) =>
        Task.Run(() => completion.Complete(sources, fileName, caret, restorer.Restored(packages), cancellationToken), cancellationToken);

    /// <summary>Suggestions for an editor that holds a whole program in one file.</summary>
    public Task<CompletionList> CompleteSingleFileAsync(string text, int caret, CancellationToken cancellationToken) =>
        CompleteAsync([new SourceFile(SingleFileName, text)], [], SingleFileName, caret, cancellationToken);

    public Task<ParameterHelp?> HintAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        string fileName,
        int caret,
        CancellationToken cancellationToken) =>
        Task.Run(() => hints.Find(sources, fileName, caret, restorer.Restored(packages), cancellationToken), cancellationToken);

    /// <summary>Parameter hints for an editor that holds a whole program in one file.</summary>
    public Task<ParameterHelp?> HintSingleFileAsync(string text, int caret, CancellationToken cancellationToken) =>
        HintAsync([new SourceFile(SingleFileName, text)], [], SingleFileName, caret, cancellationToken);

    public Task<IReadOnlyList<QuickFix>> FixesAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        CodeDiagnostic diagnostic,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => fixes.For(sources, diagnostic, restorer.Restored(packages), cancellationToken), cancellationToken);

    public Task<NameInfo?> DescribeAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        string fileName,
        int position,
        CancellationToken cancellationToken) =>
        Task.Run(() => definitions.Describe(sources, fileName, position, restorer.Restored(packages), cancellationToken), cancellationToken);

    /// <summary>What a name is, in an editor that holds a whole program in one file.</summary>
    public Task<NameInfo?> DescribeSingleFileAsync(string text, int position, CancellationToken cancellationToken) =>
        DescribeAsync([new SourceFile(SingleFileName, text)], [], SingleFileName, position, cancellationToken);

    public Task<DefinitionResult> FindDefinitionAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        string fileName,
        int position,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => definitions.Find(sources, fileName, position, restorer.Restored(packages), cancellationToken), cancellationToken);

    public Task<RenameTarget> FindRenameAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        string fileName,
        int position) =>
        Task.Run(() => renamer.Find(sources, fileName, position, restorer.Restored(packages)));

    public Task<RenameResult> RenameAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        string fileName,
        int position,
        string newName) =>
        Task.Run(() => renamer.Rename(sources, fileName, position, newName, restorer.Restored(packages)));

    public Task<string> TidyAsync(string text, CancellationToken cancellationToken) =>
        Task.Run(() => formatter.Format(text, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<CodeDiagnostic>> AnalyzeAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        CancellationToken cancellationToken) =>
        Task.Run(() => compiler.Analyze(sources, restorer.Restored(packages), cancellationToken), cancellationToken);
}
