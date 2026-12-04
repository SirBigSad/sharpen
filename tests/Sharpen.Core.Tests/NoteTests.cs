using Sharpen.Core.Learning;

namespace Sharpen.Core.Tests;

/// <summary>The learner's own notes and bookmarks on lessons, kept with their progress and synced.</summary>
public class NoteTests
{
    private static readonly DateTimeOffset Morning = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Notes_and_bookmarks_are_kept_together_and_listed_in_course_order()
    {
        var progress = new ProgressService(new MemoryProgressStore(), new CurriculumCatalog(), new LessonLibrary(), TimeProvider.System);

        await progress.SetBookmarkAsync("1.2.1", true);
        await progress.SaveNoteAsync("1.1.2", "Strings are immutable.\n");
        await progress.SaveNoteAsync("1.2.1", "Come back to this.");
        await progress.SaveNoteAsync("1.1.3", "Gone soon");
        await progress.SaveNoteAsync("1.1.3", string.Empty);

        var saved = await progress.SavedLessonsAsync();

        Assert.Equal(["1.1.2", "1.2.1"], saved.Select(s => s.Location.Lesson.Id));
        Assert.Equal("Strings are immutable.", saved[0].Note.Text);
        Assert.True(saved[1].Note.Bookmarked);
        Assert.Equal("Come back to this.", saved[1].Note.Text);
    }

    [Fact]
    public void The_later_change_wins_when_devices_differ_even_if_it_cleared_the_note()
    {
        var phone = new ProgressData { CourseEdition = CourseEditions.Current, Notes = { ["1.1.1"] = new LessonNote("Old", true, Morning) } };
        var pc = new ProgressData { CourseEdition = CourseEditions.Current, Notes = { ["1.1.1"] = new LessonNote(string.Empty, false, Morning.AddHours(1)) } };

        Assert.True(ProgressMerger.Merge(phone, pc).Notes["1.1.1"].IsEmpty);
        Assert.True(ProgressMerger.Merge(pc, phone).Notes["1.1.1"].IsEmpty);
    }
}
