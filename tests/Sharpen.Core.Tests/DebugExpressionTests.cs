using Sharpen.Core.Execution;

namespace Sharpen.Core.Tests;

/// <summary>Watches and breakpoint conditions, worked out from a stop's variables as C# would work them out.</summary>
public class DebugExpressionTests
{
    private static readonly DebugScope Scope = new(
        new Dictionary<string, object?>
        {
            ["gold"] = 120,
            ["name"] = "Ada",
            ["party"] = new List<string> { "Ada", "Bryn" },
            ["prices"] = new Dictionary<string, int> { ["rope"] = 5 },
            ["rolls"] = new[] { 4, 6 },
            ["nobody"] = null,
        },
        new Hero(),
        typeof(DebugExpressionTests).Assembly);

    [Theory]
    [InlineData("gold > 100", true)]
    [InlineData("gold / 7 * 2 + gold % 7", 35)]
    [InlineData("name + \" the Bold\"", "Ada the Bold")]
    [InlineData("name == \"Ada\" && gold >= 120", true)]
    [InlineData("!(gold < 0) || nobody == null", true)]
    [InlineData("party[1]", "Bryn")]
    [InlineData("party.Count", 2)]
    [InlineData("prices[\"rope\"] * 2", 10)]
    [InlineData("rolls[0] + rolls[1]", 10)]
    [InlineData("name.Length", 3)]
    [InlineData("name[0]", 'A')]
    [InlineData("name.ToUpper()", "ADA")]
    [InlineData("name.Substring(1)", "da")]
    [InlineData("Math.Max(3, 5)", 5)]
    [InlineData("int.MaxValue", int.MaxValue)]
    [InlineData("(int)3.7", 3)]
    [InlineData("gold > 100 ? \"rich\" : \"poor\"", "rich")]
    [InlineData("nobody ?? \"no one\"", "no one")]
    [InlineData("nobody?.Length", null)]
    [InlineData("WatchRules.MaxLevel", 20)]
    [InlineData("WatchRules.Cap(25)", 20)]
    public void Works_out_what_cs_would(string expression, object? expected)
    {
        var result = DebugExpression.Evaluate(expression, Scope);

        Assert.Null(result.Error);
        Assert.Equal(expected, result.Value);
    }

    [Theory]
    [InlineData("_health", 30)]
    [InlineData("this._health", 30)]
    [InlineData("Health * 2", 60)]
    [InlineData("IsHurt()", false)]
    [InlineData("Bag.Count", 1)]
    public void Reads_this_and_its_private_members(string expression, object expected)
    {
        Assert.Equal(expected, DebugExpression.Evaluate(expression, Scope).Value);
    }

    [Theory]
    [InlineData("missing", "There's no variable called missing here.")]
    [InlineData("nobody.Length", "nobody is null, so it has no Length.")]
    [InlineData("name.Size", "String has no field or property called Size.")]
    [InlineData("gold = 5", "A watch can't change a variable.")]
    [InlineData("gold++", "A watch can't change a variable.")]
    [InlineData("party.Count()", "List has no method Count that takes 0 arguments like those. A watch can't use extension methods, such as LINQ's.")]
    [InlineData("party.Exists(p => p == \"Ada\")", "A watch can use variables, fields, properties, indexes, method calls and operators, but not that. Try something simpler.")]
    [InlineData("gold > 1 && name", "name gives \"Ada\", which isn't true or false.")]
    [InlineData("WatchRules", "WatchRules is a type. Write WatchRules.Something to read from it.")]
    public void Says_plainly_why_it_cant(string expression, string error)
    {
        var result = DebugExpression.Evaluate(expression, Scope);

        Assert.Equal(error, result.Error);
    }

    [Fact]
    public void An_exception_the_program_throws_is_reported_not_thrown()
    {
        var result = DebugExpression.Evaluate("party[5]", Scope);

        Assert.StartsWith("It threw ArgumentOutOfRangeException:", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public void Text_that_isnt_an_expression_is_caught_before_it_runs()
    {
        Assert.Null(DebugExpression.ProblemWith("hero.Health < 10"));
        Assert.StartsWith("That isn't C# the debugger can read:", DebugExpression.ProblemWith("gold >"), StringComparison.Ordinal);
        Assert.NotNull(DebugExpression.ProblemWith("   "));
    }

    private sealed class Hero
    {
        private readonly int _health = 30;

        public int Health => _health;

        public List<string> Bag { get; } = ["rope"];

        public bool IsHurt() => _health < 10;
    }

}

/// <summary>A static class of a program's own, which a watch can name, as it would a program's top-level type.</summary>
internal static class WatchRules
{
    public const int MaxLevel = 20;

    public static int Cap(int level) => Math.Min(level, MaxLevel);
}
