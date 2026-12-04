using Sharpen.Core.Learning;

namespace Sharpen.Core.Tests;

public class CourseEditionTests
{
    private static readonly DateTimeOffset Morning = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    /// <summary>Progress from before Part 1 was rebuilt: some of Part 1 done, some of Part 2, notes on both.</summary>
    private static ProgressData BeforeTheRebuild() => new()
    {
        CompletedLessons = ["1.1.1", "1.2.3", "2.1.1"],
        PassedExercises = ["1.2.3.e1", "2.1.1.e4"],
        LessonSteps = { ["1.3.2"] = LessonStep.Practice, ["2.1.2"] = LessonStep.Examples },
        ReviewCards =
        {
            ["1.2.3.c1"] = ReviewScheduler.NewCard("1.2.3.c1", "1.2.3", new DateOnly(2026, 12, 2)),
            ["2.1.1.c1"] = ReviewScheduler.NewCard("2.1.1.c1", "2.1.1", new DateOnly(2026, 12, 2)),
        },
        PracticeByDay = { ["2026-12-01"] = 6 },
        Notes =
        {
            ["1.2.3"] = new LessonNote("Braces come in pairs.", true, Morning),
            ["1.2.4"] = new LessonNote(string.Empty, true, Morning),
            ["2.1.1"] = new LessonNote("Classes are blueprints.", true, Morning),
        },
    };

    [Fact]
    public void Rebuilding_Part_1_clears_its_progress_and_keeps_the_rest()
    {
        var upgraded = CourseEditions.Upgrade(BeforeTheRebuild());

        Assert.Equal(CourseEditions.Current, upgraded.CourseEdition);
        Assert.Equal(["2.1.1"], upgraded.CompletedLessons);
        Assert.Equal(["2.1.1.e4"], upgraded.PassedExercises);
        Assert.Equal(["2.1.2"], upgraded.LessonSteps.Keys);
        Assert.Equal(["2.1.1.c1"], upgraded.ReviewCards.Keys);
        Assert.Equal(6, upgraded.PracticeByDay["2026-12-01"]);
    }

    [Fact]
    public void Notes_on_rebuilt_lessons_are_kept_and_marked_but_bookmarks_go()
    {
        var notes = CourseEditions.Upgrade(BeforeTheRebuild()).Notes;

        Assert.Equal($"{CourseEditions.OldNoteHeading}\n\nBraces come in pairs.", notes["1.2.3"].Text);
        Assert.False(notes["1.2.3"].Bookmarked);
        Assert.False(notes.ContainsKey("1.2.4"));
        Assert.Equal(new LessonNote("Classes are blueprints.", true, Morning), notes["2.1.1"]);
    }

    [Fact]
    public void Upgrading_twice_changes_nothing()
    {
        var once = CourseEditions.Upgrade(BeforeTheRebuild());

        Assert.Same(once, CourseEditions.Upgrade(once));
    }

    [Fact]
    public void A_device_still_on_the_old_course_cannot_bring_old_progress_back()
    {
        var phone = CourseEditions.Upgrade(BeforeTheRebuild());
        phone.CompletedLessons.Add("1.1.1");
        var pc = BeforeTheRebuild();

        foreach (var merged in new[] { ProgressMerger.Merge(phone, pc), ProgressMerger.Merge(pc, phone) })
        {
            Assert.Equal(["1.1.1", "2.1.1"], merged.CompletedLessons.Order(StringComparer.Ordinal));
            Assert.DoesNotContain("1.2.3.e1", merged.PassedExercises);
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
            await store.SaveAsync(BeforeTheRebuild());
            var progress = new ProgressService(store, new CurriculumCatalog(), new LessonLibrary(), TimeProvider.System);

            Assert.False(await progress.IsLessonCompleteAsync("1.2.3"));
            Assert.True(await progress.IsLessonCompleteAsync("2.1.1"));
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
