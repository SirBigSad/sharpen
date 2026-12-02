using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Projects;

/// <summary>One file in a project. <see cref="Name"/> may include folders, such as <c>Combat/Weapon.cs</c> or <c>Data/items.json</c>.</summary>
public sealed class CodeFile
{
    public required string Name { get; set; }

    public string Text { get; set; } = string.Empty;
}

/// <summary>A program the learner is writing: a name, its files and the NuGet packages it uses.</summary>
public sealed class CodeProject
{
    public required string Id { get; init; }

    public required string Name { get; set; }

    public string Template { get; init; } = ProjectTemplates.ConsoleApp;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<CodeFile> Files { get; init; } = [];

    /// <summary>
    /// The NuGet packages the program uses, each at the version chosen when it was added. Never null: projects saved
    /// before packages existed have no list in their file, and the JSON reader gives a missing list as null.
    /// </summary>
    public List<PackageReference> Packages
    {
        get;
        init => field = value ?? [];
    } = [];

    public CodeFile? FindFile(string name) =>
        Files.FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.Ordinal));

    public IReadOnlyList<SourceFile> ToSources() =>
        Files.Where(f => ProjectFiles.IsCode(f.Name))
            .Select(f => new SourceFile(f.Name, f.Text))
            .ToList();

    /// <summary>The project's data files, by path, as its program finds them in its folder when it runs.</summary>
    public IReadOnlyDictionary<string, string> DataFiles() =>
        Files.Where(f => ProjectFiles.IsData(f.Name)).ToDictionary(f => f.Name, f => f.Text, StringComparer.Ordinal);

    public static string NewId() => Guid.NewGuid().ToString("N")[..12];

    /// <summary>Ids become file names, so they may not be empty or contain dots, slashes or other path characters.</summary>
    public static bool IsValidId(string? id) =>
        !string.IsNullOrWhiteSpace(id)
        && id.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
        && id.IndexOfAny(['.', '/', '\\']) < 0;
}

/// <summary>What the project list shows, without loading every file.</summary>
public sealed record ProjectSummary(string Id, string Name, string Template, int FileCount, DateTimeOffset UpdatedAt);
