using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;

// Programs share the process-wide Console, so tests that run them must not overlap.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Sharpen.Core.Tests;

internal static class TestSupport
{
    private static readonly Lazy<CompilationFactory> SharedFactory = new(() => new CompilationFactory(new EmbeddedReferenceProvider()));

    private static readonly Lazy<CSharpCompiler> SharedCompiler = new(() => new CSharpCompiler(SharedFactory.Value));

    public static CompilationFactory Factory => SharedFactory.Value;

    public static CSharpCompiler Compiler => SharedCompiler.Value;

    public static CompileResult Compile(string code) => Compiler.Compile([new SourceFile("Program.cs", code)]);

    public static byte[] CompileOrFail(string code)
    {
        var result = Compile(code);
        Assert.True(result.Succeeded, string.Join("\n", result.Diagnostics.Select(d => $"{d.Id} ({d.Line},{d.Column}): {d.Message}")));
        return result.Image!;
    }

    public static async Task<RunState> WaitAsync(RunSession session, int timeoutMilliseconds = 15_000)
    {
        var finished = await Task.WhenAny(session.Completion, Task.Delay(timeoutMilliseconds));
        Assert.True(finished == session.Completion, "The program did not finish in time.");
        return await session.Completion;
    }
}
