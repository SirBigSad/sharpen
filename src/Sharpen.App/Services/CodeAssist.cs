using Sharpen.Core.Compilation;
using Sharpen.Core.Editing;
using Sharpen.Core.Packages;

namespace Sharpen.App.Services;

/// <summary>
/// Suggestions, Go to definition and live error checking for the editors. They run on a background thread,
/// because even a fast analysis would make typing stutter if it ran on the UI thread. A project's packages are
/// included once they've been restored; until then the code is checked without them.
/// </summary>
public sealed class CodeAssist(CompletionEngine completion, ICSharpCompiler compiler, DefinitionFinder definitions, PackageRestorer restorer)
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

    public Task<DefinitionResult> FindDefinitionAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        string fileName,
        int position,
        CancellationToken cancellationToken = default) =>
        Task.Run(() => definitions.Find(sources, fileName, position, restorer.Restored(packages), cancellationToken), cancellationToken);

    public Task<IReadOnlyList<CodeDiagnostic>> AnalyzeAsync(
        IReadOnlyList<SourceFile> sources,
        IReadOnlyList<PackageReference> packages,
        CancellationToken cancellationToken) =>
        Task.Run(() => compiler.Analyze(sources, restorer.Restored(packages), cancellationToken), cancellationToken);
}
