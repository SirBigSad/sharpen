using System.Text.Json;
using Sharpen.Core.Storage;

namespace Sharpen.Core.Sync;

/// <summary>
/// What each project looked like on both sides at the last successful sync. Comparing against it is how
/// sync tells "changed here", "changed there", "deleted" and "changed on both" apart.
/// </summary>
public sealed class SyncState
{
    /// <summary>The remote this state belongs to. State for a different remote is ignored.</summary>
    public string Remote { get; init; } = string.Empty;

    public Dictionary<string, SyncedFile> Projects { get; init; } = new(StringComparer.Ordinal);
}

/// <param name="LocalHash">Hash of the project as saved on this device.</param>
/// <param name="RemoteSha">The remote file's hash.</param>
public sealed record SyncedFile(string LocalHash, string RemoteSha);

public interface ISyncStateStore
{
    Task<SyncState> LoadAsync(string remote, CancellationToken cancellationToken);

    Task SaveAsync(SyncState state, CancellationToken cancellationToken);
}

public sealed class JsonSyncStateStore(string path) : ISyncStateStore
{
    public async Task<SyncState> LoadAsync(string remote, CancellationToken cancellationToken)
    {
        if (File.Exists(path))
        {
            try
            {
                await using var stream = File.OpenRead(path);
                var state = await JsonSerializer.DeserializeAsync(stream, SharpenJsonContext.Default.SyncState, cancellationToken)
                    .ConfigureAwait(false);
                if (state?.Remote == remote)
                {
                    return state;
                }
            }
            catch (JsonException)
            {
                // A damaged state file only costs a slower first sync: everything is compared from scratch.
            }
        }

        return new SyncState { Remote = remote };
    }

    public Task SaveAsync(SyncState state, CancellationToken cancellationToken) =>
        AtomicFile.WriteJsonAsync(path, state, SharpenJsonContext.Default.SyncState, cancellationToken);
}
