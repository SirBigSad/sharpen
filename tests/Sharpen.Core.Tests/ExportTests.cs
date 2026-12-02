using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using Sharpen.Core.Compilation;
using Sharpen.Core.Packages;
using Sharpen.Core.Projects;
using Sharpen.Core.Publishing;

namespace Sharpen.Core.Tests;

/// <summary>Exporting a project as a Windows game that runs without Sharpen.</summary>
public sealed class ExportTests : IDisposable
{
    private const string Placeholder = "c3ab8ff13720e8ad9047dd39466b3c8974e592c2fa383d4a3960714caef0c4f2";

    private const string GameCode = """
        var items = File.ReadAllText("Data/items.json");
        File.WriteAllText("save.txt", "saved");
        Console.WriteLine($"Hello from Emberfall {items}");
        """;

    private readonly string _root = Path.Combine(Path.GetTempPath(), "sharpen-export-tests-" + Guid.NewGuid().ToString("N"));

    private static GameExporter Exporter => new(TestSupport.Compiler);

    public void Dispose() => TestSupport.DeleteFolder(_root);

    [Theory]
    [InlineData("Emberfall", "Emberfall")]
    [InlineData("Dice roller", "DiceRoller")]
    [InlineData("my game: 2!", "MyGame2")]
    [InlineData("2048", "Game2048")]
    [InlineData("   ", "Game")]
    public void Game_names_work_as_file_names(string projectName, string expected)
    {
        Assert.Equal(expected, GameExporter.GameName(projectName));
    }

    [Fact]
    public void The_launcher_gets_the_games_name_where_the_placeholder_was()
    {
        var template = Encoding.UTF8.GetBytes("MZ start " + Placeholder + "\0\0\0 end");

        var launcher = ConsoleGame.Launcher(template, "Emberfall.dll");

        var text = Encoding.UTF8.GetString(launcher);
        Assert.Equal(template.Length, launcher.Length);
        Assert.Contains("MZ start Emberfall.dll\0", text, StringComparison.Ordinal);
        Assert.DoesNotContain(Placeholder, text, StringComparison.Ordinal);
        Assert.EndsWith(" end", text, StringComparison.Ordinal);
    }

    [Fact]
    public void A_launcher_without_exactly_one_placeholder_is_refused()
    {
        Assert.Throws<InvalidOperationException>(() => ConsoleGame.Launcher(Encoding.UTF8.GetBytes("MZ no placeholder"), "Game.dll"));
        Assert.Throws<InvalidOperationException>(() => ConsoleGame.Launcher(Encoding.UTF8.GetBytes(Placeholder + Placeholder), "Game.dll"));
    }

    [Fact]
    public void Exports_the_game_with_its_runtime_and_data_and_zips_it()
    {
        var runtime = FakeRuntime();

        var result = Exporter.Export(Game(), ResolvedPackages.None, runtime, Path.Combine(_root, "Exports"), GameStyle.Console);

        Assert.True(result.Succeeded);
        var folder = result.Folder!;
        Assert.Equal(Path.Combine(_root, "Exports", "Emberfall"), folder);
        Assert.True(File.Exists(Path.Combine(folder, "System.Runtime.dll")));
        Assert.True(File.Exists(Path.Combine(folder, "coreclr.dll")));
        Assert.True(File.Exists(Path.Combine(folder, "hostfxr.dll")));
        Assert.False(File.Exists(Path.Combine(folder, "Sharpen.App.dll")));
        Assert.Equal("MZ"u8.ToArray(), File.ReadAllBytes(Path.Combine(folder, "Emberfall.dll"))[..2]);
        Assert.Contains("Emberfall.dll", Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(folder, "Emberfall.exe"))), StringComparison.Ordinal);
        Assert.Contains("\"version\": \"10.0.1\"", File.ReadAllText(Path.Combine(folder, "Emberfall.runtimeconfig.json")), StringComparison.Ordinal);
        Assert.Equal("[\"sword\"]", File.ReadAllText(Path.Combine(folder, "Data", "items.json")));
        var deps = File.ReadAllText(Path.Combine(folder, "Emberfall.deps.json"));
        Assert.Contains("\"Emberfall.dll\"", deps, StringComparison.Ordinal);
        Assert.Contains("\"runtimepack.Microsoft.NETCore.App.Runtime.win-x64/10.0.1\"", deps, StringComparison.Ordinal);
        Assert.Contains("\"coreclr.dll\"", deps, StringComparison.Ordinal);

        using var zip = ZipFile.OpenRead(result.ZipFile!);
        Assert.Contains(zip.Entries, e => e.FullName.Replace('\\', '/') == "Emberfall/Emberfall.exe");
    }

    [Fact]
    public void A_game_window_is_a_copy_of_sharpen_that_plays_the_game()
    {
        var runtime = FakeRuntime();
        var exports = Path.Combine(_root, "Exports");
        Directory.CreateDirectory(Path.Combine(exports, "Emberfall"));
        File.WriteAllText(Path.Combine(exports, "Emberfall", "left-over.txt"), "from an earlier export");

        var result = Exporter.Export(Game(), ResolvedPackages.None, runtime, exports, GameStyle.Window);

        Assert.True(result.Succeeded);
        var folder = result.Folder!;
        Assert.True(File.Exists(Path.Combine(folder, "Emberfall.exe")));
        Assert.False(File.Exists(Path.Combine(folder, "Sharpen.App.exe")));
        Assert.True(File.Exists(Path.Combine(folder, "Sharpen.App.dll")));
        Assert.True(File.Exists(Path.Combine(folder, "wwwroot", "index.html")));
        Assert.True(File.Exists(Path.Combine(folder, "Emberfall.pri")));
        Assert.False(File.Exists(Path.Combine(folder, "Sharpen.App.pdb")));
        Assert.False(Directory.Exists(Path.Combine(folder, "Export")));
        Assert.False(File.Exists(Path.Combine(folder, "left-over.txt")));
        Assert.Equal("[\"sword\"]", File.ReadAllText(Path.Combine(folder, "Data", "items.json")));

        var manifest = PlayManifest.Find(folder);
        Assert.NotNull(manifest);
        Assert.Equal("Emberfall", manifest.Title);
        Assert.Equal("MZ"u8.ToArray(), File.ReadAllBytes(Path.Combine(folder, manifest.Program))[..2]);
        Assert.True(manifest.Packages(folder).IsEmpty);
    }

    [Fact]
    public void A_game_that_does_not_compile_is_not_exported()
    {
        var project = Game();
        project.Files[0].Text = "Console.WriteLine(";

        var result = Exporter.Export(project, ResolvedPackages.None, FakeRuntime(), Path.Combine(_root, "Exports"), GameStyle.Window);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Problems, p => p.Severity == IssueSeverity.Error);
        Assert.False(Directory.Exists(Path.Combine(_root, "Exports")));
    }

    /// <summary>
    /// The real thing: exports a game from the Windows app CI has just built, runs its .exe and reads what it prints.
    /// CI's Windows job sets SHARPEN_WINDOWS_APP; anywhere else there's no Windows app to export from, so it does nothing.
    /// </summary>
    [Fact]
    public async Task Exported_games_run_on_windows()
    {
        var app = Environment.GetEnvironmentVariable("SHARPEN_WINDOWS_APP");
        if (string.IsNullOrEmpty(app) || !OperatingSystem.IsWindows())
        {
            return;
        }

        var result = Exporter.Export(Game(), ResolvedPackages.None, WindowsRuntime(app), Path.Combine(_root, "Exports"), GameStyle.Console);
        Assert.True(result.Succeeded);

        Assert.Equal("Hello from Emberfall [\"sword\"]", await PlayAsync(result.Folder!, "Emberfall"));
        Assert.Equal("saved", File.ReadAllText(Path.Combine(result.Folder!, "save.txt")));
    }

    [Fact]
    public async Task Exported_games_carry_their_packages_on_windows()
    {
        var app = Environment.GetEnvironmentVariable("SHARPEN_WINDOWS_APP");
        if (string.IsNullOrEmpty(app) || !OperatingSystem.IsWindows())
        {
            return;
        }

        using var http = new HttpClient();
        var restorer = new PackageRestorer(
            new NuGetFeed(http),
            new PackageCache(Path.Combine(_root, "Packages"), RuntimeIds.Current),
            new FrameworkAssemblies(new EmbeddedReferenceProvider()),
            RuntimeIds.Current);
        var project = new CodeProject
        {
            Id = "ledger",
            Name = "Ledger",
            Packages = [new PackageReference("Microsoft.Data.Sqlite", "10.0.0")],
            Files =
            [
                new CodeFile
                {
                    Name = "Program.cs",
                    Text = """
                        using Microsoft.Data.Sqlite;

                        using var connection = new SqliteConnection("Data Source=ledger.db");
                        connection.Open();
                        var command = connection.CreateCommand();
                        command.CommandText = "CREATE TABLE gold (amount INTEGER); INSERT INTO gold VALUES (40), (2); SELECT SUM(amount) FROM gold;";
                        Console.WriteLine(command.ExecuteScalar());
                        """,
                },
            ],
        };
        var restore = await restorer.RestoreAsync(project.Packages);
        Assert.True(restore.Succeeded, restore.Error);

        var result = Exporter.Export(project, restore.Packages!, WindowsRuntime(app), Path.Combine(_root, "Exports"), GameStyle.Console);
        Assert.True(result.Succeeded, string.Join("\n", result.Problems.Select(p => p.Message)));

        Assert.Equal("42", await PlayAsync(result.Folder!, "Ledger"));
    }

    /// <summary>The real thing for game windows: exports one, starts its .exe and waits for the game to begin.</summary>
    [Fact]
    public async Task Exported_game_windows_open_and_play_on_windows()
    {
        var app = Environment.GetEnvironmentVariable("SHARPEN_WINDOWS_APP");
        if (string.IsNullOrEmpty(app) || !OperatingSystem.IsWindows())
        {
            return;
        }

        var project = new CodeProject
        {
            Id = "window",
            Name = "Window Test",
            Files =
            [
                new CodeFile
                {
                    Name = "Program.cs",
                    Text = """
                        using Sharpen.UI;

                        File.WriteAllText("started.txt", "The game is running.");
                        var game = new App("Window Test");
                        game.AddPage("road", page =>
                        {
                            page.Paragraph(p => p.Add("You see ").Add("a wolf", ConsoleColor.Yellow, "Beast. Hunts in packs."));
                            page.Button("Wait", () => { });
                        });
                        game.Run("road");
                        """,
                },
            ],
        };
        var result = Exporter.Export(project, ResolvedPackages.None, WindowsRuntime(app), Path.Combine(_root, "Exports"), GameStyle.Window);
        Assert.True(result.Succeeded, string.Join("\n", result.Problems.Select(p => p.Message)));

        using var game = Process.Start(new ProcessStartInfo(Path.Combine(result.Folder!, "WindowTest.exe")) { WorkingDirectory = result.Folder! })!;
        try
        {
            var started = Path.Combine(result.Folder!, "started.txt");
            for (var waited = 0; waited < 120 && !File.Exists(started); waited++)
            {
                Assert.False(game.HasExited, $"The game window closed with {(game.HasExited ? game.ExitCode : 0)} before the game began.");
                await Task.Delay(1000);
            }

            Assert.True(File.Exists(started), "The game window opened but the game never began.");
            Assert.False(game.HasExited);
        }
        finally
        {
            game.Kill(entireProcessTree: true);
            await game.WaitForExitAsync();
        }
    }

    private static ExportRuntime WindowsRuntime(string app) => new(app, "Sharpen.App", Path.Combine(app, "Export", "apphost.exe"));

    /// <summary>Runs an exported game's .exe in its folder and returns what it printed, once it has exited cleanly.</summary>
    private static async Task<string> PlayAsync(string folder, string name)
    {
        using var game = Process.Start(new ProcessStartInfo(Path.Combine(folder, name + ".exe"))
        {
            WorkingDirectory = folder,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        })!;
        var output = await game.StandardOutput.ReadToEndAsync();
        var errors = await game.StandardError.ReadToEndAsync();
        await game.WaitForExitAsync();

        Assert.True(game.ExitCode == 0, $"The game exited with {game.ExitCode}.\n{output}\n{errors}");
        return output.Trim();
    }

    private static CodeProject Game() => new()
    {
        Id = "emberfall",
        Name = "Emberfall",
        Files =
        [
            new CodeFile { Name = "Program.cs", Text = GameCode },
            new CodeFile { Name = "Data/items.json", Text = "[\"sword\"]" },
        ],
    };

    /// <summary>A folder shaped like Sharpen for Windows: a few runtime files, the list of them, and a launcher template.</summary>
    private ExportRuntime FakeRuntime()
    {
        var app = Path.Combine(_root, "App");
        Directory.CreateDirectory(app);
        foreach (var file in new[] { "System.Runtime.dll", "coreclr.dll", "hostfxr.dll", "Sharpen.App.dll", "Sharpen.App.exe", "Sharpen.App.pri", "Sharpen.App.pdb", "wwwroot/index.html" })
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(app, file))!);
            File.WriteAllText(Path.Combine(app, file), file);
        }

        File.WriteAllText(Path.Combine(app, "Sharpen.App.deps.json"), """
            {
              "runtimeTarget": { "name": ".NETCoreApp,Version=v10.0/win-x64" },
              "targets": {
                ".NETCoreApp,Version=v10.0/win-x64": {
                  "Sharpen.App/1.0.0": { "runtime": { "Sharpen.App.dll": {} } },
                  "runtimepack.Microsoft.NETCore.App.Runtime.win-x64/10.0.1": {
                    "runtime": { "System.Runtime.dll": {} },
                    "native": { "coreclr.dll": {} }
                  }
                }
              }
            }
            """);
        var appHost = Path.Combine(app, "Export", "apphost.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(appHost)!);
        File.WriteAllBytes(appHost, Encoding.UTF8.GetBytes("MZ" + Placeholder + new string('\0', 32)));
        return new ExportRuntime(app, "Sharpen.App", appHost);
    }
}
