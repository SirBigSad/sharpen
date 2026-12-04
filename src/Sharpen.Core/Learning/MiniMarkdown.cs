using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Sharpen.Core.Learning;

/// <summary>
/// Renders the small Markdown subset lessons are written in: paragraphs, <c>- </c> bullet lists,
/// <c>1. </c> numbered lists, <c>**bold**</c>, <c>`code`</c> and fenced code blocks: C# in a plain fence, and what a
/// program prints in a <c>```text</c> fence, which is shown as it is rather than coloured as code.
/// Everything is HTML-encoded first, so lesson text can never inject markup.
/// </summary>
public static partial class MiniMarkdown
{
    /// <summary>
    /// The HTML for some lesson text. Bold text that <paramref name="isTerm"/> recognises as a glossary word is marked
    /// with the class <c>term</c> and its word in <c>data-term</c>, so tapping it can show what it means.
    /// </summary>
    public static string ToHtml(string markdown, Func<string, bool>? isTerm = null)
    {
        ArgumentNullException.ThrowIfNull(markdown);
        string Inline(string text) => InlineHtml(text, isTerm);

        var html = new StringBuilder();
        var lines = markdown.Replace("\r\n", "\n").Split('\n');
        var paragraph = new List<string>();
        string? listTag = null;

        void FlushParagraph()
        {
            if (paragraph.Count > 0)
            {
                html.Append("<p>").Append(Inline(string.Join(" ", paragraph))).Append("</p>");
                paragraph.Clear();
            }
        }

        void CloseList()
        {
            if (listTag is not null)
            {
                html.Append("</").Append(listTag).Append('>');
                listTag = null;
            }
        }

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i].TrimEnd();

            if (line.StartsWith("```", StringComparison.Ordinal))
            {
                FlushParagraph();
                CloseList();
                var isText = line[3..].Trim() == "text";
                var code = new List<string>();
                for (i++; i < lines.Length && !lines[i].TrimEnd().StartsWith("```", StringComparison.Ordinal); i++)
                {
                    code.Add(lines[i]);
                }

                html.Append(isText ? "<pre class=\"code-block output\"><code data-lang=\"text\">" : "<pre class=\"code-block\"><code data-lang=\"csharp\">")
                    .Append(WebUtility.HtmlEncode(string.Join("\n", code)))
                    .Append("</code></pre>");
                continue;
            }

            var bullet = BulletPattern().Match(line);
            var numbered = NumberedPattern().Match(line);
            if (bullet.Success || numbered.Success)
            {
                FlushParagraph();
                var tag = bullet.Success ? "ul" : "ol";
                if (listTag != tag)
                {
                    CloseList();
                    html.Append('<').Append(tag).Append('>');
                    listTag = tag;
                }

                var item = bullet.Success ? bullet.Groups[1].Value : numbered.Groups[1].Value;
                html.Append("<li>").Append(Inline(item)).Append("</li>");
                continue;
            }

            if (line.Length == 0)
            {
                FlushParagraph();
                CloseList();
                continue;
            }

            CloseList();
            paragraph.Add(line.Trim());
        }

        FlushParagraph();
        CloseList();
        return html.ToString();
    }

    private static string InlineHtml(string text, Func<string, bool>? isTerm)
    {
        var encoded = CodePattern().Replace(WebUtility.HtmlEncode(text), "<code>$1</code>");
        return BoldPattern().Replace(encoded, bold =>
        {
            var inner = bold.Groups[1].Value;
            var term = WebUtility.HtmlDecode(TagPattern().Replace(inner, string.Empty));
            return isTerm?.Invoke(term) == true
                ? $"<strong class=\"term\" role=\"button\" tabindex=\"0\" data-term=\"{WebUtility.HtmlEncode(term)}\">{inner}</strong>"
                : $"<strong>{inner}</strong>";
        });
    }

    [GeneratedRegex(@"^\s*[-*]\s+(.*)$")]
    private static partial Regex BulletPattern();

    [GeneratedRegex(@"^\s*\d+\.\s+(.*)$")]
    private static partial Regex NumberedPattern();

    [GeneratedRegex("`([^`]+)`")]
    private static partial Regex CodePattern();

    [GeneratedRegex(@"\*\*(.+?)\*\*")]
    private static partial Regex BoldPattern();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex TagPattern();
}
