using System.Diagnostics;
using Sharpen.Core.Learning;

namespace Sharpen.App.Services;

/// <summary>
/// Keeps the practice reminder up to date: set for the next time it's needed, saying how much of the daily goal is
/// left and how many review cards are waiting. It's worked out again whenever progress or the settings change.
/// </summary>
public sealed class ReminderPlanner(ProgressService progress, AppSettings settings, IReminderScheduler scheduler, TimeProvider clock)
{
    public bool IsSupported => scheduler.IsSupported;

    public void Start()
    {
        progress.Changed += Update;
        Update();
    }

    /// <summary>Works the reminder out again in the background.</summary>
    public void Update() => _ = Task.Run(UpdateAsync);

    /// <summary>Turns reminders on, if the system allows notifications. True when they're on.</summary>
    public async Task<bool> TurnOnAsync()
    {
        settings.Reminders = await scheduler.RequestPermissionAsync();
        Update();
        return settings.Reminders;
    }

    public void TurnOff()
    {
        settings.Reminders = false;
        Update();
    }

    private async Task UpdateAsync()
    {
        try
        {
            if (!scheduler.IsSupported || !settings.Reminders)
            {
                scheduler.Cancel();
                return;
            }

            var goal = settings.DailyGoal;
            var next = PracticeReminder.Next(clock.GetUtcNow(), clock.LocalTimeZone, settings.ReminderTime, goal, await progress.DailyAsync());
            scheduler.Schedule(next.At, Title(next), Text(next, goal));
        }
        catch (Exception exception)
        {
            // A reminder is a nicety: failing to set one must never get in the way.
            Debug.WriteLine($"Couldn't set the practice reminder: {exception}");
        }
    }

    private static string Title(Reminder reminder) =>
        reminder.Streak > 0 ? $"Keep your {reminder.Streak}-day streak going" : "Time for some C#";

    private static string Text(Reminder reminder, int goal)
    {
        var goalText = reminder.IsToday && reminder.GoalLeft < goal
            ? $"{reminder.GoalLeft} more for today's goal."
            : $"Your goal is {goal} a day: exercises passed and cards reviewed.";
        return reminder.DueCards > 0 ? $"{goalText} {Display.Plural(reminder.DueCards, "card")} to review." : goalText;
    }
}
