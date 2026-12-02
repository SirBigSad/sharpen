using System.IO.Compression;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Tests;

/// <summary>NuGet packages: versions, frameworks, resolving dependencies, the cache, and programs that use packages.</summary>
public sealed class PackageTests : IDisposable
{
    private static readonly FrameworkAssemblies Framework = new(new EmbeddedReferenceProvider());

    private readonly string _root = Path.Combine(Path.GetTempPath(), "sharpen-package-tests-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Theory]
    [InlineData("1.0", "1.0.0")]
    [InlineData("2.1.11", "2.1.11")]
    [InlineData("4.5.0.1", "4.5.0.1")]
    [InlineData("10.0.0-rc.2.25502.107", "10.0.0-rc.2.25502.107")]
    [InlineData("1.0.0+abc123", "1.0.0")]
    public void Versions_read_and_print_in_normal_form(string text, string normal)
    {
        Assert.Equal(normal, PackageVersion.Parse(text).ToString());
    }

    [Fact]
    public void Versions_sort_as_semver_says()
    {
        var sorted = new[] { "1.0.0", "1.0.0-beta.10", "1.0.0-beta.2", "1.0.0-alpha", "0.9.9", "1.0.0.1", "1.0.0-beta" }
            .Select(PackageVersion.Parse)
            .Order()
            .Select(v => v.ToString());

        Assert.Equal(new[] { "0.9.9", "1.0.0-alpha", "1.0.0-beta", "1.0.0-beta.2", "1.0.0-beta.10", "1.0.0", "1.0.0.1" }, sorted);
        Assert.Equal(PackageVersion.Parse("1.0"), PackageVersion.Parse("1.0.0"));
    }

    [Theory]
    [InlineData("1.0", "0.9", false)]
    [InlineData("1.0", "1.0", true)]
    [InlineData("1.0", "7.0", true)]
    [InlineData("[1.0]", "1.0.1", false)]
    [InlineData("[1.0,2.0)", "2.0", false)]
    [InlineData("[1.0,2.0)", "1.9.9", true)]
    [InlineData("(1.0,)", "1.0", false)]
    [InlineData("(,2.0]", "2.0", true)]
    [InlineData("", "0.0.1", true)]
    public void Ranges_accept_the_versions_nuget_does(string range, string version, bool accepted)
    {
        Assert.Equal(accepted, VersionRange.Parse(range).Satisfies(PackageVersion.Parse(version)));
    }

    [Fact]
    public void The_best_framework_for_net10_is_the_newest_net_then_net_standard()
    {
        Assert.Equal("net8.0", PackageFramework.BestForNet10(["net462", "netstandard2.0", "net8.0", "net6.0", "net10.0-windows10.0.19041", "net11.0"]));
        Assert.Equal("netcoreapp3.1", PackageFramework.BestForNet10(["netstandard2.1", "netcoreapp3.1"]));
        Assert.Equal(".NETStandard2.0", PackageFramework.BestForNet10([".NETFramework4.6.2", ".NETStandard2.0"]));
        Assert.Null(PackageFramework.BestForNet10(["net462", "monoandroid90", "net10.0-android"]));
    }

    [Fact]
    public void A_nuspec_gives_the_dependencies_for_the_best_framework()
    {
        var nuspec = Nuspec.Parse(NuspecXml("Dice", "1.0.0", """
            <group targetFramework=".NETFramework4.6.2"><dependency id="Old" version="1.0" /></group>
            <group targetFramework=".NETStandard2.0"><dependency id="Shim" version="1.0" /></group>
            <group targetFramework="net8.0"><dependency id="Numbers" version="[1.0.0, )" exclude="Build" /></group>
            """));

        var dependency = Assert.Single(nuspec.DependenciesForNet10());
        Assert.Equal("Numbers", dependency.Id);
        Assert.Equal(PackageVersion.Parse("1.0.0"), dependency.Range.Min);
    }

    [Fact]
    public async Task Restoring_picks_lowest_matching_versions_and_lets_the_highest_request_win()
    {
        var feed = new FakeFeed();
        var numbers10 = feed.Add("Sharpen.Test.Numbers", "1.0.0", Library("Numbers", "1.0.0"), dependencies: "");
        feed.Add("Sharpen.Test.Numbers", "1.2.0", Library("Numbers", "1.2.0"), dependencies: "", extraFiles: [("lib/net8.0/System.Text.Json.dll", new byte[] { 1, 2, 3 })]);
        feed.Add("Sharpen.Test.Numbers", "2.0.0", Library("Numbers", "2.0.0"), dependencies: "");
        feed.Add("Sharpen.Test.Dice", "1.0.0", Library("Dice", "1.0.0", numbers10), dependencies: """
            <group targetFramework="net8.0">
              <dependency id="Sharpen.Test.Numbers" version="1.0.0" />
              <dependency id="System.Memory" version="4.5.5" />
            </group>
            """);
        feed.Add("Sharpen.Test.Loot", "3.0.0", Library("Loot", "3.0.0"), dependencies: """
            <group targetFramework=".NETStandard2.0"><dependency id="Sharpen.Test.Numbers" version="[1.2.0, 2.0.0)" /></group>
            """);

        var result = await Restorer(feed).RestoreAsync([new PackageReference("Sharpen.Test.Dice", "1.0.0"), new PackageReference("Sharpen.Test.Loot", "3.0.0")]);

        Assert.True(result.Succeeded, result.Error);
        var packages = result.Packages!;
        Assert.Equal(
            new[] { "Sharpen.Test.Dice 1.0.0", "Sharpen.Test.Loot 3.0.0", "Sharpen.Test.Numbers 1.2.0" },
            packages.Packages.Select(p => $"{p.Id} {p.Version}"));
        Assert.DoesNotContain(feed.Requests, request => request.Contains("System.Memory", StringComparison.OrdinalIgnoreCase));
        Assert.Null(packages.FindRuntimeAssembly("System.Text.Json"));
        Assert.NotNull(packages.FindRuntimeAssembly("Numbers"));
    }

    [Fact]
    public async Task Restored_packages_work_offline_and_a_program_can_use_them()
    {
        var feed = new FakeFeed();
        var numbers10 = feed.Add("Sharpen.Test.Numbers", "1.0.0", Library("Numbers", "1.0.0"), dependencies: "");
        feed.Add("Sharpen.Test.Numbers", "1.2.0", Library("Numbers", "1.2.0"), dependencies: "");
        feed.Add("Sharpen.Test.Dice", "1.0.0", Library("Dice", "1.0.0", numbers10), dependencies: """
            <dependency id="Sharpen.Test.Numbers" version="1.2.0" />
            """);
        IReadOnlyList<PackageReference> references = [new PackageReference("Sharpen.Test.Dice", "1.0.0")];
        Assert.True((await Restorer(feed).RestoreAsync(references)).Succeeded);

        var offline = await Restorer(new FakeFeed { IsOffline = true }).RestoreAsync(references);

        Assert.True(offline.Succeeded, offline.Error);
        var packages = offline.Packages!;
        var compiled = TestSupport.Compiler.Compile(
            [new SourceFile("Program.cs", "Console.WriteLine(Dice.Roller.Roll(3));\nConsole.WriteLine(Numbers.Maths.Version);")],
            packages);
        Assert.True(compiled.Succeeded, string.Join("\n", compiled.Diagnostics.Select(d => d.Message)));
        var session = new ProgramRunner().Start(compiled.Image!, RunOptions.Check([]) with { Packages = packages });
        await TestSupport.WaitAsync(session);
        Assert.Equal(RunState.Completed, session.State);
        Assert.Equal("6\n1.2.0\n", session.StandardOutput.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Restoring_offline_without_the_packages_explains_what_to_do()
    {
        var result = await Restorer(new FakeFeed { IsOffline = true }).RestoreAsync([new PackageReference("Sharpen.Test.Dice", "1.0.0")]);

        Assert.False(result.Succeeded);
        Assert.Contains("Connect to the internet once", result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_package_only_for_dotnet_framework_gets_a_warning()
    {
        var feed = new FakeFeed();
        feed.Add("Sharpen.Test.Old", "1.0.0", Library("Old", "1.0.0"), dependencies: "", framework: "net462");

        var result = await Restorer(feed).RestoreAsync([new PackageReference("Sharpen.Test.Old", "1.0.0")]);

        Assert.True(result.Succeeded);
        Assert.Contains("isn't built for .NET 10", Assert.Single(result.Warnings), StringComparison.Ordinal);
    }

    private PackageRestorer Restorer(IPackageFeed feed) =>
        new(feed, new PackageCache(_root, RuntimeIds.Current), Framework, RuntimeIds.Current);

    /// <summary>A class library compiled on the spot, as a package's assembly.</summary>
    private static byte[] Library(string name, string version, byte[]? reference = null)
    {
        var code = name switch
        {
            "Numbers" => $"namespace Numbers; public static class Maths {{ public static int Double(int x) => x * 2; public static string Version => \"{version}\"; }}",
            "Dice" => "namespace Dice; public static class Roller { public static int Roll(int sides) => Numbers.Maths.Double(sides); }",
            _ => $"namespace {name}; public static class Thing {{ }}",
        };
        var references = new EmbeddedReferenceProvider().GetReferences().ToList();
        if (reference is not null)
        {
            references.Add(MetadataReference.CreateFromImage(reference));
        }

        var compilation = CSharpCompilation.Create(
            name,
            [CSharpSyntaxTree.ParseText(code, CompilationFactory.ParseOptions)],
            references,
            new CSharpCompilationOptions(Microsoft.CodeAnalysis.OutputKind.DynamicallyLinkedLibrary));
        using var image = new MemoryStream();
        var emitted = compilation.Emit(image);
        Assert.True(emitted.Success, string.Join("\n", emitted.Diagnostics));
        return image.ToArray();
    }

    private static string NuspecXml(string id, string version, string dependencies) => $"""
        <?xml version="1.0" encoding="utf-8"?>
        <package xmlns="http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd">
          <metadata>
            <id>{id}</id>
            <version>{version}</version>
            <dependencies>{dependencies}</dependencies>
          </metadata>
        </package>
        """;

    /// <summary>A feed in memory, which records what was asked of it and can pretend to be offline.</summary>
    private sealed class FakeFeed : IPackageFeed
    {
        private readonly Dictionary<(string Id, string Version), byte[]> _packages = new();

        public bool IsOffline { get; init; }

        public List<string> Requests { get; } = [];

        /// <summary>Adds a package with its assembly in lib/{framework}, and returns the assembly.</summary>
        public byte[] Add(
            string id,
            string version,
            byte[] assembly,
            string dependencies,
            string framework = "net8.0",
            IReadOnlyList<(string Path, byte[] Bytes)>? extraFiles = null)
        {
            using var nupkg = new MemoryStream();
            using (var zip = new ZipArchive(nupkg, ZipArchiveMode.Create, leaveOpen: true))
            {
                Write(zip, $"{id}.nuspec", Encoding.UTF8.GetBytes(NuspecXml(id, version, dependencies)));
                var assemblyName = id.Split('.')[^1];
                Write(zip, $"lib/{framework}/{assemblyName}.dll", assembly);
                Write(zip, "build/ignored.targets", [0]);
                foreach (var (path, bytes) in extraFiles ?? [])
                {
                    Write(zip, path, bytes);
                }
            }

            _packages[(id.ToLowerInvariant(), version)] = nupkg.ToArray();
            return assembly;
        }

        public Task<IReadOnlyList<PackageVersion>> GetVersionsAsync(string id, CancellationToken cancellationToken)
        {
            Record($"versions {id}");
            IReadOnlyList<PackageVersion> versions = _packages.Keys
                .Where(key => key.Id == id.ToLowerInvariant())
                .Select(key => PackageVersion.Parse(key.Version))
                .Order()
                .ToList();
            return Task.FromResult(versions);
        }

        public Task<byte[]> DownloadAsync(string id, PackageVersion version, CancellationToken cancellationToken)
        {
            Record($"download {id} {version}");
            return _packages.TryGetValue((id.ToLowerInvariant(), version.ToString()), out var nupkg)
                ? Task.FromResult(nupkg)
                : throw new HttpRequestException($"{id} {version} isn't on the feed.");
        }

        public Task<IReadOnlyList<PackageSearchResult>> SearchAsync(string query, int take, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        private void Record(string request)
        {
            if (IsOffline)
            {
                throw new HttpRequestException("No internet.");
            }

            Requests.Add(request);
        }

        private static void Write(ZipArchive zip, string path, byte[] bytes)
        {
            using var stream = zip.CreateEntry(path).Open();
            stream.Write(bytes);
        }
    }
}
