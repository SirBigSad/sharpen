using System.Globalization;
using System.Reflection;

namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Every written lesson, in course order. Each unit is a class named <c>Unit_{part}_{unit}</c> with a static
/// <c>Lessons</c> list, found here automatically: adding a unit means adding its file and nothing else, so writers
/// working on different units at the same time never change the same file.
/// </summary>
internal static class CourseContent
{
    private const string UnitPrefix = "Unit_";

    public static IEnumerable<LessonContent> All =>
        typeof(CourseContent).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(CourseContent).Namespace && type.Name.StartsWith(UnitPrefix, StringComparison.Ordinal))
            .Select(type => (Number: UnitNumber(type.Name), Lessons: LessonsOf(type)))
            .OrderBy(unit => unit.Number.Part)
            .ThenBy(unit => unit.Number.Unit)
            .SelectMany(unit => unit.Lessons);

    /// <summary>"Unit_2_13" is part 2, unit 13.</summary>
    private static (int Part, int Unit) UnitNumber(string typeName)
    {
        var numbers = typeName[UnitPrefix.Length..].Split('_');
        return (int.Parse(numbers[0], CultureInfo.InvariantCulture), int.Parse(numbers[1], CultureInfo.InvariantCulture));
    }

    private static IReadOnlyList<LessonContent> LessonsOf(Type unit) =>
        unit.GetProperty("Lessons", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as IReadOnlyList<LessonContent>
        ?? throw new InvalidOperationException($"{unit.Name} has no static Lessons list.");
}
