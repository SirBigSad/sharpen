namespace Sharpen.Core.Projects;

/// <summary>One place a search matched: a 1-based line and column in a file, and that line's text.</summary>
public sealed record SearchHit(string FileName, int Line, int Column, int Length, string LineText);

/// <summary>Search across every file of a project, code and data, as Find in Files does in an IDE.</summary>
public static class ProjectSearch
{
    /// <summary>More matches than this stop the search, so a one-letter search stays quick.</summary>
    public const int MaxHits = 500;

    public static IReadOnlyList<SearchHit> Find(CodeProject project, string query, bool matchCase)
    {
        ArgumentNullException.ThrowIfNull(project);

        if (string.IsNullOrEmpty(query))
        {
            return [];
        }

        var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        var hits = new List<SearchHit>();
        foreach (var file in project.Files)
        {
            var lines = file.Text.Split('\n');
            for (var index = 0; index < lines.Length; index++)
            {
                var line = lines[index].TrimEnd('\r');
                for (var at = line.IndexOf(query, comparison); at >= 0; at = line.IndexOf(query, at + query.Length, comparison))
                {
                    hits.Add(new SearchHit(file.Name, index + 1, at + 1, query.Length, line));
                    if (hits.Count == MaxHits)
                    {
                        return hits;
                    }
                }
            }
        }

        return hits;
    }
}
