using System.Xml.Linq;
using Microsoft.CodeAnalysis;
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
/// What a name is, in plain words: what kind of thing (a local variable, a method), how it's written, where it's
/// declared or what it belongs to, and its doc comment if it has one.
/// </summary>
public sealed record NameInfo(string Kind, string Signature, string Where, string? Summary);

/// <summary>
/// Go to definition, and what a name is: works out what the name at the caret refers to, using Roslyn's semantic
/// model, and where it's declared. Names that belong to .NET itself, such as Console.WriteLine, have no code in the
/// project, so the result says what they are instead.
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
        if (NameLookup.At(factory, sources, fileName, position, packages, cancellationToken) is not { } lookup)
        {
            return DefinitionResult.NotFound("Go to definition works in C# files.");
        }

        if (lookup.Symbol(cancellationToken) is not { } symbol)
        {
            return DefinitionResult.NotFound("Put the cursor on a name, like a class, method or variable, to go to where it's declared.");
        }

        if (NameLookup.DeclarationOf(symbol) is not { } location)
        {
            return DefinitionResult.NotFound(
                $"{symbol.OriginalDefinition.ToDisplayString(Display)} is part of {NameLookup.Owner(symbol, packages)}, so its code isn't in your project.");
        }

        var span = location.GetLineSpan();
        return DefinitionResult.At(span.Path, span.StartLinePosition.Line + 1, span.StartLinePosition.Character + 1, location.SourceSpan.Length);
    }

    /// <summary>What the name at the position is, or null if there's no name there.</summary>
    public NameInfo? Describe(
        IReadOnlyList<SourceFile> sources,
        string fileName,
        int position,
        ResolvedPackages? packages = null,
        CancellationToken cancellationToken = default)
    {
        if (NameLookup.At(factory, sources, fileName, position, packages, cancellationToken) is not { } lookup
            || lookup.Symbol(cancellationToken) is not { } symbol)
        {
            return null;
        }

        var where = NameLookup.DeclarationOf(symbol)?.GetLineSpan() is { } span
            ? $"Declared in {span.Path}, line {span.StartLinePosition.Line + 1}"
            : $"Part of {NameLookup.Owner(symbol, packages)}";
        var signature = symbol.ToMinimalDisplayString(lookup.Model, lookup.Token.SpanStart);
        return new NameInfo(KindOf(symbol), signature, where, Summary(symbol.OriginalDefinition));
    }

    private static string KindOf(ISymbol symbol) => symbol switch
    {
        ILocalSymbol { IsConst: true } => "constant",
        ILocalSymbol => "local variable",
        IParameterSymbol => "parameter",
        IFieldSymbol { IsConst: true } => "constant",
        IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum } => "enum value",
        IFieldSymbol => "field",
        IPropertySymbol => "property",
        IEventSymbol => "event",
        IMethodSymbol { MethodKind: MethodKind.Constructor } => "constructor",
        IMethodSymbol { MethodKind: MethodKind.LocalFunction } => "local function",
        IMethodSymbol { IsExtensionMethod: true } or IMethodSymbol { ReducedFrom: not null } => "extension method",
        IMethodSymbol => "method",
        INamedTypeSymbol { IsRecord: true } => "record",
        INamedTypeSymbol { TypeKind: TypeKind.Interface } => "interface",
        INamedTypeSymbol { TypeKind: TypeKind.Struct } => "struct",
        INamedTypeSymbol { TypeKind: TypeKind.Enum } => "enum",
        INamedTypeSymbol { TypeKind: TypeKind.Delegate } => "delegate",
        INamedTypeSymbol => "class",
        ITypeParameterSymbol => "type parameter",
        INamespaceSymbol => "namespace",
        _ => "name",
    };

    // The <summary> of a /// doc comment, as one line of plain text.
    private static string? Summary(ISymbol symbol)
    {
        if (symbol.GetDocumentationCommentXml() is not { Length: > 0 } xml)
        {
            return null;
        }

        try
        {
            var summary = XElement.Parse(xml).Element("summary");
            var text = summary is null ? null : string.Join(' ', summary.Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            return string.IsNullOrEmpty(text) ? null : text;
        }
        catch (System.Xml.XmlException)
        {
            return null;
        }
    }
}
