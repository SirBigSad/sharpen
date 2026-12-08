using System.Globalization;
using System.Text.Json;
using Sharpen.Core.Storage;

namespace Sharpen.Core.Learning;

/// <summary>Everything Sharpen remembers about the learner's progress. Saved as one JSON file.</summary>
public sealed class ProgressData
{
    public HashSet<string> CompletedLessons { get; init; } = new(StringComparer.Ordinal);

    /// <summary>The exercises and debug drills passed, and the PC tasks done, by id.</summary>
    public HashSet<string> PassedExercises { get; init; } = new(StringComparer.Ordinal);

    /// <summary>The step each unfinished lesson was left on, so it reopens in the same place.</summary>
    public Dictionary<string, LessonStep> LessonSteps { get; init; } = new(StringComparer.Ordinal);

    public Dictionary<string, ReviewCardState> ReviewCards { get; init; } = new(StringComparer.Ordinal);

    /// <summary>
    /// How much practice each day had, by local date (yyyy-MM-dd): exercises passed for the first time, and review
    /// cards rated. It's what the daily goal and the streak count. Never null: progress saved before it existed has
    /// none in its file, and the JSON reader gives a missing dictionary as null.
    /// </summary>
    public Dictionary<string, int> PracticeByDay
    {
        get;
        init => field = value ?? new(StringComparer.Ordinal);
    } = new(StringComparer.Ordinal);

    /// <summary>
    /// The learner's own notes and bookmarks, by lesson id. One cleared stays, so clearing it syncs too. Never null,
    /// like <see cref="PracticeByDay"/>.
    /// </summary>
    public Dictionary<string, LessonNote> Notes
    {
        get;
        init => field = value ?? new(StringComparer.Ordinal);
    } = new(StringComparer.Ordinal);

    /// <summary>When the learner last started the course over. Progress from before it never comes back through sync.</summary>
    public DateTimeOffset? ResetAt { get; init; }

    /// <summary>The edition of the course this progress was made on (see <see cref="CourseEditions"/>). Files saved before
    /// editions existed have none, which reads as 0.</summary>
    public int CourseEdition { get; init; }
}

/// <summary>
/// Today's practice (exercises passed and review cards rated), how many days in a row have had some, and the
/// review cards due by the end of today and of tomorrow.
/// </summary>
public sealed record DailyPractice(int Done, int Streak, int DueToday, int DueTomorrow);

/// <summary>
/// The learner's own note on a lesson, and whether they bookmarked it. When two devices differ, the later change
/// wins.
/// </summary>
public sealed record LessonNote(string Text, bool Bookmarked, DateTimeOffset ChangedAt)
{
    public bool IsEmpty => Text.Length == 0 && !Bookmarked;
}

/// <summary>A lesson the learner bookmarked or wrote a note on.</summary>
public sealed record SavedLesson(LessonLocation Location, LessonNote Note);

public interface IProgressStore
{
    Task<ProgressData> LoadAsync(CancellationToken cancellationToken = default);

    Task SaveAsync(ProgressData progress, CancellationToken cancellationToken = default);
}

public sealed class JsonProgressStore(string path) : IProgressStore
{
    public async Task<ProgressData> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(path))
        {
            return new ProgressData();
        }

        try
        {
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync(stream, SharpenJsonContext.Default.ProgressData, cancellationToken)
                .ConfigureAwait(false) ?? new ProgressData();
        }
        catch (JsonException)
        {
            return new ProgressData();
        }
    }

    public Task SaveAsync(ProgressData progress, CancellationToken cancellationToken = default) =>
        AtomicFile.WriteJsonAsync(path, progress, SharpenJsonContext.Default.ProgressData, cancellationToken);
}

/// <summary>
/// The learner's progress, kept in memory and saved after every change.
/// All members are safe to call from any thread.
/// </summary>
public sealed class ProgressService(IProgressStore store, CurriculumCatalog catalog, ILessonLibrary library, TimeProvider clock)
{
    private readonly SemaphoreSlim _lock = new(1, 1);
    private ProgressData? _data;

    public event Action? Changed;

    public async Task<int> CompletedLessonCountAsync() => (await DataAsync().ConfigureAwait(false)).CompletedLessons.Count;

    public async Task<bool> IsLessonCompleteAsync(string lessonId) =>
        (await DataAsync().ConfigureAwait(false)).CompletedLessons.Contains(lessonId);

    public async Task<bool> IsExercisePassedAsync(string exerciseId) =>
        (await DataAsync().ConfigureAwait(false)).PassedExercises.Contains(exerciseId);

    public async Task<IReadOnlySet<string>> CompletedLessonsAsync() =>
        (await DataAsync().ConfigureAwait(false)).CompletedLessons.ToHashSet(StringComparer.Ordinal);

    public async Task<LessonStep> StepForAsync(string lessonId) =>
        (await DataAsync().ConfigureAwait(false)).LessonSteps.GetValueOrDefault(lessonId, LessonStep.Concept);

    /// <summary>The first lesson in course order that isn't finished yet.</summary>
    public async Task<LessonLocation?> NextLessonAsync()
    {
        var data = await DataAsync().ConfigureAwait(false);
        var next = catalog.Lessons.FirstOrDefault(l => !data.CompletedLessons.Contains(l.Id));
        return next is null ? null : catalog.Locate(next.Id);
    }

    public Task SaveStepAsync(string lessonId, LessonStep step) =>
        UpdateAsync(data => data.LessonSteps[lessonId] = step);

    /// <summary>Records an exercise or debug drill passed, or a PC task done, as practice for today.</summary>
    public Task MarkExercisePassedAsync(string exerciseId) =>
        UpdateAsync(data =>
        {
            if (data.PassedExercises.Add(exerciseId))
            {
                Practised(data);
            }
        });

    /// <summary>Marks the lesson done and adds its recap cards to the review deck.</summary>
    public Task CompleteLessonAsync(string lessonId) =>
        UpdateAsync(data =>
        {
            data.CompletedLessons.Add(lessonId);
            data.LessonSteps.Remove(lessonId);

            var today = Today;
            foreach (var card in library.Find(lessonId)?.RecapCards ?? [])
            {
                data.ReviewCards.TryAdd(card.Id, ReviewScheduler.NewCard(card.Id, lessonId, today));
            }
        });

    /// <summary>Cards due today or earlier, most overdue first.</summary>
    public async Task<IReadOnlyList<(ReviewCardState State, RecapCard Card)>> DueCardsAsync()
    {
        var data = await DataAsync().ConfigureAwait(false);
        var today = Today;
        return data.ReviewCards.Values
            .Where(state => state.Due <= today)
            .OrderBy(state => state.Due)
            .Select(state => (State: state, Card: FindCard(state)))
            .Where(pair => pair.Card is not null)
            .Select(pair => (pair.State, pair.Card!))
            .ToList();
    }

    public Task RateCardAsync(string cardId, ReviewRating rating) =>
        UpdateAsync(data =>
        {
            if (data.ReviewCards.TryGetValue(cardId, out var state))
            {
                data.ReviewCards[cardId] = ReviewScheduler.Schedule(state, rating, Today);
                Practised(data);
            }
        });

    public async Task<LessonNote?> NoteForAsync(string lessonId) =>
        (await DataAsync().ConfigureAwait(false)).Notes.GetValueOrDefault(lessonId);

    /// <summary>Saves the learner's note on a lesson, keeping its bookmark. An empty note clears it.</summary>
    public Task SaveNoteAsync(string lessonId, string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return ChangeNoteAsync(lessonId, note => note with { Text = text.TrimEnd() });
    }

    public Task SetBookmarkAsync(string lessonId, bool bookmarked) =>
        ChangeNoteAsync(lessonId, note => note with { Bookmarked = bookmarked });

    /// <summary>Every lesson with a note or a bookmark, in course order.</summary>
    public async Task<IReadOnlyList<SavedLesson>> SavedLessonsAsync()
    {
        var data = await DataAsync().ConfigureAwait(false);
        await _lock.WaitAsync().ConfigureAwait(false);
        try
        {
            return
            [
                .. catalog.Lessons
                    .Select(lesson => data.Notes.GetValueOrDefault(lesson.Id) is { IsEmpty: false } note && catalog.Locate(lesson.Id) is { } location
                        ? new SavedLesson(location, note)
                        : null)
                    .OfType<SavedLesson>(),
            ];
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>Today's practice, the streak, and how many review cards are waiting.</summary>
    public async Task<DailyPractice> DailyAsync()
    {
        var data = await DataAsync().ConfigureAwait(false);
        await _lock.WaitAsync().ConfigureAwait(false);
        try
        {
            var today = Today;
            int PracticeOn(DateOnly day) => data.PracticeByDay.GetValueOrDefault(DayKey(day));
            int DueBy(DateOnly day) => data.ReviewCards.Values.Count(card => card.Due <= day && FindCard(card) is not null);

            // A streak lasts until a whole day passes with no practice, so it isn't broken before today is over.
            var streak = 0;
            for (var day = PracticeOn(today) > 0 ? today : today.AddDays(-1); PracticeOn(day) > 0; day = day.AddDays(-1))
            {
                streak++;
            }

            return new DailyPractice(PracticeOn(today), streak, DueBy(today), DueBy(today.AddDays(1)));
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>A copy of all progress, for backups.</summary>
    public async Task<ProgressData> ExportAsync()
    {
        var data = await DataAsync().ConfigureAwait(false);
        await _lock.WaitAsync().ConfigureAwait(false);
        try
        {
            var json = JsonSerializer.Serialize(data, SharpenJsonContext.Default.ProgressData);
            return JsonSerializer.Deserialize(json, SharpenJsonContext.Default.ProgressData) ?? new ProgressData();
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>Clears all progress, on this device and, through sync, on every other.</summary>
    public Task StartOverAsync() => ReplaceAsync(new ProgressData { ResetAt = clock.GetUtcNow(), CourseEdition = CourseEditions.Current });

    /// <summary>
    /// Folds progress from another device into this one in a single step, so nothing earned here in the
    /// meantime is lost. Returns the merged progress in canonical form.
    /// </summary>
    public async Task<ProgressData> MergeAsync(ProgressData other)
    {
        ArgumentNullException.ThrowIfNull(other);
        var data = await DataAsync().ConfigureAwait(false);
        bool changed;
        ProgressData merged;
        await _lock.WaitAsync().ConfigureAwait(false);
        try
        {
            merged = ProgressMerger.Merge(data, other);
            changed = !ProgressMerger.AreEqual(data, merged);
            if (changed)
            {
                _data = merged;
                await store.SaveAsync(merged).ConfigureAwait(false);
            }
        }
        finally
        {
            _lock.Release();
        }

        if (changed)
        {
            Changed?.Invoke();
        }

        return ProgressMerger.Canonical(merged);
    }

    /// <summary>Replaces all progress, for restoring a backup.</summary>
    public async Task ReplaceAsync(ProgressData replacement)
    {
        ArgumentNullException.ThrowIfNull(replacement);
        replacement = CourseEditions.Upgrade(replacement);
        await _lock.WaitAsync().ConfigureAwait(false);
        try
        {
            _data = replacement;
            await store.SaveAsync(replacement).ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }

        Changed?.Invoke();
    }

    private DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    private Task ChangeNoteAsync(string lessonId, Func<LessonNote, LessonNote> change) =>
        UpdateAsync(data =>
        {
            var note = data.Notes.GetValueOrDefault(lessonId) ?? new LessonNote(string.Empty, false, default);
            data.Notes[lessonId] = change(note) with { ChangedAt = clock.GetUtcNow() };
        });

    internal static string DayKey(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private void Practised(ProgressData data)
    {
        var key = DayKey(Today);
        data.PracticeByDay[key] = data.PracticeByDay.GetValueOrDefault(key) + 1;
    }

    private RecapCard? FindCard(ReviewCardState state) =>
        library.Find(state.LessonId)?.RecapCards.FirstOrDefault(c => c.Id == state.CardId);

    private async Task<ProgressData> DataAsync()
    {
        if (_data is not null)
        {
            return _data;
        }

        await _lock.WaitAsync().ConfigureAwait(false);
        try
        {
            return _data ??= CourseEditions.Upgrade(await store.LoadAsync().ConfigureAwait(false));
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task UpdateAsync(Action<ProgressData> change)
    {
        var data = await DataAsync().ConfigureAwait(false);
        await _lock.WaitAsync().ConfigureAwait(false);
        try
        {
            change(data);
            await store.SaveAsync(data).ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }

        Changed?.Invoke();
    }
}
