using Sharpen.Core.Diagnostics;
using Sharpen.Core.Execution;
using Sharpen.Core.Learning;

namespace Sharpen.Core.Tests;

public class CurriculumTests
{
    private static readonly CurriculumCatalog Catalog = new();

    [Fact]
    public void Course_has_the_documented_size()
    {
        Assert.Equal(15, Catalog.Parts.Count);
        Assert.Equal(151, Catalog.Parts.Sum(p => p.Units.Count));
        Assert.Equal(1265, Catalog.Lessons.Count);
        Assert.Equal(1265, Catalog.Map.Totals.Lessons);
        Assert.Equal(21, Catalog.Map.Capstone.Count);
        Assert.Equal(6, Catalog.Map.Electives.Count);
    }

    [Fact]
    public void Part_estimates_add_up_to_the_documented_total()
    {
        Assert.Equal(Catalog.Map.Totals.PartsHours, Catalog.Parts.Sum(p => p.EstimatedHours));
        Assert.Equal(4540, Catalog.Map.Totals.GrandTotalHours);
    }

    [Fact]
    public void Lessons_can_be_located_and_followed()
    {
        var location = Catalog.Locate("2.3.2");

        Assert.NotNull(location);
        Assert.Equal("Properties", location.Unit.Title);
        Assert.Equal("get and set", location.Lesson.Title);
        Assert.Equal(2, location.LessonNumber);
        Assert.Equal("1.1.2", Catalog.Next("1.1.1")?.Id);
        Assert.Equal("1.2.1", Catalog.Next("1.1.6")?.Id);
        Assert.Null(Catalog.Next(Catalog.Lessons[^1].Id));
    }

    [Fact]
    public void Search_finds_lessons_by_title_unit_and_id()
    {
        Assert.Equal("1.18.7", Catalog.Search("xml doc")[0].Lesson.Id);
        Assert.Equal("1.2.1", Catalog.Search("1.2.1")[0].Lesson.Id);
        Assert.All(Catalog.Search("values and variables"), l => Assert.Equal("1.2", l.Unit.Id));
        Assert.Empty(Catalog.Search("   "));
        Assert.Empty(Catalog.Search("zzzz-no-such-lesson"));
    }

    [Fact]
    public void Every_explanation_links_to_a_real_lesson()
    {
        var explainer = new ErrorExplainer();
        var codes = ErrorExplainer.KnownCompilerCodes;

        Assert.All(codes, code =>
        {
            var lessonId = explainer.Explain(code)!.LessonId;
            Assert.True(lessonId is null || Catalog.Locate(lessonId) is not null, $"{code} links to missing lesson {lessonId}.");
        });
    }

    [Fact]
    public void Exceptions_are_explained_from_failure_messages()
    {
        var explanation = new ErrorExplainer().ExplainException("FormatException: The input string 'x' was not in a correct format.");

        Assert.NotNull(explanation);
        Assert.Equal("1.3.5", explanation.LessonId);
    }
}

public class LessonContentTests
{
    private static readonly LessonLibrary Library = new();
    private static readonly CurriculumCatalog Catalog = new();

    /// <summary>
    /// Every written lesson. CI sets SHARPEN_LESSONS (comma-separated id prefixes such as "1.2.")
    /// when only lesson files changed, so a push that adds one unit only runs that unit's programs.
    /// </summary>
    public static TheoryData<string> LessonIds()
    {
        var filter = (Environment.GetEnvironmentVariable("SHARPEN_LESSONS") ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var data = new TheoryData<string>();
        foreach (var lesson in Library.All)
        {
            if (filter.Length == 0 || filter.Any(prefix => lesson.LessonId.StartsWith(prefix, StringComparison.Ordinal)))
            {
                data.Add(lesson.LessonId);
            }
        }

        if (data.Count == 0)
        {
            data.Add(Library.All.First().LessonId);
        }

        return data;
    }

    [Fact]
    public void Each_unit_is_written_from_its_first_lesson_with_no_gaps()
    {
        var position = Catalog.Lessons.Select((lesson, index) => (lesson.Id, index)).ToDictionary(p => p.Id, p => p.index);
        var written = Library.All.Select(l => l.LessonId).ToList();
        Assert.All(written, id => Assert.True(position.ContainsKey(id), $"{id} isn't a lesson in the course."));
        Assert.Equal(written.OrderBy(id => position[id]), written);

        foreach (var unit in written.GroupBy(id => id[..id.LastIndexOf('.')]))
        {
            var expected = Catalog.FindUnit(unit.Key)!.Lessons.Take(unit.Count()).Select(l => l.Id);
            Assert.Equal(expected, unit);
        }
    }

    [Fact]
    public void The_course_can_always_be_started()
    {
        Assert.True(Library.HasContent(Catalog.Lessons[0].Id), "The first lesson has no content.");
    }

    [Theory]
    [MemberData(nameof(LessonIds))]
    public void Lesson_structure_is_complete(string lessonId)
    {
        var lesson = Library.Find(lessonId)!;

        Assert.NotNull(Catalog.Locate(lessonId));
        Assert.False(string.IsNullOrWhiteSpace(lesson.Concept));
        Assert.False(string.IsNullOrWhiteSpace(lesson.UnderTheHood));
        Assert.NotEmpty(lesson.Examples);
        Assert.NotEmpty(lesson.Predictions);
        Assert.True(lesson.Examples.Count >= 2, "A lesson needs at least 2 worked examples.");
        Assert.True(lesson.Predictions.Count >= 2, "A lesson needs at least 2 predict questions.");
        if (!lesson.IsPractisedAtPc)
        {
            Assert.True(lesson.Exercises.Count >= 8, $"Deep lessons have at least 8 exercises; {lessonId} has {lesson.Exercises.Count}.");
            Assert.True(lesson.Exercises.Count(e => e.Tier == ExerciseTier.Core) >= 3, "At least 3 Core exercises.");
            Assert.True(lesson.Exercises.Count(e => e.Tier == ExerciseTier.Stretch) >= 2, "At least 2 Stretch exercises.");
            Assert.True(lesson.Exercises.Count(e => e.Tier == ExerciseTier.Challenge) >= 1, "At least 1 Challenge exercise.");
            Assert.NotEmpty(lesson.DebugDrills);
        }

        Assert.True(lesson.Quiz.Count >= 4, "At least 4 quiz questions.");
        Assert.True(lesson.RecapCards.Count >= 3, "At least 3 recap cards.");
        Assert.All(lesson.Exercises, e => Assert.StartsWith(lessonId + ".", e.Id));
        Assert.All(lesson.DebugDrills, d => Assert.StartsWith(lessonId + ".", d.Id));
        Assert.All(lesson.PcTasks, t => Assert.StartsWith(lessonId + ".", t.Id));
        Assert.All(lesson.RecapCards, c => Assert.StartsWith(lessonId + ".", c.Id));
        Assert.All(lesson.PcTasks, t => Assert.All(
            new[] { t.Title, t.Steps, t.Expected, t.Troubleshooting },
            part => Assert.False(string.IsNullOrWhiteSpace(part), $"{t.Id} needs a title, steps, what you should see and what to try if it doesn't work.")));
        Assert.All(lesson.Exercises, e => Assert.False(string.IsNullOrWhiteSpace(e.ExpectedOutput), $"{e.Id} needs expected output."));
        Assert.All(lesson.Predictions, p => Assert.InRange(p.CorrectIndex, 0, p.Options.Count - 1));
        Assert.All(lesson.Quiz, q => Assert.InRange(q.CorrectIndex, 0, q.Options.Count - 1));
    }

    [Fact]
    public void Ids_are_unique_across_the_library()
    {
        var ids = Library.All
            .SelectMany(l => l.Exercises.Select(e => e.Id)
                .Concat(l.DebugDrills.Select(d => d.Id))
                .Concat(l.PcTasks.Select(t => t.Id))
                .Concat(l.RecapCards.Select(c => c.Id)))
            .ToList();

        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void A_lesson_with_enough_PC_tasks_is_practised_at_the_PC()
    {
        static PcTask Make(int number) => new()
        {
            Id = $"5.1.2.pc{number}",
            Title = "Install Unity",
            Steps = "1. Open Unity Hub.",
            Expected = "The Hub lists Unity.",
            Troubleshooting = "Restart the Hub.",
        };

        var lesson = Library.All[0] with { PcTasks = [Make(1), Make(2)] };

        Assert.False(lesson.IsPractisedAtPc);
        Assert.True((lesson with { PcTasks = [Make(1), Make(2), Make(3)] }).IsPractisedAtPc);
    }

    [Theory]
    [MemberData(nameof(LessonIds))]
    public async Task Every_exercise_solution_passes(string lessonId)
    {
        var checker = TestSupport.Checker();
        var lesson = Library.Find(lessonId)!;

        foreach (var exercise in lesson.Exercises)
        {
            var result = await checker.CheckAsync(exercise, exercise.Solution, lesson.Packages);
            Assert.True(result.Passed, $"{exercise.Id}: {result.Verdict} {result.Message}");
        }
    }

    [Theory]
    [MemberData(nameof(LessonIds))]
    public async Task Debug_drills_start_broken_and_their_solutions_pass(string lessonId)
    {
        var checker = TestSupport.Checker();
        var lesson = Library.Find(lessonId)!;

        foreach (var drill in lesson.DebugDrills)
        {
            Assert.False((await checker.CheckAsync(drill, drill.BrokenCode, lesson.Packages)).Passed, $"{drill.Id} isn't broken.");
            var fixedResult = await checker.CheckAsync(drill, drill.Solution, lesson.Packages);
            Assert.True(fixedResult.Passed, $"{drill.Id}: {fixedResult.Message}");
        }
    }

    [Theory]
    [MemberData(nameof(LessonIds))]
    public async Task Starter_code_is_not_already_a_solution(string lessonId)
    {
        var checker = TestSupport.Checker();
        var lesson = Library.Find(lessonId)!;

        foreach (var exercise in lesson.Exercises)
        {
            Assert.False((await checker.CheckAsync(exercise, exercise.StarterCode, lesson.Packages)).Passed, $"{exercise.Id} passes before any work.");
        }
    }

    [Theory]
    [MemberData(nameof(LessonIds))]
    public async Task Worked_examples_run(string lessonId)
    {
        var checker = TestSupport.Checker();
        var lesson = Library.Find(lessonId)!;

        foreach (var example in lesson.Examples)
        {
            var result = await checker.RunAsync(example.Code, lesson.Packages);
            Assert.True(result.Passed, $"{example.Title}: {result.Message}");
        }
    }
}

public class ReviewSchedulerTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    [Fact]
    public void New_cards_are_due_tomorrow()
    {
        Assert.Equal(Today.AddDays(1), ReviewScheduler.NewCard("c", "1.1.1", Today).Due);
    }

    [Fact]
    public void Good_answers_grow_the_gap()
    {
        var card = ReviewScheduler.NewCard("c", "1.1.1", Today);
        var intervals = new List<int>();
        for (var i = 0; i < 4; i++)
        {
            card = ReviewScheduler.Schedule(card, ReviewRating.Good, card.Due);
            intervals.Add(card.IntervalDays);
        }

        Assert.Equal(new[] { 1, 3, 8, 20 }, intervals);
    }

    [Fact]
    public void Again_brings_the_card_back_today_and_lowers_ease()
    {
        var card = ReviewScheduler.Schedule(ReviewScheduler.NewCard("c", "1.1.1", Today), ReviewRating.Good, Today);

        var forgotten = ReviewScheduler.Schedule(card, ReviewRating.Again, Today);

        Assert.Equal(Today, forgotten.Due);
        Assert.Equal(0, forgotten.Repetitions);
        Assert.True(forgotten.Ease < card.Ease);
    }

    [Fact]
    public void Ease_stays_within_bounds()
    {
        var card = ReviewScheduler.NewCard("c", "1.1.1", Today);
        for (var i = 0; i < 20; i++)
        {
            card = ReviewScheduler.Schedule(card, ReviewRating.Again, Today);
        }

        Assert.Equal(ReviewScheduler.MinimumEase, card.Ease);
    }
}

public class MiniMarkdownTests
{
    [Fact]
    public void Renders_the_supported_subset()
    {
        var html = MiniMarkdown.ToHtml("A **bold** `code` idea.\n\n- one\n- two\n\n1. first\n2. second");

        Assert.Equal(
            "<p>A <strong>bold</strong> <code>code</code> idea.</p><ul><li>one</li><li>two</li></ul><ol><li>first</li><li>second</li></ol>",
            html);
    }

    [Fact]
    public void Marks_glossary_words_so_they_can_be_tapped()
    {
        var html = MiniMarkdown.ToHtml("A **variable** holds a **value**, and **`??`** too.", term => term is "variable" or "??");

        Assert.Equal(
            "<p>A <strong class=\"term\" role=\"button\" tabindex=\"0\" data-term=\"variable\">variable</strong> holds a <strong>value</strong>, "
            + "and <strong class=\"term\" role=\"button\" tabindex=\"0\" data-term=\"??\"><code>??</code></strong> too.</p>",
            html);
    }

    [Fact]
    public void Encodes_html()
    {
        var html = MiniMarkdown.ToHtml("<script>alert(1)</script>");

        Assert.DoesNotContain("<script>", html);
    }

    [Fact]
    public void Renders_code_blocks()
    {
        var html = MiniMarkdown.ToHtml("Before\n\n```\nif (a < b) { }\n```\n\nAfter");

        Assert.Contains("<pre class=\"code-block\"><code data-lang=\"csharp\">if (a &lt; b) { }</code></pre>", html);
        Assert.EndsWith("<p>After</p>", html);
    }

    [Fact]
    public void Shows_output_blocks_as_plain_text()
    {
        var html = MiniMarkdown.ToHtml("```text\nWelcome to Emberfall!\n```");

        Assert.Equal("<pre class=\"code-block output\"><code data-lang=\"text\">Welcome to Emberfall!</code></pre>", html);
    }
}

public class CourseGlossaryTests
{
    private static readonly CourseGlossary Glossary = new(
    [
        new GlossaryEntry(new GlossaryWord("brace", "A curly bracket."), "1.4.4"),
        new GlossaryEntry(new GlossaryWord("class", "A container for code."), "1.13.1"),
        new GlossaryEntry(new GlossaryWord("property", "A named value on an object."), "2.2.1"),
        new GlossaryEntry(new GlossaryWord("??", "Use the right side when the left is null."), "1.3.1"),
    ]);

    [Theory]
    [InlineData("brace", "brace")]
    [InlineData("Braces", "brace")]
    [InlineData("classes", "class")]
    [InlineData("properties", "property")]
    [InlineData("`??`", "??")]
    public void Finds_a_word_however_it_is_written(string written, string term) =>
        Assert.Equal(term, Glossary.Find(written)?.Word.Term);

    [Fact]
    public void Unknown_words_are_not_found() => Assert.Null(Glossary.Find("dragon"));

    [Fact]
    public void Lists_every_word_a_to_z() =>
        Assert.Equal(["??", "brace", "class", "property"], Glossary.All.Select(e => e.Word.Term));

    [Fact]
    public void The_course_glossary_has_no_word_twice() => Assert.NotEmpty(new CourseGlossary(new LessonLibrary()).All);
}
