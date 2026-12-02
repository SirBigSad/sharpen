using System.Globalization;
using System.Text.RegularExpressions;

namespace Sharpen.Core.Packages;

public enum FrameworkFamily
{
    /// <summary>.NET 5 and later, and .NET Core before it.</summary>
    NetCoreApp,

    NetStandard,

    /// <summary>Anything Sharpen's programs can't use, such as .NET Framework or Xamarin.</summary>
    Other,
}

/// <summary>
/// A framework a package targets, as its folders (<c>lib/net8.0</c>) or its .nuspec (<c>.NETStandard2.0</c>) name it.
/// Sharpen's programs are .NET 10 programs, so the question is always which of a package's frameworks suits .NET 10.
/// </summary>
public sealed record PackageFramework(FrameworkFamily Family, Version Version, string? Platform)
{
    // net8.0, net10.0-windows, netcoreapp3.1, netstandard2.0, .NETStandard2.0, .NETCoreApp,Version=v3.1, net462.
    private static readonly Regex FrameworkName = new(
        @"^(?<family>\.?[a-z]+?)(?:,Version=)?(?<version>v?[0-9][0-9.]*)(?:-(?<platform>[a-z]+)[0-9.]*)?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Version Net10 = new(10, 0);
    private static readonly Version NetStandardLatest = new(2, 1);

    /// <summary>Whether a .NET 10 program can use what was built for this framework.</summary>
    public bool SuitsNet10 => Family switch
    {
        FrameworkFamily.NetCoreApp => Platform is null && Version <= Net10,
        FrameworkFamily.NetStandard => Version <= NetStandardLatest,
        _ => false,
    };

    /// <summary>Reads a framework name in any of the forms packages use. Names it doesn't know are <see cref="FrameworkFamily.Other"/>.</summary>
    public static PackageFramework Parse(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var match = FrameworkName.Match(name.Trim());
        if (!match.Success)
        {
            return new PackageFramework(FrameworkFamily.Other, new Version(0, 0), null);
        }

        var version = ReadVersion(match.Groups["version"].Value);
        var platform = match.Groups["platform"].Success ? match.Groups["platform"].Value : null;
        var family = match.Groups["family"].Value.ToLowerInvariant() switch
        {
            "net" when version.Major >= 5 && match.Groups["version"].Value.Contains('.', StringComparison.Ordinal) => FrameworkFamily.NetCoreApp,
            "netcoreapp" or ".netcoreapp" => FrameworkFamily.NetCoreApp,
            "netstandard" or ".netstandard" => FrameworkFamily.NetStandard,
            _ => FrameworkFamily.Other,
        };
        return new PackageFramework(family, version, platform);
    }

    /// <summary>
    /// Picks the framework that suits .NET 10 best, as NuGet does: the newest .NET (or .NET Core) one, or failing that,
    /// the newest .NET Standard one. Returns <see langword="null"/> when none suits.
    /// </summary>
    public static string? BestForNet10(IEnumerable<string> names) =>
        names.Select(name => (Name: name, Framework: Parse(name)))
            .Where(candidate => candidate.Framework.SuitsNet10)
            .OrderByDescending(candidate => candidate.Framework.Family == FrameworkFamily.NetCoreApp)
            .ThenByDescending(candidate => candidate.Framework.Version)
            .Select(candidate => candidate.Name)
            .FirstOrDefault();

    /// <summary>"8.0", "2.1", "v3.1" and the undotted "462" all become versions.</summary>
    private static Version ReadVersion(string text)
    {
        var digits = text.TrimStart('v', 'V');
        if (digits.Contains('.', StringComparison.Ordinal))
        {
            return Version.TryParse(digits, out var dotted) ? dotted : new Version(0, 0);
        }

        var parts = digits.Select(digit => digit - '0').ToArray();
        return new Version(parts.ElementAtOrDefault(0), parts.ElementAtOrDefault(1), parts.ElementAtOrDefault(2));
    }
}
