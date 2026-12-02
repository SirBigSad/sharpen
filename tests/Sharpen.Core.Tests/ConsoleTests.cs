using Sharpen.Core.Execution;
using Sharpen.Core.Projects;

namespace Sharpen.Core.Tests;

/// <summary>Sharpen's console: colours, clearing, the cursor, key presses and the rest of what games need.</summary>
public sealed class ConsoleTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "sharpen-console-tests-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public async Task Colours_show_on_the_screen()
    {
        var session = await RunAsync("""
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("hit");
            Console.ResetColor();
            Console.Write("ok");
            """);

        Assert.Equal(
            new[]
            {
                new ScreenRun("hit", new CellStyle(OutputKind.Standard, ConsoleColor.Red, ConsoleColor.Black)),
                new ScreenRun("ok", CellStyle.Plain(OutputKind.Standard)),
            },
            session.Screen);
    }

    [Fact]
    public async Task Clear_empties_the_screen_but_not_the_transcript()
    {
        var session = await RunAsync("""
            using static System.Console;
            Write("a");
            Clear();
            Write("b");
            """);

        Assert.Equal("b", session.ScreenText);
        Assert.Equal("ab", session.StandardOutput);
    }

    [Fact]
    public async Task Clearing_after_setting_a_background_fills_the_screen_with_it()
    {
        var session = await RunAsync("Console.BackgroundColor = ConsoleColor.DarkBlue;\nConsole.Clear();");

        Assert.Equal(ConsoleColor.DarkBlue, session.ScreenBackground);
    }

    [Fact]
    public async Task Text_goes_where_the_cursor_is()
    {
        var session = await RunAsync("""
            Console.SetCursorPosition(2, 1);
            Console.Write("X");
            var (left, top) = Console.GetCursorPosition();
            Console.SetCursorPosition(0, 2);
            Console.Write($"{left},{top},{Console.CursorLeft}");
            """);

        Assert.Equal("\n  X\n3,1,0", session.ScreenText);
    }

    [Fact]
    public async Task ReadKey_waits_for_a_key_from_the_app()
    {
        var image = TestSupport.CompileOrFail("var key = Console.ReadKey(true);\nConsole.WriteLine(key.Key);");
        var session = new ProgramRunner().Start(image);

        await WaitUntilAsync(() => session.IsWaitingForKey);
        Assert.True(session.UsesKeys);
        Assert.True(ConsoleKeys.TryParse("ArrowUp", out var up));
        session.SendKey(up);

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal("UpArrow", session.StandardOutput.Trim());
    }

    [Fact]
    public async Task Checks_give_ReadKey_one_key_per_input_line_and_echo_unless_intercepted()
    {
        var session = await RunAsync(
            """
            var first = Console.ReadKey();
            var second = Console.ReadKey(intercept: true);
            Console.WriteLine();
            Console.WriteLine($"{first.KeyChar} {second.Key}");
            """,
            new RunOptions { Input = ["w", "Escape"], Interactive = false });

        Assert.Equal(RunState.Completed, session.State);
        Assert.Equal("w Escape", session.StandardOutput.Trim());
        Assert.Contains(session.Chunks, c => c is { Kind: OutputKind.Input, Text: "w" });
    }

    [Fact]
    public async Task KeyAvailable_says_whether_a_key_is_waiting()
    {
        var session = await RunAsync(
            "Console.WriteLine(Console.KeyAvailable);",
            new RunOptions { Input = ["x"], Interactive = false });

        Assert.Equal("True", session.StandardOutput.Trim());
        Assert.True(session.UsesKeys);
    }

    [Fact]
    public async Task The_window_size_is_the_apps_console_size()
    {
        var session = await RunAsync(
            "Console.WriteLine($\"{Console.WindowWidth}x{Console.WindowHeight}\");",
            new RunOptions { WindowSize = (40, 12) });

        Assert.Equal("40x12", session.StandardOutput.Trim());
    }

    [Fact]
    public async Task The_title_reaches_the_app()
    {
        var session = await RunAsync("Console.Title = \"Emberfall\";");

        Assert.Equal("Emberfall", session.Title);
    }

    [Fact]
    public async Task Beeps_reach_the_app()
    {
        var image = TestSupport.CompileOrFail("Console.ReadLine();\nConsole.Beep(440, 20);");
        var session = new ProgramRunner().Start(image);
        var beeps = new List<(int, int)>();
        session.Beeped += (frequency, duration) => beeps.Add((frequency, duration));

        await WaitUntilAsync(() => session.IsWaitingForInput);
        session.SendInput("go");

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal(new[] { (440, 20) }, beeps);
    }

    [Fact]
    public async Task A_beep_out_of_range_fails_as_it_would_on_windows()
    {
        var session = await RunAsync("Console.Beep(10, 10);");

        Assert.Equal(RunState.Failed, session.State);
        Assert.StartsWith("ArgumentOutOfRangeException", session.FailureMessage);
    }

    [Fact]
    public async Task Every_redirected_member_compiles_and_runs()
    {
        var session = await RunAsync("""
            using System.Text;
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;
            Console.SetWindowSize(100, 30);
            Console.SetBufferSize(100, 30);
            Console.WindowWidth = 100;
            Console.WindowHeight = 30;
            Console.BufferWidth = 100;
            Console.BufferHeight = 30;
            Console.Title = "Test";
            Console.BackgroundColor = ConsoleColor.Black;
            Console.CursorLeft = 1;
            Console.CursorTop = 0;
            Action beep = Console.Beep;
            Console.Write(Console.CursorVisible ? "visible" : "hidden");
            Console.Write($" {Console.BufferWidth} {Console.OutputEncoding.WebName} {Console.KeyAvailable}");
            """);

        Assert.Equal(RunState.Completed, session.State);
        Assert.Equal("hidden 80 utf-8 False", session.StandardOutput);
        Assert.Equal(" hidden 80 utf-8 False", session.ScreenText);
    }

    [Fact]
    public async Task Members_that_only_share_a_name_are_left_alone()
    {
        var session = await RunAsync("""
            var items = new List<int> { 1, 2 };
            items.Clear();
            var game = new Game();
            game.Clear();
            Console.WriteLine($"{items.Count} {game.Cleared}");

            class Game
            {
                public bool Cleared { get; private set; }

                public void Clear() => Cleared = true;
            }
            """);

        Assert.Equal("0 True", session.StandardOutput.Trim());
    }

    [Fact]
    public async Task Saved_files_stay_in_the_working_folder_between_runs()
    {
        var options = new RunOptions { WorkingDirectory = _folder };

        await RunAsync("File.WriteAllText(\"save.txt\", \"level 3\");", options);
        var session = await RunAsync("Console.WriteLine(File.ReadAllText(\"save.txt\"));", options);

        Assert.Equal("level 3", session.StandardOutput.Trim());
        Assert.True(File.Exists(Path.Combine(_folder, "save.txt")));
    }

    [Fact]
    public async Task Data_files_are_there_for_the_program_to_read()
    {
        var session = await RunAsync(
            "Console.WriteLine(File.ReadAllText(\"Data/items.json\"));",
            new RunOptions { Files = new Dictionary<string, string> { ["Data/items.json"] = "[\"sword\"]" } });

        Assert.Equal("[\"sword\"]", session.StandardOutput.Trim());
    }

    [Fact]
    public async Task Without_a_folder_a_run_gets_a_throwaway_one_and_the_old_directory_comes_back()
    {
        var before = Environment.CurrentDirectory;

        var session = await RunAsync("Console.WriteLine(Environment.CurrentDirectory);");
        var used = session.StandardOutput.Trim();

        Assert.Equal(before, Environment.CurrentDirectory);
        Assert.NotEqual(before, used);
        Assert.False(Directory.Exists(used));
    }

    [Fact]
    public async Task The_transcript_stops_at_its_limit_but_the_screen_keeps_going()
    {
        var session = await RunAsync("for (var i = 0; i < 300; i++) { Console.Write(new string('x', 1000)); }");

        Assert.Equal(RunSession.MaxOutputLength, session.StandardOutput.Length);
        Assert.Contains(session.Chunks, c => c.Kind == OutputKind.System);
        Assert.Equal(300_000, session.ScreenText.Replace("\n", string.Empty, StringComparison.Ordinal).Length);
    }

    [Theory]
    [InlineData("w", ConsoleKey.W, 'w', false)]
    [InlineData("W", ConsoleKey.W, 'W', true)]
    [InlineData("7", ConsoleKey.D7, '7', false)]
    [InlineData(" ", ConsoleKey.Spacebar, ' ', false)]
    [InlineData("ArrowUp", ConsoleKey.UpArrow, '\0', false)]
    [InlineData("UpArrow", ConsoleKey.UpArrow, '\0', false)]
    [InlineData("Enter", ConsoleKey.Enter, '\r', false)]
    [InlineData("escape", ConsoleKey.Escape, '\u001b', false)]
    [InlineData("F5", ConsoleKey.F5, '\0', false)]
    public void Keys_are_named_as_browsers_and_people_name_them(string name, ConsoleKey key, char character, bool shift)
    {
        Assert.True(ConsoleKeys.TryParse(name, out var info));
        Assert.Equal(key, info.Key);
        Assert.Equal(character, info.KeyChar);
        Assert.Equal(shift, (info.Modifiers & ConsoleModifiers.Shift) != 0);
    }

    [Theory]
    [InlineData("12")]
    [InlineData("Shift")]
    [InlineData("")]
    public void Things_that_are_not_keys_are_refused(string name)
    {
        Assert.False(ConsoleKeys.TryParse(name, out _));
    }

    [Fact]
    public void The_screen_overwrites_returns_and_tabs_like_a_terminal()
    {
        var screen = new ConsoleScreen();

        screen.Write("abc\rX\nA\tB", CellStyle.Plain(OutputKind.Standard));

        Assert.Equal("Xbc\nA       B", screen.ToString());
    }

    [Fact]
    public void Old_rows_scroll_away_and_long_lines_wrap()
    {
        var screen = new ConsoleScreen();
        var style = CellStyle.Plain(OutputKind.Standard);

        for (var i = 0; i < ConsoleScreen.MaxRows + 5; i++)
        {
            screen.Write($"line {i}\n", style);
        }

        screen.Write(new string('x', ConsoleScreen.MaxColumns + 1), style);
        var rows = screen.ToString().Split('\n');

        Assert.Equal(ConsoleScreen.MaxRows, rows.Length);
        Assert.Equal($"line {ConsoleScreen.MaxRows + 4}", rows[^3]);
        Assert.Equal("x", rows[^1]);
    }

    [Theory]
    [InlineData("Program.cs", null)]
    [InlineData("Data/items.json", null)]
    [InlineData("notes.txt", null)]
    [InlineData("game.exe", "Use .cs for code, or .json, .txt, .csv, .md or .xml for data.")]
    [InlineData("Data//items.json", "Use letters, numbers, dots and slashes only.")]
    [InlineData("../secret.cs", "Use letters, numbers, dots and slashes only.")]
    [InlineData("C:\\game.cs", "Use letters, numbers, dots and slashes only.")]
    public void File_names_are_checked(string name, string? problem)
    {
        Assert.Equal(problem, ProjectFiles.Problem(name));
    }

    [Fact]
    public void Code_compiles_and_data_files_go_to_the_program()
    {
        var project = ProjectTemplates.Create(ProjectTemplates.ConsoleApp, "Game");
        project.Files.Add(new CodeFile { Name = "Data/items.json", Text = "[]" });

        Assert.DoesNotContain(project.ToSources(), s => s.Name.EndsWith(".json", StringComparison.Ordinal));
        var data = Assert.Single(project.DataFiles());
        Assert.Equal("Data/items.json", data.Key);
        Assert.Equal("[]", data.Value);
    }

    private static async Task<RunSession> RunAsync(string code, RunOptions? options = null)
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail(code), options);
        await TestSupport.WaitAsync(session);
        return session;
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        for (var i = 0; i < 300 && !condition(); i++)
        {
            await Task.Delay(20);
        }

        Assert.True(condition(), "Timed out waiting for the program.");
    }
}
