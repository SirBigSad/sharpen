namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 6.7, Text on the screen: how Emberfall's words look, for someone who has finished Parts 1 to 5 and units 6.1 to
/// 6.6. TextMeshPro's rich text tags (b, i, color with names and #RRGGBB, size, noparse, and the Rich Text switch), built
/// by a Rich class in the rules; colour codes kept in one static class, TextColours, for damage, healing, warnings and loot
/// rarity, with every line saying its meaning in words or marks too, so colour never carries it alone; word wrap by hand
/// to a fixed width and pages of text with Skip and Take behind a More button; columns and tables with padding and
/// alignment, which line up only in a monospaced font, so TextMeshPro needs mspace or a monospaced font asset; gauges drawn
/// with characters, a remap from a value and a maximum into a width, empty only at 0 and full only at the maximum, with
/// their numbers and a Low warning; pacing, lines told a pause apart by a coroutine with a longer pause before the line
/// that matters, the typewriter of lesson 5.8.6, and a Skip button that stops the telling and shows the rest; and a log
/// whose entries each have a kind, combat, loot or story, filtered by toggle buttons whose labels say on or off. It ends
/// with the battle report: Ayla's fight with the grey wolf told in a coloured, filtered log, a page at a time, under two
/// health gauges, tested, built in Emberfall in a scene of its own and committed.
///
/// Sharpen's canvases print their words in checks with every tag left out, except that colour tags colour words on the
/// Run screen, so the printout is what a player who can't see colours reads; tagged strings themselves are checked by
/// plain C# programs that print them with Console.WriteLine, never with Debug.Log, since Unity's Console window reads
/// some tags. Sharpen's console is monospaced, but canvas text on the Run screen is in the app's ordinary font and mspace
/// is left out there, so lesson 6.7.4 says a canvas table lines up in the printout and in Unity, not on the Run screen.
/// Sharpen's TextMeshPro has no Wrapping, Overflow or maxVisibleCharacters, and Sharpen Engine has no Toggle, so those
/// are described in words and used only in PC tasks, toggles are buttons, and the phone's typewriter paces whole lines
/// whose tags stay intact. Rules are in namespace Emberfall.Rules and keep to C# 9, with no nullable annotations,
/// collection expressions or records, so they copy straight to Unity; they give back strings and never print. Programs
/// that need fewer of the unit's rules carry only the parts they use. Screens press their own buttons from a playtest a
/// frame apart, clicking as a player would and logging a click on a greyed-out button; pauses are chosen so no click
/// shares a frame with the game's own waits, and every program ends by itself. Lessons practise at the PC in Practice's
/// Text scene, with rules in Assets/Scripts/Rules, scripts in Game and tests in Tests; the project builds the Battle
/// Report scene in Emberfall. Unity code in PC tasks keeps to C# 9, uses private serialized links where the phone's
/// set-up lines set public ones, and never relies on Application.Quit.
/// </summary>
internal static class Unit_6_7
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        RichTextTags(),
        ColourWithMeaning(),
        WrappingAndPagesOfText(),
        ColumnsAndTablesInText(),
        BarsAndGauges(),
        PacingTextForDrama(),
        ALogWithFilters(),
        ProjectTheBattleReport(),
    ];

    private static LessonContent RichTextTags() => new()
    {
        LessonId = "6.7.1",
        Concept = """
            Unit 5.9 put Emberfall's words on the screen, all in one plain style. Some words matter more than others: the 7 in "the wolf bites for 7 damage", the name of the hero, a critical hit. **Rich text** is text with tags that change how part of it looks, such as `<b>bold</b>` or `<color=red>red</color>`, which TextMeshPro reads. The tags go inside the text itself, and TextMeshPro draws the words with the looks the tags ask for, without drawing the tags.

            **Why you'd want it.** A fight's log goes by fast. If the damage is red and bold, the eye finds it at once; a whispered line in italics reads as a whisper; a critical hit can be bigger than the rest. Unit 5.9 promised colour and rich text for this unit: here they are.

            Think of a play's script. Between the lines are notes for the actor in brackets: (shouting), (quietly). The actor follows the notes but never says them out loud. Tags are notes like that for TextMeshPro.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using TMPro;

            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
            TextMeshProUGUI blow = AddChild<TextMeshProUGUI>(canvas.transform, "Blow");
            blow.text = "The wolf bites for <color=red><b>7</b></color> damage!";
            Application.Run();

            T AddChild<T>(Transform parent, string name) where T : Component
            {
                GameObject child = new GameObject(name);
                child.transform.SetParent(parent);
                return child.AddComponent<T>();
            }
            ```

            ```text
            The wolf bites for 7 damage!
            ```

            **Piece by piece:**

            - The canvas and its text are built as in unit 5.9, with lesson 5.9.1's AddChild helper.
            - `<color=red>` starts red: everything after it is red until `</color>`, the closing tag, which is the same name with a slash in front.
            - `<b>` starts bold, and `</b>` ends it. It sits inside the colour, so the 7 is both red and bold. That's nesting: one tag inside another.
            - The text property holds the tags as well as the words. TextMeshPro reads them and draws only the words.

            **The tags you'll use most:**

            - `<b>...</b>` makes text bold, and `<i>...</i>` makes it italic.
            - `<color=red>...</color>` colours it. TextMeshPro knows eight colours by name: black, blue, green, orange, purple, red, white and yellow. Any other colour is written as a code such as `<color=#FF4040>`, or `<#FF4040>` for short. Lesson 6.7.2 explains the codes.
            - `<size=150%>...</size>` makes it bigger or smaller, as a share of the text's font size: 150% is half as big again. A size can also be a number of pixels, such as `<size=40px>`.

            **On your phone.** Sharpen's screen shows colour tags as colours, and leaves the other tags out: bold, italic and size show as plain text there. A check, and this course's sample output, prints only the words, with no colour at all. In Unity, every tag works.

            **What isn't a tag is shown.** TextMeshPro only reads tags it knows. Anything else in angle brackets is drawn as it's written, brackets and all. That includes a misspelt tag: tags use Unity's American spelling, so `<colour=red>` appears on the screen exactly like that.

            **Text the player typed.** A player can type anything as a name, even `<i>Bram`. Put it into a line and TextMeshPro reads the `<i>` as a tag: the name loses it, and everything after turns italic. `<noparse>...</noparse>` shows what's between exactly as written, so `$"Welcome, <noparse>{typed}</noparse>."` greets them by the name they typed. To turn tags off for a whole text, set its `richText` to false.

            **In the rules.** The rules decide which words matter, so they build the tagged strings, in a small static class in namespace Emberfall.Rules:

            ```
            public static class Rich
            {
                public static string Bold(string text) => $"<b>{text}</b>";

                public static string Italic(string text) => $"<i>{text}</i>";

                public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
            }
            ```

            `Rich.Colour("7", "red")` gives back `<color=red>7</color>`, and the script only shows what it's given. A plain program prints such strings with Console.WriteLine, tags and all, so you can see exactly what TextMeshPro will get.

            **The rules:**

            1. A tag goes in angle brackets: `<b>`, or `<color=red>` with a value after an equals sign.
            2. Its closing tag is the same name with a slash: `</b>`, `</color>`. A tag lasts until its closing tag, or the end of the text.
            3. Tags can go inside each other. Closing the last one opened first keeps them easy to read.
            4. TextMeshPro draws the words, not the tags. A tag it doesn't know is drawn as written.
            5. Wrap text the player typed in `<noparse>`, or set `richText = false` for a whole text.

            **Common mistakes:**

            - `<colour=red>`, with British spelling. TextMeshPro doesn't know it, so the player sees `<colour=red>` on the screen.
            - Leaving out the closing tag. `<color=red>7 damage!` makes the rest of the text red too, not just the 7.
            - A slash missing from a closing tag: `<b>Ayla<b>` opens bold twice and never closes it.
            - Showing a typed name without `<noparse>`. A name with angle brackets in it changes the look of everything after it.
            """,
        UnderTheHood = """
            **How TextMeshPro reads a text.** It goes through the text a character at a time. At a `<` it looks ahead for the `>` and checks whether what's between is a tag it knows; a tag can be up to 128 characters long, with its value. A tag it knows changes how the characters after it are drawn, and isn't drawn itself. Anything else, `<` included, is drawn as an ordinary character, so a line like `5 < 7` shows as it is.

            **Tags as switches.** Most tags work like a switch: from here on, bold; from here on, red. A closing tag switches it back. Colours are remembered in order, so in `<color=red>This is <color=green>mostly</color> red.`, the closing tag goes back to red for the last word. Unity's docs say tags can even be closed in a different order from the one they were opened in, but closing them in reverse order keeps a line readable.

            **The text holds the tags.** `blow.text.Length` counts every character, tags included: the smallest program's text is 54 characters long, though the player sees 28. That matters when code counts characters, as wrapping text into lines (lesson 6.7.3) and typing it out a letter at a time (lesson 6.7.6) do.

            **Why the rules build the tags.** Which words matter is part of the game's design, not the screen's. A rule that gives back `<b>Ayla</b> strikes for <color=red>12</color>` can be tested without a scene, and the same line works on any screen that reads TextMeshPro's tags.

            **On your phone.** Sharpen reads the same tags as TextMeshPro. It shows colours on the Run screen, and `<br>` starts a new line as it does in Unity; the tags that change size, weight or slant are left out, because Sharpen's screen draws every word in one style. Anything that isn't a tag is shown, as TextMeshPro does.
            """,
        Examples =
        [
            new WorkedExample(
                "A blow in red",
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI blow = AddChild<TextMeshProUGUI>(canvas.transform, "Blow");
                blow.text = "The wolf bites for <color=red><b>7</b></color> damage!";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                The wolf bites for 7 damage!
                ```

                The text holds two tags and their closing tags. On the Run screen the 7 is red; in Unity it's red and bold. The printout shows only the words, because the tags are notes for TextMeshPro, not words for the player.

                **Try this:** take out `</color>`. The printout is the same, but on the Run screen ` damage!` turns red too: without a closing tag, the colour lasts to the end of the text.
                """),
            new WorkedExample(
                "Every look at once",
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                AddChild<TextMeshProUGUI>(canvas.transform, "Name").text = "<b>Ayla</b> of the Hollow Road";
                AddChild<TextMeshProUGUI>(canvas.transform, "Whisper").text = "<i>Something moves in the dark.</i>";
                AddChild<TextMeshProUGUI>(canvas.transform, "Critical").text = "<size=150%>Critical!</size> The wolf staggers.";
                AddChild<TextMeshProUGUI>(canvas.transform, "Potion").text = "Ayla drinks a <color=green>healing potion</color>.";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                Ayla of the Hollow Road
                Something moves in the dark.
                Critical! The wolf staggers.
                Ayla drinks a healing potion.
                ```

                Four texts, four looks: a bold name, an italic whisper, a word half as big again, and a colour. The printout shows only the words, in order. On the Run screen the potion is green; in Unity the name is bold, the whisper slants and Critical! is bigger as well.

                **Try this:** change `<size=150%>` to `<size=50%>`. In Unity, Critical! shrinks to half size; nothing changes in the printout.
                """),
            new WorkedExample(
                "Rules that write the tags",
                """
                using Emberfall.Rules;

                Console.WriteLine(Rich.Bold("Ayla"));
                Console.WriteLine(Rich.Colour("7 damage", "red"));
                Console.WriteLine(Rich.Size("Critical!", 150));
                Console.WriteLine($"{Rich.Bold("Ayla")} strikes the wolf for {Rich.Colour("12", "red")}.");

                namespace Emberfall.Rules
                {
                    public static class Rich
                    {
                        public static string Bold(string text) => $"<b>{text}</b>";

                        public static string Italic(string text) => $"<i>{text}</i>";

                        public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                        public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                    }
                }
                """,
                """
                This prints:

                ```text
                <b>Ayla</b>
                <color=red>7 damage</color>
                <size=150%>Critical!</size>
                <b>Ayla</b> strikes the wolf for <color=red>12</color>.
                ```

                This is a plain program, with no engine, so Console.WriteLine shows the strings exactly as TextMeshPro would get them, tags and all. Each Rich method wraps its text in a tag and its closing tag, with string interpolation (lesson 1.2.8). The last line puts two of them into one sentence: the rules decide which words stand out, and a screen only has to show the string.

                **Try this:** print `Rich.Colour(Rich.Bold("12"), "red")`. You get `<color=red><b>12</b></color>`: the bold is inside the colour, closed first.
                """),
            new WorkedExample(
                "A name as the player typed it",
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                string typed = "<i>Bram";
                AddChild<TextMeshProUGUI>(canvas.transform, "Careless").text = $"Welcome, {typed}. Your room is upstairs.";
                AddChild<TextMeshProUGUI>(canvas.transform, "Careful").text = $"Welcome, <noparse>{typed}</noparse>. Your room is upstairs.";
                TextMeshProUGUI help = AddChild<TextMeshProUGUI>(canvas.transform, "Help");
                help.richText = false;
                help.text = "Tags look like this: <b>bold</b>";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                Welcome, Bram. Your room is upstairs.
                Welcome, <i>Bram. Your room is upstairs.
                Tags look like this: <b>bold</b>
                ```

                The player typed `<i>Bram`. The careless line reads that as a tag: the name loses its `<i>`, and in Unity the rest of the line turns italic. The careful line wraps the name in `<noparse>`, so it's shown exactly as typed. The help text has richText switched off, so every tag in it is shown as written, which is just what a page explaining tags wants.

                **Try this:** set `typed` to `Ayla`. Both welcome lines print the same: noparse only matters when there's something in angle brackets.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                AddChild<TextMeshProUGUI>(canvas.transform, "Line").text = "<b>Ayla</b> finds a <color=yellow>gold ring</color>.";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does the canvas print?",
                ["Ayla finds a gold ring.", "<b>Ayla</b> finds a <color=yellow>gold ring</color>.", "Ayla finds a <color=yellow>gold ring</color>.", "<b>Ayla</b> finds a gold ring."],
                0,
                "Both are tags TextMeshPro knows, so neither is printed: only the words are. On the Run screen the ring is yellow."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                AddChild<TextMeshProUGUI>(canvas.transform, "Line").text = "The <colour=red>wolf</colour> howls.";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does the canvas print?",
                ["The <colour=red>wolf</colour> howls.", "The wolf howls.", "Nothing: it stops with an error", "The howls."],
                0,
                "Tags use the American spelling, color. TextMeshPro doesn't know a tag called colour, so it draws it as written, brackets and all."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI sign = AddChild<TextMeshProUGUI>(canvas.transform, "Sign");
                sign.richText = false;
                sign.text = "<b>Closed</b> for the winter";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does the canvas print?",
                ["<b>Closed</b> for the winter", "Closed for the winter", "Closed", "Nothing: richText can't be false"],
                0,
                "With richText off, TextMeshPro reads no tags at all, so they're shown as they're written."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Console.WriteLine(Rich.Colour(Rich.Bold("18"), "red"));

                namespace Emberfall.Rules
                {
                    public static class Rich
                    {
                        public static string Bold(string text) => $"<b>{text}</b>";

                        public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                    }
                }
                """,
                "What does this print?",
                ["<color=red><b>18</b></color>", "<b><color=red>18</color></b>", "18", "<color=red>18</color><b></b>"],
                0,
                "Bold runs first, giving <b>18</b>, and Colour wraps that whole string: the colour is outside, the bold inside. Console.WriteLine prints tags as they are."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.7.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Make the damage stand out",
                Prompt = """
                    This canvas shows the wolf's bite in plain text. Make the 7 red and bold, with `<color=red><b>7</b></color>` in the text, so that on the Run screen the damage stands out. The printout stays:

                    ```text
                    The wolf bites for 7 damage!
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI blow = AddChild<TextMeshProUGUI>(canvas.transform, "Blow");
                    blow.text = "The wolf bites for 7 damage!";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
                ExpectedOutput = "The wolf bites for 7 damage!",
                MustContain = ["<color=red><b>7</b></color>"],
                Hint = "Only the 7 goes between the tags. Open the colour, then the bold; close the bold, then the colour.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI blow = AddChild<TextMeshProUGUI>(canvas.transform, "Blow");
                    blow.text = "The wolf bites for <color=red><b>7</b></color> damage!";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A sign by the bridge",
                Prompt = """
                    Write a program with a canvas holding two texts, made with AddChild. The first, called `Warning`, says `<size=120%><b>The bridge is out!</b></size>`. The second, called `Sign`, says `Turn back, <i>traveller</i>.` The canvas prints:

                    ```text
                    The bridge is out!
                    Turn back, traveller.
                    ```
                    """,
                ExpectedOutput = "The bridge is out!\nTurn back, traveller.",
                MustContain = ["<size=120%><b>The bridge is out!</b></size>", "<i>traveller</i>", "AddChild<TextMeshProUGUI>("],
                Hint = "Start from the smallest program and add a second text. The tags go inside the text, exactly as the task shows them.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    AddChild<TextMeshProUGUI>(canvas.transform, "Warning").text = "<size=120%><b>The bridge is out!</b></size>";
                    AddChild<TextMeshProUGUI>(canvas.transform, "Sign").text = "Turn back, <i>traveller</i>.";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Bold and italic in the rules",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, a static class `Rich` has `Bold(string text)`, which gives back the text between `<b>` and `</b>`, and `Italic(string text)`, which gives it back between `<i>` and `</i>`. Print:

                    ```text
                    <b>Ayla</b>
                    <i>the grey wolf</i>
                    <b>Ayla</b> faces <i>the grey wolf</i>.
                    ```

                    The last line is one string, built from both methods.
                    """,
                ExpectedOutput = "<b>Ayla</b>\n<i>the grey wolf</i>\n<b>Ayla</b> faces <i>the grey wolf</i>.",
                MustContain = ["namespace Emberfall.Rules", "public static class Rich", "Rich.Bold(", "Rich.Italic("],
                MustNotContain = ["Sharpen.Engine", "<b>Ayla", "<i>the"],
                Hint = "Each method is one line: `=> $\"<b>{text}</b>\";`. The last line puts both calls inside one $\"...\" string.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine(Rich.Bold("Ayla"));
                    Console.WriteLine(Rich.Italic("the grey wolf"));
                    Console.WriteLine($"{Rich.Bold("Ayla")} faces {Rich.Italic("the grey wolf")}.");

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.1.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: colour and size",
                Prompt = """
                    Without looking back, write a plain program with `Rich` in namespace Emberfall.Rules, holding `Colour(string text, string colour)`, which gives back the text between `<color=` and the colour, then `>`, and `</color>`; and `Size(string text, int percent)`, which gives it back between `<size=` and the percent with a `%`, then `>`, and `</size>`. Print:

                    ```text
                    <color=red>9 damage</color>
                    <size=150%>Critical!</size>
                    <size=150%><color=orange>Critical!</color></size>
                    ```

                    The last line is Size around Colour.
                    """,
                ExpectedOutput = "<color=red>9 damage</color>\n<size=150%>Critical!</size>\n<size=150%><color=orange>Critical!</color></size>",
                MustContain = ["namespace Emberfall.Rules", "Rich.Colour(", "Rich.Size(", "Rich.Size(Rich.Colour("],
                MustNotContain = ["Sharpen.Engine", "<color=red>9", "<size=150%>Critical"],
                Hint = "The percent sign is ordinary text in a $\"...\" string: `$\"<size={percent}%>{text}</size>\"`.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine(Rich.Colour("9 damage", "red"));
                    Console.WriteLine(Rich.Size("Critical!", 150));
                    Console.WriteLine(Rich.Size(Rich.Colour("Critical!", "orange"), 150));

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The name they typed",
                Prompt = """
                    A player called their hero `<i>Bram`, and the welcome shows `Bram`, having read the `<i>` as a tag. Change the welcome so the name is shown exactly as the player typed it, with `<noparse>` and `</noparse>` around it:

                    ```text
                    Welcome to Emberfall, <i>Bram.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Welcome welcome = canvas.gameObject.AddComponent<Welcome>();
                    welcome.Greeting = AddChild<TextMeshProUGUI>(canvas.transform, "Greeting");
                    welcome.PlayerName = "<i>Bram";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Welcome : MonoBehaviour
                    {
                        public TextMeshProUGUI? Greeting;
                        public string PlayerName = "";

                        void Start()
                        {
                            if (Greeting == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its greeting.");
                                return;
                            }

                            Greeting.text = $"Welcome to Emberfall, {PlayerName}.";
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to Emberfall, <i>Bram.",
                MustContain = ["<noparse>{PlayerName}</noparse>"],
                Hint = "Only the name goes between the noparse tags. The full stop after it is the game's own text.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Welcome welcome = canvas.gameObject.AddComponent<Welcome>();
                    welcome.Greeting = AddChild<TextMeshProUGUI>(canvas.transform, "Greeting");
                    welcome.PlayerName = "<i>Bram";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Welcome : MonoBehaviour
                    {
                        public TextMeshProUGUI? Greeting;
                        public string PlayerName = "";

                        void Start()
                        {
                            if (Greeting == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its greeting.");
                                return;
                            }

                            Greeting.text = $"Welcome to Emberfall, <noparse>{PlayerName}</noparse>.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Tags, tested",
                Prompt = """
                    Write `Rich` in namespace Emberfall.Rules with Bold, Colour and Size, as in the lesson, and NUnit tests in a class `RichTests`:

                    1. `Bold_wraps_the_text_in_b_tags`: Bold("Ayla") is `<b>Ayla</b>`.
                    2. `Colour_wraps_the_text_in_a_color_tag`, a [TestCase] with the text, the colour and what it should give: `("7", "red", "<color=red>7</color>")` and `("healed", "green", "<color=green>healed</color>")`.
                    3. `Size_is_a_percentage`: Size("Critical!", 150) is `<size=150%>Critical!</size>`.

                    ```text
                    Passed: RichTests.Bold_wraps_the_text_in_b_tags
                    Passed: RichTests.Colour_wraps_the_text_in_a_color_tag("7", "red", "<color=red>7</color>")
                    Passed: RichTests.Colour_wraps_the_text_in_a_color_tag("healed", "green", "<color=green>healed</color>")
                    Passed: RichTests.Size_is_a_percentage
                    ```
                    """,
                ExpectedOutput = """
                    Passed: RichTests.Bold_wraps_the_text_in_b_tags
                    Passed: RichTests.Colour_wraps_the_text_in_a_color_tag("7", "red", "<color=red>7</color>")
                    Passed: RichTests.Colour_wraps_the_text_in_a_color_tag("healed", "green", "<color=green>healed</color>")
                    Passed: RichTests.Size_is_a_percentage
                    """,
                MustContain = ["using NUnit.Framework;", "[TestCase(\"7\", \"red\", \"<color=red>7</color>\")]", "Rich.Colour(text, colour)", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "The TestCase method takes three strings, in the order the rows give them, and checks `Rich.Colour(text, colour)` is equal to the third.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class RichTests
                    {
                        [Test]
                        public void Bold_wraps_the_text_in_b_tags()
                        {
                            Assert.That(Rich.Bold("Ayla"), Is.EqualTo("<b>Ayla</b>"));
                        }

                        [TestCase("7", "red", "<color=red>7</color>")]
                        [TestCase("healed", "green", "<color=green>healed</color>")]
                        public void Colour_wraps_the_text_in_a_color_tag(string text, string colour, string expected)
                        {
                            Assert.That(Rich.Colour(text, colour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void Size_is_a_percentage()
                        {
                            Assert.That(Rich.Size("Critical!", 150), Is.EqualTo("<size=150%>Critical!</size>"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Let the rules write it",
                Prompt = """
                    This script types its tags by hand. Let the rules write them instead: build the line with `Rich.Bold("Ayla")` and `Rich.Colour(Damage.ToString(), "red")`, using the Rich class that's already there. The canvas still prints:

                    ```text
                    Ayla strikes the grey wolf for 12 damage.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    BlowReport report = canvas.gameObject.AddComponent<BlowReport>();
                    report.Line = AddChild<TextMeshProUGUI>(canvas.transform, "Line");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class BlowReport : MonoBehaviour
                    {
                        public TextMeshProUGUI? Line;
                        public int Damage = 12;

                        void Start()
                        {
                            if (Line == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its line.");
                                return;
                            }

                            Line.text = $"<b>Ayla</b> strikes the grey wolf for <color=red>{Damage}</color> damage.";
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }
                    }
                    """,
                ExpectedOutput = "Ayla strikes the grey wolf for 12 damage.",
                MustContain = ["Rich.Bold(\"Ayla\")", "Rich.Colour(Damage.ToString(), \"red\")"],
                MustNotContain = ["<b>Ayla</b>", "<color=red>{Damage}"],
                Hint = "Only the line in Start changes: each tagged part becomes a call to Rich inside the $\"...\" string.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    BlowReport report = canvas.gameObject.AddComponent<BlowReport>();
                    report.Line = AddChild<TextMeshProUGUI>(canvas.transform, "Line");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class BlowReport : MonoBehaviour
                    {
                        public TextMeshProUGUI? Line;
                        public int Damage = 12;

                        void Start()
                        {
                            if (Line == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its line.");
                                return;
                            }

                            Line.text = $"{Rich.Bold("Ayla")} strikes the grey wolf for {Rich.Colour(Damage.ToString(), "red")} damage.";
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A critical hit",
                Prompt = """
                    Write a plain program for a short fight, with Rich (Bold, Colour and Size) and a static class `Blows` in namespace Emberfall.Rules. `Blows.Line(string attacker, string target, int damage, bool critical, int left)` gives back the attacker in bold, then ` strikes `, the target, ` for `, the damage in red, ` damage. It has `, what's left, and ` health left.`. When the blow is critical, the line starts with `Critical!` in bold, inside a size of 130%, and a space.

                    The grey wolf has 60 health. Ayla's blows, in an array of tuples, are 14, then 28 critical, then 18. For each, take the damage off the wolf's health, never below 0 (Math.Max), and print the line. If the wolf ends at 0, print `The grey wolf falls.` in bold:

                    ```text
                    <b>Ayla</b> strikes the grey wolf for <color=red>14</color> damage. It has 46 health left.
                    <size=130%><b>Critical!</b></size> <b>Ayla</b> strikes the grey wolf for <color=red>28</color> damage. It has 18 health left.
                    <b>Ayla</b> strikes the grey wolf for <color=red>18</color> damage. It has 0 health left.
                    <b>The grey wolf falls.</b>
                    ```
                    """,
                ExpectedOutput = """
                    <b>Ayla</b> strikes the grey wolf for <color=red>14</color> damage. It has 46 health left.
                    <size=130%><b>Critical!</b></size> <b>Ayla</b> strikes the grey wolf for <color=red>28</color> damage. It has 18 health left.
                    <b>Ayla</b> strikes the grey wolf for <color=red>18</color> damage. It has 0 health left.
                    <b>The grey wolf falls.</b>
                    """,
                MustContain = ["namespace Emberfall.Rules", "Blows.Line(", "Rich.Size(", "Rich.Colour(", "Math.Max("],
                MustNotContain = ["Sharpen.Engine", "<color=red>14", "Critical!</b>", "It has 46"],
                Hint = "Build the ordinary line first, in a variable. Then give back `critical ? $\"{Rich.Size(Rich.Bold(\"Critical!\"), 130)} {line}\" : line`.",
                Solution = """
                    using Emberfall.Rules;

                    int wolfHealth = 60;
                    (int Damage, bool Critical)[] blows = [(14, false), (28, true), (18, false)];
                    foreach ((int damage, bool critical) in blows)
                    {
                        wolfHealth = Math.Max(0, wolfHealth - damage);
                        Console.WriteLine(Blows.Line("Ayla", "the grey wolf", damage, critical, wolfHealth));
                    }

                    if (wolfHealth == 0)
                    {
                        Console.WriteLine(Rich.Bold("The grey wolf falls."));
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class Blows
                        {
                            public static string Line(string attacker, string target, int damage, bool critical, int left)
                            {
                                string line = $"{Rich.Bold(attacker)} strikes {target} for {Rich.Colour(damage.ToString(), "red")} damage. It has {left} health left.";
                                return critical ? $"{Rich.Size(Rich.Bold("Critical!"), 130)} {line}" : line;
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.7.1.pc1",
                Title = "Tags in the Text scene",
                Steps = """
                    1. Open Practice from Unity Hub. In Assets/Scenes, make a new scene called Text, and open it. This unit's lessons practise there.
                    2. Choose GameObject > UI (Canvas) > Text - TextMeshPro, and rename it Blow. In its Rect Transform, set Width to 800.
                    3. In its TextMeshPro - Text (UI) component, replace New Text in the Text Input box with this line, exactly: `The wolf bites for <color=red><b>7</b></color> damage!`
                    4. Click the Game tab and look at the line.
                    5. Back in the Inspector, open Extra Settings at the bottom of the component, untick Rich Text, and look at the Game view again. Then tick Rich Text again, and save the scene.
                    """,
                Expected = """
                    The Game view shows `The wolf bites for 7 damage!` with the 7 in red and bold, and no tags. With Rich Text unticked, the same text shows every tag as you typed it: `The wolf bites for <color=red><b>7</b></color> damage!`, all in one colour. Ticked again, the tags disappear and the 7 is red and bold once more. The Hierarchy lists Canvas with Blow under it, and EventSystem.
                    """,
                Troubleshooting = """
                    - Some tags show even with Rich Text ticked: one of them is mistyped. Check for `colour` instead of `color`, or a missing `>`.
                    - Everything after the 7 is red too: `</color>` is missing or has no slash.
                    - The line breaks in two: the box is too narrow. Check Width is 800.
                    - The text is pink, or nothing shows: TMP Essentials weren't imported. Choose Window > TextMeshPro > Import TMP Essential Resources, and import them.
                    """,
            },
            new PcTask
            {
                Id = "6.7.1.pc2",
                Title = "The rules write the tags, tested",
                Steps = """
                    1. In Practice, with the Text scene open, click Assets/Scripts/Rules, choose Assets > Create > Scripting > MonoBehaviour Script, and name it Rich. Replace everything in it with the first file below. It's a rule, not a script.
                    2. Click Assets/Scripts/Tests and make a C# Test Script called RichTests, with the second file: exercise 6's tests.
                    3. Click Assets/Scripts/Game, make a MonoBehaviour Script called BlowLine, and replace everything in it with the third file. Save all three, switch to Unity, and check the Console window has no red errors.
                    4. Open the Test Runner (Window > General > Test Runner) and click Run All in the EditMode tab.
                    5. In the Hierarchy, click the + at the top left, choose Create Empty, and rename it Blow Line. Add the BlowLine script to it, and drag Blow from the Hierarchy onto its Label box. Save the scene.
                    6. Press Play, look at the Game view, and stop.

                    ```
                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class RichTests
                    {
                        [Test]
                        public void Bold_wraps_the_text_in_b_tags()
                        {
                            Assert.That(Rich.Bold("Ayla"), Is.EqualTo("<b>Ayla</b>"));
                        }

                        [TestCase("7", "red", "<color=red>7</color>")]
                        [TestCase("healed", "green", "<color=green>healed</color>")]
                        public void Colour_wraps_the_text_in_a_color_tag(string text, string colour, string expected)
                        {
                            Assert.That(Rich.Colour(text, colour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void Size_is_a_percentage()
                        {
                            Assert.That(Rich.Size("Critical!", 150), Is.EqualTo("<size=150%>Critical!</size>"));
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;

                    public class BlowLine : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _label;
                        [SerializeField] private int _damage = 12;

                        void Start()
                        {
                            if (_label == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its label.");
                                return;
                            }

                            _label.text = $"{Rich.Bold("Ayla")} strikes the grey wolf for {Rich.Colour(_damage.ToString(), "red")} damage.";
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists RichTests under Emberfall.Tests, and Run All gives its four tests a green tick, one for each TestCase row. While playing, the Game view shows `Ayla strikes the grey wolf for 12 damage.` with Ayla in bold and 12 in red. When you stop, Blow goes back to the line you typed in pc1.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Rich' could not be found`, **CS0246**: Rich.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - The red `Blow Line is missing a link. Link its label.`: the Label box is empty. Drag Blow onto it in Edit mode, not while playing, and save.
                    - RichTests doesn't appear: it isn't in Assets/Scripts/Tests.
                    - A colour test fails with an extra space or a missing slash: compare Rich.Colour with the file character by character.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.7.1.d1",
                Prompt = """
                    This line should show the wolf's bite with the 7 in red, but the canvas prints the tag itself:

                    ```text
                    The wolf bites for <colour=red>7</colour> damage!
                    ```

                    Fix it so the canvas prints:

                    ```text
                    The wolf bites for 7 damage!
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI blow = AddChild<TextMeshProUGUI>(canvas.transform, "Blow");
                    blow.text = "The wolf bites for <colour=red>7</colour> damage!";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
                ExpectedOutput = "The wolf bites for 7 damage!",
                Hint = "TextMeshPro shows any tag it doesn't know as it's written. How does Unity spell the name of the colour tag?",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI blow = AddChild<TextMeshProUGUI>(canvas.transform, "Blow");
                    blow.text = "The wolf bites for <color=red>7</color> damage!";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.7.1.d2",
                Prompt = """
                    Rich.Colour is meant to colour only the text it's given, but on a screen everything after the 7 turns red as well. Printed with Console.WriteLine, the string shows why:

                    ```text
                    <color=red>7<color> damage
                    ```

                    Fix Colour so the program prints:

                    ```text
                    <color=red>7</color> damage
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    Console.WriteLine($"{Rich.Colour("7", "red")} damage");

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}<color>";
                        }
                    }
                    """,
                ExpectedOutput = "<color=red>7</color> damage",
                Hint = "A closing tag is the tag's name with something in front of it. What's missing from the second tag?",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"{Rich.Colour("7", "red")} damage");

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `</b>` do in TextMeshPro's rich text?",
                null,
                ["Ends the bold that `<b>` started", "Makes the next word bold", "Starts bold text", "Deletes the bold text"],
                0,
                "A closing tag is the tag's name with a slash in front. It switches the look back off."),
            new QuizQuestion(
                "Why does `<colour=red>wolf</colour>` show its tags on the screen?",
                null,
                ["TextMeshPro doesn't know a tag called colour, so it draws it as written", "The colour red isn't allowed", "Tags only work in the Inspector", "It needs a hex code instead of red"],
                0,
                "Tags use Unity's American spelling, color. Anything in angle brackets that isn't a tag TextMeshPro knows is shown as it's written."),
            new QuizQuestion(
                "A player names their hero `<b>Ayla`. How do you show the name exactly as typed?",
                null,
                ["Put it between `<noparse>` and `</noparse>`", "Put it between `<b>` and `</b>`", "Take the < out of every name", "Make the text's font size bigger"],
                0,
                "noparse shows what's between it exactly as written, tags and all. Setting richText to false would do it too, for the whole text."),
            new QuizQuestion(
                "What happens when you leave out `</color>`?",
                "line.text = \"The wolf bites for <color=red>7 damage!\";",
                ["The colour lasts to the end of the text, so `7 damage!` is all red", "Only the 7 is red", "Nothing is red", "It stops with an error"],
                0,
                "A tag lasts until its closing tag, or the end of the text. Here there's no closing tag, so it lasts to the end."),
            new QuizQuestion(
                "On your phone, what does a canvas text of `<b>Ayla</b> wins!` show?",
                null,
                ["Ayla wins!, in the screen's usual style: Sharpen leaves `<b>` out", "<b>Ayla</b> wins!", "Ayla wins! in bold", "Nothing at all"],
                0,
                "Sharpen's screen shows colour tags as colours and leaves the other tags out. In Unity, Ayla would be bold."),
        ],
        RecapCards =
        [
            new RecapCard("6.7.1.c1", "What is rich text?", "Text with tags such as `<b>` or `<color=red>` that change how part of it looks. TextMeshPro reads the tags and draws only the words."),
            new RecapCard("6.7.1.c2", "How do you write a closing tag?", "The tag's name with a slash in front, such as `</b>` or `</color>`. Without one, the look lasts to the end of the text."),
            new RecapCard("6.7.1.c3", "Which tags show on your phone's screen?", "Colour tags colour the words; the others, such as `<b>`, `<i>` and `<size>`, are left out. A printout shows only the words."),
            new RecapCard("6.7.1.c4", "How do you show text the player typed, angle brackets and all?", "Wrap it in `<noparse>` and `</noparse>`, or set the text's richText to false."),
        ],
    };

    private static LessonContent ColourWithMeaning() => new()
    {
        LessonId = "6.7.2",
        Concept = """
            Lesson 6.7.1 coloured words with `<color=red>`. Colour is most useful when it always says the same thing. A **colour code** is a colour that always means the same thing in a game, such as red for damage and green for healing. Players learn a game's colour codes in minutes, and after that they read a fight at a glance.

            **Why you'd want it.** Emberfall's log runs fast. If every damage number is red, every heal green, every warning orange and every find the colour of its rarity, the player sees what happened before they've read the words. That only works if the codes never change their meaning: a green damage number would lie.

            Think of traffic lights. Red always means stop, wherever you are. And the lights always come in the same order, so a driver who can't tell red from green still knows which is lit by where it is. A good colour code is like that: the colour helps, but it isn't the only way to tell.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            Console.WriteLine($"The wolf bites Ayla for {Rich.Colour("7 damage", TextColours.Damage)}.");
            Console.WriteLine($"Ayla drinks a potion and {Rich.Colour("heals 12", TextColours.Healing)}.");

            namespace Emberfall.Rules
            {
                public static class Rich
                {
                    public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                }

                public static class TextColours
                {
                    public const string Damage = "#FF4040";
                    public const string Healing = "#40FF40";
                    public const string Warning = "#FFA000";
                    public const string Common = "#C0C0C0";
                    public const string Uncommon = "#40E0FF";
                    public const string Rare = "#4060FF";
                    public const string Epic = "#C040FF";

                    public static string ForRarity(string rarity) => rarity switch
                    {
                        "uncommon" => Uncommon,
                        "rare" => Rare,
                        "epic" => Epic,
                        _ => Common,
                    };
                }
            }
            ```

            ```text
            The wolf bites Ayla for <color=#FF4040>7 damage</color>.
            Ayla drinks a potion and <color=#40FF40>heals 12</color>.
            ```

            **Piece by piece:**

            - TextColours holds every colour code in the game, once, as a constant (lesson 1.10.9) whose name says what it means: Damage, not Red.
            - `Rich.Colour` is lesson 6.7.1's. Each program carries only the parts of Rich it uses, so here it's just Colour.
            - `Rich.Colour("7 damage", TextColours.Damage)` gives back `<color=#FF4040>7 damage</color>`: the words, and the code for what they mean.
            - ForRarity is a switch expression (lesson 1.12.2) that picks a find's colour by its rarity. Anything it doesn't know is common.

            **Colours as codes.** `#FF4040` is a colour written as three pairs of hexadecimal digits (lesson 1.10.9): red, green and blue, each from 00, none of that light, to FF, which is 255, all of it. 40 is 64, about a quarter. So `#FF4040` is all the red there is, with a little green and blue: a bright red. TextMeshPro reads any colour written this way, and the eight names from lesson 6.7.1 too.

            **One place.** With the codes in TextColours, making damage a deeper red is one line, and every damage line in the game follows. Typed into each line instead, `"#FF4040"` would be copied a hundred times, and the one you miss would stay the old red. A name that says the meaning also stops mistakes: `TextColours.Healing` on a damage number looks wrong when you read it.

            **No colour means two things.** Green already means healing, so no rarity is green here. Lesson 5.11.3's Rarity called uncommon green, in words; as codes, uncommon is a light blue, rare a deeper blue, epic purple and common grey. Warnings are orange, which nothing else uses.

            **Never colour alone.** Some players can't tell some colours apart, red and green most often. So every line says its meaning in words or marks as well: `7 damage`, `heals 12`, `Warning:`, `[rare]`. There's an easy test on your phone: a printout has no colour at all. If a line still says everything printed, nobody is left out.

            **On your phone.** Sharpen's Run screen has 16 colours, so it shows each code as the nearest of them: the orange shows as yellow, and the light blue as cyan. Unity shows exactly the colour you wrote. Players who need bigger text or stronger contrast will get settings for both in unit 13.3.

            **The rules:**

            1. Give every meaning one colour code, and every colour code one meaning.
            2. Keep the codes in one static class, as constants named for what they mean.
            3. Colour text with `Rich.Colour(text, TextColours.Damage)`, never with a code typed into the line.
            4. Say the meaning in words or marks too, and check the printout still makes sense.

            **Common mistakes:**

            - Typing `"#FF4040"` straight into a line. When the colour changes, that line doesn't.
            - Naming a code for its colour, `Red`, rather than its meaning. When damage becomes crimson, `TextColours.Red` is a lie.
            - A colour that means two things, such as green for healing and for uncommon finds.
            - A line that only colour explains: `Ayla 7` in red and `Ayla 12` in green read the same to many players.
            - Calling `ForRarity("Rare")`. A switch on strings matches exactly, capital letters too, so "Rare" isn't "rare", and the find shows as common.
            """,
        UnderTheHood = """
            **How a screen makes a colour.** Every dot on a screen is three tiny lights, red, green and blue. A colour code says how bright to make each: `#FF4040` turns red full on and the other two low. Equal amounts of all three make a grey, such as `#C0C0C0`; all three full on is white. A fourth pair, as in `#FF404080`, sets alpha, how solid the colour is: 80 is about half.

            **Why constants.** A const string is worked out when the code is compiled, and written into every place that uses it, so it can never change while the game runs. That suits colour codes, which the game's design fixes. A setting the player changes, as unit 13.3's contrast setting will be, needs a value that can change, so it'll live somewhere else.

            **Contrast.** Emberfall's screen is dark, so its colours are bright: light text on a dark background is easy to read. A dark blue such as `#000080` on black is very hard to read, which is why Rare is a lighter blue. The same thinking is behind keeping the meaning in the words: colour is there to help a reader, not to test them.

            **Checking without colour.** Designers check a screen by looking at it in grey, or with a tool that shows it as a player with a colour vision difference would see it. Your phone's printout does the same job for text: it's the screen with every colour taken away.

            **On your phone.** Sharpen's Run screen picks, for each code, whichever of its 16 colours has the nearest amounts of red, green and blue. White and black both show in the screen's own text colour, since the screen is dark. A check prints no colour at all, which is why exercises that are about colour print the tags with Console.WriteLine, or require them in the code.
            """,
        Examples =
        [
            new WorkedExample(
                "Damage and healing",
                """
                using Emberfall.Rules;

                Console.WriteLine($"The wolf bites Ayla for {Rich.Colour("7 damage", TextColours.Damage)}.");
                Console.WriteLine($"Ayla drinks a potion and {Rich.Colour("heals 12", TextColours.Healing)}.");

                namespace Emberfall.Rules
                {
                    public static class Rich
                    {
                        public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                    }

                    public static class TextColours
                    {
                        public const string Damage = "#FF4040";
                        public const string Healing = "#40FF40";
                        public const string Warning = "#FFA000";
                        public const string Common = "#C0C0C0";
                        public const string Uncommon = "#40E0FF";
                        public const string Rare = "#4060FF";
                        public const string Epic = "#C040FF";

                        public static string ForRarity(string rarity) => rarity switch
                        {
                            "uncommon" => Uncommon,
                            "rare" => Rare,
                            "epic" => Epic,
                            _ => Common,
                        };
                    }
                }
                """,
                """
                This prints:

                ```text
                The wolf bites Ayla for <color=#FF4040>7 damage</color>.
                Ayla drinks a potion and <color=#40FF40>heals 12</color>.
                ```

                The lines are plain C#, so they print with their tags. Neither line types a colour: each asks TextColours for the code that means what it's showing. Notice what's inside the tags: `7 damage` and `heals 12`, not just the numbers. Take the colour away and the words still tell the story.

                **Try this:** change Damage to `"#DC1E1E"`, a deeper red, and run it again. Only the first line changes, and you changed only one line of code.
                """),
            new WorkedExample(
                "Finds by rarity",
                """
                using Emberfall.Rules;

                (string Item, string Rarity)[] finds = [("Wolf pelt", "common"), ("Iron ring", "uncommon"), ("Ember Blade", "rare"), ("Ashen Crown", "epic")];
                foreach ((string item, string rarity) in finds)
                {
                    Console.WriteLine(Rich.Colour($"{item} [{rarity}]", TextColours.ForRarity(rarity)));
                }

                namespace Emberfall.Rules
                {
                    public static class Rich
                    {
                        public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                    }

                    public static class TextColours
                    {
                        public const string Damage = "#FF4040";
                        public const string Healing = "#40FF40";
                        public const string Warning = "#FFA000";
                        public const string Common = "#C0C0C0";
                        public const string Uncommon = "#40E0FF";
                        public const string Rare = "#4060FF";
                        public const string Epic = "#C040FF";

                        public static string ForRarity(string rarity) => rarity switch
                        {
                            "uncommon" => Uncommon,
                            "rare" => Rare,
                            "epic" => Epic,
                            _ => Common,
                        };
                    }
                }
                """,
                """
                This prints:

                ```text
                <color=#C0C0C0>Wolf pelt [common]</color>
                <color=#40E0FF>Iron ring [uncommon]</color>
                <color=#4060FF>Ember Blade [rare]</color>
                <color=#C040FF>Ashen Crown [epic]</color>
                ```

                Each find is a tuple of its name and its rarity (lesson 1.16.5), and the foreach takes them apart (lesson 1.16.6). ForRarity turns the rarity into its code, and the rarity's name goes in brackets inside the colour, so the line says how rare it is in words as well.

                **Try this:** add `("Cursed bone", "cursed")`. It prints grey, as common: the switch's `_` catches anything it doesn't know.
                """),
            new WorkedExample(
                "The printout test",
                """
                using Emberfall.Rules;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                AddChild<TextMeshProUGUI>(canvas.transform, "Colour only").text = $"Ayla {Rich.Colour("7", TextColours.Damage)}, Ayla {Rich.Colour("12", TextColours.Healing)}";
                AddChild<TextMeshProUGUI>(canvas.transform, "Words too").text = $"Ayla takes {Rich.Colour("7 damage", TextColours.Damage)}. Ayla {Rich.Colour("heals 12", TextColours.Healing)}.";
                AddChild<TextMeshProUGUI>(canvas.transform, "Warning").text = Rich.Colour("Warning: Ayla's health is low (18/90).", TextColours.Warning);
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                namespace Emberfall.Rules
                {
                    public static class Rich
                    {
                        public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                    }

                    public static class TextColours
                    {
                        public const string Damage = "#FF4040";
                        public const string Healing = "#40FF40";
                        public const string Warning = "#FFA000";
                        public const string Common = "#C0C0C0";
                        public const string Uncommon = "#40E0FF";
                        public const string Rare = "#4060FF";
                        public const string Epic = "#C040FF";

                        public static string ForRarity(string rarity) => rarity switch
                        {
                            "uncommon" => Uncommon,
                            "rare" => Rare,
                            "epic" => Epic,
                            _ => Common,
                        };
                    }
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                Ayla 7, Ayla 12
                Ayla takes 7 damage. Ayla heals 12.
                Warning: Ayla's health is low (18/90).
                ```

                On the Run screen the 7 is red and the 12 green. The printout takes the colours away, as a player who can't tell red from green might, and the first line falls apart: did Ayla take 7 or deal 7? Is 12 a heal or a hit? The second line says both in words. The warning starts with `Warning:` and gives the numbers, so its orange only adds to what it says.

                **Try this:** delete the first text's line. What's left passes the printout test: every line still says what happened.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Console.WriteLine(TextColours.ForRarity("legendary"));

                namespace Emberfall.Rules
                {
                    public static class TextColours
                    {
                        public const string Common = "#C0C0C0";
                        public const string Uncommon = "#40E0FF";
                        public const string Rare = "#4060FF";
                        public const string Epic = "#C040FF";

                        public static string ForRarity(string rarity) => rarity switch
                        {
                            "uncommon" => Uncommon,
                            "rare" => Rare,
                            "epic" => Epic,
                            _ => Common,
                        };
                    }
                }
                """,
                "What does this print?",
                ["#C0C0C0", "legendary", "#C040FF", "Nothing: it stops with an exception"],
                0,
                "The switch has no case for legendary, so the discard `_` catches it, and that gives Common's code."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Console.WriteLine(TextColours.ForRarity("Rare"));

                namespace Emberfall.Rules
                {
                    public static class TextColours
                    {
                        public const string Common = "#C0C0C0";
                        public const string Uncommon = "#40E0FF";
                        public const string Rare = "#4060FF";
                        public const string Epic = "#C040FF";

                        public static string ForRarity(string rarity) => rarity switch
                        {
                            "uncommon" => Uncommon,
                            "rare" => Rare,
                            "epic" => Epic,
                            _ => Common,
                        };
                    }
                }
                """,
                "What does this print?",
                ["#C0C0C0", "#4060FF", "Rare", "#40E0FF"],
                0,
                "A switch on strings matches exactly, capital letters and all. \"Rare\" isn't \"rare\", so it falls through to `_`: common grey."),
            new PredictQuestion(
                """
                using Emberfall.Rules;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                AddChild<TextMeshProUGUI>(canvas.transform, "Line").text = $"Ayla {Rich.Colour("+12", TextColours.Healing)}";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                namespace Emberfall.Rules
                {
                    public static class Rich
                    {
                        public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                    }

                    public static class TextColours
                    {
                        public const string Healing = "#40FF40";
                    }
                }
                """,
                "What does the canvas print?",
                ["Ayla +12", "Ayla <color=#40FF40>+12</color>", "Ayla heals 12", "Ayla 12"],
                0,
                "The printout shows the words without their colour. The + is the only sign this is a heal, which makes it a good mark to keep: without it, the line would be colour alone."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.7.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The code, not the colour",
                Prompt = """
                    Each line here types the damage colour, `"#FF4040"`, itself. Use `TextColours.Damage` in both instead, so the colour lives in one place. The program still prints:

                    ```text
                    The wolf bites Ayla for <color=#FF4040>7 damage</color>.
                    The rat bites Ayla for <color=#FF4040>2 damage</color>.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Console.WriteLine($"The wolf bites Ayla for {Rich.Colour("7 damage", "#FF4040")}.");
                    Console.WriteLine($"The rat bites Ayla for {Rich.Colour("2 damage", "#FF4040")}.");

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                        }
                    }
                    """,
                ExpectedOutput = "The wolf bites Ayla for <color=#FF4040>7 damage</color>.\nThe rat bites Ayla for <color=#FF4040>2 damage</color>.",
                MustContain = ["TextColours.Damage)"],
                MustNotContain = ["\"#FF4040\")"],
                Hint = "Rich.Colour's second argument is the colour. Hand it the constant, `TextColours.Damage`, rather than the code.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"The wolf bites Ayla for {Rich.Colour("7 damage", TextColours.Damage)}.");
                    Console.WriteLine($"The rat bites Ayla for {Rich.Colour("2 damage", TextColours.Damage)}.");

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Healing in green",
                Prompt = """
                    Write a plain program with, in namespace Emberfall.Rules, lesson 6.7.1's `Rich.Colour` and a static class `TextColours` holding two constants: `Damage`, `"#FF4040"`, and `Healing`, `"#40FF40"`. Use them to print:

                    ```text
                    Ayla takes <color=#FF4040>9 damage</color>.
                    Ayla drinks a potion and <color=#40FF40>heals 15</color>.
                    ```
                    """,
                ExpectedOutput = "Ayla takes <color=#FF4040>9 damage</color>.\nAyla drinks a potion and <color=#40FF40>heals 15</color>.",
                MustContain = ["public const string Damage = \"#FF4040\";", "public const string Healing = \"#40FF40\";", "TextColours.Damage", "TextColours.Healing"],
                MustNotContain = ["Sharpen.Engine", "<color=#FF4040>9", "<color=#40FF40>heals"],
                Hint = "Each line is a $\"...\" string with a Rich.Colour call inside it. The words that carry the meaning, 9 damage and heals 15, go inside the colour.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"Ayla takes {Rich.Colour("9 damage", TextColours.Damage)}.");
                    Console.WriteLine($"Ayla drinks a potion and {Rich.Colour("heals 15", TextColours.Healing)}.");

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A deeper red",
                Prompt = """
                    The game's artist wants damage a deeper red: `#DC1E1E`. Change it in one place, so all three lines follow:

                    ```text
                    The wolf bites Ayla for <color=#DC1E1E>7 damage</color>.
                    A thorn scratches Ayla for <color=#DC1E1E>1 damage</color>.
                    Ayla strikes the wolf for <color=#DC1E1E>12 damage</color>.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Console.WriteLine($"The wolf bites Ayla for {Rich.Colour("7 damage", TextColours.Damage)}.");
                    Console.WriteLine($"A thorn scratches Ayla for {Rich.Colour("1 damage", TextColours.Damage)}.");
                    Console.WriteLine($"Ayla strikes the wolf for {Rich.Colour("12 damage", TextColours.Damage)}.");

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                        }
                    }
                    """,
                ExpectedOutput = "The wolf bites Ayla for <color=#DC1E1E>7 damage</color>.\nA thorn scratches Ayla for <color=#DC1E1E>1 damage</color>.\nAyla strikes the wolf for <color=#DC1E1E>12 damage</color>.",
                MustContain = ["public const string Damage = \"#DC1E1E\";", "TextColours.Damage)"],
                MustNotContain = ["<color=#DC1E1E>"],
                Hint = "Every line asks TextColours.Damage for its colour. Change what Damage holds.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"The wolf bites Ayla for {Rich.Colour("7 damage", TextColours.Damage)}.");
                    Console.WriteLine($"A thorn scratches Ayla for {Rich.Colour("1 damage", TextColours.Damage)}.");
                    Console.WriteLine($"Ayla strikes the wolf for {Rich.Colour("12 damage", TextColours.Damage)}.");

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#DC1E1E";
                            public const string Healing = "#40FF40";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.2.e4",
                Tier = ExerciseTier.Stretch,
                Title = "What Ayla finds",
                Prompt = """
                    Write a plain program with Rich.Colour and a `TextColours` holding `Common` (`"#C0C0C0"`), `Uncommon` (`"#40E0FF"`), `Rare` (`"#4060FF"`) and `Epic` (`"#C040FF"`), and `ForRarity(string rarity)`, a switch expression giving uncommon, rare and epic their codes and anything else Common's.

                    Ayla's finds are an array of tuples: a torn map, common; a silver locket, uncommon; the Ember Blade, rare. For each, print `Ayla finds `, then the item and its rarity in brackets, coloured by ForRarity, then a full stop:

                    ```text
                    Ayla finds <color=#C0C0C0>Torn map [common]</color>.
                    Ayla finds <color=#40E0FF>Silver locket [uncommon]</color>.
                    Ayla finds <color=#4060FF>Ember Blade [rare]</color>.
                    ```
                    """,
                ExpectedOutput = "Ayla finds <color=#C0C0C0>Torn map [common]</color>.\nAyla finds <color=#40E0FF>Silver locket [uncommon]</color>.\nAyla finds <color=#4060FF>Ember Blade [rare]</color>.",
                MustContain = ["TextColours.ForRarity(rarity)", "switch", "_ => Common"],
                MustNotContain = ["Sharpen.Engine", "<color=#C0C0C0>Torn", "<color=#4060FF>Ember"],
                Hint = "Build the bracketed text first: `string found = $\"{item} [{rarity}]\";`. Then colour it with `TextColours.ForRarity(rarity)`.",
                Solution = """
                    using Emberfall.Rules;

                    (string Item, string Rarity)[] finds = [("Torn map", "common"), ("Silver locket", "uncommon"), ("Ember Blade", "rare")];
                    foreach ((string item, string rarity) in finds)
                    {
                        string found = $"{item} [{rarity}]";
                        Console.WriteLine($"Ayla finds {Rich.Colour(found, TextColours.ForRarity(rarity))}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: a warning",
                Prompt = """
                    Without looking back, write a plain program with Rich.Colour, a `TextColours` with `Warning` (`"#FFA000"`), and a static class `Alerts` in namespace Emberfall.Rules. `Alerts.Health(string name, int health, int max)` gives back a warning in the Warning colour when health is a quarter of max or less (health × 4 ≤ max), and a plain line otherwise. Print it for Ayla, out of 90, at 54, 23, 22 and 5 health:

                    ```text
                    Ayla's health: 54/90.
                    Ayla's health: 23/90.
                    <color=#FFA000>Warning: Ayla's health is low (22/90).</color>
                    <color=#FFA000>Warning: Ayla's health is low (5/90).</color>
                    ```
                    """,
                ExpectedOutput = "Ayla's health: 54/90.\nAyla's health: 23/90.\n<color=#FFA000>Warning: Ayla's health is low (22/90).</color>\n<color=#FFA000>Warning: Ayla's health is low (5/90).</color>",
                MustContain = ["namespace Emberfall.Rules", "Alerts.Health(", "TextColours.Warning", "Rich.Colour("],
                MustNotContain = ["Sharpen.Engine", "<color=#FFA000>Warning", "54/90"],
                Hint = "An if, or ?:, on `health * 4 <= max`. The warning is the whole sentence, coloured; the plain line is `$\"{name}'s health: {health}/{max}.\"`.",
                Solution = """
                    using Emberfall.Rules;

                    int[] readings = [54, 23, 22, 5];
                    foreach (int health in readings)
                    {
                        Console.WriteLine(Alerts.Health("Ayla", health, 90));
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Warning = "#FFA000";
                        }

                        public static class Alerts
                        {
                            public static string Health(string name, int health, int max)
                            {
                                if (health * 4 <= max)
                                {
                                    return Rich.Colour($"Warning: {name}'s health is low ({health}/{max}).", TextColours.Warning);
                                }

                                return $"{name}'s health: {health}/{max}.";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The codes, tested",
                Prompt = """
                    Write TextColours as the lesson has it, all seven codes and ForRarity, and NUnit tests in a class `ColourTests`:

                    1. `Each_rarity_has_its_own_colour`, a [TestCase] with a rarity and its code, for all four rarities.
                    2. `An_unknown_rarity_is_common`: ForRarity("cursed") is TextColours.Common.
                    3. `No_rarity_looks_like_healing`, a [TestCase] with a rarity, for all four: its code is `Is.Not.EqualTo(TextColours.Healing)`.

                    ```text
                    Passed: ColourTests.Each_rarity_has_its_own_colour("common", "#C0C0C0")
                    Passed: ColourTests.Each_rarity_has_its_own_colour("uncommon", "#40E0FF")
                    Passed: ColourTests.Each_rarity_has_its_own_colour("rare", "#4060FF")
                    Passed: ColourTests.Each_rarity_has_its_own_colour("epic", "#C040FF")
                    Passed: ColourTests.An_unknown_rarity_is_common
                    Passed: ColourTests.No_rarity_looks_like_healing("common")
                    Passed: ColourTests.No_rarity_looks_like_healing("uncommon")
                    Passed: ColourTests.No_rarity_looks_like_healing("rare")
                    Passed: ColourTests.No_rarity_looks_like_healing("epic")
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ColourTests.Each_rarity_has_its_own_colour("common", "#C0C0C0")
                    Passed: ColourTests.Each_rarity_has_its_own_colour("uncommon", "#40E0FF")
                    Passed: ColourTests.Each_rarity_has_its_own_colour("rare", "#4060FF")
                    Passed: ColourTests.Each_rarity_has_its_own_colour("epic", "#C040FF")
                    Passed: ColourTests.An_unknown_rarity_is_common
                    Passed: ColourTests.No_rarity_looks_like_healing("common")
                    Passed: ColourTests.No_rarity_looks_like_healing("uncommon")
                    Passed: ColourTests.No_rarity_looks_like_healing("rare")
                    Passed: ColourTests.No_rarity_looks_like_healing("epic")
                    """,
                MustContain = ["using NUnit.Framework;", "[TestCase(\"rare\", \"#4060FF\")]", "Is.Not.EqualTo(TextColours.Healing)", "TextColours.ForRarity(rarity)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "A [TestCase] row per rarity on each of the two TestCase methods. The first takes two strings, the rarity and its code; the third takes one.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ColourTests
                    {
                        [TestCase("common", "#C0C0C0")]
                        [TestCase("uncommon", "#40E0FF")]
                        [TestCase("rare", "#4060FF")]
                        [TestCase("epic", "#C040FF")]
                        public void Each_rarity_has_its_own_colour(string rarity, string colour)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.EqualTo(colour));
                        }

                        [Test]
                        public void An_unknown_rarity_is_common()
                        {
                            Assert.That(TextColours.ForRarity("cursed"), Is.EqualTo(TextColours.Common));
                        }

                        [TestCase("common")]
                        [TestCase("uncommon")]
                        [TestCase("rare")]
                        [TestCase("epic")]
                        public void No_rarity_looks_like_healing(string rarity)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.Not.EqualTo(TextColours.Healing));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Loot on the screen",
                Prompt = """
                    The loot call shows what Ayla finds, but nothing says how rare it is. Colour the item and its rarity in brackets with `Rich.Colour` and `TextColours.ForRarity(Rarity)`, so the colour says it and the words say it too:

                    ```text
                    Ayla finds the Ember Blade [rare].
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    LootCall loot = canvas.gameObject.AddComponent<LootCall>();
                    loot.Line = AddChild<TextMeshProUGUI>(canvas.transform, "Line");
                    loot.Item = "Ember Blade";
                    loot.Rarity = "rare";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class LootCall : MonoBehaviour
                    {
                        public TextMeshProUGUI? Line;
                        public string Item = "";
                        public string Rarity = "common";

                        void Start()
                        {
                            if (Line == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its line.");
                                return;
                            }

                            Line.text = $"Ayla finds the {Item}.";
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }
                    }
                    """,
                ExpectedOutput = "Ayla finds the Ember Blade [rare].",
                MustContain = ["TextColours.ForRarity(Rarity)", "Rich.Colour("],
                MustNotContain = ["[rare]"],
                Hint = "Build `string found = $\"{Item} [{Rarity}]\";` first, then put `Rich.Colour(found, TextColours.ForRarity(Rarity))` where the item was.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    LootCall loot = canvas.gameObject.AddComponent<LootCall>();
                    loot.Line = AddChild<TextMeshProUGUI>(canvas.transform, "Line");
                    loot.Item = "Ember Blade";
                    loot.Rarity = "rare";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class LootCall : MonoBehaviour
                    {
                        public TextMeshProUGUI? Line;
                        public string Item = "";
                        public string Rarity = "common";

                        void Start()
                        {
                            if (Line == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its line.");
                                return;
                            }

                            string found = $"{Item} [{Rarity}]";
                            Line.text = $"Ayla finds the {Rich.Colour(found, TextColours.ForRarity(Rarity))}.";
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A fight, told in colour",
                Prompt = """
                    Write a Sharpen Engine program that tells a short fight on a canvas, every colour from TextColours (all seven codes and ForRarity, as in the lesson) through Rich.Colour.

                    In namespace Emberfall.Rules, a static class `CombatLines` gives back the lines:

                    - `Hit(string attacker, string target, int damage)`: the attacker, ` hits `, the target, ` for `, then the damage and the word damage in the Damage colour, then a full stop.
                    - `Heal(string who, int amount)`: the name, ` drinks a potion and `, then `heals ` and the amount in the Healing colour, then a full stop.
                    - `LowHealth(string who, int health, int max)`: the whole sentence `Warning: Ayla's health is low (20/90).`, with its own name and numbers, in the Warning colour.
                    - `Loot(string item, string rarity)`: `Loot: `, then the item and its rarity in brackets in the rarity's colour.

                    A canvas holds a text called `Lines` and a script `FightReport`, linked to it, with a `MaxHealth` of 90. Its Start keeps Ayla's health and a List of lines. When the wolf bites, health goes down (never below 0, with Mathf.Max), the Hit line is added, and if health is now a quarter of MaxHealth or less, so is the LowHealth line. When Ayla drinks, health goes up, never past MaxHealth, and the Heal line is added. The fight: the wolf bites for 30, Ayla hits it for 14, the wolf bites for 40, Ayla heals 25, Ayla hits for 26, then the plain line `The grey wolf falls.`, then loot: a wolf pelt, common, and an Ember Fang, rare. The text shows the lines joined with "\n". The canvas prints:

                    ```text
                    The grey wolf hits Ayla for 30 damage.
                    Ayla hits the grey wolf for 14 damage.
                    The grey wolf hits Ayla for 40 damage.
                    Warning: Ayla's health is low (20/90).
                    Ayla drinks a potion and heals 25.
                    Ayla hits the grey wolf for 26 damage.
                    The grey wolf falls.
                    Loot: Wolf pelt [common]
                    Loot: Ember Fang [rare]
                    ```

                    Read it as the printout test: every line still says what happened, with no colour at all.
                    """,
                ExpectedOutput = """
                    The grey wolf hits Ayla for 30 damage.
                    Ayla hits the grey wolf for 14 damage.
                    The grey wolf hits Ayla for 40 damage.
                    Warning: Ayla's health is low (20/90).
                    Ayla drinks a potion and heals 25.
                    Ayla hits the grey wolf for 26 damage.
                    The grey wolf falls.
                    Loot: Wolf pelt [common]
                    Loot: Ember Fang [rare]
                    """,
                MustContain = ["public static class CombatLines", "TextColours.Damage", "TextColours.Healing", "TextColours.Warning", "TextColours.ForRarity(", "string.Join(\"\\n\"", "Mathf.Max("],
                MustNotContain = ["<color=#", "for 30 damage", "low (20/90)"],
                Hint = "Two small methods in FightReport keep Start short: Bitten(int damage) takes the health down, adds the Hit line and checks `_health * 4 <= MaxHealth`; Healed(int amount) does the healing.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    FightReport report = canvas.gameObject.AddComponent<FightReport>();
                    report.Lines = AddChild<TextMeshProUGUI>(canvas.transform, "Lines");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class FightReport : MonoBehaviour
                    {
                        public TextMeshProUGUI? Lines;
                        public int MaxHealth = 90;

                        private readonly List<string> _lines = new();
                        private int _health;

                        void Start()
                        {
                            if (Lines == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its lines.");
                                return;
                            }

                            _health = MaxHealth;
                            Bitten(30);
                            _lines.Add(CombatLines.Hit("Ayla", "the grey wolf", 14));
                            Bitten(40);
                            Healed(25);
                            _lines.Add(CombatLines.Hit("Ayla", "the grey wolf", 26));
                            _lines.Add("The grey wolf falls.");
                            _lines.Add(CombatLines.Loot("Wolf pelt", "common"));
                            _lines.Add(CombatLines.Loot("Ember Fang", "rare"));
                            Lines.text = string.Join("\n", _lines);
                        }

                        private void Bitten(int damage)
                        {
                            _health = Mathf.Max(0, _health - damage);
                            _lines.Add(CombatLines.Hit("The grey wolf", "Ayla", damage));
                            if (_health * 4 <= MaxHealth)
                            {
                                _lines.Add(CombatLines.LowHealth("Ayla", _health, MaxHealth));
                            }
                        }

                        private void Healed(int amount)
                        {
                            _health = Mathf.Min(MaxHealth, _health + amount);
                            _lines.Add(CombatLines.Heal("Ayla", amount));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class CombatLines
                        {
                            public static string Hit(string attacker, string target, int damage)
                            {
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                return $"{attacker} hits {target} for {hurt}.";
                            }

                            public static string Heal(string who, int amount)
                            {
                                string healed = Rich.Colour($"heals {amount}", TextColours.Healing);
                                return $"{who} drinks a potion and {healed}.";
                            }

                            public static string LowHealth(string who, int health, int max) =>
                                Rich.Colour($"Warning: {who}'s health is low ({health}/{max}).", TextColours.Warning);

                            public static string Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"{item} [{rarity}]", TextColours.ForRarity(rarity));
                                return $"Loot: {found}";
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.7.2.pc1",
                Title = "A camp log in colour",
                Steps = """
                    1. Open Practice and the Text scene. Click Assets/Scripts/Rules, choose Assets > Create > Scripting > MonoBehaviour Script, name it TextColours, and replace everything in it with the first file below. Lesson 6.7.1's Rich is already in the same folder.
                    2. Click Assets/Scripts/Game, make a MonoBehaviour Script called CampLog, and replace everything in it with the second file. Save both, switch to Unity, and check the Console window has no red errors.
                    3. Choose GameObject > UI (Canvas) > Text - TextMeshPro, and rename it Camp Log. Set its Width to 800, Height to 300 and Pos Y to -150, so it sits below Blow.
                    4. In the Hierarchy, click the + at the top left, choose Create Empty, and rename it Camp. Add the CampLog script to it, and drag Camp Log onto its Lines box. Save the scene.
                    5. Press Play, look at the Game view, and stop.

                    ```
                    namespace Emberfall.Rules
                    {
                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;

                    public class CampLog : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _lines;

                        void Start()
                        {
                            if (_lines == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its lines.");
                                return;
                            }

                            List<string> lines = new List<string>();
                            lines.Add($"The grey wolf bites Ayla for {Rich.Colour("7 damage", TextColours.Damage)}.");
                            lines.Add($"Ayla drinks a potion and {Rich.Colour("heals 12", TextColours.Healing)}.");
                            lines.Add(Rich.Colour("Warning: Ayla's health is low (18/90).", TextColours.Warning));
                            lines.Add($"Loot: {Rich.Colour("Ember Blade [rare]", TextColours.ForRarity("rare"))}");
                            _lines.text = string.Join("\n", lines);
                        }
                    }
                    ```
                    """,
                Expected = """
                    While the game plays, Camp Log shows four lines: `7 damage` in red, `heals 12` in green, the whole warning line in orange, and `Ember Blade [rare]` in blue, with every other word in the text's usual colour. Unity shows the exact colours, so the warning is orange here, where your phone showed yellow. When you stop, Camp Log says New Text again.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'TextColours' could not be found`, **CS0246**: TextColours.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - The red `Camp is missing a link. Link its lines.`: drag Camp Log onto the Lines box in Edit mode, and save.
                    - The tags show as text: Camp Log's Rich Text is unticked under Extra Settings. Tick it.
                    - The lines run off the bottom of the box: make its Height bigger.
                    """,
            },
            new PcTask
            {
                Id = "6.7.2.pc2",
                Title = "The colour codes, tested in Unity",
                Steps = """
                    1. In Practice, click Assets/Scripts/Tests and make a C# Test Script called ColourTests. Replace everything in it with the file below: exercise 6's tests.
                    2. Save it, switch to Unity, open the Test Runner (Window > General > Test Runner), and click Run All in the EditMode tab.
                    3. To see a test catch a mistake, open TextColours.cs, change `"uncommon" => Uncommon,` to `"uncommon" => Healing,`, save, and Run All again. Then put it back, save, and run them once more.

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ColourTests
                    {
                        [TestCase("common", "#C0C0C0")]
                        [TestCase("uncommon", "#40E0FF")]
                        [TestCase("rare", "#4060FF")]
                        [TestCase("epic", "#C040FF")]
                        public void Each_rarity_has_its_own_colour(string rarity, string colour)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.EqualTo(colour));
                        }

                        [Test]
                        public void An_unknown_rarity_is_common()
                        {
                            Assert.That(TextColours.ForRarity("cursed"), Is.EqualTo(TextColours.Common));
                        }

                        [TestCase("common")]
                        [TestCase("uncommon")]
                        [TestCase("rare")]
                        [TestCase("epic")]
                        public void No_rarity_looks_like_healing(string rarity)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.Not.EqualTo(TextColours.Healing));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists ColourTests under Emberfall.Tests with nine tests, all green, with the earlier ones. With uncommon changed to Healing, two go red: Each_rarity_has_its_own_colour for uncommon, and No_rarity_looks_like_healing for uncommon. Put back, all nine are green again.
                    """,
                Troubleshooting = """
                    - ColourTests doesn't appear: it isn't in Assets/Scripts/Tests.
                    - `The name 'TextColours' does not exist in the current context`: the file is missing `using Emberfall.Rules;`.
                    - Nothing goes red after the change: TextColours.cs wasn't saved before Run All.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.7.2.d1",
                Prompt = """
                    On the Run screen, the 7 is red and the 12 green, but the printout, which is what a player who can't tell red from green gets, reads:

                    ```text
                    Ayla 7
                    Ayla 12
                    ```

                    Nobody can tell which was a blow and which a heal. Keep the colours, and make the words carry the meaning too, so the canvas prints:

                    ```text
                    Ayla takes 7 damage.
                    Ayla heals 12.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    AddChild<TextMeshProUGUI>(canvas.transform, "Bite").text = $"Ayla {Rich.Colour("7", TextColours.Damage)}";
                    AddChild<TextMeshProUGUI>(canvas.transform, "Potion").text = $"Ayla {Rich.Colour("12", TextColours.Healing)}";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                        }
                    }
                    """,
                ExpectedOutput = "Ayla takes 7 damage.\nAyla heals 12.",
                Hint = "Put the meaning inside the colour with the number: `7 damage`, `heals 12`. The colour then marks words that already say what happened.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    AddChild<TextMeshProUGUI>(canvas.transform, "Bite").text = $"Ayla takes {Rich.Colour("7 damage", TextColours.Damage)}.";
                    AddChild<TextMeshProUGUI>(canvas.transform, "Potion").text = $"Ayla {Rich.Colour("heals 12", TextColours.Healing)}.";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.7.2.d2",
                Prompt = """
                    Two tests fail, and the report says:

                    ```text
                    Failed: ColourTests.Uncommon_has_its_own_colour
                    Passed: ColourTests.No_rarity_looks_like_healing("common")
                    Failed: ColourTests.No_rarity_looks_like_healing("uncommon")
                    Passed: ColourTests.No_rarity_looks_like_healing("rare")
                    Passed: ColourTests.No_rarity_looks_like_healing("epic")
                    ```

                    An uncommon find shows in the healing green, so green means two things. Fix TextColours, not the tests, so every test passes:

                    ```text
                    Passed: ColourTests.Uncommon_has_its_own_colour
                    Passed: ColourTests.No_rarity_looks_like_healing("common")
                    Passed: ColourTests.No_rarity_looks_like_healing("uncommon")
                    Passed: ColourTests.No_rarity_looks_like_healing("rare")
                    Passed: ColourTests.No_rarity_looks_like_healing("epic")
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ColourTests
                    {
                        [Test]
                        public void Uncommon_has_its_own_colour()
                        {
                            Assert.That(TextColours.ForRarity("uncommon"), Is.EqualTo(TextColours.Uncommon));
                        }

                        [TestCase("common")]
                        [TestCase("uncommon")]
                        [TestCase("rare")]
                        [TestCase("epic")]
                        public void No_rarity_looks_like_healing(string rarity)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.Not.EqualTo(TextColours.Healing));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Healing,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: ColourTests.Uncommon_has_its_own_colour
                    Passed: ColourTests.No_rarity_looks_like_healing("common")
                    Passed: ColourTests.No_rarity_looks_like_healing("uncommon")
                    Passed: ColourTests.No_rarity_looks_like_healing("rare")
                    Passed: ColourTests.No_rarity_looks_like_healing("epic")
                    """,
                Hint = "Look at what ForRarity gives back for \"uncommon\". There's a constant made for it.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ColourTests
                    {
                        [Test]
                        public void Uncommon_has_its_own_colour()
                        {
                            Assert.That(TextColours.ForRarity("uncommon"), Is.EqualTo(TextColours.Uncommon));
                        }

                        [TestCase("common")]
                        [TestCase("uncommon")]
                        [TestCase("rare")]
                        [TestCase("epic")]
                        public void No_rarity_looks_like_healing(string rarity)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.Not.EqualTo(TextColours.Healing));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a colour code in a game?",
                null,
                ["A colour that always means the same thing, such as red for damage", "Any colour written with a # in front", "The code that draws colours on the screen", "A secret colour only some players see"],
                0,
                "The meaning is what makes it a code: players learn it once and trust it everywhere."),
            new QuizQuestion(
                "Why keep the colour codes as constants in one static class?",
                null,
                ["Changing a colour is one line, and the names say what each colour means", "Constants draw faster than strings", "TextMeshPro only reads constants", "So the colours can change while the game runs"],
                0,
                "With `TextColours.Damage` everywhere, a deeper red is one change. A const can't change while the game runs at all."),
            new QuizQuestion(
                "Why shouldn't colour carry a line's meaning on its own?",
                null,
                ["Some players can't tell some colours apart, red and green most often", "Colours slow the game down", "TextMeshPro sometimes drops colours", "Players turn colours off"],
                0,
                "Say it in words or marks as well, such as `7 damage` or `heals 12`. The printout on your phone shows a line with its colour taken away."),
            new QuizQuestion(
                "What does `#FF4040` say?",
                null,
                ["All the red, and about a quarter of the green and the blue", "Red 40, green 40, blue FF", "A grey, since two parts are the same", "Nothing: colours need a name"],
                0,
                "The pairs are red, green and blue in hexadecimal. FF is 255, all of it; 40 is 64, about a quarter."),
            new QuizQuestion(
                "Your phone shows the Warning colour, `#FFA000`, as yellow. Why?",
                null,
                ["Sharpen's Run screen has 16 colours and shows the nearest one; Unity shows the exact orange", "#FFA000 is yellow", "The tag is misspelt", "Warnings are always yellow in Unity"],
                0,
                "Sharpen picks whichever of its 16 colours is closest. In Unity, the colour is exactly the code you wrote."),
        ],
        RecapCards =
        [
            new RecapCard("6.7.2.c1", "What is a colour code?", "A colour that always means the same thing in a game, such as red for damage and green for healing. Each meaning gets one colour, and each colour one meaning."),
            new RecapCard("6.7.2.c2", "Where do Emberfall's colour codes live?", "In one static class, TextColours, as constants named for their meaning, such as `TextColours.Damage`. Lines ask it for colours; none types a code."),
            new RecapCard("6.7.2.c3", "How do you check colour isn't carrying meaning alone?", "Read the line without its colour, as your phone's printout shows it. Words or marks such as `7 damage`, `heals 12`, `Warning:` or `[rare]` must still say it."),
            new RecapCard("6.7.2.c4", "How is a colour like `#40FF40` written?", "Three pairs of hexadecimal digits for red, green and blue, from 00 (none) to FF (255, all). `#40FF40` is mostly green."),
        ],
    };

    private static LessonContent WrappingAndPagesOfText() => new()
    {
        LessonId = "6.7.3",
        Concept = """
            A long line of text has to fit the room it's shown in. **Word wrap** breaks text into lines at the spaces between words, so no line is longer than the space it has. And when a story is longer than the screen, it's shown a page at a time, with a button to go on: **paging** (lesson 3.8.8), for lines of text.

            **Why you'd want it.** Emberfall's first visit to a room is 40 to 90 words of description, and a line on the screen holds 30 or 40 characters. Cut each line wherever the room runs out, and words break in half: `lant` at the end of one line, `ern` at the start of the next. Wrapping keeps whole words together. And a letter, a legend or a long scene is more than one screenful, so it comes a page at a time, and the player reads at their own pace.

            Think of writing in a ledger with a ruled margin. You write word after word, and when the next word won't fit before the margin, you start it on the next line. You never split a word across the margin. When the page is full, you turn it.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            string scene = "Ayla lifts the lantern and the shadows draw back.";
            foreach (string line in TextLayout.Wrap(scene, 20))
            {
                Console.WriteLine(line);
            }

            namespace Emberfall.Rules
            {
                public static class TextLayout
                {
                    public static List<string> Wrap(string text, int width)
                    {
                        List<string> lines = new List<string>();
                        string line = "";
                        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                        {
                            if (line.Length == 0)
                            {
                                line = word;
                            }
                            else if (line.Length + 1 + word.Length <= width)
                            {
                                line += " " + word;
                            }
                            else
                            {
                                lines.Add(line);
                                line = word;
                            }
                        }

                        if (line.Length > 0)
                        {
                            lines.Add(line);
                        }

                        return lines;
                    }
                }
            }
            ```

            ```text
            Ayla lifts the
            lantern and the
            shadows draw back.
            ```

            **Piece by piece:**

            - Wrap is a rule in plain C#: it takes text and a width, and gives back the lines. It never prints, so any screen can show them, and a test can check them.
            - `text.Split(' ', StringSplitOptions.RemoveEmptyEntries)` gives the words (lesson 1.9.5), leaving out the empty pieces two spaces in a row would make.
            - `line` is the line being built. The first word always goes on it, however long it is.
            - A word fits if the line, one space and the word together are no wider than the width: `line.Length + 1 + word.Length <= width`. Then it joins the line, with a space before it.
            - If it doesn't fit, the line is finished: it goes in the list, and the word starts the next line.
            - After the loop, the last line is still being built, so it's added too, unless the text had no words at all.

            Here, `Ayla lifts the` is 14 characters. `lantern` would make it 14 + 1 + 7 = 22, past 20, so the line is done and `lantern` starts a new one.

            **Pages.** Once text is lines, a page is a handful of lines. As in lesson 3.8.8, page `page` skips the pages before it and takes one page's worth, and the number of pages is rounded up:

            ```
            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
            ```

            Pages count from 1, as the player sees them. 8 lines at 3 a page make (8 + 2) / 3 = 3 pages, and the last holds two. Math.Max keeps it at least 1, so a story with no lines is page 1 of 1, not page 1 of 0. Wrap, PageCount and Page together are the rules' TextLayout class.

            **On the screen: a More button.** A script wraps the story once, in Start, and keeps the lines and the page it's showing. Its Show method puts that page's lines in a TextMeshPro text, joined with "\n", sets a label to `Page 2 of 3`, and greys More out on the last page. More's listener moves on a page and calls Show. The third example builds it.

            **In Unity.** TextMeshPro can wrap by itself: its Wrapping setting breaks lines to fit the box. Its Overflow setting can even cut text into pages that fit, when it's set to Page. Both decide by the box's size in pixels and the font, so the rules can't know where a page ends, and no test can check it. Wrapping in the rules makes pages the rules decide, the same on any screen. Make the text box wide enough for your longest line, such as a Width of 800, so TextMeshPro never wraps the rules' lines a second time.

            **Counting characters.** Wrap counts characters, as if every letter took the same room. On a console they do (lesson 1.9.11), and lesson 6.7.4 comes back to that. In an ordinary font, `i` is narrower than `W`, so leave a little room to spare.

            **The rules:**

            1. Wrap plain words into lines no wider than the width. A word longer than the width gets a line of its own.
            2. Add the last line after the loop.
            3. Pages count from 1: skip `(page - 1) * linesPerPage` lines, then take `linesPerPage`.
            4. Count pages rounding up, and never fewer than 1.
            5. Wrap first, then add tags to whole lines: tags take no room on the screen, but Wrap counts their characters.

            **Common mistakes:**

            - `<` instead of `<=`. A line that would fit exactly is finished a word early, so some lines come out a word short.
            - Forgetting the last line after the loop. The end of every text disappears.
            - Counting pages with plain division. 8 / 3 is 2, so the last two lines are never shown. Round up.
            - Wrapping text that already has tags in it. `<color=#FFA000>Warning:` counts as 23 characters, so Warning: sits on a line by itself. Wrap the words, then colour them.
            - A "\n" in the text. Split(' ') leaves it inside a word, so the text breaks where Wrap didn't plan. Split it into paragraphs at "\n" first, and wrap each.
            """,
        UnderTheHood = """
            **Each line as full as it goes.** Wrap fills a line with as many words as fit, then starts the next. That's the simple way, and it's what most programs do. A printer setting a book sometimes looks at a whole paragraph at once and moves a word down early, so the right-hand edges are more even. For a game's log, filling each line is fine.

            **Long words.** A word longer than the width can't fit on any line. Wrap gives it a line of its own, too long, rather than cutting it: a name split in half reads worse than one long line, and a screen with a little room to spare copes.

            **Building strings.** `line += " " + word` makes a new string every time, because strings never change (lesson 1.9.6). For a paragraph, that's nothing. For a whole book, a StringBuilder (lesson 1.9.12) would be quicker.

            **Past the last page.** Skip past the end gives back an empty list, not an exception, so `Page(lines, 9, 3)` is simply empty. That's why a screen keeps its page from 1 to the page count, and greys More out: an empty page is a screen with nothing on it.

            **How TextMeshPro measures.** For its own wrapping, TextMeshPro adds up the width of each character in the font, at the font's size, and breaks before the word that would cross the edge of the box. A rule in plain C# can't do that, because it has no font. Counting characters is the rules' honest stand-in, and it's exact wherever every character is the same width.

            **On your phone.** Sharpen lays its screen out itself. A "\n" in a text starts a new line on the Run screen and in the printout, so the rules' lines show as they are, and a line too long for your phone's screen is wrapped by the screen.
            """,
        Examples =
        [
            new WorkedExample(
                "A sentence, twenty characters wide",
                """
                using Emberfall.Rules;

                string scene = "Ayla lifts the lantern and the shadows draw back.";
                foreach (string line in TextLayout.Wrap(scene, 20))
                {
                    Console.WriteLine(line);
                }

                namespace Emberfall.Rules
                {
                    public static class TextLayout
                    {
                        public static List<string> Wrap(string text, int width)
                        {
                            List<string> lines = new List<string>();
                            string line = "";
                            foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                            {
                                if (line.Length == 0)
                                {
                                    line = word;
                                }
                                else if (line.Length + 1 + word.Length <= width)
                                {
                                    line += " " + word;
                                }
                                else
                                {
                                    lines.Add(line);
                                    line = word;
                                }
                            }

                            if (line.Length > 0)
                            {
                                lines.Add(line);
                            }

                            return lines;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lifts the
                lantern and the
                shadows draw back.
                ```

                The sentence is 49 characters, so it can't fit on one line of 20. Wrap starts with `Ayla`, adds `lifts` and `the`, and stops when `lantern` would take the line to 22. The second line takes `lantern and the`, 15 characters; `shadows` would make it 23. The last line, `shadows draw back.`, is 18, and it's added after the loop. No line is over 20, and no word is broken.

                **Try this:** wrap at 5. Every word ends up on a line of its own, and `lantern` and `shadows`, longer than 5, are left whole rather than cut.
                """),
            new WorkedExample(
                "A tale, a page at a time",
                """
                using Emberfall.Rules;

                string tale = "The innkeeper leans closer. Three nights ago a pedlar came down from the hills with a sack that would not stop moving. He paid in old silver and left before dawn.";
                List<string> lines = TextLayout.Wrap(tale, 24);
                int pages = TextLayout.PageCount(lines.Count, 3);
                for (int page = 1; page <= pages; page++)
                {
                    Console.WriteLine($"Page {page} of {pages}");
                    foreach (string line in TextLayout.Page(lines, page, 3))
                    {
                        Console.WriteLine($"  {line}");
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class TextLayout
                    {
                        public static List<string> Wrap(string text, int width)
                        {
                            List<string> lines = new List<string>();
                            string line = "";
                            foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                            {
                                if (line.Length == 0)
                                {
                                    line = word;
                                }
                                else if (line.Length + 1 + word.Length <= width)
                                {
                                    line += " " + word;
                                }
                                else
                                {
                                    lines.Add(line);
                                    line = word;
                                }
                            }

                            if (line.Length > 0)
                            {
                                lines.Add(line);
                            }

                            return lines;
                        }

                        public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                        public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                            lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                    }
                }
                """,
                """
                This prints:

                ```text
                Page 1 of 3
                  The innkeeper leans
                  closer. Three nights ago
                  a pedlar came down from
                Page 2 of 3
                  the hills with a sack
                  that would not stop
                  moving. He paid in old
                Page 3 of 3
                  silver and left before
                  dawn.
                ```

                Wrapped at 24, the tale is 8 lines. At 3 a page, that's (8 + 2) / 3 = 3 pages. The loop asks for each page in turn: page 1 skips nothing and takes three lines, page 2 skips three, and page 3 skips six and finds only two left, which Take is happy to give. The second line, `closer. Three nights ago`, is exactly 24 characters, and `<=` lets it fit.

                **Try this:** show 4 lines a page. It's 2 pages now, of four lines each.
                """),
            new WorkedExample(
                "A More button",
                """
                using System.Collections;
                using Emberfall.Rules;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                StoryPages story = canvas.gameObject.AddComponent<StoryPages>();
                story.Story = "The Old Cellar is colder than the night outside. Water drips from the arches, and the air smells of mould and lamp oil. Somewhere below, something heavy drags across the stones. Ayla raises her lantern and listens.";
                story.StoryText = AddChild<TextMeshProUGUI>(canvas.transform, "Story");
                Transform pages = AddChild<HorizontalLayoutGroup>(canvas.transform, "Pages").transform;
                story.PageLabel = AddChild<TextMeshProUGUI>(pages, "Page");
                story.MoreButton = AddButton(pages, "More");
                Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                playtest.Root = canvas.transform;
                playtest.Clicks = ["More", "More", "More"];
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                Button AddButton(Transform parent, string label)
                {
                    Button button = AddChild<Button>(parent, label);
                    AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                    return button;
                }

                public class StoryPages : MonoBehaviour
                {
                    public string Story = "";
                    public int Width = 30;
                    public int LinesPerPage = 3;
                    public TextMeshProUGUI? StoryText;
                    public TextMeshProUGUI? PageLabel;
                    public Button? MoreButton;

                    private List<string> _lines = new();
                    private int _page = 1;

                    void Start()
                    {
                        if (StoryText == null || PageLabel == null || MoreButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link the story, the page label and the More button.");
                            return;
                        }

                        _lines = TextLayout.Wrap(Story, Width);
                        MoreButton.onClick.AddListener(More);
                        Show();
                    }

                    private void More()
                    {
                        _page = Mathf.Min(_page + 1, TextLayout.PageCount(_lines.Count, LinesPerPage));
                        Show();
                    }

                    private void Show()
                    {
                        if (StoryText == null || PageLabel == null || MoreButton == null)
                        {
                            return;
                        }

                        int pages = TextLayout.PageCount(_lines.Count, LinesPerPage);
                        StoryText.text = string.Join("\n", TextLayout.Page(_lines, _page, LinesPerPage));
                        PageLabel.text = $"Page {_page} of {pages}";
                        MoreButton.interactable = _page < pages;
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Transform? Root;
                    public string[] Clicks = [];

                    IEnumerator Start()
                    {
                        foreach (string label in Clicks)
                        {
                            yield return null;
                            Click(label);
                        }
                    }

                    private void Click(string label)
                    {
                        if (Root == null)
                        {
                            return;
                        }

                        foreach (Button button in Root.GetComponentsInChildren<Button>())
                        {
                            if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                            {
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"{label} is greyed out.");
                                }

                                return;
                            }
                        }

                        Debug.Log($"No button says {label}.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class TextLayout
                    {
                        public static List<string> Wrap(string text, int width)
                        {
                            List<string> lines = new List<string>();
                            string line = "";
                            foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                            {
                                if (line.Length == 0)
                                {
                                    line = word;
                                }
                                else if (line.Length + 1 + word.Length <= width)
                                {
                                    line += " " + word;
                                }
                                else
                                {
                                    lines.Add(line);
                                    line = word;
                                }
                            }

                            if (line.Length > 0)
                            {
                                lines.Add(line);
                            }

                            return lines;
                        }

                        public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                        public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                            lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                    }
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                The Old Cellar is colder than
                the night outside. Water drips
                from the arches, and the air
                Page 1 of 3  [1] More

                smells of mould and lamp oil.
                Somewhere below, something
                heavy drags across the stones.
                Page 2 of 3  [1] More

                Ayla raises her lantern and
                listens.
                Page 3 of 3  [-] More
                More is greyed out.
                ```

                StoryPages wraps the cellar at 30 characters once, in Start: 8 lines, so 3 pages of 3. Show puts one page in the Story text, its lines joined with "\n", writes the label, and sets More to be interactable only while there's a page after this one. More's listener moves on a page, kept no higher than the page count by Mathf.Min, and calls Show again.

                The label and the button share a row, a HorizontalLayoutGroup, so they print on one line. The playtest clicks More a frame apart, as a player would: only while it can be clicked. On the last page More is greyed out, so its third click changes nothing, and it says so.

                **Try this:** set `story.LinesPerPage = 4;` in the set-up lines. Two pages of four lines, and More greys out after one click.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                foreach (string line in TextLayout.Wrap("Run for the door", 8))
                {
                    Console.WriteLine(line);
                }
                """,
                "What does this print?",
                ["Run for, then the door", "Run for, then the, then door", "Run for th, then e door", "Run, then for the, then door"],
                0,
                "`Run for` is 7. Adding `the` would make 11, so the line ends. `the door` is exactly 8, and `<=` lets it fit. Words are never cut."),
            new PredictQuestion(
                """
                Console.WriteLine(TextLayout.PageCount(7, 3));
                Console.WriteLine(TextLayout.PageCount(6, 3));
                Console.WriteLine(TextLayout.PageCount(0, 3));
                """,
                "What does this print?",
                ["3, then 2, then 1", "2, then 2, then 0", "3, then 3, then 1", "2, then 2, then 1"],
                0,
                "Pages round up: 7 lines need a third page for the last one, 6 fit exactly in 2, and Math.Max keeps an empty story at 1 page."),
            new PredictQuestion(
                """
                foreach (string line in TextLayout.Wrap("Ayla sees a dragonfly", 6))
                {
                    Console.WriteLine(line);
                }
                """,
                "What does this print?",
                ["Ayla, then sees a, then dragonfly", "Ayla, then sees a, then dragon, then fly", "Ayla s, then ees a, then dragon, then fly", "Ayla sees, then a, then dragonfly"],
                0,
                "`sees a` is exactly 6. `dragonfly` is 9, longer than any line can be, so it gets a line of its own, whole."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.7.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A narrower scroll",
                Prompt = """
                    This is the lesson's first example. The scroll Ayla reads from is narrower: wrap the sentence at 12 characters instead of 20, so it prints:

                    ```text
                    Ayla lifts
                    the lantern
                    and the
                    shadows draw
                    back.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    string scene = "Ayla lifts the lantern and the shadows draw back.";
                    foreach (string line in TextLayout.Wrap(scene, 20))
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla lifts\nthe lantern\nand the\nshadows draw\nback.",
                MustContain = ["TextLayout.Wrap("],
                MustNotContain = ["\"the lantern\"", "\"shadows draw\""],
                Hint = "Only the width changes. `shadows draw` is exactly 12, so it fits.",
                Solution = """
                    using Emberfall.Rules;

                    string scene = "Ayla lifts the lantern and the shadows draw back.";
                    foreach (string line in TextLayout.Wrap(scene, 12))
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The reeve's notice",
                Prompt = """
                    Write a plain program, with no engine, with the lesson's `TextLayout.Wrap` in namespace Emberfall.Rules. Wrap this notice at 18 characters:

                    ```text
                    By order of the reeve: the north road is closed after dark. Wolves have been seen near the old mill.
                    ```

                    Print it in a frame: a border of `+`, 18 dashes and `+`, then each line between bars, padded to 18 with alignment (lesson 1.9.11), then the border again:

                    ```text
                    +------------------+
                    |By order of the   |
                    |reeve: the north  |
                    |road is closed    |
                    |after dark. Wolves|
                    |have been seen    |
                    |near the old mill.|
                    +------------------+
                    ```
                    """,
                ExpectedOutput = """
                    +------------------+
                    |By order of the   |
                    |reeve: the north  |
                    |road is closed    |
                    |after dark. Wolves|
                    |have been seen    |
                    |near the old mill.|
                    +------------------+
                    """,
                MustContain = ["TextLayout.Wrap(", "namespace Emberfall.Rules"],
                MustNotContain = ["|By order", "|after dark"],
                Hint = "The border is `\"+\" + new string('-', 18) + \"+\"`. Each line is `$\"|{line,-18}|\"`: the minus pads on the right.",
                Solution = """
                    using Emberfall.Rules;

                    string notice = "By order of the reeve: the north road is closed after dark. Wolves have been seen near the old mill.";
                    string border = "+" + new string('-', 18) + "+";
                    Console.WriteLine(border);
                    foreach (string line in TextLayout.Wrap(notice, 18))
                    {
                        Console.WriteLine($"|{line,-18}|");
                    }

                    Console.WriteLine(border);

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The bestiary, page 2",
                Prompt = """
                    Write a plain program with a `TextLayout` class in namespace Emberfall.Rules holding the lesson's `PageCount` and `Page`. The bestiary lists seven monsters, three to a page:

                    ```text
                    Grey wolf, Cave bear, Barrow rat, Marsh wisp, Bandit scout, Stone troll, Ash drake
                    ```

                    Put them in a `List<string>`, work out the number of pages with PageCount, and print page 2 with its heading:

                    ```text
                    Bestiary, page 2 of 3
                    Marsh wisp
                    Bandit scout
                    Stone troll
                    ```
                    """,
                ExpectedOutput = "Bestiary, page 2 of 3\nMarsh wisp\nBandit scout\nStone troll",
                MustContain = ["TextLayout.PageCount(", "TextLayout.Page(", ".Skip(", ".Take("],
                MustNotContain = ["2 of 3"],
                Hint = "Keep the page in a variable, `int page = 2;`, and print `$\"Bestiary, page {page} of {pages}\"`. Page 2 skips one page's worth, three monsters.",
                Solution = """
                    using Emberfall.Rules;

                    List<string> bestiary = ["Grey wolf", "Cave bear", "Barrow rat", "Marsh wisp", "Bandit scout", "Stone troll", "Ash drake"];
                    int page = 2;
                    int pages = TextLayout.PageCount(bestiary.Count, 3);
                    Console.WriteLine($"Bestiary, page {page} of {pages}");
                    foreach (string monster in TextLayout.Page(bestiary, page, 3))
                    {
                        Console.WriteLine(monster);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.3.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Paragraphs",
                Prompt = """
                    This scene has two paragraphs, with a "\n" between them. Wrap leaves the "\n" inside a word, so the lines break in the wrong places. Add `WrapParagraphs(string text, int width)` to TextLayout: it splits the text at each '\n', wraps each paragraph with Wrap, and puts an empty line between paragraphs. Use it at 20 characters, so the program prints:

                    ```text
                    Ayla reaches the
                    ford.

                    The water is black
                    and fast, and the
                    stones are slick
                    with weed.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    string scene = "Ayla reaches the ford.\nThe water is black and fast, and the stones are slick with weed.";
                    foreach (string line in TextLayout.Wrap(scene, 20))
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            // Write WrapParagraphs here.
                        }
                    }
                    """,
                ExpectedOutput = "Ayla reaches the\nford.\n\nThe water is black\nand fast, and the\nstones are slick\nwith weed.",
                MustContain = ["public static List<string> WrapParagraphs(", "TextLayout.WrapParagraphs("],
                MustNotContain = ["\"ford.\"", "Console.WriteLine();"],
                Hint = "`text.Split('\\n')` gives the paragraphs. Before every paragraph but the first, add \"\" to the list; then AddRange the paragraph's wrapped lines (lesson 3.1).",
                Solution = """
                    using Emberfall.Rules;

                    string scene = "Ayla reaches the ford.\nThe water is black and fast, and the stones are slick with weed.";
                    foreach (string line in TextLayout.WrapParagraphs(scene, 20))
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static List<string> WrapParagraphs(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string[] paragraphs = text.Split('\n');
                                for (int i = 0; i < paragraphs.Length; i++)
                                {
                                    if (i > 0)
                                    {
                                        lines.Add("");
                                    }

                                    lines.AddRange(Wrap(paragraphs[i], width));
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: a rumour, measured",
                Prompt = """
                    Without looking back, write a plain program with `TextLayout.Wrap(string text, int width)` in namespace Emberfall.Rules: words from Split with RemoveEmptyEntries, each added to the line if it fits, the line finished if not, and the last line added after the loop. Wrap this rumour at 22 characters:

                    ```text
                    The miller swears the scarecrow in his top field turns its head to watch the road at night.
                    ```

                    Print each line with its length after it in brackets:

                    ```text
                    The miller swears the (21)
                    scarecrow in his top (20)
                    field turns its head (20)
                    to watch the road at (20)
                    night. (6)
                    ```
                    """,
                ExpectedOutput = "The miller swears the (21)\nscarecrow in his top (20)\nfield turns its head (20)\nto watch the road at (20)\nnight. (6)",
                MustContain = ["Split(' ', StringSplitOptions.RemoveEmptyEntries)", "TextLayout.Wrap(", ".Length})"],
                MustNotContain = ["(21)", "(20)"],
                Hint = "A word fits when `line.Length + 1 + word.Length <= width`. Print with `$\"{line} ({line.Length})\"`.",
                Solution = """
                    using Emberfall.Rules;

                    string rumour = "The miller swears the scarecrow in his top field turns its head to watch the road at night.";
                    foreach (string line in TextLayout.Wrap(rumour, 22))
                    {
                        Console.WriteLine($"{line} ({line.Length})");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "TextLayout, tested",
                Prompt = """
                    Write the lesson's whole TextLayout class, Wrap, PageCount and Page, in namespace Emberfall.Rules, and NUnit tests for it in `TextLayoutTests`:

                    1. `Words_wrap_at_the_width`: wrapping `Run for the door` at 8 gives `Run for` and `the door`. Compare with `Is.EqualTo(new List<string> { ... })`.
                    2. `A_long_word_gets_a_line_of_its_own`: `Ayla sees a dragonfly` at 6 gives `Ayla`, `sees a` and `dragonfly`.
                    3. `Pages_round_up(int lineCount, int linesPerPage, int pages)`, with the cases 7, 3, 3; 6, 3, 2; and 0, 3, 1.
                    4. `The_last_page_holds_what_is_left`: page 3 of seven lines, `a` to `g`, at 3 a page, is just `g`.

                    ```text
                    Passed: TextLayoutTests.Words_wrap_at_the_width
                    Passed: TextLayoutTests.A_long_word_gets_a_line_of_its_own
                    Passed: TextLayoutTests.Pages_round_up(7, 3, 3)
                    Passed: TextLayoutTests.Pages_round_up(6, 3, 2)
                    Passed: TextLayoutTests.Pages_round_up(0, 3, 1)
                    Passed: TextLayoutTests.The_last_page_holds_what_is_left
                    ```
                    """,
                ExpectedOutput = "Passed: TextLayoutTests.Words_wrap_at_the_width\nPassed: TextLayoutTests.A_long_word_gets_a_line_of_its_own\nPassed: TextLayoutTests.Pages_round_up(7, 3, 3)\nPassed: TextLayoutTests.Pages_round_up(6, 3, 2)\nPassed: TextLayoutTests.Pages_round_up(0, 3, 1)\nPassed: TextLayoutTests.The_last_page_holds_what_is_left",
                MustContain = ["using NUnit.Framework;", "[TestCase(7, 3, 3)]", "TextLayout.Wrap(", "TextLayout.PageCount(", "TextLayout.Page(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine", "Console.WriteLine"],
                Hint = "A file of only tests needs no top-level statements. Each test is one Assert.That. The rules copy straight from the lesson.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TextLayoutTests
                    {
                        [Test]
                        public void Words_wrap_at_the_width()
                        {
                            Assert.That(TextLayout.Wrap("Run for the door", 8), Is.EqualTo(new List<string> { "Run for", "the door" }));
                        }

                        [Test]
                        public void A_long_word_gets_a_line_of_its_own()
                        {
                            Assert.That(TextLayout.Wrap("Ayla sees a dragonfly", 6), Is.EqualTo(new List<string> { "Ayla", "sees a", "dragonfly" }));
                        }

                        [TestCase(7, 3, 3)]
                        [TestCase(6, 3, 2)]
                        [TestCase(0, 3, 1)]
                        public void Pages_round_up(int lineCount, int linesPerPage, int pages)
                        {
                            Assert.That(TextLayout.PageCount(lineCount, linesPerPage), Is.EqualTo(pages));
                        }

                        [Test]
                        public void The_last_page_holds_what_is_left()
                        {
                            List<string> lines = new List<string> { "a", "b", "c", "d", "e", "f", "g" };

                            Assert.That(TextLayout.Page(lines, 3, 3), Is.EqualTo(new List<string> { "g" }));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Wrap first, then colour",
                Prompt = """
                    This warning is coloured orange with the TextColours of lesson 6.7.2, then wrapped. But Wrap counts the colour tag's characters, which take no room on the screen, so `Warning:` ends up on a line by itself and every line after it breaks early. Wrap the plain message first, join the lines with "\n", and colour the joined text, so the canvas prints:

                    ```text
                    Warning: the ice on
                    the lake is thin,
                    and it is cracking
                    under the weight of
                    the cart.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    IceWarning warning = canvas.gameObject.AddComponent<IceWarning>();
                    warning.Message = "Warning: the ice on the lake is thin, and it is cracking under the weight of the cart.";
                    warning.WarningText = AddChild<TextMeshProUGUI>(canvas.transform, "Warning");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class IceWarning : MonoBehaviour
                    {
                        public string Message = "";
                        public int Width = 20;
                        public TextMeshProUGUI? WarningText;

                        void Start()
                        {
                            if (WarningText == null)
                            {
                                Debug.LogError($"{name} has no warning text. Link one.");
                                return;
                            }

                            List<string> lines = TextLayout.Wrap(Rich.Colour(Message, TextColours.Warning), Width);
                            WarningText.text = string.Join("\n", lines);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Warning = "#FFA000";
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Warning: the ice on\nthe lake is thin,\nand it is cracking\nunder the weight of\nthe cart.",
                MustContain = ["TextLayout.Wrap(Message", "Rich.Colour(", "TextColours.Warning"],
                MustNotContain = ["Wrap(Rich.Colour(", "\"the lake is thin,\""],
                Hint = "Turn it inside out: `Rich.Colour(string.Join(\"\\n\", TextLayout.Wrap(Message, Width)), TextColours.Warning)`. TextMeshPro is happy for one colour tag to run across several lines.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    IceWarning warning = canvas.gameObject.AddComponent<IceWarning>();
                    warning.Message = "Warning: the ice on the lake is thin, and it is cracking under the weight of the cart.";
                    warning.WarningText = AddChild<TextMeshProUGUI>(canvas.transform, "Warning");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class IceWarning : MonoBehaviour
                    {
                        public string Message = "";
                        public int Width = 20;
                        public TextMeshProUGUI? WarningText;

                        void Start()
                        {
                            if (WarningText == null)
                            {
                                Debug.LogError($"{name} has no warning text. Link one.");
                                return;
                            }

                            List<string> lines = TextLayout.Wrap(Message, Width);
                            WarningText.text = Rich.Colour(string.Join("\n", lines), TextColours.Warning);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Warning = "#FFA000";
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A letter from the reeve",
                Prompt = """
                    Write a Sharpen Engine program with a screen built in code: a Canvas holding a `LetterReader` script, a `Title` text saying `A letter from the reeve` with a fontSize of 48, a `Letter` text, and a `Pages` object with a HorizontalLayoutGroup holding an `Earlier` button, a `Page` text and a `Later` button, in that order. Use the AddChild and AddButton helpers, the lesson's TextLayout, and the lesson's playtest, clicking Later, Later, Later and Earlier.

                    LetterReader keeps the letter, wraps it at 26 characters in Start, and shows 4 lines a page, from page 1: the page's lines joined with "\n", the label `Page 1 of 3`, Earlier greyed out on the first page and Later on the last. Each button turns a page back or on, kept from 1 to the page count with `Mathf.Clamp`. The letter:

                    ```text
                    To whoever reads this: the reeve of Ashford asks for help. Since the frost came, the mill wheel has turned at night with no one at it, and the miller will not go near it. Come to the mill at dusk, and bring a lantern.
                    ```

                    Printed, the canvas reads:

                    ```text
                    -- A letter from the reeve --
                    To whoever reads this: the
                    reeve of Ashford asks for
                    help. Since the frost
                    came, the mill wheel has
                    [-] Earlier  Page 1 of 3  [1] Later

                    -- A letter from the reeve --
                    turned at night with no
                    one at it, and the miller
                    will not go near it. Come
                    to the mill at dusk, and
                    [1] Earlier  Page 2 of 3  [2] Later

                    -- A letter from the reeve --
                    bring a lantern.
                    [1] Earlier  Page 3 of 3  [-] Later
                    Later is greyed out.

                    -- A letter from the reeve --
                    turned at night with no
                    one at it, and the miller
                    will not go near it. Come
                    to the mill at dusk, and
                    [1] Earlier  Page 2 of 3  [2] Later
                    ```
                    """,
                ExpectedOutput = """
                    -- A letter from the reeve --
                    To whoever reads this: the
                    reeve of Ashford asks for
                    help. Since the frost
                    came, the mill wheel has
                    [-] Earlier  Page 1 of 3  [1] Later

                    -- A letter from the reeve --
                    turned at night with no
                    one at it, and the miller
                    will not go near it. Come
                    to the mill at dusk, and
                    [1] Earlier  Page 2 of 3  [2] Later

                    -- A letter from the reeve --
                    bring a lantern.
                    [1] Earlier  Page 3 of 3  [-] Later
                    Later is greyed out.

                    -- A letter from the reeve --
                    turned at night with no
                    one at it, and the miller
                    will not go near it. Come
                    to the mill at dusk, and
                    [1] Earlier  Page 2 of 3  [2] Later
                    """,
                MustContain = ["TextLayout.Wrap(", "TextLayout.Page(", "Mathf.Clamp(", ".interactable =", "HorizontalLayoutGroup"],
                MustNotContain = ["Console.WriteLine", "\"turned at night with no\""],
                Hint = "It's the lesson's More screen with a button each way. Turn(int pages) clamps `_page + pages` from 1 to the page count, then calls Show; Show sets Earlier's interactable to `_page > 1` and Later's to `_page < pages`.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    LetterReader reader = canvas.gameObject.AddComponent<LetterReader>();
                    reader.Letter = "To whoever reads this: the reeve of Ashford asks for help. Since the frost came, the mill wheel has turned at night with no one at it, and the miller will not go near it. Come to the mill at dusk, and bring a lantern.";
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "A letter from the reeve";
                    title.fontSize = 48;
                    reader.LetterText = AddChild<TextMeshProUGUI>(canvas.transform, "Letter");
                    Transform pages = AddChild<HorizontalLayoutGroup>(canvas.transform, "Pages").transform;
                    reader.EarlierButton = AddButton(pages, "Earlier");
                    reader.PageLabel = AddChild<TextMeshProUGUI>(pages, "Page");
                    reader.LaterButton = AddButton(pages, "Later");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Later", "Later", "Later", "Earlier"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class LetterReader : MonoBehaviour
                    {
                        public string Letter = "";
                        public int Width = 26;
                        public int LinesPerPage = 4;
                        public TextMeshProUGUI? LetterText;
                        public TextMeshProUGUI? PageLabel;
                        public Button? EarlierButton;
                        public Button? LaterButton;

                        private List<string> _lines = new();
                        private int _page = 1;

                        void Start()
                        {
                            if (LetterText == null || PageLabel == null || EarlierButton == null || LaterButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the letter, the page label and both buttons.");
                                return;
                            }

                            _lines = TextLayout.Wrap(Letter, Width);
                            EarlierButton.onClick.AddListener(() => Turn(-1));
                            LaterButton.onClick.AddListener(() => Turn(1));
                            Show();
                        }

                        private void Turn(int pages)
                        {
                            _page = Mathf.Clamp(_page + pages, 1, TextLayout.PageCount(_lines.Count, LinesPerPage));
                            Show();
                        }

                        private void Show()
                        {
                            if (LetterText == null || PageLabel == null || EarlierButton == null || LaterButton == null)
                            {
                                return;
                            }

                            int pages = TextLayout.PageCount(_lines.Count, LinesPerPage);
                            LetterText.text = string.Join("\n", TextLayout.Page(_lines, _page, LinesPerPage));
                            PageLabel.text = $"Page {_page} of {pages}";
                            EarlierButton.interactable = _page > 1;
                            LaterButton.interactable = _page < pages;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.7.3.pc1",
                Title = "Pages of the cellar, in Unity",
                Steps = """
                    1. Open Practice and the Text scene. If its Canvas holds texts from earlier lessons, click each one and untick the box at the top of its Inspector, so they're switched off and out of the way.
                    2. Click Assets/Scripts/Rules, choose Assets > Create > Scripting > MonoBehaviour Script, name it TextLayout, and replace everything in it with the first file below: the lesson's rules, with the usings Unity needs for StringSplitOptions, List and Skip.
                    3. Click Assets/Scripts/Game, make a MonoBehaviour Script called StoryPages, and replace everything in it with the second file: the lesson's screen as Unity has it, with private serialized fields. Save both, switch to Unity, and check the Console window has no red errors.
                    4. Choose GameObject > UI (Canvas) > Text - TextMeshPro twice, and rename the texts Story and Page. Give Story a Width of 800, a Height of 200 and a Pos Y of 100, and give Page a Pos Y of -60.
                    5. Choose GameObject > UI (Canvas) > Button - TextMeshPro, rename it More, change its Text (TMP) child to say More, and set its Pos Y to -130.
                    6. Click Canvas, add the StoryPages script, and drag Story, Page and More onto its Story Text, Page Label and More Button boxes. Save the scene.
                    7. Press Play. Click More three times, reading each page as it comes, and stop.

                    ```
                    using System;
                    using System.Collections.Generic;
                    using System.Linq;

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class StoryPages : MonoBehaviour
                    {
                        [SerializeField] [TextArea] private string _story = "The Old Cellar is colder than the night outside. Water drips from the arches, and the air smells of mould and lamp oil. Somewhere below, something heavy drags across the stones. Ayla raises her lantern and listens.";
                        [SerializeField] private int _width = 30;
                        [SerializeField] private int _linesPerPage = 3;
                        [SerializeField] private TextMeshProUGUI _storyText;
                        [SerializeField] private TextMeshProUGUI _pageLabel;
                        [SerializeField] private Button _moreButton;

                        private List<string> _lines = new List<string>();
                        private int _page = 1;

                        void Start()
                        {
                            if (_storyText == null || _pageLabel == null || _moreButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the story, the page label and the More button.");
                                return;
                            }

                            _lines = TextLayout.Wrap(_story, _width);
                            _moreButton.onClick.AddListener(More);
                            Show();
                        }

                        private void More()
                        {
                            _page = Mathf.Min(_page + 1, TextLayout.PageCount(_lines.Count, _linesPerPage));
                            Show();
                        }

                        private void Show()
                        {
                            int pages = TextLayout.PageCount(_lines.Count, _linesPerPage);
                            _storyText.text = string.Join("\n", TextLayout.Page(_lines, _page, _linesPerPage));
                            _pageLabel.text = $"Page {_page} of {pages}";
                            _moreButton.interactable = _page < pages;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Game view shows the first three lines of the cellar, `The Old Cellar is colder than` to `from the arches, and the air`, with `Page 1 of 3` under them. The first click of More shows the next three lines and `Page 2 of 3`; the second shows the last two, `Ayla raises her lantern and` and `listens.`, with `Page 3 of 3`, and More greys out, so the third click does nothing. The lines break exactly where your phone's did: the rules broke them, and the box is wide enough that TextMeshPro has no reason to break them again.
                    """,
                Troubleshooting = """
                    - A line breaks again partway along, leaving a word or two on a line of its own: the Story box is too narrow for it. Check its Width is 800.
                    - The bottom line of a page is cut off or spills over the label: the Story box is too short. Check its Height is 200.
                    - `The name 'TextLayout' does not exist in the current context`: TextLayout.cs isn't in Assets/Scripts/Rules, its namespace isn't Emberfall.Rules, or StoryPages.cs is missing `using Emberfall.Rules;`.
                    - `'List<string>' does not contain a definition for 'Skip'`: TextLayout.cs is missing `using System.Linq;`.
                    - The red `Canvas is missing a link.`: one of Story Pages' three boxes is empty. Drag them in while the game isn't playing, and save the scene.
                    """,
            },
            new PcTask
            {
                Id = "6.7.3.pc2",
                Title = "TextLayout, tested in Unity",
                Steps = """
                    1. Open the Test Runner (Window > General > Test Runner).
                    2. Click Assets/Scripts/Tests, make a C# Test Script called TextLayoutTests, and replace everything in it with the file below: exercise 6's tests. Unity's file needs `using System.Collections.Generic;` for List.
                    3. Save, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class TextLayoutTests
                    {
                        [Test]
                        public void Words_wrap_at_the_width()
                        {
                            Assert.That(TextLayout.Wrap("Run for the door", 8), Is.EqualTo(new List<string> { "Run for", "the door" }));
                        }

                        [Test]
                        public void A_long_word_gets_a_line_of_its_own()
                        {
                            Assert.That(TextLayout.Wrap("Ayla sees a dragonfly", 6), Is.EqualTo(new List<string> { "Ayla", "sees a", "dragonfly" }));
                        }

                        [TestCase(7, 3, 3)]
                        [TestCase(6, 3, 2)]
                        [TestCase(0, 3, 1)]
                        public void Pages_round_up(int lineCount, int linesPerPage, int pages)
                        {
                            Assert.That(TextLayout.PageCount(lineCount, linesPerPage), Is.EqualTo(pages));
                        }

                        [Test]
                        public void The_last_page_holds_what_is_left()
                        {
                            List<string> lines = new List<string> { "a", "b", "c", "d", "e", "f", "g" };

                            Assert.That(TextLayout.Page(lines, 3, 3), Is.EqualTo(new List<string> { "g" }));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists TextLayoutTests with its four tests, Pages_round_up showing its three cases under it, and Run All turns them all green, with the tests from earlier lessons.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'List<>' could not be found`, **CS0246**: the first line, `using System.Collections.Generic;`, is missing.
                    - TextLayoutTests doesn't appear: it isn't in Assets/Scripts/Tests.
                    - `Pages_round_up(0, 3, 1)` fails with `But was:  0`: PageCount is missing its `Math.Max(1, ...)`.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.7.3.d1",
                Prompt = """
                    Wrapped at 18, `shadows draw back.` is exactly 18 characters, so it should fit on one line. Instead `back.` ends up on a line of its own. Find the mistake in Wrap and fix it, so the program prints:

                    ```text
                    Ayla lifts the
                    lantern and the
                    shadows draw back.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    string scene = "Ayla lifts the lantern and the shadows draw back.";
                    foreach (string line in TextLayout.Wrap(scene, 18))
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length < width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla lifts the\nlantern and the\nshadows draw back.",
                Hint = "`shadows draw` is 12, and `back.` would make it 12 + 1 + 5 = 18. Should a line of exactly the width fit?",
                Solution = """
                    using Emberfall.Rules;

                    string scene = "Ayla lifts the lantern and the shadows draw back.";
                    foreach (string line in TextLayout.Wrap(scene, 18))
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.7.3.d2",
                Prompt = """
                    The cellar wraps to 8 lines at 30 characters, but this program shows only two pages of three, and the last two lines, where Ayla raises her lantern, are never seen. Fix PageCount so the program prints:

                    ```text
                    Page 1 of 3
                      The Old Cellar is colder than
                      the night outside. Water drips
                      from the arches, and the air
                    Page 2 of 3
                      smells of mould and lamp oil.
                      Somewhere below, something
                      heavy drags across the stones.
                    Page 3 of 3
                      Ayla raises her lantern and
                      listens.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    string cellar = "The Old Cellar is colder than the night outside. Water drips from the arches, and the air smells of mould and lamp oil. Somewhere below, something heavy drags across the stones. Ayla raises her lantern and listens.";
                    List<string> lines = TextLayout.Wrap(cellar, 30);
                    int pages = TextLayout.PageCount(lines.Count, 3);
                    for (int page = 1; page <= pages; page++)
                    {
                        Console.WriteLine($"Page {page} of {pages}");
                        foreach (string line in TextLayout.Page(lines, page, 3))
                        {
                            Console.WriteLine($"  {line}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, lineCount / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }
                    }
                    """,
                ExpectedOutput = """
                    Page 1 of 3
                      The Old Cellar is colder than
                      the night outside. Water drips
                      from the arches, and the air
                    Page 2 of 3
                      smells of mould and lamp oil.
                      Somewhere below, something
                      heavy drags across the stones.
                    Page 3 of 3
                      Ayla raises her lantern and
                      listens.
                    """,
                Hint = "8 / 3 is 2 in whole numbers: the remainder is thrown away. How did lesson 3.8.8 round the number of pages up?",
                Solution = """
                    using Emberfall.Rules;

                    string cellar = "The Old Cellar is colder than the night outside. Water drips from the arches, and the air smells of mould and lamp oil. Somewhere below, something heavy drags across the stones. Ayla raises her lantern and listens.";
                    List<string> lines = TextLayout.Wrap(cellar, 30);
                    int pages = TextLayout.PageCount(lines.Count, 3);
                    for (int page = 1; page <= pages; page++)
                    {
                        Console.WriteLine($"Page {page} of {pages}");
                        foreach (string line in TextLayout.Page(lines, page, 3))
                        {
                            Console.WriteLine($"  {line}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does word wrap do?",
                null,
                ["Breaks text into lines at the spaces between words, so no line is wider than its space", "Cuts each line at the width, wherever that falls", "Makes the text smaller until it fits", "Hides the words that don't fit"],
                0,
                "Wrapping keeps whole words together. Cutting at the width would break words in half."),
            new QuizQuestion(
                "A story wraps to 10 lines, shown 4 a page. How many pages?",
                null,
                ["3", "2", "2.5", "4"],
                0,
                "(10 + 3) / 4 is 3 in whole numbers: two full pages and one of two lines. Plain 10 / 4 would lose the last two."),
            new QuizQuestion(
                "What does this give, for a list of 10 lines?",
                """
                List<string> page = TextLayout.Page(lines, 3, 4);
                """,
                ["The 9th and 10th lines", "Lines 9 to 12, two of them empty", "An ArgumentOutOfRangeException", "The 3rd and 4th lines"],
                0,
                "Page 3 skips two pages, 8 lines, and takes up to 4. Only two are left, and Take gives what there is."),
            new QuizQuestion(
                "Why wrap the words before adding colour tags?",
                null,
                ["Tags take no room on the screen, but Wrap counts their characters", "TextMeshPro can't colour text that has line breaks", "Wrap takes tags out", "Coloured text is wider"],
                0,
                "`<color=#FFA000>` is 15 characters that never show. Wrapped with the words, they push lines short. Wrap, then colour."),
            new QuizQuestion(
                "TextMeshPro can wrap text and cut it into pages itself. Why wrap in the rules?",
                null,
                ["So the rules decide the pages, the same on every screen, and tests can check them", "TextMeshPro can't wrap", "Unity's wrapping only works on phones", "The rules can measure the font"],
                0,
                "TextMeshPro decides by pixels and fonts, which the rules can't see. Lines the rules made are lines a test can check."),
        ],
        RecapCards =
        [
            new RecapCard("6.7.3.c1", "What is word wrap?", "Breaking text into lines at the spaces between words, so no line is longer than the space it has."),
            new RecapCard("6.7.3.c2", "How does Wrap decide whether a word fits?", "If line.Length + 1 + word.Length <= width, it joins the line with a space; if not, the line is finished and the word starts the next one."),
            new RecapCard("6.7.3.c3", "How do you work out the number of pages?", "(lineCount + linesPerPage - 1) / linesPerPage, which rounds up, kept at least 1 with Math.Max."),
            new RecapCard("6.7.3.c4", "Which lines are on page p?", "Skip((p - 1) * linesPerPage), then Take(linesPerPage): pages count from 1, as the player sees them."),
            new RecapCard("6.7.3.c5", "Wrap or colour first?", "Wrap the plain words first, then add tags to whole lines: tags take no room on screen, but Wrap would count them."),
        ],
    };

    private static LessonContent ColumnsAndTablesInText() => new()
    {
        LessonId = "6.7.4",
        Concept = """
            A table in text is rows of values whose columns line up. Each value is padded to its column's width, which is **padding** (lesson 1.9.11), with words on the left of their column and numbers on the right, which is their **alignment**. And columns only line up when every character takes the same room on the screen: when the text is **monospaced**.

            **Why you'd want it.** The party's levels and health, a shop's prices, the loot after a fight, the bestiary: players read them down the columns, comparing. If 120 and 8 don't sit units under units, the eye compares the wrong digits, and a screen that looks busy tells the player nothing.

            Think of squared paper in a quartermaster's ledger. Every digit gets a square of its own, so units sit under units and tens under tens, whatever the clerk's handwriting. A monospaced font is squared paper for text: every character gets one square.

            **The smallest program:**

            ```
            string[] names = ["Ayla", "Bram", "Corwen"];
            int[] levels = [7, 12, 5];
            int[] healths = [188, 268, 150];

            Console.WriteLine($"{"Name",-8}{"Level",6}{"Health",8}");
            Console.WriteLine(new string('-', 22));
            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine($"{names[i],-8}{levels[i],6}{healths[i],8}");
            }
            ```

            ```text
            Name     Level  Health
            ----------------------
            Ayla         7     188
            Bram        12     268
            Corwen       5     150
            ```

            **Piece by piece:**

            - `{names[i],-8}` pads the name to 8 characters. The minus puts the spaces on the right, so the name sits on the left of its column.
            - `{levels[i],6}` pads the level to 6, spaces on the left, so the number sits on the right. Units line up under units: 7 under the 2 of 12.
            - The header uses the same widths, so each title sits over its column, and the number columns' titles sit on the right too.
            - The rule under the header is as wide as a row: 8 + 6 + 8 = 22 dashes, from `new string('-', 22)`.

            **Widths from the data.** In the braces, a width must be a constant: a number written in the code, or a const. For a width worked out while the program runs, such as the longest name plus two, use PadRight and PadLeft instead: `name.PadRight(width)` and `level.ToString().PadLeft(6)`. The second example does that.

            **Too long for its column.** Padding never cuts. A name of 11 characters in a column of 8 pushes the rest of its row along, and the columns break. Cut it to fit, keeping a full stop to show something's missing: `text.Length > width ? text.Substring(0, width - 1) + "." : text` turns `Bartholomew` into `Barthol.` in 8.

            **Monospaced, or not.** Sharpen's console, where Console.WriteLine and Debug.Log go, is monospaced, as lesson 1.9.11 said, so padded columns line up there. TextMeshPro's usual fonts aren't: `i` is narrow and `W` is wide, so a table on a TextMeshPro text comes out ragged. Two fixes:

            - Wrap the table in `<mspace=0.6em>` and `</mspace>`. That rich text tag gives every character the same width, six tenths of the font size, whatever the font.
            - Or give the text a font asset made from a monospaced font, with TextMeshPro's Font Asset Creator.

            ```
            Table.text = $"<mspace=0.6em>{string.Join("\n", rows)}</mspace>";
            ```

            **On your phone.** On the Run screen, a canvas's text is drawn in the app's ordinary font, and Sharpen leaves `<mspace>` out, as it leaves out `<b>`, so a table on a canvas may look uneven there. The printout a check compares is plain characters, so it lines up. In Unity, `<mspace>` makes the canvas table line up for the player.

            **Tags and padding.** PadRight counts every character, tags too. `Rich.Bold("Ayla").PadRight(8)` is already 11 characters, `<b>Ayla</b>`, so it gets no padding at all, and on the screen, where the tags take no room, its row is 7 places short. Pad first, then add the tags: `Rich.Bold(name.PadRight(8))`. It's the same rule as lesson 6.7.3's: lay text out, then dress it.

            **The rules:**

            1. Give each column a width. Words sit on the left (`-`), numbers on the right.
            2. Use the same widths for the header and every row, and make the rule as wide as a row.
            3. For a width worked out while the program runs, use PadRight and PadLeft.
            4. Cut what's too long for its column: padding never cuts.
            5. On a TextMeshPro text, wrap a table in `<mspace=0.6em>`...`</mspace>`, or use a monospaced font.
            6. Pad first, then add tags.

            **Common mistakes:**

            - Header widths that differ from the rows'. The titles drift off their columns.
            - Numbers on the left of their column. 7 and 12 line up by their first digits, so the units don't.
            - A width worked out at run time inside the braces, such as `{name,width}`. It doesn't compile: the compiler wants a constant. Use PadRight.
            - A name longer than its column. Everything after it on that row shifts right.
            - Padding a name that already has tags. Its row comes out short on the screen.
            - A table on an ordinary font with no `<mspace>`. It looks fine in the console and ragged in the game.
            """,
        UnderTheHood = """
            **Advances.** Every character in a font has an advance: how far along the next character starts. In most fonts, `W`'s advance is much wider than `i`'s, and a space is narrower than most letters. A monospaced font gives every character the same advance, which is why typewriters, consoles and code editors use them.

            **What mspace does.** `<mspace>` gives every character the advance you name, whatever the font. Narrow letters get space to spare, and wide ones come closer to their neighbours, so the text looks a little spaced out, but the columns line up. `em` is a unit the size of the font, so `0.6em` is six tenths of it: make the text bigger and the table keeps its shape. A font made to be monospaced looks tidier, which is why a game with many tables often keeps one for them.

            **Why the rules build the rows.** A row is just a string. A method such as Roster.Row can be tested to the last space, in plain C#, and a script only has to show it. Unity never needs to know a column exists.

            **Padding is counting.** PadRight and alignment count characters: they can't see fonts, tags or the screen. That's why they're exact in a monospaced console, wrong by the width of the tags in rich text, and only roughly right in an ordinary font.

            **On your phone.** Sharpen's console is monospaced, so tables printed with Console.WriteLine or Debug.Log line up on the Run screen. A canvas is drawn on the Run screen in the app's ordinary font, with `<mspace>` left out, so a canvas table may look uneven there, while the printout a check compares, plain characters, lines up exactly.
            """,
        Examples =
        [
            new WorkedExample(
                "The party, in columns",
                """
                string[] names = ["Ayla", "Bram", "Corwen"];
                int[] levels = [7, 12, 5];
                int[] healths = [188, 268, 150];

                Console.WriteLine($"{"Name",-8}{"Level",6}{"Health",8}");
                Console.WriteLine(new string('-', 22));
                for (int i = 0; i < names.Length; i++)
                {
                    Console.WriteLine($"{names[i],-8}{levels[i],6}{healths[i],8}");
                }
                """,
                """
                This prints:

                ```text
                Name     Level  Health
                ----------------------
                Ayla         7     188
                Bram        12     268
                Corwen       5     150
                ```

                Three columns, 8, 6 and 8 wide. Names have spaces added on the right, so `Ayla` is followed by four spaces and `Corwen` by two: both take 8. Levels and healths have spaces added on the left, so their last digits line up. The header goes through the same widths, so `Level` ends where the levels end. Health is Emberfall's formula with a base of 60: level × 14, plus 10 for each point of Vigour.

                **Try this:** change both `-8`s to `-6`, and the rule to 20 dashes. `Corwen` fills its column exactly, and the table is two characters narrower, still lined up.
                """),
            new WorkedExample(
                "Widths from the data",
                """
                string[] monsters = ["Grey wolf", "Barrow rat", "Stone troll", "Ash drake"];
                int[] levels = [3, 2, 9, 14];

                int nameWidth = monsters.Max(monster => monster.Length) + 2;
                Console.WriteLine("Monster".PadRight(nameWidth) + "Level".PadLeft(6));
                Console.WriteLine(new string('-', nameWidth + 6));
                for (int i = 0; i < monsters.Length; i++)
                {
                    Console.WriteLine(monsters[i].PadRight(nameWidth) + levels[i].ToString().PadLeft(6));
                }
                """,
                """
                This prints:

                ```text
                Monster       Level
                -------------------
                Grey wolf         3
                Barrow rat        2
                Stone troll       9
                Ash drake        14
                ```

                The longest name, `Stone troll`, is 11 characters (Max, lesson 3.8.7), so the name column is 13: two spaces of gap after the longest. A width that's only known while the program runs can't go in the braces, so PadRight and PadLeft do the padding. A number is turned into text with ToString first, because PadLeft is a string's method. The rule is the name column plus the level column.

                **Try this:** add a monster called `Barrow-wight warden`, level 11, to both arrays. The name column grows to 21 and every row moves with it, still lined up.
                """),
            new WorkedExample(
                "A table on the screen",
                """
                using Emberfall.Rules;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                heading.text = "The party";
                heading.fontSize = 48;
                RosterBoard board = canvas.gameObject.AddComponent<RosterBoard>();
                board.Table = AddChild<TextMeshProUGUI>(canvas.transform, "Roster");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class RosterBoard : MonoBehaviour
                {
                    public TextMeshProUGUI? Table;

                    void Start()
                    {
                        if (Table == null)
                        {
                            Debug.LogError($"{name} has no table text. Link one.");
                            return;
                        }

                        List<string> rows = [Roster.Header(), Roster.Rule()];
                        rows.Add(Roster.Row("Ayla", 7, 188));
                        rows.Add(Roster.Row("Bram", 12, 268));
                        rows.Add(Roster.Row("Corwen", 5, 150));
                        Table.text = $"<mspace=0.6em>{string.Join("\n", rows)}</mspace>";
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Roster
                    {
                        public static string Header() => $"{"Name",-8}{"Level",6}{"Health",8}";

                        public static string Rule() => new string('-', 22);

                        public static string Row(string name, int level, int health) => $"{name,-8}{level,6}{health,8}";
                    }
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                -- The party --
                Name     Level  Health
                ----------------------
                Ayla         7     188
                Bram        12     268
                Corwen       5     150
                ```

                The rows are built by the rules: Roster's Header, Rule and Row give back strings with the widths in one place, so every row agrees with the header. The script only puts them together, one to a line, and wraps the whole table in `<mspace=0.6em>`. In Unity, that makes every character the same width, so the columns line up in any font. The printout leaves the tag out and shows plain characters, lined up. On your phone's Run screen the canvas is drawn in an ordinary font, so the columns there may wander a little.

                **Try this:** take the mspace tags out. The printout doesn't change at all: only a real screen would show the difference, which is why the first PC task looks at it in Unity.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine($"[{"Ayla",-6}]");
                Console.WriteLine($"[{"Ayla",6}]");
                """,
                "What does this print?",
                ["[Ayla  ], then [  Ayla]", "[  Ayla], then [Ayla  ]", "[Ayla], then [Ayla]", "[Ayla      ], then [      Ayla]"],
                0,
                "The width is 6 in all, so two spaces are added. The minus puts them on the right, so the name sits on the left; without it they go on the left."),
            new PredictQuestion(
                """
                Console.WriteLine($"[{"Bartholomew",-6}]");
                """,
                "What does this print?",
                ["[Bartholomew]", "[Bartho]", "[Barth.]", "An error: the name is too long"],
                0,
                "Padding only ever adds spaces. A value longer than its width is printed whole, and pushes whatever comes after it along."),
            new PredictQuestion(
                """
                Console.WriteLine(Rich.Bold("Ayla").PadRight(8).Length);
                """,
                "Rich.Bold wraps text in `<b>` and `</b>`. What does this print?",
                ["11", "8", "4", "15"],
                0,
                "`<b>Ayla</b>` is already 11 characters, more than 8, so PadRight adds nothing. On a screen the tags take no room, so the name's column would be 7 short."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                GameObject row = new GameObject("Row");
                row.transform.SetParent(canvas.transform);
                row.AddComponent<TextMeshProUGUI>().text = "<mspace=0.6em>Ayla         7</mspace>";
                Application.Run();
                """,
                "What does the canvas print?",
                ["Ayla         7", "<mspace=0.6em>Ayla         7</mspace>", "Ayla 7", "Nothing: mspace hides the text"],
                0,
                "Sharpen leaves `<mspace>` out, as it leaves out `<b>`, and prints the characters as they are, spaces and all."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.7.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A column for gold",
                Prompt = """
                    This is the lesson's party table. Add a fourth column, Gold, right-aligned in 6, with Ayla's 35, Bram's 120 and Corwen's 8 from a new array, and widen the rule to 28 dashes, so it prints:

                    ```text
                    Name     Level  Health  Gold
                    ----------------------------
                    Ayla         7     188    35
                    Bram        12     268   120
                    Corwen       5     150     8
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Corwen"];
                    int[] levels = [7, 12, 5];
                    int[] healths = [188, 268, 150];

                    Console.WriteLine($"{"Name",-8}{"Level",6}{"Health",8}");
                    Console.WriteLine(new string('-', 22));
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i],-8}{levels[i],6}{healths[i],8}");
                    }
                    """,
                ExpectedOutput = "Name     Level  Health  Gold\n----------------------------\nAyla         7     188    35\nBram        12     268   120\nCorwen       5     150     8",
                MustContain = ["\"Gold\"", "new string('-', 28)"],
                MustNotContain = ["\"Ayla         7", "   120\""],
                Hint = "Add `{\"Gold\",6}` to the header and `{golds[i],6}` to each row. No minus: numbers sit on the right.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Corwen"];
                    int[] levels = [7, 12, 5];
                    int[] healths = [188, 268, 150];
                    int[] golds = [35, 120, 8];

                    Console.WriteLine($"{"Name",-8}{"Level",6}{"Health",8}{"Gold",6}");
                    Console.WriteLine(new string('-', 28));
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i],-8}{levels[i],6}{healths[i],8}{golds[i],6}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The pedlar's price list",
                Prompt = """
                    Write a program for a pedlar's price list. Keep the wares and prices in two arrays: Healing draught 12, Ember blade 120, Rope 3, Lantern oil 6. Print each ware padded to 20 with dots, using `PadRight(20, '.')`, then its price padded on the left to 4, then ` gold`:

                    ```text
                    Healing draught.....  12 gold
                    Ember blade......... 120 gold
                    Rope................   3 gold
                    Lantern oil.........   6 gold
                    ```
                    """,
                ExpectedOutput = "Healing draught.....  12 gold\nEmber blade......... 120 gold\nRope................   3 gold\nLantern oil.........   6 gold",
                MustContain = ["PadRight(20, '.')"],
                MustNotContain = ["....."],
                Hint = "PadRight with a char pads with that char instead of spaces (lesson 1.9.11). The price is `prices[i].ToString().PadLeft(4)`, or `{prices[i],4}` in $\"...\".",
                Solution = """
                    string[] wares = ["Healing draught", "Ember blade", "Rope", "Lantern oil"];
                    int[] prices = [12, 120, 3, 6];

                    for (int i = 0; i < wares.Length; i++)
                    {
                        Console.WriteLine(wares[i].PadRight(20, '.') + prices[i].ToString().PadLeft(4) + " gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.4.e3",
                Tier = ExerciseTier.Core,
                Title = "What the wolf left",
                Prompt = """
                    Write a program that prints the loot after a fight as a table, from three arrays: Wolf pelt, common, 4; Fang charm, uncommon, 18; Moonsilver ring, rare, 75. Item is 16 wide on the left, Rarity 10 on the left, and Value 6 on the right, with a header in the same widths and a rule of 32 dashes:

                    ```text
                    Item            Rarity     Value
                    --------------------------------
                    Wolf pelt       common         4
                    Fang charm      uncommon      18
                    Moonsilver ring rare          75
                    ```
                    """,
                ExpectedOutput = "Item            Rarity     Value\n--------------------------------\nWolf pelt       common         4\nFang charm      uncommon      18\nMoonsilver ring rare          75",
                MustContain = [",-16}", ",-10}", ",6}", "new string('-', 32)"],
                MustNotContain = ["\"Wolf pelt       ", "common         4"],
                Hint = "Two word columns with a minus and one number column without. The header is `$\"{\"Item\",-16}{\"Rarity\",-10}{\"Value\",6}\"`.",
                Solution = """
                    string[] items = ["Wolf pelt", "Fang charm", "Moonsilver ring"];
                    string[] rarities = ["common", "uncommon", "rare"];
                    int[] values = [4, 18, 75];

                    Console.WriteLine($"{"Item",-16}{"Rarity",-10}{"Value",6}");
                    Console.WriteLine(new string('-', 32));
                    for (int i = 0; i < items.Length; i++)
                    {
                        Console.WriteLine($"{items[i],-16}{rarities[i],-10}{values[i],6}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.4.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: a column as wide as it needs",
                Prompt = """
                    Without looking back, write a program with the party's names and levels in two arrays: Ayla 7, Bram 12, Corwen 5, Tamsin Reed 9. Work out the name column's width from the data: the longest name plus 2, with Max. Print a header of `Name` padded to that width and `Level` padded on the left to 6, a rule as wide as both columns, and a row for each member, with PadRight and PadLeft:

                    ```text
                    Name          Level
                    -------------------
                    Ayla              7
                    Bram             12
                    Corwen            5
                    Tamsin Reed       9
                    ```
                    """,
                ExpectedOutput = "Name          Level\n-------------------\nAyla              7\nBram             12\nCorwen            5\nTamsin Reed       9",
                MustContain = [".Max(", ".PadRight(", ".PadLeft(6)"],
                MustNotContain = ["PadRight(13)", "', 19)"],
                Hint = "`int nameWidth = names.Max(name => name.Length) + 2;`. The rule is `new string('-', nameWidth + 6)`. A level becomes text with ToString before PadLeft.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Corwen", "Tamsin Reed"];
                    int[] levels = [7, 12, 5, 9];

                    int nameWidth = names.Max(name => name.Length) + 2;
                    Console.WriteLine("Name".PadRight(nameWidth) + "Level".PadLeft(6));
                    Console.WriteLine(new string('-', nameWidth + 6));
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine(names[i].PadRight(nameWidth) + levels[i].ToString().PadLeft(6));
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A name too long",
                Prompt = """
                    Bartholomew Thorne has joined the party, and his name is longer than its column, so his row is pushed out of line. In the rules' `Columns` class, write `Fit(string text, int width)`: text longer than the width is cut to `width - 1` characters with a full stop after them; shorter text comes back as it is. Use it on every name, so the table prints:

                    ```text
                    Name       Level  Health
                    ------------------------
                    Ayla           7     188
                    Bartholom.    10     230
                    Corwen         5     150
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    string[] names = ["Ayla", "Bartholomew Thorne", "Corwen"];
                    int[] levels = [7, 10, 5];
                    int[] healths = [188, 230, 150];

                    Console.WriteLine($"{"Name",-10}{"Level",6}{"Health",8}");
                    Console.WriteLine(new string('-', 24));
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i],-10}{levels[i],6}{healths[i],8}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Columns
                        {
                            // Write Fit here.
                        }
                    }
                    """,
                ExpectedOutput = "Name       Level  Health\n------------------------\nAyla           7     188\nBartholom.    10     230\nCorwen         5     150",
                MustContain = ["public static string Fit(string text, int width)", "Columns.Fit(", ".Substring(0, width - 1)"],
                MustNotContain = ["\"Bartholom.\""],
                Hint = "A conditional operator does it in one line: `text.Length > width ? text.Substring(0, width - 1) + \".\" : text`. Call it inside the braces: `{Columns.Fit(names[i], 10),-10}`.",
                Solution = """
                    using Emberfall.Rules;

                    string[] names = ["Ayla", "Bartholomew Thorne", "Corwen"];
                    int[] levels = [7, 10, 5];
                    int[] healths = [188, 230, 150];

                    Console.WriteLine($"{"Name",-10}{"Level",6}{"Health",8}");
                    Console.WriteLine(new string('-', 24));
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{Columns.Fit(names[i], 10),-10}{levels[i],6}{healths[i],8}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Columns
                        {
                            public static string Fit(string text, int width) => text.Length > width ? text.Substring(0, width - 1) + "." : text;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The roster, tested",
                Prompt = """
                    Write a static class `Roster` in namespace Emberfall.Rules with:

                    - `Header()`: `Name` in 8 on the left, `Level` in 6 and `Health` in 8 on the right.
                    - `Rule()`: 22 dashes.
                    - `Fit(string text, int width)`, as in exercise 5.
                    - `Row(string name, int level, int health)`: the name, fitted to 8, on the left of a column of 8, then the level in 6 and the health in 8 on the right.

                    Then NUnit tests in `RosterTests`:

                    1. `Names_sit_left_and_numbers_right`: Ayla's row, level 7 and health 188, is exactly `Ayla         7     188`.
                    2. `A_row_is_as_wide_as_the_header(string name, int level, int health)`, for Ayla 7 188, Bram 12 268 and Bartholomew 10 230: the row's Length equals the header's.
                    3. `A_long_name_is_cut_to_fit`: Fit of `Bartholomew` to 8 is `Barthol.`.

                    ```text
                    Passed: RosterTests.Names_sit_left_and_numbers_right
                    Passed: RosterTests.A_row_is_as_wide_as_the_header("Ayla", 7, 188)
                    Passed: RosterTests.A_row_is_as_wide_as_the_header("Bram", 12, 268)
                    Passed: RosterTests.A_row_is_as_wide_as_the_header("Bartholomew", 10, 230)
                    Passed: RosterTests.A_long_name_is_cut_to_fit
                    ```
                    """,
                ExpectedOutput = "Passed: RosterTests.Names_sit_left_and_numbers_right\nPassed: RosterTests.A_row_is_as_wide_as_the_header(\"Ayla\", 7, 188)\nPassed: RosterTests.A_row_is_as_wide_as_the_header(\"Bram\", 12, 268)\nPassed: RosterTests.A_row_is_as_wide_as_the_header(\"Bartholomew\", 10, 230)\nPassed: RosterTests.A_long_name_is_cut_to_fit",
                MustContain = ["using NUnit.Framework;", "[TestCase(\"Bartholomew\", 10, 230)]", "Roster.Row(", "Roster.Header()", "Roster.Fit(", "namespace Emberfall.Rules"],
                MustNotContain = ["Console.WriteLine", "Sharpen.Engine"],
                Hint = "Row is one line: `$\"{Fit(name, 8),-8}{level,6}{health,8}\"`. The width test compares `Roster.Row(name, level, health).Length` with `Roster.Header().Length`.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class RosterTests
                    {
                        [Test]
                        public void Names_sit_left_and_numbers_right()
                        {
                            Assert.That(Roster.Row("Ayla", 7, 188), Is.EqualTo("Ayla         7     188"));
                        }

                        [TestCase("Ayla", 7, 188)]
                        [TestCase("Bram", 12, 268)]
                        [TestCase("Bartholomew", 10, 230)]
                        public void A_row_is_as_wide_as_the_header(string name, int level, int health)
                        {
                            Assert.That(Roster.Row(name, level, health).Length, Is.EqualTo(Roster.Header().Length));
                        }

                        [Test]
                        public void A_long_name_is_cut_to_fit()
                        {
                            Assert.That(Roster.Fit("Bartholomew", 8), Is.EqualTo("Barthol."));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Roster
                        {
                            public static string Header() => $"{"Name",-8}{"Level",6}{"Health",8}";

                            public static string Rule() => new string('-', 22);

                            public static string Fit(string text, int width) => text.Length > width ? text.Substring(0, width - 1) + "." : text;

                            public static string Row(string name, int level, int health) => $"{Fit(name, 8),-8}{level,6}{health,8}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bold names, still in line",
                Prompt = """
                    This is the lesson's table on a canvas, with Rich from lesson 6.7.1 in the rules. Change Roster.Row so each name is bold, with `Rich.Bold`, and the columns still line up. Bold tags take no room on the screen but PadRight counts them, so pad the name first and bold it after. The printout doesn't change:

                    ```text
                    -- The party --
                    Name     Level  Health
                    ----------------------
                    Ayla         7     188
                    Bram        12     268
                    Corwen       5     150
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The party";
                    heading.fontSize = 48;
                    RosterBoard board = canvas.gameObject.AddComponent<RosterBoard>();
                    board.Table = AddChild<TextMeshProUGUI>(canvas.transform, "Roster");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class RosterBoard : MonoBehaviour
                    {
                        public TextMeshProUGUI? Table;

                        void Start()
                        {
                            if (Table == null)
                            {
                                Debug.LogError($"{name} has no table text. Link one.");
                                return;
                            }

                            List<string> rows = [Roster.Header(), Roster.Rule()];
                            rows.Add(Roster.Row("Ayla", 7, 188));
                            rows.Add(Roster.Row("Bram", 12, 268));
                            rows.Add(Roster.Row("Corwen", 5, 150));
                            Table.text = $"<mspace=0.6em>{string.Join("\n", rows)}</mspace>";
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";
                        }

                        public static class Roster
                        {
                            public static string Header() => $"{"Name",-8}{"Level",6}{"Health",8}";

                            public static string Rule() => new string('-', 22);

                            public static string Row(string name, int level, int health) => $"{name,-8}{level,6}{health,8}";
                        }
                    }
                    """,
                ExpectedOutput = "-- The party --\nName     Level  Health\n----------------------\nAyla         7     188\nBram        12     268\nCorwen       5     150",
                MustContain = ["Rich.Bold("],
                MustNotContain = ["Rich.Bold(name)"],
                Hint = "`Rich.Bold(name.PadRight(8))`: the padding goes inside the bold, so it's counted before the tags are added.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The party";
                    heading.fontSize = 48;
                    RosterBoard board = canvas.gameObject.AddComponent<RosterBoard>();
                    board.Table = AddChild<TextMeshProUGUI>(canvas.transform, "Roster");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class RosterBoard : MonoBehaviour
                    {
                        public TextMeshProUGUI? Table;

                        void Start()
                        {
                            if (Table == null)
                            {
                                Debug.LogError($"{name} has no table text. Link one.");
                                return;
                            }

                            List<string> rows = [Roster.Header(), Roster.Rule()];
                            rows.Add(Roster.Row("Ayla", 7, 188));
                            rows.Add(Roster.Row("Bram", 12, 268));
                            rows.Add(Roster.Row("Corwen", 5, 150));
                            Table.text = $"<mspace=0.6em>{string.Join("\n", rows)}</mspace>";
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";
                        }

                        public static class Roster
                        {
                            public static string Header() => $"{"Name",-8}{"Level",6}{"Health",8}";

                            public static string Rule() => new string('-', 22);

                            public static string Row(string name, int level, int health) => $"{Rich.Bold(name.PadRight(8))}{level,6}{health,8}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party board, sorted",
                Prompt = """
                    Write a Sharpen Engine program with a screen built in code: a Canvas holding a `PartyBoard` script, a `Heading` text saying `The party` with a fontSize of 48, a `Table` text, a `Sort` text, and a `Sorts` object with a HorizontalLayoutGroup holding a `By level` and a `By health` button. Use the AddChild and AddButton helpers and the lesson's playtest, clicking By health, then By level.

                    In the rules, a `Member` class has a constructor taking a name, a level and a health, and get-only properties for each; a static `PartyTable` has `Lines(List<Member> members)`, giving back the header (`Name` 8 on the left, `Level` 6 and `Health` 8 on the right), a rule of 22 dashes, and a row for each member in the same widths.

                    PartyBoard keeps Ayla (7, 188), Bram (12, 268), Corwen (5, 150) and Maelis (9, 186), in that order, and starts sorted by level. Show sorts them with `OrderByDescending` by level or by health, puts PartyTable's lines in the table, joined with "\n" and wrapped in `<mspace=0.6em>`, writes `Sorted by level.` or `Sorted by health.`, and greys out the button for the sort that's showing:

                    ```text
                    -- The party --
                    Name     Level  Health
                    ----------------------
                    Bram        12     268
                    Maelis       9     186
                    Ayla         7     188
                    Corwen       5     150
                    Sorted by level.
                    [-] By level  [1] By health

                    -- The party --
                    Name     Level  Health
                    ----------------------
                    Bram        12     268
                    Ayla         7     188
                    Maelis       9     186
                    Corwen       5     150
                    Sorted by health.
                    [1] By level  [-] By health

                    -- The party --
                    Name     Level  Health
                    ----------------------
                    Bram        12     268
                    Maelis       9     186
                    Ayla         7     188
                    Corwen       5     150
                    Sorted by level.
                    [-] By level  [1] By health
                    ```
                    """,
                ExpectedOutput = """
                    -- The party --
                    Name     Level  Health
                    ----------------------
                    Bram        12     268
                    Maelis       9     186
                    Ayla         7     188
                    Corwen       5     150
                    Sorted by level.
                    [-] By level  [1] By health

                    -- The party --
                    Name     Level  Health
                    ----------------------
                    Bram        12     268
                    Ayla         7     188
                    Maelis       9     186
                    Corwen       5     150
                    Sorted by health.
                    [1] By level  [-] By health

                    -- The party --
                    Name     Level  Health
                    ----------------------
                    Bram        12     268
                    Maelis       9     186
                    Ayla         7     188
                    Corwen       5     150
                    Sorted by level.
                    [-] By level  [1] By health
                    """,
                MustContain = ["class Member", "PartyTable.Lines(", "OrderByDescending(", "<mspace=0.6em>", ".interactable ="],
                MustNotContain = ["Console.WriteLine", "\"Bram        12"],
                Hint = "Keep a bool for the sort. Show picks `_members.OrderByDescending(member => member.Health).ToList()` or the same by Level, and sets By level's interactable to the bool and By health's to its opposite.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The party";
                    heading.fontSize = 48;
                    PartyBoard board = canvas.gameObject.AddComponent<PartyBoard>();
                    board.Table = AddChild<TextMeshProUGUI>(canvas.transform, "Table");
                    board.SortLabel = AddChild<TextMeshProUGUI>(canvas.transform, "Sort");
                    Transform sorts = AddChild<HorizontalLayoutGroup>(canvas.transform, "Sorts").transform;
                    board.ByLevelButton = AddButton(sorts, "By level");
                    board.ByHealthButton = AddButton(sorts, "By health");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["By health", "By level"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class PartyBoard : MonoBehaviour
                    {
                        public TextMeshProUGUI? Table;
                        public TextMeshProUGUI? SortLabel;
                        public Button? ByLevelButton;
                        public Button? ByHealthButton;

                        private readonly List<Member> _members =
                        [
                            new Member("Ayla", 7, 188),
                            new Member("Bram", 12, 268),
                            new Member("Corwen", 5, 150),
                            new Member("Maelis", 9, 186),
                        ];

                        private bool _byHealth;

                        void Start()
                        {
                            if (Table == null || SortLabel == null || ByLevelButton == null || ByHealthButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the table, the sort label and both buttons.");
                                return;
                            }

                            ByLevelButton.onClick.AddListener(() => SortBy(false));
                            ByHealthButton.onClick.AddListener(() => SortBy(true));
                            Show();
                        }

                        private void SortBy(bool health)
                        {
                            _byHealth = health;
                            Show();
                        }

                        private void Show()
                        {
                            if (Table == null || SortLabel == null || ByLevelButton == null || ByHealthButton == null)
                            {
                                return;
                            }

                            List<Member> sorted = _byHealth
                                ? _members.OrderByDescending(member => member.Health).ToList()
                                : _members.OrderByDescending(member => member.Level).ToList();
                            Table.text = $"<mspace=0.6em>{string.Join("\n", PartyTable.Lines(sorted))}</mspace>";
                            SortLabel.text = _byHealth ? "Sorted by health." : "Sorted by level.";
                            ByLevelButton.interactable = _byHealth;
                            ByHealthButton.interactable = !_byHealth;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Member
                        {
                            public Member(string name, int level, int health)
                            {
                                Name = name;
                                Level = level;
                                Health = health;
                            }

                            public string Name { get; }

                            public int Level { get; }

                            public int Health { get; }
                        }

                        public static class PartyTable
                        {
                            public static List<string> Lines(List<Member> members)
                            {
                                List<string> lines = new List<string>();
                                lines.Add($"{"Name",-8}{"Level",6}{"Health",8}");
                                lines.Add(new string('-', 22));
                                foreach (Member member in members)
                                {
                                    lines.Add($"{member.Name,-8}{member.Level,6}{member.Health,8}");
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.7.4.pc1",
                Title = "A table, ragged and then lined up",
                Steps = """
                    1. Open Practice and the Text scene. Switch off the texts from earlier lessons, as before, by unticking the box at the top of each one's Inspector.
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called Roster, and replace everything in it with the first file below: exercise 6's rules.
                    3. Click Assets/Scripts/Game, make a MonoBehaviour Script called RosterBoard, and replace everything in it with the second file. It has a Monospaced box, so you can see the table with and without `<mspace>`. Save both, switch to Unity, and check the Console window has no red errors.
                    4. Choose GameObject > UI (Canvas) > Text - TextMeshPro, rename it Roster, and set its Width to 800 and its Height to 300. Add the RosterBoard script to it, and drag Roster from the Hierarchy onto the script's Table box. Save the scene.
                    5. Press Play, look closely at the Level and Health columns in the Game view, and stop.
                    6. Click Roster, tick Monospaced on Roster Board, press Play again, compare, and stop.

                    ```
                    namespace Emberfall.Rules
                    {
                        public static class Roster
                        {
                            public static string Header() => $"{"Name",-8}{"Level",6}{"Health",8}";

                            public static string Rule() => new string('-', 22);

                            public static string Fit(string text, int width) => text.Length > width ? text.Substring(0, width - 1) + "." : text;

                            public static string Row(string name, int level, int health) => $"{Fit(name, 8),-8}{level,6}{health,8}";
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;

                    public class RosterBoard : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _table;
                        [SerializeField] private bool _monospaced;

                        void Start()
                        {
                            if (_table == null)
                            {
                                Debug.LogError($"{name} has no table text. Link one.");
                                return;
                            }

                            List<string> rows = new List<string> { Roster.Header(), Roster.Rule() };
                            rows.Add(Roster.Row("Ayla", 7, 188));
                            rows.Add(Roster.Row("Bram", 12, 268));
                            rows.Add(Roster.Row("Corwen", 5, 150));
                            rows.Add(Roster.Row("Bartholomew", 10, 230));
                            string table = string.Join("\n", rows);
                            _table.text = _monospaced ? $"<mspace=0.6em>{table}</mspace>" : table;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first time, the table is there but ragged: the numbers start at a different place on each row, because Ayla, Bram, Corwen and `Barthol.` take different room in an ordinary font, even padded to the same number of characters, and the dashed rule doesn't end where the rows do. With Monospaced ticked, every character takes the same room: the levels and healths sit under their titles, units under units, and the rule is exactly as wide as the rows. The letters look a little spaced out, which is what mspace does to a font that wasn't made monospaced.
                    """,
                Troubleshooting = """
                    - The text shows `<mspace=0.6em>` as words: Rich Text is unticked in the text's Extra Settings. Tick it.
                    - Rows break onto two lines: the box is too narrow. Check its Width is 800.
                    - The red `Roster has no table text.`: the Table box is empty. Drag Roster onto it while the game isn't playing, and save.
                    - Ticking Monospaced while the game plays changes nothing: the table is built once, in Start. Stop, tick it, and press Play again.
                    """,
            },
            new PcTask
            {
                Id = "6.7.4.pc2",
                Title = "The roster, tested in Unity",
                Steps = """
                    1. Open the Test Runner (Window > General > Test Runner).
                    2. Click Assets/Scripts/Tests, make a C# Test Script called RosterTests, and replace everything in it with the file below: exercise 6's tests. Roster.cs, from the first task, is already in Assets/Scripts/Rules.
                    3. Save, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class RosterTests
                    {
                        [Test]
                        public void Names_sit_left_and_numbers_right()
                        {
                            Assert.That(Roster.Row("Ayla", 7, 188), Is.EqualTo("Ayla         7     188"));
                        }

                        [TestCase("Ayla", 7, 188)]
                        [TestCase("Bram", 12, 268)]
                        [TestCase("Bartholomew", 10, 230)]
                        public void A_row_is_as_wide_as_the_header(string name, int level, int health)
                        {
                            Assert.That(Roster.Row(name, level, health).Length, Is.EqualTo(Roster.Header().Length));
                        }

                        [Test]
                        public void A_long_name_is_cut_to_fit()
                        {
                            Assert.That(Roster.Fit("Bartholomew", 8), Is.EqualTo("Barthol."));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists RosterTests with its three tests, the second showing its three cases, and Run All turns them all green, with the tests from earlier lessons.
                    """,
                Troubleshooting = """
                    - `Names_sit_left_and_numbers_right` fails, its message showing the two strings: count the spaces. Ayla is followed by 9 spaces before 7, and 7 by 5 before 188. Check Row's widths are -8, 6 and 8.
                    - The Bartholomew case fails with `But was:  25`: Row doesn't call Fit, so the long name pushes the row 3 characters wider.
                    - RosterTests doesn't appear: it isn't in Assets/Scripts/Tests.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.7.4.d1",
                Prompt = """
                    The titles don't sit over their columns: `Level` and `Health` are one place to the left of the numbers below them. Find the mistake and fix it, so the program prints:

                    ```text
                    Name     Level  Health
                    ----------------------
                    Ayla         7     188
                    Bram        12     268
                    Corwen       5     150
                    ```
                    """,
                BrokenCode = """
                    string[] names = ["Ayla", "Bram", "Corwen"];
                    int[] levels = [7, 12, 5];
                    int[] healths = [188, 268, 150];

                    Console.WriteLine($"{"Name",-8}{"Level",5}{"Health",8}");
                    Console.WriteLine(new string('-', 22));
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i],-8}{levels[i],6}{healths[i],8}");
                    }
                    """,
                ExpectedOutput = "Name     Level  Health\n----------------------\nAyla         7     188\nBram        12     268\nCorwen       5     150",
                Hint = "Compare the header's widths with the rows', column by column. They must be the same.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Corwen"];
                    int[] levels = [7, 12, 5];
                    int[] healths = [188, 268, 150];

                    Console.WriteLine($"{"Name",-8}{"Level",6}{"Health",8}");
                    Console.WriteLine(new string('-', 22));
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i],-8}{levels[i],6}{healths[i],8}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.7.4.d2",
                Prompt = """
                    Fit is meant to cut a long name to the column's width, but Bartholomew's row still comes out one place too wide, and its numbers sit one place right of everyone else's. Fix Fit, so the program prints:

                    ```text
                    Name       Level  Health
                    ------------------------
                    Ayla           7     188
                    Bartholom.    10     230
                    Corwen         5     150
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    string[] names = ["Ayla", "Bartholomew Thorne", "Corwen"];
                    int[] levels = [7, 10, 5];
                    int[] healths = [188, 230, 150];

                    Console.WriteLine($"{"Name",-10}{"Level",6}{"Health",8}");
                    Console.WriteLine(new string('-', 24));
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{Columns.Fit(names[i], 10),-10}{levels[i],6}{healths[i],8}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Columns
                        {
                            public static string Fit(string text, int width) => text.Length > width ? text.Substring(0, width) + "." : text;
                        }
                    }
                    """,
                ExpectedOutput = "Name       Level  Health\n------------------------\nAyla           7     188\nBartholom.    10     230\nCorwen         5     150",
                Hint = "How long is what Fit gives back for a long name? The full stop takes a place too.",
                Solution = """
                    using Emberfall.Rules;

                    string[] names = ["Ayla", "Bartholomew Thorne", "Corwen"];
                    int[] levels = [7, 10, 5];
                    int[] healths = [188, 230, 150];

                    Console.WriteLine($"{"Name",-10}{"Level",6}{"Health",8}");
                    Console.WriteLine(new string('-', 24));
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{Columns.Fit(names[i], 10),-10}{levels[i],6}{healths[i],8}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Columns
                        {
                            public static string Fit(string text, int width) => text.Length > width ? text.Substring(0, width - 1) + "." : text;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a font monospaced?",
                null,
                ["Every character takes the same width", "Every line has the same number of words", "It only has one size", "It has no bold or italics"],
                0,
                "In a monospaced font, `i` and `W` take the same room, so text padded to the same number of characters lines up."),
            new QuizQuestion(
                "Why do numbers usually sit on the right of their column?",
                null,
                ["So units sit under units and tens under tens", "Because numbers are shorter than words", "Because the minus sign needs room", "So the header fits"],
                0,
                "Right-aligned, 7 sits under the 2 of 12, and the eye can compare them at a glance."),
            new QuizQuestion(
                "The name column's width is worked out while the program runs, in `width`. Which pads a name to it?",
                null,
                ["name.PadRight(width)", "$\"{name,width}\"", "$\"{name,-width}\"", "name.Substring(width)"],
                0,
                "In the braces a width must be a constant. PadRight takes any int, worked out whenever you like."),
            new QuizQuestion(
                "What does `<mspace=0.6em>` do to a TextMeshPro text?",
                null,
                ["Gives every character the same width, six tenths of the font size", "Makes the text 0.6 times as big", "Adds 0.6 of a space between words", "Changes the font to one that's monospaced"],
                0,
                "It overrides each character's width, so padded columns line up in any font."),
            new QuizQuestion(
                "A canvas table lines up in the printout, but looks uneven on your phone's Run screen. Why?",
                null,
                ["The Run screen draws canvas text in an ordinary font, and Sharpen leaves `<mspace>` out", "The printout is wrong", "Padding doesn't work on a canvas", "The table needs Application.Quit"],
                0,
                "The printout is plain characters, so it lines up. In Unity, `<mspace>` lines the table up on the screen too."),
        ],
        RecapCards =
        [
            new RecapCard("6.7.4.c1", "What does monospaced mean?", "Every character takes the same width, so text padded to the same length lines up in columns."),
            new RecapCard("6.7.4.c2", "How do you line up a table in text?", "Give each column a width: words padded on the right, {name,-8}, numbers on the left, {level,6}, with the same widths for the header and the rows."),
            new RecapCard("6.7.4.c3", "How do you pad to a width worked out at run time?", "With PadRight and PadLeft, such as name.PadRight(width): a width in the braces must be a constant."),
            new RecapCard("6.7.4.c4", "How do you make a table line up on a TextMeshPro text?", "Wrap it in <mspace=0.6em> and </mspace>, or use a font asset made from a monospaced font."),
            new RecapCard("6.7.4.c5", "Pad or add tags first?", "Pad first, then add tags: PadRight counts tag characters, which take no room on the screen."),
        ],
    };

    private static LessonContent BarsAndGauges() => new()
    {
        LessonId = "6.7.5",
        Concept = """
            A **gauge** is a bar drawn with characters that shows how full something is: `[######----]` is six tenths full. Health, mana, a fire's fuel, the experience to the next level: each is a value out of a maximum, and a gauge turns it into a picture the eye takes in at once.

            **Why you'd want it.** In a fight, Ayla's health matters every turn. `54/90` makes the player work out a fraction; `[######----]` doesn't. Two gauges one above the other, hers and the wolf's, say who's winning before anyone reads a number.

            Think of the notches cut into the side of a rain barrel. Nobody measures the water: a glance says it's four notches from the top. A gauge is those notches, drawn with # for the water and - for the empty part.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            Console.WriteLine($"Health {Gauge.Draw(54, 90, 10)} 54/90");
            Console.WriteLine($"Mana   {Gauge.Draw(12, 40, 10)} 12/40");

            namespace Emberfall.Rules
            {
                public static class Gauge
                {
                    public static string Draw(int value, int max, int width)
                    {
                        int clamped = Math.Clamp(value, 0, max);
                        int filled = clamped * width / max;
                        if (clamped > 0 && filled == 0)
                        {
                            filled = 1;
                        }

                        return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                    }
                }
            }
            ```

            ```text
            Health [######----] 54/90
            Mana   [###-------] 12/40
            ```

            **Piece by piece:**

            - Draw takes the value, its maximum, and the width: how many characters the gauge has between its brackets.
            - `Math.Clamp(value, 0, max)` keeps the value from 0 to max (lesson 6.3.7), so an overheal never asks for 12 marks in a gauge of 10.
            - `clamped * width / max` is a remap (lesson 6.3.7): from 0 to max, into 0 to width. 54 × 10 is 540, and 540 / 90 is 6 marks. With whole numbers, the division rounds down (lesson 1.10.1).
            - The `if` gives one mark to anything above 0. 3 health out of 40 makes 30 / 40, which rounds down to 0 marks, and an empty gauge would say the wolf is dead when it isn't.
            - `new string('#', filled)` is that many # characters, and the rest of the width is -.

            **Multiply first.** In whole numbers, 54 / 90 is 0, so `clamped / max * width` gives 0 for everything below max. Multiplying first keeps all of it until the one division at the end.

            **Empty only at 0, full only at max.** Lesson 6.3.7 remapped with Lerp and Mathf.RoundToInt, which rounds to the nearest: 4 health out of 90 makes 0.4 of a mark, which rounds to an empty gauge, and 86 out of 90 makes 9.6, which rounds to a full one. A player reads an empty gauge as dead and a full one as unhurt, so Emberfall's rule is that neither is ever wrong. Rounding down makes the gauge full only at max; the `if` makes it empty only at 0.

            **Numbers too, and Low in words.** A gauge is quick but rough: each of 10 marks out of 90 is 9 health. So the numbers go beside it. When something runs low, a quarter of its maximum or less, the line takes lesson 6.7.2's warning colour and the word Low, so the warning never rests on colour alone:

            ```
            public static class GaugeLine
            {
                public static string Of(string name, int value, int max)
                {
                    string line = $"{name,-6} {Gauge.Draw(value, max, 10)} {value}/{max}";
                    return value * 4 <= max ? Rich.Colour(line + " Low", TextColours.Warning) : line;
                }
            }
            ```

            `{name,-6}` pads the name to 6 characters (lesson 1.9.11), so a party's gauges start in the same column. `value * 4 <= max` is a quarter or less, in whole numbers, with no fraction to round.

            **On your phone.** A gauge is only text, so it goes on a TextMeshProUGUI like any line, and a check prints it as it is. **In Unity.** TextMeshPro's usual fonts aren't monospaced: # is wider than -, so a gauge would grow and shrink as it fills. Wrap it in `<mspace=0.6em>` (lesson 6.7.4) and every gauge keeps its length.

            **The rules:**

            1. Clamp the value from 0 to max.
            2. The marks are value × width / max: multiply first, then divide.
            3. Rounding down makes the gauge full only at max; giving anything above 0 one mark makes it empty only at 0.
            4. Show the numbers beside it, and say Low in words as well as in colour.
            5. Draw the gauge in the rules, as a string; scripts only put it on the screen.

            **Common mistakes:**

            - Dividing first: `clamped / max * width` is 0 marks until the very end.
            - Leaving out the clamp. 120 health out of 100 asks for 12 marks and -2 dashes, and `new string('-', -2)` stops the program with an ArgumentOutOfRangeException.
            - Rounding to the nearest. A gauge that's empty while the wolf still stands tells the player a lie.
            - A maximum of 0, such as the mana of a fighter who has none. The division is by zero, a DivideByZeroException: don't draw a gauge for something that can't be filled.
            - Colour as the only warning. A player who can't tell orange from green misses it; the word Low can't be missed.
            """,
        UnderTheHood = """
            **The remap, written out.** Lesson 6.3.7's remap is `Lerp(0, width, InverseLerp(0, max, value))`. InverseLerp is value / max, how far through its range the value is, and Lerp multiplies that by width to find the same place in the gauge. With floats that's a fraction to round. In whole numbers, multiplying first and dividing last keeps every bit of it until the one rounding at the end, and that rounding is always down.

            **How fine a gauge can be.** A gauge of 10 marks moves one mark for every tenth: 9 health out of 90. A bite of 3 may not move it at all, which is why the numbers stay beside it. A gauge of 20 is twice as fine, and twice as wide. Emberfall's are 10: wide enough to read, narrow enough for a name and the numbers on the same line.

            **Characters, not pictures.** Unity can draw bars as pictures too, such as an Image filled part of the way. Emberfall is a text game, and a gauge made of # and - is just more text: it sits on a line beside a name, goes into the log, and copies into a written record of a fight. # and - are characters every font has.

            **A gauge that moves.** When a bite takes 30, a gauge can drain a step a frame instead of jumping, and the eye follows it down. A coroutine does it, with `yield return null` between steps, so it counts frames rather than adding up Time.deltaTime, and always takes the same frames, as lesson 6.3.5's bar did. The third example shows it. The rules still hold the real health; the script only moves what's shown towards it.
            """,
        Examples =
        [
            new WorkedExample(
                "Health and mana",
                """
                using Emberfall.Rules;

                Console.WriteLine($"Health {Gauge.Draw(54, 90, 10)} 54/90");
                Console.WriteLine($"Mana   {Gauge.Draw(12, 40, 10)} 12/40");

                namespace Emberfall.Rules
                {
                    public static class Gauge
                    {
                        public static string Draw(int value, int max, int width)
                        {
                            int clamped = Math.Clamp(value, 0, max);
                            int filled = clamped * width / max;
                            if (clamped > 0 && filled == 0)
                            {
                                filled = 1;
                            }

                            return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Health [######----] 54/90
                Mana   [###-------] 12/40
                ```

                Health is 54 out of 90: 540 / 90 is 6 marks, and 4 dashes fill the rest of the 10. Mana is 12 out of 40: 120 / 40 is 3. The two extra spaces after Mana make it as long as Health, so both gauges start in the same column. Gauge is a rule, in plain C#, so the program is plain C# too and prints with Console.WriteLine.

                **Try this:** change the health to 5, in both places. 50 / 90 rounds down to 0, and the `if` gives it one mark: `[#---------]`.
                """),
            new WorkedExample(
                "Rounding decides what the player sees",
                """
                using Emberfall.Rules;
                using Sharpen.Engine;

                new GameObject("Wolf").AddComponent<GaugeCompare>();
                Application.Run();

                public class GaugeCompare : MonoBehaviour
                {
                    void Start()
                    {
                        int[] readings = [0, 4, 45, 86, 90];
                        foreach (int health in readings)
                        {
                            int rounded = Mathf.RoundToInt(Mathf.Lerp(0f, 10f, Mathf.InverseLerp(0f, 90f, health)));
                            string nearest = "[" + new string('#', rounded) + new string('-', 10 - rounded) + "]";
                            Debug.Log($"{health,2}/90  nearest {nearest}  rules {Gauge.Draw(health, 90, 10)}");
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Gauge
                    {
                        public static string Draw(int value, int max, int width)
                        {
                            int clamped = Math.Clamp(value, 0, max);
                            int filled = clamped * width / max;
                            if (clamped > 0 && filled == 0)
                            {
                                filled = 1;
                            }

                            return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                 0/90  nearest [----------]  rules [----------]
                 4/90  nearest [----------]  rules [#---------]
                45/90  nearest [#####-----]  rules [#####-----]
                86/90  nearest [##########]  rules [#########-]
                90/90  nearest [##########]  rules [##########]
                ```

                The nearest column is lesson 6.3.7's remap: InverseLerp out of 0 to 90, Lerp into 0 to 10, rounded to the nearest. The rules column is Gauge.Draw. They agree at the ends and in the middle, and differ where it matters. A wolf with 4 health left shows an empty gauge in the nearest column: the player thinks it's dead and stops attacking. One with 86 shows full, though it's been hurt. `{health,2}` pads the numbers to two characters, so the columns line up.

                **Try this:** add 5 and 85 to the readings. 5 out of 90 is 0.56 of a mark, which the nearest rounds up to one; 85 is 9.44, which it rounds down to 9. Rounding to the nearest is only wrong near the ends.
                """),
            new WorkedExample(
                "A bite that drains",
                """
                using System.Collections;
                using Emberfall.Rules;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                DrainingGauge gauge = canvas.gameObject.AddComponent<DrainingGauge>();
                gauge.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class DrainingGauge : MonoBehaviour
                {
                    public TextMeshProUGUI? Label;
                    public int Max = 90;
                    public int Health = 60;

                    private int _shown;

                    void Start()
                    {
                        if (Label == null)
                        {
                            Debug.LogError($"{name} has no label. Link one.");
                            return;
                        }

                        _shown = Health;
                        Show();
                        Health -= 30;
                        StartCoroutine(Drain());
                    }

                    private IEnumerator Drain()
                    {
                        while (_shown > Health)
                        {
                            yield return null;
                            _shown = Mathf.Max(_shown - 10, Health);
                            Show();
                        }
                    }

                    private void Show()
                    {
                        if (Label != null)
                        {
                            Label.text = $"Ayla {Gauge.Draw(_shown, Max, 10)} {_shown}/{Max}";
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Gauge
                    {
                        public static string Draw(int value, int max, int width)
                        {
                            int clamped = Math.Clamp(value, 0, max);
                            int filled = clamped * width / max;
                            if (clamped > 0 && filled == 0)
                            {
                                filled = 1;
                            }

                            return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                        }
                    }
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                Ayla [######----] 60/90

                Ayla [#####-----] 50/90

                Ayla [####------] 40/90

                Ayla [###-------] 30/90
                ```

                Health is what the fight says, and `_shown` is what the screen shows. Start shows 60, then the wolf bites for 30 and Drain starts. Drain waits a frame first, so frame 1 is printed at 60. Each frame after that, the shown health steps 10 nearer, never past the real health, which `Mathf.Max` sees to. At 30 the loop ends, and with nothing left to run, so does the game. The numbers step down with the gauge, so they never disagree with it.

                **Try this:** change the 10 in Drain to 5. Six steps now, from 55 down to 30, and the marks go down a little more smoothly.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Gauge.Draw(35, 90, 10));
                """,
                "Using the lesson's Gauge, what does this print?",
                ["[###-------]", "[####------]", "[##########]", "[-------###]"],
                0,
                "350 / 90 is 3.89, and whole-number division rounds it down to 3. Rounding to the nearest would give 4."),
            new PredictQuestion(
                """
                Console.WriteLine(Gauge.Draw(1, 200, 10));
                """,
                "Using the lesson's Gauge, what does this print?",
                ["[#---------]", "[----------]", "[##########]", "[]"],
                0,
                "10 / 200 rounds down to 0, but anything above 0 gets one mark, so the gauge is only empty at 0."),
            new PredictQuestion(
                """
                Console.WriteLine(Gauge.Draw(120, 100, 10));
                """,
                "Using the lesson's Gauge, what does this print?",
                ["[##########]", "It stops with an ArgumentOutOfRangeException", "[############]", "[#---------]"],
                0,
                "The clamp turns 120 into 100 first, so the gauge is simply full. Without the clamp it would ask for -2 dashes and stop."),
            new PredictQuestion(
                """
                Console.WriteLine(GaugeLine.Of("Wolf", 10, 40));
                """,
                "Using the lesson's GaugeLine, what does this print?",
                ["<color=#FFA000>Wolf   [##--------] 10/40 Low</color>", "Wolf   [##--------] 10/40", "Wolf   [##--------] 10/40 Low", "<color=#FFA000>Wolf   [###-------] 10/40 Low</color>"],
                0,
                "10 × 4 is 40, which is not more than 40: exactly a quarter counts as low. Console.WriteLine prints the string as it is, tags and all; on a canvas the tags would colour it instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.7.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A wider gauge",
                Prompt = """
                    This is the lesson's first program. Make both gauges 20 characters wide, with the width kept in one `const int Width = 20;` above the two lines, so it prints:

                    ```text
                    Health [############--------] 54/90
                    Mana   [######--------------] 12/40
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Console.WriteLine($"Health {Gauge.Draw(54, 90, 10)} 54/90");
                    Console.WriteLine($"Mana   {Gauge.Draw(12, 40, 10)} 12/40");

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Health [############--------] 54/90\nMana   [######--------------] 12/40",
                MustContain = ["const int Width = 20;", "Gauge.Draw(54, 90, Width)", "Gauge.Draw(12, 40, Width)"],
                MustNotContain = ["############"],
                Hint = "Draw already takes the width. Declare the const at the top and pass Width instead of 10.",
                Solution = """
                    using Emberfall.Rules;

                    const int Width = 20;
                    Console.WriteLine($"Health {Gauge.Draw(54, 90, Width)} 54/90");
                    Console.WriteLine($"Mana   {Gauge.Draw(12, 40, Width)} 12/40");

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The wolf's gauge",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, write the lesson's `Gauge` with `Draw(int value, int max, int width)`. The grey wolf has 40 health. From an int array of 40, 25, 4 and 0, print its gauge, 8 wide, and its health out of 40:

                    ```text
                    Wolf [########] 40/40
                    Wolf [#####---] 25/40
                    Wolf [#-------] 4/40
                    Wolf [--------] 0/40
                    ```
                    """,
                ExpectedOutput = "Wolf [########] 40/40\nWolf [#####---] 25/40\nWolf [#-------] 4/40\nWolf [--------] 0/40",
                MustContain = ["namespace Emberfall.Rules", "Gauge.Draw(", "Math.Clamp("],
                MustNotContain = ["Sharpen.Engine", "[#-------]"],
                Hint = "Draw clamps, multiplies then divides, and gives one mark to anything above 0. A foreach over the array prints a line each.",
                Solution = """
                    using Emberfall.Rules;

                    int[] readings = [40, 25, 4, 0];
                    foreach (int health in readings)
                    {
                        Console.WriteLine($"Wolf {Gauge.Draw(health, 40, 8)} {health}/40");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A gauge on the screen",
                Prompt = """
                    Write a Sharpen Engine program with a canvas holding a text called `Mana`. Put a `ManaGauge` script on the canvas with a public `Label` link, `Mana = 20` and `MaxMana = 40`, and link the text in the set-up lines. Its Start shows the word Mana, the lesson's gauge, 10 wide, and the numbers. Use the lesson's Gauge rule and unit 5.9's AddChild helper. Printed, the canvas reads:

                    ```text
                    Mana [#####-----] 20/40
                    ```
                    """,
                ExpectedOutput = "Mana [#####-----] 20/40",
                MustContain = ["Gauge.Draw(", "TextMeshProUGUI", "Application.Run();"],
                MustNotContain = ["[#####-----]"],
                Hint = "The canvas and the text are set-up lines, as in unit 5.9. Start checks Label, then sets its text to an interpolated string with Gauge.Draw(Mana, MaxMana, 10) in it.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ManaGauge gauge = canvas.gameObject.AddComponent<ManaGauge>();
                    gauge.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Mana");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class ManaGauge : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;
                        public int Mana = 20;
                        public int MaxMana = 40;

                        void Start()
                        {
                            if (Label == null)
                            {
                                Debug.LogError($"{name} has no label. Link one.");
                                return;
                            }

                            Label.text = $"Mana {Gauge.Draw(Mana, MaxMana, 10)} {Mana}/{MaxMana}";
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.5.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Low, in words and in colour",
                Prompt = """
                    Write a plain program. In namespace Emberfall.Rules, put the lesson's `Gauge`; `Rich` with its `Colour` method from lesson 6.7.1; `TextColours` with its `Warning` colour, `#FFA000`, from lesson 6.7.2; and the lesson's `GaugeLine.Of(string name, int value, int max)`: the name padded to 6, a gauge 10 wide and the numbers, with ` Low` on the end and the whole line in the Warning colour at a quarter of max or less.

                    Print Ayla's line for 90, 23, 22 and 0 health out of 90, from an int array, with Console.WriteLine so the tags show:

                    ```text
                    Ayla   [##########] 90/90
                    Ayla   [##--------] 23/90
                    <color=#FFA000>Ayla   [##--------] 22/90 Low</color>
                    <color=#FFA000>Ayla   [----------] 0/90 Low</color>
                    ```
                    """,
                ExpectedOutput = "Ayla   [##########] 90/90\nAyla   [##--------] 23/90\n<color=#FFA000>Ayla   [##--------] 22/90 Low</color>\n<color=#FFA000>Ayla   [----------] 0/90 Low</color>",
                MustContain = ["GaugeLine.Of(", "TextColours.Warning", "Rich.Colour(", "Gauge.Draw("],
                MustNotContain = ["<color=#FFA000>Ayla", "Sharpen.Engine"],
                Hint = "A quarter or less is `value * 4 <= max`: 23 × 4 is 92, more than 90, so 23 isn't low, and 22 × 4 is 88, so it is. `{name,-6}` pads the name.",
                Solution = """
                    using Emberfall.Rules;

                    int[] readings = [90, 23, 22, 0];
                    foreach (int health in readings)
                    {
                        Console.WriteLine(GaugeLine.Of("Ayla", health, 90));
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public static class GaugeLine
                        {
                            public static string Of(string name, int value, int max)
                            {
                                string line = $"{name,-6} {Gauge.Draw(value, max, 10)} {value}/{max}";
                                return value * 4 <= max ? Rich.Colour(line + " Low", TextColours.Warning) : line;
                            }
                        }

                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Warning = "#FFA000";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: a gauge, tested",
                Prompt = """
                    Without looking back, write the lesson's `Gauge.Draw` in namespace Emberfall.Rules, and NUnit tests in a class `GaugeTests`:

                    1. `Draws_out_of_90(int health, string expected)`, with a [TestCase] for each row: 0 health draws `[----------]`, 1 draws `[#---------]`, 89 draws `[#########-]` and 90 draws `[##########]`, all 10 wide.
                    2. `Past_the_ends_is_clamped`: -5 out of 90 draws an empty gauge, and 120 a full one.

                    ```text
                    Passed: GaugeTests.Draws_out_of_90(0, "[----------]")
                    Passed: GaugeTests.Draws_out_of_90(1, "[#---------]")
                    Passed: GaugeTests.Draws_out_of_90(89, "[#########-]")
                    Passed: GaugeTests.Draws_out_of_90(90, "[##########]")
                    Passed: GaugeTests.Past_the_ends_is_clamped
                    ```
                    """,
                ExpectedOutput = """
                    Passed: GaugeTests.Draws_out_of_90(0, "[----------]")
                    Passed: GaugeTests.Draws_out_of_90(1, "[#---------]")
                    Passed: GaugeTests.Draws_out_of_90(89, "[#########-]")
                    Passed: GaugeTests.Draws_out_of_90(90, "[##########]")
                    Passed: GaugeTests.Past_the_ends_is_clamped
                    """,
                MustContain = ["using NUnit.Framework;", "[TestCase(89, \"[#########-]\")]", "Gauge.Draw(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "89 is the one that shows the rule: 890 / 90 rounds down to 9, so the gauge is full only at 90. The clamp test needs two Assert.That lines.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class GaugeTests
                    {
                        [TestCase(0, "[----------]")]
                        [TestCase(1, "[#---------]")]
                        [TestCase(89, "[#########-]")]
                        [TestCase(90, "[##########]")]
                        public void Draws_out_of_90(int health, string expected)
                        {
                            Assert.That(Gauge.Draw(health, 90, 10), Is.EqualTo(expected));
                        }

                        [Test]
                        public void Past_the_ends_is_clamped()
                        {
                            Assert.That(Gauge.Draw(-5, 90, 10), Is.EqualTo("[----------]"));
                            Assert.That(Gauge.Draw(120, 90, 10), Is.EqualTo("[##########]"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A potion that fills the gauge",
                Prompt = """
                    Ayla is down to 18 health, and the screen shows her gauge with Low, but the Drink a potion button does nothing. In Start, wire DrinkButton to a new `Drink` method that heals her by `Heals`, capped at MaxHealth with `Mathf.Min`, and shows the gauge again. The playtest clicks three times:

                    ```text
                    Ayla   [##--------] 18/90 Low
                    [1] Drink a potion

                    Ayla   [#####-----] 48/90
                    [1] Drink a potion

                    Ayla   [########--] 78/90
                    [1] Drink a potion

                    Ayla   [##########] 90/90
                    [1] Drink a potion
                    ```

                    On a canvas the Low line is orange, and the tags don't show.
                    """,
                StarterCode = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    PotionGauge potion = canvas.gameObject.AddComponent<PotionGauge>();
                    potion.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Button drink = AddButton(canvas.transform, "Drink a potion");
                    potion.DrinkButton = drink;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [drink, drink, drink];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class PotionGauge : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;
                        public Button? DrinkButton;
                        public int Health = 18;
                        public int MaxHealth = 90;
                        public int Heals = 30;

                        void Start()
                        {
                            if (Label == null || DrinkButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the health text and the Drink button.");
                                return;
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = GaugeLine.Of("Ayla", Health, MaxHealth);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public static class GaugeLine
                        {
                            public static string Of(string name, int value, int max)
                            {
                                string line = $"{name,-6} {Gauge.Draw(value, max, 10)} {value}/{max}";
                                return value * 4 <= max ? Rich.Colour(line + " Low", TextColours.Warning) : line;
                            }
                        }

                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Warning = "#FFA000";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla   [##--------] 18/90 Low
                    [1] Drink a potion

                    Ayla   [#####-----] 48/90
                    [1] Drink a potion

                    Ayla   [########--] 78/90
                    [1] Drink a potion

                    Ayla   [##########] 90/90
                    [1] Drink a potion
                    """,
                MustContain = ["DrinkButton.onClick.AddListener(", "Mathf.Min("],
                MustNotContain = ["78"],
                Hint = "Add the listener after the link check in Start. Drink sets Health to Mathf.Min(Health + Heals, MaxHealth), then calls Show.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    PotionGauge potion = canvas.gameObject.AddComponent<PotionGauge>();
                    potion.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Button drink = AddButton(canvas.transform, "Drink a potion");
                    potion.DrinkButton = drink;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [drink, drink, drink];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class PotionGauge : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;
                        public Button? DrinkButton;
                        public int Health = 18;
                        public int MaxHealth = 90;
                        public int Heals = 30;

                        void Start()
                        {
                            if (Label == null || DrinkButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the health text and the Drink button.");
                                return;
                            }

                            DrinkButton.onClick.AddListener(Drink);
                            Show();
                        }

                        private void Drink()
                        {
                            Health = Mathf.Min(Health + Heals, MaxHealth);
                            Show();
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = GaugeLine.Of("Ayla", Health, MaxHealth);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public static class GaugeLine
                        {
                            public static string Of(string name, int value, int max)
                            {
                                string line = $"{name,-6} {Gauge.Draw(value, max, 10)} {value}/{max}";
                                return value * 4 <= max ? Rich.Colour(line + " Low", TextColours.Warning) : line;
                            }
                        }

                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Warning = "#FFA000";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Down with a bite, up with a potion",
                Prompt = """
                    This is the lesson's draining gauge. Make the gauge slide both ways. Replace Drain with `Slide()`, which steps `_shown` 10 a frame towards Health, down with `Mathf.Max` or up with `Mathf.Min`, until they're equal. Make Start a coroutine: after the bite, `yield return StartCoroutine(Slide());`, wait one second, then a potion heals 20 and it slides again:

                    ```text
                    Ayla [######----] 60/90

                    Ayla [#####-----] 50/90

                    Ayla [####------] 40/90

                    Ayla [###-------] 30/90

                    Ayla [####------] 40/90

                    Ayla [#####-----] 50/90
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DrainingGauge gauge = canvas.gameObject.AddComponent<DrainingGauge>();
                    gauge.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class DrainingGauge : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;
                        public int Max = 90;
                        public int Health = 60;

                        private int _shown;

                        void Start()
                        {
                            if (Label == null)
                            {
                                Debug.LogError($"{name} has no label. Link one.");
                                return;
                            }

                            _shown = Health;
                            Show();
                            Health -= 30;
                            StartCoroutine(Drain());
                        }

                        private IEnumerator Drain()
                        {
                            while (_shown > Health)
                            {
                                yield return null;
                                _shown = Mathf.Max(_shown - 10, Health);
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = $"Ayla {Gauge.Draw(_shown, Max, 10)} {_shown}/{Max}";
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla [######----] 60/90

                    Ayla [#####-----] 50/90

                    Ayla [####------] 40/90

                    Ayla [###-------] 30/90

                    Ayla [####------] 40/90

                    Ayla [#####-----] 50/90
                    """,
                MustContain = ["StartCoroutine(Slide())", "new WaitForSeconds(1f)", "Mathf.Min(", "IEnumerator Start()"],
                MustNotContain = ["Drain("],
                Hint = "Slide loops while `_shown != Health`. Inside, a ?: picks Mathf.Max(_shown - 10, Health) when _shown is above Health, and Mathf.Min(_shown + 10, Health) when it's below. Start ends with `Health += 20;` and a second slide.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DrainingGauge gauge = canvas.gameObject.AddComponent<DrainingGauge>();
                    gauge.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class DrainingGauge : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;
                        public int Max = 90;
                        public int Health = 60;

                        private int _shown;

                        IEnumerator Start()
                        {
                            if (Label == null)
                            {
                                Debug.LogError($"{name} has no label. Link one.");
                                yield break;
                            }

                            _shown = Health;
                            Show();
                            Health -= 30;
                            yield return StartCoroutine(Slide());
                            yield return new WaitForSeconds(1f);
                            Health += 20;
                            yield return StartCoroutine(Slide());
                        }

                        private IEnumerator Slide()
                        {
                            while (_shown != Health)
                            {
                                yield return null;
                                _shown = _shown > Health ? Mathf.Max(_shown - 10, Health) : Mathf.Min(_shown + 10, Health);
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = $"Ayla {Gauge.Draw(_shown, Max, 10)} {_shown}/{Max}";
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Resting at camp",
                Prompt = """
                    Write Ayla's camp: three gauges and a Rest button.

                    1. In namespace Emberfall.Rules, put the lesson's Gauge and GaugeLine, Rich's Colour and TextColours' Warning, and a class `Camp` with `MaxHealth` 90, `MaxMana` 40 and `MaxFire` 50 as consts, and Health, Mana and Fire properties with private setters, starting at 30, 5 and 50. `CanRest` is true while there's fire. `Rest()` does nothing without fire; otherwise it heals 20 and restores 10 mana, capped at their maximums, and burns 25 fire, never below 0. `Lines()` gives back a List<string> of three GaugeLine lines, called Health, Mana and Fire.
                    2. A canvas holds a `Gauges` text, a `Rest` button and a `CampScreen` script with public links to both. Its Start wires the button and shows the camp; Show joins the lines with "\n" and makes Rest interactable only while the camp can rest.
                    3. The playtest from this unit clicks by label, a frame apart, and says when a button is greyed out. It clicks Rest three times.

                    ```text
                    Health [###-------] 30/90
                    Mana   [#---------] 5/40 Low
                    Fire   [##########] 50/50
                    [1] Rest

                    Health [#####-----] 50/90
                    Mana   [###-------] 15/40
                    Fire   [#####-----] 25/50
                    [1] Rest

                    Health [#######---] 70/90
                    Mana   [######----] 25/40
                    Fire   [----------] 0/50 Low
                    [-] Rest
                    Rest is greyed out.
                    ```
                    """,
                ExpectedOutput = """
                    Health [###-------] 30/90
                    Mana   [#---------] 5/40 Low
                    Fire   [##########] 50/50
                    [1] Rest

                    Health [#####-----] 50/90
                    Mana   [###-------] 15/40
                    Fire   [#####-----] 25/50
                    [1] Rest

                    Health [#######---] 70/90
                    Mana   [######----] 25/40
                    Fire   [----------] 0/50 Low
                    [-] Rest
                    Rest is greyed out.
                    """,
                MustContain = ["class Camp", "GaugeLine.Of(", ".interactable = ", "Math.Min(", "Math.Max("],
                MustNotContain = ["[#####-----]"],
                Hint = "Keep the numbers in Camp and the drawing in GaugeLine; CampScreen only passes the click in and puts string.Join(\"\\n\", _camp.Lines()) on the screen. The third click finds Rest greyed out, so the playtest logs it and nothing changes.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    CampScreen camp = canvas.gameObject.AddComponent<CampScreen>();
                    camp.Gauges = AddChild<TextMeshProUGUI>(canvas.transform, "Gauges");
                    camp.RestButton = AddButton(canvas.transform, "Rest");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Rest", "Rest", "Rest"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class CampScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? Gauges;
                        public Button? RestButton;

                        private readonly Camp _camp = new Camp();

                        void Start()
                        {
                            if (Gauges == null || RestButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges text and the Rest button.");
                                return;
                            }

                            RestButton.onClick.AddListener(Rest);
                            Show();
                        }

                        private void Rest()
                        {
                            _camp.Rest();
                            Show();
                        }

                        private void Show()
                        {
                            if (Gauges == null || RestButton == null)
                            {
                                return;
                            }

                            Gauges.text = string.Join("\n", _camp.Lines());
                            RestButton.interactable = _camp.CanRest;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Camp
                        {
                            public const int MaxHealth = 90;
                            public const int MaxMana = 40;
                            public const int MaxFire = 50;

                            public int Health { get; private set; } = 30;

                            public int Mana { get; private set; } = 5;

                            public int Fire { get; private set; } = MaxFire;

                            public bool CanRest => Fire > 0;

                            public void Rest()
                            {
                                if (!CanRest)
                                {
                                    return;
                                }

                                Health = Math.Min(Health + 20, MaxHealth);
                                Mana = Math.Min(Mana + 10, MaxMana);
                                Fire = Math.Max(Fire - 25, 0);
                            }

                            public List<string> Lines()
                            {
                                return new List<string>
                                {
                                    GaugeLine.Of("Health", Health, MaxHealth),
                                    GaugeLine.Of("Mana", Mana, MaxMana),
                                    GaugeLine.Of("Fire", Fire, MaxFire),
                                };
                            }
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public static class GaugeLine
                        {
                            public static string Of(string name, int value, int max)
                            {
                                string line = $"{name,-6} {Gauge.Draw(value, max, 10)} {value}/{max}";
                                return value * 4 <= max ? Rich.Colour(line + " Low", TextColours.Warning) : line;
                            }
                        }

                        public static class Rich
                        {
                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Warning = "#FFA000";
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.7.5.pc1",
                Title = "A gauge that a button drains",
                Steps = """
                    1. Open Practice and the Text scene. Click Assets/Scripts/Rules, choose Assets > Create > Scripting > MonoBehaviour Script, and name it Gauge. Replace everything in it with the first file below. Make another called GaugeLine, with the second file. GaugeLine uses lesson 6.7.1's Rich and lesson 6.7.2's TextColours, which are in the same folder.
                    2. Click Assets/Scripts/Game, make a MonoBehaviour Script called GaugeBoard, and replace everything in it with the third file. It wraps the line in `<mspace=0.6em>`, so # and - take the same room. Save all three, switch to Unity, and check the Console window has no red errors.
                    3. Choose GameObject > UI (Canvas) > Text - TextMeshPro, rename it Gauges, and set its Width to 800. Choose GameObject > UI (Canvas) > Button - TextMeshPro, rename it Bite, change its Text (TMP) child to say Bite, and set its Pos Y to -100.
                    4. Click Canvas, add the GaugeBoard script, and drag Gauges and Bite onto its Gauges and Bite Button boxes. Save the scene.
                    5. Press Play. Click Bite eight times, watching the gauge after each click, then stop.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    ```

                    ```
                    namespace Emberfall.Rules
                    {
                        public static class GaugeLine
                        {
                            public static string Of(string name, int value, int max)
                            {
                                string line = $"{name,-6} {Gauge.Draw(value, max, 10)} {value}/{max}";
                                return value * 4 <= max ? Rich.Colour(line + " Low", TextColours.Warning) : line;
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class GaugeBoard : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _gauges;
                        [SerializeField] private Button _biteButton;
                        [SerializeField] private int _max = 90;
                        [SerializeField] private int _bite = 12;

                        private int _health;

                        void Start()
                        {
                            if (_gauges == null || _biteButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges text and the Bite button.");
                                return;
                            }

                            _health = _max;
                            _biteButton.onClick.AddListener(Bite);
                            Show();
                        }

                        private void Bite()
                        {
                            _health = Mathf.Max(_health - _bite, 0);
                            Show();
                        }

                        private void Show()
                        {
                            _gauges.text = $"<mspace=0.6em>{GaugeLine.Of("Ayla", _health, _max)}</mspace>";
                            _biteButton.interactable = _health > 0;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Game view starts with `Ayla   [##########] 90/90`, every # and - the same width. Each click takes 12: 78 shows `[########--]`, 66 `[#######---]`, 54 `[######----]`, 42 `[####------]` and 30 `[###-------]`. At 18 the gauge is `[##--------]` and the whole line turns orange and ends with Low. At 6, one # is left, still Low. At 0 the gauge is empty, and Bite greys out. The gauge stays the same length all the way down.
                    """,
                Troubleshooting = """
                    - `The name 'TextColours' does not exist in the current context`, or the same for Rich: that lesson's class isn't in Assets/Scripts/Rules. Make a MonoBehaviour Script there with its name, and give it the class from lesson 6.7.2 or 6.7.1.
                    - The gauge gets longer and shorter as it drains: the `<mspace=0.6em>` around the line is missing from Show.
                    - The tags show as words, such as `<color=#FFA000>`: Rich Text is unticked in the text's Extra Settings. Tick it.
                    - Clicking does nothing: Bite isn't dragged onto the script's Bite Button box. The Console window names the missing link when you press Play.
                    - Another lesson's text sits on top of the gauge: click it in the Hierarchy and untick the box beside its name at the top of the Inspector, to switch it off.
                    """,
            },
            new PcTask
            {
                Id = "6.7.5.pc2",
                Title = "The gauge, tested in Unity",
                Steps = """
                    1. Open the Test Runner (Window > General > Test Runner).
                    2. Click Assets/Scripts/Tests, make a C# Test Script called GaugeTests, and replace everything in it with the file below: exercise 5's tests.
                    3. Save, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class GaugeTests
                    {
                        [TestCase(0, "[----------]")]
                        [TestCase(1, "[#---------]")]
                        [TestCase(89, "[#########-]")]
                        [TestCase(90, "[##########]")]
                        public void Draws_out_of_90(int health, string expected)
                        {
                            Assert.That(Gauge.Draw(health, 90, 10), Is.EqualTo(expected));
                        }

                        [Test]
                        public void Past_the_ends_is_clamped()
                        {
                            Assert.That(Gauge.Draw(-5, 90, 10), Is.EqualTo("[----------]"));
                            Assert.That(Gauge.Draw(120, 90, 10), Is.EqualTo("[##########]"));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists GaugeTests under Emberfall.Tests, with Draws_out_of_90's four cases and Past_the_ends_is_clamped. Run All turns them all green, with the earlier tests.
                    """,
                Troubleshooting = """
                    - `The name 'Gauge' does not exist in the current context`: Gauge.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - GaugeTests doesn't appear: it isn't in Assets/Scripts/Tests.
                    - Draws_out_of_90(89, ...) fails with `[##########]`: Draw rounds to the nearest. Check it multiplies, divides with whole numbers, and doesn't use Math.Round.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.7.5.d1",
                Prompt = """
                    Every gauge here shows one mark, unless it's full. Ayla's 54 health out of 90 should be six marks. Fix Draw so the program prints:

                    ```text
                    Ayla [######----] 54/90
                    Wolf [#---------] 3/40
                    Bram [##########] 80/80
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    Console.WriteLine($"Ayla {Gauge.Draw(54, 90, 10)} 54/90");
                    Console.WriteLine($"Wolf {Gauge.Draw(3, 40, 10)} 3/40");
                    Console.WriteLine($"Bram {Gauge.Draw(80, 80, 10)} 80/80");

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped / max * width;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla [######----] 54/90\nWolf [#---------] 3/40\nBram [##########] 80/80",
                Hint = "Work out 54 / 90 in whole numbers. What happens to it if you multiply by 10 before dividing instead?",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"Ayla {Gauge.Draw(54, 90, 10)} 54/90");
                    Console.WriteLine($"Wolf {Gauge.Draw(3, 40, 10)} 3/40");
                    Console.WriteLine($"Bram {Gauge.Draw(80, 80, 10)} 80/80");

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.7.5.d2",
                Prompt = """
                    Two potions take Ayla to 120 out of 100 for a moment, and the second line never comes: the program stops with an ArgumentOutOfRangeException. Health may run over for a moment, but a gauge can't. Fix Draw, not the loop, so it prints:

                    ```text
                    Ayla drinks a potion. [#########-]
                    Ayla drinks a potion. [##########]
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    int health = 60;
                    int[] potions = [30, 30];
                    foreach (int heal in potions)
                    {
                        health += heal;
                        Console.WriteLine($"Ayla drinks a potion. {Gauge.Draw(health, 100, 10)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int filled = value * width / max;
                                if (value > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla drinks a potion. [#########-]\nAyla drinks a potion. [##########]",
                Hint = "120 × 10 / 100 is 12 marks, and then 10 - 12 dashes. What should happen to a value above max before the marks are worked out?",
                Solution = """
                    using Emberfall.Rules;

                    int health = 60;
                    int[] potions = [30, 30];
                    foreach (int heal in potions)
                    {
                        health += heal;
                        Console.WriteLine($"Ayla drinks a potion. {Gauge.Draw(health, 100, 10)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a gauge?",
                null,
                ["A bar drawn with characters that shows how full something is, such as health", "A number that says how much damage a blow did", "A coloured word in the log", "A button that heals"],
                0,
                "`[######----]` is a gauge: six tenths full. The numbers usually go beside it."),
            new QuizQuestion(
                "What does Gauge.Draw(45, 90, 10) give?",
                null,
                ["[#####-----]", "[####------]", "[#####]", "[-----#####]"],
                0,
                "450 / 90 is exactly 5 marks, and the other 5 characters are dashes."),
            new QuizQuestion(
                "Why does Draw multiply by the width before dividing by max?",
                null,
                ["In whole numbers, dividing first gives 0 for anything below max", "Multiplying is faster", "So the gauge rounds up", "It makes no difference"],
                0,
                "54 / 90 is 0 in whole numbers, and 0 × 10 is still 0. 54 × 10 / 90 is 6."),
            new QuizQuestion(
                "Why does a gauge with anything left keep at least one mark?",
                null,
                ["An empty gauge reads as dead, so it should only be empty at 0", "So every gauge is the same length", "Because whole-number division rounds up", "So the numbers can be left out"],
                0,
                "3 health out of 40 rounds down to 0 marks. One mark says the wolf still stands, which is true."),
            new QuizQuestion(
                "Why does a low line end with the word Low as well as turning orange?",
                null,
                ["So a player who can't tell the colours apart still gets the warning", "Because Sharpen can't show orange", "Because TextMeshPro needs a word inside a color tag", "To make the line longer"],
                0,
                "Lesson 6.7.2's rule: colour never carries meaning alone. The word is there for everyone."),
            new QuizQuestion(
                "In Unity, why wrap a gauge in `<mspace=0.6em>`?",
                null,
                ["TextMeshPro's usual fonts aren't monospaced, so # and - differ in width and the gauge would change length", "To make the gauge orange", "Because Unity can't show #", "So the gauge wraps onto two lines"],
                0,
                "With every character the same width, a gauge of 10 is always the same length, full or empty."),
        ],
        RecapCards =
        [
            new RecapCard("6.7.5.c1", "How does Gauge.Draw work out how many marks to draw?", "It clamps the value from 0 to max, then works out value × width / max, multiplying first; whole-number division rounds down."),
            new RecapCard("6.7.5.c2", "How does a gauge stay honest at its ends?", "Rounding down makes it full only at max, and one mark for anything above 0 makes it empty only at 0."),
            new RecapCard("6.7.5.c3", "What goes beside a gauge, and why?", "The numbers, because each mark is a rough step; and Low in words when it's a quarter or less, never colour alone."),
            new RecapCard("6.7.5.c4", "How do you make a gauge drain smoothly?", "A coroutine moves the shown value towards the real one a step a frame, with yield return null, so it counts frames."),
        ],
    };

    private static LessonContent PacingTextForDrama() => new()
    {
        LessonId = "6.7.6",
        Concept = """
            **Pacing** is how quickly text appears and how long it pauses, to give a moment time to land. A line, a beat of silence, then the next: the reader waits with the story.

            **Why you'd want it.** The wolf circles, stops, and leaps. Printed all at once, the three lines are skimmed in a second, and the leap lands on nothing. Told a line at a time, with a longer pause before the leap, it's a moment. But a player who has read it before, or is in a hurry, must never be held hostage: Emberfall respects the reader's time, so every paced passage can be skipped.

            Think of a storyteller by the fire. They slow down before the twist and let the silence work. And when a listener says "yes, yes, the wolf leaps", a good storyteller gets on with it.

            **The smallest program:**

            ```
            using System.Collections;
            using Sharpen.Engine;

            new GameObject("Teller").AddComponent<Teller>();
            Application.Run();

            public class Teller : MonoBehaviour
            {
                private readonly string[] _lines = ["The wolf circles.", "It stops...", "It leaps!"];

                IEnumerator Start()
                {
                    foreach (string line in _lines)
                    {
                        Debug.Log($"{Time.time:F1}s: {line}");
                        float pause = line.EndsWith("...") ? 2f : 1f;
                        yield return new WaitForSeconds(pause);
                    }
                }
            }
            ```

            ```text
            0.0s: The wolf circles.
            1.0s: It stops...
            3.0s: It leaps!
            ```

            **Piece by piece:**

            - Start is a coroutine (lesson 5.8.1), so it can wait between lines.
            - Each line is logged with `Time.time`, the game time in seconds, to one decimal place, so you can see the pauses.
            - The pause depends on the line: two seconds after one that trails off with `...`, one second after the rest. That's the beat before the leap.
            - `new WaitForSeconds(pause)` waits that long in game time (lesson 5.8.2) before the next line.

            **Pauses as a rule.** How long to pause is a decision about the story, not the screen, so it goes in the rules, where a test can check it:

            ```
            public static class Pacing
            {
                public static float PauseAfter(string line)
                {
                    if (line.EndsWith("..."))
                    {
                        return 2f;
                    }

                    return line.EndsWith("!") ? 1.5f : 1f;
                }
            }
            ```

            A line that trails off gets two seconds of suspense; a shout gets a second and a half to ring; anything else, one.

            **On a screen.** A TextMeshPro text shows the lines told so far, `string.Join("\n", _lines.Take(_shown))`, set again each time one more is shown.

            **Skipping ahead.** StartCoroutine gives back the Coroutine; keep it in a field. A Skip button stops it with StopCoroutine (lesson 5.8.3) and shows every line at once:

            ```
            private void Skip()
            {
                if (_telling != null)
                {
                    StopCoroutine(_telling);
                }

                _shown = _lines.Length;
                Show();
            }
            ```

            Show greys Skip out once every line is shown, so it never offers what it can't do.

            **Typewriting and tags.** Lesson 5.8.6's typewriter shows `Substring(0, count)`. On text with rich text in it, that cuts a tag in half: ten letters of `The wolf <color=red>bites</color>.` are `The wolf <`, and the `<` shows as a letter. On your phone, pace by whole lines or whole words, so every step has its tags whole. In Unity, set the whole text once and raise TextMeshPro's `maxVisibleCharacters`, which counts only the characters that show; the second PC task does that.

            **On your phone and in Unity.** Game time passes a thirtieth of a second a frame. In a check, frames run without waiting, so the pauses take no real time and the same lines come on the same frames every run. On the Run screen and in Unity, they're real seconds.

            **The rules:**

            1. Tell paced text with a coroutine: show a line, wait, show the next.
            2. Keep how long to pause in the rules, decided by the line.
            3. Pause longer before what matters, and never so long that waiting is a chore.
            4. Keep the Coroutine StartCoroutine gives back, so Skip can stop it; then Skip shows everything itself.
            5. Never cut a tag: pace whole lines or words on your phone, and use maxVisibleCharacters in Unity.

            **Common mistakes:**

            - `StopCoroutine(Tell())`. That makes a new enumerator, one that never ran, and stops nothing. Stop the Coroutine you kept.
            - A Skip that shows everything but leaves the telling running. When the old coroutine's wait ends, it shows its next step, and lines vanish again.
            - Skip left lit after the last line, offering to skip what's already shown.
            - Long pauses everywhere. If every line waits two seconds, players learn to press Skip at once, and the one pause that mattered is lost.
            - A typewriter on tagged text with Substring: half a tag shows as letters.
            """,
        UnderTheHood = """
            **Waits end on frames.** WaitForSeconds ends on the first frame whose time has reached it. At 30 frames a second, a one-second wait started on frame 1 ends on frame 31, and a two-second wait started there ends on frame 91. A pause can't be shorter than a frame, so a typewriter can't show more than one letter a frame.

            **Game time.** WaitForSeconds counts game time, which Time.timeScale scales (lesson 6.1.5). Pausing the game pauses the story too, which is usually right: nobody wants the boss's speech to go on behind the pause menu. A line that should keep coming while paused would wait with WaitForSecondsRealtime.

            **What StopCoroutine does.** A stopped coroutine never runs again: its wait is forgotten, and nothing after the yield happens. That's why Skip does the coroutine's work itself, showing the rest, rather than hoping the coroutine will.

            **Reading speed.** Players read at different speeds. A setting that multiplies every pause belongs with the reading settings of unit 13.3. Because the pauses all come from one rule, it'll be one change in one place.

            **Why maxVisibleCharacters is the Unity way.** TextMeshPro reads the tags once and works out where every character goes, then draws only the first so many that show. The text itself never changes, so a tag is never cut, and the line doesn't shift about as it grows.
            """,
        Examples =
        [
            new WorkedExample(
                "Lines with beats",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Teller").AddComponent<Teller>();
                Application.Run();

                public class Teller : MonoBehaviour
                {
                    private readonly string[] _lines = ["The wolf circles.", "It stops...", "It leaps!"];

                    IEnumerator Start()
                    {
                        foreach (string line in _lines)
                        {
                            Debug.Log($"{Time.time:F1}s: {line}");
                            float pause = line.EndsWith("...") ? 2f : 1f;
                            yield return new WaitForSeconds(pause);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: The wolf circles.
                1.0s: It stops...
                3.0s: It leaps!
                ```

                The first line comes on frame 1, at 0 seconds. The wait after it is one second, so the second line comes on frame 31. That line trails off, so the wait after it is two seconds: the leap comes at 3.0, on frame 91. After the last line there's one more wait, and then the coroutine ends, and with it the game.

                **Try this:** change `It stops...` to `It stops.`. The leap comes at 2.0 instead, and the moment goes flat.
                """),
            new WorkedExample(
                "Pauses as a rule",
                """
                using System.Collections;
                using Emberfall.Rules;
                using Sharpen.Engine;

                new GameObject("Teller").AddComponent<Teller>();
                Application.Run();

                public class Teller : MonoBehaviour
                {
                    private readonly string[] _lines = ["The cellar door creaks open.", "Something breathes in the dark...", "Two eyes open!", "The grey wolf leaps."];

                    IEnumerator Start()
                    {
                        foreach (string line in _lines)
                        {
                            Debug.Log($"{Time.time:F1}s: {line}");
                            yield return new WaitForSeconds(Pacing.PauseAfter(line));
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Pacing
                    {
                        public static float PauseAfter(string line)
                        {
                            if (line.EndsWith("..."))
                            {
                                return 2f;
                            }

                            return line.EndsWith("!") ? 1.5f : 1f;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: The cellar door creaks open.
                1.0s: Something breathes in the dark...
                3.0s: Two eyes open!
                4.5s: The grey wolf leaps.
                ```

                The script no longer decides the pauses: it asks Pacing, a rule in plain C#. The door is plain, one second. The breathing trails off, two. The eyes are a shout, a second and a half. PauseAfter checks for `...` before `!`, and both before the plain beat, so each line gets the most specific pause that fits it.

                **Try this:** add `if (line.EndsWith("?")) { return 1.5f; }` to PauseAfter, and change the third line to `Two eyes open?`. A question rings for as long as a shout.
                """),
            new WorkedExample(
                "Skip ahead",
                """
                using System.Collections;
                using Emberfall.Rules;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Teller teller = canvas.gameObject.AddComponent<Teller>();
                teller.Story = AddChild<TextMeshProUGUI>(canvas.transform, "Story");
                Button skip = AddButton(canvas.transform, "Skip");
                teller.SkipButton = skip;
                Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                playtest.Skip = skip;
                playtest.After = 1.5f;
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                Button AddButton(Transform parent, string label)
                {
                    Button button = AddChild<Button>(parent, label);
                    AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                    return button;
                }

                public class Teller : MonoBehaviour
                {
                    public TextMeshProUGUI? Story;
                    public Button? SkipButton;

                    private readonly string[] _lines = ["The cellar door creaks open.", "Something breathes in the dark...", "Two eyes open!", "The grey wolf leaps."];
                    private int _shown;
                    private Coroutine? _telling;

                    void Start()
                    {
                        if (Story == null || SkipButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link the story text and the Skip button.");
                            return;
                        }

                        SkipButton.onClick.AddListener(Skip);
                        _telling = StartCoroutine(Tell());
                    }

                    private IEnumerator Tell()
                    {
                        while (_shown < _lines.Length)
                        {
                            _shown++;
                            Show();
                            yield return new WaitForSeconds(Pacing.PauseAfter(_lines[_shown - 1]));
                        }
                    }

                    private void Skip()
                    {
                        if (_telling != null)
                        {
                            StopCoroutine(_telling);
                        }

                        _shown = _lines.Length;
                        Show();
                    }

                    private void Show()
                    {
                        if (Story == null || SkipButton == null)
                        {
                            return;
                        }

                        Story.text = string.Join("\n", _lines.Take(_shown));
                        SkipButton.interactable = _shown < _lines.Length;
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button? Skip;
                    public float After = 1.5f;

                    IEnumerator Start()
                    {
                        yield return new WaitForSeconds(After);
                        if (Skip != null && Skip.interactable)
                        {
                            Skip.onClick.Invoke();
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Pacing
                    {
                        public static float PauseAfter(string line)
                        {
                            if (line.EndsWith("..."))
                            {
                                return 2f;
                            }

                            return line.EndsWith("!") ? 1.5f : 1f;
                        }
                    }
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                The cellar door creaks open.
                [1] Skip

                The cellar door creaks open.
                Something breathes in the dark...
                [1] Skip

                The cellar door creaks open.
                Something breathes in the dark...
                Two eyes open!
                The grey wolf leaps.
                [-] Skip
                ```

                Start keeps the Coroutine that StartCoroutine gives back. The first line shows on frame 1 and the second at one second, on frame 31; the third would come at three seconds. The playtest clicks Skip at a second and a half, on frame 46, as an impatient player would. Skip stops the telling, shows all four lines, and Show greys Skip out. The telling's wait is forgotten, so nothing more happens, and with nothing left to run, the game ends.

                **Try this:** set `playtest.After = 10f;`. The playtest waits past the end, finds Skip greyed out, and doesn't click: the story plays out in full, with a print for each line.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] lines = ["Halt!", "Who goes there...", "A friend."];
                float time = 0f;
                foreach (string line in lines)
                {
                    Console.WriteLine($"{time}s: {line}");
                    time += Pacing.PauseAfter(line);
                }
                """,
                "Using the lesson's Pacing, at what times does this say the three lines come?",
                ["0s, 1.5s and 3.5s", "0s, 1s and 2s", "0s, 1.5s and 2.5s", "0s, 2s and 3.5s"],
                0,
                "A shout is followed by 1.5 seconds, and a line that trails off by 2, so the third line comes at 1.5 + 2 = 3.5."),
            new PredictQuestion(
                """
                string line = "The wolf <color=red>bites</color>.";
                Shown.text = line.Substring(0, 10);
                """,
                "What does the text show?",
                ["The wolf <", "The wolf b", "The wolf ", "The wolf <color=red>"],
                0,
                "The tenth character is the < that starts the tag. Half a tag isn't a tag, so TextMeshPro shows it as a letter, and so does your phone."),
            new PredictQuestion(
                """
                private void Skip()
                {
                    StopCoroutine(Tell());
                    _shown = _lines.Length;
                    Show();
                }
                """,
                "Start began the telling with StartCoroutine(Tell()). Which coroutine does this StopCoroutine stop?",
                ["None: Tell() makes a new enumerator that never started", "The telling that Start began", "Every coroutine on the script", "It doesn't compile"],
                0,
                "Each call to Tell() makes a new enumerator. The one telling the story is a different one, so it keeps running. Keep the Coroutine StartCoroutine gives back, and stop that."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.7.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A shout rings longer",
                Prompt = """
                    This is the lesson's smallest program, with a fourth line. Make the pause after a line ending in `!` a second and a half, with `EndsWith("!")` and `1.5f`, keeping two seconds after `...` and one after anything else, so it logs:

                    ```text
                    0.0s: The wolf circles.
                    1.0s: It stops...
                    3.0s: It leaps!
                    4.5s: Ayla raises her shield.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Teller").AddComponent<Teller>();
                    Application.Run();

                    public class Teller : MonoBehaviour
                    {
                        private readonly string[] _lines = ["The wolf circles.", "It stops...", "It leaps!", "Ayla raises her shield."];

                        IEnumerator Start()
                        {
                            foreach (string line in _lines)
                            {
                                Debug.Log($"{Time.time:F1}s: {line}");
                                float pause = line.EndsWith("...") ? 2f : 1f;
                                yield return new WaitForSeconds(pause);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: The wolf circles.\n1.0s: It stops...\n3.0s: It leaps!\n4.5s: Ayla raises her shield.",
                MustContain = ["EndsWith(\"!\")", "1.5f"],
                MustNotContain = ["4.5s"],
                Hint = "A ?: can hold another ?: in its last part: `... ? 2f : line.EndsWith(\"!\") ? 1.5f : 1f`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Teller").AddComponent<Teller>();
                    Application.Run();

                    public class Teller : MonoBehaviour
                    {
                        private readonly string[] _lines = ["The wolf circles.", "It stops...", "It leaps!", "Ayla raises her shield."];

                        IEnumerator Start()
                        {
                            foreach (string line in _lines)
                            {
                                Debug.Log($"{Time.time:F1}s: {line}");
                                float pause = line.EndsWith("...") ? 2f : line.EndsWith("!") ? 1.5f : 1f;
                                yield return new WaitForSeconds(pause);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Pauses in the rules",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, write the lesson's `Pacing` with `PauseAfter(string line)`: 2 seconds after a line ending in `...`, 1.5 after one ending in `!`, and 1 after anything else. From a string array, print each line and its pause:

                    ```text
                    The gate is shut. 1s
                    Someone knocks... 2s
                    Open up! 1.5s
                    ```
                    """,
                ExpectedOutput = "The gate is shut. 1s\nSomeone knocks... 2s\nOpen up! 1.5s",
                MustContain = ["namespace Emberfall.Rules", "Pacing.PauseAfter(", "EndsWith(\"...\")"],
                MustNotContain = ["Sharpen.Engine", "1.5s"],
                Hint = "Check for `...` first, then `!`. Printing a float such as 1.5f with `{...}` writes 1.5, and 2f writes 2.",
                Solution = """
                    using Emberfall.Rules;

                    string[] lines = ["The gate is shut.", "Someone knocks...", "Open up!"];
                    foreach (string line in lines)
                    {
                        Console.WriteLine($"{line} {Pacing.PauseAfter(line)}s");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A story on the screen, a line a second",
                Prompt = """
                    Write a Sharpen Engine program with a canvas holding a text called `Story`, and a `Teller` script on the canvas with a public `Story` link. Its lines are `The gate is shut.`, `Someone knocks.` and `The bar lifts.`. Start is a coroutine that shows one more line each second: the text is the lines so far, joined with "\n". Printed, the canvas reads:

                    ```text
                    The gate is shut.

                    The gate is shut.
                    Someone knocks.

                    The gate is shut.
                    Someone knocks.
                    The bar lifts.
                    ```
                    """,
                ExpectedOutput = "The gate is shut.\n\nThe gate is shut.\nSomeone knocks.\n\nThe gate is shut.\nSomeone knocks.\nThe bar lifts.",
                MustContain = ["new WaitForSeconds(", "string.Join(\"\\n\"", "TextMeshProUGUI"],
                MustNotContain = ["Console.WriteLine"],
                Hint = "A for loop counts the lines shown, from 1 to the array's Length. Each time round, set the text to string.Join(\"\\n\", _lines.Take(shown)), then wait a second.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Teller teller = canvas.gameObject.AddComponent<Teller>();
                    teller.Story = AddChild<TextMeshProUGUI>(canvas.transform, "Story");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Teller : MonoBehaviour
                    {
                        public TextMeshProUGUI? Story;

                        private readonly string[] _lines = ["The gate is shut.", "Someone knocks.", "The bar lifts."];

                        IEnumerator Start()
                        {
                            if (Story == null)
                            {
                                Debug.LogError($"{name} has no story text. Link one.");
                                yield break;
                            }

                            for (int shown = 1; shown <= _lines.Length; shown++)
                            {
                                Story.text = string.Join("\n", _lines.Take(shown));
                                yield return new WaitForSeconds(1f);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Let the player skip",
                Prompt = """
                    Ayla opens a chest, a line at a time, and the screen has a Skip button, but it does nothing: the playtest clicks it at two seconds, and the story plays on to the end. Make Skip work: keep the Coroutine that StartCoroutine gives back in a `Coroutine?` field, wire SkipButton in Start to a `Skip` method, and have Skip stop the telling and show every line. Show already greys Skip out once everything shows.

                    ```text
                    Ayla lifts the lid.
                    [1] Skip

                    Ayla lifts the lid.
                    Dust... and a glint...
                    [1] Skip

                    Ayla lifts the lid.
                    Dust... and a glint...
                    A golden key!
                    It's warm to the touch.
                    [-] Skip
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Teller teller = canvas.gameObject.AddComponent<Teller>();
                    teller.Story = AddChild<TextMeshProUGUI>(canvas.transform, "Story");
                    Button skip = AddButton(canvas.transform, "Skip");
                    teller.SkipButton = skip;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Skip = skip;
                    playtest.After = 2f;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class Teller : MonoBehaviour
                    {
                        public TextMeshProUGUI? Story;
                        public Button? SkipButton;

                        private readonly string[] _lines = ["Ayla lifts the lid.", "Dust... and a glint...", "A golden key!", "It's warm to the touch."];
                        private int _shown;

                        void Start()
                        {
                            if (Story == null || SkipButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the story text and the Skip button.");
                                return;
                            }

                            StartCoroutine(Tell());
                        }

                        private IEnumerator Tell()
                        {
                            while (_shown < _lines.Length)
                            {
                                _shown++;
                                Show();
                                yield return new WaitForSeconds(Pacing.PauseAfter(_lines[_shown - 1]));
                            }
                        }

                        private void Show()
                        {
                            if (Story == null || SkipButton == null)
                            {
                                return;
                            }

                            Story.text = string.Join("\n", _lines.Take(_shown));
                            SkipButton.interactable = _shown < _lines.Length;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button? Skip;
                        public float After = 1.5f;

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(After);
                            if (Skip != null && Skip.interactable)
                            {
                                Skip.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Ayla lifts the lid.
                    [1] Skip

                    Ayla lifts the lid.
                    Dust... and a glint...
                    [1] Skip

                    Ayla lifts the lid.
                    Dust... and a glint...
                    A golden key!
                    It's warm to the touch.
                    [-] Skip
                    """,
                MustContain = ["StopCoroutine(", "SkipButton.onClick.AddListener(", "Coroutine? "],
                MustNotContain = ["StopCoroutine(Tell())"],
                Hint = "`_telling = StartCoroutine(Tell());` keeps it. Skip checks `_telling != null`, calls StopCoroutine(_telling), sets _shown to the number of lines, and calls Show.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Teller teller = canvas.gameObject.AddComponent<Teller>();
                    teller.Story = AddChild<TextMeshProUGUI>(canvas.transform, "Story");
                    Button skip = AddButton(canvas.transform, "Skip");
                    teller.SkipButton = skip;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Skip = skip;
                    playtest.After = 2f;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class Teller : MonoBehaviour
                    {
                        public TextMeshProUGUI? Story;
                        public Button? SkipButton;

                        private readonly string[] _lines = ["Ayla lifts the lid.", "Dust... and a glint...", "A golden key!", "It's warm to the touch."];
                        private int _shown;
                        private Coroutine? _telling;

                        void Start()
                        {
                            if (Story == null || SkipButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the story text and the Skip button.");
                                return;
                            }

                            SkipButton.onClick.AddListener(Skip);
                            _telling = StartCoroutine(Tell());
                        }

                        private IEnumerator Tell()
                        {
                            while (_shown < _lines.Length)
                            {
                                _shown++;
                                Show();
                                yield return new WaitForSeconds(Pacing.PauseAfter(_lines[_shown - 1]));
                            }
                        }

                        private void Skip()
                        {
                            if (_telling != null)
                            {
                                StopCoroutine(_telling);
                            }

                            _shown = _lines.Length;
                            Show();
                        }

                        private void Show()
                        {
                            if (Story == null || SkipButton == null)
                            {
                                return;
                            }

                            Story.text = string.Join("\n", _lines.Take(_shown));
                            SkipButton.interactable = _shown < _lines.Length;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button? Skip;
                        public float After = 1.5f;

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(After);
                            if (Skip != null && Skip.interactable)
                            {
                                Skip.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: pauses, tested",
                Prompt = """
                    Without looking back, write the lesson's `Pacing.PauseAfter` in namespace Emberfall.Rules, and three NUnit tests in a class `PacingTests`, each a [Test]:

                    1. `A_plain_line_gets_one_beat`: `The gate is shut.` gets 1f.
                    2. `Suspense_gets_two`: `Someone knocks...` gets 2f.
                    3. `A_shout_gets_one_and_a_half`: `Open up!` gets 1.5f.

                    ```text
                    Passed: PacingTests.A_plain_line_gets_one_beat
                    Passed: PacingTests.Suspense_gets_two
                    Passed: PacingTests.A_shout_gets_one_and_a_half
                    ```
                    """,
                ExpectedOutput = "Passed: PacingTests.A_plain_line_gets_one_beat\nPassed: PacingTests.Suspense_gets_two\nPassed: PacingTests.A_shout_gets_one_and_a_half",
                MustContain = ["using NUnit.Framework;", "[Test]", "Pacing.PauseAfter(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Each test is one line: Assert.That(Pacing.PauseAfter(\"...\"), Is.EqualTo(2f)) and so on. 1, 2 and 1.5 are exact in a float, so Is.EqualTo is safe.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class PacingTests
                    {
                        [Test]
                        public void A_plain_line_gets_one_beat()
                        {
                            Assert.That(Pacing.PauseAfter("The gate is shut."), Is.EqualTo(1f));
                        }

                        [Test]
                        public void Suspense_gets_two()
                        {
                            Assert.That(Pacing.PauseAfter("Someone knocks..."), Is.EqualTo(2f));
                        }

                        [Test]
                        public void A_shout_gets_one_and_a_half()
                        {
                            Assert.That(Pacing.PauseAfter("Open up!"), Is.EqualTo(1.5f));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A typewriter that breathes",
                Prompt = """
                    Lesson 5.8.6's typewriter waited the same after every letter. A voice pauses after punctuation. Write a Sharpen Engine program:

                    1. In namespace Emberfall.Rules, `Pacing.PauseAfterLetter(char letter)` gives back 0.5f after `.`, `!` or `?`, 0.2f after `,`, and 0.1f after anything else. A switch expression with `or` patterns (lesson 1.12.3) fits it.
                    2. A game object called `Typist` holds a script `Typist` whose `Line` is `No, run!`. Its Start is a coroutine that logs the first count letters with the time, `$"{Time.time:F1}s: ..."`, for count from 1 to the line's Length, waiting PauseAfterLetter of the letter just shown each time.

                    The space after the comma is a step of its own, so the step at 0.4 looks like the one before it: the space is there, just invisible.

                    ```text
                    0.0s: N
                    0.1s: No
                    0.2s: No,
                    0.4s: No,
                    0.5s: No, r
                    0.6s: No, ru
                    0.7s: No, run
                    0.8s: No, run!
                    ```
                    """,
                ExpectedOutput = "0.0s: N\n0.1s: No\n0.2s: No,\n0.4s: No,\n0.5s: No, r\n0.6s: No, ru\n0.7s: No, run\n0.8s: No, run!",
                MustContain = ["PauseAfterLetter(", "new WaitForSeconds(", "namespace Emberfall.Rules"],
                MustNotContain = ["0.4s"],
                Hint = "The letter just shown is `Line[count - 1]`. The comma's pause is the 0.2 between the third step and the fourth.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    new GameObject("Typist").AddComponent<Typist>();
                    Application.Run();

                    public class Typist : MonoBehaviour
                    {
                        public string Line = "No, run!";

                        IEnumerator Start()
                        {
                            for (int count = 1; count <= Line.Length; count++)
                            {
                                Debug.Log($"{Time.time:F1}s: {Line.Substring(0, count)}");
                                yield return new WaitForSeconds(Pacing.PauseAfterLetter(Line[count - 1]));
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfterLetter(char letter) => letter switch
                            {
                                '.' or '!' or '?' => 0.5f,
                                ',' => 0.2f,
                                _ => 0.1f,
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A word at a time, tags whole",
                Prompt = """
                    This typewriter types a line with a coloured word a letter at a time, and for a few steps the screen shows half a tag: `The wolf <`, `The wolf <c` and on. Type it a word at a time instead, 0.2 seconds apart: split the line with `Line.Split(' ')`, and show `string.Join(" ", ...)` of the first count words, for count from 1 to the number of words. Every tag here sits inside one word, so none is ever cut. Printed, the canvas reads:

                    ```text
                    The

                    The wolf

                    The wolf bites

                    The wolf bites hard.
                    ```

                    On the Run screen, bites is red.
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Typist typist = canvas.gameObject.AddComponent<Typist>();
                    typist.Shown = AddChild<TextMeshProUGUI>(canvas.transform, "Line");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Typist : MonoBehaviour
                    {
                        public TextMeshProUGUI? Shown;
                        public string Line = "The wolf <color=#FF4040>bites</color> hard.";

                        IEnumerator Start()
                        {
                            if (Shown == null)
                            {
                                Debug.LogError($"{name} has no text to type into. Link one.");
                                yield break;
                            }

                            for (int count = 1; count <= Line.Length; count++)
                            {
                                Shown.text = Line.Substring(0, count);
                                yield return new WaitForSeconds(0.2f);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The\n\nThe wolf\n\nThe wolf bites\n\nThe wolf bites hard.",
                MustContain = ["Split(' ')", "string.Join(\" \""],
                MustNotContain = ["Substring("],
                Hint = "Split once, before the loop, into a string array of words. Inside, `string.Join(\" \", words.Take(count))` is the first count words with a space between each.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Typist typist = canvas.gameObject.AddComponent<Typist>();
                    typist.Shown = AddChild<TextMeshProUGUI>(canvas.transform, "Line");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Typist : MonoBehaviour
                    {
                        public TextMeshProUGUI? Shown;
                        public string Line = "The wolf <color=#FF4040>bites</color> hard.";

                        IEnumerator Start()
                        {
                            if (Shown == null)
                            {
                                Debug.LogError($"{name} has no text to type into. Link one.");
                                yield break;
                            }

                            string[] words = Line.Split(' ');
                            for (int count = 1; count <= words.Length; count++)
                            {
                                Shown.text = string.Join(" ", words.Take(count));
                                yield return new WaitForSeconds(0.2f);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The Barrow King rises",
                Prompt = """
                    Write a boss's entrance, paced, skippable, and ending in a choice.

                    1. In namespace Emberfall.Rules, the lesson's `Pacing.PauseAfter`.
                    2. A canvas holds a `Story` text, a `Skip` button and a `Fight` button, and an `Entrance` script with public links to all three. Its lines are `The torches gutter.`, `Stone grinds on stone...`, `The Barrow King rises!` and `His crown is rust. His eyes are not.`.
                    3. Start wires both buttons and starts the telling, keeping its Coroutine. The telling shows one more line at a time, pausing PauseAfter of each line. Skip stops it and shows every line. Show sets the text, greys Skip out once everything shows, and shows the Fight button only then, with `SetActive`.
                    4. Fight logs `Ayla draws her blade. The fight begins.`.
                    5. A `Playtest` with links to both buttons waits two seconds, presses Skip, waits a frame, and presses Fight. It presses a button only if it's interactable and its game object is active.

                    ```text
                    The torches gutter.
                    [1] Skip

                    The torches gutter.
                    Stone grinds on stone...
                    [1] Skip

                    The torches gutter.
                    Stone grinds on stone...
                    The Barrow King rises!
                    His crown is rust. His eyes are not.
                    [-] Skip
                    [1] Fight
                    Ayla draws her blade. The fight begins.
                    ```
                    """,
                ExpectedOutput = """
                    The torches gutter.
                    [1] Skip

                    The torches gutter.
                    Stone grinds on stone...
                    [1] Skip

                    The torches gutter.
                    Stone grinds on stone...
                    The Barrow King rises!
                    His crown is rust. His eyes are not.
                    [-] Skip
                    [1] Fight
                    Ayla draws her blade. The fight begins.
                    """,
                MustContain = ["StopCoroutine(", "Pacing.PauseAfter(", "SetActive(", "new WaitForSeconds(2f)"],
                MustNotContain = ["StopCoroutine(Tell())"],
                Hint = "Show works out `bool told = _shown == _lines.Length;` once, then uses it twice: Skip is interactable while not told, and the Fight button's game object is active when told. Start calls the telling, whose first step calls Show, so Fight is hidden from the first frame.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Entrance entrance = canvas.gameObject.AddComponent<Entrance>();
                    entrance.Story = AddChild<TextMeshProUGUI>(canvas.transform, "Story");
                    entrance.SkipButton = AddButton(canvas.transform, "Skip");
                    entrance.FightButton = AddButton(canvas.transform, "Fight");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Skip = entrance.SkipButton;
                    playtest.Fight = entrance.FightButton;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class Entrance : MonoBehaviour
                    {
                        public TextMeshProUGUI? Story;
                        public Button? SkipButton;
                        public Button? FightButton;

                        private readonly string[] _lines = ["The torches gutter.", "Stone grinds on stone...", "The Barrow King rises!", "His crown is rust. His eyes are not."];
                        private int _shown;
                        private Coroutine? _telling;

                        void Start()
                        {
                            if (Story == null || SkipButton == null || FightButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the story text and both buttons.");
                                return;
                            }

                            SkipButton.onClick.AddListener(Skip);
                            FightButton.onClick.AddListener(Fight);
                            _telling = StartCoroutine(Tell());
                        }

                        private IEnumerator Tell()
                        {
                            while (_shown < _lines.Length)
                            {
                                _shown++;
                                Show();
                                yield return new WaitForSeconds(Pacing.PauseAfter(_lines[_shown - 1]));
                            }
                        }

                        private void Skip()
                        {
                            if (_telling != null)
                            {
                                StopCoroutine(_telling);
                            }

                            _shown = _lines.Length;
                            Show();
                        }

                        private void Fight()
                        {
                            Debug.Log("Ayla draws her blade. The fight begins.");
                        }

                        private void Show()
                        {
                            if (Story == null || SkipButton == null || FightButton == null)
                            {
                                return;
                            }

                            bool told = _shown == _lines.Length;
                            Story.text = string.Join("\n", _lines.Take(_shown));
                            SkipButton.interactable = !told;
                            FightButton.gameObject.SetActive(told);
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button? Skip;
                        public Button? Fight;

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(2f);
                            Press(Skip);
                            yield return null;
                            Press(Fight);
                        }

                        private void Press(Button? button)
                        {
                            if (button != null && button.interactable && button.gameObject.activeSelf)
                            {
                                button.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.7.6.pc1",
                Title = "A story with a Skip button",
                Steps = """
                    1. Open Practice and the Text scene. Click Assets/Scripts/Rules, choose Assets > Create > Scripting > MonoBehaviour Script, and name it Pacing. Replace everything in it with the first file below.
                    2. Click Assets/Scripts/Game, make a MonoBehaviour Script called Teller, and replace everything in it with the second file: the third example's Teller, as Unity has it. Save both, switch to Unity, and check the Console window has no red errors.
                    3. Choose GameObject > UI (Canvas) > Text - TextMeshPro, rename it Story, and set its Width to 800 and its Height to 300. Choose GameObject > UI (Canvas) > Button - TextMeshPro, rename it Skip, change its Text (TMP) child to say Skip, and set its Pos Y to -200.
                    4. Click Canvas, add the Teller script, and drag Story and Skip onto its Story and Skip Button boxes. Save the scene.
                    5. Press Play and watch, without clicking, until the last line shows. Stop. Press Play again, click Skip as soon as the second line shows, and stop.

                    ```
                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections;
                    using System.Linq;
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class Teller : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _story;
                        [SerializeField] private Button _skipButton;

                        private readonly string[] _lines =
                        {
                            "The cellar door creaks open.",
                            "Something breathes in the dark...",
                            "Two eyes open!",
                            "The grey wolf leaps.",
                        };

                        private int _shown;
                        private Coroutine _telling;

                        void Start()
                        {
                            if (_story == null || _skipButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the story text and the Skip button.");
                                return;
                            }

                            _skipButton.onClick.AddListener(Skip);
                            _telling = StartCoroutine(Tell());
                        }

                        private IEnumerator Tell()
                        {
                            while (_shown < _lines.Length)
                            {
                                _shown++;
                                Show();
                                yield return new WaitForSeconds(Pacing.PauseAfter(_lines[_shown - 1]));
                            }
                        }

                        private void Skip()
                        {
                            if (_telling != null)
                            {
                                StopCoroutine(_telling);
                            }

                            _shown = _lines.Length;
                            Show();
                        }

                        private void Show()
                        {
                            _story.text = string.Join("\n", _lines.Take(_shown));
                            _skipButton.interactable = _shown < _lines.Length;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first time, `The cellar door creaks open.` shows at once, `Something breathes in the dark...` a second later, `Two eyes open!` two seconds after that, and `The grey wolf leaps.` a second and a half after that, when Skip greys out. The second time, clicking Skip shows all four lines at once and greys Skip out, and nothing changes after that.
                    """,
                Troubleshooting = """
                    - Clicking Skip does nothing: Skip isn't dragged onto the script's Skip Button box. The Console window names the missing link when you press Play.
                    - All four lines come at once without a click: the WaitForSeconds line is missing from Tell, or Pacing gives back 0.
                    - The lines break in odd places, or run off the box: Story is too small. Check Width is 800 and Height 300.
                    - Another lesson's text sits on top of the story: click it in the Hierarchy and untick the box beside its name at the top of the Inspector, to switch it off.
                    """,
            },
            new PcTask
            {
                Id = "6.7.6.pc2",
                Title = "A typewriter that never cuts a tag",
                Steps = """
                    1. Click Assets/Scripts/Game, make a MonoBehaviour Script called TypedLine, and replace everything in it with the file below. It sets the whole line once, then shows one more character at a time with `maxVisibleCharacters`. `ForceMeshUpdate()` makes TextMeshPro read the text now, so `textInfo.characterCount` holds how many characters it shows, tags not counted.
                    2. Choose GameObject > UI (Canvas) > Text - TextMeshPro, rename it Typed Line, and set its Width to 800 and its Pos Y to 200.
                    3. Click Typed Line, add the TypedLine script to it, and drag Typed Line itself onto the script's Line box. Save the scene.
                    4. Press Play and watch the line type itself, then stop.

                    ```
                    using System.Collections;
                    using TMPro;
                    using UnityEngine;

                    public class TypedLine : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _line;
                        [SerializeField] private string _words = "The wolf <color=#FF4040>bites</color> hard.";
                        [SerializeField] private float _secondsPerLetter = 0.1f;

                        IEnumerator Start()
                        {
                            if (_line == null)
                            {
                                Debug.LogError($"{name} has no line. Link one.");
                                yield break;
                            }

                            _line.text = _words;
                            _line.maxVisibleCharacters = 0;
                            _line.ForceMeshUpdate();
                            int letters = _line.textInfo.characterCount;
                            for (int shown = 1; shown <= letters; shown++)
                            {
                                _line.maxVisibleCharacters = shown;
                                yield return new WaitForSeconds(_secondsPerLetter);
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    `The wolf bites hard.` types itself a character at a time, about ten a second, so it takes about two seconds. bites comes in red, letter by letter, and no `<`, nor any other part of a tag, ever shows. The letters don't shift about as the line grows: each appears in the place it ends up in.
                    """,
                Troubleshooting = """
                    - The tags show as letters, such as `<color=#FF4040>`: Rich Text is unticked in the text's Extra Settings. Tick it.
                    - The whole line appears at once: the `maxVisibleCharacters = 0;` line is missing, or the wait is 0 in the Inspector.
                    - Nothing appears at all: the Line box is empty, so the Console window shows the red error, or Typed Line is switched off.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.7.6.d1",
                Prompt = """
                    Skip shows the whole story, but a moment later it drops back to three lines and Skip lights up again: the telling was never stopped. Keep the Coroutine that StartCoroutine gives back, and stop it in Skip, so the program prints:

                    ```text
                    The cellar door creaks open.
                    [1] Skip

                    The cellar door creaks open.
                    Something breathes in the dark...
                    [1] Skip

                    The cellar door creaks open.
                    Something breathes in the dark...
                    Two eyes open!
                    The grey wolf leaps.
                    [-] Skip
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Teller teller = canvas.gameObject.AddComponent<Teller>();
                    teller.Story = AddChild<TextMeshProUGUI>(canvas.transform, "Story");
                    Button skip = AddButton(canvas.transform, "Skip");
                    teller.SkipButton = skip;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Skip = skip;
                    playtest.After = 1.5f;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class Teller : MonoBehaviour
                    {
                        public TextMeshProUGUI? Story;
                        public Button? SkipButton;

                        private readonly string[] _lines = ["The cellar door creaks open.", "Something breathes in the dark...", "Two eyes open!", "The grey wolf leaps."];
                        private int _shown;

                        void Start()
                        {
                            if (Story == null || SkipButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the story text and the Skip button.");
                                return;
                            }

                            SkipButton.onClick.AddListener(Skip);
                            StartCoroutine(Tell());
                        }

                        private IEnumerator Tell()
                        {
                            for (int i = 0; i < _lines.Length; i++)
                            {
                                _shown = i + 1;
                                Show();
                                yield return new WaitForSeconds(Pacing.PauseAfter(_lines[i]));
                            }
                        }

                        private void Skip()
                        {
                            _shown = _lines.Length;
                            Show();
                        }

                        private void Show()
                        {
                            if (Story == null || SkipButton == null)
                            {
                                return;
                            }

                            Story.text = string.Join("\n", _lines.Take(_shown));
                            SkipButton.interactable = _shown < _lines.Length;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button? Skip;
                        public float After = 1.5f;

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(After);
                            if (Skip != null && Skip.interactable)
                            {
                                Skip.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    The cellar door creaks open.
                    [1] Skip

                    The cellar door creaks open.
                    Something breathes in the dark...
                    [1] Skip

                    The cellar door creaks open.
                    Something breathes in the dark...
                    Two eyes open!
                    The grey wolf leaps.
                    [-] Skip
                    """,
                Hint = "Skip changes _shown, but Tell is still waiting, and when its wait ends it sets _shown from its own counter. Which method can stop Tell, and what does it need to be handed?",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Teller teller = canvas.gameObject.AddComponent<Teller>();
                    teller.Story = AddChild<TextMeshProUGUI>(canvas.transform, "Story");
                    Button skip = AddButton(canvas.transform, "Skip");
                    teller.SkipButton = skip;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Skip = skip;
                    playtest.After = 1.5f;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class Teller : MonoBehaviour
                    {
                        public TextMeshProUGUI? Story;
                        public Button? SkipButton;

                        private readonly string[] _lines = ["The cellar door creaks open.", "Something breathes in the dark...", "Two eyes open!", "The grey wolf leaps."];
                        private int _shown;
                        private Coroutine? _telling;

                        void Start()
                        {
                            if (Story == null || SkipButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the story text and the Skip button.");
                                return;
                            }

                            SkipButton.onClick.AddListener(Skip);
                            _telling = StartCoroutine(Tell());
                        }

                        private IEnumerator Tell()
                        {
                            for (int i = 0; i < _lines.Length; i++)
                            {
                                _shown = i + 1;
                                Show();
                                yield return new WaitForSeconds(Pacing.PauseAfter(_lines[i]));
                            }
                        }

                        private void Skip()
                        {
                            if (_telling != null)
                            {
                                StopCoroutine(_telling);
                            }

                            _shown = _lines.Length;
                            Show();
                        }

                        private void Show()
                        {
                            if (Story == null || SkipButton == null)
                            {
                                return;
                            }

                            Story.text = string.Join("\n", _lines.Take(_shown));
                            SkipButton.interactable = _shown < _lines.Length;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button? Skip;
                        public float After = 1.5f;

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(After);
                            if (Skip != null && Skip.interactable)
                            {
                                Skip.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.7.6.d2",
                Prompt = """
                    The wolf's pause before it leaps has gone: `It stops...` gets one second, not two. Every line ending in `...` also ends in `.`, so the order of the checks matters. Fix PauseAfter so the program prints:

                    ```text
                    The wolf circles. 1s
                    It stops... 2s
                    It leaps! 1.5s
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    string[] lines = ["The wolf circles.", "It stops...", "It leaps!"];
                    foreach (string line in lines)
                    {
                        Console.WriteLine($"{line} {Pacing.PauseAfter(line)}s");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("."))
                                {
                                    return 1f;
                                }

                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The wolf circles. 1s\nIt stops... 2s\nIt leaps! 1.5s",
                Hint = "Which check does `It stops...` pass first? Put the most specific check first, as the lesson's Pacing does.",
                Solution = """
                    using Emberfall.Rules;

                    string[] lines = ["The wolf circles.", "It stops...", "It leaps!"];
                    foreach (string line in lines)
                    {
                        Console.WriteLine($"{line} {Pacing.PauseAfter(line)}s");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Pacing
                        {
                            public static float PauseAfter(string line)
                            {
                                if (line.EndsWith("..."))
                                {
                                    return 2f;
                                }

                                return line.EndsWith("!") ? 1.5f : 1f;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is pacing?",
                null,
                ["How quickly text appears and how long it pauses, to give a moment time to land", "How fast the game runs, in frames a second", "How many lines fit on a page", "How long a coroutine takes to start"],
                0,
                "A line, a beat, the next line: a longer pause before the leap makes it land."),
            new QuizQuestion(
                "How does a Skip button stop a telling that's under way?",
                null,
                ["It calls StopCoroutine with the Coroutine that StartCoroutine gave back, then shows every line", "It calls StopCoroutine(Tell())", "It sets Time.timeScale to 0", "It destroys the story text"],
                0,
                "Keep the Coroutine in a field when you start it. Stopping it forgets its wait, so Skip shows the rest itself."),
            new QuizQuestion(
                "Why does StopCoroutine(Tell()) stop nothing?",
                null,
                ["Tell() makes a new enumerator that never ran, not the one telling the story", "StopCoroutine only works in Update", "Coroutines can't be stopped once they've waited", "It needs the name of the method as a string"],
                0,
                "Each call to Tell() gives back a fresh enumerator. Stop the Coroutine that was started, not a new one."),
            new QuizQuestion(
                "A typewriter shows Substring(0, count) of `The wolf <color=red>bites</color>.`. What can appear for a moment?",
                null,
                ["Half a tag, such as `The wolf <colo`", "Nothing: tags are skipped", "The whole line at once", "The word bites in red, all at once"],
                0,
                "Substring counts tags as letters, so it can stop in the middle of one, and half a tag is shown as written."),
            new QuizQuestion(
                "In Unity, what shows only a text's first characters without cutting its tags?",
                null,
                ["TextMeshPro's maxVisibleCharacters", "Substring", "Setting richText to false", "Wrapping the text in `<noparse>`"],
                0,
                "The whole text stays set, tags and all, and TextMeshPro draws only the first so many characters that show."),
            new QuizQuestion(
                "Why keep the pause lengths in a rule, such as Pacing.PauseAfter?",
                null,
                ["They're a decision about the story, a test can check them, and one setting can change them all", "Because scripts can't hold floats", "Because WaitForSeconds only takes a method's answer", "So the pauses can be random"],
                0,
                "One rule, in plain C#, tested like any rule. A reading-speed setting later only has to change it in one place."),
        ],
        RecapCards =
        [
            new RecapCard("6.7.6.c1", "What is pacing?", "How quickly text appears and how long it pauses, to give a moment time to land."),
            new RecapCard("6.7.6.c2", "How do you let the player skip paced text?", "Keep the Coroutine StartCoroutine gives back. Skip calls StopCoroutine with it, shows every line itself, and greys itself out."),
            new RecapCard("6.7.6.c3", "Why can a typewriter break rich text, and what's the fix?", "Substring can cut a tag in half and show it as letters. Pace whole lines or words, or in Unity raise maxVisibleCharacters."),
            new RecapCard("6.7.6.c4", "Where do the pause lengths come from?", "A rule in plain C#, such as Pacing.PauseAfter(line): longer after a line that trails off or shouts, and tested."),
        ],
    };

    private static LessonContent ALogWithFilters() => new()
    {
        LessonId = "6.7.7",
        Concept = """
            A fight in Emberfall writes three kinds of line into its log: blows, what was found, and the story around them. After a long fight, the one line a player wants, what the wolf left behind, is buried among the blows. A **log filter** is a choice of which kinds of line the log shows, such as only combat or only loot. Every line remembers its kind when it's written, the filter is the set of kinds to show, and the screen shows only the lines whose kind is in the set.

            **Why you'd want it.** Forty blows, a pelt and a whispered warning. A player checking their loot shouldn't have to scroll past every blow, and a player who reads for the story shouldn't have to wade through numbers. A filter hides what they don't want right now, and loses nothing: turn the blows back on, and they're back where they happened.

            Think of a quartermaster's ledger. Every entry has a letter in the margin: W for weapons, F for food, M for money. Asked what food is left, the quartermaster runs a finger down the margin and reads only the F lines. Nothing is crossed out. The finger just skips.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            BattleLog log = new BattleLog();
            log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
            log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
            log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
            log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

            log.Toggle(LogKind.Combat);
            foreach (string line in log.Lines())
            {
                Console.WriteLine(line);
            }

            namespace Emberfall.Rules
            {
                public enum LogKind
                {
                    Combat,
                    Loot,
                    Story,
                }

                public class LogEntry
                {
                    public LogEntry(LogKind kind, string text)
                    {
                        Kind = kind;
                        Text = text;
                    }

                    public LogKind Kind { get; }

                    public string Text { get; }
                }

                public class BattleLog
                {
                    private readonly List<LogEntry> _entries = new List<LogEntry>();
                    private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                    public void Add(LogKind kind, string text)
                    {
                        _entries.Add(new LogEntry(kind, text));
                    }

                    public bool IsShown(LogKind kind) => _shown.Contains(kind);

                    public void Toggle(LogKind kind)
                    {
                        if (!_shown.Remove(kind))
                        {
                            _shown.Add(kind);
                        }
                    }

                    public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                }
            }
            ```

            ```text
            Ayla follows the tracks into the Hollow Wood.
            The grey wolf leaves a wolf pelt.
            ```

            **Piece by piece:**

            - `LogKind` is an enum (lesson 1.16.1): the kinds of line, Combat, Loot and Story.
            - A `LogEntry` is one line and its kind. Both are set once, in the constructor, and never change (lesson 2.3.4).
            - BattleLog keeps every entry in a List, in the order they were added, and the kinds to show in a HashSet (lesson 3.2.6): all three, to begin with.
            - `Toggle(kind)` turns a kind off if it's on, and on if it's off. A HashSet's Remove gives back true when the kind was there to take out. If it gives back false, the kind was off, so Add puts it in.
            - `Lines()` is a Where (lesson 3.8.1) that keeps the entries whose kind is shown, a Select (lesson 3.8.3) that takes their text, and ToList (lesson 3.8.9), so whoever asks gets a list made there and then.
            - Turning Combat off hid the two blows. They're still in the log: toggle Combat again, and they're back, in their places.

            **Toggle buttons.** On a screen, each kind gets a **toggle**: a button or switch that turns something on if it's off, and off if it's on. Its label says which, in words: `Combat: on`, then `Combat: off`. A click asks the rules to toggle, then Show redraws everything from the rules, as every screen since unit 5.9 has:

            ```
            private void Flip(LogKind kind)
            {
                _log.Toggle(kind);
                Show();
            }
            ```

            Show sets each button's label with `$"{kind}: {(_log.IsShown(kind) ? "on" : "off")}"`, and the log text with `string.Join("\n", _log.Lines())`. An enum in `$"..."` is written as its name, so LogKind.Combat gives `Combat`.

            **On your phone.** Sharpen Engine has no Toggle component, so a toggle is a Button whose label changes. Printed, a row of them reads `[1] Combat: on  [2] Loot: on  [3] Story: on`.

            **In Unity.** Unity UI also has a Toggle: a tick box with a label. It would do the job too. This unit uses buttons whose labels say on or off, which work the same on your phone and in Unity, and say their state in words rather than with a tick alone.

            **The rules:**

            1. Give every line its kind when it's added, and keep every line.
            2. Keep the kinds to show in a set. A filter changes the set, never the lines.
            3. Show the lines with a Where on the set, which keeps them in the order they happened.
            4. Each toggle's label says on or off, in words.
            5. After every click, redraw the labels and the log from the rules.

            **Common mistakes:**

            - Removing lines from the log to hide them. They can never come back. Filter when you show, not when you store.
            - Toggling without redrawing. The set changes, but the screen still shows the old lines and the old labels.
            - Saying on or off with a colour or a tick alone. Not everyone can tell them apart (lesson 6.7.2). Say it in words.
            - Writing Toggle as a Remove and then an Add, with no if. The kind is taken out and put straight back, so it never turns off.
            - Filtering by searching the text, such as keeping lines that contain wolf. The wolf's pelt is loot, and a blow that misses might not mention the wolf at all. The kind, given when the line is written, is the only sure way to tell.
            """,
        UnderTheHood = """
            **Filter when you show, not when you store.** The log is the record of the fight; the filter is a way of looking at it, like the quartermaster's finger. Keeping every line costs a little memory. Deleting lines would lose what the player might want back a moment later.

            **Why a set of kinds.** A HashSet holds each kind at most once, and Contains asks it quickly. Three bools would do for three kinds, but every new kind, such as a Quest kind, would need another bool and another if. With a set, a new kind is one more value in the enum, and BattleLog doesn't change at all.

            **The order is the log's.** Where walks the List from the first entry to the last, so the lines it keeps come out in the order they happened. A HashSet's own order isn't promised, which is why the log never lists the set: it only asks it Contains.

            **The cost.** Lines() walks every entry each time it's asked, which is after every click. For a fight's few dozen lines, that's nothing. A log of thousands could keep only the last few hundred, as lesson 5.9.5's queue did, or keep a list for each kind.

            **One text, or a game object for each line.** Here the whole log is one TextMeshPro text, rebuilt from Lines() after every change. Lesson 5.9.5's scroll view made a game object for each line; filtering that means destroying and making lines again, or switching each one off with SetActive. One text is simpler while the log is short, and the battle report in lesson 6.7.8 shows it a page at a time.

            **On your phone.** Sharpen prints the canvas at the end of every frame it changed, so each click in a playtest gives one new print: the labels and the lines as Show left them.
            """,
        Words =
        [
            new GlossaryWord("toggle", "A button or switch that turns something on if it's off, and off if it's on."),
        ],
        Examples =
        [
            new WorkedExample(
                "Hiding the blows",
                """
                using Emberfall.Rules;

                BattleLog log = new BattleLog();
                log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                log.Toggle(LogKind.Combat);
                foreach (string line in log.Lines())
                {
                    Console.WriteLine(line);
                }

                namespace Emberfall.Rules
                {
                    public enum LogKind
                    {
                        Combat,
                        Loot,
                        Story,
                    }

                    public class LogEntry
                    {
                        public LogEntry(LogKind kind, string text)
                        {
                            Kind = kind;
                            Text = text;
                        }

                        public LogKind Kind { get; }

                        public string Text { get; }
                    }

                    public class BattleLog
                    {
                        private readonly List<LogEntry> _entries = new List<LogEntry>();
                        private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                        public void Add(LogKind kind, string text)
                        {
                            _entries.Add(new LogEntry(kind, text));
                        }

                        public bool IsShown(LogKind kind) => _shown.Contains(kind);

                        public void Toggle(LogKind kind)
                        {
                            if (!_shown.Remove(kind))
                            {
                                _shown.Add(kind);
                            }
                        }

                        public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla follows the tracks into the Hollow Wood.
                The grey wolf leaves a wolf pelt.
                ```

                Four lines go into the log, each with its kind. Toggle takes Combat out of the set of kinds shown, so Lines() leaves out the two blows and keeps the story and the loot, in the order they were added. The rules are plain C# in Emberfall.Rules, written in C# 9 as in earlier units, so the same file works in Unity.

                **Try this:** call `log.Toggle(LogKind.Combat);` a second time, just before the foreach. All four lines print again: the blows were never gone.
                """),
            new WorkedExample(
                "Toggle buttons on a screen",
                """
                using System.Collections;
                using Emberfall.Rules;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                FilteredLog screen = canvas.gameObject.AddComponent<FilteredLog>();
                Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                screen.CombatButton = AddButton(filters, "Combat");
                screen.LootButton = AddButton(filters, "Loot");
                screen.StoryButton = AddButton(filters, "Story");
                screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                playtest.Root = canvas.transform;
                playtest.Clicks = ["Combat: on", "Story: on", "Combat: off"];
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                Button AddButton(Transform parent, string label)
                {
                    Button button = AddChild<Button>(parent, label);
                    AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                    return button;
                }

                public class FilteredLog : MonoBehaviour
                {
                    public Button? CombatButton;
                    public Button? LootButton;
                    public Button? StoryButton;
                    public TextMeshProUGUI? LogText;

                    private readonly BattleLog _log = new BattleLog();

                    void Start()
                    {
                        if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link the three filter buttons and the log text.");
                            return;
                        }

                        _log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                        _log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                        _log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                        _log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                        CombatButton.onClick.AddListener(() => Flip(LogKind.Combat));
                        LootButton.onClick.AddListener(() => Flip(LogKind.Loot));
                        StoryButton.onClick.AddListener(() => Flip(LogKind.Story));
                        Show();
                    }

                    private void Flip(LogKind kind)
                    {
                        _log.Toggle(kind);
                        Show();
                    }

                    private void Show()
                    {
                        if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                        {
                            return;
                        }

                        SetLabel(CombatButton, LogKind.Combat);
                        SetLabel(LootButton, LogKind.Loot);
                        SetLabel(StoryButton, LogKind.Story);
                        LogText.text = string.Join("\n", _log.Lines());
                    }

                    private void SetLabel(Button button, LogKind kind)
                    {
                        TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                        if (label != null)
                        {
                            label.text = $"{kind}: {(_log.IsShown(kind) ? "on" : "off")}";
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Transform? Root;
                    public string[] Clicks = [];

                    IEnumerator Start()
                    {
                        foreach (string label in Clicks)
                        {
                            yield return null;
                            Click(label);
                        }
                    }

                    private void Click(string label)
                    {
                        if (Root == null)
                        {
                            return;
                        }

                        foreach (Button button in Root.GetComponentsInChildren<Button>())
                        {
                            if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                            {
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"{label} is greyed out.");
                                }

                                return;
                            }
                        }

                        Debug.Log($"No button says {label}.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public enum LogKind
                    {
                        Combat,
                        Loot,
                        Story,
                    }

                    public class LogEntry
                    {
                        public LogEntry(LogKind kind, string text)
                        {
                            Kind = kind;
                            Text = text;
                        }

                        public LogKind Kind { get; }

                        public string Text { get; }
                    }

                    public class BattleLog
                    {
                        private readonly List<LogEntry> _entries = new List<LogEntry>();
                        private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                        public void Add(LogKind kind, string text)
                        {
                            _entries.Add(new LogEntry(kind, text));
                        }

                        public bool IsShown(LogKind kind) => _shown.Contains(kind);

                        public void Toggle(LogKind kind)
                        {
                            if (!_shown.Remove(kind))
                            {
                                _shown.Add(kind);
                            }
                        }

                        public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                    }
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                [1] Combat: on  [2] Loot: on  [3] Story: on
                Ayla follows the tracks into the Hollow Wood.
                Ayla strikes the grey wolf: 9 damage.
                The grey wolf bites Ayla: 6 damage.
                The grey wolf leaves a wolf pelt.

                [1] Combat: off  [2] Loot: on  [3] Story: on
                Ayla follows the tracks into the Hollow Wood.
                The grey wolf leaves a wolf pelt.

                [1] Combat: off  [2] Loot: on  [3] Story: off
                The grey wolf leaves a wolf pelt.

                [1] Combat: on  [2] Loot: on  [3] Story: off
                Ayla strikes the grey wolf: 9 damage.
                The grey wolf bites Ayla: 6 damage.
                The grey wolf leaves a wolf pelt.
                ```

                The set-up lines build the screen as the Editor would: a Filters row, whose HorizontalLayoutGroup puts the three buttons side by side, and the Log text under it. FilteredLog is thin. Its Start fills the log with four lines (in the game, the fight would write them), wires each button to Flip its own kind, and shows everything once. Flip asks the rules to toggle, and Show redraws: every label from IsShown, and the log from Lines().

                The playtest clicks by label, a frame apart, as a player reading the screen would: `Combat: on` turns the blows off, `Story: on` turns the story off, and `Combat: off` brings the blows back, above the pelt, where they happened. Once its last click is done, nothing is left to run, so the game ends.

                **Try this:** add `"Loot: on"` to the end of the clicks. A fifth print shows the two blows alone, with `Loot: off` on its button.
                """),
            new WorkedExample(
                "Lines added while hidden are kept",
                """
                using Emberfall.Rules;

                BattleLog log = new BattleLog();
                log.Toggle(LogKind.Loot);
                log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");
                Console.WriteLine($"Loot off: {log.Lines().Count} shown.");

                log.Toggle(LogKind.Loot);
                Console.WriteLine($"Loot on: {log.Lines().Count} shown.");
                foreach (string line in log.Lines())
                {
                    Console.WriteLine(line);
                }

                namespace Emberfall.Rules
                {
                    public enum LogKind
                    {
                        Combat,
                        Loot,
                        Story,
                    }

                    public class LogEntry
                    {
                        public LogEntry(LogKind kind, string text)
                        {
                            Kind = kind;
                            Text = text;
                        }

                        public LogKind Kind { get; }

                        public string Text { get; }
                    }

                    public class BattleLog
                    {
                        private readonly List<LogEntry> _entries = new List<LogEntry>();
                        private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                        public void Add(LogKind kind, string text)
                        {
                            _entries.Add(new LogEntry(kind, text));
                        }

                        public bool IsShown(LogKind kind) => _shown.Contains(kind);

                        public void Toggle(LogKind kind)
                        {
                            if (!_shown.Remove(kind))
                            {
                                _shown.Add(kind);
                            }
                        }

                        public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                    }
                }
                """,
                """
                This prints:

                ```text
                Loot off: 1 shown.
                Loot on: 2 shown.
                Ayla strikes the grey wolf: 9 damage.
                The grey wolf leaves a wolf pelt.
                ```

                Loot is turned off before the fight even starts, and the pelt is added while it's off. Add doesn't look at the filter at all: every line goes into the log. Only Lines() asks the set, so while Loot is off the pelt is left out, and as soon as it's on again the pelt is there, after the blow that came before it.

                **Try this:** move `log.Toggle(LogKind.Loot);` from the top to just after the two Adds. The first count is still 1: when a kind was turned off doesn't matter, only whether it's off when Lines() is asked.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                BattleLog log = new BattleLog();
                log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                log.Add(LogKind.Story, "Rain begins to fall.");
                log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");
                log.Toggle(LogKind.Loot);
                log.Toggle(LogKind.Loot);
                Console.WriteLine(log.Lines().Count);
                """,
                "With the lesson's BattleLog, what does this print?",
                ["3", "2", "1", "0"],
                0,
                "The first Toggle turns Loot off and the second turns it back on, so all three lines are shown."),
            new PredictQuestion(
                """
                BattleLog log = new BattleLog();
                log.Toggle(LogKind.Story);
                log.Add(LogKind.Story, "Rain begins to fall.");
                log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                log.Toggle(LogKind.Story);
                Console.WriteLine(string.Join(" / ", log.Lines()));
                """,
                "What does this print?",
                ["Rain begins to fall. / The grey wolf bites Ayla: 6 damage.", "The grey wolf bites Ayla: 6 damage.", "The grey wolf bites Ayla: 6 damage. / Rain begins to fall.", "Rain begins to fall."],
                0,
                "The rain was added while Story was off, but it was still kept. By the time Lines() is asked, Story is on again, and the lines come out in the order they were added."),
            new PredictQuestion(
                """
                BattleLog log = new BattleLog();
                log.Toggle(LogKind.Combat);
                LogKind kind = LogKind.Combat;
                Console.WriteLine($"{kind}: {(log.IsShown(kind) ? "on" : "off")}");
                """,
                "What does this print?",
                ["Combat: off", "Combat: on", "0: off", "LogKind.Combat: off"],
                0,
                "Toggle turned Combat off, so IsShown is false. An enum in $\"...\" is written as its name alone: Combat."),
            new PredictQuestion(
                """
                // The second example's screen, with the playtest changed to turn every kind off:
                playtest.Clicks = ["Combat: on", "Loot: on", "Story: on"];
                """,
                "What does the canvas's last print show?",
                ["Only the row: [1] Combat: off  [2] Loot: off  [3] Story: off", "The row and all four lines", "Nothing at all", "The row, then an empty line for each hidden line"],
                0,
                "With every kind off, Lines() is empty, so the log text is empty, and empty text prints nothing. The buttons are still there to turn kinds back on."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.7.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Only the loot",
                Prompt = """
                    This is the lesson's first program. Ayla only wants to see what she found. Turn the story off as well as the blows, so it prints:

                    ```text
                    The grey wolf leaves a wolf pelt.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    BattleLog log = new BattleLog();
                    log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                    log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                    log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                    log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                    log.Toggle(LogKind.Combat);
                    foreach (string line in log.Lines())
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
                ExpectedOutput = "The grey wolf leaves a wolf pelt.",
                MustContain = ["log.Toggle(LogKind.Combat);", "log.Toggle(LogKind.Story);"],
                MustNotContain = ["Console.WriteLine(\"The grey wolf"],
                Hint = "Each kind has its own toggle. One more call, before the foreach, turns the story off too.",
                Solution = """
                    using Emberfall.Rules;

                    BattleLog log = new BattleLog();
                    log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                    log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                    log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                    log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                    log.Toggle(LogKind.Combat);
                    log.Toggle(LogKind.Story);
                    foreach (string line in log.Lines())
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A log that filters",
                Prompt = """
                    Write a plain program, with no engine. In namespace Emberfall.Rules, write the lesson's `LogKind` (Combat, Loot and Story), `LogEntry` and `BattleLog`, with a HashSet of the kinds shown and a Where in Lines().

                    Make a BattleLog called `log` and add these five lines, in this order:

                    1. Story: `Ayla wakes in the ruined chapel.`
                    2. Combat: `A rat bites Ayla: 2 damage.`
                    3. Combat: `Ayla strikes the rat: 5 damage. It flees.`
                    4. Loot: `Ayla finds a tarnished ring.`
                    5. Story: `Dawn light creeps through the roof.`

                    Turn Loot off with `log.Toggle(LogKind.Loot);`, then print every line Lines() gives back:

                    ```text
                    Ayla wakes in the ruined chapel.
                    A rat bites Ayla: 2 damage.
                    Ayla strikes the rat: 5 damage. It flees.
                    Dawn light creeps through the roof.
                    ```
                    """,
                ExpectedOutput = "Ayla wakes in the ruined chapel.\nA rat bites Ayla: 2 damage.\nAyla strikes the rat: 5 damage. It flees.\nDawn light creeps through the roof.",
                MustContain = ["namespace Emberfall.Rules", "enum LogKind", "class BattleLog", "HashSet<LogKind>", ".Where(", "log.Toggle(LogKind.Loot);"],
                MustNotContain = ["Sharpen.Engine", "Console.WriteLine(\"Ayla wakes", "Console.WriteLine(\"Dawn"],
                Hint = "Copy the shape of the lesson's rules: the entries in a List, the kinds shown in a HashSet that starts with all three, and Lines() as a Where, a Select and a ToList.",
                Solution = """
                    using Emberfall.Rules;

                    BattleLog log = new BattleLog();
                    log.Add(LogKind.Story, "Ayla wakes in the ruined chapel.");
                    log.Add(LogKind.Combat, "A rat bites Ayla: 2 damage.");
                    log.Add(LogKind.Combat, "Ayla strikes the rat: 5 damage. It flees.");
                    log.Add(LogKind.Loot, "Ayla finds a tarnished ring.");
                    log.Add(LogKind.Story, "Dawn light creeps through the roof.");

                    log.Toggle(LogKind.Loot);
                    foreach (string line in log.Lines())
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Labels in words",
                Prompt = """
                    Write a plain program with the lesson's LogKind, LogEntry and BattleLog in namespace Emberfall.Rules. Make a BattleLog called `log` and turn Story off. Then, from an array of LogKinds holding Combat, Loot and Story in that order, print a label for each kind, worked out with `log.IsShown(kind)`:

                    ```text
                    Combat: on
                    Loot: on
                    Story: off
                    ```
                    """,
                ExpectedOutput = "Combat: on\nLoot: on\nStory: off",
                MustContain = ["LogKind[]", "foreach", "log.IsShown(", "log.Toggle(LogKind.Story);"],
                MustNotContain = ["\"Story: off\"", "\"Combat: on\"", "Console.WriteLine(\"Combat"],
                Hint = "Inside the foreach, `$\"{kind}: {(log.IsShown(kind) ? \"on\" : \"off\")}\"` writes the kind's name and the word for its state.",
                Solution = """
                    using Emberfall.Rules;

                    BattleLog log = new BattleLog();
                    log.Toggle(LogKind.Story);

                    LogKind[] kinds = [LogKind.Combat, LogKind.Loot, LogKind.Story];
                    foreach (LogKind kind in kinds)
                    {
                        Console.WriteLine($"{kind}: {(log.IsShown(kind) ? "on" : "off")}");
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Without looking back: toggles on a screen",
                Prompt = """
                    Without looking back, write a Sharpen Engine program with a screen built in code: a Canvas holding a `FilteredLog` script, a `Filters` object with a HorizontalLayoutGroup holding three buttons made with AddButton (Combat, Loot and Story), and a `Log` text under the row. Use the AddChild and AddButton helpers, and the lesson's rules in namespace Emberfall.Rules.

                    FilteredLog's Start checks its four links, fills its BattleLog with these lines, wires each button to toggle its kind and redraw, and shows the screen:

                    1. Story: `Ayla reaches the old watchtower.`
                    2. Combat: `A bandit swings at Ayla: 5 damage.`
                    3. Combat: `Ayla's blade finds the bandit: 8 damage. He yields.`
                    4. Loot: `The bandit hands over 12 gold.`

                    Each label is the kind, a colon, and on or off, from IsShown. A `Playtest` clicks by label, a frame apart: `Loot: on`, `Combat: on`, then `Loot: off`.

                    ```text
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla reaches the old watchtower.
                    A bandit swings at Ayla: 5 damage.
                    Ayla's blade finds the bandit: 8 damage. He yields.
                    The bandit hands over 12 gold.

                    [1] Combat: on  [2] Loot: off  [3] Story: on
                    Ayla reaches the old watchtower.
                    A bandit swings at Ayla: 5 damage.
                    Ayla's blade finds the bandit: 8 damage. He yields.

                    [1] Combat: off  [2] Loot: off  [3] Story: on
                    Ayla reaches the old watchtower.

                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla reaches the old watchtower.
                    The bandit hands over 12 gold.
                    ```
                    """,
                ExpectedOutput = """
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla reaches the old watchtower.
                    A bandit swings at Ayla: 5 damage.
                    Ayla's blade finds the bandit: 8 damage. He yields.
                    The bandit hands over 12 gold.

                    [1] Combat: on  [2] Loot: off  [3] Story: on
                    Ayla reaches the old watchtower.
                    A bandit swings at Ayla: 5 damage.
                    Ayla's blade finds the bandit: 8 damage. He yields.

                    [1] Combat: off  [2] Loot: off  [3] Story: on
                    Ayla reaches the old watchtower.

                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla reaches the old watchtower.
                    The bandit hands over 12 gold.
                    """,
                MustContain = ["class FilteredLog : MonoBehaviour", "HorizontalLayoutGroup", ".Toggle(", ".IsShown(", ".Lines()", "string.Join(\"\\n\""],
                MustNotContain = ["Console.WriteLine", "label.text = \"", "LogText.text = \""],
                Hint = "Flip(kind) is two lines: the rules' Toggle, then Show. Show sets each button's label from IsShown, and the log text to the lines joined with \"\\n\".",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    FilteredLog screen = canvas.gameObject.AddComponent<FilteredLog>();
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Loot: on", "Combat: on", "Loot: off"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class FilteredLog : MonoBehaviour
                    {
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;
                        public TextMeshProUGUI? LogText;

                        private readonly BattleLog _log = new BattleLog();

                        void Start()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the three filter buttons and the log text.");
                                return;
                            }

                            _log.Add(LogKind.Story, "Ayla reaches the old watchtower.");
                            _log.Add(LogKind.Combat, "A bandit swings at Ayla: 5 damage.");
                            _log.Add(LogKind.Combat, "Ayla's blade finds the bandit: 8 damage. He yields.");
                            _log.Add(LogKind.Loot, "The bandit hands over 12 gold.");

                            CombatButton.onClick.AddListener(() => Flip(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Flip(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Flip(LogKind.Story));
                            Show();
                        }

                        private void Flip(LogKind kind)
                        {
                            _log.Toggle(kind);
                            Show();
                        }

                        private void Show()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                return;
                            }

                            SetLabel(CombatButton, LogKind.Combat);
                            SetLabel(LootButton, LogKind.Loot);
                            SetLabel(StoryButton, LogKind.Story);
                            LogText.text = string.Join("\n", _log.Lines());
                        }

                        private void SetLabel(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = $"{kind}: {(_log.IsShown(kind) ? "on" : "off")}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "When every kind is off",
                Prompt = """
                    This is the lesson's screen, with a playtest that turns every kind off. Then Lines() is empty, the log text is empty, and the screen shows nothing but the buttons, which looks as if the log has broken. Change Show so that, when there are no lines to show, the log text says `Nothing to show: every kind is off.` instead:

                    ```text
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    The grey wolf leaves a wolf pelt.

                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.
                    The grey wolf leaves a wolf pelt.

                    [1] Combat: off  [2] Loot: off  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.

                    [1] Combat: off  [2] Loot: off  [3] Story: off
                    Nothing to show: every kind is off.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    FilteredLog screen = canvas.gameObject.AddComponent<FilteredLog>();
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Combat: on", "Loot: on", "Story: on"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class FilteredLog : MonoBehaviour
                    {
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;
                        public TextMeshProUGUI? LogText;

                        private readonly BattleLog _log = new BattleLog();

                        void Start()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the three filter buttons and the log text.");
                                return;
                            }

                            _log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                            _log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                            _log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                            _log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                            CombatButton.onClick.AddListener(() => Flip(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Flip(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Flip(LogKind.Story));
                            Show();
                        }

                        private void Flip(LogKind kind)
                        {
                            _log.Toggle(kind);
                            Show();
                        }

                        private void Show()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                return;
                            }

                            SetLabel(CombatButton, LogKind.Combat);
                            SetLabel(LootButton, LogKind.Loot);
                            SetLabel(StoryButton, LogKind.Story);
                            LogText.text = string.Join("\n", _log.Lines());
                        }

                        private void SetLabel(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = $"{kind}: {(_log.IsShown(kind) ? "on" : "off")}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
                ExpectedOutput = """
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    The grey wolf leaves a wolf pelt.

                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.
                    The grey wolf leaves a wolf pelt.

                    [1] Combat: off  [2] Loot: off  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.

                    [1] Combat: off  [2] Loot: off  [3] Story: off
                    Nothing to show: every kind is off.
                    """,
                MustContain = ["_log.Lines()", "\"Nothing to show: every kind is off.\""],
                MustNotContain = ["Console.WriteLine"],
                Hint = "Keep Lines() in a variable first. Then the log text is a ?: on its Count: the message when it's 0, the lines joined with \"\\n\" otherwise.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    FilteredLog screen = canvas.gameObject.AddComponent<FilteredLog>();
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Combat: on", "Loot: on", "Story: on"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class FilteredLog : MonoBehaviour
                    {
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;
                        public TextMeshProUGUI? LogText;

                        private readonly BattleLog _log = new BattleLog();

                        void Start()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the three filter buttons and the log text.");
                                return;
                            }

                            _log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                            _log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                            _log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                            _log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                            CombatButton.onClick.AddListener(() => Flip(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Flip(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Flip(LogKind.Story));
                            Show();
                        }

                        private void Flip(LogKind kind)
                        {
                            _log.Toggle(kind);
                            Show();
                        }

                        private void Show()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                return;
                            }

                            SetLabel(CombatButton, LogKind.Combat);
                            SetLabel(LootButton, LogKind.Loot);
                            SetLabel(StoryButton, LogKind.Story);
                            List<string> lines = _log.Lines();
                            LogText.text = lines.Count == 0 ? "Nothing to show: every kind is off." : string.Join("\n", lines);
                        }

                        private void SetLabel(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = $"{kind}: {(_log.IsShown(kind) ? "on" : "off")}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "BattleLog, tested",
                Prompt = """
                    Write the lesson's LogKind, LogEntry and BattleLog in namespace Emberfall.Rules, and NUnit tests for them in a class `BattleLogTests`. A private static `Sample()` makes a BattleLog with three lines: Story `Ayla enters the crypt.`, Combat `A skeleton strikes Ayla: 4 damage.` and Loot `Ayla finds a bone key.`. Write the expected lists as `new List<string> { ... }`, so the tests copy to Unity as they are.

                    1. `Every_kind_is_shown_at_first`: a new BattleLog shows Combat, Loot and Story.
                    2. `Turning_a_kind_off_hides_its_lines`: after turning Combat off, Lines() is the story line and the key.
                    3. `Turning_it_back_on_shows_them_in_place`: after turning Combat off and on again, Lines() is all three, in order.
                    4. `Lines_added_while_hidden_are_kept`: turn Loot off, add Loot `Ayla finds 3 silver coins.`, turn Loot on, and Lines() has four lines, the coins last.

                    ```text
                    Passed: BattleLogTests.Every_kind_is_shown_at_first
                    Passed: BattleLogTests.Turning_a_kind_off_hides_its_lines
                    Passed: BattleLogTests.Turning_it_back_on_shows_them_in_place
                    Passed: BattleLogTests.Lines_added_while_hidden_are_kept
                    ```
                    """,
                ExpectedOutput = "Passed: BattleLogTests.Every_kind_is_shown_at_first\nPassed: BattleLogTests.Turning_a_kind_off_hides_its_lines\nPassed: BattleLogTests.Turning_it_back_on_shows_them_in_place\nPassed: BattleLogTests.Lines_added_while_hidden_are_kept",
                MustContain = ["using NUnit.Framework;", "public class BattleLogTests", "[Test]", "Is.EqualTo(new List<string>", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine", "Console.WriteLine"],
                Hint = "Each test arranges with Sample(), acts with Toggle or Add, and asserts on Lines(). The first test needs no lines at all: Assert.That(log.IsShown(LogKind.Combat), Is.True), and the same for the other two.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class BattleLogTests
                    {
                        [Test]
                        public void Every_kind_is_shown_at_first()
                        {
                            BattleLog log = new BattleLog();

                            Assert.That(log.IsShown(LogKind.Combat), Is.True);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                            Assert.That(log.IsShown(LogKind.Story), Is.True);
                        }

                        [Test]
                        public void Turning_a_kind_off_hides_its_lines()
                        {
                            BattleLog log = Sample();

                            log.Toggle(LogKind.Combat);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "Ayla enters the crypt.", "Ayla finds a bone key." }));
                        }

                        [Test]
                        public void Turning_it_back_on_shows_them_in_place()
                        {
                            BattleLog log = Sample();

                            log.Toggle(LogKind.Combat);
                            log.Toggle(LogKind.Combat);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "Ayla enters the crypt.", "A skeleton strikes Ayla: 4 damage.", "Ayla finds a bone key." }));
                        }

                        [Test]
                        public void Lines_added_while_hidden_are_kept()
                        {
                            BattleLog log = Sample();

                            log.Toggle(LogKind.Loot);
                            log.Add(LogKind.Loot, "Ayla finds 3 silver coins.");
                            log.Toggle(LogKind.Loot);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "Ayla enters the crypt.", "A skeleton strikes Ayla: 4 damage.", "Ayla finds a bone key.", "Ayla finds 3 silver coins." }));
                        }

                        private static BattleLog Sample()
                        {
                            BattleLog log = new BattleLog();
                            log.Add(LogKind.Story, "Ayla enters the crypt.");
                            log.Add(LogKind.Combat, "A skeleton strikes Ayla: 4 damage.");
                            log.Add(LogKind.Loot, "Ayla finds a bone key.");
                            return log;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Only this kind",
                Prompt = """
                    A player who wants only their loot shouldn't have to click two toggles off. This program asks BattleLog for two methods it hasn't got yet, so it stops with **CS1061**: 'BattleLog' does not contain a definition for 'ShowOnly'.

                    Add them to BattleLog: `ShowOnly(LogKind kind)` empties the set of kinds shown with Clear, then adds that one kind; `ShowAll()` adds all three kinds back (adding a kind that's already there changes nothing). Then it prints:

                    ```text
                    Loot only:
                    Ayla finds a silver comb.
                    Ayla finds 3 river pearls.
                    Everything:
                    The caravan halts at the river.
                    A river troll swings at Ayla: 11 damage.
                    Ayla finds a silver comb.
                    Ayla finds 3 river pearls.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    BattleLog log = new BattleLog();
                    log.Add(LogKind.Story, "The caravan halts at the river.");
                    log.Add(LogKind.Combat, "A river troll swings at Ayla: 11 damage.");
                    log.Add(LogKind.Loot, "Ayla finds a silver comb.");
                    log.Add(LogKind.Loot, "Ayla finds 3 river pearls.");

                    log.ShowOnly(LogKind.Loot);
                    Console.WriteLine("Loot only:");
                    foreach (string line in log.Lines())
                    {
                        Console.WriteLine(line);
                    }

                    log.ShowAll();
                    Console.WriteLine("Everything:");
                    foreach (string line in log.Lines())
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
                ExpectedOutput = "Loot only:\nAyla finds a silver comb.\nAyla finds 3 river pearls.\nEverything:\nThe caravan halts at the river.\nA river troll swings at Ayla: 11 damage.\nAyla finds a silver comb.\nAyla finds 3 river pearls.",
                MustContain = ["public void ShowOnly(LogKind kind)", "public void ShowAll()", "_shown.Clear();"],
                MustNotContain = ["Console.WriteLine(\"Ayla finds", "Console.WriteLine(\"The caravan"],
                Hint = "Both methods only change _shown, never the entries. ShowOnly is Clear and then one Add; ShowAll is three Adds.",
                Solution = """
                    using Emberfall.Rules;

                    BattleLog log = new BattleLog();
                    log.Add(LogKind.Story, "The caravan halts at the river.");
                    log.Add(LogKind.Combat, "A river troll swings at Ayla: 11 damage.");
                    log.Add(LogKind.Loot, "Ayla finds a silver comb.");
                    log.Add(LogKind.Loot, "Ayla finds 3 river pearls.");

                    log.ShowOnly(LogKind.Loot);
                    Console.WriteLine("Loot only:");
                    foreach (string line in log.Lines())
                    {
                        Console.WriteLine(line);
                    }

                    log.ShowAll();
                    Console.WriteLine("Everything:");
                    foreach (string line in log.Lines())
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public void ShowOnly(LogKind kind)
                            {
                                _shown.Clear();
                                _shown.Add(kind);
                            }

                            public void ShowAll()
                            {
                                _shown.Add(LogKind.Combat);
                                _shown.Add(LogKind.Loot);
                                _shown.Add(LogKind.Story);
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The fight goes on",
                Prompt = """
                    Build a screen where the fight goes on while the filters are set, so a line written while its kind is hidden turns up later, in its place. Write a Sharpen Engine program with:

                    1. The rules, in namespace Emberfall.Rules: the lesson's LogKind, LogEntry and BattleLog; lesson 6.7.1's `Rich` with `Bold` and `Colour`; lesson 6.7.2's `TextColours` with `Damage`; and a `WolfFight` class. WolfFight's constructor takes the BattleLog and adds the Story line `A grey wolf circles Ayla in the Hollow Wood.` Its `Over` is true after two rounds, and `NextRound()` adds the next round's lines, doing nothing once it's over. Ayla's name is always bold, and each damage, such as `9 damage`, is in the damage colour:
                       - Round 1, two Combat lines: `<b>Ayla</b> strikes the grey wolf: <color=#FF4040>9 damage</color>.` and `The grey wolf bites <b>Ayla</b>: <color=#FF4040>6 damage</color>.`
                       - Round 2: Combat `<b>Ayla</b> strikes the grey wolf: <color=#FF4040>11 damage</color>. It falls.`, Loot `The grey wolf leaves a wolf pelt.` and Story `The wood falls quiet.`
                    2. The screen, built in code: a Canvas holding a `FightLog` script, a `Filters` row of Combat, Loot and Story buttons, a `Log` text, and a `Fight` button under it. FightLog makes the WolfFight in Start, wires the toggles and Fight, and its Show redraws the labels, the log, and Fight, which is interactable only while the fight isn't over.
                    3. A Playtest that clicks by label: `Fight`, `Combat: on`, `Fight`, then `Combat: off`.

                    The tags are left out of the printout, so it reads:

                    ```text
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    [4] Fight

                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    [4] Fight

                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    [4] Fight

                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    The grey wolf leaves a wolf pelt.
                    The wood falls quiet.
                    [-] Fight

                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    Ayla strikes the grey wolf: 11 damage. It falls.
                    The grey wolf leaves a wolf pelt.
                    The wood falls quiet.
                    [-] Fight
                    ```
                    """,
                ExpectedOutput = """
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    [4] Fight

                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    [4] Fight

                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    [4] Fight

                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    The grey wolf leaves a wolf pelt.
                    The wood falls quiet.
                    [-] Fight

                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    A grey wolf circles Ayla in the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    Ayla strikes the grey wolf: 11 damage. It falls.
                    The grey wolf leaves a wolf pelt.
                    The wood falls quiet.
                    [-] Fight
                    """,
                MustContain = ["class WolfFight", "class FightLog : MonoBehaviour", "Rich.Bold(\"Ayla\")", "TextColours.Damage", ".interactable =", ".Toggle(", ".Lines()"],
                MustNotContain = ["Console.WriteLine", "label.text = \"", "\"<b>Ayla</b>"],
                Hint = "WolfFight keeps the log it was given and a round count; Over is `_round == 2`. The damage is `Rich.Colour(\"9 damage\", TextColours.Damage)` inside the line's $\"...\". In Show, `FightButton.interactable = _fight != null && !_fight.Over;`.",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    FightLog screen = canvas.gameObject.AddComponent<FightLog>();
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    screen.FightButton = AddButton(canvas.transform, "Fight");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Fight", "Combat: on", "Fight", "Combat: off"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class FightLog : MonoBehaviour
                    {
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;
                        public TextMeshProUGUI? LogText;
                        public Button? FightButton;

                        private readonly BattleLog _log = new BattleLog();
                        private WolfFight? _fight;

                        void Start()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null || FightButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the three filter buttons, the log text and the fight button.");
                                return;
                            }

                            _fight = new WolfFight(_log);
                            CombatButton.onClick.AddListener(() => Flip(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Flip(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Flip(LogKind.Story));
                            FightButton.onClick.AddListener(Fight);
                            Show();
                        }

                        private void Fight()
                        {
                            if (_fight == null)
                            {
                                return;
                            }

                            _fight.NextRound();
                            Show();
                        }

                        private void Flip(LogKind kind)
                        {
                            _log.Toggle(kind);
                            Show();
                        }

                        private void Show()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null || FightButton == null)
                            {
                                return;
                            }

                            SetLabel(CombatButton, LogKind.Combat);
                            SetLabel(LootButton, LogKind.Loot);
                            SetLabel(StoryButton, LogKind.Story);
                            LogText.text = string.Join("\n", _log.Lines());
                            FightButton.interactable = _fight != null && !_fight.Over;
                        }

                        private void SetLabel(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = $"{kind}: {(_log.IsShown(kind) ? "on" : "off")}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class WolfFight
                        {
                            private const int Rounds = 2;

                            private readonly BattleLog _log;
                            private int _round;

                            public WolfFight(BattleLog log)
                            {
                                _log = log;
                                _log.Add(LogKind.Story, "A grey wolf circles Ayla in the Hollow Wood.");
                            }

                            public bool Over => _round == Rounds;

                            public void NextRound()
                            {
                                if (Over)
                                {
                                    return;
                                }

                                _round++;
                                string ayla = Rich.Bold("Ayla");
                                if (_round == 1)
                                {
                                    _log.Add(LogKind.Combat, $"{ayla} strikes the grey wolf: {Rich.Colour("9 damage", TextColours.Damage)}.");
                                    _log.Add(LogKind.Combat, $"The grey wolf bites {ayla}: {Rich.Colour("6 damage", TextColours.Damage)}.");
                                }
                                else
                                {
                                    _log.Add(LogKind.Combat, $"{ayla} strikes the grey wolf: {Rich.Colour("11 damage", TextColours.Damage)}. It falls.");
                                    _log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");
                                    _log.Add(LogKind.Story, "The wood falls quiet.");
                                }
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.7.7.pc1",
                Title = "A log with filters in Unity",
                Steps = """
                    1. Open Practice and the Text scene. If earlier lessons left texts on its canvas, switch them off: click each one in the Hierarchy and clear the tick box beside its name at the top of the Inspector.
                    2. Click Assets/Scripts/Rules, choose Assets > Create > Scripting > MonoBehaviour Script, and name it BattleLog. Replace everything in it with the first file below and save. It's a rule, not a script: the List and HashSet need `using System.Collections.Generic;`, and Where needs `using System.Linq;`.
                    3. Click Assets/Scripts/Game, make a MonoBehaviour Script called FilteredLog, and replace everything in it with the second file. Save both, switch to Unity, and check the Console window has no red errors.
                    4. Choose GameObject > UI (Canvas) > Text - TextMeshPro, rename it Log, and set its Width to 800, Height to 300 and Pos Y to -60.
                    5. Right-click Canvas and choose Create Empty. Rename it Filters, and set its Width to 600, Height to 60 and Pos Y to 150. Add Component > Layout > Horizontal Layout Group, with Spacing 20 and Child Alignment Middle Center.
                    6. Right-click Filters and add three buttons with UI (Canvas) > Button - TextMeshPro, renamed Combat, Loot and Story. Their labels can stay as they are: the script writes them.
                    7. Click Canvas and add the FilteredLog script. Drag Combat, Loot and Story from the Hierarchy onto its Combat Button, Loot Button and Story Button boxes, and Log onto Log Text. Save the scene.
                    8. Press Play. Click Combat, then Story, then Combat again, reading the log after each click, and stop.

                    ```
                    using System.Collections.Generic;
                    using System.Linq;

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class FilteredLog : MonoBehaviour
                    {
                        [SerializeField] private Button _combatButton;
                        [SerializeField] private Button _lootButton;
                        [SerializeField] private Button _storyButton;
                        [SerializeField] private TextMeshProUGUI _logText;

                        private readonly BattleLog _log = new BattleLog();

                        void Start()
                        {
                            if (_combatButton == null || _lootButton == null || _storyButton == null || _logText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the three filter buttons and the log text.");
                                return;
                            }

                            _log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                            _log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                            _log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                            _log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                            _combatButton.onClick.AddListener(() => Flip(LogKind.Combat));
                            _lootButton.onClick.AddListener(() => Flip(LogKind.Loot));
                            _storyButton.onClick.AddListener(() => Flip(LogKind.Story));
                            Show();
                        }

                        private void Flip(LogKind kind)
                        {
                            _log.Toggle(kind);
                            Show();
                        }

                        private void Show()
                        {
                            SetLabel(_combatButton, LogKind.Combat);
                            SetLabel(_lootButton, LogKind.Loot);
                            SetLabel(_storyButton, LogKind.Story);
                            _logText.text = string.Join("\n", _log.Lines());
                        }

                        private void SetLabel(Button button, LogKind kind)
                        {
                            TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = $"{kind}: {(_log.IsShown(kind) ? "on" : "off")}";
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    When Play starts, the buttons read `Combat: on`, `Loot: on` and `Story: on`, and the log shows all four lines. After the first click, Combat's button reads `Combat: off` and the two blows are gone, leaving the tracks and the pelt. After Story, only the pelt is left, and its button reads `Story: off`. After Combat again, the two blows are back above the pelt, where they happened, as your phone's printout showed.
                    """,
                Troubleshooting = """
                    - The buttons still say Button: FilteredLog isn't on Canvas, or one of its boxes is empty. The Console window's red line names the missing link.
                    - `The type or namespace name 'BattleLog' could not be found`, **CS0246**: BattleLog.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - Clicks do nothing: the EventSystem's Inspector offers to replace its input module. Replace it, as in lesson 5.9.3.
                    - A label breaks over two lines: the buttons are too narrow for `Combat: off`. Set each button's Width to 180.
                    - The log sits on top of the buttons: check Log's Pos Y is -60 and Filters' is 150.
                    """,
            },
            new PcTask
            {
                Id = "6.7.7.pc2",
                Title = "BattleLog, tested in Unity",
                Steps = """
                    1. Open the Test Runner (Window > General > Test Runner).
                    2. Click Assets/Scripts/Tests, make a C# Test Script called BattleLogTests, and replace everything in it with the file below: exercise 6's tests. The lists need `using System.Collections.Generic;`.
                    3. Save it, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class BattleLogTests
                    {
                        [Test]
                        public void Every_kind_is_shown_at_first()
                        {
                            BattleLog log = new BattleLog();

                            Assert.That(log.IsShown(LogKind.Combat), Is.True);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                            Assert.That(log.IsShown(LogKind.Story), Is.True);
                        }

                        [Test]
                        public void Turning_a_kind_off_hides_its_lines()
                        {
                            BattleLog log = Sample();

                            log.Toggle(LogKind.Combat);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "Ayla enters the crypt.", "Ayla finds a bone key." }));
                        }

                        [Test]
                        public void Turning_it_back_on_shows_them_in_place()
                        {
                            BattleLog log = Sample();

                            log.Toggle(LogKind.Combat);
                            log.Toggle(LogKind.Combat);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "Ayla enters the crypt.", "A skeleton strikes Ayla: 4 damage.", "Ayla finds a bone key." }));
                        }

                        [Test]
                        public void Lines_added_while_hidden_are_kept()
                        {
                            BattleLog log = Sample();

                            log.Toggle(LogKind.Loot);
                            log.Add(LogKind.Loot, "Ayla finds 3 silver coins.");
                            log.Toggle(LogKind.Loot);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "Ayla enters the crypt.", "A skeleton strikes Ayla: 4 damage.", "Ayla finds a bone key.", "Ayla finds 3 silver coins." }));
                        }

                        private static BattleLog Sample()
                        {
                            BattleLog log = new BattleLog();
                            log.Add(LogKind.Story, "Ayla enters the crypt.");
                            log.Add(LogKind.Combat, "A skeleton strikes Ayla: 4 damage.");
                            log.Add(LogKind.Loot, "Ayla finds a bone key.");
                            return log;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists BattleLogTests under Emberfall.Tests with four tests, and Run All turns them all green, with the earlier ones.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'List<>' could not be found`: the test file is missing `using System.Collections.Generic;`.
                    - BattleLogTests doesn't appear: it isn't in Assets/Scripts/Tests.
                    - Turning_it_back_on_shows_them_in_place fails with only two lines: Toggle adds the kind back only when Remove gives back false. Check the `!` before `_shown.Remove(kind)`.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.7.7.d1",
                Prompt = """
                    Turning Combat off should hide the blows, but this log shows nothing but the blows. Nothing crashes. Fix BattleLog so the program prints:

                    ```text
                    Ayla follows the tracks into the Hollow Wood.
                    The grey wolf leaves a wolf pelt.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    BattleLog log = new BattleLog();
                    log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                    log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                    log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                    log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                    log.Toggle(LogKind.Combat);
                    foreach (string line in log.Lines())
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => !_shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
                ExpectedOutput = "Ayla follows the tracks into the Hollow Wood.\nThe grey wolf leaves a wolf pelt.",
                Hint = "_shown holds the kinds to show. Read Lines()'s Where out loud: which entries does it keep?",
                Solution = """
                    using Emberfall.Rules;

                    BattleLog log = new BattleLog();
                    log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                    log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                    log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                    log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                    log.Toggle(LogKind.Combat);
                    foreach (string line in log.Lines())
                    {
                        Console.WriteLine(line);
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "6.7.7.d2",
                Prompt = """
                    The playtest clicks Story off and on again, but the screen never changes, and the playtest logs `No button says Story: off.` Nothing crashes. Fix FilteredLog so the program prints:

                    ```text
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    The grey wolf leaves a wolf pelt.

                    [1] Combat: on  [2] Loot: on  [3] Story: off
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    The grey wolf leaves a wolf pelt.

                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    The grey wolf leaves a wolf pelt.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    FilteredLog screen = canvas.gameObject.AddComponent<FilteredLog>();
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Story: on", "Story: off"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class FilteredLog : MonoBehaviour
                    {
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;
                        public TextMeshProUGUI? LogText;

                        private readonly BattleLog _log = new BattleLog();

                        void Start()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the three filter buttons and the log text.");
                                return;
                            }

                            _log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                            _log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                            _log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                            _log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                            CombatButton.onClick.AddListener(() => Flip(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Flip(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Flip(LogKind.Story));
                            Show();
                        }

                        private void Flip(LogKind kind)
                        {
                            _log.Toggle(kind);
                        }

                        private void Show()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                return;
                            }

                            SetLabel(CombatButton, LogKind.Combat);
                            SetLabel(LootButton, LogKind.Loot);
                            SetLabel(StoryButton, LogKind.Story);
                            LogText.text = string.Join("\n", _log.Lines());
                        }

                        private void SetLabel(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = $"{kind}: {(_log.IsShown(kind) ? "on" : "off")}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
                ExpectedOutput = """
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    The grey wolf leaves a wolf pelt.

                    [1] Combat: on  [2] Loot: on  [3] Story: off
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    The grey wolf leaves a wolf pelt.

                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow Wood.
                    Ayla strikes the grey wolf: 9 damage.
                    The grey wolf bites Ayla: 6 damage.
                    The grey wolf leaves a wolf pelt.
                    """,
                Hint = "The first click did toggle Story off in the rules: the button just never found out. What does every screen do after a change?",
                Solution = """
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    FilteredLog screen = canvas.gameObject.AddComponent<FilteredLog>();
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Story: on", "Story: off"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class FilteredLog : MonoBehaviour
                    {
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;
                        public TextMeshProUGUI? LogText;

                        private readonly BattleLog _log = new BattleLog();

                        void Start()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the three filter buttons and the log text.");
                                return;
                            }

                            _log.Add(LogKind.Story, "Ayla follows the tracks into the Hollow Wood.");
                            _log.Add(LogKind.Combat, "Ayla strikes the grey wolf: 9 damage.");
                            _log.Add(LogKind.Combat, "The grey wolf bites Ayla: 6 damage.");
                            _log.Add(LogKind.Loot, "The grey wolf leaves a wolf pelt.");

                            CombatButton.onClick.AddListener(() => Flip(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Flip(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Flip(LogKind.Story));
                            Show();
                        }

                        private void Flip(LogKind kind)
                        {
                            _log.Toggle(kind);
                            Show();
                        }

                        private void Show()
                        {
                            if (CombatButton == null || LootButton == null || StoryButton == null || LogText == null)
                            {
                                return;
                            }

                            SetLabel(CombatButton, LogKind.Combat);
                            SetLabel(LootButton, LogKind.Loot);
                            SetLabel(StoryButton, LogKind.Story);
                            LogText.text = string.Join("\n", _log.Lines());
                        }

                        private void SetLabel(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = $"{kind}: {(_log.IsShown(kind) ? "on" : "off")}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a log filter?",
                null,
                ["A choice of which kinds of line the log shows, such as only combat or only loot", "A way of deleting old lines from the log", "A list of the lines that contain a word the player typed", "A colour given to every line of one kind"],
                0,
                "Each line keeps its kind, and the filter decides which kinds are shown. Nothing is deleted, and nothing is searched for by its words."),
            new QuizQuestion(
                "Combat is turned off, and then Ayla lands a blow. What happens to the blow's line?",
                null,
                ["It's kept in the log, hidden until Combat is on again", "It's thrown away, since Combat is off", "It shows anyway, because it's new", "Adding it throws an exception"],
                0,
                "Add never looks at the filter: every line goes into the log. Only Lines() asks which kinds are shown."),
            new QuizQuestion(
                "What does this Toggle do?",
                """
                public void Toggle(LogKind kind)
                {
                    _shown.Remove(kind);
                    _shown.Add(kind);
                }
                """,
                ["Nothing you can see: the kind is taken out and put straight back, so it never turns off", "Turns the kind off and on, as it should", "Throws an exception when the kind is off", "Turns every other kind off"],
                0,
                "Without the if, Add always runs after Remove. The lesson's Toggle only adds when Remove gives back false, which means the kind was off."),
            new QuizQuestion(
                "Why does each toggle's label say on or off in words?",
                null,
                ["So its state never rests on a colour or a tick alone, and every player can read it", "Because Sharpen can't show colours", "Because a button can't change colour in Unity", "To make the labels longer"],
                0,
                "Some players can't tell colours apart (lesson 6.7.2). Words say the same thing to everyone, and the printout shows them too."),
            new QuizQuestion(
                "In what order does the lesson's Lines() give back the lines it keeps?",
                null,
                ["The order they were added, because Where walks the list from the start", "Grouped by kind: all the combat, then all the loot", "Newest first", "Whatever order the HashSet has"],
                0,
                "Where keeps the List's order. The HashSet is only asked Contains, never listed, so its own order never matters."),
        ],
        RecapCards =
        [
            new RecapCard("6.7.7.c1", "What is a log filter?", "A choice of which kinds of line the log shows, such as only loot. Each line keeps its kind, and the log shows the lines whose kind is in the set shown."),
            new RecapCard("6.7.7.c2", "How does BattleLog.Toggle turn a kind on or off?", "It removes the kind from the set of kinds shown. If Remove gives back false, the kind was off, so it adds it."),
            new RecapCard("6.7.7.c3", "Why filter when showing rather than delete lines?", "Deleted lines can't come back. The log keeps every line, and the filter only decides which to show, so turning a kind on brings its lines back in place."),
            new RecapCard("6.7.7.c4", "What does a toggle button do when it's clicked?", "It calls the rules' Toggle, then Show redraws the labels and the log. Each label says on or off in words."),
        ],
    };

    private static LessonContent ProjectTheBattleReport() => new()
    {
        LessonId = "6.7.8",
        Concept = """
            **What you'll build:** Emberfall's battle report: the screen a player reads after a fight, to see what happened and what it cost. It shows how Ayla and her foe ended up, as **gauges** lined up in columns, and the fight's log in **rich text**: names in bold, damage in red, healing in green, a warning in orange, loot in the colour of its rarity, and the story in italics, wrapped to fit. Three buttons filter the log by kind, and it's shown a page at a time. The rules, from the text helpers to the report of the fight, are plain C#, covered by tests; the screen only shows what they give it. On your phone you build it a step at a time. At your PC you add it all to Emberfall, in a scene of its own, and commit.

            **A sample run:** the finished screen, as step 6's playtest prints it. The playtest turns to page 2 and page 3, tries Later once more on the last page, switches combat off, which goes back to page 1, and turns to page 2. The printout leaves the tags out; on your phone's Run screen and in Unity, the colours show too, and in Unity the bold and italics.

            ```text
            -- Battle report --
            Ayla      [##--------] 22/90 Low
            Grey wolf [----------] 0/40 Down
            [1] Combat: on  [2] Loot: on  [3] Story: on
            Ayla follows the tracks into the Hollow
            Wood. The birds have gone quiet.
            Ayla strikes the grey wolf: 12 damage.
            The grey wolf bites Ayla: 8 damage.
            Ayla drinks a healing potion: heals 18.
            [-] Earlier  Page 1 of 3  [4] Later

            -- Battle report --
            Ayla      [##--------] 22/90 Low
            Grey wolf [----------] 0/40 Down
            [1] Combat: on  [2] Loot: on  [3] Story: on
            Ayla strikes the grey wolf: 13 damage.
            The wolf crouches low, ready to spring.
            The grey wolf bites Ayla: 31 damage.
            Warning: Ayla's health is low.
            Ayla strikes the grey wolf: 15 damage.
            [4] Earlier  Page 2 of 3  [5] Later

            -- Battle report --
            Ayla      [##--------] 22/90 Low
            Grey wolf [----------] 0/40 Down
            [1] Combat: on  [2] Loot: on  [3] Story: on
            The grey wolf falls.
            Loot: [Common] Wolf pelt
            Loot: [Rare] Hollow fang charm
            Ayla binds her wounds and walks on,
            slower than before.
            [4] Earlier  Page 3 of 3  [-] Later
            Later is greyed out.

            -- Battle report --
            Ayla      [##--------] 22/90 Low
            Grey wolf [----------] 0/40 Down
            [1] Combat: off  [2] Loot: on  [3] Story: on
            Ayla follows the tracks into the Hollow
            Wood. The birds have gone quiet.
            The wolf crouches low, ready to spring.
            Loot: [Common] Wolf pelt
            Loot: [Rare] Hollow fang charm
            [-] Earlier  Page 1 of 2  [4] Later

            -- Battle report --
            Ayla      [##--------] 22/90 Low
            Grey wolf [----------] 0/40 Down
            [1] Combat: off  [2] Loot: on  [3] Story: on
            Ayla binds her wounds and walks on,
            slower than before.
            [4] Earlier  Page 2 of 2  [-] Later
            ```

            **What's on the screen:**

            - A heading, Battle report.
            - A gauge line for each fighter: the name padded to 10 characters, a gauge 10 characters long, the numbers, and `Low` in the warning colour at a quarter of the most or less, or `Down` at 0. The two lines go inside `<mspace=0.6em>`, so they line up in Unity's font too: the columns need every character the same width, **monospaced**, as lesson 6.7.4 showed.
            - Three buttons, Combat, Loot and Story, each a **log filter** that says `on` or `off` in words: clicking one shows or hides that kind of line, and goes back to page 1.
            - The log, five lines a page. Every line says what happened in words as well as colour, using the **colour codes** of lesson 6.7.2, so the printout above, with no colour at all, still tells the whole fight.
            - Earlier, the page number and Later: **paging**, with a button greyed out when there's nowhere further to go.

            **The fight:** a fixed one, so the report reads the same every time. Ayla, with 43 of her 90 health, meets a grey wolf with 40. She strikes for 12, it bites for 8, she drinks a healing potion for 18 and strikes for 13. It crouches and lunges for 31, which leaves her at 22, a quarter of 90 or less, so the log warns. She strikes for 15, and it falls, leaving a common wolf pelt and a rare charm. The story around it is told in plain words, then cut into lines of 40 characters by **word wrap**. In the full game, the duel would fill the report as it's fought; here the rules hold the whole fight in one method, so the tests and the screen share one story.

            **The plan:**

            1. The text rules: Rich, TextColours, TextLayout and Gauge, as lessons 6.7.1 to 6.7.5 wrote them, with tests.
            2. The log: LogKind, LogEntry and BattleLog, as lesson 6.7.7 wrote them, with tests that page what the log shows.
            3. The report: BattleReport, which tells the fight into the log and gives the gauge lines, with tests.
            4. The screen: the heading, the gauges and the log's first page.
            5. The three filter buttons, with a playtest.
            6. The pages: Earlier, the page number and Later, and the finished playtest.

            Each step starts from your code for the step before, with the comment `// Emberfall: the battle report` at the top. Steps 1 to 3 are rules and their tests, with no Unity in them. From step 4 the file is a program, and on your phone a file runs either its tests or its program, so step 4 takes the tests out: keep a copy, because at the PC they go into Emberfall's tests.
            """,
        UnderTheHood = """
            **Start from the screen.** Before any code, write down what the player should see, line by line, as in the sample run. Then every piece has a home. The words and colours of each line, the gauges, what's shown and how it's paged are rules: plain C# that gives back strings. Which button is which, and which page is showing, belong to the script.

            **Text is tested as text.** A rule that builds a line gives back a string, tags and all, so a test can compare it exactly: `<b>Ayla</b> strikes the grey wolf: <color=#FF4040>12 damage</color>.` A misspelt tag, a wrong colour code or a padding width that slips fails a test before anyone sees it on a screen. That's why the tags live in Rich and the colours in TextColours: written once, in one place, tested once.

            **Wrap first, then add tags.** Tell wraps the story's plain words to 40 characters, then puts each line in italics. Wrapping a line that already had its tags would count `<i>` and `</i>` as if they took room on the screen, so lines would come out shorter than they need to be. And each wrapped line is a log entry of its own, so the pages count lines as the screen shows them.

            **The printout is a colour check.** Sharpen's printout leaves every tag out, so it's what a player who can't tell the colours apart is left with. Read it: every hurt says damage, the heal says heals, the warning says Warning and the gauge says Low, the loot names its rarity. Nothing is told by colour alone.

            **Then the humble screen.** The script keeps one object, the report, and one number, the page. Every click changes one of them and calls Show, which asks the rules for everything again. A filter changes how many pages there are, so it goes back to page 1; Turn clamps the page, and the buttons grey out at the ends, so the page can never leave the log. There's nothing in the script worth an Edit mode test: you check it by watching it, which is what the playtest's printout is.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller report, tested: a night at camp",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class CampReportTests
                {
                    [Test]
                    public void Resting_heals_in_green_and_says_how_much()
                    {
                        CampReport camp = new CampReport("Ayla", 30, 90);

                        camp.Rest(25);

                        Assert.That(camp.Health, Is.EqualTo(55));
                        Assert.That(camp.Lines[0], Is.EqualTo("<b>Ayla</b> rests by the fire: <color=#40FF40>heals 25</color>."));
                    }

                    [Test]
                    public void Resting_never_heals_past_full()
                    {
                        CampReport camp = new CampReport("Ayla", 80, 90);

                        camp.Rest(25);

                        Assert.That(camp.Health, Is.EqualTo(90));
                    }

                    [TestCase(30, "Ayla      [###-------] 30/90")]
                    [TestCase(90, "Ayla      [##########] 90/90")]
                    public void The_gauge_line_shows_the_numbers_too(int health, string line)
                    {
                        CampReport camp = new CampReport("Ayla", health, 90);

                        Assert.That(camp.GaugeLine(), Is.EqualTo(line));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Rich
                    {
                        public static string Bold(string text) => $"<b>{text}</b>";

                        public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";
                    }

                    public static class TextColours
                    {
                        public const string Healing = "#40FF40";
                    }

                    public static class Gauge
                    {
                        public static string Draw(int value, int max, int width)
                        {
                            int clamped = Math.Clamp(value, 0, max);
                            int filled = clamped * width / max;
                            if (clamped > 0 && filled == 0)
                            {
                                filled = 1;
                            }

                            return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                        }
                    }

                    public class CampReport
                    {
                        private readonly string _hero;
                        private readonly int _max;

                        public CampReport(string hero, int health, int max)
                        {
                            _hero = hero;
                            _max = max;
                            Health = health;
                        }

                        public int Health { get; private set; }

                        public List<string> Lines { get; } = new List<string>();

                        public void Rest(int healing)
                        {
                            Health = Math.Min(_max, Health + healing);
                            string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                            Lines.Add($"{Rich.Bold(_hero)} rests by the fire: {healed}.");
                        }

                        public string GaugeLine() => $"{_hero,-10}{Gauge.Draw(Health, _max, 10)} {Health}/{_max}";
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: CampReportTests.Resting_heals_in_green_and_says_how_much
                Passed: CampReportTests.Resting_never_heals_past_full
                Passed: CampReportTests.The_gauge_line_shows_the_numbers_too(30, "Ayla      [###-------] 30/90")
                Passed: CampReportTests.The_gauge_line_shows_the_numbers_too(90, "Ayla      [##########] 90/90")
                ```

                Steps 1 to 3 in miniature: small text rules, and tests that compare the exact strings they build. The heal is told in words, `heals 25`, inside its colour tag, so it still says what happened if the colour can't be seen. The gauge line pads the name to 10 characters, so a longer name would still start its gauge in the same column. The rules here are only the parts of Rich, TextColours and Gauge this report needs.

                **Try this:** change `{_hero,-10}` to `{_hero,10}` in GaugeLine. The two gauge cases fail: without the minus, the name sits on the right of its 10 characters, `      Ayla[###-------] 30/90`.
                """),
            new WorkedExample(
                "A smaller screen: one filter, a page at a time",
                """
                using System.Collections;
                using Emberfall.Rules;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                title.text = "Journal";
                title.fontSize = 48;
                JournalScreen screen = canvas.gameObject.AddComponent<JournalScreen>();
                screen.DoneButton = AddButton(canvas.transform, "Done");
                screen.QuestsText = AddChild<TextMeshProUGUI>(canvas.transform, "Quests");
                Transform pages = AddChild<HorizontalLayoutGroup>(canvas.transform, "Pages").transform;
                screen.EarlierButton = AddButton(pages, "Earlier");
                screen.PageText = AddChild<TextMeshProUGUI>(pages, "Page");
                screen.LaterButton = AddButton(pages, "Later");
                Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                playtest.Root = canvas.transform;
                playtest.Clicks = ["Later", "Done: on", "Later"];
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                Button AddButton(Transform parent, string label)
                {
                    Button button = AddChild<Button>(parent, label);
                    AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                    return button;
                }

                public class JournalScreen : MonoBehaviour
                {
                    private const int QuestsPerPage = 2;

                    public TextMeshProUGUI? QuestsText;
                    public TextMeshProUGUI? PageText;
                    public Button? DoneButton;
                    public Button? EarlierButton;
                    public Button? LaterButton;

                    private readonly Journal _journal = Journal.AylasJournal();
                    private int _page = 1;

                    void Start()
                    {
                        if (QuestsText == null || PageText == null || DoneButton == null || EarlierButton == null || LaterButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link the quests, the page label and the three buttons.");
                            return;
                        }

                        DoneButton.onClick.AddListener(ToggleDone);
                        EarlierButton.onClick.AddListener(() => Turn(-1));
                        LaterButton.onClick.AddListener(() => Turn(1));
                        Show();
                    }

                    private void ToggleDone()
                    {
                        _journal.ToggleDone();
                        _page = 1;
                        Show();
                    }

                    private void Turn(int pages)
                    {
                        _page = Mathf.Clamp(_page + pages, 1, PageCount());
                        Show();
                    }

                    private int PageCount() => TextLayout.PageCount(_journal.Lines().Count, QuestsPerPage);

                    private void Show()
                    {
                        if (QuestsText == null || PageText == null || DoneButton == null || EarlierButton == null || LaterButton == null)
                        {
                            return;
                        }

                        QuestsText.text = string.Join("\n", TextLayout.Page(_journal.Lines(), _page, QuestsPerPage));
                        PageText.text = $"Page {_page} of {PageCount()}";
                        TextMeshProUGUI? label = DoneButton.GetComponentInChildren<TextMeshProUGUI>();
                        if (label != null)
                        {
                            label.text = _journal.ShowingDone ? "Done: on" : "Done: off";
                        }

                        EarlierButton.interactable = _page > 1;
                        LaterButton.interactable = _page < PageCount();
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Transform? Root;
                    public string[] Clicks = [];

                    IEnumerator Start()
                    {
                        foreach (string label in Clicks)
                        {
                            yield return null;
                            Click(label);
                        }
                    }

                    private void Click(string label)
                    {
                        if (Root == null)
                        {
                            return;
                        }

                        foreach (Button button in Root.GetComponentsInChildren<Button>())
                        {
                            if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                            {
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"{label} is greyed out.");
                                }

                                return;
                            }
                        }

                        Debug.Log($"No button says {label}.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Journal
                    {
                        private readonly List<(string Quest, bool Done)> _entries = new List<(string Quest, bool Done)>();

                        public bool ShowingDone { get; private set; } = true;

                        public static Journal AylasJournal()
                        {
                            Journal journal = new Journal();
                            journal.Add("Find the miller's lost ring", true);
                            journal.Add("Clear the rats from the cellar", false);
                            journal.Add("Take the letter to Brenna", true);
                            journal.Add("Light the Hollow beacon", false);
                            journal.Add("Bring three wolf pelts", false);
                            return journal;
                        }

                        public void Add(string quest, bool done)
                        {
                            _entries.Add((quest, done));
                        }

                        public void ToggleDone()
                        {
                            ShowingDone = !ShowingDone;
                        }

                        public List<string> Lines() => _entries
                            .Where(entry => ShowingDone || !entry.Done)
                            .Select(entry => entry.Done ? $"<s>{entry.Quest}</s> (done)" : entry.Quest)
                            .ToList();
                    }

                    public static class TextLayout
                    {
                        public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                        public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                            lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                    }
                }
                """,
                """
                This prints:

                ```text
                -- Journal --
                [1] Done: on
                Find the miller's lost ring (done)
                Clear the rats from the cellar
                [-] Earlier  Page 1 of 3  [2] Later

                -- Journal --
                [1] Done: on
                Take the letter to Brenna (done)
                Light the Hollow beacon
                [2] Earlier  Page 2 of 3  [3] Later

                -- Journal --
                [1] Done: off
                Clear the rats from the cellar
                Light the Hollow beacon
                [-] Earlier  Page 1 of 2  [2] Later

                -- Journal --
                [1] Done: off
                Bring three wolf pelts
                [2] Earlier  Page 2 of 2  [-] Later
                ```

                Steps 5 and 6 in miniature: one filter instead of three, and pages of two. The journal keeps every quest; ToggleDone only changes which ones Lines gives back, and the screen asks for them again after every click. Done quests are struck through with `<s>`, which Sharpen's printout leaves out, but they also say `(done)` in words. Hiding them leaves three quests, so two pages, and the screen goes back to page 1 rather than staying on a page that might not exist. The playtest clicks by label, and only buttons that can be used.

                **Try this:** add `"Later"` to the end of the playtest's clicks. On page 2 of 2, Later is greyed out, so the playtest logs `Later is greyed out.` and nothing on the screen changes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(BattleReport.GaugeLine("Ayla", 54, 90));
                """,
                "What does this print?",
                ["Ayla      [######----] 54/90", "Ayla      [######----] 54/90 Low", "<color=#FFA000>Ayla      [######----] 54/90 Low</color>", "Ayla [######----] 54/90"],
                0,
                "54 × 10 / 90 is 6 marks. 54 is more than a quarter of 90, so there's no Low and no colour tag. The name is padded to 10 characters, so 6 spaces follow Ayla."),
            new PredictQuestion(
                """
                BattleReport report = BattleReport.HollowWood();
                report.Log.Toggle(LogKind.Combat);
                Console.WriteLine(TextLayout.PageCount(report.Log.Lines().Count, BattleReport.LinesPerPage));
                """,
                "The Hollow Wood fight has 15 lines: 8 of combat, 2 of loot and 5 of story. What does this print?",
                ["2", "3", "1", "7"],
                0,
                "With combat hidden, 7 lines are left, and 7 lines at 5 a page is 2 pages, the last holding 2."),
            new PredictQuestion(
                """
                GaugesText.text = "<mspace=0.6em>" + string.Join("\n", _report.Gauges()) + "</mspace>";
                """,
                "What does a check on your phone print for this text, once the fight is over?",
                ["Ayla      [##--------] 22/90 Low, then Grey wolf [----------] 0/40 Down", "The same two lines with <mspace=0.6em> in front", "One line, with \\n between the two", "Nothing: Sharpen can't show <mspace>"],
                0,
                "Sharpen knows the mspace tag and leaves it out, along with the colour tag on Ayla's line, and the \\n starts a new line. In Unity, mspace makes the columns line up."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.7.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the text rules, tested",
                Prompt = """
                    Start the project from an empty file, with `// Emberfall: the battle report` at the top, then `using NUnit.Framework;` and `using Emberfall.Rules;`. In namespace Emberfall.Rules, write the text rules this unit built, as they were in their lessons:

                    - `Rich` (lesson 6.7.1): Bold, Italic, Colour(text, colour) and Size(text, percent), each giving back the text inside its tags.
                    - `TextColours` (lesson 6.7.2): the constants Damage `#FF4040`, Healing `#40FF40`, Warning `#FFA000`, Common `#C0C0C0`, Uncommon `#40E0FF`, Rare `#4060FF` and Epic `#C040FF`, and ForRarity(rarity), a switch expression giving uncommon, rare and epic their colours and Common for anything else.
                    - `TextLayout` (lesson 6.7.3): Wrap(text, width), PageCount(lineCount, linesPerPage), never less than 1, and Page(lines, page, linesPerPage), with pages counted from 1.
                    - `Gauge` (lesson 6.7.5): Draw(value, max, width), the value clamped from 0 to max, value × width / max marks in whole numbers but at least 1 while anything is left, `#` for the marks and `-` for the rest, in square brackets.

                    Then the fixture `ReportTextTests`:

                    - `Bold_and_colour_wrap_text_in_tags`: Bold("Ayla") is `<b>Ayla</b>`, and Colour("9 damage", TextColours.Damage) is `<color=#FF4040>9 damage</color>`.
                    - `Each_rarity_has_its_colour(string rarity, string colour)`: ForRarity, with ("common", "#C0C0C0"), ("rare", "#4060FF") and ("cursed", "#C0C0C0").
                    - `Gauges_are_empty_only_at_0_and_full_only_at_the_top(int health, string drawn)`: Draw(health, 90, 10), with (0, "[----------]"), (1, "[#---------]"), (89, "[#########-]") and (90, "[##########]").
                    - `Wrapping_breaks_between_words`: Wrap("Ayla follows the tracks into the Hollow Wood.", 20) is a list of `Ayla follows the`, `tracks into the` and `Hollow Wood.`.
                    - `Pages_are_counted_rounded_up(int lines, int pages)`: PageCount(lines, 5), with (0, 1), (5, 1), (6, 2) and (15, 3).

                    ```text
                    Passed: ReportTextTests.Bold_and_colour_wrap_text_in_tags
                    Passed: ReportTextTests.Each_rarity_has_its_colour("common", "#C0C0C0")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("rare", "#4060FF")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("cursed", "#C0C0C0")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(0, "[----------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(1, "[#---------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(89, "[#########-]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(90, "[##########]")
                    Passed: ReportTextTests.Wrapping_breaks_between_words
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(0, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(5, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(6, 2)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(15, 3)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ReportTextTests.Bold_and_colour_wrap_text_in_tags
                    Passed: ReportTextTests.Each_rarity_has_its_colour("common", "#C0C0C0")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("rare", "#4060FF")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("cursed", "#C0C0C0")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(0, "[----------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(1, "[#---------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(89, "[#########-]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(90, "[##########]")
                    Passed: ReportTextTests.Wrapping_breaks_between_words
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(0, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(5, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(6, 2)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(15, 3)
                    """,
                MustContain = ["// Emberfall: the battle report", "namespace Emberfall.Rules", "public static class Rich", "public static class TextColours", "public static class TextLayout", "public static class Gauge", "[TestCase(89, \"[#########-]\")]"],
                MustNotContain = ["Sharpen.Engine", "Mathf"],
                Hint = "Each class is a lesson's: try them from memory first, then look back at 6.7.1, 6.7.2, 6.7.3 and 6.7.5 if you're stuck. Each [TestCase] row is one input and what it must give; Is.EqualTo compares two lists item by item.",
                Solution = """
                    // Emberfall: the battle report
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ReportTextTests
                    {
                        [Test]
                        public void Bold_and_colour_wrap_text_in_tags()
                        {
                            Assert.That(Rich.Bold("Ayla"), Is.EqualTo("<b>Ayla</b>"));
                            Assert.That(Rich.Colour("9 damage", TextColours.Damage), Is.EqualTo("<color=#FF4040>9 damage</color>"));
                        }

                        [TestCase("common", "#C0C0C0")]
                        [TestCase("rare", "#4060FF")]
                        [TestCase("cursed", "#C0C0C0")]
                        public void Each_rarity_has_its_colour(string rarity, string colour)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.EqualTo(colour));
                        }

                        [TestCase(0, "[----------]")]
                        [TestCase(1, "[#---------]")]
                        [TestCase(89, "[#########-]")]
                        [TestCase(90, "[##########]")]
                        public void Gauges_are_empty_only_at_0_and_full_only_at_the_top(int health, string drawn)
                        {
                            Assert.That(Gauge.Draw(health, 90, 10), Is.EqualTo(drawn));
                        }

                        [Test]
                        public void Wrapping_breaks_between_words()
                        {
                            List<string> lines = TextLayout.Wrap("Ayla follows the tracks into the Hollow Wood.", 20);

                            Assert.That(lines, Is.EqualTo(new List<string> { "Ayla follows the", "tracks into the", "Hollow Wood." }));
                        }

                        [TestCase(0, 1)]
                        [TestCase(5, 1)]
                        [TestCase(6, 2)]
                        [TestCase(15, 3)]
                        public void Pages_are_counted_rounded_up(int lines, int pages)
                        {
                            Assert.That(TextLayout.PageCount(lines, 5), Is.EqualTo(pages));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the log with filters and pages, tested",
                Prompt = """
                    Add lesson 6.7.7's log to the rules, after Gauge:

                    - The enum `LogKind`: Combat, Loot and Story.
                    - `LogEntry`: a Kind and a Text, both set by its constructor and read-only after.
                    - `BattleLog`: a list of entries and a HashSet of the kinds shown, every kind at first. `Add(kind, text)`, `IsShown(kind)`, `Toggle(kind)`, which removes the kind from the set or, if it wasn't there, adds it, and `Lines()`, the text of every entry whose kind is shown, in the order they were added, as a List with Where and Select.

                    Then the fixture `BattleLogTests`, after ReportTextTests:

                    - `Every_kind_is_shown_at_first`: IsShown is true for all three kinds of a new log.
                    - `Toggling_twice_shows_a_kind_again`: after one Toggle(LogKind.Loot), loot isn't shown; after a second, it is.
                    - `Hidden_kinds_are_left_out_and_the_rest_keep_their_order`: add combat `a blow`, loot `a pelt`, story `a sigh` and combat `a bite`, toggle loot, and Lines() is `a blow`, `a sigh` and `a bite`.
                    - `The_lines_shown_are_paged_like_any_others`: add combat lines `blow 1` to `blow 7` with a for loop, then loot `a pelt`, and toggle loot. The lines shown make 2 pages of 5, and `TextLayout.Page(lines, 2, 5)` is `blow 6` and `blow 7`.

                    ```text
                    Passed: ReportTextTests.Bold_and_colour_wrap_text_in_tags
                    Passed: ReportTextTests.Each_rarity_has_its_colour("common", "#C0C0C0")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("rare", "#4060FF")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("cursed", "#C0C0C0")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(0, "[----------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(1, "[#---------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(89, "[#########-]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(90, "[##########]")
                    Passed: ReportTextTests.Wrapping_breaks_between_words
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(0, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(5, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(6, 2)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(15, 3)
                    Passed: BattleLogTests.Every_kind_is_shown_at_first
                    Passed: BattleLogTests.Toggling_twice_shows_a_kind_again
                    Passed: BattleLogTests.Hidden_kinds_are_left_out_and_the_rest_keep_their_order
                    Passed: BattleLogTests.The_lines_shown_are_paged_like_any_others
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the battle report
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ReportTextTests
                    {
                        [Test]
                        public void Bold_and_colour_wrap_text_in_tags()
                        {
                            Assert.That(Rich.Bold("Ayla"), Is.EqualTo("<b>Ayla</b>"));
                            Assert.That(Rich.Colour("9 damage", TextColours.Damage), Is.EqualTo("<color=#FF4040>9 damage</color>"));
                        }

                        [TestCase("common", "#C0C0C0")]
                        [TestCase("rare", "#4060FF")]
                        [TestCase("cursed", "#C0C0C0")]
                        public void Each_rarity_has_its_colour(string rarity, string colour)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.EqualTo(colour));
                        }

                        [TestCase(0, "[----------]")]
                        [TestCase(1, "[#---------]")]
                        [TestCase(89, "[#########-]")]
                        [TestCase(90, "[##########]")]
                        public void Gauges_are_empty_only_at_0_and_full_only_at_the_top(int health, string drawn)
                        {
                            Assert.That(Gauge.Draw(health, 90, 10), Is.EqualTo(drawn));
                        }

                        [Test]
                        public void Wrapping_breaks_between_words()
                        {
                            List<string> lines = TextLayout.Wrap("Ayla follows the tracks into the Hollow Wood.", 20);

                            Assert.That(lines, Is.EqualTo(new List<string> { "Ayla follows the", "tracks into the", "Hollow Wood." }));
                        }

                        [TestCase(0, 1)]
                        [TestCase(5, 1)]
                        [TestCase(6, 2)]
                        [TestCase(15, 3)]
                        public void Pages_are_counted_rounded_up(int lines, int pages)
                        {
                            Assert.That(TextLayout.PageCount(lines, 5), Is.EqualTo(pages));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: ReportTextTests.Bold_and_colour_wrap_text_in_tags
                    Passed: ReportTextTests.Each_rarity_has_its_colour("common", "#C0C0C0")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("rare", "#4060FF")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("cursed", "#C0C0C0")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(0, "[----------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(1, "[#---------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(89, "[#########-]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(90, "[##########]")
                    Passed: ReportTextTests.Wrapping_breaks_between_words
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(0, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(5, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(6, 2)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(15, 3)
                    Passed: BattleLogTests.Every_kind_is_shown_at_first
                    Passed: BattleLogTests.Toggling_twice_shows_a_kind_again
                    Passed: BattleLogTests.Hidden_kinds_are_left_out_and_the_rest_keep_their_order
                    Passed: BattleLogTests.The_lines_shown_are_paged_like_any_others
                    """,
                MustContain = ["public enum LogKind", "public class LogEntry", "public class BattleLog", "_shown.Remove(kind)", ".Where(", "TextLayout.Page(lines, 2, 5)"],
                MustNotContain = ["Sharpen.Engine", "Mathf"],
                Hint = "Toggle can lean on HashSet's Remove, which gives back false when there was nothing to remove: that's the moment to Add. Lines is one line of LINQ: Where the kind is shown, Select the text, ToList.",
                Solution = """
                    // Emberfall: the battle report
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ReportTextTests
                    {
                        [Test]
                        public void Bold_and_colour_wrap_text_in_tags()
                        {
                            Assert.That(Rich.Bold("Ayla"), Is.EqualTo("<b>Ayla</b>"));
                            Assert.That(Rich.Colour("9 damage", TextColours.Damage), Is.EqualTo("<color=#FF4040>9 damage</color>"));
                        }

                        [TestCase("common", "#C0C0C0")]
                        [TestCase("rare", "#4060FF")]
                        [TestCase("cursed", "#C0C0C0")]
                        public void Each_rarity_has_its_colour(string rarity, string colour)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.EqualTo(colour));
                        }

                        [TestCase(0, "[----------]")]
                        [TestCase(1, "[#---------]")]
                        [TestCase(89, "[#########-]")]
                        [TestCase(90, "[##########]")]
                        public void Gauges_are_empty_only_at_0_and_full_only_at_the_top(int health, string drawn)
                        {
                            Assert.That(Gauge.Draw(health, 90, 10), Is.EqualTo(drawn));
                        }

                        [Test]
                        public void Wrapping_breaks_between_words()
                        {
                            List<string> lines = TextLayout.Wrap("Ayla follows the tracks into the Hollow Wood.", 20);

                            Assert.That(lines, Is.EqualTo(new List<string> { "Ayla follows the", "tracks into the", "Hollow Wood." }));
                        }

                        [TestCase(0, 1)]
                        [TestCase(5, 1)]
                        [TestCase(6, 2)]
                        [TestCase(15, 3)]
                        public void Pages_are_counted_rounded_up(int lines, int pages)
                        {
                            Assert.That(TextLayout.PageCount(lines, 5), Is.EqualTo(pages));
                        }
                    }

                    public class BattleLogTests
                    {
                        [Test]
                        public void Every_kind_is_shown_at_first()
                        {
                            BattleLog log = new BattleLog();

                            Assert.That(log.IsShown(LogKind.Combat), Is.True);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                            Assert.That(log.IsShown(LogKind.Story), Is.True);
                        }

                        [Test]
                        public void Toggling_twice_shows_a_kind_again()
                        {
                            BattleLog log = new BattleLog();

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.False);

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                        }

                        [Test]
                        public void Hidden_kinds_are_left_out_and_the_rest_keep_their_order()
                        {
                            BattleLog log = new BattleLog();
                            log.Add(LogKind.Combat, "a blow");
                            log.Add(LogKind.Loot, "a pelt");
                            log.Add(LogKind.Story, "a sigh");
                            log.Add(LogKind.Combat, "a bite");

                            log.Toggle(LogKind.Loot);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "a blow", "a sigh", "a bite" }));
                        }

                        [Test]
                        public void The_lines_shown_are_paged_like_any_others()
                        {
                            BattleLog log = new BattleLog();
                            for (int blow = 1; blow <= 7; blow++)
                            {
                                log.Add(LogKind.Combat, $"blow {blow}");
                            }

                            log.Add(LogKind.Loot, "a pelt");
                            log.Toggle(LogKind.Loot);
                            List<string> lines = log.Lines();

                            Assert.That(TextLayout.PageCount(lines.Count, 5), Is.EqualTo(2));
                            Assert.That(TextLayout.Page(lines, 2, 5), Is.EqualTo(new List<string> { "blow 6", "blow 7" }));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the report, tested",
                Prompt = """
                    Add the project's own rule, `BattleReport`, after BattleLog:

                    - Constants `StoryWidth = 40` and `LinesPerPage = 5`.
                    - A constructor taking the hero's name, health and most health, and the foe's name and most health; the foe starts at its most. Read-only fields keep the names and the most health of each; `HeroHealth` and `FoeHealth` are properties with a private set, and `Log` is a read-only property holding a new BattleLog.
                    - `Tell(story)`: Wrap the story to StoryWidth, and add each line to the log as Story, in italics.
                    - `Strike(damage)`: take the damage off the foe, never below 0, and add the Combat line `<b>Ayla</b> strikes the grey wolf: <color=#FF4040>12 damage</color>.`, built with Rich and TextColours.Damage from the names and the damage. If that leaves the foe at 0, add `The grey wolf falls.` too.
                    - `Bite(damage)`: the same for the hero, `The grey wolf bites <b>Ayla</b>: <color=#FF4040>8 damage</color>.`, and if the hero is left above 0 but at a quarter of the most or less (health × 4 <= most), add `Warning: Ayla's health is low.` in TextColours.Warning.
                    - `Drink(potion, healing)`: heal the hero, never above the most, with the line `<b>Ayla</b> drinks a healing potion: <color=#40FF40>heals 18</color>.`
                    - `Loot(item, rarity)`: the Loot line `Loot: ` followed by `[Rare] Hollow fang charm` in ForRarity's colour, the rarity with a capital letter.
                    - `Gauges()`: a List of two gauge lines, the hero's and the foe's, with the foe's name given a capital letter.
                    - `GaugeLine(name, health, max)`, static: the name padded to 10 characters with the spaces on its right, Gauge.Draw(health, max, 10), a space and `health/max`. At 0 it ends ` Down`; at a quarter or less, ` Low`, and the whole line goes in TextColours.Warning.
                    - A private static `Capital(text)`: the first letter in upper case with Substring and ToUpper, then the rest.
                    - `HollowWood()`, static: a new report for Ayla, 43 of 90, against the grey wolf, 40, then: Tell `Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.`, Strike 12, Bite 8, Drink a healing potion for 18, Strike 13, Tell `The wolf crouches low, ready to spring.`, Bite 31, Strike 15, Loot a common `Wolf pelt` and a rare `Hollow fang charm`, and Tell `Ayla binds her wounds and walks on, slower than before.`

                    Then the fixture `BattleReportTests`, after BattleLogTests, each making a new report for Ayla against the grey wolf unless it says otherwise:

                    - `A_strike_is_told_with_its_damage_in_red`: Ayla at 90 of 90; Strike(12) leaves the wolf at 28, and the first line is the strike line above.
                    - `A_bite_that_leaves_a_quarter_or_less_adds_a_warning`: Ayla at 30 of 90; Bite(8) leaves her at 22, and the second line is `<color=#FFA000>Warning: Ayla's health is low.</color>`.
                    - `The_last_blow_fells_the_foe`: Strike(45) leaves the wolf at 0, and the second line is `The grey wolf falls.`.
                    - `A_story_is_wrapped_into_lines_in_italics`: Tell the Hollow Wood's first story, and the lines are `<i>Ayla follows the tracks into the Hollow</i>` and `<i>Wood. The birds have gone quiet.</i>`.
                    - `Loot_names_its_rarity_in_words_and_in_colour`: Loot("Hollow fang charm", "rare") gives `Loot: <color=#4060FF>[Rare] Hollow fang charm</color>`.
                    - `Gauge_lines_line_up_and_say_low_or_down`: GaugeLine("Ayla", 54, 90) is `Ayla      [######----] 54/90`, GaugeLine("Ayla", 22, 90) is `<color=#FFA000>Ayla      [##--------] 22/90 Low</color>`, and GaugeLine("Grey wolf", 0, 40) is `Grey wolf [----------] 0/40 Down`.
                    - `The_Hollow_Wood_leaves_Ayla_low_and_the_wolf_down`: HollowWood() has 15 lines, Ayla at 22 and the wolf at 0.

                    ```text
                    Passed: ReportTextTests.Bold_and_colour_wrap_text_in_tags
                    Passed: ReportTextTests.Each_rarity_has_its_colour("common", "#C0C0C0")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("rare", "#4060FF")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("cursed", "#C0C0C0")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(0, "[----------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(1, "[#---------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(89, "[#########-]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(90, "[##########]")
                    Passed: ReportTextTests.Wrapping_breaks_between_words
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(0, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(5, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(6, 2)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(15, 3)
                    Passed: BattleLogTests.Every_kind_is_shown_at_first
                    Passed: BattleLogTests.Toggling_twice_shows_a_kind_again
                    Passed: BattleLogTests.Hidden_kinds_are_left_out_and_the_rest_keep_their_order
                    Passed: BattleLogTests.The_lines_shown_are_paged_like_any_others
                    Passed: BattleReportTests.A_strike_is_told_with_its_damage_in_red
                    Passed: BattleReportTests.A_bite_that_leaves_a_quarter_or_less_adds_a_warning
                    Passed: BattleReportTests.The_last_blow_fells_the_foe
                    Passed: BattleReportTests.A_story_is_wrapped_into_lines_in_italics
                    Passed: BattleReportTests.Loot_names_its_rarity_in_words_and_in_colour
                    Passed: BattleReportTests.Gauge_lines_line_up_and_say_low_or_down
                    Passed: BattleReportTests.The_Hollow_Wood_leaves_Ayla_low_and_the_wolf_down
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the battle report
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ReportTextTests
                    {
                        [Test]
                        public void Bold_and_colour_wrap_text_in_tags()
                        {
                            Assert.That(Rich.Bold("Ayla"), Is.EqualTo("<b>Ayla</b>"));
                            Assert.That(Rich.Colour("9 damage", TextColours.Damage), Is.EqualTo("<color=#FF4040>9 damage</color>"));
                        }

                        [TestCase("common", "#C0C0C0")]
                        [TestCase("rare", "#4060FF")]
                        [TestCase("cursed", "#C0C0C0")]
                        public void Each_rarity_has_its_colour(string rarity, string colour)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.EqualTo(colour));
                        }

                        [TestCase(0, "[----------]")]
                        [TestCase(1, "[#---------]")]
                        [TestCase(89, "[#########-]")]
                        [TestCase(90, "[##########]")]
                        public void Gauges_are_empty_only_at_0_and_full_only_at_the_top(int health, string drawn)
                        {
                            Assert.That(Gauge.Draw(health, 90, 10), Is.EqualTo(drawn));
                        }

                        [Test]
                        public void Wrapping_breaks_between_words()
                        {
                            List<string> lines = TextLayout.Wrap("Ayla follows the tracks into the Hollow Wood.", 20);

                            Assert.That(lines, Is.EqualTo(new List<string> { "Ayla follows the", "tracks into the", "Hollow Wood." }));
                        }

                        [TestCase(0, 1)]
                        [TestCase(5, 1)]
                        [TestCase(6, 2)]
                        [TestCase(15, 3)]
                        public void Pages_are_counted_rounded_up(int lines, int pages)
                        {
                            Assert.That(TextLayout.PageCount(lines, 5), Is.EqualTo(pages));
                        }
                    }

                    public class BattleLogTests
                    {
                        [Test]
                        public void Every_kind_is_shown_at_first()
                        {
                            BattleLog log = new BattleLog();

                            Assert.That(log.IsShown(LogKind.Combat), Is.True);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                            Assert.That(log.IsShown(LogKind.Story), Is.True);
                        }

                        [Test]
                        public void Toggling_twice_shows_a_kind_again()
                        {
                            BattleLog log = new BattleLog();

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.False);

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                        }

                        [Test]
                        public void Hidden_kinds_are_left_out_and_the_rest_keep_their_order()
                        {
                            BattleLog log = new BattleLog();
                            log.Add(LogKind.Combat, "a blow");
                            log.Add(LogKind.Loot, "a pelt");
                            log.Add(LogKind.Story, "a sigh");
                            log.Add(LogKind.Combat, "a bite");

                            log.Toggle(LogKind.Loot);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "a blow", "a sigh", "a bite" }));
                        }

                        [Test]
                        public void The_lines_shown_are_paged_like_any_others()
                        {
                            BattleLog log = new BattleLog();
                            for (int blow = 1; blow <= 7; blow++)
                            {
                                log.Add(LogKind.Combat, $"blow {blow}");
                            }

                            log.Add(LogKind.Loot, "a pelt");
                            log.Toggle(LogKind.Loot);
                            List<string> lines = log.Lines();

                            Assert.That(TextLayout.PageCount(lines.Count, 5), Is.EqualTo(2));
                            Assert.That(TextLayout.Page(lines, 2, 5), Is.EqualTo(new List<string> { "blow 6", "blow 7" }));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: ReportTextTests.Bold_and_colour_wrap_text_in_tags
                    Passed: ReportTextTests.Each_rarity_has_its_colour("common", "#C0C0C0")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("rare", "#4060FF")
                    Passed: ReportTextTests.Each_rarity_has_its_colour("cursed", "#C0C0C0")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(0, "[----------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(1, "[#---------]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(89, "[#########-]")
                    Passed: ReportTextTests.Gauges_are_empty_only_at_0_and_full_only_at_the_top(90, "[##########]")
                    Passed: ReportTextTests.Wrapping_breaks_between_words
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(0, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(5, 1)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(6, 2)
                    Passed: ReportTextTests.Pages_are_counted_rounded_up(15, 3)
                    Passed: BattleLogTests.Every_kind_is_shown_at_first
                    Passed: BattleLogTests.Toggling_twice_shows_a_kind_again
                    Passed: BattleLogTests.Hidden_kinds_are_left_out_and_the_rest_keep_their_order
                    Passed: BattleLogTests.The_lines_shown_are_paged_like_any_others
                    Passed: BattleReportTests.A_strike_is_told_with_its_damage_in_red
                    Passed: BattleReportTests.A_bite_that_leaves_a_quarter_or_less_adds_a_warning
                    Passed: BattleReportTests.The_last_blow_fells_the_foe
                    Passed: BattleReportTests.A_story_is_wrapped_into_lines_in_italics
                    Passed: BattleReportTests.Loot_names_its_rarity_in_words_and_in_colour
                    Passed: BattleReportTests.Gauge_lines_line_up_and_say_low_or_down
                    Passed: BattleReportTests.The_Hollow_Wood_leaves_Ayla_low_and_the_wolf_down
                    """,
                MustContain = ["public class BattleReport", "public static BattleReport HollowWood()", "TextLayout.Wrap(story, StoryWidth)", "Rich.Italic(line)", "TextColours.Warning", "{name,-10}"],
                MustNotContain = ["Sharpen.Engine", "Mathf"],
                Hint = "Build each coloured piece first, such as `string hurt = Rich.Colour($\"{damage} damage\", TextColours.Damage);`, then put it in the line. `{name,-10}` pads the name to 10 characters, with the spaces on the right (lesson 1.9.11). Tell is a foreach over TextLayout.Wrap(story, StoryWidth).",
                Solution = """
                    // Emberfall: the battle report
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ReportTextTests
                    {
                        [Test]
                        public void Bold_and_colour_wrap_text_in_tags()
                        {
                            Assert.That(Rich.Bold("Ayla"), Is.EqualTo("<b>Ayla</b>"));
                            Assert.That(Rich.Colour("9 damage", TextColours.Damage), Is.EqualTo("<color=#FF4040>9 damage</color>"));
                        }

                        [TestCase("common", "#C0C0C0")]
                        [TestCase("rare", "#4060FF")]
                        [TestCase("cursed", "#C0C0C0")]
                        public void Each_rarity_has_its_colour(string rarity, string colour)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.EqualTo(colour));
                        }

                        [TestCase(0, "[----------]")]
                        [TestCase(1, "[#---------]")]
                        [TestCase(89, "[#########-]")]
                        [TestCase(90, "[##########]")]
                        public void Gauges_are_empty_only_at_0_and_full_only_at_the_top(int health, string drawn)
                        {
                            Assert.That(Gauge.Draw(health, 90, 10), Is.EqualTo(drawn));
                        }

                        [Test]
                        public void Wrapping_breaks_between_words()
                        {
                            List<string> lines = TextLayout.Wrap("Ayla follows the tracks into the Hollow Wood.", 20);

                            Assert.That(lines, Is.EqualTo(new List<string> { "Ayla follows the", "tracks into the", "Hollow Wood." }));
                        }

                        [TestCase(0, 1)]
                        [TestCase(5, 1)]
                        [TestCase(6, 2)]
                        [TestCase(15, 3)]
                        public void Pages_are_counted_rounded_up(int lines, int pages)
                        {
                            Assert.That(TextLayout.PageCount(lines, 5), Is.EqualTo(pages));
                        }
                    }

                    public class BattleLogTests
                    {
                        [Test]
                        public void Every_kind_is_shown_at_first()
                        {
                            BattleLog log = new BattleLog();

                            Assert.That(log.IsShown(LogKind.Combat), Is.True);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                            Assert.That(log.IsShown(LogKind.Story), Is.True);
                        }

                        [Test]
                        public void Toggling_twice_shows_a_kind_again()
                        {
                            BattleLog log = new BattleLog();

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.False);

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                        }

                        [Test]
                        public void Hidden_kinds_are_left_out_and_the_rest_keep_their_order()
                        {
                            BattleLog log = new BattleLog();
                            log.Add(LogKind.Combat, "a blow");
                            log.Add(LogKind.Loot, "a pelt");
                            log.Add(LogKind.Story, "a sigh");
                            log.Add(LogKind.Combat, "a bite");

                            log.Toggle(LogKind.Loot);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "a blow", "a sigh", "a bite" }));
                        }

                        [Test]
                        public void The_lines_shown_are_paged_like_any_others()
                        {
                            BattleLog log = new BattleLog();
                            for (int blow = 1; blow <= 7; blow++)
                            {
                                log.Add(LogKind.Combat, $"blow {blow}");
                            }

                            log.Add(LogKind.Loot, "a pelt");
                            log.Toggle(LogKind.Loot);
                            List<string> lines = log.Lines();

                            Assert.That(TextLayout.PageCount(lines.Count, 5), Is.EqualTo(2));
                            Assert.That(TextLayout.Page(lines, 2, 5), Is.EqualTo(new List<string> { "blow 6", "blow 7" }));
                        }
                    }

                    public class BattleReportTests
                    {
                        [Test]
                        public void A_strike_is_told_with_its_damage_in_red()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Strike(12);

                            Assert.That(report.FoeHealth, Is.EqualTo(28));
                            Assert.That(report.Log.Lines()[0], Is.EqualTo("<b>Ayla</b> strikes the grey wolf: <color=#FF4040>12 damage</color>."));
                        }

                        [Test]
                        public void A_bite_that_leaves_a_quarter_or_less_adds_a_warning()
                        {
                            BattleReport report = new BattleReport("Ayla", 30, 90, "grey wolf", 40);

                            report.Bite(8);

                            Assert.That(report.HeroHealth, Is.EqualTo(22));
                            Assert.That(report.Log.Lines()[1], Is.EqualTo("<color=#FFA000>Warning: Ayla's health is low.</color>"));
                        }

                        [Test]
                        public void The_last_blow_fells_the_foe()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Strike(45);

                            Assert.That(report.FoeHealth, Is.EqualTo(0));
                            Assert.That(report.Log.Lines()[1], Is.EqualTo("The grey wolf falls."));
                        }

                        [Test]
                        public void A_story_is_wrapped_into_lines_in_italics()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");

                            Assert.That(report.Log.Lines(), Is.EqualTo(new List<string> { "<i>Ayla follows the tracks into the Hollow</i>", "<i>Wood. The birds have gone quiet.</i>" }));
                        }

                        [Test]
                        public void Loot_names_its_rarity_in_words_and_in_colour()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Loot("Hollow fang charm", "rare");

                            Assert.That(report.Log.Lines()[0], Is.EqualTo("Loot: <color=#4060FF>[Rare] Hollow fang charm</color>"));
                        }

                        [Test]
                        public void Gauge_lines_line_up_and_say_low_or_down()
                        {
                            Assert.That(BattleReport.GaugeLine("Ayla", 54, 90), Is.EqualTo("Ayla      [######----] 54/90"));
                            Assert.That(BattleReport.GaugeLine("Ayla", 22, 90), Is.EqualTo("<color=#FFA000>Ayla      [##--------] 22/90 Low</color>"));
                            Assert.That(BattleReport.GaugeLine("Grey wolf", 0, 40), Is.EqualTo("Grey wolf [----------] 0/40 Down"));
                        }

                        [Test]
                        public void The_Hollow_Wood_leaves_Ayla_low_and_the_wolf_down()
                        {
                            BattleReport report = BattleReport.HollowWood();

                            Assert.That(report.Log.Lines().Count, Is.EqualTo(15));
                            Assert.That(report.HeroHealth, Is.EqualTo(22));
                            Assert.That(report.FoeHealth, Is.EqualTo(0));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.8.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the screen",
                Prompt = """
                    Make it a Sharpen Engine program with a screen. Take the three test fixtures and `using NUnit.Framework;` out, and keep a copy of them for your PC. Then, as the Editor would build it:

                    - A Canvas; a `Title` text saying `Battle report`, with a fontSize of 48; a `BattleReportScreen` script on the canvas; then a `Gauges` text and a `Log` text, linked to the script's public `GaugesText` and `LogText`. Use lesson 5.9's AddChild helper.
                    - BattleReportScreen holds `private readonly BattleReport _report = BattleReport.HollowWood();`. Its Start checks both links, logging an error with Debug.LogError if one is missing, as earlier screens did, then calls Show.
                    - Show sets the gauges text to the two gauge lines joined with "\n", inside `<mspace=0.6em>` and `</mspace>`, and the log text to page 1 of the log's lines, LinesPerPage of them, joined with "\n".

                    The canvas prints once:

                    ```text
                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the battle report
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ReportTextTests
                    {
                        [Test]
                        public void Bold_and_colour_wrap_text_in_tags()
                        {
                            Assert.That(Rich.Bold("Ayla"), Is.EqualTo("<b>Ayla</b>"));
                            Assert.That(Rich.Colour("9 damage", TextColours.Damage), Is.EqualTo("<color=#FF4040>9 damage</color>"));
                        }

                        [TestCase("common", "#C0C0C0")]
                        [TestCase("rare", "#4060FF")]
                        [TestCase("cursed", "#C0C0C0")]
                        public void Each_rarity_has_its_colour(string rarity, string colour)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.EqualTo(colour));
                        }

                        [TestCase(0, "[----------]")]
                        [TestCase(1, "[#---------]")]
                        [TestCase(89, "[#########-]")]
                        [TestCase(90, "[##########]")]
                        public void Gauges_are_empty_only_at_0_and_full_only_at_the_top(int health, string drawn)
                        {
                            Assert.That(Gauge.Draw(health, 90, 10), Is.EqualTo(drawn));
                        }

                        [Test]
                        public void Wrapping_breaks_between_words()
                        {
                            List<string> lines = TextLayout.Wrap("Ayla follows the tracks into the Hollow Wood.", 20);

                            Assert.That(lines, Is.EqualTo(new List<string> { "Ayla follows the", "tracks into the", "Hollow Wood." }));
                        }

                        [TestCase(0, 1)]
                        [TestCase(5, 1)]
                        [TestCase(6, 2)]
                        [TestCase(15, 3)]
                        public void Pages_are_counted_rounded_up(int lines, int pages)
                        {
                            Assert.That(TextLayout.PageCount(lines, 5), Is.EqualTo(pages));
                        }
                    }

                    public class BattleLogTests
                    {
                        [Test]
                        public void Every_kind_is_shown_at_first()
                        {
                            BattleLog log = new BattleLog();

                            Assert.That(log.IsShown(LogKind.Combat), Is.True);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                            Assert.That(log.IsShown(LogKind.Story), Is.True);
                        }

                        [Test]
                        public void Toggling_twice_shows_a_kind_again()
                        {
                            BattleLog log = new BattleLog();

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.False);

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                        }

                        [Test]
                        public void Hidden_kinds_are_left_out_and_the_rest_keep_their_order()
                        {
                            BattleLog log = new BattleLog();
                            log.Add(LogKind.Combat, "a blow");
                            log.Add(LogKind.Loot, "a pelt");
                            log.Add(LogKind.Story, "a sigh");
                            log.Add(LogKind.Combat, "a bite");

                            log.Toggle(LogKind.Loot);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "a blow", "a sigh", "a bite" }));
                        }

                        [Test]
                        public void The_lines_shown_are_paged_like_any_others()
                        {
                            BattleLog log = new BattleLog();
                            for (int blow = 1; blow <= 7; blow++)
                            {
                                log.Add(LogKind.Combat, $"blow {blow}");
                            }

                            log.Add(LogKind.Loot, "a pelt");
                            log.Toggle(LogKind.Loot);
                            List<string> lines = log.Lines();

                            Assert.That(TextLayout.PageCount(lines.Count, 5), Is.EqualTo(2));
                            Assert.That(TextLayout.Page(lines, 2, 5), Is.EqualTo(new List<string> { "blow 6", "blow 7" }));
                        }
                    }

                    public class BattleReportTests
                    {
                        [Test]
                        public void A_strike_is_told_with_its_damage_in_red()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Strike(12);

                            Assert.That(report.FoeHealth, Is.EqualTo(28));
                            Assert.That(report.Log.Lines()[0], Is.EqualTo("<b>Ayla</b> strikes the grey wolf: <color=#FF4040>12 damage</color>."));
                        }

                        [Test]
                        public void A_bite_that_leaves_a_quarter_or_less_adds_a_warning()
                        {
                            BattleReport report = new BattleReport("Ayla", 30, 90, "grey wolf", 40);

                            report.Bite(8);

                            Assert.That(report.HeroHealth, Is.EqualTo(22));
                            Assert.That(report.Log.Lines()[1], Is.EqualTo("<color=#FFA000>Warning: Ayla's health is low.</color>"));
                        }

                        [Test]
                        public void The_last_blow_fells_the_foe()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Strike(45);

                            Assert.That(report.FoeHealth, Is.EqualTo(0));
                            Assert.That(report.Log.Lines()[1], Is.EqualTo("The grey wolf falls."));
                        }

                        [Test]
                        public void A_story_is_wrapped_into_lines_in_italics()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");

                            Assert.That(report.Log.Lines(), Is.EqualTo(new List<string> { "<i>Ayla follows the tracks into the Hollow</i>", "<i>Wood. The birds have gone quiet.</i>" }));
                        }

                        [Test]
                        public void Loot_names_its_rarity_in_words_and_in_colour()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Loot("Hollow fang charm", "rare");

                            Assert.That(report.Log.Lines()[0], Is.EqualTo("Loot: <color=#4060FF>[Rare] Hollow fang charm</color>"));
                        }

                        [Test]
                        public void Gauge_lines_line_up_and_say_low_or_down()
                        {
                            Assert.That(BattleReport.GaugeLine("Ayla", 54, 90), Is.EqualTo("Ayla      [######----] 54/90"));
                            Assert.That(BattleReport.GaugeLine("Ayla", 22, 90), Is.EqualTo("<color=#FFA000>Ayla      [##--------] 22/90 Low</color>"));
                            Assert.That(BattleReport.GaugeLine("Grey wolf", 0, 40), Is.EqualTo("Grey wolf [----------] 0/40 Down"));
                        }

                        [Test]
                        public void The_Hollow_Wood_leaves_Ayla_low_and_the_wolf_down()
                        {
                            BattleReport report = BattleReport.HollowWood();

                            Assert.That(report.Log.Lines().Count, Is.EqualTo(15));
                            Assert.That(report.HeroHealth, Is.EqualTo(22));
                            Assert.That(report.FoeHealth, Is.EqualTo(0));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    """,
                ExpectedOutput = """
                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.
                    """,
                MustContain = ["using Sharpen.Engine;", "public class BattleReportScreen : MonoBehaviour", "<mspace=0.6em>", "TextLayout.Page(", "BattleReport.HollowWood()"],
                MustNotContain = ["[Test", "Console.WriteLine"],
                Hint = "The set-up lines are lesson 5.9's: AddChild for each text, in the order they appear on screen. Show is two lines: string.Join(\"\\n\", ...) for the gauges, inside the mspace tags, and for TextLayout.Page(_report.Log.Lines(), 1, BattleReport.LinesPerPage).",
                Solution = """
                    // Emberfall: the battle report
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Battle report";
                    title.fontSize = 48;
                    BattleReportScreen screen = canvas.gameObject.AddComponent<BattleReportScreen>();
                    screen.GaugesText = AddChild<TextMeshProUGUI>(canvas.transform, "Gauges");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class BattleReportScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? GaugesText;
                        public TextMeshProUGUI? LogText;

                        private readonly BattleReport _report = BattleReport.HollowWood();

                        void Start()
                        {
                            if (GaugesText == null || LogText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges and the log.");
                                return;
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (GaugesText == null || LogText == null)
                            {
                                return;
                            }

                            GaugesText.text = "<mspace=0.6em>" + string.Join("\n", _report.Gauges()) + "</mspace>";
                            LogText.text = string.Join("\n", TextLayout.Page(_report.Log.Lines(), 1, BattleReport.LinesPerPage));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the filters",
                Prompt = """
                    Add the filters. Between the gauges and the log, the set-up lines add a `Filters` object with a HorizontalLayoutGroup, holding three buttons made with lesson 5.9's AddButton: `Combat`, `Loot` and `Story`, linked to the script's public `CombatButton`, `LootButton` and `StoryButton`.

                    - Start checks all five links, and wires each button to `Toggle` with its LogKind, using a lambda.
                    - `Toggle(LogKind kind)` toggles that kind in the report's log and calls Show.
                    - Show also sets each button's label with a helper, `Label(Button button, LogKind kind)`, which finds the button's TextMeshProUGUI and sets it to `Combat: on` or `Combat: off`, by whether the log shows that kind.

                    Add a `Playtest` that clicks buttons by their labels, as unit 6.6's did, and only buttons that can be used, as unit 6.1's did: a public `Root`, set to the canvas, and `Clicks`, the labels to click, one a frame. For each label it looks through the buttons under Root for one whose text matches; if that button isn't interactable it logs `Later is greyed out.` with the label, and if no button matches it logs `No button says Later.` the same way. Here it clicks `Combat: on`, `Story: on` and `Combat: off`:

                    ```text
                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    The wolf crouches low, ready to spring.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: off
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: off
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.
                    Ayla strikes the grey wolf: 13 damage.
                    The grey wolf bites Ayla: 31 damage.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the battle report
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Battle report";
                    title.fontSize = 48;
                    BattleReportScreen screen = canvas.gameObject.AddComponent<BattleReportScreen>();
                    screen.GaugesText = AddChild<TextMeshProUGUI>(canvas.transform, "Gauges");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class BattleReportScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? GaugesText;
                        public TextMeshProUGUI? LogText;

                        private readonly BattleReport _report = BattleReport.HollowWood();

                        void Start()
                        {
                            if (GaugesText == null || LogText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges and the log.");
                                return;
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (GaugesText == null || LogText == null)
                            {
                                return;
                            }

                            GaugesText.text = "<mspace=0.6em>" + string.Join("\n", _report.Gauges()) + "</mspace>";
                            LogText.text = string.Join("\n", TextLayout.Page(_report.Log.Lines(), 1, BattleReport.LinesPerPage));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    """,
                ExpectedOutput = """
                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    The wolf crouches low, ready to spring.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: off
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: off
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.
                    Ayla strikes the grey wolf: 13 damage.
                    The grey wolf bites Ayla: 31 damage.
                    """,
                MustContain = ["Toggle(LogKind.Combat)", ".IsShown(kind)", "HorizontalLayoutGroup", "class Playtest"],
                MustNotContain = ["Console.WriteLine"],
                Hint = "`$\"{kind}: on\"` writes the enum's name, so one Label method serves all three buttons. Each AddListener is a lambda with no parameters that calls Toggle with its own kind.",
                Solution = """
                    // Emberfall: the battle report
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Battle report";
                    title.fontSize = 48;
                    BattleReportScreen screen = canvas.gameObject.AddComponent<BattleReportScreen>();
                    screen.GaugesText = AddChild<TextMeshProUGUI>(canvas.transform, "Gauges");
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Combat: on", "Story: on", "Combat: off"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class BattleReportScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? GaugesText;
                        public TextMeshProUGUI? LogText;
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;

                        private readonly BattleReport _report = BattleReport.HollowWood();

                        void Start()
                        {
                            if (GaugesText == null || LogText == null || CombatButton == null || LootButton == null || StoryButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges, the log and the three filters.");
                                return;
                            }

                            CombatButton.onClick.AddListener(() => Toggle(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Toggle(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Toggle(LogKind.Story));
                            Show();
                        }

                        private void Toggle(LogKind kind)
                        {
                            _report.Log.Toggle(kind);
                            Show();
                        }

                        private void Show()
                        {
                            if (GaugesText == null || LogText == null || CombatButton == null || LootButton == null || StoryButton == null)
                            {
                                return;
                            }

                            GaugesText.text = "<mspace=0.6em>" + string.Join("\n", _report.Gauges()) + "</mspace>";
                            LogText.text = string.Join("\n", TextLayout.Page(_report.Log.Lines(), 1, BattleReport.LinesPerPage));
                            Label(CombatButton, LogKind.Combat);
                            Label(LootButton, LogKind.Loot);
                            Label(StoryButton, LogKind.Story);
                        }

                        private void Label(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = _report.Log.IsShown(kind) ? $"{kind}: on" : $"{kind}: off";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.7.8.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: the pages",
                Prompt = """
                    Add the pages. Under the log, the set-up lines add a `Pages` object with a HorizontalLayoutGroup holding an `Earlier` button, a `Page` text and a `Later` button, linked to the script's public `EarlierButton`, `PageText` and `LaterButton`.

                    - The script keeps `private int _page = 1;`. Start checks all eight links and wires Earlier and Later to `Turn(-1)` and `Turn(1)`.
                    - `Turn(int pages)` clamps `_page + pages` from 1 to the page count with Mathf.Clamp, then calls Show. A private `PageCount()` asks TextLayout.PageCount for the log's lines shown, at LinesPerPage.
                    - Toggle now goes back to page 1 before it calls Show, because the page it was on may not exist any more.
                    - Show puts page `_page` of the lines in the log, sets the page text to `Page 1 of 3` and the like, and makes Earlier interactable only after page 1 and Later only before the last page.

                    The playtest clicks `Later`, `Later`, `Later`, `Combat: on` and `Later`:

                    ```text
                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.
                    [-] Earlier  Page 1 of 3  [4] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla strikes the grey wolf: 13 damage.
                    The wolf crouches low, ready to spring.
                    The grey wolf bites Ayla: 31 damage.
                    Warning: Ayla's health is low.
                    Ayla strikes the grey wolf: 15 damage.
                    [4] Earlier  Page 2 of 3  [5] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    The grey wolf falls.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm
                    Ayla binds her wounds and walks on,
                    slower than before.
                    [4] Earlier  Page 3 of 3  [-] Later
                    Later is greyed out.

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    The wolf crouches low, ready to spring.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm
                    [-] Earlier  Page 1 of 2  [4] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla binds her wounds and walks on,
                    slower than before.
                    [4] Earlier  Page 2 of 2  [-] Later
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the battle report
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Battle report";
                    title.fontSize = 48;
                    BattleReportScreen screen = canvas.gameObject.AddComponent<BattleReportScreen>();
                    screen.GaugesText = AddChild<TextMeshProUGUI>(canvas.transform, "Gauges");
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Combat: on", "Story: on", "Combat: off"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class BattleReportScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? GaugesText;
                        public TextMeshProUGUI? LogText;
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;

                        private readonly BattleReport _report = BattleReport.HollowWood();

                        void Start()
                        {
                            if (GaugesText == null || LogText == null || CombatButton == null || LootButton == null || StoryButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges, the log and the three filters.");
                                return;
                            }

                            CombatButton.onClick.AddListener(() => Toggle(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Toggle(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Toggle(LogKind.Story));
                            Show();
                        }

                        private void Toggle(LogKind kind)
                        {
                            _report.Log.Toggle(kind);
                            Show();
                        }

                        private void Show()
                        {
                            if (GaugesText == null || LogText == null || CombatButton == null || LootButton == null || StoryButton == null)
                            {
                                return;
                            }

                            GaugesText.text = "<mspace=0.6em>" + string.Join("\n", _report.Gauges()) + "</mspace>";
                            LogText.text = string.Join("\n", TextLayout.Page(_report.Log.Lines(), 1, BattleReport.LinesPerPage));
                            Label(CombatButton, LogKind.Combat);
                            Label(LootButton, LogKind.Loot);
                            Label(StoryButton, LogKind.Story);
                        }

                        private void Label(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = _report.Log.IsShown(kind) ? $"{kind}: on" : $"{kind}: off";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    """,
                ExpectedOutput = """
                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.
                    [-] Earlier  Page 1 of 3  [4] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla strikes the grey wolf: 13 damage.
                    The wolf crouches low, ready to spring.
                    The grey wolf bites Ayla: 31 damage.
                    Warning: Ayla's health is low.
                    Ayla strikes the grey wolf: 15 damage.
                    [4] Earlier  Page 2 of 3  [5] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    The grey wolf falls.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm
                    Ayla binds her wounds and walks on,
                    slower than before.
                    [4] Earlier  Page 3 of 3  [-] Later
                    Later is greyed out.

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    The wolf crouches low, ready to spring.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm
                    [-] Earlier  Page 1 of 2  [4] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla binds her wounds and walks on,
                    slower than before.
                    [4] Earlier  Page 2 of 2  [-] Later
                    """,
                MustContain = ["Mathf.Clamp(", ".interactable =", "TextLayout.PageCount(", "\"Pages\""],
                MustNotContain = ["Console.WriteLine"],
                Hint = "Turn is two lines, as in project 6.3.8, but pages here count from 1. Show's buttons: `EarlierButton.interactable = _page > 1;` and `LaterButton.interactable = _page < PageCount();`. The playtest's third Later finds Later greyed out, so nothing changes and it logs why.",
                Solution = """
                    // Emberfall: the battle report
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Battle report";
                    title.fontSize = 48;
                    BattleReportScreen screen = canvas.gameObject.AddComponent<BattleReportScreen>();
                    screen.GaugesText = AddChild<TextMeshProUGUI>(canvas.transform, "Gauges");
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Transform pages = AddChild<HorizontalLayoutGroup>(canvas.transform, "Pages").transform;
                    screen.EarlierButton = AddButton(pages, "Earlier");
                    screen.PageText = AddChild<TextMeshProUGUI>(pages, "Page");
                    screen.LaterButton = AddButton(pages, "Later");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Later", "Later", "Later", "Combat: on", "Later"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class BattleReportScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? GaugesText;
                        public TextMeshProUGUI? LogText;
                        public TextMeshProUGUI? PageText;
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;
                        public Button? EarlierButton;
                        public Button? LaterButton;

                        private readonly BattleReport _report = BattleReport.HollowWood();
                        private int _page = 1;

                        void Start()
                        {
                            if (GaugesText == null || LogText == null || PageText == null || CombatButton == null || LootButton == null
                                || StoryButton == null || EarlierButton == null || LaterButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges, the log, the page label and all five buttons.");
                                return;
                            }

                            CombatButton.onClick.AddListener(() => Toggle(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Toggle(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Toggle(LogKind.Story));
                            EarlierButton.onClick.AddListener(() => Turn(-1));
                            LaterButton.onClick.AddListener(() => Turn(1));
                            Show();
                        }

                        private void Toggle(LogKind kind)
                        {
                            _report.Log.Toggle(kind);
                            _page = 1;
                            Show();
                        }

                        private void Turn(int pages)
                        {
                            _page = Mathf.Clamp(_page + pages, 1, PageCount());
                            Show();
                        }

                        private int PageCount() => TextLayout.PageCount(_report.Log.Lines().Count, BattleReport.LinesPerPage);

                        private void Show()
                        {
                            if (GaugesText == null || LogText == null || PageText == null || CombatButton == null || LootButton == null
                                || StoryButton == null || EarlierButton == null || LaterButton == null)
                            {
                                return;
                            }

                            GaugesText.text = "<mspace=0.6em>" + string.Join("\n", _report.Gauges()) + "</mspace>";
                            LogText.text = string.Join("\n", TextLayout.Page(_report.Log.Lines(), _page, BattleReport.LinesPerPage));
                            PageText.text = $"Page {_page} of {PageCount()}";
                            Label(CombatButton, LogKind.Combat);
                            Label(LootButton, LogKind.Loot);
                            Label(StoryButton, LogKind.Story);
                            EarlierButton.interactable = _page > 1;
                            LaterButton.interactable = _page < PageCount();
                        }

                        private void Label(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = _report.Log.IsShown(kind) ? $"{kind}: on" : $"{kind}: off";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.7.8.pc1",
                Title = "The report's rules and tests",
                Steps = """
                    1. Open Emberfall from Unity Hub, and the Test Runner with Window > General > Test Runner.
                    2. Click Assets/Scripts/Rules. Make three MonoBehaviour Scripts, and replace everything in each with its file below: ReportText with the first, which holds Rich, TextColours, TextLayout and Gauge; BattleLog with the second; and BattleReport with the third. They're your step 3's rules, with the usings Unity needs.
                    3. Click Assets/Scripts/Tests. Choose Assets > Create > Testing > C# Test Script three times, to make ReportTextTests, BattleLogTests and BattleReportTests, and replace everything in each with the fourth, fifth and sixth files: your step 3's tests.
                    4. Save everything, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using System;
                    using System.Collections.Generic;
                    using System.Linq;

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using System.Linq;

                    namespace Emberfall.Rules
                    {
                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ReportTextTests
                    {
                        [Test]
                        public void Bold_and_colour_wrap_text_in_tags()
                        {
                            Assert.That(Rich.Bold("Ayla"), Is.EqualTo("<b>Ayla</b>"));
                            Assert.That(Rich.Colour("9 damage", TextColours.Damage), Is.EqualTo("<color=#FF4040>9 damage</color>"));
                        }

                        [TestCase("common", "#C0C0C0")]
                        [TestCase("rare", "#4060FF")]
                        [TestCase("cursed", "#C0C0C0")]
                        public void Each_rarity_has_its_colour(string rarity, string colour)
                        {
                            Assert.That(TextColours.ForRarity(rarity), Is.EqualTo(colour));
                        }

                        [TestCase(0, "[----------]")]
                        [TestCase(1, "[#---------]")]
                        [TestCase(89, "[#########-]")]
                        [TestCase(90, "[##########]")]
                        public void Gauges_are_empty_only_at_0_and_full_only_at_the_top(int health, string drawn)
                        {
                            Assert.That(Gauge.Draw(health, 90, 10), Is.EqualTo(drawn));
                        }

                        [Test]
                        public void Wrapping_breaks_between_words()
                        {
                            List<string> lines = TextLayout.Wrap("Ayla follows the tracks into the Hollow Wood.", 20);

                            Assert.That(lines, Is.EqualTo(new List<string> { "Ayla follows the", "tracks into the", "Hollow Wood." }));
                        }

                        [TestCase(0, 1)]
                        [TestCase(5, 1)]
                        [TestCase(6, 2)]
                        [TestCase(15, 3)]
                        public void Pages_are_counted_rounded_up(int lines, int pages)
                        {
                            Assert.That(TextLayout.PageCount(lines, 5), Is.EqualTo(pages));
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class BattleLogTests
                    {
                        [Test]
                        public void Every_kind_is_shown_at_first()
                        {
                            BattleLog log = new BattleLog();

                            Assert.That(log.IsShown(LogKind.Combat), Is.True);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                            Assert.That(log.IsShown(LogKind.Story), Is.True);
                        }

                        [Test]
                        public void Toggling_twice_shows_a_kind_again()
                        {
                            BattleLog log = new BattleLog();

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.False);

                            log.Toggle(LogKind.Loot);
                            Assert.That(log.IsShown(LogKind.Loot), Is.True);
                        }

                        [Test]
                        public void Hidden_kinds_are_left_out_and_the_rest_keep_their_order()
                        {
                            BattleLog log = new BattleLog();
                            log.Add(LogKind.Combat, "a blow");
                            log.Add(LogKind.Loot, "a pelt");
                            log.Add(LogKind.Story, "a sigh");
                            log.Add(LogKind.Combat, "a bite");

                            log.Toggle(LogKind.Loot);

                            Assert.That(log.Lines(), Is.EqualTo(new List<string> { "a blow", "a sigh", "a bite" }));
                        }

                        [Test]
                        public void The_lines_shown_are_paged_like_any_others()
                        {
                            BattleLog log = new BattleLog();
                            for (int blow = 1; blow <= 7; blow++)
                            {
                                log.Add(LogKind.Combat, $"blow {blow}");
                            }

                            log.Add(LogKind.Loot, "a pelt");
                            log.Toggle(LogKind.Loot);
                            List<string> lines = log.Lines();

                            Assert.That(TextLayout.PageCount(lines.Count, 5), Is.EqualTo(2));
                            Assert.That(TextLayout.Page(lines, 2, 5), Is.EqualTo(new List<string> { "blow 6", "blow 7" }));
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class BattleReportTests
                    {
                        [Test]
                        public void A_strike_is_told_with_its_damage_in_red()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Strike(12);

                            Assert.That(report.FoeHealth, Is.EqualTo(28));
                            Assert.That(report.Log.Lines()[0], Is.EqualTo("<b>Ayla</b> strikes the grey wolf: <color=#FF4040>12 damage</color>."));
                        }

                        [Test]
                        public void A_bite_that_leaves_a_quarter_or_less_adds_a_warning()
                        {
                            BattleReport report = new BattleReport("Ayla", 30, 90, "grey wolf", 40);

                            report.Bite(8);

                            Assert.That(report.HeroHealth, Is.EqualTo(22));
                            Assert.That(report.Log.Lines()[1], Is.EqualTo("<color=#FFA000>Warning: Ayla's health is low.</color>"));
                        }

                        [Test]
                        public void The_last_blow_fells_the_foe()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Strike(45);

                            Assert.That(report.FoeHealth, Is.EqualTo(0));
                            Assert.That(report.Log.Lines()[1], Is.EqualTo("The grey wolf falls."));
                        }

                        [Test]
                        public void A_story_is_wrapped_into_lines_in_italics()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");

                            Assert.That(report.Log.Lines(), Is.EqualTo(new List<string> { "<i>Ayla follows the tracks into the Hollow</i>", "<i>Wood. The birds have gone quiet.</i>" }));
                        }

                        [Test]
                        public void Loot_names_its_rarity_in_words_and_in_colour()
                        {
                            BattleReport report = new BattleReport("Ayla", 90, 90, "grey wolf", 40);

                            report.Loot("Hollow fang charm", "rare");

                            Assert.That(report.Log.Lines()[0], Is.EqualTo("Loot: <color=#4060FF>[Rare] Hollow fang charm</color>"));
                        }

                        [Test]
                        public void Gauge_lines_line_up_and_say_low_or_down()
                        {
                            Assert.That(BattleReport.GaugeLine("Ayla", 54, 90), Is.EqualTo("Ayla      [######----] 54/90"));
                            Assert.That(BattleReport.GaugeLine("Ayla", 22, 90), Is.EqualTo("<color=#FFA000>Ayla      [##--------] 22/90 Low</color>"));
                            Assert.That(BattleReport.GaugeLine("Grey wolf", 0, 40), Is.EqualTo("Grey wolf [----------] 0/40 Down"));
                        }

                        [Test]
                        public void The_Hollow_Wood_leaves_Ayla_low_and_the_wolf_down()
                        {
                            BattleReport report = BattleReport.HollowWood();

                            Assert.That(report.Log.Lines().Count, Is.EqualTo(15));
                            Assert.That(report.HeroHealth, Is.EqualTo(22));
                            Assert.That(report.FoeHealth, Is.EqualTo(0));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists ReportTextTests, BattleLogTests and BattleReportTests under Emberfall.Tests, twenty-four tests in all, counting each [TestCase] row, and Run All turns every one green, with Emberfall's tests from earlier units.
                    """,
                Troubleshooting = """
                    - Red errors about MonoBehaviour in a rules file: Unity's template is still in it. Replace everything in the file.
                    - `The type or namespace name 'List<>' could not be found`: a file is missing `using System.Collections.Generic;`.
                    - `'List<string>' does not contain a definition for 'Skip'`, or for 'Where': ReportText.cs or BattleLog.cs is missing `using System.Linq;`.
                    - `The name 'Math' does not exist in the current context`: ReportText.cs or BattleReport.cs is missing `using System;`.
                    - Gauge_lines_line_up_and_say_low_or_down fails with a line that has its spaces in the wrong place: the padding in GaugeLine is `{name,10}`, which sits the name on the right. It needs the minus: `{name,-10}`.
                    """,
            },
            new PcTask
            {
                Id = "6.7.8.pc2",
                Title = "The report's screen script",
                Steps = """
                    1. Click Assets/Scripts/Game. Make a MonoBehaviour Script called BattleReportScreen, and replace everything in it with the code below: your step 6's screen, as Unity has it, with private serialized fields. Its links are checked once, in Start, and the buttons are only wired once they're all there, so Show can't run without them.
                    2. Save, switch to Unity, and check the Console window has no red errors.

                    ```
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class BattleReportScreen : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _gaugesText;
                        [SerializeField] private TextMeshProUGUI _logText;
                        [SerializeField] private TextMeshProUGUI _pageText;
                        [SerializeField] private Button _combatButton;
                        [SerializeField] private Button _lootButton;
                        [SerializeField] private Button _storyButton;
                        [SerializeField] private Button _earlierButton;
                        [SerializeField] private Button _laterButton;

                        private readonly BattleReport _report = BattleReport.HollowWood();
                        private int _page = 1;

                        void Start()
                        {
                            if (_gaugesText == null || _logText == null || _pageText == null || _combatButton == null || _lootButton == null
                                || _storyButton == null || _earlierButton == null || _laterButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges, the log, the page label and all five buttons.");
                                return;
                            }

                            _combatButton.onClick.AddListener(() => Toggle(LogKind.Combat));
                            _lootButton.onClick.AddListener(() => Toggle(LogKind.Loot));
                            _storyButton.onClick.AddListener(() => Toggle(LogKind.Story));
                            _earlierButton.onClick.AddListener(() => Turn(-1));
                            _laterButton.onClick.AddListener(() => Turn(1));
                            Show();
                        }

                        private void Toggle(LogKind kind)
                        {
                            _report.Log.Toggle(kind);
                            _page = 1;
                            Show();
                        }

                        private void Turn(int pages)
                        {
                            _page = Mathf.Clamp(_page + pages, 1, PageCount());
                            Show();
                        }

                        private int PageCount() => TextLayout.PageCount(_report.Log.Lines().Count, BattleReport.LinesPerPage);

                        private void Show()
                        {
                            _gaugesText.text = "<mspace=0.6em>" + string.Join("\n", _report.Gauges()) + "</mspace>";
                            _logText.text = string.Join("\n", TextLayout.Page(_report.Log.Lines(), _page, BattleReport.LinesPerPage));
                            _pageText.text = $"Page {_page} of {PageCount()}";
                            Label(_combatButton, LogKind.Combat);
                            Label(_lootButton, LogKind.Loot);
                            Label(_storyButton, LogKind.Story);
                            _earlierButton.interactable = _page > 1;
                            _laterButton.interactable = _page < PageCount();
                        }

                        private void Label(Button button, LogKind kind)
                        {
                            TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = _report.Log.IsShown(kind) ? $"{kind}: on" : $"{kind}: off";
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets/Scripts/Game holds BattleReportScreen beside Emberfall's other screens, and the Console window has no red errors: Emberfall.Game already lists Emberfall.Rules, Unity.TextMeshPro and UnityEngine.UI.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'BattleReport' could not be found`: the first task's BattleReport.cs is missing from Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - `The type or namespace name 'TextMeshProUGUI' could not be found`: the file is missing `using TMPro;`.
                    - `The type or namespace name 'Button' could not be found`: it's missing `using UnityEngine.UI;`.
                    """,
            },
            new PcTask
            {
                Id = "6.7.8.pc3",
                Title = "The Battle Report scene",
                Steps = """
                    1. In Assets/Scenes, make a new scene called Battle Report, and open it.
                    2. Choose GameObject > UI (Canvas) > Text - TextMeshPro. Rename it Title, type Battle report into its Text Input, and give it a Width of 800, a Pos Y of 260 and a Font Size of 48.
                    3. Click Canvas and choose GameObject > UI (Canvas) > Text - TextMeshPro again. Rename it Gauges, and give it a Width of 800, a Height of 80, a Pos Y of 180 and a Font Size of 28.
                    4. Right-click Canvas and choose Create Empty. Rename it Filters, set its Width to 700, Height to 50 and Pos Y to 110, then Add Component > Layout > Horizontal Layout Group, with Spacing 20. Right-click Filters and add three buttons with UI (Canvas) > Button - TextMeshPro, renamed Combat, Loot and Story. Their labels can stay as they are: the script writes them.
                    5. Click Canvas and add another Text - TextMeshPro. Rename it Log, and give it a Width of 800, a Height of 260, a Pos Y of -40 and a Font Size of 24.
                    6. Right-click Canvas and choose Create Empty. Rename it Pages, set its Width to 600, Height to 50 and Pos Y to -220, and give it a Horizontal Layout Group with Spacing 20. Right-click Pages and add, in this order, a Button - TextMeshPro renamed and labelled Earlier, a Text - TextMeshPro renamed Page, and a Button - TextMeshPro renamed and labelled Later.
                    7. Click Canvas, add BattleReportScreen, and drag Gauges, Log, Page, Combat, Loot, Story, Earlier and Later onto its eight boxes. Save the scene.
                    8. Make sure Clear on Play is on. Press Play. Click Later twice, then Combat: on, then Later, then Story: on. Stop.
                    """,
                Expected = """
                    The screen opens with Battle report, then the two gauge lines: Ayla's in orange, ending `22/90 Low`, and the grey wolf's ending `0/40 Down`, their gauges starting in the same column because `<mspace>` gives every character the same width. Under the filters, `Combat: on`, `Loot: on` and `Story: on`, the log shows page 1 of 3: the story in italics, Ayla's name in bold, the damage in red and the heal in green, with Earlier greyed out. Later shows page 2, with the orange warning, then page 3, with the grey pelt and the blue charm, and Later greys out. Combat: on turns to `Combat: off` and goes back to page 1 of 2, with only the story and the loot. Later shows the last two lines of the story; Story: on turns to `Story: off`, leaving only the two loot lines on page 1 of 1, with both Earlier and Later greyed out. The Console window stays empty.
                    """,
                Troubleshooting = """
                    - `Canvas is missing a link`, from the script on Canvas: a box in the Inspector is empty. Drag the right object onto it.
                    - Clicks do nothing at all: the scene has no EventSystem. Choose GameObject > UI (Canvas) > Event System, and replace the input module if offered, as in lesson 5.9.3.
                    - Tags show as they're written, such as `<b>Ayla</b>`: that text's Rich Text box is cleared in its Extra Settings. Tick it.
                    - The gauges don't start in the same column: the script's `<mspace=0.6em>` is missing. If they line up but look cramped or stretched, try a slightly different width, such as 0.7em.
                    - A log line breaks in two: the text box is too narrow for it. Check Log's Width is 800, or make its Font Size smaller.
                    - The buttons stack instead of sitting side by side: the Horizontal Layout Group is on the wrong object. It belongs on Filters and on Pages.
                    """,
            },
            new PcTask
            {
                Id = "6.7.8.pc4",
                Title = "Every test, then commit and push",
                Steps = """
                    1. In the Test Runner, click Run All in the EditMode tab, then in the PlayMode tab. Every tick must be green.
                    2. Close Unity. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    3. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add the battle report: a coloured, filtered log, health gauges and pages"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    Both tabs are all green. The first git status lists, as untracked, ReportText.cs, BattleLog.cs and BattleReport.cs in Assets/Scripts/Rules, ReportTextTests.cs, BattleLogTests.cs and BattleReportTests.cs in Assets/Scripts/Tests, BattleReportScreen.cs in Assets/Scripts/Game, and Assets/Scenes/Battle Report.unity, each with its .meta file. The second lists them all under Changes to be committed. git push ends with `main -> main`, and git log --oneline shows the new commit at the top. Emberfall has its battle report.
                    """,
                Troubleshooting = """
                    - A test fails in step 1: don't commit. Read the failure, fix the rule or the test, whichever is wrong, and run everything again.
                    - A .cs or .unity file is listed without its .meta file: Unity hadn't finished saving. Open Emberfall, choose File > Save Project, close it, and add again.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.7.8.d1",
                Prompt = """
                    A player reads to the last page, then switches combat off, and the log goes blank. The last screen prints:

                    ```text
                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    [4] Earlier  Page 3 of 2  [-] Later
                    ```

                    There are only 2 pages of story and loot, but the screen is still on page 3, which is empty. Nothing crashes, and the rules' tests all pass: the mistake is in the screen. Fix it so that clicking a filter goes back to page 1, and the playtest prints:

                    ```text
                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.
                    [-] Earlier  Page 1 of 3  [4] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla strikes the grey wolf: 13 damage.
                    The wolf crouches low, ready to spring.
                    The grey wolf bites Ayla: 31 damage.
                    Warning: Ayla's health is low.
                    Ayla strikes the grey wolf: 15 damage.
                    [4] Earlier  Page 2 of 3  [5] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    The grey wolf falls.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm
                    Ayla binds her wounds and walks on,
                    slower than before.
                    [4] Earlier  Page 3 of 3  [-] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    The wolf crouches low, ready to spring.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm
                    [-] Earlier  Page 1 of 2  [4] Later
                    ```
                    """,
                BrokenCode = """
                    // Emberfall: the battle report
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Battle report";
                    title.fontSize = 48;
                    BattleReportScreen screen = canvas.gameObject.AddComponent<BattleReportScreen>();
                    screen.GaugesText = AddChild<TextMeshProUGUI>(canvas.transform, "Gauges");
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Transform pages = AddChild<HorizontalLayoutGroup>(canvas.transform, "Pages").transform;
                    screen.EarlierButton = AddButton(pages, "Earlier");
                    screen.PageText = AddChild<TextMeshProUGUI>(pages, "Page");
                    screen.LaterButton = AddButton(pages, "Later");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Later", "Later", "Combat: on"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class BattleReportScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? GaugesText;
                        public TextMeshProUGUI? LogText;
                        public TextMeshProUGUI? PageText;
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;
                        public Button? EarlierButton;
                        public Button? LaterButton;

                        private readonly BattleReport _report = BattleReport.HollowWood();
                        private int _page = 1;

                        void Start()
                        {
                            if (GaugesText == null || LogText == null || PageText == null || CombatButton == null || LootButton == null
                                || StoryButton == null || EarlierButton == null || LaterButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges, the log, the page label and all five buttons.");
                                return;
                            }

                            CombatButton.onClick.AddListener(() => Toggle(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Toggle(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Toggle(LogKind.Story));
                            EarlierButton.onClick.AddListener(() => Turn(-1));
                            LaterButton.onClick.AddListener(() => Turn(1));
                            Show();
                        }

                        private void Toggle(LogKind kind)
                        {
                            _report.Log.Toggle(kind);
                            Show();
                        }

                        private void Turn(int pages)
                        {
                            _page = Mathf.Clamp(_page + pages, 1, PageCount());
                            Show();
                        }

                        private int PageCount() => TextLayout.PageCount(_report.Log.Lines().Count, BattleReport.LinesPerPage);

                        private void Show()
                        {
                            if (GaugesText == null || LogText == null || PageText == null || CombatButton == null || LootButton == null
                                || StoryButton == null || EarlierButton == null || LaterButton == null)
                            {
                                return;
                            }

                            GaugesText.text = "<mspace=0.6em>" + string.Join("\n", _report.Gauges()) + "</mspace>";
                            LogText.text = string.Join("\n", TextLayout.Page(_report.Log.Lines(), _page, BattleReport.LinesPerPage));
                            PageText.text = $"Page {_page} of {PageCount()}";
                            Label(CombatButton, LogKind.Combat);
                            Label(LootButton, LogKind.Loot);
                            Label(StoryButton, LogKind.Story);
                            EarlierButton.interactable = _page > 1;
                            LaterButton.interactable = _page < PageCount();
                        }

                        private void Label(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = _report.Log.IsShown(kind) ? $"{kind}: on" : $"{kind}: off";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    """,
                ExpectedOutput = """
                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    Ayla strikes the grey wolf: 12 damage.
                    The grey wolf bites Ayla: 8 damage.
                    Ayla drinks a healing potion: heals 18.
                    [-] Earlier  Page 1 of 3  [4] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    Ayla strikes the grey wolf: 13 damage.
                    The wolf crouches low, ready to spring.
                    The grey wolf bites Ayla: 31 damage.
                    Warning: Ayla's health is low.
                    Ayla strikes the grey wolf: 15 damage.
                    [4] Earlier  Page 2 of 3  [5] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: on  [2] Loot: on  [3] Story: on
                    The grey wolf falls.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm
                    Ayla binds her wounds and walks on,
                    slower than before.
                    [4] Earlier  Page 3 of 3  [-] Later

                    -- Battle report --
                    Ayla      [##--------] 22/90 Low
                    Grey wolf [----------] 0/40 Down
                    [1] Combat: off  [2] Loot: on  [3] Story: on
                    Ayla follows the tracks into the Hollow
                    Wood. The birds have gone quiet.
                    The wolf crouches low, ready to spring.
                    Loot: [Common] Wolf pelt
                    Loot: [Rare] Hollow fang charm
                    [-] Earlier  Page 1 of 2  [4] Later
                    """,
                Hint = "A filter changes how many pages the log has. Which of the script's methods runs when a filter is clicked, and what does it leave the page as?",
                Solution = """
                    // Emberfall: the battle report
                    using System.Collections;
                    using Emberfall.Rules;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Battle report";
                    title.fontSize = 48;
                    BattleReportScreen screen = canvas.gameObject.AddComponent<BattleReportScreen>();
                    screen.GaugesText = AddChild<TextMeshProUGUI>(canvas.transform, "Gauges");
                    Transform filters = AddChild<HorizontalLayoutGroup>(canvas.transform, "Filters").transform;
                    screen.CombatButton = AddButton(filters, "Combat");
                    screen.LootButton = AddButton(filters, "Loot");
                    screen.StoryButton = AddButton(filters, "Story");
                    screen.LogText = AddChild<TextMeshProUGUI>(canvas.transform, "Log");
                    Transform pages = AddChild<HorizontalLayoutGroup>(canvas.transform, "Pages").transform;
                    screen.EarlierButton = AddButton(pages, "Earlier");
                    screen.PageText = AddChild<TextMeshProUGUI>(pages, "Page");
                    screen.LaterButton = AddButton(pages, "Later");
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Root = canvas.transform;
                    playtest.Clicks = ["Later", "Later", "Combat: on"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class BattleReportScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? GaugesText;
                        public TextMeshProUGUI? LogText;
                        public TextMeshProUGUI? PageText;
                        public Button? CombatButton;
                        public Button? LootButton;
                        public Button? StoryButton;
                        public Button? EarlierButton;
                        public Button? LaterButton;

                        private readonly BattleReport _report = BattleReport.HollowWood();
                        private int _page = 1;

                        void Start()
                        {
                            if (GaugesText == null || LogText == null || PageText == null || CombatButton == null || LootButton == null
                                || StoryButton == null || EarlierButton == null || LaterButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the gauges, the log, the page label and all five buttons.");
                                return;
                            }

                            CombatButton.onClick.AddListener(() => Toggle(LogKind.Combat));
                            LootButton.onClick.AddListener(() => Toggle(LogKind.Loot));
                            StoryButton.onClick.AddListener(() => Toggle(LogKind.Story));
                            EarlierButton.onClick.AddListener(() => Turn(-1));
                            LaterButton.onClick.AddListener(() => Turn(1));
                            Show();
                        }

                        private void Toggle(LogKind kind)
                        {
                            _report.Log.Toggle(kind);
                            _page = 1;
                            Show();
                        }

                        private void Turn(int pages)
                        {
                            _page = Mathf.Clamp(_page + pages, 1, PageCount());
                            Show();
                        }

                        private int PageCount() => TextLayout.PageCount(_report.Log.Lines().Count, BattleReport.LinesPerPage);

                        private void Show()
                        {
                            if (GaugesText == null || LogText == null || PageText == null || CombatButton == null || LootButton == null
                                || StoryButton == null || EarlierButton == null || LaterButton == null)
                            {
                                return;
                            }

                            GaugesText.text = "<mspace=0.6em>" + string.Join("\n", _report.Gauges()) + "</mspace>";
                            LogText.text = string.Join("\n", TextLayout.Page(_report.Log.Lines(), _page, BattleReport.LinesPerPage));
                            PageText.text = $"Page {_page} of {PageCount()}";
                            Label(CombatButton, LogKind.Combat);
                            Label(LootButton, LogKind.Loot);
                            Label(StoryButton, LogKind.Story);
                            EarlierButton.interactable = _page > 1;
                            LaterButton.interactable = _page < PageCount();
                        }

                        private void Label(Button button, LogKind kind)
                        {
                            TextMeshProUGUI? label = button.GetComponentInChildren<TextMeshProUGUI>();
                            if (label != null)
                            {
                                label.text = _report.Log.IsShown(kind) ? $"{kind}: on" : $"{kind}: off";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Transform? Root;
                        public string[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (string label in Clicks)
                            {
                                yield return null;
                                Click(label);
                            }
                        }

                        private void Click(string label)
                        {
                            if (Root == null)
                            {
                                return;
                            }

                            foreach (Button button in Root.GetComponentsInChildren<Button>())
                            {
                                if (button.GetComponentInChildren<TextMeshProUGUI>()?.text == label)
                                {
                                    if (button.interactable)
                                    {
                                        button.onClick.Invoke();
                                    }
                                    else
                                    {
                                        Debug.Log($"{label} is greyed out.");
                                    }

                                    return;
                                }
                            }

                            Debug.Log($"No button says {label}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rich
                        {
                            public static string Bold(string text) => $"<b>{text}</b>";

                            public static string Italic(string text) => $"<i>{text}</i>";

                            public static string Colour(string text, string colour) => $"<color={colour}>{text}</color>";

                            public static string Size(string text, int percent) => $"<size={percent}%>{text}</size>";
                        }

                        public static class TextColours
                        {
                            public const string Damage = "#FF4040";
                            public const string Healing = "#40FF40";
                            public const string Warning = "#FFA000";
                            public const string Common = "#C0C0C0";
                            public const string Uncommon = "#40E0FF";
                            public const string Rare = "#4060FF";
                            public const string Epic = "#C040FF";

                            public static string ForRarity(string rarity) => rarity switch
                            {
                                "uncommon" => Uncommon,
                                "rare" => Rare,
                                "epic" => Epic,
                                _ => Common,
                            };
                        }

                        public static class TextLayout
                        {
                            public static List<string> Wrap(string text, int width)
                            {
                                List<string> lines = new List<string>();
                                string line = "";
                                foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (line.Length == 0)
                                    {
                                        line = word;
                                    }
                                    else if (line.Length + 1 + word.Length <= width)
                                    {
                                        line += " " + word;
                                    }
                                    else
                                    {
                                        lines.Add(line);
                                        line = word;
                                    }
                                }

                                if (line.Length > 0)
                                {
                                    lines.Add(line);
                                }

                                return lines;
                            }

                            public static int PageCount(int lineCount, int linesPerPage) => Math.Max(1, (lineCount + linesPerPage - 1) / linesPerPage);

                            public static List<string> Page(List<string> lines, int page, int linesPerPage) =>
                                lines.Skip((page - 1) * linesPerPage).Take(linesPerPage).ToList();
                        }

                        public static class Gauge
                        {
                            public static string Draw(int value, int max, int width)
                            {
                                int clamped = Math.Clamp(value, 0, max);
                                int filled = clamped * width / max;
                                if (clamped > 0 && filled == 0)
                                {
                                    filled = 1;
                                }

                                return "[" + new string('#', filled) + new string('-', width - filled) + "]";
                            }
                        }

                        public enum LogKind
                        {
                            Combat,
                            Loot,
                            Story,
                        }

                        public class LogEntry
                        {
                            public LogEntry(LogKind kind, string text)
                            {
                                Kind = kind;
                                Text = text;
                            }

                            public LogKind Kind { get; }

                            public string Text { get; }
                        }

                        public class BattleLog
                        {
                            private readonly List<LogEntry> _entries = new List<LogEntry>();
                            private readonly HashSet<LogKind> _shown = new HashSet<LogKind> { LogKind.Combat, LogKind.Loot, LogKind.Story };

                            public void Add(LogKind kind, string text)
                            {
                                _entries.Add(new LogEntry(kind, text));
                            }

                            public bool IsShown(LogKind kind) => _shown.Contains(kind);

                            public void Toggle(LogKind kind)
                            {
                                if (!_shown.Remove(kind))
                                {
                                    _shown.Add(kind);
                                }
                            }

                            public List<string> Lines() => _entries.Where(entry => _shown.Contains(entry.Kind)).Select(entry => entry.Text).ToList();
                        }

                        public class BattleReport
                        {
                            public const int StoryWidth = 40;
                            public const int LinesPerPage = 5;

                            private readonly string _hero;
                            private readonly int _heroMax;
                            private readonly string _foe;
                            private readonly int _foeMax;

                            public BattleReport(string hero, int heroHealth, int heroMax, string foe, int foeMax)
                            {
                                _hero = hero;
                                _heroMax = heroMax;
                                _foe = foe;
                                _foeMax = foeMax;
                                HeroHealth = heroHealth;
                                FoeHealth = foeMax;
                            }

                            public BattleLog Log { get; } = new BattleLog();

                            public int HeroHealth { get; private set; }

                            public int FoeHealth { get; private set; }

                            public static BattleReport HollowWood()
                            {
                                BattleReport report = new BattleReport("Ayla", 43, 90, "grey wolf", 40);
                                report.Tell("Ayla follows the tracks into the Hollow Wood. The birds have gone quiet.");
                                report.Strike(12);
                                report.Bite(8);
                                report.Drink("healing potion", 18);
                                report.Strike(13);
                                report.Tell("The wolf crouches low, ready to spring.");
                                report.Bite(31);
                                report.Strike(15);
                                report.Loot("Wolf pelt", "common");
                                report.Loot("Hollow fang charm", "rare");
                                report.Tell("Ayla binds her wounds and walks on, slower than before.");
                                return report;
                            }

                            public void Tell(string story)
                            {
                                foreach (string line in TextLayout.Wrap(story, StoryWidth))
                                {
                                    Log.Add(LogKind.Story, Rich.Italic(line));
                                }
                            }

                            public void Strike(int damage)
                            {
                                FoeHealth = Math.Max(0, FoeHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} strikes the {_foe}: {hurt}.");
                                if (FoeHealth == 0)
                                {
                                    Log.Add(LogKind.Combat, $"The {_foe} falls.");
                                }
                            }

                            public void Bite(int damage)
                            {
                                HeroHealth = Math.Max(0, HeroHealth - damage);
                                string hurt = Rich.Colour($"{damage} damage", TextColours.Damage);
                                Log.Add(LogKind.Combat, $"The {_foe} bites {Rich.Bold(_hero)}: {hurt}.");
                                if (HeroHealth > 0 && HeroHealth * 4 <= _heroMax)
                                {
                                    Log.Add(LogKind.Combat, Rich.Colour($"Warning: {_hero}'s health is low.", TextColours.Warning));
                                }
                            }

                            public void Drink(string potion, int healing)
                            {
                                HeroHealth = Math.Min(_heroMax, HeroHealth + healing);
                                string healed = Rich.Colour($"heals {healing}", TextColours.Healing);
                                Log.Add(LogKind.Combat, $"{Rich.Bold(_hero)} drinks a {potion}: {healed}.");
                            }

                            public void Loot(string item, string rarity)
                            {
                                string found = Rich.Colour($"[{Capital(rarity)}] {item}", TextColours.ForRarity(rarity));
                                Log.Add(LogKind.Loot, $"Loot: {found}");
                            }

                            public List<string> Gauges()
                            {
                                return new List<string> { GaugeLine(_hero, HeroHealth, _heroMax), GaugeLine(Capital(_foe), FoeHealth, _foeMax) };
                            }

                            public static string GaugeLine(string name, int health, int max)
                            {
                                string line = $"{name,-10}{Gauge.Draw(health, max, 10)} {health}/{max}";
                                if (health == 0)
                                {
                                    return line + " Down";
                                }

                                if (health * 4 <= max)
                                {
                                    return Rich.Colour(line + " Low", TextColours.Warning);
                                }

                                return line;
                            }

                            private static string Capital(string text) => text.Substring(0, 1).ToUpper() + text.Substring(1);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does Tell wrap the story before putting each line in italics?",
                null,
                ["So the tags aren't counted as if they took room on the screen, and each wrapped line is an entry of its own", "Because italics can't be wrapped", "So the story comes out in colour", "Because Wrap only works on short lines"],
                0,
                "Wrap counts characters, and tags are characters the screen never shows. Wrapping plain words first, then adding tags to whole lines, keeps every line within 40 visible characters."),
            new QuizQuestion(
                "Why does clicking a filter go back to page 1?",
                null,
                ["The log may now have fewer pages, so the page that was showing might not exist", "Because the filter empties the log", "To save memory", "Because Toggle throws an exception otherwise"],
                0,
                "On page 3 of 3, hiding combat leaves 2 pages. Staying on page 3 would show an empty page; page 1 always exists."),
            new QuizQuestion(
                "A player can't tell orange from green. What tells them Ayla is in danger?",
                null,
                ["The words: the log says Warning, and her gauge line ends with Low", "The orange of the warning", "Nothing: the colour is the only sign", "The length of the gauge alone"],
                0,
                "The colour codes add to the words; they never replace them. That's what the printout shows: no colour, and the whole story still there."),
            new QuizQuestion(
                "Why are the gauge lines put inside <mspace=0.6em>?",
                null,
                ["In TextMeshPro's usual fonts letters have different widths, so padded columns only line up when every character takes the same room", "To make the gauges bigger", "To colour them", "Because the rules need it to count the padding"],
                0,
                "Padding counts characters, and only a monospaced font gives every character the same width. Sharpen's printout lines up anyway, because it's plain characters."),
            new QuizQuestion(
                "Why are the report's lines checked by Edit mode tests, and the screen by a playtest?",
                null,
                ["The lines are strings from plain C# rules, compared exactly; the script only shows them and keeps a page, which you check by watching it", "Because scripts can't be tested at all", "Because the tests would take too long on a screen", "Because the playtest is quicker to write"],
                0,
                "Thin scripts, tested rules (lesson 5.11.7): everything worth testing lives in the rules, so the script has almost nothing left that could go wrong unseen."),
        ],
        RecapCards =
        [
            new RecapCard("6.7.8.c1", "What does Emberfall's battle report show?", "Each fighter's gauge with its numbers, lined up, and the fight's log in colour, filtered by combat, loot and story, a page at a time."),
            new RecapCard("6.7.8.c2", "How does the report make sure no line relies on colour alone?", "Every line says its meaning in words too: damage, heals, Warning, Low, Down and the rarity in brackets. The printout, with no colour, still tells the whole fight."),
            new RecapCard("6.7.8.c3", "What does the screen do when a filter is clicked?", "It toggles that kind in the log, goes back to page 1, since the number of pages may have changed, and shows everything again."),
            new RecapCard("6.7.8.c4", "Why does each wrapped line of story go into the log as an entry of its own?", "So the pages count lines as the screen shows them, and every line gets its own italic tags."),
        ],
    };
}
