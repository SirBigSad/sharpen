using System.Text.Json;
using Sharpen.Core.Learning;
using Sharpen.Core.Projects;

namespace Sharpen.Core.Storage;

/// <summary>Everything worth keeping, in one file: every project plus all learning progress.</summary>
public sealed class BackupData
{
    public const int CurrentVersion = 1;

    /// <summary>Marks a file as a Sharpen backup, so another JSON file can never be restored by mistake.</summary>
    public const string FormatName = "sharpen-backup";

    /// <summary>Null when read from a file that isn't a backup; <see cref="FormatName"/> in every backup.</summary>
    public string? Format { get; init; }

    public int Version { get; init; } = CurrentVersion;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public List<CodeProject> Projects { get; init; } = [];

    public ProgressData Progress { get; init; } = new();
}

public sealed record RestoreSummary(int ProjectCount, int CompletedLessonCount);

/// <summary>Creates and restores backups, so a new phone or a reinstall never loses work.</summary>
public sealed class BackupService(IProjectStore projects, ProgressService progress)
{
    public async Task<string> CreateAsync(CancellationToken cancellationToken = default)
    {
        var backup = new BackupData
        {
            Format = BackupData.FormatName,
            Progress = await progress.ExportAsync().ConfigureAwait(false),
        };
        foreach (var summary in await projects.ListAsync(cancellationToken).ConfigureAwait(false))
        {
            if (await projects.LoadAsync(summary.Id, cancellationToken).ConfigureAwait(false) is { } project)
            {
                backup.Projects.Add(project);
            }
        }

        return JsonSerializer.Serialize(backup, SharpenJsonContext.Default.BackupData);
    }

    /// <summary>Adds the backup's projects (replacing any with the same id) and replaces learning progress.</summary>
    /// <exception cref="InvalidDataException">The text isn't a Sharpen backup.</exception>
    public async Task<RestoreSummary> RestoreAsync(string json, CancellationToken cancellationToken = default)
    {
        BackupData? backup;
        try
        {
            backup = JsonSerializer.Deserialize(json, SharpenJsonContext.Default.BackupData);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("That file isn't a Sharpen backup.", exception);
        }

        if (backup?.Format != BackupData.FormatName)
        {
            throw new InvalidDataException("That file isn't a Sharpen backup.");
        }

        if (backup.Version > BackupData.CurrentVersion)
        {
            throw new InvalidDataException("That backup was made by a newer version of Sharpen. Update the app first.");
        }

        // Check everything before changing anything, so a damaged backup can't half-restore.
        if (backup.Projects.Any(p => p is null || !CodeProject.IsValidId(p.Id) || p.Files is null))
        {
            throw new InvalidDataException("That backup is damaged: one of its projects can't be read.");
        }

        foreach (var project in backup.Projects)
        {
            await projects.ImportAsync(project, cancellationToken).ConfigureAwait(false);
        }

        await progress.ReplaceAsync(backup.Progress).ConfigureAwait(false);
        return new RestoreSummary(backup.Projects.Count, backup.Progress.CompletedLessons.Count);
    }
}
