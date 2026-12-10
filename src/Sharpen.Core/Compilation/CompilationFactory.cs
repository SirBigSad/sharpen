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
/// live error checks and autocomplete fast. Programs that use Sharpen Engine or Sharpen Maps get a template with them in
/// it (see <see cref="EngineSource"/> and <see cref="MapsSource"/>), and projects with NuGet packages one per set of
/// packages, each made once.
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

    /// <summary>The Main added to a program that's only tests (see <see cref="TestingSource.EntryPointText"/>).</summary>
    private static readonly SyntaxTree TestsOnlyEntryPoint =
        Parse(TestingSource.EntryPointText, TestingSource.EntryPointFileName, CancellationToken.None);

    /// <summary>Templates kept for package sets; beyond this, they're dropped and made again when needed.</summary>
    private const int MaxPackageTemplates = 8;

    private readonly Lazy<CSharpCompilation> _template;
    private readonly ConcurrentDictionary<Extras, Lazy<CSharpCompilation>> _extraTemplates = new();
    private readonly ConcurrentDictionary<string, Lazy<CSharpCompilation>> _packageTemplates = new(StringComparer.Ordinal);

    /// <summary>The optional support sources a program uses.</summary>
    [Flags]
    private enum Extras
    {
        None = 0,
        Engine = 1,
        Maps = 2,
    }

    public CompilationFactory(IReferenceProvider references)
    {
        ArgumentNullException.ThrowIfNull(references);
        _template = new Lazy<CSharpCompilation>(
            () => CSharpCompilation.Create(
                AssemblyName,
                [
                    Parse(SupportSource.Text, SupportSource.FileName, CancellationToken.None),
                    Parse(TestingSource.Text, TestingSource.FileName, CancellationToken.None),
                    Parse(NUnitSource.Text, NUnitSource.FileName, CancellationToken.None),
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
        var extras = (EngineSource.IsUsedBy(sources) ? Extras.Engine : Extras.None) | (MapsSource.IsUsedBy(sources) ? Extras.Maps : Extras.None);
        var compilation = TemplateFor(packages ?? ResolvedPackages.None, extras).AddSyntaxTrees(trees);
        return TestingSource.NeedsEntryPoint(trees) ? compilation.AddSyntaxTrees(TestsOnlyEntryPoint) : compilation;
    }

    private CSharpCompilation TemplateFor(ResolvedPackages packages, Extras extras)
    {
        var template = extras == Extras.None
            ? _template
            : _extraTemplates.GetOrAdd(
                extras,
                _ => new Lazy<CSharpCompilation>(() => _template.Value.AddSyntaxTrees(ExtraTrees(extras)), LazyThreadSafetyMode.ExecutionAndPublication));
        if (packages.IsEmpty)
        {
            return template.Value;
        }

        var key = $"{extras} {packages.Key}";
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

    private static IEnumerable<SyntaxTree> ExtraTrees(Extras extras)
    {
        if (extras.HasFlag(Extras.Engine))
        {
            yield return Parse(EngineSource.Text, EngineSource.FileName, CancellationToken.None);
            yield return Parse(EngineUiSource.Text, EngineUiSource.FileName, CancellationToken.None);
        }

        if (extras.HasFlag(Extras.Maps))
        {
            yield return Parse(MapsSource.Text, MapsSource.FileName, CancellationToken.None);
            yield return Parse(MapsSource.PagesText, MapsSource.PagesFileName, CancellationToken.None);
        }
    }

    public static SyntaxTree Parse(string text, string path, CancellationToken cancellationToken) =>
        CSharpSyntaxTree.ParseText(SourceText.From(text, Encoding.UTF8), ParseOptions, path, cancellationToken);
}
