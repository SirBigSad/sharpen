using Sharpen.Core.Compilation;

namespace Sharpen.Core.Projects;

/// <summary>One file in a project. <see cref="Name"/> may include folders, such as <c>Models/Customer.cs</c>.</summary>
public sealed class CodeFile
{
    public required string Name { get; set; }

    public string Text { get; set; } = string.Empty;
}

/// <summary>A program the learner is writing: a name and its files.</summary>
public sealed class CodeProject
{
    public required string Id { get; init; }

    public required string Name { get; set; }

    public string Template { get; init; } = ProjectTemplates.ConsoleApp;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<CodeFile> Files { get; init; } = [];

    public CodeFile? FindFile(string name) =>
        Files.FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.Ordinal));

    public IReadOnlyList<SourceFile> ToSources() =>
        Files.Where(f => f.Name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
            .Select(f => new SourceFile(f.Name, f.Text))
            .ToList();

    public static string NewId() => Guid.NewGuid().ToString("N")[..12];

    /// <summary>Ids become file names, so they may not be empty or contain dots, slashes or other path characters.</summary>
    public static bool IsValidId(string? id) =>
        !string.IsNullOrWhiteSpace(id)
        && id.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
        && id.IndexOfAny(['.', '/', '\\']) < 0;
}

/// <summary>What the project list shows, without loading every file.</summary>
public sealed record ProjectSummary(string Id, string Name, string Template, int FileCount, DateTimeOffset UpdatedAt);
