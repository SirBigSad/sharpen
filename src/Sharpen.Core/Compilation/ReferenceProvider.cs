using System.Collections;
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

        var fromResources = LoadFromResources(package);
        if (fromResources.Length > 0)
        {
            return fromResources;
        }

        var fromApi = LoadFromPublicApi(package);
        if (fromApi.Length > 0)
        {
            return fromApi;
        }

        throw new InvalidOperationException(
            $"No reference assemblies were found in {PackageAssemblyName}. Resources: "
            + string.Join(", ", package.GetManifestResourceNames().Take(10)));
    }

    /// <summary>Reads every embedded resource that is a .NET assembly (a PE image starts with "MZ").</summary>
    private static ImmutableArray<MetadataReference> LoadFromResources(Assembly package)
    {
        var builder = ImmutableArray.CreateBuilder<MetadataReference>();
        foreach (var resourceName in package.GetManifestResourceNames())
        {
            using var resource = package.GetManifestResourceStream(resourceName);
            if (resource is null)
            {
                continue;
            }

            using var buffer = new MemoryStream();
            resource.CopyTo(buffer);
            var image = buffer.ToArray();
            if (image.Length > 2 && image[0] == (byte)'M' && image[1] == (byte)'Z')
            {
                builder.Add(MetadataReference.CreateFromImage(ImmutableArray.Create(image), filePath: resourceName));
            }
        }

        return builder.ToImmutable();
    }

    /// <summary>Falls back to the package's own "All" list of references, wherever it lives.</summary>
    private static ImmutableArray<MetadataReference> LoadFromPublicApi(Assembly package)
    {
        foreach (var type in package.GetExportedTypes())
        {
            var all = type.GetProperty("All", BindingFlags.Public | BindingFlags.Static);
            if (all is not null && typeof(IEnumerable).IsAssignableFrom(all.PropertyType)
                && all.GetValue(null) is IEnumerable references)
            {
                var result = references.OfType<MetadataReference>().ToImmutableArray();
                if (result.Length > 0)
                {
                    return result;
                }
            }
        }

        return [];
    }
}
