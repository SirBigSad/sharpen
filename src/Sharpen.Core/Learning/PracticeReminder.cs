namespace Sharpen.Core.Learning;

/// <summary>
/// The next reminder to practise: when it goes off, whether that's today, how much of the daily goal is left then,
/// the review cards waiting, and the streak it would keep going.
/// </summary>
public sealed record Reminder(DateTimeOffset At, bool IsToday, int GoalLeft, int DueCards, int Streak);

/// <summary>When to remind the learner to practise, and what's worth saying.</summary>
public static class PracticeReminder
{
    /// <summary>
    /// Today at the reminder time while today's goal isn't met and the time hasn't passed; otherwise tomorrow at that
    /// time. A streak with no practice today has ended by tomorrow, so tomorrow's reminder doesn't mention it.
    /// </summary>
    public static Reminder Next(DateTimeOffset now, TimeZoneInfo zone, TimeOnly time, int goal, DailyPractice practice)
    {
        ArgumentNullException.ThrowIfNull(zone);
        ArgumentNullException.ThrowIfNull(practice);

        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        var todayAt = At(today, time, zone);
        return now < todayAt && practice.Done < goal
            ? new Reminder(todayAt, IsToday: true, goal - practice.Done, practice.DueToday, practice.Streak)
            : new Reminder(At(today.AddDays(1), time, zone), IsToday: false, goal, practice.DueTomorrow, practice.Done > 0 ? practice.Streak : 0);
    }

    private static DateTimeOffset At(DateOnly day, TimeOnly time, TimeZoneInfo zone)
    {
        var local = day.ToDateTime(time, DateTimeKind.Unspecified);
        return new DateTimeOffset(local, zone.GetUtcOffset(local));
    }
}
