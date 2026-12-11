using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Sharpen.Core.Learning;

namespace Sharpen.Core.Tests;

/// <summary>
/// The rules that keep the course beginner-friendly (docs/LESSON_GUIDE.md, "Learning order"): nothing is used before it's
/// taught, every new word is explained where it's bolded, and most practice is writing code from scratch. Every lesson is
/// held to them.
/// </summary>
public sealed partial class CourseStandardTests
{
    /// <summary>The Parts rebuilt in learning order, whose units each end with a project.</summary>
    private const int RebuiltParts = 6;

    /// <summary>Units whose practice is finding and fixing bugs, so fixing given code is the point.</summary>
    private static readonly string[] FixingUnits = ["1.6.", "4.3."];

    private static readonly LessonLibrary Library = new();
    private static readonly CurriculumCatalog Catalog = new();
    private static readonly CourseGlossary Glossary = new(Library);
    private static readonly Dictionary<string, int> Position =
        Catalog.Lessons.Select((lesson, index) => (lesson.Id, index)).ToDictionary(p => p.Id, p => p.index, StringComparer.Ordinal);

    public static TheoryData<string> CheckedLessons()
    {
        var data = new TheoryData<string>();
        foreach (var lesson in Library.All)
        {
            data.Add(lesson.LessonId);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(CheckedLessons))]
    public void Lessons_only_use_csharp_already_taught(string lessonId)
    {
        var lesson = Library.Find(lessonId)!;
        var early = Programs(lesson)
            .SelectMany(program => CourseVocabulary.Used(program.Code)
                .Where(feature => Position[feature.LessonId] > Position[lessonId])
                .Select(feature => $"{program.Where} uses {feature.Name}, which lesson {feature.LessonId} teaches."))
            .Distinct()
            .ToList();

        Assert.True(early.Count == 0, string.Join("\n", early));
    }

    [Theory]
    [MemberData(nameof(CheckedLessons))]
    public void Bold_words_are_explained_by_then(string lessonId)
    {
        var lesson = Library.Find(lessonId)!;
        var unexplained = BoldTerms(lesson.Concept + "\n" + lesson.UnderTheHood)
            .Where(term => Glossary.Find(term) is not { } entry || Position[entry.LessonId] > Position[lessonId])
            .Select(term => $"**{term}** isn't in the glossary by lesson {lessonId}. Add it to its Part's Glossary file or the lesson's Words, or don't bold it.")
            .Distinct()
            .ToList();

        Assert.True(unexplained.Count == 0, string.Join("\n", unexplained));
    }

    [Theory]
    [MemberData(nameof(CheckedLessons))]
    public void Each_lesson_bolds_the_words_it_teaches(string lessonId)
    {
        var lesson = Library.Find(lessonId)!;
        var bolded = BoldTerms(lesson.Concept).Select(term => Glossary.Find(term)).OfType<GlossaryEntry>().ToHashSet();
        var missing = Glossary.All
            .Where(entry => entry.LessonId == lessonId && !bolded.Contains(entry))
            .Select(entry => $"Lesson {lessonId} teaches **{entry.Word.Term}**, so its Concept must bold it where it's explained.")
            .ToList();

        Assert.True(missing.Count == 0, string.Join("\n", missing));
    }

    [Theory]
    [MemberData(nameof(CheckedLessons))]
    public void Most_practice_is_writing_your_own_code(string lessonId)
    {
        var lesson = Library.Find(lessonId)!;
        if (FixingUnits.Any(prefix => lessonId.StartsWith(prefix, StringComparison.Ordinal)))
        {
            return;
        }

        // A project starts from an empty file, unless it's built at the PC, as Git's is, with no exercises at all.
        var fromScratch = lesson.Exercises.Count(e => IsEmptyCode(e.StarterCode));
        var needed = IsProject(lessonId) ? Math.Min(1, lesson.Exercises.Count) : (lesson.Exercises.Count + 1) / 2;
        Assert.True(fromScratch >= needed,
            $"{lessonId}: {fromScratch} of {lesson.Exercises.Count} exercises start from an empty file (comments are fine); it needs {needed}.");
    }

    [Fact]
    public void Every_feature_and_glossary_word_belongs_to_a_real_lesson()
    {
        Assert.All(CourseVocabulary.Features, f => Assert.True(Position.ContainsKey(f.LessonId), $"{f.Name}: there's no lesson {f.LessonId}."));
        Assert.All(Glossary.All, e => Assert.True(Position.ContainsKey(e.LessonId), $"{e.Word.Term}: there's no lesson {e.LessonId}."));
        Assert.All(Glossary.All, e => Assert.False(IsProject(e.LessonId), $"{e.Word.Term}: a project teaches no new words."));
    }

    [Fact]
    public void Glossary_meanings_are_short_plain_sentences()
    {
        Assert.All(Glossary.All, entry =>
        {
            var meaning = entry.Word.Meaning;
            Assert.True(meaning.Length is > 0 and <= 160, $"{entry.Word.Term}: keep the meaning to a sentence or two.");
            Assert.True(char.IsUpper(meaning[0]) && meaning.EndsWith('.'), $"{entry.Word.Term}: write the meaning as a sentence.");
        });
    }

    [Fact]
    public void Every_unit_of_a_rebuilt_Part_ends_with_a_project()
    {
        Assert.All(Catalog.Parts.Take(RebuiltParts).SelectMany(part => part.Units), unit =>
        {
            Assert.True(IsProject(unit.Lessons[^1].Id), $"Unit {unit.Id} should end with a project.");
            Assert.Single(unit.Lessons, lesson => IsProject(lesson.Id));
        });
    }

    [Fact]
    public void The_vocabulary_sees_what_code_uses()
    {
        static IEnumerable<string> Names(string code) => CourseVocabulary.Used(code).Select(f => f.Name);

        Assert.Equal(["Console.WriteLine"], Names("Console.WriteLine(\"Hi\"); // a note"));
        Assert.Contains("if", Names("if (gold > 10) { }"));
        Assert.Contains("comparison operators", Names("if (gold > 10) { }"));
        Assert.Contains("escape sequences", Names("Console.WriteLine(\"a\\nb\");"));
        Assert.DoesNotContain("escape sequences", Names("string path = @\"C:\\saves\";"));
        Assert.Contains("verbatim and raw strings", Names("string path = @\"C:\\saves\";"));
        Assert.Contains("switch statements", Names("switch (x) { case 1: break; }"));
        Assert.DoesNotContain("break out of a loop", Names("switch (x) { case 1: break; }"));
        Assert.Contains("break out of a loop", Names("while (true) { break; }"));
        Assert.Contains("joining text with +", Names("Console.WriteLine(\"Gold: \" + gold);"));
        Assert.DoesNotContain("arithmetic: + - * /", Names("Console.WriteLine(\"Gold: \" + gold);"));
        Assert.Contains("double", Names("Console.WriteLine(2.5);"));
        Assert.Contains("float and decimal", Names("decimal price = 9.99m;"));
        Assert.DoesNotContain("classes of your own", Names("class Program { static void Main() { } }"));
        Assert.Contains("classes of your own", Names("class Hero { }"));
        Assert.Contains("[Fact] and Assert", Names("class T { [Fact] public void Works() { } }"));
        Assert.Contains("[Theory] and [InlineData]", Names("class T { [InlineDataAttribute(1)] public void Works(int x) { } }"));
        Assert.Contains("File", Names("string text = File.ReadAllText(\"a.txt\");"));
        Assert.DoesNotContain("File", Names("string file = save.File;"));
        Assert.Contains("GetComponent", Names("var health = GetComponent<Health>();"));
        Assert.Contains("Time", Names("timer -= Time.deltaTime;"));
        Assert.DoesNotContain("Time", Names("var deltaTime = 0.5f;"));
        Assert.Contains("attribute targets, such as [property: ...]", Names("class Hero { [field: SerializeField] public int Gold { get; set; } }"));
        Assert.Contains("[SerializeField]", Names("class Hero { [field: SerializeField] public int Gold { get; set; } }"));
        Assert.Contains("NUnit: [Test] and Assert.That", Names("Assert.That(gold, Is.EqualTo(10));"));
        Assert.Contains("UnityEngine.Random", Names("int roll = Random.Range(1, 7);"));
        Assert.DoesNotContain("UnityEngine.Random", Names("var dice = new Random(42); int roll = dice.Next(1, 7);"));
    }

    /// <summary>Every piece of code in a lesson: its programs, and the code blocks in its text.</summary>
    private static IEnumerable<(string Where, string Code)> Programs(LessonContent lesson)
    {
        foreach (var block in CodeBlocks(lesson.Concept))
        {
            yield return ("A code block in the Concept", block);
        }

        foreach (var block in CodeBlocks(lesson.UnderTheHood))
        {
            yield return ("A code block under the hood", block);
        }

        foreach (var example in lesson.Examples)
        {
            yield return ($"Example \"{example.Title}\"", example.Code);
            foreach (var block in CodeBlocks(example.Walkthrough))
            {
                yield return ($"A code block in example \"{example.Title}\"", block);
            }
        }

        foreach (var (prediction, index) in lesson.Predictions.Select((p, i) => (p, i + 1)))
        {
            yield return ($"Prediction {index}", prediction.Code);
        }

        foreach (var exercise in lesson.Exercises)
        {
            yield return ($"{exercise.Id}'s starter", exercise.StarterCode);
            yield return ($"{exercise.Id}'s solution", exercise.Solution);
        }

        foreach (var drill in lesson.DebugDrills)
        {
            yield return ($"{drill.Id}'s broken code", drill.BrokenCode);
            yield return ($"{drill.Id}'s solution", drill.Solution);
        }

        foreach (var task in lesson.PcTasks)
        {
            foreach (var block in CodeBlocks(string.Join("\n", task.Steps, task.Expected, task.Troubleshooting)))
            {
                yield return ($"A code block in PC task {task.Id}", block);
            }
        }

        foreach (var (question, index) in lesson.Quiz.Select((q, i) => (q, i + 1)))
        {
            if (question.Code is { } code)
            {
                yield return ($"Quiz question {index}", code);
            }
        }
    }

    /// <summary>The C# blocks in some lesson text; a ```text block shows output, not code.</summary>
    private static IEnumerable<string> CodeBlocks(string markdown) =>
        FencedBlock().Matches(markdown).Where(m => m.Groups["lang"].Value.Trim() != "text").Select(m => m.Groups["code"].Value);

    /// <summary>
    /// Bold text that names a word, outside code blocks. Bold that ends like a sentence or a label (with . : ? or !) is a
    /// lead-in, not a word, and so is an error code such as CS1002.
    /// </summary>
    private static IEnumerable<string> BoldTerms(string markdown) =>
        Bold().Matches(FencedBlock().Replace(markdown, string.Empty))
            .Select(m => m.Groups["text"].Value.Trim())
            .Where(text => !text.EndsWith('.') && !text.EndsWith(':') && !text.EndsWith('?') && !text.EndsWith('!'))
            .Where(text => !ErrorCode().IsMatch(text));

    private static bool IsEmptyCode(string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantTokens().All(t => t.IsKind(SyntaxKind.EndOfFileToken));

    private static bool IsProject(string lessonId) =>
        Catalog.Locate(lessonId)?.Lesson.Title.StartsWith("Project:", StringComparison.Ordinal) == true;

    [GeneratedRegex(@"```(?<lang>[^\n]*)\n(?<code>.*?)```", RegexOptions.Singleline)]
    private static partial Regex FencedBlock();

    [GeneratedRegex(@"\*\*(?<text>.+?)\*\*")]
    private static partial Regex Bold();

    [GeneratedRegex(@"^CS\d{4}$")]
    private static partial Regex ErrorCode();
}
