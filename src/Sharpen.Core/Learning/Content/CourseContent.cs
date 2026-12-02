namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Every written lesson, in course order. When a new unit file is added, add its lessons here.
/// The tests require written lessons to follow course order with no gaps.
/// </summary>
internal static class CourseContent
{
    public static IEnumerable<LessonContent> All =>
    [
        .. Unit_1_1.Lessons,
        .. Unit_1_2.Lessons,
        .. Unit_1_3.Lessons,
    ];
}
