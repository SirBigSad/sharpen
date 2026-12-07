using Sharpen.Core.Learning;

namespace Sharpen.Core.Tests;

public class CourseEditionTests
{
    private static readonly DateTimeOffset Morning = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    /// <summary>Progress made on an older edition of the course: some of Parts 1, 2 and 3 done, with notes.</summary>
    private static ProgressData OldProgress(int edition = 0) => new()
    {
        CourseEdition = edition,
        CompletedLessons = ["1.1.1", "1.2.3", "2.1.1", "3.1.1"],
        PassedExercises = ["1.2.3.e1", "2.1.1.e4", "3.1.1.e2"],
        LessonSteps = { ["1.3.2"] = LessonStep.Practice, ["2.1.2"] = LessonStep.QuickCheck, ["3.1.2"] = LessonStep.Examples },
        ReviewCards =
        {
            ["1.2.3.c1"] = ReviewScheduler.NewCard("1.2.3.c1", "1.2.3", new DateOnly(2026, 12, 2)),
            ["3.1.1.c1"] = ReviewScheduler.NewCard("3.1.1.c1", "3.1.1", new DateOnly(2026, 12, 2)),
        },
        PracticeByDay = { ["2026-12-01"] = 6 },
        Notes =
        {
            ["1.2.3"] = new LessonNote("Braces come in pairs.", true, Morning),
            ["1.2.4"] = new LessonNote(string.Empty, true, Morning),
            ["3.1.1"] = new LessonNote("Lists grow as you add.", true, Morning),
        },
    };

    [Fact]
    public void Rebuilt_Parts_lose_their_progress_and_the_rest_is_kept()
    {
        var upgraded = CourseEditions.Upgrade(OldProgress());

        Assert.Equal(CourseEditions.Current, upgraded.CourseEdition);
        Assert.Equal(["3.1.1"], upgraded.CompletedLessons);
        Assert.Equal(["3.1.1.e2"], upgraded.PassedExercises);
        Assert.Equal(["3.1.2"], upgraded.LessonSteps.Keys);
        Assert.Equal(["3.1.1.c1"], upgraded.ReviewCards.Keys);
        Assert.Equal(6, upgraded.PracticeByDay["2026-12-01"]);
    }

    [Fact]
    public void Progress_made_after_a_rebuild_survives_the_next_one()
    {
        var upgraded = CourseEditions.Upgrade(OldProgress(edition: 1));

        Assert.Equal(["1.1.1", "1.2.3", "3.1.1"], upgraded.CompletedLessons.Order(StringComparer.Ordinal));
        Assert.DoesNotContain("2.1.1.e4", upgraded.PassedExercises);
        Assert.False(upgraded.LessonSteps.ContainsKey("2.1.2"));
    }

    [Fact]
    public void Notes_on_rebuilt_lessons_are_kept_and_marked_but_bookmarks_go()
    {
        var notes = CourseEditions.Upgrade(OldProgress()).Notes;

        Assert.Equal($"{CourseEditions.OldNoteHeading}\n\nBraces come in pairs.", notes["1.2.3"].Text);
        Assert.False(notes["1.2.3"].Bookmarked);
        Assert.False(notes.ContainsKey("1.2.4"));
        Assert.Equal(new LessonNote("Lists grow as you add.", true, Morning), notes["3.1.1"]);
    }

    [Fact]
    public void Upgrading_twice_changes_nothing()
    {
        var once = CourseEditions.Upgrade(OldProgress());

        Assert.Same(once, CourseEditions.Upgrade(once));
    }

    [Fact]
    public void A_device_still_on_the_old_course_cannot_bring_old_progress_back()
    {
        var phone = CourseEditions.Upgrade(OldProgress());
        phone.CompletedLessons.Add("1.1.1");
        var pc = OldProgress();

        foreach (var merged in new[] { ProgressMerger.Merge(phone, pc), ProgressMerger.Merge(pc, phone) })
        {
            Assert.Equal(["1.1.1", "3.1.1"], merged.CompletedLessons.Order(StringComparer.Ordinal));
            Assert.DoesNotContain("1.2.3.e1", merged.PassedExercises);
            Assert.DoesNotContain("2.1.1.e4", merged.PassedExercises);
            Assert.Equal(CourseEditions.Current, merged.CourseEdition);
        }
    }

    [Fact]
    public async Task Old_progress_is_upgraded_when_it_is_loaded()
    {
        var folder = Directory.CreateTempSubdirectory();
        try
        {
            var store = new JsonProgressStore(Path.Combine(folder.FullName, "progress.json"));
            await store.SaveAsync(OldProgress());
            var progress = new ProgressService(store, new CurriculumCatalog(), new LessonLibrary(), TimeProvider.System);

            Assert.False(await progress.IsLessonCompleteAsync("1.2.3"));
            Assert.False(await progress.IsLessonCompleteAsync("2.1.1"));
            Assert.True(await progress.IsLessonCompleteAsync("3.1.1"));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
