namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.9, Unity UI basics: Emberfall's words on the screen instead of in the Console window, for someone who has
/// finished Parts 1 to 4 and units 5.1 to 5.8. Unity UI as game objects under a Canvas, built on the phone in set-up
/// lines (with a small generic AddChild helper from lesson 5.9.1, and AddButton from 5.9.3) as the Editor's
/// GameObject > UI (Canvas) menu builds them in Unity; TextMeshProUGUI text, with fontSize deciding titles and headings
/// in the printout; text set from the game's state by one Show method called after every change; Button and onClick, a
/// UnityEvent, with AddListener taking a method group or a lambda, RemoveListener, and interactable; layout groups;
/// a scroll view whose log keeps its own queue of lines, so it trims the oldest without trusting childCount, and keeps
/// the newest in view; TMP_InputField with a placeholder, onValueChanged and onSubmit; panels shown one at a time with
/// SetActive; keyboard shortcuts read through the Input System's Keyboard.current, never the old Input class; and anchors
/// and the Canvas Scaler, which live in the Editor, so lesson 5.9.9 is practised at the PC. Colour and rich text wait for
/// unit 6.7, and the Inspector side of UnityEvent for lesson 6.5.2, so text here is plain and buttons are wired in code or
/// in the On Click () list. It ends with Emberfall's title screen and main menu, a name entry and the Old Cellar's screen,
/// with a scrolling log, exits as buttons and shortcuts, built in Emberfall's Unity project and committed to Git.
///
/// In a check nothing can be clicked or typed, so programs press their own buttons with onClick.Invoke() and fill their
/// own input fields, then call onSubmit.Invoke(field.text), from a small Playtest script whose coroutine does one step a
/// frame after every Start has run; canvases print at the end of every frame they changed. A check with nothing left to
/// run ends even with buttons on screen (Sharpen's canvases only keep a game going when a player can click them), so
/// only programs with Update call Application.Quit. Keys come from Input lines, one a frame, handed to the first script
/// that asks in a frame, so shortcut scripts read keys every frame they're live. Unity code in PC tasks keeps to C# 9,
/// without nullable annotations or collection expressions, and uses private serialized fields where the phone's set-up
/// lines set public ones. Unity's UI menu is called UI (Canvas) in recent versions and UI in some others, so PC tasks give
/// the first and say so where it matters.
/// </summary>
internal static class Unit_5_9
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ACanvasWithText(),
        TextThatChangesAsYouPlay(),
        ButtonsAndOnClick(),
        RowsAndColumnsLayoutGroups(),
        AScrollingTextLog(),
        TypingANameInputFields(),
        MenusThatOpenAndClose(),
        KeyboardShortcutsWithTheInputSystem(),
        ScreensThatFitAnyWindow(),
        ProjectTheTitleScreenAndMainMenu(),
    ];

    private static LessonContent ACanvasWithText() => new()
    {
        LessonId = "5.9.1",
        Concept = """
            Until now, everything your scripts said went to the Console window. Players never see that window: it's for you. A game shows its words on the screen, and Unity's way of putting them there is **Unity UI**: Unity's game objects for menus and screens, also called uGUI: canvases, text, buttons and layouts.

            Every screen of it sits under a game object with a **Canvas** component, the component that draws the text, buttons and pictures on the game objects under it. The text itself is **TextMeshPro**: Unity's text for screens, TextMeshProUGUI in code, which keeps letters sharp at any size.

            **Why you'd want it.** Emberfall is a text game, so its screen is mostly words: a title, the room you're in, your health, what just happened. Each of those is a TextMeshPro text on a canvas.

            Think of a noticeboard on the wall of an inn. The board is the canvas, and each note pinned to it is a text. A note left lying on a table isn't on the board, so nobody reads it.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using TMPro;

            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

            GameObject title = new GameObject("Title");
            title.transform.SetParent(canvas.transform);
            TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
            titleText.text = "Emberfall";
            titleText.fontSize = 72;

            Application.Run();
            ```

            ```text
            == Emberfall ==
            ```

            **Piece by piece:**

            - `using TMPro;` brings in TextMeshPro's classes. TMPro is its namespace, in Unity as on your phone.
            - `new GameObject("Canvas").AddComponent<Canvas>()` makes the canvas: a game object holding a Canvas component. The variable keeps the Canvas, and `canvas.transform` is its game object's Transform.
            - `new GameObject("Title")` makes a game object to hold the text, and `SetParent(canvas.transform)` makes it a child of the canvas (lesson 5.3.3), so the canvas draws it.
            - `AddComponent<TextMeshProUGUI>()` puts TextMeshPro text on it. Its `text` property is the words it shows, and `fontSize` is how big they are: 36 unless you say otherwise.
            - `Application.Run();` plays the game, and the canvas is drawn.

            **How your phone shows it.** With no Editor on your phone, the set-up lines build the screen in code, as Unity's menus would. When you press Run, Sharpen draws every canvas as a page. In a check, and in this course's sample output, a canvas is printed as lines instead: each text as it is, text of font size 48 or more as a heading, `-- Camp --`, and 72 or more as a title, `== Emberfall ==`. Sharpen lays the screen out itself, top to bottom in Hierarchy order. In Unity, each piece of UI has a **Rect Transform** instead of a plain Transform: a rectangle with a position, a width and a height on its canvas, which decides where it goes (lesson 5.9.9 is about it).

            **In Unity.** You don't write these lines: GameObject > UI (Canvas) > Text - TextMeshPro makes a text, and a canvas for it if the scene has none. The first time, Unity asks to import TMP Essentials: the font and the drawing code TextMeshPro needs.

            **The rules:**

            1. UI is drawn only when it's under a canvas: a child of the canvas's game object, or deeper.
            2. Text is a TextMeshProUGUI component on a game object of its own, with `using TMPro;` at the top of the file.
            3. `text` sets what it says, and `fontSize` how big it is.
            4. A canvas draws what's under it in Hierarchy order.
            5. Empty text shows nothing.

            **Common mistakes:**

            - Leaving out `using TMPro;`: **CS0246**, The type or namespace name 'TextMeshProUGUI' could not be found.
            - Forgetting SetParent. The text is in the scene but on no canvas, so nothing draws it, and there's no error.
            - In Unity, making TextMeshPro text from the 3D Object menu instead of the UI one. That text stands in the world, like a sign on a wall, rather than on a canvas, and its component is called TextMeshPro, without UGUI.
            """,
        UnderTheHood = """
            **Render modes.** A canvas's Render Mode says where it's drawn. Screen Space - Overlay, the one a new canvas starts with, draws it over everything else, the size of the window. Screen Space - Camera draws it in front of a camera, and World Space puts it in the scene like any other object. Emberfall's screens are overlays.

            **Drawing order.** Unity draws a canvas's UI in Hierarchy order, so a child lower in the list is drawn later, on top of the ones above it. Where each one goes is up to its Rect Transform, so two texts can end up on top of each other. Sharpen puts them one under another instead, in the same order.

            **Why the letters stay sharp.** TextMeshPro keeps each font's letters in a texture that stores, for every point, how far it is from the edge of a letter, and works out the edge from that at any size. So it needs font assets and shaders of its own, and those are what TMP Essentials holds. Unity puts them in a TextMesh Pro folder in Assets, once per project.

            **The old text.** Unity once had a simpler Text component. It's still there, under a Legacy menu, and older tutorials use it, but new work uses TextMeshPro.

            **On your phone.** Sharpen's Canvas and TextMeshProUGUI have Unity's names and properties, so the code you write here is the code Unity runs. Fonts, positions and sizes are Unity's business: Sharpen only uses fontSize to tell titles and headings from other text.
            """,
        Words =
        [
            new GlossaryWord("Rect Transform", "The Transform a UI game object has instead of a plain one: a rectangle with a position, a width and a height on its canvas."),
        ],
        Examples =
        [
            new WorkedExample(
                "A title and a line",
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                GameObject title = new GameObject("Title");
                title.transform.SetParent(canvas.transform);
                TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
                titleText.text = "Emberfall";
                titleText.fontSize = 72;

                GameObject tagline = new GameObject("Tagline");
                tagline.transform.SetParent(canvas.transform);
                TextMeshProUGUI taglineText = tagline.AddComponent<TextMeshProUGUI>();
                taglineText.text = "A tale told in text.";

                Application.Run();
                """,
                """
                Printed, the canvas reads:

                ```text
                == Emberfall ==
                A tale told in text.
                ```

                Two game objects, Title and Tagline, are children of the canvas, each with a TextMeshProUGUI. The title's font size is 72, so it prints as a title; the tagline keeps the usual 36, so it prints as it is. Title was made a child first, so it comes first. Nothing here has an Update, so once the first frame is drawn, the game ends.

                **Try this:** change the title's font size to 50. It prints as a heading, `-- Emberfall --`, because 50 is at least 48 but under 72.
                """),
            new WorkedExample(
                "A helper for every line",
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                heading.text = "Camp";
                heading.fontSize = 48;
                AddChild<TextMeshProUGUI>(canvas.transform, "Scene").text = "Ayla sits by the fire.";
                AddChild<TextMeshProUGUI>(canvas.transform, "Health").text = "Health: 30/30";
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
                -- Camp --
                Ayla sits by the fire.
                Health: 30/30
                ```

                Every piece of UI is the same three steps: make a game object, put it under its parent, add a component. `AddChild<T>` does all three, so each text is one line. It's a generic method (lesson 2.13.2) with a constraint (lesson 2.13.5): T can be any component, and it gives back the component it added, ready to set. Written among the top-level statements, it's a local function, so it goes after Application.Run and before any classes.

                **Try this:** add `AddChild<TextMeshProUGUI>(canvas.transform, "Gold").text = "Gold: 12";` above Application.Run. A fourth line appears, at the bottom.
                """),
            new WorkedExample(
                "A script fills in the words",
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI sign = AddChild<TextMeshProUGUI>(canvas.transform, "Sign");
                Signpost signpost = new GameObject("Signpost").AddComponent<Signpost>();
                signpost.Label = sign;
                signpost.Words = "Emberfall, this way";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class Signpost : MonoBehaviour
                {
                    public TextMeshProUGUI? Label;
                    public string Words = "";

                    void Start()
                    {
                        if (Label == null)
                        {
                            Debug.LogError($"{name} has no label. Link one in the Inspector.");
                            return;
                        }

                        Label.text = Words;
                    }
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                Emberfall, this way
                ```

                The sign starts empty, and empty text shows nothing. Signpost holds a reference field to it (lesson 5.5.6), linked by the set-up lines as you'd drag it in the Inspector, and its Start fills in the words. The canvas is printed at the end of the frame, by when Start has run, so it shows the words.

                **Try this:** delete the line `signpost.Label = sign;`. The red error is logged instead, and the canvas prints nothing at all: its only text is empty.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI inn = AddChild<TextMeshProUGUI>(canvas.transform, "Inn");
                inn.text = "The Sleeping Fox";
                inn.fontSize = 50;
                AddChild<TextMeshProUGUI>(canvas.transform, "Price").text = "A room: 5 gold";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does the canvas print?",
                ["-- The Sleeping Fox --, then A room: 5 gold", "== The Sleeping Fox ==, then A room: 5 gold", "The Sleeping Fox, then A room: 5 gold", "A room: 5 gold only"],
                0,
                "A font size of 50 is at least 48, so it's a heading, but under 72, so it isn't a title."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                GameObject door = new GameObject("Door");
                door.transform.SetParent(canvas.transform);
                door.AddComponent<TextMeshProUGUI>().text = "The cellar door creaks.";
                GameObject noise = new GameObject("Noise");
                noise.AddComponent<TextMeshProUGUI>().text = "Something scuttles.";
                Application.Run();
                """,
                "What does the canvas print?",
                ["The cellar door creaks. only", "The cellar door creaks., then Something scuttles.", "Something scuttles. only", "Nothing: it doesn't compile"],
                0,
                "Noise has text, but it was never put under the canvas, so nothing draws it. There's no error."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                GameObject north = new GameObject("North");
                north.AddComponent<TextMeshProUGUI>().text = "North: the stairs";
                GameObject east = new GameObject("East");
                east.AddComponent<TextMeshProUGUI>().text = "East: a dark tunnel";
                east.transform.SetParent(canvas.transform);
                north.transform.SetParent(canvas.transform);
                Application.Run();
                """,
                "In what order are the two lines printed?",
                ["East: a dark tunnel, then North: the stairs", "North: the stairs, then East: a dark tunnel", "Only North: the stairs", "Only East: a dark tunnel"],
                0,
                "Hierarchy order is the order they became children of the canvas, not the order they were made. East went in first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.9.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A title, not a line",
                Prompt = """
                    This canvas shows its title the same size as everything else. Make it a title, with a font size of 72, so it prints:

                    ```text
                    == Emberfall ==
                    Chapter one: the Old Cellar
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject title = new GameObject("Title");
                    title.transform.SetParent(canvas.transform);
                    TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
                    titleText.text = "Emberfall";

                    GameObject chapter = new GameObject("Chapter");
                    chapter.transform.SetParent(canvas.transform);
                    TextMeshProUGUI chapterText = chapter.AddComponent<TextMeshProUGUI>();
                    chapterText.text = "Chapter one: the Old Cellar";

                    Application.Run();
                    """,
                ExpectedOutput = "== Emberfall ==\nChapter one: the Old Cellar",
                MustContain = ["fontSize = 72"],
                MustNotContain = ["== Emberfall"],
                Hint = "One line, after the title's text is set: its fontSize property.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject title = new GameObject("Title");
                    title.transform.SetParent(canvas.transform);
                    TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
                    titleText.text = "Emberfall";
                    titleText.fontSize = 72;

                    GameObject chapter = new GameObject("Chapter");
                    chapter.transform.SetParent(canvas.transform);
                    TextMeshProUGUI chapterText = chapter.AddComponent<TextMeshProUGUI>();
                    chapterText.text = "Chapter one: the Old Cellar";

                    Application.Run();
                    """,
            },
            new Exercise
            {
                Id = "5.9.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The cellar's heading",
                Prompt = """
                    Write a program whose canvas shows the heading `The Old Cellar`, at font size 48, and under it the line `Cobwebs hang from the beams.`, as the smallest program does:

                    ```text
                    -- The Old Cellar --
                    Cobwebs hang from the beams.
                    ```
                    """,
                ExpectedOutput = "-- The Old Cellar --\nCobwebs hang from the beams.",
                MustContain = ["using TMPro;", "AddComponent<Canvas>()", "TextMeshProUGUI", "fontSize = 48", "Application.Run();"],
                MustNotContain = ["-- The Old Cellar"],
                Hint = "A canvas, then two game objects put under it with SetParent, each with a TextMeshProUGUI. Only the heading gets a fontSize.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject heading = new GameObject("Heading");
                    heading.transform.SetParent(canvas.transform);
                    TextMeshProUGUI headingText = heading.AddComponent<TextMeshProUGUI>();
                    headingText.text = "The Old Cellar";
                    headingText.fontSize = 48;

                    GameObject description = new GameObject("Description");
                    description.transform.SetParent(canvas.transform);
                    description.AddComponent<TextMeshProUGUI>().text = "Cobwebs hang from the beams.";

                    Application.Run();
                    """,
            },
            new Exercise
            {
                Id = "5.9.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The inn's board",
                Prompt = """
                    Write a program with the helper from the lesson, `T AddChild<T>(Transform parent, string name) where T : Component`, and use it for every text. The canvas shows the heading `The Sleeping Fox` at font size 48, and the inn's prices:

                    ```text
                    -- The Sleeping Fox --
                    A room for the night: 5 gold
                    A bowl of stew: 2 gold
                    A hot bath: 1 gold
                    ```
                    """,
                ExpectedOutput = "-- The Sleeping Fox --\nA room for the night: 5 gold\nA bowl of stew: 2 gold\nA hot bath: 1 gold",
                MustContain = ["T AddChild<T>(Transform parent, string name) where T : Component", "AddChild<TextMeshProUGUI>(canvas.transform", "fontSize = 48"],
                MustNotContain = ["-- The Sleeping Fox"],
                Hint = "The helper makes a game object, sets its parent and returns `child.AddComponent<T>()`. Keep the heading in a variable, so you can set its font size; the prices can set `.text` straight on what AddChild gives back.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Sleeping Fox";
                    heading.fontSize = 48;
                    AddChild<TextMeshProUGUI>(canvas.transform, "Room").text = "A room for the night: 5 gold";
                    AddChild<TextMeshProUGUI>(canvas.transform, "Stew").text = "A bowl of stew: 2 gold";
                    AddChild<TextMeshProUGUI>(canvas.transform, "Bath").text = "A hot bath: 1 gold";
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
                Id = "5.9.1.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a title screen",
                Prompt = """
                    Without looking back, write a program whose canvas shows the title `Emberfall`, at font size 72, then two lines of text:

                    ```text
                    == Emberfall ==
                    A tale told in text.
                    Made on a phone.
                    ```
                    """,
                ExpectedOutput = "== Emberfall ==\nA tale told in text.\nMade on a phone.",
                MustContain = ["using TMPro;", "AddComponent<Canvas>()", "TextMeshProUGUI", "fontSize = 72", "Application.Run();"],
                MustNotContain = ["== Emberfall"],
                Hint = "The using for TextMeshPro, a canvas, and three game objects under it, each with a TextMeshProUGUI. A helper saves typing.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    AddChild<TextMeshProUGUI>(canvas.transform, "Tagline").text = "A tale told in text.";
                    AddChild<TextMeshProUGUI>(canvas.transform, "Credit").text = "Made on a phone.";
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
                Id = "5.9.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A board of notices",
                Prompt = """
                    The quest board shows its heading but none of its notices. Add a foreach over `notices` that puts a text called `Notice` on the canvas for each one, so it prints:

                    ```text
                    -- Quest Board --
                    Wanted: a rat catcher. 5 gold.
                    Lost: a silver ring, near the well.
                    Help: the miller's cart is stuck.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using TMPro;

                    string[] notices =
                    [
                        "Wanted: a rat catcher. 5 gold.",
                        "Lost: a silver ring, near the well.",
                        "Help: the miller's cart is stuck.",
                    ];

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "Quest Board";
                    heading.fontSize = 48;
                    // Add a text for each notice here.
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
                ExpectedOutput = "-- Quest Board --\nWanted: a rat catcher. 5 gold.\nLost: a silver ring, near the well.\nHelp: the miller's cart is stuck.",
                MustContain = ["foreach (string notice in notices)", "AddChild<TextMeshProUGUI>(canvas.transform, \"Notice\")"],
                Hint = "Inside the loop, one line: AddChild a TextMeshProUGUI called Notice, and set its text to the notice.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    string[] notices =
                    [
                        "Wanted: a rat catcher. 5 gold.",
                        "Lost: a silver ring, near the well.",
                        "Help: the miller's cart is stuck.",
                    ];

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "Quest Board";
                    heading.fontSize = 48;
                    foreach (string notice in notices)
                    {
                        AddChild<TextMeshProUGUI>(canvas.transform, "Notice").text = notice;
                    }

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
                Id = "5.9.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A milestone that writes itself",
                Prompt = """
                    Write a program with a canvas holding one empty text called `Sign`, and a game object called `Milestone` holding a script `Milestone`. The script has a link, `public TextMeshProUGUI? Label;`, and two public fields: a string `Place`, starting as `""`, and an int `Miles`. Its Start logs an error and returns if Label isn't linked; otherwise it sets the label's text with `Label.text = $"{Place}: {Miles} miles";`.

                    The set-up lines link the sign, and set Place to `Emberfall` and Miles to 3:

                    ```text
                    Emberfall: 3 miles
                    ```
                    """,
                ExpectedOutput = "Emberfall: 3 miles",
                MustContain = ["public TextMeshProUGUI? Label;", "void Start()", "Label.text = $\"{Place}: {Miles} miles\";", "if (Label == null)"],
                MustNotContain = ["Emberfall: 3"],
                Hint = "The Signpost from the lesson, with two fields instead of one. The set-up lines set `Label`, `Place` and `Miles` on the script AddComponent gives back.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI sign = AddChild<TextMeshProUGUI>(canvas.transform, "Sign");
                    Milestone milestone = new GameObject("Milestone").AddComponent<Milestone>();
                    milestone.Label = sign;
                    milestone.Place = "Emberfall";
                    milestone.Miles = 3;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Milestone : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;
                        public string Place = "";
                        public int Miles;

                        void Start()
                        {
                            if (Label == null)
                            {
                                Debug.LogError($"{name} has no label. Link one in the Inspector.");
                                return;
                            }

                            Label.text = $"{Place}: {Miles} miles";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.1.e7",
                Tier = ExerciseTier.Core,
                Title = "Heading first",
                Prompt = """
                    The room's exits are printed above its heading. Change the order the texts go onto the canvas, so it prints:

                    ```text
                    -- The Old Cellar --
                    Barrels line the walls.
                    Exits: north, east
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI exits = AddChild<TextMeshProUGUI>(canvas.transform, "Exits");
                    exits.text = "Exits: north, east";
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Old Cellar";
                    heading.fontSize = 48;
                    TextMeshProUGUI description = AddChild<TextMeshProUGUI>(canvas.transform, "Description");
                    description.text = "Barrels line the walls.";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
                ExpectedOutput = "-- The Old Cellar --\nBarrels line the walls.\nExits: north, east",
                MustContain = ["AddChild<TextMeshProUGUI>(canvas.transform, \"Exits\")"],
                Hint = "The canvas draws its children in the order they were put under it. Move the exits' two lines to the end.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Old Cellar";
                    heading.fontSize = 48;
                    TextMeshProUGUI description = AddChild<TextMeshProUGUI>(canvas.transform, "Description");
                    description.text = "Barrels line the walls.";
                    TextMeshProUGUI exits = AddChild<TextMeshProUGUI>(canvas.transform, "Exits");
                    exits.text = "Exits: north, east";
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
                Id = "5.9.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Ayla's character sheet",
                Prompt = """
                    Write a program with a positional record `Hero(string Name, string Calling, int Level, int Health, int MaxHealth)`, and a canvas with three empty texts: `Name`, at font size 72, `Calling`, at 48, and `Health`. The font sizes are set in the set-up lines, as you'd set them in the Inspector.

                    A script `HeroSheet`, on the canvas's game object, has a public `Hero? Hero` and three links, `NameText`, `CallingText` and `HealthText`. Its Start logs an error and returns if any of the four is missing; otherwise it fills the texts in. The set-up lines show Ayla, a level 3 ranger with 24 of her 30 health:

                    ```text
                    == Ayla ==
                    -- Ranger, level 3 --
                    Health: 24/30
                    ```
                    """,
                ExpectedOutput = "== Ayla ==\n-- Ranger, level 3 --\nHealth: 24/30",
                MustContain = ["public record Hero(string Name, string Calling, int Level, int Health, int MaxHealth);", "public Hero? Hero;", "canvas.gameObject.AddComponent<HeroSheet>()", "fontSize = 72", "fontSize = 48", "{Hero.Calling}", "{Hero.MaxHealth}"],
                MustNotContain = ["Ranger, level", "24/30"],
                Hint = "Start checks `Hero == null || NameText == null || ...` in one if. Then three lines: the name as it is, `$\"{Hero.Calling}, level {Hero.Level}\"` and the health.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI nameText = AddChild<TextMeshProUGUI>(canvas.transform, "Name");
                    nameText.fontSize = 72;
                    TextMeshProUGUI callingText = AddChild<TextMeshProUGUI>(canvas.transform, "Calling");
                    callingText.fontSize = 48;
                    TextMeshProUGUI healthText = AddChild<TextMeshProUGUI>(canvas.transform, "Health");

                    HeroSheet sheet = canvas.gameObject.AddComponent<HeroSheet>();
                    sheet.Hero = new Hero("Ayla", "Ranger", 3, 24, 30);
                    sheet.NameText = nameText;
                    sheet.CallingText = callingText;
                    sheet.HealthText = healthText;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public record Hero(string Name, string Calling, int Level, int Health, int MaxHealth);

                    public class HeroSheet : MonoBehaviour
                    {
                        public Hero? Hero;
                        public TextMeshProUGUI? NameText;
                        public TextMeshProUGUI? CallingText;
                        public TextMeshProUGUI? HealthText;

                        void Start()
                        {
                            if (Hero == null || NameText == null || CallingText == null || HealthText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the hero and all three texts.");
                                return;
                            }

                            NameText.text = Hero.Name;
                            CallingText.text = $"{Hero.Calling}, level {Hero.Level}";
                            HealthText.text = $"Health: {Hero.Health}/{Hero.MaxHealth}";
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.9.1.pc1",
                Title = "A title in the Game view",
                Steps = """
                    1. Open Practice from Unity Hub. In the Project window, open Assets, then Scenes. Right-click an empty part of it, choose Create > Scene, and name it UI Practice, as in lesson 5.6.4. Double-click it to open it, saving the open scene if Unity asks.
                    2. Choose GameObject > UI (Canvas) > Text - TextMeshPro. If the TMP Importer window appears, click Import TMP Essentials, wait until it's done, and close the window.
                    3. Click Text (TMP) in the Hierarchy. At the top of the Inspector, in its Rect Transform, set Width to 600 and Height to 120.
                    4. In the TextMeshPro - Text (UI) component below, replace New Text in the Text Input box with Emberfall, and set Font Size to 72.
                    5. Click the Game tab to see the Game view, then save the scene with Ctrl+S.
                    """,
                Expected = """
                    The Hierarchy lists Main Camera, Directional Light, Canvas with Text (TMP) indented under it, and EventSystem: Unity made the canvas, and an EventSystem for clicks (lesson 5.9.3), along with your text. The Game view shows Emberfall in big letters near the middle. The Project window has a new folder, Assets/TextMesh Pro, if Unity imported TMP Essentials.
                    """,
                Troubleshooting = """
                    - There's no UI (Canvas) menu: some versions of Unity call it UI. The items in it are the same.
                    - The text is pink, or doesn't show at all: TMP Essentials weren't imported. Choose Window > TextMeshPro > Import TMP Essential Resources, and import them.
                    - Emberfall breaks across two lines: the text's box is too narrow for letters that size. Check Width is 600.
                    - Nothing shows in the Game view: Text (TMP) isn't under Canvas. Drag it onto Canvas in the Hierarchy.
                    """,
            },
            new PcTask
            {
                Id = "5.9.1.pc2",
                Title = "A script that writes the words",
                Steps = """
                    1. In the Project window, click Assets, choose Assets > Create > Scripting > MonoBehaviour Script, and name it Signpost. Give it the code below and save it. In Unity the link is a private serialized field, with no ?.
                    2. Switch to Unity and check the Console window has no red errors. Choose GameObject > Create Empty, name it Signpost, and add the Signpost script.
                    3. Drag Text (TMP) from the Hierarchy onto the script's Label box. Save the scene.
                    4. Press Play, look at the Game view, then press Play again to stop, and look again.

                    ```
                    using TMPro;
                    using UnityEngine;

                    public class Signpost : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _label;
                        [SerializeField] private string _words = "Emberfall, this way";

                        void Start()
                        {
                            if (_label == null)
                            {
                                Debug.LogError($"{name} has no label. Link one in the Inspector.");
                                return;
                            }

                            _label.text = _words;
                        }
                    }
                    ```
                    """,
                Expected = """
                    While the game plays, the Game view shows `Emberfall, this way` where the title was. When you stop, it says Emberfall again: changes made while playing are undone, so the saved scene still has the title.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'TextMeshProUGUI' could not be found`: the first line, `using TMPro;`, is missing.
                    - The red `Signpost has no label.`: the Label box is empty. Drag Text (TMP) onto it in Edit mode, not while playing, and save.
                    - The Label box won't take Text (TMP): you dragged the Canvas. Drag the game object with the text.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.9.1.d1",
                Prompt = """
                    This won't build: **CS0246**, The type or namespace name 'TextMeshProUGUI' could not be found. Fix it so it prints:

                    ```text
                    == Emberfall ==
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject title = new GameObject("Title");
                    title.transform.SetParent(canvas.transform);
                    TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
                    titleText.text = "Emberfall";
                    titleText.fontSize = 72;
                    Application.Run();
                    """,
                ExpectedOutput = "== Emberfall ==",
                Hint = "TextMeshProUGUI lives in a namespace of its own. Which using brings it in?",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject title = new GameObject("Title");
                    title.transform.SetParent(canvas.transform);
                    TextMeshProUGUI titleText = title.AddComponent<TextMeshProUGUI>();
                    titleText.text = "Emberfall";
                    titleText.fontSize = 72;
                    Application.Run();
                    """,
            },
            new DebugDrill
            {
                Id = "5.9.1.d2",
                Prompt = """
                    This should show a heading and a line, but only the heading appears, and there's no error. Fix it so it prints:

                    ```text
                    -- The Well --
                    A cold draught rises from below.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject heading = new GameObject("Heading");
                    heading.transform.SetParent(canvas.transform);
                    TextMeshProUGUI headingText = heading.AddComponent<TextMeshProUGUI>();
                    headingText.text = "The Well";
                    headingText.fontSize = 48;

                    GameObject line = new GameObject("Line");
                    TextMeshProUGUI lineText = line.AddComponent<TextMeshProUGUI>();
                    lineText.text = "A cold draught rises from below.";

                    Application.Run();
                    """,
                ExpectedOutput = "-- The Well --\nA cold draught rises from below.",
                Hint = "A canvas only draws what's under it. Where is Line in the Hierarchy?",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject heading = new GameObject("Heading");
                    heading.transform.SetParent(canvas.transform);
                    TextMeshProUGUI headingText = heading.AddComponent<TextMeshProUGUI>();
                    headingText.text = "The Well";
                    headingText.fontSize = 48;

                    GameObject line = new GameObject("Line");
                    line.transform.SetParent(canvas.transform);
                    TextMeshProUGUI lineText = line.AddComponent<TextMeshProUGUI>();
                    lineText.text = "A cold draught rises from below.";

                    Application.Run();
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a Canvas component do?",
                null,
                ["It draws the text, buttons and pictures on the game objects under it", "It holds the game's rules", "It's the window where Debug.Log writes", "It stores the font TextMeshPro uses"],
                0,
                "Every Unity UI screen sits under a game object with a Canvas, which draws everything under it."),
            new QuizQuestion(
                "Which component is TextMeshPro text on a canvas, in code?",
                null,
                ["TextMeshProUGUI, with using TMPro;", "Canvas", "TextMeshPro, with using UnityEngine;", "Text, with using Sharpen.Engine;"],
                0,
                "TextMeshProUGUI is the UI one. The TextMeshPro component, without UGUI, is text that stands in the world."),
            new QuizQuestion(
                "A text game object is in the scene, with words in its text, but it isn't under any canvas. What happens?",
                null,
                ["Nothing draws it, and there's no error", "It's drawn on the first canvas", "A red error is logged", "It doesn't compile"],
                0,
                "Only what's under a canvas is drawn. Nothing checks for loose UI, so it simply doesn't show."),
            new QuizQuestion(
                "On your phone, how is a text with fontSize 50 printed?",
                null,
                ["As a heading, between -- marks", "As a title, between == marks", "As it is", "It isn't printed"],
                0,
                "48 or more is a heading, and 72 or more a title. 50 is a heading."),
            new QuizQuestion(
                "In an empty scene, what does GameObject > UI (Canvas) > Text - TextMeshPro make?",
                null,
                ["A Canvas with the text under it, and an EventSystem", "Only the text, with nothing to draw it", "A Canvas only", "A script that writes text"],
                0,
                "UI needs a canvas, so Unity makes one if there isn't one, and an EventSystem for clicks."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.1.c1", "What is Unity UI?", "Unity's game objects for menus and screens, also called uGUI: canvases, text, buttons and layouts."),
            new RecapCard("5.9.1.c2", "What must a piece of UI be under to be drawn?", "A canvas: a game object with a Canvas component, as its child or deeper."),
            new RecapCard("5.9.1.c3", "How do you set what a TextMeshPro text says, and how big?", "Its text property sets the words; fontSize sets the size, 36 unless you change it. It needs using TMPro;."),
            new RecapCard("5.9.1.c4", "What does Unity ask the first time you make TextMeshPro text in a project?", "To import TMP Essentials: the font and drawing code TextMeshPro needs, put in Assets/TextMesh Pro."),
        ],
    };

    private static LessonContent TextThatChangesAsYouPlay() => new()
    {
        LessonId = "5.9.2",
        Concept = """
            A screen that never changes is a poster. Emberfall's screen has to keep up with the game: health goes down, gold goes up, the torch burns low. Unity doesn't do that for you. A text shows whatever you last put in its `text`, until you put something else there. So when the game changes, your code sets the text again, from the game's values.

            **Why you'd want it.** The player reads the screen, not your fields. If Ayla is down to 18 health and the screen still says 30, the screen is lying, and the player walks into a fight they can't win.

            Think of the scoreboard at an archery contest. The scores live in the judge's book. Each time an arrow lands, the judge writes it in the book, then someone repaints the board from the book. Nobody reads the board to find out the score.

            **The smallest program:**

            ```
            using System.Collections;
            using Sharpen.Engine;
            using TMPro;

            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
            Torch torch = new GameObject("Torch").AddComponent<Torch>();
            torch.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Torch Text");
            Application.Run();

            T AddChild<T>(Transform parent, string name) where T : Component
            {
                GameObject child = new GameObject(name);
                child.transform.SetParent(parent);
                return child.AddComponent<T>();
            }

            public class Torch : MonoBehaviour
            {
                public TextMeshProUGUI? Label;

                private int _minutes = 3;

                IEnumerator Start()
                {
                    Show();
                    while (_minutes > 0)
                    {
                        yield return new WaitForSeconds(1f);
                        _minutes--;
                        Show();
                    }
                }

                private void Show()
                {
                    if (Label == null)
                    {
                        return;
                    }

                    Label.text = _minutes > 0 ? $"Torch: {_minutes} min left" : "The torch gutters out.";
                }
            }
            ```

            ```text
            Torch: 3 min left

            Torch: 2 min left

            Torch: 1 min left

            The torch gutters out.
            ```

            **Piece by piece:**

            - `_minutes` is the game's value: the number the torch works with. It lives in a field, not in the text.
            - `Show()` builds the text from that value. It's the only place that writes `Label.text`, so the same value always shows the same way.
            - Start is a coroutine (lesson 5.8.2). It shows the first value, then takes a minute off every second, calling Show after each change.
            - The set-up lines link the text, as you'd drag it into the Inspector. If it isn't linked, Show does nothing.

            **How your phone prints changes.** At the end of every frame, Sharpen looks at the canvas. If it reads differently from the last time it was printed, it's printed again, with a blank line before it. So a canvas is printed at most once a frame, as it is at the end of that frame: text set twice in one frame prints once, with its last value, and text set to what it already says prints nothing new. In Unity, the screen is drawn every frame, and it shows the same thing.

            **The rules:**

            1. Keep the game's values in fields, or in plain C# classes: never only in the text.
            2. Write one method that builds the text from those values.
            3. Call it once at the start, and again after every change.
            4. Text is for showing. Never read a number back out of it.

            **Common mistakes:**

            - Changing a value and forgetting to call Show. The screen keeps the old value, and nothing warns you.
            - Calling Show before the change instead of after it. The screen is always one step behind.
            - Reading the number back out, such as `int.Parse(GoldText.text.Replace("Gold: ", ""))`. It breaks as soon as the wording changes. The number belongs in a field.
            - Building the same text in several places. When one of them forgets a part, the screen says different things at different times. One Show method keeps it in one place.
            """,
        UnderTheHood = """
            **What setting text costs.** TextMeshPro turns its text into shapes to draw, one for each letter, each placed and sized. When the text changes, it works the shapes out again. That's quick for a line or two, but a screen that rebuilds dozens of texts every frame for no reason does work it doesn't need. Setting text when the value changes keeps the work for when there's something new to show.

            **A new string every time.** An interpolated string makes a new string each time it runs, since strings are immutable (lesson 1.9.6). Built in every Update, that's a new string every frame for the garbage collector (lesson 2.11.2) to clear away. Built when the value changes, it's one per change.

            **Events tell the screen.** When the game's rules live in a plain C# class, a script showing them can't see when they change. An event (lesson 3.7.1) solves that: the class raises Changed, the script subscribes its Show method, and the screen is redrawn exactly when it should be. The second example does this. The next lesson shows that Unity's own buttons work the same way.

            **On your phone.** At the end of each frame, Sharpen compares the canvas, as it would print, with the last one it printed, and prints only when they differ. In Unity there's no printout: the Game view shows the new text the next time it draws the screen.
            """,
        Examples =
        [
            new WorkedExample(
                "A torch that burns down",
                """
                using System.Collections;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Torch torch = new GameObject("Torch").AddComponent<Torch>();
                torch.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Torch Text");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class Torch : MonoBehaviour
                {
                    public TextMeshProUGUI? Label;

                    private int _minutes = 3;

                    IEnumerator Start()
                    {
                        Show();
                        while (_minutes > 0)
                        {
                            yield return new WaitForSeconds(1f);
                            _minutes--;
                            Show();
                        }
                    }

                    private void Show()
                    {
                        if (Label == null)
                        {
                            return;
                        }

                        Label.text = _minutes > 0 ? $"Torch: {_minutes} min left" : "The torch gutters out.";
                    }
                }
                """,
                """
                Printed, it reads:

                ```text
                Torch: 3 min left

                Torch: 2 min left

                Torch: 1 min left

                The torch gutters out.
                ```

                On frame 1, Start shows 3 minutes, and the canvas is printed at the end of the frame. Each second after that, the coroutine takes a minute off and shows it, and the canvas is printed again, after a blank line. When the minutes reach 0, Show writes the last line, the loop ends, and with nothing left to run, the game ends.

                **Try this:** move `Show();` above `_minutes--;` inside the loop. The screen falls a step behind: it never says the torch has gone out.
                """),
            new WorkedExample(
                "The rules tell the screen",
                """
                using System.Collections;
                using Sharpen.Engine;
                using TMPro;

                Hero ayla = new Hero("Ayla", 30);
                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                HealthDisplay display = canvas.gameObject.AddComponent<HealthDisplay>();
                display.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                display.Hero = ayla;
                new GameObject("Spike Trap").AddComponent<SpikeTrap>().Victim = ayla;
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class Hero
                {
                    public Hero(string name, int maxHealth)
                    {
                        Name = name;
                        MaxHealth = maxHealth;
                        Health = maxHealth;
                    }

                    public event Action? Changed;

                    public string Name { get; }

                    public int MaxHealth { get; }

                    public int Health { get; private set; }

                    public void TakeDamage(int amount)
                    {
                        Health = Math.Max(Health - amount, 0);
                        Changed?.Invoke();
                    }
                }

                public class HealthDisplay : MonoBehaviour
                {
                    public TextMeshProUGUI? Label;
                    public Hero? Hero;

                    void Start()
                    {
                        if (Label == null || Hero == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its label and its hero.");
                            return;
                        }

                        Hero.Changed += Show;
                        Show();
                    }

                    void OnDestroy()
                    {
                        if (Hero != null)
                        {
                            Hero.Changed -= Show;
                        }
                    }

                    private void Show()
                    {
                        if (Label != null && Hero != null)
                        {
                            Label.text = $"{Hero.Name}: {Hero.Health}/{Hero.MaxHealth}";
                        }
                    }
                }

                public class SpikeTrap : MonoBehaviour
                {
                    public Hero? Victim;

                    IEnumerator Start()
                    {
                        for (int stab = 0; stab < 3; stab++)
                        {
                            yield return new WaitForSeconds(0.5f);
                            Victim?.TakeDamage(4);
                        }
                    }
                }
                """,
                """
                Printed, it reads:

                ```text
                Ayla: 30/30

                Ayla: 26/30

                Ayla: 22/30

                Ayla: 18/30
                ```

                Hero is a plain C# class: the rules, with no Unity in them. It raises Changed whenever its health changes. HealthDisplay subscribes Show to that event, so the trap never has to know there's a screen: it hurts the hero, the hero tells whoever is listening, and the screen catches up. OnDestroy unsubscribes, so a screen that's gone isn't left listening (lesson 3.7.6). `Victim?.TakeDamage(4)` is safe here because Hero isn't a Unity object, so it has no fake null.

                **Try this:** delete `Hero.Changed += Show;`. The screen says 30/30 for the whole game, though the hero ends on 18.
                """),
            new WorkedExample(
                "Once a frame, and only when it changes",
                """
                using System.Collections;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Purse purse = new GameObject("Purse").AddComponent<Purse>();
                purse.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class Purse : MonoBehaviour
                {
                    public TextMeshProUGUI? Label;

                    private int _gold;

                    IEnumerator Start()
                    {
                        Show();
                        yield return null;
                        for (int coin = 0; coin < 3; coin++)
                        {
                            _gold += 5;
                            Show();
                        }

                        yield return null;
                        Show();
                        Debug.Log($"Ayla counts her gold: {_gold}.");
                    }

                    private void Show()
                    {
                        if (Label != null)
                        {
                            Label.text = $"Gold: {_gold}";
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Gold: 0

                Gold: 15
                Ayla counts her gold: 15.
                ```

                Frame 1 prints `Gold: 0`. On frame 2, the text is set three times, to 5, 10 and 15, but the canvas is only printed at the end of the frame, so you see 15 once. On frame 3, Show sets `Gold: 15` again: nothing has changed, so nothing new is printed. The Debug.Log line goes straight to the console, with no blank line before it, because it isn't part of the canvas.

                **Try this:** put `yield return null;` inside the for loop, after Show. Now each coin gets a frame of its own, and the canvas prints 5, 10 and 15 one after another.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Bed bed = new GameObject("Bed").AddComponent<Bed>();
                bed.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class Bed : MonoBehaviour
                {
                    public TextMeshProUGUI? Label;

                    void Start()
                    {
                        if (Label == null)
                        {
                            return;
                        }

                        Label.text = "Ayla is asleep.";
                        Label.text = "Ayla is awake.";
                    }
                }
                """,
                "What is printed?",
                ["Ayla is awake. only", "Ayla is asleep., a blank line, then Ayla is awake.", "Ayla is asleep. only", "Ayla is asleep. and Ayla is awake., one under the other"],
                0,
                "Both are set in the same frame, and the canvas is printed once, at the end of it, with the text it has then."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Calendar calendar = new GameObject("Calendar").AddComponent<Calendar>();
                calendar.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Day");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class Calendar : MonoBehaviour
                {
                    public TextMeshProUGUI? Label;

                    private int _day = 1;

                    IEnumerator Start()
                    {
                        Show();
                        yield return new WaitForSeconds(1f);
                        _day++;
                        yield return new WaitForSeconds(1f);
                        _day++;
                        Show();
                    }

                    private void Show()
                    {
                        if (Label != null)
                        {
                            Label.text = $"Day {_day}";
                        }
                    }
                }
                """,
                "What is printed?",
                ["Day 1, a blank line, then Day 3", "Day 1, Day 2 and Day 3, with blank lines between", "Day 1 only", "Day 3 only"],
                0,
                "The first change isn't followed by Show, so the screen never says Day 2. The second change is, and by then the day is 3."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Chest chest = new GameObject("Chest").AddComponent<Chest>();
                chest.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class Chest : MonoBehaviour
                {
                    public TextMeshProUGUI? Label;

                    IEnumerator Start()
                    {
                        if (Label == null)
                        {
                            yield break;
                        }

                        Label.text = "Gold: 5";
                        yield return null;
                        Label.text = "Gold: 5";
                        yield return null;
                        Label.text = "Gold: 10";
                    }
                }
                """,
                "How many times is the canvas printed?",
                ["Twice: Gold: 5, then Gold: 10", "Three times", "Once: Gold: 10", "Once: Gold: 5"],
                0,
                "On frame 2 the text is set to what it already says, so the canvas reads the same and isn't printed again."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.9.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the bells",
                Prompt = """
                    The bell tower shows its count once and stops. Replace the `yield break;` with a loop that rings three times, once a second: each time, wait a second, add one to `_rings`, and show it again. It should print:

                    ```text
                    Bells rung: 0

                    Bells rung: 1

                    Bells rung: 2

                    Bells rung: 3
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    BellTower tower = new GameObject("Bell Tower").AddComponent<BellTower>();
                    tower.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Bells");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class BellTower : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;

                        private int _rings;

                        IEnumerator Start()
                        {
                            Show();
                            yield break;
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = $"Bells rung: {_rings}";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Bells rung: 0\n\nBells rung: 1\n\nBells rung: 2\n\nBells rung: 3",
                MustContain = ["new WaitForSeconds(1f)", "_rings++", "for ("],
                MustNotContain = ["Bells rung: 1"],
                Hint = "A for loop that runs three times, with the wait, the `_rings++` and the Show inside it, in that order.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    BellTower tower = new GameObject("Bell Tower").AddComponent<BellTower>();
                    tower.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Bells");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class BellTower : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;

                        private int _rings;

                        IEnumerator Start()
                        {
                            Show();
                            for (int ring = 0; ring < 3; ring++)
                            {
                                yield return new WaitForSeconds(1f);
                                _rings++;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = $"Bells rung: {_rings}";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The hourglass",
                Prompt = """
                    Write a program with a canvas holding a text called `Sand`, and a game object called `Hourglass` holding a script `Hourglass`, with a link `public TextMeshProUGUI? Label;` and a private int `_grains`, starting at 3.

                    Its Start is a coroutine: it shows the grains, then every half second takes one away and shows them again, until none are left. A private method `Show()` writes `Sand: 3`, or, when no grains are left, `The sand has run out.`:

                    ```text
                    Sand: 3

                    Sand: 2

                    Sand: 1

                    The sand has run out.
                    ```
                    """,
                ExpectedOutput = "Sand: 3\n\nSand: 2\n\nSand: 1\n\nThe sand has run out.",
                MustContain = ["IEnumerator Start()", "new WaitForSeconds(0.5f)", "private void Show()", "_grains--", "public TextMeshProUGUI? Label;"],
                MustNotContain = ["Sand: 3", "Sand: 2"],
                Hint = "The torch's shape: Show first, then a while loop over `_grains > 0` with the wait, the `_grains--` and Show inside. Show uses `?:` to choose between the two texts.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Hourglass hourglass = new GameObject("Hourglass").AddComponent<Hourglass>();
                    hourglass.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Sand");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Hourglass : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;

                        private int _grains = 3;

                        IEnumerator Start()
                        {
                            Show();
                            while (_grains > 0)
                            {
                                yield return new WaitForSeconds(0.5f);
                                _grains--;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = _grains > 0 ? $"Sand: {_grains}" : "The sand has run out.";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Catching her breath",
                Prompt = """
                    Write a program with a canvas holding a text called `Health`, and a game object called `Ayla` holding a script `Breather`, with a link `Label`, a public int `MaxHealth` of 30, and a private int `_health` of 20.

                    Its Start is a coroutine: it shows the health, then, while `_health < MaxHealth`, waits a second, adds 5 and shows it again:

                    ```text
                    Health: 20/30

                    Health: 25/30

                    Health: 30/30
                    ```
                    """,
                ExpectedOutput = "Health: 20/30\n\nHealth: 25/30\n\nHealth: 30/30",
                MustContain = ["while (_health < MaxHealth)", "new WaitForSeconds(1f)", "public int MaxHealth = 30;", "{MaxHealth}"],
                MustNotContain = ["25/30", "/30\""],
                Hint = "Show writes `$\"Health: {_health}/{MaxHealth}\"`. Call it before the loop and after each `_health += 5;`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Breather ayla = new GameObject("Ayla").AddComponent<Breather>();
                    ayla.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Breather : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;
                        public int MaxHealth = 30;

                        private int _health = 20;

                        IEnumerator Start()
                        {
                            Show();
                            while (_health < MaxHealth)
                            {
                                yield return new WaitForSeconds(1f);
                                _health += 5;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = $"Health: {_health}/{MaxHealth}";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.2.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the fuse",
                Prompt = """
                    Without looking back, write a program with a canvas holding a text called `Fuse`, and a game object called `Fuse` holding a script `Fuse`. The script counts a private int `_sparks` down from 3, one a second, showing it after every change, and when it reaches 0 the text says `BOOM!`:

                    ```text
                    Fuse: 3

                    Fuse: 2

                    Fuse: 1

                    BOOM!
                    ```
                    """,
                ExpectedOutput = "Fuse: 3\n\nFuse: 2\n\nFuse: 1\n\nBOOM!",
                MustContain = ["IEnumerator Start()", "new WaitForSeconds(1f)", "_sparks--", "Show();"],
                MustNotContain = ["Fuse: 3", "Fuse: 2", "Fuse: 1"],
                Hint = "A link to the text, the count in a field, a coroutine Start that waits, counts down and shows, and one Show method that writes the text.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    fuse.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Fuse");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Fuse : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;

                        private int _sparks = 3;

                        IEnumerator Start()
                        {
                            Show();
                            while (_sparks > 0)
                            {
                                yield return new WaitForSeconds(1f);
                                _sparks--;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = _sparks > 0 ? $"Fuse: {_sparks}" : "BOOM!";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A purse that tells",
                Prompt = """
                    Write a program with three parts:

                    - A plain C# class `Purse`, with `public int Gold { get; private set; }`, `public event Action? Changed;`, and a method `Add(int amount)` that adds to Gold and raises Changed.
                    - A script `GoldDisplay`, on the canvas's game object, with links `Label` and `Purse`. Its Start logs an error and returns if either is missing; otherwise it subscribes Show to the purse's Changed and shows `Gold: 0`. Its OnDestroy unsubscribes.
                    - A script `Mine`, on a game object called `Mine`, with a public `Purse? Purse`. Its Start is a coroutine that, three times, waits a second and adds 5 gold.

                    The set-up lines make one purse and give it to both scripts:

                    ```text
                    Gold: 0

                    Gold: 5

                    Gold: 10

                    Gold: 15
                    ```
                    """,
                ExpectedOutput = "Gold: 0\n\nGold: 5\n\nGold: 10\n\nGold: 15",
                MustContain = ["public event Action? Changed;", "Changed?.Invoke();", "Purse.Changed += Show;", "Purse.Changed -= Show;", "void OnDestroy()", "Add(5);"],
                MustNotContain = ["Gold: 5", "Gold: 10"],
                Hint = "The hero and its HealthDisplay from the lesson, with gold instead of health. Mine never touches the screen: it only adds to the purse.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Purse purse = new Purse();
                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GoldDisplay display = canvas.gameObject.AddComponent<GoldDisplay>();
                    display.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    display.Purse = purse;
                    new GameObject("Mine").AddComponent<Mine>().Purse = purse;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Purse
                    {
                        public event Action? Changed;

                        public int Gold { get; private set; }

                        public void Add(int amount)
                        {
                            Gold += amount;
                            Changed?.Invoke();
                        }
                    }

                    public class GoldDisplay : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;
                        public Purse? Purse;

                        void Start()
                        {
                            if (Label == null || Purse == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its label and its purse.");
                                return;
                            }

                            Purse.Changed += Show;
                            Show();
                        }

                        void OnDestroy()
                        {
                            if (Purse != null)
                            {
                                Purse.Changed -= Show;
                            }
                        }

                        private void Show()
                        {
                            if (Label != null && Purse != null)
                            {
                                Label.text = $"Gold: {Purse.Gold}";
                            }
                        }
                    }

                    public class Mine : MonoBehaviour
                    {
                        public Purse? Purse;

                        IEnumerator Start()
                        {
                            for (int dig = 0; dig < 3; dig++)
                            {
                                yield return new WaitForSeconds(1f);
                                Purse?.Add(5);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Morning, noon and evening",
                Prompt = """
                    The clock shows the hour, but its second text, `Part`, stays empty. Make Show set `PartText` too, with a switch expression: `Morning` before hour 12, `Afternoon` before 18, and `Evening` from then on. Both texts are set in the same Show, so they always agree:

                    ```text
                    Hour: 6
                    Morning

                    Hour: 9
                    Morning

                    Hour: 12
                    Afternoon

                    Hour: 15
                    Afternoon

                    Hour: 18
                    Evening
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Clock clock = new GameObject("Clock").AddComponent<Clock>();
                    clock.HourText = AddChild<TextMeshProUGUI>(canvas.transform, "Hour");
                    clock.PartText = AddChild<TextMeshProUGUI>(canvas.transform, "Part");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Clock : MonoBehaviour
                    {
                        public TextMeshProUGUI? HourText;
                        public TextMeshProUGUI? PartText;

                        private int _hour = 6;

                        IEnumerator Start()
                        {
                            Show();
                            while (_hour < 18)
                            {
                                yield return new WaitForSeconds(1f);
                                _hour += 3;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (HourText != null)
                            {
                                HourText.text = $"Hour: {_hour}";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Hour: 6\nMorning\n\nHour: 9\nMorning\n\nHour: 12\nAfternoon\n\nHour: 15\nAfternoon\n\nHour: 18\nEvening",
                MustContain = ["PartText.text", "switch"],
                Hint = "Add a second if to Show, for PartText, setting it to `_hour switch { < 12 => \"Morning\", < 18 => \"Afternoon\", _ => \"Evening\" }`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Clock clock = new GameObject("Clock").AddComponent<Clock>();
                    clock.HourText = AddChild<TextMeshProUGUI>(canvas.transform, "Hour");
                    clock.PartText = AddChild<TextMeshProUGUI>(canvas.transform, "Part");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Clock : MonoBehaviour
                    {
                        public TextMeshProUGUI? HourText;
                        public TextMeshProUGUI? PartText;

                        private int _hour = 6;

                        IEnumerator Start()
                        {
                            Show();
                            while (_hour < 18)
                            {
                                yield return new WaitForSeconds(1f);
                                _hour += 3;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (HourText != null)
                            {
                                HourText.text = $"Hour: {_hour}";
                            }

                            if (PartText != null)
                            {
                                PartText.text = _hour switch
                                {
                                    < 12 => "Morning",
                                    < 18 => "Afternoon",
                                    _ => "Evening",
                                };
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.2.e7",
                Tier = ExerciseTier.Core,
                Title = "The treasury's thousands",
                Prompt = """
                    The treasury prints `Treasury: 1250 gold`, which is hard to read at a glance. Give the number a format specifier, so the thousands are separated by commas:

                    ```text
                    Treasury: 1,250 gold

                    Treasury: 2,500 gold

                    Treasury: 5,000 gold
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Treasury treasury = new GameObject("Treasury").AddComponent<Treasury>();
                    treasury.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Treasury : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;

                        private int _gold = 1250;

                        IEnumerator Start()
                        {
                            Show();
                            for (int tax = 0; tax < 2; tax++)
                            {
                                yield return new WaitForSeconds(1f);
                                _gold *= 2;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = $"Treasury: {_gold} gold";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Treasury: 1,250 gold\n\nTreasury: 2,500 gold\n\nTreasury: 5,000 gold",
                MustContain = ["{_gold:N0}"],
                Hint = "N0 is the specifier for a number with thousands separators and no decimal places (lesson 1.3.4).",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Treasury treasury = new GameObject("Treasury").AddComponent<Treasury>();
                    treasury.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Treasury : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;

                        private int _gold = 1250;

                        IEnumerator Start()
                        {
                            Show();
                            for (int tax = 0; tax < 2; tax++)
                            {
                                yield return new WaitForSeconds(1f);
                                _gold *= 2;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = $"Treasury: {_gold:N0} gold";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A fight you can watch",
                Prompt = """
                    Write a program with four parts:

                    - A plain C# class `Fighter`, made with a name and a starting health that's also its MaxHealth, with `Name`, `Health` and `MaxHealth` properties, `public event Action? Changed;`, and `Hit(int damage)`, which takes the damage off, never going below 0, and raises Changed.
                    - A canvas with three texts, `Hero`, `Foe` and `Result`.
                    - A script `FightScreen`, on the canvas's game object, with links to the three texts and two public fighters, `Hero` and `Foe`. Its Start logs an error and returns if any is missing; otherwise it subscribes Show to both fighters' Changed and shows them. Show writes each fighter as `Ayla: 30/30`, and the result as `The Cellar Rat falls.` once the foe's health is 0, or empty until then. OnDestroy unsubscribes.
                    - A script `Arena`, on a game object called `Arena`, with the same two public fighters. Its Start is a coroutine: while the foe has health, it waits half a second, then the hero hits the foe for 5, and if the foe still stands, the foe hits the hero for 2.

                    The set-up lines make Ayla with 30 health and a Cellar Rat with 12:

                    ```text
                    Ayla: 30/30
                    Cellar Rat: 12/12

                    Ayla: 28/30
                    Cellar Rat: 7/12

                    Ayla: 26/30
                    Cellar Rat: 2/12

                    Ayla: 26/30
                    Cellar Rat: 0/12
                    The Cellar Rat falls.
                    ```
                    """,
                ExpectedOutput = "Ayla: 30/30\nCellar Rat: 12/12\n\nAyla: 28/30\nCellar Rat: 7/12\n\nAyla: 26/30\nCellar Rat: 2/12\n\nAyla: 26/30\nCellar Rat: 0/12\nThe Cellar Rat falls.",
                MustContain = ["public event Action? Changed;", "Math.Max(", "Hero.Changed += Show;", "Foe.Changed += Show;", "new WaitForSeconds(0.5f)", "Foe.Hit(5);", "Hero.Hit(2);"],
                MustNotContain = ["28/30", "7/12"],
                Hint = "Each hit raises Changed, and Show writes all three texts, so the screen can't disagree with itself. Two hits in one frame print once, at the end of it. The result is `Foe.Health == 0 ? $\"The {Foe.Name} falls.\" : \"\"`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Fighter ayla = new Fighter("Ayla", 30);
                    Fighter rat = new Fighter("Cellar Rat", 12);
                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    FightScreen screen = canvas.gameObject.AddComponent<FightScreen>();
                    screen.HeroText = AddChild<TextMeshProUGUI>(canvas.transform, "Hero");
                    screen.FoeText = AddChild<TextMeshProUGUI>(canvas.transform, "Foe");
                    screen.ResultText = AddChild<TextMeshProUGUI>(canvas.transform, "Result");
                    screen.Hero = ayla;
                    screen.Foe = rat;
                    Arena arena = new GameObject("Arena").AddComponent<Arena>();
                    arena.Hero = ayla;
                    arena.Foe = rat;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Fighter
                    {
                        public Fighter(string name, int health)
                        {
                            Name = name;
                            MaxHealth = health;
                            Health = health;
                        }

                        public event Action? Changed;

                        public string Name { get; }

                        public int MaxHealth { get; }

                        public int Health { get; private set; }

                        public void Hit(int damage)
                        {
                            Health = Math.Max(Health - damage, 0);
                            Changed?.Invoke();
                        }
                    }

                    public class FightScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? HeroText;
                        public TextMeshProUGUI? FoeText;
                        public TextMeshProUGUI? ResultText;
                        public Fighter? Hero;
                        public Fighter? Foe;

                        void Start()
                        {
                            if (HeroText == null || FoeText == null || ResultText == null || Hero == null || Foe == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three texts and both fighters.");
                                return;
                            }

                            Hero.Changed += Show;
                            Foe.Changed += Show;
                            Show();
                        }

                        void OnDestroy()
                        {
                            if (Hero != null)
                            {
                                Hero.Changed -= Show;
                            }

                            if (Foe != null)
                            {
                                Foe.Changed -= Show;
                            }
                        }

                        private void Show()
                        {
                            if (HeroText == null || FoeText == null || ResultText == null || Hero == null || Foe == null)
                            {
                                return;
                            }

                            HeroText.text = $"{Hero.Name}: {Hero.Health}/{Hero.MaxHealth}";
                            FoeText.text = $"{Foe.Name}: {Foe.Health}/{Foe.MaxHealth}";
                            ResultText.text = Foe.Health == 0 ? $"The {Foe.Name} falls." : "";
                        }
                    }

                    public class Arena : MonoBehaviour
                    {
                        public Fighter? Hero;
                        public Fighter? Foe;

                        IEnumerator Start()
                        {
                            if (Hero == null || Foe == null)
                            {
                                yield break;
                            }

                            while (Foe.Health > 0)
                            {
                                yield return new WaitForSeconds(0.5f);
                                Foe.Hit(5);
                                if (Foe.Health > 0)
                                {
                                    Hero.Hit(2);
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
                Id = "5.9.2.pc1",
                Title = "A torch on the screen",
                Steps = """
                    1. Open Practice and the UI Practice scene. Choose GameObject > UI (Canvas) > Text - TextMeshPro: the new text goes under the Canvas you already have. Rename it Torch Text, and in its Rect Transform set Pos Y to -150 and Width to 600, so it sits under the title.
                    2. Make a MonoBehaviour Script called Torch with the code below, and save it. Switch to Unity and check the Console window has no red errors.
                    3. Choose GameObject > Create Empty, name it Torch, and add the Torch script. Drag Torch Text onto its Label box, and save the scene.
                    4. Press Play, watch the Game view for four seconds, and stop.

                    ```
                    using System.Collections;
                    using TMPro;
                    using UnityEngine;

                    public class Torch : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _label;

                        private int _minutes = 3;

                        IEnumerator Start()
                        {
                            Show();
                            while (_minutes > 0)
                            {
                                yield return new WaitForSeconds(1f);
                                _minutes--;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (_label == null)
                            {
                                return;
                            }

                            _label.text = _minutes > 0 ? $"Torch: {_minutes} min left" : "The torch gutters out.";
                        }
                    }
                    ```
                    """,
                Expected = """
                    Under the title, the torch's text says `Torch: 3 min left`, then 2 and 1, a second apart, and then `The torch gutters out.` and stays. When you stop, Torch Text says New Text again, as it was saved.
                    """,
                Troubleshooting = """
                    - The text stays on New Text: the Label box is empty, so Show returns at once. Drag Torch Text onto it in Edit mode and save.
                    - The text never changes after 3: the `_minutes--;` or the Show inside the loop is missing.
                    - Two texts overlap in the middle: Torch Text's Pos Y wasn't set. Set it to -150.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.9.2.d1",
                Prompt = """
                    The screen is always a hit behind: when Ayla is down to 0 health, it still says 10. Fix it so it prints:

                    ```text
                    Health: 30

                    Health: 20

                    Health: 10

                    Health: 0
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Gauntlet gauntlet = new GameObject("Gauntlet").AddComponent<Gauntlet>();
                    gauntlet.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Gauntlet : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;

                        private int _health = 30;

                        IEnumerator Start()
                        {
                            Show();
                            for (int hit = 0; hit < 3; hit++)
                            {
                                yield return new WaitForSeconds(1f);
                                Show();
                                _health -= 10;
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = $"Health: {_health}";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Health: 30\n\nHealth: 20\n\nHealth: 10\n\nHealth: 0",
                Hint = "Show writes the value as it is when Show runs. Does it run before or after the change it should show?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Gauntlet gauntlet = new GameObject("Gauntlet").AddComponent<Gauntlet>();
                    gauntlet.Label = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Gauntlet : MonoBehaviour
                    {
                        public TextMeshProUGUI? Label;

                        private int _health = 30;

                        IEnumerator Start()
                        {
                            Show();
                            for (int hit = 0; hit < 3; hit++)
                            {
                                yield return new WaitForSeconds(1f);
                                _health -= 10;
                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (Label != null)
                            {
                                Label.text = $"Health: {_health}";
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Where should the hero's health live?",
                null,
                ["In a field or a plain C# object; the text only shows it", "In the health text, read back with int.Parse when needed", "In the Canvas component", "In the Console window"],
                0,
                "The value is the game's; the text is a picture of it, repainted from the value whenever it changes."),
            new QuizQuestion(
                "A script adds 5 to `_gold` but doesn't call Show. What does the screen say?",
                null,
                ["The old amount, until something calls Show", "The new amount: Unity notices the change", "Nothing: the text is cleared", "It logs a warning"],
                0,
                "A text shows what was last put in it. Nothing watches your fields for you."),
            new QuizQuestion(
                "On your phone, a script sets the same text three times in one frame. How many times is the canvas printed for that frame?",
                null,
                ["Once, with the last value", "Three times", "Not at all", "Twice"],
                0,
                "The canvas is printed at the end of a frame in which it changed, once, as it is then."),
            new QuizQuestion(
                "Why build all a screen's text in one Show method?",
                null,
                ["The same values always show the same way, and the wording lives in one place", "Unity calls Show for you every frame", "TextMeshPro needs a method called Show", "It makes the text bigger"],
                0,
                "With one method writing the text, there's one place to change it and nothing to forget."),
            new QuizQuestion(
                "The rules live in a plain C# class. How does the screen's script learn that a value changed?",
                null,
                ["The class raises an event, and the script subscribes its Show method", "The script reads the class's fields in every Update, always", "Unity tells it", "It can't: the rules have to set the text themselves"],
                0,
                "An event lets the rules say something changed without knowing there's a screen at all."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.2.c1", "How do you keep a text in step with the game?", "Keep the value in a field, build the text from it in one Show method, and call Show at the start and after every change."),
            new RecapCard("5.9.2.c2", "Why never read a number back out of a text?", "The text is only a picture of the value. Parsing it breaks when the wording changes; the number belongs in a field."),
            new RecapCard("5.9.2.c3", "On your phone, when is a canvas printed again?", "At the end of a frame in which it reads differently from the last print: once a frame at most, with a blank line before it."),
            new RecapCard("5.9.2.c4", "How does a plain C# class tell a screen it changed?", "It raises an event, such as Changed; the screen's script subscribes Show, and unsubscribes in OnDestroy."),
        ],
    };

    private static LessonContent ButtonsAndOnClick() => new()
    {
        LessonId = "5.9.3",
        Concept = """
            A Button component turns a UI game object into something the player can click. Each button has an `onClick`, which is a **UnityEvent**: Unity's own kind of event, such as a button's onClick. Methods are added to it with AddListener, or in the Inspector. Each one added is a **listener**: a method added to an event, so it runs whenever the event happens. One click runs every listener.

            **Why you'd want it.** Rest, Attack, Open the map, New game: a menu is a set of buttons, and each one needs to do something when it's clicked.

            Think of a doorbell. The button by the door is wired to a chime, or two. Pressing it rings every chime it's wired to. The button doesn't know what the chimes are; it only knows to ring them.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using Sharpen.Engine.UI;
            using TMPro;

            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
            Button rest = AddChild<Button>(canvas.transform, "Rest");
            AddChild<TextMeshProUGUI>(rest.transform, "Text (TMP)").text = "Rest";

            rest.onClick.AddListener(() => Debug.Log("Ayla rests by the fire."));
            rest.onClick.Invoke();
            Application.Run();

            T AddChild<T>(Transform parent, string name) where T : Component
            {
                GameObject child = new GameObject(name);
                child.transform.SetParent(parent);
                return child.AddComponent<T>();
            }
            ```

            ```text
            Ayla rests by the fire.
            [1] Rest
            ```

            **Piece by piece:**

            - `using Sharpen.Engine.UI;` brings in Button, as `using UnityEngine.UI;` does in Unity.
            - `AddChild<Button>` puts a Button on a game object under the canvas. Its label is the TextMeshPro text under it, called Text (TMP), as Unity's menu names it. Printed, a button is its label after a number, `[1] Rest`; on the Run screen, you tap it.
            - `rest.onClick.AddListener(...)` adds a listener: here, a lambda (lesson 3.6.1) with no parameters. A listener is a UnityAction, a delegate type (lesson 3.5.1) like Action: it takes nothing and gives nothing back.
            - `rest.onClick.Invoke()` runs every listener, as a click does.

            **In a script.** A listener is usually a method, handed over as a method group (lesson 3.5.3): `RestButton.onClick.AddListener(Rest);`, added once, in Start.

            **In a check, nobody can click.** So the program presses its own buttons with onClick.Invoke(). To see the screen before and after each press, this course uses a small script that presses buttons one a frame, after every Start has run:

            ```
            public class Playtest : MonoBehaviour
            {
                public Button[] Presses = [];

                IEnumerator Start()
                {
                    foreach (Button button in Presses)
                    {
                        yield return null;
                        button.onClick.Invoke();
                    }
                }
            }
            ```

            When you press Run instead, you click for yourself, and while a button is on the screen, the game waits for you.

            **Buttons that can't be used.** `button.interactable = false;` greys a button out: it's shown, but clicks are ignored. Printed, it has `[-]` instead of a number. Invoke doesn't check interactable: only a real click does.

            **In Unity.** GameObject > UI (Canvas) > Button - TextMeshPro makes a Button with a Text (TMP) under it. Clicks reach it through the **EventSystem**, the game object Unity makes beside your first canvas: without it, nothing can be clicked. A button's Inspector also has an On Click () list: pick a game object and one of its scripts' public methods, and that's a listener too, saved with the scene. Lesson 6.5.2 shows more of that list.

            **The rules:**

            1. Button needs `using Sharpen.Engine.UI;` on your phone, and `using UnityEngine.UI;` in Unity.
            2. Add a listener once, usually in Start: a method's name, or a lambda with no parameters.
            3. A click, or onClick.Invoke(), runs every listener, in the order they were added.
            4. `RemoveListener(Rest)` takes one away.
            5. `interactable = false` shows the button but ignores clicks.

            **Common mistakes:**

            - `AddListener(Rest())`, with brackets. That calls Rest at once and hands AddListener what it gives back, which is nothing: **CS1503**, saying Argument 1 can't be converted from 'void' to UnityAction.
            - A lambda with a parameter, such as `AddListener(x => Rest())`. A click hands over nothing, so it's **CS1593**, saying the delegate UnityAction doesn't take 1 argument.
            - Adding a listener in Update. Every frame adds one more, so one click runs it hundreds of times.
            - In Unity, wiring the same method in the On Click () list and in code. Each click runs it twice.
            """,
        UnderTheHood = """
            **What's inside a UnityEvent.** A list of listeners, like a C# event's invocation list (lesson 3.5.7), and Invoke calls them in order. Unlike a C# event, anyone holding the button can call Invoke, which is what lets a check press a button. A UnityEvent can also hold listeners saved by the Editor, the On Click () list's, which is what makes it Unity's own: they're kept with the scene, so they work without code wiring them up. RemoveAllListeners takes away the ones added in code, but not those.

            **What a click does.** The EventSystem asks each canvas's Graphic Raycaster, a component Unity's menu adds to a canvas, which UI is under the pointer, and tells the button on top. The button checks it's interactable and switched on, and only then calls onClick.Invoke(). That's why calling Invoke yourself skips the check: the check comes before it.

            **Copies start clean.** Listeners added in code belong to that one button. A copy made with Instantiate (lesson 5.6.2) doesn't have them, so a script wires its copies itself.

            **On your phone.** Sharpen's page passes your tap to the button, as the EventSystem would, at the start of a frame, before Update. A check has nobody to tap, so once its scripts are done, the game ends, buttons and all.
            """,
        Words =
        [
            new GlossaryWord("EventSystem", "The game object Unity makes beside your first canvas, which passes the player's clicks and keys to the UI."),
        ],
        Examples =
        [
            new WorkedExample(
                "A button that does one thing",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Button rest = AddChild<Button>(canvas.transform, "Rest");
                AddChild<TextMeshProUGUI>(rest.transform, "Text (TMP)").text = "Rest";

                rest.onClick.AddListener(() => Debug.Log("Ayla rests by the fire."));
                rest.onClick.Invoke();
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                """
                This prints:

                ```text
                Ayla rests by the fire.
                [1] Rest
                ```

                The set-up lines wire the button, as the On Click () list would, and press it once. Invoke runs the lambda straight away, so its line is logged before the game even starts. Then Application.Run draws the canvas: one button, numbered 1.

                **Try this:** call `rest.onClick.Invoke();` twice. The line is logged twice, but the canvas is still printed once: pressing a button doesn't change how it looks.
                """),
            new WorkedExample(
                "Resting by the campfire",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI health = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                Button rest = AddButton(canvas.transform, "Rest");
                Campfire campfire = canvas.gameObject.AddComponent<Campfire>();
                campfire.HealthText = health;
                campfire.RestButton = rest;
                new GameObject("Playtest").AddComponent<Playtest>().Presses = [rest, rest];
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

                public class Campfire : MonoBehaviour
                {
                    public TextMeshProUGUI? HealthText;
                    public Button? RestButton;
                    public int MaxHealth = 30;

                    private int _health = 20;

                    void Start()
                    {
                        if (HealthText == null || RestButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its health text and its rest button.");
                            return;
                        }

                        RestButton.onClick.AddListener(Rest);
                        Show();
                    }

                    private void Rest()
                    {
                        _health = Mathf.Min(_health + 5, MaxHealth);
                        Show();
                    }

                    private void Show()
                    {
                        if (HealthText == null || RestButton == null)
                        {
                            return;
                        }

                        HealthText.text = $"Health: {_health}/{MaxHealth}";
                        RestButton.interactable = _health < MaxHealth;
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Presses = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Presses)
                        {
                            yield return null;
                            button.onClick.Invoke();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Health: 20/30
                [1] Rest

                Health: 25/30
                [1] Rest

                Health: 30/30
                [-] Rest
                ```

                AddButton is a second helper: a button and its label in one call. Campfire's Start adds its own method, Rest, as a listener, and shows the health. The playtest presses Rest on frames 2 and 3, after every Start has run, and the canvas is printed after each. Show sets interactable as well as the text, so once Ayla is at full health, Rest is greyed out: a button's state is part of the screen, kept up to date in the same place.

                **Try this:** give the playtest three presses. The third runs Rest anyway, because Invoke doesn't check interactable, but Rest changes nothing at full health, so nothing new is printed. A real click on a greyed-out button wouldn't run it at all.
                """),
            new WorkedExample(
                "One method, two buttons",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Shop shop = canvas.gameObject.AddComponent<Shop>();
                shop.GoldText = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                shop.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                shop.PotionButton = AddButton(canvas.transform, "Potion, 4 gold");
                shop.TorchButton = AddButton(canvas.transform, "Torch, 2 gold");
                new GameObject("Playtest").AddComponent<Playtest>().Presses = [shop.PotionButton, shop.TorchButton, shop.PotionButton];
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

                public class Shop : MonoBehaviour
                {
                    public TextMeshProUGUI? GoldText;
                    public TextMeshProUGUI? MessageText;
                    public Button? PotionButton;
                    public Button? TorchButton;

                    private int _gold = 8;
                    private string _message = "Welcome, traveller.";

                    void Start()
                    {
                        if (GoldText == null || MessageText == null || PotionButton == null || TorchButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its two texts and both buttons.");
                            return;
                        }

                        PotionButton.onClick.AddListener(() => Buy("potion", 4));
                        TorchButton.onClick.AddListener(() => Buy("torch", 2));
                        Show();
                    }

                    private void Buy(string item, int price)
                    {
                        if (_gold < price)
                        {
                            _message = $"Not enough gold for a {item}.";
                        }
                        else
                        {
                            _gold -= price;
                            _message = $"Ayla buys a {item}.";
                        }

                        Show();
                    }

                    private void Show()
                    {
                        if (GoldText != null && MessageText != null)
                        {
                            GoldText.text = $"Gold: {_gold}";
                            MessageText.text = _message;
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Presses = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Presses)
                        {
                            yield return null;
                            button.onClick.Invoke();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Gold: 8
                Welcome, traveller.
                [1] Potion, 4 gold
                [2] Torch, 2 gold

                Gold: 4
                Ayla buys a potion.
                [1] Potion, 4 gold
                [2] Torch, 2 gold

                Gold: 2
                Ayla buys a torch.
                [1] Potion, 4 gold
                [2] Torch, 2 gold

                Gold: 2
                Not enough gold for a potion.
                [1] Potion, 4 gold
                [2] Torch, 2 gold
                ```

                A click hands its listener nothing, but Buy wants an item and a price. A lambda bridges the two: each button gets a little lambda that calls Buy with its own values. One method serves the whole shop, however many buttons it has.

                **Try this:** add a third button, `Bread, 1 gold`, with its own field and its own lambda. Buy doesn't change at all.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Button bell = AddChild<Button>(canvas.transform, "Bell");
                AddChild<TextMeshProUGUI>(bell.transform, "Text (TMP)").text = "Ring";
                bell.onClick.Invoke();
                bell.onClick.AddListener(() => Debug.Log("Dong!"));
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does this print?",
                ["[1] Ring only", "Dong!, then [1] Ring", "[1] Ring, then Dong!", "Nothing: it doesn't compile"],
                0,
                "The button is pressed before anything is listening. Invoke runs the listeners there are then: none."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Button gate = AddChild<Button>(canvas.transform, "Gate");
                AddChild<TextMeshProUGUI>(gate.transform, "Text (TMP)").text = "Raise the gate";
                gate.onClick.AddListener(() => Debug.Log("The chains rattle."));
                gate.onClick.AddListener(() => Debug.Log("The gate rises."));
                gate.onClick.Invoke();
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does this print?",
                ["The chains rattle., The gate rises., then [1] Raise the gate", "The gate rises. only, then [1] Raise the gate", "The chains rattle. only, then [1] Raise the gate", "The gate rises., The chains rattle., then [1] Raise the gate"],
                0,
                "Adding a second listener doesn't replace the first. One press runs both, in the order they were added."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Button door = AddChild<Button>(canvas.transform, "Door");
                AddChild<TextMeshProUGUI>(door.transform, "Text (TMP)").text = "Open";
                door.interactable = false;
                door.onClick.AddListener(() => Debug.Log("The door opens."));
                door.onClick.Invoke();
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does this print?",
                ["The door opens., then [-] Open", "[-] Open only", "The door opens., then [1] Open", "[1] Open only"],
                0,
                "Invoke runs the listeners whether or not the button is interactable: only a real click checks. The button is still shown greyed out, as [-]."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.9.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Ring the bell",
                Prompt = """
                    This bell has a button but nothing listening to it. Add a listener with a lambda that logs `Dong!`, then press the button twice with `bell.onClick.Invoke();`, before Application.Run:

                    ```text
                    Dong!
                    Dong!
                    [1] Ring
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button bell = AddChild<Button>(canvas.transform, "Bell");
                    AddChild<TextMeshProUGUI>(bell.transform, "Text (TMP)").text = "Ring";
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
                ExpectedOutput = "Dong!\nDong!\n[1] Ring",
                MustContain = ["bell.onClick.AddListener(() => Debug.Log(\"Dong!\"));", "bell.onClick.Invoke();"],
                Hint = "Add the listener first, then press. A press before the listener is added runs nothing.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button bell = AddChild<Button>(canvas.transform, "Bell");
                    AddChild<TextMeshProUGUI>(bell.transform, "Text (TMP)").text = "Ring";
                    bell.onClick.AddListener(() => Debug.Log("Dong!"));
                    bell.onClick.Invoke();
                    bell.onClick.Invoke();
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
                Id = "5.9.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Dig for gold",
                Prompt = """
                    Write a program with the AddChild and AddButton helpers, and a canvas holding a text called `Gold` and a button `Dig`. A script `Mine`, on the canvas's game object, has links `GoldText` and `DigButton`. Its Start checks the links, adds its private method `Dig` as a listener with `DigButton.onClick.AddListener(Dig);`, and shows the gold. Dig adds 5 gold and shows it.

                    Add the lesson's Playtest, and have it press Dig three times:

                    ```text
                    Gold: 0
                    [1] Dig

                    Gold: 5
                    [1] Dig

                    Gold: 10
                    [1] Dig

                    Gold: 15
                    [1] Dig
                    ```
                    """,
                ExpectedOutput = "Gold: 0\n[1] Dig\n\nGold: 5\n[1] Dig\n\nGold: 10\n[1] Dig\n\nGold: 15\n[1] Dig",
                MustContain = ["DigButton.onClick.AddListener(Dig);", "public Button[] Presses", "button.onClick.Invoke();", "IEnumerator Start()", "Button AddButton(Transform parent, string label)"],
                MustNotContain = ["Gold: 5", "Gold: 10"],
                Hint = "The campfire, with gold for health and no limit. The playtest's Presses are `[dig, dig, dig]`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI gold = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    Button dig = AddButton(canvas.transform, "Dig");
                    Mine mine = canvas.gameObject.AddComponent<Mine>();
                    mine.GoldText = gold;
                    mine.DigButton = dig;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [dig, dig, dig];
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

                    public class Mine : MonoBehaviour
                    {
                        public TextMeshProUGUI? GoldText;
                        public Button? DigButton;

                        private int _gold;

                        void Start()
                        {
                            if (GoldText == null || DigButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its gold text and its dig button.");
                                return;
                            }

                            DigButton.onClick.AddListener(Dig);
                            Show();
                        }

                        private void Dig()
                        {
                            _gold += 5;
                            Show();
                        }

                        private void Show()
                        {
                            if (GoldText != null)
                            {
                                GoldText.text = $"Gold: {_gold}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Light and snuff",
                Prompt = """
                    Write a program with a canvas holding a text called `Lantern` and two buttons, `Light` and `Snuff`. A script `Lantern`, on the canvas's game object, has links `StateText`, `LightButton` and `SnuffButton`, and a private bool `_lit`. Start checks the links, adds a listener to each button, and shows the lantern. Light sets `_lit` to true and Snuff to false; each then shows it.

                    Show writes `The lantern is lit.` or `The lantern is dark.`, and sets `LightButton.interactable = !_lit;` and `SnuffButton.interactable = _lit;`. A playtest presses Light, then Snuff. Watch the numbers: only buttons that can be used are numbered.

                    ```text
                    The lantern is dark.
                    [1] Light
                    [-] Snuff

                    The lantern is lit.
                    [-] Light
                    [1] Snuff

                    The lantern is dark.
                    [1] Light
                    [-] Snuff
                    ```
                    """,
                ExpectedOutput = "The lantern is dark.\n[1] Light\n[-] Snuff\n\nThe lantern is lit.\n[-] Light\n[1] Snuff\n\nThe lantern is dark.\n[1] Light\n[-] Snuff",
                MustContain = ["LightButton.interactable = !_lit;", "SnuffButton.interactable = _lit;", "onClick.AddListener(", "public Button[] Presses"],
                Hint = "Two small listener methods, LightUp and Snuff, each setting `_lit` and calling Show. Show sets the text with `?:` and both buttons' interactable.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Lantern lantern = canvas.gameObject.AddComponent<Lantern>();
                    lantern.StateText = AddChild<TextMeshProUGUI>(canvas.transform, "Lantern");
                    lantern.LightButton = AddButton(canvas.transform, "Light");
                    lantern.SnuffButton = AddButton(canvas.transform, "Snuff");
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [lantern.LightButton, lantern.SnuffButton];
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

                    public class Lantern : MonoBehaviour
                    {
                        public TextMeshProUGUI? StateText;
                        public Button? LightButton;
                        public Button? SnuffButton;

                        private bool _lit;

                        void Start()
                        {
                            if (StateText == null || LightButton == null || SnuffButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its text and both buttons.");
                                return;
                            }

                            LightButton.onClick.AddListener(LightUp);
                            SnuffButton.onClick.AddListener(Snuff);
                            Show();
                        }

                        private void LightUp()
                        {
                            _lit = true;
                            Show();
                        }

                        private void Snuff()
                        {
                            _lit = false;
                            Show();
                        }

                        private void Show()
                        {
                            if (StateText == null || LightButton == null || SnuffButton == null)
                            {
                                return;
                            }

                            StateText.text = _lit ? "The lantern is lit." : "The lantern is dark.";
                            LightButton.interactable = !_lit;
                            SnuffButton.interactable = _lit;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.3.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the shrine",
                Prompt = """
                    Without looking back, write a program with a canvas holding a text called `Blessings` and a button `Pray`. A script `Shrine` adds a listener to the button in Start; each prayer adds one blessing and shows the count. A playtest presses Pray twice:

                    ```text
                    Blessings: 0
                    [1] Pray

                    Blessings: 1
                    [1] Pray

                    Blessings: 2
                    [1] Pray
                    ```
                    """,
                ExpectedOutput = "Blessings: 0\n[1] Pray\n\nBlessings: 1\n[1] Pray\n\nBlessings: 2\n[1] Pray",
                MustContain = ["using Sharpen.Engine.UI;", "onClick.AddListener(", "onClick.Invoke();", "IEnumerator Start()"],
                MustNotContain = ["Blessings: 1", "Blessings: 2"],
                Hint = "The helpers, the canvas, a script with two links, a listener added in Start, one Show method, and the Playtest.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Shrine shrine = canvas.gameObject.AddComponent<Shrine>();
                    shrine.BlessingsText = AddChild<TextMeshProUGUI>(canvas.transform, "Blessings");
                    shrine.PrayButton = AddButton(canvas.transform, "Pray");
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [shrine.PrayButton, shrine.PrayButton];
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

                    public class Shrine : MonoBehaviour
                    {
                        public TextMeshProUGUI? BlessingsText;
                        public Button? PrayButton;

                        private int _blessings;

                        void Start()
                        {
                            if (BlessingsText == null || PrayButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its text and its button.");
                                return;
                            }

                            PrayButton.onClick.AddListener(Pray);
                            Show();
                        }

                        private void Pray()
                        {
                            _blessings++;
                            Show();
                        }

                        private void Show()
                        {
                            if (BlessingsText != null)
                            {
                                BlessingsText.text = $"Blessings: {_blessings}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The torch for sale",
                Prompt = """
                    The shop has two buttons, but only the potion is wired. In Start, wire the torch too, with a lambda that calls Buy with `"torch"` and its price, 2. The playtest presses Torch, Potion, Torch:

                    ```text
                    Gold: 5
                    Welcome, traveller.
                    [1] Potion, 4 gold
                    [2] Torch, 2 gold

                    Gold: 3
                    Ayla buys a torch.
                    [1] Potion, 4 gold
                    [2] Torch, 2 gold

                    Gold: 3
                    Not enough gold for a potion.
                    [1] Potion, 4 gold
                    [2] Torch, 2 gold

                    Gold: 1
                    Ayla buys a torch.
                    [1] Potion, 4 gold
                    [2] Torch, 2 gold
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Shop shop = canvas.gameObject.AddComponent<Shop>();
                    shop.GoldText = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    shop.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    shop.PotionButton = AddButton(canvas.transform, "Potion, 4 gold");
                    shop.TorchButton = AddButton(canvas.transform, "Torch, 2 gold");
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [shop.TorchButton, shop.PotionButton, shop.TorchButton];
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

                    public class Shop : MonoBehaviour
                    {
                        public TextMeshProUGUI? GoldText;
                        public TextMeshProUGUI? MessageText;
                        public Button? PotionButton;
                        public Button? TorchButton;

                        private int _gold = 5;
                        private string _message = "Welcome, traveller.";

                        void Start()
                        {
                            if (GoldText == null || MessageText == null || PotionButton == null || TorchButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its two texts and both buttons.");
                                return;
                            }

                            PotionButton.onClick.AddListener(() => Buy("potion", 4));
                            Show();
                        }

                        private void Buy(string item, int price)
                        {
                            if (_gold < price)
                            {
                                _message = $"Not enough gold for a {item}.";
                            }
                            else
                            {
                                _gold -= price;
                                _message = $"Ayla buys a {item}.";
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (GoldText != null && MessageText != null)
                            {
                                GoldText.text = $"Gold: {_gold}";
                                MessageText.text = _message;
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 5\nWelcome, traveller.\n[1] Potion, 4 gold\n[2] Torch, 2 gold\n\nGold: 3\nAyla buys a torch.\n[1] Potion, 4 gold\n[2] Torch, 2 gold\n\nGold: 3\nNot enough gold for a potion.\n[1] Potion, 4 gold\n[2] Torch, 2 gold\n\nGold: 1\nAyla buys a torch.\n[1] Potion, 4 gold\n[2] Torch, 2 gold",
                MustContain = ["TorchButton.onClick.AddListener(() => Buy(\"torch\", 2));"],
                Hint = "One line, under the potion's: the same shape, with the torch's button, name and price.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Shop shop = canvas.gameObject.AddComponent<Shop>();
                    shop.GoldText = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    shop.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    shop.PotionButton = AddButton(canvas.transform, "Potion, 4 gold");
                    shop.TorchButton = AddButton(canvas.transform, "Torch, 2 gold");
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [shop.TorchButton, shop.PotionButton, shop.TorchButton];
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

                    public class Shop : MonoBehaviour
                    {
                        public TextMeshProUGUI? GoldText;
                        public TextMeshProUGUI? MessageText;
                        public Button? PotionButton;
                        public Button? TorchButton;

                        private int _gold = 5;
                        private string _message = "Welcome, traveller.";

                        void Start()
                        {
                            if (GoldText == null || MessageText == null || PotionButton == null || TorchButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its two texts and both buttons.");
                                return;
                            }

                            PotionButton.onClick.AddListener(() => Buy("potion", 4));
                            TorchButton.onClick.AddListener(() => Buy("torch", 2));
                            Show();
                        }

                        private void Buy(string item, int price)
                        {
                            if (_gold < price)
                            {
                                _message = $"Not enough gold for a {item}.";
                            }
                            else
                            {
                                _gold -= price;
                                _message = $"Ayla buys a {item}.";
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (GoldText != null && MessageText != null)
                            {
                                GoldText.text = $"Gold: {_gold}";
                                MessageText.text = _message;
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A lever that works once",
                Prompt = """
                    Write a program with a canvas holding a text called `Gate` and a button `Pull the lever`. A script `Lever`, on the canvas's game object, has links `GateText` and `LeverButton`; its Start checks them, adds its method `Pull` as a listener and shows `The gate is shut.`.

                    Pull logs `Ayla pulls the lever.`, takes itself off the button with `LeverButton.onClick.RemoveListener(Pull);`, greys the button out with `LeverButton.interactable = false;`, and shows `The gate grinds open.`. A playtest presses the lever twice: the second press finds no listener, so nothing happens.

                    ```text
                    The gate is shut.
                    [1] Pull the lever
                    Ayla pulls the lever.

                    The gate grinds open.
                    [-] Pull the lever
                    ```
                    """,
                ExpectedOutput = "The gate is shut.\n[1] Pull the lever\nAyla pulls the lever.\n\nThe gate grinds open.\n[-] Pull the lever",
                MustContain = ["LeverButton.onClick.AddListener(Pull);", "LeverButton.onClick.RemoveListener(Pull);", "LeverButton.interactable = false;", "Debug.Log(\"Ayla pulls the lever.\");"],
                Hint = "Keep whether the gate is open in a bool field, and let Show choose the text from it. Pull sets the bool after removing itself. Without RemoveListener, the second press would log the line again, since Invoke ignores interactable.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Lever lever = canvas.gameObject.AddComponent<Lever>();
                    lever.GateText = AddChild<TextMeshProUGUI>(canvas.transform, "Gate");
                    lever.LeverButton = AddButton(canvas.transform, "Pull the lever");
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [lever.LeverButton, lever.LeverButton];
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

                    public class Lever : MonoBehaviour
                    {
                        public TextMeshProUGUI? GateText;
                        public Button? LeverButton;

                        private bool _open;

                        void Start()
                        {
                            if (GateText == null || LeverButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its gate text and its lever button.");
                                return;
                            }

                            LeverButton.onClick.AddListener(Pull);
                            Show();
                        }

                        private void Pull()
                        {
                            Debug.Log("Ayla pulls the lever.");
                            if (LeverButton != null)
                            {
                                LeverButton.onClick.RemoveListener(Pull);
                                LeverButton.interactable = false;
                            }

                            _open = true;
                            Show();
                        }

                        private void Show()
                        {
                            if (GateText != null)
                            {
                                GateText.text = _open ? "The gate grinds open." : "The gate is shut.";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.3.e7",
                Tier = ExerciseTier.Core,
                Title = "A label for the button",
                Prompt = """
                    This button has no text on it, so Sharpen shows its game object's name instead, and in Unity it would be a blank box. Give it a label: a TextMeshProUGUI called `Text (TMP)` under the button, saying `Attack`:

                    ```text
                    Ayla swings her sword.
                    [1] Attack
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button attack = AddChild<Button>(canvas.transform, "Attack Button");
                    attack.onClick.AddListener(() => Debug.Log("Ayla swings her sword."));
                    attack.onClick.Invoke();
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
                ExpectedOutput = "Ayla swings her sword.\n[1] Attack",
                MustContain = ["AddChild<TextMeshProUGUI>(attack.transform, \"Text (TMP)\")"],
                Hint = "A label is a child of the button, not of the canvas: its parent is `attack.transform`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button attack = AddChild<Button>(canvas.transform, "Attack Button");
                    AddChild<TextMeshProUGUI>(attack.transform, "Text (TMP)").text = "Attack";
                    attack.onClick.AddListener(() => Debug.Log("Ayla swings her sword."));
                    attack.onClick.Invoke();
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
                Id = "5.9.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A fight with buttons",
                Prompt = """
                    Write a program with a canvas holding three texts, `Hero`, `Foe` and `Message`, and two buttons, `Attack` and `Heal`. A script `Fight`, on the canvas's game object, links all five, and keeps Ayla's health (starting at 20, with a public MaxHealth of 30), the rat's (starting at 12, of 12) and a message (starting as `A cellar rat bares its teeth.`).

                    - Attack takes 5 from the rat, never below 0, with the message `Ayla hits the rat for 5.`
                    - Heal gives Ayla 6, never above MaxHealth, with the message `Ayla drinks a potion: 6 health.`
                    - After either, the rat has its turn: if it still has health, it bites Ayla for 3 and the message gains ` The rat bites for 3.`; if not, it gains ` The rat lies still.` Then Show.
                    - Show writes the texts and sets both buttons' interactable to whether the rat still has health.

                    A playtest presses Attack, Heal, Attack, Attack:

                    ```text
                    Ayla: 20/30
                    Cellar Rat: 12/12
                    A cellar rat bares its teeth.
                    [1] Attack
                    [2] Heal

                    Ayla: 17/30
                    Cellar Rat: 7/12
                    Ayla hits the rat for 5. The rat bites for 3.
                    [1] Attack
                    [2] Heal

                    Ayla: 20/30
                    Cellar Rat: 7/12
                    Ayla drinks a potion: 6 health. The rat bites for 3.
                    [1] Attack
                    [2] Heal

                    Ayla: 17/30
                    Cellar Rat: 2/12
                    Ayla hits the rat for 5. The rat bites for 3.
                    [1] Attack
                    [2] Heal

                    Ayla: 17/30
                    Cellar Rat: 0/12
                    Ayla hits the rat for 5. The rat lies still.
                    [-] Attack
                    [-] Heal
                    ```
                    """,
                ExpectedOutput = "Ayla: 20/30\nCellar Rat: 12/12\nA cellar rat bares its teeth.\n[1] Attack\n[2] Heal\n\nAyla: 17/30\nCellar Rat: 7/12\nAyla hits the rat for 5. The rat bites for 3.\n[1] Attack\n[2] Heal\n\nAyla: 20/30\nCellar Rat: 7/12\nAyla drinks a potion: 6 health. The rat bites for 3.\n[1] Attack\n[2] Heal\n\nAyla: 17/30\nCellar Rat: 2/12\nAyla hits the rat for 5. The rat bites for 3.\n[1] Attack\n[2] Heal\n\nAyla: 17/30\nCellar Rat: 0/12\nAyla hits the rat for 5. The rat lies still.\n[-] Attack\n[-] Heal",
                MustContain = ["AttackButton.onClick.AddListener(Attack);", "HealButton.onClick.AddListener(Heal);", "Mathf.Max(", "Mathf.Min(", ".interactable =", "public Button[] Presses"],
                MustNotContain = ["17/30", "7/12"],
                Hint = "Attack and Heal each change one number, set the message, and call a shared FoeTurn method, which bites or not, adds to the message, and calls Show. Keep the rat's maximum in a field too, so Show can write `{_ratHealth}/{RatMaxHealth}`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Fight fight = canvas.gameObject.AddComponent<Fight>();
                    fight.HeroText = AddChild<TextMeshProUGUI>(canvas.transform, "Hero");
                    fight.FoeText = AddChild<TextMeshProUGUI>(canvas.transform, "Foe");
                    fight.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    fight.AttackButton = AddButton(canvas.transform, "Attack");
                    fight.HealButton = AddButton(canvas.transform, "Heal");
                    new GameObject("Playtest").AddComponent<Playtest>().Presses =
                        [fight.AttackButton, fight.HealButton, fight.AttackButton, fight.AttackButton];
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

                    public class Fight : MonoBehaviour
                    {
                        public TextMeshProUGUI? HeroText;
                        public TextMeshProUGUI? FoeText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? HealButton;
                        public int MaxHealth = 30;
                        public int RatMaxHealth = 12;

                        private int _health = 20;
                        private int _ratHealth = 12;
                        private string _message = "A cellar rat bares its teeth.";

                        void Start()
                        {
                            if (HeroText == null || FoeText == null || MessageText == null || AttackButton == null || HealButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            HealButton.onClick.AddListener(Heal);
                            Show();
                        }

                        private void Attack()
                        {
                            _ratHealth = Mathf.Max(_ratHealth - 5, 0);
                            _message = "Ayla hits the rat for 5.";
                            FoeTurn();
                        }

                        private void Heal()
                        {
                            _health = Mathf.Min(_health + 6, MaxHealth);
                            _message = "Ayla drinks a potion: 6 health.";
                            FoeTurn();
                        }

                        private void FoeTurn()
                        {
                            if (_ratHealth > 0)
                            {
                                _health -= 3;
                                _message += " The rat bites for 3.";
                            }
                            else
                            {
                                _message += " The rat lies still.";
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (HeroText == null || FoeText == null || MessageText == null || AttackButton == null || HealButton == null)
                            {
                                return;
                            }

                            HeroText.text = $"Ayla: {_health}/{MaxHealth}";
                            FoeText.text = $"Cellar Rat: {_ratHealth}/{RatMaxHealth}";
                            MessageText.text = _message;
                            AttackButton.interactable = _ratHealth > 0;
                            HealButton.interactable = _ratHealth > 0;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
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
                Id = "5.9.3.pc1",
                Title = "A Rest button, wired in the Inspector",
                Steps = """
                    1. Open Practice. In Assets/Scenes, make a new scene called Buttons, as you made UI Practice in lesson 5.9.1, and open it.
                    2. Choose GameObject > UI (Canvas) > Text - TextMeshPro. Rename it Health Text, and in its Rect Transform set Pos Y to 80 and Width to 400.
                    3. Choose GameObject > UI (Canvas) > Button - TextMeshPro. Rename the new Button to Rest Button. Click the arrow beside it, click the Text (TMP) under it, and change its text from Button to Rest.
                    4. Click EventSystem in the Hierarchy. If its Inspector shows a Standalone Input Module with a button offering to replace it with the Input System UI Input Module, click that button.
                    5. Make a MonoBehaviour Script called Campfire with the code below, and save it. Rest is public: the On Click () list only offers public methods. Switch to Unity and check the Console window has no red errors.
                    6. Choose GameObject > Create Empty, name it Campfire, add the Campfire script, and drag Health Text onto its Health Text box.
                    7. Click Rest Button. In its Button component, under On Click (), click the + button. Drag Campfire from the Hierarchy into the box that says None (Object), then open the list that says No Function and choose Campfire > Rest (). Save the scene.
                    8. Press Play, click Rest three times, and stop.

                    ```
                    using TMPro;
                    using UnityEngine;

                    public class Campfire : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _healthText;
                        [SerializeField] private int _maxHealth = 30;

                        private int _health = 20;

                        void Start()
                        {
                            Show();
                        }

                        public void Rest()
                        {
                            _health = Mathf.Min(_health + 5, _maxHealth);
                            Show();
                        }

                        private void Show()
                        {
                            if (_healthText == null)
                            {
                                Debug.LogError($"{name} has no health text. Link one in the Inspector.");
                                return;
                            }

                            _healthText.text = $"Health: {_health}/{_maxHealth}";
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Game view shows `Health: 20/30` above a Rest button. The first click makes it 25/30, the second 30/30, and the third changes nothing. The Hierarchy lists Canvas, with Health Text and Rest Button under it, EventSystem and Campfire. The Console window has no red errors.
                    """,
                Troubleshooting = """
                    - Clicking does nothing at all: the scene has no EventSystem, or its module wasn't replaced. Choose GameObject > UI (Canvas) > Event System if it's missing, and replace the module if offered.
                    - Rest isn't in the function list: it isn't public, or the script didn't compile. Check the Console window.
                    - The red `Campfire has no health text.`: drag Health Text onto the box in Edit mode, and save.
                    """,
            },
            new PcTask
            {
                Id = "5.9.3.pc2",
                Title = "The same button, wired in code",
                Steps = """
                    1. Click Rest Button, select the entry in its On Click () list, and click the − button to remove it.
                    2. Replace Campfire's code with the code below, and save it. Rest is private again: AddListener doesn't need it public. Check the Console window.
                    3. Click Campfire, and drag Rest Button onto its new Rest Button box. Save the scene.
                    4. Press Play, click Rest until it greys out, and stop.

                    ```
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class Campfire : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _healthText;
                        [SerializeField] private Button _restButton;
                        [SerializeField] private int _maxHealth = 30;

                        private int _health = 20;

                        void Start()
                        {
                            if (_healthText == null || _restButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its health text and its rest button.");
                                return;
                            }

                            _restButton.onClick.AddListener(Rest);
                            Show();
                        }

                        private void Rest()
                        {
                            _health = Mathf.Min(_health + 5, _maxHealth);
                            Show();
                        }

                        private void Show()
                        {
                            _healthText.text = $"Health: {_health}/{_maxHealth}";
                            _restButton.interactable = _health < _maxHealth;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The same as before, 20, 25, 30, but at 30/30 the Rest button turns grey, and clicking it does nothing. Rest Button's On Click () list is empty: the listener is added by code while the game plays.
                    """,
                Troubleshooting = """
                    - Each click adds 10: the old On Click () entry is still there, so Rest runs twice. Remove it with the − button.
                    - `The type or namespace name 'Button' could not be found`: the line `using UnityEngine.UI;` is missing.
                    - The red `Campfire is missing a link.`: the Rest Button box is empty. Drag the button onto it and save.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.9.3.d1",
                Prompt = """
                    This won't build: **CS1503**, saying Argument 1 can't be converted from 'void' to UnityAction. Fix it so it prints:

                    ```text
                    Dong!
                    [1] Ring
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button bell = AddChild<Button>(canvas.transform, "Bell");
                    AddChild<TextMeshProUGUI>(bell.transform, "Text (TMP)").text = "Ring";
                    bell.onClick.AddListener(Ring());
                    bell.onClick.Invoke();
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    void Ring()
                    {
                        Debug.Log("Dong!");
                    }
                    """,
                ExpectedOutput = "Dong!\n[1] Ring",
                Hint = "AddListener wants the method itself, to call later, not the result of calling it now.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button bell = AddChild<Button>(canvas.transform, "Bell");
                    AddChild<TextMeshProUGUI>(bell.transform, "Text (TMP)").text = "Ring";
                    bell.onClick.AddListener(Ring);
                    bell.onClick.Invoke();
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    void Ring()
                    {
                        Debug.Log("Dong!");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.9.3.d2",
                Prompt = """
                    Each press of Rest heals 10, not 5: Rest is wired twice, once in the set-up lines, as if in the On Click () list, and once in Start. Keep the wiring in Start, and fix it so it prints:

                    ```text
                    Health: 10/30
                    [1] Rest

                    Health: 15/30
                    [1] Rest

                    Health: 20/30
                    [1] Rest
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI health = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Button rest = AddButton(canvas.transform, "Rest");
                    Campfire campfire = canvas.gameObject.AddComponent<Campfire>();
                    campfire.HealthText = health;
                    campfire.RestButton = rest;
                    rest.onClick.AddListener(campfire.Rest);
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [rest, rest];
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

                    public class Campfire : MonoBehaviour
                    {
                        public TextMeshProUGUI? HealthText;
                        public Button? RestButton;
                        public int MaxHealth = 30;

                        private int _health = 10;

                        void Start()
                        {
                            if (HealthText == null || RestButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its health text and its rest button.");
                                return;
                            }

                            RestButton.onClick.AddListener(Rest);
                            Show();
                        }

                        public void Rest()
                        {
                            _health = Mathf.Min(_health + 5, MaxHealth);
                            Show();
                        }

                        private void Show()
                        {
                            if (HealthText != null)
                            {
                                HealthText.text = $"Health: {_health}/{MaxHealth}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Health: 10/30\n[1] Rest\n\nHealth: 15/30\n[1] Rest\n\nHealth: 20/30\n[1] Rest",
                Hint = "One click runs every listener on the button. How many times is Rest added?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI health = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Button rest = AddButton(canvas.transform, "Rest");
                    Campfire campfire = canvas.gameObject.AddComponent<Campfire>();
                    campfire.HealthText = health;
                    campfire.RestButton = rest;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [rest, rest];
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

                    public class Campfire : MonoBehaviour
                    {
                        public TextMeshProUGUI? HealthText;
                        public Button? RestButton;
                        public int MaxHealth = 30;

                        private int _health = 10;

                        void Start()
                        {
                            if (HealthText == null || RestButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its health text and its rest button.");
                                return;
                            }

                            RestButton.onClick.AddListener(Rest);
                            Show();
                        }

                        public void Rest()
                        {
                            _health = Mathf.Min(_health + 5, MaxHealth);
                            Show();
                        }

                        private void Show()
                        {
                            if (HealthText != null)
                            {
                                HealthText.text = $"Health: {_health}/{MaxHealth}";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a button's onClick?",
                null,
                ["A UnityEvent: a click runs every listener added to it", "A method you override to handle clicks", "A bool that's true while the button is held", "A C# event only the button can raise"],
                0,
                "onClick is a UnityEvent. Methods added with AddListener, or in the On Click () list, are its listeners."),
            new QuizQuestion(
                "Which line adds a script's Rest method as a listener?",
                null,
                ["RestButton.onClick.AddListener(Rest);", "RestButton.onClick.AddListener(Rest());", "RestButton.onClick = Rest;", "RestButton.AddListener(\"Rest\");"],
                0,
                "AddListener takes the method itself, as a method group. With brackets, you'd be handing it Rest's result, and Rest gives back nothing."),
            new QuizQuestion(
                "A button's interactable is false. What does `onClick.Invoke()` do?",
                null,
                ["It runs every listener anyway: only a real click checks interactable", "Nothing", "It throws an exception", "It sets interactable back to true"],
                0,
                "The button checks interactable before it calls Invoke on a click. Calling Invoke yourself skips that check."),
            new QuizQuestion(
                "Why add a listener in Start rather than in Update?",
                null,
                ["Update runs every frame, so it would add another listener each frame, and one click would run it many times", "Listeners added in Update are ignored", "Start runs faster", "AddListener only compiles in Start"],
                0,
                "Every AddListener adds one more. Add each listener once."),
            new QuizQuestion(
                "In Unity, what passes the player's clicks to the buttons on a canvas?",
                null,
                ["The EventSystem game object", "The Canvas Scaler", "The Main Camera", "The Console window"],
                0,
                "Unity makes an EventSystem with your first canvas. Without one, nothing can be clicked."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.3.c1", "What is a UnityEvent?", "Unity's own kind of event, such as a button's onClick. Listeners are added with AddListener or in the Inspector, and Invoke runs them all, in order."),
            new RecapCard("5.9.3.c2", "How do you make a button run a method when it's clicked?", "Add it as a listener, once, usually in Start: Button.onClick.AddListener(Rest); or a lambda with no parameters."),
            new RecapCard("5.9.3.c3", "How does a check press a button?", "With button.onClick.Invoke(), which runs every listener as a click does, though it doesn't check interactable."),
            new RecapCard("5.9.3.c4", "What does interactable = false do to a button?", "It's still shown, greyed out, but clicks are ignored. Sharpen prints it with [-] instead of a number."),
        ],
    };

    private static LessonContent RowsAndColumnsLayoutGroups() => new()
    {
        LessonId = "5.9.4",
        Concept = """
            Sharpen has been stacking everything top to bottom for you. Unity doesn't: each piece of UI sits wherever its Rect Transform puts it, and a new one starts in the middle of its parent, on top of whatever is there. Placing buttons one by one works, until you add another and have to move them all.

            A **layout group** is a component that places the game objects under it in a row or a column for you, such as VerticalLayoutGroup. A VerticalLayoutGroup stacks its children top to bottom; a HorizontalLayoutGroup puts them side by side, left to right. Both go in Hierarchy order.

            **Why you'd want it.** A title menu is a column of buttons. A room's exits are a row. Emberfall's whole screen is rows inside a column: a status strip across the top, the scene in the middle, actions along the bottom.

            Think of a bookshelf. You don't measure where each book goes: you push it onto the shelf, and the shelf lines them up. Put in another, and the rest shuffle along to make room.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using Sharpen.Engine.UI;
            using TMPro;

            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
            TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
            heading.text = "Exits";
            heading.fontSize = 48;
            HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(canvas.transform, "Exit Buttons");
            AddButton(exits.transform, "North");
            AddButton(exits.transform, "East");
            AddButton(exits.transform, "Down");
            Application.Run();
            ```

            ```text
            -- Exits --
            [1] North  [2] East  [3] Down
            ```

            The two helpers, AddChild and AddButton, are the ones from lessons 5.9.1 and 5.9.3, at the bottom of the file as before.

            **Piece by piece:**

            - `AddChild<HorizontalLayoutGroup>(canvas.transform, "Exit Buttons")` makes a game object under the canvas with a HorizontalLayoutGroup on it. On its own it shows nothing: it's the shelf.
            - The buttons are made children of `exits.transform`, not of the canvas, so the group lines them up.
            - Printed, the parts of a row share one line, two spaces apart.

            **How your phone shows layouts.** Sharpen stacks things top to bottom anyway, so a VerticalLayoutGroup changes nothing on your phone. A HorizontalLayoutGroup puts its children on one line, as long as each of them fits on one; when one is taller, such as a column of two texts, Sharpen puts them one under another instead. In Unity both kinds matter, because without them, children pile up wherever their Rect Transforms put them.

            **Settings, in Unity's Inspector.** Padding is the space inside the group's edges; Spacing, the gap between children; Child Alignment, where the children gather, such as Middle Center; Control Child Size, whether the group sets their widths and heights; and Child Force Expand, whether they stretch to fill the spare room. Sharpen's layout groups have none of these: the screen decides.

            **Groups inside groups.** A child of a layout group can be a layout group itself, so a column can hold rows, and a row can hold columns.

            **The rules:**

            1. Put a layout group on a game object of its own, and put what it arranges under that game object.
            2. VerticalLayoutGroup stacks top to bottom; HorizontalLayoutGroup goes left to right; both in Hierarchy order.
            3. A layout group arranges its own children, not their children: those need a group of their own.
            4. Build a screen as groups inside groups.

            **Common mistakes:**

            - Putting a button under the canvas instead of under the group. It's left out of the row, and in Unity it sits in the middle of the screen, on top of everything.
            - Leaving out `using Sharpen.Engine.UI;`: **CS0246**, The type or namespace name 'HorizontalLayoutGroup' could not be found.
            - In Unity, dragging a child of a layout group to move it. The group puts it straight back: its Rect Transform says some of its values are driven by the layout group.
            """,
        UnderTheHood = """
            **Two steps.** Unity works a layout out in two steps. First every element says how big it would like to be: for a text, the size of its words. Then each layout group hands out its space among its children, and sets their Rect Transforms. That's why you can't move a child of a layout group by hand: the group sets its place every time the layout is worked out.

            **Not every frame.** Unity works a layout out again only when something has changed, such as a child added or removed, a text changed, or a game object switched on or off. A still screen costs nothing.

            **Saying how big.** A child can tell its group the size it wants with a Layout Element component: the least it can have, the size it would like, and how much of any spare room it should take. A Content Size Fitter does the opposite job, making a game object as big as what's inside it, which the log in lesson 5.9.5 needs.

            **On your phone.** Sharpen's HorizontalLayoutGroup and VerticalLayoutGroup have Unity's names, so your code is Unity's code, but no settings. Sharpen draws a vertical group as a column and a horizontal one as a row, and decides the sizes itself.
            """,
        Examples =
        [
            new WorkedExample(
                "The exits, in a row",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                heading.text = "Exits";
                heading.fontSize = 48;
                HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(canvas.transform, "Exit Buttons");
                AddButton(exits.transform, "North");
                AddButton(exits.transform, "East");
                AddButton(exits.transform, "Down");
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
                """,
                """
                Printed, the canvas reads:

                ```text
                -- Exits --
                [1] North  [2] East  [3] Down
                ```

                The heading is a child of the canvas; the three buttons are children of Exit Buttons, which has the HorizontalLayoutGroup. So the buttons share a line, in the order they were added, and the numbering carries on across the row as it does down a column.

                **Try this:** change `exits.transform` to `canvas.transform` for East. East leaves the row and goes below it, on a line of its own: `[1] North  [2] Down`, then `[3] East`.
                """),
            new WorkedExample(
                "The title menu, in a column",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                title.text = "Emberfall";
                title.fontSize = 72;
                VerticalLayoutGroup menu = AddChild<VerticalLayoutGroup>(canvas.transform, "Menu");
                AddButton(menu.transform, "New game");
                AddButton(menu.transform, "Continue").interactable = false;
                AddButton(menu.transform, "Quit");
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
                """,
                """
                Printed, the canvas reads:

                ```text
                == Emberfall ==
                [1] New game
                [-] Continue
                [2] Quit
                ```

                In Unity, the VerticalLayoutGroup is what stacks the three buttons neatly under the title, with even gaps between them. On your phone they'd stack anyway, so the printout is the same with or without it; the code is what Unity needs. Continue is greyed out, as it will be in Emberfall until there's a save to continue.

                **Try this:** change both VerticalLayoutGroups to HorizontalLayoutGroup. The three buttons share one line, `[1] New game  [-] Continue  [2] Quit`.
                """),
            new WorkedExample(
                "Rows inside a column",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                VerticalLayoutGroup screen = AddChild<VerticalLayoutGroup>(canvas.transform, "Screen");
                HorizontalLayoutGroup status = AddChild<HorizontalLayoutGroup>(screen.transform, "Status");
                AddChild<TextMeshProUGUI>(status.transform, "Name").text = "Ayla";
                TextMeshProUGUI health = AddChild<TextMeshProUGUI>(status.transform, "Health");
                AddChild<TextMeshProUGUI>(status.transform, "Gold").text = "Gold 12";
                AddChild<TextMeshProUGUI>(screen.transform, "Scene").text = "The fire crackles. Night is falling.";
                HorizontalLayoutGroup actions = AddChild<HorizontalLayoutGroup>(screen.transform, "Actions");
                Button rest = AddButton(actions.transform, "Rest");
                AddButton(actions.transform, "Map");
                AddButton(actions.transform, "Journal");

                Campfire campfire = canvas.gameObject.AddComponent<Campfire>();
                campfire.HealthText = health;
                campfire.RestButton = rest;
                new GameObject("Playtest").AddComponent<Playtest>().Presses = [rest];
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

                public class Campfire : MonoBehaviour
                {
                    public TextMeshProUGUI? HealthText;
                    public Button? RestButton;

                    private int _health = 20;

                    void Start()
                    {
                        if (HealthText == null || RestButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its health text and its rest button.");
                            return;
                        }

                        RestButton.onClick.AddListener(Rest);
                        Show();
                    }

                    private void Rest()
                    {
                        _health = Mathf.Min(_health + 5, 30);
                        Show();
                    }

                    private void Show()
                    {
                        if (HealthText != null)
                        {
                            HealthText.text = $"Health {_health}/30";
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Presses = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Presses)
                        {
                            yield return null;
                            button.onClick.Invoke();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla  Health 20/30  Gold 12
                The fire crackles. Night is falling.
                [1] Rest  [2] Map  [3] Journal

                Ayla  Health 25/30  Gold 12
                The fire crackles. Night is falling.
                [1] Rest  [2] Map  [3] Journal
                ```

                Screen is a column holding three things: the Status row, the scene's text, and the Actions row. The health text sits inside the Status row, but the Campfire script doesn't care where: it holds a link to the text and sets it. Where something sits and what it says are separate jobs, the layout's and the script's.

                **Try this:** move the scene's text below the actions, by moving its line after the three AddButton lines. The column follows the order the children were added.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                HorizontalLayoutGroup pack = AddChild<HorizontalLayoutGroup>(canvas.transform, "Pack");
                AddChild<TextMeshProUGUI>(pack.transform, "Gold").text = "Gold 12";
                AddChild<TextMeshProUGUI>(pack.transform, "Arrows").text = "Arrows 20";
                AddChild<TextMeshProUGUI>(pack.transform, "Torches").text = "Torches 3";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does the canvas print?",
                ["Gold 12  Arrows 20  Torches 3, on one line", "Three lines, one for each", "Torches 3  Arrows 20  Gold 12, on one line", "Nothing: a layout group shows nothing"],
                0,
                "The three texts are children of a HorizontalLayoutGroup, so they share a line, in Hierarchy order, two spaces apart."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                VerticalLayoutGroup menu = AddChild<VerticalLayoutGroup>(canvas.transform, "Menu");
                AddChild<Button>(menu.transform, "Rest").interactable = false;
                AddChild<Button>(menu.transform, "Leave");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does the canvas print?",
                ["[-] Rest, then [1] Leave, on two lines", "[1] Rest, then [2] Leave, on two lines", "[-] Rest  [1] Leave, on one line", "[1] Leave only"],
                0,
                "A vertical group stacks its children. With no label, a button shows its game object's name. Rest can't be used, so it takes no number, and Leave is 1."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                HorizontalLayoutGroup card = AddChild<HorizontalLayoutGroup>(canvas.transform, "Card");
                AddChild<TextMeshProUGUI>(card.transform, "Name").text = "Ayla";
                VerticalLayoutGroup stats = AddChild<VerticalLayoutGroup>(card.transform, "Stats");
                AddChild<TextMeshProUGUI>(stats.transform, "Health").text = "Health 30";
                AddChild<TextMeshProUGUI>(stats.transform, "Gold").text = "Gold 12";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "How does your phone print it?",
                ["Ayla, Health 30 and Gold 12, on three lines", "Ayla  Health 30  Gold 12, on one line", "Ayla  Health 30, then Gold 12", "Health 30 and Gold 12 only"],
                0,
                "The row's second part is a column two lines tall, so it doesn't fit on one line, and Sharpen puts the row's parts one under another. In Unity, the column would sit beside the name."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.9.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Exits side by side",
                Prompt = """
                    The cellar's exits are stacked down the screen. Make a HorizontalLayoutGroup called `Exits` under the canvas, after the heading, and put both buttons in it:

                    ```text
                    -- The Old Cellar --
                    [1] North  [2] East
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Old Cellar";
                    heading.fontSize = 48;
                    AddButton(canvas.transform, "North");
                    AddButton(canvas.transform, "East");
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
                    """,
                ExpectedOutput = "-- The Old Cellar --\n[1] North  [2] East",
                MustContain = ["AddChild<HorizontalLayoutGroup>(canvas.transform, \"Exits\")"],
                Hint = "Keep the group in a variable, and give the buttons its Transform as their parent.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Old Cellar";
                    heading.fontSize = 48;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(canvas.transform, "Exits");
                    AddButton(exits.transform, "North");
                    AddButton(exits.transform, "East");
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
                    """,
            },
            new Exercise
            {
                Id = "5.9.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The title menu",
                Prompt = """
                    Write a program with the two helpers, whose canvas shows the title `Emberfall`, at font size 72, and under it a VerticalLayoutGroup called `Menu`, kept in a variable called `menu`, holding four buttons:

                    ```text
                    == Emberfall ==
                    [1] New game
                    [2] Load game
                    [3] Settings
                    [4] Quit
                    ```
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] New game\n[2] Load game\n[3] Settings\n[4] Quit",
                MustContain = ["AddChild<VerticalLayoutGroup>(canvas.transform, \"Menu\")", "AddButton(menu.transform, \"New game\")", "AddButton(menu.transform, \"Quit\")"],
                MustNotContain = ["== Emberfall"],
                Hint = "The title goes under the canvas; the buttons go under the menu.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menu = AddChild<VerticalLayoutGroup>(canvas.transform, "Menu");
                    AddButton(menu.transform, "New game");
                    AddButton(menu.transform, "Load game");
                    AddButton(menu.transform, "Settings");
                    AddButton(menu.transform, "Quit");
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
                    """,
            },
            new Exercise
            {
                Id = "5.9.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The status strip",
                Prompt = """
                    Write a program whose canvas holds a HorizontalLayoutGroup called `Status Strip`, with four texts in it, so they print on one line:

                    ```text
                    Ayla  Health 30/30  Level 3  The Old Cellar
                    ```
                    """,
                ExpectedOutput = "Ayla  Health 30/30  Level 3  The Old Cellar",
                MustContain = ["AddChild<HorizontalLayoutGroup>(canvas.transform, \"Status Strip\")"],
                MustNotContain = ["Ayla  Health"],
                Hint = "Four AddChild<TextMeshProUGUI> lines, each with the strip's Transform as the parent and one piece of the line as its text.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    HorizontalLayoutGroup strip = AddChild<HorizontalLayoutGroup>(canvas.transform, "Status Strip");
                    AddChild<TextMeshProUGUI>(strip.transform, "Name").text = "Ayla";
                    AddChild<TextMeshProUGUI>(strip.transform, "Health").text = "Health 30/30";
                    AddChild<TextMeshProUGUI>(strip.transform, "Level").text = "Level 3";
                    AddChild<TextMeshProUGUI>(strip.transform, "Zone").text = "The Old Cellar";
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
                Id = "5.9.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a wolf on the path",
                Prompt = """
                    Without looking back, write a program whose canvas shows the heading `A wolf blocks the path!`, at font size 48, and under it a row of three buttons:

                    ```text
                    -- A wolf blocks the path! --
                    [1] Attack  [2] Defend  [3] Flee
                    ```
                    """,
                ExpectedOutput = "-- A wolf blocks the path! --\n[1] Attack  [2] Defend  [3] Flee",
                MustContain = ["HorizontalLayoutGroup", "fontSize = 48", "using Sharpen.Engine.UI;"],
                MustNotContain = ["-- A wolf"],
                Hint = "The two helpers, a heading under the canvas, a row under the canvas, and three buttons under the row.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "A wolf blocks the path!";
                    heading.fontSize = 48;
                    HorizontalLayoutGroup actions = AddChild<HorizontalLayoutGroup>(canvas.transform, "Actions");
                    AddButton(actions.transform, "Attack");
                    AddButton(actions.transform, "Defend");
                    AddButton(actions.transform, "Flee");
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
                    """,
            },
            new Exercise
            {
                Id = "5.9.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Exits from a list",
                Prompt = """
                    The well room's exits are in an array, but the row is empty. Add a foreach that makes a button in the row for each exit:

                    ```text
                    -- The Old Well --
                    [1] North  [2] East  [3] Down the rope
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    string[] exitNames = ["North", "East", "Down the rope"];

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Old Well";
                    heading.fontSize = 48;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(canvas.transform, "Exits");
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
                    """,
                ExpectedOutput = "-- The Old Well --\n[1] North  [2] East  [3] Down the rope",
                MustContain = ["foreach (string exitName in exitNames)", "AddButton(exits.transform, exitName);"],
                Hint = "The loop goes after the row is made and before Application.Run, with one AddButton inside.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    string[] exitNames = ["North", "East", "Down the rope"];

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Old Well";
                    heading.fontSize = 48;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(canvas.transform, "Exits");
                    foreach (string exitName in exitNames)
                    {
                        AddButton(exits.transform, exitName);
                    }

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
                    """,
            },
            new Exercise
            {
                Id = "5.9.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Brom's stall",
                Prompt = """
                    Write a program whose canvas holds a VerticalLayoutGroup called `Stall`. In it go the heading `Brom's Stall`, at font size 48, then one row for each item: a HorizontalLayoutGroup holding the item's name, its price and a `Buy` button.

                    Keep the goods in an array of tuples, `(string Name, int Price)[] goods = [("Potion", 4), ("Torch", 2), ("Rope", 3)];`, and write a local function `AddRow(Transform parent, string item, int price)` that builds one row:

                    ```text
                    -- Brom's Stall --
                    Potion  4 gold  [1] Buy
                    Torch  2 gold  [2] Buy
                    Rope  3 gold  [3] Buy
                    ```
                    """,
                ExpectedOutput = "-- Brom's Stall --\nPotion  4 gold  [1] Buy\nTorch  2 gold  [2] Buy\nRope  3 gold  [3] Buy",
                MustContain = ["(string Name, int Price)[] goods", "AddChild<VerticalLayoutGroup>(canvas.transform, \"Stall\")", "void AddRow(Transform parent, string item, int price)", "AddChild<HorizontalLayoutGroup>(parent", "foreach ("],
                MustNotContain = ["Potion  4", "4 gold\""],
                Hint = "AddRow makes a row under the parent, then a name text, a price text, `$\"{price} gold\"`, and a Buy button, all under the row. Call it in a foreach over the goods, with the stall's Transform as the parent.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    (string Name, int Price)[] goods = [("Potion", 4), ("Torch", 2), ("Rope", 3)];

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    VerticalLayoutGroup stall = AddChild<VerticalLayoutGroup>(canvas.transform, "Stall");
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(stall.transform, "Heading");
                    heading.text = "Brom's Stall";
                    heading.fontSize = 48;
                    foreach ((string item, int price) in goods)
                    {
                        AddRow(stall.transform, item, price);
                    }

                    Application.Run();

                    void AddRow(Transform parent, string item, int price)
                    {
                        HorizontalLayoutGroup row = AddChild<HorizontalLayoutGroup>(parent, item);
                        AddChild<TextMeshProUGUI>(row.transform, "Name").text = item;
                        AddChild<TextMeshProUGUI>(row.transform, "Price").text = $"{price} gold";
                        AddButton(row.transform, "Buy");
                    }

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
                    """,
            },
            new Exercise
            {
                Id = "5.9.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rows inside the screen",
                Prompt = """
                    Everything on this screen is stacked, one thing a line. Group it: put the three status texts in a HorizontalLayoutGroup called `Status`, and the two buttons in one called `Actions`, both inside the `Screen` column, with the scene's text between them:

                    ```text
                    Ayla  Health 30/30  Gold 12
                    Rain drums on the inn's roof.
                    [1] Rest  [2] Leave
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    VerticalLayoutGroup screen = AddChild<VerticalLayoutGroup>(canvas.transform, "Screen");
                    AddChild<TextMeshProUGUI>(screen.transform, "Name").text = "Ayla";
                    AddChild<TextMeshProUGUI>(screen.transform, "Health").text = "Health 30/30";
                    AddChild<TextMeshProUGUI>(screen.transform, "Gold").text = "Gold 12";
                    AddChild<TextMeshProUGUI>(screen.transform, "Scene").text = "Rain drums on the inn's roof.";
                    AddButton(screen.transform, "Rest");
                    AddButton(screen.transform, "Leave");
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
                    """,
                ExpectedOutput = "Ayla  Health 30/30  Gold 12\nRain drums on the inn's roof.\n[1] Rest  [2] Leave",
                MustContain = ["AddChild<HorizontalLayoutGroup>(screen.transform, \"Status\")", "AddChild<HorizontalLayoutGroup>(screen.transform, \"Actions\")"],
                Hint = "Make the Status row first, under the screen, and give the three texts its Transform. Then the scene's text, under the screen. Then the Actions row, with the buttons under it.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    VerticalLayoutGroup screen = AddChild<VerticalLayoutGroup>(canvas.transform, "Screen");
                    HorizontalLayoutGroup status = AddChild<HorizontalLayoutGroup>(screen.transform, "Status");
                    AddChild<TextMeshProUGUI>(status.transform, "Name").text = "Ayla";
                    AddChild<TextMeshProUGUI>(status.transform, "Health").text = "Health 30/30";
                    AddChild<TextMeshProUGUI>(status.transform, "Gold").text = "Gold 12";
                    AddChild<TextMeshProUGUI>(screen.transform, "Scene").text = "Rain drums on the inn's roof.";
                    HorizontalLayoutGroup actions = AddChild<HorizontalLayoutGroup>(screen.transform, "Actions");
                    AddButton(actions.transform, "Rest");
                    AddButton(actions.transform, "Leave");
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
                    """,
            },
            new Exercise
            {
                Id = "5.9.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The cockpit",
                Prompt = """
                    Build the screen Emberfall will use in every room. The canvas holds a VerticalLayoutGroup called `Screen`, and in it, in order:

                    - a row `Status` with three texts: `Ayla`, the health, and `The Old Cellar`;
                    - a text `Scene`, saying `Barrels line the damp walls.`;
                    - a row `Actions` with buttons `Rest` and `Search`;
                    - a row `Exits` with buttons `North` and `East`.

                    A script `Cockpit`, on the canvas's game object, links the health text, the scene text and the two action buttons. Ayla starts on 20 of 30 health. Rest adds 5, never above 30. Search, which works once, makes the scene say `Behind a barrel, Ayla finds 3 gold.`. Show writes `Health 20/30` and the scene, sets Rest's interactable to whether Ayla is hurt and Search's to whether she hasn't searched yet. A playtest presses Search, Rest, Rest:

                    ```text
                    Ayla  Health 20/30  The Old Cellar
                    Barrels line the damp walls.
                    [1] Rest  [2] Search
                    [3] North  [4] East

                    Ayla  Health 20/30  The Old Cellar
                    Behind a barrel, Ayla finds 3 gold.
                    [1] Rest  [-] Search
                    [2] North  [3] East

                    Ayla  Health 25/30  The Old Cellar
                    Behind a barrel, Ayla finds 3 gold.
                    [1] Rest  [-] Search
                    [2] North  [3] East

                    Ayla  Health 30/30  The Old Cellar
                    Behind a barrel, Ayla finds 3 gold.
                    [-] Rest  [-] Search
                    [1] North  [2] East
                    ```
                    """,
                ExpectedOutput = "Ayla  Health 20/30  The Old Cellar\nBarrels line the damp walls.\n[1] Rest  [2] Search\n[3] North  [4] East\n\nAyla  Health 20/30  The Old Cellar\nBehind a barrel, Ayla finds 3 gold.\n[1] Rest  [-] Search\n[2] North  [3] East\n\nAyla  Health 25/30  The Old Cellar\nBehind a barrel, Ayla finds 3 gold.\n[1] Rest  [-] Search\n[2] North  [3] East\n\nAyla  Health 30/30  The Old Cellar\nBehind a barrel, Ayla finds 3 gold.\n[-] Rest  [-] Search\n[1] North  [2] East",
                MustContain = ["\"Status\"", "\"Actions\"", "\"Exits\"", "VerticalLayoutGroup", "HorizontalLayoutGroup", "RestButton.interactable =", "SearchButton.interactable =", "public Button[] Presses"],
                MustNotContain = ["Health 25", "Health 30/30\""],
                Hint = "Keep `_health` and a bool `_searched` in the script; Show builds everything from them. Watch the numbers in the sample: a greyed-out button takes no number, so the exits' numbers move up.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    VerticalLayoutGroup screen = AddChild<VerticalLayoutGroup>(canvas.transform, "Screen");
                    HorizontalLayoutGroup status = AddChild<HorizontalLayoutGroup>(screen.transform, "Status");
                    AddChild<TextMeshProUGUI>(status.transform, "Name").text = "Ayla";
                    TextMeshProUGUI health = AddChild<TextMeshProUGUI>(status.transform, "Health");
                    AddChild<TextMeshProUGUI>(status.transform, "Zone").text = "The Old Cellar";
                    TextMeshProUGUI scene = AddChild<TextMeshProUGUI>(screen.transform, "Scene");
                    HorizontalLayoutGroup actions = AddChild<HorizontalLayoutGroup>(screen.transform, "Actions");
                    Button rest = AddButton(actions.transform, "Rest");
                    Button search = AddButton(actions.transform, "Search");
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(screen.transform, "Exits");
                    AddButton(exits.transform, "North");
                    AddButton(exits.transform, "East");

                    Cockpit cockpit = canvas.gameObject.AddComponent<Cockpit>();
                    cockpit.HealthText = health;
                    cockpit.SceneText = scene;
                    cockpit.RestButton = rest;
                    cockpit.SearchButton = search;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [search, rest, rest];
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

                    public class Cockpit : MonoBehaviour
                    {
                        public TextMeshProUGUI? HealthText;
                        public TextMeshProUGUI? SceneText;
                        public Button? RestButton;
                        public Button? SearchButton;
                        public int MaxHealth = 30;

                        private int _health = 20;
                        private bool _searched;

                        void Start()
                        {
                            if (HealthText == null || SceneText == null || RestButton == null || SearchButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its two texts and both action buttons.");
                                return;
                            }

                            RestButton.onClick.AddListener(Rest);
                            SearchButton.onClick.AddListener(Search);
                            Show();
                        }

                        private void Rest()
                        {
                            _health = Mathf.Min(_health + 5, MaxHealth);
                            Show();
                        }

                        private void Search()
                        {
                            _searched = true;
                            Show();
                        }

                        private void Show()
                        {
                            if (HealthText == null || SceneText == null || RestButton == null || SearchButton == null)
                            {
                                return;
                            }

                            HealthText.text = $"Health {_health}/{MaxHealth}";
                            SceneText.text = _searched ? "Behind a barrel, Ayla finds 3 gold." : "Barrels line the damp walls.";
                            RestButton.interactable = _health < MaxHealth;
                            SearchButton.interactable = !_searched;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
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
                Id = "5.9.4.pc1",
                Title = "A column of buttons",
                Steps = """
                    1. Open Practice. In Assets/Scenes, make a new scene called Layouts and open it. Choose GameObject > UI (Canvas) > Canvas: Unity makes a Canvas and an EventSystem.
                    2. Right-click Canvas in the Hierarchy and choose Create Empty. Rename the new game object Menu. In its Rect Transform, set Width to 300 and Height to 250.
                    3. With Menu selected, click Add Component in the Inspector and choose Layout > Vertical Layout Group. Set Spacing to 10, set Child Alignment to Middle Center, and under Child Force Expand, clear the Height box.
                    4. Right-click Menu and choose UI (Canvas) > Button - TextMeshPro. Do it twice more, so Menu holds three buttons. Change their Text (TMP) children to say New game, Continue and Quit, and rename the buttons to match.
                    5. Click the Continue button, and clear Interactable in its Button component. Save the scene.
                    6. In the Hierarchy, drag Quit above Continue, and watch the Game view. Then drag it back.
                    """,
                Expected = """
                    The Game view shows three buttons stacked in the middle, ten pixels apart, New game, Continue and Quit, with Continue greyed out. Clicking a button shows that the Rect Transform fields are greyed out too, with a note that some values are driven by the Vertical Layout Group. Dragging Quit above Continue swaps them in the Game view at once.
                    """,
                Troubleshooting = """
                    - The buttons sit on top of each other: they aren't children of Menu. Drag each one onto Menu in the Hierarchy.
                    - The buttons are spread far apart: Child Force Expand's Height box is still ticked. Clear it.
                    - There's no Layout section in Add Component: type Vertical Layout Group in the search box at the top of the list.
                    """,
            },
            new PcTask
            {
                Id = "5.9.4.pc2",
                Title = "A row of exits",
                Steps = """
                    1. In the Layouts scene, right-click Canvas and choose Create Empty. Rename it Exits. In its Rect Transform, set Pos Y to -200, Width to 600 and Height to 60.
                    2. Add Component > Layout > Horizontal Layout Group. Set Spacing to 20 and Child Alignment to Middle Center.
                    3. Right-click Exits and add three buttons with UI (Canvas) > Button - TextMeshPro, labelled North, East and Down.
                    4. Add a fourth button to Exits, labelled Up, and watch the Game view. Save the scene.
                    """,
                Expected = """
                    The three exits sit side by side in a row near the bottom, below the menu. When you add Up, the row makes room for it at the right-hand end, and if the row is full, the buttons share its width: no button has to be moved by hand.
                    """,
                Troubleshooting = """
                    - The row is off the bottom of the Game view: your Game view is small. Set Pos Y to -150, or make the Game view bigger.
                    - Up appears in the middle of the screen: it went under Canvas, not Exits. Drag it onto Exits.
                    - The buttons overlap: Spacing is negative, or the Horizontal Layout Group is on Canvas instead of on Exits.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.9.4.d1",
                Prompt = """
                    The three exits should share one line, but West sits on a line of its own, and there's no error. Fix it so it prints:

                    ```text
                    -- The Crossroads --
                    [1] North  [2] South  [3] West
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Crossroads";
                    heading.fontSize = 48;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(canvas.transform, "Exits");
                    AddButton(exits.transform, "North");
                    AddButton(exits.transform, "South");
                    AddButton(canvas.transform, "West");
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
                    """,
                ExpectedOutput = "-- The Crossroads --\n[1] North  [2] South  [3] West",
                Hint = "A layout group only arranges its own children. Whose child is West?",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Crossroads";
                    heading.fontSize = 48;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(canvas.transform, "Exits");
                    AddButton(exits.transform, "North");
                    AddButton(exits.transform, "South");
                    AddButton(exits.transform, "West");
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
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a layout group do?",
                null,
                ["It places the game objects under it in a row or a column, in Hierarchy order", "It draws a box round its children", "It sets the font size of every text under it", "It decides which button is clicked"],
                0,
                "A VerticalLayoutGroup stacks its children; a HorizontalLayoutGroup puts them side by side."),
            new QuizQuestion(
                "You want a room's exits side by side. Where do the exit buttons go?",
                null,
                ["Under a game object with a HorizontalLayoutGroup", "Straight under the canvas", "Under a game object with a VerticalLayoutGroup", "On the same game object as the canvas"],
                0,
                "A layout group arranges its own children, so the buttons go under the row."),
            new QuizQuestion(
                "In Unity, you drag a button that's under a layout group to a new place. What happens?",
                null,
                ["The group puts it back: its position is driven by the layout group", "It stays where you put it", "It leaves the group", "Unity logs an error"],
                0,
                "The layout group sets its children's Rect Transforms every time the layout is worked out."),
            new QuizQuestion(
                "Why does a VerticalLayoutGroup change nothing in Sharpen's printout?",
                null,
                ["Sharpen stacks things top to bottom anyway; in Unity, it's what stops them piling up", "Sharpen doesn't support it", "It only works with buttons", "It needs a Canvas Scaler"],
                0,
                "Sharpen lays the screen out itself. In Unity, without a layout group, each child sits where its Rect Transform says."),
            new QuizQuestion(
                "In Unity, which setting puts a gap between a layout group's children?",
                null,
                ["Spacing", "Padding", "Child Alignment", "Child Force Expand"],
                0,
                "Spacing is the gap between children; Padding is the space inside the group's own edges."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.4.c1", "What is a layout group?", "A component that places the game objects under it in a row or a column for you: VerticalLayoutGroup or HorizontalLayoutGroup."),
            new RecapCard("5.9.4.c2", "How do you build a screen with rows inside a column?", "Give a game object a VerticalLayoutGroup, and put game objects with HorizontalLayoutGroups under it, each holding its row's texts and buttons."),
            new RecapCard("5.9.4.c3", "How does Sharpen print a HorizontalLayoutGroup?", "Its children on one line, two spaces apart, when each fits on one line; otherwise one under another."),
            new RecapCard("5.9.4.c4", "Name three layout group settings in Unity's Inspector.", "Spacing, the gap between children; Padding, the space inside the edges; Child Alignment, where the children gather. Also Control Child Size and Child Force Expand."),
        ],
    };

    private static LessonContent AScrollingTextLog() => new()
    {
        LessonId = "5.9.5",
        Concept = """
            Emberfall tells its story in a log. Every step, find and blow adds a line at the bottom, and the older lines slide up and away. The screen can't hold them all, so the log lives in a **scroll view**: an area of a screen that shows part of something longer and scrolls, made with a ScrollRect component.

            **Why you'd want it.** A text game is read like a book that writes itself as you play. The newest line is the one that matters, so it has to be in view, and the player can scroll up to read back.

            Think of a scribe writing on a long roll of paper. You see the last few lines through a window. As the scribe writes, the roll moves up; and every so often the oldest end is cut off, so the roll never grows too long to carry.

            **The parts.** A ScrollRect's `content` is the game object holding everything that scrolls. Each line of the log is a text under the content, and a VerticalLayoutGroup on the content stacks them. A small script, MessageLog, adds the lines:

            ```
            public class MessageLog : MonoBehaviour
            {
                public ScrollRect? Scroll;
                public TextMeshProUGUI? LinePrefab;
                public int MaxLines = 3;

                private readonly Queue<TextMeshProUGUI> _lines = new();

                public void Add(string message)
                {
                    if (Scroll == null || Scroll.content == null || LinePrefab == null)
                    {
                        Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                        return;
                    }

                    TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                    line.text = message;
                    _lines.Enqueue(line);
                    if (_lines.Count > MaxLines)
                    {
                        Destroy(_lines.Dequeue().gameObject);
                    }

                    Canvas.ForceUpdateCanvases();
                    Scroll.verticalNormalizedPosition = 0f;
                }
            }
            ```

            **Piece by piece:**

            - `LinePrefab` is a prefab (lesson 5.6.1) for one line: a game object with a TextMeshProUGUI. On your phone, the set-up lines make it with `GameObject.CreatePrefab("Line")`; in Unity, you make it in the Editor.
            - `Instantiate(LinePrefab, Scroll.content)` copies it under the content (lesson 5.6.2), and gives back the copy's text, ready to set.
            - `_lines` is a Queue (lesson 3.3.1): first in, first out, so the oldest line is always at the front.
            - When there are more than MaxLines, `Destroy(_lines.Dequeue().gameObject)` takes the oldest off the queue and destroys it.
            - `Scroll.verticalNormalizedPosition = 0f;` scrolls to the bottom, where the newest line is. It goes from 1, the top, to 0, the bottom.
            - `Canvas.ForceUpdateCanvases()` makes Unity lay the screen out now, so the scroll view knows the content has grown before it scrolls.

            **On your phone.** The Run screen shows a scroll view as an area that scrolls. In a check it prints just its lines, all of them, so you can see the trimming. Its content is a Transform, where Unity's is a RectTransform; a RectTransform is a kind of Transform, so the code is the same.

            **In Unity.** GameObject > UI (Canvas) > Scroll View makes a Scroll View holding a Viewport, the window, which holds Content, with scrollbars beside it. Give Content a Vertical Layout Group, and a Content Size Fitter with Vertical Fit set to Preferred Size, so it grows as lines are added.

            **The rules:**

            1. A scroll view is a ScrollRect, and every line is a child of its content.
            2. Add a line by copying a line prefab under the content and setting its text.
            3. Keep the lines in a queue of your own, and destroy the oldest when there are too many.
            4. After adding, scroll to the bottom with `verticalNormalizedPosition = 0f`, after `Canvas.ForceUpdateCanvases()`.

            **Common mistakes:**

            - Putting lines under the scroll view itself, not its content. In Unity they don't scroll; on your phone they don't show at all.
            - Never trimming. The log grows for ever, and so does the work of laying it out.
            - Trimming by `childCount`. Destroy waits until the end of the frame, so a line you've destroyed still counts as a child until then. Add two lines in one frame and one too many stays; use a while loop instead of an if, and the count never drops, so the game freezes.
            - Setting verticalNormalizedPosition to 1. That's the top: the oldest lines.
            """,
        UnderTheHood = """
            **A window and a sheet.** The Viewport has a mask, a component that hides whatever of its children lies outside it. Scrolling moves the content up and down behind that window. verticalNormalizedPosition says where it is as a number from 0 to 1, whatever the content's height, so 0 is always the bottom.

            **Why lay out now.** Unity works layouts out once a frame, just before drawing. A line added in a script hasn't made the content taller yet, so scrolling to the bottom at once would scroll to the old bottom, a line short. Canvas.ForceUpdateCanvases() works the layouts out there and then.

            **Destroy waits.** Destroy marks an object, and Unity removes it at the end of the frame (lesson 5.3.8). Until then it's still a child of the content, and GetChild(0) still finds it. The queue doesn't wait: Dequeue takes the line off at once, so the count is right straight away.

            **Why trim at all.** Every line is a game object with a text, and every change to the content means laying all of them out again. A log of thousands of lines gets slower and slower. A few dozen keeps it quick. A full history belongs in the game's data, as strings, not on the screen.

            **On your phone.** Canvas.ForceUpdateCanvases does nothing, because Sharpen lays the screen out as it draws it; it's there so the code is Unity's. The scroll position only matters on the Run screen: a check prints every line.
            """,
        Examples =
        [
            new WorkedExample(
                "Waking in the cellar",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                log.Scroll = scroll;
                log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                new GameObject("Waking").AddComponent<Waking>().Log = log;
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class MessageLog : MonoBehaviour
                {
                    public ScrollRect? Scroll;
                    public TextMeshProUGUI? LinePrefab;
                    public int MaxLines = 3;

                    private readonly Queue<TextMeshProUGUI> _lines = new();

                    public void Add(string message)
                    {
                        if (Scroll == null || Scroll.content == null || LinePrefab == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                            return;
                        }

                        TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                        line.text = message;
                        _lines.Enqueue(line);
                        if (_lines.Count > MaxLines)
                        {
                            Destroy(_lines.Dequeue().gameObject);
                        }

                        Canvas.ForceUpdateCanvases();
                        Scroll.verticalNormalizedPosition = 0f;
                    }
                }

                public class Waking : MonoBehaviour
                {
                    public MessageLog? Log;

                    void Start()
                    {
                        if (Log == null)
                        {
                            Debug.LogError($"{name} has no log. Link one in the Inspector.");
                            return;
                        }

                        Log.Add("Ayla wakes on a cold stone floor.");
                        Log.Add("Her torch sputters into life.");
                        Log.Add("A rat scurries into the dark.");
                        Log.Add("Somewhere, water drips.");
                    }
                }
                """,
                """
                Printed, the canvas reads:

                ```text
                Her torch sputters into life.
                A rat scurries into the dark.
                Somewhere, water drips.
                ```

                Four lines are added in one frame, but MaxLines is 3, so the fourth Add destroys the first. The destroyed line is only removed at the end of the frame, but that's before the canvas is printed, so only three lines show. MessageLog sits on the Scroll View's game object, beside the ScrollRect it looks after.

                **Try this:** set `log.MaxLines = 10;` in the set-up lines. All four lines show.
                """),
            new WorkedExample(
                "Listening in the dark",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                heading.text = "The Old Cellar";
                heading.fontSize = 48;
                ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                log.Scroll = scroll;
                log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                log.MaxLines = 2;
                Button listen = AddButton(canvas.transform, "Listen");
                Listener listener = canvas.gameObject.AddComponent<Listener>();
                listener.Log = log;
                listener.ListenButton = listen;
                new GameObject("Playtest").AddComponent<Playtest>().Presses = [listen, listen, listen];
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

                public class MessageLog : MonoBehaviour
                {
                    public ScrollRect? Scroll;
                    public TextMeshProUGUI? LinePrefab;
                    public int MaxLines = 3;

                    private readonly Queue<TextMeshProUGUI> _lines = new();

                    public void Add(string message)
                    {
                        if (Scroll == null || Scroll.content == null || LinePrefab == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                            return;
                        }

                        TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                        line.text = message;
                        _lines.Enqueue(line);
                        if (_lines.Count > MaxLines)
                        {
                            Destroy(_lines.Dequeue().gameObject);
                        }

                        Canvas.ForceUpdateCanvases();
                        Scroll.verticalNormalizedPosition = 0f;
                    }
                }

                public class Listener : MonoBehaviour
                {
                    public MessageLog? Log;
                    public Button? ListenButton;

                    private readonly string[] _sounds = ["You hear dripping water.", "You hear a rat squeak.", "You hear footsteps above."];
                    private int _next;

                    void Start()
                    {
                        if (Log == null || ListenButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its log and its listen button.");
                            return;
                        }

                        ListenButton.onClick.AddListener(Listen);
                        Log.Add("You stand in the dark.");
                    }

                    private void Listen()
                    {
                        if (Log == null || ListenButton == null || _next >= _sounds.Length)
                        {
                            return;
                        }

                        Log.Add(_sounds[_next]);
                        _next++;
                        ListenButton.interactable = _next < _sounds.Length;
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Presses = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Presses)
                        {
                            yield return null;
                            button.onClick.Invoke();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                -- The Old Cellar --
                You stand in the dark.
                [1] Listen

                -- The Old Cellar --
                You stand in the dark.
                You hear dripping water.
                [1] Listen

                -- The Old Cellar --
                You hear dripping water.
                You hear a rat squeak.
                [1] Listen

                -- The Old Cellar --
                You hear a rat squeak.
                You hear footsteps above.
                [-] Listen
                ```

                The scroll view sits between the heading and the button, and each press adds a line at its bottom. From the third line on, each new one pushes the oldest out, so two are always showing. Listener knows nothing about scrolling or trimming: it only calls Log.Add. When there's nothing left to hear, Listen is greyed out.

                **Try this:** set MaxLines to 10. Nothing is trimmed, and the log keeps every line; on the Run screen, it scrolls.
                """),
            new WorkedExample(
                "Two lines a round",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                log.Scroll = scroll;
                log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                new GameObject("Rat Fight").AddComponent<RatFight>().Log = log;
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class MessageLog : MonoBehaviour
                {
                    public ScrollRect? Scroll;
                    public TextMeshProUGUI? LinePrefab;
                    public int MaxLines = 3;

                    private readonly Queue<TextMeshProUGUI> _lines = new();

                    public void Add(string message)
                    {
                        if (Scroll == null || Scroll.content == null || LinePrefab == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                            return;
                        }

                        TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                        line.text = message;
                        _lines.Enqueue(line);
                        if (_lines.Count > MaxLines)
                        {
                            Destroy(_lines.Dequeue().gameObject);
                        }

                        Canvas.ForceUpdateCanvases();
                        Scroll.verticalNormalizedPosition = 0f;
                    }
                }

                public class RatFight : MonoBehaviour
                {
                    public MessageLog? Log;

                    IEnumerator Start()
                    {
                        if (Log == null)
                        {
                            yield break;
                        }

                        Log.Add("A rat bares its teeth.");
                        for (int round = 1; round <= 3; round++)
                        {
                            yield return new WaitForSeconds(0.5f);
                            Log.Add($"Round {round}: Ayla strikes.");
                            Log.Add(round < 3 ? $"Round {round}: the rat bites." : $"Round {round}: the rat falls.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                A rat bares its teeth.

                A rat bares its teeth.
                Round 1: Ayla strikes.
                Round 1: the rat bites.

                Round 1: the rat bites.
                Round 2: Ayla strikes.
                Round 2: the rat bites.

                Round 2: the rat bites.
                Round 3: Ayla strikes.
                Round 3: the rat falls.
                ```

                Every round adds two lines in the same frame. The queue counts each one the moment it's added, so each Add trims correctly, however many come in a frame: there are never more than three.

                **Try this:** in MessageLog, swap the queue for `Scroll.content.childCount` and `Scroll.content.GetChild(0)`. From round 2 the log keeps a line too many each round, four and then five: the line the first Add destroyed is still a child when the second Add counts, so the second destroys the same line again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                log.Scroll = scroll;
                log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                log.MaxLines = 2;
                new GameObject("Gate").AddComponent<Gate>().Log = log;
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class MessageLog : MonoBehaviour
                {
                    public ScrollRect? Scroll;
                    public TextMeshProUGUI? LinePrefab;
                    public int MaxLines = 3;

                    private readonly Queue<TextMeshProUGUI> _lines = new();

                    public void Add(string message)
                    {
                        if (Scroll == null || Scroll.content == null || LinePrefab == null)
                        {
                            return;
                        }

                        TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                        line.text = message;
                        _lines.Enqueue(line);
                        if (_lines.Count > MaxLines)
                        {
                            Destroy(_lines.Dequeue().gameObject);
                        }

                        Scroll.verticalNormalizedPosition = 0f;
                    }
                }

                public class Gate : MonoBehaviour
                {
                    public MessageLog? Log;

                    void Start()
                    {
                        if (Log == null)
                        {
                            return;
                        }

                        Log.Add("The gate creaks.");
                        Log.Add("The gate groans.");
                        Log.Add("The gate opens.");
                    }
                }
                """,
                "What does the canvas print?",
                ["The gate groans., then The gate opens.", "All three lines", "The gate creaks., then The gate groans.", "The gate opens. only"],
                0,
                "MaxLines is 2, so the third Add destroys the oldest, the creak. The newest two are left."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                Transform content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                scroll.content = content;
                for (int day = 1; day <= 20; day++)
                {
                    AddChild<TextMeshProUGUI>(content, "Line").text = $"Day {day}: the road goes on.";
                }

                scroll.verticalNormalizedPosition = 1f;
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "On the Run screen, which lines are in view when the game starts?",
                ["The first days, at the top: 1 is the top", "The last days, at the bottom", "The middle days", "None: 1 is past the end"],
                0,
                "verticalNormalizedPosition goes from 1 at the top to 0 at the bottom. To show the newest line, set it to 0."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                ChildCountLog log = scroll.gameObject.AddComponent<ChildCountLog>();
                log.Scroll = scroll;
                log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                new GameObject("Bells").AddComponent<Bells>().Log = log;
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class ChildCountLog : MonoBehaviour
                {
                    public ScrollRect? Scroll;
                    public TextMeshProUGUI? LinePrefab;

                    public void Add(string message)
                    {
                        if (Scroll == null || Scroll.content == null || LinePrefab == null)
                        {
                            return;
                        }

                        Instantiate(LinePrefab, Scroll.content).text = message;
                        if (Scroll.content.childCount > 2)
                        {
                            Destroy(Scroll.content.GetChild(0).gameObject);
                        }
                    }
                }

                public class Bells : MonoBehaviour
                {
                    public ChildCountLog? Log;

                    void Start()
                    {
                        if (Log == null)
                        {
                            return;
                        }

                        Log.Add("One bell.");
                        Log.Add("Two bells.");
                        Log.Add("Three bells.");
                        Log.Add("Four bells.");
                    }
                }
                """,
                "This log trims by childCount, keeping 2. How many lines are printed?",
                ["3", "2", "4", "1"],
                0,
                "The third Add destroys One bell, but it stays a child until the end of the frame. So the fourth Add counts 4 children, and destroys One bell again. Only one line goes: Two, Three and Four bells stay."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.9.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Trim the oldest",
                Prompt = """
                    This log never trims, so all five lines show. Give MessageLog a queue, `private readonly Queue<TextMeshProUGUI> _lines = new();`, and make Add put each new line in it and, when there are more than MaxLines, destroy the oldest:

                    ```text
                    The innkeeper nods.
                    A fire crackles in the hearth.
                    Someone is singing upstairs.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    new GameObject("Inn").AddComponent<Inn>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class Inn : MonoBehaviour
                    {
                        public MessageLog? Log;

                        void Start()
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            Log.Add("Ayla pushes open the door of the Sleeping Fox.");
                            Log.Add("Warm air rushes out.");
                            Log.Add("The innkeeper nods.");
                            Log.Add("A fire crackles in the hearth.");
                            Log.Add("Someone is singing upstairs.");
                        }
                    }
                    """,
                ExpectedOutput = "The innkeeper nods.\nA fire crackles in the hearth.\nSomeone is singing upstairs.",
                MustContain = ["Queue<TextMeshProUGUI>", "_lines.Enqueue(line);", "_lines.Dequeue()", "Destroy("],
                MustNotContain = ["childCount"],
                Hint = "After setting the line's text: Enqueue it; then, if `_lines.Count > MaxLines`, Destroy the game object of the line Dequeue gives back.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    new GameObject("Inn").AddComponent<Inn>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class Inn : MonoBehaviour
                    {
                        public MessageLog? Log;

                        void Start()
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            Log.Add("Ayla pushes open the door of the Sleeping Fox.");
                            Log.Add("Warm air rushes out.");
                            Log.Add("The innkeeper nods.");
                            Log.Add("A fire crackles in the hearth.");
                            Log.Add("Someone is singing upstairs.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Ayla's journal",
                Prompt = """
                    Write a program whose canvas holds the heading `Journal`, at font size 48, and under it a scroll view called `Scroll View`, with a `Content` game object holding a VerticalLayoutGroup. Put the lesson's MessageLog on the scroll view's game object, link it to the scroll view and to a line prefab made with `GameObject.CreatePrefab("Line")`, and set MaxLines to 5.

                    A script `Journal`, on a game object of its own, has a link to the log and adds three entries in Start:

                    ```text
                    -- Journal --
                    Day 1: left Emberfall at dawn.
                    Day 2: crossed the river at Ashford.
                    Day 3: heard wolves in the hills.
                    ```
                    """,
                ExpectedOutput = "-- Journal --\nDay 1: left Emberfall at dawn.\nDay 2: crossed the river at Ashford.\nDay 3: heard wolves in the hills.",
                MustContain = ["AddChild<ScrollRect>(canvas.transform, \"Scroll View\")", "scroll.content =", "GameObject.CreatePrefab(\"Line\")", "Instantiate(LinePrefab, Scroll.content)", "verticalNormalizedPosition = 0f", "Queue<TextMeshProUGUI>"],
                MustNotContain = ["-- Journal"],
                Hint = "The first example, with a heading above the scroll view and a different script adding the lines.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "Journal";
                    heading.fontSize = 48;
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 5;
                    new GameObject("Journal").AddComponent<Journal>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class Journal : MonoBehaviour
                    {
                        public MessageLog? Log;

                        void Start()
                        {
                            if (Log == null)
                            {
                                Debug.LogError($"{name} has no log. Link one in the Inspector.");
                                return;
                            }

                            Log.Add("Day 1: left Emberfall at dawn.");
                            Log.Add("Day 2: crossed the river at Ashford.");
                            Log.Add("Day 3: heard wolves in the hills.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Digging deeper",
                Prompt = """
                    Write a program whose canvas holds a scroll view with the MessageLog, MaxLines 2, and under it a button `Dig`. A script `Digger`, on the canvas's game object, links the log and the button. Its Start adds Dig as a listener and logs `Ayla begins to dig.`; each Dig adds a foot of depth and logs `Ayla digs deeper: 1 ft.`, then 2, and so on. A playtest presses Dig three times:

                    ```text
                    Ayla begins to dig.
                    [1] Dig

                    Ayla begins to dig.
                    Ayla digs deeper: 1 ft.
                    [1] Dig

                    Ayla digs deeper: 1 ft.
                    Ayla digs deeper: 2 ft.
                    [1] Dig

                    Ayla digs deeper: 2 ft.
                    Ayla digs deeper: 3 ft.
                    [1] Dig
                    ```
                    """,
                ExpectedOutput = "Ayla begins to dig.\n[1] Dig\n\nAyla begins to dig.\nAyla digs deeper: 1 ft.\n[1] Dig\n\nAyla digs deeper: 1 ft.\nAyla digs deeper: 2 ft.\n[1] Dig\n\nAyla digs deeper: 2 ft.\nAyla digs deeper: 3 ft.\n[1] Dig",
                MustContain = ["DigButton.onClick.AddListener(Dig);", "Log.Add($\"Ayla digs deeper: {_depth} ft.\");", "Queue<TextMeshProUGUI>", "public Button[] Presses"],
                MustNotContain = ["1 ft.\"", "2 ft.\""],
                Hint = "The listening example, with a depth that goes up each press instead of an array of sounds. The scroll view is made before the button, so it's printed above it.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 2;
                    Button dig = AddButton(canvas.transform, "Dig");
                    Digger digger = canvas.gameObject.AddComponent<Digger>();
                    digger.Log = log;
                    digger.DigButton = dig;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [dig, dig, dig];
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

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class Digger : MonoBehaviour
                    {
                        public MessageLog? Log;
                        public Button? DigButton;

                        private int _depth;

                        void Start()
                        {
                            if (Log == null || DigButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its log and its dig button.");
                                return;
                            }

                            DigButton.onClick.AddListener(Dig);
                            Log.Add("Ayla begins to dig.");
                        }

                        private void Dig()
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            _depth++;
                            Log.Add($"Ayla digs deeper: {_depth} ft.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a log that trims",
                Prompt = """
                    Without looking back, write the MessageLog, with a scroll view, a line prefab, a MaxLines of 2 and a queue, and a script `Road` that adds three lines in Start. The oldest is trimmed, and the view keeps to the bottom:

                    ```text
                    The road climbs into the hills.
                    Snow begins to fall.
                    ```

                    The first line Road adds is `Ayla leaves the last farm behind.`
                    """,
                ExpectedOutput = "The road climbs into the hills.\nSnow begins to fall.",
                MustContain = ["ScrollRect", "Instantiate(", "Queue<TextMeshProUGUI>", "Dequeue()", "verticalNormalizedPosition = 0f", "Canvas.ForceUpdateCanvases();"],
                MustNotContain = ["childCount"],
                Hint = "Set-up: a canvas, a scroll view with a content, the log on the scroll view with its links, and Road with its link. MessageLog.Add copies the prefab under the content, queues it, trims, and scrolls.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 2;
                    new GameObject("Road").AddComponent<Road>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class Road : MonoBehaviour
                    {
                        public MessageLog? Log;

                        void Start()
                        {
                            if (Log == null)
                            {
                                Debug.LogError($"{name} has no log. Link one in the Inspector.");
                                return;
                            }

                            Log.Add("Ayla leaves the last farm behind.");
                            Log.Add("The road climbs into the hills.");
                            Log.Add("Snow begins to fall.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Lines with times",
                Prompt = """
                    Make MessageLog put the game time in front of every line it adds, as `[0.5s] A rat squeaks.`, using `{Time.time:F1}`. Nothing else needs to change: the watch adds its lines half a second apart.

                    ```text
                    [0.0s] Night falls on the Old Cellar.

                    [0.0s] Night falls on the Old Cellar.
                    [0.5s] A rat squeaks.

                    [0.0s] Night falls on the Old Cellar.
                    [0.5s] A rat squeaks.
                    [1.0s] The torch gutters.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    new GameObject("Night Watch").AddComponent<NightWatch>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class NightWatch : MonoBehaviour
                    {
                        public MessageLog? Log;

                        IEnumerator Start()
                        {
                            if (Log == null)
                            {
                                yield break;
                            }

                            Log.Add("Night falls on the Old Cellar.");
                            yield return new WaitForSeconds(0.5f);
                            Log.Add("A rat squeaks.");
                            yield return new WaitForSeconds(0.5f);
                            Log.Add("The torch gutters.");
                        }
                    }
                    """,
                ExpectedOutput = "[0.0s] Night falls on the Old Cellar.\n\n[0.0s] Night falls on the Old Cellar.\n[0.5s] A rat squeaks.\n\n[0.0s] Night falls on the Old Cellar.\n[0.5s] A rat squeaks.\n[1.0s] The torch gutters.",
                MustContain = ["{Time.time:F1}"],
                MustNotContain = ["[0.5s]"],
                Hint = "One line changes in Add: the one that sets the line's text, to an interpolated string with the time in square brackets, a space, then the message.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    new GameObject("Night Watch").AddComponent<NightWatch>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = $"[{Time.time:F1}s] {message}";
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class NightWatch : MonoBehaviour
                    {
                        public MessageLog? Log;

                        IEnumerator Start()
                        {
                            if (Log == null)
                            {
                                yield break;
                            }

                            Log.Add("Night falls on the Old Cellar.");
                            yield return new WaitForSeconds(0.5f);
                            Log.Add("A rat squeaks.");
                            yield return new WaitForSeconds(0.5f);
                            Log.Add("The torch gutters.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A wolf in the log",
                Prompt = """
                    Write a program with a scroll view and the MessageLog, MaxLines 4, and a script `WolfFight` whose Start is a coroutine. It logs `A grey wolf blocks the path.`, then fights in rounds half a second apart, with Ayla on 20 health and the wolf on 10. Each round, Ayla hits the wolf for 4, never below 0, and logs `Ayla hits the wolf: 6 left.`; if the wolf still has health, it bites for 3 and logs `The wolf bites: Ayla has 17.`, and if not, it logs `The wolf runs off.` and the fight is over:

                    ```text
                    A grey wolf blocks the path.

                    A grey wolf blocks the path.
                    Ayla hits the wolf: 6 left.
                    The wolf bites: Ayla has 17.

                    Ayla hits the wolf: 6 left.
                    The wolf bites: Ayla has 17.
                    Ayla hits the wolf: 2 left.
                    The wolf bites: Ayla has 14.

                    Ayla hits the wolf: 2 left.
                    The wolf bites: Ayla has 14.
                    Ayla hits the wolf: 0 left.
                    The wolf runs off.
                    ```
                    """,
                ExpectedOutput = "A grey wolf blocks the path.\n\nA grey wolf blocks the path.\nAyla hits the wolf: 6 left.\nThe wolf bites: Ayla has 17.\n\nAyla hits the wolf: 6 left.\nThe wolf bites: Ayla has 17.\nAyla hits the wolf: 2 left.\nThe wolf bites: Ayla has 14.\n\nAyla hits the wolf: 2 left.\nThe wolf bites: Ayla has 14.\nAyla hits the wolf: 0 left.\nThe wolf runs off.",
                MustContain = ["new WaitForSeconds(0.5f)", "Mathf.Max(", "{_wolfHealth} left.", "{_health}.", "Queue<TextMeshProUGUI>"],
                MustNotContain = ["6 left", "Ayla has 17"],
                Hint = "Keep `_health` and `_wolfHealth` in fields, and loop while the wolf has health: wait, hit, log; then bite and log, or log that it runs off.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 4;
                    new GameObject("Wolf Fight").AddComponent<WolfFight>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class WolfFight : MonoBehaviour
                    {
                        public MessageLog? Log;

                        private int _health = 20;
                        private int _wolfHealth = 10;

                        IEnumerator Start()
                        {
                            if (Log == null)
                            {
                                yield break;
                            }

                            Log.Add("A grey wolf blocks the path.");
                            while (_wolfHealth > 0)
                            {
                                yield return new WaitForSeconds(0.5f);
                                _wolfHealth = Mathf.Max(_wolfHealth - 4, 0);
                                Log.Add($"Ayla hits the wolf: {_wolfHealth} left.");
                                if (_wolfHealth > 0)
                                {
                                    _health -= 3;
                                    Log.Add($"The wolf bites: Ayla has {_health}.");
                                }
                                else
                                {
                                    Log.Add("The wolf runs off.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.5.e7",
                Tier = ExerciseTier.Core,
                Title = "Turning the page",
                Prompt = """
                    MessageLog has a `Clear()` method, but it's empty. Make it destroy every line in the queue and empty it, with `while (_lines.Count > 0)` and Dequeue, so a new day starts on a clean page:

                    ```text
                    Day 1: Ayla reaches the inn.
                    Day 1: she sleeps soundly.

                    Day 2: the road north.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    new GameObject("Travel").AddComponent<Travel>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }

                        public void Clear()
                        {
                        }
                    }

                    public class Travel : MonoBehaviour
                    {
                        public MessageLog? Log;

                        IEnumerator Start()
                        {
                            if (Log == null)
                            {
                                yield break;
                            }

                            Log.Add("Day 1: Ayla reaches the inn.");
                            Log.Add("Day 1: she sleeps soundly.");
                            yield return new WaitForSeconds(1f);
                            Log.Clear();
                            Log.Add("Day 2: the road north.");
                        }
                    }
                    """,
                ExpectedOutput = "Day 1: Ayla reaches the inn.\nDay 1: she sleeps soundly.\n\nDay 2: the road north.",
                MustContain = ["while (_lines.Count > 0)", "Destroy(_lines.Dequeue().gameObject);"],
                Hint = "A while loop on the queue's count is safe, because Dequeue makes the count drop at once, even though Destroy waits for the end of the frame.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    new GameObject("Travel").AddComponent<Travel>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }

                        public void Clear()
                        {
                            while (_lines.Count > 0)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }
                        }
                    }

                    public class Travel : MonoBehaviour
                    {
                        public MessageLog? Log;

                        IEnumerator Start()
                        {
                            if (Log == null)
                            {
                                yield break;
                            }

                            Log.Add("Day 1: Ayla reaches the inn.");
                            Log.Add("Day 1: she sleeps soundly.");
                            yield return new WaitForSeconds(1f);
                            Log.Clear();
                            Log.Add("Day 2: the road north.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Searching the cellar",
                Prompt = """
                    Write a program whose canvas holds, in order: the heading `The Old Cellar` at font size 48; a text `Progress`; a scroll view with the MessageLog, MaxLines 3; and a button `Search`.

                    A script `Search`, on the canvas's game object, links the progress text, the log and the button, and holds three hiding places as tuples, `(string Spot, string Find)[] _spots = [("barrels", "nothing."), ("shelves", "a rusty key!"), ("floor", "2 gold.")];`. Start wires the button, logs `The Old Cellar is quiet.` and shows the progress, `Searched 0 of 3 spots`.

                    Each press searches the next spot and logs `You search the barrels: nothing.`; after the last, it also logs `There's nowhere left to search.` and greys the button out. A playtest presses Search three times:

                    ```text
                    -- The Old Cellar --
                    Searched 0 of 3 spots
                    The Old Cellar is quiet.
                    [1] Search

                    -- The Old Cellar --
                    Searched 1 of 3 spots
                    The Old Cellar is quiet.
                    You search the barrels: nothing.
                    [1] Search

                    -- The Old Cellar --
                    Searched 2 of 3 spots
                    The Old Cellar is quiet.
                    You search the barrels: nothing.
                    You search the shelves: a rusty key!
                    [1] Search

                    -- The Old Cellar --
                    Searched 3 of 3 spots
                    You search the shelves: a rusty key!
                    You search the floor: 2 gold.
                    There's nowhere left to search.
                    [-] Search
                    ```
                    """,
                ExpectedOutput = "-- The Old Cellar --\nSearched 0 of 3 spots\nThe Old Cellar is quiet.\n[1] Search\n\n-- The Old Cellar --\nSearched 1 of 3 spots\nThe Old Cellar is quiet.\nYou search the barrels: nothing.\n[1] Search\n\n-- The Old Cellar --\nSearched 2 of 3 spots\nThe Old Cellar is quiet.\nYou search the barrels: nothing.\nYou search the shelves: a rusty key!\n[1] Search\n\n-- The Old Cellar --\nSearched 3 of 3 spots\nYou search the shelves: a rusty key!\nYou search the floor: 2 gold.\nThere's nowhere left to search.\n[-] Search",
                MustContain = ["(string Spot, string Find)[] _spots", "{_spots.Length}", "Queue<TextMeshProUGUI>", "interactable = false", "public Button[] Presses"],
                MustNotContain = ["of 3 spots", "the barrels:"],
                Hint = "Keep a count of spots searched. Each press reads `_spots[_searched]`, logs it, adds one, and shows the progress; when the count reaches `_spots.Length`, log the last line and grey the button out.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Old Cellar";
                    heading.fontSize = 48;
                    TextMeshProUGUI progress = AddChild<TextMeshProUGUI>(canvas.transform, "Progress");
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    Button searchButton = AddButton(canvas.transform, "Search");
                    Search search = canvas.gameObject.AddComponent<Search>();
                    search.ProgressText = progress;
                    search.Log = log;
                    search.SearchButton = searchButton;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [searchButton, searchButton, searchButton];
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

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class Search : MonoBehaviour
                    {
                        public TextMeshProUGUI? ProgressText;
                        public MessageLog? Log;
                        public Button? SearchButton;

                        private readonly (string Spot, string Find)[] _spots = [("barrels", "nothing."), ("shelves", "a rusty key!"), ("floor", "2 gold.")];
                        private int _searched;

                        void Start()
                        {
                            if (ProgressText == null || Log == null || SearchButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its progress text, its log and its search button.");
                                return;
                            }

                            SearchButton.onClick.AddListener(SearchNext);
                            Log.Add("The Old Cellar is quiet.");
                            ShowProgress();
                        }

                        private void SearchNext()
                        {
                            if (Log == null || SearchButton == null || _searched >= _spots.Length)
                            {
                                return;
                            }

                            (string spot, string find) = _spots[_searched];
                            Log.Add($"You search the {spot}: {find}");
                            _searched++;
                            if (_searched == _spots.Length)
                            {
                                Log.Add("There's nowhere left to search.");
                                SearchButton.interactable = false;
                            }

                            ShowProgress();
                        }

                        private void ShowProgress()
                        {
                            if (ProgressText != null)
                            {
                                ProgressText.text = $"Searched {_searched} of {_spots.Length} spots";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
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
                Id = "5.9.5.pc1",
                Title = "A log that scrolls",
                Steps = """
                    1. Open Practice. In Assets/Scenes, make a new scene called Log and open it.
                    2. Choose GameObject > UI (Canvas) > Scroll View. In its Rect Transform, set Width to 600 and Height to 200. In its Scroll Rect component, clear Horizontal.
                    3. Open Scroll View, then Viewport, and click Content. Add Component > Layout > Vertical Layout Group: under Control Child Size, tick Width and Height, and under Child Force Expand, clear Height. Then Add Component > Layout > Content Size Fitter, and set its Vertical Fit to Preferred Size.
                    4. Choose GameObject > UI (Canvas) > Text - TextMeshPro, rename it Line, and set its Font Size to 24. Drag Line from the Hierarchy into the Project window's Assets folder to make it a prefab, then delete it from the Hierarchy.
                    5. Choose GameObject > UI (Canvas) > Button - TextMeshPro. Rename it Listen Button, set its Pos Y to -160, and change its text to Listen.
                    6. Make two MonoBehaviour Scripts, MessageLog and Listener, with the code below, and save them. Check the Console window has no red errors.
                    7. Add MessageLog to Scroll View, and drag Scroll View onto its Scroll box and the Line prefab from Assets onto its Line Prefab box. Add Listener to Listen Button, and drag Scroll View onto its Log box and Listen Button onto its Listen Button box. Save the scene.
                    8. Press Play, click Listen eight times, and stop.

                    ```
                    using System.Collections.Generic;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class MessageLog : MonoBehaviour
                    {
                        [SerializeField] private ScrollRect _scroll;
                        [SerializeField] private TextMeshProUGUI _linePrefab;
                        [SerializeField] private int _maxLines = 6;

                        private readonly Queue<TextMeshProUGUI> _lines = new Queue<TextMeshProUGUI>();

                        public void Add(string message)
                        {
                            if (_scroll == null || _linePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(_linePrefab, _scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > _maxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            _scroll.verticalNormalizedPosition = 0f;
                        }
                    }
                    ```

                    ```
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class Listener : MonoBehaviour
                    {
                        [SerializeField] private MessageLog _log;
                        [SerializeField] private Button _listenButton;

                        private readonly string[] _sounds = new string[] { "dripping water", "a rat squeaking", "footsteps above", "the wind" };
                        private int _count;

                        void Start()
                        {
                            if (_log == null || _listenButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its log and its listen button.");
                                return;
                            }

                            _listenButton.onClick.AddListener(Listen);
                        }

                        private void Listen()
                        {
                            _count++;
                            _log.Add($"{_count}. You hear {_sounds[_count % _sounds.Length]}.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Each click adds a numbered line at the bottom of the scroll view. Once the lines are taller than the view, a scrollbar appears, and the view stays at the bottom, on the newest line. After the seventh click, line 1 has gone; after the eighth, line 2: never more than six lines. In the Hierarchy, while playing, Content holds a Line(Clone) for each line on screen.
                    """,
                Troubleshooting = """
                    - The lines pile up on top of each other: Content has no Vertical Layout Group, or Control Child Size's Height isn't ticked.
                    - The view doesn't scroll to the newest line: Content has no Content Size Fitter, so it never grows. Add one, with Vertical Fit set to Preferred Size.
                    - The Line Prefab box won't take the prefab: drag it from the Project window, and check the prefab has a TextMeshPro - Text (UI) component.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.9.5.d1",
                Prompt = """
                    MaxLines is 2, but after round 2 three lines are on screen. The log trims by `childCount`, and a destroyed line still counts as a child until the end of the frame. Make it keep its own queue of lines, so it prints:

                    ```text
                    -- The Old Cellar --

                    -- The Old Cellar --
                    Round 1: Ayla strikes.
                    Round 1: the rat bites.

                    -- The Old Cellar --
                    Round 2: Ayla strikes.
                    Round 2: the rat bites.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Old Cellar";
                    heading.fontSize = 48;
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    new GameObject("Rat Fight").AddComponent<RatFight>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 2;

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            if (Scroll.content.childCount > MaxLines)
                            {
                                Destroy(Scroll.content.GetChild(0).gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class RatFight : MonoBehaviour
                    {
                        public MessageLog? Log;

                        IEnumerator Start()
                        {
                            if (Log == null)
                            {
                                yield break;
                            }

                            for (int round = 1; round <= 2; round++)
                            {
                                yield return new WaitForSeconds(0.5f);
                                Log.Add($"Round {round}: Ayla strikes.");
                                Log.Add($"Round {round}: the rat bites.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "-- The Old Cellar --\n\n-- The Old Cellar --\nRound 1: Ayla strikes.\nRound 1: the rat bites.\n\n-- The Old Cellar --\nRound 2: Ayla strikes.\nRound 2: the rat bites.",
                Hint = "Give MessageLog a `Queue<TextMeshProUGUI>`. Enqueue each new line, and when the queue holds more than MaxLines, destroy the one Dequeue gives back.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(canvas.transform, "Heading");
                    heading.text = "The Old Cellar";
                    heading.fontSize = 48;
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    new GameObject("Rat Fight").AddComponent<RatFight>().Log = log;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 2;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class RatFight : MonoBehaviour
                    {
                        public MessageLog? Log;

                        IEnumerator Start()
                        {
                            if (Log == null)
                            {
                                yield break;
                            }

                            for (int round = 1; round <= 2; round++)
                            {
                                yield return new WaitForSeconds(0.5f);
                                Log.Add($"Round {round}: Ayla strikes.");
                                Log.Add($"Round {round}: the rat bites.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a scroll view's content?",
                null,
                ["The game object holding everything that scrolls, such as the log's lines", "The text the scroll view shows when it's empty", "The scrollbar", "The canvas the scroll view is on"],
                0,
                "Each line goes under the content. The scroll view moves the content behind its window."),
            new QuizQuestion(
                "Which value of verticalNormalizedPosition shows the newest line of a log?",
                null,
                ["0, the bottom", "1, the top", "0.5, the middle", "-1"],
                0,
                "It runs from 1 at the top to 0 at the bottom, and new lines go at the bottom."),
            new QuizQuestion(
                "Why does MessageLog keep its own queue rather than trimming by childCount?",
                null,
                ["Destroy waits until the end of the frame, so a destroyed line still counts as a child until then", "childCount doesn't exist in Unity", "A queue draws the lines faster", "childCount only counts buttons"],
                0,
                "Dequeue takes the line off at once, so the count is right however many lines are added in one frame."),
            new QuizQuestion(
                "In Unity, why call Canvas.ForceUpdateCanvases() before scrolling to the bottom?",
                null,
                ["So the layout is worked out now and the scroll view knows the new line has made the content taller", "So the new line's text is set", "So the old lines are destroyed", "It's needed before any Instantiate"],
                0,
                "Unity lays canvases out once a frame. Without it, the view scrolls to the old bottom, a line short."),
            new QuizQuestion(
                "In Unity, what makes a log's Content grow as lines are added?",
                null,
                ["A Content Size Fitter with Vertical Fit set to Preferred Size", "The Scroll Rect's Horizontal box", "A Canvas Scaler", "Setting MaxLines"],
                0,
                "The Vertical Layout Group stacks the lines, and the Content Size Fitter makes Content as tall as they are."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.5.c1", "What is a scroll view?", "An area of a screen that shows part of something longer and scrolls, made with a ScrollRect. What scrolls is its content."),
            new RecapCard("5.9.5.c2", "How do you add a line to a log?", "Instantiate a line prefab under the scroll view's content, set its text, and scroll to the bottom with verticalNormalizedPosition = 0f."),
            new RecapCard("5.9.5.c3", "How does a log trim its oldest line?", "It keeps its lines in a Queue; when there are more than MaxLines, it destroys the one Dequeue gives back."),
            new RecapCard("5.9.5.c4", "Why not trim by childCount?", "A destroyed line stays a child until the end of the frame, so two lines in one frame leave one too many, and a while loop never ends."),
        ],
    };

    private static LessonContent TypingANameInputFields() => new()
    {
        LessonId = "5.9.6",
        Concept = """
            Some things only the player can tell the game: their hero's name, a password, a command. An **input field** is a box on the screen the player types into, TMP_InputField in code, which hands over the text when they press Enter.

            **Why you'd want it.** Emberfall begins by asking who you are. Later, players who like typing can type commands such as `look` or `north`, instead of clicking.

            Think of the guest book on an inn's front desk. There's an empty line with Name printed faintly on it. You write your name, and hand the book back to the innkeeper, who reads it.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using TMPro;

            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
            TextMeshProUGUI greeting = AddChild<TextMeshProUGUI>(canvas.transform, "Greeting");
            greeting.text = "Who are you?";
            TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
            TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
            placeholder.text = "Your name";
            nameField.placeholder = placeholder;

            nameField.onSubmit.AddListener(typed => greeting.text = $"Welcome, {typed}.");
            nameField.text = "Ayla";
            nameField.onSubmit.Invoke(nameField.text);
            Application.Run();
            ```

            ```text
            Welcome, Ayla.
            [1] Your name: Ayla
            ```

            **Piece by piece:**

            - TMP_InputField lives in TMPro, beside TextMeshProUGUI.
            - The text under the field, linked with `nameField.placeholder`, is its **placeholder**: the grey hint an input field shows while it's empty, such as Your name. Printed, a field shows its placeholder as a label, then what's in the box: `[1] Your name: Ayla`.
            - `onSubmit` is a UnityEvent that hands over a string, so its listeners take one parameter: the text. The lambda `typed => ...` (lesson 3.6.1) receives it.
            - `nameField.text` is what's in the box. Setting it is what typing does.
            - In a check, nobody can type, so the program fills the box and submits it, as Enter would. When you press Run, you type for real, and Enter sends it.

            **Three events.** `onValueChanged` runs whenever the text changes: in Unity, at every letter. `onSubmit` runs when the player presses Enter. `onEndEdit` runs when they stop editing, by pressing Enter or clicking somewhere else. All three hand over the text. For a name or a command, listen to onSubmit. On your phone, Sharpen sends what you typed when you press Enter, and then onValueChanged (if the text changed), onSubmit and onEndEdit run, in that order.

            **After the text is used.** `field.text = "";` empties the box, ready for more. In Unity, Enter also takes the cursor out of the box; `field.ActivateInputField()` puts it back, so the player can type the next command straight away. Sharpen's box stays ready, so on your phone that line does nothing.

            **In Unity.** GameObject > UI (Canvas) > Input Field - TextMeshPro makes a field with its placeholder already linked, saying Enter text...

            **The rules:**

            1. An input field is a TMP_InputField, with `using TMPro;`.
            2. Its placeholder tells the player what to type.
            3. Listen to onSubmit for the finished text: its listeners take a string.
            4. Trim and check what's typed before you use it.
            5. In a check, set the field's text and call `onSubmit.Invoke(field.text)` yourself.

            **Common mistakes:**

            - A listener that takes no parameter, such as `onSubmit.AddListener(Confirm)` with `void Confirm()`: **CS1503**, saying the method group can't be converted to UnityAction<string>. Give it a string parameter.
            - Using the text untrimmed, so `  Ayla ` becomes the hero's name, spaces and all.
            - Listening to onValueChanged for a command. In Unity it runs at every letter, so `north` would be tried as `n`, `no`, `nor`...
            """,
        UnderTheHood = """
            **Two texts inside.** Unity's Input Field - TextMeshPro has a Text Area holding two texts: the Placeholder, shown while the box is empty, and a Text, which shows what's typed. The field keeps the real text itself, in its text property; the Text child only shows it. So always read the field's text, never the child's.

            **Where the keys go.** Each key the player types goes to the field that has the focus: the one they clicked. The field adds the letter and raises onValueChanged. In a single-line field, Enter raises onSubmit. Clicking elsewhere ends the editing, and raises onEndEdit.

            **Limits.** In the Inspector, a field's Content Type says what it accepts, such as Standard, Integer Number, Name or Password, and Character Limit caps its length. They make typing easier for the player, but your code should still check what it's handed.

            **Setting it quietly.** Setting text raises onValueChanged, if the text changed. To put a value in the box without raising it, such as a saved name when a game loads, use `field.SetTextWithoutNotify("Ayla")`.

            **On your phone.** Sharpen's TMP_InputField has text, placeholder, interactable, the three events, SetTextWithoutNotify and ActivateInputField, with Unity's names. A field that isn't interactable is printed with `[-]` and can't be typed in.
            """,
        Words =
        [
            new GlossaryWord("placeholder", "The grey hint an input field shows while it's empty, such as Your name, so the player knows what to type."),
        ],
        Examples =
        [
            new WorkedExample(
                "Who are you?",
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI greeting = AddChild<TextMeshProUGUI>(canvas.transform, "Greeting");
                greeting.text = "Who are you?";
                TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                placeholder.text = "Your name";
                nameField.placeholder = placeholder;

                nameField.onSubmit.AddListener(typed => greeting.text = $"Welcome, {typed}.");
                nameField.text = "Ayla";
                nameField.onSubmit.Invoke(nameField.text);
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
                Welcome, Ayla.
                [1] Your name: Ayla
                ```

                The set-up lines type `Ayla` into the box and submit it, as the player would with Enter. The listener changes the greeting, so by the time the canvas is drawn, it says Welcome. The field is numbered like a button, because the player can use it.

                **Try this:** delete the two lines that type and submit, and press Run. The box is empty, the greeting asks who you are, and the game waits for you to type a name and press Enter.
                """),
            new WorkedExample(
                "A name, checked",
                """
                using System.Collections;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                placeholder.text = "Your name";
                nameField.placeholder = placeholder;
                NameEntry entry = canvas.gameObject.AddComponent<NameEntry>();
                entry.NameField = nameField;
                entry.Message = message;
                Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                playtest.Field = nameField;
                playtest.Typed = ["   ", " Ayla "];
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class NameEntry : MonoBehaviour
                {
                    public TMP_InputField? NameField;
                    public TextMeshProUGUI? Message;

                    void Start()
                    {
                        if (NameField == null || Message == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its name field and its message.");
                            return;
                        }

                        NameField.onSubmit.AddListener(Confirm);
                        Message.text = "Who are you, traveller?";
                    }

                    private void Confirm(string typed)
                    {
                        if (NameField == null || Message == null)
                        {
                            return;
                        }

                        string heroName = typed.Trim();
                        if (heroName.Length == 0)
                        {
                            Message.text = "A hero needs a name.";
                            return;
                        }

                        Message.text = $"Welcome to Emberfall, {heroName}.";
                        NameField.text = "";
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public TMP_InputField? Field;
                    public string[] Typed = [];

                    IEnumerator Start()
                    {
                        if (Field == null)
                        {
                            yield break;
                        }

                        foreach (string words in Typed)
                        {
                            yield return null;
                            Field.text = words;
                            Field.onSubmit.Invoke(Field.text);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Who are you, traveller?
                [1] Your name:

                A hero needs a name.
                [1] Your name:

                Welcome to Emberfall, Ayla.
                [1] Your name:
                ```

                This playtest types instead of clicking: a frame apart, it fills the box with each string in Typed and submits it. Three spaces trim to nothing, so they're refused, and the spaces are left in the box for the player to fix. ` Ayla ` trims to `Ayla`, which is welcomed, and the box is emptied.

                **Try this:** take out `.Trim()`. The spaces are accepted as a name, and the welcome reads `Welcome to Emberfall,    .`, with spaces where the name should be.
                """),
            new WorkedExample(
                "A box for commands",
                """
                using System.Collections;
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI response = AddChild<TextMeshProUGUI>(canvas.transform, "Response");
                TMP_InputField commandField = AddChild<TMP_InputField>(canvas.transform, "Command Field");
                TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(commandField.transform, "Placeholder");
                placeholder.text = "Type a command";
                commandField.placeholder = placeholder;
                CommandBox box = canvas.gameObject.AddComponent<CommandBox>();
                box.CommandField = commandField;
                box.Response = response;
                Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                playtest.Field = commandField;
                playtest.Typed = ["look", " NORTH ", "dance"];
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class CommandBox : MonoBehaviour
                {
                    public TMP_InputField? CommandField;
                    public TextMeshProUGUI? Response;

                    void Start()
                    {
                        if (CommandField == null || Response == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its command field and its response.");
                            return;
                        }

                        CommandField.onSubmit.AddListener(Obey);
                        Response.text = "You are in the Old Cellar.";
                    }

                    private void Obey(string typed)
                    {
                        if (CommandField == null || Response == null)
                        {
                            return;
                        }

                        string command = typed.Trim().ToLowerInvariant();
                        Response.text = command switch
                        {
                            "look" => "Barrels and cobwebs. Stairs lead north.",
                            "north" => "You climb the stairs to the kitchen.",
                            _ => $"Nothing happens when you {command}.",
                        };
                        CommandField.text = "";
                        CommandField.ActivateInputField();
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public TMP_InputField? Field;
                    public string[] Typed = [];

                    IEnumerator Start()
                    {
                        if (Field == null)
                        {
                            yield break;
                        }

                        foreach (string words in Typed)
                        {
                            yield return null;
                            Field.text = words;
                            Field.onSubmit.Invoke(Field.text);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                You are in the Old Cellar.
                [1] Type a command:

                Barrels and cobwebs. Stairs lead north.
                [1] Type a command:

                You climb the stairs to the kitchen.
                [1] Type a command:

                Nothing happens when you dance.
                [1] Type a command:
                ```

                Each command is trimmed and lowered, so ` NORTH ` works as well as `north`, then a switch expression (lesson 1.12.2) picks the answer. The box is emptied and made ready again after every command, so the player can keep typing without reaching for the mouse.

                **Try this:** add `"south" => "There's only a wall to the south.",` above the `_` arm, and type `south` in the playtest.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TMP_InputField field = AddChild<TMP_InputField>(canvas.transform, "Field");
                TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(field.transform, "Placeholder");
                placeholder.text = "Name";
                field.placeholder = placeholder;

                int changes = 0;
                field.onValueChanged.AddListener(text => changes++);
                field.text = "Ay";
                field.text = "Ayla";
                field.text = "Ayla";
                Debug.Log($"Changes: {changes}");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does this print?",
                ["Changes: 2, then [1] Name: Ayla", "Changes: 3, then [1] Name: Ayla", "Changes: 0, then [1] Name: Ayla", "Changes: 2, then [1] Name:"],
                0,
                "onValueChanged runs only when the text really changes. The third line sets what's already there."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TMP_InputField box = AddChild<TMP_InputField>(canvas.transform, "Command Box");
                box.text = "look";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does the canvas print?",
                ["[1] Command Box: look", "[1] look", "[1] Command Box:", "Nothing: a field needs a placeholder"],
                0,
                "With no placeholder, the field's label is its game object's name. What's in the box comes after the colon."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TMP_InputField field = AddChild<TMP_InputField>(canvas.transform, "Name");
                field.onSubmit.AddListener(typed => field.text = "");
                field.onSubmit.AddListener(typed => Debug.Log($"Hello, {typed}"));
                field.text = "Ayla";
                field.onSubmit.Invoke(field.text);
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "The first listener empties the box. What does the second log?",
                ["Hello, Ayla", "Hello, ", "Nothing: the second listener never runs", "It throws an exception"],
                0,
                "`field.text` is read once, when Invoke is called, and that string is handed to every listener. Emptying the box afterwards doesn't change what they were given."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.9.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Answer the question",
                Prompt = """
                    The field gets a name, but nothing is listening. Above the line that types it, add a listener to `nameField.onSubmit`, a lambda that sets the greeting to `Welcome, ` and the name and a full stop:

                    ```text
                    Welcome, Brom.
                    [1] Your name: Brom
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI greeting = AddChild<TextMeshProUGUI>(canvas.transform, "Greeting");
                    greeting.text = "Who are you?";
                    TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;

                    nameField.text = "Brom";
                    nameField.onSubmit.Invoke(nameField.text);
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                    """,
                ExpectedOutput = "Welcome, Brom.\n[1] Your name: Brom",
                MustContain = ["nameField.onSubmit.AddListener("],
                MustNotContain = ["\"Welcome, Brom"],
                Hint = "The lambda takes one parameter, the typed text, and sets `greeting.text` with string interpolation.",
                Solution = """
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI greeting = AddChild<TextMeshProUGUI>(canvas.transform, "Greeting");
                    greeting.text = "Who are you?";
                    TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;

                    nameField.onSubmit.AddListener(typed => greeting.text = $"Welcome, {typed}.");
                    nameField.text = "Brom";
                    nameField.onSubmit.Invoke(nameField.text);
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
                Id = "5.9.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The password door",
                Prompt = """
                    Write a program whose canvas holds a text `Door` and an input field `Password Field` with the placeholder `Password`. A script `PasswordDoor`, on the canvas's game object, links both. Start adds its method `Try(string typed)` to onSubmit and shows `The door is locked.`.

                    Try trims and lowers what was typed. If it's `ember`, the door says `The door swings open.` and the field is no longer interactable; otherwise it says `Wrong. The door stays shut.`. Either way, the box is emptied. The lesson's typing playtest types `ash`, then `Ember`:

                    ```text
                    The door is locked.
                    [1] Password:

                    Wrong. The door stays shut.
                    [1] Password:

                    The door swings open.
                    [-] Password:
                    ```
                    """,
                ExpectedOutput = "The door is locked.\n[1] Password:\n\nWrong. The door stays shut.\n[1] Password:\n\nThe door swings open.\n[-] Password:",
                MustContain = ["PasswordField.onSubmit.AddListener(Try);", "private void Try(string typed)", ".Trim().ToLowerInvariant()", "PasswordField.interactable = false;", "Field.onSubmit.Invoke(Field.text);"],
                MustNotContain = ["Password:"],
                Hint = "In Try: work out the answer, then an if on whether it's `ember`. Empty the box with `PasswordField.text = \"\";` after the if.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI door = AddChild<TextMeshProUGUI>(canvas.transform, "Door");
                    TMP_InputField passwordField = AddChild<TMP_InputField>(canvas.transform, "Password Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(passwordField.transform, "Placeholder");
                    placeholder.text = "Password";
                    passwordField.placeholder = placeholder;
                    PasswordDoor passwordDoor = canvas.gameObject.AddComponent<PasswordDoor>();
                    passwordDoor.PasswordField = passwordField;
                    passwordDoor.DoorText = door;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = passwordField;
                    playtest.Typed = ["ash", "Ember"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class PasswordDoor : MonoBehaviour
                    {
                        public TMP_InputField? PasswordField;
                        public TextMeshProUGUI? DoorText;

                        void Start()
                        {
                            if (PasswordField == null || DoorText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its password field and its door text.");
                                return;
                            }

                            PasswordField.onSubmit.AddListener(Try);
                            DoorText.text = "The door is locked.";
                        }

                        private void Try(string typed)
                        {
                            if (PasswordField == null || DoorText == null)
                            {
                                return;
                            }

                            if (typed.Trim().ToLowerInvariant() == "ember")
                            {
                                DoorText.text = "The door swings open.";
                                PasswordField.interactable = false;
                            }
                            else
                            {
                                DoorText.text = "Wrong. The door stays shut.";
                            }

                            PasswordField.text = "";
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Not too long",
                Prompt = """
                    Write a program with a text `Message` and an input field with the placeholder `Your name`. A script `NameEntry` links both, adds its method `Confirm(string typed)` to onSubmit in Start, and shows `Who are you, traveller?`.

                    Confirm trims the name. Over 12 letters, it says `That name is too long: 12 letters at most.`; otherwise `Welcome, ` and the name and a full stop, and empties the box. A typing playtest types `Bartholomew the Bold`, then `Brom`:

                    ```text
                    Who are you, traveller?
                    [1] Your name:

                    That name is too long: 12 letters at most.
                    [1] Your name: Bartholomew the Bold

                    Welcome, Brom.
                    [1] Your name:
                    ```
                    """,
                ExpectedOutput = "Who are you, traveller?\n[1] Your name:\n\nThat name is too long: 12 letters at most.\n[1] Your name: Bartholomew the Bold\n\nWelcome, Brom.\n[1] Your name:",
                MustContain = ["NameField.onSubmit.AddListener(Confirm);", "private void Confirm(string typed)", ".Trim()", "> 12", "public string[] Typed"],
                MustNotContain = ["Welcome, Brom"],
                Hint = "The lesson's NameEntry, with a length check in place of the empty check. The box is only emptied when the name is accepted, so the long name stays in it.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    NameEntry entry = canvas.gameObject.AddComponent<NameEntry>();
                    entry.NameField = nameField;
                    entry.Message = message;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = nameField;
                    playtest.Typed = ["Bartholomew the Bold", "Brom"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class NameEntry : MonoBehaviour
                    {
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? Message;

                        void Start()
                        {
                            if (NameField == null || Message == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its name field and its message.");
                                return;
                            }

                            NameField.onSubmit.AddListener(Confirm);
                            Message.text = "Who are you, traveller?";
                        }

                        private void Confirm(string typed)
                        {
                            if (NameField == null || Message == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length > 12)
                            {
                                Message.text = "That name is too long: 12 letters at most.";
                                return;
                            }

                            Message.text = $"Welcome, {heroName}.";
                            NameField.text = "";
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.6.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the echoing well",
                Prompt = """
                    Without looking back, write a program with a text `Echo` and an input field with the placeholder `Shout`. A script `Well` adds a listener to onSubmit in Start and shows `The well is silent.`; when something is shouted, it shows it echoing back, first in capitals, then in small letters, and empties the box. A typing playtest shouts `hello`:

                    ```text
                    The well is silent.
                    [1] Shout:

                    HELLO... hello...
                    [1] Shout:
                    ```
                    """,
                ExpectedOutput = "The well is silent.\n[1] Shout:\n\nHELLO... hello...\n[1] Shout:",
                MustContain = ["TMP_InputField", "onSubmit.AddListener(", "ToUpperInvariant()", "ToLowerInvariant()", "Field.onSubmit.Invoke(Field.text);"],
                MustNotContain = ["HELLO"],
                Hint = "The echo is `$\"{typed.ToUpperInvariant()}... {typed.ToLowerInvariant()}...\"`. The playtest is the typing one, with `[\"hello\"]`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI echo = AddChild<TextMeshProUGUI>(canvas.transform, "Echo");
                    TMP_InputField shoutField = AddChild<TMP_InputField>(canvas.transform, "Shout Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(shoutField.transform, "Placeholder");
                    placeholder.text = "Shout";
                    shoutField.placeholder = placeholder;
                    Well well = canvas.gameObject.AddComponent<Well>();
                    well.ShoutField = shoutField;
                    well.EchoText = echo;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = shoutField;
                    playtest.Typed = ["hello"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Well : MonoBehaviour
                    {
                        public TMP_InputField? ShoutField;
                        public TextMeshProUGUI? EchoText;

                        void Start()
                        {
                            if (ShoutField == null || EchoText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its shout field and its echo text.");
                                return;
                            }

                            ShoutField.onSubmit.AddListener(Shout);
                            EchoText.text = "The well is silent.";
                        }

                        private void Shout(string typed)
                        {
                            if (ShoutField == null || EchoText == null)
                            {
                                return;
                            }

                            EchoText.text = $"{typed.ToUpperInvariant()}... {typed.ToLowerInvariant()}...";
                            ShoutField.text = "";
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Counting letters",
                Prompt = """
                    Give the name entry a live count. It has a text `Count` linked as `CountText`, but nothing writes it. In Start, add a listener to `NameField.onValueChanged` that shows `Letters: 4 of 12` for the text it's handed, and show `Letters: 0 of 12` to begin with:

                    ```text
                    Who are you, traveller?
                    Letters: 0 of 12
                    [1] Your name:

                    Welcome, Ayla.
                    Letters: 4 of 12
                    [1] Your name: Ayla
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    TextMeshProUGUI count = AddChild<TextMeshProUGUI>(canvas.transform, "Count");
                    TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    NameEntry entry = canvas.gameObject.AddComponent<NameEntry>();
                    entry.NameField = nameField;
                    entry.Message = message;
                    entry.CountText = count;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = nameField;
                    playtest.Typed = ["Ayla"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class NameEntry : MonoBehaviour
                    {
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? Message;
                        public TextMeshProUGUI? CountText;

                        void Start()
                        {
                            if (NameField == null || Message == null || CountText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its name field and both texts.");
                                return;
                            }

                            NameField.onSubmit.AddListener(Confirm);
                            Message.text = "Who are you, traveller?";
                        }

                        private void Confirm(string typed)
                        {
                            if (Message != null)
                            {
                                Message.text = $"Welcome, {typed.Trim()}.";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Who are you, traveller?\nLetters: 0 of 12\n[1] Your name:\n\nWelcome, Ayla.\nLetters: 4 of 12\n[1] Your name: Ayla",
                MustContain = ["NameField.onValueChanged.AddListener(", ".Length} of 12"],
                MustNotContain = ["Letters: 4", "Letters: 0 of"],
                Hint = "A method `ShowCount(string text)` that sets CountText to `$\"Letters: {text.Length} of 12\"`. Add it as a listener, and call it once in Start with the field's text.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    TextMeshProUGUI count = AddChild<TextMeshProUGUI>(canvas.transform, "Count");
                    TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    NameEntry entry = canvas.gameObject.AddComponent<NameEntry>();
                    entry.NameField = nameField;
                    entry.Message = message;
                    entry.CountText = count;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = nameField;
                    playtest.Typed = ["Ayla"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class NameEntry : MonoBehaviour
                    {
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? Message;
                        public TextMeshProUGUI? CountText;

                        void Start()
                        {
                            if (NameField == null || Message == null || CountText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its name field and both texts.");
                                return;
                            }

                            NameField.onSubmit.AddListener(Confirm);
                            NameField.onValueChanged.AddListener(ShowCount);
                            Message.text = "Who are you, traveller?";
                            ShowCount(NameField.text);
                        }

                        private void Confirm(string typed)
                        {
                            if (Message != null)
                            {
                                Message.text = $"Welcome, {typed.Trim()}.";
                            }
                        }

                        private void ShowCount(string text)
                        {
                            if (CountText != null)
                            {
                                CountText.text = $"Letters: {text.Length} of 12";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Commands in the log",
                Prompt = """
                    Write a program whose canvas holds a scroll view with the MessageLog from lesson 5.9.5, MaxLines 4, and under it an input field with the placeholder `Type a command`. A script `Commands`, on the canvas's game object, links the log and the field. Start wires onSubmit and logs `You are in the Old Cellar.`.

                    Each command is trimmed and lowered, then logged after `> `, followed by the answer, from a switch expression:

                    - `look`: `Barrels, cobwebs, and a key on a hook.`
                    - `take key`: `You take the key.`, and remember it in a bool `_hasKey`;
                    - `north`: `You unlock the door and climb the stairs.` with the key, `The door north is locked.` without;
                    - anything else: `I don't understand that.`

                    The box is emptied after each. A typing playtest types `look`, `Take key`, `north`:

                    ```text
                    You are in the Old Cellar.
                    [1] Type a command:

                    You are in the Old Cellar.
                    > look
                    Barrels, cobwebs, and a key on a hook.
                    [1] Type a command:

                    > look
                    Barrels, cobwebs, and a key on a hook.
                    > take key
                    You take the key.
                    [1] Type a command:

                    > take key
                    You take the key.
                    > north
                    You unlock the door and climb the stairs.
                    [1] Type a command:
                    ```
                    """,
                ExpectedOutput = "You are in the Old Cellar.\n[1] Type a command:\n\nYou are in the Old Cellar.\n> look\nBarrels, cobwebs, and a key on a hook.\n[1] Type a command:\n\n> look\nBarrels, cobwebs, and a key on a hook.\n> take key\nYou take the key.\n[1] Type a command:\n\n> take key\nYou take the key.\n> north\nYou unlock the door and climb the stairs.\n[1] Type a command:",
                MustContain = ["Log.Add($\"> {command}\");", "switch", "_hasKey", "CommandField.text = \"\";", "Queue<TextMeshProUGUI>"],
                MustNotContain = ["> look", "> take key"],
                Hint = "Taking the key changes `_hasKey`, so give it a small method, `TakeKey()`, that sets the bool and returns the answer; the switch arm calls it. The north arm uses `?:` on `_hasKey`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ScrollRect scroll = AddChild<ScrollRect>(canvas.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 4;
                    TMP_InputField commandField = AddChild<TMP_InputField>(canvas.transform, "Command Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(commandField.transform, "Placeholder");
                    placeholder.text = "Type a command";
                    commandField.placeholder = placeholder;
                    Commands commands = canvas.gameObject.AddComponent<Commands>();
                    commands.Log = log;
                    commands.CommandField = commandField;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = commandField;
                    playtest.Typed = ["look", "Take key", "north"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class Commands : MonoBehaviour
                    {
                        public MessageLog? Log;
                        public TMP_InputField? CommandField;

                        private bool _hasKey;

                        void Start()
                        {
                            if (Log == null || CommandField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its log and its command field.");
                                return;
                            }

                            CommandField.onSubmit.AddListener(Obey);
                            Log.Add("You are in the Old Cellar.");
                        }

                        private void Obey(string typed)
                        {
                            if (Log == null || CommandField == null)
                            {
                                return;
                            }

                            string command = typed.Trim().ToLowerInvariant();
                            Log.Add($"> {command}");
                            Log.Add(command switch
                            {
                                "look" => "Barrels, cobwebs, and a key on a hook.",
                                "take key" => TakeKey(),
                                "north" => _hasKey ? "You unlock the door and climb the stairs." : "The door north is locked.",
                                _ => "I don't understand that.",
                            });
                            CommandField.text = "";
                            CommandField.ActivateInputField();
                        }

                        private string TakeKey()
                        {
                            _hasKey = true;
                            return "You take the key.";
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.6.e7",
                Tier = ExerciseTier.Core,
                Title = "Ready for the next one",
                Prompt = """
                    After each command, the old one is left in the box. At the end of Obey, empty the box and make it ready again with ActivateInputField, so it prints:

                    ```text
                    You are in the Old Cellar.
                    [1] Type a command:

                    Barrels and cobwebs. Stairs lead north.
                    [1] Type a command:

                    You climb the stairs to the kitchen.
                    [1] Type a command:
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI response = AddChild<TextMeshProUGUI>(canvas.transform, "Response");
                    TMP_InputField commandField = AddChild<TMP_InputField>(canvas.transform, "Command Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(commandField.transform, "Placeholder");
                    placeholder.text = "Type a command";
                    commandField.placeholder = placeholder;
                    CommandBox box = canvas.gameObject.AddComponent<CommandBox>();
                    box.CommandField = commandField;
                    box.Response = response;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = commandField;
                    playtest.Typed = ["look", "north"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class CommandBox : MonoBehaviour
                    {
                        public TMP_InputField? CommandField;
                        public TextMeshProUGUI? Response;

                        void Start()
                        {
                            if (CommandField == null || Response == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its command field and its response.");
                                return;
                            }

                            CommandField.onSubmit.AddListener(Obey);
                            Response.text = "You are in the Old Cellar.";
                        }

                        private void Obey(string typed)
                        {
                            if (CommandField == null || Response == null)
                            {
                                return;
                            }

                            string command = typed.Trim().ToLowerInvariant();
                            Response.text = command switch
                            {
                                "look" => "Barrels and cobwebs. Stairs lead north.",
                                "north" => "You climb the stairs to the kitchen.",
                                _ => $"Nothing happens when you {command}.",
                            };
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "You are in the Old Cellar.\n[1] Type a command:\n\nBarrels and cobwebs. Stairs lead north.\n[1] Type a command:\n\nYou climb the stairs to the kitchen.\n[1] Type a command:",
                MustContain = ["CommandField.text = \"\";", "CommandField.ActivateInputField();"],
                Hint = "Two lines after the switch: one sets the field's text, the other puts Unity's cursor back in the box.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI response = AddChild<TextMeshProUGUI>(canvas.transform, "Response");
                    TMP_InputField commandField = AddChild<TMP_InputField>(canvas.transform, "Command Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(commandField.transform, "Placeholder");
                    placeholder.text = "Type a command";
                    commandField.placeholder = placeholder;
                    CommandBox box = canvas.gameObject.AddComponent<CommandBox>();
                    box.CommandField = commandField;
                    box.Response = response;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = commandField;
                    playtest.Typed = ["look", "north"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class CommandBox : MonoBehaviour
                    {
                        public TMP_InputField? CommandField;
                        public TextMeshProUGUI? Response;

                        void Start()
                        {
                            if (CommandField == null || Response == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its command field and its response.");
                                return;
                            }

                            CommandField.onSubmit.AddListener(Obey);
                            Response.text = "You are in the Old Cellar.";
                        }

                        private void Obey(string typed)
                        {
                            if (CommandField == null || Response == null)
                            {
                                return;
                            }

                            string command = typed.Trim().ToLowerInvariant();
                            Response.text = command switch
                            {
                                "look" => "Barrels and cobwebs. Stairs lead north.",
                                "north" => "You climb the stairs to the kitchen.",
                                _ => $"Nothing happens when you {command}.",
                            };
                            CommandField.text = "";
                            CommandField.ActivateInputField();
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A name that follows the rules",
                Prompt = """
                    Write a name entry with three rules. A script `NameEntry` links a text `Message` and an input field with the placeholder `Your name`, and shows `Who are you, traveller?` to begin with. It has a method `string? Problem(string heroName)` that gives back what's wrong with a trimmed name, or null if nothing is:

                    - fewer than 2 letters: `Too short: at least 2 letters.`
                    - more than 12: `Too long: 12 letters at most.`
                    - anything that isn't a letter: `Letters only, please.`

                    On submit, a name with a problem shows the problem, and stays in the box. A good name shows `Welcome to Emberfall, ` and the name and a full stop, puts the trimmed name back in the box, and makes the field no longer interactable. A typing playtest types `A`, `Ayla99`, then ` Ayla `:

                    ```text
                    Who are you, traveller?
                    [1] Your name:

                    Too short: at least 2 letters.
                    [1] Your name: A

                    Letters only, please.
                    [1] Your name: Ayla99

                    Welcome to Emberfall, Ayla.
                    [-] Your name: Ayla
                    ```
                    """,
                ExpectedOutput = "Who are you, traveller?\n[1] Your name:\n\nToo short: at least 2 letters.\n[1] Your name: A\n\nLetters only, please.\n[1] Your name: Ayla99\n\nWelcome to Emberfall, Ayla.\n[-] Your name: Ayla",
                MustContain = ["string? Problem(string heroName)", "char.IsLetter", ".Trim()", "NameField.interactable = false;", "public string[] Typed"],
                MustNotContain = ["Your name: A"],
                Hint = "Problem checks the rules in order and returns the first that's broken; `heroName.All(char.IsLetter)` is true when every character is a letter (lesson 3.8.6). Confirm calls it, and if the answer isn't null, shows it and returns.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    NameEntry entry = canvas.gameObject.AddComponent<NameEntry>();
                    entry.NameField = nameField;
                    entry.Message = message;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = nameField;
                    playtest.Typed = ["A", "Ayla99", " Ayla "];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class NameEntry : MonoBehaviour
                    {
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? Message;

                        void Start()
                        {
                            if (NameField == null || Message == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its name field and its message.");
                                return;
                            }

                            NameField.onSubmit.AddListener(Confirm);
                            Message.text = "Who are you, traveller?";
                        }

                        private void Confirm(string typed)
                        {
                            if (NameField == null || Message == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            string? problem = Problem(heroName);
                            if (problem != null)
                            {
                                Message.text = problem;
                                return;
                            }

                            Message.text = $"Welcome to Emberfall, {heroName}.";
                            NameField.text = heroName;
                            NameField.interactable = false;
                        }

                        private string? Problem(string heroName)
                        {
                            if (heroName.Length < 2)
                            {
                                return "Too short: at least 2 letters.";
                            }

                            if (heroName.Length > 12)
                            {
                                return "Too long: 12 letters at most.";
                            }

                            if (!heroName.All(char.IsLetter))
                            {
                                return "Letters only, please.";
                            }

                            return null;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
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
                Id = "5.9.6.pc1",
                Title = "Type a name in Unity",
                Steps = """
                    1. Open Practice. In Assets/Scenes, make a new scene called Input and open it.
                    2. Choose GameObject > UI (Canvas) > Input Field - TextMeshPro. In its Rect Transform, set Width to 400 and Height to 50. Open it, then Text Area, click Placeholder, and change its text from Enter text... to Your name.
                    3. Choose GameObject > UI (Canvas) > Text - TextMeshPro, rename it Message, and set its Pos Y to 80 and Width to 600.
                    4. Click EventSystem, and if its Inspector offers to replace a Standalone Input Module with the Input System UI Input Module, click the button.
                    5. Make a MonoBehaviour Script called NameEntry with the code below, and save it. Check the Console window has no red errors.
                    6. Choose GameObject > Create Empty, name it Name Entry, and add the NameEntry script. Drag InputField (TMP) onto its Name Field box, and Message onto its Message box. Save the scene.
                    7. Press Play. Click in the box, press Enter with nothing typed, then type `  Ayla ` with spaces round it and press Enter. Stop.

                    ```
                    using TMPro;
                    using UnityEngine;

                    public class NameEntry : MonoBehaviour
                    {
                        [SerializeField] private TMP_InputField _nameField;
                        [SerializeField] private TextMeshProUGUI _message;

                        void Start()
                        {
                            if (_nameField == null || _message == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its name field and its message.");
                                return;
                            }

                            _nameField.onSubmit.AddListener(Confirm);
                            _message.text = "Who are you, traveller?";
                        }

                        private void Confirm(string typed)
                        {
                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                _message.text = "A hero needs a name.";
                                return;
                            }

                            _message.text = $"Welcome to Emberfall, {heroName}.";
                            _nameField.text = "";
                        }
                    }
                    ```
                    """,
                Expected = """
                    The box shows Your name in grey until you type. Enter on an empty box shows `A hero needs a name.` Typing the name and pressing Enter shows `Welcome to Emberfall, Ayla.`, without the spaces, and empties the box, which shows Your name again.
                    """,
                Troubleshooting = """
                    - Typing does nothing: click inside the box first, so it has the focus, and check the scene has an EventSystem.
                    - Enter adds a new line instead of sending: the field's Line Type isn't Single Line. Set it to Single Line in the TextMeshPro - Input Field component.
                    - The red `Name Entry is missing a link.`: drag InputField (TMP), not its Text child, onto the Name Field box.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.9.6.d1",
                Prompt = """
                    This won't build: **CS1503**, saying Argument 1 can't be converted from 'method group' to UnityAction<string>. onSubmit hands its listeners the typed text. Fix it so it prints:

                    ```text
                    Who are you, traveller?
                    [1] Your name:

                    Welcome, Ayla.
                    [1] Your name:
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    NameEntry entry = canvas.gameObject.AddComponent<NameEntry>();
                    entry.NameField = nameField;
                    entry.Message = message;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = nameField;
                    playtest.Typed = ["Ayla"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class NameEntry : MonoBehaviour
                    {
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? Message;

                        void Start()
                        {
                            if (NameField == null || Message == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its name field and its message.");
                                return;
                            }

                            NameField.onSubmit.AddListener(Confirm);
                            Message.text = "Who are you, traveller?";
                        }

                        private void Confirm()
                        {
                            if (NameField == null || Message == null)
                            {
                                return;
                            }

                            Message.text = $"Welcome, {NameField.text}.";
                            NameField.text = "";
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Who are you, traveller?\n[1] Your name:\n\nWelcome, Ayla.\n[1] Your name:",
                Hint = "A listener of onSubmit must take a string. Give Confirm a parameter, and use it instead of reading the field.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    TMP_InputField nameField = AddChild<TMP_InputField>(canvas.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    NameEntry entry = canvas.gameObject.AddComponent<NameEntry>();
                    entry.NameField = nameField;
                    entry.Message = message;
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Field = nameField;
                    playtest.Typed = ["Ayla"];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class NameEntry : MonoBehaviour
                    {
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? Message;

                        void Start()
                        {
                            if (NameField == null || Message == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its name field and its message.");
                                return;
                            }

                            NameField.onSubmit.AddListener(Confirm);
                            Message.text = "Who are you, traveller?";
                        }

                        private void Confirm(string typed)
                        {
                            if (NameField == null || Message == null)
                            {
                                return;
                            }

                            Message.text = $"Welcome, {typed}.";
                            NameField.text = "";
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TMP_InputField? Field;
                        public string[] Typed = [];

                        IEnumerator Start()
                        {
                            if (Field == null)
                            {
                                yield break;
                            }

                            foreach (string words in Typed)
                            {
                                yield return null;
                                Field.text = words;
                                Field.onSubmit.Invoke(Field.text);
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which event of a TMP_InputField runs when the player presses Enter?",
                null,
                ["onSubmit", "onValueChanged", "onClick", "onEndEdit only"],
                0,
                "onSubmit runs on Enter. onEndEdit runs then too, and also when the player clicks away; onValueChanged runs at every change."),
            new QuizQuestion(
                "What must a method take to be a listener of onSubmit?",
                null,
                ["One string: the text that was submitted", "Nothing", "An int: the number of letters", "The TMP_InputField itself"],
                0,
                "onSubmit is a UnityEvent that hands over a string, so its listeners are UnityAction<string>."),
            new QuizQuestion(
                "How does a check type into an input field?",
                null,
                ["It sets field.text and calls field.onSubmit.Invoke(field.text)", "It calls field.Type(\"Ayla\")", "It can't: input fields can't be checked", "It sends key presses with Console.ReadKey"],
                0,
                "Nobody can type in a check, so the program fills the box and submits it, as Enter would."),
            new QuizQuestion(
                "What is a placeholder?",
                null,
                ["The grey hint an input field shows while it's empty, such as Your name", "The text the player typed", "A button beside the field", "The field's game object name"],
                0,
                "It tells the player what to type, and disappears once they start. Sharpen prints it as the field's label."),
            new QuizQuestion(
                "Why not run typed commands from onValueChanged?",
                null,
                ["In Unity it runs at every letter, so a command would be tried while it's half typed", "onValueChanged never runs in Unity", "It hands over an int", "It only runs on your phone"],
                0,
                "For a finished name or command, listen to onSubmit, which runs once, on Enter."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.6.c1", "What is an input field?", "A box on the screen the player types into, TMP_InputField in code, which hands over the text when they press Enter."),
            new RecapCard("5.9.6.c2", "How do you get the text a player submits?", "Add a listener to field.onSubmit that takes a string; it's handed the text when the player presses Enter."),
            new RecapCard("5.9.6.c3", "What are an input field's three events?", "onValueChanged, at every change; onSubmit, on Enter; onEndEdit, when editing ends, by Enter or clicking away."),
            new RecapCard("5.9.6.c4", "How do you get a box ready for the next command?", "Set field.text = \"\" to empty it, and in Unity call field.ActivateInputField() to put the cursor back in it."),
        ],
    };

    private static LessonContent MenusThatOpenAndClose() => new()
    {
        LessonId = "5.9.7",
        Concept = """
            A game has more screens than it can show at once: the title, the settings, a bag, a map. A **panel** is a UI game object that holds one screen or menu, so the whole thing can be shown or hidden with SetActive. Everything under a panel goes with it: switch the panel off, and its texts and buttons vanish (lesson 5.3.7).

            **Why you'd want it.** Settings opens the settings; Back goes back. The bag opens over the room, and closes again. And only one menu should be open at a time, so they never pile up on top of each other.

            Think of the painted backdrops in a theatre, hanging above the stage. For each scene, one is lowered and the last one is raised. The stage never shows two at once.

            **The smallest program:**

            ```
            using System.Collections;
            using Sharpen.Engine;
            using Sharpen.Engine.UI;
            using TMPro;

            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
            GameObject titlePanel = AddChild<Image>(canvas.transform, "Title Panel").gameObject;
            TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
            title.text = "Emberfall";
            title.fontSize = 72;
            Button settings = AddButton(titlePanel.transform, "Settings");

            GameObject settingsPanel = AddChild<Image>(canvas.transform, "Settings Panel").gameObject;
            TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(settingsPanel.transform, "Heading");
            heading.text = "Settings";
            heading.fontSize = 48;
            AddChild<TextMeshProUGUI>(settingsPanel.transform, "Text Size").text = "Text size: normal";
            Button back = AddButton(settingsPanel.transform, "Back");

            Menu menu = canvas.gameObject.AddComponent<Menu>();
            menu.Panels = [titlePanel, settingsPanel];
            menu.TitlePanel = titlePanel;
            menu.SettingsPanel = settingsPanel;
            menu.SettingsButton = settings;
            menu.BackButton = back;
            new GameObject("Playtest").AddComponent<Playtest>().Presses = [settings, back];
            Application.Run();

            public class Menu : MonoBehaviour
            {
                public GameObject[] Panels = [];
                public GameObject? TitlePanel;
                public GameObject? SettingsPanel;
                public Button? SettingsButton;
                public Button? BackButton;

                void Start()
                {
                    if (SettingsButton == null || BackButton == null)
                    {
                        Debug.LogError($"{name} is missing a link. Link both buttons.");
                        return;
                    }

                    SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                    BackButton.onClick.AddListener(() => Show(TitlePanel));
                    Show(TitlePanel);
                }

                private void Show(GameObject? open)
                {
                    foreach (GameObject panel in Panels)
                    {
                        panel.SetActive(panel == open);
                    }
                }
            }
            ```

            ```text
            == Emberfall ==
            [1] Settings

            -- Settings --
            Text size: normal
            [1] Back

            == Emberfall ==
            [1] Settings
            ```

            The helpers and the Playtest are the ones from lesson 5.9.3.

            **Piece by piece:**

            - `AddChild<Image>(canvas.transform, "Title Panel").gameObject` makes a panel: a game object under the canvas with an Image, the component that draws a picture or a coloured box, here the panel's background. Image is in `Sharpen.Engine.UI`, as it's in `UnityEngine.UI`. Everything for one screen goes under its panel.
            - `Panels` lists every panel the menu looks after; TitlePanel and SettingsPanel say which is which.
            - `Show` switches each panel on only if it's the one asked for: `panel.SetActive(panel == open)`. However many panels there are, exactly one stays open.
            - Each button's listener is a lambda that shows its panel. Start shows the title, so the game starts on one panel, whatever the scene had open.

            **On your phone.** An Image holding UI draws a box round it on the Run screen; printed, a panel is just what's in it. A panel that isn't active is neither drawn nor printed.

            **In Unity.** GameObject > UI (Canvas) > Panel makes a game object called Panel, with a see-through white Image, stretched to fill the canvas. Rename it, put the screen's UI under it, and switch off, in the Inspector, the panels that shouldn't show at the start.

            **The rules:**

            1. Give each screen or menu its own panel, with its UI under it.
            2. Show a panel with `SetActive(true)` and hide it with `SetActive(false)`: everything under it goes with it.
            3. Keep one list of the panels and one Show method, which switches on the panel you want and switches off the rest.
            4. Keep the script that switches them on something that's always active, such as the canvas.

            **Common mistakes:**

            - Showing a panel without hiding the one that was open. Both are drawn, one over the other.
            - Switching off the panel's Image with `enabled = false`. Only the background goes; the texts and buttons stay.
            - Putting a script with Update on a panel that gets hidden. An inactive game object's scripts don't run Update, so it stops with the panel.
            """,
        UnderTheHood = """
            **What hiding costs.** An inactive game object is left out of the frame altogether: Unity doesn't draw it, lay it out or run its scripts' Update. Showing it again means laying it out again, which is cheap for a menu opened now and then.

            **OnEnable and OnDisable.** A script on a panel gets OnEnable each time the panel is shown, and OnDisable each time it's hidden (lesson 5.4.5). So a panel can fill itself in as it opens, such as a bag listing what's in it right now.

            **Drawn in order.** Panels under one canvas are drawn in Hierarchy order, so one lower in the list is drawn over those above it. A dialog that must sit on top goes last, or on a canvas of its own with a higher Sort Order, the Inspector's name for a canvas's sortingOrder.

            **Another way.** Some games fade panels in and out instead, with a Canvas Group component, which has an alpha for how solid everything under it is, and settings to stop clicks while it's faded out. SetActive is the simplest, and what Emberfall uses.

            **On your phone.** Sharpen's Image has a color, as Unity's has. An Image that's clear, with an alpha of 0, draws no box round what it holds.
            """,
        Examples =
        [
            new WorkedExample(
                "The title and its settings",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                GameObject titlePanel = AddChild<Image>(canvas.transform, "Title Panel").gameObject;
                TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                title.text = "Emberfall";
                title.fontSize = 72;
                Button settings = AddButton(titlePanel.transform, "Settings");

                GameObject settingsPanel = AddChild<Image>(canvas.transform, "Settings Panel").gameObject;
                TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(settingsPanel.transform, "Heading");
                heading.text = "Settings";
                heading.fontSize = 48;
                AddChild<TextMeshProUGUI>(settingsPanel.transform, "Text Size").text = "Text size: normal";
                Button back = AddButton(settingsPanel.transform, "Back");

                Menu menu = canvas.gameObject.AddComponent<Menu>();
                menu.Panels = [titlePanel, settingsPanel];
                menu.TitlePanel = titlePanel;
                menu.SettingsPanel = settingsPanel;
                menu.SettingsButton = settings;
                menu.BackButton = back;
                new GameObject("Playtest").AddComponent<Playtest>().Presses = [settings, back];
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

                public class Menu : MonoBehaviour
                {
                    public GameObject[] Panels = [];
                    public GameObject? TitlePanel;
                    public GameObject? SettingsPanel;
                    public Button? SettingsButton;
                    public Button? BackButton;

                    void Start()
                    {
                        if (SettingsButton == null || BackButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link both buttons.");
                            return;
                        }

                        SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                        BackButton.onClick.AddListener(() => Show(TitlePanel));
                        Show(TitlePanel);
                    }

                    private void Show(GameObject? open)
                    {
                        foreach (GameObject panel in Panels)
                        {
                            panel.SetActive(panel == open);
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Presses = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Presses)
                        {
                            yield return null;
                            button.onClick.Invoke();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                == Emberfall ==
                [1] Settings

                -- Settings --
                Text size: normal
                [1] Back

                == Emberfall ==
                [1] Settings
                ```

                Both panels start active, as made. Menu's Start shows the title, which switches the settings off before the first frame is drawn. Settings swaps them; Back swaps them back. Each print shows one panel's UI, and the buttons are numbered from 1 each time, because only the open panel's buttons can be used.

                **Try this:** delete `Show(TitlePanel);` from Start. The first print shows both panels, one under the other, until a press sorts them out.
                """),
            new WorkedExample(
                "Tabs: the bag, the map and the journal",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                HorizontalLayoutGroup tabRow = AddChild<HorizontalLayoutGroup>(canvas.transform, "Tabs");
                Button bag = AddButton(tabRow.transform, "Bag");
                Button map = AddButton(tabRow.transform, "Map");
                Button journal = AddButton(tabRow.transform, "Journal");
                GameObject bagPanel = AddPanel("Bag Panel", "In the bag: a rope, 3 torches and 12 gold.");
                GameObject mapPanel = AddPanel("Map Panel", "Map: the Old Cellar lies under the inn.");
                GameObject journalPanel = AddPanel("Journal Panel", "Journal: find out what lies below the cellar.");

                Tabs tabs = canvas.gameObject.AddComponent<Tabs>();
                tabs.TabButtons = [bag, map, journal];
                tabs.Panels = [bagPanel, mapPanel, journalPanel];
                new GameObject("Playtest").AddComponent<Playtest>().Presses = [map, journal];
                Application.Run();

                GameObject AddPanel(string name, string words)
                {
                    GameObject panel = AddChild<Image>(canvas.transform, name).gameObject;
                    AddChild<TextMeshProUGUI>(panel.transform, "Words").text = words;
                    return panel;
                }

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

                public class Tabs : MonoBehaviour
                {
                    public Button[] TabButtons = [];
                    public GameObject[] Panels = [];

                    void Start()
                    {
                        for (int i = 0; i < TabButtons.Length && i < Panels.Length; i++)
                        {
                            GameObject panel = Panels[i];
                            TabButtons[i].onClick.AddListener(() => Show(panel));
                        }

                        if (Panels.Length > 0)
                        {
                            Show(Panels[0]);
                        }
                    }

                    private void Show(GameObject open)
                    {
                        for (int i = 0; i < Panels.Length; i++)
                        {
                            Panels[i].SetActive(Panels[i] == open);
                            if (i < TabButtons.Length)
                            {
                                TabButtons[i].interactable = Panels[i] != open;
                            }
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Presses = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Presses)
                        {
                            yield return null;
                            button.onClick.Invoke();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                [-] Bag  [1] Map  [2] Journal
                In the bag: a rope, 3 torches and 12 gold.

                [1] Bag  [-] Map  [2] Journal
                Map: the Old Cellar lies under the inn.

                [1] Bag  [2] Map  [-] Journal
                Journal: find out what lies below the cellar.
                ```

                The tab buttons are always shown; only the panels below them change. Tab i opens panel i. Inside the loop, `GameObject panel = Panels[i];` makes a new variable each time round, so each lambda captures its own panel (lesson 3.6.6). Show also greys out the open tab, so it's clear which one you're on. AddPanel is a third helper, local to this program, which makes a panel holding one text.

                **Try this:** write the listener as `() => Show(Panels[i])` instead. By the time a tab is clicked, the loop has finished and i is 3, so every click throws an IndexOutOfRangeException, which is logged, and nothing changes.
                """),
            new WorkedExample(
                "Are you sure?",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                GameObject titlePanel = AddChild<Image>(canvas.transform, "Title Panel").gameObject;
                TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                title.text = "Emberfall";
                title.fontSize = 72;
                Button quit = AddButton(titlePanel.transform, "Quit");
                GameObject confirmPanel = AddChild<Image>(canvas.transform, "Confirm Panel").gameObject;
                AddChild<TextMeshProUGUI>(confirmPanel.transform, "Question").text = "Leave Emberfall?";
                HorizontalLayoutGroup answers = AddChild<HorizontalLayoutGroup>(confirmPanel.transform, "Answers");
                Button yes = AddButton(answers.transform, "Yes");
                Button no = AddButton(answers.transform, "No");

                QuitMenu menu = canvas.gameObject.AddComponent<QuitMenu>();
                menu.Panels = [titlePanel, confirmPanel];
                menu.TitlePanel = titlePanel;
                menu.ConfirmPanel = confirmPanel;
                menu.QuitButton = quit;
                menu.YesButton = yes;
                menu.NoButton = no;
                new GameObject("Playtest").AddComponent<Playtest>().Presses = [quit, no, quit, yes];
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

                public class QuitMenu : MonoBehaviour
                {
                    public GameObject[] Panels = [];
                    public GameObject? TitlePanel;
                    public GameObject? ConfirmPanel;
                    public Button? QuitButton;
                    public Button? YesButton;
                    public Button? NoButton;

                    void Start()
                    {
                        if (QuitButton == null || YesButton == null || NoButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link all three buttons.");
                            return;
                        }

                        QuitButton.onClick.AddListener(() => Show(ConfirmPanel));
                        NoButton.onClick.AddListener(() => Show(TitlePanel));
                        YesButton.onClick.AddListener(Leave);
                        Show(TitlePanel);
                    }

                    private void Leave()
                    {
                        Debug.Log("Farewell.");
                        Application.Quit();
                    }

                    private void Show(GameObject? open)
                    {
                        foreach (GameObject panel in Panels)
                        {
                            panel.SetActive(panel == open);
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Presses = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Presses)
                        {
                            yield return null;
                            button.onClick.Invoke();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                == Emberfall ==
                [1] Quit

                Leave Emberfall?
                [1] Yes  [2] No

                == Emberfall ==
                [1] Quit

                Leave Emberfall?
                [1] Yes  [2] No
                Farewell.
                ```

                Quit doesn't quit at once: it opens a small panel that asks. No closes it again, so a slip of the finger costs nothing. Yes logs a farewell and calls Application.Quit, and the game ends at the end of that frame. The canvas didn't change in that frame, so it isn't printed again. In Unity's Editor, Application.Quit does nothing (lesson 5.4.3); in a built game it closes the window.

                **Try this:** have the playtest press only `[quit, yes]`. The question appears once, then the farewell.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                AddChild<TextMeshProUGUI>(canvas.transform, "Room").text = "The Old Cellar";
                GameObject bag = AddChild<Image>(canvas.transform, "Bag Panel").gameObject;
                AddChild<TextMeshProUGUI>(bag.transform, "Rope").text = "A rope";
                AddChild<TextMeshProUGUI>(bag.transform, "Torch").text = "A torch";
                bag.SetActive(false);
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "What does the canvas print?",
                ["The Old Cellar only", "The Old Cellar, A rope and A torch", "A rope and A torch only", "Nothing"],
                0,
                "The bag's texts are still active themselves, but their parent isn't, so they go with it."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                GameObject room = AddChild<Image>(canvas.transform, "Room Panel").gameObject;
                AddChild<TextMeshProUGUI>(room.transform, "Words").text = "You are in the Old Cellar.";
                GameObject map = AddChild<Image>(canvas.transform, "Map Panel").gameObject;
                AddChild<TextMeshProUGUI>(map.transform, "Words").text = "Map: the cellar lies under the inn.";
                map.SetActive(false);

                map.SetActive(true);
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "The map is opened. What does the canvas print?",
                ["Both lines: the room's, then the map's", "The map's line only", "The room's line only", "Nothing"],
                0,
                "Showing the map didn't hide the room, so both panels are open. That's what a Show method that switches the others off is for."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Image panel = AddChild<Image>(canvas.transform, "Journal Panel");
                AddChild<TextMeshProUGUI>(panel.transform, "Words").text = "Find the cellar key.";
                panel.enabled = false;
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "The panel's Image is switched off. What does the canvas print?",
                ["Find the cellar key.", "Nothing", "[-] Find the cellar key.", "Journal Panel"],
                0,
                "Disabling the Image only takes away the background. The text under it is still active, so it's still shown. To hide a panel, use SetActive(false) on its game object."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.9.7.e1",
                Tier = ExerciseTier.Core,
                Title = "The way back",
                Prompt = """
                    Credits opens the credits, but Back does nothing. In Start, add a listener to BackButton that shows the title panel again:

                    ```text
                    == Emberfall ==
                    [1] Credits

                    Written by you, on a phone.
                    [1] Back

                    == Emberfall ==
                    [1] Credits
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject titlePanel = AddChild<Image>(canvas.transform, "Title Panel").gameObject;
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    Button credits = AddButton(titlePanel.transform, "Credits");
                    GameObject creditsPanel = AddChild<Image>(canvas.transform, "Credits Panel").gameObject;
                    AddChild<TextMeshProUGUI>(creditsPanel.transform, "Words").text = "Written by you, on a phone.";
                    Button back = AddButton(creditsPanel.transform, "Back");

                    Menu menu = canvas.gameObject.AddComponent<Menu>();
                    menu.Panels = [titlePanel, creditsPanel];
                    menu.TitlePanel = titlePanel;
                    menu.CreditsPanel = creditsPanel;
                    menu.CreditsButton = credits;
                    menu.BackButton = back;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [credits, back];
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

                    public class Menu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? CreditsPanel;
                        public Button? CreditsButton;
                        public Button? BackButton;

                        void Start()
                        {
                            if (CreditsButton == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both buttons.");
                                return;
                            }

                            CreditsButton.onClick.AddListener(() => Show(CreditsPanel));
                            Show(TitlePanel);
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] Credits\n\nWritten by you, on a phone.\n[1] Back\n\n== Emberfall ==\n[1] Credits",
                MustContain = ["BackButton.onClick.AddListener(() => Show(TitlePanel));"],
                Hint = "The same shape as the Credits listener, with the other button and the other panel.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject titlePanel = AddChild<Image>(canvas.transform, "Title Panel").gameObject;
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    Button credits = AddButton(titlePanel.transform, "Credits");
                    GameObject creditsPanel = AddChild<Image>(canvas.transform, "Credits Panel").gameObject;
                    AddChild<TextMeshProUGUI>(creditsPanel.transform, "Words").text = "Written by you, on a phone.";
                    Button back = AddButton(creditsPanel.transform, "Back");

                    Menu menu = canvas.gameObject.AddComponent<Menu>();
                    menu.Panels = [titlePanel, creditsPanel];
                    menu.TitlePanel = titlePanel;
                    menu.CreditsPanel = creditsPanel;
                    menu.CreditsButton = credits;
                    menu.BackButton = back;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [credits, back];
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

                    public class Menu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? CreditsPanel;
                        public Button? CreditsButton;
                        public Button? BackButton;

                        void Start()
                        {
                            if (CreditsButton == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both buttons.");
                                return;
                            }

                            CreditsButton.onClick.AddListener(() => Show(CreditsPanel));
                            BackButton.onClick.AddListener(() => Show(TitlePanel));
                            Show(TitlePanel);
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A page of help",
                Prompt = """
                    Write a program with two panels on the canvas. `Title Panel` holds the title `Emberfall`, at font size 72, and a button `Help`; `Help Panel` holds the text `Click a button, or press its key.` and a button `Back`. A script `Menu`, on the canvas's game object, has the panels in `Panels`, links to each panel and button, and a `Show(GameObject? open)` that switches on only the panel it's given. Start wires the buttons and shows the title. A playtest presses Help, then Back:

                    ```text
                    == Emberfall ==
                    [1] Help

                    Click a button, or press its key.
                    [1] Back

                    == Emberfall ==
                    [1] Help
                    ```
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] Help\n\nClick a button, or press its key.\n[1] Back\n\n== Emberfall ==\n[1] Help",
                MustContain = ["AddChild<Image>(canvas.transform, \"Title Panel\")", "AddChild<Image>(canvas.transform, \"Help Panel\")", "public GameObject[] Panels", "panel.SetActive(panel == open);", "Show(TitlePanel);"],
                MustNotContain = ["[1] Help"],
                Hint = "The lesson's title and settings, with help in place of the settings.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject titlePanel = AddChild<Image>(canvas.transform, "Title Panel").gameObject;
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    Button help = AddButton(titlePanel.transform, "Help");
                    GameObject helpPanel = AddChild<Image>(canvas.transform, "Help Panel").gameObject;
                    AddChild<TextMeshProUGUI>(helpPanel.transform, "Words").text = "Click a button, or press its key.";
                    Button back = AddButton(helpPanel.transform, "Back");

                    Menu menu = canvas.gameObject.AddComponent<Menu>();
                    menu.Panels = [titlePanel, helpPanel];
                    menu.TitlePanel = titlePanel;
                    menu.HelpPanel = helpPanel;
                    menu.HelpButton = help;
                    menu.BackButton = back;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [help, back];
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

                    public class Menu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? HelpPanel;
                        public Button? HelpButton;
                        public Button? BackButton;

                        void Start()
                        {
                            if (HelpButton == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both buttons.");
                                return;
                            }

                            HelpButton.onClick.AddListener(() => Show(HelpPanel));
                            BackButton.onClick.AddListener(() => Show(TitlePanel));
                            Show(TitlePanel);
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Upstairs and down",
                Prompt = """
                    Write a program with two panels: `Common Room Panel`, holding `The common room is warm and loud.` and a button `Go upstairs`, and `Upstairs Panel`, holding `A quiet landing. Your room is the second door.` and a button `Go downstairs`. A script `Inn`, on the canvas's game object, switches between them with a Show method like the lesson's, starting in the common room. A playtest goes up, then down:

                    ```text
                    The common room is warm and loud.
                    [1] Go upstairs

                    A quiet landing. Your room is the second door.
                    [1] Go downstairs

                    The common room is warm and loud.
                    [1] Go upstairs
                    ```
                    """,
                ExpectedOutput = "The common room is warm and loud.\n[1] Go upstairs\n\nA quiet landing. Your room is the second door.\n[1] Go downstairs\n\nThe common room is warm and loud.\n[1] Go upstairs",
                MustContain = ["AddChild<Image>(", "public GameObject[] Panels", ".SetActive(panel == open);", "onClick.AddListener(() => Show("],
                MustNotContain = ["[1] Go"],
                Hint = "Two panels, two buttons, two lambdas. Start calls Show with the common room.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject commonRoom = AddChild<Image>(canvas.transform, "Common Room Panel").gameObject;
                    AddChild<TextMeshProUGUI>(commonRoom.transform, "Words").text = "The common room is warm and loud.";
                    Button up = AddButton(commonRoom.transform, "Go upstairs");
                    GameObject upstairs = AddChild<Image>(canvas.transform, "Upstairs Panel").gameObject;
                    AddChild<TextMeshProUGUI>(upstairs.transform, "Words").text = "A quiet landing. Your room is the second door.";
                    Button down = AddButton(upstairs.transform, "Go downstairs");

                    Inn inn = canvas.gameObject.AddComponent<Inn>();
                    inn.Panels = [commonRoom, upstairs];
                    inn.CommonRoom = commonRoom;
                    inn.Upstairs = upstairs;
                    inn.UpButton = up;
                    inn.DownButton = down;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [up, down];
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

                    public class Inn : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? CommonRoom;
                        public GameObject? Upstairs;
                        public Button? UpButton;
                        public Button? DownButton;

                        void Start()
                        {
                            if (UpButton == null || DownButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both buttons.");
                                return;
                            }

                            UpButton.onClick.AddListener(() => Show(Upstairs));
                            DownButton.onClick.AddListener(() => Show(CommonRoom));
                            Show(CommonRoom);
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.7.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: map and journal",
                Prompt = """
                    Without looking back, write a program with a row of two tab buttons, `Map` and `Journal`, and under the row two panels, `Map Panel` holding `Map: the road runs north to Ashford.` and `Journal Panel` holding `Journal: deliver the letter to Ashford.`. A script switches panels so only one is open, starting with the map. A playtest presses Journal:

                    ```text
                    [1] Map  [2] Journal
                    Map: the road runs north to Ashford.

                    [1] Map  [2] Journal
                    Journal: deliver the letter to Ashford.
                    ```
                    """,
                ExpectedOutput = "[1] Map  [2] Journal\nMap: the road runs north to Ashford.\n\n[1] Map  [2] Journal\nJournal: deliver the letter to Ashford.",
                MustContain = ["HorizontalLayoutGroup", "AddChild<Image>(", ".SetActive(", "onClick.AddListener("],
                MustNotContain = ["[1] Map"],
                Hint = "A row for the tabs, two panels under the canvas, and a script with the panels, its links, and one Show method.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    HorizontalLayoutGroup tabRow = AddChild<HorizontalLayoutGroup>(canvas.transform, "Tabs");
                    Button map = AddButton(tabRow.transform, "Map");
                    Button journal = AddButton(tabRow.transform, "Journal");
                    GameObject mapPanel = AddChild<Image>(canvas.transform, "Map Panel").gameObject;
                    AddChild<TextMeshProUGUI>(mapPanel.transform, "Words").text = "Map: the road runs north to Ashford.";
                    GameObject journalPanel = AddChild<Image>(canvas.transform, "Journal Panel").gameObject;
                    AddChild<TextMeshProUGUI>(journalPanel.transform, "Words").text = "Journal: deliver the letter to Ashford.";

                    Book book = canvas.gameObject.AddComponent<Book>();
                    book.Panels = [mapPanel, journalPanel];
                    book.MapPanel = mapPanel;
                    book.JournalPanel = journalPanel;
                    book.MapButton = map;
                    book.JournalButton = journal;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [journal];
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

                    public class Book : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? MapPanel;
                        public GameObject? JournalPanel;
                        public Button? MapButton;
                        public Button? JournalButton;

                        void Start()
                        {
                            if (MapButton == null || JournalButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both tab buttons.");
                                return;
                            }

                            MapButton.onClick.AddListener(() => Show(MapPanel));
                            JournalButton.onClick.AddListener(() => Show(JournalPanel));
                            Show(MapPanel);
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Are you sure you want to leave?",
                Prompt = """
                    The title has a Quit button and a panel asking `Leave Emberfall?` with Yes and No, but none of them do anything yet. In Start, wire Quit to show the question, No to show the title again, and Yes to a method `Leave` that logs `Farewell.` and calls `Application.Quit()`. The playtest presses Quit, No, Quit, Yes:

                    ```text
                    == Emberfall ==
                    [1] Quit

                    Leave Emberfall?
                    [1] Yes  [2] No

                    == Emberfall ==
                    [1] Quit

                    Leave Emberfall?
                    [1] Yes  [2] No
                    Farewell.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject titlePanel = AddChild<Image>(canvas.transform, "Title Panel").gameObject;
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    Button quit = AddButton(titlePanel.transform, "Quit");
                    GameObject confirmPanel = AddChild<Image>(canvas.transform, "Confirm Panel").gameObject;
                    AddChild<TextMeshProUGUI>(confirmPanel.transform, "Question").text = "Leave Emberfall?";
                    HorizontalLayoutGroup answers = AddChild<HorizontalLayoutGroup>(confirmPanel.transform, "Answers");
                    Button yes = AddButton(answers.transform, "Yes");
                    Button no = AddButton(answers.transform, "No");

                    QuitMenu menu = canvas.gameObject.AddComponent<QuitMenu>();
                    menu.Panels = [titlePanel, confirmPanel];
                    menu.TitlePanel = titlePanel;
                    menu.ConfirmPanel = confirmPanel;
                    menu.QuitButton = quit;
                    menu.YesButton = yes;
                    menu.NoButton = no;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [quit, no, quit, yes];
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

                    public class QuitMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? ConfirmPanel;
                        public Button? QuitButton;
                        public Button? YesButton;
                        public Button? NoButton;

                        void Start()
                        {
                            if (QuitButton == null || YesButton == null || NoButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link all three buttons.");
                                return;
                            }

                            Show(TitlePanel);
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] Quit\n\nLeave Emberfall?\n[1] Yes  [2] No\n\n== Emberfall ==\n[1] Quit\n\nLeave Emberfall?\n[1] Yes  [2] No\nFarewell.",
                MustContain = ["YesButton.onClick.AddListener(Leave);", "Application.Quit();", "Debug.Log(\"Farewell.\");", "() => Show(ConfirmPanel)", "() => Show(TitlePanel)"],
                Hint = "Three AddListener lines before `Show(TitlePanel);`, two with lambdas and one with the method's name, and a small Leave method.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject titlePanel = AddChild<Image>(canvas.transform, "Title Panel").gameObject;
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    Button quit = AddButton(titlePanel.transform, "Quit");
                    GameObject confirmPanel = AddChild<Image>(canvas.transform, "Confirm Panel").gameObject;
                    AddChild<TextMeshProUGUI>(confirmPanel.transform, "Question").text = "Leave Emberfall?";
                    HorizontalLayoutGroup answers = AddChild<HorizontalLayoutGroup>(confirmPanel.transform, "Answers");
                    Button yes = AddButton(answers.transform, "Yes");
                    Button no = AddButton(answers.transform, "No");

                    QuitMenu menu = canvas.gameObject.AddComponent<QuitMenu>();
                    menu.Panels = [titlePanel, confirmPanel];
                    menu.TitlePanel = titlePanel;
                    menu.ConfirmPanel = confirmPanel;
                    menu.QuitButton = quit;
                    menu.YesButton = yes;
                    menu.NoButton = no;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [quit, no, quit, yes];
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

                    public class QuitMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? ConfirmPanel;
                        public Button? QuitButton;
                        public Button? YesButton;
                        public Button? NoButton;

                        void Start()
                        {
                            if (QuitButton == null || YesButton == null || NoButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link all three buttons.");
                                return;
                            }

                            QuitButton.onClick.AddListener(() => Show(ConfirmPanel));
                            NoButton.onClick.AddListener(() => Show(TitlePanel));
                            YesButton.onClick.AddListener(Leave);
                            Show(TitlePanel);
                        }

                        private void Leave()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A setting that stays set",
                Prompt = """
                    Write a program with two panels. `Title Panel` holds the title `Emberfall`, at font size 72, and a button `Settings`; `Settings Panel` holds a button labelled `Text size: normal` and a button `Back`. A script `Menu` switches the panels, as in the lesson, and keeps a bool `_largeText`.

                    Pressing the text size button flips `_largeText` and sets the button's own label, linked as `SizeLabel`, to `Text size: large` or `Text size: normal`. The set-up lines link the label with `GetComponentInChildren<TextMeshProUGUI>()` on the button. The setting is kept when the panel closes and opens again. A playtest presses Settings, the size button, Back, then Settings:

                    ```text
                    == Emberfall ==
                    [1] Settings

                    [1] Text size: normal
                    [2] Back

                    [1] Text size: large
                    [2] Back

                    == Emberfall ==
                    [1] Settings

                    [1] Text size: large
                    [2] Back
                    ```
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] Settings\n\n[1] Text size: normal\n[2] Back\n\n[1] Text size: large\n[2] Back\n\n== Emberfall ==\n[1] Settings\n\n[1] Text size: large\n[2] Back",
                MustContain = ["_largeText = !_largeText;", "SizeLabel.text =", "GetComponentInChildren<TextMeshProUGUI>()", "public GameObject[] Panels"],
                MustNotContain = ["\"Text size: large\""],
                Hint = "A method `ToggleSize()` flips the bool and sets the label with `?:`, choosing between `large` and `normal` inside an interpolated string.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject titlePanel = AddChild<Image>(canvas.transform, "Title Panel").gameObject;
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    Button settings = AddButton(titlePanel.transform, "Settings");
                    GameObject settingsPanel = AddChild<Image>(canvas.transform, "Settings Panel").gameObject;
                    Button size = AddButton(settingsPanel.transform, "Text size: normal");
                    Button back = AddButton(settingsPanel.transform, "Back");

                    Menu menu = canvas.gameObject.AddComponent<Menu>();
                    menu.Panels = [titlePanel, settingsPanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.SettingsButton = settings;
                    menu.SizeButton = size;
                    menu.SizeLabel = size.GetComponentInChildren<TextMeshProUGUI>();
                    menu.BackButton = back;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [settings, size, back, settings];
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

                    public class Menu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public Button? SettingsButton;
                        public Button? SizeButton;
                        public TextMeshProUGUI? SizeLabel;
                        public Button? BackButton;

                        private bool _largeText;

                        void Start()
                        {
                            if (SettingsButton == null || SizeButton == null || SizeLabel == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three buttons and the size label.");
                                return;
                            }

                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            SizeButton.onClick.AddListener(ToggleSize);
                            BackButton.onClick.AddListener(() => Show(TitlePanel));
                            Show(TitlePanel);
                        }

                        private void ToggleSize()
                        {
                            _largeText = !_largeText;
                            if (SizeLabel != null)
                            {
                                SizeLabel.text = $"Text size: {(_largeText ? "large" : "normal")}";
                            }
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.7.e7",
                Tier = ExerciseTier.Core,
                Title = "Count each opening",
                Prompt = """
                    The journal page should count how many times it's been opened, but it counts in Start, which runs only once. Count in `OnEnable` instead, which runs every time the panel is shown, so it prints:

                    ```text
                    == The Old Cellar ==
                    [1] Journal

                    Times opened: 1
                    [1] Back

                    == The Old Cellar ==
                    [1] Journal

                    Times opened: 2
                    [1] Back
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject roomPanel = AddChild<Image>(canvas.transform, "Room Panel").gameObject;
                    TextMeshProUGUI room = AddChild<TextMeshProUGUI>(roomPanel.transform, "Room");
                    room.text = "The Old Cellar";
                    room.fontSize = 72;
                    Button journal = AddButton(roomPanel.transform, "Journal");
                    GameObject journalPanel = AddChild<Image>(canvas.transform, "Journal Panel").gameObject;
                    journalPanel.SetActive(false);
                    TextMeshProUGUI opened = AddChild<TextMeshProUGUI>(journalPanel.transform, "Opened");
                    Button back = AddButton(journalPanel.transform, "Back");
                    journalPanel.AddComponent<JournalPage>().OpenedText = opened;

                    Menu menu = canvas.gameObject.AddComponent<Menu>();
                    menu.Panels = [roomPanel, journalPanel];
                    menu.RoomPanel = roomPanel;
                    menu.JournalPanel = journalPanel;
                    menu.JournalButton = journal;
                    menu.BackButton = back;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [journal, back, journal];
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

                    public class JournalPage : MonoBehaviour
                    {
                        public TextMeshProUGUI? OpenedText;

                        private int _opened;

                        void Start()
                        {
                            _opened++;
                            if (OpenedText != null)
                            {
                                OpenedText.text = $"Times opened: {_opened}";
                            }
                        }
                    }

                    public class Menu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? RoomPanel;
                        public GameObject? JournalPanel;
                        public Button? JournalButton;
                        public Button? BackButton;

                        void Start()
                        {
                            if (JournalButton == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both buttons.");
                                return;
                            }

                            JournalButton.onClick.AddListener(() => Show(JournalPanel));
                            BackButton.onClick.AddListener(() => Show(RoomPanel));
                            Show(RoomPanel);
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== The Old Cellar ==\n[1] Journal\n\nTimes opened: 1\n[1] Back\n\n== The Old Cellar ==\n[1] Journal\n\nTimes opened: 2\n[1] Back",
                MustContain = ["void OnEnable()", "_opened++;"],
                Hint = "Rename JournalPage's Start to OnEnable. The panel is hidden before the script is added, as it would be saved in Unity, so OnEnable first runs when the panel is first shown.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject roomPanel = AddChild<Image>(canvas.transform, "Room Panel").gameObject;
                    TextMeshProUGUI room = AddChild<TextMeshProUGUI>(roomPanel.transform, "Room");
                    room.text = "The Old Cellar";
                    room.fontSize = 72;
                    Button journal = AddButton(roomPanel.transform, "Journal");
                    GameObject journalPanel = AddChild<Image>(canvas.transform, "Journal Panel").gameObject;
                    journalPanel.SetActive(false);
                    TextMeshProUGUI opened = AddChild<TextMeshProUGUI>(journalPanel.transform, "Opened");
                    Button back = AddButton(journalPanel.transform, "Back");
                    journalPanel.AddComponent<JournalPage>().OpenedText = opened;

                    Menu menu = canvas.gameObject.AddComponent<Menu>();
                    menu.Panels = [roomPanel, journalPanel];
                    menu.RoomPanel = roomPanel;
                    menu.JournalPanel = journalPanel;
                    menu.JournalButton = journal;
                    menu.BackButton = back;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [journal, back, journal];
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

                    public class JournalPage : MonoBehaviour
                    {
                        public TextMeshProUGUI? OpenedText;

                        private int _opened;

                        void OnEnable()
                        {
                            _opened++;
                            if (OpenedText != null)
                            {
                                OpenedText.text = $"Times opened: {_opened}";
                            }
                        }
                    }

                    public class Menu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? RoomPanel;
                        public GameObject? JournalPanel;
                        public Button? JournalButton;
                        public Button? BackButton;

                        void Start()
                        {
                            if (JournalButton == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both buttons.");
                                return;
                            }

                            JournalButton.onClick.AddListener(() => Show(JournalPanel));
                            BackButton.onClick.AddListener(() => Show(RoomPanel));
                            Show(RoomPanel);
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The Sleeping Fox",
                Prompt = """
                    Write the inn's menu, with three panels:

                    - `Main Panel`: the heading `The Sleeping Fox` at font size 48, a text for the gold, and buttons `Rent a room: 5 gold` and `Talk to the innkeeper`;
                    - `Talk Panel`: `The innkeeper leans in: wolves have been seen near the old mill.` and a button `Back`;
                    - `Room Panel`: `Ayla sleeps soundly. Her health is restored.` and a button `Back`.

                    A script `Inn`, on the canvas's game object, keeps Ayla's gold, starting at 7, and shows one panel at a time. Talk opens the talk panel; renting takes 5 gold and opens the room; each Back opens the main panel. A method `ShowGold()` writes `Gold: 7` and greys Rent out when Ayla has under 5. A playtest talks, goes back, rents, and goes back:

                    ```text
                    -- The Sleeping Fox --
                    Gold: 7
                    [1] Rent a room: 5 gold
                    [2] Talk to the innkeeper

                    The innkeeper leans in: wolves have been seen near the old mill.
                    [1] Back

                    -- The Sleeping Fox --
                    Gold: 7
                    [1] Rent a room: 5 gold
                    [2] Talk to the innkeeper

                    Ayla sleeps soundly. Her health is restored.
                    [1] Back

                    -- The Sleeping Fox --
                    Gold: 2
                    [-] Rent a room: 5 gold
                    [1] Talk to the innkeeper
                    ```
                    """,
                ExpectedOutput = "-- The Sleeping Fox --\nGold: 7\n[1] Rent a room: 5 gold\n[2] Talk to the innkeeper\n\nThe innkeeper leans in: wolves have been seen near the old mill.\n[1] Back\n\n-- The Sleeping Fox --\nGold: 7\n[1] Rent a room: 5 gold\n[2] Talk to the innkeeper\n\nAyla sleeps soundly. Her health is restored.\n[1] Back\n\n-- The Sleeping Fox --\nGold: 2\n[-] Rent a room: 5 gold\n[1] Talk to the innkeeper",
                MustContain = ["public GameObject[] Panels", "panel.SetActive(panel == open);", "RentButton.interactable = _gold >= 5;", "private void ShowGold()", "public Button[] Presses"],
                MustNotContain = ["Gold: 7", "Gold: 2"],
                Hint = "Rent takes the gold, calls ShowGold, and shows the room. Both Back buttons can share one listener method, `() => Show(MainPanel)`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject mainPanel = AddChild<Image>(canvas.transform, "Main Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(mainPanel.transform, "Heading");
                    heading.text = "The Sleeping Fox";
                    heading.fontSize = 48;
                    TextMeshProUGUI gold = AddChild<TextMeshProUGUI>(mainPanel.transform, "Gold");
                    Button rent = AddButton(mainPanel.transform, "Rent a room: 5 gold");
                    Button talk = AddButton(mainPanel.transform, "Talk to the innkeeper");
                    GameObject talkPanel = AddChild<Image>(canvas.transform, "Talk Panel").gameObject;
                    AddChild<TextMeshProUGUI>(talkPanel.transform, "Words").text = "The innkeeper leans in: wolves have been seen near the old mill.";
                    Button talkBack = AddButton(talkPanel.transform, "Back");
                    GameObject roomPanel = AddChild<Image>(canvas.transform, "Room Panel").gameObject;
                    AddChild<TextMeshProUGUI>(roomPanel.transform, "Words").text = "Ayla sleeps soundly. Her health is restored.";
                    Button roomBack = AddButton(roomPanel.transform, "Back");

                    Inn inn = canvas.gameObject.AddComponent<Inn>();
                    inn.Panels = [mainPanel, talkPanel, roomPanel];
                    inn.MainPanel = mainPanel;
                    inn.TalkPanel = talkPanel;
                    inn.RoomPanel = roomPanel;
                    inn.GoldText = gold;
                    inn.RentButton = rent;
                    inn.TalkButton = talk;
                    inn.BackButtons = [talkBack, roomBack];
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [talk, talkBack, rent, roomBack];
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

                    public class Inn : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? MainPanel;
                        public GameObject? TalkPanel;
                        public GameObject? RoomPanel;
                        public TextMeshProUGUI? GoldText;
                        public Button? RentButton;
                        public Button? TalkButton;
                        public Button[] BackButtons = [];

                        private int _gold = 7;

                        void Start()
                        {
                            if (GoldText == null || RentButton == null || TalkButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its gold text and its buttons.");
                                return;
                            }

                            RentButton.onClick.AddListener(Rent);
                            TalkButton.onClick.AddListener(() => Show(TalkPanel));
                            foreach (Button back in BackButtons)
                            {
                                back.onClick.AddListener(() => Show(MainPanel));
                            }

                            ShowGold();
                            Show(MainPanel);
                        }

                        private void Rent()
                        {
                            _gold -= 5;
                            ShowGold();
                            Show(RoomPanel);
                        }

                        private void ShowGold()
                        {
                            if (GoldText != null && RentButton != null)
                            {
                                GoldText.text = $"Gold: {_gold}";
                                RentButton.interactable = _gold >= 5;
                            }
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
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
                Id = "5.9.7.pc1",
                Title = "Two panels and a menu",
                Steps = """
                    1. Open Practice. In Assets/Scenes, make a new scene called Panels and open it.
                    2. Choose GameObject > UI (Canvas) > Panel, and rename it Title Panel. Right-click it and choose UI (Canvas) > Text - TextMeshPro, and make the text say Emberfall, with Font Size 72 and Width 600. Right-click it again and choose UI (Canvas) > Button - TextMeshPro; label the button Settings, and set its Pos Y to -100.
                    3. Choose GameObject > UI (Canvas) > Panel again, and rename it Settings Panel. In the same way, give it a text saying Text size: normal, with Width 600, and a button labelled Back, with Pos Y -100.
                    4. Make a MonoBehaviour Script called Menu with the code below, and save it. Check the Console window has no red errors.
                    5. Click Canvas and add the Menu script. Click the + under Panels twice, then drag Title Panel from the Hierarchy onto Element 0 and Settings Panel onto Element 1. Drag Title Panel onto the Title Panel box, Settings Panel onto Settings Panel, and the two buttons onto Settings Button and Back Button.
                    6. Click Settings Panel and clear the tick box beside its name at the top of the Inspector, so it starts hidden. Save the scene.
                    7. Press Play. Click Settings, then Back, a few times, watching the Game view and the Hierarchy. Stop.

                    ```
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class Menu : MonoBehaviour
                    {
                        [SerializeField] private GameObject[] _panels;
                        [SerializeField] private GameObject _titlePanel;
                        [SerializeField] private GameObject _settingsPanel;
                        [SerializeField] private Button _settingsButton;
                        [SerializeField] private Button _backButton;

                        void Start()
                        {
                            if (_settingsButton == null || _backButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both buttons.");
                                return;
                            }

                            _settingsButton.onClick.AddListener(() => Show(_settingsPanel));
                            _backButton.onClick.AddListener(() => Show(_titlePanel));
                            Show(_titlePanel);
                        }

                        private void Show(GameObject open)
                        {
                            foreach (GameObject panel in _panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The game starts on the title: Emberfall over a pale panel, with a Settings button. Settings swaps it for the settings panel, and Back swaps them back. In the Hierarchy, the hidden panel's name is greyed out, and its tick box is clear, while the other is shown. Menu's Panels list shows Element 0 and Element 1, the two panels.
                    """,
                Troubleshooting = """
                    - Both panels show at once: a panel is missing from the Panels list, so Show never switches it off. Add it.
                    - Clicking does nothing: the EventSystem is missing, or the buttons aren't linked. Check both; the Console window shows the red error if a button isn't.
                    - The Settings button is on the settings panel too: it was made under the wrong panel. Drag it onto Title Panel in the Hierarchy.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.9.7.d1",
                Prompt = """
                    After Map is pressed, the room and the map are both on screen, and after Back, the map is still there. Show only switches panels on. Fix it so only the panel asked for is open, and it prints:

                    ```text
                    You are in the Old Cellar.
                    [1] Map

                    Map: the cellar lies under the inn.
                    [1] Back

                    You are in the Old Cellar.
                    [1] Map
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject roomPanel = AddChild<Image>(canvas.transform, "Room Panel").gameObject;
                    AddChild<TextMeshProUGUI>(roomPanel.transform, "Words").text = "You are in the Old Cellar.";
                    Button map = AddButton(roomPanel.transform, "Map");
                    GameObject mapPanel = AddChild<Image>(canvas.transform, "Map Panel").gameObject;
                    AddChild<TextMeshProUGUI>(mapPanel.transform, "Words").text = "Map: the cellar lies under the inn.";
                    Button back = AddButton(mapPanel.transform, "Back");
                    mapPanel.SetActive(false);

                    Menu menu = canvas.gameObject.AddComponent<Menu>();
                    menu.Panels = [roomPanel, mapPanel];
                    menu.RoomPanel = roomPanel;
                    menu.MapPanel = mapPanel;
                    menu.MapButton = map;
                    menu.BackButton = back;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [map, back];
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

                    public class Menu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? RoomPanel;
                        public GameObject? MapPanel;
                        public Button? MapButton;
                        public Button? BackButton;

                        void Start()
                        {
                            if (MapButton == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both buttons.");
                                return;
                            }

                            MapButton.onClick.AddListener(() => Show(MapPanel));
                            BackButton.onClick.AddListener(() => Show(RoomPanel));
                            Show(RoomPanel);
                        }

                        private void Show(GameObject? open)
                        {
                            if (open != null)
                            {
                                open.SetActive(true);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "You are in the Old Cellar.\n[1] Map\n\nMap: the cellar lies under the inn.\n[1] Back\n\nYou are in the Old Cellar.\n[1] Map",
                Hint = "Show has a list of every panel. Go through it, and switch each one on or off depending on whether it's the one asked for.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject roomPanel = AddChild<Image>(canvas.transform, "Room Panel").gameObject;
                    AddChild<TextMeshProUGUI>(roomPanel.transform, "Words").text = "You are in the Old Cellar.";
                    Button map = AddButton(roomPanel.transform, "Map");
                    GameObject mapPanel = AddChild<Image>(canvas.transform, "Map Panel").gameObject;
                    AddChild<TextMeshProUGUI>(mapPanel.transform, "Words").text = "Map: the cellar lies under the inn.";
                    Button back = AddButton(mapPanel.transform, "Back");
                    mapPanel.SetActive(false);

                    Menu menu = canvas.gameObject.AddComponent<Menu>();
                    menu.Panels = [roomPanel, mapPanel];
                    menu.RoomPanel = roomPanel;
                    menu.MapPanel = mapPanel;
                    menu.MapButton = map;
                    menu.BackButton = back;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [map, back];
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

                    public class Menu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? RoomPanel;
                        public GameObject? MapPanel;
                        public Button? MapButton;
                        public Button? BackButton;

                        void Start()
                        {
                            if (MapButton == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both buttons.");
                                return;
                            }

                            MapButton.onClick.AddListener(() => Show(MapPanel));
                            BackButton.onClick.AddListener(() => Show(RoomPanel));
                            Show(RoomPanel);
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a panel?",
                null,
                ["A UI game object that holds one screen or menu, so it can all be shown or hidden with SetActive", "A component that stacks buttons", "A canvas with a Sort Order", "A kind of button"],
                0,
                "Everything for one screen goes under its panel, and goes with it when it's switched on or off."),
            new QuizQuestion(
                "How does a Show method keep exactly one panel open?",
                null,
                ["It goes through every panel and calls SetActive(panel == open)", "It calls SetActive(true) on the panel asked for", "It destroys the other panels", "It disables every Image"],
                0,
                "Each panel is switched on if it's the one asked for, and off otherwise."),
            new QuizQuestion(
                "A panel's Image is disabled with `enabled = false`. What's left on screen?",
                null,
                ["The panel's texts and buttons, without the background", "Nothing", "Only the background", "The whole panel, greyed out"],
                0,
                "Only the Image component is switched off. Hide the whole panel with SetActive(false) on its game object."),
            new QuizQuestion(
                "Why keep the menu script on the canvas rather than on a panel it hides?",
                null,
                ["A hidden panel's scripts don't run Update, so anything it does each frame would stop", "Scripts can't go on panels", "A panel can't hold links", "Unity deletes scripts on hidden panels"],
                0,
                "SetActive(false) stops the Update of every script under the panel. Something always active should do the switching."),
            new QuizQuestion(
                "Which method of a script on a panel runs every time the panel is shown?",
                null,
                ["OnEnable", "Start", "Awake", "Update, once"],
                0,
                "OnEnable runs each time it's switched on; Start and Awake run only the first time."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.7.c1", "What is a panel?", "A UI game object, usually with an Image as its background, that holds one screen or menu, so the whole thing is shown or hidden with SetActive."),
            new RecapCard("5.9.7.c2", "How do you keep one panel open at a time?", "Keep a list of every panel, and a Show method that calls panel.SetActive(panel == open) for each."),
            new RecapCard("5.9.7.c3", "How do you make a panel in Unity?", "GameObject > UI (Canvas) > Panel: a game object with an Image, stretched over the canvas. Put the screen's UI under it."),
            new RecapCard("5.9.7.c4", "What happens to scripts on a panel when it's hidden?", "Their Update stops and their coroutines stop; OnDisable runs. OnEnable runs again when it's shown."),
        ],
    };

    private static LessonContent KeyboardShortcutsWithTheInputSystem() => new()
    {
        LessonId = "5.9.8",
        Concept = """
            Players who play for hours keep their hands on the keyboard: I for the bag, M for the map, N to go north. A **keyboard shortcut** is a key that does what a button does, such as I for the inventory, so the player needn't reach for the mouse.

            Unity reads keys through the **Input System**: Unity's package for reading keyboards, mice and controllers, used in code through Keyboard.current and the like. A package is an add-on that Unity keeps in a project, with code of its own (lesson 5.10.4 is about them). New Unity 6 projects come with the Input System installed and switched on.

            **Why you'd want it.** Clicking is fine for a menu you open once. For the things a player does a thousand times, a key is quicker, and it keeps their eyes on the story.

            Think of a room with a light switch by the door and a lamp on the desk. Either one turns on the same light. A shortcut is the switch by the door: another way to do the same thing.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using Sharpen.Engine.InputSystem;

            new GameObject("Bag").AddComponent<Bag>();
            Application.Run();

            public class Bag : MonoBehaviour
            {
                private bool _open;

                void Update()
                {
                    Keyboard? keyboard = Keyboard.current;
                    if (keyboard == null)
                    {
                        return;
                    }

                    if (keyboard.iKey.wasPressedThisFrame)
                    {
                        _open = !_open;
                        Debug.Log(_open ? "Ayla opens her bag." : "Ayla closes her bag.");
                    }
                    else if (keyboard.escapeKey.wasPressedThisFrame)
                    {
                        Debug.Log("Ayla stops for the night.");
                        Application.Quit();
                    }
                    else if (Time.time >= 20f)
                    {
                        Debug.Log("Dawn comes, and Ayla moves on.");
                        Application.Quit();
                    }
                }
            }
            ```

            With the keys I, I and Escape, it logs:

            ```text
            Ayla opens her bag.
            Ayla closes her bag.
            Ayla stops for the night.
            ```

            **Piece by piece:**

            - `using Sharpen.Engine.InputSystem;` brings in Keyboard, as `using UnityEngine.InputSystem;` does in Unity.
            - `Keyboard.current` is the keyboard. In Unity it's null when there's no keyboard at all, so check before using it.
            - `keyboard.iKey` is the I key, and `wasPressedThisFrame` is true in the one frame the key goes down. Every key has a name like it: `mKey`, `escapeKey`, `digit1Key` for the 1 above the letters, `upArrowKey`.
            - `keyboard[Key.I]` is the same key, picked with the Key enum. It's handy when the key is kept in a field, so it can be changed.
            - Keys are read in Update, every frame, because a press lasts one frame: anywhere else, you'd miss it.
            - `Time.time >= 20f` ends the game after 20 seconds if nobody presses Escape, so a run with no keys at all, such as a check of this example, still ends.

            **A shortcut is a button.** A shortcut should do exactly what its button does, and only when the button could be clicked: when it's interactable, and its panel is open. The simplest way is for the shortcut to press the button: `if (button.interactable) button.onClick.Invoke();`. Then what the button does lives in one place.

            **Never the old Input class.** Older tutorials read keys with `Input.GetKeyDown(KeyCode.I)`. New projects switch that system off, and using it throws an InvalidOperationException that begins: You are trying to read Input using the UnityEngine.Input class. Use the Input System.

            **On your phone.** In a check, each Input line is one key press: a letter such as `i`, or a key's name such as `Escape` or `F1`. Sharpen hands over one key a frame, to the first script that asks about keys in that frame, so the first key arrives on frame 1, and the first print already shows what it did. A frame in which no script asks takes no key. A console reports keys as they go down, not as they're held, so Sharpen's keys have wasPressedThisFrame, and Unity's also have isPressed and wasReleasedThisFrame. A script with Update never runs out of things to do, so a check quits when it's done: here, with Escape.

            **The rules:**

            1. Read keys in Update, with `Keyboard.current`, from `UnityEngine.InputSystem`.
            2. Check that Keyboard.current isn't null.
            3. Use wasPressedThisFrame, so one press does one thing.
            4. A shortcut presses its button, and only when the button could be clicked.
            5. Never use the old Input class in a new project.

            **Common mistakes:**

            - Leaving out the using: **CS0246**, The type or namespace name 'Keyboard' could not be found.
            - Reading a key in Start. Start runs once, so it only sees a key pressed on the game's first frame.
            - A shortcut that skips the button's checks, so C continues a game when Continue is greyed out, or N walks north while the map is open.
            - In Unity, shortcuts that fire while the player types a name: typing Ivy into a box would open the bag. Ignore shortcuts while an input field is being typed in; TMP_InputField's isFocused says when it is.
            """,
        UnderTheHood = """
            **Devices and controls.** The Input System sees each keyboard, mouse and controller as a device made of controls: keys, buttons, sticks. Keyboard.current is the keyboard used most recently, and each key is a KeyControl. The system reads the devices once a frame, before Update, so every script that asks about a key in the same frame gets the same answer.

            **Pressed, held, released.** wasPressedThisFrame is true in the frame a key goes down; isPressed, in every frame it's held; wasReleasedThisFrame, in the frame it comes back up. A shortcut uses wasPressedThisFrame, so holding a key down doesn't fire it again and again.

            **Actions.** The Input System's bigger tool is the input action: a name, such as Open Bag, bound to keys, buttons and sticks, which players can change. New projects come with a set of actions already made. Reading Keyboard.current is the simplest way to start, and it's what this course uses until Emberfall needs keys the player can change.

            **The setting.** Edit > Project Settings > Player > Other Settings > Active Input Handling says which system a project reads keys with: Input Manager (Old), Input System Package (New), or Both.

            **On your phone.** Sharpen's Keyboard has the keys Unity's does, by the same names: the letters, the digits, the number pad, F1 to F12, the arrows, Space, Enter, Escape and more. Sharpen also keeps the old Input class, so old code still runs here, but new Unity projects refuse it.
            """,
        Examples =
        [
            new WorkedExample(
                "I for the bag",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.InputSystem;

                new GameObject("Bag").AddComponent<Bag>();
                Application.Run();

                public class Bag : MonoBehaviour
                {
                    private bool _open;

                    void Update()
                    {
                        Keyboard? keyboard = Keyboard.current;
                        if (keyboard == null)
                        {
                            return;
                        }

                        if (keyboard.iKey.wasPressedThisFrame)
                        {
                            _open = !_open;
                            Debug.Log(_open ? "Ayla opens her bag." : "Ayla closes her bag.");
                        }
                        else if (keyboard.escapeKey.wasPressedThisFrame)
                        {
                            Debug.Log("Ayla stops for the night.");
                            Application.Quit();
                        }
                        else if (Time.time >= 20f)
                        {
                            Debug.Log("Dawn comes, and Ayla moves on.");
                            Application.Quit();
                        }
                    }
                }
                """,
                """
                When you press Run, press I a few times, then Escape. With the keys I, I and Escape, it logs:

                ```text
                Ayla opens her bag.
                Ayla closes her bag.
                Ayla stops for the night.
                ```

                Each frame, Update asks about I, and then, if it wasn't I, about Escape. A key press is true for one frame only, so each press toggles the bag once. Escape ends the game: Update would otherwise run for ever. If no key comes at all, dawn ends it after 20 seconds of game time.

                **Try this:** press B instead of I. Nothing happens: no line asks about B.
                """),
            new WorkedExample(
                "R to rest",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.InputSystem;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Campfire campfire = canvas.gameObject.AddComponent<Campfire>();
                campfire.HealthText = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                campfire.RestButton = AddButton(canvas.transform, "Rest (R)");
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

                public class Campfire : MonoBehaviour
                {
                    public TextMeshProUGUI? HealthText;
                    public Button? RestButton;
                    public int MaxHealth = 30;

                    private int _health = 20;

                    void Start()
                    {
                        if (HealthText == null || RestButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its health text and its rest button.");
                            return;
                        }

                        RestButton.onClick.AddListener(Rest);
                        Show();
                    }

                    void Update()
                    {
                        Keyboard? keyboard = Keyboard.current;
                        if (keyboard == null || RestButton == null)
                        {
                            return;
                        }

                        if (keyboard.rKey.wasPressedThisFrame && RestButton.interactable)
                        {
                            RestButton.onClick.Invoke();
                        }
                        else if (keyboard.escapeKey.wasPressedThisFrame)
                        {
                            Debug.Log("Ayla breaks camp.");
                            Application.Quit();
                        }
                        else if (Time.time >= 20f)
                        {
                            Debug.Log("Dawn comes, and Ayla breaks camp.");
                            Application.Quit();
                        }
                    }

                    private void Rest()
                    {
                        _health = Mathf.Min(_health + 5, MaxHealth);
                        Show();
                    }

                    private void Show()
                    {
                        if (HealthText == null || RestButton == null)
                        {
                            return;
                        }

                        HealthText.text = $"Health: {_health}/{MaxHealth}";
                        RestButton.interactable = _health < MaxHealth;
                    }
                }
                """,
                """
                With the keys R, R, R and Escape, this prints:

                ```text
                Health: 25/30
                [1] Rest (R)

                Health: 30/30
                [-] Rest (R)
                Ayla breaks camp.
                ```

                The first R comes on frame 1, after Start, so the first print already shows Ayla rested once. The second fills her up and greys Rest out. The third R asks whether the button can be clicked, finds it can't, and does nothing, just as a click on a greyed-out button would. The button's label shows its key, so players can find it. With no keys at all, dawn ends the game after 20 seconds, as in the first example.

                **Try this:** take out `&& RestButton.interactable`. The third R still changes nothing, because Rest stops at MaxHealth, but in a game where the button guarded something more, such as gold, the shortcut would now get round it.
                """),
            new WorkedExample(
                "Number keys for a menu",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.InputSystem;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                title.text = "Emberfall";
                title.fontSize = 72;
                TitleMenu menu = canvas.gameObject.AddComponent<TitleMenu>();
                menu.Message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                menu.NewGameButton = AddButton(canvas.transform, "1. New game");
                menu.ContinueButton = AddButton(canvas.transform, "2. Continue");
                menu.QuitButton = AddButton(canvas.transform, "3. Quit");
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

                public class TitleMenu : MonoBehaviour
                {
                    public TextMeshProUGUI? Message;
                    public Button? NewGameButton;
                    public Button? ContinueButton;
                    public Button? QuitButton;

                    void Start()
                    {
                        if (Message == null || NewGameButton == null || ContinueButton == null || QuitButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its message and its three buttons.");
                            return;
                        }

                        NewGameButton.onClick.AddListener(() => Message.text = "A new tale begins.");
                        QuitButton.onClick.AddListener(Leave);
                        ContinueButton.interactable = false;
                    }

                    void Update()
                    {
                        Keyboard? keyboard = Keyboard.current;
                        if (keyboard == null)
                        {
                            return;
                        }

                        if (keyboard.digit1Key.wasPressedThisFrame)
                        {
                            Press(NewGameButton);
                        }
                        else if (keyboard.digit2Key.wasPressedThisFrame)
                        {
                            Press(ContinueButton);
                        }
                        else if (keyboard.digit3Key.wasPressedThisFrame)
                        {
                            Press(QuitButton);
                        }
                        else if (Time.time >= 20f)
                        {
                            Press(QuitButton);
                        }
                    }

                    private static void Press(Button? button)
                    {
                        if (button != null && button.interactable)
                        {
                            button.onClick.Invoke();
                        }
                    }

                    private void Leave()
                    {
                        Debug.Log("Farewell.");
                        Application.Quit();
                    }
                }
                """,
                """
                With the keys 2, 1 and 3, this prints:

                ```text
                == Emberfall ==
                [1] 1. New game
                [-] 2. Continue
                [2] 3. Quit

                == Emberfall ==
                A new tale begins.
                [1] 1. New game
                [-] 2. Continue
                [2] 3. Quit
                Farewell.
                ```

                Press is a small helper that does what a click would: nothing if the button can't be used, and every listener if it can. So 2 does nothing while Continue is greyed out, 1 starts a new tale, and 3 quits. The labels show each button's key, and after 20 seconds with no key, the menu quits by itself. Sharpen's own numbers, in square brackets, are only for picking buttons on the phone; Unity doesn't show them.

                **Try this:** in Start, set Continue's interactable to true and give it a listener of its own. Now the 2 does something too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.InputSystem;

                new GameObject("Lantern").AddComponent<Lantern>();
                Application.Run();

                public class Lantern : MonoBehaviour
                {
                    private bool _lit;

                    void Update()
                    {
                        Keyboard? keyboard = Keyboard.current;
                        if (keyboard == null)
                        {
                            return;
                        }

                        if (keyboard.lKey.wasPressedThisFrame)
                        {
                            _lit = !_lit;
                            Debug.Log(_lit ? "Lit." : "Dark.");
                        }
                        else if (keyboard.escapeKey.wasPressedThisFrame)
                        {
                            Application.Quit();
                        }
                    }
                }
                """,
                "The keys are L, X, L and Escape. What is logged?",
                ["Lit., then Dark.", "Lit., Dark., then Lit.", "Lit. only", "Lit., then Lit."],
                0,
                "X is read on its frame like any key, but no line asks about X, so it does nothing. Each L toggles the lantern once."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.InputSystem;

                new GameObject("Map").AddComponent<Map>();
                Application.Run();

                public class Map : MonoBehaviour
                {
                    void Start()
                    {
                        Keyboard? keyboard = Keyboard.current;
                        if (keyboard != null && keyboard.mKey.wasPressedThisFrame)
                        {
                            Debug.Log("Ayla unfolds the map.");
                        }
                    }
                }
                """,
                "The player presses M on the game's third frame. What is logged?",
                ["Nothing: Start ran on frame 1, and never looks again", "Ayla unfolds the map.", "Ayla unfolds the map., three times", "It throws an exception"],
                0,
                "A press is true only in its own frame. Keys must be read in Update, which runs every frame."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.InputSystem;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Button continueButton = AddChild<Button>(canvas.transform, "Continue");
                continueButton.interactable = false;
                continueButton.onClick.AddListener(() => Debug.Log("Ayla's tale goes on."));
                canvas.gameObject.AddComponent<Shortcuts>().ContinueButton = continueButton;
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                public class Shortcuts : MonoBehaviour
                {
                    public Button? ContinueButton;

                    void Update()
                    {
                        Keyboard? keyboard = Keyboard.current;
                        if (keyboard == null || ContinueButton == null)
                        {
                            return;
                        }

                        if (keyboard.cKey.wasPressedThisFrame)
                        {
                            ContinueButton.onClick.Invoke();
                        }
                        else if (keyboard.escapeKey.wasPressedThisFrame)
                        {
                            Application.Quit();
                        }
                    }
                }
                """,
                "The keys are C and Escape. What is logged?",
                ["Ayla's tale goes on.: the shortcut skips the greyed-out check", "Nothing: the button isn't interactable", "An error", "Ayla's tale goes on., twice"],
                0,
                "Invoke doesn't check interactable, so this shortcut does what a click couldn't. A shortcut should check `ContinueButton.interactable` first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.9.8.e1",
                Tier = ExerciseTier.Core,
                Title = "M for the map",
                Prompt = """
                    The bag opens with I. Add M, between the I and the Escape checks, to unfold and fold Ayla's map, with a bool `_mapOpen`, logging `Ayla unfolds the map.` and `Ayla folds the map away.`. The keys are I, M, M and Escape:

                    ```text
                    Ayla opens her bag.
                    Ayla unfolds the map.
                    Ayla folds the map away.
                    Ayla stops for the night.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    new GameObject("Pack").AddComponent<Pack>();
                    Application.Run();

                    public class Pack : MonoBehaviour
                    {
                        private bool _bagOpen;

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.iKey.wasPressedThisFrame)
                            {
                                _bagOpen = !_bagOpen;
                                Debug.Log(_bagOpen ? "Ayla opens her bag." : "Ayla closes her bag.");
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("Ayla stops for the night.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla opens her bag.\nAyla unfolds the map.\nAyla folds the map away.\nAyla stops for the night.",
                Input = ["i", "m", "m", "Escape"],
                MustContain = ["keyboard.mKey.wasPressedThisFrame", "_mapOpen = !_mapOpen;"],
                Hint = "An `else if` for M, shaped like the one for I.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    new GameObject("Pack").AddComponent<Pack>();
                    Application.Run();

                    public class Pack : MonoBehaviour
                    {
                        private bool _bagOpen;
                        private bool _mapOpen;

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.iKey.wasPressedThisFrame)
                            {
                                _bagOpen = !_bagOpen;
                                Debug.Log(_bagOpen ? "Ayla opens her bag." : "Ayla closes her bag.");
                            }
                            else if (keyboard.mKey.wasPressedThisFrame)
                            {
                                _mapOpen = !_mapOpen;
                                Debug.Log(_mapOpen ? "Ayla unfolds the map." : "Ayla folds the map away.");
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("Ayla stops for the night.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.8.e2",
                Tier = ExerciseTier.Core,
                Title = "The night watch",
                Prompt = """
                    Write a program with a game object called `Watchman` holding a script `Watchman`. Each frame, its Update reads the keyboard: L lights or puts out the lantern, logging `The lantern is lit.` or `The lantern is dark.`, and Escape logs `The night watch ends.` and quits. The keys are L, L, L and Escape:

                    ```text
                    The lantern is lit.
                    The lantern is dark.
                    The lantern is lit.
                    The night watch ends.
                    ```
                    """,
                ExpectedOutput = "The lantern is lit.\nThe lantern is dark.\nThe lantern is lit.\nThe night watch ends.",
                Input = ["l", "l", "l", "Escape"],
                MustContain = ["using Sharpen.Engine.InputSystem;", "Keyboard.current", "lKey.wasPressedThisFrame", "escapeKey.wasPressedThisFrame", "Application.Quit();", "void Update()"],
                MustNotContain = ["Input.GetKeyDown"],
                Hint = "The bag from the lesson, with a lantern: a bool field, an if for L that flips it and logs, and an else if for Escape.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    new GameObject("Watchman").AddComponent<Watchman>();
                    Application.Run();

                    public class Watchman : MonoBehaviour
                    {
                        private bool _lit;

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.lKey.wasPressedThisFrame)
                            {
                                _lit = !_lit;
                                Debug.Log(_lit ? "The lantern is lit." : "The lantern is dark.");
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("The night watch ends.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Walking with W",
                Prompt = """
                    Write a program whose canvas holds a text called `Steps`, shown by a script `Walker` on the canvas's game object. Start shows `Steps walked: 0`. In Update, W adds a step and shows it, and Escape logs `Ayla rests her feet.` and quits. The keys are W, W, W and Escape; the first W comes on frame 1, so the first print already shows a step:

                    ```text
                    Steps walked: 1

                    Steps walked: 2

                    Steps walked: 3
                    Ayla rests her feet.
                    ```
                    """,
                ExpectedOutput = "Steps walked: 1\n\nSteps walked: 2\n\nSteps walked: 3\nAyla rests her feet.",
                Input = ["w", "w", "w", "Escape"],
                MustContain = ["wKey.wasPressedThisFrame", "escapeKey.wasPressedThisFrame", "Application.Quit();", "TextMeshProUGUI"],
                MustNotContain = ["Steps walked: 1", "Steps walked: 2"],
                Hint = "Keep the steps in a field, show them in one Show method, and call it in Start and after each W.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Walker walker = canvas.gameObject.AddComponent<Walker>();
                    walker.StepsText = AddChild<TextMeshProUGUI>(canvas.transform, "Steps");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Walker : MonoBehaviour
                    {
                        public TextMeshProUGUI? StepsText;

                        private int _steps;

                        void Start()
                        {
                            Show();
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.wKey.wasPressedThisFrame)
                            {
                                _steps++;
                                Show();
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("Ayla rests her feet.");
                                Application.Quit();
                            }
                        }

                        private void Show()
                        {
                            if (StepsText != null)
                            {
                                StepsText.text = $"Steps walked: {_steps}";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.8.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the map panel",
                Prompt = """
                    Without looking back, write a program whose canvas holds a text `You are in the Old Cellar.` and a panel, `Map Panel`, holding `Map: the cellar lies under the inn.`, hidden to begin with. A script `MapKey` on the canvas links the panel; in Update, M shows or hides it, and Escape logs `You leave the cellar.` and quits. The keys are M, M and Escape:

                    ```text
                    You are in the Old Cellar.
                    Map: the cellar lies under the inn.

                    You are in the Old Cellar.
                    You leave the cellar.
                    ```
                    """,
                ExpectedOutput = "You are in the Old Cellar.\nMap: the cellar lies under the inn.\n\nYou are in the Old Cellar.\nYou leave the cellar.",
                Input = ["m", "m", "Escape"],
                MustContain = ["mKey.wasPressedThisFrame", ".SetActive(!", "activeSelf", "AddChild<Image>(", "Application.Quit();"],
                MustNotContain = ["Input.GetKeyDown"],
                Hint = "M flips the panel with `MapPanel.SetActive(!MapPanel.activeSelf);` (lesson 5.3.7). The script goes on the canvas, which is always active, not on the panel it hides.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    AddChild<TextMeshProUGUI>(canvas.transform, "Room").text = "You are in the Old Cellar.";
                    GameObject mapPanel = AddChild<Image>(canvas.transform, "Map Panel").gameObject;
                    AddChild<TextMeshProUGUI>(mapPanel.transform, "Words").text = "Map: the cellar lies under the inn.";
                    mapPanel.SetActive(false);
                    canvas.gameObject.AddComponent<MapKey>().MapPanel = mapPanel;
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class MapKey : MonoBehaviour
                    {
                        public GameObject? MapPanel;

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null || MapPanel == null)
                            {
                                return;
                            }

                            if (keyboard.mKey.wasPressedThisFrame)
                            {
                                MapPanel.SetActive(!MapPanel.activeSelf);
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("You leave the cellar.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Keys at the stall",
                Prompt = """
                    The stall's buttons work, but the keys 1 and 2 on its labels don't. Add a helper `private static void Press(Button? button)`, which invokes the button's onClick only if it's interactable, and make Update press the potion's button on 1 and the torch's on 2, before the Escape check. A key for a button Ayla can't afford does nothing. The keys are 1, 1, 2 and Escape:

                    ```text
                    Gold: 2
                    [-] 1. Potion, 4 gold
                    [1] 2. Torch, 2 gold

                    Gold: 0
                    [-] 1. Potion, 4 gold
                    [-] 2. Torch, 2 gold
                    Ayla leaves the stall.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Stall stall = canvas.gameObject.AddComponent<Stall>();
                    stall.GoldText = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    stall.PotionButton = AddButton(canvas.transform, "1. Potion, 4 gold");
                    stall.TorchButton = AddButton(canvas.transform, "2. Torch, 2 gold");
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

                    public class Stall : MonoBehaviour
                    {
                        public TextMeshProUGUI? GoldText;
                        public Button? PotionButton;
                        public Button? TorchButton;

                        private int _gold = 6;

                        void Start()
                        {
                            if (GoldText == null || PotionButton == null || TorchButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its gold text and both buttons.");
                                return;
                            }

                            PotionButton.onClick.AddListener(() => Buy(4));
                            TorchButton.onClick.AddListener(() => Buy(2));
                            Show();
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("Ayla leaves the stall.");
                                Application.Quit();
                            }
                        }

                        private void Buy(int price)
                        {
                            _gold -= price;
                            Show();
                        }

                        private void Show()
                        {
                            if (GoldText == null || PotionButton == null || TorchButton == null)
                            {
                                return;
                            }

                            GoldText.text = $"Gold: {_gold}";
                            PotionButton.interactable = _gold >= 4;
                            TorchButton.interactable = _gold >= 2;
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 2\n[-] 1. Potion, 4 gold\n[1] 2. Torch, 2 gold\n\nGold: 0\n[-] 1. Potion, 4 gold\n[-] 2. Torch, 2 gold\nAyla leaves the stall.",
                Input = ["1", "1", "2", "Escape"],
                MustContain = ["private static void Press(Button? button)", "button.interactable", "digit1Key.wasPressedThisFrame", "digit2Key.wasPressedThisFrame", "Press(PotionButton);", "Press(TorchButton);"],
                Hint = "In Update, an if for digit 1, an else if for digit 2, then the Escape check as another else if. Press does the interactable check, so Buy never runs when Ayla can't afford it.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Stall stall = canvas.gameObject.AddComponent<Stall>();
                    stall.GoldText = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    stall.PotionButton = AddButton(canvas.transform, "1. Potion, 4 gold");
                    stall.TorchButton = AddButton(canvas.transform, "2. Torch, 2 gold");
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

                    public class Stall : MonoBehaviour
                    {
                        public TextMeshProUGUI? GoldText;
                        public Button? PotionButton;
                        public Button? TorchButton;

                        private int _gold = 6;

                        void Start()
                        {
                            if (GoldText == null || PotionButton == null || TorchButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its gold text and both buttons.");
                                return;
                            }

                            PotionButton.onClick.AddListener(() => Buy(4));
                            TorchButton.onClick.AddListener(() => Buy(2));
                            Show();
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.digit1Key.wasPressedThisFrame)
                            {
                                Press(PotionButton);
                            }
                            else if (keyboard.digit2Key.wasPressedThisFrame)
                            {
                                Press(TorchButton);
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("Ayla leaves the stall.");
                                Application.Quit();
                            }
                        }

                        private static void Press(Button? button)
                        {
                            if (button != null && button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                        }

                        private void Buy(int price)
                        {
                            _gold -= price;
                            Show();
                        }

                        private void Show()
                        {
                            if (GoldText == null || PotionButton == null || TorchButton == null)
                            {
                                return;
                            }

                            GoldText.text = $"Gold: {_gold}";
                            PotionButton.interactable = _gold >= 4;
                            TorchButton.interactable = _gold >= 2;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Walking the cellar",
                Prompt = """
                    Write a program whose canvas holds a heading, `Room`, at font size 48, and a text, `Message`. A script `Explorer` keeps the room Ayla is in, starting in `Old Cellar`. In Update, N, E, S and W choose a direction, `north`, `east`, `south` or `west`, and Escape logs `You stop exploring.` and quits.

                    A method `string? Next(string room, string direction)` uses a switch expression on the tuple `(room, direction)` to find where an exit leads: north from the Old Cellar to the Kitchen, south from the Kitchen to the Old Cellar, east from the Kitchen to the Yard, and nowhere otherwise (null). Going somewhere shows `You go north.`; going nowhere, `You can't go west.`. The keys are N, W, E and Escape:

                    ```text
                    -- Kitchen --
                    You go north.

                    -- Kitchen --
                    You can't go west.

                    -- Yard --
                    You go east.
                    You stop exploring.
                    ```
                    """,
                ExpectedOutput = "-- Kitchen --\nYou go north.\n\n-- Kitchen --\nYou can't go west.\n\n-- Yard --\nYou go east.\nYou stop exploring.",
                Input = ["n", "w", "e", "Escape"],
                MustContain = ["string? Next(string room, string direction)", "(room, direction) switch", "nKey.wasPressedThisFrame", "wKey.wasPressedThisFrame", "Application.Quit();"],
                MustNotContain = ["-- Kitchen", "You go north"],
                Hint = "In Update, work out a `string? direction` from the four keys with if and else if. If it isn't null, call Next; if that gives back a room, move there and say so, otherwise say you can't. The switch's arms look like `(\"Old Cellar\", \"north\") => \"Kitchen\",` with `_ => null` last.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI room = AddChild<TextMeshProUGUI>(canvas.transform, "Room");
                    room.fontSize = 48;
                    Explorer explorer = canvas.gameObject.AddComponent<Explorer>();
                    explorer.RoomText = room;
                    explorer.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    public class Explorer : MonoBehaviour
                    {
                        public TextMeshProUGUI? RoomText;
                        public TextMeshProUGUI? MessageText;

                        private string _room = "Old Cellar";

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null || RoomText == null || MessageText == null)
                            {
                                return;
                            }

                            string? direction = null;
                            if (keyboard.nKey.wasPressedThisFrame)
                            {
                                direction = "north";
                            }
                            else if (keyboard.eKey.wasPressedThisFrame)
                            {
                                direction = "east";
                            }
                            else if (keyboard.sKey.wasPressedThisFrame)
                            {
                                direction = "south";
                            }
                            else if (keyboard.wKey.wasPressedThisFrame)
                            {
                                direction = "west";
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("You stop exploring.");
                                Application.Quit();
                            }

                            if (direction == null)
                            {
                                return;
                            }

                            string? next = Next(_room, direction);
                            if (next == null)
                            {
                                MessageText.text = $"You can't go {direction}.";
                            }
                            else
                            {
                                _room = next;
                                MessageText.text = $"You go {direction}.";
                            }

                            RoomText.text = _room;
                        }

                        private static string? Next(string room, string direction) => (room, direction) switch
                        {
                            ("Old Cellar", "north") => "Kitchen",
                            ("Kitchen", "south") => "Old Cellar",
                            ("Kitchen", "east") => "Yard",
                            _ => null,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.8.e7",
                Tier = ExerciseTier.Core,
                Title = "A key the player could change",
                Prompt = """
                    The help key is fixed to H. Give the script a field `public Key HelpKey = Key.H;` and read it with `keyboard[HelpKey]`, so the key can be changed. The set-up lines change it to F1, and the keys are F1 and Escape:

                    ```text
                    Help: press N, E, S or W to walk.
                    The guide closes his book.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    Guide guide = new GameObject("Guide").AddComponent<Guide>();
                    Application.Run();

                    public class Guide : MonoBehaviour
                    {
                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.hKey.wasPressedThisFrame)
                            {
                                Debug.Log("Help: press N, E, S or W to walk.");
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("The guide closes his book.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Help: press N, E, S or W to walk.\nThe guide closes his book.",
                Input = ["F1", "Escape"],
                MustContain = ["public Key HelpKey = Key.H;", "keyboard[HelpKey].wasPressedThisFrame", "guide.HelpKey = Key.F1;"],
                Hint = "Two changes in the script, the field and the if, and one set-up line before Application.Run.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    Guide guide = new GameObject("Guide").AddComponent<Guide>();
                    guide.HelpKey = Key.F1;
                    Application.Run();

                    public class Guide : MonoBehaviour
                    {
                        public Key HelpKey = Key.H;

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard[HelpKey].wasPressedThisFrame)
                            {
                                Debug.Log("Help: press N, E, S or W to walk.");
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("The guide closes his book.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A fight by keys",
                Prompt = """
                    Take the fight with buttons from lesson 5.9.3, and give it keys. The canvas holds texts `Hero`, `Foe` and `Message`, and buttons labelled `A. Attack` and `H. Heal`. A script `Fight` keeps Ayla on 20 of 30 health and the rat on 12 of 12, with the message `A cellar rat bares its teeth.`

                    - Attack takes 5 from the rat, never below 0: `Ayla hits the rat for 5.`; Heal gives Ayla 6, never above 30: `Ayla drinks a potion: 6 health.`
                    - Then, if the rat has health, it bites for 3 and the message gains ` The rat bites for 3.`; if not, it gains ` The rat lies still.`
                    - Show sets both buttons' interactable to whether the rat still has health.
                    - In Update, A and H press their buttons through a `Press(Button? button)` helper that checks interactable, and Escape logs `Ayla leaves the cellar.` and quits.

                    The keys are A, H, A, A, A and Escape: the last A finds Attack greyed out, and does nothing.

                    ```text
                    Ayla: 17/30
                    Cellar Rat: 7/12
                    Ayla hits the rat for 5. The rat bites for 3.
                    [1] A. Attack
                    [2] H. Heal

                    Ayla: 20/30
                    Cellar Rat: 7/12
                    Ayla drinks a potion: 6 health. The rat bites for 3.
                    [1] A. Attack
                    [2] H. Heal

                    Ayla: 17/30
                    Cellar Rat: 2/12
                    Ayla hits the rat for 5. The rat bites for 3.
                    [1] A. Attack
                    [2] H. Heal

                    Ayla: 17/30
                    Cellar Rat: 0/12
                    Ayla hits the rat for 5. The rat lies still.
                    [-] A. Attack
                    [-] H. Heal
                    Ayla leaves the cellar.
                    ```
                    """,
                ExpectedOutput = "Ayla: 17/30\nCellar Rat: 7/12\nAyla hits the rat for 5. The rat bites for 3.\n[1] A. Attack\n[2] H. Heal\n\nAyla: 20/30\nCellar Rat: 7/12\nAyla drinks a potion: 6 health. The rat bites for 3.\n[1] A. Attack\n[2] H. Heal\n\nAyla: 17/30\nCellar Rat: 2/12\nAyla hits the rat for 5. The rat bites for 3.\n[1] A. Attack\n[2] H. Heal\n\nAyla: 17/30\nCellar Rat: 0/12\nAyla hits the rat for 5. The rat lies still.\n[-] A. Attack\n[-] H. Heal\nAyla leaves the cellar.",
                Input = ["a", "h", "a", "a", "a", "Escape"],
                MustContain = ["aKey.wasPressedThisFrame", "hKey.wasPressedThisFrame", "Press(AttackButton);", "Press(HealButton);", "button.interactable", "Application.Quit();"],
                MustNotContain = ["17/30", "7/12"],
                Hint = "The buttons and listeners are as before. Update only decides which button to press; Press makes sure a greyed-out button stays greyed out for the keyboard too.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Fight fight = canvas.gameObject.AddComponent<Fight>();
                    fight.HeroText = AddChild<TextMeshProUGUI>(canvas.transform, "Hero");
                    fight.FoeText = AddChild<TextMeshProUGUI>(canvas.transform, "Foe");
                    fight.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    fight.AttackButton = AddButton(canvas.transform, "A. Attack");
                    fight.HealButton = AddButton(canvas.transform, "H. Heal");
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

                    public class Fight : MonoBehaviour
                    {
                        public TextMeshProUGUI? HeroText;
                        public TextMeshProUGUI? FoeText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? HealButton;
                        public int MaxHealth = 30;
                        public int RatMaxHealth = 12;

                        private int _health = 20;
                        private int _ratHealth = 12;
                        private string _message = "A cellar rat bares its teeth.";

                        void Start()
                        {
                            if (HeroText == null || FoeText == null || MessageText == null || AttackButton == null || HealButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            HealButton.onClick.AddListener(Heal);
                            Show();
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.aKey.wasPressedThisFrame)
                            {
                                Press(AttackButton);
                            }
                            else if (keyboard.hKey.wasPressedThisFrame)
                            {
                                Press(HealButton);
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("Ayla leaves the cellar.");
                                Application.Quit();
                            }
                        }

                        private static void Press(Button? button)
                        {
                            if (button != null && button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                        }

                        private void Attack()
                        {
                            _ratHealth = Mathf.Max(_ratHealth - 5, 0);
                            _message = "Ayla hits the rat for 5.";
                            FoeTurn();
                        }

                        private void Heal()
                        {
                            _health = Mathf.Min(_health + 6, MaxHealth);
                            _message = "Ayla drinks a potion: 6 health.";
                            FoeTurn();
                        }

                        private void FoeTurn()
                        {
                            if (_ratHealth > 0)
                            {
                                _health -= 3;
                                _message += " The rat bites for 3.";
                            }
                            else
                            {
                                _message += " The rat lies still.";
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (HeroText == null || FoeText == null || MessageText == null || AttackButton == null || HealButton == null)
                            {
                                return;
                            }

                            HeroText.text = $"Ayla: {_health}/{MaxHealth}";
                            FoeText.text = $"Cellar Rat: {_ratHealth}/{RatMaxHealth}";
                            MessageText.text = _message;
                            AttackButton.interactable = _ratHealth > 0;
                            HealButton.interactable = _ratHealth > 0;
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.9.8.pc1",
                Title = "R to rest, in Unity",
                Steps = """
                    1. Open Practice. Choose Edit > Project Settings, click Player, open Other Settings, and find Active Input Handling under Configuration. Note what it says, and close the window without changing it.
                    2. Open the Buttons scene from lesson 5.9.3. Replace Campfire's code with the code below, and save it. Check the Console window has no red errors.
                    3. Click Rest Button's Text (TMP) and change its text to Rest (R). Save the scene.
                    4. Press Play. Click once inside the Game view, so it has the keyboard, then press R three times, watching the health. Stop.

                    ```
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.InputSystem;
                    using UnityEngine.UI;

                    public class Campfire : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _healthText;
                        [SerializeField] private Button _restButton;
                        [SerializeField] private int _maxHealth = 30;

                        private int _health = 20;

                        void Start()
                        {
                            if (_healthText == null || _restButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its health text and its rest button.");
                                return;
                            }

                            _restButton.onClick.AddListener(Rest);
                            Show();
                        }

                        void Update()
                        {
                            Keyboard keyboard = Keyboard.current;
                            if (keyboard == null || _restButton == null)
                            {
                                return;
                            }

                            if (keyboard.rKey.wasPressedThisFrame && _restButton.interactable)
                            {
                                _restButton.onClick.Invoke();
                            }
                        }

                        private void Rest()
                        {
                            _health = Mathf.Min(_health + 5, _maxHealth);
                            Show();
                        }

                        private void Show()
                        {
                            _healthText.text = $"Health: {_health}/{_maxHealth}";
                            _restButton.interactable = _health < _maxHealth;
                        }
                    }
                    ```
                    """,
                Expected = """
                    Active Input Handling says Input System Package (New), or Both in a project that was upgraded. In Play mode, each R does what a click on Rest does: 25/30, then 30/30, when Rest greys out and the third R does nothing. Clicking Rest still works too.
                    """,
                Troubleshooting = """
                    - R does nothing: the Game view doesn't have the keyboard. Click inside it once, then press R.
                    - `The type or namespace name 'InputSystem' does not exist`: the Input System package isn't installed. Choose Window > Package Manager, find Input System in the Unity Registry, and install it.
                    - An InvalidOperationException about the UnityEngine.Input class: some script reads keys with Input.GetKeyDown. Change it to Keyboard.current.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.9.8.d1",
                Prompt = """
                    Continue is greyed out, because there's no saved tale, but pressing C continues anyway. The shortcut calls ContinueGame itself, skipping the check a click makes. Fix it so C does nothing while Continue can't be clicked. The keys are C and Escape:

                    ```text
                    == Emberfall ==
                    [1] N. New game
                    [-] C. Continue
                    Farewell.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    TitleMenu menu = canvas.gameObject.AddComponent<TitleMenu>();
                    menu.Message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    menu.NewGameButton = AddButton(canvas.transform, "N. New game");
                    menu.ContinueButton = AddButton(canvas.transform, "C. Continue");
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

                    public class TitleMenu : MonoBehaviour
                    {
                        public TextMeshProUGUI? Message;
                        public Button? NewGameButton;
                        public Button? ContinueButton;

                        void Start()
                        {
                            if (Message == null || NewGameButton == null || ContinueButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its message and both buttons.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Message.text = "A new tale begins.");
                            ContinueButton.onClick.AddListener(ContinueGame);
                            ContinueButton.interactable = false;
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null || NewGameButton == null || ContinueButton == null)
                            {
                                return;
                            }

                            if (keyboard.nKey.wasPressedThisFrame && NewGameButton.interactable)
                            {
                                NewGameButton.onClick.Invoke();
                            }
                            else if (keyboard.cKey.wasPressedThisFrame)
                            {
                                ContinueGame();
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("Farewell.");
                                Application.Quit();
                            }
                        }

                        private void ContinueGame()
                        {
                            if (Message != null)
                            {
                                Message.text = "Your tale goes on.";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] N. New game\n[-] C. Continue\nFarewell.",
                Input = ["c", "Escape"],
                Hint = "Make the C shortcut do what N's does: check the button can be clicked, then press it, rather than calling the method itself.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(canvas.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    TitleMenu menu = canvas.gameObject.AddComponent<TitleMenu>();
                    menu.Message = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    menu.NewGameButton = AddButton(canvas.transform, "N. New game");
                    menu.ContinueButton = AddButton(canvas.transform, "C. Continue");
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

                    public class TitleMenu : MonoBehaviour
                    {
                        public TextMeshProUGUI? Message;
                        public Button? NewGameButton;
                        public Button? ContinueButton;

                        void Start()
                        {
                            if (Message == null || NewGameButton == null || ContinueButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its message and both buttons.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Message.text = "A new tale begins.");
                            ContinueButton.onClick.AddListener(ContinueGame);
                            ContinueButton.interactable = false;
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null || NewGameButton == null || ContinueButton == null)
                            {
                                return;
                            }

                            if (keyboard.nKey.wasPressedThisFrame && NewGameButton.interactable)
                            {
                                NewGameButton.onClick.Invoke();
                            }
                            else if (keyboard.cKey.wasPressedThisFrame && ContinueButton.interactable)
                            {
                                ContinueButton.onClick.Invoke();
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Debug.Log("Farewell.");
                                Application.Quit();
                            }
                        }

                        private void ContinueGame()
                        {
                            if (Message != null)
                            {
                                Message.text = "Your tale goes on.";
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How does a Unity script ask whether the player pressed I in this frame?",
                null,
                ["Keyboard.current.iKey.wasPressedThisFrame, with using UnityEngine.InputSystem;", "Input.GetKeyDown(KeyCode.I)", "Console.ReadKey()", "Keyboard.I.pressed"],
                0,
                "The Input System's Keyboard.current. The old Input class throws in new projects."),
            new QuizQuestion(
                "Why are keys read in Update?",
                null,
                ["A press lasts one frame, and Update runs every frame, so it doesn't miss one", "Keys can only be read once per game", "Start can't use the Input System", "Update runs before the keys are pressed"],
                0,
                "wasPressedThisFrame is true only in the frame the key went down."),
            new QuizQuestion(
                "A shortcut for Continue presses the button, but Continue is greyed out. What should happen?",
                null,
                ["Nothing: a shortcut should only do what a click could", "The game continues anyway", "An error is logged", "The button turns interactable"],
                0,
                "Check `button.interactable` before pressing, so the keyboard can't get round what the screen says."),
            new QuizQuestion(
                "What is Keyboard.current in Unity when no keyboard is plugged in?",
                null,
                ["null, so scripts check it before using it", "A keyboard with no keys", "It throws an exception", "The last keyboard used, still"],
                0,
                "Unity's documentation says it's null if there's no keyboard."),
            new QuizQuestion(
                "In a new Unity project, what happens if a script calls Input.GetKeyDown?",
                null,
                ["It throws an InvalidOperationException, because the old Input class is switched off", "It works the same as the Input System", "It always returns false", "The script won't compile"],
                0,
                "New projects read input with the Input System package. Use Keyboard.current instead."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.8.c1", "What is the Input System?", "Unity's package for reading keyboards, mice and controllers, used through Keyboard.current and the like, with using UnityEngine.InputSystem;."),
            new RecapCard("5.9.8.c2", "How do you read a key press?", "In Update: Keyboard.current.iKey.wasPressedThisFrame, after checking Keyboard.current isn't null."),
            new RecapCard("5.9.8.c3", "What should a keyboard shortcut do?", "Exactly what its button does, and only when the button could be clicked: check interactable, then press it."),
            new RecapCard("5.9.8.c4", "On your phone, how do keys reach a check?", "Each Input line is one key, such as i or Escape, handed over one a frame to the first script that asks about keys."),
        ],
    };

    private static LessonContent ScreensThatFitAnyWindow() => new()
    {
        LessonId = "5.9.9",
        Concept = """
            On your phone, Sharpen lays the screen out and fits it to whatever window it has. Unity leaves that to you. Emberfall is a PC game, and PC windows come in every size: a laptop, a wide monitor, a window dragged smaller. A screen that looks right in one should look right in all of them, and two things see to it.

            An **anchor** is where a UI element is pinned in the area it sits in, such as its top-left corner, so it stays put when the window changes size. Every Rect Transform has anchors. A health readout anchored to the top-left corner stays in that corner however wide the window gets; anchored to the middle, Unity's usual choice, it drifts away from the corner as the window grows. Anchors can also be spread apart, so an element stretches: a log anchored to the left and right edges grows with the window's width.

            The **Canvas Scaler** is a component on a canvas that scales the UI with the window, so it looks the same on a small screen and a big one. Set its UI Scale Mode to Scale With Screen Size and give it a Reference Resolution, the size you design for, such as 1920 by 1080. In a window half that size, everything is drawn at half the size, so it all still fits. Match says whether to follow the window's width, its height or a mix of the two; 0.5 is a fair middle.

            **Why you'd want it.** Without anchors, a status strip that's tidy in the Editor floats in the middle of a big monitor, or falls off the edge of a small window. Without a scaler, text that's easy to read on a laptop is tiny on a large screen.

            Think of a poster on a wall, held by drawing pins. Pin its top-left corner, and it stays at the top left, however big the wall. An anchor is a pin. The Canvas Scaler is a photocopier that enlarges or shrinks the whole page to suit the wall.

            **The pivot.** A Rect Transform also has a **pivot**: the point its position, rotation and resizing are measured from, shown in the Scene view as a small blue circle. An element anchored to the top-right corner usually has its pivot there too, so it grows inwards, away from the edge.

            **The anchor presets.** At the top left of a Rect Transform is a small square showing its anchors. Click it for a grid of presets: the corners, the edges, the middle, and stretches along each edge. Holding Shift while you click sets the pivot to match, and holding Alt moves the element to the anchor as well.

            **The C# side.** All of this is set in the Editor; code rarely touches it. A canvas made with Unity's menu has three components: Canvas, Canvas Scaler and Graphic Raycaster, which lesson 5.9.3 mentioned. On your phone, the same canvas looks like this:

            ```
            using Sharpen.Engine;
            using Sharpen.Engine.UI;
            using TMPro;

            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
            canvas.gameObject.AddComponent<CanvasScaler>();
            canvas.gameObject.AddComponent<GraphicRaycaster>();
            TextMeshProUGUI title = new GameObject("Title").AddComponent<TextMeshProUGUI>();
            title.transform.SetParent(canvas.transform);
            title.text = "Emberfall";
            title.fontSize = 72;
            Application.Run();
            ```

            ```text
            == Emberfall ==
            ```

            Sharpen fits every canvas to the screen itself, and has no Rect Transform, so its CanvasScaler and GraphicRaycaster have no settings: they're there so Unity's code runs as it is. The rest of this lesson happens at your PC.

            **The rules:**

            1. Anchor each element to the part of the window it belongs to: a corner, an edge or the middle.
            2. Stretch what should grow with the window, such as the log, by spreading its anchors.
            3. Give each canvas a Canvas Scaler set to Scale With Screen Size, with a Reference Resolution of 1920 by 1080 and Match at 0.5.
            4. Look at every screen in at least two window shapes before you call it done.

            **Common mistakes:**

            - Leaving everything anchored to the middle. It looks right only at the size you built it.
            - Leaving the Canvas Scaler on Constant Pixel Size. The UI keeps the same size in pixels, so it's huge in a small window and tiny in a big one.
            - Dragging an element into place without anchoring it. It's in the right place for that one window size.
            """,
        UnderTheHood = """
            **Anchors are fractions.** Each anchor is stored as two numbers from 0 to 1: how far across and how far up its parent it sits. 0, 0 is the bottom-left corner, 1, 1 the top-right, and 0.5, 0.5 the middle. When an element's anchors meet at one point, its Rect Transform shows Pos X, Pos Y, Width and Height, measured from that point. When they're apart, it shows Left, Right, Top and Bottom instead: how far each edge sits inside its anchors.

            **How the scaler scales.** With Scale With Screen Size, Unity works out a scale from the window and the Reference Resolution. At Match 0, it follows the width: a window 960 wide is half of 1920, so the UI is drawn at half size. At Match 1, it follows the height, and in between, a mix of the two. Every piece of UI is drawn at that scale, text and all.

            **Layout groups and anchors.** A layout group sets its children's Rect Transforms itself (lesson 5.9.4), so a child's anchors don't matter: anchor the group, and its children go with it.

            **Several canvases.** A game can have several canvases, such as one for the screen and one for a dialog over it. Sort Order decides which is drawn on top: a higher number is drawn later, over the others. Each canvas has its own Canvas Scaler.

            **On your phone.** Sharpen draws every active canvas as one page that fits the screen, lowest sortingOrder first, and leaves sizes and places to the screen. That's why nothing on your phone needs anchoring.
            """,
        Words =
        [
            new GlossaryWord("pivot", "The point a UI element's position, rotation and resizing are measured from, shown in the Scene view as a small blue circle."),
        ],
        Examples =
        [
            new WorkedExample(
                "The canvas Unity's menu makes",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                canvas.gameObject.AddComponent<CanvasScaler>();
                canvas.gameObject.AddComponent<GraphicRaycaster>();
                TextMeshProUGUI title = new GameObject("Title").AddComponent<TextMeshProUGUI>();
                title.transform.SetParent(canvas.transform);
                title.text = "Emberfall";
                title.fontSize = 72;
                Debug.Log($"The canvas has a scaler: {canvas.GetComponent<CanvasScaler>() != null}");
                Application.Run();
                """,
                """
                This prints:

                ```text
                The canvas has a scaler: True
                == Emberfall ==
                ```

                The three components are the ones GameObject > UI (Canvas) > Canvas puts on a canvas in Unity: the Canvas that draws, the Canvas Scaler that sizes it to the window, and the Graphic Raycaster that finds what's under the pointer. On your phone, the scaler and raycaster change nothing; in Unity, their settings in the Inspector decide how the screen fits the window.

                **Try this:** take out the two AddComponent lines for the scaler and raycaster. The title prints just the same, and the log line says False.
                """),
            new WorkedExample(
                "A canvas on top",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas dialog = new GameObject("Dialog Canvas").AddComponent<Canvas>();
                dialog.sortingOrder = 1;
                dialog.gameObject.AddComponent<CanvasScaler>();
                AddChild<TextMeshProUGUI>(dialog.transform, "Question").text = "A stranger asks your name.";

                Canvas screen = new GameObject("Screen Canvas").AddComponent<Canvas>();
                screen.gameObject.AddComponent<CanvasScaler>();
                HorizontalLayoutGroup status = AddChild<HorizontalLayoutGroup>(screen.transform, "Status");
                AddChild<TextMeshProUGUI>(status.transform, "Health").text = "Health 30/30";
                AddChild<TextMeshProUGUI>(status.transform, "Zone").text = "The Old Cellar";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                """
                This prints:

                ```text
                Health 30/30  The Old Cellar
                A stranger asks your name.
                ```

                The dialog canvas was made first, but its sortingOrder is 1, so it's drawn after the screen's canvas, which keeps the usual 0. In Unity, that puts the dialog on top of the screen. Each canvas has a scaler of its own, so both fit the window. In Unity, the status strip's group would be anchored to the top edge, stretched across it, so it runs along the top in any window.

                **Try this:** set the dialog's sortingOrder to -1. Now it's printed first, and in Unity it would be drawn underneath the screen.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                canvas.gameObject.AddComponent<CanvasScaler>();
                TextMeshProUGUI zone = new GameObject("Zone").AddComponent<TextMeshProUGUI>();
                zone.transform.SetParent(canvas.transform);
                zone.text = "The Old Cellar";
                zone.fontSize = 48;
                Application.Run();
                """,
                "On your phone, what does the canvas print?",
                ["-- The Old Cellar --", "The Old Cellar, scaled to fit", "Nothing: a CanvasScaler needs a Reference Resolution", "== The Old Cellar =="],
                0,
                "Sharpen's CanvasScaler has no settings and changes nothing: the screen is fitted by Sharpen. In Unity, the scaler's settings would size the text to the window."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using TMPro;

                Canvas hud = new GameObject("HUD").AddComponent<Canvas>();
                hud.sortingOrder = 2;
                AddChild<TextMeshProUGUI>(hud.transform, "Gold").text = "Gold 12";
                Canvas world = new GameObject("World").AddComponent<Canvas>();
                AddChild<TextMeshProUGUI>(world.transform, "Scene").text = "Rain falls on the road.";
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "Which line is printed first?",
                ["Rain falls on the road.: World's sortingOrder, 0, is lower", "Gold 12: HUD was made first", "Gold 12: a higher sortingOrder comes first", "They're printed on one line"],
                0,
                "Canvases are drawn lowest sortingOrder first, so the one with the higher number ends up on top."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.9.9.pc1",
                Title = "Pin the status to the corners",
                Steps = """
                    1. Open Practice. In Assets/Scenes, make a new scene called Anchors and open it.
                    2. Choose GameObject > UI (Canvas) > Text - TextMeshPro, rename it Health, and make it say Health 30/30. Make a second one, Zone, saying The Old Cellar, and in its Alignment, choose right-aligned text.
                    3. Click Health. In its Rect Transform, click the anchor presets square at the top left. Hold Shift and Alt, and click the top-left preset.
                    4. Click Zone, open its anchor presets, hold Shift and Alt, and click the top-right preset.
                    5. In the Game view's toolbar, open the aspect list, which usually says Free Aspect, and choose 16:9 Aspect, then 4:3 Aspect. Then choose Free Aspect and drag the edge of the Game view to make it wider and narrower.
                    6. Save the scene.
                    """,
                Expected = """
                    After step 3, Health jumps to the top-left corner, and its Rect Transform shows Pos X 0 and Pos Y 0, measured from that corner; the presets square shows its anchor in the top-left. Zone sits in the top-right corner. However you change the Game view's shape or size, Health stays in the top-left and Zone in the top-right.
                    """,
                Troubleshooting = """
                    - The text moves to the corner but hangs half outside it: Shift wasn't held, so the pivot stayed in the middle. Open the presets again, hold Shift and Alt, and click again.
                    - The anchor changed but the text didn't move: Alt wasn't held. Set Pos X and Pos Y to 0, or click the preset again with Alt held.
                    - The aspect list has different names: pick any two shapes, one wide and one nearly square.
                    """,
            },
            new PcTask
            {
                Id = "5.9.9.pc2",
                Title = "A log that stretches",
                Steps = """
                    1. In the Anchors scene, choose GameObject > UI (Canvas) > Panel, and rename it Log Panel.
                    2. Click its anchor presets square. Hold Shift and Alt, and click the preset in the bottom row that stretches across: the anchors along the bottom edge, spread from left to right.
                    3. In its Rect Transform, set Left to 20, Right to 20 and Height to 300.
                    4. Drag the edge of the Game view to make it wider and narrower, then choose 16:9 Aspect and 4:3 Aspect. Save the scene.
                    """,
                Expected = """
                    The panel sits along the bottom of the Game view, 20 pixels in from each side and 300 high. Its Rect Transform shows Left and Right, rather than Pos X and Width, because its anchors are spread. As the window gets wider, the panel stretches to keep 20 pixels from each side; it never floats in the middle or runs off the edge.
                    """,
                Troubleshooting = """
                    - The panel still covers the whole Game view: you chose the stretch-both-ways preset. Choose the bottom row's stretch preset instead.
                    - The panel stays the same width as the window grows: its anchors aren't spread. Check the presets square shows them along the bottom edge.
                    - Height can't be found: it's the field below Pos Y once the anchors stretch only across.
                    """,
            },
            new PcTask
            {
                Id = "5.9.9.pc3",
                Title = "Scale with the screen",
                Steps = """
                    1. Click Canvas. In its Canvas Scaler component, set UI Scale Mode to Constant Pixel Size, if it isn't already.
                    2. Choose 16:9 Aspect in the Game view, make the Game view large, and look at how big the texts are. Then make it small, and look again.
                    3. Set UI Scale Mode to Scale With Screen Size. Set Reference Resolution to 1920 and 1080, Screen Match Mode to Match Width Or Height, and Match to 0.5.
                    4. Make the Game view large and small again, and look at the texts and the log panel. Save the scene.
                    """,
                Expected = """
                    With Constant Pixel Size, the texts stay the same size in pixels: small in a big Game view, and crowding a small one. With Scale With Screen Size, the texts and the panel grow and shrink with the Game view, keeping their places in the corners and along the bottom, so the screen looks the same at any size, only bigger or smaller.
                    """,
                Troubleshooting = """
                    - There's no Canvas Scaler on the canvas: choose Add Component > Layout > Canvas Scaler, or type Canvas Scaler in Add Component's search box.
                    - Everything is very small: Reference Resolution is far bigger than 1920 by 1080, or Match is at an end. Check the numbers.
                    - Reference Resolution and Match don't appear: UI Scale Mode is still Constant Pixel Size. Change it first.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What does an anchor do?",
                null,
                ["It pins a UI element to a point or edges of its parent, so it stays put when the window changes size", "It stops an element being clicked", "It holds an element's text", "It fixes the element's size in pixels"],
                0,
                "An element anchored to the top-left corner stays in that corner in any window."),
            new QuizQuestion(
                "A log should stretch across the bottom of the window. How is it anchored?",
                null,
                ["With its anchors spread along the bottom edge, from left to right", "To the middle", "To the bottom-left corner only", "It needs no anchors"],
                0,
                "Spread anchors make an element stretch with its parent; Left and Right then say how far in its edges sit."),
            new QuizQuestion(
                "What does a Canvas Scaler set to Scale With Screen Size do?",
                null,
                ["It draws the whole UI bigger or smaller to suit the window, compared with a Reference Resolution", "It makes the window bigger", "It anchors every element to the middle", "It changes the font"],
                0,
                "Design for one size, such as 1920 by 1080, and the scaler keeps it in proportion in other windows."),
            new QuizQuestion(
                "When you click an anchor preset, what does holding Shift and Alt add?",
                null,
                ["Shift sets the pivot to match, and Alt moves the element to the anchor", "Shift copies the element, and Alt deletes it", "They lock the anchors", "Nothing on Windows"],
                0,
                "Without them, only the anchors change, and the element stays where it was."),
            new QuizQuestion(
                "Why does nothing on your phone need anchoring?",
                null,
                ["Sharpen lays the screen out and fits it to the window itself", "Phones have only one screen size", "Sharpen anchors everything to the middle", "TextMeshPro anchors itself"],
                0,
                "Sharpen has no Rect Transform: it draws the canvases as a page that fits the screen. Unity leaves placing things to you."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.9.c1", "What is an anchor?", "Where a UI element is pinned in the area it sits in, such as its top-left corner, so it stays put when the window changes size."),
            new RecapCard("5.9.9.c2", "How do you make an element stretch with the window?", "Spread its anchors apart, such as along the bottom edge; its Rect Transform then shows Left and Right, how far in its edges sit."),
            new RecapCard("5.9.9.c3", "What Canvas Scaler settings does Emberfall use?", "UI Scale Mode: Scale With Screen Size, Reference Resolution 1920 by 1080, Screen Match Mode Match Width Or Height, Match 0.5."),
            new RecapCard("5.9.9.c4", "What is a pivot?", "The point a UI element's position, rotation and resizing are measured from: put it in the corner an element is anchored to, with Shift on the presets."),
        ],
    };

    private static LessonContent ProjectTheTitleScreenAndMainMenu() => new()
    {
        LessonId = "5.9.10",
        Concept = """
            **What you'll build:** Emberfall's first screens. The title shows New game, Continue, Settings and Quit, with Continue greyed out until there's a game to continue. Settings opens a panel with a way back. New game asks the hero's name. Then comes the Old Cellar's screen: a status line, a scrolling log of what happens, and the exits as buttons, each with a key. Escape, or the Menu button, goes back to the title, where Continue now works. It uses the whole unit: text set from the game's state, buttons and listeners, layout groups, a scroll view, an input field, panels shown one at a time, and keyboard shortcuts.

            **A sample run:** the finished project's check, which starts a new game as Ayla, goes back to the title, continues, and quits:

            ```text
            == Emberfall ==
            [1] New game
            [-] Continue
            [2] Settings
            [3] Quit

            -- Who are you? --
            [1] Your name:

            -- The Old Cellar --
            Ayla: 30/30 health
            Ayla climbs down into the Old Cellar.
            Barrels line the damp walls. Exits: north, east.
            [1] N. North  [2] E. East  [3] Esc. Menu

            == Emberfall ==
            [1] New game
            [2] Continue
            [3] Settings
            [4] Quit

            -- The Old Cellar --
            Ayla: 30/30 health
            Ayla returns to the Old Cellar.
            Barrels line the damp walls. Exits: north, east.
            [1] N. North  [2] E. East  [3] Esc. Menu

            == Emberfall ==
            [1] New game
            [2] Continue
            [3] Settings
            [4] Quit
            Farewell.
            ```

            **A playtest of steps.** This project's checks both click and type, so its playtest holds a list of steps instead of buttons: `public Action[] Steps`, an array of Actions (lesson 3.5.4), run one a frame after every Start has run. A step can be a button's `onClick.Invoke`, handed over as a method group (lesson 3.5.3), or a lambda that types, such as `() => Submit(nameField, "Ayla")`, where Submit is a small local function that fills the field and calls onSubmit, as Enter would.

            **A save, for now.** Continue needs something to continue. Until unit 10.1 builds real saves, the menu writes the hero's name to a small file, save.txt, with File.WriteAllText (lesson 4.7.2), and greys Continue out whenever File.Exists says there's no such file. A lesson's check runs in a fresh, empty folder, so it always starts with no save. At your PC, while you play in the Editor, a file name with no folder in it means Emberfall's own folder, beside Assets; unit 10.1 gives saves a proper home.

            **The plan:**

            1. The title screen: a Title Panel with the title and a column of four buttons. A MainMenu script wires Quit and greys Continue out when there's no save; a playtest presses Quit.
            2. Settings, and back: a Settings Panel, the list of panels and a Show method, and ShowTitle, which works out Continue each time the title is shown.
            3. Who are you?: a Name Panel with an input field and a message. New game opens it, and a name is checked when it's submitted.
            4. The Old Cellar: a Room Panel with a heading, a status line, the message log and a row of exits, run by a RoomScreen script. A good name enters the room.
            5. Shortcuts: N, E and Escape press the room's buttons, and the labels show the keys.
            6. A save to continue: a good name is saved, Continue reads it back, and the room starts its log afresh each time.

            Each step is an exercise, and each starts from your code for the step before, with the comment `// Emberfall: the title screen and main menu` at the top. Then the PC tasks build the same screens in Emberfall's Title scene, play them, and commit them to Git.
            """,
        UnderTheHood = """
            **Draw the screens first.** Before any code, draw each screen as a box, with its texts and buttons in it, and an arrow from every button to the screen it opens: Title to Settings and back, Title to Name to Room, Room back to Title. That drawing is the list of panels, the list of buttons and the listeners you'll need, before you've typed a line.

            **One job per script.** MainMenu decides which panel is open, and what the title's buttons do. RoomScreen runs the room: its exits, its log, its keys. MessageLog only keeps lines. Each can be read, and changed, without the others.

            **Keys where they belong.** The room's shortcuts live in RoomScreen, on the Room Panel, so they only work while the room is open: typing a name with an N in it can't walk anyone north.

            **Test every path.** Every button on every panel, and every key, is a path through the screens. The playtests walk a few of them; when you play it yourself, at your PC, try the rest: Settings and Back, an empty name, Escape in the cellar, and Continue after quitting and playing again.
            """,
        Examples =
        [
            new WorkedExample(
                "The inn's door",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                GameObject doorPanel = AddChild<Image>(canvas.transform, "Door Panel").gameObject;
                TextMeshProUGUI sign = AddChild<TextMeshProUGUI>(doorPanel.transform, "Sign");
                sign.text = "The Sleeping Fox";
                sign.fontSize = 48;
                Button goIn = AddButton(doorPanel.transform, "Go in");
                GameObject innPanel = AddChild<Image>(canvas.transform, "Inn Panel").gameObject;
                AddChild<TextMeshProUGUI>(innPanel.transform, "Words").text = "Warm air, loud talk, and a fire.";
                Button leave = AddButton(innPanel.transform, "Leave");

                Door door = canvas.gameObject.AddComponent<Door>();
                door.Panels = [doorPanel, innPanel];
                door.DoorPanel = doorPanel;
                door.InnPanel = innPanel;
                door.GoInButton = goIn;
                door.LeaveButton = leave;
                new GameObject("Playtest").AddComponent<Playtest>().Steps =
                [
                    goIn.onClick.Invoke,
                    () => Debug.Log("The playtest looks around."),
                    leave.onClick.Invoke,
                ];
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

                public class Door : MonoBehaviour
                {
                    public GameObject[] Panels = [];
                    public GameObject? DoorPanel;
                    public GameObject? InnPanel;
                    public Button? GoInButton;
                    public Button? LeaveButton;

                    void Start()
                    {
                        if (GoInButton == null || LeaveButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link both buttons.");
                            return;
                        }

                        GoInButton.onClick.AddListener(() => Show(InnPanel));
                        LeaveButton.onClick.AddListener(() => Show(DoorPanel));
                        Show(DoorPanel);
                    }

                    private void Show(GameObject? open)
                    {
                        foreach (GameObject panel in Panels)
                        {
                            panel.SetActive(panel == open);
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Action[] Steps = [];

                    IEnumerator Start()
                    {
                        foreach (Action step in Steps)
                        {
                            yield return null;
                            step();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                -- The Sleeping Fox --
                [1] Go in

                Warm air, loud talk, and a fire.
                [1] Leave
                The playtest looks around.

                -- The Sleeping Fox --
                [1] Go in
                ```

                The playtest's steps are Actions, so any of them can be anything: two press buttons, by handing over `onClick.Invoke` without brackets, and the middle one is a lambda that only logs. Each runs in its own frame. The log line comes straight after the inn's panel, because it's logged in the next frame, which doesn't change the canvas.

                **Try this:** add `goIn.onClick.Invoke,` as a fourth step. The inn's panel is printed once more at the end.
                """),
            new WorkedExample(
                "The guest book",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                GameObject deskPanel = AddChild<Image>(canvas.transform, "Desk Panel").gameObject;
                TextMeshProUGUI sign = AddChild<TextMeshProUGUI>(deskPanel.transform, "Sign");
                sign.text = "The Sleeping Fox";
                sign.fontSize = 48;
                Button signBook = AddButton(deskPanel.transform, "Sign the book");
                Button read = AddButton(deskPanel.transform, "Read the last name");
                TextMeshProUGUI message = AddChild<TextMeshProUGUI>(deskPanel.transform, "Message");
                GameObject bookPanel = AddChild<Image>(canvas.transform, "Book Panel").gameObject;
                TMP_InputField nameField = AddChild<TMP_InputField>(bookPanel.transform, "Name Field");
                TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                placeholder.text = "Your name";
                nameField.placeholder = placeholder;

                GuestBook book = canvas.gameObject.AddComponent<GuestBook>();
                book.Panels = [deskPanel, bookPanel];
                book.DeskPanel = deskPanel;
                book.BookPanel = bookPanel;
                book.SignButton = signBook;
                book.ReadButton = read;
                book.Message = message;
                book.NameField = nameField;
                new GameObject("Playtest").AddComponent<Playtest>().Steps =
                [
                    signBook.onClick.Invoke,
                    () => Submit(nameField, "Ayla"),
                    read.onClick.Invoke,
                ];
                Application.Run();

                void Submit(TMP_InputField field, string words)
                {
                    field.text = words;
                    field.onSubmit.Invoke(field.text);
                }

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

                public class GuestBook : MonoBehaviour
                {
                    public GameObject[] Panels = [];
                    public GameObject? DeskPanel;
                    public GameObject? BookPanel;
                    public Button? SignButton;
                    public Button? ReadButton;
                    public TextMeshProUGUI? Message;
                    public TMP_InputField? NameField;
                    public string BookPath = "guests.txt";

                    void Start()
                    {
                        if (SignButton == null || ReadButton == null || NameField == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link both buttons and the name field.");
                            return;
                        }

                        SignButton.onClick.AddListener(() => Show(BookPanel));
                        ReadButton.onClick.AddListener(ReadLastName);
                        NameField.onSubmit.AddListener(SignName);
                        ShowDesk();
                    }

                    private void SignName(string typed)
                    {
                        File.WriteAllText(BookPath, typed.Trim());
                        ShowDesk();
                    }

                    private void ReadLastName()
                    {
                        if (Message != null)
                        {
                            Message.text = $"The last guest was {File.ReadAllText(BookPath)}.";
                        }
                    }

                    private void ShowDesk()
                    {
                        if (ReadButton != null)
                        {
                            ReadButton.interactable = File.Exists(BookPath);
                        }

                        Show(DeskPanel);
                    }

                    private void Show(GameObject? open)
                    {
                        foreach (GameObject panel in Panels)
                        {
                            panel.SetActive(panel == open);
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Action[] Steps = [];

                    IEnumerator Start()
                    {
                        foreach (Action step in Steps)
                        {
                            yield return null;
                            step();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                -- The Sleeping Fox --
                [1] Sign the book
                [-] Read the last name

                [1] Your name:

                -- The Sleeping Fox --
                [1] Sign the book
                [2] Read the last name

                -- The Sleeping Fox --
                [1] Sign the book
                [2] Read the last name
                The last guest was Ayla.
                ```

                The same shape as Continue: a button that only works once a file exists. ShowDesk works out Read's interactable from the file every time the desk is shown, so as soon as Ayla signs, the button comes alive. The check's folder starts empty, so the first print has Read greyed out.

                **Try this:** move the line that sets Read's interactable into Start, before ShowDesk. Now it's only worked out once, at the start, and Read stays greyed out after Ayla signs: the screen no longer follows the game.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Playtest").AddComponent<Playtest>().Steps =
                [
                    () => Debug.Log($"First step, frame {Time.frameCount}"),
                    () => Debug.Log($"Second step, frame {Time.frameCount}"),
                ];
                Application.Run();

                public class Playtest : MonoBehaviour
                {
                    public Action[] Steps = [];

                    IEnumerator Start()
                    {
                        foreach (Action step in Steps)
                        {
                            yield return null;
                            step();
                        }
                    }
                }
                """,
                "What is logged?",
                ["First step, frame 2, then Second step, frame 3", "First step, frame 1, then Second step, frame 2", "Both on frame 1", "Both on frame 2"],
                0,
                "Start runs on frame 1 and yields before the first step, so the steps run on frames 2 and 3, after every Start has had its turn."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Button continueGame = AddChild<Button>(canvas.transform, "Continue");
                continueGame.interactable = File.Exists("save.txt");
                File.WriteAllText("save.txt", "Ayla");
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }
                """,
                "A check starts in an empty folder. What does the canvas print?",
                ["[-] Continue: interactable was worked out before the file was written", "[1] Continue: the file exists by the time the game runs", "Nothing", "It throws, because save.txt doesn't exist"],
                0,
                "interactable is a value, set once. Nothing works it out again after the file is written, so the screen keeps the old answer, as a text does (lesson 5.9.2)."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.9.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the title screen",
                Prompt = """
                    Start Emberfall's menu. Write a program with a canvas, and on it a `Title Panel`: an Image, made by a helper `GameObject AddPanel(string name)` that adds one under the canvas and gives back its game object. The panel holds a `Title` text, `Emberfall` at font size 72, and a VerticalLayoutGroup called `Menu` with four buttons: New game, Continue, Settings and Quit. Use AddChild and AddButton from earlier in the unit.

                    A script `MainMenu`, on the canvas's game object, has public Button links `NewGameButton`, `ContinueButton`, `SettingsButton` and `QuitButton`, and a public string `SavePath`, set to `"save.txt"`. Its Start logs an error and returns if a button isn't linked. Otherwise it adds a listener to Quit, a method that logs `Farewell.` and quits, and sets Continue's interactable to whether the save file exists.

                    A `Playtest` script has `public Action[] Steps` and runs each step a frame apart, as in the examples. Its one step presses Quit:

                    ```text
                    == Emberfall ==
                    [1] New game
                    [-] Continue
                    [2] Settings
                    [3] Quit
                    Farewell.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen and main menu
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] New game\n[-] Continue\n[2] Settings\n[3] Quit\nFarewell.",
                MustContain = ["fontSize = 72", "VerticalLayoutGroup", "QuitButton.onClick.AddListener(Quit);", "ContinueButton.interactable = File.Exists(SavePath);", "Application.Quit();", "public Action[] Steps"],
                MustNotContain = ["[1] New game", "[-] Continue"],
                Hint = "AddPanel is one line: `GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;`. The playtest's steps are `[quit.onClick.Invoke]`: the method, with no brackets.",
                Solution = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps = [quit.onClick.Invoke];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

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

                    public class MainMenu : MonoBehaviour
                    {
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its four buttons.");
                                return;
                            }

                            QuitButton.onClick.AddListener(Quit);
                            ContinueButton.interactable = File.Exists(SavePath);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: Settings, and back",
                Prompt = """
                    Add a `Settings Panel` under the canvas, with a heading `Settings`, a text `Text size and reading speed will go here.` and a Back button. Make headings with a helper `void AddHeading(Transform parent, string words)`, which adds a text called `Heading` at font size 48.

                    Give MainMenu a `Panels` array, links `TitlePanel`, `SettingsPanel` and `BackButton`, and the `Show(GameObject? open)` method from lesson 5.9.7. Settings shows the settings panel. Move the line that sets Continue's interactable into a public method `ShowTitle()`, which sets it and then shows the title panel. Back calls ShowTitle, and so does the end of Start: Continue is worked out each time the title is shown, so it keeps up as the game goes on. The playtest presses Settings, Back and Quit:

                    ```text
                    == Emberfall ==
                    [1] New game
                    [-] Continue
                    [2] Settings
                    [3] Quit

                    -- Settings --
                    Text size and reading speed will go here.
                    [1] Back

                    == Emberfall ==
                    [1] New game
                    [-] Continue
                    [2] Settings
                    [3] Quit
                    Farewell.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps = [quit.onClick.Invoke];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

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

                    public class MainMenu : MonoBehaviour
                    {
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its four buttons.");
                                return;
                            }

                            QuitButton.onClick.AddListener(Quit);
                            ContinueButton.interactable = File.Exists(SavePath);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] New game\n[-] Continue\n[2] Settings\n[3] Quit\n\n-- Settings --\nText size and reading speed will go here.\n[1] Back\n\n== Emberfall ==\n[1] New game\n[-] Continue\n[2] Settings\n[3] Quit\nFarewell.",
                MustContain = ["public void ShowTitle()", "panel.SetActive(panel == open);", "BackButton.onClick.AddListener(ShowTitle);", "() => Show(SettingsPanel)", "fontSize = 48"],
                MustNotContain = ["-- Settings --"],
                Hint = "Back's listener is `ShowTitle`, the method with no brackets. Start checks BackButton with the other buttons, wires Settings and Back, and ends with `ShowTitle();`.",
                Solution = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps = [settings.onClick.Invoke, back.onClick.Invoke, quit.onClick.Invoke];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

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

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons.");
                                return;
                            }

                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: who are you?",
                Prompt = """
                    Add a `Name Panel` with a heading `Who are you?`, an input field `Name Field` whose placeholder, a text under it, says `Your name`, and an empty text `Message`.

                    Give MainMenu links `NamePanel`, `NameField` and `NameMessage`. New game shows the name panel, and Start adds `ConfirmName(string typed)` to the field's onSubmit, checking the field is linked along with the buttons. ConfirmName trims what was typed. If that leaves nothing, the message says `A hero needs a name.` Otherwise it empties the field and welcomes the hero.

                    Add a local function `void Submit(TMP_InputField field, string words)` that fills the field and calls its onSubmit, as Enter would. The playtest presses New game, then submits two spaces, then `Ayla`:

                    ```text
                    == Emberfall ==
                    [1] New game
                    [-] Continue
                    [2] Settings
                    [3] Quit

                    -- Who are you? --
                    [1] Your name:

                    -- Who are you? --
                    [1] Your name:
                    A hero needs a name.

                    -- Who are you? --
                    [1] Your name:
                    Welcome, Ayla.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps = [settings.onClick.Invoke, back.onClick.Invoke, quit.onClick.Invoke];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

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

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons.");
                                return;
                            }

                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] New game\n[-] Continue\n[2] Settings\n[3] Quit\n\n-- Who are you? --\n[1] Your name:\n\n-- Who are you? --\n[1] Your name:\nA hero needs a name.\n\n-- Who are you? --\n[1] Your name:\nWelcome, Ayla.",
                MustContain = ["TMP_InputField", "NameField.onSubmit.AddListener(ConfirmName);", ".Trim()", "field.onSubmit.Invoke(field.text);", "() => Show(NamePanel)"],
                MustNotContain = ["-- Who are you? --"],
                Hint = "Two of the steps are lambdas: `() => Submit(nameField, \"  \")` and `() => Submit(nameField, \"Ayla\")`. ConfirmName checks NameField and NameMessage aren't null before it uses them.",
                Solution = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    GameObject namePanel = AddPanel("Name Panel");
                    AddHeading(namePanel.transform, "Who are you?");
                    TMP_InputField nameField = AddChild<TMP_InputField>(namePanel.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    TextMeshProUGUI nameMessage = AddChild<TextMeshProUGUI>(namePanel.transform, "Message");

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel, namePanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NamePanel = namePanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;
                    menu.NameField = nameField;
                    menu.NameMessage = nameMessage;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps =
                    [
                        newGame.onClick.Invoke,
                        () => Submit(nameField, "  "),
                        () => Submit(nameField, "Ayla"),
                    ];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

                    void Submit(TMP_InputField field, string words)
                    {
                        field.text = words;
                        field.onSubmit.Invoke(field.text);
                    }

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

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public GameObject? NamePanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? NameMessage;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null || NameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Show(NamePanel));
                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            NameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (NameField == null || NameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                NameMessage.text = "A hero needs a name.";
                                return;
                            }

                            NameField.text = "";
                            NameMessage.text = $"Welcome, {heroName}.";
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the Old Cellar",
                Prompt = """
                    Add a `Room Panel` with a heading `The Old Cellar`, a `Status` text, a ScrollRect `Scroll View` whose content is a VerticalLayoutGroup called `Content`, and a HorizontalLayoutGroup `Exits` with buttons North, East and Menu. Put the MessageLog from lesson 5.9.5 on the scroll view, with a `Line` prefab and MaxLines set to 4.

                    A new script, `RoomScreen`, on the room's panel, links the status text, the log, the three buttons and the `MainMenu`, as `Menu`. Its Start wires North and East to `Go("north")` and `Go("east")`, and Menu to a method that calls the menu's ShowTitle. A public method `Enter(string heroName)` keeps the name, writes `Ayla: 30/30 health` into the status, and adds the two lines below to the log. Go adds a line for each way.

                    Give MainMenu a `Room` link, and add the room's panel to its Panels. Once a name is good, ConfirmName empties the message too, then shows the room's panel and calls Enter. The playtest starts a game as Ayla, then presses North, East and North:

                    ```text
                    == Emberfall ==
                    [1] New game
                    [-] Continue
                    [2] Settings
                    [3] Quit

                    -- Who are you? --
                    [1] Your name:

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla climbs down into the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    [1] North  [2] East  [3] Menu

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla climbs down into the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    Ayla tries the stairs, but rubble blocks the way.
                    [1] North  [2] East  [3] Menu

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla climbs down into the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    Ayla tries the stairs, but rubble blocks the way.
                    Ayla peers into a tunnel. It's too dark without a torch.
                    [1] North  [2] East  [3] Menu

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Barrels line the damp walls. Exits: north, east.
                    Ayla tries the stairs, but rubble blocks the way.
                    Ayla peers into a tunnel. It's too dark without a torch.
                    Ayla tries the stairs, but rubble blocks the way.
                    [1] North  [2] East  [3] Menu
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    GameObject namePanel = AddPanel("Name Panel");
                    AddHeading(namePanel.transform, "Who are you?");
                    TMP_InputField nameField = AddChild<TMP_InputField>(namePanel.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    TextMeshProUGUI nameMessage = AddChild<TextMeshProUGUI>(namePanel.transform, "Message");

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel, namePanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NamePanel = namePanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;
                    menu.NameField = nameField;
                    menu.NameMessage = nameMessage;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps =
                    [
                        newGame.onClick.Invoke,
                        () => Submit(nameField, "  "),
                        () => Submit(nameField, "Ayla"),
                    ];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

                    void Submit(TMP_InputField field, string words)
                    {
                        field.text = words;
                        field.onSubmit.Invoke(field.text);
                    }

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

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public GameObject? NamePanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? NameMessage;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null || NameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Show(NamePanel));
                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            NameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (NameField == null || NameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                NameMessage.text = "A hero needs a name.";
                                return;
                            }

                            NameField.text = "";
                            NameMessage.text = $"Welcome, {heroName}.";
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] New game\n[-] Continue\n[2] Settings\n[3] Quit\n\n-- Who are you? --\n[1] Your name:\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla climbs down into the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\n[1] North  [2] East  [3] Menu\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla climbs down into the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\nAyla tries the stairs, but rubble blocks the way.\n[1] North  [2] East  [3] Menu\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla climbs down into the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\nAyla tries the stairs, but rubble blocks the way.\nAyla peers into a tunnel. It's too dark without a torch.\n[1] North  [2] East  [3] Menu\n\n-- The Old Cellar --\nAyla: 30/30 health\nBarrels line the damp walls. Exits: north, east.\nAyla tries the stairs, but rubble blocks the way.\nAyla peers into a tunnel. It's too dark without a torch.\nAyla tries the stairs, but rubble blocks the way.\n[1] North  [2] East  [3] Menu",
                MustContain = ["ScrollRect", "HorizontalLayoutGroup", "public class RoomScreen", "Menu.ShowTitle();", "Show(Room.gameObject);", "Destroy(_lines.Dequeue().gameObject);"],
                MustNotContain = ["[1] North"],
                Hint = "MainMenu shows the room with `Show(Room.gameObject)`: a script's gameObject is the one it's on. Set `room.Menu = menu;` once both are made. Go can be one Log.Add with a switch expression on the direction.",
                Solution = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    GameObject namePanel = AddPanel("Name Panel");
                    AddHeading(namePanel.transform, "Who are you?");
                    TMP_InputField nameField = AddChild<TMP_InputField>(namePanel.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    TextMeshProUGUI nameMessage = AddChild<TextMeshProUGUI>(namePanel.transform, "Message");

                    GameObject roomPanel = AddPanel("Room Panel");
                    AddHeading(roomPanel.transform, "The Old Cellar");
                    TextMeshProUGUI status = AddChild<TextMeshProUGUI>(roomPanel.transform, "Status");
                    ScrollRect scroll = AddChild<ScrollRect>(roomPanel.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 4;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(roomPanel.transform, "Exits");
                    Button north = AddButton(exits.transform, "North");
                    Button east = AddButton(exits.transform, "East");
                    Button roomMenu = AddButton(exits.transform, "Menu");
                    RoomScreen room = roomPanel.AddComponent<RoomScreen>();
                    room.StatusText = status;
                    room.Log = log;
                    room.NorthButton = north;
                    room.EastButton = east;
                    room.MenuButton = roomMenu;

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel, namePanel, roomPanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NamePanel = namePanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;
                    menu.NameField = nameField;
                    menu.NameMessage = nameMessage;
                    menu.Room = room;
                    room.Menu = menu;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps =
                    [
                        newGame.onClick.Invoke,
                        () => Submit(nameField, "Ayla"),
                        north.onClick.Invoke,
                        east.onClick.Invoke,
                        north.onClick.Invoke,
                    ];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

                    void Submit(TMP_InputField field, string words)
                    {
                        field.text = words;
                        field.onSubmit.Invoke(field.text);
                    }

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

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class RoomScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public MessageLog? Log;
                        public Button? NorthButton;
                        public Button? EastButton;
                        public Button? MenuButton;
                        public MainMenu? Menu;

                        private string _heroName = "";

                        void Start()
                        {
                            if (NorthButton == null || EastButton == null || MenuButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three buttons.");
                                return;
                            }

                            NorthButton.onClick.AddListener(() => Go("north"));
                            EastButton.onClick.AddListener(() => Go("east"));
                            MenuButton.onClick.AddListener(BackToMenu);
                        }

                        public void Enter(string heroName)
                        {
                            if (StatusText == null || Log == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its status text and its log.");
                                return;
                            }

                            _heroName = heroName;
                            StatusText.text = $"{heroName}: 30/30 health";
                            Log.Add($"{heroName} climbs down into the Old Cellar.");
                            Log.Add("Barrels line the damp walls. Exits: north, east.");
                        }

                        private void Go(string direction)
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            Log.Add(direction switch
                            {
                                "north" => $"{_heroName} tries the stairs, but rubble blocks the way.",
                                "east" => $"{_heroName} peers into a tunnel. It's too dark without a torch.",
                                _ => $"{_heroName} can't go {direction}.",
                            });
                        }

                        private void BackToMenu()
                        {
                            if (Menu != null)
                            {
                                Menu.ShowTitle();
                            }
                        }
                    }

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public GameObject? NamePanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? NameMessage;
                        public RoomScreen? Room;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null || NameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Show(NamePanel));
                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            NameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (NameField == null || NameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                NameMessage.text = "A hero needs a name.";
                                return;
                            }

                            NameField.text = "";
                            NameMessage.text = "";
                            EnterRoom(heroName);
                        }

                        private void EnterRoom(string heroName)
                        {
                            if (Room == null)
                            {
                                Debug.LogError($"{name} has no room. Link one in the Inspector.");
                                return;
                            }

                            Show(Room.gameObject);
                            Room.Enter(heroName);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: shortcuts",
                Prompt = """
                    Give RoomScreen an Update that reads `Keyboard.current`, as in lesson 5.9.8: N presses North, E presses East and Escape presses Menu, each through a `Press(Button? button)` method that only calls onClick.Invoke if the button is linked and interactable. Show each key in its button's label: `N. North`, `E. East` and `Esc. Menu`.

                    The room's script is on the room's panel, so its keys only work while the room is open, and once Escape hides it, nothing is left to run and the game ends. The check now presses the keys, so the playtest only starts a game as Ayla. Run with the keys N, E and Escape, it prints:

                    ```text
                    == Emberfall ==
                    [1] New game
                    [-] Continue
                    [2] Settings
                    [3] Quit

                    -- Who are you? --
                    [1] Your name:

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla climbs down into the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    [1] N. North  [2] E. East  [3] Esc. Menu

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla climbs down into the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    Ayla tries the stairs, but rubble blocks the way.
                    [1] N. North  [2] E. East  [3] Esc. Menu

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla climbs down into the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    Ayla tries the stairs, but rubble blocks the way.
                    Ayla peers into a tunnel. It's too dark without a torch.
                    [1] N. North  [2] E. East  [3] Esc. Menu

                    == Emberfall ==
                    [1] New game
                    [-] Continue
                    [2] Settings
                    [3] Quit
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    GameObject namePanel = AddPanel("Name Panel");
                    AddHeading(namePanel.transform, "Who are you?");
                    TMP_InputField nameField = AddChild<TMP_InputField>(namePanel.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    TextMeshProUGUI nameMessage = AddChild<TextMeshProUGUI>(namePanel.transform, "Message");

                    GameObject roomPanel = AddPanel("Room Panel");
                    AddHeading(roomPanel.transform, "The Old Cellar");
                    TextMeshProUGUI status = AddChild<TextMeshProUGUI>(roomPanel.transform, "Status");
                    ScrollRect scroll = AddChild<ScrollRect>(roomPanel.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 4;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(roomPanel.transform, "Exits");
                    Button north = AddButton(exits.transform, "North");
                    Button east = AddButton(exits.transform, "East");
                    Button roomMenu = AddButton(exits.transform, "Menu");
                    RoomScreen room = roomPanel.AddComponent<RoomScreen>();
                    room.StatusText = status;
                    room.Log = log;
                    room.NorthButton = north;
                    room.EastButton = east;
                    room.MenuButton = roomMenu;

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel, namePanel, roomPanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NamePanel = namePanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;
                    menu.NameField = nameField;
                    menu.NameMessage = nameMessage;
                    menu.Room = room;
                    room.Menu = menu;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps =
                    [
                        newGame.onClick.Invoke,
                        () => Submit(nameField, "Ayla"),
                        north.onClick.Invoke,
                        east.onClick.Invoke,
                        north.onClick.Invoke,
                    ];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

                    void Submit(TMP_InputField field, string words)
                    {
                        field.text = words;
                        field.onSubmit.Invoke(field.text);
                    }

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

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class RoomScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public MessageLog? Log;
                        public Button? NorthButton;
                        public Button? EastButton;
                        public Button? MenuButton;
                        public MainMenu? Menu;

                        private string _heroName = "";

                        void Start()
                        {
                            if (NorthButton == null || EastButton == null || MenuButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three buttons.");
                                return;
                            }

                            NorthButton.onClick.AddListener(() => Go("north"));
                            EastButton.onClick.AddListener(() => Go("east"));
                            MenuButton.onClick.AddListener(BackToMenu);
                        }

                        public void Enter(string heroName)
                        {
                            if (StatusText == null || Log == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its status text and its log.");
                                return;
                            }

                            _heroName = heroName;
                            StatusText.text = $"{heroName}: 30/30 health";
                            Log.Add($"{heroName} climbs down into the Old Cellar.");
                            Log.Add("Barrels line the damp walls. Exits: north, east.");
                        }

                        private void Go(string direction)
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            Log.Add(direction switch
                            {
                                "north" => $"{_heroName} tries the stairs, but rubble blocks the way.",
                                "east" => $"{_heroName} peers into a tunnel. It's too dark without a torch.",
                                _ => $"{_heroName} can't go {direction}.",
                            });
                        }

                        private void BackToMenu()
                        {
                            if (Menu != null)
                            {
                                Menu.ShowTitle();
                            }
                        }
                    }

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public GameObject? NamePanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? NameMessage;
                        public RoomScreen? Room;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null || NameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Show(NamePanel));
                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            NameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (NameField == null || NameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                NameMessage.text = "A hero needs a name.";
                                return;
                            }

                            NameField.text = "";
                            NameMessage.text = "";
                            EnterRoom(heroName);
                        }

                        private void EnterRoom(string heroName)
                        {
                            if (Room == null)
                            {
                                Debug.LogError($"{name} has no room. Link one in the Inspector.");
                                return;
                            }

                            Show(Room.gameObject);
                            Room.Enter(heroName);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] New game\n[-] Continue\n[2] Settings\n[3] Quit\n\n-- Who are you? --\n[1] Your name:\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla climbs down into the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\n[1] N. North  [2] E. East  [3] Esc. Menu\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla climbs down into the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\nAyla tries the stairs, but rubble blocks the way.\n[1] N. North  [2] E. East  [3] Esc. Menu\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla climbs down into the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\nAyla tries the stairs, but rubble blocks the way.\nAyla peers into a tunnel. It's too dark without a torch.\n[1] N. North  [2] E. East  [3] Esc. Menu\n\n== Emberfall ==\n[1] New game\n[-] Continue\n[2] Settings\n[3] Quit",
                Input = ["n", "e", "Escape"],
                MustContain = ["Keyboard.current", "nKey.wasPressedThisFrame", "escapeKey.wasPressedThisFrame", ".interactable", "using Sharpen.Engine.InputSystem;"],
                MustNotContain = ["Input.GetKeyDown", "Input.GetKey("],
                Hint = "Update starts with `Keyboard? keyboard = Keyboard.current;` and returns if it's null; then one if and two else ifs, each calling Press with a button.",
                Solution = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    GameObject namePanel = AddPanel("Name Panel");
                    AddHeading(namePanel.transform, "Who are you?");
                    TMP_InputField nameField = AddChild<TMP_InputField>(namePanel.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    TextMeshProUGUI nameMessage = AddChild<TextMeshProUGUI>(namePanel.transform, "Message");

                    GameObject roomPanel = AddPanel("Room Panel");
                    AddHeading(roomPanel.transform, "The Old Cellar");
                    TextMeshProUGUI status = AddChild<TextMeshProUGUI>(roomPanel.transform, "Status");
                    ScrollRect scroll = AddChild<ScrollRect>(roomPanel.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 4;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(roomPanel.transform, "Exits");
                    Button north = AddButton(exits.transform, "N. North");
                    Button east = AddButton(exits.transform, "E. East");
                    Button roomMenu = AddButton(exits.transform, "Esc. Menu");
                    RoomScreen room = roomPanel.AddComponent<RoomScreen>();
                    room.StatusText = status;
                    room.Log = log;
                    room.NorthButton = north;
                    room.EastButton = east;
                    room.MenuButton = roomMenu;

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel, namePanel, roomPanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NamePanel = namePanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;
                    menu.NameField = nameField;
                    menu.NameMessage = nameMessage;
                    menu.Room = room;
                    room.Menu = menu;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps =
                    [
                        newGame.onClick.Invoke,
                        () => Submit(nameField, "Ayla"),
                    ];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

                    void Submit(TMP_InputField field, string words)
                    {
                        field.text = words;
                        field.onSubmit.Invoke(field.text);
                    }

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

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class RoomScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public MessageLog? Log;
                        public Button? NorthButton;
                        public Button? EastButton;
                        public Button? MenuButton;
                        public MainMenu? Menu;

                        private string _heroName = "";

                        void Start()
                        {
                            if (NorthButton == null || EastButton == null || MenuButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three buttons.");
                                return;
                            }

                            NorthButton.onClick.AddListener(() => Go("north"));
                            EastButton.onClick.AddListener(() => Go("east"));
                            MenuButton.onClick.AddListener(BackToMenu);
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.nKey.wasPressedThisFrame)
                            {
                                Press(NorthButton);
                            }
                            else if (keyboard.eKey.wasPressedThisFrame)
                            {
                                Press(EastButton);
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Press(MenuButton);
                            }
                        }

                        public void Enter(string heroName)
                        {
                            if (StatusText == null || Log == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its status text and its log.");
                                return;
                            }

                            _heroName = heroName;
                            StatusText.text = $"{heroName}: 30/30 health";
                            Log.Add($"{heroName} climbs down into the Old Cellar.");
                            Log.Add("Barrels line the damp walls. Exits: north, east.");
                        }

                        private void Go(string direction)
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            Log.Add(direction switch
                            {
                                "north" => $"{_heroName} tries the stairs, but rubble blocks the way.",
                                "east" => $"{_heroName} peers into a tunnel. It's too dark without a torch.",
                                _ => $"{_heroName} can't go {direction}.",
                            });
                        }

                        private void BackToMenu()
                        {
                            if (Menu != null)
                            {
                                Menu.ShowTitle();
                            }
                        }

                        private static void Press(Button? button)
                        {
                            if (button != null && button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                        }
                    }

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public GameObject? NamePanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? NameMessage;
                        public RoomScreen? Room;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null || NameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Show(NamePanel));
                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            NameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (NameField == null || NameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                NameMessage.text = "A hero needs a name.";
                                return;
                            }

                            NameField.text = "";
                            NameMessage.text = "";
                            EnterRoom(heroName);
                        }

                        private void EnterRoom(string heroName)
                        {
                            if (Room == null)
                            {
                                Debug.LogError($"{name} has no room. Link one in the Inspector.");
                                return;
                            }

                            Show(Room.gameObject);
                            Room.Enter(heroName);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.9.10.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: a save to continue",
                Prompt = """
                    Make Continue work. When a name is good, ConfirmName writes it to the save file before entering the room. Continue's listener, `ContinueGame`, reads the name back and enters the room as a returning hero.

                    Change Enter to `Enter(string heroName, bool returning)`. It clears the log first, with a new MessageLog method `Clear()` that destroys every line it keeps, so a second visit starts afresh. Then its first line says the hero climbs down into the Old Cellar or, when returning, `Ayla returns to the Old Cellar.`

                    The playtest starts a game as Ayla, presses Menu, Continue and Menu, and quits. A check starts with no save, so Continue is greyed out until Ayla is saved:

                    ```text
                    == Emberfall ==
                    [1] New game
                    [-] Continue
                    [2] Settings
                    [3] Quit

                    -- Who are you? --
                    [1] Your name:

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla climbs down into the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    [1] N. North  [2] E. East  [3] Esc. Menu

                    == Emberfall ==
                    [1] New game
                    [2] Continue
                    [3] Settings
                    [4] Quit

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla returns to the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    [1] N. North  [2] E. East  [3] Esc. Menu

                    == Emberfall ==
                    [1] New game
                    [2] Continue
                    [3] Settings
                    [4] Quit
                    Farewell.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    GameObject namePanel = AddPanel("Name Panel");
                    AddHeading(namePanel.transform, "Who are you?");
                    TMP_InputField nameField = AddChild<TMP_InputField>(namePanel.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    TextMeshProUGUI nameMessage = AddChild<TextMeshProUGUI>(namePanel.transform, "Message");

                    GameObject roomPanel = AddPanel("Room Panel");
                    AddHeading(roomPanel.transform, "The Old Cellar");
                    TextMeshProUGUI status = AddChild<TextMeshProUGUI>(roomPanel.transform, "Status");
                    ScrollRect scroll = AddChild<ScrollRect>(roomPanel.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 4;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(roomPanel.transform, "Exits");
                    Button north = AddButton(exits.transform, "N. North");
                    Button east = AddButton(exits.transform, "E. East");
                    Button roomMenu = AddButton(exits.transform, "Esc. Menu");
                    RoomScreen room = roomPanel.AddComponent<RoomScreen>();
                    room.StatusText = status;
                    room.Log = log;
                    room.NorthButton = north;
                    room.EastButton = east;
                    room.MenuButton = roomMenu;

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel, namePanel, roomPanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NamePanel = namePanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;
                    menu.NameField = nameField;
                    menu.NameMessage = nameMessage;
                    menu.Room = room;
                    room.Menu = menu;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps =
                    [
                        newGame.onClick.Invoke,
                        () => Submit(nameField, "Ayla"),
                    ];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

                    void Submit(TMP_InputField field, string words)
                    {
                        field.text = words;
                        field.onSubmit.Invoke(field.text);
                    }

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

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }
                    }

                    public class RoomScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public MessageLog? Log;
                        public Button? NorthButton;
                        public Button? EastButton;
                        public Button? MenuButton;
                        public MainMenu? Menu;

                        private string _heroName = "";

                        void Start()
                        {
                            if (NorthButton == null || EastButton == null || MenuButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three buttons.");
                                return;
                            }

                            NorthButton.onClick.AddListener(() => Go("north"));
                            EastButton.onClick.AddListener(() => Go("east"));
                            MenuButton.onClick.AddListener(BackToMenu);
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.nKey.wasPressedThisFrame)
                            {
                                Press(NorthButton);
                            }
                            else if (keyboard.eKey.wasPressedThisFrame)
                            {
                                Press(EastButton);
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Press(MenuButton);
                            }
                        }

                        public void Enter(string heroName)
                        {
                            if (StatusText == null || Log == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its status text and its log.");
                                return;
                            }

                            _heroName = heroName;
                            StatusText.text = $"{heroName}: 30/30 health";
                            Log.Add($"{heroName} climbs down into the Old Cellar.");
                            Log.Add("Barrels line the damp walls. Exits: north, east.");
                        }

                        private void Go(string direction)
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            Log.Add(direction switch
                            {
                                "north" => $"{_heroName} tries the stairs, but rubble blocks the way.",
                                "east" => $"{_heroName} peers into a tunnel. It's too dark without a torch.",
                                _ => $"{_heroName} can't go {direction}.",
                            });
                        }

                        private void BackToMenu()
                        {
                            if (Menu != null)
                            {
                                Menu.ShowTitle();
                            }
                        }

                        private static void Press(Button? button)
                        {
                            if (button != null && button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                        }
                    }

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public GameObject? NamePanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? NameMessage;
                        public RoomScreen? Room;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null || NameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Show(NamePanel));
                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            NameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (NameField == null || NameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                NameMessage.text = "A hero needs a name.";
                                return;
                            }

                            NameField.text = "";
                            NameMessage.text = "";
                            EnterRoom(heroName);
                        }

                        private void EnterRoom(string heroName)
                        {
                            if (Room == null)
                            {
                                Debug.LogError($"{name} has no room. Link one in the Inspector.");
                                return;
                            }

                            Show(Room.gameObject);
                            Room.Enter(heroName);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] New game\n[-] Continue\n[2] Settings\n[3] Quit\n\n-- Who are you? --\n[1] Your name:\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla climbs down into the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\n[1] N. North  [2] E. East  [3] Esc. Menu\n\n== Emberfall ==\n[1] New game\n[2] Continue\n[3] Settings\n[4] Quit\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla returns to the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\n[1] N. North  [2] E. East  [3] Esc. Menu\n\n== Emberfall ==\n[1] New game\n[2] Continue\n[3] Settings\n[4] Quit\nFarewell.",
                MustContain = ["File.WriteAllText(SavePath, heroName);", "File.ReadAllText(SavePath)", "public void Clear()", "Log.Clear();", "ContinueButton.onClick.AddListener(ContinueGame);"],
                MustNotContain = ["[2] Continue"],
                Hint = "EnterRoom takes `returning` too, and passes it on. ShowTitle already works Continue out each time, so it lights up by itself once the file exists.",
                Solution = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    GameObject namePanel = AddPanel("Name Panel");
                    AddHeading(namePanel.transform, "Who are you?");
                    TMP_InputField nameField = AddChild<TMP_InputField>(namePanel.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    TextMeshProUGUI nameMessage = AddChild<TextMeshProUGUI>(namePanel.transform, "Message");

                    GameObject roomPanel = AddPanel("Room Panel");
                    AddHeading(roomPanel.transform, "The Old Cellar");
                    TextMeshProUGUI status = AddChild<TextMeshProUGUI>(roomPanel.transform, "Status");
                    ScrollRect scroll = AddChild<ScrollRect>(roomPanel.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 4;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(roomPanel.transform, "Exits");
                    Button north = AddButton(exits.transform, "N. North");
                    Button east = AddButton(exits.transform, "E. East");
                    Button roomMenu = AddButton(exits.transform, "Esc. Menu");
                    RoomScreen room = roomPanel.AddComponent<RoomScreen>();
                    room.StatusText = status;
                    room.Log = log;
                    room.NorthButton = north;
                    room.EastButton = east;
                    room.MenuButton = roomMenu;

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel, namePanel, roomPanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NamePanel = namePanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;
                    menu.NameField = nameField;
                    menu.NameMessage = nameMessage;
                    menu.Room = room;
                    room.Menu = menu;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps =
                    [
                        newGame.onClick.Invoke,
                        () => Submit(nameField, "Ayla"),
                        roomMenu.onClick.Invoke,
                        continueGame.onClick.Invoke,
                        roomMenu.onClick.Invoke,
                        quit.onClick.Invoke,
                    ];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

                    void Submit(TMP_InputField field, string words)
                    {
                        field.text = words;
                        field.onSubmit.Invoke(field.text);
                    }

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

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }

                        public void Clear()
                        {
                            while (_lines.Count > 0)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }
                        }
                    }

                    public class RoomScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public MessageLog? Log;
                        public Button? NorthButton;
                        public Button? EastButton;
                        public Button? MenuButton;
                        public MainMenu? Menu;

                        private string _heroName = "";

                        void Start()
                        {
                            if (NorthButton == null || EastButton == null || MenuButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three buttons.");
                                return;
                            }

                            NorthButton.onClick.AddListener(() => Go("north"));
                            EastButton.onClick.AddListener(() => Go("east"));
                            MenuButton.onClick.AddListener(BackToMenu);
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.nKey.wasPressedThisFrame)
                            {
                                Press(NorthButton);
                            }
                            else if (keyboard.eKey.wasPressedThisFrame)
                            {
                                Press(EastButton);
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Press(MenuButton);
                            }
                        }

                        public void Enter(string heroName, bool returning)
                        {
                            if (StatusText == null || Log == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its status text and its log.");
                                return;
                            }

                            _heroName = heroName;
                            StatusText.text = $"{heroName}: 30/30 health";
                            Log.Clear();
                            Log.Add(returning ? $"{heroName} returns to the Old Cellar." : $"{heroName} climbs down into the Old Cellar.");
                            Log.Add("Barrels line the damp walls. Exits: north, east.");
                        }

                        private void Go(string direction)
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            Log.Add(direction switch
                            {
                                "north" => $"{_heroName} tries the stairs, but rubble blocks the way.",
                                "east" => $"{_heroName} peers into a tunnel. It's too dark without a torch.",
                                _ => $"{_heroName} can't go {direction}.",
                            });
                        }

                        private void BackToMenu()
                        {
                            if (Menu != null)
                            {
                                Menu.ShowTitle();
                            }
                        }

                        private static void Press(Button? button)
                        {
                            if (button != null && button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                        }
                    }

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public GameObject? NamePanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? NameMessage;
                        public RoomScreen? Room;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null || NameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Show(NamePanel));
                            ContinueButton.onClick.AddListener(ContinueGame);
                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            NameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (NameField == null || NameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                NameMessage.text = "A hero needs a name.";
                                return;
                            }

                            NameField.text = "";
                            NameMessage.text = "";
                            File.WriteAllText(SavePath, heroName);
                            EnterRoom(heroName, returning: false);
                        }

                        private void ContinueGame()
                        {
                            EnterRoom(File.ReadAllText(SavePath), returning: true);
                        }

                        private void EnterRoom(string heroName, bool returning)
                        {
                            if (Room == null)
                            {
                                Debug.LogError($"{name} has no room. Link one in the Inspector.");
                                return;
                            }

                            Show(Room.gameObject);
                            Room.Enter(heroName, returning);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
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
                Id = "5.9.10.pc1",
                Title = "The menu's scripts",
                Steps = """
                    1. Open Emberfall from Unity Hub. In the Project window, click Assets.
                    2. Make three MonoBehaviour Scripts, MessageLog, RoomScreen and MainMenu, give each the code below, and save them. As Unity has them, the links are private serialized fields with no ?, MaxLines starts at 4, where the phone's set-up lines set it, and File needs `using System.IO;`.
                    3. Switch to Unity and check the Console window has no red errors.

                    ```
                    using System.Collections.Generic;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class MessageLog : MonoBehaviour
                    {
                        [SerializeField] private ScrollRect _scroll;
                        [SerializeField] private TextMeshProUGUI _linePrefab;
                        [SerializeField] private int _maxLines = 4;

                        private readonly Queue<TextMeshProUGUI> _lines = new Queue<TextMeshProUGUI>();

                        public void Add(string message)
                        {
                            if (_scroll == null || _linePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(_linePrefab, _scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > _maxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            _scroll.verticalNormalizedPosition = 0f;
                        }

                        public void Clear()
                        {
                            while (_lines.Count > 0)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }
                        }
                    }
                    ```

                    ```
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.InputSystem;
                    using UnityEngine.UI;

                    public class RoomScreen : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _statusText;
                        [SerializeField] private MessageLog _log;
                        [SerializeField] private Button _northButton;
                        [SerializeField] private Button _eastButton;
                        [SerializeField] private Button _menuButton;
                        [SerializeField] private MainMenu _menu;

                        private string _heroName = "";

                        void Start()
                        {
                            if (_northButton == null || _eastButton == null || _menuButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three buttons.");
                                return;
                            }

                            _northButton.onClick.AddListener(() => Go("north"));
                            _eastButton.onClick.AddListener(() => Go("east"));
                            _menuButton.onClick.AddListener(BackToMenu);
                        }

                        void Update()
                        {
                            Keyboard keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.nKey.wasPressedThisFrame)
                            {
                                Press(_northButton);
                            }
                            else if (keyboard.eKey.wasPressedThisFrame)
                            {
                                Press(_eastButton);
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Press(_menuButton);
                            }
                        }

                        public void Enter(string heroName, bool returning)
                        {
                            if (_statusText == null || _log == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its status text and its log.");
                                return;
                            }

                            _heroName = heroName;
                            _statusText.text = $"{heroName}: 30/30 health";
                            _log.Clear();
                            _log.Add(returning ? $"{heroName} returns to the Old Cellar." : $"{heroName} climbs down into the Old Cellar.");
                            _log.Add("Barrels line the damp walls. Exits: north, east.");
                        }

                        private void Go(string direction)
                        {
                            if (_log == null)
                            {
                                return;
                            }

                            _log.Add(direction switch
                            {
                                "north" => $"{_heroName} tries the stairs, but rubble blocks the way.",
                                "east" => $"{_heroName} peers into a tunnel. It's too dark without a torch.",
                                _ => $"{_heroName} can't go {direction}.",
                            });
                        }

                        private void BackToMenu()
                        {
                            if (_menu != null)
                            {
                                _menu.ShowTitle();
                            }
                        }

                        private static void Press(Button button)
                        {
                            if (button != null && button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                        }
                    }
                    ```

                    ```
                    using System.IO;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class MainMenu : MonoBehaviour
                    {
                        [SerializeField] private GameObject[] _panels;
                        [SerializeField] private GameObject _titlePanel;
                        [SerializeField] private GameObject _settingsPanel;
                        [SerializeField] private GameObject _namePanel;
                        [SerializeField] private Button _newGameButton;
                        [SerializeField] private Button _continueButton;
                        [SerializeField] private Button _settingsButton;
                        [SerializeField] private Button _quitButton;
                        [SerializeField] private Button _backButton;
                        [SerializeField] private TMP_InputField _nameField;
                        [SerializeField] private TextMeshProUGUI _nameMessage;
                        [SerializeField] private RoomScreen _room;
                        [SerializeField] private string _savePath = "save.txt";

                        void Start()
                        {
                            if (_newGameButton == null || _continueButton == null || _settingsButton == null || _quitButton == null || _backButton == null || _nameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            _newGameButton.onClick.AddListener(() => Show(_namePanel));
                            _continueButton.onClick.AddListener(ContinueGame);
                            _settingsButton.onClick.AddListener(() => Show(_settingsPanel));
                            _quitButton.onClick.AddListener(Quit);
                            _backButton.onClick.AddListener(ShowTitle);
                            _nameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (_continueButton != null)
                            {
                                _continueButton.interactable = File.Exists(_savePath);
                            }

                            Show(_titlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (_nameField == null || _nameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                _nameMessage.text = "A hero needs a name.";
                                return;
                            }

                            _nameField.text = "";
                            _nameMessage.text = "";
                            File.WriteAllText(_savePath, heroName);
                            EnterRoom(heroName, returning: false);
                        }

                        private void ContinueGame()
                        {
                            EnterRoom(File.ReadAllText(_savePath), returning: true);
                        }

                        private void EnterRoom(string heroName, bool returning)
                        {
                            if (_room == null)
                            {
                                Debug.LogError($"{name} has no room. Link one in the Inspector.");
                                return;
                            }

                            Show(_room.gameObject);
                            _room.Enter(heroName, returning);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject open)
                        {
                            foreach (GameObject panel in _panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets holds MessageLog, RoomScreen and MainMenu beside your earlier scripts, each with its meta file, and the Console window has no red errors.
                    """,
                Troubleshooting = """
                    - `The name 'File' does not exist in the current context`: MainMenu is missing `using System.IO;` at the top.
                    - `The type or namespace name 'InputSystem' does not exist`: RoomScreen is missing `using UnityEngine.InputSystem;`, or the Input System package isn't installed (lesson 5.9.8).
                    - You made them in Practice: close it, open Emberfall, and make them there. Practice keeps its own MessageLog, from lesson 5.9.5.
                    """,
            },
            new PcTask
            {
                Id = "5.9.10.pc2",
                Title = "The title and settings panels",
                Steps = """
                    1. In the Project window, open Assets, then Scenes, and double-click Title to open it. In the Hierarchy, right-click Title Screen and choose Delete. In Assets, right-click the TitleScreen script, choose Delete, and click Delete to confirm: the menu takes over its job. The Cellar scene stays in the project with its rats, but the title no longer loads it.
                    2. Choose GameObject > UI (Canvas) > Panel, and rename it Title Panel. Unity makes a Canvas and an EventSystem with it. If the EventSystem's Inspector offers to replace its input module, replace it, as in lesson 5.9.3.
                    3. Right-click Title Panel and choose UI (Canvas) > Text - TextMeshPro. If the TMP Importer opens, click Import TMP Essentials, as in lesson 5.9.1, and close it. Rename the text Title, type Emberfall into its text box, and set Font Size to 72, Width to 600, Height to 100 and Pos Y to 200.
                    4. Right-click Title Panel and choose Create Empty. Rename it Menu, and set Width to 300, Height to 250 and Pos Y to -50. Click Add Component and choose Layout > Vertical Layout Group. Set Spacing to 10, set Child Alignment to Middle Center, and under Child Force Expand, clear the Height box, as in lesson 5.9.4.
                    5. Right-click Menu and choose UI (Canvas) > Button - TextMeshPro, four times. Change their Text (TMP) children to say New game, Continue, Settings and Quit, and rename the buttons to match.
                    6. Click Canvas, then choose GameObject > UI (Canvas) > Panel again, and rename it Settings Panel. In the same way, give it a text called Heading saying Settings, with Font Size 48, Width 600 and Pos Y 150; a text called Words saying Text size and reading speed will go here., with Width 600; and a button labelled Back, with Pos Y -100, renamed Back.
                    7. Save the scene with Ctrl+S.
                    """,
                Expected = """
                    The Hierarchy lists Canvas holding Title Panel, with Title and Menu, and Settings Panel, with Heading, Words and Back, and an EventSystem beside it. Menu holds New game, Continue, Settings and Quit, in that order. The Game view shows both panels on top of each other for now: the menu shows one at a time once it's wired up. Assets no longer holds TitleScreen.
                    """,
                Troubleshooting = """
                    - The texts show as empty boxes, or a pink square: TMP Essentials wasn't imported. Choose Window > TextMeshPro > Import TMP Essential Resources.
                    - The buttons sit on top of each other: Menu has no Vertical Layout Group, or the buttons aren't under Menu. Drag them onto Menu in the Hierarchy.
                    - A red error about TitleScreen after deleting it: a game object still has the missing script. Delete Title Screen from the Hierarchy too, and save.
                    """,
            },
            new PcTask
            {
                Id = "5.9.10.pc3",
                Title = "The name and room panels",
                Steps = """
                    1. Click Canvas and choose GameObject > UI (Canvas) > Panel. Rename it Name Panel. Give it a text called Heading saying Who are you?, with Font Size 48, Width 600 and Pos Y 150.
                    2. Right-click Name Panel and choose UI (Canvas) > Input Field - TextMeshPro. Rename it Name Field and set its Width to 400. Open it, then Text Area, click Placeholder, and change its text from Enter text... to Your name.
                    3. Give Name Panel one more text, called Message, with Width 600 and Pos Y -80, and delete the words in its text box, so it starts empty.
                    4. Click Canvas and make one more panel, Room Panel. Give it a text called Heading saying The Old Cellar, with Font Size 48, Width 600 and Pos Y 200, and an empty text called Status, with Width 600 and Pos Y 140.
                    5. Right-click Room Panel and choose UI (Canvas) > Scroll View. Set its Width to 800 and Height to 250, and clear Horizontal in its Scroll Rect. Set up its Content as in lesson 5.9.5: a Vertical Layout Group with Control Child Size's Width and Height ticked and Child Force Expand's Height cleared, and a Content Size Fitter with Vertical Fit set to Preferred Size.
                    6. Choose GameObject > UI (Canvas) > Text - TextMeshPro, rename it Line, and set its Font Size to 24 and its text to nothing. Drag it from the Hierarchy into Assets/Prefabs, then delete it from the Hierarchy.
                    7. Right-click Room Panel and choose Create Empty. Rename it Exits, and set Width to 600, Height to 60 and Pos Y to -200. Add Component > Layout > Horizontal Layout Group, with Spacing 20 and Child Alignment Middle Center. Right-click Exits and add three buttons, labelled N. North, E. East and Esc. Menu, and renamed North, East and Menu.
                    8. Add MessageLog to Scroll View. Drag Scroll View onto its Scroll box, and the Line prefab from Assets/Prefabs onto Line Prefab.
                    9. Add RoomScreen to Room Panel. Drag Status onto its Status Text box, Scroll View onto Log, and North, East and Menu onto the three button boxes. Save the scene.
                    """,
                Expected = """
                    Canvas holds four panels, in order: Title Panel, Settings Panel, Name Panel and Room Panel. Name Panel holds Heading, Name Field and Message; Room Panel holds Heading, Status, Scroll View and Exits, with North, East and Menu under Exits. Assets/Prefabs holds Line. Scroll View's Message Log shows Max Lines 4, and Room Panel's Room Screen has every box filled but Menu, which the next task fills.
                    """,
                Troubleshooting = """
                    - A new panel went inside another panel: the old one was selected when you chose the menu. Drag the new one onto Canvas in the Hierarchy.
                    - The Log box won't take Scroll View: the box wants a MessageLog, so Scroll View needs that script. Add it first.
                    - The Line Prefab box won't take Line: drag it from Assets/Prefabs, not from the Hierarchy, and check it has a TextMeshPro - Text (UI) component.
                    """,
            },
            new PcTask
            {
                Id = "5.9.10.pc4",
                Title = "Wire the menu and play",
                Steps = """
                    1. Click Canvas. In its Canvas Scaler, set UI Scale Mode to Scale With Screen Size, Reference Resolution to 1920 and 1080, Screen Match Mode to Match Width Or Height, and Match to 0.5, as in lesson 5.9.9.
                    2. Add the MainMenu script to Canvas. Click the + under Panels four times, and drag Title Panel, Settings Panel, Name Panel and Room Panel onto Elements 0 to 3. Drag Title Panel, Settings Panel and Name Panel onto their own boxes too; New game, Continue, Settings, Quit and Back onto the five button boxes; Name Field onto Name Field; Name Panel's Message onto Name Message; and Room Panel onto Room.
                    3. Click Room Panel, and drag Canvas onto its Menu box.
                    4. Clear the tick boxes beside Settings Panel, Name Panel and Room Panel at the top of their Inspectors, so only the title shows while you work. Save the scene.
                    5. Open Boot, make sure Clear on Play is on in the Console window, and press Play. Click Settings, then Back. Click New game, click the name field and press Enter without typing, then type your hero's name and press Enter.
                    6. In the cellar, click East. Then press N three times, watching the log, and press Escape. On the title, click Continue, then Menu, then Quit, and stop.
                    7. Press Play again, and look at Continue before you stop.
                    """,
                Expected = """
                    The Console window shows Boot's lines, ending `Scene loaded: Title`. The title shows New game, Continue greyed out, Settings and Quit. An empty name gives `A hero needs a name.`; a real one opens the cellar's screen with your name and 30/30 health in the status line, two lines in the log, and the exits along the bottom. Each N adds the rubble line, and once there are more than four lines, the oldest goes. Escape goes back to the title, where Continue now works, and Continue opens the cellar with `returns to the Old Cellar.` Quit logs `Farewell.`, but the game goes on: the Editor ignores Application.Quit (lesson 5.4.3). On the second play, Continue works from the start: the name is in save.txt, in Emberfall's own folder, beside Assets.
                    """,
                Troubleshooting = """
                    - Two screens show at once: a panel is missing from Panels, so Show never switches it off. Add it.
                    - N and Escape do nothing: the Game view doesn't have the keyboard. Click inside it once, then press the keys.
                    - Continue works on the very first play: save.txt is left from an earlier one. Stop playing, delete save.txt from Emberfall's folder in File Explorer, and play again.
                    """,
            },
            new PcTask
            {
                Id = "5.9.10.pc5",
                Title = "Commit and push",
                Steps = """
                    1. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    2. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add the title screen, main menu and the cellar's screen"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The first git status lists, as untracked, MessageLog.cs, RoomScreen.cs, MainMenu.cs and the Line prefab, each with its .meta file, and the TextMesh Pro folder if TMP Essentials was imported into Emberfall now. It lists TitleScreen.cs and its .meta as deleted, the Title scene as modified, and save.txt as untracked. The second lists everything in Assets under Changes to be committed, while save.txt stays untracked: it's the player's save, not part of the game. git push ends with `main -> main`, and git log --oneline shows the new commit at the top.
                    """,
                Troubleshooting = """
                    - A .cs, .prefab or .unity file is listed without its .meta file: Unity hasn't finished saving. Switch to Unity, choose File > Save Project, and add again.
                    - save.txt is under Changes to be committed: you added more than Assets. Type `git restore --staged save.txt` to take it back out before you commit (lesson 5.2.3).
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.9.10.d1",
                Prompt = """
                    From the very first screen, the cellar's heading and exits show under the title, numbered 4 to 6, and they never go away, whichever screen is open. Fix it so the screens show one at a time, and it prints:

                    ```text
                    == Emberfall ==
                    [1] New game
                    [-] Continue
                    [2] Settings
                    [3] Quit

                    -- Who are you? --
                    [1] Your name:

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla climbs down into the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    [1] N. North  [2] E. East  [3] Esc. Menu

                    == Emberfall ==
                    [1] New game
                    [2] Continue
                    [3] Settings
                    [4] Quit

                    -- The Old Cellar --
                    Ayla: 30/30 health
                    Ayla returns to the Old Cellar.
                    Barrels line the damp walls. Exits: north, east.
                    [1] N. North  [2] E. East  [3] Esc. Menu

                    == Emberfall ==
                    [1] New game
                    [2] Continue
                    [3] Settings
                    [4] Quit
                    Farewell.
                    ```
                    """,
                BrokenCode = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    GameObject namePanel = AddPanel("Name Panel");
                    AddHeading(namePanel.transform, "Who are you?");
                    TMP_InputField nameField = AddChild<TMP_InputField>(namePanel.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    TextMeshProUGUI nameMessage = AddChild<TextMeshProUGUI>(namePanel.transform, "Message");

                    GameObject roomPanel = AddPanel("Room Panel");
                    AddHeading(roomPanel.transform, "The Old Cellar");
                    TextMeshProUGUI status = AddChild<TextMeshProUGUI>(roomPanel.transform, "Status");
                    ScrollRect scroll = AddChild<ScrollRect>(roomPanel.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 4;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(roomPanel.transform, "Exits");
                    Button north = AddButton(exits.transform, "N. North");
                    Button east = AddButton(exits.transform, "E. East");
                    Button roomMenu = AddButton(exits.transform, "Esc. Menu");
                    RoomScreen room = roomPanel.AddComponent<RoomScreen>();
                    room.StatusText = status;
                    room.Log = log;
                    room.NorthButton = north;
                    room.EastButton = east;
                    room.MenuButton = roomMenu;

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel, namePanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NamePanel = namePanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;
                    menu.NameField = nameField;
                    menu.NameMessage = nameMessage;
                    menu.Room = room;
                    room.Menu = menu;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps =
                    [
                        newGame.onClick.Invoke,
                        () => Submit(nameField, "Ayla"),
                        roomMenu.onClick.Invoke,
                        continueGame.onClick.Invoke,
                        roomMenu.onClick.Invoke,
                        quit.onClick.Invoke,
                    ];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

                    void Submit(TMP_InputField field, string words)
                    {
                        field.text = words;
                        field.onSubmit.Invoke(field.text);
                    }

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

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }

                        public void Clear()
                        {
                            while (_lines.Count > 0)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }
                        }
                    }

                    public class RoomScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public MessageLog? Log;
                        public Button? NorthButton;
                        public Button? EastButton;
                        public Button? MenuButton;
                        public MainMenu? Menu;

                        private string _heroName = "";

                        void Start()
                        {
                            if (NorthButton == null || EastButton == null || MenuButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three buttons.");
                                return;
                            }

                            NorthButton.onClick.AddListener(() => Go("north"));
                            EastButton.onClick.AddListener(() => Go("east"));
                            MenuButton.onClick.AddListener(BackToMenu);
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.nKey.wasPressedThisFrame)
                            {
                                Press(NorthButton);
                            }
                            else if (keyboard.eKey.wasPressedThisFrame)
                            {
                                Press(EastButton);
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Press(MenuButton);
                            }
                        }

                        public void Enter(string heroName, bool returning)
                        {
                            if (StatusText == null || Log == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its status text and its log.");
                                return;
                            }

                            _heroName = heroName;
                            StatusText.text = $"{heroName}: 30/30 health";
                            Log.Clear();
                            Log.Add(returning ? $"{heroName} returns to the Old Cellar." : $"{heroName} climbs down into the Old Cellar.");
                            Log.Add("Barrels line the damp walls. Exits: north, east.");
                        }

                        private void Go(string direction)
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            Log.Add(direction switch
                            {
                                "north" => $"{_heroName} tries the stairs, but rubble blocks the way.",
                                "east" => $"{_heroName} peers into a tunnel. It's too dark without a torch.",
                                _ => $"{_heroName} can't go {direction}.",
                            });
                        }

                        private void BackToMenu()
                        {
                            if (Menu != null)
                            {
                                Menu.ShowTitle();
                            }
                        }

                        private static void Press(Button? button)
                        {
                            if (button != null && button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                        }
                    }

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public GameObject? NamePanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? NameMessage;
                        public RoomScreen? Room;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null || NameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Show(NamePanel));
                            ContinueButton.onClick.AddListener(ContinueGame);
                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            NameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (NameField == null || NameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                NameMessage.text = "A hero needs a name.";
                                return;
                            }

                            NameField.text = "";
                            NameMessage.text = "";
                            File.WriteAllText(SavePath, heroName);
                            EnterRoom(heroName, returning: false);
                        }

                        private void ContinueGame()
                        {
                            EnterRoom(File.ReadAllText(SavePath), returning: true);
                        }

                        private void EnterRoom(string heroName, bool returning)
                        {
                            if (Room == null)
                            {
                                Debug.LogError($"{name} has no room. Link one in the Inspector.");
                                return;
                            }

                            Show(Room.gameObject);
                            Room.Enter(heroName, returning);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "== Emberfall ==\n[1] New game\n[-] Continue\n[2] Settings\n[3] Quit\n\n-- Who are you? --\n[1] Your name:\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla climbs down into the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\n[1] N. North  [2] E. East  [3] Esc. Menu\n\n== Emberfall ==\n[1] New game\n[2] Continue\n[3] Settings\n[4] Quit\n\n-- The Old Cellar --\nAyla: 30/30 health\nAyla returns to the Old Cellar.\nBarrels line the damp walls. Exits: north, east.\n[1] N. North  [2] E. East  [3] Esc. Menu\n\n== Emberfall ==\n[1] New game\n[2] Continue\n[3] Settings\n[4] Quit\nFarewell.",
                Hint = "Every panel MainMenu switches has to be in its Panels list. Which panel is missing?",
                Solution = """
                    // Emberfall: the title screen and main menu
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();

                    GameObject titlePanel = AddPanel("Title Panel");
                    TextMeshProUGUI title = AddChild<TextMeshProUGUI>(titlePanel.transform, "Title");
                    title.text = "Emberfall";
                    title.fontSize = 72;
                    VerticalLayoutGroup menuColumn = AddChild<VerticalLayoutGroup>(titlePanel.transform, "Menu");
                    Button newGame = AddButton(menuColumn.transform, "New game");
                    Button continueGame = AddButton(menuColumn.transform, "Continue");
                    Button settings = AddButton(menuColumn.transform, "Settings");
                    Button quit = AddButton(menuColumn.transform, "Quit");

                    GameObject settingsPanel = AddPanel("Settings Panel");
                    AddHeading(settingsPanel.transform, "Settings");
                    AddChild<TextMeshProUGUI>(settingsPanel.transform, "Words").text = "Text size and reading speed will go here.";
                    Button back = AddButton(settingsPanel.transform, "Back");

                    GameObject namePanel = AddPanel("Name Panel");
                    AddHeading(namePanel.transform, "Who are you?");
                    TMP_InputField nameField = AddChild<TMP_InputField>(namePanel.transform, "Name Field");
                    TextMeshProUGUI placeholder = AddChild<TextMeshProUGUI>(nameField.transform, "Placeholder");
                    placeholder.text = "Your name";
                    nameField.placeholder = placeholder;
                    TextMeshProUGUI nameMessage = AddChild<TextMeshProUGUI>(namePanel.transform, "Message");

                    GameObject roomPanel = AddPanel("Room Panel");
                    AddHeading(roomPanel.transform, "The Old Cellar");
                    TextMeshProUGUI status = AddChild<TextMeshProUGUI>(roomPanel.transform, "Status");
                    ScrollRect scroll = AddChild<ScrollRect>(roomPanel.transform, "Scroll View");
                    scroll.content = AddChild<VerticalLayoutGroup>(scroll.transform, "Content").transform;
                    MessageLog log = scroll.gameObject.AddComponent<MessageLog>();
                    log.Scroll = scroll;
                    log.LinePrefab = GameObject.CreatePrefab("Line").AddComponent<TextMeshProUGUI>();
                    log.MaxLines = 4;
                    HorizontalLayoutGroup exits = AddChild<HorizontalLayoutGroup>(roomPanel.transform, "Exits");
                    Button north = AddButton(exits.transform, "N. North");
                    Button east = AddButton(exits.transform, "E. East");
                    Button roomMenu = AddButton(exits.transform, "Esc. Menu");
                    RoomScreen room = roomPanel.AddComponent<RoomScreen>();
                    room.StatusText = status;
                    room.Log = log;
                    room.NorthButton = north;
                    room.EastButton = east;
                    room.MenuButton = roomMenu;

                    MainMenu menu = canvas.gameObject.AddComponent<MainMenu>();
                    menu.Panels = [titlePanel, settingsPanel, namePanel, roomPanel];
                    menu.TitlePanel = titlePanel;
                    menu.SettingsPanel = settingsPanel;
                    menu.NamePanel = namePanel;
                    menu.NewGameButton = newGame;
                    menu.ContinueButton = continueGame;
                    menu.SettingsButton = settings;
                    menu.QuitButton = quit;
                    menu.BackButton = back;
                    menu.NameField = nameField;
                    menu.NameMessage = nameMessage;
                    menu.Room = room;
                    room.Menu = menu;

                    new GameObject("Playtest").AddComponent<Playtest>().Steps =
                    [
                        newGame.onClick.Invoke,
                        () => Submit(nameField, "Ayla"),
                        roomMenu.onClick.Invoke,
                        continueGame.onClick.Invoke,
                        roomMenu.onClick.Invoke,
                        quit.onClick.Invoke,
                    ];
                    Application.Run();

                    GameObject AddPanel(string name) => AddChild<Image>(canvas.transform, name).gameObject;

                    void AddHeading(Transform parent, string words)
                    {
                        TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(parent, "Heading");
                        heading.text = words;
                        heading.fontSize = 48;
                    }

                    void Submit(TMP_InputField field, string words)
                    {
                        field.text = words;
                        field.onSubmit.Invoke(field.text);
                    }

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

                    public class MessageLog : MonoBehaviour
                    {
                        public ScrollRect? Scroll;
                        public TextMeshProUGUI? LinePrefab;
                        public int MaxLines = 3;

                        private readonly Queue<TextMeshProUGUI> _lines = new();

                        public void Add(string message)
                        {
                            if (Scroll == null || Scroll.content == null || LinePrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its scroll view and its line prefab.");
                                return;
                            }

                            TextMeshProUGUI line = Instantiate(LinePrefab, Scroll.content);
                            line.text = message;
                            _lines.Enqueue(line);
                            if (_lines.Count > MaxLines)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }

                            Canvas.ForceUpdateCanvases();
                            Scroll.verticalNormalizedPosition = 0f;
                        }

                        public void Clear()
                        {
                            while (_lines.Count > 0)
                            {
                                Destroy(_lines.Dequeue().gameObject);
                            }
                        }
                    }

                    public class RoomScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public MessageLog? Log;
                        public Button? NorthButton;
                        public Button? EastButton;
                        public Button? MenuButton;
                        public MainMenu? Menu;

                        private string _heroName = "";

                        void Start()
                        {
                            if (NorthButton == null || EastButton == null || MenuButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its three buttons.");
                                return;
                            }

                            NorthButton.onClick.AddListener(() => Go("north"));
                            EastButton.onClick.AddListener(() => Go("east"));
                            MenuButton.onClick.AddListener(BackToMenu);
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.nKey.wasPressedThisFrame)
                            {
                                Press(NorthButton);
                            }
                            else if (keyboard.eKey.wasPressedThisFrame)
                            {
                                Press(EastButton);
                            }
                            else if (keyboard.escapeKey.wasPressedThisFrame)
                            {
                                Press(MenuButton);
                            }
                        }

                        public void Enter(string heroName, bool returning)
                        {
                            if (StatusText == null || Log == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its status text and its log.");
                                return;
                            }

                            _heroName = heroName;
                            StatusText.text = $"{heroName}: 30/30 health";
                            Log.Clear();
                            Log.Add(returning ? $"{heroName} returns to the Old Cellar." : $"{heroName} climbs down into the Old Cellar.");
                            Log.Add("Barrels line the damp walls. Exits: north, east.");
                        }

                        private void Go(string direction)
                        {
                            if (Log == null)
                            {
                                return;
                            }

                            Log.Add(direction switch
                            {
                                "north" => $"{_heroName} tries the stairs, but rubble blocks the way.",
                                "east" => $"{_heroName} peers into a tunnel. It's too dark without a torch.",
                                _ => $"{_heroName} can't go {direction}.",
                            });
                        }

                        private void BackToMenu()
                        {
                            if (Menu != null)
                            {
                                Menu.ShowTitle();
                            }
                        }

                        private static void Press(Button? button)
                        {
                            if (button != null && button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                        }
                    }

                    public class MainMenu : MonoBehaviour
                    {
                        public GameObject[] Panels = [];
                        public GameObject? TitlePanel;
                        public GameObject? SettingsPanel;
                        public GameObject? NamePanel;
                        public Button? NewGameButton;
                        public Button? ContinueButton;
                        public Button? SettingsButton;
                        public Button? QuitButton;
                        public Button? BackButton;
                        public TMP_InputField? NameField;
                        public TextMeshProUGUI? NameMessage;
                        public RoomScreen? Room;
                        public string SavePath = "save.txt";

                        void Start()
                        {
                            if (NewGameButton == null || ContinueButton == null || SettingsButton == null || QuitButton == null || BackButton == null || NameField == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its five buttons and its name field.");
                                return;
                            }

                            NewGameButton.onClick.AddListener(() => Show(NamePanel));
                            ContinueButton.onClick.AddListener(ContinueGame);
                            SettingsButton.onClick.AddListener(() => Show(SettingsPanel));
                            QuitButton.onClick.AddListener(Quit);
                            BackButton.onClick.AddListener(ShowTitle);
                            NameField.onSubmit.AddListener(ConfirmName);
                            ShowTitle();
                        }

                        public void ShowTitle()
                        {
                            if (ContinueButton != null)
                            {
                                ContinueButton.interactable = File.Exists(SavePath);
                            }

                            Show(TitlePanel);
                        }

                        private void ConfirmName(string typed)
                        {
                            if (NameField == null || NameMessage == null)
                            {
                                return;
                            }

                            string heroName = typed.Trim();
                            if (heroName.Length == 0)
                            {
                                NameMessage.text = "A hero needs a name.";
                                return;
                            }

                            NameField.text = "";
                            NameMessage.text = "";
                            File.WriteAllText(SavePath, heroName);
                            EnterRoom(heroName, returning: false);
                        }

                        private void ContinueGame()
                        {
                            EnterRoom(File.ReadAllText(SavePath), returning: true);
                        }

                        private void EnterRoom(string heroName, bool returning)
                        {
                            if (Room == null)
                            {
                                Debug.LogError($"{name} has no room. Link one in the Inspector.");
                                return;
                            }

                            Show(Room.gameObject);
                            Room.Enter(heroName, returning);
                        }

                        private void Quit()
                        {
                            Debug.Log("Farewell.");
                            Application.Quit();
                        }

                        private void Show(GameObject? open)
                        {
                            foreach (GameObject panel in Panels)
                            {
                                panel.SetActive(panel == open);
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Action[] Steps = [];

                        IEnumerator Start()
                        {
                            foreach (Action step in Steps)
                            {
                                yield return null;
                                step();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does MainMenu work out Continue's interactable in ShowTitle, rather than once in Start?",
                null,
                ["So it's right every time the title is shown: once a game is saved, Continue comes alive", "Because Start can't set interactable", "So the button is never greyed out", "Because File.Exists only works in ShowTitle"],
                0,
                "A value set once never changes by itself. Working it out where the title is shown keeps the screen in step with the game."),
            new QuizQuestion(
                "The room's shortcuts are read in RoomScreen's Update, on the Room Panel. Why there, and not in MainMenu?",
                null,
                ["A hidden panel's scripts don't run, so N can't walk north while the player types a name", "MainMenu can't read the keyboard", "Update only runs on panels", "So the keys work on every screen"],
                0,
                "SetActive(false) stops the panel's scripts too. Putting a screen's keys on that screen means they only work while it's open."),
            new QuizQuestion(
                "In the playtest's Steps, what does `newGame.onClick.Invoke` (with no brackets) put in the array?",
                null,
                ["The method itself, as an Action, called when that step's turn comes", "The result of pressing New game", "A copy of the button", "Nothing: it presses the button straight away"],
                0,
                "Without brackets, it's a method group: the method, handed over to be called later. With brackets it would be a call, which gives back nothing to store."),
            new QuizQuestion(
                "Why does Enter clear the log before adding the arrival lines?",
                null,
                ["So a second visit starts afresh, rather than under the last visit's lines", "Because the log can only hold two lines", "Because Destroy needs an empty log", "So the scroll view stays at the top"],
                0,
                "Without Clear, continuing would add the arrival lines under whatever the last visit left in the log."),
            new QuizQuestion(
                "Every check of the project starts with Continue greyed out. Why?",
                null,
                ["Each check runs in a fresh, empty folder, so there's no save.txt until the program writes one", "Checks can't read files", "Continue is always greyed out on a phone", "Because the playtest presses Quit"],
                0,
                "A lesson's runs start in an empty folder (lesson 4.7.2), so the first title never has a save to continue."),
        ],
        RecapCards =
        [
            new RecapCard("5.9.10.c1", "How do you plan a game's screens?", "Draw each screen as a box with its texts and buttons, and an arrow from each button to the screen it opens: those are your panels, buttons and listeners."),
            new RecapCard("5.9.10.c2", "Where should a button's interactable, such as Continue's, be worked out?", "Where its screen is shown, every time, from the game's state, so the screen keeps up as the game changes."),
            new RecapCard("5.9.10.c3", "Why put a screen's keyboard shortcuts in a script on that screen's panel?", "A hidden panel's scripts don't run, so its keys only work while that screen is open."),
        ],
    };
}
