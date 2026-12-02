namespace Sharpen.Core.Packages;

/// <summary>
/// The versions a package dependency accepts, in NuGet's notation: <c>1.0</c> means 1.0 or later, <c>[1.0]</c> exactly
/// 1.0, and brackets and parentheses mark inclusive and exclusive ends, as in <c>[1.0,2.0)</c>.
/// </summary>
public sealed record VersionRange(PackageVersion? Min, bool MinInclusive, PackageVersion? Max, bool MaxInclusive)
{
    /// <summary>Any version at all, which is what a dependency without a version means.</summary>
    public static VersionRange Any { get; } = new(null, false, null, false);

    public static VersionRange Parse(string? text)
    {
        var range = text?.Trim();
        if (string.IsNullOrEmpty(range))
        {
            return Any;
        }

        if (range[0] is not ('[' or '('))
        {
            return new VersionRange(PackageVersion.Parse(range), true, null, false);
        }

        if (range.Length < 3 || range[^1] is not (']' or ')'))
        {
            throw new FormatException($"\"{text}\" isn't a version range.");
        }

        var minInclusive = range[0] == '[';
        var maxInclusive = range[^1] == ']';
        var inside = range[1..^1].Split(',');
        return inside switch
        {
            [var exact] when minInclusive && maxInclusive => new VersionRange(PackageVersion.Parse(exact), true, PackageVersion.Parse(exact), true),
            [var min, var max] => new VersionRange(Bound(min), minInclusive, Bound(max), maxInclusive),
            _ => throw new FormatException($"\"{text}\" isn't a version range."),
        };
    }

    public bool Satisfies(PackageVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);
        var aboveMin = Min is null || (MinInclusive ? version >= Min : version > Min);
        var belowMax = Max is null || (MaxInclusive ? version <= Max : version < Max);
        return aboveMin && belowMax;
    }

    /// <summary>The version NuGet picks for a dependency: the lowest one available that the range accepts.</summary>
    public PackageVersion? LowestIn(IEnumerable<PackageVersion> available) =>
        available.Where(Satisfies).Order().FirstOrDefault();

    public override string ToString() =>
        (Min, Max) switch
        {
            (null, null) => "any version",
            ({ } min, null) => MinInclusive ? $"{min} or later" : $"after {min}",
            ({ } min, { } max) when min == max => min.ToString(),
            _ => $"{(MinInclusive ? "[" : "(")}{Min},{Max}{(MaxInclusive ? "]" : ")")}",
        };

    private static PackageVersion? Bound(string text) =>
        string.IsNullOrWhiteSpace(text) ? null : PackageVersion.Parse(text);
}
