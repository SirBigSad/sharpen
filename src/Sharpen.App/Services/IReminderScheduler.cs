namespace Sharpen.App.Services;

/// <summary>Shows a notification at a time, even when Sharpen is closed. There's one reminder at a time.</summary>
public interface IReminderScheduler
{
    /// <summary>Whether this device can show reminders. A PC can't: Sharpen only reminds on a phone.</summary>
    bool IsSupported { get; }

    /// <summary>Asks to show notifications, where the system needs asking. True when they're allowed.</summary>
    Task<bool> RequestPermissionAsync();

    /// <summary>Sets the reminder, replacing any set before.</summary>
    void Schedule(DateTimeOffset at, string title, string text);

    void Cancel();
}

/// <summary>For devices that can't show reminders, such as a PC.</summary>
public sealed class NoReminders : IReminderScheduler
{
    public bool IsSupported => false;

    public Task<bool> RequestPermissionAsync() => Task.FromResult(false);

    public void Schedule(DateTimeOffset at, string title, string text)
    {
    }

    public void Cancel()
    {
    }
}
