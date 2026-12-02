using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Sharpen.Core.Learning;
using Sharpen.Core.Projects;
using Sharpen.Core.Storage;

namespace Sharpen.Core.Sync;

/// <summary>What one sync did.</summary>
/// <param name="ChangedProjectIds">Projects that were added, replaced or deleted on this device.</param>
public sealed record SyncReport(int Uploaded, int Downloaded, int Deleted, int Conflicts, IReadOnlySet<string> ChangedProjectIds)
{
    public bool ChangedAnything => Uploaded + Downloaded + Deleted + Conflicts > 0;
}

/// <summary>
/// Two-way sync of projects and progress with a remote store.
/// </summary>
/// <remarks>
/// Each project is one file, <c>projects/&lt;id&gt;.json</c>. Comparing both sides with the last sync tells
/// what happened to it: changed here (upload), changed there (download), deleted on one side, or changed on
/// both. Nothing is ever lost: when both sides changed, this device's version is kept as a copy and the
/// other side's version takes the original's place. Progress is one file, <c>progress.json</c>, merged with
/// <see cref="ProgressMerger"/> so both devices end up with everything either has done.
/// </remarks>
public sealed class SyncEngine(IProjectStore projects, ProgressService progress, ISyncStateStore stateStore, TimeProvider clock)
{
    public const string ProjectsFolder = "projects";
    public const string ProgressPath = "progress.json";

    private readonly IProjectStore _projects = projects;
    private readonly ProgressService _progress = progress;
    private readonly ISyncStateStore _stateStore = stateStore;
    private readonly TimeProvider _clock = clock;
    private readonly SemaphoreSlim _running = new(1, 1);

    /// <param name="deviceName">Names this device in commit messages and conflict copies.</param>
    public async Task<SyncReport> SyncAsync(ISyncRemote remote, string deviceName, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(remote);
        await _running.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var run = new Run(this, remote, deviceName, await _stateStore.LoadAsync(remote.Description, cancellationToken).ConfigureAwait(false));
            await run.SyncProjectsAsync(cancellationToken).ConfigureAwait(false);
            await run.SyncProgressAsync(cancellationToken).ConfigureAwait(false);
            return run.Report();
        }
        finally
        {
            _running.Release();
        }
    }

    internal static byte[] Serialize(CodeProject project) =>
        JsonSerializer.SerializeToUtf8Bytes(project, SharpenJsonContext.Default.CodeProject);

    internal static string Hash(byte[] bytes) => Convert.ToHexStringLower(SHA256.HashData(bytes));

    private static string PathFor(string projectId) => $"{ProjectsFolder}/{projectId}.json";

    /// <summary>The state of a single sync: kept apart from the engine so runs never share counters.</summary>
    private sealed class Run(SyncEngine engine, ISyncRemote remote, string deviceName, SyncState state)
    {
        private readonly HashSet<string> _changed = new(StringComparer.Ordinal);
        private int _uploaded;
        private int _downloaded;
        private int _deleted;
        private int _conflicts;

        public SyncReport Report() => new(_uploaded, _downloaded, _deleted, _conflicts, _changed);

        public async Task SyncProjectsAsync(CancellationToken cancellationToken)
        {
            var remoteFiles = (await remote.ListAsync(ProjectsFolder, cancellationToken).ConfigureAwait(false))
                .Where(f => f.Name.EndsWith(".json", StringComparison.Ordinal))
                .ToDictionary(f => f.Name[..^".json".Length], f => f.Sha, StringComparer.Ordinal);

            var local = new Dictionary<string, CodeProject>(StringComparer.Ordinal);
            foreach (var summary in await engine._projects.ListAsync(cancellationToken).ConfigureAwait(false))
            {
                if (await engine._projects.LoadAsync(summary.Id, cancellationToken).ConfigureAwait(false) is { } project)
                {
                    local[project.Id] = project;
                }
            }

            var ids = local.Keys.Concat(remoteFiles.Keys).Concat(state.Projects.Keys)
                .Where(CodeProject.IsValidId)
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .ToList();

            try
            {
                foreach (var id in ids)
                {
                    await SyncProjectAsync(id, local.GetValueOrDefault(id), remoteFiles.GetValueOrDefault(id), cancellationToken)
                        .ConfigureAwait(false);
                }
            }
            finally
            {
                // Saved even when the run is cut short (a dropped connection, say), so the next run knows which
                // projects already went up and doesn't mistake this device's own uploads for another device's edits.
                await engine._stateStore.SaveAsync(state, CancellationToken.None).ConfigureAwait(false);
            }
        }

        public async Task SyncProgressAsync(CancellationToken cancellationToken)
        {
            var remoteFile = await remote.GetAsync(ProgressPath, cancellationToken).ConfigureAwait(false);
            var remoteProgress = remoteFile is null ? null : TryReadProgress(remoteFile.Bytes);

            var merged = await engine._progress.MergeAsync(remoteProgress ?? new ProgressData()).ConfigureAwait(false);
            var mergedJson = ProgressMerger.ToJson(merged);
            if (remoteProgress is not null && ProgressMerger.ToJson(ProgressMerger.Canonical(remoteProgress)) == mergedJson)
            {
                return;
            }

            await remote.PutAsync(ProgressPath, Encoding.UTF8.GetBytes(mergedJson), remoteFile?.Sha, Message("progress"), cancellationToken)
                .ConfigureAwait(false);
            _uploaded++;
        }

        private async Task SyncProjectAsync(string id, CodeProject? local, string? remoteSha, CancellationToken cancellationToken)
        {
            var known = state.Projects.GetValueOrDefault(id);
            var localBytes = local is null ? null : Serialize(local);
            var localHash = localBytes is null ? null : Hash(localBytes);

            var changedHere = localHash != known?.LocalHash;
            var changedThere = remoteSha != known?.RemoteSha;

            switch (local, remoteSha)
            {
                case (null, null):
                    state.Projects.Remove(id);
                    return;

                case (_, _) when !changedHere && !changedThere:
                    return;

                case (null, { } sha) when !changedThere:
                    await remote.DeleteAsync(PathFor(id), sha, Message($"delete {id}"), cancellationToken).ConfigureAwait(false);
                    state.Projects.Remove(id);
                    _deleted++;
                    return;

                case ({ } _, null) when !changedHere:
                    await engine._projects.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
                    state.Projects.Remove(id);
                    _changed.Add(id);
                    _deleted++;
                    return;

                case ({ } project, _) when !changedThere:
                    await UploadAsync(project, localBytes!, remoteSha, cancellationToken).ConfigureAwait(false);
                    return;

                case (_, { } sha) when !changedHere || local is null:
                    // Changed only there, or deleted here but edited there: the edit wins.
                    await DownloadAsync(id, sha, localHash, cancellationToken).ConfigureAwait(false);
                    return;

                case ({ } project, null):
                    // Deleted there but edited here: the edit wins.
                    await UploadAsync(project, localBytes!, null, cancellationToken).ConfigureAwait(false);
                    return;

                case ({ } project, { } sha):
                    await ResolveBothChangedAsync(project, localBytes!, sha, cancellationToken).ConfigureAwait(false);
                    return;
            }
        }

        private async Task UploadAsync(CodeProject project, byte[] bytes, string? remoteSha, CancellationToken cancellationToken)
        {
            var sha = await remote.PutAsync(PathFor(project.Id), bytes, remoteSha, Message($"update {project.Name}"), cancellationToken)
                .ConfigureAwait(false);
            state.Projects[project.Id] = new SyncedFile(Hash(bytes), sha);
            _uploaded++;
        }

        private async Task DownloadAsync(string id, string remoteSha, string? expectedLocalHash, CancellationToken cancellationToken)
        {
            if (await ReadRemoteProjectAsync(id, cancellationToken).ConfigureAwait(false) is not { } download)
            {
                return;
            }

            // If the project was edited here while this sync ran, leave it: the next sync compares again.
            var current = await engine._projects.LoadAsync(id, cancellationToken).ConfigureAwait(false);
            if ((current is null ? null : Hash(Serialize(current))) != expectedLocalHash)
            {
                return;
            }

            await engine._projects.ImportAsync(download.Project, cancellationToken).ConfigureAwait(false);
            state.Projects[id] = new SyncedFile(Hash(Serialize(download.Project)), download.Sha);
            _changed.Add(id);
            _downloaded++;
        }

        private async Task ResolveBothChangedAsync(CodeProject local, byte[] localBytes, string remoteSha, CancellationToken cancellationToken)
        {
            if (await ReadRemoteProjectAsync(local.Id, cancellationToken).ConfigureAwait(false) is not { } download)
            {
                return;
            }

            if (Hash(Serialize(download.Project)) == Hash(localBytes))
            {
                // Both sides made the same change, or this device lost its sync state: nothing to merge.
                state.Projects[local.Id] = new SyncedFile(Hash(localBytes), download.Sha);
                return;
            }

            var copy = new CodeProject
            {
                Id = CodeProject.NewId(),
                Name = $"{local.Name} ({deviceName} copy)",
                Template = local.Template,
                CreatedAt = local.CreatedAt,
                UpdatedAt = engine._clock.GetUtcNow(),
                Files = local.Files.Select(f => new CodeFile { Name = f.Name, Text = f.Text }).ToList(),
            };
            await engine._projects.ImportAsync(copy, cancellationToken).ConfigureAwait(false);
            await UploadAsync(copy, Serialize(copy), null, cancellationToken).ConfigureAwait(false);
            _changed.Add(copy.Id);

            await engine._projects.ImportAsync(download.Project, cancellationToken).ConfigureAwait(false);
            state.Projects[local.Id] = new SyncedFile(Hash(Serialize(download.Project)), remoteSha);
            _changed.Add(local.Id);
            _downloaded++;
            _conflicts++;
        }

        private async Task<(CodeProject Project, string Sha)?> ReadRemoteProjectAsync(string id, CancellationToken cancellationToken)
        {
            var content = await remote.GetAsync(PathFor(id), cancellationToken).ConfigureAwait(false);
            if (content is null)
            {
                return null;
            }

            try
            {
                var project = JsonSerializer.Deserialize(content.Bytes, SharpenJsonContext.Default.CodeProject);
                return project is not null && project.Id == id ? (project, content.Sha) : null;
            }
            catch (JsonException)
            {
                // A damaged file on the remote is skipped rather than allowed to break every sync.
                return null;
            }
        }

        private static ProgressData? TryReadProgress(byte[] bytes)
        {
            try
            {
                return JsonSerializer.Deserialize(bytes, SharpenJsonContext.Default.ProgressData);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        private string Message(string what) => $"Sharpen sync from {deviceName}: {what}";
    }
}
