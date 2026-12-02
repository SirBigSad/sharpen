using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;
using Sharpen.Core.Packages;

namespace Sharpen.Core.Tests;

/// <summary>A test that downloads real packages from nuget.org, so it only runs where SHARPEN_ONLINE_TESTS is set, as in CI.</summary>
public sealed class OnlineFactAttribute : FactAttribute
{
    public OnlineFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("SHARPEN_ONLINE_TESTS") != "1")
        {
            Skip = "Downloads from nuget.org: set SHARPEN_ONLINE_TESTS=1 to run it.";
        }
    }
}

/// <summary>Real databases through real packages: SQLite with Microsoft.Data.Sqlite, and Entity Framework Core.</summary>
public sealed class OnlinePackageTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "sharpen-online-packages-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [OnlineFact]
    public async Task A_program_can_use_sqlite()
    {
        var output = await RunWithAsync([new PackageReference("Microsoft.Data.Sqlite", "10.0.0")], """
            using Microsoft.Data.Sqlite;

            using var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();
            var create = connection.CreateCommand();
            create.CommandText = "CREATE TABLE heroes (name TEXT, level INTEGER); INSERT INTO heroes VALUES ('Ayla', 7), ('Bryn', 3);";
            create.ExecuteNonQuery();
            var query = connection.CreateCommand();
            query.CommandText = "SELECT name FROM heroes WHERE level > $level";
            query.Parameters.AddWithValue("$level", 5);
            Console.WriteLine(query.ExecuteScalar());
            """);

        Assert.Equal("Ayla\n", output);
    }

    [OnlineFact]
    public async Task A_program_can_use_entity_framework_core()
    {
        var output = await RunWithAsync([new PackageReference("Microsoft.EntityFrameworkCore.Sqlite", "10.0.0")], """
            using Microsoft.EntityFrameworkCore;

            using (var db = new GameDb())
            {
                db.Database.EnsureCreated();
                db.Heroes.Add(new Hero { Name = "Ayla", Level = 7 });
                db.Heroes.Add(new Hero { Name = "Bryn", Level = 3 });
                db.SaveChanges();
            }

            using (var db = new GameDb())
            {
                Console.WriteLine(db.Heroes.Single(h => h.Level > 5).Name);
            }

            public class Hero
            {
                public int Id { get; set; }
                public string Name { get; set; } = "";
                public int Level { get; set; }
            }

            public class GameDb : DbContext
            {
                public DbSet<Hero> Heroes => Set<Hero>();

                protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlite("Data Source=game.db");
            }
            """);

        Assert.Equal("Ayla\n", output);
    }

    private async Task<string> RunWithAsync(IReadOnlyList<PackageReference> references, string code)
    {
        using var http = new HttpClient();
        var restorer = new PackageRestorer(
            new NuGetFeed(http),
            new PackageCache(_root, RuntimeIds.Current),
            new FrameworkAssemblies(new EmbeddedReferenceProvider()),
            RuntimeIds.Current);
        var restore = await restorer.RestoreAsync(references);
        Assert.True(restore.Succeeded, restore.Error);

        var compiled = TestSupport.Compiler.Compile([new SourceFile("Program.cs", code)], restore.Packages);
        Assert.True(compiled.Succeeded, string.Join("\n", compiled.Diagnostics.Select(d => $"{d.Id} ({d.Line},{d.Column}): {d.Message}")));

        var session = new ProgramRunner().Start(compiled.Image!, RunOptions.Check([]) with { Packages = restore.Packages!, Timeout = TimeSpan.FromSeconds(60) });
        await TestSupport.WaitAsync(session, 90_000);
        Assert.True(session.State == RunState.Completed, session.FailureMessage);
        return session.StandardOutput.ReplaceLineEndings("\n");
    }
}
