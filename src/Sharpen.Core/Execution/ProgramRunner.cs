using System.Globalization;
using System.Reflection;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Execution;

/// <summary>How a program should be run.</summary>
public sealed record RunOptions
{
    /// <summary>
    /// Lines to feed to <c>Console.ReadLine()</c> before asking the user. When the program asks for a key press
    /// instead (<c>Console.ReadKey()</c>), a line is one key: a character like "w" or a name like "UpArrow".
    /// </summary>
    public IReadOnlyList<string> Input { get; init; } = [];

    /// <summary>When false, reading past <see cref="Input"/> returns end-of-input instead of waiting.</summary>
    public bool Interactive { get; init; } = true;

    /// <summary>Stops the program automatically after this long. <see langword="null"/> means no limit.</summary>
    public TimeSpan? Timeout { get; init; }

    /// <summary>
    /// The program's current directory, where <c>File.WriteAllText("save.json", …)</c> lands. <see langword="null"/>
    /// gives it a new, empty folder that's deleted when it finishes.
    /// </summary>
    public string? WorkingDirectory { get; init; }

    /// <summary>
    /// Files put in <see cref="WorkingDirectory"/> before the program starts, such as the game data a project
    /// includes: paths relative to it (like "Data/items.json"), and their text.
    /// </summary>
    public IReadOnlyDictionary<string, string> Files { get; init; } = new Dictionary<string, string>();

    /// <summary>Tests to run instead of the program, as a compile found them. <see langword="null"/> runs the program.</summary>
    public IReadOnlyList<TestCase>? Tests { get; init; }

    /// <summary>The console's size in characters, as <c>Console.WindowWidth</c> and <c>WindowHeight</c> report it.</summary>
    public (int Width, int Height) WindowSize { get; init; } = (80, 25);

    /// <summary>The packages the program was compiled with, which it loads as it runs.</summary>
    public ResolvedPackages Packages { get; init; } = ResolvedPackages.None;

    /// <summary>The debugger, for a program compiled with <see cref="ICSharpCompiler.CompileForDebugging"/>. Null runs it straight through.</summary>
    public DebugSession? Debugger { get; init; }

    public static RunOptions InteractiveRun { get; } = new();

    /// <summary>For automatic checks: preset input, no waiting, and a time limit.</summary>
    public static RunOptions Check(IReadOnlyList<string> input) =>
        new() { Input = input, Interactive = false, Timeout = TimeSpan.FromSeconds(10) };
}

public interface IProgramRunner
{
    /// <summary>True while a program is running. Only one program runs at a time.</summary>
    bool IsBusy { get; }

    /// <summary>Starts a compiled program on its own thread and returns at once.</summary>
    /// <exception cref="InvalidOperationException">Another program is still running.</exception>
    RunSession Start(byte[] image, RunOptions? options = null);
}

/// <summary>
/// Runs compiled programs inside the app. The console is process-wide, so programs run one at a time,
/// each on a dedicated thread with a large stack (recursion lessons need room) and the console
/// redirected into its <see cref="RunSession"/>.
/// </summary>
public sealed class ProgramRunner : IProgramRunner
{
    private const int ProgramStackSize = 16 * 1024 * 1024;

    private static readonly CultureInfo ProgramCulture = CreateProgramCulture();

    private readonly object _gate = new();
    private RunSession? _active;

    public bool IsBusy
    {
        get { lock (_gate) { return _active is { IsRunning: true }; } }
    }

    public RunSession Start(byte[] image, RunOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(image);
        options ??= RunOptions.InteractiveRun;

        var session = new RunSession(options);
        lock (_gate)
        {
            if (_active is { IsRunning: true })
            {
                throw new InvalidOperationException("Another program is still running. Stop it first.");
            }

            _active = session;
        }

        var thread = new Thread(() => Execute(image, options, session), ProgramStackSize)
        {
            IsBackground = true,
            Name = "Sharpen program",
            CurrentCulture = ProgramCulture,
            CurrentUICulture = ProgramCulture,
        };
        thread.Start();

        if (options.Timeout is { } timeout)
        {
            _ = StopAfterAsync(session, timeout);
        }

        return session;
    }

    private static async Task StopAfterAsync(RunSession session, TimeSpan timeout)
    {
        var finished = await Task.WhenAny(session.Completion, Task.Delay(timeout)).ConfigureAwait(false);
        if (finished != session.Completion)
        {
            session.RequestStop(RunState.TimedOut);
        }
    }

    /// <summary>
    /// The body of the program thread. Nothing may escape it: an exception left unhandled on a
    /// background thread ends the whole app, so every failure becomes a <see cref="RunState.Failed"/> result.
    /// </summary>
    private static void Execute(byte[] image, RunOptions options, RunSession session)
    {
        TextWriter? originalOut = null;
        TextWriter? originalError = null;
        WorkingFolder? folder = null;

        try
        {
            // Never read Console.In here: Android has no console input, and the getter throws there.
            originalOut = Console.Out;
            originalError = Console.Error;

            var context = new ProgramLoadContext(PackageLoadContext.For(options.Packages));
            var assembly = context.LoadFromStream(new MemoryStream(image));
            var entryPoint = assembly.EntryPoint
                ?? throw new InvalidOperationException("The program has no entry point.");

            // Code that loads assemblies by name, as some packages do, looks in the program's context first.
            using var reflection = context.EnterContextualReflection();

            ProgramHooks.Connect(assembly, session);
            folder = WorkingFolder.Enter(options.WorkingDirectory, options.Files);

            Console.SetOut(new SessionWriter(session, OutputKind.Standard));
            Console.SetError(new SessionWriter(session, OutputKind.Error));
            Console.SetIn(new SessionReader(session));

            if (options.Tests is { } tests)
            {
                TestHarness.Run(assembly, tests, session);
            }
            else
            {
                object?[]? arguments = entryPoint.GetParameters().Length == 0
                    ? null
                    : new object?[] { Array.Empty<string>() };
                if (entryPoint.Invoke(null, arguments) is int exitCode)
                {
                    session.ExitCode = exitCode;
                }
            }

            session.Finish(RunState.Completed);
        }
        catch (Exception exception)
        {
            var cause = exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
            if (cause is OperationCanceledException && session.StopToken.IsCancellationRequested)
            {
                session.Finish(session.PendingStopReason);
            }
            else
            {
                session.Finish(RunState.Failed, Describe(cause));
            }
        }
        finally
        {
            RestoreConsole(originalOut, originalError);
            folder?.Leave();
        }
    }

    private static void RestoreConsole(TextWriter? originalOut, TextWriter? originalError)
    {
        try
        {
            Console.SetOut(originalOut ?? TextWriter.Null);
            Console.SetError(originalError ?? TextWriter.Null);
            Console.SetIn(TextReader.Null);
        }
        catch (Exception)
        {
            // Restoring is best effort; failing here must never take the app down.
        }
    }

    private static CultureInfo CreateProgramCulture()
    {
        try
        {
            return CultureInfo.GetCultureInfo("en-US");
        }
        catch (CultureNotFoundException)
        {
            return CultureInfo.InvariantCulture;
        }
    }

    private static string Describe(Exception exception)
    {
        var frames = (exception.StackTrace ?? string.Empty)
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(frame => !frame.Contains("System.Reflection", StringComparison.Ordinal)
                && !frame.Contains("System.RuntimeMethodHandle", StringComparison.Ordinal))
            .Take(6);

        var description = $"{exception.GetType().Name}: {exception.Message}";
        var stack = string.Join("\n", frames);
        return stack.Length == 0 ? description : description + "\n" + stack;
    }
}
