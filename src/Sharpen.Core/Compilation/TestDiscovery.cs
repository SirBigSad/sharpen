using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Sharpen.Core.Compilation;

/// <summary>
/// One test to run: a [Fact], or one [InlineData] row of a [Theory], with where it's written so the app can go to it.
/// <see cref="TypeName"/> is the class's metadata name, as reflection finds it ("Combat.DamageTests", "Outer+Inner").
/// </summary>
public sealed record TestCase(
    string TypeName,
    string MethodName,
    string DisplayName,
    IReadOnlyList<object?>? Arguments,
    string? SkipReason,
    string FileName,
    int Line);

/// <summary>
/// Finds the learner's tests while compiling, from what the code means rather than by running it: every method with
/// [Fact] or [Theory], and each [InlineData] row's values, read from the attributes as the compiler sees them.
/// </summary>
internal static class TestDiscovery
{
    public static IReadOnlyList<TestCase> Find(CSharpCompilation compilation, IEnumerable<SyntaxTree> userTrees, CancellationToken cancellationToken)
    {
        if (compilation.GetTypeByMetadataName(TestingSource.FactTypeName) is not { } fact)
        {
            return [];
        }

        var inlineData = compilation.GetTypeByMetadataName(TestingSource.InlineDataTypeName);
        var tests = new List<TestCase>();
        foreach (var tree in userTrees)
        {
            var model = compilation.GetSemanticModel(tree);
            var methods = tree.GetRoot(cancellationToken).DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Where(m => m.AttributeLists.Count > 0);
            foreach (var declaration in methods)
            {
                if (model.GetDeclaredSymbol(declaration, cancellationToken) is { ContainingType: { IsGenericType: false, IsAbstract: false } type } method
                    && method.GetAttributes().FirstOrDefault(a => IsOrInherits(a.AttributeClass, fact)) is { } marker)
                {
                    var line = declaration.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                    var test = new TestCase(
                        MetadataName(type),
                        method.Name,
                        Named(marker, "DisplayName") ?? $"{type.Name}.{method.Name}",
                        null,
                        Named(marker, "Skip"),
                        tree.FilePath,
                        line);
                    var rows = method.GetAttributes().Where(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, inlineData)).ToList();
                    tests.AddRange(rows.Count == 0 ? [test] : rows.Select(row => WithArguments(test, row)));
                }
            }
        }

        return tests;
    }

    private static TestCase WithArguments(TestCase test, AttributeData row)
    {
        // [InlineData(1, 2)] reaches the constructor as one params array; [InlineData(null)] as a null array.
        var data = row.ConstructorArguments.FirstOrDefault();
        var values = data is { Kind: TypedConstantKind.Array, IsNull: false } ? data.Values : ImmutableArray<TypedConstant>.Empty;
        IReadOnlyList<object?> arguments = values.IsEmpty && data.IsNull ? [null] : values.Select(Value).ToList();
        var shown = values.IsEmpty && data.IsNull ? "null" : string.Join(", ", values.Select(v => v.ToCSharpString()));
        return test with { Arguments = arguments, DisplayName = $"{test.DisplayName}({shown})" };
    }

    private static object? Value(TypedConstant constant) => constant.Kind switch
    {
        TypedConstantKind.Array => constant.IsNull ? null : constant.Values.Select(Value).ToArray(),
        TypedConstantKind.Type => constant.Value?.ToString(),
        _ => constant.Value,
    };

    private static string? Named(AttributeData attribute, string name) =>
        attribute.NamedArguments.FirstOrDefault(a => a.Key == name).Value.Value as string;

    private static bool IsOrInherits(INamedTypeSymbol? type, INamedTypeSymbol target)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current, target))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The name reflection knows a class by: namespaces joined with dots, nested classes with plus signs.</summary>
    private static string MetadataName(INamedTypeSymbol type)
    {
        var name = type.MetadataName;
        var outermost = type;
        while (outermost.ContainingType is { } outer)
        {
            name = $"{outer.MetadataName}+{name}";
            outermost = outer;
        }

        return outermost.ContainingNamespace is { IsGlobalNamespace: false } ns ? $"{ns.ToDisplayString()}.{name}" : name;
    }
}
