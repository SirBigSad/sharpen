using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;

namespace Sharpen.Core.Tests;

/// <summary>The debugger: breakpoints, stepping, and the variables at each stop.</summary>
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
        var (session, debugger) = Start(Loop, ("Program.cs", 3));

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
        var (session, debugger) = Start(code, ("Program.cs", 1));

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
        var (session, debugger) = Start(code, ("Program.cs", 11));

        var stop = await StoppedAsync(debugger);

        Assert.Contains(new DebugVariable("this.Name", "\"Ada\""), stop.Variables);
        Assert.Contains(new DebugVariable("this._bag", "[\"rope\", \"torch\"]"), stop.Variables);
        session.Stop();
        await TestSupport.WaitAsync(session);
    }

    private static (RunSession Session, DebugSession Debugger) Start(string code, params (string FileName, int Line)[] breakpoints)
    {
        var compiled = Compiler.CompileForDebugging([new SourceFile("Program.cs", code)]);
        Assert.True(compiled.Succeeded, string.Join("\n", compiled.Diagnostics.Select(d => d.Message)));
        var debugger = new DebugSession(compiled.DebugPoints, breakpoints);
        return (new ProgramRunner().Start(compiled.Image!, new RunOptions { Debugger = debugger }), debugger);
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
