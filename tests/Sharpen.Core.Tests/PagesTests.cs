using Sharpen.Core.Execution;
using Sharpen.Core.Projects;

namespace Sharpen.Core.Tests;

/// <summary>Sharpen UI: pages on screen in interactive runs, and numbered text menus everywhere else.</summary>
public class PagesTests
{
    private const string Shop = """
        using Sharpen.UI;

        var health = 12;
        var gold = 30;
        var app = new App("Emberfall");
        app.Header(top =>
        {
            top.Bar("Health", health, 30, ConsoleColor.Red);
            top.Text($"Gold: {gold}");
        });
        app.AddPage("camp", page =>
        {
            page.Title("Camp");
            page.Text("The fire crackles.");
            page.Button("Rest", () => health = 30);
            page.Link("Shop", "shop");
            page.Button("Leave", app.Quit);
        });
        app.AddPage("shop", page =>
        {
            page.Title("Shop");
            page.Table(["Item", "Price"], [["Potion", "10"], ["Rope", "4"]]);
            page.Button("Buy potion", () => gold -= 10, enabled: gold >= 10);
            page.Button("Back", app.Back);
        });
        app.Run("camp");
        Console.WriteLine($"Left with {health} health and {gold} gold.");
        """;

    [Fact]
    public async Task Pages_are_numbered_text_menus_when_input_is_preset()
    {
        var session = await RunAsync(Shop, RunOptions.Check(["Rest", "2", "1", "back", "9", "3"]));

        Assert.Equal(RunState.Completed, session.State);
        Assert.Equal(
            """
            Health [########------------] 12/30
            Gold: 30
            ----------------------------------------
            == Camp ==
            The fire crackles.
            [1] Rest
            [2] Shop
            [3] Leave

            Health [####################] 30/30
            Gold: 30
            ----------------------------------------
            == Camp ==
            The fire crackles.
            [1] Rest
            [2] Shop
            [3] Leave

            Health [####################] 30/30
            Gold: 30
            ----------------------------------------
            == Shop ==
            Item    Price
            ------  -----
            Potion  10
            Rope    4
            [1] Buy potion
            [2] Back

            Health [####################] 30/30
            Gold: 20
            ----------------------------------------
            == Shop ==
            Item    Price
            ------  -----
            Potion  10
            Rope    4
            [1] Buy potion
            [2] Back

            Health [####################] 30/30
            Gold: 20
            ----------------------------------------
            == Camp ==
            The fire crackles.
            [1] Rest
            [2] Shop
            [3] Leave
            Choose a number from 1 to 3.
            Left with 30 health and 20 gold.

            """,
            session.StandardOutput.ReplaceLineEndings("\n"));
        Assert.Contains(session.Screen, run => run.Text.Contains("Health", StringComparison.Ordinal) && run.Style.Foreground == ConsoleColor.Red);
    }

    [Fact]
    public async Task Pages_can_be_rendered_and_pressed_from_code()
    {
        var session = await RunAsync("""
            using Sharpen.UI;

            var hp = 5;
            var app = new App("Test");
            app.AddPage("camp", page =>
            {
                page.Bar("HP", hp, 10);
                page.Button("Heal", () => hp = 10);
                page.Button("Locked", () => { }, enabled: false);
                page.TextBox("Name", "Ayla", name => Console.WriteLine($"Named {name}"));
            });
            app.Open("camp");
            Console.WriteLine(app.Render());
            app.Press("Heal");
            app.Type("Name", "Bryn");
            Console.WriteLine(app.Render());
            try { app.Press("Locked"); } catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
            try { app.Press("Fly"); } catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
            """);

        Assert.Equal(
            """
            HP [##########----------] 5/10
            [1] Heal
            [-] Locked
            [2] Name: Ayla
            Named Bryn
            HP [####################] 10/10
            [1] Heal
            [-] Locked
            [2] Name: Ayla
            "Locked" is turned off on the camp page.
            There's no button or text box called "Fly" on the camp page.

            """,
            session.StandardOutput.ReplaceLineEndings("\n"));
    }

    private const string Road = """
        using Sharpen.UI;

        var app = new App("Emberfall");
        app.AddPage("road", page =>
        {
            page.Text("A cold wind.", tip: "Weather: winter.");
            page.Paragraph(p => p.Add("You see ").Add("a wolf", ConsoleColor.Yellow, "Beast. Hunts in packs.").Add(" and ").Add("Mara", ConsoleColor.Green, "A trader."));
            page.Button("Fight", () => { }, tip: "Risky at level 1.");
        });
        """;

    [Fact]
    public async Task Tips_show_as_notes_when_pages_are_text()
    {
        var session = await RunAsync(Road + "app.Open(\"road\");\nConsole.WriteLine(app.Render());");

        Assert.Equal(
            """
            A cold wind.*
              * Weather: winter.
            You see a wolf* and Mara*
              * a wolf: Beast. Hunts in packs.
              * Mara: A trader.
            [1] Fight*
              * Risky at level 1.

            """,
            session.StandardOutput.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Tips_and_coloured_pieces_reach_the_screen()
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail(Road + "app.Run(\"road\");"));

        var page = await PageAsync(session, version: 1);
        session.Stop();
        await TestSupport.WaitAsync(session);

        Assert.Equal(new UiText(UiTextStyle.Body, "A cold wind.", null, "Weather: winter."), page.Body[0]);
        Assert.Equal(
            new[]
            {
                new UiPhrase("You see ", null, null),
                new UiPhrase("a wolf", ConsoleColor.Yellow, "Beast. Hunts in packs."),
                new UiPhrase(" and ", null, null),
                new UiPhrase("Mara", ConsoleColor.Green, "A trader."),
            },
            Assert.IsType<UiParagraph>(page.Body[1]).Phrases);
        Assert.Equal(new UiButton(0, "Fight", true, "Risky at level 1."), page.Body[2]);
    }

    [Fact]
    public async Task A_page_with_nothing_to_press_ends_the_run()
    {
        var session = await RunAsync("""
            using Sharpen.UI;

            var app = new App("Emberfall");
            app.AddPage("end", page => page.Title("The End"));
            app.Run("end");
            Console.WriteLine("done");
            """);

        Assert.Equal("== The End ==\ndone\n", session.StandardOutput.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Interactive_runs_show_pages_on_screen_and_take_presses_and_typing()
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail("""
            using Sharpen.UI;

            var name = "Ayla";
            var app = new App("Emberfall");
            app.Header(top => top.Text($"Hero: {name}", ConsoleColor.Yellow));
            app.AddPage("camp", page =>
            {
                page.Title("Camp");
                page.Row(row =>
                {
                    row.Button("Rest", () => Console.WriteLine("Rested"));
                    row.Button("Leave", app.Quit);
                });
                page.Panel("Bag", bag => bag.Log(["a", "b", "c"], count: 2));
                page.TextBox("Name", name, value => name = value);
                page.Divider();
            });
            app.Run("camp");
            Console.WriteLine($"Bye, {name}");
            """));

        var first = await PageAsync(session, version: 1);
        Assert.Equal(("Emberfall", "camp"), (first.Title, first.Name));
        Assert.Equal(new UiText(UiTextStyle.Body, "Hero: Ayla", ConsoleColor.Yellow), Assert.Single(first.Header));
        Assert.Equal(new UiText(UiTextStyle.Title, "Camp", null), first.Body[0]);
        var row = Assert.IsType<UiRow>(first.Body[1]);
        Assert.Equal(new UiButton(0, "Rest", true), row.Children[0]);
        var panel = Assert.IsType<UiPanel>(first.Body[2]);
        Assert.Equal("Bag", panel.Title);
        Assert.Equal(new[] { "b", "c" }, Assert.IsType<UiLog>(Assert.Single(panel.Children)).Lines);
        var box = Assert.IsType<UiTextBox>(first.Body[3]);
        Assert.Equal(new UiTextBox(2, "Name", "Ayla"), box);
        Assert.IsType<UiDivider>(first.Body[4]);

        session.Ui.Submit(first, box, "Bryn Ash");
        var second = await PageAsync(session, first.Version + 1);
        Assert.Equal("Hero: Bryn Ash", Assert.IsType<UiText>(second.Header[0]).Text);

        session.Ui.Press(first, (UiButton)row.Children[0]);
        var third = await PageAsync(session, second.Version + 1);
        Assert.DoesNotContain("Rested", session.StandardOutput, StringComparison.Ordinal);

        session.Ui.Press(third, (UiButton)((UiRow)third.Body[1]).Children[0]);
        var fourth = await PageAsync(session, third.Version + 1);
        session.Ui.Press(fourth, (UiButton)((UiRow)fourth.Body[1]).Children[1]);

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal("Rested\nBye, Bryn Ash\n", session.StandardOutput.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Stopping_a_program_that_shows_a_page_ends_it()
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail("""
            using Sharpen.UI;

            var app = new App("Emberfall");
            app.AddPage("camp", page => page.Button("Wait", () => { }));
            app.Run("camp");
            """));
        await PageAsync(session, version: 1);

        session.Stop();

        Assert.Equal(RunState.Stopped, await TestSupport.WaitAsync(session));
    }

    private const string Town = """
        using Sharpen.UI;

        var room = "square";
        var app = new App("Emberfall");
        app.AddPage("game", page =>
        {
            page.Row(row =>
            {
                row.Column(1, side =>
                {
                    side.Drawing("Map", 24, 12.5, map =>
                    {
                        map.Rectangle(1, 1, 22, 10.5, ConsoleColor.DarkGray, filled: false);
                        map.Circle(12, 6, 0.75, ConsoleColor.Yellow);
                        map.Line(0, 6, 1, 6, ConsoleColor.Green);
                        map.Text(12, 0.5, "N", size: 0.8);
                        map.Button(10, 0, 4, 1, "Go north", () => room = "gate");
                    });
                    side.SideTabs(tabs =>
                    {
                        tabs.Add("Bag", bag => bag.Text("A rope."));
                        tabs.Add("Stats", stats => stats.Bar("Health", 8, 10));
                    });
                });
                row.Column(2, main => main.Log([$"Room: {room}."]));
            });
        });
        """;

    [Fact]
    public async Task Columns_tabs_and_drawings_are_text_in_a_console()
    {
        var session = await RunAsync(Town + """
            app.Open("game");
            Console.WriteLine(app.Render());
            app.Press("Stats");
            app.Press("Go north");
            Console.WriteLine(app.Render());
            app.OpenTab("Bag");
            Console.WriteLine(app.Render());
            """);

        Assert.Equal(
            """
            [ Map ]
              [1] Go north
            [*] Bag  [2] Stats
              A rope.
            Room: square.
            [ Map ]
              [1] Go north
            [2] Bag  [*] Stats
              Health [################----] 8/10
            Room: gate.
            [ Map ]
              [1] Go north
            [*] Bag  [2] Stats
              A rope.
            Room: gate.

            """,
            session.StandardOutput.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Columns_tabs_and_drawings_reach_the_screen_and_take_presses()
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail(Town + "app.Run(\"game\");"));

        var first = await PageAsync(session, version: 1);
        var row = Assert.IsType<UiRow>(Assert.Single(first.Body));
        var side = Assert.IsType<UiColumn>(row.Children[0]);
        Assert.Equal(1, side.Width);
        var main = Assert.IsType<UiColumn>(row.Children[1]);
        Assert.Equal(2, main.Width);
        Assert.Equal(new[] { "Room: square." }, Assert.IsType<UiLog>(Assert.Single(main.Children)).Lines);

        var map = Assert.IsType<UiDrawing>(side.Children[0]);
        Assert.Equal(("Map", 24d, 12.5d), (map.Name, map.Width, map.Height));
        Assert.Equal(
            new UiShape[]
            {
                new UiRectangle(1, 1, 22, 10.5, ConsoleColor.DarkGray, Filled: false),
                new UiCircle(12, 6, 0.75, ConsoleColor.Yellow, Filled: true),
                new UiLine(0, 6, 1, 6, ConsoleColor.Green),
                new UiLabel(12, 0.5, "N", 0.8, ConsoleColor.White),
            },
            map.Shapes);
        var north = Assert.Single(map.Spots);
        Assert.Equal(new UiSpot(new UiButton(0, "Go north", true), 10, 0, 4, 1), north);

        var tabs = Assert.IsType<UiTabs>(side.Children[1]);
        Assert.True(tabs.Side);
        Assert.Equal(new[] { new UiTab(new UiButton(1, "Bag", false), Open: true), new UiTab(new UiButton(2, "Stats", true), Open: false) }, tabs.Tabs);
        Assert.Equal(new UiText(UiTextStyle.Body, "A rope.", null), Assert.Single(tabs.Children));

        session.Ui.Press(first, north.Button);
        var second = await PageAsync(session, first.Version + 1);
        session.Ui.Press(second, Find<UiTabs>(second).Tabs[1].Button);
        var third = await PageAsync(session, second.Version + 1);
        session.Stop();
        await TestSupport.WaitAsync(session);

        Assert.Equal(new UiBar("Health", 8, 10, ConsoleColor.Green), Assert.Single(Find<UiTabs>(third).Children));
        Assert.Equal(new[] { "Room: gate." }, Find<UiLog>(third).Lines);
    }

    [Fact]
    public async Task Mistakes_with_tabs_and_drawings_say_what_is_wrong()
    {
        var session = await RunAsync("""
            using Sharpen.UI;

            var app = new App("Emberfall");
            app.AddPage("empty", page => page.Tabs(tabs => { }));
            app.AddPage("twice", page => page.Tabs(tabs => { tabs.Add("Bag", _ => { }); tabs.Add("Bag", _ => { }); }));
            app.AddPage("flat", page => page.Drawing("Map", 10, 0, _ => { }));
            app.AddPage("narrow", page => page.Row(row => row.Column(0, _ => { })));
            foreach (var name in new[] { "empty", "twice", "flat", "narrow" })
            {
                app.Open(name);
                try { app.Render(); } catch (ArgumentException e) { Console.WriteLine($"{e.ParamName}: {e.Message.Split(" (")[0]}"); }
            }
            """);

        Assert.Equal(
            """
            build: Add at least one tab.
            label: There's already a tab called "Bag".
            height: This must be more than 0.
            width: A column's width must be 1 or more.

            """,
            session.StandardOutput.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task The_game_screen_template_walks_its_map_from_zone_to_room_by_commands_and_presses()
    {
        var project = ProjectTemplates.Create(ProjectTemplates.GameScreen, "Emberfall");
        var compiled = TestSupport.Compiler.Compile(project.ToSources());
        Assert.True(compiled.Succeeded, string.Join("\n", compiled.Diagnostics.Select(d => d.Message)));
        var session = new ProgramRunner().Start(compiled.Image!, new RunOptions { Files = project.DataFiles() });

        var page = await PageAsync(session, version: 1);
        Assert.Equal(new[] { "Emberfall", "Ashvale", "Town square" }, Find<UiBreadcrumbs>(page).Steps);
        Assert.Equal(
            new[] { "Go north", "Go east", "Go south", "Go west", "Inn", "Smithy", "Temple", "Market", "Captain Hale", "Mara", "Fountain" },
            Find<UiDrawing>(page).Spots.Select(spot => spot.Button.Label));

        page = await TypeAsync(session, page, "go north");
        Assert.Equal("Map of North gate", Find<UiDrawing>(page).Name);
        page = await PressAsync(session, page, "Go south");
        page = await PressAsync(session, page, "Inn");
        Assert.Equal(new[] { "Emberfall", "Ashvale", "Town square", "The Sleeping Fox" }, Find<UiBreadcrumbs>(page).Steps);
        page = await TypeAsync(session, page, "out");
        page = await TypeAsync(session, page, "w");
        Assert.Equal(new[] { "Emberfall", "Wolfwood", "Forest edge" }, Find<UiBreadcrumbs>(page).Steps);
        page = await TypeAsync(session, page, "stats");
        session.Stop();
        await TestSupport.WaitAsync(session);

        Assert.Equal("Stats", Find<UiTabs>(page).Tabs.Single(tab => tab.Open).Button.Label);
        Assert.Equal(
            new[]
            {
                "> out",
                "You go out to Town square.",
                "Lanterns sway over the square. A fountain hums in the middle, and the inn's windows glow.",
                "Exits: north, east, south and west.",
                "> w",
                "You go west to Forest edge.",
                "You enter Wolfwood.",
                "Pines crowd the road. Wolves call somewhere in the dark.",
                "Exits: east.",
                "> stats",
            },
            Find<UiLog>(page).Lines.TakeLast(10));
    }

    private static async Task<UiPage> TypeAsync(RunSession session, UiPage page, string command)
    {
        session.Ui.Submit(page, Find<UiTextBox>(page), command);
        return await PageAsync(session, page.Version + 1);
    }

    private static async Task<UiPage> PressAsync(RunSession session, UiPage page, string label)
    {
        session.Ui.Press(page, Find<UiDrawing>(page).Spots.Single(spot => spot.Button.Label == label).Button);
        return await PageAsync(session, page.Version + 1);
    }

    [Fact]
    public void A_learners_own_Element_and_Control_classes_do_not_clash_with_sharpen_ui()
    {
        var result = TestSupport.Compile("""
            using Sharpen.UI;

            var app = new App("Emberfall");
            Console.WriteLine(new Element().Name + new Control().Name + app.Title);

            class Element { public string Name => "fire"; }
            class Control { public string Name => "pad"; }
            """);

        Assert.True(result.Succeeded, string.Join("\n", result.Diagnostics.Select(d => d.Message)));
    }

    private static async Task<RunSession> RunAsync(string code, RunOptions? options = null)
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail(code), options ?? RunOptions.Check([]));
        await TestSupport.WaitAsync(session);
        Assert.True(session.State == RunState.Completed, session.FailureMessage);
        return session;
    }

    /// <summary>The first element of a kind on a page, looking inside rows, columns, panels and tabs.</summary>
    private static T Find<T>(UiPage page)
        where T : UiElement =>
        All(page.Header.Concat(page.Body)).OfType<T>().First();

    private static IEnumerable<UiElement> All(IEnumerable<UiElement> elements) =>
        elements.SelectMany(element => element switch
        {
            UiRow row => All(row.Children).Prepend(element),
            UiColumn column => All(column.Children).Prepend(element),
            UiPanel panel => All(panel.Children).Prepend(element),
            UiTabs tabs => All(tabs.Children).Prepend(element),
            _ => [element],
        });

    private static async Task<UiPage> PageAsync(RunSession session, int version)
    {
        for (var i = 0; i < 500; i++)
        {
            if (session.Ui.Page is { } page && page.Version >= version)
            {
                return page;
            }

            Assert.True(session.IsRunning, session.FailureMessage ?? "The program finished before showing the page.");
            await Task.Delay(20);
        }

        throw new TimeoutException($"Page version {version} never appeared.");
    }
}
