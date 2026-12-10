using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;

namespace Sharpen.Core.Tests;

/// <summary>The debugger: breakpoints and their conditions, stepping, and the variables, watches and call stack at each stop.</summary>
public class DebuggerTests
{
    private static readonly CSharpCompiler Compiler = new(TestSupport.Factory);

    private const string Loop = """
        var total = 0;
        for (var i = 1; i <= 3; i++)
            total += i;
        Console.WriteLine(total);
        """;

    [Fact]
    public void Every_statement_gets_a_point_on_its_own_line_with_the_variables_that_have_values()
    {
        var result = Compiler.CompileForDebugging([new SourceFile("Program.cs", Loop)]);

        Assert.True(result.Succeeded);
        Assert.Equal([1, 2, 3, 4], result.DebugPoints.Select(p => p.Line).Order());
        Assert.Equal(["args", "total", "i"], result.DebugPoints.Single(p => p.Line == 3).Variables);
        Assert.Equal(["args"], result.DebugPoints.Single(p => p.Line == 1).Variables);
    }

    [Fact]
    public async Task Stops_at_a_breakpoint_and_steps_over_to_the_next_statement()
    {
        var (session, debugger) = Start(Loop, new Breakpoint("Program.cs", 3));

        var first = await StoppedAsync(debugger);
        Assert.Equal((3, "total += i;"), (first.Line, first.Code));
        Assert.Contains(new DebugVariable("i", "1"), first.Variables);
        Assert.Contains(new DebugVariable("total", "0"), first.Variables);

        debugger.Resume(DebugStep.Over);
        var second = await StoppedAsync(debugger, after: first);
        Assert.Contains(new DebugVariable("i", "2"), second.Variables);

        debugger.SetBreakpoints([]);
        debugger.Resume(DebugStep.Continue);
        await TestSupport.WaitAsync(session);

        Assert.Equal("6", session.StandardOutput.Trim());
    }

    [Fact]
    public async Task Steps_into_a_method_and_back_out_to_where_it_was_called()
    {
        const string code = """
            var hp = Heal(5);
            Console.WriteLine(hp);

            static int Heal(int amount)
            {
                var healed = amount * 2;
                return healed;
            }
            """;
        var (session, debugger) = Start(code, new Breakpoint("Program.cs", 1));

        var call = await StoppedAsync(debugger);
        debugger.Resume(DebugStep.Into);
        var inside = await StoppedAsync(debugger, after: call);
        Assert.Equal(6, inside.Line);
        Assert.Contains(new DebugVariable("amount", "5"), inside.Variables);

        debugger.Resume(DebugStep.Out);
        var back = await StoppedAsync(debugger, after: inside);
        Assert.Equal(2, back.Line);
        Assert.Contains(new DebugVariable("hp", "10"), back.Variables);

        debugger.Resume(DebugStep.Continue);
        await TestSupport.WaitAsync(session);
        Assert.Equal("10", session.StandardOutput.Trim());
    }

    [Fact]
    public async Task Shows_an_objects_fields_and_a_lists_items()
    {
        const string code = """
            var hero = new Hero();
            hero.Loot();

            class Hero
            {
                public string Name { get; set; } = "Ada";
                private readonly List<string> _bag = ["rope", "torch"];

                public void Loot()
                {
                    _bag.Add("gem");
                }
            }
            """;
        var (session, debugger) = Start(code, new Breakpoint("Program.cs", 11));

        var stop = await StoppedAsync(debugger);

        Assert.Contains(new DebugVariable("this.Name", "\"Ada\""), stop.Variables);
        Assert.Contains(new DebugVariable("this._bag", "[\"rope\", \"torch\"]"), stop.Variables);
        session.Stop();
        await TestSupport.WaitAsync(session);
    }

    [Fact]
    public async Task A_condition_stops_only_when_its_true()
    {
        var (session, debugger) = Start(Loop, new Breakpoint("Program.cs", 3, "i == 2"));

        var stop = await StoppedAsync(debugger);
        Assert.Contains(new DebugVariable("i", "2"), stop.Variables);
        Assert.Null(stop.Note);

        debugger.Resume(DebugStep.Continue);
        await TestSupport.WaitAsync(session);
        Assert.Equal("6", session.StandardOutput.Trim());
    }

    [Fact]
    public async Task A_condition_that_cant_be_worked_out_stops_and_says_why()
    {
        var (session, debugger) = Start(Loop, new Breakpoint("Program.cs", 3, "gold > 5"));

        var stop = await StoppedAsync(debugger);
        Assert.Contains(new DebugVariable("i", "1"), stop.Variables);
        Assert.Contains("There's no variable called gold here.", stop.Note, StringComparison.Ordinal);

        session.Stop();
        await TestSupport.WaitAsync(session);
    }

    [Fact]
    public async Task Watches_are_worked_out_at_each_stop_and_again_when_they_change()
    {
        var (session, debugger) = Start(Loop, [new Breakpoint("Program.cs", 3)], watches: ["total * 10 + i", "missing"]);

        var stop = await StoppedAsync(debugger);
        Assert.Equal(new DebugWatch("total * 10 + i", "1", Failed: false), stop.Watches[0]);
        Assert.Equal(new DebugWatch("missing", "There's no variable called missing here.", Failed: true), stop.Watches[1]);

        debugger.SetWatches(["i > 0 ? \"going\" : \"not yet\""]);
        var again = await ChangedAsync(debugger, stop);
        Assert.Equal(stop.Number, again.Number);
        Assert.Equal(new DebugWatch("i > 0 ? \"going\" : \"not yet\"", "\"going\"", Failed: false), Assert.Single(again.Watches));

        session.Stop();
        await TestSupport.WaitAsync(session);
    }

    [Fact]
    public async Task The_call_stack_names_each_method_as_written_with_the_line_it_reached()
    {
        const string code = """
            var hero = new Hero();
            hero.Attack(2);

            class Hero
            {
                public void Attack(int times)
                {
                    for (var i = 0; i < times; i++)
                    {
                        Swing(i);
                    }
                }

                private void Swing(int number)
                {
                    Console.WriteLine(Shout(number));
                }

                private static string Shout(int number) => $"Swing {number}!";
            }
            """;
        var (session, debugger) = Start(code, new Breakpoint("Program.cs", 16));

        var stop = await StoppedAsync(debugger);

        Assert.Equal(
            [new DebugFrame("Hero.Swing", "Program.cs", 16), new DebugFrame("Hero.Attack", "Program.cs", 10), new DebugFrame("top-level statements", "Program.cs", 2)],
            stop.CallStack);
        session.Stop();
        await TestSupport.WaitAsync(session);
    }

    [Fact]
    public async Task Local_functions_and_lambdas_go_by_the_names_in_the_code()
    {
        const string code = """
            var rolls = new List<int> { 3 };
            rolls.ForEach(roll =>
            {
                Console.WriteLine(Twice(roll));
            });

            static int Twice(int value)
            {
                return value * 2;
            }
            """;
        var (session, debugger) = Start(code, new Breakpoint("Program.cs", 9));

        var stop = await StoppedAsync(debugger);

        Assert.Equal(["Twice", "lambda in top-level statements", "top-level statements"], stop.CallStack.Select(frame => frame.Function));
        Assert.Equal([9, 4, 2], stop.CallStack.Select(frame => frame.Line));
        session.Stop();
        await TestSupport.WaitAsync(session);
    }

    private static (RunSession Session, DebugSession Debugger) Start(string code, params Breakpoint[] breakpoints) =>
        Start(code, breakpoints, watches: []);

    private static (RunSession Session, DebugSession Debugger) Start(string code, Breakpoint[] breakpoints, string[] watches)
    {
        var compiled = Compiler.CompileForDebugging([new SourceFile("Program.cs", code)]);
        Assert.True(compiled.Succeeded, string.Join("\n", compiled.Diagnostics.Select(d => d.Message)));
        var debugger = new DebugSession(compiled.DebugPoints, compiled.DebugLines, breakpoints, watches);
        return (new ProgramRunner().Start(compiled.Image!, new RunOptions { Debugger = debugger }), debugger);
    }

    // The same stop shown again, once its watches have been worked out afresh.
    private static async Task<DebugStop> ChangedAsync(DebugSession debugger, DebugStop before)
    {
        for (var i = 0; i < 300; i++)
        {
            if (debugger.Stopped is { } stop && !ReferenceEquals(stop, before))
            {
                return stop;
            }

            await Task.Delay(20);
        }

        throw new TimeoutException("The stop wasn't shown again.");
    }

    // The next stop, once the program has moved on from the one before.
    private static async Task<DebugStop> StoppedAsync(DebugSession debugger, DebugStop? after = null)
    {
        for (var i = 0; i < 300; i++)
        {
            if (debugger.Stopped is { } stop && !ReferenceEquals(stop, after))
            {
                return stop;
            }

            await Task.Delay(20);
        }

        throw new TimeoutException("The program didn't stop.");
    }
}
