using Sharpen.Core.Compilation;
using Sharpen.Core.Editing;

namespace Sharpen.Core.Tests;

/// <summary>Rename everywhere: the same thing renamed in every file, and nothing else.</summary>
public class RenameTests
{
    private static readonly Renamer Renamer = new(TestSupport.Factory);

    [Fact]
    public void Renames_a_local_everywhere_it_is_used_but_not_inside_strings()
    {
        const string code = "var gold = 5;\ngold += 2;\nConsole.WriteLine(gold);\nConsole.WriteLine(\"gold\");";

        var renamed = Rename([new SourceFile("Program.cs", code)], "Program.cs", code.IndexOf("gold", StringComparison.Ordinal), "coins");

        Assert.Equal("var coins = 5;\ncoins += 2;\nConsole.WriteLine(coins);\nConsole.WriteLine(\"gold\");", renamed["Program.cs"]);
    }

    [Fact]
    public void Renames_a_method_in_every_file()
    {
        const string program = "var hero = new Player();\nhero.Heal();";
        SourceFile[] sources = [new("Program.cs", program), new("Player.cs", "public class Player\n{\n    public void Heal() { }\n}")];

        var renamed = Rename(sources, "Program.cs", program.IndexOf("Heal", StringComparison.Ordinal) + 2, "Restore");

        Assert.Equal("var hero = new Player();\nhero.Restore();", renamed["Program.cs"]);
        Assert.Equal("public class Player\n{\n    public void Restore() { }\n}", renamed["Player.cs"]);
    }

    [Fact]
    public void Renames_a_class_with_its_constructor()
    {
        const string code = "var hero = new Hero(5);\n\nclass Hero\n{\n    public Hero(int hp) { }\n}";

        var renamed = Rename([new SourceFile("Program.cs", code)], "Program.cs", code.IndexOf("Hero", StringComparison.Ordinal), "Knight");

        Assert.Equal("var hero = new Knight(5);\n\nclass Knight\n{\n    public Knight(int hp) { }\n}", renamed["Program.cs"]);
    }

    [Fact]
    public void Renames_overrides_with_the_method_they_override()
    {
        const string code = """
            Unit unit = new Warrior();
            unit.Attack();

            abstract class Unit
            {
                public abstract void Attack();
            }

            class Warrior : Unit
            {
                public override void Attack() { }
            }
            """;

        var renamed = Rename([new SourceFile("Program.cs", code)], "Program.cs", code.IndexOf("Attack", StringComparison.Ordinal), "Strike");

        Assert.Equal(3, CountOf(renamed["Program.cs"], "Strike"));
        Assert.DoesNotContain("Attack", renamed["Program.cs"], StringComparison.Ordinal);
    }

    [Fact]
    public void Renames_interface_methods_with_their_implementations()
    {
        const string code = """
            IDamageable target = new Barrel();
            target.TakeDamage(3);

            interface IDamageable
            {
                void TakeDamage(int amount);
            }

            class Barrel : IDamageable
            {
                public void TakeDamage(int amount) { }
            }
            """;

        var renamed = Rename([new SourceFile("Program.cs", code)], "Program.cs", code.LastIndexOf("TakeDamage", StringComparison.Ordinal), "Hit");

        Assert.Equal(3, CountOf(renamed["Program.cs"], "Hit("));
    }

    [Fact]
    public void Renames_a_parameter_with_its_doc_comment()
    {
        const string code = """
            Console.WriteLine(Time.ToSeconds(5));

            static class Time
            {
                /// <param name="minutes">How long, in minutes.</param>
                public static int ToSeconds(int minutes) => minutes * 60;
            }
            """;

        var renamed = Rename([new SourceFile("Program.cs", code)], "Program.cs", code.LastIndexOf("minutes", StringComparison.Ordinal), "length");

        Assert.Contains("<param name=\"length\">How long, in minutes.</param>", renamed["Program.cs"], StringComparison.Ordinal);
        Assert.Contains("ToSeconds(int length) => length * 60;", renamed["Program.cs"], StringComparison.Ordinal);
    }

    [Fact]
    public void Says_dotnet_names_cannot_be_renamed()
    {
        const string code = "Console.WriteLine(5);";

        var target = Renamer.Find([new SourceFile("Program.cs", code)], "Program.cs", code.IndexOf("WriteLine", StringComparison.Ordinal));

        Assert.Equal("WriteLine is part of .NET, so it can't be renamed here.", target.Problem);
    }

    [Fact]
    public void Says_an_override_of_a_dotnet_method_keeps_its_name()
    {
        const string code = "class Hero\n{\n    public override string ToString() => \"Hero\";\n}";

        var target = Renamer.Find([new SourceFile("Program.cs", code)], "Program.cs", code.IndexOf("ToString", StringComparison.Ordinal));

        Assert.False(target.CanRename);
        Assert.Contains("overrides or implements one from .NET", target.Problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("health", null)]
    [InlineData("class", "keyword")]
    [InlineData("2fast", "isn't a name C# allows")]
    [InlineData("max hp", "isn't a name C# allows")]
    public void Checks_the_new_name_is_one_csharp_allows(string name, string? problem)
    {
        var found = Renamer.ProblemWithName(name);

        if (problem is null)
        {
            Assert.Null(found);
        }
        else
        {
            Assert.Contains(problem, found, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Refuses_a_name_that_clashes_with_another()
    {
        const string code = "class Hero\n{\n    public int Hp;\n    public int Mp;\n}";

        var result = Renamer.Rename([new SourceFile("Program.cs", code)], "Program.cs", code.IndexOf("Mp", StringComparison.Ordinal), "Hp");

        Assert.False(result.Succeeded);
        Assert.StartsWith("Renaming Mp to Hp would break the code", result.Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Refuses_a_name_that_would_quietly_change_what_code_means()
    {
        const string code = """
            new Hero().Heal();

            class Hero
            {
                public int Hp = 10;

                public void Heal()
                {
                    var amount = 5;
                    Hp += amount;
                }
            }
            """;

        var result = Renamer.Rename([new SourceFile("Program.cs", code)], "Program.cs", code.IndexOf("amount", StringComparison.Ordinal), "Hp");

        Assert.False(result.Succeeded);
        Assert.Contains("would change what some of the code means", result.Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Keeping_the_same_name_changes_nothing()
    {
        const string code = "var gold = 5;";

        var result = Renamer.Rename([new SourceFile("Program.cs", code)], "Program.cs", 5, "gold");

        Assert.True(result.Succeeded);
        Assert.Empty(result.Edits);
    }

    private static Dictionary<string, string> Rename(IReadOnlyList<SourceFile> sources, string fileName, int position, string newName)
    {
        var result = Renamer.Rename(sources, fileName, position, newName);

        Assert.True(result.Succeeded, result.Problem);
        return sources.ToDictionary(s => s.Name, s => TextEdit.Apply(s.Text, result.Edits.Where(e => e.FileName == s.Name)));
    }

    private static int CountOf(string text, string part) => text.Split(part).Length - 1;
}
