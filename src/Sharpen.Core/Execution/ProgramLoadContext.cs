using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.Loader;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Execution;

/// <summary>
/// Where a run's program is loaded: a context of its own, so every run gets a fresh copy of the program. When it asks
/// for an assembly from one of its packages, the packages' shared context supplies it; everything else is .NET's.
/// </summary>
internal sealed class ProgramLoadContext(PackageLoadContext? packages) : AssemblyLoadContext("Sharpen program")
{
    protected override Assembly? Load(AssemblyName assemblyName) => packages?.Resolve(assemblyName);

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName) =>
        packages?.LoadNative(unmanagedDllName) ?? IntPtr.Zero;
}

/// <summary>
/// The assemblies and native libraries of one set of packages, loaded once and shared by every run that uses the set:
/// loaded assemblies can't be unloaded, and native libraries such as SQLite can only be loaded once anyway.
/// </summary>
internal sealed class PackageLoadContext(ResolvedPackages packages) : AssemblyLoadContext($"Sharpen packages {packages.Key}")
{
    private static readonly ConcurrentDictionary<string, PackageLoadContext> Shared = new(StringComparer.Ordinal);

    /// <summary>The shared context for a set of packages, or <see langword="null"/> when there are none.</summary>
    public static PackageLoadContext? For(ResolvedPackages packages) =>
        packages.IsEmpty ? null : Shared.GetOrAdd(packages.Key, _ => new PackageLoadContext(packages));

    /// <summary>The assembly if one of the packages has it; otherwise <see langword="null"/>, and .NET supplies it.</summary>
    public Assembly? Resolve(AssemblyName assemblyName) =>
        packages.FindRuntimeAssembly(assemblyName.Name) is null ? null : LoadFromAssemblyName(assemblyName);

    /// <summary>
    /// A package's native library, such as e_sqlite3. If there's none, or this device won't load it from the package's
    /// folder, the usual search runs instead, which on Android finds the libraries inside Sharpen itself.
    /// </summary>
    public IntPtr LoadNative(string name)
    {
        if (packages.FindNativeLibrary(name) is not { } path)
        {
            return IntPtr.Zero;
        }

        try
        {
            return LoadUnmanagedDllFromPath(path);
        }
        catch (Exception exception) when (exception is DllNotFoundException or BadImageFormatException)
        {
            return IntPtr.Zero;
        }
    }

    protected override Assembly? Load(AssemblyName assemblyName) =>
        packages.FindRuntimeAssembly(assemblyName.Name) is { } path ? LoadFromAssemblyPath(path) : null;

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName) => LoadNative(unmanagedDllName);
}
