using System.Runtime.InteropServices;

namespace Sharpen.Core.Packages;

/// <summary>
/// Runtime identifiers name the platforms in a package's <c>runtimes</c> folder, such as <c>win-x64</c> or
/// <c>android-arm64</c>. A package may only have a folder for a more general one, so each device has a chain of them,
/// most specific first, and the first that has files wins.
/// </summary>
public static class RuntimeIds
{
    /// <summary>The chain for the device Sharpen is running on.</summary>
    public static IReadOnlyList<string> Current { get; } = For(CurrentSystem(), RuntimeInformation.ProcessArchitecture);

    /// <summary>The chain for an operating system ("win", "linux", "osx" or "android") and a processor.</summary>
    public static IReadOnlyList<string> For(string system, Architecture architecture)
    {
        var specific = $"{system}-{architecture.ToString().ToLowerInvariant()}";
        return system switch
        {
            "linux" or "osx" => [specific, system, "unix"],
            _ => [specific, system],
        };
    }

    private static string CurrentSystem() =>
        OperatingSystem.IsAndroid() ? "android"
        : OperatingSystem.IsWindows() ? "win"
        : OperatingSystem.IsMacOS() ? "osx"
        : "linux";
}
