using Sharpen.Core.Execution;

namespace Sharpen.Core.Tests;

public class RunnerTests
{
    [Fact]
    public async Task Captures_console_output()
    {
        var image = TestSupport.CompileOrFail("Console.Write(\"A\");\nConsole.WriteLine(\"B\");\nConsole.WriteLine(42);");

        var session = new ProgramRunner().Start(image);
        var state = await TestSupport.WaitAsync(session);

        Assert.Equal(RunState.Completed, state);
        Assert.Equal("AB\n42\n", session.StandardOutput.Replace("\r\n", "\n"));
    }

    [Fact]
    public async Task Feeds_input_to_ReadLine_and_echoes_it()
    {
        var image = TestSupport.CompileOrFail("var name = Console.ReadLine();\nConsole.WriteLine(\"Hi \" + name);");

        var session = new ProgramRunner().Start(image, new RunOptions { Input = ["Ada"], Interactive = false });
        await TestSupport.WaitAsync(session);

        Assert.Equal("Hi Ada", session.StandardOutput.Trim());
        Assert.Contains(session.Chunks, c => c.Kind == OutputKind.Input && c.Text.StartsWith("Ada", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Interactive_input_arrives_while_running()
    {
        var image = TestSupport.CompileOrFail("var a = Console.ReadLine();\nvar b = Console.ReadLine();\nConsole.WriteLine(a + b);");
        var session = new ProgramRunner().Start(image);

        await WaitUntilAsync(() => session.IsWaitingForInput);
        session.SendInput("12");
        session.SendInput("34");
        await TestSupport.WaitAsync(session);

        Assert.Equal("1234", session.StandardOutput.Trim());
    }

    [Fact]
    public async Task Saved_input_is_typed_in_first_then_the_program_waits_for_more()
    {
        var image = TestSupport.CompileOrFail("var a = Console.ReadLine();\nvar b = Console.ReadLine();\nConsole.WriteLine(a + b);");
        var session = new ProgramRunner().Start(image, new RunOptions { Input = ["12"] });

        await WaitUntilAsync(() => session.IsWaitingForInput && session.LinesRead.Count == 1);
        session.SendInput("34");
        await TestSupport.WaitAsync(session);

        Assert.Equal("1234", session.StandardOutput.Trim());
        Assert.Equal(["12", "34"], session.LinesRead);
    }

    [Fact]
    public async Task Reading_past_preset_input_returns_null_when_not_interactive()
    {
        var image = TestSupport.CompileOrFail("var line = Console.ReadLine();\nConsole.WriteLine(line is null ? \"end\" : line);");

        var session = new ProgramRunner().Start(image, new RunOptions { Interactive = false });
        await TestSupport.WaitAsync(session);

        Assert.Equal("end", session.StandardOutput.Trim());
    }

    [Theory]
    [InlineData("while (true) { }")]
    [InlineData("var i = 0;\nwhile (true) i++;")]
    [InlineData("for (;;) { }")]
    [InlineData("do { } while (true);")]
    public async Task Stop_ends_an_infinite_loop(string code)
    {
        var image = TestSupport.CompileOrFail(code);
        var session = new ProgramRunner().Start(image);

        await Task.Delay(200);
        session.Stop();
        var state = await TestSupport.WaitAsync(session);

        Assert.Equal(RunState.Stopped, state);
    }

    [Fact]
    public async Task Stop_ends_a_program_waiting_for_input()
    {
        var image = TestSupport.CompileOrFail("Console.ReadLine();");
        var session = new ProgramRunner().Start(image);

        await WaitUntilAsync(() => session.IsWaitingForInput);
        session.Stop();

        Assert.Equal(RunState.Stopped, await TestSupport.WaitAsync(session));
    }

    [Fact]
    public async Task Timeout_stops_a_runaway_program()
    {
        var image = TestSupport.CompileOrFail("while (true) { }");

        var session = new ProgramRunner().Start(image, new RunOptions { Timeout = TimeSpan.FromMilliseconds(300) });

        Assert.Equal(RunState.TimedOut, await TestSupport.WaitAsync(session));
    }

    [Fact]
    public async Task A_crash_is_reported_with_its_exception_type()
    {
        var image = TestSupport.CompileOrFail("int[] items = { 1 };\nConsole.WriteLine(items[3]);");

        var session = new ProgramRunner().Start(image);

        Assert.Equal(RunState.Failed, await TestSupport.WaitAsync(session));
        Assert.StartsWith("IndexOutOfRangeException", session.FailureMessage);
    }

    [Fact]
    public async Task Only_one_program_runs_at_a_time()
    {
        var runner = new ProgramRunner();
        var first = runner.Start(TestSupport.CompileOrFail("Console.ReadLine();"));

        Assert.True(runner.IsBusy);
        Assert.Throws<InvalidOperationException>(() => runner.Start(TestSupport.CompileOrFail("Console.WriteLine(1);")));

        first.Stop();
        await TestSupport.WaitAsync(first);
        Assert.False(runner.IsBusy);
    }

    [Fact]
    public async Task Console_is_restored_after_a_run()
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail("Console.WriteLine(1);"));
        await TestSupport.WaitAsync(session);
        var before = session.StandardOutput;

        Console.WriteLine("written after the program ended");

        Assert.Equal(before, session.StandardOutput);
    }

    [Fact]
    public async Task A_failing_ui_handler_never_breaks_the_program()
    {
        var image = TestSupport.CompileOrFail("Console.ReadLine();\nConsole.WriteLine(\"after\");");
        var session = new ProgramRunner().Start(image);
        session.ScreenChanged += () => throw new InvalidOperationException("A UI bug.");
        session.Changed += () => throw new InvalidOperationException("Another UI bug.");

        await WaitUntilAsync(() => session.IsWaitingForInput);
        session.SendInput("go");

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal("after", session.StandardOutput.Trim());
    }

    [Fact]
    public async Task Async_main_runs()
    {
        var image = TestSupport.CompileOrFail("await Task.Delay(10);\nConsole.WriteLine(\"done\");");

        var session = new ProgramRunner().Start(image);

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal("done", session.StandardOutput.Trim());
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var i = 0; i < 300 && !condition(); i++)
        {
            await Task.Delay(20);
        }

        Assert.True(condition(), "Timed out waiting for the program.");
    }

    [Fact]
    public async Task The_exit_code_is_reported()
    {
        var withCode = new ProgramRunner().Start(TestSupport.CompileOrFail("Console.WriteLine(\"bye\");\nreturn 3;"));
        await TestSupport.WaitAsync(withCode);
        var without = new ProgramRunner().Start(TestSupport.CompileOrFail("Console.WriteLine(\"bye\");"));
        await TestSupport.WaitAsync(without);

        Assert.Equal(3, withCode.ExitCode);
        Assert.Null(without.ExitCode);
    }
}
