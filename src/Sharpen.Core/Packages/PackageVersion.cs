using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Sharpen.Core.Packages;

/// <summary>
/// A NuGet package version: SemVer 2.0 (<c>1.2.3-beta.1+build</c>), with the optional fourth number older packages
/// use (<c>4.5.0.1</c>). Build metadata after <c>+</c> is ignored, as NuGet ignores it.
/// </summary>
public sealed class PackageVersion : IComparable<PackageVersion>, IEquatable<PackageVersion>
{
    private readonly string[] _release;

    private PackageVersion(int major, int minor, int patch, int revision, string[] release)
    {
        Major = major;
        Minor = minor;
        Patch = patch;
        Revision = revision;
        _release = release;
    }

    public int Major { get; }

    public int Minor { get; }

    public int Patch { get; }

    public int Revision { get; }

    /// <summary>The pre-release label, such as "beta.1", or empty for a stable release.</summary>
    public string Release => string.Join('.', _release);

    public bool IsPrerelease => _release.Length > 0;

    public static PackageVersion Parse(string text) =>
        TryParse(text, out var version) ? version : throw new FormatException($"\"{text}\" isn't a package version.");

    public static bool TryParse(string? text, [NotNullWhen(true)] out PackageVersion? version)
    {
        version = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        var withoutMetadata = text.Trim().Split('+')[0];
        var dash = withoutMetadata.IndexOf('-', StringComparison.Ordinal);
        var numbers = (dash < 0 ? withoutMetadata : withoutMetadata[..dash]).Split('.');
        var release = dash < 0 ? Array.Empty<string>() : withoutMetadata[(dash + 1)..].Split('.');
        if (numbers.Length is < 1 or > 4 || release.Any(string.IsNullOrEmpty))
        {
            return false;
        }

        var parts = new int[4];
        for (var i = 0; i < numbers.Length; i++)
        {
            if (!int.TryParse(numbers[i], NumberStyles.None, CultureInfo.InvariantCulture, out parts[i]))
            {
                return false;
            }
        }

        version = new PackageVersion(parts[0], parts[1], parts[2], parts[3], release);
        return true;
    }

    /// <summary>The form NuGet uses in paths and lock files: three numbers (four if the last isn't 0), then the label.</summary>
    public override string ToString()
    {
        var numbers = Revision == 0 ? $"{Major}.{Minor}.{Patch}" : $"{Major}.{Minor}.{Patch}.{Revision}";
        return IsPrerelease ? $"{numbers}-{Release}" : numbers;
    }

    public int CompareTo(PackageVersion? other)
    {
        if (other is null)
        {
            return 1;
        }

        var numbers = (Major, Minor, Patch, Revision).CompareTo((other.Major, other.Minor, other.Patch, other.Revision));
        if (numbers != 0)
        {
            return numbers;
        }

        // A release beats any pre-release of the same numbers.
        if (IsPrerelease != other.IsPrerelease)
        {
            return IsPrerelease ? -1 : 1;
        }

        for (var i = 0; i < Math.Min(_release.Length, other._release.Length); i++)
        {
            var label = CompareLabel(_release[i], other._release[i]);
            if (label != 0)
            {
                return label;
            }
        }

        return _release.Length.CompareTo(other._release.Length);
    }

    public bool Equals(PackageVersion? other) => CompareTo(other) == 0;

    public override bool Equals(object? obj) => obj is PackageVersion other && Equals(other);

    public override int GetHashCode() =>
        HashCode.Combine(Major, Minor, Patch, Revision, Release.ToUpperInvariant());

    public static bool operator ==(PackageVersion? left, PackageVersion? right) => left?.Equals(right) ?? right is null;

    public static bool operator !=(PackageVersion? left, PackageVersion? right) => !(left == right);

    public static bool operator <(PackageVersion left, PackageVersion right) => left.CompareTo(right) < 0;

    public static bool operator >(PackageVersion left, PackageVersion right) => left.CompareTo(right) > 0;

    public static bool operator <=(PackageVersion left, PackageVersion right) => left.CompareTo(right) <= 0;

    public static bool operator >=(PackageVersion left, PackageVersion right) => left.CompareTo(right) >= 0;

    /// <summary>SemVer's rule for one part of a label: numbers compare as numbers and come before words.</summary>
    private static int CompareLabel(string left, string right)
    {
        var leftIsNumber = long.TryParse(left, NumberStyles.None, CultureInfo.InvariantCulture, out var leftNumber);
        var rightIsNumber = long.TryParse(right, NumberStyles.None, CultureInfo.InvariantCulture, out var rightNumber);
        return (leftIsNumber, rightIsNumber) switch
        {
            (true, true) => leftNumber.CompareTo(rightNumber),
            (true, false) => -1,
            (false, true) => 1,
            _ => string.Compare(left, right, StringComparison.OrdinalIgnoreCase),
        };
    }
}
