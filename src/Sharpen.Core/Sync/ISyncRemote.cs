namespace Sharpen.Core.Sync;

/// <summary>A file in the remote store, identified by a hash of its content that changes whenever the content does.</summary>
public sealed record RemoteFile(string Name, string Sha);

/// <summary>A file's bytes and the hash they had when read.</summary>
public sealed record RemoteContent(byte[] Bytes, string Sha);

/// <summary>
/// Where synced data lives. Writes take the hash the caller last saw, so a write can never overwrite a
/// change it hasn't seen: it fails with <see cref="SyncConflictException"/> instead.
/// </summary>
public interface ISyncRemote
{
    /// <summary>A short name for messages, such as <c>SirBigSad/sharpen-sync</c>.</summary>
    string Description { get; }

    /// <summary>The files directly inside a folder. Empty if the folder doesn't exist.</summary>
    Task<IReadOnlyList<RemoteFile>> ListAsync(string folder, CancellationToken cancellationToken);

    /// <summary>The file's content, or null if it doesn't exist.</summary>
    Task<RemoteContent?> GetAsync(string path, CancellationToken cancellationToken);

    /// <summary>Creates the file (when <paramref name="expectedSha"/> is null) or replaces it. Returns the new hash.</summary>
    Task<string> PutAsync(string path, byte[] bytes, string? expectedSha, string message, CancellationToken cancellationToken);

    Task DeleteAsync(string path, string expectedSha, string message, CancellationToken cancellationToken);
}

/// <summary>Sync failed in a way the user should hear about. <see cref="Exception.Message"/> is written for them.</summary>
public class SyncException(string message, Exception? innerException = null) : Exception(message, innerException);

/// <summary>Another device changed the remote copy mid-sync. Syncing again picks the change up.</summary>
public sealed class SyncConflictException(string message) : SyncException(message);
