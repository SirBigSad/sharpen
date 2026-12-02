using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;
using Sharpen.Core.Learning;
using Sharpen.Core.Packages;

// Programs share the process-wide Console, so tests that run them must not overlap.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Sharpen.Core.Tests;

internal static class TestSupport
{
    private static readonly Lazy<CompilationFactory> SharedFactory = new(() => new CompilationFactory(new EmbeddedReferenceProvider()));

    private static readonly Lazy<CSharpCompiler> SharedCompiler = new(() => new CSharpCompiler(SharedFactory.Value));

    // Lessons that use packages download them from nuget.org once per test run, into a folder of their own.
    private static readonly Lazy<PackageRestorer> SharedRestorer = new(() => new PackageRestorer(
        new NuGetFeed(new HttpClient()),
        new PackageCache(Path.Combine(Path.GetTempPath(), "sharpen-test-packages-" + Environment.ProcessId), RuntimeIds.Current),
        new FrameworkAssemblies(new EmbeddedReferenceProvider()),
        RuntimeIds.Current));

    public static CompilationFactory Factory => SharedFactory.Value;

    public static CSharpCompiler Compiler => SharedCompiler.Value;

    public static PackageRestorer Restorer => SharedRestorer.Value;

    public static ExerciseChecker Checker() => new(Compiler, new ProgramRunner(), Restorer);

    public static CompileResult Compile(string code) => Compiler.Compile([new SourceFile("Program.cs", code)]);

    public static byte[] CompileOrFail(string code)
    {
        var result = Compile(code);
        Assert.True(result.Succeeded, string.Join("\n", result.Diagnostics.Select(d => $"{d.Id} ({d.Line},{d.Column}): {d.Message}")));
        return result.Image!;
    }

    /// <summary>
    /// Deletes a test's temporary folder. On Windows, files a process just used can stay locked for a moment after it
    /// exits, so it tries a few times, and leaves the folder for the system to clear if it still can't.
    /// </summary>
    public static void DeleteFolder(string path)
    {
        for (var attempt = 1; Directory.Exists(path); attempt++)
        {
            try
            {
                Directory.Delete(path, recursive: true);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                if (attempt == 10)
                {
                    return;
                }

                Thread.Sleep(200);
            }
        }
    }

    public static async Task<RunState> WaitAsync(RunSession session, int timeoutMilliseconds = 15_000)
    {
        var finished = await Task.WhenAny(session.Completion, Task.Delay(timeoutMilliseconds));
        Assert.True(finished == session.Completion, "The program did not finish in time.");
        return await session.Completion;
    }
}
