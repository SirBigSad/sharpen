using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Editing;

public enum CompletionKind
{
    Local,
    Parameter,
    Field,
    Property,
    Method,
    Event,
    EnumMember,
    Constant,
    Class,
    Struct,
    Interface,
    Enum,
    Delegate,
    TypeParameter,
    Namespace,
    Keyword,
}

/// <summary>One suggestion. <see cref="Detail"/> is a short signature, such as <c>void Console.WriteLine(string? value)</c>.</summary>
public sealed record CompletionItem(string Label, CompletionKind Kind, string Detail)
{
    public bool IsMethod => Kind == CompletionKind.Method;
}

/// <summary>Suggestions for the word at the caret. Accepting one replaces <see cref="Length"/> characters from <see cref="Start"/>.</summary>
public sealed record CompletionList(int Start, int Length, IReadOnlyList<CompletionItem> Items)
{
    public static CompletionList Empty { get; } = new(0, 0, []);
}

/// <summary>
/// Autocomplete built on Roslyn's semantic model: after a dot it lists the members of whatever is
/// on the left; elsewhere it lists everything in scope plus keywords. Filtered by what has been typed.
/// </summary>
public sealed class CompletionEngine(CompilationFactory factory)
{
    /// <summary>
    /// Enough for every member of a big type such as <c>string</c> plus LINQ, so nothing is cut off right after
    /// a dot. The editor narrows the list itself as more letters are typed.
    /// </summary>
    private const int MaxItems = 300;

    private static readonly string[] Keywords =
    [
        "abstract", "as", "async", "await", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
        "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else", "enum", "event",
        "explicit", "false", "finally", "float", "for", "foreach", "get", "if", "implicit", "in", "init", "int",
        "interface", "internal", "is", "lock", "long", "namespace", "new", "null", "object", "operator", "out",
        "override", "params", "private", "protected", "public", "readonly", "record", "ref", "required", "return",
        "sbyte", "sealed", "set", "short", "sizeof", "static", "string", "struct", "switch", "this", "throw",
        "true", "try", "typeof", "uint", "ulong", "unchecked", "ushort", "using", "var", "virtual", "void",
        "while", "with", "yield",
    ];

    public CompletionList Complete(
        IReadOnlyList<SourceFile> sources,
        string fileName,
        int position,
        ResolvedPackages? packages = null,
        CancellationToken cancellationToken = default)
    {
        var compilation = factory.Create(sources, packages, cancellationToken, out var trees);
        var tree = trees.FirstOrDefault(t => t.FilePath == fileName);
        if (tree is null)
        {
            return CompletionList.Empty;
        }

        var text = tree.GetText(cancellationToken);
        position = Math.Clamp(position, 0, text.Length);
        var root = tree.GetRoot(cancellationToken);
        if (IsInsideCommentOrText(root, position))
        {
            return CompletionList.Empty;
        }

        var start = position;
        while (start > 0 && IsIdentifierPart(text[start - 1]))
        {
            start--;
        }

        var prefix = text.ToString(TextSpan.FromBounds(start, position));
        if (prefix.Length > 0 && char.IsDigit(prefix[0]))
        {
            return CompletionList.Empty;
        }

        var model = compilation.GetSemanticModel(tree);
        var afterDot = start > 0 && text[start - 1] == '.';
        if (!afterDot && prefix.Length == 0)
        {
            return CompletionList.Empty;
        }

        var symbols = afterDot
            ? MembersAfterDot(model, root.FindToken(start - 1), position)
            : model.LookupSymbols(start);

        var keywords = afterDot
            ? Enumerable.Empty<(CompletionItem Item, bool IsExtension)>()
            : Keywords.Select(k => (Item: new CompletionItem(k, CompletionKind.Keyword, "keyword"), IsExtension: false));

        // A type's own members come before extension methods, so "name." shows Length and ToUpper before LINQ.
        var items = symbols
            .Where(s => IsSuggestible(s, model, position))
            .GroupBy(s => s.Name, StringComparer.Ordinal)
            .Select(group => (Item: ToItem(group.ToList(), model, position), IsExtension: group.All(IsExtensionMethod)))
            .Concat(keywords)
            .Where(x => x.Item.Label.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .GroupBy(x => x.Item.Label, StringComparer.Ordinal)
            .Select(group => group.First())
            .OrderBy(x => x.Item.Label.StartsWith(prefix, StringComparison.Ordinal) ? 0 : 1)
            .ThenBy(x => x.IsExtension)
            .ThenBy(x => Rank(x.Item.Kind))
            .ThenBy(x => x.Item.Label, StringComparer.OrdinalIgnoreCase)
            .Take(MaxItems)
            .Select(x => x.Item)
            .ToList();

        return items.Count == 0 ? CompletionList.Empty : new CompletionList(start, position - start, items);
    }

    private static IEnumerable<ISymbol> MembersAfterDot(SemanticModel model, SyntaxToken dot, int position)
    {
        ExpressionSyntax? left = dot.Parent switch
        {
            MemberAccessExpressionSyntax access => access.Expression,
            QualifiedNameSyntax qualified => qualified.Left,
            _ => null,
        };
        if (left is null)
        {
            return [];
        }

        var info = model.GetSymbolInfo(left);
        var symbol = info.Symbol ?? info.CandidateSymbols.FirstOrDefault();

        switch (symbol)
        {
            case INamespaceSymbol ns:
                return model.LookupNamespacesAndTypes(position, ns);
            case INamedTypeSymbol type:
                return model.LookupStaticMembers(position, type);
        }

        var valueType = model.GetTypeInfo(left).Type;
        if (valueType is null || valueType.TypeKind == TypeKind.Error)
        {
            return [];
        }

        return model.LookupSymbols(position, valueType, includeReducedExtensionMethods: true).Where(s => !s.IsStatic);
    }

    private static bool IsSuggestible(ISymbol symbol, SemanticModel model, int position) =>
        symbol.CanBeReferencedByName
        && !symbol.IsImplicitlyDeclared
        && !symbol.Name.StartsWith("__", StringComparison.Ordinal)
        && symbol is not IMethodSymbol { MethodKind: MethodKind.Constructor or MethodKind.StaticConstructor or MethodKind.Destructor }
        && !IsSupportInternal(symbol)
        && model.IsAccessible(position, symbol);

    /// <summary>
    /// Sharpen's support code (Sharpen UI, Sharpen Engine, xUnit) is compiled into the program, so its internal parts are
    /// within reach of the learner's code. They aren't meant for it, so they're never suggested.
    /// </summary>
    private static bool IsSupportInternal(ISymbol symbol) =>
        symbol.DeclaredAccessibility is Accessibility.Internal or Accessibility.Private or Accessibility.ProtectedAndInternal
        && symbol.Locations.Any(l => l.IsInSource && SupportSource.IsSupportFile(l.SourceTree?.FilePath));

    private static CompletionItem ToItem(List<ISymbol> overloads, SemanticModel model, int position)
    {
        var first = overloads[0];
        var detail = first switch
        {
            ILocalSymbol local => $"{local.Type.ToMinimalDisplayString(model, position)} {local.Name}",
            IParameterSymbol parameter => $"{parameter.Type.ToMinimalDisplayString(model, position)} {parameter.Name}",
            INamespaceSymbol => $"namespace {first.ToDisplayString()}",
            _ => first.ToMinimalDisplayString(model, position),
        };

        if (overloads.Count > 1 && first is IMethodSymbol)
        {
            detail += overloads.Count == 2 ? " (+1 overload)" : $" (+{overloads.Count - 1} overloads)";
        }

        return new CompletionItem(first.Name, KindOf(first), detail);
    }

    private static bool IsExtensionMethod(ISymbol symbol) => symbol is IMethodSymbol { ReducedFrom: not null };

    private static CompletionKind KindOf(ISymbol symbol) => symbol switch
    {
        ILocalSymbol => CompletionKind.Local,
        IParameterSymbol => CompletionKind.Parameter,
        IMethodSymbol => CompletionKind.Method,
        IPropertySymbol => CompletionKind.Property,
        IEventSymbol => CompletionKind.Event,
        IFieldSymbol { ContainingType.TypeKind: TypeKind.Enum } => CompletionKind.EnumMember,
        IFieldSymbol { IsConst: true } => CompletionKind.Constant,
        IFieldSymbol => CompletionKind.Field,
        ITypeParameterSymbol => CompletionKind.TypeParameter,
        INamespaceSymbol => CompletionKind.Namespace,
        INamedTypeSymbol { TypeKind: TypeKind.Struct } => CompletionKind.Struct,
        INamedTypeSymbol { TypeKind: TypeKind.Interface } => CompletionKind.Interface,
        INamedTypeSymbol { TypeKind: TypeKind.Enum } => CompletionKind.Enum,
        INamedTypeSymbol { TypeKind: TypeKind.Delegate } => CompletionKind.Delegate,
        INamedTypeSymbol => CompletionKind.Class,
        _ => CompletionKind.Field,
    };

    private static int Rank(CompletionKind kind) => kind switch
    {
        CompletionKind.Local or CompletionKind.Parameter => 0,
        CompletionKind.Keyword => 3,
        CompletionKind.Namespace => 4,
        >= CompletionKind.Class => 2,
        _ => 1,
    };

    private static bool IsIdentifierPart(char c) => char.IsLetterOrDigit(c) || c == '_';

    private static bool IsInsideCommentOrText(SyntaxNode root, int position)
    {
        if (position == 0)
        {
            return false;
        }

        var trivia = root.FindTrivia(position - 1);
        if (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
            || trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
        {
            return true;
        }

        var token = root.FindToken(position - 1);
        var insideToken = token.Span.Start < position && position <= token.Span.End;
        return insideToken && (token.IsKind(SyntaxKind.StringLiteralToken)
            || token.IsKind(SyntaxKind.CharacterLiteralToken)
            || token.IsKind(SyntaxKind.InterpolatedStringTextToken)
            || token.IsKind(SyntaxKind.SingleLineRawStringLiteralToken)
            || token.IsKind(SyntaxKind.MultiLineRawStringLiteralToken));
    }
}
