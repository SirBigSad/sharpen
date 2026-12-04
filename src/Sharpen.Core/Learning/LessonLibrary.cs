using Sharpen.Core.Learning.Content;

namespace Sharpen.Core.Learning;

public interface ILessonLibrary
{
    LessonContent? Find(string lessonId);

    bool HasContent(string lessonId);

    int WrittenLessonCount { get; }

    /// <summary>Every written lesson, in course order.</summary>
    IReadOnlyList<LessonContent> All { get; }
}

/// <summary>
/// Every lesson that has been fully written. Lessons are plain C# objects, so the compiler checks
/// their structure and the tests can run every exercise's solution.
/// </summary>
public sealed class LessonLibrary : ILessonLibrary
{
    private readonly IReadOnlyList<LessonContent> _ordered;
    private readonly Dictionary<string, LessonContent> _byId;

    public LessonLibrary()
        : this(CourseContent.All)
    {
    }

    public LessonLibrary(IEnumerable<LessonContent> lessons)
    {
        // Exercises are shown Core → Stretch → Challenge whatever order they were written in,
        // so a lesson topped up later never shows an easy exercise after a hard one.
        _ordered = lessons
            .Select(lesson => lesson with { Exercises = [.. lesson.Exercises.OrderBy(e => e.Tier)] })
            .ToList();
        _byId = _ordered.ToDictionary(l => l.LessonId, StringComparer.Ordinal);
    }

    public int WrittenLessonCount => _ordered.Count;

    /// <summary>Every written lesson, in course order.</summary>
    public IReadOnlyList<LessonContent> All => _ordered;

    public LessonContent? Find(string lessonId) =>
        _byId.TryGetValue(lessonId, out var lesson) ? lesson : null;

    public bool HasContent(string lessonId) => _byId.ContainsKey(lessonId);
}
