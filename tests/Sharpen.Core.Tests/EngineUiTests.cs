using Sharpen.Core.Execution;

namespace Sharpen.Core.Tests;

/// <summary>Unity's UI in Sharpen Engine: canvases drawn as a page, with clicks and typing going back to the game.</summary>
public class EngineUiTests
{
    private const string Helpers = """

        static T Child<T>(GameObject parent, string name) where T : Component
        {
            var thing = new GameObject(name);
            thing.transform.SetParent(parent.transform);
            return thing.AddComponent<T>();
        }

        static TextMeshProUGUI Label(GameObject parent, string name, string words)
        {
            var label = Child<TextMeshProUGUI>(parent, name);
            label.text = words;
            return label;
        }
        """;

    [Fact]
    public async Task Checks_print_the_canvas_each_time_it_changes()
    {
        var session = await RunAsync("""
            using System.Collections;
            using Sharpen.Engine;
            using Sharpen.Engine.UI;
            using TMPro;

            var canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Label(canvas, "Title", "Emberfall").fontSize = 72;
            var gold = Label(canvas, "Gold", string.Empty);
            var buttons = Child<HorizontalLayoutGroup>(canvas, "Buttons");
            var dig = Child<Button>(buttons.gameObject, "Dig");
            Label(dig.gameObject, "Text", "<b>Dig</b>");
            Child<Button>(buttons.gameObject, "Leave").interactable = false;
            canvas.AddComponent<Miner>().Gold = gold;
            Application.Run();
            """ + Helpers + """

            class Miner : MonoBehaviour
            {
                public TextMeshProUGUI? Gold;
                private int _gold;

                IEnumerator Start()
                {
                    var dig = GameObject.Find("Canvas/Buttons/Dig")!.GetComponent<Button>()!;
                    dig.onClick.AddListener(() => _gold += 5);
                    Show();
                    yield return null;
                    dig.onClick.Invoke();
                    Show();
                    yield return null;
                }

                void Show() => Gold!.text = $"Gold: <color=yellow>{_gold}</color>";
            }
            """);

        // Nothing can be clicked in a check, so the game ends once its scripts have nothing left to do.
        Assert.Equal(
            """
            == Emberfall ==
            Gold: 0
            [1] Dig  [-] Leave

            == Emberfall ==
            Gold: 5
            [1] Dig  [-] Leave

            """,
            session.StandardOutput.ReplaceLineEndings("\n"));
        // A colour at the end of a line carries on into the line break, so the run is "5\n".
        Assert.Contains(session.Screen, run => run.Text.Contains('5', StringComparison.Ordinal) && run.Style.Foreground == ConsoleColor.Yellow);
    }

    [Fact]
    public async Task Rich_text_colours_some_words_and_leaves_out_tags_the_screen_cant_show()
    {
        var session = await RunAsync("""
            using Sharpen.Engine;
            using TMPro;

            var canvas = new GameObject("Canvas").AddComponent<Canvas>();
            Add("Camp", 50f, rich: true);
            Add("<color=red>Fire</color> and <#00FF00>leaf</color><br>Line two <noparse><b></noparse> <3", 36f, rich: true);
            Add("<b>raw</b>", 36f, rich: false);
            Add("shout", 36f, rich: true).fontStyle = FontStyles.UpperCase;
            Add("<color=white>plain</color>", 36f, rich: true);
            Add("<color=red>gone</color>", 36f, rich: true).color = Color.clear;
            Application.Run();

            TextMeshProUGUI Add(string words, float size, bool rich)
            {
                var line = new GameObject("Line");
                line.transform.SetParent(canvas.transform);
                var text = line.AddComponent<TextMeshProUGUI>();
                (text.text, text.fontSize, text.richText) = (words, size, rich);
                return text;
            }
            """);

        Assert.Equal(
            """
            -- Camp --
            Fire and leaf
            Line two <b> <3
            <b>raw</b>
            SHOUT
            plain

            """,
            session.StandardOutput.ReplaceLineEndings("\n"));
        Assert.Contains(session.Screen, run => run.Text == "Fire" && run.Style.Foreground == ConsoleColor.Red);
        Assert.Contains(session.Screen, run => run.Text.Contains("leaf", StringComparison.Ordinal) && run.Style.Foreground == ConsoleColor.Green);
    }

    [Fact]
    public async Task Interactive_runs_show_the_canvas_and_wait_for_clicks_and_typing()
    {
        var session = new ProgramRunner().Start(
            TestSupport.CompileOrFail("""
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                var canvas = new GameObject("Canvas").AddComponent<Canvas>().gameObject;
                var log = Label(canvas, "Log", string.Empty);
                var name = Child<TMP_InputField>(canvas, "Name");
                name.placeholder = Label(name.gameObject, "Placeholder", "Your name");
                name.onSubmit.AddListener(typed => log.text = $"Hello, {typed}");
                Child<Button>(canvas, "Quit").onClick.AddListener(Application.Quit);
                Application.Run();
                Console.WriteLine($"Bye, {name.text}");
                """ + Helpers),
            RunOptions.InteractiveRun);

        // With a button and a box to use, the game waits for the player rather than ending.
        var first = await PageAsync(session, version: 1);
        var box = Assert.IsType<UiTextBox>(first.Body[0]);
        Assert.Equal(("Your name", "", true), (box.Label, box.Value, box.Enabled));
        Assert.Equal(2, first.Body.Count);

        session.Ui.Submit(first, box, "Ayla");
        var second = await PageAsync(session, first.Version + 1);
        Assert.Equal(new UiText(UiTextStyle.Body, "Hello, Ayla", null), second.Body[0]);
        Assert.Equal("Ayla", Assert.IsType<UiTextBox>(second.Body[1]).Value);

        session.Ui.Press(second, Assert.IsType<UiButton>(second.Body[2]));
        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal("Bye, Ayla\n", session.StandardOutput.ReplaceLineEndings("\n"));
    }

    [Fact]
    public async Task Layout_groups_images_and_scroll_views_shape_the_page()
    {
        var session = new ProgramRunner().Start(
            TestSupport.CompileOrFail("""
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                var hud = new GameObject("HUD").AddComponent<Canvas>();
                hud.sortingOrder = 1;
                Label(hud.gameObject, "Health", "HP 10");

                var main = new GameObject("Main").AddComponent<Canvas>().gameObject;
                var screen = Child<HorizontalLayoutGroup>(main, "Screen").gameObject;
                var side = Child<VerticalLayoutGroup>(screen, "Side").gameObject;
                side.AddComponent<Image>();
                Label(side, "Name", "Ayla");
                Label(side, "Class", "Ranger");
                var scroll = Child<ScrollRect>(screen, "Log");
                var content = Child<VerticalLayoutGroup>(Child<Image>(scroll.gameObject, "Viewport").gameObject, "Content").transform;
                scroll.content = content;
                var line = GameObject.CreatePrefab("Line");
                line.AddComponent<TextMeshProUGUI>().text = "(line)";
                foreach (var words in new[] { "You wake.", "A wolf howls." })
                {
                    Object.Instantiate(line, content).GetComponent<TextMeshProUGUI>()!.text = words;
                }

                scroll.verticalNormalizedPosition = 0;
                Label(main, "Hidden", "secret").gameObject.SetActive(false);
                Child<Button>(main, "Wait");

                var off = new GameObject("Off").AddComponent<Canvas>();
                off.enabled = false;
                Label(off.gameObject, "Gone", "also secret");
                Application.Run();
                """ + Helpers),
            RunOptions.InteractiveRun);

        var page = await PageAsync(session, version: 1);
        session.Stop();
        await TestSupport.WaitAsync(session);

        // The main canvas comes first, by its lower sortingOrder.
        Assert.Equal(3, page.Body.Count);
        var row = Assert.IsType<UiRow>(page.Body[0]);
        var box = Assert.IsType<UiPanel>(Assert.Single(Assert.IsType<UiColumn>(row.Children[0]).Children));
        Assert.Equal(string.Empty, box.Title);
        Assert.Equal(new UiElement[] { new UiText(UiTextStyle.Body, "Ayla", null), new UiText(UiTextStyle.Body, "Ranger", null) }, box.Children);
        var log = Assert.IsType<UiScroll>(Assert.Single(Assert.IsType<UiColumn>(row.Children[1]).Children));
        Assert.Equal((1, 0.0), (log.Moves, log.Position));
        Assert.Equal(new[] { "You wake.", "A wolf howls." }, log.Children.Select(lineShown => Assert.IsType<UiText>(lineShown).Text));
        Assert.Equal("Wait", Assert.IsType<UiButton>(page.Body[1]).Label);
        Assert.Equal(new UiText(UiTextStyle.Body, "HP 10", null), page.Body[2]);
    }

    [Fact]
    public async Task A_canvas_with_nothing_to_click_ends_the_game_and_stays_on_screen()
    {
        var session = new ProgramRunner().Start(
            TestSupport.CompileOrFail("""
                using Sharpen.Engine;
                using TMPro;

                var canvas = new GameObject("Canvas").AddComponent<Canvas>();
                var words = new GameObject("Words");
                words.transform.SetParent(canvas.transform);
                words.AddComponent<TextMeshProUGUI>().text = "The End";
                Application.Run();
                """),
            RunOptions.InteractiveRun);

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Equal(new UiText(UiTextStyle.Body, "The End", null), Assert.Single(session.Ui.Page!.Body));
    }

    [Fact]
    public async Task A_game_without_a_canvas_shows_no_page()
    {
        var session = new ProgramRunner().Start(
            TestSupport.CompileOrFail("""
                using Sharpen.Engine;

                Debug.Log("No UI here");
                Application.Run();
                """),
            RunOptions.InteractiveRun);

        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.Null(session.Ui.Page);
    }

    private static async Task<RunSession> RunAsync(string code)
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail(code), RunOptions.Check([]));
        await TestSupport.WaitAsync(session);
        Assert.True(session.State == RunState.Completed, session.FailureMessage);
        return session;
    }

    private static async Task<UiPage> PageAsync(RunSession session, int version)
    {
        for (var i = 0; i < 500; i++)
        {
            if (session.Ui.Page is { } page && page.Version >= version)
            {
                return page;
            }

            Assert.True(session.IsRunning, session.FailureMessage ?? "The game finished before showing the page.");
            await Task.Delay(20);
        }

        throw new TimeoutException($"Page version {version} never appeared.");
    }
}
