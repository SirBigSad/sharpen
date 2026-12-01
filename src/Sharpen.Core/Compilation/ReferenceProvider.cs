using System.Collections.Immutable;
using System.Reflection;
using Microsoft.CodeAnalysis;

namespace Sharpen.Core.Compilation;

/// <summary>Supplies the .NET assemblies that user code is compiled against.</summary>
public interface IReferenceProvider
{
    ImmutableArray<MetadataReference> GetReferences();
}

/// <summary>
/// Loads the net10.0 reference assemblies embedded in the Basic.Reference.Assemblies.Net100 package.
/// Reference assemblies are the build-time view of .NET, so compiling against them behaves the same
/// on a phone as on a PC, with no files to find on disk.
/// </summary>
public sealed class EmbeddedReferenceProvider : IReferenceProvider
{
    private const string PackageAssemblyName = "Basic.Reference.Assemblies.Net100";

    private readonly Lazy<ImmutableArray<MetadataReference>> _references =
        new(Load, LazyThreadSafetyMode.ExecutionAndPublication);

    public ImmutableArray<MetadataReference> GetReferences() => _references.Value;

    private static ImmutableArray<MetadataReference> Load()
    {
        var package = Assembly.Load(new AssemblyName(PackageAssemblyName));
        var builder = ImmutableArray.CreateBuilder<MetadataReference>();

        foreach (var resourceName in package.GetManifestResourceNames())
        {
            if (!resourceName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            using var resource = package.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Resource '{resourceName}' could not be opened.");
            using var buffer = new MemoryStream();
            resource.CopyTo(buffer);

            builder.Add(MetadataReference.CreateFromImage(ImmutableArray.Create(buffer.ToArray()), filePath: resourceName));
        }

        if (builder.Count == 0)
        {
            throw new InvalidOperationException($"No reference assemblies were found in {PackageAssemblyName}.");
        }

        return builder.ToImmutable();
    }
}
