using System.Globalization;
using System.Reflection;

namespace Sharpen.Core.Learning;

/// <summary>
/// Every word the course teaches, with its meaning and the lesson that teaches it. Most come from the glossary written
/// for each Part, a class named <c>Glossary_{part}</c> with a static <c>Entries</c> list, found automatically; lessons can
/// add their own through <see cref="LessonContent.Words"/>. A word is found however it's written: in any case, as a
/// plural, or wrapped in code quotes.
/// </summary>
public sealed class CourseGlossary
{
    private const string PartPrefix = "Glossary_";
    private readonly Dictionary<string, GlossaryEntry> _byTerm = new(StringComparer.Ordinal);

    public CourseGlossary(ILessonLibrary library)
        : this(PartEntries().Concat(LessonEntries(library)))
    {
    }

    public CourseGlossary(IEnumerable<GlossaryEntry> entries)
    {
        foreach (var entry in entries)
        {
            if (!_byTerm.TryAdd(Normalise(entry.Word.Term), entry))
            {
                throw new InvalidOperationException($"The glossary has \"{entry.Word.Term}\" twice.");
            }
        }

        All = [.. _byTerm.Values.OrderBy(e => e.Word.Term, StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>Every word, A to Z.</summary>
    public IReadOnlyList<GlossaryEntry> All { get; }

    public GlossaryEntry? Find(string term)
    {
        ArgumentNullException.ThrowIfNull(term);
        var key = Normalise(term);
        foreach (var form in Singulars(key).Prepend(key))
        {
            if (_byTerm.TryGetValue(form, out var entry))
            {
                return entry;
            }
        }

        return null;
    }

    /// <summary>A term as the glossary keys it: lower case, without code quotes, with single spaces.</summary>
    public static string Normalise(string term)
    {
        ArgumentNullException.ThrowIfNull(term);
        var words = term.Replace("`", string.Empty, StringComparison.Ordinal)
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words).ToLower(CultureInfo.InvariantCulture);
    }

    /// <summary>What a plural could be the plural of: "statements", "braces" and "dictionaries".</summary>
    private static IEnumerable<string> Singulars(string term)
    {
        if (term.EndsWith("ies", StringComparison.Ordinal))
        {
            yield return term[..^3] + "y";
        }

        if (term.EndsWith("es", StringComparison.Ordinal))
        {
            yield return term[..^2];
        }

        if (term.EndsWith('s'))
        {
            yield return term[..^1];
        }
    }

    private static IEnumerable<GlossaryEntry> PartEntries() =>
        typeof(CourseGlossary).Assembly.GetTypes()
            .Where(type => type.Name.StartsWith(PartPrefix, StringComparison.Ordinal))
            .OrderBy(type => int.Parse(type.Name[PartPrefix.Length..], CultureInfo.InvariantCulture))
            .SelectMany(type => type.GetProperty("Entries", BindingFlags.Public | BindingFlags.Static)?.GetValue(null) as IReadOnlyList<GlossaryEntry>
                ?? throw new InvalidOperationException($"{type.Name} has no static Entries list."));

    private static IEnumerable<GlossaryEntry> LessonEntries(ILessonLibrary library) =>
        library.All.SelectMany(lesson => lesson.Words.Select(word => new GlossaryEntry(word, lesson.LessonId)));
}
