using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Editing;

/// <summary>
/// The name at the caret in one of the learner's files and what it refers to, worked out with Roslyn's semantic
/// model: the first step of Go to definition, what a name is, and Rename.
/// </summary>
internal sealed class NameLookup
{
    private NameLookup(CSharpCompilation compilation, IReadOnlyList<SyntaxTree> userTrees, SemanticModel model, SyntaxToken token)
    {
        Compilation = compilation;
        UserTrees = userTrees;
        Model = model;
        Token = token;
    }

    public CSharpCompilation Compilation { get; }

    public IReadOnlyList<SyntaxTree> UserTrees { get; }

    public SemanticModel Model { get; }

    /// <summary>The name the caret is in or just after, since a caret at the end of a word still means that word.</summary>
    public SyntaxToken Token { get; }

    /// <summary>What the name refers to, or null when the caret isn't on a name.</summary>
    public ISymbol? Symbol(CancellationToken cancellationToken) => SymbolOf(Model, Token, cancellationToken);

    /// <summary>The lookup for a position in a file, or null when the file isn't one of the project's C# files.</summary>
    public static NameLookup? At(
        CompilationFactory factory,
        IReadOnlyList<SourceFile> sources,
        string fileName,
        int position,
        ResolvedPackages? packages,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sources);

        var compilation = factory.Create(sources, packages, cancellationToken, out var userTrees);
        if (userTrees.FirstOrDefault(t => t.FilePath == fileName) is not { } tree)
        {
            return null;
        }

        var root = tree.GetRoot(cancellationToken);
        position = Math.Clamp(position, 0, root.FullSpan.End);
        var token = root.FindToken(position);
        if (!IsName(token) && position > 0)
        {
            token = root.FindToken(position - 1);
        }

        return new NameLookup(compilation, userTrees, compilation.GetSemanticModel(tree), token);
    }

    /// <summary>What a name means: the thing it declares, or the thing it refers to (the best guess if the code has errors).</summary>
    public static ISymbol? SymbolOf(SemanticModel model, SyntaxToken token, CancellationToken cancellationToken)
    {
        if (!IsName(token) || token.Parent is not { } node)
        {
            return null;
        }

        if (model.GetDeclaredSymbol(node, cancellationToken) is { } declared)
        {
            return declared;
        }

        var info = model.GetSymbolInfo(node, cancellationToken);
        return info.Symbol ?? info.CandidateSymbols.FirstOrDefault() ?? model.GetTypeInfo(node, cancellationToken).Type;
    }

    /// <summary>Where a symbol is declared in the learner's own files, or null for a name from .NET, a package or Sharpen.</summary>
    public static Location? DeclarationOf(ISymbol symbol) =>
        symbol.OriginalDefinition.Locations.FirstOrDefault(l => l.IsInSource && !SupportSource.IsSupportFile(l.SourceTree?.FilePath));

    /// <summary>What a name with no code in the project belongs to: Sharpen's own support code, a package, or .NET.</summary>
    public static string Owner(ISymbol symbol, ResolvedPackages? packages)
    {
        var definition = symbol.OriginalDefinition;
        var supportFile = definition.Locations.Select(l => l.SourceTree?.FilePath).FirstOrDefault(SupportSource.IsSupportFile);
        var assembly = definition.ContainingAssembly?.Name;
        var package = packages?.Packages.FirstOrDefault(p => p.Assets.Compile.Any(path =>
            string.Equals(Path.GetFileNameWithoutExtension(path), assembly, StringComparison.OrdinalIgnoreCase)));
        return supportFile switch
        {
            TestingSource.FileName => "Sharpen's xUnit",
            NUnitSource.FileName => "Sharpen's NUnit",
            PagesSource.FileName => "Sharpen UI",
            EngineSource.FileName or EngineUiSource.FileName => "Sharpen Engine",
            MapsSource.FileName or MapsSource.PagesFileName => "Sharpen Maps",
            _ when package is not null => $"the {package.Id} package",
            _ => ".NET",
        };
    }

    private static bool IsName(SyntaxToken token) =>
        token.IsKind(SyntaxKind.IdentifierToken) || SyntaxFacts.IsPredefinedType(token.Kind());
}
