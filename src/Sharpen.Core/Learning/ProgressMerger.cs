using System.Text.Json;
using Sharpen.Core.Storage;

namespace Sharpen.Core.Learning;

/// <summary>
/// Combines progress from two devices. The rules are the same whichever device merges, and merging
/// twice changes nothing, so devices can sync in any order and always agree.
/// </summary>
public static class ProgressMerger
{
    /// <summary>
    /// Everything finished on either device stays finished. Starting over wins: if one side started the
    /// course over more recently, the other side's older progress is dropped. Both sides are brought up to the
    /// current edition of the course first, so a device still on an old edition can't bring rebuilt lessons back.
    /// </summary>
    public static ProgressData Merge(ProgressData a, ProgressData b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        a = CourseEditions.Upgrade(a);
        b = CourseEditions.Upgrade(b);

        if (a.ResetAt != b.ResetAt)
        {
            return Canonical((a.ResetAt ?? DateTimeOffset.MinValue) > (b.ResetAt ?? DateTimeOffset.MinValue) ? a : b);
        }

        var completed = a.CompletedLessons.Union(b.CompletedLessons).ToHashSet(StringComparer.Ordinal);
        var steps = new Dictionary<string, LessonStep>(StringComparer.Ordinal);
        foreach (var (lessonId, step) in a.LessonSteps.Concat(b.LessonSteps))
        {
            if (!completed.Contains(lessonId))
            {
                steps[lessonId] = steps.TryGetValue(lessonId, out var other) && other > step ? other : step;
            }
        }

        var cards = new Dictionary<string, ReviewCardState>(StringComparer.Ordinal);
        foreach (var (cardId, card) in a.ReviewCards.Concat(b.ReviewCards))
        {
            cards[cardId] = cards.TryGetValue(cardId, out var other) && IsFurther(other, card) ? other : card;
        }

        // Each device counts its own practice, so the busier device's count for a day stands.
        var practice = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (day, count) in a.PracticeByDay.Concat(b.PracticeByDay))
        {
            practice[day] = Math.Max(count, practice.GetValueOrDefault(day));
        }

        var notes = new Dictionary<string, LessonNote>(StringComparer.Ordinal);
        foreach (var (lessonId, note) in a.Notes.Concat(b.Notes))
        {
            notes[lessonId] = notes.TryGetValue(lessonId, out var other) && IsLater(other, note) ? other : note;
        }

        return Canonical(new ProgressData
        {
            CompletedLessons = completed,
            PassedExercises = a.PassedExercises.Union(b.PassedExercises).ToHashSet(StringComparer.Ordinal),
            LessonSteps = steps,
            ReviewCards = cards,
            PracticeByDay = practice,
            Notes = notes,
            ResetAt = a.ResetAt,
            CourseEdition = CourseEditions.Current,
        });
    }

    /// <summary>The same progress with everything in a fixed order, so equal progress always saves to equal JSON.</summary>
    public static ProgressData Canonical(ProgressData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return new ProgressData
        {
            CompletedLessons = data.CompletedLessons.Order(StringComparer.Ordinal).ToHashSet(StringComparer.Ordinal),
            PassedExercises = data.PassedExercises.Order(StringComparer.Ordinal).ToHashSet(StringComparer.Ordinal),
            LessonSteps = data.LessonSteps.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(StringComparer.Ordinal),
            ReviewCards = data.ReviewCards.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(StringComparer.Ordinal),
            PracticeByDay = data.PracticeByDay.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(StringComparer.Ordinal),
            Notes = data.Notes.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(StringComparer.Ordinal),
            ResetAt = data.ResetAt,
            CourseEdition = data.CourseEdition,
        };
    }

    public static bool AreEqual(ProgressData a, ProgressData b) => ToJson(Canonical(a)) == ToJson(Canonical(b));

    public static string ToJson(ProgressData data) => JsonSerializer.Serialize(data, SharpenJsonContext.Default.ProgressData);

    /// <summary>The note changed later; at the very same moment, a fixed order picks one so both devices agree.</summary>
    private static bool IsLater(LessonNote a, LessonNote b) =>
        a.ChangedAt != b.ChangedAt
            ? a.ChangedAt > b.ChangedAt
            : a.Bookmarked != b.Bookmarked ? a.Bookmarked : string.CompareOrdinal(a.Text, b.Text) > 0;

    /// <summary>The card that has been reviewed further along: later due date, then more repetitions.</summary>
    private static bool IsFurther(ReviewCardState a, ReviewCardState b) =>
        (a.Due, a.Repetitions, a.IntervalDays, a.Ease).CompareTo((b.Due, b.Repetitions, b.IntervalDays, b.Ease)) > 0;
}
