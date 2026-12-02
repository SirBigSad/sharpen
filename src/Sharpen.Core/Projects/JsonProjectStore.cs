using System.Text.Json;
using Sharpen.Core.Storage;

namespace Sharpen.Core.Projects;

public interface IProjectStore
{
    Task<IReadOnlyList<ProjectSummary>> ListAsync(CancellationToken cancellationToken = default);

    Task<CodeProject?> LoadAsync(string id, CancellationToken cancellationToken = default);

    /// <summary>Saves an edit and stamps the project as just updated.</summary>
    Task SaveAsync(CodeProject project, CancellationToken cancellationToken = default);

    /// <summary>Saves a project exactly as given, keeping its timestamps: for sync and restoring backups.</summary>
    Task ImportAsync(CodeProject project, CancellationToken cancellationToken = default);

    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}

/// <summary>Keeps each project in its own JSON file inside the app's private storage.</summary>
public sealed class JsonProjectStore : IProjectStore
{
    private readonly string _directory;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonProjectStore(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = directory;
        Directory.CreateDirectory(directory);
    }

    public async Task<IReadOnlyList<ProjectSummary>> ListAsync(CancellationToken cancellationToken = default)
    {
        var summaries = new List<ProjectSummary>();
        foreach (var path in Directory.EnumerateFiles(_directory, "*.json"))
        {
            var project = await ReadAsync(path, cancellationToken).ConfigureAwait(false);
            if (project is not null)
            {
                summaries.Add(new ProjectSummary(project.Id, project.Name, project.Template, project.Files.Count, project.UpdatedAt));
            }
        }

        return summaries.OrderByDescending(s => s.UpdatedAt).ToList();
    }

    public Task<CodeProject?> LoadAsync(string id, CancellationToken cancellationToken = default) =>
        ReadAsync(PathFor(id), cancellationToken);

    public Task SaveAsync(CodeProject project, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        project.UpdatedAt = DateTimeOffset.UtcNow;
        return ImportAsync(project, cancellationToken);
    }

    public async Task ImportAsync(CodeProject project, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await AtomicFile.WriteJsonAsync(PathFor(project.Id), project, SharpenJsonContext.Default.CodeProject, cancellationToken)
                .ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            File.Delete(PathFor(id));
        }
        finally
        {
            _lock.Release();
        }
    }

    private string PathFor(string id)
    {
        if (!CodeProject.IsValidId(id))
        {
            throw new ArgumentException($"'{id}' is not a valid project id.", nameof(id));
        }

        return Path.Combine(_directory, id + ".json");
    }

    private static async Task<CodeProject?> ReadAsync(string path, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync(stream, SharpenJsonContext.Default.CodeProject, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (JsonException)
        {
            // A damaged file shouldn't take the whole project list down with it.
            return null;
        }
    }
}
