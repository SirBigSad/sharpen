using System.Globalization;
using System.Reflection;

namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Every written lesson, in course order. Each Part's lessons are an assembly of their own, Sharpen.Course.Part{n} (see
/// src/Sharpen.Course), because the compiler limits how much literal text one assembly can hold and the course is far
/// more than that. In it, each unit is a class named <c>Unit_{part}_{unit}</c> with a static <c>Lessons</c> list, found
/// here automatically: adding a unit means adding its file and nothing else, so writers never change the same file.
/// </summary>
internal static class CourseContent
{
    private const string UnitPrefix = "Unit_";
    private const string PartAssemblyPrefix = "Sharpen.Course.Part";

    public static IEnumerable<LessonContent> All =>
        PartAssemblies()
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.Namespace == typeof(CourseContent).Namespace && type.Name.StartsWith(UnitPrefix, StringComparison.Ordinal))
            .Select(type => (Number: UnitNumber(type.Name), Lessons: LessonsOf(type)))
            .OrderBy(unit => unit.Number.Part)
            .ThenBy(unit => unit.Number.Unit)
            .SelectMany(unit => unit.Lessons);

    /// <summary>The Parts with lessons written: a Part with none yet has no assembly.</summary>
    private static IEnumerable<Assembly> PartAssemblies() =>
        new CurriculumCatalog().Parts
            .Select(part => Load($"{PartAssemblyPrefix}{part.Number}"))
            .OfType<Assembly>();

    private static Assembly? Load(string name)
    {
        try
        {
            return Assembly.Load(name);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }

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
