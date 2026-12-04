namespace Sharpen.Core.Learning;

/// <summary>A word the course teaches, and what it means in plain English.</summary>
public sealed record GlossaryWord(string Term, string Meaning);

/// <summary>A glossary word and the lesson that teaches it.</summary>
public sealed record GlossaryEntry(GlossaryWord Word, string LessonId);
