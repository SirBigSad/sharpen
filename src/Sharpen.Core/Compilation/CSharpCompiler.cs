using System.Diagnostics;
using System.Globalization;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RoslynSeverity = Microsoft.CodeAnalysis.DiagnosticSeverity;

namespace Sharpen.Core.Compilation;

public interface ICSharpCompiler
{
    /// <summary>Compiles the files into a console program. Safe to call from any thread.</summary>
    CompileResult Compile(IReadOnlyList<SourceFile> sources, CancellationToken cancellationToken = default);

    /// <summary>Loads the compiler and references so the first real compile is fast.</summary>
    void WarmUp();
}

/// <summary>Compiles learner code with Roslyn, the same compiler Visual Studio uses.</summary>
public sealed class CSharpCompiler(IReferenceProvider references) : ICSharpCompiler
{
    private static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Latest);

    private static readonly CSharpCompilationOptions CompilationOptions =
        new CSharpCompilationOptions(OutputKind.ConsoleApplication)
            .WithNullableContextOptions(NullableContextOptions.Enable)
            .WithOptimizationLevel(OptimizationLevel.Debug)
            .WithAllowUnsafe(true)
            .WithConcurrentBuild(false);

    public CompileResult Compile(IReadOnlyList<SourceFile> sources, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sources);

        var stopwatch = Stopwatch.StartNew();
        var userTrees = sources.Select(s => Parse(s.Text, s.Name, cancellationToken)).ToList();
        var supportTree = Parse(SupportSource.Text, SupportSource.FileName, cancellationToken);

        var compilation = CSharpCompilation.Create(
            assemblyName: $"SharpenProgram_{Guid.NewGuid():N}",
            syntaxTrees: [.. userTrees, supportTree],
            references: references.GetReferences(),
            options: CompilationOptions);

        var diagnostics = Map(compilation.GetDiagnostics(cancellationToken));
        if (diagnostics.Any(d => d.Severity == IssueSeverity.Error))
        {
            return CompileResult.Failure(diagnostics, stopwatch.Elapsed);
        }

        using var peStream = new MemoryStream();
        var emit = Instrument(compilation, userTrees).Emit(peStream, cancellationToken: cancellationToken);
        if (!emit.Success)
        {
            var emitDiagnostics = Map(emit.Diagnostics);
            return CompileResult.Failure(emitDiagnostics.Count > 0 ? emitDiagnostics : diagnostics, stopwatch.Elapsed);
        }

        return CompileResult.Success(peStream.ToArray(), diagnostics, stopwatch.Elapsed);
    }

    public void WarmUp() =>
        Compile([new SourceFile("WarmUp.cs", "System.Console.WriteLine(\"ready\");")]);

    private static SyntaxTree Parse(string text, string path, CancellationToken cancellationToken) =>
        CSharpSyntaxTree.ParseText(SourceText.From(text, Encoding.UTF8), ParseOptions, path, cancellationToken);

    private static CSharpCompilation Instrument(CSharpCompilation compilation, IEnumerable<SyntaxTree> userTrees)
    {
        var rewriter = new LoopGuardRewriter();
        foreach (var tree in userTrees)
        {
            var root = tree.GetRoot();
            var rewritten = rewriter.Visit(root)!;
            if (!ReferenceEquals(rewritten, root))
            {
                compilation = compilation.ReplaceSyntaxTree(tree, tree.WithRootAndOptions(rewritten, tree.Options));
            }
        }

        return compilation;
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
        diagnostic.Location.SourceTree?.FilePath == SupportSource.FileName;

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
