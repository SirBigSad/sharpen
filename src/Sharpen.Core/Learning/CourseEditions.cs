namespace Sharpen.Core.Learning;

/// <summary>
/// When part of the course is rebuilt, its lesson numbers are given to new lessons, so progress made on the old ones no
/// longer means anything. Each edition names the lessons it rebuilt by id prefix. Progress from an older edition is
/// brought up to date whenever it's read, and on both sides before devices merge, so sync can never bring old progress
/// back. The learner's own notes are kept, marked as written for the old course; bookmarks on old lessons go.
/// </summary>
public static class CourseEditions
{
    /// <summary>
    /// The id prefixes each edition rebuilt. Edition 0 is the first course; edition 1 rebuilt Part 1 in learning order, and
    /// edition 2 rebuilt Part 2 the same way.
    /// </summary>
    private static readonly IReadOnlyList<IReadOnlyList<string>> Rebuilt =
    [
        [],
        ["1."],
        ["2."],
    ];

    public static int Current => Rebuilt.Count - 1;

    /// <summary>The line put before a note written on a lesson that has since been rebuilt.</summary>
    public const string OldNoteHeading = "Written for this lesson number in the old course, before it was rebuilt:";

    public static ProgressData Upgrade(ProgressData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.CourseEdition >= Current)
        {
            return data;
        }

        var rebuilt = Rebuilt.Skip(data.CourseEdition + 1).SelectMany(prefixes => prefixes).ToList();
        bool IsRebuilt(string id) => rebuilt.Any(prefix => id.StartsWith(prefix, StringComparison.Ordinal));

        return new ProgressData
        {
            CompletedLessons = data.CompletedLessons.Where(id => !IsRebuilt(id)).ToHashSet(StringComparer.Ordinal),
            PassedExercises = data.PassedExercises.Where(id => !IsRebuilt(id)).ToHashSet(StringComparer.Ordinal),
            LessonSteps = data.LessonSteps.Where(p => !IsRebuilt(p.Key)).ToDictionary(StringComparer.Ordinal),
            ReviewCards = data.ReviewCards.Where(p => !IsRebuilt(p.Key)).ToDictionary(StringComparer.Ordinal),
            PracticeByDay = data.PracticeByDay,
            Notes = data.Notes
                .Select(p => (p.Key, Note: IsRebuilt(p.Key) ? FromOldCourse(p.Value) : p.Value))
                .Where(p => p.Note is not null)
                .ToDictionary(p => p.Key, p => p.Note!, StringComparer.Ordinal),
            ResetAt = data.ResetAt,
            CourseEdition = Current,
        };
    }

    /// <summary>The note's text, headed so it isn't mistaken for a note on the new lesson; nothing if it had no text.</summary>
    private static LessonNote? FromOldCourse(LessonNote note) =>
        note.Text.Length == 0 ? null : note with { Text = $"{OldNoteHeading}\n\n{note.Text}", Bookmarked = false };
}
