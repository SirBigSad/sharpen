using Sharpen.Core.Execution;
using Sharpen.Core.Learning;
using Sharpen.Core.Projects;

namespace Sharpen.Core.Tests;

public sealed class ProjectTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "sharpen-tests-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public async Task Projects_saved_before_packages_and_saved_input_existed_load_with_none()
    {
        var store = new JsonProjectStore(_directory);
        var project = ProjectTemplates.Create(ProjectTemplates.TextAdventure, "Emberfall");
        await store.SaveAsync(project);
        var file = Directory.GetFiles(_directory, "*.json").Single(f => Path.GetFileNameWithoutExtension(f) == project.Id);
        var json = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file))!.AsObject();
        Assert.True(json.Remove("packages"));
        Assert.True(json.Remove("savedInput"));
        File.WriteAllText(file, json.ToJsonString());

        var loaded = await store.LoadAsync(project.Id);

        Assert.NotNull(loaded);
        Assert.Empty(loaded.Packages);
        Assert.Empty(loaded.SavedInput);
    }

    [Fact]
    public async Task Saved_input_round_trips_and_is_typed_in_only_while_on()
    {
        var store = new JsonProjectStore(_directory);
        var project = ProjectTemplates.Create(ProjectTemplates.TextAdventure, "Emberfall");
        project.SavedInput = ["north", "", "take sword"];
        await store.SaveAsync(project);

        var loaded = await store.LoadAsync(project.Id);

        Assert.NotNull(loaded);
        Assert.Equal(["north", "", "take sword"], loaded.SavedInput);
        Assert.Empty(loaded.InputForRun());
        loaded.UseSavedInput = true;
        Assert.Equal(3, loaded.InputForRun().Count);
    }

    [Fact]
    public async Task Projects_round_trip_through_the_store()
    {
        var store = new JsonProjectStore(_directory);
        var project = ProjectTemplates.Create(ProjectTemplates.TextAdventure, "Emberfall");

        await store.SaveAsync(project);
        var loaded = await store.LoadAsync(project.Id);
        var list = await store.ListAsync();

        Assert.NotNull(loaded);
        Assert.Equal("Emberfall", loaded.Name);
        Assert.Equal(project.Files.Count, loaded.Files.Count);
        Assert.Equal(project.Files[1].Text, loaded.Files[1].Text);
        Assert.Single(list);
    }

    [Fact]
    public async Task Deleted_projects_disappear()
    {
        var store = new JsonProjectStore(_directory);
        var project = ProjectTemplates.Create(ProjectTemplates.Scratchpad, "Scratch");
        await store.SaveAsync(project);

        await store.DeleteAsync(project.Id);

        Assert.Null(await store.LoadAsync(project.Id));
    }

    [Fact]
    public async Task Unsafe_ids_are_rejected()
    {
        var store = new JsonProjectStore(_directory);

        await Assert.ThrowsAsync<ArgumentException>(() => store.LoadAsync("../outside"));
    }

    [Theory]
    [InlineData(ProjectTemplates.ConsoleApp)]
    [InlineData(ProjectTemplates.ClassLibrary)]
    [InlineData(ProjectTemplates.TextAdventure)]
    [InlineData(ProjectTemplates.GameScreen)]
    [InlineData(ProjectTemplates.Scratchpad)]
    public async Task Every_template_compiles_and_runs(string templateKey)
    {
        var project = ProjectTemplates.Create(templateKey, "Test");
        var compiled = TestSupport.Compiler.Compile(project.ToSources());
        Assert.True(compiled.Succeeded, string.Join("\n", compiled.Diagnostics.Select(d => d.Message)));

        var session = new ProgramRunner().Start(compiled.Image!, new RunOptions { Input = ["Ada"], Interactive = false, Files = project.DataFiles() });

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
    }

    [Fact]
    public async Task Text_adventure_plays_through_its_map()
    {
        var project = ProjectTemplates.Create(ProjectTemplates.TextAdventure, "Emberfall");
        var compiled = TestSupport.Compiler.Compile(project.ToSources());

        var session = new ProgramRunner().Start(compiled.Image!, new RunOptions
        {
            Input = ["take torch", "go north", "e", "take rusty sword", "i", "fly", "quit"],
            Interactive = false,
        });
        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));

        var output = session.StandardOutput;
        Assert.Contains("You take the torch.", output);
        Assert.Contains("Abandoned camp", output);
        Assert.Contains("You're carrying: torch, rusty sword.", output);
        Assert.Contains("You don't know how to 'fly'.", output);
        Assert.EndsWith("Farewell, adventurer.", output.TrimEnd());
    }

    [Fact]
    public async Task Progress_survives_a_restart_and_feeds_the_review_deck()
    {
        var path = Path.Combine(_directory, "progress.json");
        var catalog = new CurriculumCatalog();
        var library = new LessonLibrary();

        var first = new ProgressService(new JsonProgressStore(path), catalog, library, TimeProvider.System);
        await first.MarkExercisePassedAsync("1.1.1.e1");
        await first.CompleteLessonAsync("1.1.1");

        var second = new ProgressService(new JsonProgressStore(path), catalog, library, TimeProvider.System);

        Assert.True(await second.IsLessonCompleteAsync("1.1.1"));
        Assert.True(await second.IsExercisePassedAsync("1.1.1.e1"));
        Assert.Equal("1.1.2", (await second.NextLessonAsync())?.Lesson.Id);
        Assert.Empty(await second.DueCardsAsync());
    }

    [Fact]
    public async Task Progress_saved_before_practice_history_and_notes_still_loads()
    {
        var path = Path.Combine(_directory, "progress.json");
        Directory.CreateDirectory(_directory);
        await File.WriteAllTextAsync(path, """
            {
              "completedLessons": ["1.1.1"],
              "passedExercises": ["1.1.1.e1"],
              "lessonSteps": {},
              "reviewCards": {}
            }
            """);
        var progress = new ProgressService(new JsonProgressStore(path), new CurriculumCatalog(), new LessonLibrary(), TimeProvider.System);

        Assert.Equal(0, (await progress.DailyAsync()).Done);
        Assert.Empty(await progress.SavedLessonsAsync());

        await progress.MarkExercisePassedAsync("1.1.2.e1");
        await progress.SaveNoteAsync("1.1.1", "Remember this.");

        Assert.Equal(1, (await progress.DailyAsync()).Done);
        Assert.Single(await progress.SavedLessonsAsync());
    }
}
