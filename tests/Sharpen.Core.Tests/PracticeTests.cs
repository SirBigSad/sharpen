using Sharpen.Core.Learning;

namespace Sharpen.Core.Tests;

/// <summary>The daily goal, the streak, and when to remind the learner to practise.</summary>
public class PracticeTests
{
    private static readonly TimeOnly Evening = new(19, 0);

    private readonly Clock _clock = new(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));
    private readonly ProgressService _progress;

    public PracticeTests() =>
        _progress = new ProgressService(new MemoryStore(), new CurriculumCatalog(), new LessonLibrary(), _clock);

    [Fact]
    public async Task A_streak_counts_days_in_a_row_and_lasts_until_a_whole_day_is_missed()
    {
        await _progress.MarkExercisePassedAsync("a");
        _clock.Now = _clock.Now.AddDays(1);
        await _progress.MarkExercisePassedAsync("b");
        await _progress.MarkExercisePassedAsync("b");

        Assert.Equal(new DailyPractice(1, 2, 0, 0), await _progress.DailyAsync());

        _clock.Now = _clock.Now.AddDays(1);
        Assert.Equal(2, (await _progress.DailyAsync()).Streak);

        await _progress.MarkExercisePassedAsync("c");
        Assert.Equal(3, (await _progress.DailyAsync()).Streak);

        _clock.Now = _clock.Now.AddDays(2);
        Assert.Equal(0, (await _progress.DailyAsync()).Streak);
    }

    [Fact]
    public void Merging_two_devices_keeps_the_busier_count_for_each_day()
    {
        var phone = new ProgressData { PracticeByDay = { ["2026-12-01"] = 2 } };
        var pc = new ProgressData { PracticeByDay = { ["2026-12-01"] = 5, ["2026-12-02"] = 1 } };

        var merged = ProgressMerger.Merge(phone, pc);

        Assert.Equal(new Dictionary<string, int> { ["2026-12-01"] = 5, ["2026-12-02"] = 1 }, merged.PracticeByDay);
    }

    [Fact]
    public void Reminds_later_today_while_the_goal_is_not_met()
    {
        var reminder = PracticeReminder.Next(_clock.Now, TimeZoneInfo.Utc, Evening, goal: 5, new DailyPractice(2, 4, 3, 6));

        Assert.Equal(new Reminder(new DateTimeOffset(2026, 12, 1, 19, 0, 0, TimeSpan.Zero), IsToday: true, GoalLeft: 3, DueCards: 3, Streak: 4), reminder);
    }

    [Fact]
    public void Reminds_tomorrow_once_the_goal_is_met()
    {
        var reminder = PracticeReminder.Next(_clock.Now, TimeZoneInfo.Utc, Evening, goal: 5, new DailyPractice(5, 4, 0, 2));

        Assert.Equal(new Reminder(new DateTimeOffset(2026, 12, 2, 19, 0, 0, TimeSpan.Zero), IsToday: false, GoalLeft: 5, DueCards: 2, Streak: 4), reminder);
    }

    [Fact]
    public void A_reminder_for_tomorrow_forgets_a_streak_that_ends_tonight()
    {
        var late = new DateTimeOffset(2026, 12, 1, 21, 0, 0, TimeSpan.Zero);

        var reminder = PracticeReminder.Next(late, TimeZoneInfo.Utc, Evening, goal: 5, new DailyPractice(0, 4, 0, 0));

        Assert.False(reminder.IsToday);
        Assert.Equal(0, reminder.Streak);
    }

    private sealed class Clock(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;

        public override DateTimeOffset GetUtcNow() => Now;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private sealed class MemoryStore : IProgressStore
    {
        private ProgressData _data = new();

        public Task<ProgressData> LoadAsync(CancellationToken cancellationToken = default) => Task.FromResult(_data);

        public Task SaveAsync(ProgressData progress, CancellationToken cancellationToken = default)
        {
            _data = progress;
            return Task.CompletedTask;
        }
    }
}
