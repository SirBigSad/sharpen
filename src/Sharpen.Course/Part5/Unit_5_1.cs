namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.1, Meet Unity: the first Unity unit, for someone who has finished Parts 1 to 4 and has never opened Unity. What
/// a game engine, Unity and Sharpen Engine are, with Debug.Log as Unity's way to print; installing Unity Hub and Unity;
/// a first project, its assets and scenes; the Editor's windows and game objects; Play mode and Edit mode; a first
/// MonoBehaviour script whose Start logs a line; the Console window with LogWarning, LogError and a script's exception;
/// an IDE as the external script editor; and attaching its debugger to Unity, ending with Emberfall's own project and a
/// start-up script that checks its settings. Lessons 5.1.2 to 5.1.5, 5.1.8 and 5.1.9 are practised at the PC, and their
/// examples show the C# side with Debug.Log and Parts 1 to 4. Only Start runs: Update waits for unit 5.4, and the word
/// component for lesson 5.3.2. Unity code in PC tasks keeps to C# 9, which Unity 6 understands. Git comes in unit 5.2,
/// so nothing is committed yet. Checked output never depends on the order Unity calls different scripts' Start in,
/// except in lesson 5.1.7, which says that Unity promises no order, and no program prints a stack trace.
/// </summary>
internal static class Unit_5_1
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhatUnityIs(),
        InstallingUnity(),
        YourFirstProject(),
        TheEditorsWindows(),
        PlayMode(),
        YourFirstScript(),
        TheConsole(),
        YourCodeEditorAndUnity(),
        DebuggingUnityFromYourCodeEditor(),
        ProjectEmberfallsFirstScene(),
    ];

    private static LessonContent WhatUnityIs() => new()
    {
        LessonId = "5.1.1",
        Concept = """
            Parts 1 to 4 taught you C#: values and loops, classes and lists, exceptions, tests and logs. Every program so far has been text in a console. Part 5 takes Emberfall somewhere bigger: Unity, on your PC.

            A **game engine** is ready-made software that does the work every game needs, such as drawing the screen, reading keys and keeping time, so you write only your game. Without one, before your hero could take a single step you'd write the code that opens a window, draws every letter, checks the keyboard many times a second and keeps the game's clock. With one, all of that is done already, and tested by thousands of other games.

            Think of a theatre. The building has a stage, lights, curtains and stagehands who change the scenery on cue. A theatre company doesn't build any of that: it brings the play. The engine is the theatre; your game is the play.

            **Unity** is a game engine with an editor for building games, which runs the C# you write to make each game behave as you want. It's one of the most widely used engines, for games of every size, on PCs, consoles and phones. You lay a game out in Unity's editor, an app on your PC, and your C# gives it its rules. Emberfall will be a Unity game for PC: a scrolling log of prose, with menus and buttons around it.

            **Sharpen Engine** is Sharpen's copy of the way Unity runs code, with Unity's names, so you can practise Unity code for text games on your phone. It isn't Unity: there's no editor, no pictures and no sound. But the C# you write for it is Unity's C#, with the same classes and methods, so what you practise here works in Unity.

            **How Part 5 works.** Each lesson's idea is practised twice:

            1. On your phone, in Sharpen Engine, with exercises Sharpen checks, as before.
            2. At your PC, in Unity, in the lesson's PC tasks, under "At your PC". Sharpen can't see your PC, so you tick each task off yourself once it works.

            A lesson whose idea lives in Unity's editor, such as installing Unity, is mostly PC tasks. You'll need a Windows PC from the next lesson on.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Debug.Log("Welcome to Emberfall!");
            ```

            ```text
            Welcome to Emberfall!
            ```

            **Piece by piece:**

            - `using Sharpen.Engine;` is a using directive (lesson 1.18.5): it lets you use Sharpen Engine's types by their short names. It also switches Sharpen Engine on, because Sharpen only adds the engine to a program that mentions it. In Unity, the same line is `using UnityEngine;`.
            - `Debug` is a static class (lesson 1.13.1) of tools for finding out what a game is doing. Unity has one by that name, and so does Sharpen Engine.
            - `Log` is Debug's static method for writing a message: Unity's way to print. A Unity game has no console like Sharpen's, so Unity shows Debug.Log's messages in a window of its editor, the Console window (lesson 5.1.7), and keeps them in a log file too, as lesson 4.9.1 said. In Sharpen Engine, Debug.Log writes to Sharpen's console.
            - The brackets hold the message: here, a string.

            **Any value will do.** Log takes any value and turns it into text for you, so numbers and bools work as well as strings:

            ```
            using Sharpen.Engine;

            int gold = 50;
            Debug.Log(gold);
            Debug.Log(gold >= 40);
            Debug.Log($"You have {gold} gold.");
            ```

            ```text
            50
            True
            You have 50 gold.
            ```

            A bool comes out as True or False, with a capital letter, just as Console.WriteLine writes it.

            **The rules:**

            1. Start a Sharpen Engine program with `using Sharpen.Engine;`.
            2. Print with `Debug.Log(...)`, with one value in the brackets.
            3. Everything else is the C# you know: variables, if, loops, methods and classes work exactly as before.

            **Common mistakes:**

            - Leaving out `using Sharpen.Engine;`: **CS0103**, The name 'Debug' does not exist in the current context.
            - `Debug.log` with a small l: **CS0117**, 'Debug' does not contain a definition for 'log'. C# is case-sensitive.
            - Writing Console.WriteLine out of habit. Sharpen shows it, but Unity's Console window doesn't, so in Part 5 every message goes through Debug.Log.
            """,
        UnderTheHood = """
            **How Sharpen Engine works.** It's a library of classes written in plain .NET, with Unity's names and Unity's rules: a Debug class whose Log writes a line, and, from lesson 5.1.6, game objects and scripts. When a program mentions Sharpen.Engine, Sharpen compiles that library in with your code. Because the names and the rules are Unity's, a script that works on your phone works in Unity too, with `using UnityEngine;` at the top. The one catch is the C# version, which the next lesson explains.

            **How Unity runs your C#.** Unity compiles your code with Roslyn, the same C# compiler Sharpen uses, into IL in an assembly (lesson 1.18.1), and a runtime runs it. Unity 6 runs it on Mono, an older .NET runtime, and understands C# up to C# 9. Unity 7 is the first Unity built on CoreCLR, the runtime .NET itself uses on a PC, and Unity plans C# 14 and .NET 10 for its full release. The next lesson says which one to install, and what the difference means for your code.

            **What an engine does every moment.** A running game repeats the same few steps many times a second: read the keys, run the game's code, draw the screen. Unity runs that loop for you, and calls your code at the right moments. Unit 5.4 looks at it closely.
            """,
        Examples =
        [
            new WorkedExample(
                "Unity's way to print",
                """
                using Sharpen.Engine;

                Debug.Log("Welcome to Emberfall!");
                """,
                """
                This prints `Welcome to Emberfall!`.

                The first line switches Sharpen Engine on, so `Debug` means the engine's Debug class. The second line calls its Log method with a string, and the string appears in the console, the way it would appear in Unity's Console window.

                **Try this:** take out the first line and run it. The compiler doesn't know `Debug`: **CS0103**. Put it back.
                """),
            new WorkedExample(
                "Any value will do",
                """
                using Sharpen.Engine;

                string hero = "Ayla";
                int gold = 50;
                bool hasMap = false;

                Debug.Log(hero);
                Debug.Log(gold);
                Debug.Log(hasMap);
                Debug.Log($"{hero} has {gold} gold.");
                """,
                """
                This prints:

                ```text
                Ayla
                50
                False
                Ayla has 50 gold.
                ```

                Log takes any value. A string comes out as it is, a number as its digits, and a bool as True or False. The last line builds one string with string interpolation (lesson 1.2.8) and logs that, which is how you'll usually log: a value with words around it that say what it is.

                **Try this:** log `gold * 2`. Log is handed the answer, 100, and writes that.
                """),
            new WorkedExample(
                "A rule in plain C#, logged the Unity way",
                """
                using Sharpen.Engine;

                Debug.Log($"A hit of 12 against armour 4 does {Combat.Damage(12, 4)} damage.");
                Debug.Log($"A hit of 3 against armour 4 does {Combat.Damage(3, 4)} damage.");

                static class Combat
                {
                    public static int Damage(int attack, int armour) => Math.Max(1, attack - armour);
                }
                """,
                """
                This prints:

                ```text
                A hit of 12 against armour 4 does 8 damage.
                A hit of 3 against armour 4 does 1 damage.
                ```

                Combat is an ordinary static class, with no Unity in it at all: the attack minus the armour, but never less than 1. Only the logging is Unity's. That's how Emberfall is built: the game's rules in plain C# classes, which you can write and test anywhere, and Unity code around them that shows what happens.

                **Try this:** add a third line for a hit of 20 against armour 4. It does 16.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                int potions = 3;
                Debug.Log(potions);
                Debug.Log(potions * 2);
                """,
                "What does this print?",
                ["3, then 6, on two lines", "potions, then potions * 2", "3 and 6 on one line", "Nothing: Debug.Log only takes strings"],
                0,
                "Log takes any value and writes it as text, each on a line of its own. The second call is handed the answer to potions * 2, which is 6."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                bool doorLocked = true;
                Debug.Log(doorLocked);
                Debug.Log(!doorLocked);
                """,
                "What does this print?",
                ["True, then False", "true, then false", "1, then 0", "doorLocked, then !doorLocked"],
                0,
                "A bool is written as True or False, with a capital letter. !doorLocked is the opposite of true, which is false."),
            new PredictQuestion(
                """
                Debug.Log("The bridge is out.");
                """,
                "This is the whole program. What happens?",
                ["It doesn't compile: CS0103, because without using Sharpen.Engine; there's no Debug", "It prints The bridge is out.", "It prints nothing, but runs", "It prints The bridge is out. in Unity instead"],
                0,
                "Debug belongs to Sharpen Engine, and the using line is what brings it in. Without it, the compiler has never heard of Debug."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.1.1.e1",
                Tier = ExerciseTier.Core,
                Title = "From WriteLine to Debug.Log",
                Prompt = """
                    This program prints with Console.WriteLine. Change it to print the Unity way, with Debug.Log. It should still print:

                    ```text
                    The gates of Emberfall open.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Console.WriteLine("The gates of Emberfall open.");
                    """,
                ExpectedOutput = "The gates of Emberfall open.",
                MustContain = ["Debug.Log("],
                MustNotContain = ["Console."],
                Hint = "Keep the using line and the string. Only the part before the brackets changes: Debug.Log instead of Console.WriteLine.",
                Solution = """
                    using Sharpen.Engine;

                    Debug.Log("The gates of Emberfall open.");
                    """,
            },
            new Exercise
            {
                Id = "5.1.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Your first log, from scratch",
                Prompt = """
                    Write a Sharpen Engine program that logs this with Debug.Log:

                    ```text
                    Welcome to Emberfall!
                    ```
                    """,
                ExpectedOutput = "Welcome to Emberfall!",
                MustContain = ["using Sharpen.Engine;", "Debug.Log("],
                MustNotContain = ["Console."],
                Hint = "Two lines: the using line that switches Sharpen Engine on, then Debug.Log with the string in its brackets.",
                Solution = """
                    using Sharpen.Engine;

                    Debug.Log("Welcome to Emberfall!");
                    """,
            },
            new Exercise
            {
                Id = "5.1.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Log a number",
                Prompt = """
                    Write a program with an int variable called `torches`, set to 4. Log the variable on its own, then log it again inside a string with string interpolation, so it prints:

                    ```text
                    4
                    Torches: 4
                    ```
                    """,
                ExpectedOutput = "4\nTorches: 4",
                MustContain = ["Debug.Log(torches)", "$\""],
                MustNotContain = ["Console.", "\"4\"", "Torches: 4"],
                Hint = "Debug.Log(torches) logs the number by itself. For the second line, put {torches} inside a $ string.",
                Solution = """
                    using Sharpen.Engine;

                    int torches = 4;
                    Debug.Log(torches);
                    Debug.Log($"Torches: {torches}");
                    """,
            },
            new Exercise
            {
                Id = "5.1.1.e4",
                Tier = ExerciseTier.Core,
                Title = "True or False",
                Prompt = """
                    The hero has fallen when their health is 0 or less. Log whether they have, as a bool, so it prints:

                    ```text
                    True
                    ```

                    Work it out from `health`: don't type True yourself.
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    int health = 0;
                    """,
                ExpectedOutput = "True",
                MustContain = ["Debug.Log(", "<= 0"],
                MustNotContain = ["Console.", "\"True\"", "true"],
                Hint = "health <= 0 is a bool. Store it in a bool variable, or put the comparison straight into Debug.Log's brackets.",
                Solution = """
                    using Sharpen.Engine;

                    int health = 0;
                    bool fallen = health <= 0;
                    Debug.Log(fallen);
                    """,
            },
            new Exercise
            {
                Id = "5.1.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a whole Sharpen Engine program that logs this:

                    ```text
                    The adventure begins.
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                ExpectedOutput = "The adventure begins.",
                MustContain = ["using Sharpen.Engine;", "Debug.Log("],
                MustNotContain = ["Console."],
                Hint = "First the line that switches the engine on, ending with a semicolon. Then the class Debug, a dot, its method Log, and the string in brackets.",
                Solution = """
                    using Sharpen.Engine;

                    Debug.Log("The adventure begins.");
                    """,
            },
            new Exercise
            {
                Id = "5.1.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The watch bells",
                Prompt = """
                    Write a program that uses a for loop to log the night watch's three bells, then one more line after the loop:

                    ```text
                    Bell 1
                    Bell 2
                    Bell 3
                    All is well.
                    ```
                    """,
                ExpectedOutput = "Bell 1\nBell 2\nBell 3\nAll is well.",
                MustContain = ["for (", "Debug.Log("],
                MustNotContain = ["Console.", "Bell 2"],
                Hint = "A for loop from 1 to 3 logs $\"Bell {bell}\" each time round. The last line goes after the loop's closing brace.",
                Solution = """
                    using Sharpen.Engine;

                    for (int bell = 1; bell <= 3; bell++)
                    {
                        Debug.Log($"Bell {bell}");
                    }

                    Debug.Log("All is well.");
                    """,
            },
            new Exercise
            {
                Id = "5.1.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Log a rule's answer",
                Prompt = """
                    Potion.Heal is a rule in plain C#: 25 more health, but never more than the most the hero can have. Log what it does to 40 health out of 100, and to 90 out of 100, by calling it:

                    ```text
                    Healed to 65
                    Healed to 100
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Log what a potion does to 40 health out of 100, and to 90 out of 100.

                    static class Potion
                    {
                        public static int Heal(int health, int maxHealth) => Math.Min(maxHealth, health + 25);
                    }
                    """,
                ExpectedOutput = "Healed to 65\nHealed to 100",
                MustContain = ["Potion.Heal(", "Debug.Log("],
                MustNotContain = ["Console.", "Healed to 6", "Healed to 1"],
                Hint = "Put the call inside a $ string: {Potion.Heal(40, 100)}. The statements go above the class.",
                Solution = """
                    using Sharpen.Engine;

                    // Log what a potion does to 40 health out of 100, and to 90 out of 100.
                    Debug.Log($"Healed to {Potion.Heal(40, 100)}");
                    Debug.Log($"Healed to {Potion.Heal(90, 100)}");

                    static class Potion
                    {
                        public static int Heal(int health, int maxHealth) => Math.Min(maxHealth, health + 25);
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The inn's ledger",
                Prompt = """
                    The Sleeping Fox charges 2 gold a night. Write a program that keeps tonight's guests in an array, `Ayla`, `Bram` and `Cole`, logs a line for each with a foreach loop, and then logs the night's takings, worked out by the program as it goes:

                    ```text
                    Ayla pays 2 gold.
                    Bram pays 2 gold.
                    Cole pays 2 gold.
                    Takings: 6 gold
                    ```
                    """,
                ExpectedOutput = "Ayla pays 2 gold.\nBram pays 2 gold.\nCole pays 2 gold.\nTakings: 6 gold",
                MustContain = ["foreach (", "Debug.Log("],
                MustNotContain = ["Console.", "6 gold", "pays 2 gold"],
                Hint = "Keep the price in a variable, and a running total that starts at 0. Inside the loop, log the guest's line and add the price to the total.",
                Solution = """
                    using Sharpen.Engine;

                    string[] guests = ["Ayla", "Bram", "Cole"];
                    int price = 2;
                    int takings = 0;

                    foreach (string guest in guests)
                    {
                        Debug.Log($"{guest} pays {price} gold.");
                        takings += price;
                    }

                    Debug.Log($"Takings: {takings} gold");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.1.1.d1",
                Prompt = """
                    This won't build: **CS0103**, The name 'Debug' does not exist in the current context. Fix it so it logs:

                    ```text
                    The forge is lit.
                    ```
                    """,
                BrokenCode = """
                    Debug.Log("The forge is lit.");
                    """,
                ExpectedOutput = "The forge is lit.",
                Hint = "Debug is Sharpen Engine's. What line switches the engine on and brings in its names?",
                Solution = """
                    using Sharpen.Engine;

                    Debug.Log("The forge is lit.");
                    """,
            },
            new DebugDrill
            {
                Id = "5.1.1.d2",
                Prompt = """
                    This won't build: **CS0117**, 'Debug' does not contain a definition for 'log'. Fix it so it logs:

                    ```text
                    Gold: 12
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    int gold = 12;
                    Debug.log($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 12",
                Hint = "The message quotes your spelling. C# is case-sensitive: compare it with the method's real name.",
                Solution = """
                    using Sharpen.Engine;

                    int gold = 12;
                    Debug.Log($"Gold: {gold}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a game engine?",
                null,
                ["Ready-made software that does the work every game needs, such as drawing the screen, reading keys and keeping time", "A program that writes a game's story for you", "The C# compiler, set up for games", "A faster kind of computer for playing games"],
                0,
                "An engine does the work every game shares, so you write only what makes your game yours."),
            new QuizQuestion(
                "What is Sharpen Engine?",
                null,
                ["Sharpen's copy of the way Unity runs code, with Unity's names, for practising Unity code on your phone", "Unity itself, running on your phone", "A game that comes with Sharpen", "A second language, different from C#"],
                0,
                "It isn't Unity, and it has no editor, pictures or sound. But its names and rules are Unity's, so the code you practise carries over."),
            new QuizQuestion(
                "A Sharpen Engine program starts with using Sharpen.Engine;. What does the same code start with in Unity?",
                null,
                ["using UnityEngine;", "using Unity;", "using Sharpen.Unity;", "Nothing: Unity code needs no using line"],
                0,
                "Unity's names live in the UnityEngine namespace. Sharpen.Engine stands in for it on your phone."),
            new QuizQuestion(
                "Why does Unity code print with Debug.Log rather than Console.WriteLine?",
                null,
                ["A Unity game has no console like Sharpen's: Unity shows Debug.Log's messages in its Console window and keeps them in a log file", "Console.WriteLine is too slow for games", "Debug.Log only works with strings, which is safer", "Console.WriteLine doesn't compile in C# 9"],
                0,
                "Console.WriteLine's text never reaches Unity's Console window. Debug.Log is the line that does."),
            new QuizQuestion(
                "What does this print?",
                "using Sharpen.Engine;\n\nint arrows = 12;\nDebug.Log(arrows > 10);",
                ["True", "12", "arrows > 10", "true"],
                0,
                "arrows > 10 is a bool, and 12 is more than 10, so it's true. Log writes a bool as True, with a capital T."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.1.c1", "What is a game engine?", "Ready-made software that does the work every game needs, such as drawing the screen, reading keys and keeping time, so you write only your game."),
            new RecapCard("5.1.1.c2", "What is Sharpen Engine?", "Sharpen's copy of the way Unity runs code, with Unity's names, so you can practise Unity code for text games on your phone."),
            new RecapCard("5.1.1.c3", "How does Unity code print a message?", "With Debug.Log(...), which takes any value. Unity shows it in its Console window; Sharpen Engine writes it to Sharpen's console."),
            new RecapCard("5.1.1.c4", "Which line starts a Sharpen Engine program, and which a Unity script?", "using Sharpen.Engine; on the phone, and using UnityEngine; in Unity."),
        ],
    };

    private static LessonContent InstallingUnity() => new()
    {
        LessonId = "5.1.2",
        Concept = """
            Before Emberfall can be a Unity game, Unity has to be on your PC. This lesson installs it, with a code editor for your scripts. It's practised at your PC: the tasks under "At your PC" are the lesson's practice.

            **Unity Hub** is the app that installs versions of Unity and opens your Unity projects. You don't install Unity by itself: you install the Hub, and the Hub installs Unity for you.

            **Why a hub?** Unity brings out new versions every few months, and each game is made with one of them. A game started two years ago may need the version it was started with, while a new one wants the latest. The Hub keeps several versions side by side, remembers which game uses which, and opens each with the right one.

            Think of a library's front desk. You don't wander the shelves looking for the right edition: you ask at the desk, and they fetch it and keep track of what you've borrowed.

            **What you'll install:**

            1. Unity Hub, from Unity's website.
            2. A Unity account, which is free, and the free Unity Personal licence, which the Hub asks you to accept.
            3. Unity itself. The Hub calls each version you install an Editor, after Unity's app for making games.
            4. Modules: optional parts the Hub offers with each version. You want two: Microsoft Visual Studio Community, a code editor that's ticked for you, and Windows Build Support (IL2CPP), so Unity can build Emberfall as a Windows game in either of its two ways.

            **Which version.** Each version has a number. Unity 6's start with 6000, such as 6000.3.2f1, and Unity 7's start with 7000. The Hub lists finished versions under Official releases, and previews under Pre-releases. A preview is for trying out, not for making a game: it still changes, and things in it can break.

            - If Unity 7 is listed under Official releases, install it.
            - If it's only under Pre-releases, it's still a preview: install the newest Unity 6 under Official releases instead.

            Everything Part 5 does works in both, with one difference: the C# they understand.

            **Which C#.** Sharpen understands C# 14. Unity 6 understands C# up to C# 9, and so do Unity 7's previews; Unity plans C# 14 and .NET 10 for Unity 7's full release. Most of what Parts 1 to 4 taught is older than C# 9, and works in every Unity. A few newer things don't compile in a Unity that stops at C# 9, such as collection expressions like `[1, 2, 3]` (lesson 1.8.1), raw string literals (lesson 1.9.10), required members (lesson 2.4.6), primary constructors (lesson 2.4.7), init accessors (lesson 2.3.5) and list patterns (lesson 2.17.6). If code from your phone won't compile in Unity 6, look for one of those, and write it the older way: an array as `new int[] { 1, 2, 3 }`, say, and a class's values set in its constructor.

            **The rules:**

            1. Install Unity Hub, and let the Hub install Unity.
            2. Install from Official releases, not Pre-releases.
            3. Each project is made with one version, and opens with that version until you choose to move it to another.
            4. You can add a module you forgot at any time: in Installs, open the version's Manage menu and choose Manage modules.

            **Common mistakes:**

            - Installing a preview because its number is bigger. Check which tab it's on.
            - Running out of disk space. Unity and Visual Studio together take many gigabytes, so make room first.
            - Unticking Visual Studio without having another code editor. You'll need one in lesson 5.1.6.
            - Trying to install on a Chromebook or a tablet. Unity runs on Windows, macOS and Linux computers; this course's steps are written for Windows.
            """,
        UnderTheHood = """
            **Reading a version number.** In 6000.3.2f1, 6000 means Unity 6, 3 is the release within it, and 2 is the update to that release, with fixes. The letter says how finished it is: f for a finished release, and a for an alpha or b for a beta, the two kinds of preview.

            **Where everything goes.** The Hub keeps each version in a folder of its own, so they never get in each other's way. Each project records the version it was made with in a small file, ProjectSettings/ProjectVersion.txt. That's how the Hub knows which one to open it with, and why it warns you when you open a project with a different version: moving a project to a new version can change it in ways you can't undo.

            **What a module is.** Unity on its own can run games inside its editor. Modules add the rest: the tools to build a finished game for each kind of computer or console, the documentation, a code editor, languages for the editor. Installing only the ones you need keeps the download smaller.

            **Why Unity's C# lags behind.** A new C# version needs the compiler, the runtime and the libraries to agree. Unity 6 runs on Mono, with older libraries, and Unity has kept its C# at C# 9. Unity 7 moves to CoreCLR, the runtime the rest of .NET uses, which is how it can catch up with Sharpen's C#.
            """,
        Examples =
        [
            new WorkedExample(
                "Reading a version number",
                """
                using Sharpen.Engine;

                string version = "6000.3.2f1";
                string[] parts = version.Split('.');
                int major = int.Parse(parts[0]);

                string name = major >= 7000 ? "Unity 7" : "Unity 6";
                Debug.Log($"{version} is {name}");

                bool preview = version.Contains('a') || version.Contains('b');
                Debug.Log(preview ? "A preview: for trying out." : "A finished release: good for Emberfall.");
                """,
                """
                This prints:

                ```text
                6000.3.2f1 is Unity 6
                A finished release: good for Emberfall.
                ```

                Split (lesson 1.9.5) cuts the version at each dot, so `parts[0]` is "6000", and int.Parse turns it into a number to compare. The ?: operator (lesson 1.12.1) picks the name. A preview has an a or a b in its number, and this one has neither, so it's a finished release.

                **Try this:** set version to `"7000.0.1b2"`. It's Unity 7, but a beta: a preview.
                """),
            new WorkedExample(
                "Which C# does this Unity understand?",
                """
                using Sharpen.Engine;

                int unityCSharp = 9;
                (string Feature, int Version)[] features =
                [
                    ("string interpolation", 6),
                    ("switch expressions", 8),
                    ("raw string literals", 11),
                    ("collection expressions", 12),
                ];

                foreach ((string feature, int version) in features)
                {
                    string verdict = version <= unityCSharp ? "works" : $"needs C# {version}";
                    Debug.Log($"{feature}: {verdict}");
                }
                """,
                """
                This prints:

                ```text
                string interpolation: works
                switch expressions: works
                raw string literals: needs C# 11
                collection expressions: needs C# 12
                ```

                Each tuple (lesson 1.16.5) holds a C# feature and the C# version that brought it. The loop takes each one apart (lesson 1.16.6) and compares its version with the one Unity 6 understands, C# 9.

                This program itself uses a collection expression, so it would need C# 12 too. Sharpen understands C# 14, so here it's fine.

                **Try this:** set unityCSharp to 14, the C# Unity plans for Unity 7. Every feature works.
                """),
            new WorkedExample(
                "Did you install every module?",
                """
                using Sharpen.Engine;

                string[] wanted = ["Microsoft Visual Studio Community", "Windows Build Support (IL2CPP)"];
                string[] installed = ["Microsoft Visual Studio Community"];

                foreach (string module in wanted)
                {
                    if (installed.Contains(module))
                    {
                        Debug.Log($"Installed: {module}");
                    }
                    else
                    {
                        Debug.Log($"Missing: {module}. Add it with Manage modules.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Installed: Microsoft Visual Studio Community
                Missing: Windows Build Support (IL2CPP). Add it with Manage modules.
                ```

                Contains asks whether the array holds that string. One module is missing, and the message says where to put it right, the way a good log line does (lesson 4.9.1).

                **Try this:** add the missing module to `installed`. Both lines now say Installed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string version = "7000.0.4f1";
                int major = int.Parse(version.Split('.')[0]);
                Debug.Log(major >= 7000 ? "Unity 7" : "Unity 6");
                """,
                "What does this print?",
                ["Unity 7", "Unity 6", "7000", "7000.0.4f1"],
                0,
                "The part before the first dot is 7000, and 7000 >= 7000 is true, so the ?: picks Unity 7."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                int unityCSharp = 9;
                int listPatterns = 11;
                Debug.Log(listPatterns <= unityCSharp ? "works" : $"needs C# {listPatterns}");
                """,
                "What does this print?",
                ["needs C# 11", "works", "needs C# 9", "True"],
                0,
                "11 <= 9 is false, so the ?: picks the second string, with listPatterns, 11, put into it."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.1.2.pc1",
                Title = "Install Unity Hub",
                Steps = """
                    1. On your PC, open a web browser and go to unity.com/download.
                    2. Download Unity Hub for Windows. The file is called UnityHubSetup, ending .exe.
                    3. Open the file. Agree to the licence, keep the install folder it suggests, and click Install.
                    4. Open Unity Hub. Sign in with your Unity account, or create one: it's free.
                    5. If the Hub asks about a licence, choose Unity Personal, the free one, and agree to its terms.
                    6. If the Hub offers to install a recommended Editor straight away, skip it: the next task installs one, with the modules you want.
                    """,
                Expected = """
                    Unity Hub is open and you're signed in. Down its left side are Projects and Installs, among others, and Installs is empty.
                    """,
                Troubleshooting = """
                    - The download page offers a Mac file: look for the Windows download instead.
                    - Signing in opens your web browser: finish there, then go back to the Hub.
                    - Later, the Hub says you have no licence: open its settings with the cog, find Licenses, and add a free Personal licence.
                    - Windows asks whether to let Unity Hub make changes: say yes. It's installing.
                    """,
            },
            new PcTask
            {
                Id = "5.1.2.pc2",
                Title = "Install Unity with its modules",
                Steps = """
                    1. In Unity Hub, click Installs on the left, then Install Editor at the top right.
                    2. On the Official releases tab, look for Unity 7: a version starting 7000. If it's there, click Install beside it. If it isn't, click Install beside the newest Unity 6: the highest version starting 6000. Leave the Pre-releases tab alone.
                    3. A list of modules opens. Make sure Microsoft Visual Studio Community is ticked (its name ends with a year). Untick it only if you'll use VS Code or Rider instead, and lesson 5.1.8 has you install that.
                    4. Further down the list, tick Windows Build Support (IL2CPP).
                    5. Click the button at the bottom to go on, and agree to the terms any module asks you to accept.
                    6. Click Install, and wait. The download is several gigabytes, so it can take a while; the Hub's Downloads shows how far it's got.
                    """,
                Expected = """
                    Installs lists your version, such as 6000.3.2f1, with no download bar left beside it.
                    """,
                Troubleshooting = """
                    - You installed a preview by mistake: install a version from Official releases too, then remove the preview from its Manage menu with Uninstall.
                    - You forgot a module: in Installs, open the version's Manage menu, choose Manage modules, tick it and click Install. There's no need to install Unity again.
                    - The download stops: check you have the disk space, and that the PC isn't going to sleep. The Hub carries on when you try again.
                    - Windows Build Support (IL2CPP) isn't in the list: check you're installing on your Windows PC, and scroll through the whole list.
                    """,
            },
            new PcTask
            {
                Id = "5.1.2.pc3",
                Title = "Set up your code editor for Unity",
                Steps = """
                    1. If you kept Visual Studio ticked, its own installer opens while Unity installs. If it asks which workloads to install, make sure Game development with Unity is ticked, and let it finish.
                    2. When it's done, open Visual Studio Installer from the Start menu. Beside Visual Studio Community, click Modify.
                    3. On the Workloads tab, check that Game development with Unity is ticked. If you tick it now, click Modify to add it.
                    4. Using VS Code or Rider instead? Install it from its own website now, and lesson 5.1.8 connects it to Unity.
                    """,
                Expected = """
                    Visual Studio Installer lists Visual Studio Community as installed, and its Workloads tab has Game development with Unity ticked. Or, if you chose VS Code or Rider, it's installed and opens.
                    """,
                Troubleshooting = """
                    - Visual Studio Installer isn't in the Start menu: Visual Studio wasn't installed. Add Microsoft Visual Studio Community with Manage modules in the Hub, or install it from visualstudio.microsoft.com.
                    - Visual Studio asks you to sign in: you can skip it, or sign in with a free Microsoft account.
                    - The workload's download is large too: let it finish before opening Visual Studio.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What does Unity Hub do?",
                null,
                ["It installs versions of Unity and opens your Unity projects, each with the right version", "It's Unity's app for building scenes", "It runs your game for players", "It compiles your C#"],
                0,
                "You install the Hub, and the Hub installs Unity. It keeps several versions side by side and opens each project with its own."),
            new QuizQuestion(
                "Unity 7 is only listed under Pre-releases. What do you install?",
                null,
                ["The newest Unity 6 under Official releases", "Unity 7 from Pre-releases, because its number is bigger", "Both, and use Unity 7", "Nothing until Unity 7 is finished"],
                0,
                "A pre-release is a preview, for trying out. Everything in Part 5 works in Unity 6, so install the newest finished one."),
            new QuizQuestion(
                "Which C# does Unity 6 understand?",
                null,
                ["C# up to C# 9", "C# 14, like Sharpen", "Only the C# from Part 1", "C# 9 to C# 14"],
                0,
                "Unity 6 stops at C# 9, so newer things such as collection expressions and raw string literals don't compile there."),
            new QuizQuestion(
                "You installed Unity but forgot Windows Build Support (IL2CPP). What now?",
                null,
                ["Open the version's Manage menu in Installs, choose Manage modules, and add it", "Uninstall Unity and install it again", "Make a new project with the module", "Nothing: you can never add it later"],
                0,
                "Modules can be added at any time from Installs, without installing Unity again."),
            new QuizQuestion(
                "This Unity 6 code won't compile, though it works in Sharpen. Why?",
                "int[] levels = [1, 5, 10];",
                ["It's a collection expression, from C# 12, and Unity 6 understands C# up to C# 9", "Arrays don't exist in Unity", "Unity needs a using line for int", "The numbers must be floats in Unity"],
                0,
                "Collection expressions came in C# 12. In Unity 6, write new int[] { 1, 5, 10 } instead."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.2.c1", "What is Unity Hub?", "The app that installs versions of Unity and opens your Unity projects, each with the version it was made with."),
            new RecapCard("5.1.2.c2", "Official releases or Pre-releases: which do you make a game with?", "Official releases. Pre-releases are previews, for trying out: they still change."),
            new RecapCard("5.1.2.c3", "Which C# does Unity 6 understand?", "C# up to C# 9. Newer things, such as collection expressions and raw string literals, have to be written the older way there."),
            new RecapCard("5.1.2.c4", "How do you add a module you forgot?", "In Unity Hub's Installs, open the version's Manage menu, choose Manage modules, tick it and install."),
        ],
    };

    private static LessonContent YourFirstProject() => new()
    {
        LessonId = "5.1.3",
        Concept = """
            With Unity installed, you can make a project. A **Unity project** is a folder holding everything one game is made of: its assets, its packages and its settings. Emberfall will be one, in this unit's project. This lesson makes a practice one, called Practice, where you can try anything without harming the real game.

            An **asset** is a file a Unity game is made from, such as a script, a scene or a picture, kept in the project's Assets folder. A **scene** is one part of a Unity game, such as the title screen or a town, holding the things that are in it. Each scene is saved as an asset, a file ending .unity.

            **Why scenes?** A big game isn't one huge place. Emberfall will have a title screen, a town, the wilds and dungeons, and the player is in one of them at a time. Each can be its own scene, built and tested on its own.

            Back in the theatre: the project is the company's whole store. Every costume, prop and painted backdrop in it is an asset. A scene is one set on the stage, with that scene's props placed where they belong, and the same lantern can turn up in many scenes.

            **Making a project.** In Unity Hub, click Projects, then New project, and choose a template: a ready-made starting point. Universal 2D is an empty project set up for 2D games, which suits Emberfall's screens of text and buttons. Give the project a name, and click Create project. Unity makes the folder and opens it.

            **What's in the project's folder:**

            - Assets: your assets. Everything you make goes here, and Unity's windows show it.
            - Packages: the list of ready-made add-ons the project uses, such as Unity's 2D tools.
            - ProjectSettings: the project's settings, and the version of Unity it was made with.
            - Library: Unity's own working files, made from your assets. Unity can rebuild it whenever it likes, so you never change it, and unit 5.2 leaves it out of Git.
            - A few more, such as Logs and UserSettings, for Unity's records and your own Unity settings.

            **The first scene.** A new project opens a scene called SampleScene, kept in Assets, in a folder called Scenes. The Universal 2D template's has two things in it: Main Camera, which decides what the player sees, and Global Light 2D, which lights the scene. A text game barely needs a light, but it does no harm.

            **Saving.** Unity doesn't save a scene by itself. File > Save, or Ctrl+S, saves the scene that's open. If you close Unity with changes that aren't saved, it asks first.

            **The rules:**

            1. One project for each game.
            2. Your work goes in Assets. Never change Library.
            3. Move, rename and delete assets inside Unity, not in File Explorer. Unity keeps track of every asset, and it can lose track when files move behind its back.
            4. Save the scene often, with Ctrl+S.

            **Common mistakes:**

            - Renaming or moving an asset in File Explorer while Unity is open. Do it in Unity instead.
            - Making the project in a folder that syncs to the cloud, such as OneDrive. Unity writes thousands of files to Library, and the syncing can get in its way. Keep projects in a plain folder.
            - Closing Unity and choosing not to save, then wondering where the work went.
            """,
        UnderTheHood = """
            **What Unity does when a project opens.** It reads everything in Assets and imports each asset: turns it into a form the editor and the game can use quickly, such as a picture squeezed for the graphics card. The results go in Library. That's why a project's first opening takes a while, and why Library can be deleted: Unity simply imports everything again.

            **A scene is a text file.** Unity writes each scene as text, in a format called YAML: a long list of everything in the scene and its values. You'll never edit it by hand, but being text is why Git can track changes to scenes, in unit 5.2.

            **Packages.** The Packages folder holds manifest.json, a JSON file (lesson 4.8.2) that lists the packages the project uses and their versions. Unity downloads them into Library. A template is mostly a choice of packages and settings, plus a first scene.
            """,
        Examples =
        [
            new WorkedExample(
                "What kind of asset is it?",
                """
                using Sharpen.Engine;

                string[] assets = ["SampleScene.unity", "Greeter.cs", "Map.png", "Town.unity", "Rain.wav"];

                foreach (string asset in assets)
                {
                    string kind = Path.GetExtension(asset) switch
                    {
                        ".unity" => "scene",
                        ".cs" => "script",
                        ".png" => "picture",
                        _ => "other asset",
                    };
                    Debug.Log($"{asset}: {kind}");
                }
                """,
                """
                This prints:

                ```text
                SampleScene.unity: scene
                Greeter.cs: script
                Map.png: picture
                Town.unity: scene
                Rain.wav: other asset
                ```

                Unity tells assets apart by the end of their names, as Windows does. Path.GetExtension (lesson 4.7.1) gives that ending, dot and all, and a switch expression (lesson 1.12.2) turns it into a word. A scene is just another asset: a file ending .unity.

                **Try this:** add `"Theme.mp3"` to the array, and an arm that calls it music.
                """),
            new WorkedExample(
                "The project's scenes",
                """
                using Sharpen.Engine;

                string[] assets = ["SampleScene.unity", "Greeter.cs", "Town.unity", "Inn.unity", "Map.png"];
                List<string> scenes = assets.Where(asset => asset.EndsWith(".unity")).ToList();

                Debug.Log($"The project has {scenes.Count} scenes:");
                foreach (string scene in scenes)
                {
                    Debug.Log(Path.GetFileNameWithoutExtension(scene));
                }
                """,
                """
                This prints:

                ```text
                The project has 3 scenes:
                SampleScene
                Town
                Inn
                ```

                Where (lesson 3.8.1) keeps the assets whose names end .unity, and ToList makes a list of them. Path.GetFileNameWithoutExtension gives each name without its ending: the name Unity shows for the scene.

                **Try this:** keep the scripts instead, the names ending .cs.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string asset = "Camp.unity";
                string kind = Path.GetExtension(asset) switch
                {
                    ".unity" => "scene",
                    ".cs" => "script",
                    _ => "other asset",
                };
                Debug.Log(kind);
                """,
                "What does this print?",
                ["scene", ".unity", "Camp", "other asset"],
                0,
                "The extension is .unity, so the switch expression's first arm matches, and its value is the word scene."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string[] assets = ["Hero.cs", "Wolf.cs", "Town.unity", "Map.png"];
                Debug.Log(assets.Count(asset => asset.EndsWith(".cs")));
                """,
                "What does this print?",
                ["2", "4", "1", "Hero.cs, Wolf.cs"],
                0,
                "Count with a condition counts the items it's true for: two names end with .cs."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.1.3.pc1",
                Title = "Create the Practice project",
                Steps = """
                    1. Open Unity Hub and click Projects, then New project.
                    2. At the top, check that the Editor version is the one you installed.
                    3. In the list of templates, click Universal 2D. If it shows Download template, click that and wait.
                    4. Under Project name, type Practice. Leave Location as it is, or choose a folder you'll find again that doesn't sync to the cloud.
                    5. Leave everything else as it is. If a source control option is offered, leave it off: unit 5.2 sets up Git.
                    6. Click Create project. Unity opens. The first time takes a few minutes, while it imports everything.
                    """,
                Expected = """
                    Unity is open on Practice. On the left, under the scene's name, SampleScene, are two lines: Main Camera and Global Light 2D. Unity Hub's Projects now lists Practice.
                    """,
                Troubleshooting = """
                    - Create project is greyed out: the name is empty, or a folder called Practice is already in that Location. Choose another name or place.
                    - Universal 2D isn't in the list: look in the Core group of templates, or use the search box.
                    - The Hub says you need a licence: add the free Personal licence (lesson 5.1.2's first task).
                    - Unity seems stuck on the first opening: give it time. It's importing, and the progress bar moves.
                    """,
            },
            new PcTask
            {
                Id = "5.1.3.pc2",
                Title = "Look inside the project's folder",
                Steps = """
                    1. At the bottom of Unity is a panel showing your assets, with a folder called Assets. Right-click Assets and choose Show in Explorer.
                    2. File Explorer opens. If it shows the folder holding Assets, open Practice's folder.
                    3. Look at the folders, without changing anything.
                    4. Open Assets, then Scenes. Then close File Explorer.
                    """,
                Expected = """
                    The Practice folder holds Assets, Library, Packages and ProjectSettings, and a few more, such as Logs and UserSettings. Assets holds a Scenes folder, with SampleScene inside it.
                    """,
                Troubleshooting = """
                    - Show in Explorer isn't there: you right-clicked outside the panel. Right-click the word Assets itself.
                    - Names show no endings, so you can't see .unity: in File Explorer's View menu, turn on file name extensions.
                    - You changed something there by accident: undo it in File Explorer straight away, with Ctrl+Z.
                    """,
            },
            new PcTask
            {
                Id = "5.1.3.pc3",
                Title = "Rename the scene, and save it",
                Steps = """
                    1. In the panel at the bottom, open Assets, then Scenes.
                    2. Click SampleScene once, then press F2, or right-click it and choose Rename.
                    3. Type Woods and press Enter.
                    4. Press Ctrl+S to save the scene.
                    """,
                Expected = """
                    The Scenes folder holds Woods, and the top line of the list on the left now says Woods.
                    """,
                Troubleshooting = """
                    - Typing the name did nothing: click the scene once to select it before pressing F2.
                    - You renamed the Scenes folder instead: rename it back to Scenes, then open it and rename the scene inside.
                    - You renamed it in File Explorer: rename it back there, then do it in Unity.
                    """,
            },
            new PcTask
            {
                Id = "5.1.3.pc4",
                Title = "Close the project and open it again",
                Steps = """
                    1. Choose File > Exit to close Unity. If it asks about saving, choose Save.
                    2. In Unity Hub, click Projects, then click Practice.
                    """,
                Expected = """
                    Unity opens Practice, with Woods open as you left it.
                    """,
                Troubleshooting = """
                    - The Hub asks which version to open it with: choose the one you made it with. A different one could change the project.
                    - Practice isn't in the Hub's list: click the arrow beside Add (or Add, then Add project from disk) and choose the Practice folder.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is a Unity project?",
                null,
                ["A folder holding everything one game is made of: its assets, its packages and its settings", "One scene of a game", "A single C# file", "The Unity app itself"],
                0,
                "One project holds one whole game. Its scenes, scripts and pictures are assets inside it."),
            new QuizQuestion(
                "Where does your own work go in a project?",
                null,
                ["In the Assets folder", "In the Library folder", "In the ProjectSettings folder", "Anywhere, as long as Unity is closed"],
                0,
                "Assets holds everything you make. Library is Unity's own working files, rebuilt whenever Unity likes."),
            new QuizQuestion(
                "What is a scene?",
                null,
                ["One part of a game, such as the title screen or a town, holding the things in it, saved as an asset", "The window where the player sees the game", "A folder of scripts", "Another name for a project"],
                0,
                "A game is split into scenes, and each scene is saved as an asset ending .unity."),
            new QuizQuestion(
                "You delete a project's Library folder while Unity is closed. What happens when you open the project?",
                null,
                ["Unity imports every asset again and rebuilds Library, which takes a while", "The project is lost", "Every scene is empty", "Unity refuses to open it"],
                0,
                "Library only holds what Unity makes from your assets, so it can always be made again."),
            new QuizQuestion(
                "Why rename assets inside Unity rather than in File Explorer?",
                null,
                ["Unity keeps track of every asset, and can lose track when files change behind its back", "File Explorer can't rename files", "Renaming in Unity makes the file smaller", "Unity only reads files it named itself"],
                0,
                "When Unity does the renaming, it keeps everything that points at the asset correct."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.3.c1", "What is a Unity project?", "A folder holding everything one game is made of: its assets, its packages and its settings."),
            new RecapCard("5.1.3.c2", "What is an asset?", "A file a Unity game is made from, such as a script, a scene or a picture, kept in the project's Assets folder."),
            new RecapCard("5.1.3.c3", "What is a scene?", "One part of a game, such as the title screen or a town, holding the things that are in it. It's saved as an asset ending .unity."),
            new RecapCard("5.1.3.c4", "What is the Library folder?", "Unity's own working files, made from your assets. Unity rebuilds it when it needs to, so you never change it."),
        ],
    };

    private static LessonContent TheEditorsWindows() => new()
    {
        LessonId = "5.1.4",
        Concept = """
            The **Unity Editor** is Unity's app for making a game: windows to build scenes, change values and play the game as you work on it. It's what opened when you created Practice. At first it's a wall of panels, but each has one job, and five of them do almost everything.

            They all work with game objects. A **game object** is a thing in a Unity scene, such as a hero, a door or a menu. On its own it's only a name and a place, until you add parts that do something. Everything in a Unity scene is a game object: Main Camera is one, Global Light 2D is one, and Emberfall's scrolling log and buttons will be game objects too.

            Think of a puppet theatre, seen from backstage. There's a list of every puppet on its hook, the stage where you arrange them, a peephole showing what the audience sees, a card describing whichever puppet you're holding, and the cupboard where everything is stored. Unity's five windows are those five things.

            **The five windows.** This is where Unity puts them at first:

            - The **Hierarchy**, on the left: the game objects in the open scene, one a line, with objects inside others indented under them. The scene's name is at the top.
            - The **Scene view**, in the middle: where you arrange the scene's game objects as you build it. The player never sees it.
            - The **Game view**, a tab beside the Scene view: the game as the player will see it, through the camera.
            - The **Inspector**, on the right: the selected game object's parts and their values, which you can change there. Click a game object in the Hierarchy, and the Inspector shows it.
            - The **Project window**, at the bottom: the project's assets as folders and files, the same as the Assets folder on disk.

            Beside the Project window is a tab called Console, which lesson 5.1.7 is about. Across the top runs the toolbar, with the Play button in the middle, which the next lesson is about.

            **Making a game object.** In the Hierarchy, click the + at the top left and choose Create Empty. A game object called GameObject appears in the list, selected. Press F2 to rename it.

            **What the Inspector shows.** For an empty game object: its name at the top, and under it a part called Transform, which holds where it is in the scene, its position. That's what "only a name and a place" means. From lesson 5.1.6, your scripts are parts too.

            **Objects inside objects.** Drag one game object onto another in the Hierarchy, and it moves inside it, indented under it. A camp can hold its campfire and its tent, so they're found, moved and switched off together. Unit 5.3 makes much more of this.

            **The rules:**

            1. Select in the Hierarchy; change in the Inspector.
            2. The Hierarchy shows what's in the scene; the Project window shows the files. A scene's game objects aren't files: they're saved inside the scene's asset.
            3. Every window can be moved by dragging its tab, closed, and opened again from the Window menu.

            **Common mistakes:**

            - Selecting an asset in the Project window and wondering why the Inspector shows a file, not a game object. The Inspector shows whatever you clicked last.
            - Losing a window. Open it again from the Window menu, such as Window > General > Inspector, or put every window back where it started with Window > Layouts > Default.
            - Dragging a game object onto the wrong one, so it ends up inside it. Drag it back out, onto an empty part of the Hierarchy.
            """,
        UnderTheHood = """
            **Why game objects are so plain.** Unity doesn't have a Torch class that inherits from a Thing class. A torch is a plain game object with a few parts added: one that gives light, one that's your script. Building things from parts they hold, rather than from families of classes, is composition over inheritance (lesson 2.19.6), and Unity is built on it. Unit 5.3 gives the parts their proper name.

            **Two views of one scene.** The Scene view and the Game view show the same scene. The Scene view has its own viewpoint, which you move around freely while you work, and it shows helpers the player never sees, such as a camera's outline. The Game view looks only through the scene's camera, so what it shows is what the player gets.

            **Where it's saved.** When you save a scene, Unity writes every game object in its Hierarchy into the scene's asset, with every value the Inspector shows. Open the scene again, and Unity builds the same game objects from that file.
            """,
        Examples =
        [
            new WorkedExample(
                "A hierarchy, printed",
                """
                using Sharpen.Engine;

                Thing camp = new Thing("Camp");
                Thing tent = new Thing("Tent");
                camp.Inside.Add(new Thing("Campfire"));
                camp.Inside.Add(tent);
                tent.Inside.Add(new Thing("Bedroll"));

                Show(camp, 0);
                Show(new Thing("Main Camera"), 0);

                void Show(Thing thing, int depth)
                {
                    Debug.Log(new string(' ', depth * 2) + thing.Name);
                    foreach (Thing inner in thing.Inside)
                    {
                        Show(inner, depth + 1);
                    }
                }

                class Thing(string name)
                {
                    public string Name { get; } = name;
                    public List<Thing> Inside { get; } = [];
                }
                """,
                """
                This prints:

                ```text
                Camp
                  Campfire
                  Tent
                    Bedroll
                Main Camera
                ```

                This isn't Unity: Thing is a plain class of your own, a name and a list of the things inside it. But Show prints it the way the Hierarchy lists game objects. It logs a thing's name with two spaces for every level it's nested, then calls itself for each thing inside (recursion, unit 1.14), one level deeper.

                **Try this:** add a Lantern inside the Tent. It's printed under Bedroll, four spaces in.
                """),
            new WorkedExample(
                "The Inspector: one thing's values",
                """
                using Sharpen.Engine;

                Thing campfire = new Thing("Campfire", 4, 0);
                Inspect(campfire);

                campfire.X = 6;
                campfire.Name = "Bonfire";
                Inspect(campfire);

                void Inspect(Thing thing)
                {
                    Debug.Log($"Name: {thing.Name}");
                    Debug.Log($"Position: ({thing.X}, {thing.Y})");
                }

                class Thing(string name, int x, int y)
                {
                    public string Name { get; set; } = name;
                    public int X { get; set; } = x;
                    public int Y { get; set; } = y;
                }
                """,
                """
                This prints:

                ```text
                Name: Campfire
                Position: (4, 0)
                Name: Bonfire
                Position: (6, 0)
                ```

                A game object with nothing added is little more than this: a name and a place. Inspect shows its values the way the Inspector does. Changing X is what dragging it in the Scene view does, and changing Name is what typing in the Inspector's name box does.

                **Try this:** give Thing a bool IsLit, and have Inspect show it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Show("Woods", 0);
                Show("Camp", 1);
                Show("Campfire", 2);
                Show("Main Camera", 1);

                void Show(string name, int depth)
                {
                    Debug.Log(new string('-', depth) + name);
                }
                """,
                "What does the third line it prints look like?",
                ["--Campfire", "Campfire", "-Campfire", "--Camp"],
                0,
                "Show puts one dash in front for every level. Campfire is shown at depth 2, so it gets two."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string selected = "Main Camera";
                selected = "Campfire";
                Debug.Log($"Inspector: {selected}");
                """,
                "Like the Inspector, this shows whatever was selected last. What does it print?",
                ["Inspector: Campfire", "Inspector: Main Camera", "Inspector: Main Camera, Campfire", "Inspector: selected"],
                0,
                "The second assignment replaces the first, so selected holds Campfire when it's logged."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.1.4.pc1",
                Title = "Find the five windows",
                Steps = """
                    1. Open Practice from Unity Hub. Woods is open.
                    2. On the left, find the Hierarchy: Woods at the top, with Main Camera and Global Light 2D under it.
                    3. In the middle, find the Scene view's tab, Scene, and beside it the Game view's, Game. Click Game, then Scene again.
                    4. Click Main Camera in the Hierarchy. On the right, the Inspector shows it.
                    5. At the bottom, find the Project window, with Assets in it, and beside it the Console tab.
                    """,
                Expected = """
                    You've found all five. With Main Camera selected, the Inspector's top line says Main Camera, and under it are its parts, starting with Transform.
                    """,
                Troubleshooting = """
                    - Your windows aren't where this says: choose Window > Layouts > Default to put them back where they start.
                    - The Inspector is empty: nothing is selected. Click a game object in the Hierarchy.
                    - A window is missing: open it from the Window menu, such as Window > General > Hierarchy.
                    """,
            },
            new PcTask
            {
                Id = "5.1.4.pc2",
                Title = "Make a game object",
                Steps = """
                    1. In the Hierarchy, click the + at the top left and choose Create Empty.
                    2. A game object called GameObject appears, selected. Press F2, type Campfire, and press Enter.
                    3. Look at the Inspector: the name box at the top says Campfire, and under it is Transform.
                    4. Press Ctrl+S to save the scene.
                    """,
                Expected = """
                    The Hierarchy lists Campfire under Woods, with Main Camera and Global Light 2D. With Campfire selected, the Inspector shows Campfire and its Transform.
                    """,
                Troubleshooting = """
                    - F2 did nothing: click the game object in the Hierarchy first, then press F2. Or right-click it and choose Rename.
                    - You made something other than an empty game object, such as a sprite: select it, press Delete, and use Create Empty.
                    """,
            },
            new PcTask
            {
                Id = "5.1.4.pc3",
                Title = "Put game objects inside another",
                Steps = """
                    1. Make another empty game object, and name it Camp.
                    2. Drag Campfire onto Camp in the Hierarchy, and let go.
                    3. Right-click Camp and choose Create Empty. Name the new game object Tent.
                    4. Click the small arrow beside Camp to fold it up, then again to open it.
                    5. Press Ctrl+S.
                    """,
                Expected = """
                    The Hierarchy shows Camp with Campfire and Tent indented under it. Folding Camp hides them, and opening it shows them again. Main Camera and Global Light 2D aren't indented.
                    """,
                Troubleshooting = """
                    - Campfire landed between two lines instead of on Camp: drag it again, and let go when Camp itself is highlighted.
                    - Tent isn't indented under Camp: drag it onto Camp.
                    - Everything went inside Main Camera: drag each one back out onto an empty part of the Hierarchy.
                    """,
            },
            new PcTask
            {
                Id = "5.1.4.pc4",
                Title = "Lose a window, and get it back",
                Steps = """
                    1. Right-click the Inspector's tab and choose Close Tab.
                    2. Open it again with Window > General > Inspector.
                    3. Drag the Game view's tab next to the Hierarchy's, and let go.
                    4. Choose Window > Layouts > Default.
                    """,
                Expected = """
                    The Inspector comes back after step 2. After step 4, every window is back where it started: Hierarchy on the left, Scene and Game in the middle, Inspector on the right, Project and Console at the bottom.
                    """,
                Troubleshooting = """
                    - The Inspector opened as a separate floating window: drag it by its tab back to the right-hand side, or use Window > Layouts > Default.
                    - A dragged tab ended up somewhere odd: that's fine. Window > Layouts > Default always puts things back.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "Which window lists the game objects in the open scene?",
                null,
                ["The Hierarchy", "The Project window", "The Game view", "The Inspector"],
                0,
                "The Hierarchy lists the scene's game objects. The Project window lists the project's files."),
            new QuizQuestion(
                "You want to rename the Campfire game object. Where do you do it?",
                null,
                ["Select it in the Hierarchy, then change its name there with F2 or in the Inspector's name box", "In the Project window", "In the Game view", "In File Explorer"],
                0,
                "Select in the Hierarchy, change in the Inspector, or rename it straight in the Hierarchy."),
            new QuizQuestion(
                "What's the difference between the Scene view and the Game view?",
                null,
                ["The Scene view is where you arrange the scene; the Game view shows what the player sees, through the camera", "The Scene view is for 2D and the Game view for 3D", "The Game view is for building and the Scene view for playing", "There's none: they're two names for one window"],
                0,
                "Both show the same scene. The Scene view is your workbench; the Game view is the player's view."),
            new QuizQuestion(
                "What is a game object with nothing added to it?",
                null,
                ["Only a name and a place in the scene", "Nothing: it isn't in the scene until it has a script", "A file in the Assets folder", "A copy of the camera"],
                0,
                "Every game object has a name and a Transform, which holds where it is. Parts added to it make it do something."),
            new QuizQuestion(
                "Which window shows the project's assets, as folders and files?",
                null,
                ["The Project window", "The Hierarchy", "The Inspector", "The Scene view"],
                0,
                "The Project window shows the Assets folder, the same files you saw in File Explorer."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.4.c1", "What is a game object?", "A thing in a Unity scene, such as a hero, a door or a menu. On its own it's only a name and a place, until you add parts that do something."),
            new RecapCard("5.1.4.c2", "What do the Hierarchy and the Inspector show?", "The Hierarchy lists the open scene's game objects; the Inspector shows the selected one's parts and values, which you can change."),
            new RecapCard("5.1.4.c3", "Scene view or Game view: which shows what the player sees?", "The Game view, through the camera. The Scene view is where you arrange the scene as you build it."),
            new RecapCard("5.1.4.c4", "How do you make an empty game object?", "In the Hierarchy, click + and choose Create Empty, then press F2 to name it."),
        ],
    };

    private static LessonContent PlayMode() => new()
    {
        LessonId = "5.1.5",
        Concept = """
            Building a scene is half the work. The other half is trying it, again and again, as you go. The Unity Editor has two modes for that.

            **Play mode** is the Unity Editor running your game. Changes you make to the scene while it plays are undone when you stop. **Edit mode** is the Unity Editor while the game isn't running, where the changes you make to a scene are kept.

            **Why you'd want it.** You'll try Emberfall hundreds of times while you build it. Making a finished game each time would take minutes; pressing Play takes a moment. Play, try it, stop, change something, Play again.

            Think of a dress rehearsal. During it, the actors use the real stage and props, and anything can be tried. When it ends, the stagehands put the stage back exactly as it was set before. Changes to the set are made between rehearsals, and written into the stage manager's plan.

            **The Play buttons.** They sit in the middle of the toolbar, at the top of the Editor:

            - Play enters Play mode. Press it again to stop, and you're back in Edit mode. Ctrl+P does the same.
            - Pause freezes the game. Press it again, and the game carries on.
            - Step, while the game is paused, moves it on by one small step, called a frame (unit 5.4 explains frames).

            **What changes in Play mode.** The Play button is lit, the Game view shows the running game, and the rest of the Editor is tinted darker to remind you that you're playing. The game objects in the scene come to life: from the next lesson, that means your scripts run.

            **The trap.** In Play mode you can still change things: rename a game object, type a new value into the Inspector. It looks as if it worked. Then you stop, and it's gone: Unity puts the scene back as it was when you pressed Play. Everyone who uses Unity loses work this way at least once. When you find a value you like while playing, note it down, stop, and set it again in Edit mode.

            **Edit mode keeps changes, until you close without saving.** A scene with changes that aren't saved has a * after its name at the top of the Hierarchy, such as Woods*. Ctrl+S saves it, and the * goes.

            **The rules:**

            1. Build in Edit mode; try it in Play mode.
            2. Before changing anything, check which mode you're in: is the Play button lit?
            3. Changes made in Play mode are undone when you stop.
            4. Save in Edit mode, with Ctrl+S, whenever the scene's name has a *.

            **Common mistakes:**

            - Building for ten minutes in Play mode, then stopping. Make the tint strong, so you notice: this lesson's PC tasks show how.
            - Pressing Pause, forgetting, and pressing Play: the game starts paused, and seems to do nothing. Look at the Pause button.
            - Expecting Play mode to save the scene. Only Ctrl+S, in Edit mode, does.
            """,
        UnderTheHood = """
            **How the undo works.** When you press Play, Unity keeps a copy of the scene as it is. The game then runs on the scene, changing whatever it likes: a torch burns down, a door opens, you rename something. When you stop, Unity throws all that away and puts the copy back. That's how a game can change everything while it plays, and leave your work untouched.

            **Edit mode isn't saved yet either.** The changes you make in Edit mode are kept in the Editor, not on the disk. Only saving writes them into the scene's asset. Close Unity without saving, and they're gone too, which is why Unity asks first.

            **Play mode isn't the finished game.** It runs inside the Editor, which lets you watch the Hierarchy and Inspector while the game plays, at the cost of some speed. A built game runs on its own, the way players will run it. Emberfall gets built much later; until then, Play mode is how you'll try everything.
            """,
        Examples =
        [
            new WorkedExample(
                "Playing on a copy",
                """
                using Sharpen.Engine;

                Campfire saved = new Campfire("Campfire", 3);
                Debug.Log($"Edit mode: {saved}");

                Campfire playing = saved with { Logs = 10 };
                Debug.Log($"Play mode: {playing}");

                Debug.Log($"After stopping: {saved}");

                record Campfire(string Name, int Logs);
                """,
                """
                This prints:

                ```text
                Edit mode: Campfire { Name = Campfire, Logs = 3 }
                Play mode: Campfire { Name = Campfire, Logs = 10 }
                After stopping: Campfire { Name = Campfire, Logs = 3 }
                ```

                A record (lesson 2.12.1) writes its own ToString, which is why its values appear in the line. `with` (lesson 2.12.3) makes a copy with one value changed, and leaves the original alone. That's Play mode in a nutshell: the game changes a copy, and when you stop, the scene you saved is still the one you had.

                **Try this:** change the Name in the copy too. The line after stopping still says Campfire.
                """),
            new WorkedExample(
                "Edit mode and Play mode, as a class",
                """
                using Sharpen.Engine;

                Workbench editor = new Workbench("Campfire");
                editor.Rename("Bonfire");
                editor.Play();
                editor.Rename("Beacon");
                editor.Stop();
                Debug.Log($"Kept: {editor.Name}");

                class Workbench(string name)
                {
                    private string _beforePlay = name;
                    private bool _playing;

                    public string Name { get; private set; } = name;

                    public void Play()
                    {
                        _beforePlay = Name;
                        _playing = true;
                        Debug.Log("Play mode");
                    }

                    public void Stop()
                    {
                        Name = _beforePlay;
                        _playing = false;
                        Debug.Log("Edit mode");
                    }

                    public void Rename(string newName)
                    {
                        Name = newName;
                        Debug.Log(_playing ? $"Renamed to {newName}, until you stop" : $"Renamed to {newName}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Renamed to Bonfire
                Play mode
                Renamed to Beacon, until you stop
                Edit mode
                Kept: Bonfire
                ```

                Workbench keeps the name it had when Play was pressed. Renaming works the same in both modes, but Stop puts the saved name back, so the rename made in Edit mode, Bonfire, is kept, and the one made while playing, Beacon, isn't.

                **Try this:** move `editor.Rename("Bonfire");` to just after `editor.Play();`. Now neither rename is kept.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Lantern saved = new Lantern("Lantern", false);
                Lantern playing = saved with { Lit = true };
                Debug.Log(playing.Lit);
                Debug.Log(saved.Lit);

                record Lantern(string Name, bool Lit);
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "False, then True"],
                0,
                "with makes a copy with Lit changed. The copy's Lit is true, and the original, like a scene after Play mode, still has false."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string name = "Tent";
                string beforePlay = name;

                name = "Old Tent";
                name = beforePlay;
                Debug.Log(name);
                """,
                "The first change is made in Play mode, and the line after it is pressing Stop. What does this print?",
                ["Tent", "Old Tent", "beforePlay", "Tent, then Old Tent"],
                0,
                "beforePlay kept the name from before Play. Stopping puts it back, so the change made while playing is gone."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.1.5.pc1",
                Title = "Enter Play mode and leave it",
                Steps = """
                    1. Open Practice. Woods is open.
                    2. Press the Play button in the middle of the toolbar.
                    3. Look at the Editor: the Play button, the Game view and the colour of everything else.
                    4. Press the Play button again to stop.
                    5. Try it once more with Ctrl+P, twice.
                    """,
                Expected = """
                    While playing, the Play button is lit, the Game view shows the camera's empty view (there's nothing in the scene to see yet), and the rest of the Editor is tinted. When you stop, the tint goes and the Play button isn't lit.
                    """,
                Troubleshooting = """
                    - Nothing seems to happen: look at the Play button. If it's lit, you're playing; a scene with nothing in it just looks the same.
                    - The Game view doesn't come to the front: click its tab.
                    - Unity says there are compiler errors to fix first: that comes up once you have scripts, from the next lesson. Fix the errors in the Console window.
                    """,
            },
            new PcTask
            {
                Id = "5.1.5.pc2",
                Title = "Lose a change on purpose",
                Steps = """
                    1. Press Play.
                    2. In the Hierarchy, open Camp and click Campfire. In the Inspector's name box, change its name to Bonfire, and press Enter.
                    3. Check the Hierarchy: it says Bonfire.
                    4. Press Play to stop.
                    5. Now, in Edit mode, rename Tent to Old Tent in the same way.
                    6. Look at the top of the Hierarchy, then press Ctrl+S, and look again.
                    """,
                Expected = """
                    After stopping, the Hierarchy says Campfire again: the rename made in Play mode is gone. Old Tent stays. After step 5 the top of the Hierarchy says Woods*, and after Ctrl+S it says Woods.
                    """,
                Troubleshooting = """
                    - Campfire stayed Bonfire: you weren't in Play mode when you renamed it. Check the Play button is lit, and try again.
                    - You can't find Campfire: click the arrow beside Camp to open it.
                    - There's no *: the scene was already saved. Change something in Edit mode, and it appears.
                    """,
            },
            new PcTask
            {
                Id = "5.1.5.pc3",
                Title = "Make Play mode impossible to miss",
                Steps = """
                    1. Make sure you're in Edit mode.
                    2. Choose Edit > Preferences, and click Colors on the left.
                    3. Find Playmode Tint, click its colour, and choose a strong one, such as a light red.
                    4. Close Preferences, and press Play.
                    5. Press Play again to stop.
                    """,
                Expected = """
                    While playing, everything outside the Game view is tinted the colour you chose. When you stop, the tint goes. The setting is kept for every project on this PC.
                    """,
                Troubleshooting = """
                    - Colors isn't on the left: scroll the list of sections in Preferences.
                    - The tint is hard to see: pick a stronger colour, or a darker one if you use a dark theme.
                    - On a Mac, Preferences is under Unity > Settings instead.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "You change a value in the Inspector while the game is playing, then stop. What happens to the change?",
                null,
                ["It's undone: Unity puts the scene back as it was when you pressed Play", "It's kept, and saved with the scene", "It's kept until you close Unity", "Unity asks whether to keep it"],
                0,
                "Changes made in Play mode are temporary. Note the value, stop, and set it again in Edit mode."),
            new QuizQuestion(
                "How can you tell you're in Play mode?",
                null,
                ["The Play button is lit and the Editor is tinted", "The Hierarchy is empty", "The scene's name has a * after it", "The Project window turns grey"],
                0,
                "The lit Play button and the Playmode Tint are the signs. The * means the scene has changes that aren't saved."),
            new QuizQuestion(
                "The top of the Hierarchy says Woods*. What does the * mean?",
                null,
                ["The scene has changes that aren't saved yet", "The scene is playing", "The scene has an error", "The scene is the first one in the project"],
                0,
                "Ctrl+S in Edit mode saves the scene, and the * goes."),
            new QuizQuestion(
                "What does the Step button do?",
                null,
                ["While the game is paused, it moves it on by one frame", "It saves the scene", "It stops Play mode", "It runs the game twice as fast"],
                0,
                "Pause freezes the game; Step moves it on by one small step at a time, so you can watch closely."),
            new QuizQuestion(
                "Which mode do you build a scene in?",
                null,
                ["Edit mode, where changes are kept", "Play mode, so you see it running", "Either: they keep changes the same way", "Pause mode"],
                0,
                "Build in Edit mode and save; use Play mode to try what you've built."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.5.c1", "What is Play mode?", "The Unity Editor running your game. Changes you make to the scene while it plays are undone when you stop."),
            new RecapCard("5.1.5.c2", "What is Edit mode?", "The Unity Editor while the game isn't running, where the changes you make to a scene are kept. Save them with Ctrl+S."),
            new RecapCard("5.1.5.c3", "What does a * after the scene's name mean?", "The scene has changes that aren't saved. Ctrl+S, in Edit mode, saves them."),
            new RecapCard("5.1.5.c4", "How do you make Play mode easy to notice?", "Set a strong Playmode Tint in Edit > Preferences > Colors."),
        ],
    };

    private static LessonContent YourFirstScript() => new()
    {
        LessonId = "5.1.6",
        Concept = """
            A game object on its own has a name and a place, and does nothing. To make it do something, you give it a script.

            A **script** is a C# class Unity runs as part of a game: one that inherits MonoBehaviour, put on a game object to give it behaviour. **MonoBehaviour** is the Unity class every script inherits from, so Unity can put it on a game object and call its methods, such as Start.

            **Why you'd want it.** Everything Emberfall does, it does through scripts: one shows the story in the log, one answers a button, one works out a fight. A script is where your C# meets the game.

            Think back to the puppet theatre. A game object is a puppet on its hook. A script is the hand inside it: the same puppet does nothing at all until a hand makes it move.

            **Your first script, in Unity:**

            ```
            using UnityEngine;

            public class Greeter : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log("Hello from Emberfall!");
                }
            }
            ```

            You make it in the Project window, put it on a game object by dragging it there, and press Play. The Console window shows `Hello from Emberfall!`. This lesson's PC tasks walk you through it.

            **The same on your phone:**

            ```
            using Sharpen.Engine;

            new GameObject("Greeter").AddComponent<Greeter>();
            Application.Run();

            public class Greeter : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log("Hello from Emberfall!");
                }
            }
            ```

            ```text
            Hello from Emberfall!
            ```

            **The script, piece by piece:**

            - `public class Greeter : MonoBehaviour` is a class of your own that inherits from MonoBehaviour (lesson 2.8.1). Inheriting is what makes Greeter a script: something Unity can put on a game object and run.
            - `void Start()` is a method Unity calls once, when the game starts, before the script does anything else. You never call it yourself. It doesn't override anything either: Unity finds it by its name, Start, and unit 5.4 shows how.
            - Start has no access modifier, so it's private (lesson 2.2.1). Unity can call it all the same.
            - Inside it is Debug.Log, from lesson 5.1.1.

            **The two lines at the top are for the phone.** Sharpen has no editor to build the scene in, so the program builds it in code, doing what you do by hand in Unity:

            - `new GameObject("Greeter")` makes a game object called Greeter in the scene: what Create Empty and a rename do in the Hierarchy.
            - `.AddComponent<Greeter>()` puts a Greeter script on that game object: what dragging the script onto it does. Unit 5.3 explains the name.
            - `Application.Run();` stands for pressing Play. It runs the game, which calls each script's Start, and it returns once nothing is left that could run: here, as soon as Greeter's Start is done.

            In Unity there are no such lines. The scene you saved already holds the game object with its script, and the Play button runs it. So a phone program has three parts: `using Sharpen.Engine;`, the lines that build the scene and run it, and the scripts. At the PC you keep only the scripts, with `using UnityEngine;` at the top.

            **The rules:**

            1. A script is a class that inherits MonoBehaviour.
            2. Unity calls Start once, when the game starts. You don't call it.
            3. Spell it exactly Start. A method called start is just a method nobody calls.
            4. A script does nothing until it's on a game object in the scene.
            5. In Unity, a script's file and its class have the same name: Greeter.cs holds class Greeter. Unity names the class after the file when it makes it.

            **Common mistakes:**

            - Leaving out `: MonoBehaviour`. On the phone, AddComponent refuses the class: **CS0311**, The type 'Greeter' cannot be used as type parameter 'T' in the generic type or method 'GameObject.AddComponent<T>()'. In Unity, the script can't be put on a game object.
            - Writing `void start()`. There's no error, and nothing happens.
            - Forgetting `Application.Run();` on the phone. The game never plays, so Start never runs, and nothing is logged.
            - Making a script with `new Greeter()`, or calling Start yourself. Unity makes scripts and calls Start for you; unit 5.4 explains why.
            """,
        UnderTheHood = """
            **What pressing Play does.** Unity builds the scene's game objects from the scene's asset, and for every script on them it makes an instance of the script's class (lesson 2.1.3): Greeter on the Greeter game object becomes one Greeter object. Then, before the game moves on, it calls Start on each of them. Every game object carrying Greeter gets a Greeter instance of its own, so two game objects with Greeter mean two Starts.

            **What the phone's lines do.** `new GameObject` adds a game object to Sharpen Engine's scene. AddComponent makes a Greeter instance and puts it on that game object, the way Unity does when the scene loads. Application.Run then plays the game a frame at a time (unit 5.4 explains frames). In its first frame, it calls Start on every script that hasn't started. A script with only Start has nothing left to do after that, so Run returns, and the program ends.

            **More than one script.** Unity calls every script's Start once, but between different scripts it doesn't promise an order; unit 5.4 comes back to that. Sharpen Engine calls them in the order their game objects were made, so on the phone the order is always the same.
            """,
        Examples =
        [
            new WorkedExample(
                "Your first script",
                """
                using Sharpen.Engine;

                new GameObject("Greeter").AddComponent<Greeter>();
                Application.Run();

                public class Greeter : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Hello from Emberfall!");
                    }
                }
                """,
                """
                This prints `Hello from Emberfall!`.

                The first statement makes a game object called Greeter and puts a Greeter script on it. Application.Run plays the game: it calls Greeter's Start, which logs the line, and then, with nothing left to run, it returns.

                Nothing in the program calls Start. Delete `Application.Run();` and run it again: nothing is logged, because the game never plays. Put it back.

                **Try this:** rename Start to start, with a small s, and run it. No error, and no line: Unity's name is Start, exactly.
                """),
            new WorkedExample(
                "Start can do anything a method can",
                """
                using Sharpen.Engine;

                new GameObject("Blacksmith").AddComponent<Blacksmith>();
                Application.Run();

                public class Blacksmith : MonoBehaviour
                {
                    void Start()
                    {
                        string[] wares = ["iron sword", "oak shield", "leather cap"];
                        Debug.Log("The blacksmith shows you her wares:");
                        foreach (string ware in wares)
                        {
                            Debug.Log($"- {ware}");
                        }

                        Debug.Log(Describe(wares.Length));
                    }

                    private string Describe(int count) => count > 2 ? "A full rack today." : "Slim pickings.";
                }
                """,
                """
                This prints:

                ```text
                The blacksmith shows you her wares:
                - iron sword
                - oak shield
                - leather cap
                A full rack today.
                ```

                Start is an ordinary method: it has variables, a loop and a call to another method of the script. A script is an ordinary class too, so it can have methods of its own, such as Describe, which Unity knows nothing about: only Start's name is special.

                **Try this:** take the leather cap out of the array. The last line becomes `Slim pickings.`
                """),
            new WorkedExample(
                "One script on two game objects",
                """
                using Sharpen.Engine;

                new GameObject("Left Torch").AddComponent<Torch>();
                new GameObject("Right Torch").AddComponent<Torch>();
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("A torch flickers into life.");
                    }
                }
                """,
                """
                This prints the same line twice:

                ```text
                A torch flickers into life.
                A torch flickers into life.
                ```

                One script class, put on two game objects, means two Torch instances, and each gets its own Start. In Unity it's the same: drag Torch onto two game objects, and both light.

                **Try this:** add a third torch. A third line appears.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Watchman").AddComponent<Watchman>();
                Application.Run();

                public class Watchman : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("The watch begins.");
                        Debug.Log("All quiet.");
                    }
                }
                """,
                "What does this print?",
                ["The watch begins., then All quiet.", "Nothing: nothing calls Start", "All quiet., then The watch begins.", "Watchman"],
                0,
                "Application.Run plays the game, and the game calls Start once. Its two lines run in order."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Bell").AddComponent<Bell>();
                Debug.Log("Setting the scene.");
                Application.Run();

                public class Bell : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Dong.");
                    }
                }
                """,
                "What does this print?",
                ["Setting the scene., then Dong.", "Dong., then Setting the scene.", "Only Dong.", "Only Setting the scene."],
                0,
                "AddComponent only puts the script on the game object. Start runs when the game plays, which is Application.Run, after the second line."),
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
                }
                """,
                "What does this print?",
                ["Nothing, and there's no error", "Hear ye!", "An error: CS0103", "Hear ye! twice"],
                0,
                "start with a small s is a method of the class, but not one Unity calls. C# is happy, so there's no error, and nothing runs it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.1.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Change the greeting",
                Prompt = """
                    This is the program from the lesson. Change the script so its Start logs this instead:

                    ```text
                    The campfire crackles.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Greeter").AddComponent<Greeter>();
                    Application.Run();

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Hello from Emberfall!");
                        }
                    }
                    """,
                ExpectedOutput = "The campfire crackles.",
                MustContain = [": MonoBehaviour", "Application.Run();"],
                Hint = "Only the string inside Start's Debug.Log changes.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Greeter").AddComponent<Greeter>();
                    Application.Run();

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The campfire crackles.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The innkeeper's welcome",
                Prompt = """
                    Write a whole program with a script called `Innkeeper`, on a game object called `Innkeeper`. Its Start logs:

                    ```text
                    Welcome to the Sleeping Fox.
                    ```
                    """,
                ExpectedOutput = "Welcome to the Sleeping Fox.",
                MustContain = [": MonoBehaviour", "AddComponent<Innkeeper>()", "Application.Run();", "void Start()"],
                Hint = "Three parts: the using line; the line that makes the game object and adds the script, then Application.Run(); and the class, inheriting MonoBehaviour, with Start.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Innkeeper").AddComponent<Innkeeper>();
                    Application.Run();

                    public class Innkeeper : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to the Sleeping Fox.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.6.e3",
                Tier = ExerciseTier.Core,
                Title = "The merchant's price",
                Prompt = """
                    Write a program with a script called `Merchant`. Its Start declares `int price = 12;`, then logs two lines, the second built from the variable:

                    ```text
                    The merchant spreads out her wares.
                    A lantern costs 12 gold.
                    ```
                    """,
                ExpectedOutput = "The merchant spreads out her wares.\nA lantern costs 12 gold.",
                MustContain = ["AddComponent<Merchant>()", "Application.Run();", "{price}"],
                MustNotContain = ["12 gold"],
                Hint = "Start holds the variable and both Debug.Log lines. Put {price} in a $ string for the second.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Merchant").AddComponent<Merchant>();
                    Application.Run();

                    public class Merchant : MonoBehaviour
                    {
                        void Start()
                        {
                            int price = 12;
                            Debug.Log("The merchant spreads out her wares.");
                            Debug.Log($"A lantern costs {price} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Two torches",
                Prompt = """
                    This puts a Torch script on one game object. Put the same script on a second game object, called `Right Torch`, so the game logs:

                    ```text
                    A torch flickers into life.
                    A torch flickers into life.
                    ```

                    Don't change the Torch class.
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Left Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("A torch flickers into life.");
                        }
                    }
                    """,
                ExpectedOutput = "A torch flickers into life.\nA torch flickers into life.",
                MustContain = ["new GameObject(\"Right Torch\").AddComponent<Torch>();"],
                Hint = "Copy the first line, change the game object's name, and keep both above Application.Run().",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Left Torch").AddComponent<Torch>();
                    new GameObject("Right Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("A torch flickers into life.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a whole program with a script called `Greeter`, on a game object called `Greeter`, whose Start logs:

                    ```text
                    Hello, Unity!
                    ```

                    If you get stuck, try the hint before looking.
                    """,
                ExpectedOutput = "Hello, Unity!",
                MustContain = [": MonoBehaviour", "AddComponent<Greeter>()", "Application.Run();", "void Start()"],
                Hint = "using line; make the game object and add the script; Application.Run(); then the class that inherits MonoBehaviour, with a method called Start.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Greeter").AddComponent<Greeter>();
                    Application.Run();

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Hello, Unity!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The herald's news",
                Prompt = """
                    Write a program with a script called `Herald`. Give it a method of its own, `Announce`, that takes a string and logs it after `Hear ye! `. Start calls Announce twice, so the game logs:

                    ```text
                    Hear ye! The market opens.
                    Hear ye! The gates close at dusk.
                    ```
                    """,
                ExpectedOutput = "Hear ye! The market opens.\nHear ye! The gates close at dusk.",
                MustContain = ["AddComponent<Herald>()", "Application.Run();", "void Announce(string", "Announce(\""],
                MustNotContain = ["Hear ye! The"],
                Hint = "Announce goes in the Herald class beside Start, with a string parameter, and logs $\"Hear ye! {news}\". Start calls it with each piece of news.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Herald").AddComponent<Herald>();
                    Application.Run();

                    public class Herald : MonoBehaviour
                    {
                        void Start()
                        {
                            Announce("The market opens.");
                            Announce("The gates close at dusk.");
                        }

                        private void Announce(string news)
                        {
                            Debug.Log($"Hear ye! {news}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The chest's gold",
                Prompt = """
                    Loot.Gold is a rule in plain C#: how much gold a chest of a level holds. Make the Chest script's Start use it to log what a level 3 chest holds:

                    ```text
                    The chest holds 11 gold.
                    ```

                    Let the rule work the number out: don't type 11.
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Chest").AddComponent<Chest>();
                    Application.Run();

                    public class Chest : MonoBehaviour
                    {
                        void Start()
                        {
                        }
                    }

                    public static class Loot
                    {
                        public static int Gold(int level) => level * 3 + 2;
                    }
                    """,
                ExpectedOutput = "The chest holds 11 gold.",
                MustContain = ["Loot.Gold(3)"],
                MustNotContain = ["11"],
                Hint = "Inside Start, log a $ string with {Loot.Gold(3)} in it.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Chest").AddComponent<Chest>();
                    Application.Run();

                    public class Chest : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The chest holds {Loot.Gold(3)} gold.");
                        }
                    }

                    public static class Loot
                    {
                        public static int Gold(int level) => level * 3 + 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest board",
                Prompt = """
                    Write a program with a script called `QuestBoard`, on a game object called `Quest Board`. Its Start keeps three quests in an array, logs how many there are, worked out from the array, and then logs each one with its number, using a for loop:

                    ```text
                    The board holds 3 quests:
                    1. Clear the rats from the cellar
                    2. Find the miller's lost ring
                    3. Light the beacon on the hill
                    ```
                    """,
                ExpectedOutput = "The board holds 3 quests:\n1. Clear the rats from the cellar\n2. Find the miller's lost ring\n3. Light the beacon on the hill",
                MustContain = ["AddComponent<QuestBoard>()", "Application.Run();", "for (", ".Length"],
                MustNotContain = ["holds 3", "1. Clear"],
                Hint = "The count is quests.Length. In the loop, the number in front is i + 1, because arrays count from 0.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Quest Board").AddComponent<QuestBoard>();
                    Application.Run();

                    public class QuestBoard : MonoBehaviour
                    {
                        void Start()
                        {
                            string[] quests = ["Clear the rats from the cellar", "Find the miller's lost ring", "Light the beacon on the hill"];
                            Debug.Log($"The board holds {quests.Length} quests:");
                            for (int i = 0; i < quests.Length; i++)
                            {
                                Debug.Log($"{i + 1}. {quests[i]}");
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
                Id = "5.1.6.pc1",
                Title = "Make the Greeter script",
                Steps = """
                    1. Open Practice. In the Project window, click the Assets folder.
                    2. Choose Assets > Create > Scripting > MonoBehaviour Script. (Right-clicking in the Project window and choosing Create > Scripting > MonoBehaviour Script does the same.)
                    3. The new script's name is ready to type over. Type Greeter and press Enter. Unity names the class after the file.
                    4. Double-click Greeter. It opens in your code editor: Visual Studio, if you installed it with Unity. Lesson 5.1.8 makes sure it's the right one.
                    5. You'll see Unity's starting code, with a Start and an Update method. Delete Update and the comment above it: unit 5.4 explains Update.
                    6. Make Start log a line, so the whole file is the code below.
                    7. Save the file with Ctrl+S, and switch back to Unity. It takes a moment to compile your script.

                    ```
                    using UnityEngine;

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Hello from Emberfall!");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Project window shows Greeter in Assets. Clicking it shows its code in the Inspector, and the Console window has no red errors.
                    """,
                Troubleshooting = """
                    - You pressed Enter before typing, so it's called NewMonoBehaviourScript: rename the file to Greeter in the Project window (F2), and change the class's name in the code to Greeter too, so they match.
                    - The Console window shows a red error: click it to read it. It's a C# compile error, with its code, such as **CS1002** for a missing ;. Compare your code with the code above.
                    - Double-clicking opened something odd, such as Notepad: type the code there for now, and save. Lesson 5.1.8 sets up your code editor properly.
                    - There's no MonoBehaviour Script in the menu: look for C# Script instead, which makes the same kind of file.
                    """,
            },
            new PcTask
            {
                Id = "5.1.6.pc2",
                Title = "Put Greeter on a game object, and play",
                Steps = """
                    1. In the Hierarchy, click + and choose Create Empty. Name the game object Greeter.
                    2. Drag the Greeter script from the Project window onto the Greeter game object in the Hierarchy, and let go.
                    3. Click the Greeter game object. In the Inspector, under Transform, is a new part: Greeter (Script).
                    4. Click the Console tab, beside the Project window.
                    5. Press Play. Then press Play again to stop.
                    6. Press Ctrl+S to save the scene with its new game object.
                    """,
                Expected = """
                    While playing, the Console window shows one line: `Hello from Emberfall!`. The Greeter game object's Inspector shows Transform and Greeter (Script).
                    """,
                Troubleshooting = """
                    - Unity says it can't add the script: fix any red errors in the Console window first, and make sure the file's name and the class's name are both Greeter.
                    - Nothing appears in the Console window: check Start is spelt with a capital S, the script is on the game object (look in the Inspector), and the file is saved.
                    - The line appears twice: Greeter is on two game objects. Click each game object and look in the Inspector, then delete the extra one.
                    - Unity won't enter Play mode: there's a compile error. Fix it first.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.1.6.d1",
                Prompt = """
                    This should log `The bell tolls.`, but it logs nothing at all, and there's no error. Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Bell Tower").AddComponent<BellTower>();
                    Application.Run();

                    public class BellTower : MonoBehaviour
                    {
                        void start()
                        {
                            Debug.Log("The bell tolls.");
                        }
                    }
                    """,
                ExpectedOutput = "The bell tolls.",
                Hint = "Unity calls one method by its name, and only that exact name. Check every letter.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bell Tower").AddComponent<BellTower>();
                    Application.Run();

                    public class BellTower : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The bell tolls.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.1.6.d2",
                Prompt = """
                    This won't build: **CS0311**, The type 'Scout' cannot be used as type parameter 'T' in the generic type or method 'GameObject.AddComponent<T>()'. Fix it so it logs:

                    ```text
                    The scout sets out at dawn.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Scout").AddComponent<Scout>();
                    Application.Run();

                    public class Scout
                    {
                        void Start()
                        {
                            Debug.Log("The scout sets out at dawn.");
                        }
                    }
                    """,
                ExpectedOutput = "The scout sets out at dawn.",
                Hint = "AddComponent only takes scripts. What does a class need, to be a script?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Scout").AddComponent<Scout>();
                    Application.Run();

                    public class Scout : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The scout sets out at dawn.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.1.6.d3",
                Prompt = """
                    This should log `The ferry casts off.`, but it logs nothing, with no error. Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Ferry").AddComponent<Ferry>();

                    public class Ferry : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The ferry casts off.");
                        }
                    }
                    """,
                ExpectedOutput = "The ferry casts off.",
                Hint = "The scene is built, but is the game ever played? What stands for pressing Play?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ferry").AddComponent<Ferry>();
                    Application.Run();

                    public class Ferry : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The ferry casts off.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a class a script Unity can put on a game object?",
                null,
                ["It inherits MonoBehaviour", "Its name ends with Script", "It has a Main method", "It's a static class"],
                0,
                "Every script inherits MonoBehaviour, Unity's base class for scripts. That's what lets Unity put it on a game object and run it."),
            new QuizQuestion(
                "Who calls a script's Start method?",
                null,
                ["Unity, once, when the game starts", "You do, from another method", "The constructor", "Nobody: it runs when the file is saved"],
                0,
                "Unity finds Start by its name and calls it once. You never call it yourself."),
            new QuizQuestion(
                "On the phone, what does Application.Run(); stand for in Unity?",
                null,
                ["Pressing Play", "Saving the scene", "Making a game object", "Opening the project"],
                0,
                "Run plays the game, calling each script's Start, as the Play button does in Unity."),
            new QuizQuestion(
                "What does this line do in Unity's terms?",
                "new GameObject(\"Guard\").AddComponent<Guard>();",
                ["Makes a game object called Guard and puts a Guard script on it, as Create Empty and dragging the script do", "Calls Guard's Start", "Makes a new script file called Guard", "Presses Play"],
                0,
                "It builds the scene in code. In Unity, you'd do the same by hand, and the scene would keep it."),
            new QuizQuestion(
                "You move a script from your phone to Unity. What changes?",
                null,
                ["using Sharpen.Engine; becomes using UnityEngine;, and the lines that build the scene and call Application.Run go", "Nothing at all", "Start must be renamed to Awake", "The class no longer inherits MonoBehaviour"],
                0,
                "The script itself stays the same. In Unity, the Editor builds the scene, and the Play button runs it."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.6.c1", "What is a script?", "A C# class Unity runs as part of a game: one that inherits MonoBehaviour, put on a game object to give it behaviour."),
            new RecapCard("5.1.6.c2", "When does Start run?", "Once, when the game starts, before the script does anything else. Unity calls it, finding it by its name."),
            new RecapCard("5.1.6.c3", "What do the phone's set-up lines stand for?", "new GameObject(...).AddComponent<T>() is making a game object and putting the script on it; Application.Run() is pressing Play."),
            new RecapCard("5.1.6.c4", "How do you make a script in Unity?", "In the Project window, Assets > Create > Scripting > MonoBehaviour Script, named after the class. Then drag it onto a game object."),
        ],
    };

    private static LessonContent TheConsole() => new()
    {
        LessonId = "5.1.7",
        Concept = """
            So far Debug.Log has been the only way to hear from a script. Unity gives it two siblings, and a window where you read them all.

            The **Console window** is the Unity Editor window that shows what Debug.Log writes, with warnings, errors and the report of every exception. It's the Console tab beside the Project window, and Window > General > Console opens it if it's closed.

            **Why you'd want it.** Unit 4.9 gave your logger levels, so the lines that matter stand out from the ones that don't (lesson 4.9.3). Unity has the same idea. When Emberfall starts and its settings are odd or its content is broken, you want the broken thing in red at the top of your attention, not lost among a hundred ordinary lines.

            Think of a ship's lookout. Most of what she calls out is routine: land ahead, gulls to port. Some calls are a warning: fog rolling in. One call makes everyone run: rocks dead ahead. The words are different, and so is how loudly she says them.

            **Three levels:**

            ```
            using Sharpen.Engine;

            new GameObject("Lantern").AddComponent<Lantern>();
            Application.Run();

            public class Lantern : MonoBehaviour
            {
                void Start()
                {
                    int oil = 2;
                    Debug.Log($"Oil left: {oil}");
                    Debug.LogWarning("The lantern is running low.");
                    Debug.LogError("The lantern has no wick.");
                }
            }
            ```

            ```text
            Oil left: 2
            The lantern is running low.
            The lantern has no wick.
            ```

            - `Debug.Log` is a message: something that happened. It's like Info in lesson 4.9.3.
            - `Debug.LogWarning` is a warning, shown in yellow with a warning sign: something odd that the game can live with, such as a setting that's unusual.
            - `Debug.LogError` is an error, shown in red: something wrong that needs fixing, such as missing content.

            Sharpen Engine prints all three as they are, with the warning in yellow and the error in red. Checks only look at the text.

            **Values with labels.** Log takes any value, but a bare 2 in the Console window tells you nothing a week later. Put the value in a $ string with a word saying what it is, as lesson 4.9.1 said: `Oil left: 2`.

            **The Console window's toolbar:**

            - Clear empties the window, apart from compile errors, which stay until you fix them. The arrow beside it has Clear on Play, which clears the window every time you press Play.
            - Collapse shows a message that repeats as one line, with a count beside it.
            - Error Pause pauses the game when a script calls Debug.LogError, so you can look at the scene as it was at that moment.
            - On the right, three buttons count the messages, warnings and errors. Click one to hide or show that kind.
            - The search box shows only the lines with what you type in them.

            **Find the line that logged it.** Click a line, and the area at the bottom shows the whole message and its stack trace: the method that logged it, and the line. Double-click it, and your code editor opens the script at that line.

            **When a script throws.** In Parts 1 to 4, an unhandled exception stopped the whole program. A game can't do that: one broken lantern shouldn't end the adventure. So when your script's Start throws an exception, Unity catches it, logs it in the Console window as an error, with the exception's class, its message and its stack trace, and the game goes on. The rest of that Start doesn't run. Other scripts carry on as if nothing happened. Sharpen Engine does the same, and logs the report's first line:

            ```text
            InvalidOperationException: The lantern has no oil.
            ```

            **The rules:**

            1. Log for what happened, LogWarning for odd but fine, LogError for wrong.
            2. Give every value a label.
            3. Read the errors first, and the first error first.
            4. An exception in Start is logged as an error, and the rest of that Start is skipped. The game going on doesn't mean all is well.

            **Common mistakes:**

            - `Debug.Warning` or `Debug.Error`: **CS0117**, 'Debug' does not contain a definition for 'Warning'. The methods are LogWarning and LogError.
            - Making everything an error, until the real errors drown.
            - Hiding warnings with the counter buttons, and forgetting they're hidden.
            - Shrugging off a logged exception because the game kept going. Whatever came after the throw in that method never happened.
            """,
        UnderTheHood = """
            **A top-level handler for every script.** Lesson 4.2.7's top-level handler was one catch block around a whole program. Unity keeps one around every call it makes into your scripts. Start throws; Unity catches the exception, logs it, and moves on to the next script. That's why one script's exception can't stop another's Start, and why it can't stop the game either.

            **The stack trace.** The report of an exception, or of any Debug.Log, says where it came from: the chain of method calls, newest first (lesson 4.1.10's stack trace), with each one's script and line. That's how double-clicking can open the right line. Sharpen Engine leaves the stack trace out and logs only the first line, which is the part to read first anyway.

            **One window, one file.** Everything in the Console window is also written to the Editor's log file, so the record survives after you close Unity. A finished game writes its own log file on the player's PC, which is where lesson 4.9's flight recorder idea comes back.

            **More than one script.** Unity calls every script's Start, but it doesn't promise which script goes first. On the phone, Sharpen Engine starts them in the order their game objects were made, so in this lesson's programs the lines always come out in the same order.
            """,
        Examples =
        [
            new WorkedExample(
                "A warning and an error, when they're due",
                """
                using Sharpen.Engine;

                new GameObject("Lantern").AddComponent<Lantern>();
                Application.Run();

                public class Lantern : MonoBehaviour
                {
                    void Start()
                    {
                        int oil = 2;
                        string wick = "";

                        Debug.Log($"Oil left: {oil}");
                        if (oil < 3)
                        {
                            Debug.LogWarning($"The lantern is low on oil: {oil} left.");
                        }

                        if (wick.Length == 0)
                        {
                            Debug.LogError("The lantern has no wick.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Oil left: 2
                The lantern is low on oil: 2 left.
                The lantern has no wick.
                ```

                The warning and the error come only when they're due: each is inside an if that checks for the problem. With oil at 2, the warning comes. The wick is an empty string, so the error comes too.

                **Try this:** set oil to 5 and wick to `"cotton"`. Only `Oil left: 5` is logged.
                """),
            new WorkedExample(
                "The game goes on",
                """
                using Sharpen.Engine;

                new GameObject("Lantern").AddComponent<Lantern>();
                new GameObject("Campfire").AddComponent<Campfire>();
                Application.Run();

                public class Lantern : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("You reach for the lantern.");
                        throw new InvalidOperationException("The lantern has no oil.");
                    }
                }

                public class Campfire : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("The campfire still burns.");
                    }
                }
                """,
                """
                This prints:

                ```text
                You reach for the lantern.
                InvalidOperationException: The lantern has no oil.
                The campfire still burns.
                ```

                Lantern's Start logs a line, then throws (lesson 4.1.6). In a program of Part 4's, that would have stopped everything. Here the engine catches the exception, logs its class and message as an error, and goes on to the next script, whose Start runs as normal.

                **Try this:** swap the two lines that make the game objects. The campfire's line comes first now, because Sharpen Engine starts scripts in the order their game objects were made. Unity promises no order at all.
                """),
            new WorkedExample(
                "What an exception skips",
                """
                using Sharpen.Engine;

                new GameObject("Ferryman").AddComponent<Ferryman>();
                Application.Run();

                public class Ferryman : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("The ferryman holds out his hand.");
                        int fare = Fares.For("Ashford");
                        Debug.Log($"The fare is {fare} gold.");
                        Debug.Log("You step aboard.");
                    }
                }

                public static class Fares
                {
                    public static int For(string town) => town switch
                    {
                        "Millbrook" => 3,
                        "Greywater" => 5,
                        _ => throw new ArgumentException($"There's no ferry to {town}."),
                    };
                }
                """,
                """
                This prints:

                ```text
                The ferryman holds out his hand.
                ArgumentException: There's no ferry to Ashford.
                ```

                Fares.For has no fare for Ashford, so it throws. The exception leaves For, then leaves Start, and the engine catches and logs it. The two lines after the call never run: you never step aboard. A logged exception means part of your code didn't happen.

                **Try this:** ask for Greywater's fare instead. All three lines run, and the second says the fare is 5 gold.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Smith").AddComponent<Smith>();
                Application.Run();

                public class Smith : MonoBehaviour
                {
                    void Start()
                    {
                        int iron = 1;
                        Debug.Log($"Iron: {iron}");
                        if (iron < 2)
                        {
                            Debug.LogWarning("Iron is running short.");
                        }

                        if (iron < 1)
                        {
                            Debug.LogError("No iron at all.");
                        }
                    }
                }
                """,
                "What does this print?",
                ["Iron: 1, then Iron is running short.", "Iron: 1, Iron is running short. and No iron at all.", "Only Iron: 1", "Iron: 1, then No iron at all."],
                0,
                "1 < 2 is true, so the warning comes. 1 < 1 is false, so the error doesn't."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Guard").AddComponent<Guard>();
                Application.Run();

                public class Guard : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Halt!");
                        CheckOrders("");
                        Debug.Log("You may pass.");
                    }

                    private void CheckOrders(string orders)
                    {
                        if (orders.Length == 0)
                        {
                            throw new InvalidOperationException("The guard has no orders.");
                        }
                    }
                }
                """,
                "What does this print?",
                ["Halt!, then InvalidOperationException: The guard has no orders.", "Halt!, then You may pass.", "Halt!, the exception's line, then You may pass.", "Nothing: the exception stops the program before it starts"],
                0,
                "The first line runs, then CheckOrders throws, which leaves Start too. The engine logs the exception, and the line after the call never runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.1.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A warning, not a message",
                Prompt = """
                    The second line this script logs is something odd that the game can live with. Make it a warning. The text stays the same:

                    ```text
                    Oil left: 2
                    The lantern is running low.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Lantern").AddComponent<Lantern>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        void Start()
                        {
                            int oil = 2;
                            Debug.Log($"Oil left: {oil}");
                            Debug.Log("The lantern is running low.");
                        }
                    }
                    """,
                ExpectedOutput = "Oil left: 2\nThe lantern is running low.",
                MustContain = ["Debug.LogWarning(\"The lantern is running low.\")"],
                Hint = "Only the method changes: LogWarning instead of Log.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Lantern").AddComponent<Lantern>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        void Start()
                        {
                            int oil = 2;
                            Debug.Log($"Oil left: {oil}");
                            Debug.LogWarning("The lantern is running low.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Not enough gold",
                Prompt = """
                    Write a program with a script called `Purse`. Its Start declares `int gold = 35;` and `int lanternPrice = 50;`, logs the gold with a label, and then, only if gold is less than the price, logs a warning, with the price put in from its variable:

                    ```text
                    Gold: 35
                    Not enough gold for the lantern (50).
                    ```
                    """,
                ExpectedOutput = "Gold: 35\nNot enough gold for the lantern (50).",
                MustContain = ["AddComponent<Purse>()", "Debug.LogWarning(", "if ("],
                MustNotContain = ["Gold: 35", "(50)"],
                Hint = "Log $\"Gold: {gold}\", then an if (gold < lanternPrice) with the LogWarning inside.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Purse").AddComponent<Purse>();
                    Application.Run();

                    public class Purse : MonoBehaviour
                    {
                        void Start()
                        {
                            int gold = 35;
                            int lanternPrice = 50;
                            Debug.Log($"Gold: {gold}");
                            if (gold < lanternPrice)
                            {
                                Debug.LogWarning($"Not enough gold for the lantern ({lanternPrice}).");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.7.e3",
                Tier = ExerciseTier.Core,
                Title = "An empty bestiary",
                Prompt = """
                    Write a program with a script called `Bestiary`. Its Start declares `string firstFoe = "";`. If firstFoe is empty, it logs an error; otherwise it logs `First foe: ` and the name. With the empty string, it logs:

                    ```text
                    The bestiary has no first foe.
                    ```
                    """,
                ExpectedOutput = "The bestiary has no first foe.",
                MustContain = ["AddComponent<Bestiary>()", "Debug.LogError(", "if ("],
                Hint = "An empty string has a Length of 0. The error goes in the if's block, and the ordinary Log in the else.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bestiary").AddComponent<Bestiary>();
                    Application.Run();

                    public class Bestiary : MonoBehaviour
                    {
                        void Start()
                        {
                            string firstFoe = "";
                            if (firstFoe.Length == 0)
                            {
                                Debug.LogError("The bestiary has no first foe.");
                            }
                            else
                            {
                                Debug.Log($"First foe: {firstFoe}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Fine, low or fallen",
                Prompt = """
                    This script logs every hero's health at the same level. Make the low line a warning and the fallen line an error. The text stays the same:

                    ```text
                    Health 80: fine.
                    Health 25: low.
                    Health 0: the hero has fallen.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Healer").AddComponent<Healer>();
                    Application.Run();

                    public class Healer : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] healths = [80, 25, 0];
                            foreach (int health in healths)
                            {
                                if (health <= 0)
                                {
                                    Debug.Log($"Health {health}: the hero has fallen.");
                                }
                                else if (health < 30)
                                {
                                    Debug.Log($"Health {health}: low.");
                                }
                                else
                                {
                                    Debug.Log($"Health {health}: fine.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Health 80: fine.\nHealth 25: low.\nHealth 0: the hero has fallen.",
                MustContain = ["Debug.LogWarning($\"Health {health}: low.\")", "Debug.LogError($\"Health {health}: the hero has fallen.\")"],
                Hint = "Two method names change. The fine line stays an ordinary Log.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Healer").AddComponent<Healer>();
                    Application.Run();

                    public class Healer : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] healths = [80, 25, 0];
                            foreach (int health in healths)
                            {
                                if (health <= 0)
                                {
                                    Debug.LogError($"Health {health}: the hero has fallen.");
                                }
                                else if (health < 30)
                                {
                                    Debug.LogWarning($"Health {health}: low.");
                                }
                                else
                                {
                                    Debug.Log($"Health {health}: fine.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three levels",
                Prompt = """
                    Without looking back, write a program with a script called `Watchtower` whose Start logs a message, a warning and an error, in that order:

                    ```text
                    The watchtower is manned.
                    Fog is rolling in.
                    The signal fire won't light.
                    ```

                    The first is a message, the second a warning, the third an error.
                    """,
                ExpectedOutput = "The watchtower is manned.\nFog is rolling in.\nThe signal fire won't light.",
                MustContain = ["AddComponent<Watchtower>()", "Application.Run();", "Debug.Log(\"The watchtower", "Debug.LogWarning(\"Fog", "Debug.LogError(\"The signal"],
                Hint = "The same three parts as every script program, with Log, LogWarning and LogError inside Start.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Watchtower").AddComponent<Watchtower>();
                    Application.Run();

                    public class Watchtower : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The watchtower is manned.");
                            Debug.LogWarning("Fog is rolling in.");
                            Debug.LogError("The signal fire won't light.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The game goes on",
                Prompt = """
                    Write a program with two scripts, each on a game object of its own. `Lantern`'s Start logs `You reach for the lantern.` and then throws an InvalidOperationException with the message `The lantern has no oil.`. `Campfire`'s Start logs `The campfire still burns.`.

                    Make the Lantern's game object first: Sharpen Engine starts scripts in the order their game objects were made. The engine logs the exception's class and message, and carries on:

                    ```text
                    You reach for the lantern.
                    InvalidOperationException: The lantern has no oil.
                    The campfire still burns.
                    ```
                    """,
                ExpectedOutput = "You reach for the lantern.\nInvalidOperationException: The lantern has no oil.\nThe campfire still burns.",
                MustContain = ["AddComponent<Lantern>()", "AddComponent<Campfire>()", "throw new InvalidOperationException("],
                MustNotContain = ["Debug.LogError("],
                Hint = "The throw goes last in Lantern's Start, after its Debug.Log. Don't log the exception's line yourself: the engine does.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Lantern").AddComponent<Lantern>();
                    new GameObject("Campfire").AddComponent<Campfire>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("You reach for the lantern.");
                            throw new InvalidOperationException("The lantern has no oil.");
                        }
                    }

                    public class Campfire : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The campfire still burns.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Check before it throws",
                Prompt = """
                    Run this first. int.Parse throws a FormatException, the engine logs it, and the rest of Start never runs: the innkeeper never waits.

                    Change it to check with int.TryParse instead, the Try pattern of lesson 4.2.5. If the price can be read, log `A room costs ... gold.` as before. If not, log an error saying so, and let Start carry on:

                    ```text
                    The room price 'ten' isn't a number.
                    The innkeeper waits.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Inn").AddComponent<Inn>();
                    Application.Run();

                    public class Inn : MonoBehaviour
                    {
                        void Start()
                        {
                            string priceText = "ten";
                            int price = int.Parse(priceText);
                            Debug.Log($"A room costs {price} gold.");
                            Debug.Log("The innkeeper waits.");
                        }
                    }
                    """,
                ExpectedOutput = "The room price 'ten' isn't a number.\nThe innkeeper waits.",
                MustContain = ["int.TryParse(", "Debug.LogError("],
                MustNotContain = ["int.Parse("],
                Hint = "if (int.TryParse(priceText, out int price)) logs the price; its else logs the error, with priceText in it. The last Log goes after the if and else.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Inn").AddComponent<Inn>();
                    Application.Run();

                    public class Inn : MonoBehaviour
                    {
                        void Start()
                        {
                            string priceText = "ten";
                            if (int.TryParse(priceText, out int price))
                            {
                                Debug.Log($"A room costs {price} gold.");
                            }
                            else
                            {
                                Debug.LogError($"The room price '{priceText}' isn't a number.");
                            }

                            Debug.Log("The innkeeper waits.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Check the loot table",
                Prompt = """
                    Write a program with a script called `LootCheck`. Its Start keeps four rarities, `Common`, `Uncommon`, `Rare` and `Epic`, and their drop chances, 60, 30, 8 and 3, in two arrays. For each rarity it logs its chance, and, if the chance is below 5, a warning. At the end it adds the chances up: if they make 100 it logs `The chances add up to 100%.`, and if not, it logs an error with the total, worked out by the program:

                    ```text
                    Common: 60%
                    Uncommon: 30%
                    Rare: 8%
                    Epic: 3%
                    Epic at 3% will hardly ever drop.
                    The chances add up to 101%, not 100%.
                    ```
                    """,
                ExpectedOutput = "Common: 60%\nUncommon: 30%\nRare: 8%\nEpic: 3%\nEpic at 3% will hardly ever drop.\nThe chances add up to 101%, not 100%.",
                MustContain = ["AddComponent<LootCheck>()", "Debug.LogWarning(", "Debug.LogError("],
                MustNotContain = ["101", "Epic at 3"],
                Hint = "A for loop over the indexes logs each rarity with its chance, checks it, and adds it to a running total. After the loop, an if on the total picks Log or LogError.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Loot Check").AddComponent<LootCheck>();
                    Application.Run();

                    public class LootCheck : MonoBehaviour
                    {
                        void Start()
                        {
                            string[] rarities = ["Common", "Uncommon", "Rare", "Epic"];
                            int[] chances = [60, 30, 8, 3];
                            int total = 0;

                            for (int i = 0; i < rarities.Length; i++)
                            {
                                Debug.Log($"{rarities[i]}: {chances[i]}%");
                                if (chances[i] < 5)
                                {
                                    Debug.LogWarning($"{rarities[i]} at {chances[i]}% will hardly ever drop.");
                                }

                                total += chances[i];
                            }

                            if (total == 100)
                            {
                                Debug.Log("The chances add up to 100%.");
                            }
                            else
                            {
                                Debug.LogError($"The chances add up to {total}%, not 100%.");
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
                Id = "5.1.7.pc1",
                Title = "Messages, warnings and errors",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script in Assets called SupplyCheck, and give it the code below. Save it.
                    2. Make an empty game object called Supplies, and drag SupplyCheck onto it.
                    3. Click the Console tab. Press Play, then Play again to stop.
                    4. Look at the three counter buttons at the top right of the Console window. Click the warning one, then click it again.
                    5. Click Collapse in the Console's toolbar, then click it again to turn it off.
                    6. Click the warning line once, and read the area at the bottom. Then double-click it.
                    7. Back in Unity, click Clear.

                    ```
                    using UnityEngine;

                    public class SupplyCheck : MonoBehaviour
                    {
                        void Start()
                        {
                            int torches = 2;
                            Debug.Log($"Torches: {torches}");
                            for (int i = 0; i < 3; i++)
                            {
                                Debug.Log("A torch is checked.");
                            }

                            Debug.LogWarning($"Only {torches} torches left.");
                            Debug.LogError("The map is missing.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `Torches: 2`, then `A torch is checked.` three times, then `Only 2 torches left.` in yellow with a warning sign, then `The map is missing.` in red. The counters say 4, 1 and 1. Clicking the warning counter hides the warning, and clicking again shows it. With Collapse on, `A torch is checked.` is one line with 3 beside it. Double-clicking the warning opens SupplyCheck in your code editor, at the LogWarning line. Clear empties the window.
                    """,
                Troubleshooting = """
                    - Nothing appears: check the counters aren't all switched off, and that SupplyCheck is on Supplies (click Supplies and look in the Inspector).
                    - Old lines from earlier runs are mixed in: click Clear before pressing Play, or turn on Clear on Play from the arrow beside Clear.
                    - Double-clicking opens the wrong app: lesson 5.1.8 sets your code editor.
                    - A red line mentions CS and a number: that's a compile error in your code, not the map. Fix it, save, and try again.
                    """,
            },
            new PcTask
            {
                Id = "5.1.7.pc2",
                Title = "Error Pause, and an exception",
                Steps = """
                    1. In the Console window, click Error Pause to turn it on, then press Play.
                    2. When the game pauses, look at the Pause button. Press Play to stop, and click Error Pause again to turn it off.
                    3. Make a MonoBehaviour Script called Lantern, with the code below. Unity's script has only `using UnityEngine;`, so the exception's class is written with its namespace in front, System.InvalidOperationException.
                    4. Make an empty game object called Lantern, and drag the Lantern script onto it.
                    5. Click Clear, and press Play.
                    6. Click the line that starts InvalidOperationException, and read the area at the bottom.
                    7. Look at the Play button, then press it to stop. Save the scene with Ctrl+S.

                    ```
                    using UnityEngine;

                    public class Lantern : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("You reach for the lantern.");
                            throw new System.InvalidOperationException("The lantern has no oil.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    With Error Pause on, the game pauses as soon as `The map is missing.` is logged: the Pause button is lit. With the Lantern, the Console window shows `You reach for the lantern.` and, in red, `InvalidOperationException: The lantern has no oil.`, among SupplyCheck's lines. The area at the bottom shows the stack trace, naming Lantern.Start and Lantern.cs with the line of the throw. The Play button stays lit until you stop it: the game went on.
                    """,
                Troubleshooting = """
                    - The game didn't pause: check Error Pause was on (it looks pressed in) before you pressed Play.
                    - The game pauses again in step 5: Error Pause is still on. Turn it off.
                    - There's a compile error about InvalidOperationException: check you wrote System. in front of it.
                    - You don't see the stack trace: click the error line once, and drag the line between the list and the area at the bottom upwards to make the area bigger.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.1.7.d1",
                Prompt = """
                    This won't build: **CS0117**, 'Debug' does not contain a definition for 'Warning'. Fix it so it logs:

                    ```text
                    Wolves howl in the hills.
                    ```

                    as a warning.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Shepherd").AddComponent<Shepherd>();
                    Application.Run();

                    public class Shepherd : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Warning("Wolves howl in the hills.");
                        }
                    }
                    """,
                ExpectedOutput = "Wolves howl in the hills.",
                Hint = "Debug's methods all start with Log.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Shepherd").AddComponent<Shepherd>();
                    Application.Run();

                    public class Shepherd : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.LogWarning("Wolves howl in the hills.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.1.7.d2",
                Prompt = """
                    This should list the castle's three rooms and then say the map is drawn. Instead the console shows `IndexOutOfRangeException: Index was outside the bounds of the array.` after the third room, and the last line never comes. Fix it so it logs:

                    ```text
                    Room 1: Gatehouse
                    Room 2: Courtyard
                    Room 3: Keep
                    The map is drawn.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<Map>();
                    Application.Run();

                    public class Map : MonoBehaviour
                    {
                        void Start()
                        {
                            string[] rooms = ["Gatehouse", "Courtyard", "Keep"];
                            for (int i = 0; i <= rooms.Length; i++)
                            {
                                Debug.Log($"Room {i + 1}: {rooms[i]}");
                            }

                            Debug.Log("The map is drawn.");
                        }
                    }
                    """,
                ExpectedOutput = "Room 1: Gatehouse\nRoom 2: Courtyard\nRoom 3: Keep\nThe map is drawn.",
                Hint = "The exception skipped the rest of Start. Which index did the loop ask for after the last room? An array of 3 has indexes 0 to 2.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Map").AddComponent<Map>();
                    Application.Run();

                    public class Map : MonoBehaviour
                    {
                        void Start()
                        {
                            string[] rooms = ["Gatehouse", "Courtyard", "Keep"];
                            for (int i = 0; i < rooms.Length; i++)
                            {
                                Debug.Log($"Room {i + 1}: {rooms[i]}");
                            }

                            Debug.Log("The map is drawn.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Emberfall starts with its text size set unusually small. The game still works. Which do you use?",
                null,
                ["Debug.LogWarning", "Debug.LogError", "Debug.Log", "throw an exception"],
                0,
                "Odd but fine is a warning. An error is for something wrong that needs fixing."),
            new QuizQuestion(
                "A script's Start throws an exception on its second line of four. What happens?",
                null,
                ["Unity logs it as an error, the last two lines don't run, and the game goes on", "The game stops, like an unhandled exception in Part 4", "Unity skips the line and runs the other three", "Nothing is logged, and Start runs again"],
                0,
                "Unity catches it and logs it. The rest of that Start is skipped, and other scripts carry on."),
            new QuizQuestion(
                "What does the Console window's Collapse do?",
                null,
                ["Shows a message that repeats as one line, with a count beside it", "Hides every warning", "Deletes the messages", "Pauses the game on an error"],
                0,
                "It's for a line logged many times, such as one inside a loop."),
            new QuizQuestion(
                "When does Error Pause pause the game?",
                null,
                ["When a script calls Debug.LogError", "When any message is logged", "When a script calls Debug.LogWarning", "When you click Clear"],
                0,
                "Error Pause freezes the game at the moment an error is logged, so you can look at the scene as it was."),
            new QuizQuestion(
                "You click Clear, but one red line stays. What is it most likely to be?",
                null,
                ["A compile error, which stays until you fix it", "A warning", "A message logged with Debug.Log", "A line from another project"],
                0,
                "Clear removes what your code logged, but compile errors stay in the Console window until the code is fixed."),
            new QuizQuestion(
                "How do you get from a line in the Console window to the code that logged it?",
                null,
                ["Double-click the line, and your code editor opens the script at that line", "Right-click it and choose Delete", "Press Play again", "Search the Project window for its text"],
                0,
                "The stack trace knows the script and the line, so a double-click takes you there."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.7.c1", "What is the Console window?", "The Unity Editor window that shows what Debug.Log writes, with warnings, errors and the report of every exception."),
            new RecapCard("5.1.7.c2", "Log, LogWarning or LogError: which is for what?", "Log for what happened, LogWarning for something odd the game can live with, LogError for something wrong that needs fixing."),
            new RecapCard("5.1.7.c3", "What happens when a script's Start throws?", "Unity logs the exception as an error, skips the rest of that Start, and the game goes on."),
            new RecapCard("5.1.7.c4", "What do Collapse and Error Pause do?", "Collapse shows a repeated message as one line with a count. Error Pause pauses the game when a script calls Debug.LogError."),
        ],
    };

    private static LessonContent YourCodeEditorAndUnity() => new()
    {
        LessonId = "5.1.8",
        Concept = """
            Sharpen's editor knows C#: it suggests names as you type, marks mistakes and has a debugger. On your PC you'll write Unity scripts in an **IDE**: an integrated development environment, a code editor with a debugger and other tools built in, such as Visual Studio, Rider or VS Code. Integrated means it's all one app: you write code, see mistakes as you type, and debug, without leaving it.

            Unity has no code editor of its own. The **external script editor** is the code editor Unity opens your scripts in, chosen in Unity's settings. Set it to your IDE, and double-clicking a script in the Project window, or a line in the Console window, opens it there.

            **Why you'd want it.** Connected to Unity, your IDE knows the whole project. Its suggestions include Unity's names, such as Debug.LogWarning and MonoBehaviour. It underlines a mistake the moment you make it, before Unity has compiled anything. And its debugger can stop inside the running game, which is the next lesson.

            Think of a carpenter's workbench: saw, plane, clamps and rule all hanging within reach, so the work never stops while she goes off to fetch something. An IDE puts writing, checking and debugging code on one bench.

            **Which IDE.** Unity supports three:

            - Visual Studio, Microsoft's IDE. Its free Community edition is the one Unity Hub offered in lesson 5.1.2.
            - Visual Studio Code, or VS Code, a lighter code editor from Microsoft. For Unity it needs Microsoft's Unity extension, an add-on you install inside VS Code.
            - JetBrains Rider, an IDE made for C#.

            Any of them works for this course. If you installed Visual Studio with Unity, use that.

            **Connecting it.** In Unity, choose Edit > Preferences, click External Tools, and pick your IDE from the External Script Editor list. Unity then keeps a solution file (ending .sln) and a project file (ending .csproj) up to date for the IDE: a description of your scripts and of the assemblies they use, so the IDE knows every name in UnityEngine. A small add-on in every new project does that writing: the Visual Studio Editor package, for Visual Studio and VS Code, or the JetBrains Rider package.

            **Two places for mistakes.** Your IDE underlines a mistake as you type. Unity compiles your scripts when you save and switch back to it, and lists any compile error in the Console window, in red, with the file, the line and the column, and C#'s error code, the same codes Sharpen uses:

            ```text
            Assets/Greeter.cs(7,43): error CS1002: ; expected
            ```

            While a compile error is left, Unity won't enter Play mode.

            **The rules:**

            1. Choose the external script editor once: Unity keeps the setting for every project on your PC.
            2. Open scripts from Unity, by double-clicking them, or with Assets > Open C# Project, so the IDE opens the whole project.
            3. Save in the IDE, then switch to Unity, which compiles what you saved.
            4. Fix the first compile error first: the later ones often come from it.

            **Common mistakes:**

            - Opening a .cs file straight from File Explorer. The IDE sees one file, not the project, so it doesn't know Unity's names, and nothing it suggests is any help.
            - Using VS Code without its Unity extension.
            - Forgetting to save in the IDE. Unity compiles the file on the disk, not what's on your screen.
            - Leaving External Script Editor set to Open by file extension, so scripts open in whatever app Windows picks.
            """,
        UnderTheHood = """
            **What the project file says.** A .csproj is a list: these .cs files, compiled with this C# version, using these assemblies, such as UnityEngine. The IDE reads it to know what your code can see. Your scripts are compiled into one assembly, called Assembly-CSharp (unit 5.10 shows how to split them into more), and the .sln groups the project files together.

            **Two compilers, one answer.** Unity doesn't compile through your IDE. It has its own copy of Roslyn, and compiles when it sees a saved file change. Your IDE runs its own checks as you type. They nearly always agree, and when they don't, the Console window is the one that counts: it's what Unity will run.

            **When suggestions stop working.** The IDE's view of the project comes from those generated files. If you add a script and the IDE doesn't know it, or Unity's names stop being suggested, External Tools has a button to make the files again, Regenerate project files. Closing and reopening the IDE from Unity also helps.
            """,
        Examples =
        [
            new WorkedExample(
                "A summary your IDE will show",
                """
                using Sharpen.Engine;

                new GameObject("Smith").AddComponent<Smith>();
                Application.Run();

                public class Smith : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"Repairing the sword costs {RepairCost(40, 25)} gold.");
                    }

                    /// <summary>The gold to repair an item: its wear, as a percentage of its price, and never less than 1.</summary>
                    private int RepairCost(int price, int wear) => Math.Max(1, price * wear / 100);
                }
                """,
                """
                This prints `Repairing the sword costs 10 gold.`: 25 per cent of 40.

                The `///` line is an XML doc comment (lesson 1.18.7). It doesn't change what the program does, but an IDE shows it: hover over RepairCost in Visual Studio, VS Code or Rider, or start typing a call to it, and the summary appears in a little box. Sharpen's editor shows it in its suggestions too.

                **Try this:** repair a 3 gold dagger with 10 wear. 3 × 10 / 100 is 0, so Math.Max makes it 1.
                """),
            new WorkedExample(
                "Going to a definition",
                """
                using Sharpen.Engine;

                new GameObject("Tavern").AddComponent<Tavern>();
                Application.Run();

                public class Tavern : MonoBehaviour
                {
                    void Start()
                    {
                        int nights = 3;
                        Debug.Log($"{nights} nights at the inn cost {Prices.Inn(nights)} gold.");
                    }
                }

                public static class Prices
                {
                    public static int Inn(int nights) => nights * 1;
                }
                """,
                """
                This prints `3 nights at the inn cost 3 gold.`: a night at an inn is 1 gold, whatever your level.

                The script uses a rule from another class. In a big project, that class could be in any of a hundred files. In an IDE you don't hunt for it: click Inn and press F12, Go To Definition, in Visual Studio or VS Code, and it opens the file at that method. Rider has a command like it in its Navigate menu.

                **Try this:** stay four nights. The rule is in one place, so the price follows.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Smith").AddComponent<Smith>();
                Application.Run();

                public class Smith : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log(RepairCost(200, 10));
                    }

                    /// <summary>The gold to repair an item: its wear, as a percentage of its price, and never less than 1.</summary>
                    private int RepairCost(int price, int wear) => Math.Max(1, price * wear / 100);
                }
                """,
                "What does this print?",
                ["20", "2000", "1", "The summary's text"],
                0,
                "200 × 10 / 100 is 20. The /// comment is for people and the IDE: it never changes what runs."),
            new PredictQuestion(
                """
                using UnityEngine;

                public class Greeter : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Hello from Emberfall!")
                    }
                }
                """,
                "You save this in your IDE and switch to Unity. What happens?",
                ["The Console window shows error CS1002: ; expected, and Unity won't enter Play mode until it's fixed", "It plays, and logs Hello from Emberfall!", "Unity adds the ; for you", "Nothing until you restart Unity"],
                0,
                "The Debug.Log line has no ;. Unity compiles the saved file, reports the error, and won't play while it's there."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.1.8.pc1",
                Title = "Choose your external script editor",
                Steps = """
                    1. Using VS Code? Install it from code.visualstudio.com if you haven't. Open it, go to its Extensions view, search for Unity, and install the Unity extension published by Microsoft. It brings the C# tools it needs with it.
                    2. Using Rider? Install it from jetbrains.com if you haven't.
                    3. In Unity, choose Edit > Preferences, and click External Tools on the left.
                    4. Open the External Script Editor list, and choose your IDE: Visual Studio, Visual Studio Code or Rider, as the list names it.
                    5. If yours isn't in the list, choose Browse and find its program. For Visual Studio, that's devenv.exe, in the Common7\IDE folder of its install folder.
                    6. Close Preferences.
                    """,
                Expected = """
                    External Script Editor shows your IDE's name, and stays that way when you open Preferences again.
                    """,
                Troubleshooting = """
                    - Your IDE isn't in the list: it was installed after Unity opened. Close Unity and open it again from the Hub.
                    - Visual Studio Code still isn't listed: open Window > Package Management > Package Manager and check the project has Visual Studio Editor, version 2.0.20 or later. The old package called Visual Studio Code Editor is out of date: don't use it.
                    - On a Mac, Preferences is under Unity > Settings.
                    """,
            },
            new PcTask
            {
                Id = "5.1.8.pc2",
                Title = "Open a script from Unity",
                Steps = """
                    1. In Unity's Project window, double-click Greeter.
                    2. Wait for your IDE to open the project. The first time takes a while.
                    3. In Start, on a new line under the Debug.Log line, type `Debug.` and watch the list that pops up.
                    4. Delete what you typed, and save.
                    """,
                Expected = """
                    Your IDE opens Greeter.cs. Its list of the project's files, such as Visual Studio's Solution Explorer, shows Assembly-CSharp, with Greeter.cs in it. Typing `Debug.` shows a list with Log, LogError and LogWarning among its names.
                    """,
                Troubleshooting = """
                    - The IDE opened only the one file, with no project around it, and suggests nothing: close it, and open the script from Unity again, or use Assets > Open C# Project.
                    - Still no suggestions: in Edit > Preferences > External Tools, click Regenerate project files, then open the script from Unity again.
                    - VS Code says it's waiting for the C# tools: let it finish installing, then try typing again.
                    """,
            },
            new PcTask
            {
                Id = "5.1.8.pc3",
                Title = "One mistake, two places",
                Steps = """
                    1. In Greeter.cs, delete the ; at the end of the Debug.Log line.
                    2. Look at that line in your IDE.
                    3. Save, switch to Unity, and wait a moment while it compiles.
                    4. Look at the Console window, then press Play.
                    5. In your IDE, put the ; back. Save, and switch to Unity again.
                    """,
                Expected = """
                    Your IDE underlines the end of the line in red, and says ; expected. Unity's Console window shows a red line naming Assets/Greeter.cs with the line and column, and ending `error CS1002: ; expected`. Unity won't enter Play mode, and says the compiler errors have to be fixed first. Once you put the ; back and save, the red line goes, and Play works.
                    """,
                Troubleshooting = """
                    - Unity shows no error: you didn't save in the IDE. Save, and switch back to Unity.
                    - The error stays after you fixed it: save again, and check you put the ; at the end of the right line.
                    - There are other red lines too: fix the first one first. The rest often go with it.
                    """,
            },
            new PcTask
            {
                Id = "5.1.8.pc4",
                Title = "From the Console window to the code",
                Steps = """
                    1. In Unity, click Clear in the Console window, then press Play.
                    2. Double-click the `Hello from Emberfall!` line.
                    3. Switch back to Unity and press Play to stop.
                    """,
                Expected = """
                    Your IDE comes to the front with Greeter.cs open, at the Debug.Log line in Start.
                    """,
                Troubleshooting = """
                    - Another app opens: the external script editor isn't set. Do this lesson's first task again.
                    - The IDE opens but not at the line: click the line once in the Console window, then double-click it.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is an IDE?",
                null,
                ["A code editor with a debugger and other tools built in, such as Visual Studio, Rider or VS Code", "Unity's window for scenes", "A file Unity makes for each script", "The C# compiler inside Unity"],
                0,
                "An integrated development environment puts writing, checking and debugging code in one app."),
            new QuizQuestion(
                "Where do you tell Unity which code editor to open scripts in?",
                null,
                ["Edit > Preferences > External Tools > External Script Editor", "File > Build Profiles", "Window > General > Console", "In Unity Hub's Installs"],
                0,
                "That setting is the external script editor, kept for every project on your PC."),
            new QuizQuestion(
                "Why open scripts from Unity, rather than double-clicking the .cs file in File Explorer?",
                null,
                ["From Unity, the IDE opens the whole project, so it knows Unity's names and can debug", "File Explorer can't open .cs files", "Unity locks the files", "It's quicker to type in Unity"],
                0,
                "On its own, a .cs file is just text to the IDE. Opened from Unity, it's part of a project that uses UnityEngine."),
            new QuizQuestion(
                "You fixed a mistake in your IDE, but the Console window still shows the error. What's the likeliest reason?",
                null,
                ["You haven't saved the file", "Unity needs restarting after every fix", "The IDE and Unity use different C#", "Errors stay for a minute after they're fixed"],
                0,
                "Unity compiles the saved file. Save, switch back to Unity, and it compiles again."),
            new QuizQuestion(
                "There's a compile error in one of your scripts. What happens when you press Play?",
                null,
                ["Unity won't enter Play mode until it's fixed", "The game plays without that script", "The game plays, and the script throws", "Unity fixes it"],
                0,
                "A project with a compile error can't be run, so Play mode waits until every compile error is fixed."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.8.c1", "What is an IDE?", "An integrated development environment: a code editor with a debugger and other tools built in, such as Visual Studio, Rider or VS Code."),
            new RecapCard("5.1.8.c2", "What is the external script editor, and where is it set?", "The code editor Unity opens your scripts in, set in Edit > Preferences > External Tools."),
            new RecapCard("5.1.8.c3", "Where do compile errors show up?", "Underlined in your IDE as you type, and in red in Unity's Console window once you save, with C#'s error code."),
            new RecapCard("5.1.8.c4", "Why open scripts from Unity, not File Explorer?", "So the IDE opens the whole project, and knows Unity's names, for suggestions and debugging."),
        ],
    };

    private static LessonContent DebuggingUnityFromYourCodeEditor() => new()
    {
        LessonId = "5.1.9",
        Concept = """
            Sharpen's debugger pauses a program at a breakpoint so you can look at its values (lesson 1.6.2), step a line at a time (lesson 1.6.3), watch values change (lesson 1.6.4), and stop only when a condition is true (unit 4.3). Your IDE's debugger does all of that for Unity, with one extra step.

            Unity runs your scripts inside its own app, the Unity Editor, not inside your IDE. So the IDE's debugger has to reach into Unity. To **attach to Unity** is to connect your IDE's debugger to the running Unity Editor, so breakpoints in your scripts pause the game.

            **Why you'd want it.** Debug.Log shows only what you thought to log. When the gold comes out wrong and the logs don't say why, a breakpoint shows every value at that moment, in the real game, without adding a single line.

            Think of a mechanic clipping a diagnostic reader onto a car while its engine runs. The car runs by itself; the reader can freeze a moment and show every gauge. Unclip it, and the car carries on as before.

            **Debug mode first.** The Unity Editor has a code optimisation setting with two modes. In Release mode your code runs faster in Play mode, but no debugger can attach. In Debug mode a debugger can attach, and your code runs a little slower. To switch, click the bug icon at the bottom right of the Editor, in its status bar, and use the button in the small window that opens. To have Unity start in Debug mode every time, set Code Optimization On Startup to Debug in Edit > Preferences > General.

            **Attaching, step by step:**

            1. In your IDE, set a breakpoint: click in the margin to the left of a line in Start. A red dot appears.
            2. Attach. In Visual Studio, click Attach to Unity on the toolbar. In VS Code, open the Run and Debug view, choose Attach to Unity, and press F5. In Rider, choose the Attach to Unity Editor & Play run configuration and click Debug.
            3. Switch to Unity and press Play. Rider's configuration presses it for you.
            4. When Start reaches the breakpoint, the game pauses and your IDE comes to the front, with the line highlighted. While it's paused, Unity is frozen: it can't do anything until you carry on.
            5. Look: hover over a variable to see its value, or use the IDE's list of local variables, its Watch window and its Call Stack.
            6. Step over a line with F10 in Visual Studio and VS Code, or F8 in Rider. Continue with F5 in Visual Studio and VS Code, or F9 in Rider.
            7. When you're done, stop debugging with the IDE's Stop button. The IDE lets go of Unity, and the game carries on.

            **The rules:**

            1. Switch Unity to Debug mode before you attach.
            2. Attach first, then press Play. Start runs once, at the start, so a debugger that arrives later misses it.
            3. While your IDE is paused at a breakpoint, Unity is frozen. Go back to the IDE and continue.
            4. Stop debugging when you're done.

            **Common mistakes:**

            - The breakpoint is never hit. Unity is in Release mode, or the IDE isn't attached, or that line never ran: the script isn't on a game object, Start is misspelt, or an exception left Start before it got there. Or the file wasn't saved.
            - Unity seems frozen. It's waiting at a breakpoint: look at your IDE.
            - Attaching after pressing Play. Start has already run. Stop Play mode, attach, then press Play.
            - Windows asks whether to let your IDE through its firewall. Your IDE and Unity talk over a network connection, even on one PC: allow it on private networks.
            """,
        UnderTheHood = """
            **What Release mode leaves out.** In Release mode, the compiler is free to rearrange your code so it runs faster: to keep a value only where it's needed, and to skip work that changes nothing. That's good for speed, but your lines no longer match up one to one with what runs, so a debugger can't stop on them reliably. Debug mode keeps your code as you wrote it, line for line.

            **How attaching works.** In Debug mode, Unity listens for a debugger. Your IDE connects, tells Unity where its breakpoints are, and the runtime pauses the game's code when it reaches one, then waits for the IDE to say carry on. Sharpen's own debugger works differently: it adds a check before every statement (lesson 1.6.2's under the hood). Your IDE asks the runtime itself, so your code isn't changed at all.

            **Unity 7.** Unity 7's manual says its new runtime, CoreCLR, supports debugging your C#, with the same steps: Debug mode, attach, then Play.
            """,
        Examples =
        [
            new WorkedExample(
                "A breakpoint in Start, on your phone",
                """
                using Sharpen.Engine;

                new GameObject("Quartermaster").AddComponent<Quartermaster>();
                Application.Run();

                public class Quartermaster : MonoBehaviour
                {
                    void Start()
                    {
                        int arrows = 20;
                        int quivers = 3;
                        int total = arrows * quivers;
                        Debug.Log($"Arrows in store: {total}");
                    }
                }
                """,
                """
                This prints `Arrows in store: 60`.

                Sharpen's debugger works in scripts too, so you can practise the IDE's steps here. Copy the program into the Scratchpad, tap line number 12, `int total = arrows * quivers;`, and tap Run. It pauses before line 12 runs: arrows is 20 and quivers is 3, and total isn't listed yet, because it has no value. Step once, and total appears, with 60. Continue, and the line is logged.

                At the PC, the same breakpoint in your IDE pauses Unity at the same moment, with the same values.

                **Try this:** move the breakpoint to line 13 and run again. Now total is there from the start.
                """),
            new WorkedExample(
                "A bug the debugger finds",
                """
                using Sharpen.Engine;

                new GameObject("Rations").AddComponent<Rations>();
                Application.Run();

                public class Rations : MonoBehaviour
                {
                    void Start()
                    {
                        int[] perDay = [3, 2, 4, 1];
                        int total = 0;
                        for (int day = 1; day < perDay.Length; day++)
                        {
                            total += perDay[day];
                        }

                        Debug.Log($"Rations for the trip: {total}");
                    }
                }
                """,
                """
                This prints `Rations for the trip: 7`, but four days need 3 + 2 + 4 + 1, which is 10.

                Put a breakpoint on line 14, `total += perDay[day];`, and run it. At the first pause, day is already 1, and total is 0. The first day's 3, at index 0, is never added: the loop starts one too late. It's an off-by-one error (lesson 1.19.5), found by looking rather than guessing.

                **Try this:** start the loop at `day = 0`. It prints 10.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Quartermaster").AddComponent<Quartermaster>();
                Application.Run();

                public class Quartermaster : MonoBehaviour
                {
                    void Start()
                    {
                        int arrows = 20;
                        int quivers = 3;
                        int total = arrows * quivers;
                        Debug.Log($"Arrows in store: {total}");
                    }
                }
                """,
                "A breakpoint on the line int total = arrows * quivers; pauses the game. Has total been worked out yet?",
                ["No: a breakpoint pauses just before its line runs", "Yes, it's 60", "Yes, it's 23", "No, because the debugger only sees fields"],
                0,
                "A breakpoint pauses before its line. arrows and quivers have their values, and stepping once works total out."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Rations").AddComponent<Rations>();
                Application.Run();

                public class Rations : MonoBehaviour
                {
                    void Start()
                    {
                        int[] perDay = [3, 2, 4, 1];
                        int total = 0;
                        for (int day = 1; day < perDay.Length; day++)
                        {
                            total += perDay[day];
                        }

                        Debug.Log($"Rations for the trip: {total}");
                    }
                }
                """,
                "A breakpoint on total += perDay[day]; pauses the game for the first time. What is day?",
                ["1", "0", "4", "3"],
                0,
                "The loop starts day at 1, so the first pause already has day at 1. That's the bug: index 0 is skipped."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.1.9.pc1",
                Title = "Switch Unity to Debug mode",
                Steps = """
                    1. Open Practice. At the very bottom of the Unity Editor is the status bar. At its right-hand end is a small bug icon.
                    2. Click it. A small window opens, saying which code optimisation mode the Editor is in.
                    3. If it says Release, click its button to switch to Debug mode. Unity takes a moment to reload your scripts.
                    4. To start in Debug mode every time, choose Edit > Preferences, click General, and set Code Optimization On Startup to Debug.
                    """,
                Expected = """
                    Clicking the bug icon again shows the Editor is in Debug mode. If you did step 4, Preferences shows Code Optimization On Startup set to Debug.
                    """,
                Troubleshooting = """
                    - There's no bug icon: make the Unity window wider, or maximise it. The status bar's right-hand end can be cut off.
                    - Unity switched back to Release after a restart: do step 4.
                    """,
            },
            new PcTask
            {
                Id = "5.1.9.pc2",
                Title = "Stop at a breakpoint in Start",
                Steps = """
                    1. In Practice, make a MonoBehaviour Script called Quartermaster, with the code below. Put it on an empty game object called Quartermaster, and save the scene.
                    2. Double-click Quartermaster in the Project window to open it in your IDE.
                    3. Click in the margin to the left of the line `int total = arrows * quivers;`. A red dot appears.
                    4. Attach. Visual Studio: click Attach to Unity on the toolbar. VS Code: open the Run and Debug view (Ctrl+Shift+D), choose Attach to Unity from the list at its top, and press F5. Rider: choose Attach to Unity Editor & Play from the run configurations at the top, and click Debug.
                    5. Switch to Unity and press Play, unless Rider already has.
                    6. Hover over arrows, then over quivers.

                    ```
                    using UnityEngine;

                    public class Quartermaster : MonoBehaviour
                    {
                        void Start()
                        {
                            int arrows = 20;
                            int quivers = 3;
                            int total = arrows * quivers;
                            Debug.Log($"Arrows in store: {total}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Your IDE comes to the front, paused, with the `int total` line highlighted. Hovering shows arrows is 20 and quivers is 3. Unity doesn't respond while it's paused.
                    """,
                Troubleshooting = """
                    - The game plays and logs `Arrows in store: 60` without stopping: the IDE wasn't attached, or Unity is in Release mode. Stop Play mode, check the bug icon says Debug, attach, and press Play again.
                    - Unity asks whether to switch to Debug mode: say yes, and attach again if you need to.
                    - VS Code has no Attach to Unity: install Microsoft's Unity extension (lesson 5.1.8), and open the project from Unity.
                    - Windows asks about its firewall: allow your IDE on private networks.
                    """,
            },
            new PcTask
            {
                Id = "5.1.9.pc3",
                Title = "Step, look, and carry on",
                Steps = """
                    1. While paused at the breakpoint, step over one line: F10 in Visual Studio and VS Code, F8 in Rider. Hover over total.
                    2. Find the call stack: Debug > Windows > Call Stack in Visual Studio, the Call Stack section of Run and Debug in VS Code, or the Frames list in Rider's debugger.
                    3. Continue: F5 in Visual Studio and VS Code, F9 in Rider.
                    4. Switch to Unity and look at the Console window. Press Play to stop.
                    5. In your IDE, stop debugging with its Stop button (Shift+F5 in Visual Studio and VS Code).
                    """,
                Expected = """
                    After the step, the Debug.Log line is highlighted and total is 60. The call stack's top line names Quartermaster.Start. After continuing, the Console window shows `Arrows in store: 60`.
                    """,
                Troubleshooting = """
                    - Stepping went into another file: you stepped into a method instead of over it. Continue, and use the step over key next time.
                    - The call stack shows lines from Unity below yours: that's Unity calling Start. Yours is at the top.
                    - Unity is still frozen after you switch back: you haven't continued. Go back to the IDE and continue, or stop debugging.
                    """,
            },
            new PcTask
            {
                Id = "5.1.9.pc4",
                Title = "Find the rations bug",
                Steps = """
                    1. Make a MonoBehaviour Script called Rations with the code below. Unity 6 understands C# up to C# 9, so the array is written the older way, without a collection expression. Put it on an empty game object called Rations, and press Play: the Console window says 7.
                    2. Stop Play mode. In your IDE, put a breakpoint on `total += perDay[day];`.
                    3. Attach, and press Play. At the first pause, look at day and total.
                    4. Stop debugging. Change the loop to start at `day = 0`, save, and press Play again.

                    ```
                    using UnityEngine;

                    public class Rations : MonoBehaviour
                    {
                        void Start()
                        {
                            int[] perDay = new int[] { 3, 2, 4, 1 };
                            int total = 0;
                            for (int day = 1; day < perDay.Length; day++)
                            {
                                total += perDay[day];
                            }

                            Debug.Log($"Rations for the trip: {total}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    At the first pause, day is already 1 and total is 0: the first day is skipped. After the fix, the Console window shows `Rations for the trip: 10`.
                    """,
                Troubleshooting = """
                    - Both Quartermaster and Rations log lines: that's fine, they're both in the scene. Look for the Rations line.
                    - The breakpoint pauses at Quartermaster's line first: its breakpoint is still set. Continue, or click its red dot to remove it.
                    - The fix didn't change anything: save the file in the IDE before pressing Play.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What does attaching to Unity mean?",
                null,
                ["Connecting your IDE's debugger to the running Unity Editor, so breakpoints in your scripts pause the game", "Putting a script on a game object", "Opening a script from the Project window", "Building the game for Windows"],
                0,
                "Unity runs your scripts in its own app, so the IDE's debugger has to connect to it."),
            new QuizQuestion(
                "You attach, press Play, and the breakpoint in Start is never hit. Unity's bug icon says Release. What do you do?",
                null,
                ["Switch the Editor to Debug mode, then attach and play again", "Move the breakpoint to the first line", "Restart the PC", "Add Debug.Log lines instead: Unity can't be debugged"],
                0,
                "In Release mode no debugger can attach. Debug mode lets it."),
            new QuizQuestion(
                "While you're debugging, Unity stops responding to clicks. Why?",
                null,
                ["It's paused at a breakpoint, waiting for your IDE to continue", "It has crashed", "It's compiling", "The game has ended"],
                0,
                "At a breakpoint the whole Editor waits. Continue or stop debugging in your IDE, and it comes back to life."),
            new QuizQuestion(
                "You press Play first, then attach. Why isn't your breakpoint in Start hit?",
                null,
                ["Start runs once, right at the start, so it had already run before the debugger arrived", "Breakpoints only work in Update", "You can't attach while playing", "The breakpoint was deleted when you pressed Play"],
                0,
                "Attach first, then press Play, so the debugger is there when Start runs."),
            new QuizQuestion(
                "In Visual Studio, which key steps over one line while paused?",
                null,
                ["F10", "F5", "F12", "Ctrl+S"],
                0,
                "F10 steps over a line, F5 continues, and F12 goes to a definition."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.9.c1", "What does it mean to attach to Unity?", "To connect your IDE's debugger to the running Unity Editor, so breakpoints in your scripts pause the game."),
            new RecapCard("5.1.9.c2", "What must Unity be set to before a debugger can attach?", "Debug mode, the code optimisation setting behind the bug icon in the status bar. Release mode doesn't allow a debugger."),
            new RecapCard("5.1.9.c3", "Attach first or press Play first?", "Attach first, then press Play, so the debugger is there when Start runs."),
            new RecapCard("5.1.9.c4", "Why does Unity freeze while you debug?", "It's paused at a breakpoint. It carries on when you continue or stop debugging in your IDE."),
        ],
    };

    private static LessonContent ProjectEmberfallsFirstScene() => new()
    {
        LessonId = "5.1.10",
        Concept = """
            **What you'll build:** Emberfall's first scene. On your phone, a start-up script: the first thing the game runs. It welcomes the player, then checks the game's settings before anything else happens, with a warning for a setting that's odd and an error for one that's wrong. At your PC, Emberfall's own Unity project, with a first scene holding that script. It uses the whole unit: a script and its Start, Debug.Log, LogWarning and LogError, the Console window, and your IDE's debugger.

            **A sample run.** The settings are written as one line of text, `name=value` pairs split by semicolons. This one has four problems in it:

            ```text
            Welcome to Emberfall.
            Version 0.1
            Text size: 10
            Text size 10 is small. 12 or more is easier to read.
            Save slots: 0
            No save slots: the game can't save.
            Difficulty: Hard
            Unknown difficulty: Hard. Choose Story, Classic, Heroic or Custom.
            Starting zone: Ember Road
            Music: Loud
            Unknown setting: Music.
            Checks done. Warnings: 2, errors: 2.
            ```

            The warnings are the small text and the setting it doesn't know; the errors are the save slots and the difficulty. With good settings, the last lines are `Checks done. Warnings: 0, errors: 0.` and `Ready to play.`

            **The rules it checks:**

            - Text size: a number. Below 12 is a warning.
            - Save slots: a number. Below 1 is an error: the game couldn't save.
            - Difficulty: one of Story, Classic, Heroic or Custom, else an error.
            - Starting zone: empty is an error.
            - Any other setting: a warning, so a typo in a setting's name doesn't go unnoticed.

            **The plan:**

            1. The Startup script: the welcome and the version.
            2. The settings, as variables, each logged with a label.
            3. The text size check, with a warning.
            4. The save slots check, with an error.
            5. The difficulty and starting zone checks.
            6. Warn and Fail, which log and count, and a summary at the end.
            7. The settings read from one line of text.
            8. Numbers that can't be read, and settings it doesn't know.

            Each step is an exercise, and each starts from your code for the step before, with the comment `// Emberfall: the first scene` at the top. Then the PC tasks make Emberfall's project in Unity, put the finished script in its first scene, and play it. Git comes in unit 5.2, so there's no commit yet.
            """,
        UnderTheHood = """
            **Check first, then play.** A pilot runs down a checklist before take-off, not after. A game that checks its settings the moment it starts finds a bad value while it's still harmless, and says exactly which one, instead of misbehaving an hour later with nothing to show why.

            **Warnings and errors, not exceptions.** The checks could throw at the first problem. But then you'd fix one, play, find the next, fix it, and so on. Logging each problem and carrying on reports all of them in one run, and the counts at the end say whether the game is fit to play. The same thinking keeps int.Parse out of the finished script: a setting that isn't a number would throw, the rest of Start would be skipped (lesson 5.1.7), and the checks after it would never run. TryParse lets the check fail politely.

            **One place for each job.** Warn and Fail are the only places that log a warning or an error, and the only places that count them, just as lesson 4.9.2's logger was the one place every log line went through. Change how warnings look, and you change one method.

            **Build it on the phone, then move it.** Sharpen checks every step, so the rules are right before you touch Unity. Moving to the PC is then only the three changes from lesson 5.1.6: `using UnityEngine;`, no lines to build the scene, and no Application.Run. The finished script also keeps to C# 9, so it works in Unity 6 as it is. One day the settings could come from a file the player can change, and the checks would stay just as they are.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller check: the inn's start-up",
                """
                using Sharpen.Engine;

                new GameObject("Inn Check").AddComponent<InnCheck>();
                Application.Run();

                public class InnCheck : MonoBehaviour
                {
                    private int _warnings;
                    private int _errors;

                    void Start()
                    {
                        int rooms = 4;
                        int beds = 3;
                        int nightPrice = 0;

                        Debug.Log($"Rooms: {rooms}, beds: {beds}");
                        if (beds < rooms)
                        {
                            Warn($"Only {beds} beds for {rooms} rooms.");
                        }

                        Debug.Log($"Night price: {nightPrice}");
                        if (nightPrice < 1)
                        {
                            Fail("A night at the inn can't be free.");
                        }

                        Debug.Log($"Checks done. Warnings: {_warnings}, errors: {_errors}.");
                    }

                    private void Warn(string message)
                    {
                        Debug.LogWarning(message);
                        _warnings++;
                    }

                    private void Fail(string message)
                    {
                        Debug.LogError(message);
                        _errors++;
                    }
                }
                """,
                """
                This prints:

                ```text
                Rooms: 4, beds: 3
                Only 3 beds for 4 rooms.
                Night price: 0
                A night at the inn can't be free.
                Checks done. Warnings: 1, errors: 1.
                ```

                Each value is logged with a label, then checked, and a problem goes through Warn or Fail. They log at the right level and count it in a field, so the last line can sum up. The fields belong to the script, so every method in it shares them.

                **Try this:** set nightPrice to 1. The error goes, and the summary says errors: 0.
                """),
            new WorkedExample(
                "Reading name=value pairs",
                """
                using Sharpen.Engine;

                new GameObject("Shop").AddComponent<Shop>();
                Application.Run();

                public class Shop : MonoBehaviour
                {
                    void Start()
                    {
                        string prices = "Bread=2;Rope=3;Lantern=lots";
                        foreach (string entry in prices.Split(';'))
                        {
                            string[] parts = entry.Split('=');
                            if (int.TryParse(parts[1], out int price))
                            {
                                Debug.Log($"{parts[0]} costs {price} gold.");
                            }
                            else
                            {
                                Debug.LogError($"{parts[0]} has a price that isn't a number: '{parts[1]}'.");
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Bread costs 2 gold.
                Rope costs 3 gold.
                Lantern has a price that isn't a number: 'lots'.
                ```

                Split (lesson 1.9.5) cuts the line at each semicolon, then each entry at its equals sign, so `parts[0]` is the name and `parts[1]` the value. TryParse reads the number without throwing, so the lantern's bad price is an error in the log, not an exception that would skip whatever came after it.

                **Try this:** add `;Map=5` to the end of the line. A fourth line appears.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Check").AddComponent<Check>();
                Application.Run();

                public class Check : MonoBehaviour
                {
                    private int _warnings;
                    private int _errors;

                    void Start()
                    {
                        Warn("The map is old.");
                        Warn("The torches are low.");
                        Debug.Log($"Warnings: {_warnings}, errors: {_errors}.");
                        if (_errors == 0)
                        {
                            Debug.Log("Ready to play.");
                        }
                    }

                    private void Warn(string message)
                    {
                        Debug.LogWarning(message);
                        _warnings++;
                    }

                    private void Fail(string message)
                    {
                        Debug.LogError(message);
                        _errors++;
                    }
                }
                """,
                "What are the last two lines this prints?",
                ["Warnings: 2, errors: 0., then Ready to play.", "Warnings: 2, errors: 0., and nothing after it", "Warnings: 0, errors: 0., then Ready to play.", "Warnings: 2, errors: 2."],
                0,
                "Warn counts each warning, so there are 2. Nothing fails, so errors stays 0 and the game is ready. Warnings alone don't stop it."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string[] parts = "Starting zone=Ember Road".Split('=');
                Debug.Log($"{parts[0]}: {parts[1]}");
                """,
                "What does this print?",
                ["Starting zone: Ember Road", "Starting: zone=Ember Road", "Starting zone=Ember Road", "Ember Road: Starting zone"],
                0,
                "Split cuts at the equals sign only, so the spaces stay: the name is Starting zone, and the value is Ember Road."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.1.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the Startup script",
                Prompt = """
                    Start from an empty file. Write the comment `// Emberfall: the first scene`, then a program with a script called `Startup`, on a game object called `Startup`, whose Start logs the welcome and the version:

                    ```text
                    Welcome to Emberfall.
                    Version 0.1
                    ```
                    """,
                ExpectedOutput = "Welcome to Emberfall.\nVersion 0.1",
                MustContain = ["// Emberfall: the first scene", ": MonoBehaviour", "AddComponent<Startup>()", "Application.Run();"],
                Hint = "The three parts of every script program: the using line, the lines that build the scene and run it, and the class with Start.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the settings",
                Prompt = """
                    In Start, after the version, declare four settings: `int textSize = 10;`, `int saveSlots = 0;`, `string difficulty = "Hard";` and `string startingZone = "Ember Road";`. Then log each with a label, from its variable:

                    ```text
                    Welcome to Emberfall.
                    Version 0.1
                    Text size: 10
                    Save slots: 0
                    Difficulty: Hard
                    Starting zone: Ember Road
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to Emberfall.\nVersion 0.1\nText size: 10\nSave slots: 0\nDifficulty: Hard\nStarting zone: Ember Road",
                MustContain = ["{textSize}", "{saveSlots}", "{difficulty}", "{startingZone}"],
                MustNotContain = ["Text size: 10", "Starting zone: Ember"],
                Hint = "Four declarations, then four Debug.Log lines, each a $ string with the variable in braces.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            Debug.Log($"Save slots: {saveSlots}");
                            Debug.Log($"Difficulty: {difficulty}");
                            Debug.Log($"Starting zone: {startingZone}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the text size check",
                Prompt = """
                    Right after the text size's line, check it: if it's below 12, log a warning, with the size put in from the variable:

                    ```text
                    Welcome to Emberfall.
                    Version 0.1
                    Text size: 10
                    Text size 10 is small. 12 or more is easier to read.
                    Save slots: 0
                    Difficulty: Hard
                    Starting zone: Ember Road
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            Debug.Log($"Save slots: {saveSlots}");
                            Debug.Log($"Difficulty: {difficulty}");
                            Debug.Log($"Starting zone: {startingZone}");
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to Emberfall.\nVersion 0.1\nText size: 10\nText size 10 is small. 12 or more is easier to read.\nSave slots: 0\nDifficulty: Hard\nStarting zone: Ember Road",
                MustContain = ["Debug.LogWarning(", "textSize < 12"],
                MustNotContain = ["Text size 10"],
                Hint = "An if (textSize < 12) with a LogWarning inside, between the text size's line and the save slots' line.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            if (textSize < 12)
                            {
                                Debug.LogWarning($"Text size {textSize} is small. 12 or more is easier to read.");
                            }

                            Debug.Log($"Save slots: {saveSlots}");
                            Debug.Log($"Difficulty: {difficulty}");
                            Debug.Log($"Starting zone: {startingZone}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the save slots check",
                Prompt = """
                    Right after the save slots' line, check them: below 1, the game can't save at all, so log an error:

                    ```text
                    Welcome to Emberfall.
                    Version 0.1
                    Text size: 10
                    Text size 10 is small. 12 or more is easier to read.
                    Save slots: 0
                    No save slots: the game can't save.
                    Difficulty: Hard
                    Starting zone: Ember Road
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            if (textSize < 12)
                            {
                                Debug.LogWarning($"Text size {textSize} is small. 12 or more is easier to read.");
                            }

                            Debug.Log($"Save slots: {saveSlots}");
                            Debug.Log($"Difficulty: {difficulty}");
                            Debug.Log($"Starting zone: {startingZone}");
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to Emberfall.\nVersion 0.1\nText size: 10\nText size 10 is small. 12 or more is easier to read.\nSave slots: 0\nNo save slots: the game can't save.\nDifficulty: Hard\nStarting zone: Ember Road",
                MustContain = ["Debug.LogError(", "saveSlots < 1"],
                Hint = "The same shape as step 3, with LogError, between the save slots' line and the difficulty's.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            if (textSize < 12)
                            {
                                Debug.LogWarning($"Text size {textSize} is small. 12 or more is easier to read.");
                            }

                            Debug.Log($"Save slots: {saveSlots}");
                            if (saveSlots < 1)
                            {
                                Debug.LogError("No save slots: the game can't save.");
                            }

                            Debug.Log($"Difficulty: {difficulty}");
                            Debug.Log($"Starting zone: {startingZone}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: difficulty and starting zone",
                Prompt = """
                    After the difficulty's line, log an error unless it's one of Story, Classic, Heroic or Custom, with the difficulty put in from the variable. After the starting zone's line, log the error `No starting zone set.` if it's empty. Ember Road isn't empty, so that one stays quiet:

                    ```text
                    Welcome to Emberfall.
                    Version 0.1
                    Text size: 10
                    Text size 10 is small. 12 or more is easier to read.
                    Save slots: 0
                    No save slots: the game can't save.
                    Difficulty: Hard
                    Unknown difficulty: Hard. Choose Story, Classic, Heroic or Custom.
                    Starting zone: Ember Road
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            if (textSize < 12)
                            {
                                Debug.LogWarning($"Text size {textSize} is small. 12 or more is easier to read.");
                            }

                            Debug.Log($"Save slots: {saveSlots}");
                            if (saveSlots < 1)
                            {
                                Debug.LogError("No save slots: the game can't save.");
                            }

                            Debug.Log($"Difficulty: {difficulty}");
                            Debug.Log($"Starting zone: {startingZone}");
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to Emberfall.\nVersion 0.1\nText size: 10\nText size 10 is small. 12 or more is easier to read.\nSave slots: 0\nNo save slots: the game can't save.\nDifficulty: Hard\nUnknown difficulty: Hard. Choose Story, Classic, Heroic or Custom.\nStarting zone: Ember Road",
                MustContain = ["Unknown difficulty: {difficulty}", "No starting zone set."],
                Hint = "`difficulty is not (\"Story\" or \"Classic\" or \"Heroic\" or \"Custom\")` is true for anything else (lesson 1.12.3). An empty string has a Length of 0.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            if (textSize < 12)
                            {
                                Debug.LogWarning($"Text size {textSize} is small. 12 or more is easier to read.");
                            }

                            Debug.Log($"Save slots: {saveSlots}");
                            if (saveSlots < 1)
                            {
                                Debug.LogError("No save slots: the game can't save.");
                            }

                            Debug.Log($"Difficulty: {difficulty}");
                            if (difficulty is not ("Story" or "Classic" or "Heroic" or "Custom"))
                            {
                                Debug.LogError($"Unknown difficulty: {difficulty}. Choose Story, Classic, Heroic or Custom.");
                            }

                            Debug.Log($"Starting zone: {startingZone}");
                            if (startingZone.Length == 0)
                            {
                                Debug.LogError("No starting zone set.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: Warn, Fail and a summary",
                Prompt = """
                    Give Startup two int fields, `_warnings` and `_errors`, and two methods: `Warn(string message)`, which logs a warning and counts it, and `Fail(string message)`, which logs an error and counts it. Make every check call one of them instead of LogWarning or LogError. At the end of Start, log the summary, and `Ready to play.` only if there are no errors (here, there are):

                    ```text
                    Welcome to Emberfall.
                    Version 0.1
                    Text size: 10
                    Text size 10 is small. 12 or more is easier to read.
                    Save slots: 0
                    No save slots: the game can't save.
                    Difficulty: Hard
                    Unknown difficulty: Hard. Choose Story, Classic, Heroic or Custom.
                    Starting zone: Ember Road
                    Checks done. Warnings: 1, errors: 2.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            if (textSize < 12)
                            {
                                Debug.LogWarning($"Text size {textSize} is small. 12 or more is easier to read.");
                            }

                            Debug.Log($"Save slots: {saveSlots}");
                            if (saveSlots < 1)
                            {
                                Debug.LogError("No save slots: the game can't save.");
                            }

                            Debug.Log($"Difficulty: {difficulty}");
                            if (difficulty is not ("Story" or "Classic" or "Heroic" or "Custom"))
                            {
                                Debug.LogError($"Unknown difficulty: {difficulty}. Choose Story, Classic, Heroic or Custom.");
                            }

                            Debug.Log($"Starting zone: {startingZone}");
                            if (startingZone.Length == 0)
                            {
                                Debug.LogError("No starting zone set.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to Emberfall.\nVersion 0.1\nText size: 10\nText size 10 is small. 12 or more is easier to read.\nSave slots: 0\nNo save slots: the game can't save.\nDifficulty: Hard\nUnknown difficulty: Hard. Choose Story, Classic, Heroic or Custom.\nStarting zone: Ember Road\nChecks done. Warnings: 1, errors: 2.",
                MustContain = ["void Warn(string message)", "void Fail(string message)", "_warnings++", "_errors++", "{_warnings}", "{_errors}"],
                MustNotContain = ["Warnings: 1", "errors: 2"],
                Hint = "Warn's body is LogWarning(message) then _warnings++; Fail's is the same with LogError and _errors. The summary is a $ string with both fields in it, and an if checks _errors == 0.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        private int _warnings;
                        private int _errors;

                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            if (textSize < 12)
                            {
                                Warn($"Text size {textSize} is small. 12 or more is easier to read.");
                            }

                            Debug.Log($"Save slots: {saveSlots}");
                            if (saveSlots < 1)
                            {
                                Fail("No save slots: the game can't save.");
                            }

                            Debug.Log($"Difficulty: {difficulty}");
                            if (difficulty is not ("Story" or "Classic" or "Heroic" or "Custom"))
                            {
                                Fail($"Unknown difficulty: {difficulty}. Choose Story, Classic, Heroic or Custom.");
                            }

                            Debug.Log($"Starting zone: {startingZone}");
                            if (startingZone.Length == 0)
                            {
                                Fail("No starting zone set.");
                            }

                            Debug.Log($"Checks done. Warnings: {_warnings}, errors: {_errors}.");
                            if (_errors == 0)
                            {
                                Debug.Log("Ready to play.");
                            }
                        }

                        private void Warn(string message)
                        {
                            Debug.LogWarning(message);
                            _warnings++;
                        }

                        private void Fail(string message)
                        {
                            Debug.LogError(message);
                            _errors++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the settings in one line",
                Prompt = """
                    Settings will come from a file one day, as text. Replace the four variables with one line:

                    ```text
                    Text size=10;Save slots=0;Difficulty=Hard;Starting zone=Ember Road
                    ```

                    Split it at each `;`, split each setting at its `=`, and hand the name and the value to a new method, `Check(string name, string value)`. Check logs `name: value`, then a switch statement on the name runs that setting's check, reading numbers with int.Parse. The output is the same as step 6's:

                    ```text
                    Welcome to Emberfall.
                    Version 0.1
                    Text size: 10
                    Text size 10 is small. 12 or more is easier to read.
                    Save slots: 0
                    No save slots: the game can't save.
                    Difficulty: Hard
                    Unknown difficulty: Hard. Choose Story, Classic, Heroic or Custom.
                    Starting zone: Ember Road
                    Checks done. Warnings: 1, errors: 2.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        private int _warnings;
                        private int _errors;

                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            int textSize = 10;
                            int saveSlots = 0;
                            string difficulty = "Hard";
                            string startingZone = "Ember Road";

                            Debug.Log($"Text size: {textSize}");
                            if (textSize < 12)
                            {
                                Warn($"Text size {textSize} is small. 12 or more is easier to read.");
                            }

                            Debug.Log($"Save slots: {saveSlots}");
                            if (saveSlots < 1)
                            {
                                Fail("No save slots: the game can't save.");
                            }

                            Debug.Log($"Difficulty: {difficulty}");
                            if (difficulty is not ("Story" or "Classic" or "Heroic" or "Custom"))
                            {
                                Fail($"Unknown difficulty: {difficulty}. Choose Story, Classic, Heroic or Custom.");
                            }

                            Debug.Log($"Starting zone: {startingZone}");
                            if (startingZone.Length == 0)
                            {
                                Fail("No starting zone set.");
                            }

                            Debug.Log($"Checks done. Warnings: {_warnings}, errors: {_errors}.");
                            if (_errors == 0)
                            {
                                Debug.Log("Ready to play.");
                            }
                        }

                        private void Warn(string message)
                        {
                            Debug.LogWarning(message);
                            _warnings++;
                        }

                        private void Fail(string message)
                        {
                            Debug.LogError(message);
                            _errors++;
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to Emberfall.\nVersion 0.1\nText size: 10\nText size 10 is small. 12 or more is easier to read.\nSave slots: 0\nNo save slots: the game can't save.\nDifficulty: Hard\nUnknown difficulty: Hard. Choose Story, Classic, Heroic or Custom.\nStarting zone: Ember Road\nChecks done. Warnings: 1, errors: 2.",
                MustContain = ["Split(';')", "Split('=')", "void Check(string name, string value)", "switch (name)"],
                MustNotContain = ["int textSize = 10", "Text size: {"],
                Hint = "foreach over settings.Split(';'); inside, string[] parts = setting.Split('='); then Check(parts[0], parts[1]). In Check, each case is a setting's name, such as case \"Text size\":, ending with break;.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        private int _warnings;
                        private int _errors;

                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            string settings = "Text size=10;Save slots=0;Difficulty=Hard;Starting zone=Ember Road";
                            foreach (string setting in settings.Split(';'))
                            {
                                string[] parts = setting.Split('=');
                                Check(parts[0], parts[1]);
                            }

                            Debug.Log($"Checks done. Warnings: {_warnings}, errors: {_errors}.");
                            if (_errors == 0)
                            {
                                Debug.Log("Ready to play.");
                            }
                        }

                        private void Check(string name, string value)
                        {
                            Debug.Log($"{name}: {value}");
                            switch (name)
                            {
                                case "Text size":
                                    if (int.Parse(value) < 12)
                                    {
                                        Warn($"Text size {value} is small. 12 or more is easier to read.");
                                    }

                                    break;
                                case "Save slots":
                                    if (int.Parse(value) < 1)
                                    {
                                        Fail("No save slots: the game can't save.");
                                    }

                                    break;
                                case "Difficulty":
                                    if (value is not ("Story" or "Classic" or "Heroic" or "Custom"))
                                    {
                                        Fail($"Unknown difficulty: {value}. Choose Story, Classic, Heroic or Custom.");
                                    }

                                    break;
                                case "Starting zone":
                                    if (value.Length == 0)
                                    {
                                        Fail("No starting zone set.");
                                    }

                                    break;
                            }
                        }

                        private void Warn(string message)
                        {
                            Debug.LogWarning(message);
                            _warnings++;
                        }

                        private void Fail(string message)
                        {
                            Debug.LogError(message);
                            _errors++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.1.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: bad numbers and unknown settings",
                Prompt = """
                    Two last holes. A number that can't be read makes int.Parse throw, which would skip every check after it; and a setting with a misspelt name is silently ignored. So:

                    - Read the two numbers with int.TryParse. If one can't be read, Fail with `Text size must be a number, not '...'.` or `Save slots must be a number, not '...'.`, with the value in the quotes.
                    - Give the switch a default case that warns `Unknown setting: ` and the name, then a full stop.
                    - Add `;Music=Loud` to the end of the settings line.

                    The finished scene's start-up then logs:

                    ```text
                    Welcome to Emberfall.
                    Version 0.1
                    Text size: 10
                    Text size 10 is small. 12 or more is easier to read.
                    Save slots: 0
                    No save slots: the game can't save.
                    Difficulty: Hard
                    Unknown difficulty: Hard. Choose Story, Classic, Heroic or Custom.
                    Starting zone: Ember Road
                    Music: Loud
                    Unknown setting: Music.
                    Checks done. Warnings: 2, errors: 2.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        private int _warnings;
                        private int _errors;

                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            string settings = "Text size=10;Save slots=0;Difficulty=Hard;Starting zone=Ember Road";
                            foreach (string setting in settings.Split(';'))
                            {
                                string[] parts = setting.Split('=');
                                Check(parts[0], parts[1]);
                            }

                            Debug.Log($"Checks done. Warnings: {_warnings}, errors: {_errors}.");
                            if (_errors == 0)
                            {
                                Debug.Log("Ready to play.");
                            }
                        }

                        private void Check(string name, string value)
                        {
                            Debug.Log($"{name}: {value}");
                            switch (name)
                            {
                                case "Text size":
                                    if (int.Parse(value) < 12)
                                    {
                                        Warn($"Text size {value} is small. 12 or more is easier to read.");
                                    }

                                    break;
                                case "Save slots":
                                    if (int.Parse(value) < 1)
                                    {
                                        Fail("No save slots: the game can't save.");
                                    }

                                    break;
                                case "Difficulty":
                                    if (value is not ("Story" or "Classic" or "Heroic" or "Custom"))
                                    {
                                        Fail($"Unknown difficulty: {value}. Choose Story, Classic, Heroic or Custom.");
                                    }

                                    break;
                                case "Starting zone":
                                    if (value.Length == 0)
                                    {
                                        Fail("No starting zone set.");
                                    }

                                    break;
                            }
                        }

                        private void Warn(string message)
                        {
                            Debug.LogWarning(message);
                            _warnings++;
                        }

                        private void Fail(string message)
                        {
                            Debug.LogError(message);
                            _errors++;
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to Emberfall.\nVersion 0.1\nText size: 10\nText size 10 is small. 12 or more is easier to read.\nSave slots: 0\nNo save slots: the game can't save.\nDifficulty: Hard\nUnknown difficulty: Hard. Choose Story, Classic, Heroic or Custom.\nStarting zone: Ember Road\nMusic: Loud\nUnknown setting: Music.\nChecks done. Warnings: 2, errors: 2.",
                MustContain = ["int.TryParse(value, out int", "default:", "Unknown setting: {name}.", ";Music=Loud"],
                MustNotContain = ["int.Parse(", "Unknown setting: Music"],
                Hint = "if (!int.TryParse(value, out int textSize)) fails; else if (textSize < 12) warns. The same for save slots. default: goes last in the switch, with Warn and break;.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the first scene
                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        private int _warnings;
                        private int _errors;

                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            string settings = "Text size=10;Save slots=0;Difficulty=Hard;Starting zone=Ember Road;Music=Loud";
                            foreach (string setting in settings.Split(';'))
                            {
                                string[] parts = setting.Split('=');
                                Check(parts[0], parts[1]);
                            }

                            Debug.Log($"Checks done. Warnings: {_warnings}, errors: {_errors}.");
                            if (_errors == 0)
                            {
                                Debug.Log("Ready to play.");
                            }
                        }

                        private void Check(string name, string value)
                        {
                            Debug.Log($"{name}: {value}");
                            switch (name)
                            {
                                case "Text size":
                                    if (!int.TryParse(value, out int textSize))
                                    {
                                        Fail($"Text size must be a number, not '{value}'.");
                                    }
                                    else if (textSize < 12)
                                    {
                                        Warn($"Text size {textSize} is small. 12 or more is easier to read.");
                                    }

                                    break;
                                case "Save slots":
                                    if (!int.TryParse(value, out int saveSlots))
                                    {
                                        Fail($"Save slots must be a number, not '{value}'.");
                                    }
                                    else if (saveSlots < 1)
                                    {
                                        Fail("No save slots: the game can't save.");
                                    }

                                    break;
                                case "Difficulty":
                                    if (value is not ("Story" or "Classic" or "Heroic" or "Custom"))
                                    {
                                        Fail($"Unknown difficulty: {value}. Choose Story, Classic, Heroic or Custom.");
                                    }

                                    break;
                                case "Starting zone":
                                    if (value.Length == 0)
                                    {
                                        Fail("No starting zone set.");
                                    }

                                    break;
                                default:
                                    Warn($"Unknown setting: {name}.");
                                    break;
                            }
                        }

                        private void Warn(string message)
                        {
                            Debug.LogWarning(message);
                            _warnings++;
                        }

                        private void Fail(string message)
                        {
                            Debug.LogError(message);
                            _errors++;
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.1.10.pc1",
                Title = "Emberfall's own project",
                Steps = """
                    1. Open Unity Hub, click Projects, then New project.
                    2. Check the Editor version is the one you installed, and click the Universal 2D template.
                    3. Name the project Emberfall, choose a folder that doesn't sync to the cloud, and click Create project.
                    4. When Unity opens, open Assets, then Scenes, in the Project window. Rename SampleScene to FirstScene.
                    5. Press Ctrl+S.
                    """,
                Expected = """
                    Unity is open on Emberfall. The Hierarchy's top line says FirstScene, with Main Camera and Global Light 2D under it, and Assets/Scenes holds FirstScene. Unity Hub's Projects lists Emberfall beside Practice.
                    """,
                Troubleshooting = """
                    - Unity opened Practice instead: close it, and click Emberfall in the Hub's Projects.
                    - The scene's name in the Hierarchy didn't change: you renamed something else. Find SampleScene in Assets/Scenes and rename that.
                    - The bug icon says Release: that's fine for now. The last task switches to Debug mode, unless you set Code Optimization On Startup in lesson 5.1.9.
                    """,
            },
            new PcTask
            {
                Id = "5.1.10.pc2",
                Title = "The Startup script",
                Steps = """
                    1. In the Project window, click Assets. Choose Assets > Create > Scripting > MonoBehaviour Script, and name it Startup.
                    2. Double-click Startup to open it in your IDE.
                    3. Replace everything in the file with the code below: your step 8 script, as Unity has it. It starts with `using UnityEngine;`, and has no lines to build the scene and no Application.Run. Everything in it is C# 9 or older, so it works in Unity 6 as well as Unity 7.
                    4. Save, and switch to Unity. Check the Console window has no red compile errors.

                    ```
                    using UnityEngine;

                    public class Startup : MonoBehaviour
                    {
                        private int _warnings;
                        private int _errors;

                        void Start()
                        {
                            Debug.Log("Welcome to Emberfall.");
                            Debug.Log("Version 0.1");

                            string settings = "Text size=10;Save slots=0;Difficulty=Hard;Starting zone=Ember Road;Music=Loud";
                            foreach (string setting in settings.Split(';'))
                            {
                                string[] parts = setting.Split('=');
                                Check(parts[0], parts[1]);
                            }

                            Debug.Log($"Checks done. Warnings: {_warnings}, errors: {_errors}.");
                            if (_errors == 0)
                            {
                                Debug.Log("Ready to play.");
                            }
                        }

                        private void Check(string name, string value)
                        {
                            Debug.Log($"{name}: {value}");
                            switch (name)
                            {
                                case "Text size":
                                    if (!int.TryParse(value, out int textSize))
                                    {
                                        Fail($"Text size must be a number, not '{value}'.");
                                    }
                                    else if (textSize < 12)
                                    {
                                        Warn($"Text size {textSize} is small. 12 or more is easier to read.");
                                    }

                                    break;
                                case "Save slots":
                                    if (!int.TryParse(value, out int saveSlots))
                                    {
                                        Fail($"Save slots must be a number, not '{value}'.");
                                    }
                                    else if (saveSlots < 1)
                                    {
                                        Fail("No save slots: the game can't save.");
                                    }

                                    break;
                                case "Difficulty":
                                    if (value is not ("Story" or "Classic" or "Heroic" or "Custom"))
                                    {
                                        Fail($"Unknown difficulty: {value}. Choose Story, Classic, Heroic or Custom.");
                                    }

                                    break;
                                case "Starting zone":
                                    if (value.Length == 0)
                                    {
                                        Fail("No starting zone set.");
                                    }

                                    break;
                                default:
                                    Warn($"Unknown setting: {name}.");
                                    break;
                            }
                        }

                        private void Warn(string message)
                        {
                            Debug.LogWarning(message);
                            _warnings++;
                        }

                        private void Fail(string message)
                        {
                            Debug.LogError(message);
                            _errors++;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Project window shows Startup in Assets, and the Console window has no red lines.
                    """,
                Troubleshooting = """
                    - A red compile error: double-click it to go to the line, and compare it with the code above. The first error is the one to fix first.
                    - The class is called NewMonoBehaviourScript, or the file isn't called Startup: make both Startup.
                    - Your IDE opened only the one file: open it from Unity instead (lesson 5.1.8).
                    """,
            },
            new PcTask
            {
                Id = "5.1.10.pc3",
                Title = "Put it in the scene, and play",
                Steps = """
                    1. In the Hierarchy, click + and choose Create Empty. Name it Startup.
                    2. Drag the Startup script onto the Startup game object.
                    3. In the Console window, open the menu beside Clear and turn on Clear on Play.
                    4. Press Play. Read the Console window, and look at its three counters.
                    5. Click the yellow and red lines in turn, and double-click one to see where it came from.
                    6. Press Play to stop, and save the scene with Ctrl+S.
                    """,
                Expected = """
                    The Console window shows the twelve lines of the sample run, in order. The two warnings are yellow, `Text size 10 is small. 12 or more is easier to read.` and `Unknown setting: Music.`, and the two errors are red. The counters say 8 messages, 2 warnings and 2 errors.
                    """,
                Troubleshooting = """
                    - Nothing appears: check Startup is on the game object (its Inspector shows Startup (Script)), and that Start has a capital S.
                    - Every line appears twice: the script is on two game objects. Delete the extra one.
                    - The counters don't match: one kind may be hidden. Click each counter until all three are showing.
                    - Unity won't play: there's a compile error. Fix it first.
                    """,
            },
            new PcTask
            {
                Id = "5.1.10.pc4",
                Title = "Settings that pass",
                Steps = """
                    1. In your IDE, change the settings line to the one below, and save.
                    2. Switch to Unity and press Play.
                    3. Press Play to stop.

                    ```text
                    Text size=16;Save slots=3;Difficulty=Classic;Starting zone=Ember Road
                    ```
                    """,
                Expected = """
                    No yellow or red lines. The Console window shows the welcome, the version and the four settings, then `Checks done. Warnings: 0, errors: 0.` and `Ready to play.`: 8 messages, 0 warnings, 0 errors.
                    """,
                Troubleshooting = """
                    - A setting is reported as unknown: check its name's spelling and capitals in the line, such as Starting zone, with a small z.
                    - A number is reported as not a number: check there's no space between the = and the digits.
                    - The old lines are still there: Clear on Play is off. Turn it on from the menu beside Clear.
                    """,
            },
            new PcTask
            {
                Id = "5.1.10.pc5",
                Title = "Watch the checks run",
                Steps = """
                    1. Make sure the bug icon says Debug mode (lesson 5.1.9).
                    2. In your IDE, put a breakpoint on the first line of Check, the Debug.Log line.
                    3. Attach to Unity, and press Play.
                    4. At each pause, look at name and value, then continue.
                    5. When the game has finished, stop debugging and stop Play mode.
                    """,
                Expected = """
                    The game pauses in Check four times, once for each setting, in order: Text size and 16, Save slots and 3, Difficulty and Classic, Starting zone and Ember Road. After the last continue, the Console window ends with `Ready to play.`
                    """,
                Troubleshooting = """
                    - The game never pauses: check the bug icon says Debug, and attach before pressing Play.
                    - Unity stops responding: it's paused at your breakpoint. Go to your IDE and continue.
                    - You can't see name and value: hover over them, or open your IDE's list of local variables.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.1.10.d1",
                Prompt = """
                    This start-up check has an error in it, yet its summary says there are none, and it announces it's ready to play. Fix it so it logs:

                    ```text
                    Save slots: 0
                    No save slots: the game can't save.
                    Checks done. Warnings: 0, errors: 1.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        private int _warnings;
                        private int _errors;

                        void Start()
                        {
                            int saveSlots = 0;
                            Debug.Log($"Save slots: {saveSlots}");
                            if (saveSlots < 1)
                            {
                                Fail("No save slots: the game can't save.");
                            }

                            Debug.Log($"Checks done. Warnings: {_warnings}, errors: {_errors}.");
                            if (_errors == 0)
                            {
                                Debug.Log("Ready to play.");
                            }
                        }

                        private void Warn(string message)
                        {
                            Debug.LogWarning(message);
                            _warnings++;
                        }

                        private void Fail(string message)
                        {
                            Debug.LogError(message);
                        }
                    }
                    """,
                ExpectedOutput = "Save slots: 0\nNo save slots: the game can't save.\nChecks done. Warnings: 0, errors: 1.",
                Hint = "The error is logged, so Fail runs. Compare Fail with Warn, line by line.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        private int _warnings;
                        private int _errors;

                        void Start()
                        {
                            int saveSlots = 0;
                            Debug.Log($"Save slots: {saveSlots}");
                            if (saveSlots < 1)
                            {
                                Fail("No save slots: the game can't save.");
                            }

                            Debug.Log($"Checks done. Warnings: {_warnings}, errors: {_errors}.");
                            if (_errors == 0)
                            {
                                Debug.Log("Ready to play.");
                            }
                        }

                        private void Warn(string message)
                        {
                            Debug.LogWarning(message);
                            _warnings++;
                        }

                        private void Fail(string message)
                        {
                            Debug.LogError(message);
                            _errors++;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.1.10.d2",
                Prompt = """
                    This won't build: **CS0163**, Control cannot fall through from one case label ('case "Text size":') to another. Fix it so it logs:

                    ```text
                    Text size: 10
                    Text size 10 is small. 12 or more is easier to read.
                    Save slots: 3
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Check("Text size", "10");
                            Check("Save slots", "3");
                        }

                        private void Check(string name, string value)
                        {
                            Debug.Log($"{name}: {value}");
                            switch (name)
                            {
                                case "Text size":
                                    if (int.TryParse(value, out int textSize) && textSize < 12)
                                    {
                                        Debug.LogWarning($"Text size {textSize} is small. 12 or more is easier to read.");
                                    }

                                case "Save slots":
                                    if (int.TryParse(value, out int saveSlots) && saveSlots < 1)
                                    {
                                        Debug.LogError("No save slots: the game can't save.");
                                    }

                                    break;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Text size: 10\nText size 10 is small. 12 or more is easier to read.\nSave slots: 3",
                Hint = "In C#, every case must end before the next one starts (lesson 1.4.10). What's missing at the end of the first?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Startup").AddComponent<Startup>();
                    Application.Run();

                    public class Startup : MonoBehaviour
                    {
                        void Start()
                        {
                            Check("Text size", "10");
                            Check("Save slots", "3");
                        }

                        private void Check(string name, string value)
                        {
                            Debug.Log($"{name}: {value}");
                            switch (name)
                            {
                                case "Text size":
                                    if (int.TryParse(value, out int textSize) && textSize < 12)
                                    {
                                        Debug.LogWarning($"Text size {textSize} is small. 12 or more is easier to read.");
                                    }

                                    break;
                                case "Save slots":
                                    if (int.TryParse(value, out int saveSlots) && saveSlots < 1)
                                    {
                                        Debug.LogError("No save slots: the game can't save.");
                                    }

                                    break;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the start-up script log warnings and errors instead of throwing at the first problem?",
                null,
                ["So one run reports every problem, and the counts say whether the game is fit to play", "Because Unity can't throw exceptions", "Because exceptions are slower than logs", "So the player never sees anything"],
                0,
                "Throwing would stop at the first problem and skip the rest of Start. Logging each one and carrying on shows them all at once."),
            new QuizQuestion(
                "Why does the finished script read numbers with int.TryParse rather than int.Parse?",
                null,
                ["A setting that isn't a number would make int.Parse throw, skipping every check after it", "int.Parse doesn't exist in Unity", "TryParse is shorter", "int.Parse only reads strings with spaces"],
                0,
                "An exception in Start skips the rest of it. TryParse lets the check report the bad value and carry on."),
            new QuizQuestion(
                "What do Warn and Fail add over calling LogWarning and LogError straight away?",
                null,
                ["They count each one too, in one place, so the summary can be worked out", "Colour in Sharpen", "They make the messages shorter", "Nothing: they're the same"],
                0,
                "Every warning and error goes through them, so the counts can't miss one, and there's one place to change how they look."),
            new QuizQuestion(
                "You move the finished script from your phone to Unity. What do you change?",
                null,
                ["using Sharpen.Engine; becomes using UnityEngine;, and the lines that build the scene and call Application.Run go", "Nothing at all", "Every Debug.Log becomes print", "The fields become public"],
                0,
                "The script stays as it is. In Unity, the scene holds the game object, and the Play button runs it."),
            new QuizQuestion(
                "A setting in the line is spelt Txt size=14. What does the finished script do?",
                null,
                ["Logs Txt size: 14, then warns Unknown setting: Txt size.", "Throws an exception", "Treats it as the text size", "Ignores it without a word"],
                0,
                "No case matches, so the default case warns. That's why it's there: a typo can't slip past unnoticed."),
        ],
        RecapCards =
        [
            new RecapCard("5.1.10.c1", "What does Emberfall's start-up script do?", "It welcomes the player and checks the settings before anything else, with a warning for odd ones, an error for wrong ones, and a summary at the end."),
            new RecapCard("5.1.10.c2", "Why check with TryParse in Start?", "Because an exception in Start skips the rest of it. TryParse lets a bad value be reported, and the other checks still run."),
            new RecapCard("5.1.10.c3", "Moving a script from Sharpen Engine to Unity: what changes?", "using UnityEngine; instead of using Sharpen.Engine;, and no lines to build the scene or call Application.Run."),
            new RecapCard("5.1.10.c4", "Why does the switch have a default case?", "So a setting with a name it doesn't know, such as a typo, gets a warning instead of being silently ignored."),
        ],
    };
}
