using System.Xml.Linq;

namespace Sharpen.Core.Packages;

/// <summary>One package another one needs, and the versions it accepts.</summary>
public sealed record PackageDependency(string Id, VersionRange Range);

/// <summary>
/// What a package's .nuspec says Sharpen needs to know: its id, its version, and the packages it depends on, which can
/// differ for each framework it targets.
/// </summary>
public sealed class Nuspec
{
    private readonly IReadOnlyList<DependencyGroup> _groups;

    private Nuspec(string id, PackageVersion version, IReadOnlyList<DependencyGroup> groups)
    {
        Id = id;
        Version = version;
        _groups = groups;
    }

    public string Id { get; }

    public PackageVersion Version { get; }

    /// <summary>Reads a .nuspec. Its XML namespace varies between NuGet versions, so elements are matched by name alone.</summary>
    public static Nuspec Parse(string xml)
    {
        var package = XDocument.Parse(xml).Root ?? throw new FormatException("The .nuspec is empty.");
        var metadata = Child(package, "metadata") ?? throw new FormatException("The .nuspec has no metadata.");
        var id = Child(metadata, "id")?.Value.Trim() ?? throw new FormatException("The .nuspec has no id.");
        var version = PackageVersion.Parse(Child(metadata, "version")?.Value ?? string.Empty);

        var groups = new List<DependencyGroup>();
        if (Child(metadata, "dependencies") is { } dependencies)
        {
            var named = Children(dependencies, "group").ToList();
            if (named.Count == 0)
            {
                groups.Add(new DependencyGroup(null, Dependencies(dependencies)));
            }

            groups.AddRange(named.Select(group => new DependencyGroup(group.Attribute("targetFramework")?.Value, Dependencies(group))));
        }

        return new Nuspec(id, version, groups);
    }

    /// <summary>
    /// The dependencies a .NET 10 program gets: from the group for the best-suited framework, or else from the group for
    /// every framework. None if the package only has groups for frameworks .NET 10 can't use.
    /// </summary>
    public IReadOnlyList<PackageDependency> DependenciesForNet10()
    {
        var frameworks = _groups.Select(g => g.Framework).OfType<string>().Where(f => f.Length > 0);
        var best = PackageFramework.BestForNet10(frameworks);
        var group = best is not null
            ? _groups.First(g => g.Framework == best)
            : _groups.FirstOrDefault(g => string.IsNullOrEmpty(g.Framework));
        return group?.Dependencies ?? [];
    }

    private static List<PackageDependency> Dependencies(XElement parent) =>
        Children(parent, "dependency")
            .Select(d => new PackageDependency(d.Attribute("id")?.Value ?? string.Empty, VersionRange.Parse(d.Attribute("version")?.Value)))
            .Where(d => d.Id.Length > 0)
            .ToList();

    /// <summary>The dependencies for one framework, or for every framework when it has none.</summary>
    private sealed record DependencyGroup(string? Framework, IReadOnlyList<PackageDependency> Dependencies);

    private static XElement? Child(XElement parent, string name) => Children(parent, name).FirstOrDefault();

    private static IEnumerable<XElement> Children(XElement parent, string name) =>
        parent.Elements().Where(e => e.Name.LocalName == name);
}
