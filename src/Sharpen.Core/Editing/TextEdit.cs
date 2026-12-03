namespace Sharpen.Core.Editing;

/// <summary>A change to one file: replace <see cref="Length"/> characters at <see cref="Start"/> with <see cref="NewText"/>.</summary>
public sealed record TextEdit(string FileName, int Start, int Length, string NewText)
{
    /// <summary>Makes edits to one file's text. They mustn't overlap; the last in the text is made first, so the offsets stay right.</summary>
    public static string Apply(string text, IEnumerable<TextEdit> edits)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(edits);

        return edits
            .OrderByDescending(e => e.Start)
            .Aggregate(text, (current, edit) => string.Concat(current.AsSpan(0, edit.Start), edit.NewText, current.AsSpan(edit.Start + edit.Length)));
    }
}
