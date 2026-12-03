using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Editing;

/// <summary>A change to one file: replace <see cref="Length"/> characters at <see cref="Start"/> with <see cref="NewText"/>.</summary>
public sealed record TextEdit(string FileName, int Start, int Length, string NewText);

/// <summary>A fix for a compiler error, applied in one tap: a title for its button and the edits it makes.</summary>
public sealed record QuickFix(string Title, IReadOnlyList<TextEdit> Edits);

/// <summary>
/// Quick fixes for the commonest errors: a missing <c>using</c>, a misspelt name, and a method that's called but
/// not written yet.
/// </summary>
public sealed class QuickFixes
{
    private const int MaxFixesOfAKind = 3;

    private readonly CompilationFactory _factory;
    private readonly Lazy<ILookup<string, string>> _namespacesOfTypes;

    public QuickFixes(CompilationFactory factory)
    {
        _factory = factory;
        _namespacesOfTypes = new Lazy<ILookup<string, string>>(IndexTypes, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public IReadOnlyList<QuickFix> For(
        IReadOnlyList<SourceFile> sources,
        CodeDiagnostic diagnostic,
        ResolvedPackages? packages = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sources);
        ArgumentNullException.ThrowIfNull(diagnostic);

        var compilation = _factory.Create(sources, packages, cancellationToken, out var userTrees);
        if (!diagnostic.HasLocation || userTrees.FirstOrDefault(t => t.FilePath == diagnostic.FileName) is not { } tree)
        {
            return [];
        }

        var model = compilation.GetSemanticModel(tree);
        var error = model.GetDiagnostics(cancellationToken: cancellationToken).FirstOrDefault(d =>
            d.Id == diagnostic.Id && d.Location.GetLineSpan() is var span
            && span.StartLinePosition.Line + 1 == diagnostic.Line && span.StartLinePosition.Character + 1 == diagnostic.Column);
        var node = error is null ? null : tree.GetRoot(cancellationToken).FindNode(error.Location.SourceSpan, getInnermostNodeForTie: true);
        var name = node switch
        {
            SimpleNameSyntax simple => simple,
            MemberAccessExpressionSyntax access => access.Name,
            _ => null,
        };
        if (error is null || name is null)
        {
            return [];
        }

        var context = new Context(model, name, tree.FilePath);
        return error.Id switch
        {
            "CS0246" => [.. MissingUsings(context), .. Respellings(context)],
            "CS0103" => [.. MissingUsings(context), .. Respellings(context), .. NewMethods(context)],
            "CS0117" or "CS1061" => [.. Respellings(context), .. NewMethods(context)],
            _ => [],
        };
    }

    // ----- Add a using -----

    private IEnumerable<QuickFix> MissingUsings(Context context)
    {
        var root = (CompilationUnitSyntax)context.Model.SyntaxTree.GetRoot();
        var imported = root.Usings.Select(u => u.Name?.ToString()).ToHashSet(StringComparer.Ordinal);
        var at = root.Usings.LastOrDefault()?.FullSpan.End ?? 0;
        return _namespacesOfTypes.Value[context.Name.Identifier.ValueText]
            .Where(ns => !imported.Contains(ns))
            .OrderBy(ns => ns.StartsWith("System", StringComparison.Ordinal) ? 0 : 1)
            .ThenBy(ns => ns.Length)
            .Take(MaxFixesOfAKind)
            .Select(ns => new QuickFix($"Add using {ns};", [new TextEdit(context.FileName, at, 0, $"using {ns};\n")]));
    }

    // Every public type in .NET, Sharpen UI and Sharpen Engine, by name, with the namespaces it's in. Made once.
    private ILookup<string, string> IndexTypes()
    {
        var everything = _factory.Create([new SourceFile("Index.cs", "using Sharpen.Engine;")], packages: null, CancellationToken.None, out _);
        var found = new List<(string Name, string Namespace)>();
        var namespaces = new Stack<INamespaceSymbol>([everything.GlobalNamespace]);
        while (namespaces.TryPop(out var current))
        {
            foreach (var member in current.GetMembers())
            {
                if (member is INamespaceSymbol inner)
                {
                    namespaces.Push(inner);
                }
                else if (member is INamedTypeSymbol { DeclaredAccessibility: Accessibility.Public } type && !current.IsGlobalNamespace)
                {
                    found.Add((type.Name, current.ToDisplayString()));
                }
            }
        }

        return found.Distinct().ToLookup(entry => entry.Name, entry => entry.Namespace, StringComparer.Ordinal);
    }

    // ----- Fix the spelling -----

    private static IEnumerable<QuickFix> Respellings(Context context)
    {
        var typed = context.Name.Identifier.ValueText;
        var limit = Math.Max(1, typed.Length / 3);
        return NamesInReach(context)
            .Where(candidate => candidate != typed)
            .Select(candidate => (Name: candidate, Distance: Distance(typed, candidate)))
            .Where(c => c.Distance <= limit || string.Equals(c.Name, typed, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.Distance)
            .ThenBy(c => c.Name, StringComparer.Ordinal)
            .Take(MaxFixesOfAKind)
            .Select(c => new QuickFix(
                $"Change to {c.Name}",
                [new TextEdit(context.FileName, context.Name.Identifier.SpanStart, context.Name.Identifier.Span.Length, c.Name)]));
    }

    // The names that could go where the misspelt one is: members after a dot, or anything in scope.
    private static IEnumerable<string> NamesInReach(Context context)
    {
        var model = context.Model;
        var position = context.Name.SpanStart;
        IEnumerable<ISymbol> symbols = context.Name.Parent is MemberAccessExpressionSyntax access && access.Name == context.Name
            ? model.GetSymbolInfo(access.Expression).Symbol is INamedTypeSymbol type
                ? model.LookupStaticMembers(position, type)
                : model.GetTypeInfo(access.Expression).Type is { TypeKind: not TypeKind.Error } receiver
                    ? model.LookupSymbols(position, receiver, includeReducedExtensionMethods: true)
                    : []
            : model.LookupSymbols(position);
        return symbols
            .Where(s => s.CanBeReferencedByName && !s.Name.StartsWith("__", StringComparison.Ordinal))
            .Select(s => s.Name)
            .Distinct(StringComparer.Ordinal);
    }

    private static int Distance(string a, string b)
    {
        var previous = new int[b.Length + 1];
        var current = new int[b.Length + 1];
        for (var j = 0; j <= b.Length; j++)
        {
            previous[j] = j;
        }

        for (var i = 1; i <= a.Length; i++)
        {
            current[0] = i;
            for (var j = 1; j <= b.Length; j++)
            {
                var substitution = previous[j - 1] + (char.ToLowerInvariant(a[i - 1]) == char.ToLowerInvariant(b[j - 1]) ? 0 : 1);
                current[j] = Math.Min(Math.Min(previous[j] + 1, current[j - 1] + 1), substitution);
            }

            (previous, current) = (current, previous);
        }

        return previous[b.Length];
    }

    // ----- Create the method -----

    private static IEnumerable<QuickFix> NewMethods(Context context)
    {
        var call = context.Name.Parent is MemberAccessExpressionSyntax access && access.Name == context.Name ? access.Parent : context.Name.Parent;
        if (call is not InvocationExpressionSyntax invocation)
        {
            return [];
        }

        var signature = Signature(context, invocation);
        if (context.Name.Parent is MemberAccessExpressionSyntax member)
        {
            // hero.Heal(5) or Hero.Create(), where Hero is one of the learner's classes: the method goes in that class.
            var onType = context.Model.GetSymbolInfo(member.Expression).Symbol is INamedTypeSymbol;
            return context.Model.GetTypeInfo(member.Expression).Type?.DeclaringSyntaxReferences
                    .Select(r => r.GetSyntax())
                    .OfType<TypeDeclarationSyntax>()
                    .FirstOrDefault(declaration => !SupportSource.IsSupportFile(declaration.SyntaxTree.FilePath)) is { } owner
                ? [InClass(context, owner, onType ? $"public static {signature}" : $"public {signature}")]
                : [];
        }

        var enclosing = invocation.FirstAncestorOrSelf<MemberDeclarationSyntax>();
        return enclosing switch
        {
            GlobalStatementSyntax => [AfterTopLevelStatements(context, signature)],
            { Parent: TypeDeclarationSyntax } => [AfterMember(context, enclosing, IsStatic(enclosing) ? $"private static {signature}" : $"private {signature}")],
            _ => [],
        };
    }

    private static bool IsStatic(MemberDeclarationSyntax member) => member.Modifiers.Any(SyntaxKind.StaticKeyword);

    // "int Heal(int amount)": the return type from how the result is used, the parameters from the arguments.
    private static string Signature(Context context, InvocationExpressionSyntax invocation)
    {
        var model = context.Model;
        var usedNames = new HashSet<string>(StringComparer.Ordinal);
        var parameters = invocation.ArgumentList.Arguments.Select((argument, index) =>
        {
            var type = model.GetTypeInfo(argument.Expression).Type is { TypeKind: not TypeKind.Error } known
                ? known.ToMinimalDisplayString(model, invocation.SpanStart)
                : "object";
            return $"{type} {UniqueName(ParameterName(argument.Expression, index), usedNames)}";
        });
        return $"{ReturnType(model, invocation)} {context.Name.Identifier.ValueText}({string.Join(", ", parameters)})";
    }

    private static string ReturnType(SemanticModel model, InvocationExpressionSyntax invocation)
    {
        switch (invocation.Parent)
        {
            case ExpressionStatementSyntax:
                return "void";
            case EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Type.IsVar: false } declaration } }:
                return declaration.Type.ToString();
            case IfStatementSyntax or WhileStatementSyntax or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.LogicalNotExpression }:
                return "bool";
            case BinaryExpressionSyntax binary when binary.IsKind(SyntaxKind.LogicalAndExpression) || binary.IsKind(SyntaxKind.LogicalOrExpression):
                return "bool";
        }

        return model.GetTypeInfo(invocation).ConvertedType is { TypeKind: not TypeKind.Error, SpecialType: not SpecialType.System_Object } target
            ? target.ToMinimalDisplayString(model, invocation.SpanStart)
            : "object";
    }

    private static string ParameterName(ExpressionSyntax argument, int index)
    {
        var name = argument switch
        {
            IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
            MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
            _ => index == 0 ? "value" : $"value{index + 1}",
        };
        return char.ToLowerInvariant(name[0]) + name[1..];
    }

    private static string UniqueName(string name, HashSet<string> used)
    {
        var unique = name;
        for (var n = 2; !used.Add(unique); n++)
        {
            unique = $"{name}{n}";
        }

        return unique;
    }

    // At the end of the class, on the lines before its closing brace.
    private static QuickFix InClass(Context context, TypeDeclarationSyntax owner, string signature)
    {
        var indent = Indentation(owner) + "    ";
        var method = $"\n{indent}{signature}\n{indent}{{\n{indent}    throw new NotImplementedException();\n{indent}}}\n";
        return Creating(context, new TextEdit(owner.SyntaxTree.FilePath, owner.CloseBraceToken.FullSpan.Start, 0, method));
    }

    private static QuickFix AfterMember(Context context, MemberDeclarationSyntax member, string signature)
    {
        var indent = Indentation(member);
        var method = $"\n\n{indent}{signature}\n{indent}{{\n{indent}    throw new NotImplementedException();\n{indent}}}";
        return Creating(context, new TextEdit(context.FileName, member.Span.End, 0, method));
    }

    // Top-level code: a local function after the last statement, before any classes.
    private static QuickFix AfterTopLevelStatements(Context context, string signature)
    {
        var root = (CompilationUnitSyntax)context.Model.SyntaxTree.GetRoot();
        var last = root.Members.OfType<GlobalStatementSyntax>().Last();
        var method = $"\n\n{signature}\n{{\n    throw new NotImplementedException();\n}}";
        return Creating(context, new TextEdit(context.FileName, last.Span.End, 0, method));
    }

    private static QuickFix Creating(Context context, TextEdit edit) => new($"Create method {context.Name.Identifier.ValueText}", [edit]);

    private static string Indentation(SyntaxNode node) =>
        string.Concat(node.GetLeadingTrivia().Reverse().TakeWhile(t => t.IsKind(SyntaxKind.WhitespaceTrivia)).Select(t => t.ToString()));

    private sealed record Context(SemanticModel Model, SimpleNameSyntax Name, string FileName);
}
