using System.Reflection.Metadata;
using Microsoft.CodeAnalysis;

namespace Sharpen.Core.Compilation;

/// <summary>
/// The names of the assemblies that make up .NET itself, read from the reference assemblies programs compile against.
/// A package's copy of one of these is never used: programs get .NET's own, so there's only ever one System.Text.Json.
/// </summary>
public sealed class FrameworkAssemblies(IReferenceProvider references)
{
    private readonly Lazy<HashSet<string>> _names = new(() => references.GetReferences()
        .OfType<PortableExecutableReference>()
        .Select(Name)
        .OfType<string>()
        .ToHashSet(StringComparer.OrdinalIgnoreCase));

    public bool Contains(string assemblyName) => _names.Value.Contains(assemblyName);

    private static string? Name(PortableExecutableReference reference)
    {
        if (reference.GetMetadata() is not AssemblyMetadata assembly)
        {
            return null;
        }

        var reader = assembly.GetModules()[0].GetMetadataReader();
        return reader.IsAssembly ? reader.GetString(reader.GetAssemblyDefinition().Name) : null;
    }
}
