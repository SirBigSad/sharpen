using Sharpen.Core.Compilation;

namespace Sharpen.Core.Tests;

public class CompilerTests
{
    [Fact]
    public void Reference_assemblies_are_loaded()
    {
        var references = new EmbeddedReferenceProvider().GetReferences();

        Assert.True(references.Length > 50, $"Only {references.Length} references were loaded.");
    }

    [Fact]
    public void Hello_world_compiles()
    {
        var result = TestSupport.Compile("Console.WriteLine(\"Hello, world!\");");

        Assert.True(result.Succeeded);
        Assert.DoesNotContain(result.Diagnostics, d => d.Severity == IssueSeverity.Error);
        Assert.NotNull(result.Image);
    }

    [Fact]
    public void Missing_semicolon_reports_CS1002_with_its_location()
    {
        var result = TestSupport.Compile("Console.WriteLine(\"One\")\nConsole.WriteLine(\"Two\");");

        Assert.False(result.Succeeded);
        var error = Assert.Single(result.Diagnostics, d => d.Id == "CS1002");
        Assert.Equal(IssueSeverity.Error, error.Severity);
        Assert.Equal("Program.cs", error.FileName);
        Assert.Equal(1, error.Line);
    }

    [Fact]
    public void Errors_come_before_warnings()
    {
        var result = TestSupport.Compile("int unused = 5;\nConsole.WriteLine(missing);");

        Assert.Equal(IssueSeverity.Error, result.Diagnostics[0].Severity);
        Assert.Contains(result.Diagnostics, d => d.Id == "CS0103");
    }

    [Fact]
    public void Warnings_do_not_stop_compilation()
    {
        var result = TestSupport.Compile("int unused = 5;\nConsole.WriteLine(1);");

        Assert.True(result.Succeeded);
        Assert.Contains(result.Diagnostics, d => d.Id == "CS0219" && d.Severity == IssueSeverity.Warning);
    }

    [Fact]
    public void Several_files_compile_together()
    {
        var result = TestSupport.Compiler.Compile(
        [
            new SourceFile("Program.cs", "using Shapes;\nConsole.WriteLine(new Square(3).Area);"),
            new SourceFile("Shapes/Square.cs", "namespace Shapes;\npublic record Square(int Side)\n{\n    public int Area => Side * Side;\n}\n"),
        ]);

        Assert.True(result.Succeeded, string.Join("\n", result.Diagnostics.Select(d => d.Message)));
    }

    [Fact]
    public void Implicit_usings_are_available()
    {
        var result = TestSupport.Compile("var numbers = new List<int> { 3, 1, 2 };\nConsole.WriteLine(numbers.Max());");

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Support_source_never_leaks_diagnostics()
    {
        var result = TestSupport.Compile("Console.WriteLine(1);");

        Assert.DoesNotContain(result.Diagnostics, d => d.FileName == SupportSource.FileName);
    }

    [Fact]
    public void Program_without_an_entry_point_reports_CS5001()
    {
        var result = TestSupport.Compile("public class Empty { }");

        Assert.Contains(result.Diagnostics, d => d.Id == "CS5001");
    }
}
