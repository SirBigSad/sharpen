using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;
using Sharpen.Core.Learning;
using Sharpen.Core.Sync;

namespace Sharpen.App.Services;

public enum SyncStatus
{
    Off,
    Idle,
    Syncing,
    Failed,
}

/// <summary>
/// Keeps this device in step with the learner's GitHub sync repository: when the app starts, when it comes
/// back to the front or goes to the background, every couple of minutes while open, and shortly after
/// any change. The token lives in the platform's secure storage, never in plain preferences.
/// </summary>
public sealed class SyncCoordinator : IDisposable
{
    private const string OwnerKey = "sync.owner";
    private const string NameKey = "sync.name";
    private const string PrivateKey = "sync.private";
    private const string TokenKey = "sync.token";

    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(2);
    private static readonly TimeSpan AfterChangeDelay = TimeSpan.FromSeconds(15);

    private readonly SyncEngine _engine;
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(30) };
    private readonly Lock _soonLock = new();
    private int _syncing;
    private PeriodicTimer? _timer;
    private CancellationTokenSource? _soon;
    private GitHubSyncRemote? _remote;

    public SyncCoordinator(SyncEngine engine, ProgressService progress)
    {
        _engine = engine;
        progress.Changed += SyncSoon;
    }

    public SyncStatus Status { get; private set; } = SyncStatus.Off;

    /// <summary>The connected repository, or null when sync is off.</summary>
    public GitHubRepository? Repository { get; private set; }

    public DateTimeOffset? LastSyncedAt { get; private set; }

    /// <summary>What went wrong last time, written for the learner. Null after a good sync.</summary>
    public string? LastError { get; private set; }

    /// <summary>Raised whenever the status changes. May be raised on any thread.</summary>
    public event Action? Changed;

    /// <summary>Projects that sync added, replaced or deleted on this device. May be raised on any thread.</summary>
    public event Action<IReadOnlySet<string>>? ProjectsUpdated;

    private static string DeviceName =>
        string.IsNullOrWhiteSpace(DeviceInfo.Current.Name) ? DeviceInfo.Current.Platform.ToString() : DeviceInfo.Current.Name.Trim();

    /// <summary>Picks up a saved connection and starts syncing. Safe to call once at startup.</summary>
    public async Task StartAsync()
    {
        var owner = Preferences.Default.Get<string?>(OwnerKey, null);
        var name = Preferences.Default.Get<string?>(NameKey, null);
        var token = await ReadTokenAsync();
        if (owner is null || name is null || token is null)
        {
            return;
        }

        Use(new GitHubRepository(owner, name, Preferences.Default.Get(PrivateKey, true)), token);
        await SyncNowAsync();
    }

    /// <summary>Checks the details with GitHub, saves them and runs the first sync. Throws <see cref="SyncException"/> with a readable message.</summary>
    public async Task ConnectAsync(string repository, string token)
    {
        var repo = await GitHubSyncRemote.ConnectAsync(_http, repository, token);
        await SecureStorage.Default.SetAsync(TokenKey, token.Trim());
        Preferences.Default.Set(OwnerKey, repo.Owner);
        Preferences.Default.Set(NameKey, repo.Name);
        Preferences.Default.Set(PrivateKey, repo.IsPrivate);
        Use(repo, token);
        await SyncNowAsync();
    }

    /// <summary>Stops syncing and forgets the token. Nothing is deleted on this device or on GitHub.</summary>
    public void Disconnect()
    {
        _timer?.Dispose();
        _timer = null;
        _remote = null;
        Repository = null;
        LastSyncedAt = null;
        LastError = null;
        SecureStorage.Default.Remove(TokenKey);
        Preferences.Default.Remove(OwnerKey);
        Preferences.Default.Remove(NameKey);
        Preferences.Default.Remove(PrivateKey);
        SetStatus(SyncStatus.Off);
    }

    public async Task SyncNowAsync()
    {
        if (_remote is not { } remote || Interlocked.Exchange(ref _syncing, 1) == 1)
        {
            return;
        }

        SetStatus(SyncStatus.Syncing);
        try
        {
            SyncReport report;
            try
            {
                report = await Task.Run(() => _engine.SyncAsync(remote, DeviceName));
            }
            catch (SyncConflictException)
            {
                // Another device wrote at the same moment: one more pass picks its change up.
                report = await Task.Run(() => _engine.SyncAsync(remote, DeviceName));
            }

            LastSyncedAt = DateTimeOffset.Now;
            LastError = null;
            SetStatus(SyncStatus.Idle);
            if (report.ChangedProjectIds.Count > 0)
            {
                ProjectsUpdated?.Invoke(report.ChangedProjectIds);
            }
        }
        catch (SyncException exception)
        {
            LastError = exception.Message;
            SetStatus(SyncStatus.Failed);
        }
        catch (Exception exception)
        {
            // Sync runs in the background: whatever goes wrong is reported in Settings, never as a crash.
            CrashReporter.Record(exception, "Sync failed");
            LastError = $"Sync stopped unexpectedly: {exception.Message}";
            SetStatus(SyncStatus.Failed);
        }
        finally
        {
            Volatile.Write(ref _syncing, 0);
        }
    }

    /// <summary>Syncs a little while after the last change, so a burst of edits becomes one sync.</summary>
    public void SyncSoon()
    {
        if (_remote is null)
        {
            return;
        }

        CancellationTokenSource soon;
        lock (_soonLock)
        {
            _soon?.Cancel();
            _soon?.Dispose();
            soon = _soon = new CancellationTokenSource();
        }

        _ = Task.Delay(AfterChangeDelay, soon.Token).ContinueWith(
            _ => SyncNowAsync(),
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnRanToCompletion,
            TaskScheduler.Default);
    }

    public void Dispose()
    {
        _timer?.Dispose();
        _soon?.Dispose();
        _http.Dispose();
    }

    private void Use(GitHubRepository repository, string token)
    {
        Repository = repository;
        _remote = new GitHubSyncRemote(_http, repository, token);
        SetStatus(SyncStatus.Idle);
        StartTimer();
    }

    private void StartTimer()
    {
        _timer?.Dispose();
        var timer = _timer = new PeriodicTimer(Interval);
        _ = Task.Run(async () =>
        {
            while (await timer.WaitForNextTickAsync())
            {
                await SyncNowAsync();
            }
        });
    }

    private static async Task<string?> ReadTokenAsync()
    {
        try
        {
            return await SecureStorage.Default.GetAsync(TokenKey);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            // Secure storage can be wiped by the system (after a restore, for example). Sync then needs connecting again.
            return null;
        }
    }

    private void SetStatus(SyncStatus status)
    {
        Status = status;
        Changed?.Invoke();
    }
}
