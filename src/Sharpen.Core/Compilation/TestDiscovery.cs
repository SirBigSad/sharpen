using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Sharpen.Core.Compilation;

/// <summary>Which library a test is written with, which decides how its class's objects are made (see TestHarness).</summary>
public enum TestLibrary
{
    /// <summary>xUnit: a new object of the class for every test.</summary>
    XUnit,

    /// <summary>NUnit, as Unity's tests use it: one object of the class for all its tests, with [SetUp] before each.</summary>
    NUnit,
}

/// <summary>
/// One test to run: a [Fact], an [InlineData] row of a [Theory], an NUnit [Test] or [UnityTest], or one [TestCase] row,
/// with where it's written so the app can go to it. <see cref="TypeName"/> is the class's metadata name, as reflection
/// finds it ("Combat.DamageTests", "Outer+Inner").
/// </summary>
public sealed record TestCase(
    string TypeName,
    string MethodName,
    string DisplayName,
    IReadOnlyList<object?>? Arguments,
    string? SkipReason,
    string FileName,
    int Line,
    TestLibrary Library = TestLibrary.XUnit);

/// <summary>
/// Finds the learner's tests while compiling, from what the code means rather than by running it: every method with
/// [Fact] or [Theory] and each [InlineData] row's values, and every method with NUnit's [Test], [TestCase] or
/// [UnityTest], read from the attributes as the compiler sees them.
/// </summary>
internal static class TestDiscovery
{
    public static IReadOnlyList<TestCase> Find(CSharpCompilation compilation, IEnumerable<SyntaxTree> userTrees, CancellationToken cancellationToken)
    {
        var markers = new Markers(compilation);
        if (!markers.Any)
        {
            return [];
        }

        var tests = new List<TestCase>();
        foreach (var tree in userTrees)
        {
            var model = compilation.GetSemanticModel(tree);
            var methods = tree.GetRoot(cancellationToken).DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Where(m => m.AttributeLists.Count > 0);
            foreach (var declaration in methods)
            {
                if (model.GetDeclaredSymbol(declaration, cancellationToken) is { ContainingType: { IsGenericType: false, IsAbstract: false } type } method)
                {
                    var line = declaration.Identifier.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                    var test = new TestCase(MetadataName(type), method.Name, $"{type.Name}.{method.Name}", null, null, tree.FilePath, line);
                    tests.AddRange(XUnitTests(method, test, markers));
                    tests.AddRange(NUnitTests(method, type, test with { Library = TestLibrary.NUnit }, markers));
                }
            }
        }

        return tests;
    }

    private static IEnumerable<TestCase> XUnitTests(IMethodSymbol method, TestCase test, Markers markers)
    {
        if (markers.Fact is not { } fact || method.GetAttributes().FirstOrDefault(a => IsOrInherits(a.AttributeClass, fact)) is not { } marker)
        {
            return [];
        }

        test = test with { DisplayName = Named(marker, "DisplayName") ?? test.DisplayName, SkipReason = Named(marker, "Skip") };
        var rows = Rows(method, markers.InlineData);
        return rows.Count == 0 ? [test] : rows.Select(row => WithArguments(test, row));
    }

    /// <summary>A [Test] or [UnityTest] runs once; a method with [TestCase] rows runs once for each, with or without [Test].</summary>
    private static IEnumerable<TestCase> NUnitTests(IMethodSymbol method, INamedTypeSymbol type, TestCase test, Markers markers)
    {
        var rows = Rows(method, markers.TestCase);
        if (rows.Count == 0 && !method.GetAttributes().Any(a => Is(a.AttributeClass, markers.Test) || Is(a.AttributeClass, markers.UnityTest)))
        {
            return [];
        }

        var ignore = method.GetAttributes().Concat(type.GetAttributes()).FirstOrDefault(a => Is(a.AttributeClass, markers.Ignore));
        test = test with { SkipReason = ignore?.ConstructorArguments.FirstOrDefault().Value as string };
        return rows.Count == 0 ? [test] : rows.Select(row => WithArguments(test, row));
    }

    private static List<AttributeData> Rows(IMethodSymbol method, INamedTypeSymbol? rowAttribute) =>
        rowAttribute is null ? [] : method.GetAttributes().Where(a => Is(a.AttributeClass, rowAttribute)).ToList();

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

    private static bool Is(INamedTypeSymbol? type, INamedTypeSymbol? target) =>
        target is not null && SymbolEqualityComparer.Default.Equals(type, target);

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

    /// <summary>The test attributes this program can use: xUnit's always, NUnit's always, [UnityTest] with Sharpen Engine.</summary>
    private sealed class Markers(CSharpCompilation compilation)
    {
        public INamedTypeSymbol? Fact { get; } = compilation.GetTypeByMetadataName(TestingSource.FactTypeName);

        public INamedTypeSymbol? InlineData { get; } = compilation.GetTypeByMetadataName(TestingSource.InlineDataTypeName);

        public INamedTypeSymbol? Test { get; } = compilation.GetTypeByMetadataName(NUnitSource.TestTypeName);

        public INamedTypeSymbol? TestCase { get; } = compilation.GetTypeByMetadataName(NUnitSource.TestCaseTypeName);

        public INamedTypeSymbol? Ignore { get; } = compilation.GetTypeByMetadataName(NUnitSource.IgnoreTypeName);

        public INamedTypeSymbol? UnityTest { get; } = compilation.GetTypeByMetadataName(EngineSource.UnityTestTypeName);

        public bool Any => Fact is not null || Test is not null;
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
