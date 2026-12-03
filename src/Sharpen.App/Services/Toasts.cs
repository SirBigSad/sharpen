namespace Sharpen.App.Services;

public enum ToastKind
{
    Info,
    Done,
    Problem,

    /// <summary>Work on its way, shown with a spinner until it's done.</summary>
    Working,

    /// <summary>A one-time tip about a feature that's easy to miss.</summary>
    Tip,
}

/// <summary>A short message that pops up and goes by itself, sometimes with one thing to do, like Undo.</summary>
public sealed record Toast(long Id, string Message, ToastKind Kind, string? ActionLabel = null, Func<Task>? Action = null);

/// <summary>
/// The pop-up messages every screen shares, one at a time, the newest replacing the last. Most go after a few
/// seconds, ones with something to do after a few more, and "working" ones when their work is done.
/// </summary>
public sealed class Toasts
{
    private static readonly TimeSpan Brief = TimeSpan.FromSeconds(4);
    private static readonly TimeSpan WithAction = TimeSpan.FromSeconds(8);

    // Work that finishes faster than this needs no "working" message: it would only flash.
    private static readonly TimeSpan NoticeableWait = TimeSpan.FromMilliseconds(400);

    private readonly Lock _gate = new();
    private long _lastId;
    private Toast? _current;

    public Toast? Current
    {
        get { lock (_gate) { return _current; } }
    }

    public event Action? Changed;

    public void Show(string message, ToastKind kind = ToastKind.Info, string? actionLabel = null, Func<Task>? action = null)
    {
        var toast = Put(message, kind, actionLabel, action);
        _ = DismissLaterAsync(toast.Id, action is null ? Brief : WithAction);
    }

    /// <summary>Takes a toast away, if it's still the one showing.</summary>
    public void Dismiss(long id)
    {
        lock (_gate)
        {
            if (_current?.Id != id)
            {
                return;
            }

            _current = null;
        }

        Changed?.Invoke();
    }

    public async Task RunActionAsync(Toast toast)
    {
        ArgumentNullException.ThrowIfNull(toast);
        Dismiss(toast.Id);
        if (toast.Action is { } action)
        {
            await action();
        }
    }

    /// <summary>Waits for some work, saying so if it takes long enough to notice.</summary>
    public async Task<T> WhileAsync<T>(string message, Task<T> work)
    {
        ArgumentNullException.ThrowIfNull(work);

        if (await Task.WhenAny(work, Task.Delay(NoticeableWait)) == work)
        {
            return await work;
        }

        var toast = Put(message, ToastKind.Working, null, null);
        try
        {
            return await work;
        }
        finally
        {
            Dismiss(toast.Id);
        }
    }

    private Toast Put(string message, ToastKind kind, string? actionLabel, Func<Task>? action)
    {
        Toast toast;
        lock (_gate)
        {
            toast = new Toast(++_lastId, message, kind, actionLabel, action);
            _current = toast;
        }

        Changed?.Invoke();
        return toast;
    }

    private async Task DismissLaterAsync(long id, TimeSpan after)
    {
        await Task.Delay(after).ConfigureAwait(false);
        Dismiss(id);
    }
}
