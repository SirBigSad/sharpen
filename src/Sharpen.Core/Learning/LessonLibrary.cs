using Sharpen.Core.Learning.Content;

namespace Sharpen.Core.Learning;

public interface ILessonLibrary
{
    LessonContent? Find(string lessonId);

    bool HasContent(string lessonId);

    int WrittenLessonCount { get; }
}

/// <summary>
/// Every lesson that has been fully written. Lessons are plain C# objects, so the compiler checks
/// their structure and the tests can run every exercise's solution.
/// </summary>
public sealed class LessonLibrary : ILessonLibrary
{
    private readonly Dictionary<string, LessonContent> _lessons;

    public LessonLibrary()
        : this(Unit_1_1.Lessons)
    {
    }

    public LessonLibrary(IEnumerable<LessonContent> lessons)
    {
        _lessons = lessons.ToDictionary(l => l.LessonId, StringComparer.Ordinal);
    }

    public int WrittenLessonCount => _lessons.Count;

    public IReadOnlyCollection<LessonContent> All => _lessons.Values;

    public LessonContent? Find(string lessonId) =>
        _lessons.TryGetValue(lessonId, out var lesson) ? lesson : null;

    public bool HasContent(string lessonId) => _lessons.ContainsKey(lessonId);
}
