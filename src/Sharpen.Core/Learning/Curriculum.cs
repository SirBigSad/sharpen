namespace Sharpen.Core.Learning;

// The shape of Resources/curriculum.json: the full map of the course, generated from the curriculum doc.

public sealed record CurriculumMap
{
    public required IReadOnlyList<CurriculumPart> Parts { get; init; }
    public required IReadOnlyList<CapstoneStage> Capstone { get; init; }
    public required IReadOnlyList<Elective> Electives { get; init; }
    public required CurriculumTotals Totals { get; init; }
}

public sealed record CurriculumPart
{
    public required int Number { get; init; }
    public required string Title { get; init; }
    public required string Band { get; init; }
    public required PartProject Project { get; init; }
    /// <summary>What this Part adds to Emberfall, the online RPG built across the course.</summary>
    public required string RpgThread { get; init; }
    public required IReadOnlyList<CurriculumUnit> Units { get; init; }

    public int LessonCount => Units.Sum(u => u.Lessons.Count);

    /// <summary>Lessons with practice, unit builds and mastery tests, plus the Part project.</summary>
    public double EstimatedHours =>
        LessonCount * CoursePace.HoursPerLesson + Units.Count * CoursePace.HoursPerUnit + Project.Hours;
}

/// <summary>The time estimates behind the course totals. They match the curriculum doc.</summary>
public static class CoursePace
{
    /// <summary>Concept, under the hood, examples, predict, 8–15 exercises, a debug drill, a quiz and a recap.</summary>
    public const double HoursPerLesson = 2;

    /// <summary>A unit build (about 4 hours) plus a mastery test (about 1 hour).</summary>
    public const double HoursPerUnit = 5;
}

public sealed record PartProject
{
    public required string Title { get; init; }
    public required int Hours { get; init; }
}

public sealed record CurriculumUnit
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public required IReadOnlyList<LessonInfo> Lessons { get; init; }
}

public sealed record LessonInfo
{
    public required string Id { get; init; }
    public required string Title { get; init; }
}

public sealed record CapstoneStage
{
    public required int Stage { get; init; }
    public required string Title { get; init; }
    public required string Scope { get; init; }
    public required int Hours { get; init; }
}

public sealed record Elective
{
    public required string Title { get; init; }
    public required string Scope { get; init; }
    public required int Hours { get; init; }
}

public sealed record CurriculumTotals
{
    public required int Units { get; init; }
    public required int Lessons { get; init; }
    public required double LessonHours { get; init; }
    public required double UnitBuildHours { get; init; }
    public required double PartProjectHours { get; init; }
    public required double PartsHours { get; init; }
    public required double CapstoneHours { get; init; }
    public required double ElectiveHours { get; init; }
    public required double GrandTotalHours { get; init; }
}

/// <summary>Where a lesson sits in the course.</summary>
public sealed record LessonLocation(CurriculumPart Part, CurriculumUnit Unit, LessonInfo Lesson, int IndexInUnit)
{
    public int LessonNumber => IndexInUnit + 1;
}
