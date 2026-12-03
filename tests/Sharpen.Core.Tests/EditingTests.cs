using Sharpen.Core.Compilation;
using Sharpen.Core.Editing;
using Sharpen.Core.Learning;
using Sharpen.Core.Projects;
using Sharpen.Core.Storage;

namespace Sharpen.Core.Tests;

public class CompletionTests
{
    private static readonly CompletionEngine Engine = new(TestSupport.Factory);

    private static CompletionList CompleteAtEnd(string code) =>
        Engine.Complete([new SourceFile("Program.cs", code)], "Program.cs", code.Length);

    private static string Labels(CompletionList list) => string.Join(", ", list.Items.Select(i => i.Label));

    [Fact]
    public void Lists_every_member_after_a_dot()
    {
        var result = CompleteAtEnd("Console.");

        Assert.True(result.Items.Any(i => i.Label == "WriteLine" && i.Kind == CompletionKind.Method), Labels(result));
        Assert.True(result.Items.Any(i => i.Label == "ReadLine"), Labels(result));
        Assert.True(result.Items.Any(i => i.Label == "Title" && i.Kind == CompletionKind.Property), Labels(result));
    }

    [Fact]
    public void Sharpens_own_internals_are_never_suggested()
    {
        var onObject = CompleteAtEnd("using Sharpen.Engine;\nvar hero = new GameObject(\"Hero\");\nhero.");
        var inScript = CompleteAtEnd("using Sharpen.Engine;\nclass Hero : MonoBehaviour\n{\n    void Start()\n    {\n        this.");

        Assert.Contains(onObject.Items, i => i.Label == "AddComponent");
        Assert.DoesNotContain(onObject.Items, i => i.Label is "Components" or "IsInScene" or "SceneValue");
        Assert.Contains(inScript.Items, i => i.Label == "StartCoroutine");
        Assert.DoesNotContain(inScript.Items, i => i.Label is "Awoken" or "Started" or "Live" or "EnabledChanged");
    }

    [Fact]
    public void Filters_by_the_typed_prefix_and_reports_the_replace_range()
    {
        var code = "Console.Wri";

        var result = CompleteAtEnd(code);

        Assert.All(result.Items, i => Assert.StartsWith("Wri", i.Label, StringComparison.OrdinalIgnoreCase));
        Assert.Contains(result.Items, i => i.Label == "WriteLine");
        Assert.Equal(code.Length - 3, result.Start);
        Assert.Equal(3, result.Length);
    }

    [Fact]
    public void Lists_instance_members_of_a_local()
    {
        var result = CompleteAtEnd("var name = \"Ada\";\nname.");

        Assert.True(result.Items.Any(i => i.Label == "Length" && i.Kind == CompletionKind.Property), Labels(result));
        Assert.True(result.Items.Any(i => i.Label == "ToUpper"), Labels(result));
        // Static members belong after the type name (string.IsNullOrEmpty), not after a value.
        Assert.DoesNotContain(result.Items, i => i.Label is "IsNullOrEmpty" or "Format");

        // The string's own members come before LINQ's extension methods.
        var labels = result.Items.Select(i => i.Label).ToList();
        Assert.True(labels.IndexOf("Length") < labels.IndexOf("Select"), Labels(result));
    }

    [Fact]
    public void Suggests_locals_and_keywords_in_scope()
    {
        var result = CompleteAtEnd("int total = 5;\nto");

        Assert.Equal("total", result.Items[0].Label);
        Assert.Equal(CompletionKind.Local, result.Items[0].Kind);
    }

    [Fact]
    public void Suggests_user_types_from_other_files()
    {
        var sources = new[]
        {
            new SourceFile("Program.cs", "var c = new Cust"),
            new SourceFile("Customer.cs", "public class Customer { public string Name { get; set; } = \"\"; }"),
        };

        var result = Engine.Complete(sources, "Program.cs", sources[0].Text.Length);

        Assert.Contains(result.Items, i => i.Label == "Customer" && i.Kind == CompletionKind.Class);
    }

    [Fact]
    public void Stays_quiet_inside_text_and_comments()
    {
        Assert.Empty(CompleteAtEnd("var s = \"Cons").Items);
        Assert.Empty(CompleteAtEnd("// Cons").Items);
    }
}

public class ParameterHintTests
{
    private static readonly ParameterHints Hints = new(TestSupport.Factory);

    private static ParameterHelp? HintAtEnd(string code) => Hints.Find([new SourceFile("Program.cs", code)], "Program.cs", code.Length);

    private static CallSignature Shown(ParameterHelp help) => help.Signatures[help.ActiveSignature];

    [Fact]
    public void Shows_every_way_to_call_a_method_from_its_open_bracket()
    {
        var help = HintAtEnd("Console.WriteLine(")!;

        Assert.True(help.Signatures.Count > 5);
        Assert.All(help.Signatures, s => Assert.Equal("void Console.WriteLine(", s.Prefix));
        Assert.Contains(help.Signatures, s => s.Parameters.Count == 1 && s.Parameters[0].EndsWith(" value", StringComparison.Ordinal));
        Assert.Equal(0, help.ActiveParameter);
    }

    [Fact]
    public void Follows_the_argument_being_typed_with_your_own_methods_and_defaults()
    {
        // The closing bracket is there already, as it is once the editor has added it.
        const string Code = """
            Hit(5, );
            void Hit(int damage, bool critical = false) { }
            """;
        var help = Hints.Find([new SourceFile("Program.cs", Code)], "Program.cs", Code.IndexOf(", ", StringComparison.Ordinal) + 2)!;

        Assert.Equal(1, help.ActiveParameter);
        Assert.Equal(new[] { "int damage", "bool critical = false" }, Shown(help).Parameters);
        Assert.Equal("void Hit(", Shown(help).Prefix);
    }

    [Fact]
    public void Uses_the_innermost_call_and_constructors()
    {
        Assert.Contains(HintAtEnd("Console.WriteLine(Math.Abs(")!.Signatures, s => s.Prefix == "int Math.Abs(");
        Assert.Contains(HintAtEnd("var names = new List<string>(")!.Signatures, s => s.Prefix == "List<string>(" && s.Parameters.Count == 0);
    }

    [Fact]
    public void Is_quiet_outside_a_calls_brackets()
    {
        Assert.Null(HintAtEnd("Console.WriteLine(\"Hi\");"));
        Assert.Null(HintAtEnd("var x = 1"));
    }
}

public class QuickFixTests
{
    private static readonly QuickFixes Fixes = new(TestSupport.Factory);

    private static QuickFix Fix(string code, string errorId, string title)
    {
        var sources = new[] { new SourceFile("Program.cs", code) };
        var problem = TestSupport.Compiler.Analyze(sources).First(d => d.Id == errorId);
        var fixes = Fixes.For(sources, problem);
        return fixes.FirstOrDefault(f => f.Title == title)
            ?? throw new Xunit.Sdk.XunitException($"No \"{title}\" among: {string.Join(" | ", fixes.Select(f => f.Title))}");
    }

    private static string Fixed(string code, string errorId, string title)
    {
        var result = Fix(code, errorId, title).Edits
            .OrderByDescending(e => e.Start)
            .Aggregate(code, (text, edit) => text[..edit.Start] + edit.NewText + text[(edit.Start + edit.Length)..]);
        Assert.DoesNotContain(TestSupport.Compiler.Analyze([new SourceFile("Program.cs", result)]), d => d.Severity == IssueSeverity.Error);
        return result;
    }

    [Fact]
    public void Adds_the_missing_using()
    {
        Assert.Equal(
            "using System.Text;\nvar builder = new StringBuilder();\nConsole.WriteLine(builder);",
            Fixed("var builder = new StringBuilder();\nConsole.WriteLine(builder);", "CS0246", "Add using System.Text;"));
        Assert.StartsWith("using Sharpen.Engine;\n", Fixed("var hero = new GameObject(\"Hero\");", "CS0246", "Add using Sharpen.Engine;"), StringComparison.Ordinal);
    }

    [Fact]
    public void Fixes_misspelt_names()
    {
        Assert.Equal("Console.WriteLine(\"Hi\");", Fixed("Console.WriteLin(\"Hi\");", "CS0117", "Change to WriteLine"));
        Assert.Equal("var health = 10;\nConsole.WriteLine(health);", Fixed("var health = 10;\nConsole.WriteLine(helth);", "CS0103", "Change to health"));
    }

    [Fact]
    public void Creates_a_method_that_is_called_but_not_written()
    {
        Assert.Equal(
            """
            var hp = 10;
            Heal(hp, 5);
            Console.WriteLine(hp);

            void Heal(int hp, int value2)
            {
                throw new NotImplementedException();
            }
            """.ReplaceLineEndings("\n"),
            Fixed("var hp = 10;\nHeal(hp, 5);\nConsole.WriteLine(hp);", "CS0103", "Create method Heal"));

        Assert.Equal(
            """
            var hero = new Hero();
            hero.Heal(5);

            class Hero
            {
                public int Hp { get; set; }

                public void Heal(int value)
                {
                    throw new NotImplementedException();
                }
            }
            """.ReplaceLineEndings("\n"),
            Fixed("var hero = new Hero();\nhero.Heal(5);\n\nclass Hero\n{\n    public int Hp { get; set; }\n}", "CS1061", "Create method Heal"));
    }
}

public class AnalyzeTests
{
    [Fact]
    public void Reports_errors_without_building()
    {
        var diagnostics = TestSupport.Compiler.Analyze([new SourceFile("Program.cs", "Console.WriteLine(\"Hi\")")]);

        Assert.Contains(diagnostics, d => d.Id == "CS1002" && d.Line == 1);
    }

    [Fact]
    public void Clean_code_has_no_errors()
    {
        var diagnostics = TestSupport.Compiler.Analyze([new SourceFile("Program.cs", "Console.WriteLine(1);")]);

        Assert.DoesNotContain(diagnostics, d => d.Severity == IssueSeverity.Error);
    }
}

public sealed class BackupTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "sharpen-backup-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private (BackupService Backup, JsonProjectStore Projects, ProgressService Progress) CreateApp(string name)
    {
        var root = Path.Combine(_directory, name);
        var projects = new JsonProjectStore(Path.Combine(root, "projects"));
        var progress = new ProgressService(new JsonProgressStore(Path.Combine(root, "progress.json")), new CurriculumCatalog(), new LessonLibrary(), TimeProvider.System);
        return (new BackupService(projects, progress), projects, progress);
    }

    [Fact]
    public async Task A_backup_restores_projects_and_progress_on_another_install()
    {
        var oldPhone = CreateApp("old");
        await oldPhone.Projects.SaveAsync(ProjectTemplates.Create(ProjectTemplates.TextAdventure, "Emberfall"));
        await oldPhone.Progress.CompleteLessonAsync("1.1.1");
        var json = await oldPhone.Backup.CreateAsync();

        var newPhone = CreateApp("new");
        var summary = await newPhone.Backup.RestoreAsync(json);

        Assert.Equal(1, summary.ProjectCount);
        Assert.Equal("Emberfall", Assert.Single(await newPhone.Projects.ListAsync()).Name);
        Assert.True(await newPhone.Progress.IsLessonCompleteAsync("1.1.1"));
    }

    [Fact]
    public async Task Other_files_are_rejected()
    {
        var app = CreateApp("app");

        await app.Progress.CompleteLessonAsync("1.1.1");

        await Assert.ThrowsAsync<InvalidDataException>(() => app.Backup.RestoreAsync("not a backup"));
        await Assert.ThrowsAsync<InvalidDataException>(() => app.Backup.RestoreAsync("{}"));
        await Assert.ThrowsAsync<InvalidDataException>(() => app.Backup.RestoreAsync("{\"name\":\"My project\",\"files\":[]}"));
        Assert.True(await app.Progress.IsLessonCompleteAsync("1.1.1"), "A rejected file must not touch existing progress.");
    }
}
