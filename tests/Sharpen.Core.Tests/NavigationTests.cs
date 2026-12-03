using Sharpen.Core.Compilation;
using Sharpen.Core.Editing;
using Sharpen.Core.Projects;

namespace Sharpen.Core.Tests;

/// <summary>Go to definition, what a name is, and searching the project: the tools for finding your way round a big game.</summary>
public class NavigationTests
{
    private static readonly DefinitionFinder Finder = new(TestSupport.Factory);

    private const string Program = "var hero = new Player();\nhero.Heal();\nvar gold = 5;\nConsole.WriteLine(gold);";

    private const string PlayerFile = "public class Player\n{\n    public void Heal() { }\n}";

    private static readonly SourceFile[] Sources = [new("Program.cs", Program), new("Player.cs", PlayerFile)];

    [Fact]
    public void Goes_to_a_method_declared_in_another_file()
    {
        var result = Finder.Find(Sources, "Program.cs", Program.IndexOf("Heal", StringComparison.Ordinal) + 1);

        Assert.True(result.Found);
        Assert.Equal(("Player.cs", 3, 17, 4), (result.FileName, result.Line, result.Column, result.Length));
    }

    [Fact]
    public void Goes_to_a_class_from_where_it_is_created()
    {
        var result = Finder.Find(Sources, "Program.cs", Program.IndexOf("Player", StringComparison.Ordinal));

        Assert.Equal(("Player.cs", 1, 14), (result.FileName, result.Line, result.Column));
    }

    [Fact]
    public void Goes_to_a_variable_with_the_caret_just_after_its_name()
    {
        var position = Program.LastIndexOf("gold", StringComparison.Ordinal) + "gold".Length;

        var result = Finder.Find(Sources, "Program.cs", position);

        Assert.Equal(("Program.cs", 3, 5), (result.FileName, result.Line, result.Column));
    }

    [Fact]
    public void Explains_that_dotnet_members_have_no_code_in_the_project()
    {
        var result = Finder.Find(Sources, "Program.cs", Program.IndexOf("WriteLine", StringComparison.Ordinal) + 2);

        Assert.False(result.Found);
        Assert.Contains("is part of .NET", result.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Explains_that_sharpen_ui_has_no_code_in_the_project()
    {
        const string code = "using Sharpen.UI;\nvar app = new App(\"Emberfall\");";

        var result = Finder.Find([new SourceFile("Program.cs", code)], "Program.cs", code.IndexOf("App(", StringComparison.Ordinal) + 1);

        Assert.False(result.Found);
        Assert.Contains("is part of Sharpen UI", result.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Asks_for_a_name_when_the_caret_is_not_on_one()
    {
        var result = Finder.Find(Sources, "Program.cs", Program.IndexOf(';', StringComparison.Ordinal) + 1);

        Assert.False(result.Found);
        Assert.StartsWith("Put the cursor on a name", result.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Describes_a_local_variable_and_where_it_is_declared()
    {
        var info = Finder.Describe(Sources, "Program.cs", Program.LastIndexOf("gold", StringComparison.Ordinal));

        Assert.Equal(new NameInfo("local variable", "int gold", "Declared in Program.cs, line 3", null), info);
    }

    [Fact]
    public void Describes_a_method_with_its_doc_comment_on_one_line()
    {
        const string code = """
            Console.WriteLine(Time.ToSeconds(5));

            static class Time
            {
                /// <summary>
                /// Converts minutes
                /// to seconds.
                /// </summary>
                public static int ToSeconds(int minutes) => minutes * 60;
            }
            """;

        var info = Finder.Describe([new SourceFile("Program.cs", code)], "Program.cs", code.IndexOf("ToSeconds", StringComparison.Ordinal) + 2);

        Assert.NotNull(info);
        Assert.Equal("method", info.Kind);
        Assert.Contains("ToSeconds(int minutes)", info.Signature, StringComparison.Ordinal);
        Assert.Equal("Converts minutes to seconds.", info.Summary);
        Assert.Equal("Declared in Program.cs, line 9", info.Where);
    }

    [Fact]
    public void Describes_dotnet_names_as_part_of_dotnet()
    {
        var info = Finder.Describe(Sources, "Program.cs", Program.IndexOf("WriteLine", StringComparison.Ordinal));

        Assert.NotNull(info);
        Assert.Equal(("method", "Part of .NET"), (info.Kind, info.Where));
        Assert.Contains("WriteLine(int value)", info.Signature, StringComparison.Ordinal);
    }

    [Fact]
    public void Describes_nothing_away_from_a_name()
    {
        Assert.Null(Finder.Describe(Sources, "Program.cs", Program.IndexOf(';', StringComparison.Ordinal) + 1));
    }

    [Fact]
    public void Search_finds_every_match_in_every_file()
    {
        var project = new CodeProject
        {
            Id = "search",
            Name = "Search",
            Files = [new CodeFile { Name = "Program.cs", Text = Program }, new CodeFile { Name = "Player.cs", Text = PlayerFile }],
        };

        var anyCase = ProjectSearch.Find(project, "hero", matchCase: false);
        var player = ProjectSearch.Find(project, "Player", matchCase: true);

        Assert.Equal(new[] { (1, 5), (2, 1) }, anyCase.Select(h => (h.Line, h.Column)));
        Assert.Equal(new[] { "Program.cs", "Player.cs" }, player.Select(h => h.FileName));
        Assert.Equal("public class Player", player[1].LineText);
        Assert.Empty(ProjectSearch.Find(project, "HERO", matchCase: true));
    }
}
