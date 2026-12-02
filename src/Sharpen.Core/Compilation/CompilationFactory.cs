using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace Sharpen.Core.Compilation;

/// <summary>
/// Builds Roslyn compilations from a shared template. The template holds the references and the
/// support sources, and every compilation made from it reuses the template's bound references.
/// Binding ~160 reference assemblies is the slow part of compiling, so this makes repeat compiles,
/// live error checks and autocomplete fast. One instance is shared by the whole app.
/// </summary>
public sealed class CompilationFactory
{
    /// <summary>Every program uses the same name so compilations can share bound references.</summary>
    public const string AssemblyName = "SharpenProgram";

    public static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Latest);

    private static readonly CSharpCompilationOptions CompilationOptions =
        new CSharpCompilationOptions(OutputKind.ConsoleApplication)
            .WithNullableContextOptions(NullableContextOptions.Enable)
            .WithOptimizationLevel(OptimizationLevel.Debug)
            .WithAllowUnsafe(true)
            .WithConcurrentBuild(false);

    private readonly Lazy<CSharpCompilation> _template;

    public CompilationFactory(IReferenceProvider references)
    {
        ArgumentNullException.ThrowIfNull(references);
        _template = new Lazy<CSharpCompilation>(
            () => CSharpCompilation.Create(
                AssemblyName,
                [
                    Parse(SupportSource.Text, SupportSource.FileName, CancellationToken.None),
                    Parse(TestingSource.Text, TestingSource.FileName, CancellationToken.None),
                    Parse(PagesSource.Text, PagesSource.FileName, CancellationToken.None),
                ],
                references.GetReferences(),
                CompilationOptions),
            LazyThreadSafetyMode.ExecutionAndPublication);
    }

    /// <summary>Parses the sources and adds them to a copy of the template.</summary>
    public CSharpCompilation Create(IReadOnlyList<SourceFile> sources, CancellationToken cancellationToken, out IReadOnlyList<SyntaxTree> userTrees)
    {
        ArgumentNullException.ThrowIfNull(sources);
        var trees = sources.Select(s => Parse(s.Text, s.Name, cancellationToken)).ToList();
        userTrees = trees;
        return _template.Value.AddSyntaxTrees(trees);
    }

    public static SyntaxTree Parse(string text, string path, CancellationToken cancellationToken) =>
        CSharpSyntaxTree.ParseText(SourceText.From(text, Encoding.UTF8), ParseOptions, path, cancellationToken);
}
