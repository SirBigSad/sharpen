using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Sharpen.Core.Learning;
using Sharpen.Core.Projects;
using Sharpen.Core.Sync;

namespace Sharpen.Core.Tests;

/// <summary>A remote held in memory, with the same rules as GitHub: every write must name the version it replaces.</summary>
internal sealed class InMemoryRemote : ISyncRemote
{
    private readonly Dictionary<string, byte[]> _files = new(StringComparer.Ordinal);

    public int Writes { get; private set; }

    public string Description => "test/remote";

    public Task<IReadOnlyList<RemoteFile>> ListAsync(string folder, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<RemoteFile>>(_files
            .Where(f => f.Key.StartsWith(folder + "/", StringComparison.Ordinal))
            .Select(f => new RemoteFile(f.Key[(folder.Length + 1)..], Sha(f.Value)))
            .ToList());

    public Task<RemoteContent?> GetAsync(string path, CancellationToken cancellationToken) =>
        Task.FromResult(_files.TryGetValue(path, out var bytes) ? new RemoteContent(bytes, Sha(bytes)) : null);

    public Task<string> PutAsync(string path, byte[] bytes, string? expectedSha, string message, CancellationToken cancellationToken)
    {
        var current = _files.TryGetValue(path, out var existing) ? Sha(existing) : null;
        if (current != expectedSha)
        {
            throw new SyncConflictException("Changed meanwhile.");
        }

        _files[path] = bytes;
        Writes++;
        return Task.FromResult(Sha(bytes));
    }

    public Task DeleteAsync(string path, string expectedSha, string message, CancellationToken cancellationToken)
    {
        if (!_files.TryGetValue(path, out var existing) || Sha(existing) != expectedSha)
        {
            throw new SyncConflictException("Changed meanwhile.");
        }

        _files.Remove(path);
        Writes++;
        return Task.CompletedTask;
    }

    private static string Sha(byte[] bytes) => Convert.ToHexStringLower(SHA1.HashData(bytes));
}

/// <summary>Passes calls through until a set number of writes, then fails every write as a dropped connection does.</summary>
internal sealed class DroppingRemote(ISyncRemote inner, int writesBeforeDrop) : ISyncRemote
{
    private int _writes;

    public string Description => inner.Description;

    public Task<IReadOnlyList<RemoteFile>> ListAsync(string folder, CancellationToken cancellationToken) =>
        inner.ListAsync(folder, cancellationToken);

    public Task<RemoteContent?> GetAsync(string path, CancellationToken cancellationToken) => inner.GetAsync(path, cancellationToken);

    public Task<string> PutAsync(string path, byte[] bytes, string? expectedSha, string message, CancellationToken cancellationToken)
    {
        CountWrite();
        return inner.PutAsync(path, bytes, expectedSha, message, cancellationToken);
    }

    public Task DeleteAsync(string path, string expectedSha, string message, CancellationToken cancellationToken)
    {
        CountWrite();
        return inner.DeleteAsync(path, expectedSha, message, cancellationToken);
    }

    private void CountWrite()
    {
        if (++_writes > writesBeforeDrop)
        {
            throw new SyncException("Couldn't reach GitHub. Check the internet connection and try again.");
        }
    }
}

/// <summary>One phone or PC: its own folder, projects, progress and sync engine.</summary>
internal sealed class Device
{
    public Device(string root, string name)
    {
        Name = name;
        Projects = new JsonProjectStore(Path.Combine(root, name, "projects"));
        Progress = new ProgressService(new JsonProgressStore(Path.Combine(root, name, "progress.json")), new CurriculumCatalog(), new LessonLibrary(), TimeProvider.System);
        Sync = new SyncEngine(Projects, Progress, new JsonSyncStateStore(Path.Combine(root, name, "sync-state.json")), TimeProvider.System);
    }

    public string Name { get; }

    public JsonProjectStore Projects { get; }

    public ProgressService Progress { get; }

    public SyncEngine Sync { get; }

    public Task<SyncReport> SyncAsync(ISyncRemote remote) => Sync.SyncAsync(remote, Name);

    public async Task<CodeProject> CreateAsync(string name, string code)
    {
        var project = new CodeProject { Id = CodeProject.NewId(), Name = name, Files = [new CodeFile { Name = "Program.cs", Text = code }] };
        await Projects.SaveAsync(project);
        return project;
    }

    public async Task EditAsync(string id, string code)
    {
        var project = (await Projects.LoadAsync(id))!;
        project.Files[0].Text = code;
        await Projects.SaveAsync(project);
    }

    public async Task<IReadOnlyList<CodeProject>> AllAsync()
    {
        var all = new List<CodeProject>();
        foreach (var summary in await Projects.ListAsync())
        {
            all.Add((await Projects.LoadAsync(summary.Id))!);
        }

        return all;
    }
}

public sealed class SyncEngineTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "sharpen-sync-" + Guid.NewGuid().ToString("N"));
    private readonly InMemoryRemote _remote = new();

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    private Device NewDevice(string name) => new(_root, name);

    [Fact]
    public async Task Projects_and_progress_reach_a_second_device()
    {
        var phone = NewDevice("Phone");
        var pc = NewDevice("PC");
        await phone.CreateAsync("Emberfall", "Console.WriteLine(\"Hi\");");
        await phone.Progress.CompleteLessonAsync("1.1.1");

        await phone.SyncAsync(_remote);
        var report = await pc.SyncAsync(_remote);

        var project = Assert.Single(await pc.AllAsync());
        Assert.Equal("Emberfall", project.Name);
        Assert.Equal("Console.WriteLine(\"Hi\");", project.Files[0].Text);
        Assert.True(await pc.Progress.IsLessonCompleteAsync("1.1.1"));
        Assert.Contains(project.Id, report.ChangedProjectIds);
    }

    [Fact]
    public async Task Syncing_again_without_changes_writes_nothing()
    {
        var phone = NewDevice("Phone");
        var pc = NewDevice("PC");
        await phone.CreateAsync("Emberfall", "// v1");
        await phone.Progress.CompleteLessonAsync("1.1.1");
        await phone.SyncAsync(_remote);
        await pc.SyncAsync(_remote);
        var writes = _remote.Writes;

        var again = await phone.SyncAsync(_remote);
        await pc.SyncAsync(_remote);

        Assert.Equal(writes, _remote.Writes);
        Assert.False(again.ChangedAnything);
    }

    [Fact]
    public async Task Edits_and_deletions_travel_both_ways()
    {
        var phone = NewDevice("Phone");
        var pc = NewDevice("PC");
        var project = await phone.CreateAsync("Emberfall", "// v1");
        await phone.SyncAsync(_remote);
        await pc.SyncAsync(_remote);

        await pc.EditAsync(project.Id, "// v2 from the PC");
        await pc.SyncAsync(_remote);
        await phone.SyncAsync(_remote);
        Assert.Equal("// v2 from the PC", (await phone.Projects.LoadAsync(project.Id))!.Files[0].Text);

        await phone.Projects.DeleteAsync(project.Id);
        await phone.SyncAsync(_remote);
        var report = await pc.SyncAsync(_remote);
        Assert.Empty(await pc.AllAsync());
        Assert.Equal(1, report.Deleted);
    }

    [Fact]
    public async Task Edits_on_both_devices_keep_both_versions()
    {
        var phone = NewDevice("Phone");
        var pc = NewDevice("PC");
        var project = await phone.CreateAsync("Emberfall", "// v1");
        await phone.SyncAsync(_remote);
        await pc.SyncAsync(_remote);

        await phone.EditAsync(project.Id, "// phone version");
        await pc.EditAsync(project.Id, "// PC version");
        await phone.SyncAsync(_remote);
        var report = await pc.SyncAsync(_remote);
        await phone.SyncAsync(_remote);

        Assert.Equal(1, report.Conflicts);
        foreach (var device in new[] { phone, pc })
        {
            var all = await device.AllAsync();
            Assert.Equal(2, all.Count);
            Assert.Equal("// phone version", all.Single(p => p.Id == project.Id).Files[0].Text);
            var copy = all.Single(p => p.Id != project.Id);
            Assert.Equal("// PC version", copy.Files[0].Text);
            Assert.Equal("Emberfall (PC copy)", copy.Name);
        }
    }

    [Fact]
    public async Task A_deletion_never_wins_over_an_edit()
    {
        var phone = NewDevice("Phone");
        var pc = NewDevice("PC");
        var project = await phone.CreateAsync("Emberfall", "// v1");
        await phone.SyncAsync(_remote);
        await pc.SyncAsync(_remote);

        await phone.Projects.DeleteAsync(project.Id);
        await pc.EditAsync(project.Id, "// still wanted");
        await pc.SyncAsync(_remote);
        await phone.SyncAsync(_remote);

        Assert.Equal("// still wanted", (await phone.Projects.LoadAsync(project.Id))!.Files[0].Text);
    }

    [Fact]
    public async Task A_sync_cut_short_remembers_what_already_went_up()
    {
        var phone = NewDevice("Phone");
        await phone.CreateAsync("Emberfall", "// v1");
        await phone.CreateAsync("Ashen Road", "// v1");

        await Assert.ThrowsAsync<SyncException>(() => phone.SyncAsync(new DroppingRemote(_remote, writesBeforeDrop: 1)));
        var uploaded = Assert.Single(await _remote.ListAsync(SyncEngine.ProjectsFolder, default)).Name[..^".json".Length];
        await phone.EditAsync(uploaded, "// v2");
        var report = await phone.SyncAsync(_remote);

        Assert.Equal(0, report.Conflicts);
        Assert.Equal(2, (await phone.AllAsync()).Count);
        var remoteCopy = await _remote.GetAsync($"{SyncEngine.ProjectsFolder}/{uploaded}.json", default);
        Assert.Contains("// v2", Encoding.UTF8.GetString(remoteCopy!.Bytes), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Progress_from_both_devices_is_combined()
    {
        var phone = NewDevice("Phone");
        var pc = NewDevice("PC");
        await phone.Progress.CompleteLessonAsync("1.1.1");
        await pc.Progress.CompleteLessonAsync("1.1.2");
        await pc.Progress.MarkExercisePassedAsync("1.1.2.e1");

        await phone.SyncAsync(_remote);
        await pc.SyncAsync(_remote);
        await phone.SyncAsync(_remote);

        foreach (var device in new[] { phone, pc })
        {
            Assert.True(await device.Progress.IsLessonCompleteAsync("1.1.1"));
            Assert.True(await device.Progress.IsLessonCompleteAsync("1.1.2"));
            Assert.True(await device.Progress.IsExercisePassedAsync("1.1.2.e1"));
        }
    }

    [Fact]
    public async Task Starting_over_reaches_the_other_device()
    {
        var phone = NewDevice("Phone");
        var pc = NewDevice("PC");
        await phone.Progress.CompleteLessonAsync("1.1.1");
        await phone.SyncAsync(_remote);
        await pc.SyncAsync(_remote);

        await phone.Progress.StartOverAsync();
        await phone.SyncAsync(_remote);
        await pc.SyncAsync(_remote);

        Assert.Equal(0, await pc.Progress.CompletedLessonCountAsync());
        Assert.Equal(0, await phone.Progress.CompletedLessonCountAsync());
    }
}

public class ProgressMergerTests
{
    private static ReviewCardState Card(int dueDay, int repetitions) =>
        new() { CardId = "c", LessonId = "1.1.1", Due = new DateOnly(2026, 12, dueDay), Repetitions = repetitions, IntervalDays = dueDay };

    [Fact]
    public void Merging_is_the_same_in_either_order_and_twice()
    {
        var a = new ProgressData { CourseEdition = CourseEditions.Current, CompletedLessons = { "1.1.1" }, LessonSteps = { ["1.1.2"] = LessonStep.Practice }, ReviewCards = { ["c"] = Card(3, 1) } };
        var b = new ProgressData { CourseEdition = CourseEditions.Current, PassedExercises = { "1.1.2.e1" }, LessonSteps = { ["1.1.2"] = LessonStep.Examples }, ReviewCards = { ["c"] = Card(9, 2) } };

        var ab = ProgressMerger.Merge(a, b);

        Assert.True(ProgressMerger.AreEqual(ab, ProgressMerger.Merge(b, a)));
        Assert.True(ProgressMerger.AreEqual(ab, ProgressMerger.Merge(ab, b)));
        Assert.Equal(LessonStep.Practice, ab.LessonSteps["1.1.2"]);
        Assert.Equal(2, ab.ReviewCards["c"].Repetitions);
        Assert.Contains("1.1.2.e1", ab.PassedExercises);
    }

    [Fact]
    public void A_finished_lesson_forgets_its_saved_step()
    {
        var a = new ProgressData { CourseEdition = CourseEditions.Current, CompletedLessons = { "1.1.1" } };
        var b = new ProgressData { CourseEdition = CourseEditions.Current, LessonSteps = { ["1.1.1"] = LessonStep.Debug } };

        Assert.Empty(ProgressMerger.Merge(a, b).LessonSteps);
    }

    [Fact]
    public void The_newer_fresh_start_wins()
    {
        var old = new ProgressData { CourseEdition = CourseEditions.Current, CompletedLessons = { "1.1.1", "1.1.2" } };
        var fresh = new ProgressData { CourseEdition = CourseEditions.Current, ResetAt = DateTimeOffset.UtcNow, CompletedLessons = { "1.1.1" } };

        var merged = ProgressMerger.Merge(old, fresh);

        Assert.Equal(new[] { "1.1.1" }, merged.CompletedLessons);
    }
}

public class GitHubSyncRemoteTests
{
    private static readonly GitHubRepository Repo = new("ada", "sharpen-sync", IsPrivate: true);

    private sealed class StubHandler(Func<HttpRequestMessage, string?, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<(HttpMethod Method, string Path, string? Body)> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add((request.Method, request.RequestUri!.AbsolutePath, body));
            return respond(request, body);
        }
    }

    private sealed class FailingHandler(Exception failure) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromException<HttpResponseMessage>(failure);
    }

    private static HttpResponseMessage Json(HttpStatusCode status, string json) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    [Fact]
    public async Task Files_are_listed_and_read()
    {
        var content = Convert.ToBase64String(Encoding.UTF8.GetBytes("{\"id\":\"abc\"}"));
        var handler = new StubHandler((request, _) => request.RequestUri!.AbsolutePath switch
        {
            "/repos/ada/sharpen-sync/contents/projects" => Json(HttpStatusCode.OK,
                """[{"type":"file","name":"abc.json","sha":"s1"},{"type":"dir","name":"old","sha":"s2"}]"""),
            "/repos/ada/sharpen-sync/contents/projects/abc.json" => Json(HttpStatusCode.OK,
                $$"""{"sha":"s1","encoding":"base64","content":"{{content[..4]}}\n{{content[4..]}}"}"""),
            _ => Json(HttpStatusCode.NotFound, "{}"),
        });
        var remote = new GitHubSyncRemote(new HttpClient(handler), Repo, "token");

        var files = await remote.ListAsync("projects", default);
        var file = await remote.GetAsync("projects/abc.json", default);

        Assert.Equal(new RemoteFile("abc.json", "s1"), Assert.Single(files));
        Assert.Equal("{\"id\":\"abc\"}", Encoding.UTF8.GetString(file!.Bytes));
        Assert.Null(await remote.GetAsync("progress.json", default));
        Assert.Empty(await remote.ListAsync("missing", default));
    }

    [Fact]
    public async Task Writes_name_the_version_they_replace()
    {
        var handler = new StubHandler((_, _) => Json(HttpStatusCode.OK, """{"content":{"sha":"new-sha"}}"""));
        var remote = new GitHubSyncRemote(new HttpClient(handler), Repo, "token");

        var sha = await remote.PutAsync("progress.json", [1, 2, 3], "old-sha", "Sharpen sync", default);

        Assert.Equal("new-sha", sha);
        var (method, path, body) = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Put, method);
        Assert.Equal("/repos/ada/sharpen-sync/contents/progress.json", path);
        using var json = JsonDocument.Parse(body!);
        Assert.Equal("old-sha", json.RootElement.GetProperty("sha").GetString());
        Assert.Equal("AQID", json.RootElement.GetProperty("content").GetString());
    }

    [Fact]
    public async Task Failures_become_plain_english()
    {
        var unauthorised = new GitHubSyncRemote(new HttpClient(new StubHandler((_, _) => Json(HttpStatusCode.Unauthorized, "{}"))), Repo, "token");
        var conflicted = new GitHubSyncRemote(new HttpClient(new StubHandler((_, _) => Json(HttpStatusCode.Conflict, "{}"))), Repo, "token");

        var error = await Assert.ThrowsAsync<SyncException>(() => unauthorised.ListAsync("projects", default));
        await Assert.ThrowsAsync<SyncConflictException>(() => conflicted.PutAsync("progress.json", [1], "sha", "m", default));

        Assert.Contains("token", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Lost_connections_become_plain_english()
    {
        Exception[] failures =
        [
            new HttpRequestException("No such host is known."),
            new WebException("Software caused connection abort"),
            new IOException("The response ended prematurely."),
            new TaskCanceledException("The request timed out."),
        ];

        foreach (var failure in failures)
        {
            var remote = new GitHubSyncRemote(new HttpClient(new FailingHandler(failure)), Repo, "token");

            var error = await Assert.ThrowsAsync<SyncException>(() => remote.PutAsync("progress.json", [1], null, "m", default));

            Assert.StartsWith("Couldn't reach GitHub.", error.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task Stopping_a_sync_is_not_a_lost_connection()
    {
        var remote = new GitHubSyncRemote(new HttpClient(new FailingHandler(new TaskCanceledException())), Repo, "token");
        using var stop = new CancellationTokenSource();
        await stop.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => remote.ListAsync("projects", stop.Token));
    }

    [Fact]
    public async Task Connecting_finds_the_owner_from_the_token()
    {
        var handler = new StubHandler((request, _) => request.RequestUri!.AbsolutePath switch
        {
            "/user" => Json(HttpStatusCode.OK, """{"login":"ada"}"""),
            "/repos/ada/sharpen-sync" => Json(HttpStatusCode.OK, """{"full_name":"ada/sharpen-sync","private":true}"""),
            _ => Json(HttpStatusCode.NotFound, "{}"),
        });

        var repo = await GitHubSyncRemote.ConnectAsync(new HttpClient(handler), "sharpen-sync", "token");

        Assert.Equal(Repo, repo);
        await Assert.ThrowsAsync<SyncException>(() => GitHubSyncRemote.ConnectAsync(new HttpClient(handler), "ada/missing", "token"));
    }
}
