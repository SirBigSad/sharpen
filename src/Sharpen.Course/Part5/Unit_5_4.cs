namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.4, MonoBehaviour scripts: a script's life, for someone who has finished Parts 1 to 4 and units 5.1 to 5.3.
/// Unity messages, called by name rather than overridden, so a misspelt one silently never runs, and private by habit;
/// Awake (when the script is made, even if disabled) and Start (before its first Update, once enabled); Update once a
/// frame, with Time.frameCount, Application.targetFrameRate and Application.Quit; Time.time and Time.deltaTime, and
/// frame-rate independence (timeScale and pausing wait for lesson 6.1.5); OnEnable and OnDisable, with subscribing to a
/// C# event in OnEnable and unsubscribing in OnDisable; OnDestroy, which also runs when the game ends; the whole
/// execution order with LateUpdate and OnApplicationQuit, FixedUpdate in words only, and Unity's Script Execution Order
/// setting in words, as Sharpen Engine has no [DefaultExecutionOrder]; why scripts have no constructors, with rules in
/// plain classes; Unity's fake null after Destroy, and the checks that do and don't see it (Sharpen Engine doesn't throw
/// Unity's MissingReferenceException, so the lesson says so); and scripts that talk through references, public methods
/// and events, with GetComponentInChildren. It ends with a torch that burns down while a lantern listens, built in
/// Emberfall's Unity project and committed to Git.
///
/// On the phone, AddComponent runs Awake and OnEnable before it returns, so values the set-up lines hand over arrive
/// after them and before Start; the lessons say so wherever it matters. Timings are chosen so no float sum lands on a
/// frame boundary at 30 frames a second. Every program that logs from more than one script either has a cause-and-effect
/// order or says that Unity promises none. Unity code in PC tasks keeps to C# 9, without nullable annotations, and calls
/// enabled = false where the phone's version relies on Application.Quit, which the Editor ignores.
/// </summary>
internal static class Unit_5_4
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        HowUnityRunsYourScripts(),
        AwakeAndStart(),
        UpdateOnceAFrame(),
        TimeAndDeltaTime(),
        OnEnableAndOnDisable(),
        OnDestroyLastWords(),
        TheOrderUnityCallsThings(),
        WhyScriptsHaveNoConstructors(),
        UnitysNullDestroyedObjects(),
        ScriptsThatTalkToEachOther(),
        ProjectTheTorchThatBurnsDown(),
    ];

    private static LessonContent HowUnityRunsYourScripts() => new()
    {
        LessonId = "5.4.1",
        Concept = """
            Since lesson 5.1.6 you've written `void Start()`, and Unity has called it. You never call it yourself, and it isn't an override. This lesson is how Unity finds it, and why one wrong letter makes a script quietly do nothing.

            A **Unity message** is a method Unity calls by its name if a script has one, such as Start or Update. Nothing overrides it: Unity looks for it. If the script has a method with that exact name, Unity calls it at the right moment; if not, Unity skips it.

            The **script lifecycle** is the moments Unity calls a script's methods, from when it's made, all through play, to when it's destroyed. Each moment has its message:

            - Awake, when the script is made.
            - OnEnable, each time it's switched on.
            - Start, once, before it does its first work.
            - Update, once every small step of the running game.
            - OnDisable, each time it's switched off.
            - OnDestroy, when it's destroyed.

            This unit takes them one lesson at a time. They all work the way Start does, so Start is enough to see how.

            **Why you'd want it.** A script writes only the moments it cares about. A signpost that speaks once when the game starts needs a Start and nothing else; a torch that burns down needs Update; a script that tidies up after itself needs OnDestroy. Unity calls what's there and skips what isn't.

            Think of a town crier calling out names at the market gate. Everyone whose name is called steps forward. Someone who wrote "Bornm" on the list instead of "Brom" never hears their name, and nobody tells them why.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Lamp").AddComponent<Lamp>();
            Application.Run();

            public class Lamp : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log("The lamp is lit.");
                }

                void Strat()
                {
                    Debug.Log("This line never appears.");
                }
            }
            ```

            ```text
            The lamp is lit.
            ```

            **Piece by piece:**

            - Start is a name Unity knows. Unity looks for a method with exactly that name and no parameters, finds it, and calls it when the game starts.
            - Strat is a perfectly good C# method, so there's no error and no warning. But it isn't a name Unity knows, and nothing else calls it, so it never runs.
            - Neither method says public, so both are private (lesson 2.2.1). Unity calls Start all the same, because it doesn't call it the way your code calls a method: it finds it by its name.

            **Not an override.** You met virtual and override in lesson 2.8.5. MonoBehaviour has no virtual Start for you to override, so you write it as an ordinary method. Write `override` in front, and it doesn't compile.

            **Private is the habit.** Write messages with no access modifier, as Unity's own examples do. They're for Unity to call, not other scripts. A method you want other scripts to call is public, and lesson 5.4.10 shows how scripts call each other.

            **Exact names.** C# is case-sensitive, and so is Unity's search: Start, not start; OnEnable, not OnEnabled. And a message has nothing in its brackets.

            **The rules:**

            1. A Unity message is an ordinary method with a name Unity knows. Unity calls it if the script has it.
            2. Spell it exactly, with no parameters.
            3. Write it with no access modifier, so it's private, and never with override.
            4. Unity calls the messages; your own code calls everything else.
            5. When a script does nothing, check its messages' spelling first.

            **Common mistakes:**

            - A misspelt message, such as `void Strat()` or `void start()`. There's no error, and it never runs.
            - `public override void Start()`: **CS0115**, 'Lamp.Start()': no suitable method found to override.
            - Calling a message from somewhere else, such as `lamp.Start();` in the set-up lines: **CS0122**, 'Lamp.Start()' is inaccessible due to its protection level. Unity calls it; you don't.
            """,
        UnderTheHood = """
            **How Unity finds them.** When it loads your scripts, Unity looks through each script class for the message names it knows, and notes which ones that class has. From then on, it calls only those. A script with no Update is never called each frame at all. An empty Update is still called every frame, doing nothing, so delete any you don't use: Unity's template for a new script comes with an empty Start and Update.

            **On your phone.** Sharpen Engine does the same with what .NET calls reflection: code that looks inside a type while the program runs, such as finding a class's method by its name. The first time it meets a script class, it asks the class for a method called Awake, one called Start, and so on, public or private, with no parameters, and remembers the answers.

            **Why nothing warns you.** The compiler checks that every method you call exists. Nobody calls Strat, and a method nobody calls is allowed, so there's nothing to complain about. An IDE set up for Unity, such as Rider or Visual Studio with Unity's tools, knows the message names and marks the methods Unity will call, and it may grey out a private method nothing calls, such as Strat. That's the only hint you get.
            """,
        Examples =
        [
            new WorkedExample(
                "Found by its name",
                """
                using Sharpen.Engine;

                new GameObject("Lamp").AddComponent<Lamp>();
                Application.Run();

                public class Lamp : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("The lamp is lit.");
                    }

                    void Strat()
                    {
                        Debug.Log("This line never appears.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The lamp is lit.
                ```

                Unity calls Start because its name is one Unity looks for. Strat compiles, but it's just a method of the class that nothing calls.

                **Try this:** change `Start` to `start`, with a small s, and run it. Nothing is logged, and there's no error. Change it back.
                """),
            new WorkedExample(
                "A message calls your own methods",
                """
                using Sharpen.Engine;

                new GameObject("Shrine").AddComponent<Shrine>();
                Application.Run();

                public class Shrine : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"You kneel at the {name}.");
                        Bless("Ayla", 3);
                        Bless("Brom", 1);
                    }

                    private void Bless(string hero, int days)
                    {
                        string unit = days == 1 ? "day" : "days";
                        Debug.Log($"{hero} is blessed for {days} {unit}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                You kneel at the Shrine.
                Ayla is blessed for 3 days.
                Brom is blessed for 1 day.
                ```

                Unity calls Start, and Start calls Bless twice. Bless is a method of your own, with parameters, which Unity knows nothing about: only your code calls it. That's the usual shape of a script: a few messages Unity calls, and methods of your own that they use.

                **Try this:** add a third blessing, for `Cora`, for 7 days.
                """),
            new WorkedExample(
                "Finding by name, in plain C#",
                """
                Dictionary<string, Action> lamp = new()
                {
                    ["Start"] = () => Console.WriteLine("The lamp is lit."),
                    ["Strat"] = () => Console.WriteLine("This never runs."),
                };

                Send(lamp, "Awake");
                Send(lamp, "Start");
                Send(lamp, "Update");

                void Send(Dictionary<string, Action> script, string message)
                {
                    if (script.TryGetValue(message, out Action? method))
                    {
                        method();
                    }
                }
                """,
                """
                This prints:

                ```text
                The lamp is lit.
                ```

                This is a model of what Unity does, with no Unity in it. The lamp is a dictionary from a method's name to the method (lesson 3.2.1, with Actions from lesson 3.5.4). Send looks a message up by its name and runs it if it's there. The lamp has no Awake and no Update, so those two are skipped without a word, and nobody ever asks for Strat. A real engine finds the methods in your class instead of in a dictionary, but the idea is the same: a name it doesn't ask for is never run.

                **Try this:** add `Send(lamp, "Strat");` at the end. Now Strat runs, because something finally asked for it by that name.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Herald").AddComponent<Herald>();
                Application.Run();

                public class Herald : MonoBehaviour
                {
                    void start()
                    {
                        Debug.Log("Hear ye!");
                    }

                    void Start()
                    {
                        Debug.Log("Make way!");
                    }
                }
                """,
                "What does this print?",
                ["Make way!", "Hear ye!, then Make way!", "Hear ye!", "Nothing: it doesn't compile, because two methods are called Start"],
                0,
                "Names are case-sensitive, so start and Start are two different methods. Unity calls Start; nothing calls start."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Watchtower").AddComponent<Watch>();
                Application.Run();

                public class Watch : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("The watch begins.");
                        Report();
                        Report();
                    }

                    private void Report()
                    {
                        Debug.Log("All quiet.");
                    }
                }
                """,
                "What does this print?",
                ["The watch begins., then All quiet. twice", "The watch begins. only", "All quiet. twice, then The watch begins.", "The watch begins., then All quiet. once"],
                0,
                "Unity calls Start once. Start calls Report twice, and each call logs a line."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Bell").AddComponent<Bell>();
                Application.Run();

                public class Bell : MonoBehaviour
                {
                    public override void Start()
                    {
                        Debug.Log("Dong.");
                    }
                }
                """,
                "What happens when you run this?",
                ["It doesn't compile: CS0115, no suitable method found to override", "It prints Dong.", "It prints nothing, with no error", "It prints Dong. twice"],
                0,
                "MonoBehaviour has no virtual Start to override. A message is an ordinary method that Unity finds by its name."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Draw some water",
                Prompt = """
                    The Well script has two methods, but Unity only calls one of them, so only the first line is logged. Make Start call DrawWater after its own line, so the program logs:

                    ```text
                    You find an old well.
                    You draw up cold, clear water.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Well").AddComponent<Well>();
                    Application.Run();

                    public class Well : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("You find an old well.");
                        }

                        private void DrawWater()
                        {
                            Debug.Log("You draw up cold, clear water.");
                        }
                    }
                    """,
                ExpectedOutput = "You find an old well.\nYou draw up cold, clear water.",
                MustContain = ["DrawWater();"],
                Hint = "Unity calls Start. Your own methods run only when your code calls them: add a call to DrawWater inside Start.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Well").AddComponent<Well>();
                    Application.Run();

                    public class Well : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("You find an old well.");
                            DrawWater();
                        }

                        private void DrawWater()
                        {
                            Debug.Log("You draw up cold, clear water.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A signpost, from scratch",
                Prompt = """
                    Write a program with a script called `Signpost`, on a game object called `Signpost`. Its Start logs a first line, then calls a private method of its own, `Point(string direction, string place)`, twice. Point logs the direction and the place with a colon between them:

                    ```text
                    The Signpost leans in the wind.
                    North: Ashford
                    South: the Mire
                    ```
                    """,
                ExpectedOutput = "The Signpost leans in the wind.\nNorth: Ashford\nSouth: the Mire",
                MustContain = ["AddComponent<Signpost>()", "Application.Run();", "void Start()", "private void Point(string direction, string place)", "{name}"],
                MustNotContain = ["North: Ashford", "South: the Mire", "The Signpost leans"],
                Hint = "Start logs `$\"The {name} leans in the wind.\"`, then calls `Point(\"North\", \"Ashford\");` and the same for the south. Point logs `$\"{direction}: {place}\"`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Signpost").AddComponent<Signpost>();
                    Application.Run();

                    public class Signpost : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} leans in the wind.");
                            Point("North", "Ashford");
                            Point("South", "the Mire");
                        }

                        private void Point(string direction, string place)
                        {
                            Debug.Log($"{direction}: {place}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A model bell",
                Prompt = """
                    In plain C#, with no Unity, write the `Send` method from the lesson's third example: it looks a message up in a script's dictionary and runs it if it's there. Make a `Dictionary<string, Action>` called `bell`, whose `Awake` prints `The bell is hung.` and whose `Start` prints `The bell rings.`. Then send it `Awake`, `OnEnable`, `Start` and `Update`, in that order:

                    ```text
                    The bell is hung.
                    The bell rings.
                    ```
                    """,
                ExpectedOutput = "The bell is hung.\nThe bell rings.",
                MustContain = ["Dictionary<string, Action> bell", "TryGetValue(", "Send(bell, \"Awake\")", "Send(bell, \"OnEnable\")", "Send(bell, \"Start\")", "Send(bell, \"Update\")"],
                Hint = "Build the dictionary with `[\"Awake\"] = () => Console.WriteLine(\"The bell is hung.\")` and the same for Start. Send does `if (script.TryGetValue(message, out Action? method)) { method(); }`.",
                Solution = """
                    Dictionary<string, Action> bell = new()
                    {
                        ["Awake"] = () => Console.WriteLine("The bell is hung."),
                        ["Start"] = () => Console.WriteLine("The bell rings."),
                    };

                    Send(bell, "Awake");
                    Send(bell, "OnEnable");
                    Send(bell, "Start");
                    Send(bell, "Update");

                    void Send(Dictionary<string, Action> script, string message)
                    {
                        if (script.TryGetValue(message, out Action? method))
                        {
                            method();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A name Unity knows",
                Prompt = """
                    The Gong script logs nothing, because its only method is called Begin, a name Unity never asks for. Rename Begin to the message Unity calls when the game starts, so the program logs:

                    ```text
                    The gong sounds across the valley.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Gong").AddComponent<Gong>();
                    Application.Run();

                    public class Gong : MonoBehaviour
                    {
                        void Begin()
                        {
                            Debug.Log("The gong sounds across the valley.");
                        }
                    }
                    """,
                ExpectedOutput = "The gong sounds across the valley.",
                MustContain = ["void Start()"],
                MustNotContain = ["Begin"],
                Hint = "Unity only calls methods whose names it knows. Which one runs once when the game starts?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Gong").AddComponent<Gong>();
                    Application.Run();

                    public class Gong : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The gong sounds across the valley.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the herald",
                Prompt = """
                    Without looking back, write a program with a script called `Herald` on a game object called `Great Hall`. Its Start goes through the array `["Ayla", "Brom", "Cora"]` with a foreach, calling a private method of its own, `Announce(string guest)`, for each. Announce logs the welcome. After the loop, Start logs the last line, with the hall's name from `name`:

                    ```text
                    Make way for Ayla!
                    Make way for Brom!
                    Make way for Cora!
                    The Great Hall is full.
                    ```
                    """,
                ExpectedOutput = "Make way for Ayla!\nMake way for Brom!\nMake way for Cora!\nThe Great Hall is full.",
                MustContain = ["AddComponent<Herald>()", "void Start()", "foreach", "private void Announce(string guest)", "{name}"],
                MustNotContain = ["Make way for Ayla", "Great Hall is full"],
                Hint = "Start has the array, a foreach calling `Announce(guest);`, and then `Debug.Log($\"The {name} is full.\");`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Great Hall").AddComponent<Herald>();
                    Application.Run();

                    public class Herald : MonoBehaviour
                    {
                        void Start()
                        {
                            string[] guests = ["Ayla", "Brom", "Cora"];
                            foreach (string guest in guests)
                            {
                                Announce(guest);
                            }

                            Debug.Log($"The {name} is full.");
                        }

                        private void Announce(string guest)
                        {
                            Debug.Log($"Make way for {guest}!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Counting what was ignored",
                Prompt = """
                    In plain C#, write a `Send` that gives back a bool: true when the script has the message (after running it), and false when it hasn't. Make a lamp dictionary whose `Start` prints `The lamp is lit.` and whose `Strat` prints `This never runs.`. Send it each message in the array `["Awake", "OnEnable", "Start", "Update"]` with a foreach, counting in a variable called `ignored` the ones it didn't have, and print the count:

                    ```text
                    The lamp is lit.
                    Ignored: 3
                    ```
                    """,
                ExpectedOutput = "The lamp is lit.\nIgnored: 3",
                MustContain = ["bool Send(Dictionary<string, Action> script, string message)", "return true;", "return false;", "ignored++", "foreach"],
                MustNotContain = ["Ignored: 3"],
                Hint = "Inside the foreach, `if (!Send(lamp, message)) { ignored++; }`. Send returns true inside the TryGetValue if, after calling the method, and false after it.",
                Solution = """
                    Dictionary<string, Action> lamp = new()
                    {
                        ["Start"] = () => Console.WriteLine("The lamp is lit."),
                        ["Strat"] = () => Console.WriteLine("This never runs."),
                    };

                    string[] messages = ["Awake", "OnEnable", "Start", "Update"];
                    int ignored = 0;
                    foreach (string message in messages)
                    {
                        if (!Send(lamp, message))
                        {
                            ignored++;
                        }
                    }

                    Console.WriteLine($"Ignored: {ignored}");

                    bool Send(Dictionary<string, Action> script, string message)
                    {
                        if (script.TryGetValue(message, out Action? method))
                        {
                            method();
                            return true;
                        }

                        return false;
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The bell tower",
                Prompt = """
                    Write a program with a script called `BellTower` on a game object called `Bell Tower`. Its Start uses a for loop to call a private method of its own, `Toll(int stroke)`, for strokes 1 to 4. Toll logs the stroke. After the loop, Start logs the last line:

                    ```text
                    Dong (1)
                    Dong (2)
                    Dong (3)
                    Dong (4)
                    The Bell Tower falls silent.
                    ```
                    """,
                ExpectedOutput = "Dong (1)\nDong (2)\nDong (3)\nDong (4)\nThe Bell Tower falls silent.",
                MustContain = ["AddComponent<BellTower>()", "void Start()", "for (", "private void Toll(int stroke)", "{name}"],
                MustNotContain = ["Dong (1)", "Dong (4)", "Bell Tower falls"],
                Hint = "`for (int stroke = 1; stroke <= 4; stroke++) { Toll(stroke); }`, then `Debug.Log($\"The {name} falls silent.\");`. Toll logs `$\"Dong ({stroke})\"`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bell Tower").AddComponent<BellTower>();
                    Application.Run();

                    public class BellTower : MonoBehaviour
                    {
                        void Start()
                        {
                            for (int stroke = 1; stroke <= 4; stroke++)
                            {
                                Toll(stroke);
                            }

                            Debug.Log($"The {name} falls silent.");
                        }

                        private void Toll(int stroke)
                        {
                            Debug.Log($"Dong ({stroke})");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A tiny engine",
                Prompt = """
                    In plain C#, build a small model of how Unity sends messages to every script in a scene. Write a class `Script` with a `Name` set by its constructor, a `Messages` property holding a `Dictionary<string, Action>`, and a method `public bool Receive(string message)` that runs the message and gives back true if the script has it, or gives back false. Then write `Broadcast(List<Script> scripts, string message)`, which sends the message to every script in turn and prints the message and the names of the scripts that answered, joined with `, `, or `nobody`.

                    Make three scripts: a `Lamp` with an `Awake` (`The lamp is filled with oil.`) and a `Start` (`The lamp is lit.`), a `Gate` with a `Start` (`The gate swings open.`), and a `Statue` whose only message is misspelt `Strat` (`The statue speaks.`). Broadcast `Awake`, `Start` and `Update` to the list of all three:

                    ```text
                    The lamp is filled with oil.
                    Awake: Lamp
                    The lamp is lit.
                    The gate swings open.
                    Start: Lamp, Gate
                    Update: nobody
                    ```
                    """,
                ExpectedOutput = "The lamp is filled with oil.\nAwake: Lamp\nThe lamp is lit.\nThe gate swings open.\nStart: Lamp, Gate\nUpdate: nobody",
                MustContain = ["class Script", "Dictionary<string, Action>", "TryGetValue(", "public bool Receive(string message)", "void Broadcast(List<Script> scripts, string message)", "string.Join("],
                MustNotContain = ["Start: Lamp, Gate", "Update: nobody"],
                Hint = "Receive is the bool Send from the last exercise, using its own Messages. Broadcast collects the Name of each script whose Receive gives back true in a `List<string>`, then prints `answered.Count == 0 ? \"nobody\" : string.Join(\", \", answered)` after the message.",
                Solution = """
                    Script lamp = new("Lamp");
                    lamp.Messages["Awake"] = () => Console.WriteLine("The lamp is filled with oil.");
                    lamp.Messages["Start"] = () => Console.WriteLine("The lamp is lit.");

                    Script gate = new("Gate");
                    gate.Messages["Start"] = () => Console.WriteLine("The gate swings open.");

                    Script statue = new("Statue");
                    statue.Messages["Strat"] = () => Console.WriteLine("The statue speaks.");

                    List<Script> scene = [lamp, gate, statue];
                    Broadcast(scene, "Awake");
                    Broadcast(scene, "Start");
                    Broadcast(scene, "Update");

                    void Broadcast(List<Script> scripts, string message)
                    {
                        List<string> answered = [];
                        foreach (Script script in scripts)
                        {
                            if (script.Receive(message))
                            {
                                answered.Add(script.Name);
                            }
                        }

                        string who = answered.Count == 0 ? "nobody" : string.Join(", ", answered);
                        Console.WriteLine($"{message}: {who}");
                    }

                    class Script
                    {
                        public Script(string name)
                        {
                            Name = name;
                        }

                        public string Name { get; }

                        public Dictionary<string, Action> Messages { get; } = new();

                        public bool Receive(string message)
                        {
                            if (Messages.TryGetValue(message, out Action? method))
                            {
                                method();
                                return true;
                            }

                            return false;
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.4.1.pc1",
                Title = "A message, and a slip of the keyboard",
                Steps = """
                    1. Open Practice from Unity Hub. In the Project window, click Assets, choose Assets > Create > Scripting > MonoBehaviour Script, and name it Lamp.
                    2. Open it in your IDE and look at what Unity wrote: a Start and an Update, each with a comment above it, and nothing inside them. Those are the two messages most scripts need.
                    3. Replace everything in the file with the code below, and save.
                    4. In Unity, choose GameObject > Create Empty, name the new game object Lamp, and drag the Lamp script onto it.
                    5. Make sure Clear on Play is on in the Console window. Press Play, read the Console window, and press Play again to stop.
                    6. In your IDE, change `void Start()` to `void start()`, with a small s, and save. Press Play again, read the Console window, and stop.
                    7. Change it back to `void Start()`, and save.

                    ```
                    using UnityEngine;

                    public class Lamp : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The lamp is lit.");
                        }

                        void Strat()
                        {
                            Debug.Log("This line never appears.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first time you play, the Console window shows `The lamp is lit.` once, and never `This line never appears.` With `start`, the Console window shows nothing from the lamp at all, and no error either: the script is there, but Unity has nothing to call. Your IDE may show Strat greyed out, as a private method nothing calls.
                    """,
                Troubleshooting = """
                    - Nothing appears even with Start: check the Lamp game object has the Lamp script in its Inspector, and that you saved the file before pressing Play.
                    - A red error says the script class can't be found: the file name and the class name differ. Both must be Lamp.
                    - Lines from earlier lessons' scripts appear too: they're still in the scene. That's fine; look for the lamp's line among them.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.1.d1",
                Prompt = """
                    This should log `The forge roars to life.`, but it logs nothing at all, and there's no error. Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Forge").AddComponent<Forge>();
                    Application.Run();

                    public class Forge : MonoBehaviour
                    {
                        void Strat()
                        {
                            Debug.Log("The forge roars to life.");
                        }
                    }
                    """,
                ExpectedOutput = "The forge roars to life.",
                Hint = "When a script does nothing and there's no error, read its messages' names letter by letter.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Forge").AddComponent<Forge>();
                    Application.Run();

                    public class Forge : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The forge roars to life.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.1.d2",
                Prompt = """
                    This won't build: **CS0122**, 'Forge.Start()' is inaccessible due to its protection level. Fix it so the game plays and logs:

                    ```text
                    The forge roars to life.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Forge forge = new GameObject("Forge").AddComponent<Forge>();
                    forge.Start();

                    public class Forge : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The forge roars to life.");
                        }
                    }
                    """,
                ExpectedOutput = "The forge roars to life.",
                Hint = "You never call a message: Unity does, once the game plays. What stands for pressing Play on your phone?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Forge").AddComponent<Forge>();
                    Application.Run();

                    public class Forge : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The forge roars to life.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a Unity message?",
                null,
                ["A method Unity calls by its name if a script has one, such as Start", "A line Debug.Log writes to the Console window", "A method a script must override", "An event a script raises"],
                0,
                "Unity looks for methods with names it knows and calls the ones a script has. Nothing is overridden."),
            new QuizQuestion(
                "A script has `void Strat()` and no Start. What happens when the game plays?",
                null,
                ["Nothing: Strat never runs, and there's no error", "A compiler error says Start is missing", "Unity calls Strat, as it's close enough", "A warning appears in the Console window"],
                0,
                "Strat is a valid method that nothing calls. Neither C# nor Unity has anything to complain about."),
            new QuizQuestion(
                "Why can Start be private and still be called by Unity?",
                null,
                ["Unity finds it by its name, not by calling it the way your code calls a method", "Unity makes every method public", "Private methods can be called by any class", "Start is secretly public in MonoBehaviour"],
                0,
                "Unity looks the method up by name when it loads the script, so its access modifier doesn't stop it."),
            new QuizQuestion(
                "What does `public override void Start()` in a script give you?",
                null,
                ["CS0115, no suitable method found to override", "A Start that runs twice", "A Start Unity calls first", "Nothing different from void Start()"],
                0,
                "MonoBehaviour has no virtual Start. Write it as an ordinary method with no access modifier."),
            new QuizQuestion(
                "What is the script lifecycle?",
                null,
                ["The moments Unity calls a script's methods, from when it's made to when it's destroyed", "The order the scripts appear in the Project window", "How long a script file is kept in Git", "The steps of writing a script in your IDE"],
                0,
                "Awake, OnEnable, Start, Update, OnDisable and OnDestroy each belong to one moment of it."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.1.c1", "How does Unity call Start?", "It finds a method with exactly that name and no parameters in your script, and calls it. Nothing is overridden."),
            new RecapCard("5.4.1.c2", "What happens to a misspelt message, such as Strat?", "Nothing: it's a valid method that nothing calls. There's no error and no warning, so check spelling first when a script does nothing."),
            new RecapCard("5.4.1.c3", "How do you write a Unity message?", "As an ordinary method with no access modifier, which makes it private: void Start(). Never with override, never with parameters."),
            new RecapCard("5.4.1.c4", "Who calls what in a script?", "Unity calls the messages. Your own methods run only when your code calls them, usually from a message."),
        ],
    };

    private static LessonContent AwakeAndStart() => new()
    {
        LessonId = "5.4.2",
        Concept = """
            A script often has to get ready before it does anything: find the parts it works with, fill a list, read what it's been given. Unity has two messages for getting ready, Awake and Start, and they come at different moments.

            Awake is called once, when the script is made: when the scene loads, or when AddComponent puts the script on a game object. It's called even if the script itself is disabled, but not while its game object is inactive: then it waits until the game object is first switched on. Start is called once too, later: just before the script's first piece of work in the running game, and only once the script is enabled and its game object active.

            **Why you'd want it.** Getting ready often comes in two steps. First, each script sets itself up: a lantern's wick finds the oil on its own game object. Then, scripts start using each other: an archer draws an arrow from a quiver that has to be full by then. Unity calls every Awake in the scene before it calls any Start, so put the first step in Awake and the second in Start.

            Think of actors before a play. Awake is each one getting into costume in their own dressing room, all at the same time, in no particular order. Start is walking on stage, and nobody walks on until everyone's dressed.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Debug.Log("Building the scene.");
            new GameObject("Torch").AddComponent<Torch>();
            Debug.Log("Pressing Play.");
            Application.Run();

            public class Torch : MonoBehaviour
            {
                void Awake()
                {
                    Debug.Log("Awake: the torch is made.");
                }

                void Start()
                {
                    Debug.Log("Start: the torch is lit.");
                }
            }
            ```

            ```text
            Building the scene.
            Awake: the torch is made.
            Pressing Play.
            Start: the torch is lit.
            ```

            **Piece by piece:**

            - `void Awake()` is a message, written like Start. AddComponent makes the script and Unity calls its Awake there and then, so its line comes before `Pressing Play.`
            - Start waits until the game plays: Application.Run, on your phone.
            - In Unity, pressing Play loads the scene: every script on an active game object gets its Awake, then every enabled one gets its Start before the game moves on.

            **Disabled or switched off.** A disabled script (lesson 5.3.7) still gets its Awake, but its Start waits until it's enabled. A script on an inactive game object gets neither until the game object is switched on: then Awake runs at once, inside SetActive, and Start follows before the game moves on.

            **What goes where.** In Awake, set up what belongs to the script itself: get components from its own game object with GetComponent, and fill its own lists. In Start, use other scripts, and anything you've been handed.

            **On your phone.** The set-up lines run after AddComponent, so after Awake. A value they set, such as `wick.Colour = "golden";`, isn't there yet in Awake, but it is in Start. In Unity, values set in the Inspector (unit 5.5) are in place before Awake; but a Unity script that adds a component and then sets it behaves just like the phone. Either way, Start sees everything.

            **Between scripts.** Unity doesn't promise which game object's Awake runs first, so one Awake mustn't rely on another's. What it promises is that every Awake has run before the first Start.

            **The rules:**

            1. Awake runs once, when the script is made, even if it's disabled, as long as its game object is active.
            2. Start runs once, before the script's first work, once it's enabled and its game object is active.
            3. Every Awake in a scene runs before any Start.
            4. Awake sets the script itself up; Start uses others and what it's been given.

            **Common mistakes:**

            - Using something another script sets up in its own Awake, from your Awake. Its Awake may not have run yet: use it in Start.
            - Using a value the set-up lines hand over, in Awake. It isn't there yet: use it in Start.
            - Expecting Start to run for a disabled script. It waits until the script is enabled.
            - Misspelling it, as `awake` or `Awaken`. It's silently never called (lesson 5.4.1).
            """,
        UnderTheHood = """
            **On your phone.** AddComponent makes the script and, if its game object is active and in the scene, calls Awake, then OnEnable (lesson 5.4.5), before it returns. When the game plays, the first thing each frame does is call Start on every enabled script that hasn't started. If one Start switches another script on, that one starts in the same round, so it's ready before the game moves on, as in Unity.

            **When Awake throws.** If a script's Awake throws an exception, Unity logs it in the Console window and disables the script, so its Start and Update never run. Sharpen Engine logs it too, but leaves the script enabled. Either way, an Awake that can fail is a bug to fix, not something to rely on.

            **Why not a constructor?** A class you write sets itself up in its constructor (lesson 2.4.1). Scripts are different: Unity makes them itself, and Awake takes the constructor's place. Lesson 5.4.8 explains why.
            """,
        Examples =
        [
            new WorkedExample(
                "Awake, then Start",
                """
                using Sharpen.Engine;

                Debug.Log("Building the scene.");
                new GameObject("Torch").AddComponent<Torch>();
                Debug.Log("Pressing Play.");
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    void Awake()
                    {
                        Debug.Log("Awake: the torch is made.");
                    }

                    void Start()
                    {
                        Debug.Log("Start: the torch is lit.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Building the scene.
                Awake: the torch is made.
                Pressing Play.
                Start: the torch is lit.
                ```

                AddComponent makes the Torch, and its Awake runs straight away, in the middle of the set-up. Start waits for the game to play.

                **Try this:** add a second torch, on a game object called `Wall Torch`, after the first. Both Awakes come before `Pressing Play.`, and both Starts after it.
                """),
            new WorkedExample(
                "Awake for itself, Start for what it's given",
                """
                using Sharpen.Engine;

                GameObject lantern = new GameObject("Lantern");
                lantern.AddComponent<Oil>().Hours = 8;
                Wick wick = lantern.AddComponent<Wick>();
                wick.Colour = "golden";
                Application.Run();

                public class Oil : MonoBehaviour
                {
                    public int Hours { get; set; }
                }

                public class Wick : MonoBehaviour
                {
                    private Oil? _oil;

                    public string Colour { get; set; } = "plain";

                    void Awake()
                    {
                        _oil = GetComponent<Oil>();
                        Debug.Log($"Awake: the wick finds its oil. Colour so far: {Colour}");
                    }

                    void Start()
                    {
                        if (_oil == null)
                        {
                            Debug.LogWarning($"The {name} has no oil.");
                            return;
                        }

                        Debug.Log($"Start: a {Colour} flame that will burn for {_oil.Hours} hours.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Awake: the wick finds its oil. Colour so far: plain
                Start: a golden flame that will burn for 8 hours.
                ```

                In Awake, the wick gets the Oil on its own game object and keeps it in a field: that's setting itself up. The colour, though, is handed over by the set-up line after AddComponent, so Awake still sees `plain`. By Start, it's `golden`.

                **Try this:** swap the two AddComponent lines, so the Wick is added before the Oil. Awake finds no oil yet, so Start logs the warning. Components a script needs must be on the game object before its Awake.
                """),
            new WorkedExample(
                "A disabled script waits to start",
                """
                using Sharpen.Engine;

                Portcullis portcullis = new GameObject("Gate").AddComponent<Portcullis>();
                portcullis.enabled = false;
                Lever lever = new GameObject("Lever").AddComponent<Lever>();
                lever.Raises = portcullis;
                Application.Run();

                public class Portcullis : MonoBehaviour
                {
                    void Awake()
                    {
                        Debug.Log("Awake: the portcullis is built.");
                    }

                    void Start()
                    {
                        Debug.Log("Start: the portcullis rises.");
                    }
                }

                public class Lever : MonoBehaviour
                {
                    public Portcullis? Raises { get; set; }

                    void Start()
                    {
                        Debug.Log("You pull the lever.");
                        if (Raises != null)
                        {
                            Raises.enabled = true;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Awake: the portcullis is built.
                You pull the lever.
                Start: the portcullis rises.
                ```

                The portcullis gets its Awake as it's added, though it's disabled straight after. Its Start waits. The lever's Start enables it, and then, before the game moves on, the portcullis starts. The order here is promised, because the portcullis can't start until the lever has enabled it.

                **Try this:** take out the line `Raises.enabled = true;`. The portcullis is built but never rises.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Owl").AddComponent<Owl>();
                Debug.Log("Night falls.");
                Application.Run();

                public class Owl : MonoBehaviour
                {
                    void Awake()
                    {
                        Debug.Log("The owl opens one eye.");
                    }

                    void Start()
                    {
                        Debug.Log("The owl hoots.");
                    }
                }
                """,
                "What does this print?",
                ["The owl opens one eye., Night falls., The owl hoots.", "Night falls., The owl opens one eye., The owl hoots.", "The owl opens one eye., The owl hoots., Night falls.", "Night falls., The owl hoots."],
                0,
                "AddComponent calls Awake at once, so its line comes first. Start waits for Application.Run, after `Night falls.`"),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Guard guard = new GameObject("Guard").AddComponent<Guard>();
                guard.enabled = false;
                Application.Run();

                public class Guard : MonoBehaviour
                {
                    void Awake()
                    {
                        Debug.Log("The guard wakes.");
                    }

                    void Start()
                    {
                        Debug.Log("The guard takes his post.");
                    }
                }
                """,
                "What does this print?",
                ["The guard wakes.", "Nothing", "The guard wakes., then The guard takes his post.", "The guard takes his post."],
                0,
                "Awake runs even for a disabled script. Start waits until it's enabled, and nothing enables it."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject ghost = new GameObject("Ghost");
                ghost.SetActive(false);
                ghost.AddComponent<Spirit>();
                Debug.Log("The crypt is quiet.");
                Application.Run();

                public class Spirit : MonoBehaviour
                {
                    void Awake()
                    {
                        Debug.Log("A chill fills the air.");
                    }

                    void Start()
                    {
                        Debug.Log("The ghost appears.");
                    }
                }
                """,
                "What does this print?",
                ["The crypt is quiet.", "A chill fills the air., then The crypt is quiet.", "All three lines", "The crypt is quiet., then A chill fills the air."],
                0,
                "The game object is inactive, so its script gets no Awake and no Start until it's switched on, and nothing switches it on."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Build the forge first",
                Prompt = """
                    The Forge script only has a Start. Give it an Awake that logs `Awake: the forge is built.`, so the program logs:

                    ```text
                    Awake: the forge is built.
                    Start: the forge is lit.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Forge").AddComponent<Forge>();
                    Application.Run();

                    public class Forge : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Start: the forge is lit.");
                        }
                    }
                    """,
                ExpectedOutput = "Awake: the forge is built.\nStart: the forge is lit.",
                MustContain = ["void Awake()"],
                Hint = "Awake is written just like Start: `void Awake() { ... }`, inside the class.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Forge").AddComponent<Forge>();
                    Application.Run();

                    public class Forge : MonoBehaviour
                    {
                        void Awake()
                        {
                            Debug.Log("Awake: the forge is built.");
                        }

                        void Start()
                        {
                            Debug.Log("Start: the forge is lit.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The bell, step by step",
                Prompt = """
                    Write a program whose set-up logs `Setting the scene.`, then puts a script called `Bell` on a game object called `Bell`, then logs `Playing.` and runs the game. Bell's Awake logs `The bell is hung.` and its Start logs `The bell rings.`. Work out the order before you run it:

                    ```text
                    Setting the scene.
                    The bell is hung.
                    Playing.
                    The bell rings.
                    ```
                    """,
                ExpectedOutput = "Setting the scene.\nThe bell is hung.\nPlaying.\nThe bell rings.",
                MustContain = ["AddComponent<Bell>()", "void Awake()", "void Start()", "Debug.Log(\"Playing.\");", "Application.Run();"],
                Hint = "Four statements in the set-up: a log, the AddComponent, a log, Application.Run. Awake runs inside AddComponent; Start runs inside Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    Debug.Log("Setting the scene.");
                    new GameObject("Bell").AddComponent<Bell>();
                    Debug.Log("Playing.");
                    Application.Run();

                    public class Bell : MonoBehaviour
                    {
                        void Awake()
                        {
                            Debug.Log("The bell is hung.");
                        }

                        void Start()
                        {
                            Debug.Log("The bell rings.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A trap that's set but not sprung",
                Prompt = """
                    Write a program with a script called `Trap`, whose Awake logs `Awake: the trap is set.` and whose Start logs `Start: snap!`. Put it on a game object called `Trap`, keep it in a variable, and disable it before the game plays, so only its Awake runs:

                    ```text
                    Awake: the trap is set.
                    ```
                    """,
                ExpectedOutput = "Awake: the trap is set.",
                MustContain = ["AddComponent<Trap>()", ".enabled = false;", "void Awake()", "void Start()", "Application.Run();"],
                Hint = "`Trap trap = new GameObject(\"Trap\").AddComponent<Trap>();`, then `trap.enabled = false;`, then Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    Trap trap = new GameObject("Trap").AddComponent<Trap>();
                    trap.enabled = false;
                    Application.Run();

                    public class Trap : MonoBehaviour
                    {
                        void Awake()
                        {
                            Debug.Log("Awake: the trap is set.");
                        }

                        void Start()
                        {
                            Debug.Log("Start: snap!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Find your own purse",
                Prompt = """
                    Write a program with a `Purse` script (an int property `Gold`) and a `Shopper` script, both on a game object called `Ayla`. Add the Purse first and set its Gold to 15, then add the Shopper. The Shopper keeps the Purse in a field called `_purse`, got with GetComponent in its Awake, and its Start logs:

                    ```text
                    Ayla has 15 gold to spend.
                    ```
                    """,
                ExpectedOutput = "Ayla has 15 gold to spend.",
                MustContain = ["class Purse : MonoBehaviour", "class Shopper : MonoBehaviour", "void Awake()", "_purse = GetComponent<Purse>();", "void Start()", "{name}"],
                MustNotContain = ["Ayla has 15", "15 gold to spend"],
                Hint = "In Shopper, `private Purse? _purse;`. Awake sets it with GetComponent. Start checks `_purse == null` first, then logs with `{name}` and `{_purse.Gold}`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<Purse>().Gold = 15;
                    ayla.AddComponent<Shopper>();
                    Application.Run();

                    public class Purse : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Shopper : MonoBehaviour
                    {
                        private Purse? _purse;

                        void Awake()
                        {
                            _purse = GetComponent<Purse>();
                        }

                        void Start()
                        {
                            if (_purse == null)
                            {
                                Debug.LogWarning($"{name} has no purse.");
                                return;
                            }

                            Debug.Log($"{name} has {_purse.Gold} gold to spend.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Fill the quiver in time",
                Prompt = """
                    The archer draws two arrows in her Start, but the quiver is empty, so she draws `nothing`. Give Quiver an Awake that adds `Broadhead`, `Bodkin` and `Fire Arrow` to its list, in that order. Awake is the right place: every Awake runs before any Start, so the archer always finds the quiver full, whichever script Unity starts first.

                    ```text
                    Ayla draws a Broadhead.
                    Ayla draws a Bodkin.
                    1 left in the quiver.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Quiver quiver = new GameObject("Quiver").AddComponent<Quiver>();
                    Archer archer = new GameObject("Ayla").AddComponent<Archer>();
                    archer.Arrows = quiver;
                    Application.Run();

                    public class Quiver : MonoBehaviour
                    {
                        private readonly List<string> _arrows = [];

                        public int Count => _arrows.Count;

                        public string Draw()
                        {
                            if (_arrows.Count == 0)
                            {
                                return "nothing";
                            }

                            string arrow = _arrows[0];
                            _arrows.RemoveAt(0);
                            return arrow;
                        }
                    }

                    public class Archer : MonoBehaviour
                    {
                        public Quiver? Arrows { get; set; }

                        void Start()
                        {
                            if (Arrows == null)
                            {
                                return;
                            }

                            Debug.Log($"{name} draws a {Arrows.Draw()}.");
                            Debug.Log($"{name} draws a {Arrows.Draw()}.");
                            Debug.Log($"{Arrows.Count} left in the quiver.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla draws a Broadhead.\nAyla draws a Bodkin.\n1 left in the quiver.",
                MustContain = ["void Awake()", "_arrows.Add(\"Broadhead\");"],
                Hint = "Inside Quiver, write `void Awake()` with three `_arrows.Add(...)` lines.",
                Solution = """
                    using Sharpen.Engine;

                    Quiver quiver = new GameObject("Quiver").AddComponent<Quiver>();
                    Archer archer = new GameObject("Ayla").AddComponent<Archer>();
                    archer.Arrows = quiver;
                    Application.Run();

                    public class Quiver : MonoBehaviour
                    {
                        private readonly List<string> _arrows = [];

                        public int Count => _arrows.Count;

                        void Awake()
                        {
                            _arrows.Add("Broadhead");
                            _arrows.Add("Bodkin");
                            _arrows.Add("Fire Arrow");
                        }

                        public string Draw()
                        {
                            if (_arrows.Count == 0)
                            {
                                return "nothing";
                            }

                            string arrow = _arrows[0];
                            _arrows.RemoveAt(0);
                            return arrow;
                        }
                    }

                    public class Archer : MonoBehaviour
                    {
                        public Quiver? Arrows { get; set; }

                        void Start()
                        {
                            if (Arrows == null)
                            {
                                return;
                            }

                            Debug.Log($"{name} draws a {Arrows.Draw()}.");
                            Debug.Log($"{name} draws a {Arrows.Draw()}.");
                            Debug.Log($"{Arrows.Count} left in the quiver.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the drawbridge",
                Prompt = """
                    Without looking back, write a program with a script called `Drawbridge` on a game object called `Drawbridge`, disabled before the game plays. Its Awake logs `Awake: the drawbridge is raised.` and its Start logs `Start: the drawbridge comes down.`. A second script, `Winch`, on a game object called `Winch`, is handed the Drawbridge in the set-up through a property called `Lowers`. Winch's Start logs `You turn the winch.` and enables the drawbridge:

                    ```text
                    Awake: the drawbridge is raised.
                    You turn the winch.
                    Start: the drawbridge comes down.
                    ```
                    """,
                ExpectedOutput = "Awake: the drawbridge is raised.\nYou turn the winch.\nStart: the drawbridge comes down.",
                MustContain = ["AddComponent<Drawbridge>()", "AddComponent<Winch>()", ".enabled = false;", "Lowers.enabled = true;", "void Awake()"],
                Hint = "The same shape as the lever and the portcullis: keep both scripts in variables, disable the drawbridge, set `winch.Lowers = bridge;`, and check Lowers isn't null before enabling it.",
                Solution = """
                    using Sharpen.Engine;

                    Drawbridge bridge = new GameObject("Drawbridge").AddComponent<Drawbridge>();
                    bridge.enabled = false;
                    Winch winch = new GameObject("Winch").AddComponent<Winch>();
                    winch.Lowers = bridge;
                    Application.Run();

                    public class Drawbridge : MonoBehaviour
                    {
                        void Awake()
                        {
                            Debug.Log("Awake: the drawbridge is raised.");
                        }

                        void Start()
                        {
                            Debug.Log("Start: the drawbridge comes down.");
                        }
                    }

                    public class Winch : MonoBehaviour
                    {
                        public Drawbridge? Lowers { get; set; }

                        void Start()
                        {
                            Debug.Log("You turn the winch.");
                            if (Lowers != null)
                            {
                                Lowers.enabled = true;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The hidden door",
                Prompt = """
                    The secret door is built switched off, so its script hasn't woken. Make the Search script's Start switch it on between its two lines, so the door's Awake runs right there, inside SetActive, and its Start follows once Search's Start is done:

                    ```text
                    You search the wall.
                    Awake: a hidden door appears.
                    Something clicks.
                    Start: the door creaks open.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Secret Door");
                    door.SetActive(false);
                    door.AddComponent<SecretDoor>();
                    Search search = new GameObject("Ayla").AddComponent<Search>();
                    search.Hidden = door;
                    Application.Run();

                    public class SecretDoor : MonoBehaviour
                    {
                        void Awake()
                        {
                            Debug.Log("Awake: a hidden door appears.");
                        }

                        void Start()
                        {
                            Debug.Log("Start: the door creaks open.");
                        }
                    }

                    public class Search : MonoBehaviour
                    {
                        public GameObject? Hidden { get; set; }

                        void Start()
                        {
                            Debug.Log("You search the wall.");
                            Debug.Log("Something clicks.");
                        }
                    }
                    """,
                ExpectedOutput = "You search the wall.\nAwake: a hidden door appears.\nSomething clicks.\nStart: the door creaks open.",
                MustContain = ["Hidden.SetActive(true);"],
                Hint = "Between the two logs, check `Hidden != null`, then call `Hidden.SetActive(true);`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Secret Door");
                    door.SetActive(false);
                    door.AddComponent<SecretDoor>();
                    Search search = new GameObject("Ayla").AddComponent<Search>();
                    search.Hidden = door;
                    Application.Run();

                    public class SecretDoor : MonoBehaviour
                    {
                        void Awake()
                        {
                            Debug.Log("Awake: a hidden door appears.");
                        }

                        void Start()
                        {
                            Debug.Log("Start: the door creaks open.");
                        }
                    }

                    public class Search : MonoBehaviour
                    {
                        public GameObject? Hidden { get; set; }

                        void Start()
                        {
                            Debug.Log("You search the wall.");
                            if (Hidden != null)
                            {
                                Hidden.SetActive(true);
                            }

                            Debug.Log("Something clicks.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's cook",
                Prompt = """
                    Write a program with a script called `Cook` on a game object called `Marta`. The set-up hands her the guests through a property, `public string[] Guests { get; set; } = [];`, set to `["Ayla", "Brom", "Cora", "Dain"]`. Her own dishes are hers, so her Awake adds `rabbit stew`, `barley bread` and `baked apples` to a private list, and logs that she lights the fire. Her Start serves each guest in turn, going round the dishes again when they run out (use %), then logs how many she fed, from the array's Length:

                    ```text
                    Marta lights the kitchen fire.
                    Ayla gets rabbit stew.
                    Brom gets barley bread.
                    Cora gets baked apples.
                    Dain gets rabbit stew.
                    Marta has fed 4 guests.
                    ```
                    """,
                ExpectedOutput = "Marta lights the kitchen fire.\nAyla gets rabbit stew.\nBrom gets barley bread.\nCora gets baked apples.\nDain gets rabbit stew.\nMarta has fed 4 guests.",
                MustContain = ["AddComponent<Cook>()", "void Awake()", "void Start()", "% _dishes.Count", "Guests.Length", "{name}"],
                MustNotContain = ["Ayla gets", "fed 4"],
                Hint = "Keep the dishes in `private readonly List<string> _dishes = [];`, filled in Awake. In Start, a for loop over Guests picks `_dishes[i % _dishes.Count]`.",
                Solution = """
                    using Sharpen.Engine;

                    Cook cook = new GameObject("Marta").AddComponent<Cook>();
                    cook.Guests = ["Ayla", "Brom", "Cora", "Dain"];
                    Application.Run();

                    public class Cook : MonoBehaviour
                    {
                        private readonly List<string> _dishes = [];

                        public string[] Guests { get; set; } = [];

                        void Awake()
                        {
                            _dishes.Add("rabbit stew");
                            _dishes.Add("barley bread");
                            _dishes.Add("baked apples");
                            Debug.Log($"{name} lights the kitchen fire.");
                        }

                        void Start()
                        {
                            for (int i = 0; i < Guests.Length; i++)
                            {
                                string dish = _dishes[i % _dishes.Count];
                                Debug.Log($"{Guests[i]} gets {dish}.");
                            }

                            Debug.Log($"{name} has fed {Guests.Length} guests.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.4.2.pc1",
                Title = "Awake for a disabled script",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Sentry with the code below, and save it.
                    2. Choose GameObject > Create Empty, name it Sentry, and drag the Sentry script onto it.
                    3. In the Inspector, untick the checkbox to the left of Sentry (Script)'s title, so the script is disabled.
                    4. Press Play, and read the Console window.
                    5. While the game plays, tick the checkbox again, and read the Console window. Then press Play to stop.

                    ```
                    using UnityEngine;

                    public class Sentry : MonoBehaviour
                    {
                        void Awake()
                        {
                            Debug.Log("Awake: the sentry wakes.");
                        }

                        void Start()
                        {
                            Debug.Log("Start: the sentry takes his post.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    When you press Play, the Console window shows only `Awake: the sentry wakes.`: Awake runs for a disabled script, Start doesn't. When you tick the checkbox, `Start: the sentry takes his post.` appears straight away. When you stop, the checkbox is unticked again, as it was in Edit mode.
                    """,
                Troubleshooting = """
                    - There's no checkbox beside the script's title: Unity only shows one for scripts with messages it would stop calling, such as Start. Check you saved the code with Start in it.
                    - Both lines appear at once: the checkbox was still ticked when you pressed Play. Stop, untick it, and play again.
                    - Nothing appears at all: the Sentry game object is switched off (its own checkbox, at the top of the Inspector, is unticked). Tick that one.
                    """,
            },
            new PcTask
            {
                Id = "5.4.2.pc2",
                Title = "Waking when switched on",
                Steps = """
                    1. Select the Sentry game object, and make sure its script's checkbox is ticked.
                    2. Untick the game object's own checkbox, at the top of the Inspector beside its name, so it's inactive. The Hierarchy shows it greyed out.
                    3. Press Play, and read the Console window.
                    4. While the game plays, tick the game object's checkbox, and read the Console window again. Then stop, tick the game object's checkbox in Edit mode, and save the scene with Ctrl+S.
                    """,
                Expected = """
                    While the game object is inactive, the Console window shows nothing from the sentry: not even Awake. When you switch it on, both lines appear together, `Awake: the sentry wakes.` first, then `Start: the sentry takes his post.`
                    """,
                Troubleshooting = """
                    - Awake appears as soon as you press Play: you unticked the script's checkbox, not the game object's. The game object's is the one at the very top of the Inspector.
                    - Only Awake appears when you switch it on: the script itself is disabled too. Tick both checkboxes.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.2.d1",
                Prompt = """
                    The guard is told where to stand in the set-up, but this logs `The guard stands at nowhere.` Fix it so it logs:

                    ```text
                    The guard stands at the north gate.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Guard guard = new GameObject("Guard").AddComponent<Guard>();
                    guard.Post = "the north gate";
                    Application.Run();

                    public class Guard : MonoBehaviour
                    {
                        public string Post { get; set; } = "nowhere";

                        void Awake()
                        {
                            Debug.Log($"The guard stands at {Post}.");
                        }
                    }
                    """,
                ExpectedOutput = "The guard stands at the north gate.",
                Hint = "When does Awake run, compared with the line that sets Post? Which message runs after the set-up has finished?",
                Solution = """
                    using Sharpen.Engine;

                    Guard guard = new GameObject("Guard").AddComponent<Guard>();
                    guard.Post = "the north gate";
                    Application.Run();

                    public class Guard : MonoBehaviour
                    {
                        public string Post { get; set; } = "nowhere";

                        void Start()
                        {
                            Debug.Log($"The guard stands at {Post}.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.2.d2",
                Prompt = """
                    This should log two lines, but the first never appears, and there's no error. Fix it so it logs:

                    ```text
                    Awake: the mill wheel is built.
                    Start: the mill wheel turns.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Mill").AddComponent<MillWheel>();
                    Application.Run();

                    public class MillWheel : MonoBehaviour
                    {
                        void awake()
                        {
                            Debug.Log("Awake: the mill wheel is built.");
                        }

                        void Start()
                        {
                            Debug.Log("Start: the mill wheel turns.");
                        }
                    }
                    """,
                ExpectedOutput = "Awake: the mill wheel is built.\nStart: the mill wheel turns.",
                Hint = "Unity's names are case-sensitive.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Mill").AddComponent<MillWheel>();
                    Application.Run();

                    public class MillWheel : MonoBehaviour
                    {
                        void Awake()
                        {
                            Debug.Log("Awake: the mill wheel is built.");
                        }

                        void Start()
                        {
                            Debug.Log("Start: the mill wheel turns.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does Unity call a script's Awake?",
                null,
                ["Once, when the script is made, even if it's disabled, as long as its game object is active", "Every time the script is enabled", "Just before the script's first Update, once it's enabled", "Only when another script calls it"],
                0,
                "Awake belongs to the script being made. Start is the one that waits until the script is enabled."),
            new QuizQuestion(
                "A script is disabled before the game plays and nothing enables it. Which of its messages run?",
                null,
                ["Awake only", "Awake and Start", "Start only", "Neither"],
                0,
                "Awake runs for a disabled script on an active game object. Start waits until it's enabled."),
            new QuizQuestion(
                "Where should a script get a component from its own game object, such as its Oil?",
                null,
                ["In Awake, keeping it in a field", "In every Start of every other script", "In the set-up lines only", "It can't: GetComponent only looks at other game objects"],
                0,
                "Setting itself up is Awake's job, and its own components are there by then."),
            new QuizQuestion(
                "On your phone, why doesn't Awake see a value the set-up sets on the line after AddComponent?",
                null,
                ["AddComponent calls Awake before it returns, so the next line runs after Awake", "Awake can't read properties", "The set-up lines run after the game ends", "Awake only sees values from the Inspector"],
                0,
                "The value is there by Start, which waits for the game to play."),
            new QuizQuestion(
                "Can one game object's Awake rely on another game object's Awake having run?",
                null,
                ["No, Unity doesn't promise their order, but every Awake runs before any Start", "Yes, they run top to bottom in the Hierarchy", "Yes, they run in alphabetical order", "No, and Start doesn't wait for them either"],
                0,
                "Use Awake for each script's own set-up, and Start for anything that needs other scripts set up."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.2.c1", "When does Awake run?", "Once, when the script is made: when the scene loads or AddComponent adds it. Even if it's disabled, but only once its game object is active."),
            new RecapCard("5.4.2.c2", "When does Start run?", "Once, before the script's first work, once it's enabled and its game object is active. Every Awake has run by then."),
            new RecapCard("5.4.2.c3", "What goes in Awake, and what in Start?", "Awake: the script's own set-up, such as GetComponent on its own game object. Start: using other scripts and what it's been handed."),
            new RecapCard("5.4.2.c4", "What wakes a script on an inactive game object?", "Switching the game object on: Awake runs inside SetActive(true), and Start follows before the game moves on."),
        ],
    };

    private static LessonContent UpdateOnceAFrame() => new()
    {
        LessonId = "5.4.3",
        Concept = """
            Awake and Start run once. But a game doesn't happen once: a torch burns down, a guard walks his rounds, the night grows darker. Something has to run again and again while the game plays, and that's Update.

            A running game is a long run of small steps. Each one is a **frame**: one step of a running game, in which Unity runs every script's Update, then draws the screen, many times a second. The **frame rate** is how many frames a game runs each second, such as 60. It differs from computer to computer, and from moment to moment. Update is the Unity message called once every frame, on every enabled script whose game object is active, starting just after its Start, in the same frame.

            **Why you'd want it.** Anything that changes as time passes needs a place to happen a little at a time: fuel that runs low, a spell that wears off, a shopkeeper who closes at dusk. Update is that place.

            Think of a flip book. Each page is a frame, drawn a tiny bit differently from the last. Flick through fast and the picture moves. Update is where you draw the next page.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Candle").AddComponent<Candle>();
            Application.Run();

            public class Candle : MonoBehaviour
            {
                void Update()
                {
                    Debug.Log($"Frame {Time.frameCount}: the candle flickers.");
                    if (Time.frameCount == 3)
                    {
                        Application.Quit();
                    }
                }
            }
            ```

            ```text
            Frame 1: the candle flickers.
            Frame 2: the candle flickers.
            Frame 3: the candle flickers.
            ```

            **Piece by piece:**

            - `void Update()` is a message, like Start. Unity calls it every frame.
            - `Time` is Unity's class for game time, and `Time.frameCount` is the number of the frame being played. On your phone the first frame is frame 1. In Unity, don't rely on which number the first frame has: when the exact count matters, count frames yourself in a field.
            - `Application.Quit()` ends the game. On your phone it ends at the end of this frame, so the rest of the frame still runs, including the rest of this Update.

            **Why Quit matters on your phone.** A script with an Update always has something left to do, so Application.Run never returns by itself. A check stops such a game after 10 seconds and fails it. So a phone program whose scripts have Update calls Application.Quit() when it's done. In Unity, Application.Quit closes a built game, but the Editor ignores it: in Play mode, you stop the game with the Play button.

            **Stopping one script.** `enabled = false;` (lesson 5.3.7) switches a script off, and Unity stops calling its Update. On your phone, once no script has anything left to run, the game ends by itself.

            **How fast?** On your phone, Sharpen runs a steady 30 frames a second, unless you set `Application.targetFrameRate`, such as `Application.targetFrameRate = 10;` in the set-up. A real game's frame rate isn't steady: a fast PC runs more frames than a slow one, and a busy moment runs fewer. In Unity, Application.targetFrameRate is only a request: the PC may not keep up, and some settings make Unity ignore it.

            **The rules:**

            1. Update runs once every frame, while the script is enabled and its game object active.
            2. Keep each Update short: do a little, and let the next frame do the next bit.
            3. On your phone, call Application.Quit() when a game with Update is done.
            4. `enabled = false;` stops a script's Update.
            5. Frames aren't seconds: their number per second changes. Lesson 5.4.4 shows how to measure time.

            **Common mistakes:**

            - Forgetting Application.Quit() on your phone. The game never ends, and the check says it ran for over 10 seconds.
            - Writing `void update()`. It's silently never called (lesson 5.4.1).
            - Waiting inside Update with a loop, such as `while (!_ready) { }`. The frame can't finish while the loop runs, so the whole game freezes. Check once a frame instead, with an if.
            """,
        UnderTheHood = """
            **A frame in Unity.** Each frame, Unity reads the keyboard and mouse, calls Update on every enabled script, then LateUpdate (lesson 5.4.7), works out what moved, and draws the screen. Then it starts the next frame, as soon as it can. On a fast PC that's often 60 times a second or more; on a slow one, or in a busy moment, fewer.

            **A frame on your phone.** Each frame, Sharpen Engine starts any scripts that haven't started, calls every Update, then the rest of the frame's messages, removes what was destroyed (lesson 5.3.8), and checks whether the game has ended. While you watch a game, it waits between frames so each lasts a thirtieth of a second. A check doesn't wait: it runs frames one after another as fast as it can, but counts each as a thirtieth of a second of game time, so a check prints the same every run.

            **Why 30?** A text game changes when the player reads and clicks, not sixty times a second. Thirty frames a second is smooth enough, and it keeps your phone cool.
            """,
        Examples =
        [
            new WorkedExample(
                "A candle that flickers for three frames",
                """
                using Sharpen.Engine;

                new GameObject("Candle").AddComponent<Candle>();
                Application.Run();

                public class Candle : MonoBehaviour
                {
                    void Update()
                    {
                        Debug.Log($"Frame {Time.frameCount}: the candle flickers.");
                        if (Time.frameCount == 3)
                        {
                            Application.Quit();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Frame 1: the candle flickers.
                Frame 2: the candle flickers.
                Frame 3: the candle flickers.
                ```

                Unity calls Update once each frame. On frame 3, the if asks the game to quit, and it ends once that frame is over.

                **Try this:** take out the if and its Application.Quit, and run it. The candle flickers frame after frame, until the Stop button or, in a check, the 10 second limit ends it. Put it back.
                """),
            new WorkedExample(
                "Counting your own frames",
                """
                using Sharpen.Engine;

                new GameObject("Hourglass").AddComponent<Hourglass>();
                Application.Run();

                public class Hourglass : MonoBehaviour
                {
                    private int _sand = 3;

                    void Update()
                    {
                        _sand--;
                        Debug.Log($"Frame {Time.frameCount}: the sand runs. {_sand} left.");
                        if (_sand == 0)
                        {
                            Debug.Log("The hourglass is empty.");
                            enabled = false;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Frame 1: the sand runs. 2 left.
                Frame 2: the sand runs. 1 left.
                Frame 3: the sand runs. 0 left.
                The hourglass is empty.
                ```

                A field keeps its value from one frame to the next, so `_sand` goes down by one each Update. When it reaches 0, the script switches itself off. With no Update left to call, the game on your phone ends by itself, without Application.Quit.

                **Try this:** start `_sand` at 5. Two more frames run before the hourglass is empty.
                """),
            new WorkedExample(
                "A clock that counts frames",
                """
                using Sharpen.Engine;

                Application.targetFrameRate = 10;
                new GameObject("Town Clock").AddComponent<TownClock>();
                Application.Run();

                public class TownClock : MonoBehaviour
                {
                    private int _frames;
                    private int _chimes;

                    void Update()
                    {
                        _frames++;
                        if (_frames % Application.targetFrameRate == 0)
                        {
                            _chimes++;
                            Debug.Log($"Frame {Time.frameCount}: the clock chimes {_chimes}.");
                            if (_chimes == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Frame 10: the clock chimes 1.
                Frame 20: the clock chimes 2.
                Frame 30: the clock chimes 3.
                ```

                At 10 frames a second, every tenth frame is a second, so the clock chimes once a second. That only works because Sharpen's frames never change length. In Unity, a clock that counts frames runs fast on a quick PC and slow on a slow one. The next lesson measures time properly.

                **Try this:** delete the `Application.targetFrameRate = 10;` line. The clock still chimes every tenth frame, but at 30 frames a second, that's three times a second.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Mill").AddComponent<Mill>();
                Application.Run();

                public class Mill : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("The mill starts.");
                    }

                    void Update()
                    {
                        Debug.Log($"The wheel turns ({Time.frameCount}).");
                        if (Time.frameCount == 2)
                        {
                            Application.Quit();
                        }
                    }
                }
                """,
                "What does this print?",
                ["The mill starts., then The wheel turns (1). and The wheel turns (2).", "The wheel turns (1)., The mill starts., The wheel turns (2).", "The mill starts., then The wheel turns (1). only", "The mill starts. only"],
                0,
                "Start runs once, before the script's first Update. Then Update runs on frames 1 and 2, and the game quits at the end of frame 2."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Guard").AddComponent<Sleepy>();
                Application.Run();

                public class Sleepy : MonoBehaviour
                {
                    void Update()
                    {
                        Debug.Log("The guard yawns.");
                        Application.Quit();
                        Debug.Log("The guard falls asleep.");
                    }
                }
                """,
                "What does this print?",
                ["The guard yawns., then The guard falls asleep.", "The guard yawns. only", "The guard yawns. over and over", "Nothing"],
                0,
                "Application.Quit doesn't stop the method it's in: the game ends at the end of the frame. So the rest of Update still runs, once."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Application.targetFrameRate = 5;
                new GameObject("Drum").AddComponent<Drum>();
                Application.Run();

                public class Drum : MonoBehaviour
                {
                    private int _beats;

                    void Update()
                    {
                        _beats++;
                        if (_beats == Application.targetFrameRate)
                        {
                            Debug.Log($"{_beats} beats in a second.");
                            Application.Quit();
                        }
                    }
                }
                """,
                "What does this print?",
                ["5 beats in a second.", "30 beats in a second.", "1 beats in a second.", "Nothing: the game never ends"],
                0,
                "At 5 frames a second, a second is 5 frames, so the drum beats once a frame and quits on the fifth."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A longer flicker",
                Prompt = """
                    Change the candle so it says `burns` instead of `flickers`, and keeps going for 5 frames before it quits:

                    ```text
                    Frame 1: the candle burns.
                    Frame 2: the candle burns.
                    Frame 3: the candle burns.
                    Frame 4: the candle burns.
                    Frame 5: the candle burns.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Candle").AddComponent<Candle>();
                    Application.Run();

                    public class Candle : MonoBehaviour
                    {
                        void Update()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the candle flickers.");
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Frame 1: the candle burns.\nFrame 2: the candle burns.\nFrame 3: the candle burns.\nFrame 4: the candle burns.\nFrame 5: the candle burns.",
                MustContain = ["Time.frameCount == 5", "Application.Quit();"],
                Hint = "Two changes: the word in the log, and the frame number the if checks.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Candle").AddComponent<Candle>();
                    Application.Run();

                    public class Candle : MonoBehaviour
                    {
                        void Update()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the candle burns.");
                            if (Time.frameCount == 5)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The night watch",
                Prompt = """
                    Write a program with a script called `Watchman` on a game object called `Watchman`. Its Update logs the frame number from `Time.frameCount` and `all quiet.`, and quits on frame 4:

                    ```text
                    Frame 1: all quiet.
                    Frame 2: all quiet.
                    Frame 3: all quiet.
                    Frame 4: all quiet.
                    ```
                    """,
                ExpectedOutput = "Frame 1: all quiet.\nFrame 2: all quiet.\nFrame 3: all quiet.\nFrame 4: all quiet.",
                MustContain = ["AddComponent<Watchman>()", "void Update()", "Time.frameCount", "Application.Quit();"],
                MustNotContain = ["Frame 1", "Frame 4"],
                Hint = "Copy the candle's shape: a log with `{Time.frameCount}` in it, then an if that quits when the frame count reaches 4.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Watchman").AddComponent<Watchman>();
                    Application.Run();

                    public class Watchman : MonoBehaviour
                    {
                        void Update()
                        {
                            Debug.Log($"Frame {Time.frameCount}: all quiet.");
                            if (Time.frameCount == 4)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Ready, steady",
                Prompt = """
                    Write a program with a script called `Countdown`, with an int field `_count` starting at 3. Its Start logs `Get ready.`. Each Update logs the count and takes one off it, until the count is 0: then that Update logs `Go!` and quits:

                    ```text
                    Get ready.
                    3
                    2
                    1
                    Go!
                    ```
                    """,
                ExpectedOutput = "Get ready.\n3\n2\n1\nGo!",
                MustContain = ["AddComponent<Countdown>()", "private int _count = 3;", "void Start()", "void Update()", "_count--", "Application.Quit();"],
                MustNotContain = ["Debug.Log(3)", "Debug.Log(\"3\")"],
                Hint = "In Update, `if (_count > 0) { Debug.Log(_count); _count--; } else { Debug.Log(\"Go!\"); Application.Quit(); }`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Countdown").AddComponent<Countdown>();
                    Application.Run();

                    public class Countdown : MonoBehaviour
                    {
                        private int _count = 3;

                        void Start()
                        {
                            Debug.Log("Get ready.");
                        }

                        void Update()
                        {
                            if (_count > 0)
                            {
                                Debug.Log(_count);
                                _count--;
                            }
                            else
                            {
                                Debug.Log("Go!");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The kettle switches itself off",
                Prompt = """
                    Write a program with a script called `Kettle`, with an int field counting its Updates. Each Update logs `Bubble.`; on the third, it also logs `The kettle whistles.` and switches itself off with `enabled = false;`. Don't use Application.Quit: with nothing left to run, the game ends by itself.

                    ```text
                    Bubble.
                    Bubble.
                    Bubble.
                    The kettle whistles.
                    ```
                    """,
                ExpectedOutput = "Bubble.\nBubble.\nBubble.\nThe kettle whistles.",
                MustContain = ["AddComponent<Kettle>()", "void Update()", "enabled = false;"],
                MustNotContain = ["Application.Quit"],
                Hint = "Add one to the field and log `Bubble.` every Update. Then, if the field has reached 3, log the whistle and set enabled to false.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Kettle").AddComponent<Kettle>();
                    Application.Run();

                    public class Kettle : MonoBehaviour
                    {
                        private int _bubbles;

                        void Update()
                        {
                            _bubbles++;
                            Debug.Log("Bubble.");
                            if (_bubbles == 3)
                            {
                                Debug.Log("The kettle whistles.");
                                enabled = false;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the lighthouse",
                Prompt = """
                    Without looking back, write a program with a script called `Lighthouse` whose Update flashes on every second frame: on even-numbered frames it logs the frame number and `flash!`. It quits on frame 6:

                    ```text
                    Frame 2: flash!
                    Frame 4: flash!
                    Frame 6: flash!
                    ```
                    """,
                ExpectedOutput = "Frame 2: flash!\nFrame 4: flash!\nFrame 6: flash!",
                MustContain = ["AddComponent<Lighthouse>()", "void Update()", "Time.frameCount % 2 == 0", "Application.Quit();"],
                MustNotContain = ["Frame 2", "Frame 6:"],
                Hint = "Use % (lesson 1.10.1) on Time.frameCount to find the even frames, and a second if to quit on frame 6.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Lighthouse").AddComponent<Lighthouse>();
                    Application.Run();

                    public class Lighthouse : MonoBehaviour
                    {
                        void Update()
                        {
                            if (Time.frameCount % 2 == 0)
                            {
                                Debug.Log($"Frame {Time.frameCount}: flash!");
                            }

                            if (Time.frameCount == 6)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A bell for every second",
                Prompt = """
                    Write a program that sets `Application.targetFrameRate` to 5, and has a script called `ChapelBell` that counts its own Updates in a field. Every time the count reaches a whole second, worked out with % and Application.targetFrameRate, it logs which second it is, and after the third it quits:

                    ```text
                    Second 1: dong.
                    Second 2: dong.
                    Second 3: dong.
                    ```
                    """,
                ExpectedOutput = "Second 1: dong.\nSecond 2: dong.\nSecond 3: dong.",
                MustContain = ["Application.targetFrameRate = 5;", "% Application.targetFrameRate", "void Update()", "Application.Quit();"],
                MustNotContain = ["Second 1", "Second 3:"],
                Hint = "Like the town clock: add one to `_frames` each Update, and when `_frames % Application.targetFrameRate == 0`, the second is `_frames / Application.targetFrameRate`.",
                Solution = """
                    using Sharpen.Engine;

                    Application.targetFrameRate = 5;
                    new GameObject("Chapel Bell").AddComponent<ChapelBell>();
                    Application.Run();

                    public class ChapelBell : MonoBehaviour
                    {
                        private int _frames;

                        void Update()
                        {
                            _frames++;
                            if (_frames % Application.targetFrameRate == 0)
                            {
                                int second = _frames / Application.targetFrameRate;
                                Debug.Log($"Second {second}: dong.");
                                if (second == 3)
                                {
                                    Application.Quit();
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One post a frame",
                Prompt = """
                    Brom's patrol has a Start, but no Update. Give Patrol an int field `_next` and an Update that checks one post a frame, logging the frame number and the post, and moves on to the next. After the last post, the same Update logs `The patrol is done.` and quits:

                    ```text
                    Brom begins his patrol of 3 posts.
                    Frame 1: Brom checks the gate.
                    Frame 2: Brom checks the well.
                    Frame 3: Brom checks the tower.
                    The patrol is done.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Patrol>();
                    Application.Run();

                    public class Patrol : MonoBehaviour
                    {
                        private readonly string[] _posts = ["the gate", "the well", "the tower"];

                        void Start()
                        {
                            Debug.Log($"{name} begins his patrol of {_posts.Length} posts.");
                        }
                    }
                    """,
                ExpectedOutput = "Brom begins his patrol of 3 posts.\nFrame 1: Brom checks the gate.\nFrame 2: Brom checks the well.\nFrame 3: Brom checks the tower.\nThe patrol is done.",
                MustContain = ["private int _next;", "void Update()", "_posts[_next]", "_next == _posts.Length", "Application.Quit();"],
                MustNotContain = ["Frame 1:", "checks the gate"],
                Hint = "Log `$\"Frame {Time.frameCount}: {name} checks {_posts[_next]}.\"`, add one to `_next`, then check whether `_next == _posts.Length`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Patrol>();
                    Application.Run();

                    public class Patrol : MonoBehaviour
                    {
                        private readonly string[] _posts = ["the gate", "the well", "the tower"];
                        private int _next;

                        void Start()
                        {
                            Debug.Log($"{name} begins his patrol of {_posts.Length} posts.");
                        }

                        void Update()
                        {
                            Debug.Log($"Frame {Time.frameCount}: {name} checks {_posts[_next]}.");
                            _next++;
                            if (_next == _posts.Length)
                            {
                                Debug.Log("The patrol is done.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Heating the iron",
                Prompt = """
                    Write a program with a script called `Forge`. Each frame, the iron gets 15 degrees hotter. Its glow depends on its heat, worked out with a switch expression (lesson 1.12.2): `white` from 90, `orange` from 60, `red` from 30, and `dark` below that. Keep the last glow in a field starting at `dark`, and log only when the glow changes, with the frame number and the heat. Once the heat reaches 90, log `The iron is ready to work.` and quit:

                    ```text
                    Frame 2: the iron glows red (30 degrees).
                    Frame 4: the iron glows orange (60 degrees).
                    Frame 6: the iron glows white (90 degrees).
                    The iron is ready to work.
                    ```
                    """,
                ExpectedOutput = "Frame 2: the iron glows red (30 degrees).\nFrame 4: the iron glows orange (60 degrees).\nFrame 6: the iron glows white (90 degrees).\nThe iron is ready to work.",
                MustContain = ["AddComponent<Forge>()", "void Update()", "switch", ">= 90", "Time.frameCount", "Application.Quit();"],
                MustNotContain = ["glows red", "glows white", "(30 degrees)"],
                Hint = "Fields `_heat` and `_glow = \"dark\"`. Each Update: add 15, work out the glow, log and remember it if it differs from `_glow`, then quit if the heat is 90 or more.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Forge").AddComponent<Forge>();
                    Application.Run();

                    public class Forge : MonoBehaviour
                    {
                        private int _heat;
                        private string _glow = "dark";

                        void Update()
                        {
                            _heat += 15;
                            string glow = _heat switch
                            {
                                >= 90 => "white",
                                >= 60 => "orange",
                                >= 30 => "red",
                                _ => "dark",
                            };

                            if (glow != _glow)
                            {
                                _glow = glow;
                                Debug.Log($"Frame {Time.frameCount}: the iron glows {glow} ({_heat} degrees).");
                            }

                            if (_heat >= 90)
                            {
                                Debug.Log("The iron is ready to work.");
                                Application.Quit();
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
                Id = "5.4.3.pc1",
                Title = "A heartbeat of five frames",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Heartbeat with the code below, and save it.
                    2. Choose GameObject > Create Empty, name it Heartbeat, and drag the script onto it.
                    3. Press Play, and read the Console window. Watch the Heartbeat (Script) checkbox in the Inspector, with Heartbeat selected. Then press Play to stop.

                    ```
                    using UnityEngine;

                    public class Heartbeat : MonoBehaviour
                    {
                        private int _beats;

                        void Start()
                        {
                            Debug.Log("The heart starts.");
                        }

                        void Update()
                        {
                            _beats++;
                            Debug.Log($"Beat {_beats}");
                            if (_beats == 5)
                            {
                                Debug.Log("The heart rests.");
                                enabled = false;
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `The heart starts.`, then `Beat 1` to `Beat 5`, then `The heart rests.`, and nothing more from it. The checkbox beside Heartbeat (Script) unticks itself. The game itself keeps playing until you press Play: only the script stopped.
                    """,
                Troubleshooting = """
                    - The beats never stop: the if checks a different number, or `enabled = false;` is missing.
                    - Nothing appears: Update or Start is misspelt, or the script isn't on the Heartbeat game object.
                    - You expected Application.Quit to stop Play mode: the Editor ignores it. That's why this script switches itself off instead.
                    """,
            },
            new PcTask
            {
                Id = "5.4.3.pc2",
                Title = "How many frames a second?",
                Steps = """
                    1. Make a MonoBehaviour Script called FrameCounter with the code below, put it on a new empty game object called Frame Counter, and save the scene.
                    2. In the Console window, turn on Collapse, which shows identical messages as one line with a count beside it.
                    3. Press Play, and watch the count beside `A frame.` for a few seconds. In the Game view's bar, click Stats, and read the FPS figure.
                    4. Press Play to stop. Then remove the Frame Counter game object (right-click it in the Hierarchy and choose Delete), turn off Collapse, and save the scene.

                    ```
                    using UnityEngine;

                    public class FrameCounter : MonoBehaviour
                    {
                        void Update()
                        {
                            Debug.Log("A frame.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The count beside `A frame.` climbs fast: dozens or hundreds every second, however fast your PC runs the game. Stats shows the frame rate as FPS, frames per second, and it wobbles from moment to moment. Another PC would show a different number. That's why counting frames can't tell the time.
                    """,
                Troubleshooting = """
                    - The Console window fills with separate lines instead of one counted line: Collapse is off. It's a button in the Console window's bar.
                    - The game runs slowly while the Console window fills: logging every frame is slow. That's one reason not to leave a log in Update.
                    - You can't find Stats: it's in the bar at the top of the Game view, not the Scene view.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.3.d1",
                Prompt = """
                    This should log three lines, but it logs nothing and ends at once, with no error. Fix it so it logs:

                    ```text
                    Frame 1: the fire crackles.
                    Frame 2: the fire crackles.
                    Frame 3: the fire crackles.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Campfire").AddComponent<Campfire>();
                    Application.Run();

                    public class Campfire : MonoBehaviour
                    {
                        void update()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the fire crackles.");
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Frame 1: the fire crackles.\nFrame 2: the fire crackles.\nFrame 3: the fire crackles.",
                Hint = "Nothing calls a method Unity doesn't know. Check the message's name, letter by letter.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Campfire").AddComponent<Campfire>();
                    Application.Run();

                    public class Campfire : MonoBehaviour
                    {
                        void Update()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the fire crackles.");
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.3.d2",
                Prompt = """
                    The bell should ring three times, but it only rings twice. Fix it so it logs:

                    ```text
                    Dong (1)
                    Dong (2)
                    Dong (3)
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Bell").AddComponent<Bell>();
                    Application.Run();

                    public class Bell : MonoBehaviour
                    {
                        void Update()
                        {
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                                return;
                            }

                            Debug.Log($"Dong ({Time.frameCount})");
                        }
                    }
                    """,
                ExpectedOutput = "Dong (1)\nDong (2)\nDong (3)",
                Hint = "On frame 3, the method leaves before it logs. Application.Quit lets the rest of the frame run, so log first, then quit.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bell").AddComponent<Bell>();
                    Application.Run();

                    public class Bell : MonoBehaviour
                    {
                        void Update()
                        {
                            Debug.Log($"Dong ({Time.frameCount})");
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a frame?",
                null,
                ["One step of a running game, in which Unity runs every script's Update and then draws the screen", "One second of game time", "The window the game is shown in", "One script's Start"],
                0,
                "A game runs many frames a second, and each one calls every enabled script's Update."),
            new QuizQuestion(
                "Why does a phone program whose script has an Update call Application.Quit()?",
                null,
                ["Otherwise the game always has an Update left to run, so it never ends, and the check stops it after 10 seconds", "Update won't run without it", "It makes the frames faster", "Unity needs it to save the scene"],
                0,
                "With an Update to call, the game never runs out of work. In Unity's Editor, Application.Quit is ignored: you stop Play mode yourself."),
            new QuizQuestion(
                "Why can't you tell the time in Unity by counting frames?",
                null,
                ["The frame rate differs from PC to PC and from moment to moment", "Unity doesn't let scripts count", "Frames happen once a minute", "Time.frameCount is always 0"],
                0,
                "A fast PC runs more frames a second than a slow one. Sharpen's frames are steady, which is why counting works on the phone but not in Unity."),
            new QuizQuestion(
                "What stops one script's Update without ending the game?",
                null,
                ["enabled = false;", "Application.Quit();", "return; at the end of Update", "Renaming Update"],
                0,
                "A disabled script isn't called each frame. Other scripts carry on."),
            new QuizQuestion(
                "What's wrong with waiting inside Update with `while (!_ready) { }`?",
                null,
                ["The frame can't finish while the loop runs, so the whole game freezes", "Nothing, it's the usual way to wait", "while loops don't compile in scripts", "It makes Update run twice"],
                0,
                "Check with an if once a frame instead, and let the game move on."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.3.c1", "When does Unity call Update?", "Once every frame, on every enabled script whose game object is active, starting just after its Start."),
            new RecapCard("5.4.3.c2", "What is the frame rate?", "How many frames a game runs each second. It differs between PCs and from moment to moment; Sharpen's is a steady 30 unless Application.targetFrameRate says otherwise."),
            new RecapCard("5.4.3.c3", "How does a phone program with Update end?", "With Application.Quit(), which ends the game at the end of that frame, or when no script has anything left to run."),
            new RecapCard("5.4.3.c4", "What does Application.Quit() do in Unity's Editor?", "Nothing: the Editor ignores it. It closes a built game. In Play mode, you stop the game with the Play button."),
        ],
    };

    private static LessonContent TimeAndDeltaTime() => new()
    {
        LessonId = "5.4.4",
        Concept = """
            Lesson 5.4.3 ended with a problem: frames aren't seconds. A torch that loses a little fuel every frame burns out in three seconds on one PC and one second on a faster one. Unity's Time class tells a script how much time has really passed, so it can burn by the second instead.

            `Time.time` is the number of seconds since the game started, at the start of this frame. `Time.deltaTime` is the frame's **delta time** (delta means change): the time in seconds since the last frame. Multiplying by it makes something go at the same speed at any frame rate. Code that does that is **frame-rate independent**: it works the same however many frames a second the game runs, usually by using delta time.

            **Why you'd want it.** Players' PCs differ. A torch should burn for three seconds, a potion heal 4 health a second, and a poison bite every half second, on every PC, in a quiet moment or a busy one.

            Think of a tap filling a bucket at 2 litres a minute. To know how much went in during a short moment, multiply 2 litres a minute by the length of that moment. Delta time is the length of the moment.

            **Seeing the clock:**

            ```
            using Sharpen.Engine;

            new GameObject("Clock").AddComponent<Clock>();
            Application.Run();

            public class Clock : MonoBehaviour
            {
                void Update()
                {
                    Debug.Log($"Frame {Time.frameCount}: time {Time.time:F3}, delta {Time.deltaTime:F3}");
                    if (Time.frameCount == 3)
                    {
                        Application.Quit();
                    }
                }
            }
            ```

            ```text
            Frame 1: time 0.000, delta 0.033
            Frame 2: time 0.033, delta 0.033
            Frame 3: time 0.067, delta 0.033
            ```

            Both are floats (lesson 1.10.5), and `:F3` shows three decimal places (lesson 1.3.4). On your phone, every frame is exactly a thirtieth of a second, so delta time is always about 0.033 and the first frame's time is 0. In Unity, each frame's delta time is however long the last frame really took, so it changes from frame to frame.

            **Burning by the second:**

            ```
            private float _fuel = 2.75f;

            void Update()
            {
                _fuel -= Time.deltaTime;
                if (_fuel <= 0f)
                {
                    Debug.Log($"The torch goes out at {Time.time:F1} seconds.");
                    Application.Quit();
                }
            }
            ```

            - `_fuel` is the seconds of light left, a float with the f suffix.
            - Each frame takes away the time that frame stood for. At 30 frames a second, that's a thirtieth of a second, thirty times a second; at 60, a sixtieth, sixty times. Either way, one second of fuel a second.
            - `<= 0f`, not `== 0f`: adding up floats rarely lands exactly on a round number, so check whether it has got there or past.

            **The pattern.** For anything that changes over time, write how much it changes per second, and multiply that by Time.deltaTime each frame: `_health += RegenPerSecond * Time.deltaTime;`. For "when", compare Time.time with a time you worked out: `if (Time.time >= _nextChime)`.

            **Later.** Time also has a way to slow down or pause game time; lesson 6.1.5 is about pausing.

            **The rules:**

            1. Time.time is seconds since the game started; Time.deltaTime is seconds since the last frame.
            2. Multiply a per-second amount by Time.deltaTime in Update, and it's frame-rate independent.
            3. Compare times and amounts with `<=` and `>=`, never `==`.
            4. Use Time in Start, Update and later. Unity's documentation says Time.time isn't set during Awake.

            **Common mistakes:**

            - Taking away a fixed amount each frame, such as `_fuel -= 0.1f;`. It burns faster on a faster PC.
            - `private float _fuel = 2.75;`: **CS0664**, Literal of type double cannot be implicitly converted to type 'float'; use an 'F' suffix to create a literal of this type.
            - An int field: `_gold -= Time.deltaTime;` with `_gold` an int is **CS0266**, Cannot implicitly convert type 'float' to 'int'. Amounts that change smoothly are floats.
            """,
        UnderTheHood = """
            **Unity's clock.** At the start of each frame, Unity measures how long the last frame took, and that's Time.deltaTime; Time.time moves on by the same amount. A frame that took a long time, because the PC was busy, gives a big delta time, so things catch up and end up where they should. Unity caps delta time, so a long pause, such as dragging the window, doesn't make a game jump too far. The first frame's delta time can be tiny, or even 0, on some platforms.

            **Sharpen's clock.** Sharpen Engine counts game time itself. Each frame adds exactly 1 / Application.targetFrameRate seconds, whatever the real clock says, so Time.time on frame n is (n - 1) / 30 at the usual 30 frames a second. That's what makes a check print the same every run, even though the check runs frames as fast as it can. Time.realtimeSinceStartup gives the real time, which is different every run, so never print it in a check.

            **Floats add up slightly wrong.** A thirtieth of a second can't be stored exactly in a float, so thirty of them added together make very nearly 1, not exactly 1 (lesson 1.10.6). That's why a fuel check uses `<= 0f`. Comparing Time.time with a whole number of seconds is safer, because Unity and Sharpen keep their own count of time more precisely and only turn it into a float when you read it.
            """,
        Examples =
        [
            new WorkedExample(
                "Seeing the clock",
                """
                using Sharpen.Engine;

                new GameObject("Clock").AddComponent<Clock>();
                Application.Run();

                public class Clock : MonoBehaviour
                {
                    void Update()
                    {
                        Debug.Log($"Frame {Time.frameCount}: time {Time.time:F3}, delta {Time.deltaTime:F3}");
                        if (Time.frameCount == 3)
                        {
                            Application.Quit();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Frame 1: time 0.000, delta 0.033
                Frame 2: time 0.033, delta 0.033
                Frame 3: time 0.067, delta 0.033
                ```

                Time.time grows by the delta time each frame. On your phone that's always a thirtieth of a second; in Unity it changes every frame.

                **Try this:** add `Application.targetFrameRate = 10;` before the AddComponent line. Delta time becomes 0.100, and time goes 0.000, 0.100, 0.200.
                """),
            new WorkedExample(
                "A torch that burns by the second",
                """
                using Sharpen.Engine;

                new GameObject("Torch").AddComponent<Torch>();
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    private float _fuel = 2.75f;

                    void Update()
                    {
                        _fuel -= Time.deltaTime;
                        if (_fuel <= 0f)
                        {
                            Debug.Log($"The torch goes out at {Time.time:F1} seconds, on frame {Time.frameCount}.");
                            Application.Quit();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The torch goes out at 2.7 seconds, on frame 83.
                ```

                Each frame takes its delta time off the fuel. After 2.75 seconds, the fuel is used up, on frame 83 at 30 frames a second. Time.time is when that frame started, which is why it says 2.7.

                **Try this:** add `Application.targetFrameRate = 10;` before the AddComponent line. Now it prints `The torch goes out at 2.7 seconds, on frame 28.`: fewer, longer frames, and the same time. That's frame-rate independent.
                """),
            new WorkedExample(
                "A bell on every second",
                """
                using Sharpen.Engine;

                new GameObject("Belfry").AddComponent<Belfry>();
                Application.Run();

                public class Belfry : MonoBehaviour
                {
                    private float _nextChime = 1f;
                    private int _chimes;

                    void Update()
                    {
                        if (Time.time >= _nextChime)
                        {
                            _chimes++;
                            Debug.Log($"{Time.time:F1}s, frame {Time.frameCount}: the bell chimes {_chimes}.");
                            _nextChime += 1f;
                            if (_chimes == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                1.0s, frame 31: the bell chimes 1.
                2.0s, frame 61: the bell chimes 2.
                3.0s, frame 91: the bell chimes 3.
                ```

                The bell keeps the time of its next chime in a field. Each frame it asks whether that time has come; when it has, it chimes and moves the next chime a second on. Compare it with lesson 5.4.3's town clock, which counted frames: this one asks the clock, so it chimes once a second at any frame rate.

                **Try this:** add `Application.targetFrameRate = 10;` before the AddComponent line. The bell chimes at the same times, on frames 11, 21 and 31.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Application.targetFrameRate = 4;
                new GameObject("Sundial").AddComponent<Sundial>();
                Application.Run();

                public class Sundial : MonoBehaviour
                {
                    void Update()
                    {
                        Debug.Log($"{Time.time:F2}");
                        if (Time.frameCount == 3)
                        {
                            Application.Quit();
                        }
                    }
                }
                """,
                "What does this print?",
                ["0.00, then 0.25, then 0.50", "0.25, then 0.50, then 0.75", "1.00, then 2.00, then 3.00", "0.00, then 1.00, then 2.00"],
                0,
                "At 4 frames a second, each frame is 0.25 seconds. Time.time is the time at the start of the frame, and the first frame starts at 0 on your phone."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Application.targetFrameRate = 10;
                new GameObject("Torch").AddComponent<Torch>();
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    private float _fuel = 1.95f;

                    void Update()
                    {
                        _fuel -= 0.1f;
                        if (_fuel <= 0f)
                        {
                            Debug.Log($"Out after {Time.frameCount} frames.");
                            Application.Quit();
                        }
                    }
                }
                """,
                "This prints `Out after 20 frames.` What would it print at 30 frames a second?",
                ["Out after 20 frames., after only two thirds of a second", "Out after 60 frames., after two seconds", "Out after 20 frames., after two seconds", "Out after 6 frames."],
                0,
                "It takes 0.1 off every frame, however long the frame is, so it always lasts 20 frames. At 30 frames a second, that's two thirds of a second. With Time.deltaTime instead, it would last about 2 seconds at any frame rate."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Application.targetFrameRate = 4;
                new GameObject("Cart").AddComponent<Cart>();
                Application.Run();

                public class Cart : MonoBehaviour
                {
                    private float _metres;

                    void Update()
                    {
                        _metres += 2f * Time.deltaTime;
                        if (Time.frameCount == 4)
                        {
                            Debug.Log($"{_metres:F1} metres");
                            Application.Quit();
                        }
                    }
                }
                """,
                "What does this print?",
                ["2.0 metres", "8.0 metres", "0.5 metres", "1.5 metres"],
                0,
                "Each frame is 0.25 seconds, so each adds 2 × 0.25 = 0.5 metres. Four frames add up to a second, and 2 metres: 2 metres a second."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Fewer, longer frames",
                Prompt = """
                    This torch burns by the second. Set `Application.targetFrameRate` to 10 in the set-up, before the torch is made, and add the frame number to the line it logs. The time stays the same; only the frame changes:

                    ```text
                    The torch goes out at 2.7 seconds, on frame 28.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 2.75f;

                        void Update()
                        {
                            _fuel -= Time.deltaTime;
                            if (_fuel <= 0f)
                            {
                                Debug.Log($"The torch goes out at {Time.time:F1} seconds.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The torch goes out at 2.7 seconds, on frame 28.",
                MustContain = ["Application.targetFrameRate = 10;", "{Time.frameCount}", "Time.deltaTime"],
                MustNotContain = ["frame 28"],
                Hint = "One new line at the top of the set-up, and `, on frame {Time.frameCount}` in the log.",
                Solution = """
                    using Sharpen.Engine;

                    Application.targetFrameRate = 10;
                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 2.75f;

                        void Update()
                        {
                            _fuel -= Time.deltaTime;
                            if (_fuel <= 0f)
                            {
                                Debug.Log($"The torch goes out at {Time.time:F1} seconds, on frame {Time.frameCount}.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The sundial",
                Prompt = """
                    Write a program that sets `Application.targetFrameRate` to 4, with a script called `Sundial` whose Update logs Time.time with two decimal places, and quits on frame 4:

                    ```text
                    The shadow moves: 0.00 seconds.
                    The shadow moves: 0.25 seconds.
                    The shadow moves: 0.50 seconds.
                    The shadow moves: 0.75 seconds.
                    ```
                    """,
                ExpectedOutput = "The shadow moves: 0.00 seconds.\nThe shadow moves: 0.25 seconds.\nThe shadow moves: 0.50 seconds.\nThe shadow moves: 0.75 seconds.",
                MustContain = ["Application.targetFrameRate = 4;", "AddComponent<Sundial>()", "Time.time:F2", "Application.Quit();"],
                MustNotContain = ["0.25 seconds", "0.75"],
                Hint = "Log `$\"The shadow moves: {Time.time:F2} seconds.\"`, then quit when Time.frameCount is 4.",
                Solution = """
                    using Sharpen.Engine;

                    Application.targetFrameRate = 4;
                    new GameObject("Sundial").AddComponent<Sundial>();
                    Application.Run();

                    public class Sundial : MonoBehaviour
                    {
                        void Update()
                        {
                            Debug.Log($"The shadow moves: {Time.time:F2} seconds.");
                            if (Time.frameCount == 4)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Three metres a second",
                Prompt = """
                    Write a program that sets `Application.targetFrameRate` to 4, with a script called `Cart`. The cart moves 3 metres a second: each Update adds `Speed * Time.deltaTime` to a float field, where `Speed` is a const float of 3. It logs the frame and the distance with two decimal places, and quits on frame 4, a second in:

                    ```text
                    Frame 1: the cart has gone 0.75 metres.
                    Frame 2: the cart has gone 1.50 metres.
                    Frame 3: the cart has gone 2.25 metres.
                    Frame 4: the cart has gone 3.00 metres.
                    ```
                    """,
                ExpectedOutput = "Frame 1: the cart has gone 0.75 metres.\nFrame 2: the cart has gone 1.50 metres.\nFrame 3: the cart has gone 2.25 metres.\nFrame 4: the cart has gone 3.00 metres.",
                MustContain = ["Application.targetFrameRate = 4;", "const float Speed = 3f;", "Speed * Time.deltaTime", ":F2}"],
                MustNotContain = ["0.75", "+= 0.", "3.00"],
                Hint = "A field `private float _metres;` and `private const float Speed = 3f;`. Each Update: `_metres += Speed * Time.deltaTime;`, then log, then quit on frame 4.",
                Solution = """
                    using Sharpen.Engine;

                    Application.targetFrameRate = 4;
                    new GameObject("Cart").AddComponent<Cart>();
                    Application.Run();

                    public class Cart : MonoBehaviour
                    {
                        private const float Speed = 3f;
                        private float _metres;

                        void Update()
                        {
                            _metres += Speed * Time.deltaTime;
                            Debug.Log($"Frame {Time.frameCount}: the cart has gone {_metres:F2} metres.");
                            if (Time.frameCount == 4)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A shield that fades",
                Prompt = """
                    Write a program with a script called `Shield`. Its Start logs `A shield of light surrounds Ayla.` and works out when the shield ends: Time.time plus 1.5 seconds, kept in a float field. Its Update checks each frame whether that time has come; when it has, it logs the time with one decimal place and the frame number, and quits:

                    ```text
                    A shield of light surrounds Ayla.
                    The shield fades at 1.5 seconds, on frame 46.
                    ```
                    """,
                ExpectedOutput = "A shield of light surrounds Ayla.\nThe shield fades at 1.5 seconds, on frame 46.",
                MustContain = ["AddComponent<Shield>()", "void Start()", "Time.time + 1.5f", "Time.time >=", "Application.Quit();"],
                MustNotContain = ["1.5 seconds", "frame 46"],
                Hint = "In Start, `_endsAt = Time.time + 1.5f;`. In Update, `if (Time.time >= _endsAt) { ... }`, logging `{Time.time:F1}` and `{Time.frameCount}`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Shield").AddComponent<Shield>();
                    Application.Run();

                    public class Shield : MonoBehaviour
                    {
                        private float _endsAt;

                        void Start()
                        {
                            Debug.Log("A shield of light surrounds Ayla.");
                            _endsAt = Time.time + 1.5f;
                        }

                        void Update()
                        {
                            if (Time.time >= _endsAt)
                            {
                                Debug.Log($"The shield fades at {Time.time:F1} seconds, on frame {Time.frameCount}.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the candle",
                Prompt = """
                    Without looking back, write a program with a script called `Candle` that has 1.25 seconds of wax in a float field. Each frame burns the wax with Time.deltaTime. When the wax is used up, it logs the time with one decimal place, and quits:

                    ```text
                    The candle gutters out at 1.2 seconds.
                    ```
                    """,
                ExpectedOutput = "The candle gutters out at 1.2 seconds.",
                MustContain = ["AddComponent<Candle>()", "1.25f", "-= Time.deltaTime", "<= 0f", "{Time.time:F1}", "Application.Quit();"],
                MustNotContain = ["1.2 seconds"],
                Hint = "The torch's shape: a float field with the f suffix, `-= Time.deltaTime` each Update, and an if with `<= 0f`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Candle").AddComponent<Candle>();
                    Application.Run();

                    public class Candle : MonoBehaviour
                    {
                        private float _wax = 1.25f;

                        void Update()
                        {
                            _wax -= Time.deltaTime;
                            if (_wax <= 0f)
                            {
                                Debug.Log($"The candle gutters out at {Time.time:F1} seconds.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A windy night",
                Prompt = """
                    The set-up makes the torch burn twice as fast, with its BurnRate property, but the torch ignores it. Make Update take away `BurnRate * Time.deltaTime` each frame, so the 5.5 seconds of fuel last half as long:

                    ```text
                    The torch goes out at 2.7 seconds.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Torch").AddComponent<Torch>();
                    torch.BurnRate = 2f;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 5.5f;

                        public float BurnRate { get; set; } = 1f;

                        void Update()
                        {
                            _fuel -= Time.deltaTime;
                            if (_fuel <= 0f)
                            {
                                Debug.Log($"The torch goes out at {Time.time:F1} seconds.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The torch goes out at 2.7 seconds.",
                MustContain = ["BurnRate * Time.deltaTime"],
                MustNotContain = ["2.75f"],
                Hint = "BurnRate is fuel per second. Multiply it by the seconds this frame stood for.",
                Solution = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Torch").AddComponent<Torch>();
                    torch.BurnRate = 2f;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 5.5f;

                        public float BurnRate { get; set; } = 1f;

                        void Update()
                        {
                            _fuel -= BurnRate * Time.deltaTime;
                            if (_fuel <= 0f)
                            {
                                Debug.Log($"The torch goes out at {Time.time:F1} seconds.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Healing over time",
                Prompt = """
                    Write a program with a script called `Regeneration` on a game object called `Ayla`. Her health is a float starting at 9, and it grows by 4 a second, never past 20: use `Math.Min` (lesson 1.10.3) with `RegenPerSecond * Time.deltaTime`. Once her health reaches 20, log when, and quit. Before that, each time Time.time reaches the next whole second (kept in a field starting at 1), log her health with one decimal place:

                    ```text
                    1.0s: Ayla has 13.1 health.
                    2.0s: Ayla has 17.1 health.
                    Ayla is fully healed at 2.7 seconds.
                    ```
                    """,
                ExpectedOutput = "1.0s: Ayla has 13.1 health.\n2.0s: Ayla has 17.1 health.\nAyla is fully healed at 2.7 seconds.",
                MustContain = ["AddComponent<Regeneration>()", "Math.Min(", "RegenPerSecond * Time.deltaTime", "Time.time >=", "{name}", "Application.Quit();"],
                MustNotContain = ["13.1", "2.7 seconds"],
                Hint = "Each Update: work out the new health with Math.Min; if it's reached the most, log and quit, and return; otherwise, if `Time.time >= _nextReport`, log and add 1 to `_nextReport`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Regeneration>();
                    Application.Run();

                    public class Regeneration : MonoBehaviour
                    {
                        private const float MaxHealth = 20f;
                        private const float RegenPerSecond = 4f;
                        private float _health = 9f;
                        private float _nextReport = 1f;

                        void Update()
                        {
                            _health = Math.Min(MaxHealth, _health + RegenPerSecond * Time.deltaTime);
                            if (_health >= MaxHealth)
                            {
                                Debug.Log($"{name} is fully healed at {Time.time:F1} seconds.");
                                Application.Quit();
                                return;
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {name} has {_health:F1} health.");
                                _nextReport += 1f;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The poison's bite",
                Prompt = """
                    Write a program with a script called `Poison` on a game object called `Ayla`, who has 30 health in an int field. Keep the poison's numbers in consts: it bites every 0.5 seconds, for 3 damage, 4 times. Its Start logs `Ayla is poisoned!` and works out the time of the first bite from Time.time. Each time Time.time reaches the next bite, the poison bites, logs the time with one decimal place and Ayla's health, and moves the next bite on. After the last bite, it logs `The poison wears off.` and quits:

                    ```text
                    Ayla is poisoned!
                    0.5s: the poison bites for 3. Ayla has 27 health.
                    1.0s: the poison bites for 3. Ayla has 24 health.
                    1.5s: the poison bites for 3. Ayla has 21 health.
                    2.0s: the poison bites for 3. Ayla has 18 health.
                    The poison wears off.
                    ```
                    """,
                ExpectedOutput = "Ayla is poisoned!\n0.5s: the poison bites for 3. Ayla has 27 health.\n1.0s: the poison bites for 3. Ayla has 24 health.\n1.5s: the poison bites for 3. Ayla has 21 health.\n2.0s: the poison bites for 3. Ayla has 18 health.\nThe poison wears off.",
                MustContain = ["AddComponent<Poison>()", "const float BiteEvery = 0.5f;", "const int Damage = 3;", "const int Bites = 4;", "Time.time >=", "void Start()", "Application.Quit();"],
                MustNotContain = ["for 3.", "27 health", "0.5s:"],
                Hint = "Fields for health, the next bite's time and the bites so far. In Update, `if (Time.time >= _nextBite)`, call a private method Bite that takes Damage off, counts the bite, logs, adds BiteEvery to `_nextBite`, and quits once the count reaches Bites.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Poison>();
                    Application.Run();

                    public class Poison : MonoBehaviour
                    {
                        private const float BiteEvery = 0.5f;
                        private const int Damage = 3;
                        private const int Bites = 4;
                        private int _health = 30;
                        private int _bites;
                        private float _nextBite;

                        void Start()
                        {
                            Debug.Log($"{name} is poisoned!");
                            _nextBite = Time.time + BiteEvery;
                        }

                        void Update()
                        {
                            if (Time.time >= _nextBite)
                            {
                                Bite();
                            }
                        }

                        private void Bite()
                        {
                            _health -= Damage;
                            _bites++;
                            Debug.Log($"{Time.time:F1}s: the poison bites for {Damage}. {name} has {_health} health.");
                            _nextBite += BiteEvery;
                            if (_bites == Bites)
                            {
                                Debug.Log("The poison wears off.");
                                Application.Quit();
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
                Id = "5.4.4.pc1",
                Title = "Your PC's delta time",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called DeltaWatch with the code below. It logs once a second, so the Console window stays readable, and switches itself off after five lines.
                    2. Put it on a new empty game object called Delta Watch, and press Play. Read the Console window, then stop.

                    ```
                    using UnityEngine;

                    public class DeltaWatch : MonoBehaviour
                    {
                        private float _nextLog = 1f;
                        private int _lines;

                        void Update()
                        {
                            if (Time.time < _nextLog)
                            {
                                return;
                            }

                            Debug.Log($"{Time.time:F2}s: this frame stood for {Time.deltaTime:F4} seconds.");
                            _nextLog += 1f;
                            _lines++;
                            if (_lines == 5)
                            {
                                enabled = false;
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Five lines, about a second apart. The time on each is a little past a whole second, such as `1.01s`, because the line is logged on the first frame that starts after it. The delta time is small, such as 0.0167 at 60 frames a second or 0.0069 at 144, and it wobbles a little from line to line. Yours depends on your PC and screen.
                    """,
                Troubleshooting = """
                    - The numbers use a comma, such as `0,0167`: your PC's language writes decimals that way. That's fine.
                    - More than five lines: `enabled = false;` is missing, or `_lines` isn't counted.
                    - Delta time is much bigger on the first line: the game was busy starting up. Later lines settle down.
                    """,
            },
            new PcTask
            {
                Id = "5.4.4.pc2",
                Title = "A torch that lasts on any PC",
                Steps = """
                    1. Make a MonoBehaviour Script called Torch with the code below: the torch from the lesson. Unity's Editor ignores Application.Quit, so this one switches itself off when it goes out.
                    2. Put it on a new empty game object called Torch, press Play, and wait for its line. Then stop.
                    3. In your IDE, change `_fuel -= Time.deltaTime;` to `_fuel -= 0.1f;`, save, and play again. Then change it back, and save.

                    ```
                    using UnityEngine;

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 2.75f;

                        void Update()
                        {
                            _fuel -= Time.deltaTime;
                            if (_fuel <= 0f)
                            {
                                Debug.Log($"The torch goes out at {Time.time:F1} seconds, on frame {Time.frameCount}.");
                                enabled = false;
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    With Time.deltaTime, the torch goes out close to 2.7 or 2.8 seconds after you press Play, whatever your frame rate: the frame number is your PC's own, much bigger at a high frame rate. With 0.1f a frame, it goes out after 28 frames, however long they took: under half a second at 60 frames a second.
                    """,
                Troubleshooting = """
                    - An error about a double: you wrote 2.75 without the f, or 0.1 without the f. Floats need the suffix.
                    - The time is far bigger than 2.8: the Editor was slow to start the game. Play it again: later runs are steadier.
                    - The line appears over and over: `enabled = false;` is missing.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.4.d1",
                Prompt = """
                    This won't build: **CS0664**, Literal of type double cannot be implicitly converted to type 'float'; use an 'F' suffix to create a literal of this type. Fix it so it logs:

                    ```text
                    The candle gutters out at 1.2 seconds.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Candle").AddComponent<Candle>();
                    Application.Run();

                    public class Candle : MonoBehaviour
                    {
                        private float _wax = 1.25;

                        void Update()
                        {
                            _wax -= Time.deltaTime;
                            if (_wax <= 0f)
                            {
                                Debug.Log($"The candle gutters out at {Time.time:F1} seconds.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The candle gutters out at 1.2 seconds.",
                Hint = "A number with a decimal point is a double unless it ends with f.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Candle").AddComponent<Candle>();
                    Application.Run();

                    public class Candle : MonoBehaviour
                    {
                        private float _wax = 1.25f;

                        void Update()
                        {
                            _wax -= Time.deltaTime;
                            if (_wax <= 0f)
                            {
                                Debug.Log($"The candle gutters out at {Time.time:F1} seconds.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.4.d2",
                Prompt = """
                    This torch should burn for 2.75 seconds at any frame rate, but it goes out after less than one. Fix it so it logs:

                    ```text
                    The torch goes out at 2.7 seconds.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 2.75f;

                        void Update()
                        {
                            _fuel -= 0.1f;
                            if (_fuel <= 0f)
                            {
                                Debug.Log($"The torch goes out at {Time.time:F1} seconds.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The torch goes out at 2.7 seconds.",
                Hint = "0.1f is taken off every frame, however short the frame. How much time did this frame stand for?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 2.75f;

                        void Update()
                        {
                            _fuel -= Time.deltaTime;
                            if (_fuel <= 0f)
                            {
                                Debug.Log($"The torch goes out at {Time.time:F1} seconds.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is Time.deltaTime?",
                null,
                ["The time in seconds since the last frame", "The time in seconds since the game started", "The number of frames so far", "The frame rate"],
                0,
                "Delta means change: it's how much time this frame stands for. Time.time is the time since the game started."),
            new QuizQuestion(
                "A torch should lose 1 fuel per second. Which line in Update does that at any frame rate?",
                null,
                ["_fuel -= Time.deltaTime;", "_fuel -= 1f;", "_fuel -= Time.time;", "_fuel -= 1f / 60f;"],
                0,
                "Taking away the time each frame stood for adds up to one per second, however many frames there are."),
            new QuizQuestion(
                "Why check `_fuel <= 0f` rather than `_fuel == 0f`?",
                null,
                ["Floats added up rarely land exactly on a round number, so the fuel may go from just above 0 to just below it", "== doesn't work on floats", "<= is faster", "0f isn't a float"],
                0,
                "A thirtieth of a second can't be stored exactly, so the sum skips past 0 rather than landing on it."),
            new QuizQuestion(
                "What does frame-rate independent mean?",
                null,
                ["Working the same however many frames a second the game runs", "Running at a fixed 30 frames a second", "Not using Update at all", "Ignoring Application.targetFrameRate"],
                0,
                "Multiplying per-second amounts by delta time is the usual way to get it."),
            new QuizQuestion(
                "How does a script do something once every second?",
                null,
                ["Keep the time of the next one in a field, check Time.time >= it each Update, and move it on a second each time", "Count 60 frames", "Call Update once a second", "Check Time.time == 1f, 2f and so on"],
                0,
                "Asking the clock works at any frame rate; counting frames doesn't, and == may never be true."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.4.c1", "What are Time.time and Time.deltaTime?", "Time.time: seconds since the game started, at the start of this frame. Time.deltaTime: seconds since the last frame."),
            new RecapCard("5.4.4.c2", "How do you make something change at the same speed on any PC?", "Write its rate per second, and add or take away rate * Time.deltaTime each Update. That's frame-rate independent."),
            new RecapCard("5.4.4.c3", "How do you compare an amount that changes over time with a limit?", "With <= or >=, never ==: floats added up skip past round numbers rather than landing on them."),
            new RecapCard("5.4.4.c4", "How do you do something at a time to come?", "Work the time out once, such as Time.time + 1.5f in Start, and check Time.time >= it in Update."),
        ],
    };

    private static LessonContent OnEnableAndOnDisable() => new()
    {
        LessonId = "5.4.5",
        Concept = """
            Lesson 5.3.7 switched scripts and game objects off and on. Unity tells a script when that happens, with two more messages: OnEnable when it's switched on, and OnDisable when it's switched off.

            OnEnable is called each time a script starts running: just after its Awake, when it's made on an active game object, and again every time it's enabled or its game object is switched on. OnDisable is called each time it stops: when it's disabled, when its game object is switched off, when it's destroyed, and when the game ends. Awake and Start happen once; these two can happen many times, always in turn: on, off, on, off.

            **Why you'd want it.** A script that listens to an event (unit 3.7) should only listen while it's running. A guard who's gone off duty shouldn't grab his spear when the alarm rings, and a guard who's been destroyed must never be called again. So the classic use of the pair is to subscribe in OnEnable and unsubscribe in OnDisable. Then a script hears events exactly while it's switched on.

            Think of the sign on a shop door. You turn it to Open when you open up, and back to Closed when you shut, as many times as you like. You never open without turning the sign, and never leave it saying Open when you've gone home.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Lamp lamp = new GameObject("Lamp").AddComponent<Lamp>();
            lamp.enabled = false;
            lamp.enabled = true;
            Application.Run();

            public class Lamp : MonoBehaviour
            {
                void OnEnable()
                {
                    Debug.Log("The lamp is lit.");
                }

                void OnDisable()
                {
                    Debug.Log("The lamp goes dark.");
                }
            }
            ```

            ```text
            The lamp is lit.
            The lamp goes dark.
            The lamp is lit.
            The lamp goes dark.
            ```

            **Piece by piece:**

            - AddComponent makes the Lamp on an active game object, so it's switched on: OnEnable runs, straight after Awake if it had one.
            - `lamp.enabled = false;` switches it off: OnDisable. `lamp.enabled = true;` switches it on again: OnEnable again.
            - The game has nothing to do, so it ends after its first frame. Everything is switched off as the game ends, so OnDisable runs one last time. In Unity, stopping Play mode does the same.

            **Listening while switched on:**

            ```
            void OnEnable()
            {
                Alarm.Raised += Respond;
            }

            void OnDisable()
            {
                Alarm.Raised -= Respond;
            }
            ```

            Alarm is a static class with a static event (lesson 3.7.2), which lasts as long as the game. The guard subscribes as he's switched on and unsubscribes as he's switched off, so a guard who's off duty, or gone, is never called. Every += has its -= in the matching message.

            **The order.** For a script made on an active game object: Awake, then OnEnable, then, when the game plays, Start. OnEnable comes before Start, so a script can listen before anything has started.

            **The rules:**

            1. OnEnable runs each time the script is switched on, starting just after Awake.
            2. OnDisable runs each time it's switched off, destroyed, or the game ends.
            3. Subscribe in OnEnable, unsubscribe in OnDisable: always both.
            4. Anything you need in OnEnable must be ready by then: get it in Awake.

            **Common mistakes:**

            - Misspelling them, as `OnEnabled` or `OnDisabled`. They're silently never called, so the script never listens, or never stops.
            - Subscribing in OnEnable without unsubscribing in OnDisable. A switched-off script still answers, and each time it's switched on again, it subscribes once more, so it answers twice, then three times.
            - Subscribing in Start. Start runs once, so after the script has been switched off and on, it's no longer listening.
            """,
        UnderTheHood = """
            **When Unity calls OnDisable.** Unity's documentation lists the moments: when the script is disabled, from code or with its checkbox in the Inspector; when its game object is switched off; when it or its game object is destroyed; and when its scene is unloaded, which includes the game ending. A script that's already switched off isn't switched off again, so a disabled script gets no OnDisable when the game ends.

            **Why it matters most with static events.** A static event lasts as long as the game (lesson 3.7.6). A script that subscribes and never unsubscribes stays in the event's list after it's destroyed, and the event keeps calling it. In Unity, the method then runs on a destroyed script, and as soon as it touches its game object, Unity throws an exception (lesson 5.4.9). Unsubscribing in OnDisable rules that out, because OnDisable runs before a script is destroyed.

            **On your phone.** Sharpen Engine keeps a flag for each script saying whether it's running. Whenever something changes, enabled, SetActive, a new parent or a Destroy, it checks each script under it: one that should now be running and isn't gets OnEnable, and one that's running and shouldn't be gets OnDisable.
            """,
        Examples =
        [
            new WorkedExample(
                "On, off, on, off",
                """
                using Sharpen.Engine;

                Lamp lamp = new GameObject("Lamp").AddComponent<Lamp>();
                lamp.enabled = false;
                lamp.enabled = true;
                Application.Run();

                public class Lamp : MonoBehaviour
                {
                    void OnEnable()
                    {
                        Debug.Log("The lamp is lit.");
                    }

                    void OnDisable()
                    {
                        Debug.Log("The lamp goes dark.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The lamp is lit.
                The lamp goes dark.
                The lamp is lit.
                The lamp goes dark.
                ```

                Each switch makes its message run: on as it's added, off, on, and off once more as the game ends.

                **Try this:** replace the two `lamp.enabled` lines with `lamp.gameObject.SetActive(false);` and `lamp.gameObject.SetActive(true);`. Switching the game object off and on does the same to its scripts.
                """),
            new WorkedExample(
                "Listening only while on watch",
                """
                using Sharpen.Engine;

                GameObject brom = new GameObject("Brom");
                brom.AddComponent<Watchman>();
                Belfry belfry = new GameObject("Bell Tower").AddComponent<Belfry>();
                belfry.Guard = brom;
                Application.Run();

                public static class Alarm
                {
                    public static event Action? Raised;

                    public static void Raise()
                    {
                        Debug.Log("The alarm bell rings!");
                        Raised?.Invoke();
                    }
                }

                public class Watchman : MonoBehaviour
                {
                    void OnEnable()
                    {
                        Alarm.Raised += Respond;
                        Debug.Log($"{name} is on watch.");
                    }

                    void OnDisable()
                    {
                        Alarm.Raised -= Respond;
                        Debug.Log($"{name} is off watch.");
                    }

                    private void Respond()
                    {
                        Debug.Log($"{name} grabs his spear.");
                    }
                }

                public class Belfry : MonoBehaviour
                {
                    public GameObject? Guard { get; set; }

                    void Start()
                    {
                        Alarm.Raise();
                        if (Guard != null)
                        {
                            Debug.Log($"{Guard.name} goes off duty.");
                            Guard.SetActive(false);
                        }

                        Alarm.Raise();
                    }
                }
                """,
                """
                This prints:

                ```text
                Brom is on watch.
                The alarm bell rings!
                Brom grabs his spear.
                Brom goes off duty.
                Brom is off watch.
                The alarm bell rings!
                ```

                Brom subscribes as soon as he's made, so he hears the first alarm. When the belfry switches his game object off, his OnDisable unsubscribes him, right there inside SetActive, so the second alarm rings to nobody. When the game ends, he's already off, so there's no second `off watch`.

                **Try this:** delete the line `Alarm.Raised -= Respond;`, and run it. Brom grabs his spear at the second alarm too, though he's off duty.
                """),
            new WorkedExample(
                "A gold display that listens to its purse",
                """
                using Sharpen.Engine;

                GameObject ayla = new GameObject("Ayla");
                ayla.AddComponent<Purse>();
                ayla.AddComponent<GoldDisplay>();
                ayla.AddComponent<Adventure>();
                Application.Run();

                public class Purse : MonoBehaviour
                {
                    public int Gold { get; private set; }

                    public event Action<int>? GoldChanged;

                    public void Earn(int amount)
                    {
                        Gold += amount;
                        GoldChanged?.Invoke(Gold);
                    }
                }

                public class GoldDisplay : MonoBehaviour
                {
                    private Purse? _purse;

                    void Awake()
                    {
                        _purse = GetComponent<Purse>();
                    }

                    void OnEnable()
                    {
                        if (_purse != null)
                        {
                            _purse.GoldChanged += Show;
                        }
                    }

                    void OnDisable()
                    {
                        if (_purse != null)
                        {
                            _purse.GoldChanged -= Show;
                        }
                    }

                    private void Show(int gold)
                    {
                        Debug.Log($"Purse: {gold} gold");
                    }
                }

                public class Adventure : MonoBehaviour
                {
                    void Start()
                    {
                        Purse? purse = GetComponent<Purse>();
                        GoldDisplay? display = GetComponent<GoldDisplay>();
                        if (purse == null || display == null)
                        {
                            return;
                        }

                        purse.Earn(5);
                        display.enabled = false;
                        purse.Earn(3);
                        display.enabled = true;
                        purse.Earn(2);
                    }
                }
                """,
                """
                This prints:

                ```text
                Purse: 5 gold
                Purse: 10 gold
                ```

                The display gets its purse in Awake, which runs before OnEnable, so the purse is ready when OnEnable subscribes. While the display is switched off, the 3 gold is earned without it hearing; once it's on again, it hears the next change, and the total has been right all along.

                **Try this:** move the subscribing line from OnEnable into a Start, and delete OnDisable. Now the display shows all three totals, even while it's switched off: it never stops listening.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject tower = new GameObject("Tower");
                tower.AddComponent<Beacon>();
                tower.SetActive(false);
                tower.SetActive(true);
                Application.Run();

                public class Beacon : MonoBehaviour
                {
                    void OnEnable()
                    {
                        Debug.Log("on");
                    }

                    void OnDisable()
                    {
                        Debug.Log("off");
                    }
                }
                """,
                "What does this print, line by line?",
                ["on, off, on, off", "on, off, on", "on, on", "off, on"],
                0,
                "Adding it switches it on; switching the game object off and on again runs both messages; and the game ending switches it off once more."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Guard guard = new GameObject("Brom").AddComponent<Guard>();
                guard.enabled = false;
                guard.enabled = true;
                new GameObject("Bell").AddComponent<Belfry>();
                Application.Run();

                public static class Alarm
                {
                    public static event Action? Raised;

                    public static void Raise() => Raised?.Invoke();
                }

                public class Guard : MonoBehaviour
                {
                    void OnEnable()
                    {
                        Alarm.Raised += Respond;
                    }

                    private void Respond()
                    {
                        Debug.Log($"{name} grabs his spear.");
                    }
                }

                public class Belfry : MonoBehaviour
                {
                    void Start()
                    {
                        Alarm.Raise();
                    }
                }
                """,
                "There's no OnDisable. What does this print when the alarm is raised once?",
                ["Brom grabs his spear. twice", "Brom grabs his spear. once", "Nothing", "Brom grabs his spear. three times"],
                0,
                "OnEnable ran twice, as the guard was added and enabled again, and nothing unsubscribed in between. So Respond is in the event twice, and runs twice."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Tavern").AddComponent<Tavern>();
                Application.Run();

                public class Tavern : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Start");
                    }

                    void OnEnable()
                    {
                        Debug.Log("OnEnable");
                    }

                    void Awake()
                    {
                        Debug.Log("Awake");
                    }
                }
                """,
                "The messages are written in an odd order. What does this print?",
                ["Awake, OnEnable, Start", "Start, OnEnable, Awake", "OnEnable, Awake, Start", "Awake, Start, OnEnable"],
                0,
                "Unity calls the messages in its own order, whatever order you write them in: Awake, then OnEnable, then Start."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The lamp goes dark",
                Prompt = """
                    The lamp says when it's lit, but not when it goes dark. Give it an OnDisable that logs `The lamp goes dark.`, so the program logs:

                    ```text
                    The lamp is lit.
                    The lamp goes dark.
                    The lamp is lit.
                    The lamp goes dark.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Lamp lamp = new GameObject("Lamp").AddComponent<Lamp>();
                    lamp.enabled = false;
                    lamp.enabled = true;
                    Application.Run();

                    public class Lamp : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Debug.Log("The lamp is lit.");
                        }
                    }
                    """,
                ExpectedOutput = "The lamp is lit.\nThe lamp goes dark.\nThe lamp is lit.\nThe lamp goes dark.",
                MustContain = ["void OnDisable()"],
                Hint = "OnDisable is written like OnEnable. Count the switches: it runs twice, the last time as the game ends.",
                Solution = """
                    using Sharpen.Engine;

                    Lamp lamp = new GameObject("Lamp").AddComponent<Lamp>();
                    lamp.enabled = false;
                    lamp.enabled = true;
                    Application.Run();

                    public class Lamp : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Debug.Log("The lamp is lit.");
                        }

                        void OnDisable()
                        {
                            Debug.Log("The lamp goes dark.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Market days",
                Prompt = """
                    Write a program with a script called `Stall`. It counts the days it has opened in an int field: its OnEnable adds one and logs the day, and its OnDisable logs that it closes. In the set-up, add it to a game object called `Stall`, then disable it, enable it and disable it again, and run the game. It's switched off when the game ends, so the game ending adds nothing:

                    ```text
                    The stall opens (day 1).
                    The stall closes.
                    The stall opens (day 2).
                    The stall closes.
                    ```
                    """,
                ExpectedOutput = "The stall opens (day 1).\nThe stall closes.\nThe stall opens (day 2).\nThe stall closes.",
                MustContain = ["AddComponent<Stall>()", "void OnEnable()", "void OnDisable()", "_days++", ".enabled = false;", ".enabled = true;"],
                MustNotContain = ["day 1", "day 2"],
                Hint = "A field `private int _days;`. OnEnable: `_days++;` then log `$\"The stall opens (day {_days}).\"`. In the set-up, keep the Stall in a variable to switch it.",
                Solution = """
                    using Sharpen.Engine;

                    Stall stall = new GameObject("Stall").AddComponent<Stall>();
                    stall.enabled = false;
                    stall.enabled = true;
                    stall.enabled = false;
                    Application.Run();

                    public class Stall : MonoBehaviour
                    {
                        private int _days;

                        void OnEnable()
                        {
                            _days++;
                            Debug.Log($"The stall opens (day {_days}).");
                        }

                        void OnDisable()
                        {
                            Debug.Log("The stall closes.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Rain on the washing",
                Prompt = """
                    Write a program with a static class `Weather`, holding a static event `RainStarted` (an Action) and a static method `StartRain()` that logs `Rain begins to fall.` and raises the event. A script called `Farmer`, on a game object called `Old Tam`, subscribes a private method of its own in OnEnable and unsubscribes it in OnDisable; the method logs that the farmer brings in the washing. A script called `Sky` starts the rain in its Start:

                    ```text
                    Rain begins to fall.
                    Old Tam brings in the washing.
                    ```
                    """,
                ExpectedOutput = "Rain begins to fall.\nOld Tam brings in the washing.",
                MustContain = ["static class Weather", "public static event Action? RainStarted;", "Weather.RainStarted +=", "Weather.RainStarted -=", "void OnEnable()", "void OnDisable()", "Weather.StartRain();"],
                MustNotContain = ["Old Tam brings"],
                Hint = "Weather looks like the lesson's Alarm. In Farmer, `Weather.RainStarted += BringInWashing;` in OnEnable and `-=` in OnDisable; BringInWashing logs with `{name}`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Old Tam").AddComponent<Farmer>();
                    new GameObject("Sky").AddComponent<Sky>();
                    Application.Run();

                    public static class Weather
                    {
                        public static event Action? RainStarted;

                        public static void StartRain()
                        {
                            Debug.Log("Rain begins to fall.");
                            RainStarted?.Invoke();
                        }
                    }

                    public class Farmer : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Weather.RainStarted += BringInWashing;
                        }

                        void OnDisable()
                        {
                            Weather.RainStarted -= BringInWashing;
                        }

                        private void BringInWashing()
                        {
                            Debug.Log($"{name} brings in the washing.");
                        }
                    }

                    public class Sky : MonoBehaviour
                    {
                        void Start()
                        {
                            Weather.StartRain();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Opening the tavern",
                Prompt = """
                    Write a program with a script called `Tavern` whose Awake, OnEnable and Start each log a line. The set-up adds it to a game object called `Tavern`, then logs `Playing.` before running the game. Work out the order before you run it:

                    ```text
                    Awake: the tavern is built.
                    OnEnable: the doors open.
                    Playing.
                    Start: the first guest arrives.
                    ```
                    """,
                ExpectedOutput = "Awake: the tavern is built.\nOnEnable: the doors open.\nPlaying.\nStart: the first guest arrives.",
                MustContain = ["AddComponent<Tavern>()", "void Awake()", "void OnEnable()", "void Start()", "Debug.Log(\"Playing.\");"],
                Hint = "AddComponent runs Awake and then OnEnable before it returns. Start waits for Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Tavern").AddComponent<Tavern>();
                    Debug.Log("Playing.");
                    Application.Run();

                    public class Tavern : MonoBehaviour
                    {
                        void Awake()
                        {
                            Debug.Log("Awake: the tavern is built.");
                        }

                        void OnEnable()
                        {
                            Debug.Log("OnEnable: the doors open.");
                        }

                        void Start()
                        {
                            Debug.Log("Start: the first guest arrives.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: off duty",
                Prompt = """
                    Without looking back, write the alarm program: a static class `Alarm` whose static `Raise()` logs `The alarm bell rings!` and raises a static event `Raised`; a `Watchman` script on a game object called `Brom`, which subscribes in OnEnable, unsubscribes in OnDisable, and answers with a line of its own; and a `Belfry` script, handed Brom's game object in the set-up through a property `Guard`, whose Start raises the alarm, sends the guard off duty by switching his game object off, and raises it again:

                    ```text
                    The alarm bell rings!
                    Brom grabs his spear.
                    Brom goes off duty.
                    The alarm bell rings!
                    ```
                    """,
                ExpectedOutput = "The alarm bell rings!\nBrom grabs his spear.\nBrom goes off duty.\nThe alarm bell rings!",
                MustContain = ["static class Alarm", "Alarm.Raised += ", "Alarm.Raised -= ", "void OnEnable()", "void OnDisable()", "Guard.SetActive(false);"],
                MustNotContain = ["Brom grabs", "Brom goes"],
                Hint = "Three classes and four set-up lines. Belfry's Start: Raise, then (if Guard isn't null) log and SetActive(false), then Raise again. Use `{name}` and `{Guard.name}` for Brom's name.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject brom = new GameObject("Brom");
                    brom.AddComponent<Watchman>();
                    Belfry belfry = new GameObject("Bell Tower").AddComponent<Belfry>();
                    belfry.Guard = brom;
                    Application.Run();

                    public static class Alarm
                    {
                        public static event Action? Raised;

                        public static void Raise()
                        {
                            Debug.Log("The alarm bell rings!");
                            Raised?.Invoke();
                        }
                    }

                    public class Watchman : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Alarm.Raised += Respond;
                        }

                        void OnDisable()
                        {
                            Alarm.Raised -= Respond;
                        }

                        private void Respond()
                        {
                            Debug.Log($"{name} grabs his spear.");
                        }
                    }

                    public class Belfry : MonoBehaviour
                    {
                        public GameObject? Guard { get; set; }

                        void Start()
                        {
                            Alarm.Raise();
                            if (Guard != null)
                            {
                                Debug.Log($"{Guard.name} goes off duty.");
                                Guard.SetActive(false);
                            }

                            Alarm.Raise();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Listen while switched on",
                Prompt = """
                    The display subscribes in Start and never unsubscribes, so it shows the gold even while it's switched off, and it only works if its Start happens to run before the Adventure's, which Unity doesn't promise. Move the subscribing into OnEnable, and unsubscribe in OnDisable, so it shows only what it hears while it's on:

                    ```text
                    Purse: 5 gold
                    Purse: 10 gold
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<Purse>();
                    ayla.AddComponent<GoldDisplay>();
                    ayla.AddComponent<Adventure>();
                    Application.Run();

                    public class Purse : MonoBehaviour
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    public class GoldDisplay : MonoBehaviour
                    {
                        private Purse? _purse;

                        void Awake()
                        {
                            _purse = GetComponent<Purse>();
                        }

                        void Start()
                        {
                            if (_purse != null)
                            {
                                _purse.GoldChanged += Show;
                            }
                        }

                        private void Show(int gold)
                        {
                            Debug.Log($"Purse: {gold} gold");
                        }
                    }

                    public class Adventure : MonoBehaviour
                    {
                        void Start()
                        {
                            Purse? purse = GetComponent<Purse>();
                            GoldDisplay? display = GetComponent<GoldDisplay>();
                            if (purse == null || display == null)
                            {
                                return;
                            }

                            purse.Earn(5);
                            display.enabled = false;
                            purse.Earn(3);
                            display.enabled = true;
                            purse.Earn(2);
                        }
                    }
                    """,
                ExpectedOutput = "Purse: 5 gold\nPurse: 10 gold",
                MustContain = ["void OnEnable()", "void OnDisable()", "_purse.GoldChanged += Show;", "_purse.GoldChanged -= Show;"],
                Hint = "Rename Start to OnEnable. Then write an OnDisable with the same null check and `-=` instead of `+=`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<Purse>();
                    ayla.AddComponent<GoldDisplay>();
                    ayla.AddComponent<Adventure>();
                    Application.Run();

                    public class Purse : MonoBehaviour
                    {
                        public int Gold { get; private set; }

                        public event Action<int>? GoldChanged;

                        public void Earn(int amount)
                        {
                            Gold += amount;
                            GoldChanged?.Invoke(Gold);
                        }
                    }

                    public class GoldDisplay : MonoBehaviour
                    {
                        private Purse? _purse;

                        void Awake()
                        {
                            _purse = GetComponent<Purse>();
                        }

                        void OnEnable()
                        {
                            if (_purse != null)
                            {
                                _purse.GoldChanged += Show;
                            }
                        }

                        void OnDisable()
                        {
                            if (_purse != null)
                            {
                                _purse.GoldChanged -= Show;
                            }
                        }

                        private void Show(int gold)
                        {
                            Debug.Log($"Purse: {gold} gold");
                        }
                    }

                    public class Adventure : MonoBehaviour
                    {
                        void Start()
                        {
                            Purse? purse = GetComponent<Purse>();
                            GoldDisplay? display = GetComponent<GoldDisplay>();
                            if (purse == null || display == null)
                            {
                                return;
                            }

                            purse.Earn(5);
                            display.enabled = false;
                            purse.Earn(3);
                            display.enabled = true;
                            purse.Earn(2);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Who's listening?",
                Prompt = """
                    Write the static class `Alarm` with its event `Raised`, and give it `public static int Listeners => Raised?.GetInvocationList().Length ?? 0;` (lesson 3.7.6), which counts the methods subscribed. A `Watchman` script subscribes in OnEnable and unsubscribes in OnDisable. In the set-up, put a Watchman on each of four game objects, `Brom`, `Cora`, `Dain` and `Edda`, keeping each game object in a variable, and switch Dain and Edda off. A `Captain` script, handed Cora's game object through a property `Relieves`, logs the count in its Start, switches Cora off, and logs the count again:

                    ```text
                    Guards listening: 2
                    Guards listening: 1
                    ```
                    """,
                ExpectedOutput = "Guards listening: 2\nGuards listening: 1",
                MustContain = ["static class Alarm", "GetInvocationList().Length", "void OnEnable()", "void OnDisable()", "Alarm.Listeners", "Relieves.SetActive(false);"],
                MustNotContain = ["listening: 2", "listening: 1"],
                Hint = "Watchman needs a method to subscribe, even one that only logs. The Captain's Start logs `$\"Guards listening: {Alarm.Listeners}\"` before and after switching Relieves off.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject brom = new GameObject("Brom");
                    brom.AddComponent<Watchman>();
                    GameObject cora = new GameObject("Cora");
                    cora.AddComponent<Watchman>();
                    GameObject dain = new GameObject("Dain");
                    dain.AddComponent<Watchman>();
                    GameObject edda = new GameObject("Edda");
                    edda.AddComponent<Watchman>();
                    dain.SetActive(false);
                    edda.SetActive(false);

                    Captain captain = new GameObject("Captain").AddComponent<Captain>();
                    captain.Relieves = cora;
                    Application.Run();

                    public static class Alarm
                    {
                        public static event Action? Raised;

                        public static int Listeners => Raised?.GetInvocationList().Length ?? 0;
                    }

                    public class Watchman : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Alarm.Raised += Respond;
                        }

                        void OnDisable()
                        {
                            Alarm.Raised -= Respond;
                        }

                        private void Respond()
                        {
                            Debug.Log($"{name} grabs his spear.");
                        }
                    }

                    public class Captain : MonoBehaviour
                    {
                        public GameObject? Relieves { get; set; }

                        void Start()
                        {
                            Debug.Log($"Guards listening: {Alarm.Listeners}");
                            if (Relieves != null)
                            {
                                Relieves.SetActive(false);
                            }

                            Debug.Log($"Guards listening: {Alarm.Listeners}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The noticeboard",
                Prompt = """
                    Write a program with a static class `Notices`, holding a static event `Posted` (an `Action<string>`) and a static method `Post(string text)` that logs `Posted: ` and the text, then raises the event with it. A `Reader` script on a game object called `Ayla` subscribes in OnEnable, logging that she stops at the noticeboard, and unsubscribes in OnDisable, logging how many notices she read, counted in a field as she reads each one. A `Town` script, handed Ayla's game object through a property `Visitor`, posts `Wolves seen near the mill.` and `The ferry runs at dawn.`, switches Ayla off, then posts `Bread is dear this week.`:

                    ```text
                    Ayla stops at the noticeboard.
                    Posted: Wolves seen near the mill.
                    Ayla reads: Wolves seen near the mill.
                    Posted: The ferry runs at dawn.
                    Ayla reads: The ferry runs at dawn.
                    Ayla leaves, having read 2 notices.
                    Posted: Bread is dear this week.
                    ```
                    """,
                ExpectedOutput = "Ayla stops at the noticeboard.\nPosted: Wolves seen near the mill.\nAyla reads: Wolves seen near the mill.\nPosted: The ferry runs at dawn.\nAyla reads: The ferry runs at dawn.\nAyla leaves, having read 2 notices.\nPosted: Bread is dear this week.",
                MustContain = ["static class Notices", "public static event Action<string>? Posted;", "Notices.Posted += ", "Notices.Posted -= ", "void OnEnable()", "void OnDisable()", "Visitor.SetActive(false);"],
                MustNotContain = ["Ayla reads", "read 2", "Ayla stops"],
                Hint = "Reader's method takes the notice's text: `private void Read(string text)`, which adds one to `_read` and logs. Town's Start calls Notices.Post twice, switches Visitor off, and posts once more.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<Reader>();
                    Town town = new GameObject("Town").AddComponent<Town>();
                    town.Visitor = ayla;
                    Application.Run();

                    public static class Notices
                    {
                        public static event Action<string>? Posted;

                        public static void Post(string text)
                        {
                            Debug.Log($"Posted: {text}");
                            Posted?.Invoke(text);
                        }
                    }

                    public class Reader : MonoBehaviour
                    {
                        private int _read;

                        void OnEnable()
                        {
                            Notices.Posted += Read;
                            Debug.Log($"{name} stops at the noticeboard.");
                        }

                        void OnDisable()
                        {
                            Notices.Posted -= Read;
                            Debug.Log($"{name} leaves, having read {_read} notices.");
                        }

                        private void Read(string text)
                        {
                            _read++;
                            Debug.Log($"{name} reads: {text}");
                        }
                    }

                    public class Town : MonoBehaviour
                    {
                        public GameObject? Visitor { get; set; }

                        void Start()
                        {
                            Notices.Post("Wolves seen near the mill.");
                            Notices.Post("The ferry runs at dawn.");
                            if (Visitor != null)
                            {
                                Visitor.SetActive(false);
                            }

                            Notices.Post("Bread is dear this week.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.4.5.pc1",
                Title = "Switching a script off and on",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Lamp2 with the code below, put it on a new empty game object called Hall Lamp, and save the scene.
                    2. Press Play. With Hall Lamp selected, untick and tick the checkbox beside Lamp2 (Script) a few times, reading the Console window each time.
                    3. Untick and tick the game object's own checkbox, at the top of the Inspector, too.
                    4. Press Play to stop, and read the last line.

                    ```
                    using UnityEngine;

                    public class Lamp2 : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Debug.Log("The lamp is lit.");
                        }

                        void OnDisable()
                        {
                            Debug.Log("The lamp goes dark.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Pressing Play logs `The lamp is lit.` Each untick logs `The lamp goes dark.` and each tick `The lamp is lit.`, for the script's checkbox and the game object's alike. Stopping Play mode logs `The lamp goes dark.` once more, as the scene is unloaded.
                    """,
                Troubleshooting = """
                    - It's called Lamp2 because Practice already has a Lamp script from lesson 5.4.1. Two classes can't share a name.
                    - Nothing is logged when you tick or untick: the messages are misspelt. Check for `OnEnabled` or `OnDisabled`.
                    - Two lines appear for one click: you clicked twice. Each switch gives exactly one message.
                    """,
            },
            new PcTask
            {
                Id = "5.4.5.pc2",
                Title = "A guard who listens while on watch",
                Steps = """
                    1. Make a MonoBehaviour Script called Alarm, and replace everything in it with the first file below. It isn't a script at all, just a static class (Unity doesn't mind what C# a file holds); it needs `using System;` for Action, as Unity has no implicit usings.
                    2. Make two MonoBehaviour Scripts, Watchman and Belfry, with the other two files below. The belfry rings every 2 seconds.
                    3. Make an empty game object called Brom with Watchman on it, and one called Bell Tower with Belfry on it. Save the scene.
                    4. Press Play and watch a couple of alarms. Then switch Brom off with his game object's checkbox, watch another alarm, switch him on again, and watch one more. Then stop.

                    ```
                    using System;
                    using UnityEngine;

                    public static class Alarm
                    {
                        public static event Action Raised;

                        public static void Raise()
                        {
                            Debug.Log("The alarm bell rings!");
                            Raised?.Invoke();
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Watchman : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Alarm.Raised += Respond;
                            Debug.Log($"{name} is on watch.");
                        }

                        void OnDisable()
                        {
                            Alarm.Raised -= Respond;
                            Debug.Log($"{name} is off watch.");
                        }

                        private void Respond()
                        {
                            Debug.Log($"{name} grabs his spear.");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Belfry : MonoBehaviour
                    {
                        private float _nextRing = 2f;

                        void Update()
                        {
                            if (Time.time >= _nextRing)
                            {
                                Alarm.Raise();
                                _nextRing += 2f;
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    `Brom is on watch.` as you press Play, then every 2 seconds `The alarm bell rings!` followed by `Brom grabs his spear.` After you switch him off: `Brom is off watch.`, and the alarms ring with no answer. Switch him on: `Brom is on watch.`, and he answers again, once per alarm, never twice. Stopping logs `Brom is off watch.` one last time.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Action' could not be found`: Alarm.cs is missing `using System;`.
                    - Unity won't let you drag Alarm onto a game object: that's right, it isn't a script. Only Watchman and Belfry go on game objects.
                    - Brom answers twice after you switch him back on: OnDisable is missing its `-=`, so he subscribed a second time.
                    - Brom never answers: OnEnable is misspelt, so he never subscribed.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.5.d1",
                Prompt = """
                    Brom goes off duty, but he still grabs his spear at the second alarm. Fix it so it logs:

                    ```text
                    The alarm bell rings!
                    Brom grabs his spear.
                    Brom goes off duty.
                    The alarm bell rings!
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject brom = new GameObject("Brom");
                    brom.AddComponent<Watchman>();
                    Belfry belfry = new GameObject("Bell Tower").AddComponent<Belfry>();
                    belfry.Guard = brom;
                    Application.Run();

                    public static class Alarm
                    {
                        public static event Action? Raised;

                        public static void Raise()
                        {
                            Debug.Log("The alarm bell rings!");
                            Raised?.Invoke();
                        }
                    }

                    public class Watchman : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Alarm.Raised += Respond;
                        }

                        private void Respond()
                        {
                            Debug.Log($"{name} grabs his spear.");
                        }
                    }

                    public class Belfry : MonoBehaviour
                    {
                        public GameObject? Guard { get; set; }

                        void Start()
                        {
                            Alarm.Raise();
                            if (Guard != null)
                            {
                                Debug.Log($"{Guard.name} goes off duty.");
                                Guard.SetActive(false);
                            }

                            Alarm.Raise();
                        }
                    }
                    """,
                ExpectedOutput = "The alarm bell rings!\nBrom grabs his spear.\nBrom goes off duty.\nThe alarm bell rings!",
                Hint = "Every += in OnEnable needs its -= somewhere. Which message runs when his game object is switched off?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject brom = new GameObject("Brom");
                    brom.AddComponent<Watchman>();
                    Belfry belfry = new GameObject("Bell Tower").AddComponent<Belfry>();
                    belfry.Guard = brom;
                    Application.Run();

                    public static class Alarm
                    {
                        public static event Action? Raised;

                        public static void Raise()
                        {
                            Debug.Log("The alarm bell rings!");
                            Raised?.Invoke();
                        }
                    }

                    public class Watchman : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Alarm.Raised += Respond;
                        }

                        void OnDisable()
                        {
                            Alarm.Raised -= Respond;
                        }

                        private void Respond()
                        {
                            Debug.Log($"{name} grabs his spear.");
                        }
                    }

                    public class Belfry : MonoBehaviour
                    {
                        public GameObject? Guard { get; set; }

                        void Start()
                        {
                            Alarm.Raise();
                            if (Guard != null)
                            {
                                Debug.Log($"{Guard.name} goes off duty.");
                                Guard.SetActive(false);
                            }

                            Alarm.Raise();
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.5.d2",
                Prompt = """
                    Old Tam never brings in the washing, and there's no error. Fix it so it logs:

                    ```text
                    Rain begins to fall.
                    Old Tam brings in the washing.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Old Tam").AddComponent<Farmer>();
                    new GameObject("Sky").AddComponent<Sky>();
                    Application.Run();

                    public static class Weather
                    {
                        public static event Action? RainStarted;

                        public static void StartRain()
                        {
                            Debug.Log("Rain begins to fall.");
                            RainStarted?.Invoke();
                        }
                    }

                    public class Farmer : MonoBehaviour
                    {
                        void OnEnabled()
                        {
                            Weather.RainStarted += BringInWashing;
                        }

                        void OnDisable()
                        {
                            Weather.RainStarted -= BringInWashing;
                        }

                        private void BringInWashing()
                        {
                            Debug.Log($"{name} brings in the washing.");
                        }
                    }

                    public class Sky : MonoBehaviour
                    {
                        void Start()
                        {
                            Weather.StartRain();
                        }
                    }
                    """,
                ExpectedOutput = "Rain begins to fall.\nOld Tam brings in the washing.",
                Hint = "The farmer never subscribes. Read the name of the method that should subscribe him, letter by letter.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Old Tam").AddComponent<Farmer>();
                    new GameObject("Sky").AddComponent<Sky>();
                    Application.Run();

                    public static class Weather
                    {
                        public static event Action? RainStarted;

                        public static void StartRain()
                        {
                            Debug.Log("Rain begins to fall.");
                            RainStarted?.Invoke();
                        }
                    }

                    public class Farmer : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            Weather.RainStarted += BringInWashing;
                        }

                        void OnDisable()
                        {
                            Weather.RainStarted -= BringInWashing;
                        }

                        private void BringInWashing()
                        {
                            Debug.Log($"{name} brings in the washing.");
                        }
                    }

                    public class Sky : MonoBehaviour
                    {
                        void Start()
                        {
                            Weather.StartRain();
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does Unity call OnEnable?",
                null,
                ["Each time the script is switched on, starting just after its Awake", "Once, before the first Update", "Only when you tick the checkbox in the Inspector", "Every frame while the script is enabled"],
                0,
                "It runs as the script is made on an active game object, and again every time it's enabled or its game object is switched on."),
            new QuizQuestion(
                "Which of these does NOT make Unity call OnDisable?",
                null,
                ["The script's Update running", "Setting enabled to false", "Switching its game object off with SetActive(false)", "The game ending"],
                0,
                "OnDisable runs as a script stops running: disabled, switched off, destroyed or the scene unloaded."),
            new QuizQuestion(
                "Where does a script that listens to an event usually subscribe and unsubscribe?",
                null,
                ["Subscribe in OnEnable, unsubscribe in OnDisable", "Subscribe in Update, unsubscribe in Start", "Subscribe in Start, and never unsubscribe", "Subscribe in OnDisable, unsubscribe in OnEnable"],
                0,
                "Then it listens exactly while it's switched on, and never stays subscribed once it's gone."),
            new QuizQuestion(
                "A guard subscribes in OnEnable but has no OnDisable. He's switched off and on again. What happens when the alarm is raised?",
                null,
                ["He answers twice: he subscribed twice and never unsubscribed", "He answers once", "He doesn't answer", "The game throws an exception"],
                0,
                "Each OnEnable added him to the event once more."),
            new QuizQuestion(
                "Why is it most important to unsubscribe from a static event?",
                null,
                ["It lasts as long as the game, so it would keep calling a script even after the script was destroyed", "Static events can only hold one method", "Static events can't be raised twice", "Unity unsubscribes everything else for you"],
                0,
                "A long-lived publisher keeps its subscribers alive and called (lesson 3.7.6)."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.5.c1", "When do OnEnable and OnDisable run?", "OnEnable each time the script is switched on, starting just after Awake. OnDisable each time it's switched off, destroyed, or the game ends."),
            new RecapCard("5.4.5.c2", "What is the classic use of OnEnable and OnDisable?", "Subscribe to an event in OnEnable and unsubscribe in OnDisable, so the script listens exactly while it's switched on."),
            new RecapCard("5.4.5.c3", "In what order do Awake, OnEnable and Start run?", "Awake, then OnEnable, then Start, whatever order you write them in."),
            new RecapCard("5.4.5.c4", "What goes wrong if OnEnable subscribes and nothing unsubscribes?", "The script still answers while it's switched off, and each time it's switched on again it subscribes once more, answering twice, then three times."),
        ],
    };

    private static LessonContent OnDestroyLastWords() => new()
    {
        LessonId = "5.4.6",
        Concept = """
            Lesson 5.3.8 destroyed game objects with Destroy. The script being destroyed gets one last message before it goes: OnDestroy.

            OnDestroy is called once, when a script, or the game object it's on, is destroyed. That happens at the end of the frame Destroy was called in (or after its delay), when its scene is unloaded, and when the game ends. It comes straight after OnDisable, and Unity only sends it to scripts whose game object has been active, so a script that never had its Awake never gets an OnDestroy either.

            **Why you'd want it.** It's a script's last chance to tidy up after itself: to undo what its Awake set up, such as a subscription it made there, or to log a last line. OnDisable is for "I'm stopping for now"; OnDestroy is for "I'm gone for good".

            Think of the lights and the keys. When you go out, you switch the lights off, and you do it every time: that's OnDisable. When you move out, you hand back the keys, once: that's OnDestroy.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            GameObject rat = new GameObject("Rat");
            rat.AddComponent<Rat>();
            Trap trap = new GameObject("Trap").AddComponent<Trap>();
            trap.Victim = rat;
            Application.Run();

            public class Rat : MonoBehaviour
            {
                void OnDisable()
                {
                    Debug.Log("The rat stops squeaking.");
                }

                void OnDestroy()
                {
                    Debug.Log("The rat is gone for good.");
                }
            }

            public class Trap : MonoBehaviour
            {
                public GameObject? Victim { get; set; }

                void Start()
                {
                    Debug.Log("Snap!");
                    if (Victim != null)
                    {
                        Destroy(Victim);
                    }

                    Debug.Log("The trap is reset.");
                }
            }
            ```

            ```text
            Snap!
            The trap is reset.
            The rat stops squeaking.
            The rat is gone for good.
            ```

            **Piece by piece:**

            - Destroy marks the rat, and the trap's Start carries on: `The trap is reset.` comes next.
            - At the end of the frame, Unity destroys the rat. Its script is switched off first, so OnDisable runs, and then OnDestroy.
            - Both are written like every other message: no access modifier, no parameters.

            **Two pairs.** Awake and OnDestroy each happen once, at the start and end of a script's life. OnEnable and OnDisable happen at every switch. Undo things in the matching message: what OnEnable does, OnDisable undoes; what Awake does, OnDestroy undoes. A script that subscribes in Awake hears the event even while it's switched off, and it unsubscribes in OnDestroy.

            **Not only when something dies.** When the game ends, every script still in the scene is destroyed, so its OnDestroy runs. In Unity, the same happens when you stop Play mode or load another scene (unit 5.6). So OnDestroy means "this script is going", not "this monster was killed". Anything that should only happen when a monster is killed, such as giving the hero experience, goes in the code that kills it.

            **The rules:**

            1. OnDestroy runs once, as a script or its game object is destroyed, after its OnDisable.
            2. It runs for a Destroy, when a scene is unloaded, and when the game ends.
            3. It only runs for scripts whose game object has been active.
            4. Undo what Awake did in OnDestroy, and what OnEnable did in OnDisable.
            5. Never put "it was killed" in OnDestroy: put it where it's killed.

            **Common mistakes:**

            - Misspelling it, as `OnDestory`. It's silently never called.
            - Giving a reward in OnDestroy. The player gets it again for everything left when the game ends.
            - Expecting OnDestroy straight after Destroy. It waits until the end of the frame, like the destroying itself.
            """,
        UnderTheHood = """
            **What destroying does, step by step.** At the end of the frame, for each thing destroyed (lesson 5.3.8), every script on it and under it that's running gets OnDisable, every one that had its Awake gets OnDestroy, and then it's gone. Unity doesn't promise in what order different game objects' OnDestroy run, so don't make one rely on another's.

            **Scripts that never woke.** A script on a game object that was never active never had its Awake, so Unity has nothing to undo, and it sends no OnDestroy. A script that's disabled, but on an active game object, did have its Awake, so it gets OnDestroy, but no OnDisable, as it was never running.

            **At the end of the game.** When the game ends, Sharpen Engine destroys every game object left in the scene, each one exactly as Destroy would, so OnDisable and OnDestroy run for each of their scripts. Unity does the same when Play mode stops. That's why lines from OnDestroy appear at the very end of a program's output.
            """,
        Examples =
        [
            new WorkedExample(
                "The trap and the rat",
                """
                using Sharpen.Engine;

                GameObject rat = new GameObject("Rat");
                rat.AddComponent<Rat>();
                Trap trap = new GameObject("Trap").AddComponent<Trap>();
                trap.Victim = rat;
                Application.Run();

                public class Rat : MonoBehaviour
                {
                    void OnDisable()
                    {
                        Debug.Log("The rat stops squeaking.");
                    }

                    void OnDestroy()
                    {
                        Debug.Log("The rat is gone for good.");
                    }
                }

                public class Trap : MonoBehaviour
                {
                    public GameObject? Victim { get; set; }

                    void Start()
                    {
                        Debug.Log("Snap!");
                        if (Victim != null)
                        {
                            Destroy(Victim);
                        }

                        Debug.Log("The trap is reset.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Snap!
                The trap is reset.
                The rat stops squeaking.
                The rat is gone for good.
                ```

                The trap's Start finishes first; the rat's last two messages come as the frame ends.

                **Try this:** delete the line `Destroy(Victim);`. The rat isn't destroyed by the trap, but its two lines still appear, a moment later: the game ends, and that destroys it.
                """),
            new WorkedExample(
                "Smoke that clears",
                """
                using Sharpen.Engine;

                new GameObject("Smoke").AddComponent<Smoke>();
                Application.Run();

                public class Smoke : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("A cloud of smoke fills the room.");
                        Destroy(gameObject, 1.5f);
                    }

                    void OnDestroy()
                    {
                        Debug.Log($"{Time.time:F1}s: the smoke clears.");
                    }
                }
                """,
                """
                This prints:

                ```text
                A cloud of smoke fills the room.
                1.5s: the smoke clears.
                ```

                The smoke destroys its own game object, 1.5 seconds from now (lesson 5.3.8). While it waits, the game keeps going. When the time comes, OnDestroy runs, at 1.5 seconds of game time.

                **Try this:** change 1.5f to 3f. The smoke clears at 3.0s.
                """),
            new WorkedExample(
                "Listening from Awake to OnDestroy",
                """
                using Sharpen.Engine;

                Ghost ghost = new GameObject("Ghost").AddComponent<Ghost>();
                ghost.enabled = false;
                Chapel chapel = new GameObject("Chapel").AddComponent<Chapel>();
                chapel.Haunted = ghost.gameObject;
                Application.Run();

                public static class Bell
                {
                    public static event Action? Rang;

                    public static void Ring()
                    {
                        Debug.Log("The chapel bell rings.");
                        Rang?.Invoke();
                    }
                }

                public class Ghost : MonoBehaviour
                {
                    void Awake()
                    {
                        Bell.Rang += Moan;
                    }

                    void OnDestroy()
                    {
                        Bell.Rang -= Moan;
                        Debug.Log("The ghost fades away for good.");
                    }

                    private void Moan()
                    {
                        Debug.Log("An unseen ghost moans.");
                    }
                }

                public class Chapel : MonoBehaviour
                {
                    public GameObject? Haunted { get; set; }

                    void Update()
                    {
                        Bell.Ring();
                        if (Time.frameCount == 1 && Haunted != null)
                        {
                            Debug.Log("A priest blesses the chapel.");
                            Destroy(Haunted);
                        }
                        else if (Time.frameCount == 2)
                        {
                            Application.Quit();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The chapel bell rings.
                An unseen ghost moans.
                A priest blesses the chapel.
                The ghost fades away for good.
                The chapel bell rings.
                ```

                The ghost's script is disabled, but it subscribed in Awake, so it still hears the bell: an unseen ghost. Subscribing in Awake is undone in OnDestroy. When the ghost is destroyed at the end of frame 1, its OnDestroy unsubscribes, and the bell on frame 2 rings to nobody. It gets no OnDisable, because it was never running.

                **Try this:** delete `Bell.Rang -= Moan;` from OnDestroy. The ghost moans on frame 2 too, though it's been destroyed: the static event still holds its method.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Bubble").AddComponent<Bubble>();
                Application.Run();

                public class Bubble : MonoBehaviour
                {
                    void Start()
                    {
                        Destroy(this);
                        Debug.Log("Pop?");
                    }

                    void OnDestroy()
                    {
                        Debug.Log("Pop!");
                    }
                }
                """,
                "What does this print?",
                ["Pop?, then Pop!", "Pop!, then Pop?", "Pop! only", "Pop? only"],
                0,
                "Destroy(this) marks the script itself, and the rest of Start runs. OnDestroy comes at the end of the frame."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Wolf").AddComponent<Wolf>();
                Application.Run();

                public class Wolf : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("A wolf howls.");
                    }

                    void OnDestroy()
                    {
                        Debug.Log("The wolf dies.");
                    }
                }
                """,
                "Nothing calls Destroy. What does this print?",
                ["A wolf howls., then The wolf dies.", "A wolf howls. only", "The wolf dies. only", "Nothing"],
                0,
                "The game ends after its first frame, and that destroys everything left in the scene, so OnDestroy runs. That's why it mustn't mean the wolf was killed."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject chest = new GameObject("Chest");
                chest.SetActive(false);
                chest.AddComponent<Padlock>();
                Application.Run();

                public class Padlock : MonoBehaviour
                {
                    void OnDestroy()
                    {
                        Debug.Log("The padlock is broken.");
                    }
                }
                """,
                "What does this print?",
                ["Nothing", "The padlock is broken.", "The padlock is broken. twice", "An error: an inactive game object can't be destroyed"],
                0,
                "The chest was never active, so the padlock never had its Awake, and Unity sends no OnDestroy to a script that never woke."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Gone for good",
                Prompt = """
                    The rat stops squeaking when the trap snaps, but says nothing more. Give it an OnDestroy that logs `The rat is gone for good.`:

                    ```text
                    Snap!
                    The trap is reset.
                    The rat stops squeaking.
                    The rat is gone for good.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject rat = new GameObject("Rat");
                    rat.AddComponent<Rat>();
                    Trap trap = new GameObject("Trap").AddComponent<Trap>();
                    trap.Victim = rat;
                    Application.Run();

                    public class Rat : MonoBehaviour
                    {
                        void OnDisable()
                        {
                            Debug.Log("The rat stops squeaking.");
                        }
                    }

                    public class Trap : MonoBehaviour
                    {
                        public GameObject? Victim { get; set; }

                        void Start()
                        {
                            Debug.Log("Snap!");
                            if (Victim != null)
                            {
                                Destroy(Victim);
                            }

                            Debug.Log("The trap is reset.");
                        }
                    }
                    """,
                ExpectedOutput = "Snap!\nThe trap is reset.\nThe rat stops squeaking.\nThe rat is gone for good.",
                MustContain = ["void OnDestroy()"],
                Hint = "OnDestroy goes in the Rat, next to OnDisable, written the same way.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject rat = new GameObject("Rat");
                    rat.AddComponent<Rat>();
                    Trap trap = new GameObject("Trap").AddComponent<Trap>();
                    trap.Victim = rat;
                    Application.Run();

                    public class Rat : MonoBehaviour
                    {
                        void OnDisable()
                        {
                            Debug.Log("The rat stops squeaking.");
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The rat is gone for good.");
                        }
                    }

                    public class Trap : MonoBehaviour
                    {
                        public GameObject? Victim { get; set; }

                        void Start()
                        {
                            Debug.Log("Snap!");
                            if (Victim != null)
                            {
                                Destroy(Victim);
                            }

                            Debug.Log("The trap is reset.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A spark",
                Prompt = """
                    Write a program with a script called `Spark`. Its Start logs `A spark leaps from the fire.` and destroys its own game object half a second later. Its OnDestroy logs the time with one decimal place:

                    ```text
                    A spark leaps from the fire.
                    0.5s: the spark dies out.
                    ```
                    """,
                ExpectedOutput = "A spark leaps from the fire.\n0.5s: the spark dies out.",
                MustContain = ["AddComponent<Spark>()", "Destroy(gameObject, 0.5f);", "void OnDestroy()", "{Time.time:F1}"],
                MustNotContain = ["0.5s:"],
                Hint = "Like the smoke: `Destroy(gameObject, 0.5f);` in Start, and `$\"{Time.time:F1}s: the spark dies out.\"` in OnDestroy.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Spark").AddComponent<Spark>();
                    Application.Run();

                    public class Spark : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("A spark leaps from the fire.");
                            Destroy(gameObject, 0.5f);
                        }

                        void OnDestroy()
                        {
                            Debug.Log($"{Time.time:F1}s: the spark dies out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Drink, then throw away",
                Prompt = """
                    Write a program with a script called `Potion`, on a game object called `Healing Potion`. Its Start logs that you drink it and destroys its game object. Its OnDisable logs `The bottle is empty.` and its OnDestroy logs `You throw the bottle away.`. Work out the order of the last two before you run it:

                    ```text
                    You drink the Healing Potion.
                    The bottle is empty.
                    You throw the bottle away.
                    ```
                    """,
                ExpectedOutput = "You drink the Healing Potion.\nThe bottle is empty.\nYou throw the bottle away.",
                MustContain = ["AddComponent<Potion>()", "Destroy(gameObject);", "void OnDisable()", "void OnDestroy()", "{name}"],
                MustNotContain = ["drink the Healing"],
                Hint = "Start logs `$\"You drink the {name}.\"` and calls `Destroy(gameObject);`. A destroyed script is switched off first, then destroyed.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Healing Potion").AddComponent<Potion>();
                    Application.Run();

                    public class Potion : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"You drink the {name}.");
                            Destroy(gameObject);
                        }

                        void OnDisable()
                        {
                            Debug.Log("The bottle is empty.");
                        }

                        void OnDestroy()
                        {
                            Debug.Log("You throw the bottle away.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Put out at the end",
                Prompt = """
                    Write a program with a script called `Bonfire`, whose Start logs `The bonfire is lit.` and whose OnDestroy logs `The bonfire is put out.`. Nothing in your code destroys it: the game ending does.

                    ```text
                    The bonfire is lit.
                    The bonfire is put out.
                    ```
                    """,
                ExpectedOutput = "The bonfire is lit.\nThe bonfire is put out.",
                MustContain = ["AddComponent<Bonfire>()", "void Start()", "void OnDestroy()"],
                MustNotContain = ["Destroy(gameObject", "Destroy(this"],
                Hint = "Two messages and nothing else. The game ends after its first frame, and everything left in the scene is destroyed.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bonfire").AddComponent<Bonfire>();
                    Application.Run();

                    public class Bonfire : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The bonfire is lit.");
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The bonfire is put out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the trap",
                Prompt = """
                    Without looking back, write the trap and the rat: a `Rat` script on a game object called `Rat`, whose OnDisable and OnDestroy each log a line, and a `Trap` script on another game object, handed the rat's game object through a property `Victim`, whose Start logs `Snap!`, destroys the rat, and logs `The trap is reset.`:

                    ```text
                    Snap!
                    The trap is reset.
                    The rat stops squeaking.
                    The rat is gone for good.
                    ```
                    """,
                ExpectedOutput = "Snap!\nThe trap is reset.\nThe rat stops squeaking.\nThe rat is gone for good.",
                MustContain = ["AddComponent<Rat>()", "AddComponent<Trap>()", "Destroy(Victim);", "void OnDisable()", "void OnDestroy()"],
                Hint = "Keep the rat's game object in a variable, and the Trap that AddComponent gives back, so you can hand one to the other. Check Victim isn't null before destroying it.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject rat = new GameObject("Rat");
                    rat.AddComponent<Rat>();
                    Trap trap = new GameObject("Trap").AddComponent<Trap>();
                    trap.Victim = rat;
                    Application.Run();

                    public class Rat : MonoBehaviour
                    {
                        void OnDisable()
                        {
                            Debug.Log("The rat stops squeaking.");
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The rat is gone for good.");
                        }
                    }

                    public class Trap : MonoBehaviour
                    {
                        public GameObject? Victim { get; set; }

                        void Start()
                        {
                            Debug.Log("Snap!");
                            if (Victim != null)
                            {
                                Destroy(Victim);
                            }

                            Debug.Log("The trap is reset.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Lay the ghost to rest",
                Prompt = """
                    The ghost subscribes to the bell in its Awake, but nothing ever unsubscribes it, so it moans on frame 2 even though it was destroyed on frame 1. Give Ghost an OnDestroy that unsubscribes it and logs `The ghost fades away for good.`:

                    ```text
                    The chapel bell rings.
                    An unseen ghost moans.
                    A priest blesses the chapel.
                    The ghost fades away for good.
                    The chapel bell rings.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Ghost ghost = new GameObject("Ghost").AddComponent<Ghost>();
                    ghost.enabled = false;
                    Chapel chapel = new GameObject("Chapel").AddComponent<Chapel>();
                    chapel.Haunted = ghost.gameObject;
                    Application.Run();

                    public static class Bell
                    {
                        public static event Action? Rang;

                        public static void Ring()
                        {
                            Debug.Log("The chapel bell rings.");
                            Rang?.Invoke();
                        }
                    }

                    public class Ghost : MonoBehaviour
                    {
                        void Awake()
                        {
                            Bell.Rang += Moan;
                        }

                        private void Moan()
                        {
                            Debug.Log("An unseen ghost moans.");
                        }
                    }

                    public class Chapel : MonoBehaviour
                    {
                        public GameObject? Haunted { get; set; }

                        void Update()
                        {
                            Bell.Ring();
                            if (Time.frameCount == 1 && Haunted != null)
                            {
                                Debug.Log("A priest blesses the chapel.");
                                Destroy(Haunted);
                            }
                            else if (Time.frameCount == 2)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The chapel bell rings.\nAn unseen ghost moans.\nA priest blesses the chapel.\nThe ghost fades away for good.\nThe chapel bell rings.",
                MustContain = ["void OnDestroy()", "Bell.Rang -= Moan;"],
                MustNotContain = ["void OnDisable()"],
                Hint = "Awake subscribed, so OnDestroy unsubscribes: the matching message at the other end of the script's life. OnDisable wouldn't do: the ghost is disabled, so it never gets one.",
                Solution = """
                    using Sharpen.Engine;

                    Ghost ghost = new GameObject("Ghost").AddComponent<Ghost>();
                    ghost.enabled = false;
                    Chapel chapel = new GameObject("Chapel").AddComponent<Chapel>();
                    chapel.Haunted = ghost.gameObject;
                    Application.Run();

                    public static class Bell
                    {
                        public static event Action? Rang;

                        public static void Ring()
                        {
                            Debug.Log("The chapel bell rings.");
                            Rang?.Invoke();
                        }
                    }

                    public class Ghost : MonoBehaviour
                    {
                        void Awake()
                        {
                            Bell.Rang += Moan;
                        }

                        void OnDestroy()
                        {
                            Bell.Rang -= Moan;
                            Debug.Log("The ghost fades away for good.");
                        }

                        private void Moan()
                        {
                            Debug.Log("An unseen ghost moans.");
                        }
                    }

                    public class Chapel : MonoBehaviour
                    {
                        public GameObject? Haunted { get; set; }

                        void Update()
                        {
                            Bell.Ring();
                            if (Time.frameCount == 1 && Haunted != null)
                            {
                                Debug.Log("A priest blesses the chapel.");
                                Destroy(Haunted);
                            }
                            else if (Time.frameCount == 2)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A count that stays right",
                Prompt = """
                    Write a program with a script called `Candle`, holding `public static int Burning { get; private set; }`: its Awake adds one and its OnDestroy takes one away, so the count is always right, however a candle goes. Put a Candle on each of three game objects, `Candle 1` to `Candle 3`, keeping the second in a variable. A `Draught` script, handed that game object through a property `Target`, logs the count in its Start, destroys the target and logs that a candle is blown out. Its Update logs the count again on frame 2, after the candle has gone, and quits:

                    ```text
                    Candles burning: 3
                    A draught blows out a candle.
                    Frame 2: candles burning: 2
                    ```
                    """,
                ExpectedOutput = "Candles burning: 3\nA draught blows out a candle.\nFrame 2: candles burning: 2",
                MustContain = ["public static int Burning { get; private set; }", "Burning++", "Burning--", "void Awake()", "void OnDestroy()", "Candle.Burning", "Destroy(Target);"],
                MustNotContain = ["burning: 3", "burning: 2"],
                Hint = "In the set-up, `GameObject second = new GameObject(\"Candle 2\");` then AddComponent on it. In Draught's Update, `if (Time.frameCount == 2) { ...; Application.Quit(); }`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Candle 1").AddComponent<Candle>();
                    GameObject second = new GameObject("Candle 2");
                    second.AddComponent<Candle>();
                    new GameObject("Candle 3").AddComponent<Candle>();

                    Draught draught = new GameObject("Draught").AddComponent<Draught>();
                    draught.Target = second;
                    Application.Run();

                    public class Candle : MonoBehaviour
                    {
                        public static int Burning { get; private set; }

                        void Awake()
                        {
                            Burning++;
                        }

                        void OnDestroy()
                        {
                            Burning--;
                        }
                    }

                    public class Draught : MonoBehaviour
                    {
                        public GameObject? Target { get; set; }

                        void Start()
                        {
                            Debug.Log($"Candles burning: {Candle.Burning}");
                            if (Target != null)
                            {
                                Destroy(Target);
                                Debug.Log("A draught blows out a candle.");
                            }
                        }

                        void Update()
                        {
                            if (Time.frameCount == 2)
                            {
                                Debug.Log($"Frame 2: candles burning: {Candle.Burning}");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Slain, or just gone",
                Prompt = """
                    Write a program with a `Wolf` script: an int property `Health`, a method `public void TakeDamage(int damage)` that takes the damage off (never below 0, with Math.Max) and logs what's left, and, once Health reaches 0, logs that the wolf is slain and destroys its game object. Its OnDestroy logs that it's gone. A `Hunter` script, handed one wolf through a property `Prey`, hits it for 10 in each Update; once `Prey == null`, which is true once the wolf is destroyed (lesson 5.3.8), it logs `The hunt is over.` and quits. Make a `Grey Wolf` with 25 health as the prey, and a `Black Wolf` with 30 that nobody hunts. Only the grey wolf is slain, but both are gone by the end:

                    ```text
                    Grey Wolf takes 10. 15 left.
                    Grey Wolf takes 10. 5 left.
                    Grey Wolf takes 10. 0 left.
                    Grey Wolf is slain!
                    Grey Wolf is gone.
                    The hunt is over.
                    Black Wolf is gone.
                    ```
                    """,
                ExpectedOutput = "Grey Wolf takes 10. 15 left.\nGrey Wolf takes 10. 5 left.\nGrey Wolf takes 10. 0 left.\nGrey Wolf is slain!\nGrey Wolf is gone.\nThe hunt is over.\nBlack Wolf is gone.",
                MustContain = ["public void TakeDamage(int damage)", "Math.Max(", "Destroy(gameObject);", "void OnDestroy()", "Prey == null", "TakeDamage(10)", "{name}"],
                MustNotContain = ["Grey Wolf is", "Black Wolf is", "15 left"],
                Hint = "The slain line belongs in TakeDamage, where the killing happens; OnDestroy only says the wolf is gone. In Hunter's Update, check `Prey == null` first, and return after quitting.",
                Solution = """
                    using Sharpen.Engine;

                    Wolf grey = new GameObject("Grey Wolf").AddComponent<Wolf>();
                    grey.Health = 25;
                    Wolf black = new GameObject("Black Wolf").AddComponent<Wolf>();
                    black.Health = 30;
                    Hunter hunter = new GameObject("Ayla").AddComponent<Hunter>();
                    hunter.Prey = grey;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health { get; set; }

                        public void TakeDamage(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                            Debug.Log($"{name} takes {damage}. {Health} left.");
                            if (Health == 0)
                            {
                                Debug.Log($"{name} is slain!");
                                Destroy(gameObject);
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log($"{name} is gone.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public Wolf? Prey { get; set; }

                        void Update()
                        {
                            if (Prey == null)
                            {
                                Debug.Log("The hunt is over.");
                                Application.Quit();
                                return;
                            }

                            Prey.TakeDamage(10);
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.4.6.pc1",
                Title = "Smoke that clears itself",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Smoke with the code below, put it on a new empty game object called Smoke, and save the scene.
                    2. Press Play. Watch the Hierarchy and the Console window for a few seconds.
                    3. Press Play to stop, and look at the Hierarchy again.

                    ```
                    using UnityEngine;

                    public class Smoke : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("A cloud of smoke fills the room.");
                            Destroy(gameObject, 3f);
                        }

                        void OnDisable()
                        {
                            Debug.Log("The smoke thins.");
                        }

                        void OnDestroy()
                        {
                            Debug.Log($"{Time.time:F1}s: the smoke clears.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    `A cloud of smoke fills the room.` as you press Play. About 3 seconds later, `The smoke thins.` and then a line such as `3.0s: the smoke clears.`, and Smoke disappears from the Hierarchy. After you stop, Smoke is back in the Hierarchy: Play mode's changes are undone (lesson 5.1.5).
                    """,
                Troubleshooting = """
                    - The two last lines appear only when you stop: the Destroy line is missing, so the smoke lasts until Play mode ends, which destroys it then.
                    - The time says 3.1 or so: the line is logged on the frame the smoke goes, which can start a little after 3 seconds.
                    - Nothing at all appears: the script isn't on the Smoke game object, or the game object is switched off.
                    """,
            },
            new PcTask
            {
                Id = "5.4.6.pc2",
                Title = "Destroyed when Play mode ends",
                Steps = """
                    1. Make a MonoBehaviour Script called Bonfire with the code below, put it on a new empty game object called Bonfire, and save the scene.
                    2. Make sure Clear on Play is on, press Play, wait a moment, and press Play again to stop. Read the Console window.

                    ```
                    using UnityEngine;

                    public class Bonfire : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The bonfire is lit.");
                        }

                        void OnDisable()
                        {
                            Debug.Log("The flames die down.");
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The bonfire is put out.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    `The bonfire is lit.` when you press Play, and, when you stop, `The flames die down.` followed by `The bonfire is put out.`: stopping Play mode unloads the scene, which switches off and destroys everything in it. That's why a reward in OnDestroy would be given out every time you stop playing.
                    """,
                Troubleshooting = """
                    - The last two lines don't appear: check OnDisable and OnDestroy are spelt exactly so, with capital letters where they are here.
                    - The lines are gone when you look: you pressed Play again, and Clear on Play cleared them for the new run.
                    - Lines from Smoke appear too: its game object is still in the scene. That's fine.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.6.d1",
                Prompt = """
                    Ayla only slays the grey wolf, but she gets experience for the black wolf too, as the game ends. Fix it so the experience is given where the wolf is slain, and the program logs:

                    ```text
                    The Grey Wolf is slain!
                    You gain 20 XP for the Grey Wolf.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Wolf grey = new GameObject("Grey Wolf").AddComponent<Wolf>();
                    new GameObject("Black Wolf").AddComponent<Wolf>();
                    Hunter hunter = new GameObject("Ayla").AddComponent<Hunter>();
                    hunter.Prey = grey;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public void Slay()
                        {
                            Debug.Log($"The {name} is slain!");
                            Destroy(gameObject);
                        }

                        void OnDestroy()
                        {
                            Debug.Log($"You gain 20 XP for the {name}.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public Wolf? Prey { get; set; }

                        void Start()
                        {
                            if (Prey != null)
                            {
                                Prey.Slay();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The Grey Wolf is slain!\nYou gain 20 XP for the Grey Wolf.",
                Hint = "OnDestroy also runs for everything left when the game ends. Where does the slaying actually happen?",
                Solution = """
                    using Sharpen.Engine;

                    Wolf grey = new GameObject("Grey Wolf").AddComponent<Wolf>();
                    new GameObject("Black Wolf").AddComponent<Wolf>();
                    Hunter hunter = new GameObject("Ayla").AddComponent<Hunter>();
                    hunter.Prey = grey;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public void Slay()
                        {
                            Debug.Log($"The {name} is slain!");
                            Debug.Log($"You gain 20 XP for the {name}.");
                            Destroy(gameObject);
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public Wolf? Prey { get; set; }

                        void Start()
                        {
                            if (Prey != null)
                            {
                                Prey.Slay();
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.6.d2",
                Prompt = """
                    The rat's last line never appears, and there's no error. Fix it so it logs:

                    ```text
                    Snap!
                    The trap is reset.
                    The rat is gone for good.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject rat = new GameObject("Rat");
                    rat.AddComponent<Rat>();
                    Trap trap = new GameObject("Trap").AddComponent<Trap>();
                    trap.Victim = rat;
                    Application.Run();

                    public class Rat : MonoBehaviour
                    {
                        void OnDestory()
                        {
                            Debug.Log("The rat is gone for good.");
                        }
                    }

                    public class Trap : MonoBehaviour
                    {
                        public GameObject? Victim { get; set; }

                        void Start()
                        {
                            Debug.Log("Snap!");
                            if (Victim != null)
                            {
                                Destroy(Victim);
                            }

                            Debug.Log("The trap is reset.");
                        }
                    }
                    """,
                ExpectedOutput = "Snap!\nThe trap is reset.\nThe rat is gone for good.",
                Hint = "Read the rat's message name letter by letter. It's one of the easiest to mistype.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject rat = new GameObject("Rat");
                    rat.AddComponent<Rat>();
                    Trap trap = new GameObject("Trap").AddComponent<Trap>();
                    trap.Victim = rat;
                    Application.Run();

                    public class Rat : MonoBehaviour
                    {
                        void OnDestroy()
                        {
                            Debug.Log("The rat is gone for good.");
                        }
                    }

                    public class Trap : MonoBehaviour
                    {
                        public GameObject? Victim { get; set; }

                        void Start()
                        {
                            Debug.Log("Snap!");
                            if (Victim != null)
                            {
                                Destroy(Victim);
                            }

                            Debug.Log("The trap is reset.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does Unity call OnDestroy?",
                null,
                ["Once, as a script or its game object is destroyed: by Destroy, when a scene is unloaded, or when the game ends", "Every time the script is switched off", "Straight away, inside Destroy", "Only when Destroy is called with a delay"],
                0,
                "It's the last message a script gets, and it comes after OnDisable."),
            new QuizQuestion(
                "A running script is destroyed. Which messages does it get, in what order?",
                null,
                ["OnDisable, then OnDestroy", "OnDestroy, then OnDisable", "OnDestroy only", "OnDisable only"],
                0,
                "It's switched off first, then destroyed."),
            new QuizQuestion(
                "Why not give the player experience in a monster's OnDestroy?",
                null,
                ["OnDestroy also runs when the game ends or the scene is unloaded, so every monster left would give experience too", "OnDestroy can't change other scripts", "Debug.Log doesn't work in OnDestroy", "OnDestroy runs before the monster is hit"],
                0,
                "Put what belongs to the killing in the code that kills."),
            new QuizQuestion(
                "A script subscribes to a static event in Awake. Where should it unsubscribe?",
                null,
                ["In OnDestroy, the matching end of its life", "In OnEnable", "In Start", "Nowhere: Awake's subscriptions undo themselves"],
                0,
                "What Awake does, OnDestroy undoes; what OnEnable does, OnDisable undoes."),
            new QuizQuestion(
                "A game object was never switched on. Its script has an OnDestroy. Does it run when the game ends?",
                null,
                ["No: the script never had its Awake, so it gets no OnDestroy", "Yes, always", "Only if the script is enabled", "Only if Destroy is called on it"],
                0,
                "Unity only sends OnDestroy to scripts whose game object has been active."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.6.c1", "When does OnDestroy run?", "Once, as a script or its game object is destroyed: at the end of the frame Destroy was called in, when a scene unloads, or when the game ends. After OnDisable."),
            new RecapCard("5.4.6.c2", "What are the two pairs of messages?", "Awake and OnDestroy, once each at the start and end of a script's life; OnEnable and OnDisable, at every switch. Undo things in the matching one."),
            new RecapCard("5.4.6.c3", "Why doesn't OnDestroy mean \"killed\"?", "It also runs when the game ends and when a scene unloads. Do what belongs to a kill in the code that kills."),
        ],
    };

    private static LessonContent TheOrderUnityCallsThings() => new()
    {
        LessonId = "5.4.7",
        Concept = """
            You've met the messages one at a time. This lesson puts them in order, adds the last two a text game needs, LateUpdate and OnApplicationQuit, and says what Unity promises when there's more than one script.

            **Execution order** is the order Unity calls scripts' methods in: Awake, OnEnable and Start come before the first Update. Between scripts, the order isn't promised. For one script, the whole life is:

            1. Awake, when it's made.
            2. OnEnable, as it's switched on.
            3. Start, before its first Update.
            4. Every frame: Update, then LateUpdate.
            5. When the game ends: OnApplicationQuit, then OnDisable, then OnDestroy.

            A script switched off or destroyed earlier gets OnDisable and OnDestroy then, as lessons 5.4.5 and 5.4.6 showed.

            **LateUpdate.** Unity calls it every frame, after every script's Update for that frame. It's for work that must see what all the Updates did: a status line written once everyone has moved, say.

            **OnApplicationQuit.** Unity sends it to every active game object just before the game quits, and in the Editor when you stop Play mode. It's a natural place for a last save. Unity's documentation warns that on phones the system may close a game without it, but Emberfall is a PC game.

            **FixedUpdate.** You'll see it in Unity's documentation: it's the step for Unity's physics, run at fixed moments of game time, so it can run several times in one frame, or not at all. Falling, bouncing and sliding need it; a text game doesn't, so this course uses Update.

            **Why you'd want it.** When something reads wrong, the order is usually why: a status line written before the fight it describes, a list read before it was filled. Knowing the order, and what isn't promised, is how you put things where they'll always work.

            Think of a day at the inn. Every guest wakes, then dresses, then comes down for breakfast; that order is fixed for each of them. But nobody promises which guest comes down first.

            **Every message, in order:**

            ```
            using Sharpen.Engine;

            new GameObject("Hero").AddComponent<Lifecycle>();
            Application.Run();

            public class Lifecycle : MonoBehaviour
            {
                void Awake() => Debug.Log("Awake");

                void OnEnable() => Debug.Log("OnEnable");

                void Start() => Debug.Log("Start");

                void Update()
                {
                    Debug.Log($"Update {Time.frameCount}");
                    if (Time.frameCount == 2)
                    {
                        Application.Quit();
                    }
                }

                void LateUpdate() => Debug.Log($"LateUpdate {Time.frameCount}");

                void OnApplicationQuit() => Debug.Log("OnApplicationQuit");

                void OnDisable() => Debug.Log("OnDisable");

                void OnDestroy() => Debug.Log("OnDestroy");
            }
            ```

            ```text
            Awake
            OnEnable
            Start
            Update 1
            LateUpdate 1
            Update 2
            LateUpdate 2
            OnApplicationQuit
            OnDisable
            OnDestroy
            ```

            Messages can be written with => (lesson 1.7.9) like any method. Application.Quit asks to end the game, but frame 2 still finishes, LateUpdate included; then the game ends.

            **More than one script.** Unity promises the order of each script's own messages, and that every Awake comes before any Start, and every Update of a frame before any LateUpdate. It doesn't promise which script goes first within those: two scripts' Updates can run either way round, and it can differ between PCs and Unity versions. Sharpen always goes in the order the game objects were made, so a phone program can look ordered when its Unity twin isn't.

            **Choosing the order.** Unity has a setting for it, Edit > Project Settings > Script Execution Order, where you can list scripts with numbers: lower numbers run first, and scripts not listed run in between, at Default Time. It doesn't change OnDisable or OnDestroy. Use it rarely. Better to design so order doesn't matter: set yourself up in Awake and use others in Start, let one script drive the others (lesson 5.3.10), and read results in LateUpdate.

            **The rules:**

            1. One script: Awake, OnEnable, Start, then Update and LateUpdate every frame, then OnApplicationQuit, OnDisable, OnDestroy.
            2. All Awakes before any Start; all of a frame's Updates before any LateUpdate.
            3. Between scripts, nothing else is promised.
            4. Read what Updates did in LateUpdate.

            **Common mistakes:**

            - Relying on one script's Start running before another's. Fill things in Awake instead.
            - Reading other scripts' results in Update, so sometimes you see this frame's and sometimes last frame's. Use LateUpdate.
            - Misspelling OnApplicationQuit, as `OnApplicationExit`. It's silently never called.
            """,
        UnderTheHood = """
            **A frame, in full.** Each frame, Sharpen Engine starts the scripts that haven't started, runs FixedUpdate as many times as game time calls for, then every Update, then Invoke and coroutines (units 5.8 and later), then every LateUpdate, then removes what was destroyed. Unity's frame has more in it, drawing the screen above all, but its scripts' messages come in the same order.

            **Why FixedUpdate runs at its own pace.** Physics is worked out in fixed steps, 0.02 seconds of game time each unless you change Time.fixedDeltaTime, so that it behaves the same on every PC. A frame that lasts 0.033 seconds needs one or two of those steps to catch up, so FixedUpdate may run twice in one frame and once in the next. Update runs exactly once a frame, whatever its length, which is why Update uses Time.deltaTime.

            **Why Unity doesn't promise an order.** Unity runs scripts in whatever order suits it inside the engine. Its manual warns that an order which looks steady while you test isn't promised across builds, PCs or Unity versions, so never rely on one you've only seen. The Script Execution Order setting is how you ask for one, and Unity writes it into the scripts' meta files (lesson 5.2.7), so it's kept in Git with the project.
            """,
        Examples =
        [
            new WorkedExample(
                "Every message, in order",
                """
                using Sharpen.Engine;

                new GameObject("Hero").AddComponent<Lifecycle>();
                Application.Run();

                public class Lifecycle : MonoBehaviour
                {
                    void Awake() => Debug.Log("Awake");

                    void OnEnable() => Debug.Log("OnEnable");

                    void Start() => Debug.Log("Start");

                    void Update()
                    {
                        Debug.Log($"Update {Time.frameCount}");
                        if (Time.frameCount == 2)
                        {
                            Application.Quit();
                        }
                    }

                    void LateUpdate() => Debug.Log($"LateUpdate {Time.frameCount}");

                    void OnApplicationQuit() => Debug.Log("OnApplicationQuit");

                    void OnDisable() => Debug.Log("OnDisable");

                    void OnDestroy() => Debug.Log("OnDestroy");
                }
                """,
                """
                This prints:

                ```text
                Awake
                OnEnable
                Start
                Update 1
                LateUpdate 1
                Update 2
                LateUpdate 2
                OnApplicationQuit
                OnDisable
                OnDestroy
                ```

                The whole life of one script. The order in the file doesn't matter: Unity calls each message at its own moment.

                **Try this:** change the 2 to 3. One more Update and LateUpdate pair appears before the game ends.
                """),
            new WorkedExample(
                "LateUpdate sees every Update",
                """
                using Sharpen.Engine;

                Walker ayla = new GameObject("Ayla").AddComponent<Walker>();
                ayla.Pace = 2;
                Walker brom = new GameObject("Brom").AddComponent<Walker>();
                brom.Pace = 1;
                Narrator narrator = new GameObject("Narrator").AddComponent<Narrator>();
                narrator.Party = [ayla, brom];
                Application.Run();

                public class Walker : MonoBehaviour
                {
                    public int Pace { get; set; }

                    public int Steps { get; private set; }

                    void Update()
                    {
                        Steps += Pace;
                    }
                }

                public class Narrator : MonoBehaviour
                {
                    public Walker[] Party { get; set; } = [];

                    void LateUpdate()
                    {
                        List<string> parts = [];
                        foreach (Walker walker in Party)
                        {
                            parts.Add($"{walker.name} {walker.Steps}");
                        }

                        Debug.Log($"Frame {Time.frameCount}: {string.Join(", ", parts)}");
                        if (Time.frameCount == 3)
                        {
                            Application.Quit();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Frame 1: Ayla 2, Brom 1
                Frame 2: Ayla 4, Brom 2
                Frame 3: Ayla 6, Brom 3
                ```

                The walkers move in Update, and don't log, so their order doesn't matter. The narrator reads them in LateUpdate, which comes after every Update of the frame, so it always sees this frame's steps.

                **Try this:** rename the narrator's LateUpdate to Update, and move its AddComponent line to the top of the set-up, before the walkers (keep `narrator.Party` after them). Its Update now runs first on your phone, and it reports each frame a step behind: `Frame 1: Ayla 0, Brom 0`. In Unity, which way round it went would be up to Unity.
                """),
            new WorkedExample(
                "Saving as the game ends",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Traveller>();
                Application.Run();

                public class Traveller : MonoBehaviour
                {
                    private int _steps;

                    void Start()
                    {
                        Debug.Log($"{name} sets off.");
                    }

                    void Update()
                    {
                        _steps++;
                        if (_steps == 3)
                        {
                            Application.Quit();
                        }
                    }

                    void OnApplicationQuit()
                    {
                        Debug.Log($"Saving: {name} has taken {_steps} steps.");
                    }

                    void OnDestroy()
                    {
                        Debug.Log($"{name} leaves the scene.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla sets off.
                Saving: Ayla has taken 3 steps.
                Ayla leaves the scene.
                ```

                OnApplicationQuit comes before anything is switched off or destroyed, while every script still has its values, so it's where a game saves what it must keep. Unit 10.1 builds real saves.

                **Try this:** add an OnDisable that logs `Ayla stops.`. It appears between the other two last lines.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Clock").AddComponent<Tick>();
                Application.Run();

                public class Tick : MonoBehaviour
                {
                    void LateUpdate()
                    {
                        Debug.Log("tock");
                    }

                    void Update()
                    {
                        Debug.Log("tick");
                        Application.Quit();
                    }
                }
                """,
                "What does this print?",
                ["tick, then tock", "tock, then tick", "tick only", "tock only"],
                0,
                "Update comes before LateUpdate in every frame, whatever order they're written in. Quit lets the frame finish, so LateUpdate still runs."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Inn").AddComponent<Inn>();
                Application.Run();

                public class Inn : MonoBehaviour
                {
                    void OnDestroy()
                    {
                        Debug.Log("The inn is gone.");
                    }

                    void OnDisable()
                    {
                        Debug.Log("The lights go out.");
                    }

                    void OnApplicationQuit()
                    {
                        Debug.Log("The innkeeper counts the takings.");
                    }
                }
                """,
                "The game ends after its first frame. In what order are the three lines logged?",
                ["The innkeeper counts the takings., The lights go out., The inn is gone.", "The inn is gone., The lights go out., The innkeeper counts the takings.", "The lights go out., The inn is gone., The innkeeper counts the takings.", "The innkeeper counts the takings., The inn is gone., The lights go out."],
                0,
                "As the game ends: OnApplicationQuit, then OnDisable, then OnDestroy."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Shout>();
                new GameObject("Brom").AddComponent<Shout>();
                Application.Run();

                public class Shout : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name} shouts!");
                    }
                }
                """,
                "On your phone this prints `Ayla shouts!`, then `Brom shouts!`. What does Unity promise about the order?",
                ["Nothing: either could shout first", "Ayla first, because she's higher in the Hierarchy", "Alphabetical order", "Brom first, because he was made last"],
                0,
                "Unity promises each script's own order, but not which script's Start runs first. Sharpen just goes in the order the game objects were made."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.7.e1",
                Tier = ExerciseTier.Core,
                Title = "After every Update",
                Prompt = """
                    Give this script a LateUpdate that logs `LateUpdate` and the frame number, so the program logs:

                    ```text
                    Start
                    Update 1
                    LateUpdate 1
                    Update 2
                    LateUpdate 2
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Hero").AddComponent<Lifecycle>();
                    Application.Run();

                    public class Lifecycle : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Start");
                        }

                        void Update()
                        {
                            Debug.Log($"Update {Time.frameCount}");
                            if (Time.frameCount == 2)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Start\nUpdate 1\nLateUpdate 1\nUpdate 2\nLateUpdate 2",
                MustContain = ["void LateUpdate()", "{Time.frameCount}"],
                Hint = "LateUpdate is written like Update, and logs `$\"LateUpdate {Time.frameCount}\"`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Hero").AddComponent<Lifecycle>();
                    Application.Run();

                    public class Lifecycle : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Start");
                        }

                        void Update()
                        {
                            Debug.Log($"Update {Time.frameCount}");
                            if (Time.frameCount == 2)
                            {
                                Application.Quit();
                            }
                        }

                        void LateUpdate()
                        {
                            Debug.Log($"LateUpdate {Time.frameCount}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A save at the end",
                Prompt = """
                    Write a program with a script called `Traveller` on a game object called `Ayla`. Its Start logs that she sets off; its Update adds one to a step count and quits on the third step; and its OnApplicationQuit logs the save:

                    ```text
                    Ayla sets off.
                    Saving: Ayla has taken 3 steps.
                    ```
                    """,
                ExpectedOutput = "Ayla sets off.\nSaving: Ayla has taken 3 steps.",
                MustContain = ["AddComponent<Traveller>()", "void OnApplicationQuit()", "void Update()", "Application.Quit();", "{name}"],
                MustNotContain = ["Ayla sets", "3 steps"],
                Hint = "A field `_steps`. Update: `_steps++;`, then quit when it's 3. OnApplicationQuit logs `$\"Saving: {name} has taken {_steps} steps.\"`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Traveller>();
                    Application.Run();

                    public class Traveller : MonoBehaviour
                    {
                        private int _steps;

                        void Start()
                        {
                            Debug.Log($"{name} sets off.");
                        }

                        void Update()
                        {
                            _steps++;
                            if (_steps == 3)
                            {
                                Application.Quit();
                            }
                        }

                        void OnApplicationQuit()
                        {
                            Debug.Log($"Saving: {name} has taken {_steps} steps.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Closing time",
                Prompt = """
                    Write a program with a script called `Inn`, whose Start logs `The inn opens.`, whose OnApplicationQuit logs `The innkeeper counts the takings.`, whose OnDisable logs `The lights go out.` and whose OnDestroy logs `The inn is gone.`. The game ends after its first frame. Write the messages in any order you like: Unity calls them in its own.

                    ```text
                    The inn opens.
                    The innkeeper counts the takings.
                    The lights go out.
                    The inn is gone.
                    ```
                    """,
                ExpectedOutput = "The inn opens.\nThe innkeeper counts the takings.\nThe lights go out.\nThe inn is gone.",
                MustContain = ["AddComponent<Inn>()", "void Start()", "void OnApplicationQuit()", "void OnDisable()", "void OnDestroy()"],
                Hint = "Four messages, each with one Debug.Log. Nothing needs Update: with nothing left to run, the game ends after its first frame.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Inn").AddComponent<Inn>();
                    Application.Run();

                    public class Inn : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The inn opens.");
                        }

                        void OnApplicationQuit()
                        {
                            Debug.Log("The innkeeper counts the takings.");
                        }

                        void OnDisable()
                        {
                            Debug.Log("The lights go out.");
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The inn is gone.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.7.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the whole life",
                Prompt = """
                    Without looking back, write a script called `Lifecycle` with all eight messages a text game uses, each logging its own name. Its Update quits straight away, on the first frame. Put it on a game object and run the game:

                    ```text
                    Awake
                    OnEnable
                    Start
                    Update
                    LateUpdate
                    OnApplicationQuit
                    OnDisable
                    OnDestroy
                    ```
                    """,
                ExpectedOutput = "Awake\nOnEnable\nStart\nUpdate\nLateUpdate\nOnApplicationQuit\nOnDisable\nOnDestroy",
                MustContain = ["AddComponent<Lifecycle>()", "void Awake()", "void OnEnable()", "void Start()", "void Update()", "void LateUpdate()", "void OnApplicationQuit()", "void OnDisable()", "void OnDestroy()", "Application.Quit();"],
                Hint = "Eight one-line messages; only Update has a second line, Application.Quit().",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Hero").AddComponent<Lifecycle>();
                    Application.Run();

                    public class Lifecycle : MonoBehaviour
                    {
                        void Awake() => Debug.Log("Awake");

                        void OnEnable() => Debug.Log("OnEnable");

                        void Start() => Debug.Log("Start");

                        void Update()
                        {
                            Debug.Log("Update");
                            Application.Quit();
                        }

                        void LateUpdate() => Debug.Log("LateUpdate");

                        void OnApplicationQuit() => Debug.Log("OnApplicationQuit");

                        void OnDisable() => Debug.Log("OnDisable");

                        void OnDestroy() => Debug.Log("OnDestroy");
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A narrator one step behind",
                Prompt = """
                    The narrator is made first, so on your phone its Update runs before the walkers', and it reports each frame a step behind. In Unity, which goes first isn't promised at all. Make it report in LateUpdate instead, so it always sees this frame's steps:

                    ```text
                    Frame 1: Ayla 2, Brom 1
                    Frame 2: Ayla 4, Brom 2
                    Frame 3: Ayla 6, Brom 3
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Narrator narrator = new GameObject("Narrator").AddComponent<Narrator>();
                    Walker ayla = new GameObject("Ayla").AddComponent<Walker>();
                    ayla.Pace = 2;
                    Walker brom = new GameObject("Brom").AddComponent<Walker>();
                    brom.Pace = 1;
                    narrator.Party = [ayla, brom];
                    Application.Run();

                    public class Walker : MonoBehaviour
                    {
                        public int Pace { get; set; }

                        public int Steps { get; private set; }

                        void Update()
                        {
                            Steps += Pace;
                        }
                    }

                    public class Narrator : MonoBehaviour
                    {
                        public Walker[] Party { get; set; } = [];

                        void Update()
                        {
                            List<string> parts = [];
                            foreach (Walker walker in Party)
                            {
                                parts.Add($"{walker.name} {walker.Steps}");
                            }

                            Debug.Log($"Frame {Time.frameCount}: {string.Join(", ", parts)}");
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Frame 1: Ayla 2, Brom 1\nFrame 2: Ayla 4, Brom 2\nFrame 3: Ayla 6, Brom 3",
                MustContain = ["void LateUpdate()"],
                Hint = "One word changes: the name of the narrator's message.",
                Solution = """
                    using Sharpen.Engine;

                    Narrator narrator = new GameObject("Narrator").AddComponent<Narrator>();
                    Walker ayla = new GameObject("Ayla").AddComponent<Walker>();
                    ayla.Pace = 2;
                    Walker brom = new GameObject("Brom").AddComponent<Walker>();
                    brom.Pace = 1;
                    narrator.Party = [ayla, brom];
                    Application.Run();

                    public class Walker : MonoBehaviour
                    {
                        public int Pace { get; set; }

                        public int Steps { get; private set; }

                        void Update()
                        {
                            Steps += Pace;
                        }
                    }

                    public class Narrator : MonoBehaviour
                    {
                        public Walker[] Party { get; set; } = [];

                        void LateUpdate()
                        {
                            List<string> parts = [];
                            foreach (Walker walker in Party)
                            {
                                parts.Add($"{walker.name} {walker.Steps}");
                            }

                            Debug.Log($"Frame {Time.frameCount}: {string.Join(", ", parts)}");
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The state line",
                Prompt = """
                    Write a program with a `Fighter` script: an int property `Health`, an int property `Damage`, a property `Foe` holding another Fighter, and a method `public void TakeHit(int damage)` that takes the damage off Health. Each Update, a fighter hits its foe for its Damage, without logging. Make `Ayla` (20 health, 6 damage) and a `Wolf` (20 health, 3 damage), each the other's foe. A `StateLine` script, handed both, logs their health in LateUpdate, after both have hit, and quits on frame 3. Neither fighter logs, so it doesn't matter whose Update runs first:

                    ```text
                    Frame 1: Ayla 17, Wolf 14
                    Frame 2: Ayla 14, Wolf 8
                    Frame 3: Ayla 11, Wolf 2
                    ```
                    """,
                ExpectedOutput = "Frame 1: Ayla 17, Wolf 14\nFrame 2: Ayla 14, Wolf 8\nFrame 3: Ayla 11, Wolf 2",
                MustContain = ["class Fighter : MonoBehaviour", "public void TakeHit(int damage)", "void Update()", "void LateUpdate()", "Application.Quit();"],
                MustNotContain = ["Ayla 17", "Wolf 14"],
                Hint = "Fighter's Update: `if (Foe != null) { Foe.TakeHit(Damage); }`. StateLine has properties `Left` and `Right`, both Fighter?, and logs `$\"Frame {Time.frameCount}: {Left.name} {Left.Health}, {Right.name} {Right.Health}\"` once it's checked they aren't null.",
                Solution = """
                    using Sharpen.Engine;

                    Fighter ayla = new GameObject("Ayla").AddComponent<Fighter>();
                    ayla.Health = 20;
                    ayla.Damage = 6;
                    Fighter wolf = new GameObject("Wolf").AddComponent<Fighter>();
                    wolf.Health = 20;
                    wolf.Damage = 3;
                    ayla.Foe = wolf;
                    wolf.Foe = ayla;

                    StateLine line = new GameObject("State Line").AddComponent<StateLine>();
                    line.Left = ayla;
                    line.Right = wolf;
                    Application.Run();

                    public class Fighter : MonoBehaviour
                    {
                        public int Health { get; set; }

                        public int Damage { get; set; }

                        public Fighter? Foe { get; set; }

                        public void TakeHit(int damage)
                        {
                            Health -= damage;
                        }

                        void Update()
                        {
                            if (Foe != null)
                            {
                                Foe.TakeHit(Damage);
                            }
                        }
                    }

                    public class StateLine : MonoBehaviour
                    {
                        public Fighter? Left { get; set; }

                        public Fighter? Right { get; set; }

                        void LateUpdate()
                        {
                            if (Left == null || Right == null)
                            {
                                return;
                            }

                            Debug.Log($"Frame {Time.frameCount}: {Left.name} {Left.Health}, {Right.name} {Right.Health}");
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Gone before the end",
                Prompt = """
                    Write a program with two scripts. A `Candle`, on a game object called `Candle`, destroys its own game object on frame 2, logging `The candle burns out.`; its OnDestroy logs `The candle's last smoke rises.` and its OnApplicationQuit logs `The candle is snuffed at closing.`. A `Keeper`, on a game object called `Keeper`, quits on frame 3, and its OnApplicationQuit logs `The keeper locks up.`. The candle is gone before the game ends, so it never gets OnApplicationQuit:

                    ```text
                    The candle burns out.
                    The candle's last smoke rises.
                    The keeper locks up.
                    ```
                    """,
                ExpectedOutput = "The candle burns out.\nThe candle's last smoke rises.\nThe keeper locks up.",
                MustContain = ["AddComponent<Candle>()", "AddComponent<Keeper>()", "Destroy(gameObject);", "Time.frameCount == 2", "Time.frameCount == 3", "void OnApplicationQuit()", "void OnDestroy()"],
                Hint = "Each script checks Time.frameCount in its Update. The candle's OnApplicationQuit is there to show it never runs.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Candle").AddComponent<Candle>();
                    new GameObject("Keeper").AddComponent<Keeper>();
                    Application.Run();

                    public class Candle : MonoBehaviour
                    {
                        void Update()
                        {
                            if (Time.frameCount == 2)
                            {
                                Debug.Log("The candle burns out.");
                                Destroy(gameObject);
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The candle's last smoke rises.");
                        }

                        void OnApplicationQuit()
                        {
                            Debug.Log("The candle is snuffed at closing.");
                        }
                    }

                    public class Keeper : MonoBehaviour
                    {
                        void Update()
                        {
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }

                        void OnApplicationQuit()
                        {
                            Debug.Log("The keeper locks up.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The market's takings",
                Prompt = """
                    Write a program with a `Stall` script, which sells `PerHour` gold every frame (each frame is an hour) into a property `Sold`, without logging. Make a `Baker` stall (4 an hour) and a `Smith` stall (3 an hour). A `Ledger` script, handed both stalls in an array property `Stalls`, logs the total taken so far in LateUpdate, using LINQ's Sum (lesson 3.8.7), and quits on hour 3. Its OnApplicationQuit saves the day's takings:

                    ```text
                    Hour 1: 7 gold taken.
                    Hour 2: 14 gold taken.
                    Hour 3: 21 gold taken.
                    Day's takings saved: 21 gold.
                    ```
                    """,
                ExpectedOutput = "Hour 1: 7 gold taken.\nHour 2: 14 gold taken.\nHour 3: 21 gold taken.\nDay's takings saved: 21 gold.",
                MustContain = ["class Stall : MonoBehaviour", "class Ledger : MonoBehaviour", "void LateUpdate()", "void OnApplicationQuit()", ".Sum(", "Application.Quit();"],
                MustNotContain = ["21 gold", "7 gold"],
                Hint = "Ledger has `public Stall[] Stalls { get; set; } = [];` and a private method `int Total() => Stalls.Sum(stall => stall.Sold);`, used in both LateUpdate and OnApplicationQuit.",
                Solution = """
                    using Sharpen.Engine;

                    Stall baker = new GameObject("Baker").AddComponent<Stall>();
                    baker.PerHour = 4;
                    Stall smith = new GameObject("Smith").AddComponent<Stall>();
                    smith.PerHour = 3;
                    Ledger ledger = new GameObject("Ledger").AddComponent<Ledger>();
                    ledger.Stalls = [baker, smith];
                    Application.Run();

                    public class Stall : MonoBehaviour
                    {
                        public int PerHour { get; set; }

                        public int Sold { get; private set; }

                        void Update()
                        {
                            Sold += PerHour;
                        }
                    }

                    public class Ledger : MonoBehaviour
                    {
                        public Stall[] Stalls { get; set; } = [];

                        void LateUpdate()
                        {
                            Debug.Log($"Hour {Time.frameCount}: {Total()} gold taken.");
                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }

                        void OnApplicationQuit()
                        {
                            Debug.Log($"Day's takings saved: {Total()} gold.");
                        }

                        private int Total() => Stalls.Sum(stall => stall.Sold);
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.4.7.pc1",
                Title = "The whole life in the Console window",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Lifecycle with the code below, put it on a new empty game object called Lifecycle, and save the scene.
                    2. In the Console window, turn on Collapse and Clear on Play.
                    3. Press Play, wait two seconds, and press Play again to stop. Read the Console window from the top.
                    4. Remove the Lifecycle game object afterwards, and save the scene, so it doesn't fill the Console window in later tasks.

                    ```
                    using UnityEngine;

                    public class Lifecycle : MonoBehaviour
                    {
                        void Awake() => Debug.Log("Awake");

                        void OnEnable() => Debug.Log("OnEnable");

                        void Start() => Debug.Log("Start");

                        void Update() => Debug.Log("Update");

                        void LateUpdate() => Debug.Log("LateUpdate");

                        void OnApplicationQuit() => Debug.Log("OnApplicationQuit");

                        void OnDisable() => Debug.Log("OnDisable");

                        void OnDestroy() => Debug.Log("OnDestroy");
                    }
                    ```
                    """,
                Expected = """
                    From the top: `Awake`, `OnEnable`, `Start`, then `Update` and `LateUpdate`, each with a big count beside it (the same count, or one apart if you stopped between them), then `OnApplicationQuit`, `OnDisable` and `OnDestroy` from when you stopped.
                    """,
                Troubleshooting = """
                    - Hundreds of separate Update lines: Collapse is off. Turn it on, and play again.
                    - The last three lines are missing: you stopped and pressed Play again straight away, and Clear on Play cleared them. Look before playing again.
                    - The last three lines appear twice: two game objects have Lifecycle on them. Check the Hierarchy.
                    """,
            },
            new PcTask
            {
                Id = "5.4.7.pc2",
                Title = "Asking for an order",
                Steps = """
                    1. Make two MonoBehaviour Scripts, Herald and Crowd, with the code below. Put both on one new empty game object called Square, Crowd first, then Herald. Save the scene.
                    2. Press Play and stop. Note which line came first: Unity hasn't promised either way.
                    3. Choose Edit > Project Settings, and click Script Execution Order on the left.
                    4. Click the + button, choose Herald, and set its number to -100. If the window shows an Apply button, click it.
                    5. Press Play and stop, and read the Console window.
                    6. Back in Script Execution Order, select Herald's row and click its - button to take it off the list (and Apply, if there's the button). Remove the Square game object, and save the scene.

                    ```
                    using UnityEngine;

                    public class Herald : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The herald speaks.");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Crowd : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The crowd cheers.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Before the setting, the two lines come in whichever order Unity chose. With Herald at -100, `The herald speaks.` always comes before `The crowd cheers.`: lower numbers run first, and Crowd runs at Default Time. Taking Herald off the list puts things back as they were.
                    """,
                Troubleshooting = """
                    - Herald isn't in the list the + button shows: it has a compile error, or the file and class names differ.
                    - The order didn't change: the number wasn't applied. Check Herald's row shows -100, and Apply if there's the button.
                    - Git shows Herald.cs.meta as changed: that's where Unity keeps the setting (lesson 5.2.7). Taking Herald off the list changes it back.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.7.d1",
                Prompt = """
                    The reader looks at the shelf in its Start, which the library fills in its own Start. On your phone the reader is made first, so its Start runs first and finds the shelf empty: `The library has 0 books.` In Unity the order isn't promised at all. Fix it so the shelf is always full in time:

                    ```text
                    The library has 3 books.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Reader reader = new GameObject("Ayla").AddComponent<Reader>();
                    Library library = new GameObject("Library").AddComponent<Library>();
                    reader.Visits = library;
                    Application.Run();

                    public class Library : MonoBehaviour
                    {
                        private readonly List<string> _books = [];

                        public int Count => _books.Count;

                        void Start()
                        {
                            _books.Add("A Bestiary");
                            _books.Add("Maps of the North");
                            _books.Add("The Brewer's Art");
                        }
                    }

                    public class Reader : MonoBehaviour
                    {
                        public Library? Visits { get; set; }

                        void Start()
                        {
                            if (Visits != null)
                            {
                                Debug.Log($"The library has {Visits.Count} books.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The library has 3 books.",
                Hint = "Every Awake runs before any Start. Which message should fill a script's own list?",
                Solution = """
                    using Sharpen.Engine;

                    Reader reader = new GameObject("Ayla").AddComponent<Reader>();
                    Library library = new GameObject("Library").AddComponent<Library>();
                    reader.Visits = library;
                    Application.Run();

                    public class Library : MonoBehaviour
                    {
                        private readonly List<string> _books = [];

                        public int Count => _books.Count;

                        void Awake()
                        {
                            _books.Add("A Bestiary");
                            _books.Add("Maps of the North");
                            _books.Add("The Brewer's Art");
                        }
                    }

                    public class Reader : MonoBehaviour
                    {
                        public Library? Visits { get; set; }

                        void Start()
                        {
                            if (Visits != null)
                            {
                                Debug.Log($"The library has {Visits.Count} books.");
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.7.d2",
                Prompt = """
                    The game should save as it ends, but the save line never appears, and there's no error. Fix it so it logs:

                    ```text
                    Ayla sets off.
                    Saving: Ayla has taken 3 steps.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Traveller>();
                    Application.Run();

                    public class Traveller : MonoBehaviour
                    {
                        private int _steps;

                        void Start()
                        {
                            Debug.Log($"{name} sets off.");
                        }

                        void Update()
                        {
                            _steps++;
                            if (_steps == 3)
                            {
                                Application.Quit();
                            }
                        }

                        void OnApplicationExit()
                        {
                            Debug.Log($"Saving: {name} has taken {_steps} steps.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla sets off.\nSaving: Ayla has taken 3 steps.",
                Hint = "Unity only calls the names it knows. What is the message sent just before the game quits called?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Traveller>();
                    Application.Run();

                    public class Traveller : MonoBehaviour
                    {
                        private int _steps;

                        void Start()
                        {
                            Debug.Log($"{name} sets off.");
                        }

                        void Update()
                        {
                            _steps++;
                            if (_steps == 3)
                            {
                                Application.Quit();
                            }
                        }

                        void OnApplicationQuit()
                        {
                            Debug.Log($"Saving: {name} has taken {_steps} steps.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In what order does one script get its messages?",
                null,
                ["Awake, OnEnable, Start, then Update and LateUpdate every frame, then OnApplicationQuit, OnDisable, OnDestroy", "Start, Awake, OnEnable, Update, LateUpdate", "OnEnable, Awake, Start, LateUpdate, Update", "The order they're written in the class"],
                0,
                "That's the execution order of one script's messages, whatever order the file has them in."),
            new QuizQuestion(
                "What is LateUpdate for?",
                null,
                ["Work that must see what every Update did this frame, such as a status line", "Running Update a second time", "Physics", "Anything that's too slow for Update"],
                0,
                "Every Update of a frame runs before any LateUpdate."),
            new QuizQuestion(
                "What does Unity promise about two different scripts' Updates?",
                null,
                ["Nothing about which runs first", "The one higher in the Hierarchy runs first", "They run in alphabetical order", "The one added first runs first"],
                0,
                "Within a frame, every Update comes before any LateUpdate, but not which script's Update comes first. Sharpen uses the order objects were made; Unity doesn't promise that."),
            new QuizQuestion(
                "Where is Unity's setting for running some scripts before others?",
                null,
                ["Edit > Project Settings > Script Execution Order", "The Console window's menu", "Each script's Inspector checkbox", "File > Build Profiles"],
                0,
                "Lower numbers run first; scripts not listed run at Default Time. Design so you rarely need it."),
            new QuizQuestion(
                "Why does a text game not need FixedUpdate?",
                null,
                ["It's the step for Unity's physics, such as falling and bouncing, which a text game doesn't use", "It doesn't exist in Unity 7", "It runs only once per game", "It can't use Time.deltaTime"],
                0,
                "FixedUpdate runs at fixed moments of game time for physics. Update, with Time.deltaTime, does everything a text game needs."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.7.c1", "What is a script's whole execution order?", "Awake, OnEnable, Start; then Update and LateUpdate every frame; then, as the game ends, OnApplicationQuit, OnDisable, OnDestroy."),
            new RecapCard("5.4.7.c2", "What does Unity promise between scripts?", "Every Awake before any Start, and every Update of a frame before any LateUpdate. Not which script goes first within those."),
            new RecapCard("5.4.7.c3", "When does OnApplicationQuit run?", "Just before the game quits, on every active game object, and in the Editor when Play mode stops. Before OnDisable and OnDestroy."),
            new RecapCard("5.4.7.c4", "How do you avoid needing an order between scripts?", "Set yourself up in Awake and use others in Start, let one script drive the rest, and read results in LateUpdate. The Script Execution Order setting is the last resort."),
        ],
    };

    private static LessonContent WhyScriptsHaveNoConstructors() => new()
    {
        LessonId = "5.4.8",
        Concept = """
            Since unit 2.4, every class you've written has set itself up in a constructor: `new Hero("Ayla", 30)` hands a hero everything it needs on the very first line of its life. Scripts never do that. This lesson is why, and what to do instead.

            Unity makes scripts itself. When a scene loads, Unity makes every script in it; when AddComponent runs, Unity makes the new one. Your code never writes `new` for a script, so there's nowhere to pass arguments. And Unity's manual says that objects are made by the Editor, not at the start of the game as you might expect, and that writing a constructor for a MonoBehaviour interferes with how Unity works and can cause serious problems. So a script has no constructor of yours. It sets itself up in Awake, and in Start for anything handed to it.

            **Why you'd want it.** It keeps you out of a trap: a constructor can't safely use the game object, the other components or even the script's own values, because Unity hasn't finished making things yet. And it points to a good habit: keep the game's rules in plain C# classes, which do have constructors, and let each script own one.

            Think of checking into an inn. You don't build your own room when you arrive: the inn has it ready and hands you the key. Then you unpack. Unity is the inn, the script is the room, and Awake is unpacking.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Torch").AddComponent<Torch>();
            Application.Run();

            public class Torch : MonoBehaviour
            {
                private readonly FuelGauge _gauge = new FuelGauge(3);

                void Start()
                {
                    _gauge.Burn(1);
                    Debug.Log($"The {name} has {_gauge.Hours} hours of fuel left.");
                }
            }

            public class FuelGauge
            {
                public FuelGauge(int hours)
                {
                    Hours = hours;
                }

                public int Hours { get; private set; }

                public void Burn(int hours)
                {
                    Hours = Math.Max(0, Hours - hours);
                }
            }
            ```

            ```text
            The Torch has 2 hours of fuel left.
            ```

            **Piece by piece:**

            - FuelGauge is a plain C# class: it doesn't inherit MonoBehaviour, it has a constructor, and you make it with new, like every class from Part 2. It holds the rule, and it needs no Unity at all, so it can be tested like any other class (unit 4.4).
            - Torch is a script. It has no constructor; Unity makes it when AddComponent runs.
            - Its field `_gauge` gets its value where it's declared, after the =. That's called a field initializer, and it's fine for plain values and plain objects such as `3` or `new FuelGauge(3)`: they don't need Unity.

            **When the set-up needs Unity.** A field initializer runs as the script is made, before it's on its game object, so it can't use the script's name, its game object, its components or Time. Anything like that goes in Awake: `_fuel = GetComponent<Fuel>();`, or `_rules = new HealthRules(name, vigour);`. Values handed over from outside, by the phone's set-up lines or Unity's Inspector (unit 5.5), are ready in Start.

            **Never new for a script.** `new Torch()` makes a Torch that isn't on any game object, so Unity never calls its messages. Unity's Console window warns: `You are trying to create a MonoBehaviour using the 'new' keyword. This is not allowed.` On your phone, Sharpen says nothing, but nothing calls its messages either. Scripts are made with AddComponent.

            **The rules:**

            1. Never write a constructor in a script, and never make one with new: use AddComponent.
            2. Field initializers are fine for plain values and plain objects.
            3. Set up anything that needs Unity in Awake, and use what you're handed in Start.
            4. Keep the rules in plain classes with constructors, and let a script own one.

            **Common mistakes:**

            - Using Unity in a field initializer: `private Fuel? _fuel = GetComponent<Fuel>();` is **CS0236**, A field initializer cannot reference the non-static field, method, or property 'Component.GetComponent<Fuel>()'. Move it into Awake.
            - Writing `new Torch()` for a script. Nothing happens on your phone; Unity warns in the Console window.
            - Putting every rule inside the script, where only Unity can run it. A plain class can be tested on its own.
            """,
        UnderTheHood = """
            **When Unity really makes a script.** In the Editor, Unity makes script objects at moments you wouldn't expect, such as when it reloads your code after you save a change. So a constructor can run when no game is playing at all, and more than once. Then, to load a scene, Unity makes each script and fills in its saved values, which unit 5.5 calls serialized fields, after the constructor has run. That's why Unity's documentation says the script's saved values aren't set yet at construction time, and to use Awake instead.

            **Field initializers.** A field initializer such as `= new FuelGauge(3)` is part of making the object: C# runs it just before the constructor (lesson 2.4.1). For a script, that's at Unity's moment, before the script is on its game object. That's fine for plain values, which is why Unity's own examples are full of `private float speed = 2.0f;`, and wrong for anything that needs Unity.

            **A script as a thin shell.** The habit this lesson builds is the one Emberfall's rules will follow: the rules live in plain C# (a FuelGauge, a HealthRules), written and tested on your phone; the script is a thin shell Unity makes, which owns a rules object, feeds it Unity's time and input, and shows its results. Unit 5.10 gives the rules an assembly of their own, and unit 5.11 tests them in Unity.
            """,
        Examples =
        [
            new WorkedExample(
                "A script that owns a plain class",
                """
                using Sharpen.Engine;

                new GameObject("Torch").AddComponent<Torch>();
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    private readonly FuelGauge _gauge = new FuelGauge(3);

                    void Start()
                    {
                        _gauge.Burn(1);
                        Debug.Log($"The {name} has {_gauge.Hours} hours of fuel left.");
                    }
                }

                public class FuelGauge
                {
                    public FuelGauge(int hours)
                    {
                        Hours = hours;
                    }

                    public int Hours { get; private set; }

                    public void Burn(int hours)
                    {
                        Hours = Math.Max(0, Hours - hours);
                    }
                }
                """,
                """
                This prints:

                ```text
                The Torch has 2 hours of fuel left.
                ```

                The gauge is a plain object, made with new and its constructor, by the script's field initializer. The script itself is made by Unity, through AddComponent, and uses the gauge in Start.

                **Try this:** burn 5 hours instead of 1. Math.Max keeps the gauge at 0 rather than going below it.
                """),
            new WorkedExample(
                "Awake makes the rules from the game object",
                """
                using Sharpen.Engine;

                GameObject ayla = new GameObject("Ayla");
                ayla.AddComponent<Vigour>().Points = 5;
                ayla.AddComponent<Hero>();
                Application.Run();

                public class Vigour : MonoBehaviour
                {
                    public int Points { get; set; }
                }

                public class Hero : MonoBehaviour
                {
                    private HealthRules? _health;

                    void Awake()
                    {
                        Vigour? vigour = GetComponent<Vigour>();
                        int points = vigour == null ? 0 : vigour.Points;
                        _health = new HealthRules(1, points);
                    }

                    void Start()
                    {
                        if (_health != null)
                        {
                            Debug.Log($"{name} has {_health.Max} health.");
                        }
                    }
                }

                public class HealthRules
                {
                    private const int Base = 60;

                    public HealthRules(int level, int vigour)
                    {
                        Max = Base + level * 14 + vigour * 10;
                    }

                    public int Max { get; }
                }
                """,
                """
                This prints:

                ```text
                Ayla has 124 health.
                ```

                HealthRules holds Emberfall's health formula: a base, plus 14 a level, plus 10 for each point of Vigour. It's plain C#, with a constructor. The Hero needs its Vigour component to make it, and a component is a Unity thing, so the Hero makes its rules in Awake, not in a field initializer. The field is `HealthRules?`, because it's null until Awake has run.

                **Try this:** give Ayla 8 points of Vigour. She has 154 health.
                """),
            new WorkedExample(
                "A Setup method instead of a constructor",
                """
                using Sharpen.Engine;

                Banner banner = new GameObject("Banner").AddComponent<Banner>();
                banner.Setup("Hold the line", "green");
                Application.Run();

                public class Banner : MonoBehaviour
                {
                    private string _motto = "";
                    private string _colour = "plain";

                    public void Setup(string motto, string colour)
                    {
                        _motto = motto;
                        _colour = colour;
                    }

                    void Start()
                    {
                        Debug.Log($"A {_colour} banner reads: {_motto}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                A green banner reads: Hold the line.
                ```

                AddComponent can't take arguments, so when code builds a script, a public method can take them instead, straight after AddComponent, as a constructor would. It runs after the script's Awake and before its Start. In Unity, unit 5.5's Inspector does this job for scripts you place in a scene.

                **Try this:** call Setup a second time, with a red banner, before Application.Run. The last call wins.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new Lamp();
                new GameObject("Hall Lamp").AddComponent<Lamp>();
                Application.Run();

                public class Lamp : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("A lamp is lit.");
                    }
                }
                """,
                "How many times is `A lamp is lit.` logged?",
                ["Once", "Twice", "Never", "It doesn't compile"],
                0,
                "The Lamp made with new is on no game object, so nothing calls its Start. Only the one AddComponent made is in the game. In Unity, the first line would also log a warning."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Lantern").AddComponent<Lantern>();
                Application.Run();

                public class Lantern : MonoBehaviour
                {
                    private int _hours = 3;

                    void Awake()
                    {
                        _hours = _hours * 2;
                    }

                    void Start()
                    {
                        Debug.Log(_hours);
                    }
                }
                """,
                "What does this print?",
                ["6", "3", "0", "9"],
                0,
                "The field initializer runs as the script is made, giving 3. Awake runs after that and doubles it, and Start logs the result."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject lantern = new GameObject("Lantern");
                lantern.AddComponent<Oil>();
                lantern.AddComponent<Lamp>();
                Application.Run();

                public class Oil : MonoBehaviour
                {
                    public int Hours { get; set; } = 8;
                }

                public class Lamp : MonoBehaviour
                {
                    private Oil? _oil = GetComponent<Oil>();

                    void Start()
                    {
                        Debug.Log(_oil != null ? "Lit." : "No oil.");
                    }
                }
                """,
                "What happens?",
                ["It doesn't compile: CS0236, a field initializer can't use GetComponent", "It prints Lit.", "It prints No oil.", "It throws a NullReferenceException"],
                0,
                "A field initializer can't use the object it's making, so GetComponent isn't allowed there. Get it in Awake."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Give the torch its gauge",
                Prompt = """
                    The torch uses a field `_gauge` that doesn't exist yet. Add it: a readonly FuelGauge, made by a field initializer with 4 hours. Then the program logs:

                    ```text
                    The Torch has 3 hours of fuel left.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        void Start()
                        {
                            _gauge.Burn(1);
                            Debug.Log($"The {name} has {_gauge.Hours} hours of fuel left.");
                        }
                    }

                    public class FuelGauge
                    {
                        public FuelGauge(int hours)
                        {
                            Hours = hours;
                        }

                        public int Hours { get; private set; }

                        public void Burn(int hours)
                        {
                            Hours = Math.Max(0, Hours - hours);
                        }
                    }
                    """,
                ExpectedOutput = "The Torch has 3 hours of fuel left.",
                MustContain = ["private readonly FuelGauge _gauge = new FuelGauge(4);"],
                Hint = "One line at the top of the Torch class: `private readonly FuelGauge _gauge = new FuelGauge(4);`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private readonly FuelGauge _gauge = new FuelGauge(4);

                        void Start()
                        {
                            _gauge.Burn(1);
                            Debug.Log($"The {name} has {_gauge.Hours} hours of fuel left.");
                        }
                    }

                    public class FuelGauge
                    {
                        public FuelGauge(int hours)
                        {
                            Hours = hours;
                        }

                        public int Hours { get; private set; }

                        public void Burn(int hours)
                        {
                            Hours = Math.Max(0, Hours - hours);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.8.e2",
                Tier = ExerciseTier.Core,
                Title = "A purse of plain C#",
                Prompt = """
                    Write a plain class `Purse`, with a constructor taking the starting gold, an int property `Gold`, and a method `public bool Spend(int amount)` that takes the gold and gives back true if there's enough, or gives back false and changes nothing. A `Shopper` script on a game object called `Ayla` keeps a `Purse?` field, makes `new Purse(10)` in its Awake, and in its Start tries to spend 4 and then 8:

                    ```text
                    Ayla spends 4 gold. 6 left.
                    Ayla can't afford 8 gold.
                    ```
                    """,
                ExpectedOutput = "Ayla spends 4 gold. 6 left.\nAyla can't afford 8 gold.",
                MustContain = ["class Purse", "public Purse(int gold)", "public bool Spend(int amount)", "new Purse(10)", "void Awake()", "AddComponent<Shopper>()"],
                MustNotContain = ["class Purse : MonoBehaviour", "6 left", "afford 8"],
                Hint = "Give Shopper a private method `Buy(int price)` that calls `_purse.Spend(price)` and logs one line or the other. Start calls it twice, once it has checked `_purse` isn't null.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Shopper>();
                    Application.Run();

                    public class Purse
                    {
                        public Purse(int gold)
                        {
                            Gold = gold;
                        }

                        public int Gold { get; private set; }

                        public bool Spend(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }

                    public class Shopper : MonoBehaviour
                    {
                        private Purse? _purse;

                        void Awake()
                        {
                            _purse = new Purse(10);
                        }

                        void Start()
                        {
                            Buy(4);
                            Buy(8);
                        }

                        private void Buy(int price)
                        {
                            if (_purse == null)
                            {
                                return;
                            }

                            if (_purse.Spend(price))
                            {
                                Debug.Log($"{name} spends {price} gold. {_purse.Gold} left.");
                            }
                            else
                            {
                                Debug.Log($"{name} can't afford {price} gold.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Brom's health",
                Prompt = """
                    Write the lesson's health rules from scratch: a plain class `HealthRules` whose constructor takes a level and a Vigour and works out `Max` as 60, plus 14 a level, plus 10 a point of Vigour. A `Vigour` script holds `Points`; a `Hero` script makes its HealthRules in Awake from level 3 and the Vigour on its own game object. Give `Brom` 2 points of Vigour:

                    ```text
                    Brom has 122 health.
                    ```
                    """,
                ExpectedOutput = "Brom has 122 health.",
                MustContain = ["class HealthRules", "public HealthRules(int level, int vigour)", "new HealthRules(3,", "GetComponent<Vigour>()", "void Awake()"],
                MustNotContain = ["122", "class HealthRules : MonoBehaviour"],
                Hint = "Add the Vigour before the Hero, so the Hero's Awake finds it. Max = 60 + 3 × 14 + 2 × 10.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject brom = new GameObject("Brom");
                    brom.AddComponent<Vigour>().Points = 2;
                    brom.AddComponent<Hero>();
                    Application.Run();

                    public class Vigour : MonoBehaviour
                    {
                        public int Points { get; set; }
                    }

                    public class Hero : MonoBehaviour
                    {
                        private HealthRules? _health;

                        void Awake()
                        {
                            Vigour? vigour = GetComponent<Vigour>();
                            int points = vigour == null ? 0 : vigour.Points;
                            _health = new HealthRules(3, points);
                        }

                        void Start()
                        {
                            if (_health != null)
                            {
                                Debug.Log($"{name} has {_health.Max} health.");
                            }
                        }
                    }

                    public class HealthRules
                    {
                        private const int Base = 60;

                        public HealthRules(int level, int vigour)
                        {
                            Max = Base + level * 14 + vigour * 10;
                        }

                        public int Max { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.8.e4",
                Tier = ExerciseTier.Core,
                Title = "The inn's signboard",
                Prompt = """
                    Write a program with a script called `Signboard` that has a method `public void Setup(string inn, int rooms)`, storing both in private fields, and a Start that logs them. The set-up adds it to a game object and calls Setup with `The Sleeping Fox` and 6:

                    ```text
                    The Sleeping Fox has 6 rooms to let.
                    ```
                    """,
                ExpectedOutput = "The Sleeping Fox has 6 rooms to let.",
                MustContain = ["AddComponent<Signboard>()", "public void Setup(string inn, int rooms)", ".Setup(\"The Sleeping Fox\", 6);", "void Start()"],
                MustNotContain = ["has 6 rooms"],
                Hint = "Keep what AddComponent gives back, call Setup on it, then Application.Run. Give the string field a starting value, such as \"\", so it's never null.",
                Solution = """
                    using Sharpen.Engine;

                    Signboard sign = new GameObject("Signboard").AddComponent<Signboard>();
                    sign.Setup("The Sleeping Fox", 6);
                    Application.Run();

                    public class Signboard : MonoBehaviour
                    {
                        private string _inn = "";
                        private int _rooms;

                        public void Setup(string inn, int rooms)
                        {
                            _inn = inn;
                            _rooms = rooms;
                        }

                        void Start()
                        {
                            Debug.Log($"{_inn} has {_rooms} rooms to let.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the trap's rules",
                Prompt = """
                    Without looking back, write a plain class `TrapRules`, whose constructor takes the damage a trap deals, with a method `public string Spring(string victim)` that describes it. A `Trap` script on a game object called `Pit` keeps a `TrapRules?` field, makes `new TrapRules(12)` in its Awake, and in its Start logs what Spring gives back for `Brom`:

                    ```text
                    The Pit snaps shut on Brom for 12 damage.
                    ```

                    Spring needs the trap's name, which is a Unity thing, so the script passes it in: give the constructor a second parameter for it, and pass `name` in Awake.
                    """,
                ExpectedOutput = "The Pit snaps shut on Brom for 12 damage.",
                MustContain = ["class TrapRules", "public string Spring(string victim)", "new TrapRules(12, name)", "void Awake()", "AddComponent<Trap>()"],
                MustNotContain = ["for 12 damage", "class TrapRules : MonoBehaviour"],
                Hint = "TrapRules keeps the damage and the trap's name in readonly fields set by its constructor, `public TrapRules(int damage, string trapName)`. Spring returns `$\"The {_trapName} snaps shut on {victim} for {_damage} damage.\"`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Pit").AddComponent<Trap>();
                    Application.Run();

                    public class TrapRules
                    {
                        private readonly int _damage;
                        private readonly string _trapName;

                        public TrapRules(int damage, string trapName)
                        {
                            _damage = damage;
                            _trapName = trapName;
                        }

                        public string Spring(string victim) => $"The {_trapName} snaps shut on {victim} for {_damage} damage.";
                    }

                    public class Trap : MonoBehaviour
                    {
                        private TrapRules? _rules;

                        void Awake()
                        {
                            _rules = new TrapRules(12, name);
                        }

                        void Start()
                        {
                            if (_rules != null)
                            {
                                Debug.Log(_rules.Spring("Brom"));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Take the rule out of the script",
                Prompt = """
                    The sword's damage rule is buried inside the script, where only Unity can run it. Move it into a plain class `DamageRules`, whose constructor takes the base damage, with a method `public int For(int might)` giving back the base plus twice the might. The Sword makes one with a field initializer, `new DamageRules(4)`, and uses it. What it logs doesn't change:

                    ```text
                    The Rusty Sword strikes for 16.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Sword sword = new GameObject("Rusty Sword").AddComponent<Sword>();
                    sword.Might = 6;
                    Application.Run();

                    public class Sword : MonoBehaviour
                    {
                        public int Might { get; set; }

                        void Start()
                        {
                            int damage = 4 + Might * 2;
                            Debug.Log($"The {name} strikes for {damage}.");
                        }
                    }
                    """,
                ExpectedOutput = "The Rusty Sword strikes for 16.",
                MustContain = ["class DamageRules", "public DamageRules(int baseDamage)", "public int For(int might)", "new DamageRules(4)", ".For(Might)"],
                MustNotContain = ["4 + Might"],
                Hint = "DamageRules keeps the base in a readonly field. In the Sword, `private readonly DamageRules _rules = new DamageRules(4);`, and in Start, `int damage = _rules.For(Might);`.",
                Solution = """
                    using Sharpen.Engine;

                    Sword sword = new GameObject("Rusty Sword").AddComponent<Sword>();
                    sword.Might = 6;
                    Application.Run();

                    public class DamageRules
                    {
                        private readonly int _baseDamage;

                        public DamageRules(int baseDamage)
                        {
                            _baseDamage = baseDamage;
                        }

                        public int For(int might) => _baseDamage + might * 2;
                    }

                    public class Sword : MonoBehaviour
                    {
                        private readonly DamageRules _rules = new DamageRules(4);

                        public int Might { get; set; }

                        void Start()
                        {
                            int damage = _rules.For(Might);
                            Debug.Log($"The {name} strikes for {damage}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A fire of plain C#",
                Prompt = """
                    Write a plain class `Fire` whose constructor takes the seconds it can burn, with an event `WentOut` (an Action) and a method `public void Burn(float seconds)` that takes the seconds off and raises WentOut once, the first time the fire runs out. A `Campfire` script makes `new Fire(1.25f)` in its Awake, subscribes to WentOut there, and feeds the fire `Time.deltaTime` in each Update. When it hears the fire go out, it logs the time with one decimal place, and quits:

                    ```text
                    The fire goes out at 1.2 seconds.
                    ```

                    The fire belongs to the script and goes when it goes, so this subscription needs no unsubscribing (lesson 3.7.6).
                    """,
                ExpectedOutput = "The fire goes out at 1.2 seconds.",
                MustContain = ["class Fire", "public event Action? WentOut;", "public void Burn(float seconds)", "new Fire(1.25f)", ".WentOut += ", "Burn(Time.deltaTime)"],
                MustNotContain = ["1.2 seconds", "class Fire : MonoBehaviour"],
                Hint = "Fire keeps the seconds left and a bool for whether it's out. Burn: if it's already out, return; take the seconds off; if they're at or below 0, mark it out and raise WentOut.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Campfire").AddComponent<Campfire>();
                    Application.Run();

                    public class Fire
                    {
                        private float _secondsLeft;
                        private bool _out;

                        public Fire(float seconds)
                        {
                            _secondsLeft = seconds;
                        }

                        public event Action? WentOut;

                        public void Burn(float seconds)
                        {
                            if (_out)
                            {
                                return;
                            }

                            _secondsLeft -= seconds;
                            if (_secondsLeft <= 0f)
                            {
                                _out = true;
                                WentOut?.Invoke();
                            }
                        }
                    }

                    public class Campfire : MonoBehaviour
                    {
                        private Fire? _fire;

                        void Awake()
                        {
                            _fire = new Fire(1.25f);
                            _fire.WentOut += OnFireOut;
                        }

                        void Update()
                        {
                            if (_fire != null)
                            {
                                _fire.Burn(Time.deltaTime);
                            }
                        }

                        private void OnFireOut()
                        {
                            Debug.Log($"The fire goes out at {Time.time:F1} seconds.");
                            Application.Quit();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shopkeeper's prices",
                Prompt = """
                    Write a plain class `PriceList`, whose constructor takes a markup in percent, with a method `public int PriceOf(int value)` giving back the value plus the markup, in whole gold (`value + value * markup / 100`, with int division). A `Shopkeeper` script on a game object called `Marta` is handed `Markup` through a property in the set-up, set to 25. That only arrives after Awake, so she makes her PriceList in Start, then logs her wares, kept in an array of tuples (lesson 1.16.5): Rope worth 4, Lantern worth 10 and Rations worth 3.

                    ```text
                    Marta's prices (25% markup):
                    Rope: 5 gold
                    Lantern: 12 gold
                    Rations: 3 gold
                    ```
                    """,
                ExpectedOutput = "Marta's prices (25% markup):\nRope: 5 gold\nLantern: 12 gold\nRations: 3 gold",
                MustContain = ["class PriceList", "public PriceList(int markup)", "public int PriceOf(int value)", "new PriceList(Markup)", "void Start()", "foreach"],
                MustNotContain = ["5 gold", "12 gold", "class PriceList : MonoBehaviour"],
                Hint = "The wares: `(string Name, int Value)[] wares = [(\"Rope\", 4), (\"Lantern\", 10), (\"Rations\", 3)];`. In the foreach, log `$\"{ware.Name}: {prices.PriceOf(ware.Value)} gold\"`.",
                Solution = """
                    using Sharpen.Engine;

                    Shopkeeper marta = new GameObject("Marta").AddComponent<Shopkeeper>();
                    marta.Markup = 25;
                    Application.Run();

                    public class PriceList
                    {
                        private readonly int _markup;

                        public PriceList(int markup)
                        {
                            _markup = markup;
                        }

                        public int PriceOf(int value) => value + value * _markup / 100;
                    }

                    public class Shopkeeper : MonoBehaviour
                    {
                        private readonly (string Name, int Value)[] _wares = [("Rope", 4), ("Lantern", 10), ("Rations", 3)];

                        public int Markup { get; set; }

                        void Start()
                        {
                            PriceList prices = new PriceList(Markup);
                            Debug.Log($"{name}'s prices ({Markup}% markup):");
                            foreach ((string Name, int Value) ware in _wares)
                            {
                                Debug.Log($"{ware.Name}: {prices.PriceOf(ware.Value)} gold");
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
                Id = "5.4.8.pc1",
                Title = "What Unity says about new",
                Steps = """
                    1. Open Practice. It still has the Lamp script from lesson 5.4.1, which logs `The lamp is lit.` in its Start.
                    2. Make a MonoBehaviour Script called LampMaker with the code below, put it on a new empty game object called Lamp Maker, and save the scene.
                    3. Press Play, read the Console window, and stop.
                    4. In LampMaker, replace `new Lamp();` with `gameObject.AddComponent<Lamp>();`, save, and play again. Then stop, remove the Lamp Maker game object, and save the scene.

                    ```
                    using UnityEngine;

                    public class LampMaker : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Making a lamp with new.");
                            new Lamp();
                        }
                    }
                    ```
                    """,
                Expected = """
                    With new, the Console window shows `Making a lamp with new.` and then a yellow warning that starts `You are trying to create a MonoBehaviour using the 'new' keyword. This is not allowed.`, and no `The lamp is lit.` from this lamp: it isn't on any game object. With AddComponent, there's no warning, and `The lamp is lit.` appears, from the Lamp added to Lamp Maker; while playing, Lamp Maker's Inspector lists Lamp (Script).
                    """,
                Troubleshooting = """
                    - `The lamp is lit.` appears in the first run too: the Lamp game object from lesson 5.4.1 is still in the scene, with its own Lamp. That line is from that one; the warning is what matters here.
                    - A red error that Lamp can't be found: the Lamp script was renamed or deleted. Make it again as in lesson 5.4.1.
                    - The warning doesn't show: the Console window's warning filter is off. Click the yellow triangle button in its bar.
                    """,
            },
            new PcTask
            {
                Id = "5.4.8.pc2",
                Title = "Rules in a plain class",
                Steps = """
                    1. Make a MonoBehaviour Script called HealthRules, and replace everything in it with the first file below: a plain class, not a script, so it needs no `using UnityEngine;`.
                    2. Make MonoBehaviour Scripts called Vigour and Hero with the other two files.
                    3. Make an empty game object called Ayla. Add Vigour, then Hero. Save the scene.
                    4. Press Play, read the Console window, and stop.
                    5. In Vigour.cs, change the 5 to 8, save, and play again.

                    ```
                    public class HealthRules
                    {
                        private const int Base = 60;

                        public HealthRules(int level, int vigour)
                        {
                            Max = Base + level * 14 + vigour * 10;
                        }

                        public int Max { get; }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Vigour : MonoBehaviour
                    {
                        public int Points { get; set; } = 5;
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Hero : MonoBehaviour
                    {
                        private HealthRules _health;

                        void Awake()
                        {
                            Vigour vigour = GetComponent<Vigour>();
                            int points = vigour == null ? 0 : vigour.Points;
                            _health = new HealthRules(1, points);
                        }

                        void Start()
                        {
                            Debug.Log($"{name} has {_health.Max} health.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `Ayla has 124 health.`, and after the change to 8, `Ayla has 154 health.` The rule itself lives in HealthRules, which knows nothing about Unity.
                    """,
                Troubleshooting = """
                    - `Ayla has 74 health.`: the Hero found no Vigour. Check Ayla has both components.
                    - Unity says HealthRules can't be added to a game object: that's right, it's a plain class. Only Vigour and Hero go on Ayla.
                    - A NullReferenceException in Start: Awake is misspelt, so `_health` was never made.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.8.d1",
                Prompt = """
                    This should light the hall lamp, but it logs nothing, and there's no error. Fix it so it logs:

                    ```text
                    The Hall Lamp is lit.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Hall Lamp");
                    new Lamp();
                    Application.Run();

                    public class Lamp : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} is lit.");
                        }
                    }
                    """,
                ExpectedOutput = "The Hall Lamp is lit.",
                Hint = "A script made with new is on no game object, so nothing calls its Start. How is a script put on a game object?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Hall Lamp").AddComponent<Lamp>();
                    Application.Run();

                    public class Lamp : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} is lit.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.8.d2",
                Prompt = """
                    This won't build: **CS0236**, A field initializer cannot reference the non-static field, method, or property 'Component.GetComponent<Oil>()'. Fix it so it logs:

                    ```text
                    The lantern will burn for 8 hours.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject lantern = new GameObject("Lantern");
                    lantern.AddComponent<Oil>();
                    lantern.AddComponent<Lamp>();
                    Application.Run();

                    public class Oil : MonoBehaviour
                    {
                        public int Hours { get; set; } = 8;
                    }

                    public class Lamp : MonoBehaviour
                    {
                        private Oil? _oil = GetComponent<Oil>();

                        void Start()
                        {
                            if (_oil != null)
                            {
                                Debug.Log($"The lantern will burn for {_oil.Hours} hours.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The lantern will burn for 8 hours.",
                Hint = "A field initializer runs before the script is on its game object. Which message is the place for getting your own components?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject lantern = new GameObject("Lantern");
                    lantern.AddComponent<Oil>();
                    lantern.AddComponent<Lamp>();
                    Application.Run();

                    public class Oil : MonoBehaviour
                    {
                        public int Hours { get; set; } = 8;
                    }

                    public class Lamp : MonoBehaviour
                    {
                        private Oil? _oil;

                        void Awake()
                        {
                            _oil = GetComponent<Oil>();
                        }

                        void Start()
                        {
                            if (_oil != null)
                            {
                                Debug.Log($"The lantern will burn for {_oil.Hours} hours.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why don't scripts have constructors of their own?",
                null,
                ["Unity makes scripts itself, at its own moments, with no way to pass arguments, and a constructor would interfere", "C# doesn't allow constructors in classes that inherit", "Constructors are too slow for games", "MonoBehaviour's constructor is sealed"],
                0,
                "Unity's manual warns that a constructor in a MonoBehaviour interferes with how Unity works. Awake takes its place."),
            new QuizQuestion(
                "What happens in Unity when a script is made with `new Lamp()`?",
                null,
                ["Unity warns in the Console window, and the lamp is on no game object, so its messages are never called", "It's put on the current game object", "It's the same as AddComponent", "It doesn't compile"],
                0,
                "It compiles, but it isn't a working script. Use AddComponent."),
            new QuizQuestion(
                "Which field initializer is fine in a script?",
                null,
                ["private readonly FuelGauge _gauge = new FuelGauge(3);", "private Fuel? _fuel = GetComponent<Fuel>();", "private string _label = name;", "private float _start = Time.time;"],
                0,
                "A plain value or a plain object needs no Unity. The others need the script's game object, which isn't there yet, or Unity's clock."),
            new QuizQuestion(
                "A script's rules object needs a component from the script's game object. Where does the script make it?",
                null,
                ["In Awake", "In a field initializer", "In a constructor", "In OnDestroy"],
                0,
                "By Awake, the script is on its game object, so GetComponent works."),
            new QuizQuestion(
                "Code builds a script with AddComponent and wants to hand it values, as a constructor would. What can it do?",
                null,
                ["Set its properties, or call a public method such as Setup, straight after AddComponent", "Pass them in AddComponent's brackets", "Write them into its Awake", "Use new instead of AddComponent"],
                0,
                "Both run after the script's Awake and before its Start. In Unity, the Inspector does this for scripts placed in a scene (unit 5.5)."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.8.c1", "Why has a script no constructor?", "Unity makes scripts itself, at its own moments, with no arguments; a constructor would interfere. Set up in Awake, and use what you're handed in Start."),
            new RecapCard("5.4.8.c2", "What can a script's field initializer do?", "Make plain values and plain objects, such as new FuelGauge(3). Not anything that needs Unity, such as GetComponent or name: that's CS0236 or wrong."),
            new RecapCard("5.4.8.c3", "Where do the game's rules go?", "In plain C# classes with constructors, which can be tested without Unity. A script owns one and feeds it what Unity knows."),
            new RecapCard("5.4.8.c4", "How is a script made?", "By Unity, when a scene loads, or with AddComponent. Never with new."),
        ],
    };

    private static LessonContent UnitysNullDestroyedObjects() => new()
    {
        LessonId = "5.4.9",
        Concept = """
            Lesson 5.3.8 said that once a destroyed thing is gone, `== null` on it gives True, though your variable still holds it. That's odd: C# null means "no object at all" (lesson 2.5.4), and the variable still holds one. This lesson is about that odd null, and the C# checks that don't see it.

            When Unity destroys something, the real game object or component inside the engine goes, but the C# object you were holding stays: your variable still refers to it. Unity gives its objects their own == (lesson 2.15.4), which says such an object equals null. A **fake null** is that: a destroyed Unity object, which == null says is null though C# still holds it, so ?. and ?? don't treat it as null.

            **Why you'd want to know.** Games destroy things all the time: wolves are slain, torches burn out, potions are drunk. Scripts that held them must notice they're gone, and some of C#'s null checks won't.

            Think of a ticket for a show that's been cancelled. You still hold the ticket. Ask the box office, and it's worth nothing: that's Unity's ==. Ask "is there a ticket in your hand?", and the answer is yes: that's the C# checks that don't ask Unity.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Torch torch = new GameObject("Torch").AddComponent<Torch>();
            Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
            keeper.Watched = torch;
            Application.Run();

            public class Torch : MonoBehaviour
            {
            }

            public class Keeper : MonoBehaviour
            {
                public Torch? Watched { get; set; }

                void Update()
                {
                    if (Time.frameCount == 1)
                    {
                        Destroy(Watched);
                        return;
                    }

                    Debug.Log($"Watched == null: {Watched == null}");
                    Debug.Log($"Watched is null: {Watched is null}");
                    Debug.Log(Watched ? "It's there." : "It's gone.");
                    Application.Quit();
                }
            }
            ```

            ```text
            Watched == null: True
            Watched is null: False
            It's gone.
            ```

            **Piece by piece:**

            - Frame 1 destroys the torch; at the end of that frame, it's gone. Frame 2 looks at it.
            - `Watched == null` uses Unity's ==, which asks whether the object still exists: True.
            - `Watched is null` (lesson 1.12.3) never uses an == of Unity's: C# promises it only asks whether the variable refers to an object at all. It does, so False.
            - `Watched ? ... : ...` uses Unity's conversion to bool (lesson 2.14.3): true while the object exists. So `if (torch)` means "if the torch still exists".

            **What sees it and what doesn't.** `== null`, `!= null` and `if (thing)` ask Unity. `is null`, `is not null`, `?.`, `??` and `??=` don't: Unity's own documentation says ?. and ?? don't work on its objects, because they can't be made to treat a destroyed one as null. So `torch?.Burn()` still calls Burn on a destroyed torch, and `torch ?? spare` still picks the destroyed torch.

            **Using a destroyed object.** Your own fields and methods are plain C#, so they still work on a destroyed script. Unity's own parts don't: in Unity, reading a destroyed object's name, its transform or its gameObject, or calling GetComponent on it, throws a MissingReferenceException: `The object of type 'Torch' has been destroyed but you are still trying to access it.` Sharpen Engine doesn't check this: on your phone, a destroyed object's name still reads as it was. So your phone won't catch this mistake, and Unity will.

            **The rules:**

            1. Check Unity objects with `== null`, `!= null` or `if (thing)`.
            2. Never use `is null`, `?.`, `??` or `??=` on Unity objects that can be destroyed.
            3. Once something is gone, stop using it: forget it (set your field to null) or take it out of your lists.
            4. If you'll need something from it afterwards, such as its name, keep a copy while it's there.

            **Common mistakes:**

            - `if (target is not null) { target.TakeHit(5); }` after the target was destroyed: the check passes, and you hit something that's gone.
            - `_prey?.Bite()` on a destroyed prey: Bite runs anyway, and in Unity, if it touches its game object, it throws.
            - Reading a destroyed thing's name to say it's gone: Unity throws. Keep the name while it's alive.
            """,
        UnderTheHood = """
            **Two halves.** Lesson 5.3.1 said a Unity object has two halves: the real one inside the engine, written in C++, and the C# object you hold, linked to it. Destroy removes the engine's half at the end of the frame. Your C# half stays until nothing refers to it and the garbage collector frees it (lesson 2.11.2). Unity's == and its bool conversion check the link, and say "null" once the engine's half is gone. Unity's documentation calls such an object detached.

            **Why ?. and ?? can't be fixed.** `a?.B()` and `a ?? b` are built into C#: they check whether `a` refers to an object at all, and C# doesn't let a class change that. `x is null` is the same: Microsoft's documentation says C# never calls a class's own == for it. Only == and != can be given a class's own meaning, which is what Unity did.

            **On your phone.** Sharpen Engine gives its objects the same ==, != and bool, so the checks in this lesson behave exactly as in Unity. What it doesn't copy is the exception: a destroyed object's name and gameObject still work in Sharpen. So keep to the rules, and code that's right on your phone stays right in Unity.

            **Nullable warnings.** The compiler's nullable checks (lesson 2.5.6) treat `== null` as a real null check, which suits Unity: after `if (target != null)`, it's happy for you to use target, and so is Unity.
            """,
        Examples =
        [
            new WorkedExample(
                "Three checks after a Destroy",
                """
                using Sharpen.Engine;

                Torch torch = new GameObject("Torch").AddComponent<Torch>();
                Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                keeper.Watched = torch;
                Application.Run();

                public class Torch : MonoBehaviour
                {
                }

                public class Keeper : MonoBehaviour
                {
                    public Torch? Watched { get; set; }

                    void Update()
                    {
                        if (Time.frameCount == 1)
                        {
                            Destroy(Watched);
                            return;
                        }

                        Debug.Log($"Watched == null: {Watched == null}");
                        Debug.Log($"Watched is null: {Watched is null}");
                        Debug.Log(Watched ? "It's there." : "It's gone.");
                        Application.Quit();
                    }
                }
                """,
                """
                This prints:

                ```text
                Watched == null: True
                Watched is null: False
                It's gone.
                ```

                The keeper's variable still refers to the Torch object, so `is null` is False. Unity's == and bool both ask whether it still exists, and it doesn't.

                **Try this:** move the three logs into frame 1, straight after the Destroy (and remove the return). All three say the torch is there: it isn't destroyed until the frame ends.
                """),
            new WorkedExample(
                "?. and ?? don't see it",
                """
                using Sharpen.Engine;

                Torch torch = new GameObject("Torch").AddComponent<Torch>();
                Torch spare = new GameObject("Spare Torch").AddComponent<Torch>();
                Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                keeper.Watched = torch;
                keeper.Spare = spare;
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    public int Hours { get; set; } = 3;

                    public string Describe() => $"a torch with {Hours} hours left";
                }

                public class Keeper : MonoBehaviour
                {
                    public Torch? Watched { get; set; }

                    public Torch? Spare { get; set; }

                    void Update()
                    {
                        if (Time.frameCount == 1)
                        {
                            Destroy(Watched);
                            return;
                        }

                        Debug.Log($"?. still calls it: {Watched?.Describe()}");
                        Torch? byCoalescing = Watched ?? Spare;
                        Debug.Log($"?? picked the spare: {byCoalescing == Spare}");
                        Torch? byChecking = Watched != null ? Watched : Spare;
                        Debug.Log($"!= picked the spare: {byChecking == Spare}");
                        Application.Quit();
                    }
                }
                """,
                """
                This prints:

                ```text
                ?. still calls it: a torch with 3 hours left
                ?? picked the spare: False
                != picked the spare: True
                ```

                `?.` sees a C# object, so it calls Describe on the destroyed torch. Describe only reads Hours, a plain C# property, so even in Unity it runs without complaint, which is exactly what makes the mistake easy to miss. `??` keeps the destroyed torch too. Only the check with != asks Unity, and picks the spare.

                **Try this:** make Describe use `name` instead of Hours. On your phone nothing changes; in Unity, the `?.` line would now throw a MissingReferenceException.
                """),
            new WorkedExample(
                "Clearing the gone from a list",
                """
                using Sharpen.Engine;

                List<Wolf> pack = [];
                string[] names = ["Grey Wolf", "Black Wolf", "White Wolf"];
                foreach (string wolfName in names)
                {
                    pack.Add(new GameObject(wolfName).AddComponent<Wolf>());
                }

                PackLeader leader = new GameObject("Pack").AddComponent<PackLeader>();
                leader.Pack = pack;
                Application.Run();

                public class Wolf : MonoBehaviour
                {
                }

                public class PackLeader : MonoBehaviour
                {
                    public List<Wolf> Pack { get; set; } = [];

                    void Update()
                    {
                        if (Time.frameCount == 1)
                        {
                            Destroy(Pack[1].gameObject);
                            return;
                        }

                        Debug.Log($"Wolves in the list: {Pack.Count}");
                        Pack.RemoveAll(wolf => wolf == null);
                        Debug.Log($"Wolves still alive: {Pack.Count}");
                        foreach (Wolf wolf in Pack)
                        {
                            Debug.Log($"- {wolf.name}");
                        }

                        Application.Quit();
                    }
                }
                """,
                """
                This prints:

                ```text
                Wolves in the list: 3
                Wolves still alive: 2
                - Grey Wolf
                - White Wolf
                ```

                A list doesn't know when something in it is destroyed: it keeps holding the C# object. `RemoveAll(wolf => wolf == null)` takes out every wolf Unity says is gone, because the lambda uses Unity's ==. Only the living are left to name.

                **Try this:** change the lambda to `wolf => wolf is null`. Nothing is removed, the count stays 3, and the list still has the black wolf, which in Unity would throw when its name was read.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject crow = new GameObject("Crow");
                Lookout lookout = new GameObject("Lookout").AddComponent<Lookout>();
                lookout.Target = crow;
                Application.Run();

                public class Lookout : MonoBehaviour
                {
                    public GameObject? Target { get; set; }

                    void Update()
                    {
                        if (Time.frameCount == 1)
                        {
                            Destroy(Target);
                            return;
                        }

                        Debug.Log(Target is not null);
                        Debug.Log(Target != null);
                        Application.Quit();
                    }
                }
                """,
                "What does this print on frame 2?",
                ["True, then False", "False, then False", "True, then True", "False, then True"],
                0,
                "`is not null` asks C# whether the variable holds an object: it does. `!= null` asks Unity whether the object still exists: it doesn't."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Rat rat = new GameObject("Rat").AddComponent<Rat>();
                Cat cat = new GameObject("Cat").AddComponent<Cat>();
                cat.Prey = rat;
                Application.Run();

                public class Rat : MonoBehaviour
                {
                    public void Squeak() => Debug.Log("Squeak!");
                }

                public class Cat : MonoBehaviour
                {
                    public Rat? Prey { get; set; }

                    void Update()
                    {
                        if (Time.frameCount == 1)
                        {
                            Destroy(Prey);
                            return;
                        }

                        Prey?.Squeak();
                        Application.Quit();
                    }
                }
                """,
                "The rat was destroyed on frame 1. What does frame 2 print?",
                ["Squeak!", "Nothing", "A NullReferenceException", "A MissingReferenceException"],
                0,
                "?. only checks for a real null, and the variable still holds the C# object, so Squeak runs. It only logs, so it runs fine even in Unity; that's what makes the bug easy to miss."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Nest nest = new GameObject("Nest").AddComponent<Nest>();
                nest.Rats = [new GameObject("Rat 1"), new GameObject("Rat 2")];
                Application.Run();

                public class Nest : MonoBehaviour
                {
                    public List<GameObject> Rats { get; set; } = [];

                    void Update()
                    {
                        if (Time.frameCount == 1)
                        {
                            Destroy(Rats[0]);
                            return;
                        }

                        Debug.Log(Rats.Count);
                        Application.Quit();
                    }
                }
                """,
                "One rat was destroyed on frame 1. What does frame 2 print?",
                ["2", "1", "0", "It throws an exception"],
                0,
                "Destroy doesn't touch your list. It still holds both C# objects, one of them destroyed, until you take it out yourself, with RemoveAll and ==."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Ask Unity",
                Prompt = """
                    The keeper checks the torch with `is null`, which doesn't see that it's been destroyed, so it says the torch still burns. Check with Unity's == instead:

                    ```text
                    The torch is gone.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Torch").AddComponent<Torch>();
                    Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                    keeper.Watched = torch;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                    }

                    public class Keeper : MonoBehaviour
                    {
                        public Torch? Watched { get; set; }

                        void Update()
                        {
                            if (Time.frameCount == 1)
                            {
                                Destroy(Watched);
                                return;
                            }

                            if (Watched is null)
                            {
                                Debug.Log("The torch is gone.");
                            }
                            else
                            {
                                Debug.Log("The torch still burns.");
                            }

                            Application.Quit();
                        }
                    }
                    """,
                ExpectedOutput = "The torch is gone.",
                MustContain = ["Watched == null"],
                MustNotContain = ["is null"],
                Hint = "Swap `is null` for the check that asks Unity whether the object still exists.",
                Solution = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Torch").AddComponent<Torch>();
                    Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                    keeper.Watched = torch;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                    }

                    public class Keeper : MonoBehaviour
                    {
                        public Torch? Watched { get; set; }

                        void Update()
                        {
                            if (Time.frameCount == 1)
                            {
                                Destroy(Watched);
                                return;
                            }

                            if (Watched == null)
                            {
                                Debug.Log("The torch is gone.");
                            }
                            else
                            {
                                Debug.Log("The torch still burns.");
                            }

                            Application.Quit();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Before and after the frame ends",
                Prompt = """
                    Write a program with a script called `Catcher`, handed a game object called `Rat` through a property `Target`. On frame 1, it destroys the rat and logs `== null` straight away; on frame 2, it logs it again, and quits:

                    ```text
                    Frame 1: rat == null is False
                    Frame 2: rat == null is True
                    ```
                    """,
                ExpectedOutput = "Frame 1: rat == null is False\nFrame 2: rat == null is True",
                MustContain = ["AddComponent<Catcher>()", "Destroy(Target);", "Target == null", "Application.Quit();"],
                MustNotContain = ["is False", "is True"],
                Hint = "In Update: on frame 1, Destroy then log `$\"Frame 1: rat == null is {Target == null}\"`; on frame 2, log the same with Frame 2, then quit.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject rat = new GameObject("Rat");
                    Catcher catcher = new GameObject("Catcher").AddComponent<Catcher>();
                    catcher.Target = rat;
                    Application.Run();

                    public class Catcher : MonoBehaviour
                    {
                        public GameObject? Target { get; set; }

                        void Update()
                        {
                            if (Time.frameCount == 1)
                            {
                                Destroy(Target);
                            }

                            Debug.Log($"Frame {Time.frameCount}: rat == null is {Target == null}");
                            if (Time.frameCount == 2)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Is the crow still there?",
                Prompt = """
                    Write a program with two scripts. A `Crow`, on a game object called `Crow`, destroys its own game object on frame 2, without logging. A `Lookout`, handed the crow's game object through a property `Target`, checks it each frame with `if (Target)`, logging whether the crow is there, and quits on frame 3:

                    ```text
                    Frame 1: the crow is still there.
                    Frame 2: the crow is still there.
                    Frame 3: the crow has flown.
                    ```
                    """,
                ExpectedOutput = "Frame 1: the crow is still there.\nFrame 2: the crow is still there.\nFrame 3: the crow has flown.",
                MustContain = ["AddComponent<Crow>()", "AddComponent<Lookout>()", "if (Target)", "Destroy(gameObject);", "Application.Quit();"],
                Hint = "On frame 2 the crow is destroyed, but not until the frame ends, so the lookout still sees it on frame 2. The crow logs nothing, so it doesn't matter whose Update runs first.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject crow = new GameObject("Crow");
                    crow.AddComponent<Crow>();
                    Lookout lookout = new GameObject("Lookout").AddComponent<Lookout>();
                    lookout.Target = crow;
                    Application.Run();

                    public class Crow : MonoBehaviour
                    {
                        void Update()
                        {
                            if (Time.frameCount == 2)
                            {
                                Destroy(gameObject);
                            }
                        }
                    }

                    public class Lookout : MonoBehaviour
                    {
                        public GameObject? Target { get; set; }

                        void Update()
                        {
                            if (Target)
                            {
                                Debug.Log($"Frame {Time.frameCount}: the crow is still there.");
                            }
                            else
                            {
                                Debug.Log($"Frame {Time.frameCount}: the crow has flown.");
                            }

                            if (Time.frameCount == 3)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Rats left",
                Prompt = """
                    Write a program that makes three game objects, `Rat 1` to `Rat 3`, keeping them in an array, and hands the array to a script called `Ratcatcher` through a property `Rats`. On frame 1, it destroys the first and the last. On frame 2, it counts with a foreach and `!= null` how many are left, logs it, and quits:

                    ```text
                    Rats left: 1
                    ```
                    """,
                ExpectedOutput = "Rats left: 1",
                MustContain = ["AddComponent<Ratcatcher>()", "!= null", "foreach", "Application.Quit();"],
                MustNotContain = ["Rats left: 1", "Length - 2"],
                Hint = "On frame 1, `Destroy(Rats[0]);` and `Destroy(Rats[^1]);`, then return. On frame 2, add one to a count for each rat that's `!= null`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject[] rats = [new GameObject("Rat 1"), new GameObject("Rat 2"), new GameObject("Rat 3")];
                    Ratcatcher catcher = new GameObject("Ratcatcher").AddComponent<Ratcatcher>();
                    catcher.Rats = rats;
                    Application.Run();

                    public class Ratcatcher : MonoBehaviour
                    {
                        public GameObject[] Rats { get; set; } = [];

                        void Update()
                        {
                            if (Time.frameCount == 1)
                            {
                                Destroy(Rats[0]);
                                Destroy(Rats[^1]);
                                return;
                            }

                            int left = 0;
                            foreach (GameObject rat in Rats)
                            {
                                if (rat != null)
                                {
                                    left++;
                                }
                            }

                            Debug.Log($"Rats left: {left}");
                            Application.Quit();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three checks",
                Prompt = """
                    Without looking back, write a program in which a script called `Keeper`, handed a script called `Lantern` through a property `Watched`, destroys it on frame 1, and on frame 2 logs the three checks, then quits:

                    ```text
                    Watched == null: True
                    Watched is null: False
                    It's gone.
                    ```
                    """,
                ExpectedOutput = "Watched == null: True\nWatched is null: False\nIt's gone.",
                MustContain = ["AddComponent<Lantern>()", "AddComponent<Keeper>()", "Watched == null", "Watched is null", "Watched ?", "Application.Quit();"],
                MustNotContain = ["null: True", "null: False"],
                Hint = "The lesson's first program, with a Lantern in place of the Torch: the last line uses Unity's bool with `?:`.",
                Solution = """
                    using Sharpen.Engine;

                    Lantern lantern = new GameObject("Lantern").AddComponent<Lantern>();
                    Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                    keeper.Watched = lantern;
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                    }

                    public class Keeper : MonoBehaviour
                    {
                        public Lantern? Watched { get; set; }

                        void Update()
                        {
                            if (Time.frameCount == 1)
                            {
                                Destroy(Watched);
                                return;
                            }

                            Debug.Log($"Watched == null: {Watched == null}");
                            Debug.Log($"Watched is null: {Watched is null}");
                            Debug.Log(Watched ? "It's there." : "It's gone.");
                            Application.Quit();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Light the spare",
                Prompt = """
                    Ayla's torch was destroyed on frame 1, so on frame 2 she should light the spare. But `??` doesn't see that the torch is gone, and picks it anyway; the `!= null` check after it does see it, so Ayla lights nothing at all. Choose with `!=` and `?:` instead:

                    ```text
                    Ayla lights the Spare Torch.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Torch").AddComponent<Torch>();
                    Torch spare = new GameObject("Spare Torch").AddComponent<Torch>();
                    Bearer ayla = new GameObject("Ayla").AddComponent<Bearer>();
                    ayla.Carried = torch;
                    ayla.Spare = spare;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                    }

                    public class Bearer : MonoBehaviour
                    {
                        public Torch? Carried { get; set; }

                        public Torch? Spare { get; set; }

                        void Update()
                        {
                            if (Time.frameCount == 1)
                            {
                                Destroy(Carried);
                                return;
                            }

                            Torch? light = Carried ?? Spare;
                            if (light != null)
                            {
                                Debug.Log($"{name} lights the {light.name}.");
                            }

                            Application.Quit();
                        }
                    }
                    """,
                ExpectedOutput = "Ayla lights the Spare Torch.",
                MustContain = ["Carried != null ? Carried : Spare"],
                MustNotContain = ["??"],
                Hint = "`Torch? light = Carried != null ? Carried : Spare;` asks Unity whether the carried torch still exists.",
                Solution = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Torch").AddComponent<Torch>();
                    Torch spare = new GameObject("Spare Torch").AddComponent<Torch>();
                    Bearer ayla = new GameObject("Ayla").AddComponent<Bearer>();
                    ayla.Carried = torch;
                    ayla.Spare = spare;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                    }

                    public class Bearer : MonoBehaviour
                    {
                        public Torch? Carried { get; set; }

                        public Torch? Spare { get; set; }

                        void Update()
                        {
                            if (Time.frameCount == 1)
                            {
                                Destroy(Carried);
                                return;
                            }

                            Torch? light = Carried != null ? Carried : Spare;
                            if (light != null)
                            {
                                Debug.Log($"{name} lights the {light.name}.");
                            }

                            Application.Quit();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Snuffing the candles",
                Prompt = """
                    Write a program that makes four `Candle` scripts, on game objects `Candle 1` to `Candle 4`, in a list, and hands the list to a script called `Draught` through a property `Candles`. On frame 1, the draught destroys the game objects of the second and third candles. On frame 2, it takes the snuffed ones out of the list with `RemoveAll` and Unity's ==, logs how many are lit, names each, and quits:

                    ```text
                    Candles lit: 2
                    - Candle 1
                    - Candle 4
                    ```
                    """,
                ExpectedOutput = "Candles lit: 2\n- Candle 1\n- Candle 4",
                MustContain = ["List<Candle>", "AddComponent<Draught>()", "RemoveAll(", "== null", "Application.Quit();"],
                MustNotContain = ["Candles lit: 2", "is null", "- Candle 1"],
                Hint = "Make the candles with a for loop from 1 to 4. On frame 1, `Destroy(Candles[1].gameObject);` and `Destroy(Candles[2].gameObject);`, then return.",
                Solution = """
                    using Sharpen.Engine;

                    List<Candle> candles = [];
                    for (int i = 1; i <= 4; i++)
                    {
                        candles.Add(new GameObject($"Candle {i}").AddComponent<Candle>());
                    }

                    Draught draught = new GameObject("Draught").AddComponent<Draught>();
                    draught.Candles = candles;
                    Application.Run();

                    public class Candle : MonoBehaviour
                    {
                    }

                    public class Draught : MonoBehaviour
                    {
                        public List<Candle> Candles { get; set; } = [];

                        void Update()
                        {
                            if (Time.frameCount == 1)
                            {
                                Destroy(Candles[1].gameObject);
                                Destroy(Candles[2].gameObject);
                                return;
                            }

                            Candles.RemoveAll(candle => candle == null);
                            Debug.Log($"Candles lit: {Candles.Count}");
                            foreach (Candle candle in Candles)
                            {
                                Debug.Log($"- {candle.name}");
                            }

                            Application.Quit();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party frame",
                Prompt = """
                    Write a `Member` script with an int property `FallsOnFrame`: in its Update, on that frame, it destroys its own game object. Make `Ayla` (who never falls, so 0), `Brom` (frame 2) and `Cora` (frame 3). A `PartyFrame` script is handed all three in an array property `Party`. In its Start, it copies them into a list of tuples, `List<(Member Member, string Name)>`, keeping each name while the member is alive, and logs the party. In each LateUpdate, it logs the name of each member that's now `== null` as fallen, removes them with RemoveAll, logs the party again if anyone was removed, and once one member is left, logs that they stand alone and quits. In Unity, a fallen member's name can't be read, which is why the names are kept:

                    ```text
                    Party: Ayla, Brom, Cora
                    Brom has fallen.
                    Party: Ayla, Cora
                    Cora has fallen.
                    Party: Ayla
                    Ayla stands alone.
                    ```
                    """,
                ExpectedOutput = "Party: Ayla, Brom, Cora\nBrom has fallen.\nParty: Ayla, Cora\nCora has fallen.\nParty: Ayla\nAyla stands alone.",
                MustContain = ["class Member : MonoBehaviour", "List<(Member Member, string Name)>", "void LateUpdate()", "RemoveAll(", "== null", "Application.Quit();"],
                MustNotContain = ["Brom has fallen", "Party: Ayla", "Ayla stands"],
                Hint = "Give PartyFrame a private method `string Names()` that joins the kept names with `string.Join(\", \", ...)` and LINQ's Select. RemoveAll gives back how many it removed, so `if (_roster.RemoveAll(entry => entry.Member == null) > 0)` logs the party only when it changed.",
                Solution = """
                    using Sharpen.Engine;

                    Member ayla = new GameObject("Ayla").AddComponent<Member>();
                    Member brom = new GameObject("Brom").AddComponent<Member>();
                    brom.FallsOnFrame = 2;
                    Member cora = new GameObject("Cora").AddComponent<Member>();
                    cora.FallsOnFrame = 3;
                    PartyFrame frame = new GameObject("Party Frame").AddComponent<PartyFrame>();
                    frame.Party = [ayla, brom, cora];
                    Application.Run();

                    public class Member : MonoBehaviour
                    {
                        public int FallsOnFrame { get; set; }

                        void Update()
                        {
                            if (Time.frameCount == FallsOnFrame)
                            {
                                Destroy(gameObject);
                            }
                        }
                    }

                    public class PartyFrame : MonoBehaviour
                    {
                        private readonly List<(Member Member, string Name)> _roster = [];

                        public Member[] Party { get; set; } = [];

                        void Start()
                        {
                            foreach (Member member in Party)
                            {
                                _roster.Add((member, member.name));
                            }

                            Debug.Log($"Party: {Names()}");
                        }

                        void LateUpdate()
                        {
                            foreach ((Member Member, string Name) entry in _roster)
                            {
                                if (entry.Member == null)
                                {
                                    Debug.Log($"{entry.Name} has fallen.");
                                }
                            }

                            if (_roster.RemoveAll(entry => entry.Member == null) > 0)
                            {
                                Debug.Log($"Party: {Names()}");
                            }

                            if (_roster.Count == 1)
                            {
                                Debug.Log($"{_roster[0].Name} stands alone.");
                                Application.Quit();
                            }
                        }

                        private string Names() => string.Join(", ", _roster.Select(entry => entry.Name));
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.4.9.pc1",
                Title = "Fake null, and what Unity throws",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Snuffer with the code below, put it on a new empty game object called Snuffer, and save the scene.
                    2. Make sure Clear on Play is on. Press Play, read the Console window, and stop. Click the red line to see its details at the bottom of the window.
                    3. Remove the Snuffer game object, and save the scene.

                    ```
                    using UnityEngine;

                    public class Snuffer : MonoBehaviour
                    {
                        private GameObject _torch;
                        private int _updates;

                        void Start()
                        {
                            _torch = new GameObject("Torch");
                            Destroy(_torch);
                            Debug.Log($"Same frame: == null is {_torch == null}");
                        }

                        void Update()
                        {
                            _updates++;
                            if (_updates != 2)
                            {
                                return;
                            }

                            Debug.Log($"Next frame: == null is {_torch == null}");
                            Debug.Log($"Next frame: is null is {_torch is null}");
                            Debug.Log($"Next frame: it was called {_torch.name}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    `Same frame: == null is False`, then, a frame later, `Next frame: == null is True` and `Next frame: is null is False`. Then, in red, `MissingReferenceException: The object of type 'GameObject' has been destroyed but you are still trying to access it.`, and no `it was called` line: Unity refused to read the destroyed torch's name. On your phone, that last line would have printed `Torch`.
                    """,
                Troubleshooting = """
                    - All the lines say the torch is there: the Destroy line is missing.
                    - The exception is a NullReferenceException instead: `_torch` was never set, because Start is misspelt.
                    - The red line repeats: it shouldn't, as `_updates` only equals 2 once. Check the if.
                    """,
            },
            new PcTask
            {
                Id = "5.4.9.pc2",
                Title = "Clearing a list in Unity",
                Steps = """
                    1. Make a MonoBehaviour Script called Pack with the code below. It needs `using System.Collections.Generic;` for List, as Unity has no implicit usings.
                    2. Put it on a new empty game object called Pack, press Play, and read the Console window. While it plays, look at the Hierarchy. Then stop, remove the Pack game object, and save the scene.

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    public class Pack : MonoBehaviour
                    {
                        private readonly List<GameObject> _wolves = new List<GameObject>();
                        private int _updates;

                        void Start()
                        {
                            _wolves.Add(new GameObject("Grey Wolf"));
                            _wolves.Add(new GameObject("Black Wolf"));
                            _wolves.Add(new GameObject("White Wolf"));
                            Destroy(_wolves[1]);
                        }

                        void Update()
                        {
                            _updates++;
                            if (_updates != 2)
                            {
                                return;
                            }

                            Debug.Log($"Wolves in the list: {_wolves.Count}");
                            _wolves.RemoveAll(wolf => wolf == null);
                            Debug.Log($"Wolves still alive: {_wolves.Count}");
                            foreach (GameObject wolf in _wolves)
                            {
                                Debug.Log($"- {wolf.name}");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    `Wolves in the list: 3`, `Wolves still alive: 2`, `- Grey Wolf` and `- White Wolf`, with no errors. While playing, the Hierarchy lists Grey Wolf and White Wolf: the black wolf was destroyed at the end of the first frame.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'List<>' could not be found`: add `using System.Collections.Generic;` at the top.
                    - A MissingReferenceException naming GameObject: the RemoveAll line is missing or uses `is null`, so the loop read the black wolf's name.
                    - An error about `[]`: you wrote the list as a collection expression. Unity 6 needs `new List<GameObject>()`.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.9.d1",
                Prompt = """
                    Ayla keeps hitting the wolf after it has fallen, because `?.` doesn't see that it's been destroyed. Fix it so the hunter only hits a wolf that still exists, and the program logs:

                    ```text
                    The wolf takes 5. 5 left.
                    The wolf takes 5. 0 left.
                    The wolf falls.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Wolf wolf = new GameObject("Wolf").AddComponent<Wolf>();
                    Hunter hunter = new GameObject("Ayla").AddComponent<Hunter>();
                    hunter.Prey = wolf;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health { get; private set; } = 10;

                        public void TakeDamage(int damage)
                        {
                            Health -= damage;
                            Debug.Log($"The wolf takes {damage}. {Health} left.");
                            if (Health <= 0)
                            {
                                Debug.Log("The wolf falls.");
                                Destroy(gameObject);
                            }
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public Wolf? Prey { get; set; }

                        void Update()
                        {
                            Prey?.TakeDamage(5);
                            if (Time.frameCount == 4)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The wolf takes 5. 5 left.\nThe wolf takes 5. 0 left.\nThe wolf falls.",
                Hint = "`?.` only checks for a real null. Which check asks Unity whether the wolf still exists?",
                Solution = """
                    using Sharpen.Engine;

                    Wolf wolf = new GameObject("Wolf").AddComponent<Wolf>();
                    Hunter hunter = new GameObject("Ayla").AddComponent<Hunter>();
                    hunter.Prey = wolf;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health { get; private set; } = 10;

                        public void TakeDamage(int damage)
                        {
                            Health -= damage;
                            Debug.Log($"The wolf takes {damage}. {Health} left.");
                            if (Health <= 0)
                            {
                                Debug.Log("The wolf falls.");
                                Destroy(gameObject);
                            }
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public Wolf? Prey { get; set; }

                        void Update()
                        {
                            if (Prey != null)
                            {
                                Prey.TakeDamage(5);
                            }

                            if (Time.frameCount == 4)
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.9.d2",
                Prompt = """
                    The lookout still sees the crow after it has flown, because `is not null` doesn't ask Unity. Fix it so it logs:

                    ```text
                    Frame 1: the crow is still there.
                    Frame 2: the crow has flown.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject crow = new GameObject("Crow");
                    Lookout lookout = new GameObject("Lookout").AddComponent<Lookout>();
                    lookout.Target = crow;
                    Application.Run();

                    public class Lookout : MonoBehaviour
                    {
                        public GameObject? Target { get; set; }

                        void Update()
                        {
                            if (Target is not null)
                            {
                                Debug.Log($"Frame {Time.frameCount}: the crow is still there.");
                            }
                            else
                            {
                                Debug.Log($"Frame {Time.frameCount}: the crow has flown.");
                            }

                            if (Time.frameCount == 1)
                            {
                                Destroy(Target);
                            }
                            else
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Frame 1: the crow is still there.\nFrame 2: the crow has flown.",
                Hint = "Swap `is not null` for the check that asks Unity: `!= null`, or Unity's bool, `if (Target)`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject crow = new GameObject("Crow");
                    Lookout lookout = new GameObject("Lookout").AddComponent<Lookout>();
                    lookout.Target = crow;
                    Application.Run();

                    public class Lookout : MonoBehaviour
                    {
                        public GameObject? Target { get; set; }

                        void Update()
                        {
                            if (Target != null)
                            {
                                Debug.Log($"Frame {Time.frameCount}: the crow is still there.");
                            }
                            else
                            {
                                Debug.Log($"Frame {Time.frameCount}: the crow has flown.");
                            }

                            if (Time.frameCount == 1)
                            {
                                Destroy(Target);
                            }
                            else
                            {
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a fake null?",
                null,
                ["A destroyed Unity object, which == null says is null though C# still holds it", "A variable that was never given a value", "A null that only exists in Sharpen", "An object whose name is empty"],
                0,
                "The engine's half is gone, the C# half stays, and Unity's == reports it as null."),
            new QuizQuestion(
                "After a torch is destroyed, which check says it's gone?",
                null,
                ["torch == null", "torch is null", "torch?.Burn() doing nothing", "(torch ?? spare) == spare"],
                0,
                "Only ==, != and Unity's bool ask Unity. is null, ?. and ?? only ask whether C# holds an object."),
            new QuizQuestion(
                "In Unity, what happens when you read a destroyed object's name?",
                null,
                ["It throws a MissingReferenceException", "It gives back null", "It gives back an empty string", "It gives back its old name"],
                0,
                "Unity's own parts of a destroyed object refuse to work. On your phone, Sharpen gives back the old name, so it won't catch this."),
            new QuizQuestion(
                "How do you take destroyed objects out of a List<Wolf> called pack?",
                null,
                ["pack.RemoveAll(wolf => wolf == null);", "pack.RemoveAll(wolf => wolf is null);", "pack.Remove(null);", "Nothing: Unity removes them from lists for you"],
                0,
                "A list keeps holding destroyed objects; the lambda must use Unity's == to see them."),
            new QuizQuestion(
                "Your script needs to say a wolf's name after it's slain. What should it do?",
                null,
                ["Keep a copy of the name while the wolf is alive", "Read wolf.name after Destroy", "Use wolf?.name", "Use wolf.name ?? \"a wolf\""],
                0,
                "Reading Unity's parts of a destroyed object throws in Unity. A string you kept is plain C#, and stays."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.9.c1", "Which checks see that a Unity object was destroyed?", "== null, != null and if (thing). Not is null, is not null, ?., ?? or ??=, which only ask whether C# holds an object."),
            new RecapCard("5.4.9.c2", "What works on a destroyed script, and what doesn't?", "Its own C# fields and methods still work. Unity's parts, such as name, transform, gameObject and GetComponent, throw a MissingReferenceException in Unity."),
            new RecapCard("5.4.9.c3", "How do you clear destroyed objects out of a list?", "list.RemoveAll(thing => thing == null), using Unity's ==."),
            new RecapCard("5.4.9.c4", "Does your phone catch a destroyed object's name being read?", "No: Sharpen Engine gives back the old name. Unity throws, so follow the rules even when the phone doesn't complain."),
        ],
    };

    private static LessonContent ScriptsThatTalkToEachOther() => new()
    {
        LessonId = "5.4.10",
        Concept = """
            A game is many small scripts, each with one job. A hero opens a door, a healer heals a hero, an innkeeper answers the bell. So scripts need to talk: one tells another to do something, asks it something, or hears its news. This lesson puts together what the unit has taught to do that well.

            **Getting hold of another script.** A script talks to another through a reference (lesson 2.5.1) to it, kept in a field or property. There are three usual ways to get one:

            1. Ask your own game object: `_health = GetComponent<Health>();` in Awake (lesson 5.3.5).
            2. Ask your game object's children: `_bell = GetComponentInChildren<DoorBell>();` looks on your own game object first, then each child, and their children, and gives back the first DoorBell it finds on an active game object, or null.
            3. Be handed it: whoever builds the scene sets a property, as the phone's set-up lines do, and as Unity's Inspector will from unit 5.5.

            **Then talk.** Call its public methods to tell it to do something: `door.Open();`. Read its public properties to ask: `door.IsOpen`. And for news that others may want, the script with the news declares a C# event (unit 3.7), and the others subscribe: `bell.Rang += Answer;`.

            **Why you'd want it.** Telling and hearing go in opposite directions. A hero who opens a door knows which door: that's a method call. A doorbell that rings doesn't know or care who hears it: an innkeeper, a dog, nobody. That's an event, and it keeps the doorbell simple, because adding a listener never means changing it.

            Think of a ship's crew. The captain gives an order to a sailor by name: "Brom, trim the sail." The lookout shouts "Land ho!" and whoever's on deck hears it.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Door door = new GameObject("Oak Door").AddComponent<Door>();
            Hero hero = new GameObject("Ayla").AddComponent<Hero>();
            hero.Facing = door;
            Application.Run();

            public class Door : MonoBehaviour
            {
                public bool IsOpen { get; private set; }

                public void Open()
                {
                    IsOpen = true;
                    Debug.Log($"The {name} swings open.");
                }
            }

            public class Hero : MonoBehaviour
            {
                public Door? Facing { get; set; }

                void Start()
                {
                    if (Facing == null)
                    {
                        return;
                    }

                    Debug.Log($"{name} pushes the {Facing.name}.");
                    Facing.Open();
                    Debug.Log($"Open now? {Facing.IsOpen}");
                }
            }
            ```

            ```text
            Ayla pushes the Oak Door.
            The Oak Door swings open.
            Open now? True
            ```

            **Piece by piece:**

            - The set-up hands the hero its door through the property Facing.
            - The hero tells the door to open with a public method, and asks whether it's open with a public property, whose set is private, so only the door changes it.
            - Open is public, because another script calls it. Messages such as Start stay private.

            **When the link arrives.** That decides where you can use it. A reference you get yourself in Awake is ready for OnEnable, so you can subscribe there and unsubscribe in OnDisable (lesson 5.4.5). A reference the set-up hands over arrives after AddComponent has run Awake and OnEnable, on your phone and in a Unity script that builds things with AddComponent, so it's ready from Start. If you subscribe to it, do it in Start, and unsubscribe in OnDestroy.

            **The rules:**

            1. Get a reference: GetComponent or GetComponentInChildren in Awake, or be handed one.
            2. Tell with public methods, ask with public properties, announce with events.
            3. Check a reference with `== null` before using it.
            4. Subscribe once you have the reference, and unsubscribe in the matching message.

            **Common mistakes:**

            - Calling a method that isn't public: `door.Open();` with Open private is **CS0122**, 'Door.Open()' is inaccessible due to its protection level.
            - Subscribing in OnEnable to a reference that's only handed over later. It's still null in OnEnable, so the script never hears.
            - Getting a reference in Start, then using it in OnEnable, which runs before Start.
            """,
        UnderTheHood = """
            **Finding in children.** GetComponentInChildren goes through the game object and everything under it, in order, depth first, and gives back the first match. By default it skips inactive game objects; `GetComponentInChildren<T>(true)` includes them. There's a GetComponentInParent too, which looks upwards, through the game object's parent and theirs.

            **Why events keep things apart.** The doorbell only knows it has an event. It doesn't know about innkeepers. You can add a barking dog that subscribes, or remove the innkeeper, without touching the doorbell. Unit 6.5 builds on this for a whole game, with ways for systems to talk without even holding references to each other, such as the event channels of unit 5.7.

            **Links you can see in Unity.** In Unity, unit 5.5 shows how to link scripts by dragging one onto another's box in the Inspector. Those links are set before Awake, so they're ready even for OnEnable. Until then, scripts in this unit's PC tasks find each other with GetComponent and GetComponentInChildren.
            """,
        Examples =
        [
            new WorkedExample(
                "Telling a door to open",
                """
                using Sharpen.Engine;

                Door door = new GameObject("Oak Door").AddComponent<Door>();
                Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                hero.Facing = door;
                Application.Run();

                public class Door : MonoBehaviour
                {
                    public bool IsOpen { get; private set; }

                    public void Open()
                    {
                        IsOpen = true;
                        Debug.Log($"The {name} swings open.");
                    }
                }

                public class Hero : MonoBehaviour
                {
                    public Door? Facing { get; set; }

                    void Start()
                    {
                        if (Facing == null)
                        {
                            return;
                        }

                        Debug.Log($"{name} pushes the {Facing.name}.");
                        Facing.Open();
                        Debug.Log($"Open now? {Facing.IsOpen}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla pushes the Oak Door.
                The Oak Door swings open.
                Open now? True
                ```

                The hero holds a reference to the door, handed over by the set-up, and uses it in Start: tells it to open, then asks whether it is. Only the door's own lines change IsOpen.

                **Try this:** add a second door and make the hero face that one instead. The hero's code doesn't change: only the link does.
                """),
            new WorkedExample(
                "Hearing the doorbell",
                """
                using Sharpen.Engine;

                GameObject inn = new GameObject("Inn");
                GameObject frontDoor = new GameObject("Front Door");
                frontDoor.transform.SetParent(inn.transform);
                DoorBell bell = frontDoor.AddComponent<DoorBell>();
                inn.AddComponent<Innkeeper>();
                Visitor ayla = new GameObject("Ayla").AddComponent<Visitor>();
                ayla.Bell = bell;
                Application.Run();

                public class DoorBell : MonoBehaviour
                {
                    public event Action<string>? Rang;

                    public void Ring(string visitor)
                    {
                        Debug.Log($"{visitor} rings the bell at the {name}.");
                        Rang?.Invoke(visitor);
                    }
                }

                public class Innkeeper : MonoBehaviour
                {
                    private DoorBell? _bell;

                    void Awake()
                    {
                        _bell = GetComponentInChildren<DoorBell>();
                    }

                    void OnEnable()
                    {
                        if (_bell != null)
                        {
                            _bell.Rang += Answer;
                        }
                    }

                    void OnDisable()
                    {
                        if (_bell != null)
                        {
                            _bell.Rang -= Answer;
                        }
                    }

                    private void Answer(string visitor)
                    {
                        Debug.Log($"The innkeeper opens the door to {visitor}.");
                    }
                }

                public class Visitor : MonoBehaviour
                {
                    public DoorBell? Bell { get; set; }

                    void Start()
                    {
                        if (Bell != null)
                        {
                            Bell.Ring(name);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla rings the bell at the Front Door.
                The innkeeper opens the door to Ayla.
                ```

                The innkeeper finds the bell on the inn's child, the front door, in Awake, so it's ready for OnEnable to subscribe. The visitor, handed the bell by the set-up, rings it in Start. The bell announces it to whoever subscribed, without knowing who that is.

                **Try this:** move the line `inn.AddComponent<Innkeeper>();` above `frontDoor.transform.SetParent(...)`. The innkeeper's Awake runs before the door is its child, finds no bell, and never hears the ring. In Unity, a scene is loaded whole before any Awake, so this only bites when code builds things.
                """),
            new WorkedExample(
                "Telling one way, hearing the other",
                """
                using Sharpen.Engine;

                GameObject ayla = new GameObject("Ayla");
                Health health = ayla.AddComponent<Health>();
                ayla.AddComponent<HealthBar>();
                Healer cleric = new GameObject("Brother Ansel").AddComponent<Healer>();
                cleric.Patient = health;
                Application.Run();

                public class Health : MonoBehaviour
                {
                    public int Current { get; private set; } = 12;

                    public int Max { get; } = 30;

                    public event Action? Changed;

                    public void Heal(int amount)
                    {
                        Current = Math.Min(Max, Current + amount);
                        Changed?.Invoke();
                    }
                }

                public class HealthBar : MonoBehaviour
                {
                    private Health? _health;

                    void Awake()
                    {
                        _health = GetComponent<Health>();
                    }

                    void OnEnable()
                    {
                        if (_health != null)
                        {
                            _health.Changed += Show;
                        }
                    }

                    void OnDisable()
                    {
                        if (_health != null)
                        {
                            _health.Changed -= Show;
                        }
                    }

                    private void Show()
                    {
                        if (_health != null)
                        {
                            Debug.Log($"{name}: {_health.Current}/{_health.Max}");
                        }
                    }
                }

                public class Healer : MonoBehaviour
                {
                    public Health? Patient { get; set; }

                    void Start()
                    {
                        if (Patient == null)
                        {
                            return;
                        }

                        Debug.Log($"{name} lays hands on {Patient.name}.");
                        Patient.Heal(10);
                        Patient.Heal(10);
                    }
                }
                """,
                """
                This prints:

                ```text
                Brother Ansel lays hands on Ayla.
                Ayla: 22/30
                Ayla: 30/30
                ```

                The healer tells Ayla's Health to heal: a method call, to a script it was handed. The health bar, on the same game object, hears every change through the Changed event, without the healer or the Health knowing it's there. Math.Min keeps the second heal from going past 30.

                **Try this:** switch the health bar off with `enabled = false` straight after adding it, in the set-up. The healing still happens, but nobody shows it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Gong gong = new GameObject("Gong").AddComponent<Gong>();
                Monk monk = new GameObject("Monk").AddComponent<Monk>();
                monk.Listens = gong;
                Application.Run();

                public class Gong : MonoBehaviour
                {
                    public event Action? Struck;

                    void Start()
                    {
                        Struck?.Invoke();
                    }
                }

                public class Monk : MonoBehaviour
                {
                    public Gong? Listens { get; set; }

                    void OnEnable()
                    {
                        if (Listens != null)
                        {
                            Listens.Struck += Pray;
                        }
                    }

                    private void Pray()
                    {
                        Debug.Log("The monk kneels to pray.");
                    }
                }
                """,
                "What does this print?",
                ["Nothing: the monk's OnEnable ran inside AddComponent, before the set-up handed him the gong", "The monk kneels to pray.", "The monk kneels to pray. twice", "It doesn't compile"],
                0,
                "AddComponent runs Awake and OnEnable before it returns. Listens was still null then, so the monk never subscribed."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject ayla = new GameObject("Ayla");
                GameObject pack = new GameObject("Pack");
                pack.transform.SetParent(ayla.transform);
                GameObject flask = new GameObject("Flask");
                flask.transform.SetParent(pack.transform);
                flask.AddComponent<Water>();
                ayla.AddComponent<Traveller>();
                Application.Run();

                public class Water : MonoBehaviour
                {
                }

                public class Traveller : MonoBehaviour
                {
                    void Start()
                    {
                        Water? water = GetComponentInChildren<Water>();
                        Debug.Log(water == null ? "No water." : $"Water in the {water.name}.");
                    }
                }
                """,
                "What does this print?",
                ["Water in the Flask.", "No water.", "Water in the Pack.", "Water in the Ayla."],
                0,
                "GetComponentInChildren looks on the game object and everything under it, children's children included, and the flask is inside the pack inside Ayla."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Push the door",
                Prompt = """
                    The hero is handed the door but only pushes it. Make her Start tell the door to open, between the two lines it logs:

                    ```text
                    Ayla pushes the Oak Door.
                    The Oak Door swings open.
                    Open now? True
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Door door = new GameObject("Oak Door").AddComponent<Door>();
                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Facing = door;
                    Application.Run();

                    public class Door : MonoBehaviour
                    {
                        public bool IsOpen { get; private set; }

                        public void Open()
                        {
                            IsOpen = true;
                            Debug.Log($"The {name} swings open.");
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Door? Facing { get; set; }

                        void Start()
                        {
                            if (Facing == null)
                            {
                                return;
                            }

                            Debug.Log($"{name} pushes the {Facing.name}.");
                            Debug.Log($"Open now? {Facing.IsOpen}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla pushes the Oak Door.\nThe Oak Door swings open.\nOpen now? True",
                MustContain = ["Facing.Open();"],
                Hint = "One line: call the door's public method through the reference the hero holds.",
                Solution = """
                    using Sharpen.Engine;

                    Door door = new GameObject("Oak Door").AddComponent<Door>();
                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Facing = door;
                    Application.Run();

                    public class Door : MonoBehaviour
                    {
                        public bool IsOpen { get; private set; }

                        public void Open()
                        {
                            IsOpen = true;
                            Debug.Log($"The {name} swings open.");
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Door? Facing { get; set; }

                        void Start()
                        {
                            if (Facing == null)
                            {
                                return;
                            }

                            Debug.Log($"{name} pushes the {Facing.name}.");
                            Facing.Open();
                            Debug.Log($"Open now? {Facing.IsOpen}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Paying the merchant",
                Prompt = """
                    Write a `Purse` script, with an int property `Gold` (private set, starting at 12) and a method `public bool Pay(int amount)` that takes the gold and gives back true if there's enough, or gives back false. Put it on `Ayla`. A `Merchant` script on a game object called `Merchant` is handed Ayla's Purse through a property `Customer`. Its Start sells a lantern for 8 and then a tent for 6, logging each sale or refusal, and Ayla's gold after the sale:

                    ```text
                    Ayla buys the lantern. 4 gold left.
                    Ayla can't afford the tent.
                    ```
                    """,
                ExpectedOutput = "Ayla buys the lantern. 4 gold left.\nAyla can't afford the tent.",
                MustContain = ["class Purse : MonoBehaviour", "public bool Pay(int amount)", "class Merchant : MonoBehaviour", ".Pay(", ".Gold}"],
                MustNotContain = ["4 gold left", "afford the tent"],
                Hint = "Give Merchant a private method `Sell(string item, int price)` that calls `Customer.Pay(price)` and logs one line or the other, using `Customer.name` and `Customer.Gold`.",
                Solution = """
                    using Sharpen.Engine;

                    Purse purse = new GameObject("Ayla").AddComponent<Purse>();
                    Merchant merchant = new GameObject("Merchant").AddComponent<Merchant>();
                    merchant.Customer = purse;
                    Application.Run();

                    public class Purse : MonoBehaviour
                    {
                        public int Gold { get; private set; } = 12;

                        public bool Pay(int amount)
                        {
                            if (amount > Gold)
                            {
                                return false;
                            }

                            Gold -= amount;
                            return true;
                        }
                    }

                    public class Merchant : MonoBehaviour
                    {
                        public Purse? Customer { get; set; }

                        void Start()
                        {
                            Sell("lantern", 8);
                            Sell("tent", 6);
                        }

                        private void Sell(string item, int price)
                        {
                            if (Customer == null)
                            {
                                return;
                            }

                            if (Customer.Pay(price))
                            {
                                Debug.Log($"{Customer.name} buys the {item}. {Customer.Gold} gold left.");
                            }
                            else
                            {
                                Debug.Log($"{Customer.name} can't afford the {item}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.10.e3",
                Tier = ExerciseTier.Core,
                Title = "A drink from the waterskin",
                Prompt = """
                    Write a program where a game object `Ayla` has a child called `Waterskin`. The child has a `Waterskin` script with an int property `Sips` (starting at 3) and a method `public void Drink()` that takes a sip and logs how many are left. Ayla has a `Traveller` script that finds the Waterskin in its Awake with GetComponentInChildren, and drinks twice in its Start:

                    ```text
                    Ayla drinks. Sips left: 2.
                    Ayla drinks. Sips left: 1.
                    ```

                    The waterskin doesn't know who's drinking, so Drink takes the drinker's name as a parameter.
                    """,
                ExpectedOutput = "Ayla drinks. Sips left: 2.\nAyla drinks. Sips left: 1.",
                MustContain = ["GetComponentInChildren<Waterskin>()", "void Awake()", "public void Drink(string drinker)", "SetParent("],
                MustNotContain = ["Sips left: 2", "Sips left: 1"],
                Hint = "Make the child and set its parent before adding the Traveller, so its Awake finds the waterskin. In Start, check the field isn't null and call `Drink(name)` twice.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    GameObject skin = new GameObject("Waterskin");
                    skin.transform.SetParent(ayla.transform);
                    skin.AddComponent<Waterskin>();
                    ayla.AddComponent<Traveller>();
                    Application.Run();

                    public class Waterskin : MonoBehaviour
                    {
                        public int Sips { get; private set; } = 3;

                        public void Drink(string drinker)
                        {
                            Sips--;
                            Debug.Log($"{drinker} drinks. Sips left: {Sips}.");
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        private Waterskin? _water;

                        void Awake()
                        {
                            _water = GetComponentInChildren<Waterskin>();
                        }

                        void Start()
                        {
                            if (_water == null)
                            {
                                return;
                            }

                            _water.Drink(name);
                            _water.Drink(name);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.10.e4",
                Tier = ExerciseTier.Core,
                Title = "The lever and the gate",
                Prompt = """
                    Write a program with a game object `Gatehouse` whose child, `Lever`, has a `Lever` script with an event `Pulled` (an Action) and a method `public void Pull(string by)` that logs who pulls it and raises the event. The Gatehouse has a `Gate` script that finds the Lever in Awake with GetComponentInChildren, subscribes in OnEnable, unsubscribes in OnDisable, and logs `The gate rises.` when it hears. A `Guard` on a game object called `Brom`, handed the Lever through a property, pulls it in Start:

                    ```text
                    Brom pulls the lever.
                    The gate rises.
                    ```
                    """,
                ExpectedOutput = "Brom pulls the lever.\nThe gate rises.",
                MustContain = ["public event Action? Pulled;", "GetComponentInChildren<Lever>()", "void OnEnable()", "void OnDisable()", ".Pulled += ", ".Pulled -= ", ".Pull(name)"],
                MustNotContain = ["Brom pulls"],
                Hint = "The same shape as the innkeeper and the doorbell, with no detail passed to the listener: `Pulled?.Invoke();`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject gatehouse = new GameObject("Gatehouse");
                    GameObject leverObject = new GameObject("Lever");
                    leverObject.transform.SetParent(gatehouse.transform);
                    Lever lever = leverObject.AddComponent<Lever>();
                    gatehouse.AddComponent<Gate>();
                    Guard brom = new GameObject("Brom").AddComponent<Guard>();
                    brom.Pulls = lever;
                    Application.Run();

                    public class Lever : MonoBehaviour
                    {
                        public event Action? Pulled;

                        public void Pull(string by)
                        {
                            Debug.Log($"{by} pulls the lever.");
                            Pulled?.Invoke();
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        private Lever? _lever;

                        void Awake()
                        {
                            _lever = GetComponentInChildren<Lever>();
                        }

                        void OnEnable()
                        {
                            if (_lever != null)
                            {
                                _lever.Pulled += Rise;
                            }
                        }

                        void OnDisable()
                        {
                            if (_lever != null)
                            {
                                _lever.Pulled -= Rise;
                            }
                        }

                        private void Rise()
                        {
                            Debug.Log("The gate rises.");
                        }
                    }

                    public class Guard : MonoBehaviour
                    {
                        public Lever? Pulls { get; set; }

                        void Start()
                        {
                            if (Pulls != null)
                            {
                                Pulls.Pull(name);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the doorbell",
                Prompt = """
                    Without looking back, write the inn: a game object `Inn` with a child `Front Door`, which has a `DoorBell` script whose `Ring(string visitor)` logs the ring and raises an `Action<string>` event `Rang`. The Inn's `Innkeeper` script finds the bell in Awake, subscribes in OnEnable and unsubscribes in OnDisable, and answers with the visitor's name. A `Visitor` on a game object called `Cora`, handed the bell, rings it in Start:

                    ```text
                    Cora rings the bell at the Front Door.
                    The innkeeper opens the door to Cora.
                    ```
                    """,
                ExpectedOutput = "Cora rings the bell at the Front Door.\nThe innkeeper opens the door to Cora.",
                MustContain = ["public event Action<string>? Rang;", "GetComponentInChildren<DoorBell>()", "void OnEnable()", "void OnDisable()", ".Ring(name)"],
                MustNotContain = ["Cora rings", "to Cora"],
                Hint = "Build the door as the inn's child before adding the Innkeeper. The ring line uses the visitor's name and the bell's own `{name}`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject inn = new GameObject("Inn");
                    GameObject frontDoor = new GameObject("Front Door");
                    frontDoor.transform.SetParent(inn.transform);
                    DoorBell bell = frontDoor.AddComponent<DoorBell>();
                    inn.AddComponent<Innkeeper>();
                    Visitor cora = new GameObject("Cora").AddComponent<Visitor>();
                    cora.Bell = bell;
                    Application.Run();

                    public class DoorBell : MonoBehaviour
                    {
                        public event Action<string>? Rang;

                        public void Ring(string visitor)
                        {
                            Debug.Log($"{visitor} rings the bell at the {name}.");
                            Rang?.Invoke(visitor);
                        }
                    }

                    public class Innkeeper : MonoBehaviour
                    {
                        private DoorBell? _bell;

                        void Awake()
                        {
                            _bell = GetComponentInChildren<DoorBell>();
                        }

                        void OnEnable()
                        {
                            if (_bell != null)
                            {
                                _bell.Rang += Answer;
                            }
                        }

                        void OnDisable()
                        {
                            if (_bell != null)
                            {
                                _bell.Rang -= Answer;
                            }
                        }

                        private void Answer(string visitor)
                        {
                            Debug.Log($"The innkeeper opens the door to {visitor}.");
                        }
                    }

                    public class Visitor : MonoBehaviour
                    {
                        public DoorBell? Bell { get; set; }

                        void Start()
                        {
                            if (Bell != null)
                            {
                                Bell.Ring(name);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A link that came too late",
                Prompt = """
                    The kennel's hound is handed its bell by the set-up, and subscribes in OnEnable. But OnEnable runs inside AddComponent, before the set-up line, so the hound never hears the bell. The bell is the kennel's child, so let the Hound find it itself: in Awake, with GetComponentInChildren. Then delete the property and the set-up line that sets it:

                    ```text
                    The supper bell rings.
                    The hound bounds over, tail wagging.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject kennel = new GameObject("Kennel");
                    GameObject bellObject = new GameObject("Supper Bell");
                    bellObject.transform.SetParent(kennel.transform);
                    SupperBell bell = bellObject.AddComponent<SupperBell>();
                    Hound hound = kennel.AddComponent<Hound>();
                    hound.Bell = bell;
                    Application.Run();

                    public class SupperBell : MonoBehaviour
                    {
                        public event Action? Rang;

                        void Start()
                        {
                            Debug.Log("The supper bell rings.");
                            Rang?.Invoke();
                        }
                    }

                    public class Hound : MonoBehaviour
                    {
                        public SupperBell? Bell { get; set; }

                        void OnEnable()
                        {
                            if (Bell != null)
                            {
                                Bell.Rang += Come;
                            }
                        }

                        void OnDisable()
                        {
                            if (Bell != null)
                            {
                                Bell.Rang -= Come;
                            }
                        }

                        private void Come()
                        {
                            Debug.Log("The hound bounds over, tail wagging.");
                        }
                    }
                    """,
                ExpectedOutput = "The supper bell rings.\nThe hound bounds over, tail wagging.",
                MustContain = ["void Awake()", "GetComponentInChildren<SupperBell>()"],
                MustNotContain = ["hound.Bell = bell;", "public SupperBell? Bell"],
                Hint = "Make Bell a private field, `private SupperBell? _bell;`, set in Awake. The set-up just adds the Hound, and needn't keep the bell in a variable.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject kennel = new GameObject("Kennel");
                    GameObject bellObject = new GameObject("Supper Bell");
                    bellObject.transform.SetParent(kennel.transform);
                    bellObject.AddComponent<SupperBell>();
                    kennel.AddComponent<Hound>();
                    Application.Run();

                    public class SupperBell : MonoBehaviour
                    {
                        public event Action? Rang;

                        void Start()
                        {
                            Debug.Log("The supper bell rings.");
                            Rang?.Invoke();
                        }
                    }

                    public class Hound : MonoBehaviour
                    {
                        private SupperBell? _bell;

                        void Awake()
                        {
                            _bell = GetComponentInChildren<SupperBell>();
                        }

                        void OnEnable()
                        {
                            if (_bell != null)
                            {
                                _bell.Rang += Come;
                            }
                        }

                        void OnDisable()
                        {
                            if (_bell != null)
                            {
                                _bell.Rang -= Come;
                            }
                        }

                        private void Come()
                        {
                            Debug.Log("The hound bounds over, tail wagging.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The health bar hears the trap",
                Prompt = """
                    Write a `Health` script with `Current` (starting at 10, private set), `Max` (10), events `Changed` and `Died` (both Actions), and a method `public void TakeDamage(int damage)` that takes the damage off (never below 0, with Math.Max), raises Changed, and raises Died if Current has reached 0. A `HealthBar` on the same game object gets the Health in Awake, subscribes to both events in OnEnable and unsubscribes in OnDisable; it logs the health when it changes, and that Ayla has fallen when she dies. A `Trap` on another game object, handed the Health, hits for 4 three times in its Start:

                    ```text
                    Ayla: 6/10
                    Ayla: 2/10
                    Ayla: 0/10
                    Ayla has fallen.
                    ```
                    """,
                ExpectedOutput = "Ayla: 6/10\nAyla: 2/10\nAyla: 0/10\nAyla has fallen.",
                MustContain = ["public event Action? Changed;", "public event Action? Died;", "Math.Max(", "GetComponent<Health>()", "void OnEnable()", "void OnDisable()", ".TakeDamage(4)"],
                MustNotContain = ["6/10", "Ayla:", "Ayla has"],
                Hint = "In TakeDamage, raise Changed every time, then `if (Current == 0) { Died?.Invoke(); }`. HealthBar has two private methods, Show and Fall, each subscribed to one event.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    Health health = ayla.AddComponent<Health>();
                    ayla.AddComponent<HealthBar>();
                    Trap trap = new GameObject("Spike Trap").AddComponent<Trap>();
                    trap.Victim = health;
                    Application.Run();

                    public class Health : MonoBehaviour
                    {
                        public int Current { get; private set; } = 10;

                        public int Max { get; } = 10;

                        public event Action? Changed;

                        public event Action? Died;

                        public void TakeDamage(int damage)
                        {
                            Current = Math.Max(0, Current - damage);
                            Changed?.Invoke();
                            if (Current == 0)
                            {
                                Died?.Invoke();
                            }
                        }
                    }

                    public class HealthBar : MonoBehaviour
                    {
                        private Health? _health;

                        void Awake()
                        {
                            _health = GetComponent<Health>();
                        }

                        void OnEnable()
                        {
                            if (_health != null)
                            {
                                _health.Changed += Show;
                                _health.Died += Fall;
                            }
                        }

                        void OnDisable()
                        {
                            if (_health != null)
                            {
                                _health.Changed -= Show;
                                _health.Died -= Fall;
                            }
                        }

                        private void Show()
                        {
                            if (_health != null)
                            {
                                Debug.Log($"{name}: {_health.Current}/{_health.Max}");
                            }
                        }

                        private void Fall()
                        {
                            Debug.Log($"{name} has fallen.");
                        }
                    }

                    public class Trap : MonoBehaviour
                    {
                        public Health? Victim { get; set; }

                        void Start()
                        {
                            if (Victim == null)
                            {
                                return;
                            }

                            Victim.TakeDamage(4);
                            Victim.TakeDamage(4);
                            Victim.TakeDamage(4);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The duel",
                Prompt = """
                    Write a duel. A `Weapon` script holds `Damage` and an `Armour` script holds `Block`. A `Duelist` script finds its Weapon and Armour in Awake with GetComponentInChildren, starts with 20 Health (private set), and has `public void Strike(Duelist foe)`, which hits the foe for its weapon's damage, and `public void TakeHit(int damage)`, which takes off the damage less its armour's block (never below 0, nor health below 0) and raises an event `Fell` (an `Action<Duelist>`, passing itself) when Health reaches 0.

                    Write a method in the set-up, `Duelist Arm(string who, string weapon, int damage, string armour, int block)`, that makes the duelist's game object, a child with a Weapon and a child with an Armour, then adds the Duelist last. Arm `Ayla` with a Sword (7) and a Shield (3), and `Brom` with an Axe (5) and Mail (1).

                    A `Referee`, handed both through properties `Left` and `Right`, subscribes to both Fell events in Start (that's when it has them) and unsubscribes in OnDestroy. Each Update is a round: Left strikes Right, then Right strikes back if still standing, then the round's health is logged, unless someone fell. When it hears a duelist fall, it names the winner and quits:

                    ```text
                    Round 1: Ayla 18, Brom 14
                    Round 2: Ayla 16, Brom 8
                    Round 3: Ayla 14, Brom 2
                    Brom falls! Ayla wins the duel.
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla 18, Brom 14\nRound 2: Ayla 16, Brom 8\nRound 3: Ayla 14, Brom 2\nBrom falls! Ayla wins the duel.",
                MustContain = ["GetComponentInChildren<Weapon>()", "GetComponentInChildren<Armour>()", "public event Action<Duelist>? Fell;", "public void Strike(Duelist foe)", "public void TakeHit(int damage)", "Duelist Arm(", ".Fell += ", ".Fell -= ", "void OnDestroy()"],
                MustNotContain = ["Round 1:", "Ayla wins", "Brom falls"],
                Hint = "In the Referee, keep a bool `_over`, set by the method that hears Fell; Update returns early once it's set, and skips the round line in the round someone falls. The winner is `fallen == Left ? Right : Left`.",
                Solution = """
                    using Sharpen.Engine;

                    Duelist ayla = Arm("Ayla", "Sword", 7, "Shield", 3);
                    Duelist brom = Arm("Brom", "Axe", 5, "Mail", 1);
                    Referee referee = new GameObject("Referee").AddComponent<Referee>();
                    referee.Left = ayla;
                    referee.Right = brom;
                    Application.Run();

                    Duelist Arm(string who, string weapon, int damage, string armour, int block)
                    {
                        GameObject duelist = new GameObject(who);
                        GameObject weaponObject = new GameObject(weapon);
                        weaponObject.transform.SetParent(duelist.transform);
                        weaponObject.AddComponent<Weapon>().Damage = damage;
                        GameObject armourObject = new GameObject(armour);
                        armourObject.transform.SetParent(duelist.transform);
                        armourObject.AddComponent<Armour>().Block = block;
                        return duelist.AddComponent<Duelist>();
                    }

                    public class Weapon : MonoBehaviour
                    {
                        public int Damage { get; set; }
                    }

                    public class Armour : MonoBehaviour
                    {
                        public int Block { get; set; }
                    }

                    public class Duelist : MonoBehaviour
                    {
                        private Weapon? _weapon;
                        private Armour? _armour;

                        public int Health { get; private set; } = 20;

                        public event Action<Duelist>? Fell;

                        void Awake()
                        {
                            _weapon = GetComponentInChildren<Weapon>();
                            _armour = GetComponentInChildren<Armour>();
                        }

                        public void Strike(Duelist foe)
                        {
                            int damage = _weapon == null ? 1 : _weapon.Damage;
                            foe.TakeHit(damage);
                        }

                        public void TakeHit(int damage)
                        {
                            int block = _armour == null ? 0 : _armour.Block;
                            Health = Math.Max(0, Health - Math.Max(0, damage - block));
                            if (Health == 0)
                            {
                                Fell?.Invoke(this);
                            }
                        }
                    }

                    public class Referee : MonoBehaviour
                    {
                        private bool _over;

                        public Duelist? Left { get; set; }

                        public Duelist? Right { get; set; }

                        void Start()
                        {
                            if (Left != null && Right != null)
                            {
                                Left.Fell += OnFell;
                                Right.Fell += OnFell;
                            }
                        }

                        void Update()
                        {
                            if (_over || Left == null || Right == null)
                            {
                                return;
                            }

                            Left.Strike(Right);
                            if (Right.Health > 0)
                            {
                                Right.Strike(Left);
                            }

                            if (!_over)
                            {
                                Debug.Log($"Round {Time.frameCount}: {Left.name} {Left.Health}, {Right.name} {Right.Health}");
                            }
                        }

                        void OnDestroy()
                        {
                            if (Left != null)
                            {
                                Left.Fell -= OnFell;
                            }

                            if (Right != null)
                            {
                                Right.Fell -= OnFell;
                            }
                        }

                        private void OnFell(Duelist fallen)
                        {
                            _over = true;
                            Duelist? winner = fallen == Left ? Right : Left;
                            if (winner != null)
                            {
                                Debug.Log($"{fallen.name} falls! {winner.name} wins the duel.");
                            }

                            Application.Quit();
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.4.10.pc1",
                Title = "The innkeeper hears the bell",
                Steps = """
                    1. Open Practice. Make MonoBehaviour Scripts called DoorBell and Innkeeper with the code below. The bell rings on its own every 3 seconds, as if someone were at the door. DoorBell needs `using System;` for Action.
                    2. Choose GameObject > Create Empty and name it Inn. Make a second empty game object called Front Door, and drag it onto Inn in the Hierarchy, so it's Inn's child.
                    3. Add DoorBell to Front Door, and Innkeeper to Inn. Save the scene.
                    4. Press Play and watch two rings. Then untick Innkeeper (Script)'s checkbox on Inn, watch a ring, tick it again, and watch one more. Then stop.

                    ```
                    using System;
                    using UnityEngine;

                    public class DoorBell : MonoBehaviour
                    {
                        private float _nextRing = 3f;

                        public event Action<string> Rang;

                        void Update()
                        {
                            if (Time.time >= _nextRing)
                            {
                                _nextRing += 3f;
                                Debug.Log($"Someone rings the bell at the {name}.");
                                Rang?.Invoke("a traveller");
                            }
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Innkeeper : MonoBehaviour
                    {
                        private DoorBell _bell;

                        void Awake()
                        {
                            _bell = GetComponentInChildren<DoorBell>();
                        }

                        void OnEnable()
                        {
                            if (_bell != null)
                            {
                                _bell.Rang += Answer;
                            }
                        }

                        void OnDisable()
                        {
                            if (_bell != null)
                            {
                                _bell.Rang -= Answer;
                            }
                        }

                        private void Answer(string visitor)
                        {
                            Debug.Log($"The innkeeper opens the door to {visitor}.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Every 3 seconds, `Someone rings the bell at the Front Door.`, followed by `The innkeeper opens the door to a traveller.` While the Innkeeper is unticked, the bell rings with no answer; ticked again, he answers, once per ring.
                    """,
                Troubleshooting = """
                    - The bell rings but nobody answers, ever: Front Door isn't Inn's child, so GetComponentInChildren found nothing. In the Hierarchy, Front Door should be indented under Inn.
                    - `The type or namespace name 'Action' could not be found`: DoorBell.cs is missing `using System;`.
                    - He answers twice per ring after you tick him again: OnDisable is missing or misspelt, so he subscribed a second time.
                    """,
            },
            new PcTask
            {
                Id = "5.4.10.pc2",
                Title = "Telling one way, hearing the other",
                Steps = """
                    1. Make three MonoBehaviour Scripts, Health, HealthBar and Potion, with the code below. Health needs `using System;` for Action.
                    2. Make an empty game object called Ayla, and add Health, then HealthBar, then Potion. Save the scene.
                    3. Press Play, read the Console window, and stop.

                    ```
                    using System;
                    using UnityEngine;

                    public class Health : MonoBehaviour
                    {
                        public int Current { get; private set; } = 12;

                        public int Max { get; } = 30;

                        public event Action Changed;

                        public void Heal(int amount)
                        {
                            Current = Math.Min(Max, Current + amount);
                            Changed?.Invoke();
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class HealthBar : MonoBehaviour
                    {
                        private Health _health;

                        void Awake()
                        {
                            _health = GetComponent<Health>();
                        }

                        void OnEnable()
                        {
                            if (_health != null)
                            {
                                _health.Changed += Show;
                            }
                        }

                        void OnDisable()
                        {
                            if (_health != null)
                            {
                                _health.Changed -= Show;
                            }
                        }

                        private void Show()
                        {
                            Debug.Log($"{name}: {_health.Current}/{_health.Max}");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Potion : MonoBehaviour
                    {
                        void Start()
                        {
                            Health health = GetComponent<Health>();
                            if (health == null)
                            {
                                return;
                            }

                            Debug.Log($"{name} drinks a healing potion.");
                            health.Heal(10);
                            health.Heal(10);
                        }
                    }
                    ```
                    """,
                Expected = """
                    `Ayla drinks a healing potion.`, then `Ayla: 22/30` and `Ayla: 30/30`. The potion tells the Health to heal; the health bar hears each change, though neither the potion nor the Health knows it's there.
                    """,
                Troubleshooting = """
                    - `Math` can't be found in Health: it's in System, so `using System;` covers it. Check it's at the top.
                    - Only the potion's line appears: HealthBar isn't on Ayla, or OnEnable is misspelt.
                    - A NullReferenceException in Show: HealthBar's Awake is misspelt, so `_health` was never set.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.10.d1",
                Prompt = """
                    The tower's watchman gets his horn in Start, but subscribes to it in OnEnable, which runs before Start. So he never hears it, and there's no error. Fix it so it logs:

                    ```text
                    The horn sounds from the wall.
                    The watchman lights the beacon.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject tower = new GameObject("Tower");
                    tower.AddComponent<Horn>();
                    tower.AddComponent<Watchman>();
                    Application.Run();

                    public class Horn : MonoBehaviour
                    {
                        public event Action? Sounded;

                        void Update()
                        {
                            Debug.Log("The horn sounds from the wall.");
                            Sounded?.Invoke();
                            Application.Quit();
                        }
                    }

                    public class Watchman : MonoBehaviour
                    {
                        private Horn? _horn;

                        void Start()
                        {
                            _horn = GetComponent<Horn>();
                        }

                        void OnEnable()
                        {
                            if (_horn != null)
                            {
                                _horn.Sounded += LightBeacon;
                            }
                        }

                        void OnDisable()
                        {
                            if (_horn != null)
                            {
                                _horn.Sounded -= LightBeacon;
                            }
                        }

                        private void LightBeacon()
                        {
                            Debug.Log("The watchman lights the beacon.");
                        }
                    }
                    """,
                ExpectedOutput = "The horn sounds from the wall.\nThe watchman lights the beacon.",
                Hint = "OnEnable needs the horn already. Which message runs before OnEnable, and is meant for getting your own components?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject tower = new GameObject("Tower");
                    tower.AddComponent<Horn>();
                    tower.AddComponent<Watchman>();
                    Application.Run();

                    public class Horn : MonoBehaviour
                    {
                        public event Action? Sounded;

                        void Update()
                        {
                            Debug.Log("The horn sounds from the wall.");
                            Sounded?.Invoke();
                            Application.Quit();
                        }
                    }

                    public class Watchman : MonoBehaviour
                    {
                        private Horn? _horn;

                        void Awake()
                        {
                            _horn = GetComponent<Horn>();
                        }

                        void OnEnable()
                        {
                            if (_horn != null)
                            {
                                _horn.Sounded += LightBeacon;
                            }
                        }

                        void OnDisable()
                        {
                            if (_horn != null)
                            {
                                _horn.Sounded -= LightBeacon;
                            }
                        }

                        private void LightBeacon()
                        {
                            Debug.Log("The watchman lights the beacon.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.4.10.d2",
                Prompt = """
                    This won't build: **CS0122**, 'Chest.Unlock()' is inaccessible due to its protection level. Fix it so it logs:

                    ```text
                    Ayla turns the key.
                    The chest's lid creaks open.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Chest chest = new GameObject("Chest").AddComponent<Chest>();
                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Target = chest;
                    Application.Run();

                    public class Chest : MonoBehaviour
                    {
                        void Unlock()
                        {
                            Debug.Log("The chest's lid creaks open.");
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Chest? Target { get; set; }

                        void Start()
                        {
                            if (Target != null)
                            {
                                Debug.Log($"{name} turns the key.");
                                Target.Unlock();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla turns the key.\nThe chest's lid creaks open.",
                Hint = "A method with no access modifier is private. Another script can only call it if it's public.",
                Solution = """
                    using Sharpen.Engine;

                    Chest chest = new GameObject("Chest").AddComponent<Chest>();
                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Target = chest;
                    Application.Run();

                    public class Chest : MonoBehaviour
                    {
                        public void Unlock()
                        {
                            Debug.Log("The chest's lid creaks open.");
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Chest? Target { get; set; }

                        void Start()
                        {
                            if (Target != null)
                            {
                                Debug.Log($"{name} turns the key.");
                                Target.Unlock();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which is NOT a usual way for a script to get a reference to another?",
                null,
                ["new on the other script's class", "GetComponent on its own game object", "GetComponentInChildren", "Being handed it through a property"],
                0,
                "Scripts are made by Unity, never with new (lesson 5.4.8). You find them or are handed them."),
            new QuizQuestion(
                "The set-up hands a script a reference on the line after AddComponent. Where can the script first use it?",
                null,
                ["In Start", "In Awake", "In OnEnable", "In a field initializer"],
                0,
                "AddComponent has already run Awake and OnEnable by the time the next line runs. Start comes later."),
            new QuizQuestion(
                "A hero opens a particular door. A doorbell rings for whoever's listening. Which should be a method call, and which an event?",
                null,
                ["Opening the door is a method call; the ring is an event", "Both are events", "Both are method calls", "Opening the door is an event; the ring is a method call"],
                0,
                "The hero knows which door to tell. The bell doesn't know, or need to know, who hears it."),
            new QuizQuestion(
                "Where does GetComponentInChildren<T>() look?",
                null,
                ["On the game object itself, then its children, and their children, skipping inactive ones", "Only on the children, not the game object itself", "On the parent", "On every game object in the scene"],
                0,
                "It gives back the first T it finds, or null."),
            new QuizQuestion(
                "Why does a listener that subscribes in OnEnable get its reference in Awake?",
                null,
                ["Awake runs before OnEnable, so the reference is ready when OnEnable subscribes", "Awake runs every frame", "OnEnable can't call GetComponent", "Start runs before Awake"],
                0,
                "Get it in Awake, subscribe in OnEnable, unsubscribe in OnDisable."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.10.c1", "How does a script get a reference to another?", "GetComponent or GetComponentInChildren, usually in Awake, or by being handed it through a property (and later, the Inspector)."),
            new RecapCard("5.4.10.c2", "When to call a method, and when to use an event?", "Call a public method to tell a script you know to do something. Raise an event for news, so anyone can hear without the publisher knowing who."),
            new RecapCard("5.4.10.c3", "Where do you subscribe to a reference you were handed?", "In Start, once you have it, unsubscribing in OnDestroy. A reference got in Awake can be subscribed in OnEnable and unsubscribed in OnDisable."),
            new RecapCard("5.4.10.c4", "What does GetComponentInChildren<T>() give back?", "The first T on the game object or anything under it, on an active game object, or null if there's none."),
        ],
    };

    private static LessonContent ProjectTheTorchThatBurnsDown() => new()
    {
        LessonId = "5.4.11",
        Concept = """
            **What you'll build:** Ayla in the Old Mine, carrying a torch that burns down as the seconds pass. The torch reports its light every second, warns when it's burning low, gutters out and is destroyed. Ayla's lantern hears all of it through the torch's events: she reaches for it when the torch runs low, lights it when the torch goes out, and walks out by its light. It uses the whole unit: Awake, OnEnable and OnDisable, Start, Update with Time.time and Time.deltaTime, Destroy and OnDestroy, a fake null, GetComponentInChildren and C# events between scripts.

            **A sample run:**

            ```text
            The torch flares into life: 2.75 seconds of light.
            1.0s: 1.7 seconds of light left.
            1.7s: the torch is burning low.
            Ayla reaches for her lantern.
            2.0s: 0.7 seconds of light left.
            2.7s: the torch gutters out.
            Ayla lights her lantern.
            The burnt-out torch falls to the floor.
            4.0s: by lantern light, Ayla finds the way out.
            ```

            A real torch burns for an hour; this one burns for under three seconds of game time, so the run stays short. The numbers would be the same at any frame rate.

            **The plan:**

            1. The scene: Ayla, with a torch as her child, and a Torch script that says how long it will burn.
            2. Burning down with Time.deltaTime, and going out.
            3. A report every second, timed with Time.time.
            4. A warning, once, when the light runs low.
            5. Destroyed when it goes out, with last words in OnDestroy.
            6. Events for the news: BurningLow and WentOut.
            7. Ayla's Lantern: finds the torch in Awake, listens from OnEnable to OnDisable.
            8. The lantern lit: it lets go of the torch, and walks Ayla out.

            Each step is an exercise, and each starts from your code for the step before, with the comment `// Emberfall: the torch that burns down` at the top. Then the PC tasks build the same torch and lantern in Emberfall's Unity project, play them, and commit them to Git.
            """,
        UnderTheHood = """
            **One step at a time, checked each time.** Each step adds one thing and changes the output in a way you can predict before you run it. When a step's output is wrong, the mistake is in the few lines you just wrote. That's why the torch quits the game in step 2 and only learns to destroy itself in step 5: each piece is seen working before the next leans on it.

            **Time, not frames.** Every number in the run comes from Time.time and Time.deltaTime, so it's frame-rate independent. Try it once the project's done: add `Application.targetFrameRate = 10;` at the top of the set-up. Every update now stands for a tenth of a second, three times as long, and the torch goes out on frame 28 instead of 83, but at the same 2.7 seconds.

            **Who knows whom.** The torch knows nothing about lanterns: it announces its news with events. The lantern knows about the torch, finds it itself in Awake, and listens while it's switched on. You could give Ayla a second listener, a shadow that grows when the light fades, without changing the torch at all.

            **Letting go.** When the torch goes out, the lantern unsubscribes and forgets it. That isn't strictly needed here, as the torch is about to be destroyed, but it's the habit that keeps a game safe: once something's gone, stop holding it, so nothing ever uses a fake null by mistake.

            **What comes next.** The torch's rule, so many seconds, so much light, lives in the script for now. Unit 5.10 moves rules like it into a plain C# assembly, and unit 5.11 tests them.
            """,
        Examples =
        [
            new WorkedExample(
                "A candle that warns, then gutters out",
                """
                using Sharpen.Engine;

                new GameObject("Candle").AddComponent<Candle>();
                Application.Run();

                public class Candle : MonoBehaviour
                {
                    private float _wax = 1.25f;
                    private bool _warned;

                    void Update()
                    {
                        _wax -= Time.deltaTime;
                        if (_wax <= 0f)
                        {
                            Debug.Log($"{Time.time:F1}s: the candle gutters out.");
                            Destroy(gameObject);
                        }
                        else if (!_warned && _wax <= 0.5f)
                        {
                            _warned = true;
                            Debug.LogWarning($"{Time.time:F1}s: the candle is guttering.");
                        }
                    }

                    void OnDestroy()
                    {
                        Debug.Log("A thin line of smoke rises.");
                    }
                }
                """,
                """
                This prints:

                ```text
                0.7s: the candle is guttering.
                1.2s: the candle gutters out.
                A thin line of smoke rises.
                ```

                One script, the same shape as the torch's: burn with delta time, warn once (the `_warned` flag stops it warning every frame after), and destroy itself when the wax is gone. Once it's destroyed, nothing is left to run, and the game ends by itself.

                **Try this:** take out `!_warned &&` and the line that sets `_warned`. The warning repeats on every frame from 0.7 seconds until the candle goes out.
                """),
            new WorkedExample(
                "A kettle and a cook",
                """
                using Sharpen.Engine;

                GameObject kitchen = new GameObject("Kitchen");
                GameObject kettleObject = new GameObject("Kettle");
                kettleObject.transform.SetParent(kitchen.transform);
                kettleObject.AddComponent<Kettle>();
                kitchen.AddComponent<Cook>();
                Application.Run();

                public class Kettle : MonoBehaviour
                {
                    private const float BoilsAt = 100f;
                    private const float HeatPerSecond = 40f;
                    private float _heat = 15f;

                    public event Action? Boiled;

                    void Update()
                    {
                        _heat += HeatPerSecond * Time.deltaTime;
                        if (_heat >= BoilsAt)
                        {
                            Debug.Log($"{Time.time:F1}s: the kettle whistles.");
                            Boiled?.Invoke();
                            enabled = false;
                        }
                    }
                }

                public class Cook : MonoBehaviour
                {
                    private Kettle? _kettle;

                    void Awake()
                    {
                        _kettle = GetComponentInChildren<Kettle>();
                    }

                    void OnEnable()
                    {
                        if (_kettle != null)
                        {
                            _kettle.Boiled += PourTea;
                        }
                    }

                    void OnDisable()
                    {
                        if (_kettle != null)
                        {
                            _kettle.Boiled -= PourTea;
                        }
                    }

                    private void PourTea()
                    {
                        Debug.Log("The cook pours the tea.");
                    }
                }
                """,
                """
                This prints:

                ```text
                2.1s: the kettle whistles.
                The cook pours the tea.
                ```

                Two scripts, the same shape as the torch and the lantern: one heats by the second and announces when it's done; the other finds it in its children in Awake, and listens from OnEnable to OnDisable. The kettle switches itself off once it whistles, and with nothing left to run, the game ends.

                **Try this:** change HeatPerSecond to 20. The kettle takes twice as long, and whistles at 4.2s.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject lamp = new GameObject("Lamp");
                lamp.AddComponent<Wick>();
                lamp.AddComponent<Moth>();
                Application.Run();

                public class Wick : MonoBehaviour
                {
                    public event Action? WentOut;

                    void Update()
                    {
                        Debug.Log("The wick burns out.");
                        WentOut?.Invoke();
                        Destroy(gameObject);
                    }

                    void OnDestroy()
                    {
                        Debug.Log("Smoke curls up.");
                    }
                }

                public class Moth : MonoBehaviour
                {
                    private Wick? _wick;

                    void Awake()
                    {
                        _wick = GetComponent<Wick>();
                    }

                    void OnEnable()
                    {
                        if (_wick != null)
                        {
                            _wick.WentOut += FlyAway;
                        }
                    }

                    void OnDisable()
                    {
                        if (_wick != null)
                        {
                            _wick.WentOut -= FlyAway;
                        }
                    }

                    private void FlyAway()
                    {
                        Debug.Log("The moth flutters away.");
                    }
                }
                """,
                "In what order are the three lines logged?",
                ["The wick burns out., The moth flutters away., Smoke curls up.", "The wick burns out., Smoke curls up., The moth flutters away.", "Smoke curls up., The wick burns out., The moth flutters away.", "The moth flutters away., The wick burns out., Smoke curls up."],
                0,
                "Raising the event runs the moth's method straight away. Destroy waits for the end of the frame, so OnDestroy comes last."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Application.targetFrameRate = 10;
                new GameObject("Torch").AddComponent<Torch>();
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    private float _secondsLeft = 2.75f;

                    void Update()
                    {
                        _secondsLeft -= Time.deltaTime;
                        if (_secondsLeft <= 0f)
                        {
                            Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                            Application.Quit();
                        }
                    }
                }
                """,
                "At 30 frames a second, this torch goes out at 2.7s. What does it print at 10?",
                ["2.7s: the torch gutters out.", "8.2s: the torch gutters out.", "0.9s: the torch gutters out.", "Nothing: it never goes out"],
                0,
                "It burns by delta time, so it lasts 2.75 seconds at any frame rate. Only the frame it goes out on changes."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.4.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: Ayla and her torch",
                Prompt = """
                    Start from an empty file. Write the comment `// Emberfall: the torch that burns down`, then build the scene: a game object called `Ayla`, and a game object called `Torch` that's her child, holding a `Torch` script. The script has a float property `SecondsLeft`, with a private set, starting at 2.75, and its Start logs it with two decimal places:

                    ```text
                    The torch flares into life: 2.75 seconds of light.
                    ```
                    """,
                ExpectedOutput = "The torch flares into life: 2.75 seconds of light.",
                MustContain = ["// Emberfall: the torch that burns down", "new GameObject(\"Ayla\")", "SetParent(", "AddComponent<Torch>()", "public float SecondsLeft { get; private set; } = 2.75f;", "{SecondsLeft:F2}", "void Start()"],
                MustNotContain = ["2.75 seconds"],
                Hint = "Make Ayla, make the torch's game object, `torchObject.transform.SetParent(ayla.transform);`, add the Torch, and run. Start logs `$\"The torch flares into life: {SecondsLeft:F2} seconds of light.\"`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: burning down",
                Prompt = """
                    Give the Torch an Update that takes Time.deltaTime off SecondsLeft each frame. When it's used up, log the time with one decimal place and that the torch gutters out, and, for now, quit:

                    ```text
                    The torch flares into life: 2.75 seconds of light.
                    2.7s: the torch gutters out.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }
                    }
                    """,
                ExpectedOutput = "The torch flares into life: 2.75 seconds of light.\n2.7s: the torch gutters out.",
                MustContain = ["void Update()", "SecondsLeft -= Time.deltaTime;", "SecondsLeft <= 0f", "{Time.time:F1}", "Application.Quit();"],
                MustNotContain = ["2.7s:"],
                Hint = "The same burning as lesson 5.4.4's torch, with the property in place of a field.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: a report every second",
                Prompt = """
                    Keep the time of the next report in a float field, starting at 1. In Update, once the torch has burned this frame's time, return straight after quitting if it's out; otherwise, if Time.time has reached the next report, log the time and the light left, both with one decimal place, and move the next report a second on:

                    ```text
                    The torch flares into life: 2.75 seconds of light.
                    1.0s: 1.7 seconds of light left.
                    2.0s: 0.7 seconds of light left.
                    2.7s: the torch gutters out.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The torch flares into life: 2.75 seconds of light.\n1.0s: 1.7 seconds of light left.\n2.0s: 0.7 seconds of light left.\n2.7s: the torch gutters out.",
                MustContain = ["private float _nextReport = 1f;", "Time.time >= _nextReport", "_nextReport += 1f;", "{SecondsLeft:F1}"],
                MustNotContain = ["1.7 seconds", "1.0s:"],
                Hint = "Add `return;` after Application.Quit(), then `if (Time.time >= _nextReport) { Debug.Log($\"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.\"); _nextReport += 1f; }`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _nextReport = 1f;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                Application.Quit();
                                return;
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.11.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: burning low",
                Prompt = """
                    Add a const `LowAt` of 1 second, and a bool field `_warned`. After the check for going out, and before the report, warn once with Debug.LogWarning when the light left is at or below LowAt:

                    ```text
                    The torch flares into life: 2.75 seconds of light.
                    1.0s: 1.7 seconds of light left.
                    1.7s: the torch is burning low.
                    2.0s: 0.7 seconds of light left.
                    2.7s: the torch gutters out.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _nextReport = 1f;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                Application.Quit();
                                return;
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The torch flares into life: 2.75 seconds of light.\n1.0s: 1.7 seconds of light left.\n1.7s: the torch is burning low.\n2.0s: 0.7 seconds of light left.\n2.7s: the torch gutters out.",
                MustContain = ["private const float LowAt = 1f;", "private bool _warned;", "!_warned && SecondsLeft <= LowAt", "Debug.LogWarning("],
                MustNotContain = ["1.7s:"],
                Hint = "`if (!_warned && SecondsLeft <= LowAt) { _warned = true; Debug.LogWarning($\"{Time.time:F1}s: the torch is burning low.\"); }`",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                Application.Quit();
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: destroyed when it's out",
                Prompt = """
                    When the torch goes out, destroy its game object instead of quitting, and give the Torch an OnDestroy that logs `The burnt-out torch falls to the floor.`. With nothing left to run once it's gone, the game ends by itself:

                    ```text
                    The torch flares into life: 2.75 seconds of light.
                    1.0s: 1.7 seconds of light left.
                    1.7s: the torch is burning low.
                    2.0s: 0.7 seconds of light left.
                    2.7s: the torch gutters out.
                    The burnt-out torch falls to the floor.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                Application.Quit();
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The torch flares into life: 2.75 seconds of light.\n1.0s: 1.7 seconds of light left.\n1.7s: the torch is burning low.\n2.0s: 0.7 seconds of light left.\n2.7s: the torch gutters out.\nThe burnt-out torch falls to the floor.",
                MustContain = ["Destroy(gameObject);", "void OnDestroy()"],
                MustNotContain = ["Application.Quit"],
                Hint = "Swap `Application.Quit();` for `Destroy(gameObject);`, keeping the return. The torch is destroyed at the end of that frame, so its Update never runs again.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                Destroy(gameObject);
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The burnt-out torch falls to the floor.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: news for whoever listens",
                Prompt = """
                    Give the Torch two events, `BurningLow` and `WentOut`, both Actions. Raise BurningLow straight after the warning, and WentOut straight after the line saying it gutters out, before the Destroy, so listeners hear while the torch is still there. Nobody listens yet, so the output doesn't change:

                    ```text
                    The torch flares into life: 2.75 seconds of light.
                    1.0s: 1.7 seconds of light left.
                    1.7s: the torch is burning low.
                    2.0s: 0.7 seconds of light left.
                    2.7s: the torch gutters out.
                    The burnt-out torch falls to the floor.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                Destroy(gameObject);
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The burnt-out torch falls to the floor.");
                        }
                    }
                    """,
                ExpectedOutput = "The torch flares into life: 2.75 seconds of light.\n1.0s: 1.7 seconds of light left.\n1.7s: the torch is burning low.\n2.0s: 0.7 seconds of light left.\n2.7s: the torch gutters out.\nThe burnt-out torch falls to the floor.",
                MustContain = ["public event Action? BurningLow;", "public event Action? WentOut;", "BurningLow?.Invoke();", "WentOut?.Invoke();"],
                Hint = "Declare the events under SecondsLeft, then add `BurningLow?.Invoke();` after the LogWarning, and `WentOut?.Invoke();` before `Destroy(gameObject);`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        public event Action? BurningLow;

                        public event Action? WentOut;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                WentOut?.Invoke();
                                Destroy(gameObject);
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                                BurningLow?.Invoke();
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The burnt-out torch falls to the floor.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the lantern listens",
                Prompt = """
                    Write a `Lantern` script and add it to Ayla, after her torch is made, so its Awake can find the Torch with GetComponentInChildren and keep it in a `Torch?` field. It subscribes to both events in OnEnable, and unsubscribes in OnDisable. When the torch burns low, it logs that Ayla reaches for her lantern; when it goes out, that she lights it, using `name` for Ayla's name:

                    ```text
                    The torch flares into life: 2.75 seconds of light.
                    1.0s: 1.7 seconds of light left.
                    1.7s: the torch is burning low.
                    Ayla reaches for her lantern.
                    2.0s: 0.7 seconds of light left.
                    2.7s: the torch gutters out.
                    Ayla lights her lantern.
                    The burnt-out torch falls to the floor.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        public event Action? BurningLow;

                        public event Action? WentOut;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                WentOut?.Invoke();
                                Destroy(gameObject);
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                                BurningLow?.Invoke();
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The burnt-out torch falls to the floor.");
                        }
                    }
                    """,
                ExpectedOutput = "The torch flares into life: 2.75 seconds of light.\n1.0s: 1.7 seconds of light left.\n1.7s: the torch is burning low.\nAyla reaches for her lantern.\n2.0s: 0.7 seconds of light left.\n2.7s: the torch gutters out.\nAyla lights her lantern.\nThe burnt-out torch falls to the floor.",
                MustContain = ["class Lantern : MonoBehaviour", "ayla.AddComponent<Lantern>()", "GetComponentInChildren<Torch>()", "void Awake()", "void OnEnable()", "void OnDisable()", ".BurningLow += ", ".WentOut += ", ".BurningLow -= ", ".WentOut -= "],
                MustNotContain = ["Ayla reaches", "Ayla lights"],
                Hint = "Add the Lantern as the last set-up line before Application.Run. Give it two private methods, such as GetReady and LightUp, each subscribed to one event, and log with `{name}`: the Lantern is on Ayla.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    ayla.AddComponent<Lantern>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        public event Action? BurningLow;

                        public event Action? WentOut;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                WentOut?.Invoke();
                                Destroy(gameObject);
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                                BurningLow?.Invoke();
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The burnt-out torch falls to the floor.");
                        }
                    }

                    public class Lantern : MonoBehaviour
                    {
                        private Torch? _torch;

                        void Awake()
                        {
                            _torch = GetComponentInChildren<Torch>();
                        }

                        void OnEnable()
                        {
                            if (_torch != null)
                            {
                                _torch.BurningLow += GetReady;
                                _torch.WentOut += LightUp;
                            }
                        }

                        void OnDisable()
                        {
                            if (_torch != null)
                            {
                                _torch.BurningLow -= GetReady;
                                _torch.WentOut -= LightUp;
                            }
                        }

                        private void GetReady()
                        {
                            Debug.Log($"{name} reaches for her lantern.");
                        }

                        private void LightUp()
                        {
                            Debug.Log($"{name} lights her lantern.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.4.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: out by lantern light",
                Prompt = """
                    Finish the scene. Move the Lantern's unsubscribing into a private method, `StopListening()`, which OnDisable calls. When the torch goes out, LightUp also stops listening and forgets the torch (sets `_torch` to null), because it's about to be destroyed, and works out when Ayla will find the way out: Time.time plus 1.25 seconds, kept in a float field. Give the Lantern an Update that, once the lantern is lit and that time has come, logs the time and the way out, switches the lantern off, and quits. In Unity, where the Editor ignores Application.Quit, switching off is what stops it logging every frame:

                    ```text
                    The torch flares into life: 2.75 seconds of light.
                    1.0s: 1.7 seconds of light left.
                    1.7s: the torch is burning low.
                    Ayla reaches for her lantern.
                    2.0s: 0.7 seconds of light left.
                    2.7s: the torch gutters out.
                    Ayla lights her lantern.
                    The burnt-out torch falls to the floor.
                    4.0s: by lantern light, Ayla finds the way out.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    ayla.AddComponent<Lantern>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        public event Action? BurningLow;

                        public event Action? WentOut;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                WentOut?.Invoke();
                                Destroy(gameObject);
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                                BurningLow?.Invoke();
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The burnt-out torch falls to the floor.");
                        }
                    }

                    public class Lantern : MonoBehaviour
                    {
                        private Torch? _torch;

                        void Awake()
                        {
                            _torch = GetComponentInChildren<Torch>();
                        }

                        void OnEnable()
                        {
                            if (_torch != null)
                            {
                                _torch.BurningLow += GetReady;
                                _torch.WentOut += LightUp;
                            }
                        }

                        void OnDisable()
                        {
                            if (_torch != null)
                            {
                                _torch.BurningLow -= GetReady;
                                _torch.WentOut -= LightUp;
                            }
                        }

                        private void GetReady()
                        {
                            Debug.Log($"{name} reaches for her lantern.");
                        }

                        private void LightUp()
                        {
                            Debug.Log($"{name} lights her lantern.");
                        }
                    }
                    """,
                ExpectedOutput = "The torch flares into life: 2.75 seconds of light.\n1.0s: 1.7 seconds of light left.\n1.7s: the torch is burning low.\nAyla reaches for her lantern.\n2.0s: 0.7 seconds of light left.\n2.7s: the torch gutters out.\nAyla lights her lantern.\nThe burnt-out torch falls to the floor.\n4.0s: by lantern light, Ayla finds the way out.",
                MustContain = ["private void StopListening()", "_torch = null;", "_outAt = Time.time + ", "void Update()", "enabled = false;", "Application.Quit();"],
                MustNotContain = ["4.0s:", "Ayla finds"],
                Hint = "Fields `_lit` and `_outAt`, and a const `WalkOut` of 1.25f. LightUp: log, `StopListening();`, `_torch = null;`, `_lit = true;`, `_outAt = Time.time + WalkOut;`. Update: `if (_lit && Time.time >= _outAt) { ...; enabled = false; Application.Quit(); }`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the torch that burns down
                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    ayla.AddComponent<Lantern>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        public event Action? BurningLow;

                        public event Action? WentOut;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                WentOut?.Invoke();
                                Destroy(gameObject);
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                                BurningLow?.Invoke();
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The burnt-out torch falls to the floor.");
                        }
                    }

                    public class Lantern : MonoBehaviour
                    {
                        private const float WalkOut = 1.25f;
                        private Torch? _torch;
                        private bool _lit;
                        private float _outAt;

                        void Awake()
                        {
                            _torch = GetComponentInChildren<Torch>();
                        }

                        void OnEnable()
                        {
                            if (_torch != null)
                            {
                                _torch.BurningLow += GetReady;
                                _torch.WentOut += LightUp;
                            }
                        }

                        void Update()
                        {
                            if (_lit && Time.time >= _outAt)
                            {
                                Debug.Log($"{Time.time:F1}s: by lantern light, {name} finds the way out.");
                                enabled = false;
                                Application.Quit();
                            }
                        }

                        void OnDisable()
                        {
                            StopListening();
                        }

                        private void GetReady()
                        {
                            Debug.Log($"{name} reaches for her lantern.");
                        }

                        private void LightUp()
                        {
                            Debug.Log($"{name} lights her lantern.");
                            StopListening();
                            _torch = null;
                            _lit = true;
                            _outAt = Time.time + WalkOut;
                        }

                        private void StopListening()
                        {
                            if (_torch != null)
                            {
                                _torch.BurningLow -= GetReady;
                                _torch.WentOut -= LightUp;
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
                Id = "5.4.11.pc1",
                Title = "The torch and the lantern, as Unity has them",
                Steps = """
                    1. Open Emberfall from Unity Hub. In the Project window, click Assets.
                    2. Make two MonoBehaviour Scripts, Torch and Lantern, and give each the code below: your step 8 classes, as Unity has them. Torch starts with `using System;` for Action, and neither has a `?` on its types, as nullable reference types are off in Unity.
                    3. Save both, switch to Unity, and check the Console window has no red errors.

                    ```
                    using System;
                    using UnityEngine;

                    public class Torch : MonoBehaviour
                    {
                        private const float LowAt = 1f;
                        private float _nextReport = 1f;
                        private bool _warned;

                        public float SecondsLeft { get; private set; } = 2.75f;

                        public event Action BurningLow;

                        public event Action WentOut;

                        void Start()
                        {
                            Debug.Log($"The torch flares into life: {SecondsLeft:F2} seconds of light.");
                        }

                        void Update()
                        {
                            SecondsLeft -= Time.deltaTime;
                            if (SecondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                WentOut?.Invoke();
                                Destroy(gameObject);
                                return;
                            }

                            if (!_warned && SecondsLeft <= LowAt)
                            {
                                _warned = true;
                                Debug.LogWarning($"{Time.time:F1}s: the torch is burning low.");
                                BurningLow?.Invoke();
                            }

                            if (Time.time >= _nextReport)
                            {
                                Debug.Log($"{Time.time:F1}s: {SecondsLeft:F1} seconds of light left.");
                                _nextReport += 1f;
                            }
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The burnt-out torch falls to the floor.");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Lantern : MonoBehaviour
                    {
                        private const float WalkOut = 1.25f;
                        private Torch _torch;
                        private bool _lit;
                        private float _outAt;

                        void Awake()
                        {
                            _torch = GetComponentInChildren<Torch>();
                        }

                        void OnEnable()
                        {
                            if (_torch != null)
                            {
                                _torch.BurningLow += GetReady;
                                _torch.WentOut += LightUp;
                            }
                        }

                        void Update()
                        {
                            if (_lit && Time.time >= _outAt)
                            {
                                Debug.Log($"{Time.time:F1}s: by lantern light, {name} finds the way out.");
                                enabled = false;
                                Application.Quit();
                            }
                        }

                        void OnDisable()
                        {
                            StopListening();
                        }

                        private void GetReady()
                        {
                            Debug.Log($"{name} reaches for her lantern.");
                        }

                        private void LightUp()
                        {
                            Debug.Log($"{name} lights her lantern.");
                            StopListening();
                            _torch = null;
                            _lit = true;
                            _outAt = Time.time + WalkOut;
                        }

                        private void StopListening()
                        {
                            if (_torch != null)
                            {
                                _torch.BurningLow -= GetReady;
                                _torch.WentOut -= LightUp;
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets holds Torch and Lantern, beside the scripts from earlier units and the Scenes folder, and the Console window has no red errors.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Action' could not be found`: Torch.cs is missing `using System;`.
                    - A warning or error about `?` after a type: you copied `Torch?` from your phone. In Unity, write `Torch` without the ?.
                    - An error that Torch can't be found, in Lantern: Torch.cs has an error of its own, or its class has a different name. Fix the first red error first.
                    """,
            },
            new PcTask
            {
                Id = "5.4.11.pc2",
                Title = "Into the mine, and out again",
                Steps = """
                    1. Open Assets, then Scenes, and make sure FirstScene is open: the Hierarchy's top line says FirstScene.
                    2. Choose GameObject > Create Empty and name it Ayla. Make another empty game object called Torch, and drag it onto Ayla in the Hierarchy, so it's her child.
                    3. Select Torch and add the Torch script. Select Ayla and add the Lantern script. Save the scene with Ctrl+S.
                    4. Make sure Clear on Play is on. Press Play, and watch the Console window and the Hierarchy for five seconds. Then press Play to stop.
                    """,
                Expected = """
                    The Console window shows the nine lines of the sample run, in order, from `The torch flares into life: 2.75 seconds of light.` to `by lantern light, Ayla finds the way out.`, with the warning in yellow. The times are close to the sample's, a frame or so either way, because your frames aren't exactly a thirtieth of a second. As the torch goes out, Torch disappears from under Ayla in the Hierarchy. Lines from Startup and the cellar (units 5.1 and 5.3) come before or after: Unity promises no order between scripts. The game keeps playing after the last line, because the Editor ignores Application.Quit; the lantern switched itself off. When you stop, Torch is back under Ayla.
                    """,
                Troubleshooting = """
                    - The torch burns out but Ayla never reaches for her lantern: Torch isn't Ayla's child, so GetComponentInChildren found nothing. In the Hierarchy, Torch should be indented under Ayla.
                    - Ayla reaches for her lantern twice: the Lantern script is on Ayla twice. Remove one in the Inspector.
                    - The last line repeats every frame: `enabled = false;` is missing from the lantern's Update.
                    - Nothing about the torch appears: Torch has no Torch script, or you're in a different scene.
                    """,
            },
            new PcTask
            {
                Id = "5.4.11.pc3",
                Title = "Commit the torch, and push",
                Steps = """
                    1. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    2. Type the commands below, one at a time. Read the second git status before committing.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add a torch that burns down and a lantern that hears it"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The first git status lists `modified:   Assets/Scenes/FirstScene.unity` and, as untracked, Torch.cs and Lantern.cs, each with its .meta file. The second lists all five under Changes to be committed. The commit starts with something like `[main 3b9e41d] Add a torch that burns down and a lantern that hears it`, with your own hash, and says `5 files changed`. git push ends with `main -> main`, and git log --oneline shows the new commit at the top.
                    """,
                Troubleshooting = """
                    - A .cs file is listed without its .meta file: Unity hasn't made it yet. Switch to Unity, wait for it to finish, and add again.
                    - More files are listed, such as files in ProjectSettings: Unity saved a setting. Look at git diff for each; if it's only Unity's own change, it's fine to commit it too.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.4.11.d1",
                Prompt = """
                    The torch goes out, but Ayla never lights her lantern, and there's no error. The lantern looks for the torch on Ayla's own game object, but the torch is her child. Fix it so it logs:

                    ```text
                    2.7s: the torch gutters out.
                    Ayla lights her lantern.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    ayla.AddComponent<Lantern>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _secondsLeft = 2.75f;

                        public event Action? WentOut;

                        void Update()
                        {
                            _secondsLeft -= Time.deltaTime;
                            if (_secondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                WentOut?.Invoke();
                                Destroy(gameObject);
                            }
                        }
                    }

                    public class Lantern : MonoBehaviour
                    {
                        private Torch? _torch;

                        void Awake()
                        {
                            _torch = GetComponent<Torch>();
                        }

                        void OnEnable()
                        {
                            if (_torch != null)
                            {
                                _torch.WentOut += LightUp;
                            }
                        }

                        void OnDisable()
                        {
                            if (_torch != null)
                            {
                                _torch.WentOut -= LightUp;
                            }
                        }

                        private void LightUp()
                        {
                            Debug.Log($"{name} lights her lantern.");
                        }
                    }
                    """,
                ExpectedOutput = "2.7s: the torch gutters out.\nAyla lights her lantern.",
                Hint = "GetComponent only looks on the script's own game object. Which method also looks in its children?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    GameObject torchObject = new GameObject("Torch");
                    torchObject.transform.SetParent(ayla.transform);
                    torchObject.AddComponent<Torch>();
                    ayla.AddComponent<Lantern>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _secondsLeft = 2.75f;

                        public event Action? WentOut;

                        void Update()
                        {
                            _secondsLeft -= Time.deltaTime;
                            if (_secondsLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the torch gutters out.");
                                WentOut?.Invoke();
                                Destroy(gameObject);
                            }
                        }
                    }

                    public class Lantern : MonoBehaviour
                    {
                        private Torch? _torch;

                        void Awake()
                        {
                            _torch = GetComponentInChildren<Torch>();
                        }

                        void OnEnable()
                        {
                            if (_torch != null)
                            {
                                _torch.WentOut += LightUp;
                            }
                        }

                        void OnDisable()
                        {
                            if (_torch != null)
                            {
                                _torch.WentOut -= LightUp;
                            }
                        }

                        private void LightUp()
                        {
                            Debug.Log($"{name} lights her lantern.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the Torch raise WentOut before calling Destroy, rather than in OnDestroy?",
                null,
                ["OnDestroy also runs when the game ends, which isn't the torch going out", "Events can't be raised after Destroy", "Destroy throws if an event is raised first", "OnDestroy can't raise events"],
                0,
                "Going out is the torch's news; OnDestroy means only that the script is going, for any reason (lesson 5.4.6)."),
            new QuizQuestion(
                "Why does the lantern find the torch in Awake?",
                null,
                ["So the torch is ready when OnEnable subscribes, which runs straight after Awake", "Because Start can't use GetComponentInChildren", "Because Awake runs every frame", "So the torch is found after it's destroyed"],
                0,
                "Get it in Awake, subscribe in OnEnable, unsubscribe in OnDisable."),
            new QuizQuestion(
                "Why does the run say the torch goes out at 2.7s at any frame rate?",
                null,
                ["It burns by Time.deltaTime and reports Time.time, so it's frame-rate independent", "Sharpen always runs at 30 frames a second", "The frame number is fixed at 83", "Application.Quit waits for 2.7 seconds"],
                0,
                "At 10 frames a second it goes out on frame 28 instead of 83, at the same time."),
            new QuizQuestion(
                "Why does the lantern switch itself off once Ayla finds the way out?",
                null,
                ["In Unity's Editor, Application.Quit is ignored, so without it the lantern would log the way out every frame", "Switching off saves the game", "A lantern can't stay enabled after a torch is destroyed", "Application.Quit only works on disabled scripts"],
                0,
                "On your phone, Quit ends the game; in the Editor, the script must stop itself."),
            new QuizQuestion(
                "When the torch goes out, why does the lantern set `_torch = null`?",
                null,
                ["The torch is about to be destroyed, so forgetting it means nothing can use it as a fake null by mistake", "To destroy the torch", "Because events need it", "To unsubscribe"],
                0,
                "Once something's gone, stop holding it. Unsubscribing comes first, while the reference is still there."),
        ],
        RecapCards =
        [
            new RecapCard("5.4.11.c1", "How does a torch burn down at the same speed on any PC?", "Each Update takes Time.deltaTime off its seconds left, and it goes out when they're at or below 0."),
            new RecapCard("5.4.11.c2", "How does a lantern hear a torch it carries as a child?", "It finds it with GetComponentInChildren in Awake, subscribes to its events in OnEnable, and unsubscribes in OnDisable."),
            new RecapCard("5.4.11.c3", "What does a listener do when the thing it hears from goes away?", "Unsubscribes, then forgets it (sets the field to null), so it never uses a destroyed object by mistake."),
        ],
    };
}
