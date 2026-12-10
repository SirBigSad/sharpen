using System.Diagnostics;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Sharpen.Core.Packages;
using RoslynSeverity = Microsoft.CodeAnalysis.DiagnosticSeverity;

namespace Sharpen.Core.Compilation;

public interface ICSharpCompiler
{
    /// <summary>Compiles the files, with any packages they use, into a runnable console program. Safe to call from any thread.</summary>
    CompileResult Compile(IReadOnlyList<SourceFile> sources, ResolvedPackages? packages = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Compiles the files into a program the debugger can stop and step through, with its <see cref="CompileResult.DebugPoints"/>.
    /// If that can't be done, it's the program as <see cref="Compile"/> makes it, with no points, so it still runs.
    /// </summary>
    CompileResult CompileForDebugging(IReadOnlyList<SourceFile> sources, ResolvedPackages? packages = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Compiles the files into a program that runs on its own, outside Sharpen, in a real console: no stop guard, and
    /// System.Console left as it is. The assembly gets the given name, as its .dll and .exe will.
    /// </summary>
    CompileResult CompileStandalone(IReadOnlyList<SourceFile> sources, string assemblyName, ResolvedPackages? packages = null, CancellationToken cancellationToken = default);

    /// <summary>Checks the files for errors and warnings without producing a program. Used while typing.</summary>
    IReadOnlyList<CodeDiagnostic> Analyze(IReadOnlyList<SourceFile> sources, ResolvedPackages? packages = null, CancellationToken cancellationToken = default);

    /// <summary>Loads the compiler and references so the first real compile is fast.</summary>
    void WarmUp();
}

/// <summary>Compiles learner code with Roslyn, the same compiler Visual Studio uses.</summary>
public sealed class CSharpCompiler(CompilationFactory factory) : ICSharpCompiler
{
    public CompileResult Compile(IReadOnlyList<SourceFile> sources, ResolvedPackages? packages = null, CancellationToken cancellationToken = default) =>
        Build(sources, packages, Instrument, withLines: false, cancellationToken);

    public CompileResult CompileForDebugging(IReadOnlyList<SourceFile> sources, ResolvedPackages? packages = null, CancellationToken cancellationToken = default)
    {
        var points = new List<DebugPoint>();
        var result = Build(
            sources,
            packages,
            (compilation, userTrees) => InstrumentForDebugging(compilation, userTrees, points, cancellationToken),
            withLines: true,
            cancellationToken);
        return result.WithDebugPoints(points);
    }

    public CompileResult CompileStandalone(
        IReadOnlyList<SourceFile> sources,
        string assemblyName,
        ResolvedPackages? packages = null,
        CancellationToken cancellationToken = default) =>
        Build(sources, packages, (compilation, _) => compilation.WithAssemblyName(assemblyName), withLines: false, cancellationToken);

    /// <summary>
    /// Compiles, reports problems, and if there are no errors emits the program as <paramref name="prepare"/> makes it,
    /// with the lines its instructions came from when <paramref name="withLines"/> asks for them.
    /// </summary>
    private CompileResult Build(
        IReadOnlyList<SourceFile> sources,
        ResolvedPackages? packages,
        Func<CSharpCompilation, IEnumerable<SyntaxTree>, CSharpCompilation> prepare,
        bool withLines,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        var compilation = factory.Create(sources, packages, cancellationToken, out var userTrees);

        var diagnostics = Map(compilation.GetDiagnostics(cancellationToken));
        if (diagnostics.Any(d => d.Severity == IssueSeverity.Error))
        {
            return CompileResult.Failure(diagnostics, stopwatch.Elapsed);
        }

        using var peStream = new MemoryStream();
        using var pdbStream = withLines ? new MemoryStream() : null;
        var emit = prepare(compilation, userTrees).Emit(
            peStream,
            pdbStream,
            options: withLines ? new EmitOptions(debugInformationFormat: DebugInformationFormat.PortablePdb) : null,
            cancellationToken: cancellationToken);
        if (!emit.Success)
        {
            var emitDiagnostics = Map(emit.Diagnostics);
            return CompileResult.Failure(emitDiagnostics.Count > 0 ? emitDiagnostics : diagnostics, stopwatch.Elapsed);
        }

        var tests = TestDiscovery.Find(compilation, userTrees, cancellationToken);
        var lines = pdbStream is null ? DebugLines.None : DebugLines.Read(Rewound(pdbStream));
        return CompileResult.Success(peStream.ToArray(), diagnostics, stopwatch.Elapsed, tests, lines);
    }

    public IReadOnlyList<CodeDiagnostic> Analyze(IReadOnlyList<SourceFile> sources, ResolvedPackages? packages = null, CancellationToken cancellationToken = default) =>
        Map(factory.Create(sources, packages, cancellationToken, out _).GetDiagnostics(cancellationToken));

    public void WarmUp() =>
        Compile([new SourceFile("WarmUp.cs", "System.Console.WriteLine(\"ready\");")]);

    private static MemoryStream Rewound(MemoryStream stream)
    {
        stream.Position = 0;
        return stream;
    }

    /// <summary>The copy that runs: Console pointed at Sharpen's console, and every loop able to stop.</summary>
    private static CSharpCompilation Instrument(CSharpCompilation compilation, IEnumerable<SyntaxTree> userTrees)
    {
        var original = compilation;
        var loopGuard = new LoopGuardRewriter();
        foreach (var tree in userTrees)
        {
            var root = tree.GetRoot();
            var redirected = new ConsoleRedirectRewriter(original.GetSemanticModel(tree)).Visit(root)!;
            var rewritten = loopGuard.Visit(redirected)!;
            if (!ReferenceEquals(rewritten, root))
            {
                compilation = compilation.ReplaceSyntaxTree(tree, tree.WithRootAndOptions(rewritten, tree.Options));
            }
        }

        return compilation;
    }

    /// <summary>
    /// The copy that runs under the debugger: a stop before every statement, built without optimisations so every
    /// call stays a call and stepping goes where the code says. Should the stops ever break the code, which would be
    /// a bug in Sharpen, it's the ordinary copy without them.
    /// </summary>
    private static CSharpCompilation InstrumentForDebugging(
        CSharpCompilation compilation,
        IEnumerable<SyntaxTree> userTrees,
        List<DebugPoint> points,
        CancellationToken cancellationToken)
    {
        var debugging = compilation
            .WithOptions(compilation.Options.WithOptimizationLevel(OptimizationLevel.Debug))
            .AddSyntaxTrees(CompilationFactory.Parse(DebugSource.Text, DebugSource.FileName, cancellationToken));
        var stopping = new List<SyntaxTree>();
        foreach (var tree in userTrees)
        {
            var root = new DebugRewriter(compilation.GetSemanticModel(tree), points).Visit(tree.GetRoot(cancellationToken))!;
            var rewritten = tree.WithRootAndOptions(root, tree.Options);
            debugging = debugging.ReplaceSyntaxTree(tree, rewritten);
            stopping.Add(rewritten);
        }

        if (debugging.GetDiagnostics(cancellationToken).Any(d => d.Severity == RoslynSeverity.Error))
        {
            points.Clear();
            return Instrument(compilation, userTrees);
        }

        return Instrument(debugging, stopping);
    }

    private static List<CodeDiagnostic> Map(IEnumerable<Diagnostic> diagnostics) =>
        diagnostics
            .Where(d => d.Severity != RoslynSeverity.Hidden && !IsFromSupportSource(d))
            .Select(ToCodeDiagnostic)
            .OrderByDescending(d => d.Severity)
            .ThenBy(d => d.FileName, StringComparer.Ordinal)
            .ThenBy(d => d.Line)
            .ThenBy(d => d.Column)
            .ToList();

    private static bool IsFromSupportSource(Diagnostic diagnostic) =>
        diagnostic.Location.IsInSource &&
        SupportSource.IsSupportFile(diagnostic.Location.SourceTree?.FilePath);

    private static CodeDiagnostic ToCodeDiagnostic(Diagnostic diagnostic)
    {
        var severity = diagnostic.Severity switch
        {
            RoslynSeverity.Error => IssueSeverity.Error,
            RoslynSeverity.Warning => IssueSeverity.Warning,
            _ => IssueSeverity.Info,
        };
        var message = diagnostic.GetMessage(CultureInfo.InvariantCulture);

        if (!diagnostic.Location.IsInSource)
        {
            return new CodeDiagnostic(diagnostic.Id, severity, message, string.Empty, 0, 0);
        }

        var span = diagnostic.Location.GetLineSpan();
        return new CodeDiagnostic(
            diagnostic.Id,
            severity,
            message,
            span.Path,
            span.StartLinePosition.Line + 1,
            span.StartLinePosition.Character + 1);
    }
}
