using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;
using Sharpen.Core.Learning;

namespace Sharpen.Core.Tests;

/// <summary>The xUnit that's built into every program: finding the learner's tests and running them.</summary>
public class BuiltInTestingTests
{
    private const string GameWithTests = """
        using Xunit;

        Console.WriteLine("The game itself");

        namespace Combat
        {
            public enum Element { Fire, Ice }

            public static class Damage
            {
                public static int Hit(int attack, int armour) => Math.Max(0, attack - armour);
            }

            public class DamageTests
            {
                [Fact]
                public void Armour_reduces_damage() => Assert.Equal(7, Damage.Hit(10, 3));

                [Fact]
                public void Wrong_on_purpose() => Assert.Equal(8, Damage.Hit(10, 3));

                [Theory]
                [InlineData(10, 3, 7)]
                [InlineData(2, 5, 0)]
                public void Hits(int attack, int armour, long expected) => Assert.Equal(expected, (long)Damage.Hit(attack, armour));

                [Theory]
                [InlineData(Element.Ice)]
                public void Elements(Element element) => Assert.Equal(Element.Ice, element);

                [Fact(Skip = "Not written yet")]
                public void Later() => throw new NotImplementedException();

                [Fact]
                public void Crashes() => throw new InvalidOperationException("No dragon here.");

                [Fact]
                public async Task Waits()
                {
                    await Task.Delay(1);
                    Assert.Throws<DivideByZeroException>(() => 1 / int.Parse("0"));
                }

                public class Nested
                {
                    [Fact(DisplayName = "A nested test")]
                    public void Works() => Assert.Contains("ice", "nice");
                }
            }
        }
        """;

    /// <summary>Tests and nothing else, as a test project has: no top-level statements and no Main.</summary>
    private const string OnlyTests = """
        using Xunit;

        public static class Damage
        {
            public static int Hit(int attack, int armour) => Math.Max(0, attack - armour);
        }

        public class DamageTests
        {
            [Fact]
            public void Armour_reduces_damage() => Assert.Equal(7, Damage.Hit(10, 3));
        }
        """;

    [Fact]
    public void Finds_facts_theory_rows_and_where_they_are()
    {
        var result = TestSupport.Compile(GameWithTests);

        Assert.True(result.Succeeded);
        Assert.Equal(
            new[]
            {
                "DamageTests.Armour_reduces_damage", "DamageTests.Wrong_on_purpose", "DamageTests.Hits(10, 3, 7)",
                "DamageTests.Hits(2, 5, 0)", "DamageTests.Elements(Combat.Element.Ice)", "DamageTests.Later", "DamageTests.Crashes",
                "DamageTests.Waits", "A nested test",
            },
            result.Tests.Select(t => t.DisplayName));
        var nested = result.Tests[^1];
        Assert.Equal(("Combat.DamageTests+Nested", "Works", "Program.cs", 47), (nested.TypeName, nested.MethodName, nested.FileName, nested.Line));
        Assert.Equal("Not written yet", result.Tests.Single(t => t.MethodName == "Later").SkipReason);
    }

    [Fact]
    public async Task Runs_every_test_instead_of_the_program()
    {
        var compiled = TestSupport.Compile(GameWithTests);
        var session = new ProgramRunner().Start(compiled.Image!, new RunOptions { Tests = compiled.Tests, Interactive = false });

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        var outcomes = session.TestResults.ToDictionary(r => r.Test.DisplayName, r => r.Outcome);

        Assert.Equal(TestOutcome.Passed, outcomes["DamageTests.Armour_reduces_damage"]);
        Assert.Equal(TestOutcome.Passed, outcomes["DamageTests.Hits(10, 3, 7)"]);
        Assert.Equal(TestOutcome.Passed, outcomes["DamageTests.Hits(2, 5, 0)"]);
        Assert.Equal(TestOutcome.Passed, outcomes["DamageTests.Elements(Combat.Element.Ice)"]);
        Assert.Equal(TestOutcome.Passed, outcomes["DamageTests.Waits"]);
        Assert.Equal(TestOutcome.Passed, outcomes["A nested test"]);
        Assert.Equal(TestOutcome.Skipped, outcomes["DamageTests.Later"]);
        Assert.Equal(TestOutcome.Failed, outcomes["DamageTests.Wrong_on_purpose"]);
        Assert.Equal(TestOutcome.Failed, outcomes["DamageTests.Crashes"]);
        Assert.DoesNotContain("The game itself", session.StandardOutput, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Failures_say_what_was_expected_and_what_happened()
    {
        var compiled = TestSupport.Compile(GameWithTests);
        var session = new ProgramRunner().Start(compiled.Image!, new RunOptions { Tests = compiled.Tests, Interactive = false });
        await TestSupport.WaitAsync(session);

        var messages = session.TestResults.Where(r => r.Outcome == TestOutcome.Failed).ToDictionary(r => r.Test.MethodName, r => r.Message);

        Assert.Equal("Assert.Equal() failed\nExpected: 8\nActual:   7", messages["Wrong_on_purpose"]);
        Assert.Equal("InvalidOperationException: No dragon here.", messages["Crashes"]);
    }

    [Fact]
    public void Programs_without_tests_have_none()
    {
        Assert.Empty(TestSupport.Compile("Console.WriteLine(1);").Tests);
    }

    [Fact]
    public async Task A_program_of_only_tests_builds_and_runs_them()
    {
        var compiled = TestSupport.Compile(OnlyTests);

        Assert.True(compiled.Succeeded, string.Join("\n", compiled.Diagnostics.Select(d => d.Message)));
        var session = new ProgramRunner().Start(compiled.Image!, new RunOptions { Tests = compiled.Tests, Interactive = false });
        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal(TestOutcome.Passed, Assert.Single(session.TestResults).Outcome);
    }

    [Fact]
    public void A_program_with_no_statements_and_no_tests_still_needs_a_Main()
    {
        Assert.Contains(TestSupport.Compile("class Hero { }").Diagnostics, d => d.Id == "CS5001");
    }

    [Fact]
    public async Task Lesson_checks_compare_the_test_report()
    {
        var checker = TestSupport.Checker();
        var exercise = new Exercise
        {
            Id = "test.e1",
            Tier = ExerciseTier.Core,
            Title = "Tests",
            Prompt = "Write tests.",
            ExpectedOutput = "Passed: DamageTests.Armour_reduces_damage",
            Hint = "None.",
            Solution = OnlyTests,
        };

        var passed = await checker.CheckAsync(exercise, OnlyTests, []);
        var failed = await checker.CheckAsync(exercise, OnlyTests.Replace("Equal(7", "Equal(8", StringComparison.Ordinal), []);

        Assert.True(passed.Passed, passed.Message);
        Assert.Equal(CheckVerdict.WrongOutput, failed.Verdict);
        Assert.Equal("Failed: DamageTests.Armour_reduces_damage\n    Assert.Equal() failed\n    Expected: 8\n    Actual:   7", failed.Output);
    }

    [Fact]
    public async Task Collections_compare_item_by_item()
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail("""
            using Xunit;
            Assert.Equal(new[] { 1, 2 }, new List<int> { 1, 2 });
            Assert.Single(new[] { "sword" });
            var failure = Assert.Throws<Xunit.Sdk.XunitException>(() => Assert.Equal(new[] { "a" }, new[] { "b" }));
            Console.WriteLine(failure.Message);
            """));

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal("Assert.Equal() failed\nExpected: [\"a\"]\nActual:   [\"b\"]", session.StandardOutput.Trim().ReplaceLineEndings("\n"));
    }
}
