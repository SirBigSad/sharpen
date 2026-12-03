using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Editing;

/// <summary>Where a name is declared in the learner's files, or why Go to definition can't take them there.</summary>
public sealed record DefinitionResult(string? FileName, int Line, int Column, int Length, string? Message)
{
    public bool Found => FileName is not null;

    public static DefinitionResult At(string fileName, int line, int column, int length) => new(fileName, line, column, length, null);

    public static DefinitionResult NotFound(string message) => new(null, 0, 0, 0, message);
}

/// <summary>
/// Go to definition: works out what the name at the caret refers to, using Roslyn's semantic model, and where it's
/// declared. Names that belong to .NET itself, such as Console.WriteLine, have no code in the project, so the
/// result says what they are instead.
/// </summary>
public sealed class DefinitionFinder(CompilationFactory factory)
{
    private static readonly SymbolDisplayFormat Display = SymbolDisplayFormat.CSharpShortErrorMessageFormat;

    public DefinitionResult Find(
        IReadOnlyList<SourceFile> sources,
        string fileName,
        int position,
        ResolvedPackages? packages = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sources);

        var compilation = factory.Create(sources, packages, cancellationToken, out var userTrees);
        if (userTrees.FirstOrDefault(t => t.FilePath == fileName) is not { } tree)
        {
            return DefinitionResult.NotFound("Go to definition works in C# files.");
        }

        var model = compilation.GetSemanticModel(tree);
        var symbol = SymbolAt(model, NameAt(tree.GetRoot(cancellationToken), position), cancellationToken);
        if (symbol is null)
        {
            return DefinitionResult.NotFound("Put the cursor on a name, like a class, method or variable, to go to where it's declared.");
        }

        var definition = symbol.OriginalDefinition;
        var location = definition.Locations.FirstOrDefault(l => l.IsInSource && !SupportSource.IsSupportFile(l.SourceTree?.FilePath));
        if (location is null)
        {
            return DefinitionResult.NotFound($"{definition.ToDisplayString(Display)} is part of {Owner(definition, packages)}, so its code isn't in your project.");
        }

        var span = location.GetLineSpan();
        return DefinitionResult.At(span.Path, span.StartLinePosition.Line + 1, span.StartLinePosition.Character + 1, location.SourceSpan.Length);
    }

    /// <summary>What a name with no code in the project belongs to: Sharpen's own support code, a package, or .NET.</summary>
    private static string Owner(ISymbol definition, ResolvedPackages? packages)
    {
        var supportFile = definition.Locations.Select(l => l.SourceTree?.FilePath).FirstOrDefault(SupportSource.IsSupportFile);
        var assembly = definition.ContainingAssembly?.Name;
        var package = packages?.Packages.FirstOrDefault(p => p.Assets.Compile.Any(path =>
            string.Equals(Path.GetFileNameWithoutExtension(path), assembly, StringComparison.OrdinalIgnoreCase)));
        return supportFile switch
        {
            TestingSource.FileName => "Sharpen's xUnit",
            PagesSource.FileName => "Sharpen UI",
            EngineSource.FileName => "Sharpen Engine",
            _ when package is not null => $"the {package.Id} package",
            _ => ".NET",
        };
    }

    /// <summary>The name the caret is in or just after, since a caret at the end of a word still means that word.</summary>
    private static SyntaxToken NameAt(SyntaxNode root, int position)
    {
        var token = root.FindToken(Math.Clamp(position, 0, root.FullSpan.End));
        return IsName(token) || position == 0 ? token : root.FindToken(position - 1);
    }

    private static bool IsName(SyntaxToken token) =>
        token.IsKind(SyntaxKind.IdentifierToken) || SyntaxFacts.IsPredefinedType(token.Kind());

    /// <summary>What the name means: the thing it declares, or the thing it refers to (the best guess if the code has errors).</summary>
    private static ISymbol? SymbolAt(SemanticModel model, SyntaxToken token, CancellationToken cancellationToken)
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
}
