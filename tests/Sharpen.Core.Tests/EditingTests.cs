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
