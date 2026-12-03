using Sharpen.Core.Editing;

namespace Sharpen.Core.Tests;

/// <summary>Tidy my code: Visual Studio's layout, and nothing but the layout changed.</summary>
public class FormatterTests
{
    private static readonly CodeFormatter Formatter = new();

    [Fact]
    public void Indents_spaces_and_places_braces_the_visual_studio_way()
    {
        const string messy = "var x = 5;\nif(x>3){\nConsole.WriteLine( \"hi\" );   \n}";

        Assert.Equal("var x = 5;\nif (x > 3)\n{\n    Console.WriteLine(\"hi\");\n}", Formatter.Format(messy));
    }

    [Fact]
    public void Leaves_tidy_code_and_its_comments_alone()
    {
        const string tidy = "// The hero's health.\nvar hp = 10;\n\nclass Hero\n{\n    /// <summary>Heals.</summary>\n    public void Heal() { }\n}\n";

        Assert.Equal(tidy, Formatter.Format(tidy));
    }

    [Fact]
    public void Keeps_the_files_kind_of_line_endings()
    {
        Assert.Equal("if (true)\r\n{\r\n}", Formatter.Format("if(true){\r\n}"));
        Assert.DoesNotContain('\r', Formatter.Format("class Hero{int hp;}"));
    }

    [Fact]
    public void Never_changes_what_is_inside_strings()
    {
        const string code = "var text = \"a  =  b\";\nvar raw = \"\"\"\n      spaced    out\n    \"\"\";";

        var tidied = Formatter.Format(code);

        Assert.Contains("\"a  =  b\"", tidied, StringComparison.Ordinal);
        Assert.Contains("      spaced    out\n    \"\"\"", tidied, StringComparison.Ordinal);
    }
}
