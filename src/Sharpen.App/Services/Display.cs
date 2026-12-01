using System.Globalization;
using Sharpen.Core.Learning;
using Sharpen.Core.Projects;

namespace Sharpen.App.Services;

/// <summary>Small formatting helpers shared by the screens.</summary>
public static class Display
{
    public static string Ago(DateTimeOffset time, DateTimeOffset now)
    {
        var elapsed = now - time;
        return elapsed.TotalMinutes switch
        {
            < 1 => "Just now",
            < 60 => $"{(int)elapsed.TotalMinutes}m ago",
            < 60 * 24 => $"{(int)elapsed.TotalHours}h ago",
            < 60 * 24 * 2 => "Yesterday",
            < 60 * 24 * 7 => $"{(int)elapsed.TotalDays} days ago",
            _ => time.ToLocalTime().ToString("MMM d", CultureInfo.InvariantCulture),
        };
    }

    public static string TemplateTitle(string key) =>
        ProjectTemplates.All.FirstOrDefault(t => t.Key == key)?.Title ?? "Project";

    public static string Plural(int count, string singular, string? plural = null) =>
        count == 1 ? $"1 {singular}" : $"{count:N0} {plural ?? singular + "s"}";

    public static string TierLabel(ExerciseTier tier) => tier switch
    {
        ExerciseTier.Core => "Core",
        ExerciseTier.Stretch => "Stretch",
        _ => "Challenge",
    };

    public static string StepTitle(LessonStep step) => step switch
    {
        LessonStep.Concept => "Concept",
        LessonStep.UnderTheHood => "Under the hood",
        LessonStep.Examples => "Worked examples",
        LessonStep.Predict => "Predict",
        LessonStep.Practice => "Practice",
        LessonStep.Debug => "Debug drill",
        LessonStep.QuickCheck => "Quick check",
        _ => "Recap",
    };
}

/// <summary>
/// Shuffles answer options the same way every time for a given question, so the right answer
/// isn't always in the same place but doesn't jump around between visits.
/// </summary>
public static class OptionOrder
{
    public static int[] For(string key, int count)
    {
        var order = Enumerable.Range(0, count).ToArray();
        var random = new Random(StableHash(key));
        random.Shuffle(order);
        return order;
    }

    private static int StableHash(string text)
    {
        unchecked
        {
            var hash = (int)2166136261;
            foreach (var c in text)
            {
                hash = (hash ^ c) * 16777619;
            }

            return hash;
        }
    }
}
