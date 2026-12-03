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
/// live error checks and autocomplete fast. Programs that use Sharpen Engine get a template with the engine in it
/// (see <see cref="EngineSource"/>), and projects with NuGet packages one per set of packages, each made once.
/// One instance is shared by the whole app.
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
    private readonly Lazy<CSharpCompilation> _engineTemplate;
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
        _engineTemplate = new Lazy<CSharpCompilation>(
            () => _template.Value.AddSyntaxTrees(Parse(EngineSource.Text, EngineSource.FileName, CancellationToken.None)),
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
        return TemplateFor(packages ?? ResolvedPackages.None, EngineSource.IsUsedBy(sources)).AddSyntaxTrees(trees);
    }

    private CSharpCompilation TemplateFor(ResolvedPackages packages, bool withEngine)
    {
        var template = withEngine ? _engineTemplate : _template;
        if (packages.IsEmpty)
        {
            return template.Value;
        }

        var key = withEngine ? $"engine {packages.Key}" : packages.Key;
        if (_packageTemplates.Count >= MaxPackageTemplates && !_packageTemplates.ContainsKey(key))
        {
            _packageTemplates.Clear();
        }

        return _packageTemplates.GetOrAdd(
            key,
            _ => new Lazy<CSharpCompilation>(
                () => template.Value.AddReferences(packages.CompileAssemblies.Select(path => MetadataReference.CreateFromFile(path))),
                LazyThreadSafetyMode.ExecutionAndPublication)).Value;
    }

    public static SyntaxTree Parse(string text, string path, CancellationToken cancellationToken) =>
        CSharpSyntaxTree.ParseText(SourceText.From(text, Encoding.UTF8), ParseOptions, path, cancellationToken);
}
