using Sharpen.Core.Packages;

namespace Sharpen.Core.Learning;

/// <summary>The eight steps every lesson walks through, in order.</summary>
public enum LessonStep
{
    Concept,
    UnderTheHood,
    Examples,
    Predict,
    Practice,
    Debug,
    QuickCheck,
    Recap,
}

/// <summary>
/// A fully written lesson. Text fields use a small Markdown subset (see <see cref="MiniMarkdown"/>);
/// code fields are plain C#.
/// </summary>
public sealed record LessonContent
{
    public required string LessonId { get; init; }

    /// <summary>The idea, in plain English with an everyday analogy.</summary>
    public required string Concept { get; init; }

    /// <summary>What the compiler and runtime actually do, for learners who want to know why.</summary>
    public required string UnderTheHood { get; init; }

    public required IReadOnlyList<WorkedExample> Examples { get; init; }

    /// <summary>
    /// NuGet packages every program in the lesson uses, such as Microsoft.Data.Sqlite. Sharpen downloads them the first
    /// time the lesson runs a program, and they work offline after that.
    /// </summary>
    public IReadOnlyList<PackageReference> Packages { get; init; } = [];

    public required IReadOnlyList<PredictQuestion> Predictions { get; init; }

    public required IReadOnlyList<Exercise> Exercises { get; init; }

    /// <summary>
    /// Tasks done at the learner's PC in Unity, after the exercises on the phone: the lesson's idea for real, or what
    /// only the Unity Editor has. A lesson practised at the PC, with at least <see cref="MinPcTasks"/> of them, needs no
    /// exercises or debug drills on the phone (docs/LESSON_GUIDE.md, "At your PC").
    /// </summary>
    public IReadOnlyList<PcTask> PcTasks { get; init; } = [];

    public required IReadOnlyList<DebugDrill> DebugDrills { get; init; }

    public required IReadOnlyList<QuizQuestion> Quiz { get; init; }

    public required IReadOnlyList<RecapCard> RecapCards { get; init; }

    /// <summary>
    /// New words this lesson teaches that aren't in the course glossary (<c>Glossary/Glossary_{part}.cs</c>), each bolded
    /// in the lesson where it's first explained. Tapping a bold word anywhere shows its meaning.
    /// </summary>
    public IReadOnlyList<GlossaryWord> Words { get; init; } = [];

    /// <summary>The PC tasks a lesson needs to be practised at the PC rather than on the phone.</summary>
    public const int MinPcTasks = 3;

    /// <summary>Whether the lesson is practised at the PC, so its phone exercises and debug drills are optional.</summary>
    public bool IsPractisedAtPc => PcTasks.Count >= MinPcTasks;
}

/// <summary>Runnable code with a line-by-line walkthrough.</summary>
public sealed record WorkedExample(string Title, string Code, string Walkthrough);

/// <summary>"What will this print?" Answered before running the code.</summary>
public sealed record PredictQuestion(
    string Code,
    string Question,
    IReadOnlyList<string> Options,
    int CorrectIndex,
    string Explanation);

public enum ExerciseTier
{
    Core,
    Stretch,
    Challenge,
}

/// <summary>
/// A coding exercise checked automatically: the learner's program must print
/// <see cref="ExpectedOutput"/> (compared line by line, ignoring trailing spaces)
/// when fed <see cref="Input"/>.
/// </summary>
public sealed record Exercise
{
    public required string Id { get; init; }
    public required ExerciseTier Tier { get; init; }
    public required string Title { get; init; }
    public required string Prompt { get; init; }
    public string StarterCode { get; init; } = string.Empty;
    public required string ExpectedOutput { get; init; }
    public IReadOnlyList<string> Input { get; init; } = [];
    public required string Hint { get; init; }
    public required string Solution { get; init; }

    /// <summary>Text the code must contain, such as <c>$"</c> when the exercise is about interpolation.</summary>
    public IReadOnlyList<string> MustContain { get; init; } = [];

    /// <summary>Text the code must not contain, such as a literal answer that would skip the point.</summary>
    public IReadOnlyList<string> MustNotContain { get; init; } = [];
}

/// <summary>
/// A task done at the learner's PC, in Unity: what to do, step by step, and what they should see once it works. Sharpen
/// can't see the PC, so the learner ticks it off themselves.
/// </summary>
public sealed record PcTask
{
    public required string Id { get; init; }
    public required string Title { get; init; }

    /// <summary>What to do, as a numbered list.</summary>
    public required string Steps { get; init; }

    /// <summary>What the learner should see once it works, so they can tell for themselves.</summary>
    public required string Expected { get; init; }

    /// <summary>What to try if it doesn't work: the usual mistakes, and how to put each one right.</summary>
    public required string Troubleshooting { get; init; }
}

/// <summary>Broken code to fix. Checked the same way as an exercise.</summary>
public sealed record DebugDrill
{
    public required string Id { get; init; }
    public required string Prompt { get; init; }
    public required string BrokenCode { get; init; }
    public required string ExpectedOutput { get; init; }
    public IReadOnlyList<string> Input { get; init; } = [];
    public required string Hint { get; init; }
    public required string Solution { get; init; }
}

public sealed record QuizQuestion(
    string Prompt,
    string? Code,
    IReadOnlyList<string> Options,
    int CorrectIndex,
    string Explanation);

/// <summary>A flashcard added to the review deck when the lesson is finished.</summary>
public sealed record RecapCard(string Id, string Front, string Back);
