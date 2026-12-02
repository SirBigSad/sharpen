using System.Collections.Concurrent;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Compilation;

/// <summary>
/// Builds Roslyn compilations from a shared template. The template holds the references and the
/// support sources, and every compilation made from it reuses the template's bound references.
/// Binding ~160 reference assemblies is the slow part of compiling, so this makes repeat compiles,
/// live error checks and autocomplete fast. Projects with NuGet packages get a template of their own, made once per
/// set of packages. One instance is shared by the whole app.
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

    /// <summary>Templates kept for package sets; beyond this, they're dropped and made again when needed.</summary>
    private const int MaxPackageTemplates = 8;

    private readonly Lazy<CSharpCompilation> _template;
    private readonly ConcurrentDictionary<string, Lazy<CSharpCompilation>> _packageTemplates = new(StringComparer.Ordinal);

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

    /// <summary>Parses the sources and adds them to a copy of the template for the packages, if there are any.</summary>
    public CSharpCompilation Create(
        IReadOnlyList<SourceFile> sources,
        ResolvedPackages? packages,
        CancellationToken cancellationToken,
        out IReadOnlyList<SyntaxTree> userTrees)
    {
        ArgumentNullException.ThrowIfNull(sources);
        var trees = sources.Select(s => Parse(s.Text, s.Name, cancellationToken)).ToList();
        userTrees = trees;
        return TemplateFor(packages ?? ResolvedPackages.None).AddSyntaxTrees(trees);
    }

    private CSharpCompilation TemplateFor(ResolvedPackages packages)
    {
        if (packages.IsEmpty)
        {
            return _template.Value;
        }

        if (_packageTemplates.Count >= MaxPackageTemplates && !_packageTemplates.ContainsKey(packages.Key))
        {
            _packageTemplates.Clear();
        }

        return _packageTemplates.GetOrAdd(
            packages.Key,
            _ => new Lazy<CSharpCompilation>(
                () => _template.Value.AddReferences(packages.CompileAssemblies.Select(path => MetadataReference.CreateFromFile(path))),
                LazyThreadSafetyMode.ExecutionAndPublication)).Value;
    }

    public static SyntaxTree Parse(string text, string path, CancellationToken cancellationToken) =>
        CSharpSyntaxTree.ParseText(SourceText.From(text, Encoding.UTF8), ParseOptions, path, cancellationToken);
}
