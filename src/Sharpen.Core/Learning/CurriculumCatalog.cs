using System.Text.Json;
using Sharpen.Core.Storage;

namespace Sharpen.Core.Learning;

/// <summary>The course map, loaded once from the JSON embedded in this assembly.</summary>
public sealed class CurriculumCatalog
{
    private const string ResourceName = "Sharpen.Core.curriculum.json";

    private readonly Dictionary<string, LessonLocation> _locations = new(StringComparer.Ordinal);
    private readonly List<LessonInfo> _orderedLessons = [];

    public CurriculumCatalog()
        : this(LoadEmbedded())
    {
    }

    public CurriculumCatalog(CurriculumMap map)
    {
        Map = map ?? throw new ArgumentNullException(nameof(map));
        foreach (var part in map.Parts)
        {
            foreach (var unit in part.Units)
            {
                for (var i = 0; i < unit.Lessons.Count; i++)
                {
                    var lesson = unit.Lessons[i];
                    _locations.Add(lesson.Id, new LessonLocation(part, unit, lesson, i));
                    _orderedLessons.Add(lesson);
                }
            }
        }
    }

    public CurriculumMap Map { get; }

    public IReadOnlyList<CurriculumPart> Parts => Map.Parts;

    /// <summary>Every lesson in course order.</summary>
    public IReadOnlyList<LessonInfo> Lessons => _orderedLessons;

    public LessonLocation? Locate(string lessonId) =>
        _locations.TryGetValue(lessonId, out var location) ? location : null;

    public CurriculumUnit? FindUnit(string unitId) =>
        Map.Parts.SelectMany(p => p.Units).FirstOrDefault(u => u.Id == unitId);

    /// <summary>The lesson after <paramref name="lessonId"/> in course order, or null at the end.</summary>
    public LessonInfo? Next(string lessonId)
    {
        var index = _orderedLessons.FindIndex(l => l.Id == lessonId);
        return index >= 0 && index + 1 < _orderedLessons.Count ? _orderedLessons[index + 1] : null;
    }

    private static CurriculumMap LoadEmbedded()
    {
        using var stream = typeof(CurriculumCatalog).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Embedded resource '{ResourceName}' is missing.");
        return JsonSerializer.Deserialize(stream, SharpenJsonContext.Default.CurriculumMap)
            ?? throw new InvalidOperationException("The curriculum could not be read.");
    }
}
