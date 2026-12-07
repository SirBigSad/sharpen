namespace Sharpen.Core.Learning;

/// <summary>A word the course teaches, and what it means in plain English.</summary>
public sealed record GlossaryWord(string Term, string Meaning);

/// <summary>A glossary word and the lesson that teaches it.</summary>
public sealed record GlossaryEntry(GlossaryWord Word, string LessonId)
{
    /// <summary>The entries for the words one lesson teaches, as each Part's glossary lists them.</summary>
    public static IEnumerable<GlossaryEntry> Taught(string lessonId, params (string Term, string Meaning)[] words) =>
        words.Select(word => new GlossaryEntry(new GlossaryWord(word.Term, word.Meaning), lessonId));
}
