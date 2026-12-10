namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 4.9, Logging: the record a game keeps of what it does, for the day something goes wrong on a player's PC. Why
/// log and what to log, with the log kept apart from the player's screen; a logger of your own, handed a clock and a
/// destination, that stamps every line with the time; log levels and a minimum; structured lines, an event name with named
/// values, searched with LINQ; log files, appended a line at a time and rotated; and reading a log to find a bug, ending
/// with a flight recorder for a dungeon delve that draws on the whole of Part 4. It's for someone who has finished Parts 1
/// to 3 and units 4.1 to 4.8. No logging library is used: the logger is a class the learner writes, Microsoft.Extensions.
/// Logging and Unity's Debug.Log are only described, and timestamps come from lesson 4.5.5's fake clock, so every checked
/// line is the same on every run. Log files rotate by counting lines, not bytes, because a line break's size differs
/// between devices (lesson 4.7.3). No checked program prints .NET's own exception messages, a stack trace, a path with a
/// separator or an unsorted listing, and no example or solution ends with an uncaught exception.
/// </summary>
internal static class Unit_4_9
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyLog(),
        ALoggerOfYourOwn(),
        LogLevels(),
        MessagesYouCanSearch(),
        WritingALogFile(),
        ReadingALogToFindABug(),
        ProjectTheDungeonsFlightRecorder(),
    ];

    private static LessonContent WhyLog() => new()
    {
        LessonId = "4.9.1",
        Concept = """
            Lesson 4.3.6's trace lines showed a whole run, and once the bug was fixed you took them out. But the worst bugs don't happen while you're watching. They happen on a player's PC, six hours in, and all you get is a message: "My gold vanished after I rested at the inn." There's no debugger on their PC and nothing to step through. The only witness is whatever the game wrote down as it ran.

            **Logging** is writing a record of what a program does as it runs, to read later when something goes wrong. The record is the program's **log** (lesson 2.15.6). Unlike trace lines, logging stays in the game for good, and it's always on.

            **Why you'd want it.** Emberfall will run for hundreds of hours on computers you'll never see. When a player sends you their log with a bug report, you can read what happened, in order: they rested, the game saved, the save loaded from its backup, and their gold was 0 from then on. Now you know where to look.

            Think of the book at a castle gate. Every watchman writes down who came and went, and with what. On a quiet night nobody reads it. But the morning the silver goes missing, the captain opens the book, and it tells her who came through the gate, and when.

            **The smallest program:**

            ```
            List<string> log = [];

            Log("Game started");
            Console.WriteLine("You wake at the Sleeping Fox.");

            int gold = 50;
            int price = 12;
            gold -= price;
            Console.WriteLine("You buy a lantern.");
            Log($"Bought lantern for {price} gold, {gold} left");

            Log("Game closed");

            Console.WriteLine();
            Console.WriteLine("The log:");
            foreach (string line in log)
            {
                Console.WriteLine(line);
            }

            void Log(string message) => log.Add(message);
            ```

            ```text
            You wake at the Sleeping Fox.
            You buy a lantern.

            The log:
            Game started
            Bought lantern for 12 gold, 38 left
            Game closed
            ```

            **Piece by piece:**

            - `log` is a list of strings (lesson 3.1.2): one line for each thing that happened, in the order it happened.
            - Log is a small method of your own. Every log line goes through it, so there's one place that decides where lines go. Lesson 4.9.2 turns it into a class.
            - The program has two outputs. The player's lines go to the console, where the player reads them. The log's lines go into the list, for you. Here the log is printed at the end so you can see it; lesson 4.9.5 writes it to a file instead.
            - The lantern's line says what happened and the values that matter: the price, and the gold left after paying.

            **Two readers.** The game's screen is for the player. The log is for you, so it can be short and exact, and it never needs to be polite. Emberfall's screen will be a scrolling log of prose too, but that one is written for the player, and Part 5 builds it. The log in this unit is yours.

            **What to log:**

            1. What happened: the game starting and closing, saving and loading, a quest taken or finished, gold changing hands, a fight won or lost.
            2. The values that matter, each with a word that says what it is.
            3. Decisions: which way an important if went, and why.
            4. Every exception caught at the edge: what was being done, and the exception's class and message (lesson 4.2.8). A catch block that logs never swallows.

            **What not to log:** the same thing hundreds of times a second, such as every turn of a busy loop; anything the player typed that isn't the game's business; and anything that changes the game. A log line only reports.

            **Common mistakes:**

            - Writing log lines on the player's screen. The player sees gibberish, and the log is gone when the window closes.
            - Lines with no values, such as `Bought something`. Bought what, for how much?
            - Logging before the change instead of after, so the line shows the old value.
            - Logging so much that the line that matters is lost among thousands.
            - `Log(gold)`, when Log takes a string: **CS1503**, Argument 1: cannot convert from 'int' to 'string'. Put the value into a $ string with words around it: `Log($"Gold is now {gold}")`.
            """,
        UnderTheHood = """
            **Why it's always on.** Trace lines are for a bug you already know about. A log is for the ones you don't know about yet, so it has to be there before they happen. That's why log lines are kept short and cheap: each costs a moment to build and a few bytes to keep, and a game writes thousands.

            **Three ways to see a run.** The debugger (unit 4.3) shows everything at one moment, on your own device. Trace lines show a run you're watching. A log shows a run you weren't there for, on someone else's device. All three find bugs; only the log works after the fact.

            **What a log isn't.** It isn't a save: the game never reads its log to decide what to do. It isn't for the player, so it doesn't need to be translated or kind. And it isn't a place for secrets, because a player can open it and send it to anyone.

            **Ready-made loggers.** Bigger C# apps use Microsoft.Extensions.Logging, a library from Microsoft that every part of an app writes its log through. Unity has its own, Debug.Log, which writes to Unity's Console window and to the game's log file, and Part 5 uses it. This unit builds a small logger of your own instead, so you know exactly what those do inside.
            """,
        Examples =
        [
            new WorkedExample(
                "Two readers",
                """
                List<string> log = [];

                Log("Game started");
                Console.WriteLine("You wake at the Sleeping Fox.");

                int gold = 50;
                int price = 12;
                gold -= price;
                Console.WriteLine("You buy a lantern.");
                Log($"Bought lantern for {price} gold, {gold} left");

                Log("Game closed");

                Console.WriteLine();
                Console.WriteLine("The log:");
                foreach (string line in log)
                {
                    Console.WriteLine(line);
                }

                void Log(string message) => log.Add(message);
                """,
                """
                This prints:

                ```text
                You wake at the Sleeping Fox.
                You buy a lantern.

                The log:
                Game started
                Bought lantern for 12 gold, 38 left
                Game closed
                ```

                The program from the Concept. The player's two lines are printed as the program runs. The three log lines go into the list, and only appear at the end, under their own heading, because this program prints its log to show you what's in it.

                The lantern's line is made after `gold -= price`, so it says 38: the gold the hero really has left.

                **Try this:** move the lantern's Log line above `gold -= price`. It still runs, and the log now claims 50 gold left, which was never true after the purchase.
                """),
            new WorkedExample(
                "A decision, logged",
                """
                List<string> log = [];
                (string Hero, int Gold)[] guests = [("Ayla", 5), ("Bram", 0)];

                foreach ((string hero, int gold) in guests)
                {
                    Rest(hero, gold);
                }

                Console.WriteLine();
                Console.WriteLine("The log:");
                foreach (string line in log)
                {
                    Console.WriteLine(line);
                }

                void Rest(string hero, int gold)
                {
                    const int Price = 1;
                    if (gold >= Price)
                    {
                        Console.WriteLine($"{hero} sleeps soundly.");
                        Log($"{hero} rested at the inn for {Price} gold, {gold - Price} left");
                    }
                    else
                    {
                        Console.WriteLine($"The innkeeper turns {hero} away.");
                        Log($"{hero} turned away from the inn: needs {Price} gold, has {gold}");
                    }
                }

                void Log(string message) => log.Add(message);
                """,
                """
                This prints:

                ```text
                Ayla sleeps soundly.
                The innkeeper turns Bram away.

                The log:
                Ayla rested at the inn for 1 gold, 4 left
                Bram turned away from the inn: needs 1 gold, has 0
                ```

                Each branch of the if writes a log line of its own, so the log shows which way the decision went, and the values it was made on. The player only sees that Bram was turned away. The log says why: he needed 1 gold and had none.

                If Bram's player wrote in to say the inn wouldn't let him rest, this one line would answer them.

                **Try this:** give Bram 3 gold in the guests array, and read both outputs again.
                """),
            new WorkedExample(
                "What a catch block caught",
                """
                List<string> log = [];
                Dictionary<string, string> quests = new()
                {
                    ["Z04-Q011"] = "The miller's lost dog",
                };

                string[] commands = ["open Z04-Q011", "open Z04-Q012"];
                foreach (string command in commands)
                {
                    try
                    {
                        Console.WriteLine(Open(command.Split(' ')[1]));
                    }
                    catch (QuestMissingException ex)
                    {
                        Console.WriteLine("That page of your journal is torn.");
                        Log($"While running '{command}': {ex.GetType().Name}: {ex.Message}");
                    }
                }

                Console.WriteLine();
                Console.WriteLine("The log:");
                foreach (string line in log)
                {
                    Console.WriteLine(line);
                }

                string Open(string id) => quests.TryGetValue(id, out string? title)
                    ? $"Quest: {title}"
                    : throw new QuestMissingException($"No quest {id} in the journal's table.");

                void Log(string message) => log.Add(message);

                class QuestMissingException(string message) : Exception(message)
                {
                }
                """,
                """
                This prints:

                ```text
                Quest: The miller's lost dog
                That page of your journal is torn.

                The log:
                While running 'open Z04-Q012': QuestMissingException: No quest Z04-Q012 in the journal's table.
                ```

                Lesson 4.2.8's two readers again, and now the report has a home. The player gets one calm line. The log gets what you need: the command that was running, the exception's class, and its message.

                The first command works, so it leaves no line in the log. A log records what happened that matters, not every step.

                **Try this:** add `"open Z04-Q013"` to the commands. The player sees the torn page twice, and the log has two lines, each naming the quest that's missing.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> log = [];
                int gold = 50;
                log.Add($"Bought rope, {gold} gold left");
                gold -= 3;
                Console.WriteLine(log[0]);
                """,
                "What does this print?",
                ["Bought rope, 50 gold left", "Bought rope, 47 gold left", "Bought rope, {gold} gold left", "Nothing: a list can't be read with [0]"],
                0,
                "The $ string is worked out when the line is added, while gold is still 50. Changing gold afterwards doesn't change text that's already made, so log a change after it happens."),
            new PredictQuestion(
                """
                List<string> log = [];
                int[] rolls = [3, 6, 2, 6];
                foreach (int roll in rolls)
                {
                    if (roll == 6)
                    {
                        log.Add($"Critical hit on a {roll}");
                    }
                }

                log.Add("Fight over");
                Console.WriteLine($"{log.Count} lines");
                """,
                "What does this print?",
                ["3 lines", "5 lines", "4 lines", "2 lines"],
                0,
                "Only the two sixes are logged inside the loop, then one line for the end of the fight. Logging only what matters keeps the log short enough to read."),
            new PredictQuestion(
                """
                List<string> log = [];
                int volume = 5;
                try
                {
                    volume = int.Parse("loud");
                }
                catch (FormatException)
                {
                }

                log.Add($"Settings loaded, volume {volume}");
                Console.WriteLine(string.Join(" | ", log));
                """,
                "What does this print?",
                ["Settings loaded, volume 5", "Settings loaded, volume loud", "A line about the FormatException, then Settings loaded, volume 5", "Nothing: the program crashes"],
                0,
                "int.Parse throws, and the empty catch block swallows the exception, so volume keeps its 5 and the log never hears of the failure. A line in the catch block would have recorded it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.9.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first log",
                Prompt = """
                    Make a list of strings called `log`, and a method `void Log(string message)` that adds a line to it. Log `Game started`, print `You wake at the Sleeping Fox.` for the player, then log `Game closed`. At the end, print an empty line, `The log:`, and each line of the log:

                    ```text
                    You wake at the Sleeping Fox.

                    The log:
                    Game started
                    Game closed
                    ```
                    """,
                ExpectedOutput = """
                    You wake at the Sleeping Fox.

                    The log:
                    Game started
                    Game closed
                    """,
                MustContain = ["List<string> log", "void Log(string message)"],
                MustNotContain = ["WriteLine(\"Game started", "WriteLine(\"Game closed"],
                Hint = "Log is one line: => log.Add(message);. The player's line uses Console.WriteLine; the log's lines use Log. A foreach prints the list at the end.",
                Solution = """
                    List<string> log = [];

                    Log("Game started");
                    Console.WriteLine("You wake at the Sleeping Fox.");
                    Log("Game closed");

                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Log(string message) => log.Add(message);
                    """,
            },
            new Exercise
            {
                Id = "4.9.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Values in the line",
                Prompt = """
                    A hero starts with 20 gold. Write a log list, a Log method, and a method `void Buy(string item, int price)` that takes the price off the gold, prints `You buy a rope.` for the player, then logs the price and the gold left after paying. Buy a rope for 3 and a torch for 2, then print the log:

                    ```text
                    You buy a rope.
                    You buy a torch.

                    The log:
                    Bought rope for 3 gold, 17 left
                    Bought torch for 2 gold, 15 left
                    ```
                    """,
                ExpectedOutput = """
                    You buy a rope.
                    You buy a torch.

                    The log:
                    Bought rope for 3 gold, 17 left
                    Bought torch for 2 gold, 15 left
                    """,
                MustContain = ["void Log(string message)", "void Buy(string item, int price)", "{gold} left"],
                MustNotContain = ["17 left", "15 left"],
                Hint = "Buy can change gold, a variable of the top-level statements, just as Log uses log. Take the price off first, then print, then log.",
                Solution = """
                    List<string> log = [];
                    int gold = 20;

                    Buy("rope", 3);
                    Buy("torch", 2);

                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Buy(string item, int price)
                    {
                        gold -= price;
                        Console.WriteLine($"You buy a {item}.");
                        Log($"Bought {item} for {price} gold, {gold} left");
                    }

                    void Log(string message) => log.Add(message);
                    """,
            },
            new Exercise
            {
                Id = "4.9.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Off the player's screen",
                Prompt = """
                    This program prints its log lines on the player's screen, marked `LOG:`. Give it a log list and a Log method, so the log's lines go into the list and are printed at the end under `The log:`:

                    ```text
                    The gates of Emberfall open.
                    You step onto the Ember Road.

                    The log:
                    Game started
                    Entered Z01
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("LOG: Game started");
                    Console.WriteLine("The gates of Emberfall open.");
                    Console.WriteLine("LOG: Entered Z01");
                    Console.WriteLine("You step onto the Ember Road.");
                    """,
                ExpectedOutput = """
                    The gates of Emberfall open.
                    You step onto the Ember Road.

                    The log:
                    Game started
                    Entered Z01
                    """,
                MustContain = ["void Log(string message)"],
                MustNotContain = ["LOG:"],
                Hint = "The two LOG: lines become Log(\"Game started\") and Log(\"Entered Z01\"). The player's lines stay as they are.",
                Solution = """
                    List<string> log = [];

                    Log("Game started");
                    Console.WriteLine("The gates of Emberfall open.");
                    Log("Entered Z01");
                    Console.WriteLine("You step onto the Ember Road.");

                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Log(string message) => log.Add(message);
                    """,
            },
            new Exercise
            {
                Id = "4.9.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Which way did it go?",
                Prompt = """
                    The crypt door needs the iron key. Write a log list, a Log method, and `void OpenDoor(string hero, bool hasKey)`. When the hero has the key, it prints `The crypt door swings open.` and logs `Ayla opened the crypt door with the iron key`. Otherwise it prints `The crypt door won't move.` and logs `Bram couldn't open the crypt door: no iron key`. Call it for Ayla, who has the key, and Bram, who hasn't, then print the log:

                    ```text
                    The crypt door swings open.
                    The crypt door won't move.

                    The log:
                    Ayla opened the crypt door with the iron key
                    Bram couldn't open the crypt door: no iron key
                    ```
                    """,
                ExpectedOutput = """
                    The crypt door swings open.
                    The crypt door won't move.

                    The log:
                    Ayla opened the crypt door with the iron key
                    Bram couldn't open the crypt door: no iron key
                    """,
                MustContain = ["void Log(string message)", "void OpenDoor(string hero, bool hasKey)"],
                MustNotContain = ["Log(\"Ayla", "Log(\"Bram"],
                Hint = "An if and an else, each with a line for the player and a line for the log. The log's lines put the hero's name in with a $ string.",
                Solution = """
                    List<string> log = [];

                    OpenDoor("Ayla", true);
                    OpenDoor("Bram", false);

                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void OpenDoor(string hero, bool hasKey)
                    {
                        if (hasKey)
                        {
                            Console.WriteLine("The crypt door swings open.");
                            Log($"{hero} opened the crypt door with the iron key");
                        }
                        else
                        {
                            Console.WriteLine("The crypt door won't move.");
                            Log($"{hero} couldn't open the crypt door: no iron key");
                        }
                    }

                    void Log(string message) => log.Add(message);
                    """,
            },
            new Exercise
            {
                Id = "4.9.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Don't swallow it, log it",
                Prompt = """
                    This settings loader reads two settings. The second, `textSize=huge`, isn't a number, so int.Parse throws a FormatException, and the empty catch block swallows it: the log never says anything went wrong. Catch it as `ex`, and log what was being read, the exception's class and the size that was kept:

                    ```text
                    Text size: 20

                    The log:
                    Text size set to 20
                    Couldn't read 'textSize=huge': FormatException, kept 20
                    ```
                    """,
                StarterCode = """
                    List<string> log = [];
                    int textSize = 16;

                    string[] settings = ["textSize=20", "textSize=huge"];
                    foreach (string setting in settings)
                    {
                        try
                        {
                            textSize = ReadTextSize(setting);
                            Log($"Text size set to {textSize}");
                        }
                        catch (FormatException)
                        {
                        }
                    }

                    Console.WriteLine($"Text size: {textSize}");
                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    int ReadTextSize(string setting) => int.Parse(setting.Split('=')[1]);

                    void Log(string message) => log.Add(message);
                    """,
                ExpectedOutput = """
                    Text size: 20

                    The log:
                    Text size set to 20
                    Couldn't read 'textSize=huge': FormatException, kept 20
                    """,
                MustContain = ["catch (FormatException ex)", "ex.GetType().Name"],
                MustNotContain = ["kept 20\""],
                Hint = "Inside the catch block, setting is the one that failed and textSize still holds the size that was kept. ex.GetType().Name gives the class's name.",
                Solution = """
                    List<string> log = [];
                    int textSize = 16;

                    string[] settings = ["textSize=20", "textSize=huge"];
                    foreach (string setting in settings)
                    {
                        try
                        {
                            textSize = ReadTextSize(setting);
                            Log($"Text size set to {textSize}");
                        }
                        catch (FormatException ex)
                        {
                            Log($"Couldn't read '{setting}': {ex.GetType().Name}, kept {textSize}");
                        }
                    }

                    Console.WriteLine($"Text size: {textSize}");
                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    int ReadTextSize(string setting) => int.Parse(setting.Split('=')[1]);

                    void Log(string message) => log.Add(message);
                    """,
            },
            new Exercise
            {
                Id = "4.9.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the loot run",
                Prompt = """
                    Without looking back, write a program with a log list and a Log method. Three foes drop gold: a rat 2, a wolf 5 and a bandit 12, kept in an array of tuples. For each, add the gold to a total, print `The rat drops 2 gold.` for the player, and log `Looted 2 gold from rat, total 2`. After the loop, log the end of the run. Then print the log:

                    ```text
                    The rat drops 2 gold.
                    The wolf drops 5 gold.
                    The bandit drops 12 gold.

                    The log:
                    Looted 2 gold from rat, total 2
                    Looted 5 gold from wolf, total 7
                    Looted 12 gold from bandit, total 19
                    Loot run over, 19 gold
                    ```
                    """,
                ExpectedOutput = """
                    The rat drops 2 gold.
                    The wolf drops 5 gold.
                    The bandit drops 12 gold.

                    The log:
                    Looted 2 gold from rat, total 2
                    Looted 5 gold from wolf, total 7
                    Looted 12 gold from bandit, total 19
                    Loot run over, 19 gold
                    """,
                MustContain = ["void Log(string message)", "foreach ("],
                MustNotContain = ["total 19", "over, 19"],
                Hint = "An array such as (string Foe, int Gold)[] drops = [(\"rat\", 2), ...]; and a foreach that takes each tuple apart. Add to the total before you log it.",
                Solution = """
                    List<string> log = [];
                    (string Foe, int Gold)[] drops = [("rat", 2), ("wolf", 5), ("bandit", 12)];
                    int total = 0;

                    foreach ((string foe, int gold) in drops)
                    {
                        total += gold;
                        Console.WriteLine($"The {foe} drops {gold} gold.");
                        Log($"Looted {gold} gold from {foe}, total {total}");
                    }

                    Log($"Loot run over, {total} gold");

                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Log(string message) => log.Add(message);
                    """,
            },
            new Exercise
            {
                Id = "4.9.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Too much to read",
                Prompt = """
                    This training fight logs every one of its 20 swings, so the two that matter, the critical hits, are lost in the crowd. Change it so the log has a line only for each critical hit, and one line at the end with the number of swings and the total damage:

                    ```text
                    The dummy is in pieces.

                    The log:
                    Critical hit on swing 7: 6 damage
                    Critical hit on swing 14: 6 damage
                    Training over: 20 swings, 66 damage
                    ```
                    """,
                StarterCode = """
                    List<string> log = [];
                    const int Swings = 20;
                    int total = 0;

                    for (int swing = 1; swing <= Swings; swing++)
                    {
                        bool critical = swing % 7 == 0;
                        int damage = critical ? 6 : 3;
                        total += damage;
                        Log($"Swing {swing}: {damage} damage");
                    }

                    Console.WriteLine("The dummy is in pieces.");
                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Log(string message) => log.Add(message);
                    """,
                ExpectedOutput = """
                    The dummy is in pieces.

                    The log:
                    Critical hit on swing 7: 6 damage
                    Critical hit on swing 14: 6 damage
                    Training over: 20 swings, 66 damage
                    """,
                MustNotContain = ["Swing {swing}", "66 damage\""],
                Hint = "Inside the loop, log only when critical is true. The summary goes after the loop, when total holds every swing's damage.",
                Solution = """
                    List<string> log = [];
                    const int Swings = 20;
                    int total = 0;

                    for (int swing = 1; swing <= Swings; swing++)
                    {
                        bool critical = swing % 7 == 0;
                        int damage = critical ? 6 : 3;
                        total += damage;
                        if (critical)
                        {
                            Log($"Critical hit on swing {swing}: {damage} damage");
                        }
                    }

                    Log($"Training over: {Swings} swings, {total} damage");

                    Console.WriteLine("The dummy is in pieces.");
                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Log(string message) => log.Add(message);
                    """,
            },
            new Exercise
            {
                Id = "4.9.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The ferry and its log",
                Prompt = """
                    The ferryman takes heroes across the Ashen Ford for 2 gold each. Write:

                    - `class FerryException(string message) : Exception(message)`, an exception of your own (lesson 4.1.7).
                    - `void Cross(string hero, int gold)`, which throws a FerryException with the message `Bram can't pay the fare.` when the hero has less than 2 gold. Otherwise it prints `Ayla crosses the ford.` and logs `Ayla paid the fare, 3 left`.
                    - A loop over the queue, Ayla with 5 gold, Bram with 1 and Cora with 2, that calls Cross inside a try. The catch block prints `The ferryman shakes his head.` for the player, and logs `Ferry refused: ` and the exception's message.

                    Count the heroes who crossed and who were refused, log `Ferry closed: 2 crossed, 1 refused` after the loop, and print the log:

                    ```text
                    Ayla crosses the ford.
                    The ferryman shakes his head.
                    Cora crosses the ford.

                    The log:
                    Ayla paid the fare, 3 left
                    Ferry refused: Bram can't pay the fare.
                    Cora paid the fare, 0 left
                    Ferry closed: 2 crossed, 1 refused
                    ```
                    """,
                ExpectedOutput = """
                    Ayla crosses the ford.
                    The ferryman shakes his head.
                    Cora crosses the ford.

                    The log:
                    Ayla paid the fare, 3 left
                    Ferry refused: Bram can't pay the fare.
                    Cora paid the fare, 0 left
                    Ferry closed: 2 crossed, 1 refused
                    """,
                MustContain = ["class FerryException", "catch (FerryException ex)", "void Log(string message)", "ex.Message"],
                MustNotContain = ["Log(\"Ferry refused", "2 crossed"],
                Hint = "crossed++ goes in the try block, after Cross, so it only counts when Cross didn't throw. refused++ goes in the catch block.",
                Solution = """
                    List<string> log = [];
                    (string Hero, int Gold)[] queue = [("Ayla", 5), ("Bram", 1), ("Cora", 2)];
                    int crossed = 0;
                    int refused = 0;

                    foreach ((string hero, int gold) in queue)
                    {
                        try
                        {
                            Cross(hero, gold);
                            crossed++;
                        }
                        catch (FerryException ex)
                        {
                            Console.WriteLine("The ferryman shakes his head.");
                            Log($"Ferry refused: {ex.Message}");
                            refused++;
                        }
                    }

                    Log($"Ferry closed: {crossed} crossed, {refused} refused");

                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Cross(string hero, int gold)
                    {
                        const int Fare = 2;
                        if (gold < Fare)
                        {
                            throw new FerryException($"{hero} can't pay the fare.");
                        }

                        Console.WriteLine($"{hero} crosses the ford.");
                        Log($"{hero} paid the fare, {gold - Fare} left");
                    }

                    void Log(string message) => log.Add(message);

                    class FerryException(string message) : Exception(message)
                    {
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.9.1.d1",
                Prompt = """
                    The log should say how much gold is left after each purchase, but every line shows the gold from before it. Fix Buy, so the program prints:

                    ```text
                    Bought lantern for 12 gold, 18 left
                    Bought rope for 3 gold, 15 left
                    ```
                    """,
                BrokenCode = """
                    List<string> log = [];
                    int gold = 30;

                    Buy("lantern", 12);
                    Buy("rope", 3);

                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Buy(string item, int price)
                    {
                        Log($"Bought {item} for {price} gold, {gold} left");
                        gold -= price;
                    }

                    void Log(string message) => log.Add(message);
                    """,
                ExpectedOutput = """
                    Bought lantern for 12 gold, 18 left
                    Bought rope for 3 gold, 15 left
                    """,
                Hint = "The $ string is made when Log is called. What does gold hold at that moment?",
                Solution = """
                    List<string> log = [];
                    int gold = 30;

                    Buy("lantern", 12);
                    Buy("rope", 3);

                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Buy(string item, int price)
                    {
                        gold -= price;
                        Log($"Bought {item} for {price} gold, {gold} left");
                    }

                    void Log(string message) => log.Add(message);
                    """,
            },
            new DebugDrill
            {
                Id = "4.9.1.d2",
                Prompt = """
                    The log's lines turn up among the player's lines, and the log printed at the end is empty. Fix Log, so the program prints:

                    ```text
                    You wake at the Sleeping Fox.

                    The log:
                    Game started
                    Game closed
                    ```
                    """,
                BrokenCode = """
                    List<string> log = [];

                    Log("Game started");
                    Console.WriteLine("You wake at the Sleeping Fox.");
                    Log("Game closed");

                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Log(string message) => Console.WriteLine(message);
                    """,
                ExpectedOutput = """
                    You wake at the Sleeping Fox.

                    The log:
                    Game started
                    Game closed
                    """,
                Hint = "Where does each log line go: the player's screen, or the list that's printed at the end?",
                Solution = """
                    List<string> log = [];

                    Log("Game started");
                    Console.WriteLine("You wake at the Sleeping Fox.");
                    Log("Game closed");

                    Console.WriteLine();
                    Console.WriteLine("The log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    void Log(string message) => log.Add(message);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is logging?",
                null,
                ["Writing a record of what a program does as it runs, to read later when something goes wrong", "Printing messages on the player's screen", "Saving the game so it can be loaded again", "Stopping the program at a line to look at its variables"],
                0,
                "A log is a record kept on purpose, all the time, for you to read after the fact, such as when a player sends a bug report."),
            new QuizQuestion(
                "How is a log different from lesson 4.3.6's trace lines?",
                null,
                ["A log stays in the game and is always on; trace lines are added for one bug and taken out", "A log is only for the player", "Trace lines are kept in a file and a log isn't", "There's no difference"],
                0,
                "Trace lines hunt a bug you know about. A log is there before you know there's a bug, so it has to be always on."),
            new QuizQuestion(
                "Which is the most useful log line?",
                null,
                ["Bought lantern for 12 gold, 38 left", "Bought something", "Purchase OK", "12 38"],
                0,
                "It says what happened and the values that matter, each with words that say what it is. The others leave you guessing."),
            new QuizQuestion(
                "Why keep the log off the player's screen?",
                null,
                ["It has a different reader: you need exact details, kept after the window closes; the player needs the game's own words", "Log lines are too long for a screen", "The console can only print one kind of line", "Players aren't allowed to read logs"],
                0,
                "The player's screen speaks in the game's voice. The log is short, exact and kept for later, which is what you need to find a bug."),
            new QuizQuestion(
                "A catch block logs what it caught, with its class and message, and lets the game carry on. Is the exception swallowed?",
                null,
                ["No: it's recorded with its details, so it can be found and fixed", "Yes: any catch block that carries on swallows", "Yes, unless it throws again", "No, because logging fixes the bug"],
                0,
                "Swallowing means the problem vanishes without a trace (lesson 4.2.8). A logged exception leaves a trace, which is exactly the point."),
        ],
        RecapCards =
        [
            new RecapCard("4.9.1.c1", "What is logging?", "Writing a record of what a program does as it runs, to read later when something goes wrong."),
            new RecapCard("4.9.1.c2", "What goes in a good log line?", "What happened, in a few words, and the values that matter, taken after the change."),
            new RecapCard("4.9.1.c3", "Who is the log for?", "You, the programmer. The player's screen is for the player; the log stays apart, short and exact."),
            new RecapCard("4.9.1.c4", "What should a catch block at the edge log?", "What was being done, and the exception's class and message, so it's never swallowed."),
        ],
    };

    private static LessonContent ALoggerOfYourOwn() => new()
    {
        LessonId = "4.9.2",
        Concept = """
            Lesson 4.9.1's Log was one line in one program. A whole game needs more. Every class that does something worth recording has to write to the same log, every line should look the same, and a line is far more useful when it says when it happened.

            A **logger** is the object a program writes its log through. It decides how every line looks and where it goes. You make one at the start, and hand it to every class that logs, through its constructor: **dependency injection** (lesson 4.5.2).

            A **timestamp** is the date and time something happened, written next to it, such as at the start of every line in a log.

            **Why you'd want it.** A player writes: "the game froze just after the bridge, about half past nine." With timestamps you find half past nine in the log at once. They show order and gaps too. A fight that started at 09:12:05 and ended at 09:31:40 took far too long, and a log that stops at 09:14 and starts again at 09:20 shows where the game stopped.

            Think of a post office. Every letter that passes through gets the same stamp, in the same place, with the date and time, whichever clerk handles it. Later, the stamps alone tell you the order the letters came in, and how long one sat in a drawer.

            **The smallest program:**

            ```
            FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
            Logger logger = new Logger(clock, Console.WriteLine);

            logger.Log("Game started");
            clock.Advance(TimeSpan.FromSeconds(95));
            logger.Log("Entered the Ashen Ford");

            sealed class Logger(TimeProvider clock, Action<string> write)
            {
                public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
            }

            sealed class FakeClock(DateTimeOffset start) : TimeProvider
            {
                private DateTimeOffset _now = start;

                public override DateTimeOffset GetUtcNow() => _now;

                public void Advance(TimeSpan time) => _now += time;
            }
            ```

            ```text
            09:00:00 Game started
            09:01:35 Entered the Ashen Ford
            ```

            **Piece by piece:**

            - Logger is handed two things by its primary constructor (lesson 2.4.7): a clock to ask the time, and `write`, an `Action<string>` (lesson 3.5.4), the method each finished line is handed to.
            - Log asks the clock once, writes the moment as `HH:mm:ss` (lesson 1.17.6), adds a space and the message, and hands the whole line to write.
            - `Console.WriteLine` without brackets is a method group (lesson 3.5.3): it's passed, not called, so the logger can call it with each line.
            - FakeClock is lesson 4.5.5's **fake** clock, so the checks print the same times on every run. The real game hands the logger `TimeProvider.System`.

            **Where the lines go.** The logger doesn't know, and doesn't need to. Hand it Console.WriteLine, and each line is printed. Hand it a list's Add, and each line is kept in memory, for a test to check:

            ```
            List<string> lines = [];
            Logger logger = new Logger(clock, lines.Add);
            ```

            Lesson 4.9.5 hands it a method that writes to a file. The format stays in one place, whatever the destination.

            **The rules:**

            1. Make one logger at the start, and hand it to every class that logs.
            2. The logger asks its clock for the time, once for each line.
            3. Every line starts with its timestamp.
            4. Stamp in **UTC** (lesson 1.17.4), so summer time never makes the log jump back an hour.
            5. In tests, hand the logger a fake clock and a list.

            **Common mistakes:**

            - `DateTime.Now` inside the logger. The stamps change on every run, so nothing can check them, and they're in local time.
            - `hh` instead of `HH`. Nine in the evening is stamped 09:00:00, just like nine in the morning.
            - `HH:MM:ss`. MM is the month, so every line in March says 03 where the minutes should be.
            - A class that makes a logger of its own with new. That's a **hidden dependency** (lesson 4.5.1): its lines use a clock nobody else can see or set.
            - Leaving out override on GetUtcNow: warning **CS0114**, and the logger asks the real clock after all (lesson 4.5.5).
            """,
        UnderTheHood = """
            **Why the time comes from outside.** A logger that read DateTime.Now itself would have a hidden dependency. Handed a TimeProvider, it stamps real times in the game and chosen times in tests. That's the whole reason this unit's checks can compare log lines exactly.

            **Full timestamps.** HH:mm:ss is enough for one session, and it fits on a phone. A log kept for days needs the date as well, so real logs write **ISO 8601** (lesson 1.17.6), biggest part first, such as `2026-03-14 09:01:35`, often with milliseconds and a Z for UTC: `2026-03-14T09:01:35.250Z`. Text like that sorts in the same order as the times. The `:` in a format is the culture's time separator (lesson 1.17.6), so a logger whose lines will be read back by code can pass CultureInfo.InvariantCulture to ToString, as that lesson did. Sharpen's programs all run in en-US, so this unit keeps the format short.

            **Ready-made loggers.** Microsoft.Extensions.Logging's loggers are handed to classes through their constructors, just like yours, and it writes their lines to the console and other places. Unity's Debug.Log writes to the Console window and the game's log file (Part 5). Underneath, they all do what yours does: stamp a line, and hand it to whatever writes it out.

            **Handed in, not reached for.** Lesson 2.6.5's GameLog.Instance could be reached from anywhere, which made it a hidden need of every method that used it. A logger that's handed in shows up in the constructor of every class that needs it, so you can see at a glance which classes write to the log, and a test can hand each one a logger of its own.
            """,
        Words =
        [
            new GlossaryWord("logger", "The object a program writes its log through. It decides how every line looks and where it goes."),
        ],
        Examples =
        [
            new WorkedExample(
                "Stamped lines",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, Console.WriteLine);

                logger.Log("Game started");
                clock.Advance(TimeSpan.FromSeconds(95));
                logger.Log("Entered the Ashen Ford");

                sealed class Logger(TimeProvider clock, Action<string> write)
                {
                    public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                This prints:

                ```text
                09:00:00 Game started
                09:01:35 Entered the Ashen Ford
                ```

                The program from the Concept. The clock starts at 09:00 on 14 March 2026, UTC. The first line is stamped with that moment. Advance moves the clock on 95 seconds, which is 1 minute and 35 seconds, and the second line is stamped 09:01:35.

                The logger never prints anything itself. It builds each line and hands it to write, which here is Console.WriteLine.

                **Try this:** change `HH:mm:ss` to `yyyy-MM-dd HH:mm:ss`. Every line now starts with the date as well.
                """),
            new WorkedExample(
                "One logger, two classes",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, Console.WriteLine);
                Shop shop = new Shop(logger);
                Inn inn = new Inn(logger);

                shop.Sell("rope", 3);
                clock.Advance(TimeSpan.FromMinutes(20));
                inn.Rest("Ayla");

                sealed class Shop(Logger logger)
                {
                    public void Sell(string item, int price) => logger.Log($"Shop sold {item} for {price} gold");
                }

                sealed class Inn(Logger logger)
                {
                    public void Rest(string hero) => logger.Log($"Inn: {hero} rested for 1 gold");
                }

                sealed class Logger(TimeProvider clock, Action<string> write)
                {
                    public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                This prints:

                ```text
                09:00:00 Shop sold rope for 3 gold
                09:20:00 Inn: Ayla rested for 1 gold
                ```

                One logger is made at the top and handed to both classes. Neither class knows about the clock or the console: each just calls Log. So both lines look the same, come out in the order they happened, and carry times from the same clock.

                Each class's constructor says it needs a Logger, so anyone reading the code can see which classes write to the log.

                **Try this:** give the logger `lines.Add` from a `List<string> lines = [];` instead of Console.WriteLine, and print `lines.Count` at the end. Nothing in Shop or Inn has to change.
                """),
            new WorkedExample(
                "Lines kept for a test",
                """
                using Xunit;

                public class LoggerTests
                {
                    private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    private readonly List<string> _lines = [];
                    private readonly Logger _logger;

                    public LoggerTests()
                    {
                        _logger = new Logger(_clock, _lines.Add);
                    }

                    [Fact]
                    public void A_line_starts_with_the_time()
                    {
                        _clock.Advance(TimeSpan.FromSeconds(95));

                        _logger.Log("Entered the Ashen Ford");

                        string[] expected = ["09:01:35 Entered the Ashen Ford"];
                        Assert.Equal(expected, _lines);
                    }

                    [Fact]
                    public void Lines_are_kept_in_order()
                    {
                        _logger.Log("Game started");
                        _clock.Advance(TimeSpan.FromMinutes(2));
                        _logger.Log("Game closed");

                        string[] expected = ["09:00:00 Game started", "09:02:00 Game closed"];
                        Assert.Equal(expected, _lines);
                    }
                }

                sealed class Logger(TimeProvider clock, Action<string> write)
                {
                    public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                The report:

                ```text
                Passed: LoggerTests.A_line_starts_with_the_time
                Passed: LoggerTests.Lines_are_kept_in_order
                ```

                Every test gets a new LoggerTests (lesson 4.4.8), so a fresh clock at 09:00, an empty list and a logger that adds to it. The logger is made in the constructor, because a field's initializer can't use another field.

                The tests check the exact text of each line, which is only possible because the clock is a fake: the same lines on every run, at any hour.

                **Try this:** change the logger's format to `HH:mm`. Both tests fail, and each failure shows the line it got.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 21, 30, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, Console.WriteLine);
                clock.Advance(TimeSpan.FromMinutes(45));
                logger.Log("Camp made");

                sealed class Logger(TimeProvider clock, Action<string> write)
                {
                    public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                "What does this print?",
                ["22:15:00 Camp made", "21:30:00 Camp made", "21:75:00 Camp made", "10:15:00 Camp made"],
                0,
                "The logger asks the clock when Log is called, after the 45 minutes have passed: 21:30 and 45 minutes is 22:15. HH is the 24-hour clock."),
            new PredictQuestion(
                """
                // Logger and FakeClock are the Concept's.
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                List<string> lines = [];
                Logger logger = new Logger(clock, lines.Add);
                logger.Log("Game saved");
                Console.WriteLine(lines.Count);
                """,
                "What does this print?",
                ["1", "09:00:00 Game saved, then 1", "0", "Nothing: lines.Add needs brackets"],
                0,
                "The logger hands each line to lines.Add, so the line goes into the list and nothing is printed until the last line prints the count."),
            new PredictQuestion(
                """
                DateTimeOffset evening = new DateTimeOffset(2026, 3, 14, 21, 5, 0, TimeSpan.Zero);
                Console.WriteLine($"{evening:hh:mm}");
                """,
                "What does this print?",
                ["09:05", "21:05", "9:05 PM", "21:5"],
                0,
                "hh is the hour on the 12-hour clock, with nothing to say it's evening. A log needs HH, the 24-hour clock."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.9.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Your own logger",
                Prompt = """
                    Write lesson 4.5.5's FakeClock, and `sealed class Logger(TimeProvider clock, Action<string> write)` with `Log(string message)`, which hands write the time as `HH:mm:ss`, a space and the message. Start the clock at 09:00 on 14 March 2026, UTC, and hand the logger Console.WriteLine. Log `Game started`, move the clock on 2 minutes, and log `Game closed`:

                    ```text
                    09:00:00 Game started
                    09:02:00 Game closed
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 Game started
                    09:02:00 Game closed
                    """,
                MustContain = ["class Logger(TimeProvider clock, Action<string> write)", "HH:mm:ss", "clock.Advance("],
                MustNotContain = ["\"09:", "DateTime.Now", "DateTimeOffset.UtcNow"],
                Hint = "Log is one line: write($\"{clock.GetUtcNow():HH:mm:ss} {message}\"). The FakeClock keeps a private DateTimeOffset and overrides GetUtcNow.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);

                    logger.Log("Game started");
                    clock.Advance(TimeSpan.FromMinutes(2));
                    logger.Log("Game closed");

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The date as well",
                Prompt = """
                    A log kept for days needs the date. Write FakeClock and a Logger whose lines start with the date and time as `yyyy-MM-dd HH:mm:ss`. Start the clock at 23:59 on 14 March 2026, UTC, log `Camp made`, move the clock on 3 minutes, and log `Watch changed`:

                    ```text
                    2026-03-14 23:59:00 Camp made
                    2026-03-15 00:02:00 Watch changed
                    ```
                    """,
                ExpectedOutput = """
                    2026-03-14 23:59:00 Camp made
                    2026-03-15 00:02:00 Watch changed
                    """,
                MustContain = ["class Logger(", "yyyy-MM-dd HH:mm:ss"],
                MustNotContain = ["\"2026-", "DateTime.Now"],
                Hint = "Only the format between the colon and the closing brace changes. The clock carries over into the next day by itself.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 23, 59, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);

                    logger.Log("Camp made");
                    clock.Advance(TimeSpan.FromMinutes(3));
                    logger.Log("Watch changed");

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():yyyy-MM-dd HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Hand it the clock",
                Prompt = """
                    This program hands the logger its clock, but the Logger was written to read `DateTimeOffset.UtcNow` for itself, so it has no constructor that takes a clock, and the program doesn't build. Give Logger a TimeProvider called clock as the first parameter of its primary constructor, and ask that clock instead:

                    ```text
                    09:00:00 Gates opened
                    09:30:00 Gates closed
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);

                    logger.Log("Gates opened");
                    clock.Advance(TimeSpan.FromMinutes(30));
                    logger.Log("Gates closed");

                    sealed class Logger(Action<string> write)
                    {
                        public void Log(string message) => write($"{DateTimeOffset.UtcNow:HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 Gates opened
                    09:30:00 Gates closed
                    """,
                MustContain = ["class Logger(TimeProvider clock, Action<string> write)", "clock.GetUtcNow()"],
                MustNotContain = ["DateTimeOffset.UtcNow"],
                Hint = "The program already calls new Logger(clock, Console.WriteLine), so the clock comes first. Then DateTimeOffset.UtcNow becomes clock.GetUtcNow().",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);

                    logger.Log("Gates opened");
                    clock.Advance(TimeSpan.FromMinutes(30));
                    logger.Log("Gates closed");

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.2.e4",
                Tier = ExerciseTier.Core,
                Title = "One logger, two classes",
                Prompt = """
                    Write FakeClock and Logger, and two classes that are handed the logger: `Smithy(Logger logger)` with `Repair(string item, int price)`, which logs `Smithy repaired iron sword for 6 gold`, and `Stable(Logger logger)` with `Hire(string horse)`, which logs `Stable hired out Bracken`. Make one logger that prints, and hand it to both. Repair the iron sword for 6 gold, move the clock on 15 minutes, and hire out Bracken:

                    ```text
                    09:00:00 Smithy repaired iron sword for 6 gold
                    09:15:00 Stable hired out Bracken
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 Smithy repaired iron sword for 6 gold
                    09:15:00 Stable hired out Bracken
                    """,
                MustContain = ["class Smithy(Logger logger)", "class Stable(Logger logger)", "class Logger(TimeProvider clock, Action<string> write)"],
                MustNotContain = ["\"09:", "Console.WriteLine($"],
                Hint = "The classes never print: each calls logger.Log with its line. new Smithy(logger) and new Stable(logger) are handed the same logger.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);
                    Smithy smithy = new Smithy(logger);
                    Stable stable = new Stable(logger);

                    smithy.Repair("iron sword", 6);
                    clock.Advance(TimeSpan.FromMinutes(15));
                    stable.Hire("Bracken");

                    sealed class Smithy(Logger logger)
                    {
                        public void Repair(string item, int price) => logger.Log($"Smithy repaired {item} for {price} gold");
                    }

                    sealed class Stable(Logger logger)
                    {
                        public void Hire(string horse) => logger.Log($"Stable hired out {horse}");
                    }

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Lines in a list",
                Prompt = """
                    Write FakeClock and Logger, and hand the logger the Add of a `List<string>` called `lines`, instead of Console.WriteLine. Log `Game started`, `Journal opened` 30 seconds later and `Map opened` 30 seconds after that. Then print how many lines the list holds, and its last line, which Last (lesson 3.8.5) gives you:

                    ```text
                    3 lines
                    Last: 09:01:00 Map opened
                    ```
                    """,
                ExpectedOutput = """
                    3 lines
                    Last: 09:01:00 Map opened
                    """,
                MustContain = ["lines.Add", "class Logger(TimeProvider clock, Action<string> write)"],
                MustNotContain = ["Console.WriteLine)", "\"09:"],
                Hint = "new Logger(clock, lines.Add) passes the list's Add method. The logger puts each line in the list, so the only printing is the two lines at the end.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add);

                    logger.Log("Game started");
                    clock.Advance(TimeSpan.FromSeconds(30));
                    logger.Log("Journal opened");
                    clock.Advance(TimeSpan.FromSeconds(30));
                    logger.Log("Map opened");

                    Console.WriteLine($"{lines.Count} lines");
                    Console.WriteLine($"Last: {lines.Last()}");

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: tests for the logger",
                Prompt = """
                    Without looking back, write FakeClock, Logger and `public class LoggerTests`. Its constructor makes the logger from a fresh clock at 09:00 on 14 March 2026, UTC, and the Add of an empty list, all kept in fields. Then two tests:

                    - `A_line_starts_with_the_time`: move the clock on 95 seconds, log `Entered the Ashen Ford`, and check the list holds exactly `09:01:35 Entered the Ashen Ford`.
                    - `Each_line_asks_the_clock_again`: log `Fight started`, move the clock on 3 minutes, log `Fight won`, and check both lines, in order.

                    ```text
                    Passed: LoggerTests.A_line_starts_with_the_time
                    Passed: LoggerTests.Each_line_asks_the_clock_again
                    ```
                    """,
                ExpectedOutput = """
                    Passed: LoggerTests.A_line_starts_with_the_time
                    Passed: LoggerTests.Each_line_asks_the_clock_again
                    """,
                MustContain = ["using Xunit;", "public class LoggerTests", "[Fact]", "Assert.Equal(", "_lines.Add"],
                Hint = "A field's initializer can't use another field, so the constructor makes the logger: _logger = new Logger(_clock, _lines.Add);. Compare with a string[] of the lines you expect.",
                Solution = """
                    using Xunit;

                    public class LoggerTests
                    {
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        private readonly List<string> _lines = [];
                        private readonly Logger _logger;

                        public LoggerTests()
                        {
                            _logger = new Logger(_clock, _lines.Add);
                        }

                        [Fact]
                        public void A_line_starts_with_the_time()
                        {
                            _clock.Advance(TimeSpan.FromSeconds(95));

                            _logger.Log("Entered the Ashen Ford");

                            string[] expected = ["09:01:35 Entered the Ashen Ford"];
                            Assert.Equal(expected, _lines);
                        }

                        [Fact]
                        public void Each_line_asks_the_clock_again()
                        {
                            _logger.Log("Fight started");
                            _clock.Advance(TimeSpan.FromMinutes(3));

                            _logger.Log("Fight won");

                            string[] expected = ["09:00:00 Fight started", "09:03:00 Fight won"];
                            Assert.Equal(expected, _lines);
                        }
                    }

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two places at once",
                Prompt = """
                    This game keeps its log in a list, for the bug report. While you're building it, you'd like to see each line as it's written too. Without changing Logger, hand it a lambda (lesson 3.6.1), `line => { ... }`, that prints each line and adds it to the list:

                    ```text
                    09:00:00 Game started
                    09:05:00 Quest taken
                    2 lines kept
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add);

                    logger.Log("Game started");
                    clock.Advance(TimeSpan.FromMinutes(5));
                    logger.Log("Quest taken");
                    Console.WriteLine($"{lines.Count} lines kept");

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 Game started
                    09:05:00 Quest taken
                    2 lines kept
                    """,
                MustContain = ["Console.WriteLine(line);", "lines.Add(line);"],
                MustNotContain = ["\"09:"],
                Hint = "A lambda with a block body can do two things: Console.WriteLine(line); then lines.Add(line);. It goes where lines.Add is now.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, line =>
                    {
                        Console.WriteLine(line);
                        lines.Add(line);
                    });

                    logger.Log("Game started");
                    clock.Advance(TimeSpan.FromMinutes(5));
                    logger.Log("Quest taken");
                    Console.WriteLine($"{lines.Count} lines kept");

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A morning at the inn",
                Prompt = """
                    The inn opens at 08:00. Write FakeClock and Logger, and `sealed class Inn(TimeProvider clock, Logger logger)`, handed the same clock as the logger:

                    - `Serve(string guest)` asks the clock the time. Before 08:00 it logs `Turned away Ayla: the inn opens at 08:00`. From 08:00 on it counts the guest and logs `Served Cora`.
                    - `Close()` logs `Closed with 2 guests served`.

                    Start the clock at 07:30 on 14 March 2026, UTC. Guests arrive in an array of tuples, each with the minutes to move the clock on before they're served: Ayla 0, Bram 20, Cora 20 and Dain 30. Serve each in turn, then close the inn:

                    ```text
                    07:30:00 Turned away Ayla: the inn opens at 08:00
                    07:50:00 Turned away Bram: the inn opens at 08:00
                    08:10:00 Served Cora
                    08:40:00 Served Dain
                    08:40:00 Closed with 2 guests served
                    ```
                    """,
                ExpectedOutput = """
                    07:30:00 Turned away Ayla: the inn opens at 08:00
                    07:50:00 Turned away Bram: the inn opens at 08:00
                    08:10:00 Served Cora
                    08:40:00 Served Dain
                    08:40:00 Closed with 2 guests served
                    """,
                MustContain = ["class Inn(TimeProvider clock, Logger logger)", "inn.Close()", "clock.Advance("],
                MustNotContain = ["\"07:", "\"08:", "2 guests"],
                Hint = "clock.GetUtcNow().Hour < 8 means the inn is still shut. A private int field counts the guests served, and Close puts it into its line.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 7, 30, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);
                    Inn inn = new Inn(clock, logger);

                    (string Guest, int Minutes)[] arrivals = [("Ayla", 0), ("Bram", 20), ("Cora", 20), ("Dain", 30)];
                    foreach ((string guest, int minutes) in arrivals)
                    {
                        clock.Advance(TimeSpan.FromMinutes(minutes));
                        inn.Serve(guest);
                    }

                    inn.Close();

                    sealed class Inn(TimeProvider clock, Logger logger)
                    {
                        private int _served = 0;

                        public void Serve(string guest)
                        {
                            if (clock.GetUtcNow().Hour < 8)
                            {
                                logger.Log($"Turned away {guest}: the inn opens at 08:00");
                                return;
                            }

                            _served++;
                            logger.Log($"Served {guest}");
                        }

                        public void Close() => logger.Log($"Closed with {_served} guests served");
                    }

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.9.2.d1",
                Prompt = """
                    The evening watch is stamped as if it were morning. Fix the logger's format, so the program prints:

                    ```text
                    21:00:00 Watch began
                    21:45:00 Wolves heard to the north
                    ```
                    """,
                BrokenCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 21, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);

                    logger.Log("Watch began");
                    clock.Advance(TimeSpan.FromMinutes(45));
                    logger.Log("Wolves heard to the north");

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():hh:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    21:00:00 Watch began
                    21:45:00 Wolves heard to the north
                    """,
                Hint = "Which format letters are the 12-hour clock, and which the 24-hour clock (lesson 1.17.6)?",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 21, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);

                    logger.Log("Watch began");
                    clock.Advance(TimeSpan.FromMinutes(45));
                    logger.Log("Wolves heard to the north");

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.9.2.d2",
                Prompt = """
                    Two hours pass between the lines, but the quarry's line says 09:00:00. The Quarry makes a logger of its own, with a clock of its own that never moves. Hand it the program's logger through a primary constructor instead, so it prints:

                    ```text
                    09:00:00 Shift began
                    11:00:00 Quarry dug 12 stone
                    ```
                    """,
                BrokenCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);
                    Quarry quarry = new Quarry();

                    logger.Log("Shift began");
                    clock.Advance(TimeSpan.FromHours(2));
                    quarry.Dig();

                    sealed class Quarry
                    {
                        private readonly Logger _logger = new Logger(new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero)), Console.WriteLine);

                        public void Dig() => _logger.Log("Quarry dug 12 stone");
                    }

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 Shift began
                    11:00:00 Quarry dug 12 stone
                    """,
                Hint = "Which clock does the quarry's logger ask? A class that's handed the logger uses the same clock as everyone else (lesson 4.5.2).",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine);
                    Quarry quarry = new Quarry(logger);

                    logger.Log("Shift began");
                    clock.Advance(TimeSpan.FromHours(2));
                    quarry.Dig();

                    sealed class Quarry(Logger logger)
                    {
                        public void Dig() => logger.Log("Quarry dug 12 stone");
                    }

                    sealed class Logger(TimeProvider clock, Action<string> write)
                    {
                        public void Log(string message) => write($"{clock.GetUtcNow():HH:mm:ss} {message}");
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a timestamp?",
                null,
                ["The date and time something happened, written next to it", "The time a program took to run", "A number that counts the lines in a log", "The clock a logger is handed"],
                0,
                "In a log, every line starts with its timestamp, so you can find a moment, see the order of events and spot gaps."),
            new QuizQuestion(
                "Why is the logger handed a TimeProvider, instead of reading DateTime.Now itself?",
                null,
                ["So tests can hand it a fake clock and get the same lines on every run", "Because DateTime.Now doesn't work in a class", "So the log is written faster", "Because only a TimeProvider can be formatted with HH:mm:ss"],
                0,
                "Handed its clock, the logger stamps real times in the game and chosen times in tests (lesson 4.5.5)."),
            new QuizQuestion(
                "What happens to each line in `new Logger(clock, lines.Add)`?",
                null,
                ["It's added to the list, and nothing is printed", "It's printed and added to the list", "It's printed, because a logger always prints", "Nothing: lines.Add must be called with brackets"],
                0,
                "lines.Add is passed as a method group. The logger calls it with each finished line, so the lines end up in the list."),
            new QuizQuestion(
                "Why stamp log lines in UTC?",
                null,
                ["UTC never changes for summer time, so the log never jumps back an hour", "UTC is shorter to write", "Local time can't be formatted", "Logs must always use the time in London"],
                0,
                "Local time can repeat an hour when the clocks go back. UTC moves steadily forward, so the stamps stay in order."),
            new QuizQuestion(
                "What is the logger in a program?",
                null,
                ["The object every log line goes through, which decides how lines look and where they go", "The file the log is written to", "The player who reads the log", "The list of lines"],
                0,
                "The logger owns the format. Where the lines go is the method it's handed, such as Console.WriteLine or a list's Add."),
        ],
        RecapCards =
        [
            new RecapCard("4.9.2.c1", "What is a logger?", "The object a program writes its log through. It decides how every line looks and where it goes."),
            new RecapCard("4.9.2.c2", "What is a timestamp?", "The date and time something happened, written next to it, such as at the start of every log line."),
            new RecapCard("4.9.2.c3", "How does a test check a logger's lines?", "Hand it a fake clock and a list's Add, then compare the list with the lines you expect."),
            new RecapCard("4.9.2.c4", "Why hand classes the logger, instead of letting them make one?", "Every class writes the same log with the same clock, you can see who logs from the constructors, and tests can swap both."),
        ],
    };

    private static LessonContent LogLevels() => new()
    {
        LessonId = "4.9.3",
        Concept = """
            A log that holds everything is nearly as useless as one that holds nothing. While you hunt a bug in the fight code, you want every roll of the dice. In the game players have, those thousands of rolls would bury the five lines that matter.

            A **log level** is how important a log message is, such as Debug, Info, Warning or Error, so you can choose how much to see. Every line is written with a level, and the logger is handed a minimum: lines below it are skipped.

            **Why you'd want it.** While you build the fight code, the minimum is Debug, and every roll is in the log. The game you ship uses Info: the story of the run, and anything that went wrong. If a player meets a bug you can't find, you can ask them to switch on a detailed log, and the Debug lines come back, with no change to the code.

            Think of a castle's watch. The guard on the wall notes every cart on the road. The sergeant only wants to hear about strangers, and the captain only about trouble. Each report has a weight, and each listener chooses how much to hear.

            **The four levels, from least to most important:**

            - Debug: details for finding bugs, such as a roll or a value halfway through a sum.
            - Info: the story of the run: started, saved, a quest finished.
            - Warning: something unexpected that the game coped with, such as a damaged save loaded from its backup.
            - Error: something that failed, such as an exception caught at the edge.

            **The smallest program:**

            ```
            FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
            Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

            logger.Debug("Rolled 17 to hit");
            logger.Info("Ayla defeated a Marsh Wolf");
            clock.Advance(TimeSpan.FromMinutes(5));
            logger.Warning("Save slot 1 was damaged, loaded its backup");
            logger.Error("Autosave failed: SaveFailedException");

            enum LogLevel { Debug, Info, Warning, Error }

            sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
            {
                public void Debug(string message) => Log(LogLevel.Debug, message);

                public void Info(string message) => Log(LogLevel.Info, message);

                public void Warning(string message) => Log(LogLevel.Warning, message);

                public void Error(string message) => Log(LogLevel.Error, message);

                public void Log(LogLevel level, string message)
                {
                    if (level < minimum)
                    {
                        return;
                    }

                    write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                }
            }

            sealed class FakeClock(DateTimeOffset start) : TimeProvider
            {
                private DateTimeOffset _now = start;

                public override DateTimeOffset GetUtcNow() => _now;

                public void Advance(TimeSpan time) => _now += time;
            }
            ```

            ```text
            09:00:00 [Info] Ayla defeated a Marsh Wolf
            09:05:00 [Warning] Save slot 1 was damaged, loaded its backup
            09:05:00 [Error] Autosave failed: SaveFailedException
            ```

            **Piece by piece:**

            - LogLevel is an enum (lesson 1.16.1), with its values written in order of importance, so Debug is 0 and Error is 3.
            - The logger is handed its minimum level, along with the clock and where to write.
            - `level < minimum` compares the numbers behind the names (lesson 1.16.3). The Debug line's 0 is below Info's 1, so Log returns before anything is written.
            - `[{level}]` puts the level's name into every line, so you can see each line's weight, and search for it.
            - Debug, Info, Warning and Error are short ways to call Log, so a call reads like what it means: `logger.Warning(...)`.

            **The rules:**

            1. Debug for details, Info for the story, Warning for trouble that was handled, Error for things that failed.
            2. Hand the logger a minimum: Debug while you build, Info in the game you ship.
            3. Switch Debug lines off with the minimum; don't delete them.
            4. Every line shows its level.

            **Common mistakes:**

            - Everything at Error. When every line is an alarm, nobody hears the real one.
            - An exception logged at Info, where it hides in the story.
            - `level <= minimum` or `level > minimum`, which skips the wrong lines.
            - Writing LogLevel's values in another order. The comparison follows the order they're written in.
            - `LogLevel.Information`: **CS0117**, 'LogLevel' does not contain a definition for 'Information'. This enum says Info.
            """,
        UnderTheHood = """
            **Words for numbers.** An enum's values are numbers with names (lesson 1.16.1): Debug is 0, Info 1, Warning 2 and Error 3, because that's the order they're written in. So one comparison, `level < minimum`, filters them all, and a level added at the end later, such as Critical after Error, slots straight into the order.

            **The cost of a skipped line.** A $ string is worked out before the method is called. So a skipped Debug line has already built its text by the time Log throws it away. That's nothing for a short line, but a Debug line that sums a whole inventory every turn costs time even when it's switched off. Real loggers have a method that asks whether a level is switched on, so you can check before doing the work.

            **Other names for the same idea.** Microsoft.Extensions.Logging has six levels, Trace, Debug, Information, Warning, Error and Critical, and a seventh, None, that switches logging off. Unity has Debug.Log, Debug.LogWarning and Debug.LogError, and its Console window can show or hide each kind (Part 5). The names differ, but the idea is the same everywhere: every line has a weight, and the reader chooses how much to see.
            """,
        Examples =
        [
            new WorkedExample(
                "Only what matters",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                logger.Debug("Rolled 17 to hit");
                logger.Info("Ayla defeated a Marsh Wolf");
                clock.Advance(TimeSpan.FromMinutes(5));
                logger.Warning("Save slot 1 was damaged, loaded its backup");
                logger.Error("Autosave failed: SaveFailedException");

                enum LogLevel { Debug, Info, Warning, Error }

                sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                {
                    public void Debug(string message) => Log(LogLevel.Debug, message);

                    public void Info(string message) => Log(LogLevel.Info, message);

                    public void Warning(string message) => Log(LogLevel.Warning, message);

                    public void Error(string message) => Log(LogLevel.Error, message);

                    public void Log(LogLevel level, string message)
                    {
                        if (level < minimum)
                        {
                            return;
                        }

                        write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                    }
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                This prints:

                ```text
                09:00:00 [Info] Ayla defeated a Marsh Wolf
                09:05:00 [Warning] Save slot 1 was damaged, loaded its backup
                09:05:00 [Error] Autosave failed: SaveFailedException
                ```

                The program from the Concept. The minimum is Info, so the roll, a Debug line, never reaches write. The other three are Info or above, and each shows its level in square brackets.

                Read only the levels, and you already know the run's shape: one thing happened, one thing went wrong but was coped with, and one thing failed.

                **Try this:** change the minimum to `LogLevel.Debug`, and the roll appears. Change it to `LogLevel.Error`, and only the last line is left.
                """),
            new WorkedExample(
                "The detailed log",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Debug);

                int wolf = 14;
                int[] hits = [5, 4, 6];
                foreach (int hit in hits)
                {
                    wolf = Math.Max(0, wolf - hit);
                    logger.Debug($"Ayla hits for {hit}, wolf at {wolf}");
                    clock.Advance(TimeSpan.FromSeconds(6));
                }

                logger.Info("Ayla defeated a Marsh Wolf");

                enum LogLevel { Debug, Info, Warning, Error }

                sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                {
                    public void Debug(string message) => Log(LogLevel.Debug, message);

                    public void Info(string message) => Log(LogLevel.Info, message);

                    public void Warning(string message) => Log(LogLevel.Warning, message);

                    public void Error(string message) => Log(LogLevel.Error, message);

                    public void Log(LogLevel level, string message)
                    {
                        if (level < minimum)
                        {
                            return;
                        }

                        write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                    }
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                This prints:

                ```text
                09:00:00 [Debug] Ayla hits for 5, wolf at 9
                09:00:06 [Debug] Ayla hits for 4, wolf at 5
                09:00:12 [Debug] Ayla hits for 6, wolf at 0
                09:00:18 [Info] Ayla defeated a Marsh Wolf
                ```

                With the minimum at Debug, every hit is in the log, six seconds apart. That's what you'd want while you work on the fight: each hit, and the wolf's health after it.

                With the minimum at Info, the same program prints only the last line. The Debug calls stay in the code, ready for the next time you need them.

                **Try this:** change the minimum to Info. Then change the last hit to 2, and add a Warning after the loop when the wolf is still standing.
                """),
            new WorkedExample(
                "Switching on the detailed log",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                logger.Info("Game started");
                logger.Debug("Inn price worked out: 1 gold");
                logger.Minimum = LogLevel.Debug;
                logger.Info("Detailed log switched on");
                logger.Debug("Inn price worked out: 1 gold");

                enum LogLevel { Debug, Info, Warning, Error }

                sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                {
                    public LogLevel Minimum { get; set; } = minimum;

                    public void Debug(string message) => Log(LogLevel.Debug, message);

                    public void Info(string message) => Log(LogLevel.Info, message);

                    public void Warning(string message) => Log(LogLevel.Warning, message);

                    public void Error(string message) => Log(LogLevel.Error, message);

                    public void Log(LogLevel level, string message)
                    {
                        if (level < Minimum)
                        {
                            return;
                        }

                        write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                    }
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                This prints:

                ```text
                09:00:00 [Info] Game started
                09:00:00 [Info] Detailed log switched on
                09:00:00 [Debug] Inn price worked out: 1 gold
                ```

                The minimum is now a property, Minimum, which starts at the level the logger was handed and can be changed while the game runs. The first Debug line is skipped. Then the player ticks "Detailed log" in the game's settings, which sets Minimum to Debug, and the same call now writes its line.

                The game logs the switch itself, at Info, so whoever reads the log knows why the details start there.

                **Try this:** set Minimum back to Info at the end, and add one more Debug line. It's skipped again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // LogLevel, Logger and FakeClock are the Concept's.
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Warning);
                logger.Debug("Rolled 3");
                logger.Info("Door opened");
                logger.Warning("Torch is low");
                logger.Error("Map failed to load");
                logger.Info("Door closed");
                """,
                "How many lines does this print?",
                ["2", "5", "3", "1"],
                0,
                "Only Warning and Error are at or above a Warning minimum. Both Info lines and the Debug line are skipped."),
            new PredictQuestion(
                """
                // Logger and FakeClock are the Concept's, but LogLevel is written like this:
                enum LogLevel { Error, Warning, Info, Debug }
                """,
                "With a minimum of Info, which calls write a line?",
                ["Info and Debug", "Info, Warning and Error", "Only Info", "All four"],
                0,
                "Now Error is 0, Warning 1, Info 2 and Debug 3. level < minimum skips Error and Warning, which are below 2: the opposite of what's wanted. The order of the values is the order of importance."),
            new PredictQuestion(
                """
                // LogLevel, Logger and FakeClock are the Concept's.
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Debug);
                logger.Log(LogLevel.Warning, "Bridge is out");
                """,
                "What does this print?",
                ["09:00:00 [Warning] Bridge is out", "09:00:00 Bridge is out", "[Warning] 09:00:00 Bridge is out", "Nothing: Log must be called through Warning"],
                0,
                "Log is public, so it can be called with any level. Warning is just a short way to make the same call."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.9.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Four levels",
                Prompt = """
                    Write FakeClock, `enum LogLevel { Debug, Info, Warning, Error }`, and a Logger handed a clock, where to write and a minimum level, with Debug, Info, Warning, Error and Log methods. Each line is the time, the level in square brackets and the message. With a minimum of Debug, log one line of each level:

                    ```text
                    09:00:00 [Debug] Rolled 17 to hit
                    09:00:00 [Info] Ayla defeated a Marsh Wolf
                    09:00:00 [Warning] Ayla is down to 9 health
                    09:00:00 [Error] Couldn't save: the disk is full
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 [Debug] Rolled 17 to hit
                    09:00:00 [Info] Ayla defeated a Marsh Wolf
                    09:00:00 [Warning] Ayla is down to 9 health
                    09:00:00 [Error] Couldn't save: the disk is full
                    """,
                MustContain = ["enum LogLevel", "LogLevel minimum", "logger.Debug(", "logger.Error("],
                MustNotContain = ["\"09:", "[Debug]", "[Info]"],
                Hint = "Log returns early when level < minimum, and otherwise writes $\"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}\". The other four methods each call Log with their level.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Debug);

                    logger.Debug("Rolled 17 to hit");
                    logger.Info("Ayla defeated a Marsh Wolf");
                    logger.Warning("Ayla is down to 9 health");
                    logger.Error("Couldn't save: the disk is full");

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The shipped log",
                Prompt = """
                    Write FakeClock, LogLevel and the Logger, with a minimum of Info. Log these, in order: Debug `Price of rope worked out: 3 gold`, Info `Sold rope for 3 gold`, Debug `Purse now 53 gold`. Move the clock on 10 minutes, then log Warning `Only 1 rope left in stock` and Info `Shop closed`. Only three lines get through:

                    ```text
                    09:00:00 [Info] Sold rope for 3 gold
                    09:10:00 [Warning] Only 1 rope left in stock
                    09:10:00 [Info] Shop closed
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] Sold rope for 3 gold
                    09:10:00 [Warning] Only 1 rope left in stock
                    09:10:00 [Info] Shop closed
                    """,
                MustContain = ["enum LogLevel", "logger.Debug(\"Price of rope", "logger.Debug(\"Purse now"],
                MustNotContain = ["\"09:"],
                Hint = "Make every call, the Debug ones too. The minimum decides which reach the console.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Debug("Price of rope worked out: 3 gold");
                    logger.Info("Sold rope for 3 gold");
                    logger.Debug("Purse now 53 gold");
                    clock.Advance(TimeSpan.FromMinutes(10));
                    logger.Warning("Only 1 rope left in stock");
                    logger.Info("Shop closed");

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Choose the levels",
                Prompt = """
                    This program logs everything at Info. Give each line the level it deserves: the two rolls are details for finding bugs, the rat's defeat is the story, Ayla's low health is trouble the game coped with, and the autosave is a failure. With the minimum at Info, it prints:

                    ```text
                    09:00:00 [Info] Ayla defeated a Barrow Rat
                    09:00:00 [Warning] Ayla is down to 6 health
                    09:00:00 [Error] Autosave failed: SaveFailedException
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Info("Ayla rolled 14 to hit");
                    logger.Info("Ayla rolled 19 to hit");
                    logger.Info("Ayla defeated a Barrow Rat");
                    logger.Info("Ayla is down to 6 health");
                    logger.Info("Autosave failed: SaveFailedException");

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] Ayla defeated a Barrow Rat
                    09:00:00 [Warning] Ayla is down to 6 health
                    09:00:00 [Error] Autosave failed: SaveFailedException
                    """,
                MustContain = ["logger.Debug(\"Ayla rolled 14", "logger.Debug(\"Ayla rolled 19", "logger.Warning(", "logger.Error("],
                Hint = "Debug, Info, Warning and Error are already there: change which one each call uses. Don't delete the rolls; a Debug level hides them.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Debug("Ayla rolled 14 to hit");
                    logger.Debug("Ayla rolled 19 to hit");
                    logger.Info("Ayla defeated a Barrow Rat");
                    logger.Warning("Ayla is down to 6 health");
                    logger.Error("Autosave failed: SaveFailedException");

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.3.e4",
                Tier = ExerciseTier.Core,
                Title = "A shop with levels",
                Prompt = """
                    Write FakeClock, LogLevel and the Logger, and `sealed class Shop(Logger logger)` with `int Buy(string item, int price, int gold)`, which gives back the gold left:

                    - When the hero can't pay, it logs at Warning `Couldn't sell iron helm: costs 15, hero has 2`, and gives back the gold unchanged.
                    - Otherwise it logs at Debug `Working out healing draught: 10 - 8`, then at Info `Sold healing draught for 8 gold`, and gives back what's left.

                    With a minimum of Info, buy a healing draught for 8 with 10 gold, then an iron helm for 15 with what's left:

                    ```text
                    09:00:00 [Info] Sold healing draught for 8 gold
                    09:00:00 [Warning] Couldn't sell iron helm: costs 15, hero has 2
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] Sold healing draught for 8 gold
                    09:00:00 [Warning] Couldn't sell iron helm: costs 15, hero has 2
                    """,
                MustContain = ["class Shop(Logger logger)", "int Buy(string item, int price, int gold)", "logger.Debug(", "logger.Warning("],
                MustNotContain = ["\"09:", "hero has 2"],
                Hint = "Check gold < price first, log the warning and return gold. After that, the hero can pay: log the sum at Debug, the sale at Info, and return gold - price.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);
                    Shop shop = new Shop(logger);

                    int gold = shop.Buy("healing draught", 8, 10);
                    shop.Buy("iron helm", 15, gold);

                    sealed class Shop(Logger logger)
                    {
                        public int Buy(string item, int price, int gold)
                        {
                            if (gold < price)
                            {
                                logger.Warning($"Couldn't sell {item}: costs {price}, hero has {gold}");
                                return gold;
                            }

                            logger.Debug($"Working out {item}: {gold} - {price}");
                            logger.Info($"Sold {item} for {price} gold");
                            return gold - price;
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Switch on the detailed log",
                Prompt = """
                    Write FakeClock, LogLevel and a Logger with a property `public LogLevel Minimum { get; set; }`, which starts at the level the logger is handed, and filter by it. Start at Info, and log Debug `Quest table loaded: 3 quests` and Info `Game started`. Then the player switches on the detailed log: set Minimum to Debug, log Info `Detailed log switched on`, and log Debug `Quest Z01-Q003 at step 2`:

                    ```text
                    09:00:00 [Info] Game started
                    09:00:00 [Info] Detailed log switched on
                    09:00:00 [Debug] Quest Z01-Q003 at step 2
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] Game started
                    09:00:00 [Info] Detailed log switched on
                    09:00:00 [Debug] Quest Z01-Q003 at step 2
                    """,
                MustContain = ["public LogLevel Minimum { get; set; }", "Minimum = LogLevel.Debug", "level < Minimum"],
                MustNotContain = ["\"09:"],
                Hint = "public LogLevel Minimum { get; set; } = minimum; starts the property at the primary constructor's value. Log compares with Minimum, not minimum.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Debug("Quest table loaded: 3 quests");
                    logger.Info("Game started");
                    logger.Minimum = LogLevel.Debug;
                    logger.Info("Detailed log switched on");
                    logger.Debug("Quest Z01-Q003 at step 2");

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public LogLevel Minimum { get; set; } = minimum;

                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < Minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: tests for the levels",
                Prompt = """
                    Without looking back, write FakeClock, LogLevel, the Logger and `public class LevelTests`. Its constructor makes a logger with a minimum of Warning, a clock at 09:00 on 14 March 2026, UTC, and the Add of an empty list. Then two tests:

                    - `Lines_below_the_minimum_are_skipped`: log Debug `Rolled 12` and Info `Gate opened`, and check the list is empty.
                    - `Lines_at_or_above_the_minimum_are_written`: log Warning `Lock is rusted` and Error `Gate jammed`, and check both lines, in order.

                    ```text
                    Passed: LevelTests.Lines_below_the_minimum_are_skipped
                    Passed: LevelTests.Lines_at_or_above_the_minimum_are_written
                    ```
                    """,
                ExpectedOutput = """
                    Passed: LevelTests.Lines_below_the_minimum_are_skipped
                    Passed: LevelTests.Lines_at_or_above_the_minimum_are_written
                    """,
                MustContain = ["public class LevelTests", "Assert.Empty(", "LogLevel.Warning)"],
                Hint = "Assert.Empty checks the list has nothing in it (lesson 4.4.4). The second test compares the list with a string[] of the two lines it expects.",
                Solution = """
                    using Xunit;

                    public class LevelTests
                    {
                        private readonly List<string> _lines = [];
                        private readonly Logger _logger;

                        public LevelTests()
                        {
                            FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                            _logger = new Logger(clock, _lines.Add, LogLevel.Warning);
                        }

                        [Fact]
                        public void Lines_below_the_minimum_are_skipped()
                        {
                            _logger.Debug("Rolled 12");
                            _logger.Info("Gate opened");

                            Assert.Empty(_lines);
                        }

                        [Fact]
                        public void Lines_at_or_above_the_minimum_are_written()
                        {
                            _logger.Warning("Lock is rusted");
                            _logger.Error("Gate jammed");

                            string[] expected = ["09:00:00 [Warning] Lock is rusted", "09:00:00 [Error] Gate jammed"];
                            Assert.Equal(expected, _lines);
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ask before the slow work",
                Prompt = """
                    Summary stands for slow work, such as counting a whole bag, and it prints a line so you can see when it runs. The Debug line is skipped at Info, but its $ string is built first, so Summary still runs. Give Logger `public bool IsEnabled(LogLevel level)`, which says whether a level gets through, use it in Log, and only build the Debug line when Debug is switched on:

                    ```text
                    09:00:00 [Info] Bag checked
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);
                    List<string> bag = ["rope", "torch", "map", "healing draught"];

                    logger.Debug($"Bag: {Summary()}");
                    logger.Info("Bag checked");

                    string Summary()
                    {
                        Console.WriteLine("(counting every item in the bag)");
                        return $"{bag.Count} items: {string.Join(", ", bag)}";
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "09:00:00 [Info] Bag checked",
                MustContain = ["public bool IsEnabled(LogLevel level)", "if (logger.IsEnabled(LogLevel.Debug))", "if (!IsEnabled(level))"],
                Hint = "IsEnabled is level >= minimum. Log returns when !IsEnabled(level). Wrap the Debug call in if (logger.IsEnabled(LogLevel.Debug)) { ... }.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);
                    List<string> bag = ["rope", "torch", "map", "healing draught"];

                    if (logger.IsEnabled(LogLevel.Debug))
                    {
                        logger.Debug($"Bag: {Summary()}");
                    }

                    logger.Info("Bag checked");

                    string Summary()
                    {
                        Console.WriteLine("(counting every item in the bag)");
                        return $"{bag.Count} items: {string.Join(", ", bag)}";
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public bool IsEnabled(LogLevel level) => level >= minimum;

                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (!IsEnabled(level))
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "One fight, two logs",
                Prompt = """
                    Write FakeClock, LogLevel and the Logger, and a method `void Fight(LogLevel minimum)` that makes its own clock at 09:00 on 14 March 2026, UTC, and a logger with that minimum, and runs this fight:

                    - Ayla has 20 health, and a Marsh Wolf 14. Ayla's hits are 5, 4 and 6; the wolf's are 8, 7 and 9. Health never goes below 0.
                    - Each round, Ayla hits first, logged at Debug: `Ayla hits for 5, wolf at 9`. If the wolf is at 0, log at Info `Ayla defeated a Marsh Wolf in 3 rounds`, and the fight is over.
                    - Then the wolf hits back, at Debug: `Wolf hits for 8, Ayla at 12`. When Ayla is at a quarter of her 20 health or less, log a Warning: `Ayla is down to 5 health`.
                    - Then the clock moves on 6 seconds, and the next round begins.

                    Print `Detailed log:` and run the fight at Debug, then print `Shipped log:` and run it again at Info:

                    ```text
                    Detailed log:
                    09:00:00 [Debug] Ayla hits for 5, wolf at 9
                    09:00:00 [Debug] Wolf hits for 8, Ayla at 12
                    09:00:06 [Debug] Ayla hits for 4, wolf at 5
                    09:00:06 [Debug] Wolf hits for 7, Ayla at 5
                    09:00:06 [Warning] Ayla is down to 5 health
                    09:00:12 [Debug] Ayla hits for 6, wolf at 0
                    09:00:12 [Info] Ayla defeated a Marsh Wolf in 3 rounds
                    Shipped log:
                    09:00:06 [Warning] Ayla is down to 5 health
                    09:00:12 [Info] Ayla defeated a Marsh Wolf in 3 rounds
                    ```
                    """,
                ExpectedOutput = """
                    Detailed log:
                    09:00:00 [Debug] Ayla hits for 5, wolf at 9
                    09:00:00 [Debug] Wolf hits for 8, Ayla at 12
                    09:00:06 [Debug] Ayla hits for 4, wolf at 5
                    09:00:06 [Debug] Wolf hits for 7, Ayla at 5
                    09:00:06 [Warning] Ayla is down to 5 health
                    09:00:12 [Debug] Ayla hits for 6, wolf at 0
                    09:00:12 [Info] Ayla defeated a Marsh Wolf in 3 rounds
                    Shipped log:
                    09:00:06 [Warning] Ayla is down to 5 health
                    09:00:12 [Info] Ayla defeated a Marsh Wolf in 3 rounds
                    """,
                MustContain = ["void Fight(LogLevel minimum)", "Fight(LogLevel.Debug)", "Fight(LogLevel.Info)", "logger.Warning("],
                MustNotContain = ["\"09:", "in 3 rounds\""],
                Hint = "A for loop over the rounds, from 1, can use round - 1 as the index into both arrays. Math.Max(0, health - hit) keeps health from going below 0, and break ends the fight.",
                Solution = """
                    Console.WriteLine("Detailed log:");
                    Fight(LogLevel.Debug);
                    Console.WriteLine("Shipped log:");
                    Fight(LogLevel.Info);

                    void Fight(LogLevel minimum)
                    {
                        FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        Logger logger = new Logger(clock, Console.WriteLine, minimum);
                        int ayla = 20;
                        int wolf = 14;
                        int[] aylaHits = [5, 4, 6];
                        int[] wolfHits = [8, 7, 9];

                        for (int round = 1; round <= aylaHits.Length; round++)
                        {
                            wolf = Math.Max(0, wolf - aylaHits[round - 1]);
                            logger.Debug($"Ayla hits for {aylaHits[round - 1]}, wolf at {wolf}");
                            if (wolf == 0)
                            {
                                logger.Info($"Ayla defeated a Marsh Wolf in {round} rounds");
                                break;
                            }

                            ayla = Math.Max(0, ayla - wolfHits[round - 1]);
                            logger.Debug($"Wolf hits for {wolfHits[round - 1]}, Ayla at {ayla}");
                            if (ayla <= 20 / 4)
                            {
                                logger.Warning($"Ayla is down to {ayla} health");
                            }

                            clock.Advance(TimeSpan.FromSeconds(6));
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.9.3.d1",
                Prompt = """
                    With a minimum of Info, this log should show the Info line and the Warning, but it only shows the Warning. Fix the comparison in Log, so it prints:

                    ```text
                    09:00:00 [Info] Bram opened the gate
                    09:00:00 [Warning] The gate's lock is rusted
                    ```
                    """,
                BrokenCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Debug("Rolled 12 to pick the lock");
                    logger.Info("Bram opened the gate");
                    logger.Warning("The gate's lock is rusted");

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level <= minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] Bram opened the gate
                    09:00:00 [Warning] The gate's lock is rusted
                    """,
                Hint = "Trace an Info line through Log: is Info <= Info? A line at exactly the minimum should get through.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Debug("Rolled 12 to pick the lock");
                    logger.Info("Bram opened the gate");
                    logger.Warning("The gate's lock is rusted");

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.9.3.d2",
                Prompt = """
                    With a minimum of Info, this log shows the dice roll and hides the error: the opposite of what it should do. Log is right; the enum isn't. Fix LogLevel, so the program prints:

                    ```text
                    09:00:00 [Info] Bram opened the gate
                    09:00:00 [Error] The gate jammed: GateException
                    ```
                    """,
                BrokenCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Debug("Rolled 12 to pick the lock");
                    logger.Info("Bram opened the gate");
                    logger.Error("The gate jammed: GateException");

                    enum LogLevel { Error, Warning, Info, Debug }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] Bram opened the gate
                    09:00:00 [Error] The gate jammed: GateException
                    """,
                Hint = "What number is each value of LogLevel? The comparison treats a bigger number as more important.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Debug("Rolled 12 to pick the lock");
                    logger.Info("Bram opened the gate");
                    logger.Error("The gate jammed: GateException");

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string message) => Log(LogLevel.Debug, message);

                        public void Info(string message) => Log(LogLevel.Info, message);

                        public void Warning(string message) => Log(LogLevel.Warning, message);

                        public void Error(string message) => Log(LogLevel.Error, message);

                        public void Log(LogLevel level, string message)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            write($"{clock.GetUtcNow():HH:mm:ss} [{level}] {message}");
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a log level?",
                null,
                ["How important a log message is, such as Debug, Info, Warning or Error, so you can choose how much to see", "How many lines a log file can hold", "The folder a log is kept in", "How deep in the call stack a line was written"],
                0,
                "Each line carries its weight, and the logger's minimum decides which weights get through."),
            new QuizQuestion(
                "The logger's minimum is Info. Which call writes nothing?",
                null,
                ["logger.Debug(\"Rolled 14\")", "logger.Info(\"Game saved\")", "logger.Warning(\"Torch is low\")", "logger.Error(\"Save failed\")"],
                0,
                "Debug is below Info, so its line is skipped. Info and everything above it are written."),
            new QuizQuestion(
                "A save was damaged, and the game loaded its backup and carried on. Which level fits?",
                null,
                ["Warning", "Error", "Debug", "Info"],
                0,
                "Something unexpected went wrong, but the game coped with it. Error is for things that failed outright."),
            new QuizQuestion(
                "Why switch Debug lines off with the minimum, rather than deleting them?",
                null,
                ["They can be switched back on for a bug you can't find, without changing the code", "Deleted lines still run", "The compiler needs every level to be used", "Debug lines make the game faster"],
                0,
                "A detailed log for one player's bug is a setting away, as long as the Debug lines are still in the code."),
            new QuizQuestion(
                "Why does `level < minimum` work on LogLevel?",
                null,
                ["An enum's values are numbers, in the order they're written, so the comparison follows the order of importance", "C# knows that Error is worse than Debug", "It compares the names alphabetically", "It doesn't: enums can't be compared"],
                0,
                "Debug is 0, Info 1, Warning 2 and Error 3, because that's the order they're written in (lesson 1.16.3)."),
        ],
        RecapCards =
        [
            new RecapCard("4.9.3.c1", "What is a log level?", "How important a log message is, such as Debug, Info, Warning or Error, so you can choose how much to see."),
            new RecapCard("4.9.3.c2", "What is each of the four levels for?", "Debug: details for finding bugs. Info: the story of the run. Warning: trouble that was handled. Error: something that failed."),
            new RecapCard("4.9.3.c3", "How does a logger skip lines?", "It's handed a minimum level, and Log returns without writing when level < minimum."),
            new RecapCard("4.9.3.c4", "Why does the order of LogLevel's values matter?", "The comparison uses the numbers behind the names, which follow the order they're written in."),
        ],
    };

    private static LessonContent MessagesYouCanSearch() => new()
    {
        LessonId = "4.9.4",
        Concept = """
            Two hundred hours of play make a log of thousands of lines, and questions about it are answered by searching it. How much gold did quests pay? Which foe takes the longest to beat? Did anyone finish Z01-Q003 twice? The best searcher is code, and code can only answer if every line about the same kind of thing is written the same way.

            Here are three lines about gold, written as sentences:

            ```text
            09:00:05 [Info] Ayla found 40 gold in the old mill
            09:12:30 [Info] Quest reward: 25g
            09:20:00 [Info] Looted 12 coins from a Barrow Rat
            ```

            They read well, but code can't add them up: the amount is in a different place in each, written three different ways.

            **Structured logging** is logging messages with named values, such as gold=120, written the same way each time, so they're easy to search and count. The same three lines, structured:

            ```text
            09:00:05 [Info] gold.earned amount=40 from=Z01-P004
            09:12:30 [Info] gold.earned amount=25 from=Z01-Q003
            09:20:00 [Info] gold.earned amount=12 from=F003
            ```

            After the time and the level comes the event's name, gold.earned, the same on every gold line. Then the named values: always `amount=`, always `from=`, with an id saying where the gold came from.

            **Why you'd want it.** Emberfall's balance is checked from logs: how long fights take, where the gold comes from, where players are beaten. With structured lines, each of those questions is a few lines of LINQ.

            Think of a library's cards. A note saying "that green book about dragons, by Orrin, I think" finds nothing. A card with the title, the author and the shelf in the same place on every card can be sorted, counted and searched by anyone.

            **The logger takes named values:**

            ```
            logger.Info("gold.earned", ("amount", 40), ("from", "Z01-P004"));
            ```

            **And writes them in Log:**

            ```
            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
            {
                if (level < minimum)
                {
                    return;
                }

                List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                foreach ((string key, object value) in values)
                {
                    parts.Add($"{key}={value}");
                }

                write(string.Join(" ", parts));
            }
            ```

            **Piece by piece:**

            - name is the event's name, such as gold.earned: what happened, written the same way every time.
            - `params (string Key, object Value)[] values` takes any number of named values (lesson 1.13.5). Each is a tuple (lesson 1.16.5) of a name and a value. The value is an object (lesson 2.8.9), so it can be a number or text.
            - `("amount", 40)` is one named value. The caller hands over the value itself, and the logger decides how it's written, so every line comes out the same.
            - The foreach takes each tuple apart (lesson 1.16.6) and adds `amount=40` to the parts. string.Join puts a space between them all.
            - Debug, Info, Warning and Error take the same parameters, and pass them straight on to Log.

            **Reading a line back.** A space separates every part, so Split(' ') takes a line apart: part 2 is the event's name, and the named values follow. A small static class does the reading:

            ```
            static class LogLine
            {
                public static string Event(string line) => line.Split(' ')[2];

                public static string Value(string line, string key)
                {
                    string start = key + "=";
                    foreach (string part in line.Split(' '))
                    {
                        if (part.StartsWith(start, StringComparison.Ordinal))
                        {
                            return part.Substring(start.Length);
                        }
                    }

                    throw new FormatException($"No {key} in: {line}");
                }
            }
            ```

            Value looks for the part that starts with `amount=` and gives back the rest of it. A line with no such name is a bug in whatever wrote it, so Value fails fast (lesson 4.2.1). Then adding up the gold is LINQ (unit 3.8):

            ```
            int earned = lines
                .Where(line => LogLine.Event(line) == "gold.earned")
                .Sum(line => int.Parse(LogLine.Value(line, "amount")));
            ```

            **The rules:**

            1. Every line starts with an event name, the same every time: a thing, a dot, and what happened to it, such as quest.finished.
            2. Hand the logger values by name, as data, and let it write them.
            3. One name for one thing, everywhere: always amount, never coins in one place and gold in another.
            4. Values are single words: ids and numbers. Log `quest=Z01-Q003`, not the quest's title, which has spaces and may be reworded.
            5. When you search, compare the event's name exactly.

            **Common mistakes:**

            - Two names for one event, gold.earned here and gold.gained there. A search for one misses the other.
            - A value with a space: `hero=Ayla Rose` splits into two parts, and Rose is lost.
            - The value in the name, such as gold.earned.40, which makes every amount a different event.
            - Searching with Contains: `line.Contains("gold")` finds gold.spent lines too, and any line with gold in a value.
            - Asking a line for a name it hasn't got, such as a quest.taken line's amount. Filter by the event first.
            """,
        UnderTheHood = """
            **Why the logger writes the values.** If callers built the text themselves, one would write `amount=40`, another `amount = 40` and a third `Amount=40`, and every search would have to know all three. Handed the values, the logger writes every line the same way, and a change of format is one change, in one place.

            **Why Split is enough.** The first three parts never move: time, level, event. The named values can come in any order, because Value finds them by name, not by position. A line with no values at all, such as `game.closed`, still has its event at part 2.

            **Ready-made structured logging.** Microsoft.Extensions.Logging uses message templates: text with names in braces, such as "Earned {Amount} gold from {Source}", handed over with the values. It keeps each value with its name, so tools can search them, while the line still reads as a sentence. Many teams write each line as **JSON** (lesson 4.8.2) instead, one object per line, which a JSON reader can take apart even when a value holds spaces.

            **Ids, not names.** A quest's title can be reworded, translated, or shared by two quests; its id never changes and never holds a space. Part 3's master tables turn an id back into a name whenever a person needs to read one.
            """,
        Examples =
        [
            new WorkedExample(
                "Named values, added up",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                List<string> lines = [];
                Logger logger = new Logger(clock, lines.Add, LogLevel.Info);

                logger.Info("gold.earned", ("amount", 40), ("from", "Z01-P004"));
                clock.Advance(TimeSpan.FromMinutes(12));
                logger.Info("gold.spent", ("amount", 8), ("on", "healing-draught"));
                clock.Advance(TimeSpan.FromMinutes(8));
                logger.Info("gold.earned", ("amount", 25), ("from", "Z01-Q003"));

                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }

                int earned = lines
                    .Where(line => LogLine.Event(line) == "gold.earned")
                    .Sum(line => int.Parse(LogLine.Value(line, "amount")));
                Console.WriteLine($"Earned: {earned}");

                static class LogLine
                {
                    public static string Event(string line) => line.Split(' ')[2];

                    public static string Value(string line, string key)
                    {
                        string start = key + "=";
                        foreach (string part in line.Split(' '))
                        {
                            if (part.StartsWith(start, StringComparison.Ordinal))
                            {
                                return part.Substring(start.Length);
                            }
                        }

                        throw new FormatException($"No {key} in: {line}");
                    }
                }

                enum LogLevel { Debug, Info, Warning, Error }

                sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                {
                    public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                    public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                    public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                    public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                    public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                    {
                        if (level < minimum)
                        {
                            return;
                        }

                        List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                        foreach ((string key, object value) in values)
                        {
                            parts.Add($"{key}={value}");
                        }

                        write(string.Join(" ", parts));
                    }
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                This prints:

                ```text
                09:00:00 [Info] gold.earned amount=40 from=Z01-P004
                09:12:00 [Info] gold.spent amount=8 on=healing-draught
                09:20:00 [Info] gold.earned amount=25 from=Z01-Q003
                Earned: 65
                ```

                The logger is handed a list's Add, so the lines are kept for the search at the end. Each call gives an event name and named values, and the logger writes them all in one shape.

                The search keeps the lines whose event is exactly gold.earned, reads each one's amount, parses it, and adds them up: 40 and 25. The gold.spent line has an amount too, but its event doesn't match, so it's left out.

                **Try this:** add up the gold spent as well, and print the change in the purse: 65 - 8.
                """),
            new WorkedExample(
                "Counting by a value",
                """
                string[] lines =
                [
                    "09:00:10 [Info] foe.defeated foe=F003 rounds=3",
                    "09:02:40 [Info] foe.defeated foe=F001 rounds=4",
                    "09:02:40 [Info] gold.earned amount=12 from=F001",
                    "09:07:30 [Info] foe.defeated foe=F003 rounds=2",
                ];

                var wins = lines
                    .Where(line => LogLine.Event(line) == "foe.defeated")
                    .CountBy(line => LogLine.Value(line, "foe"))
                    .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                foreach (var win in wins)
                {
                    Console.WriteLine($"{win.Key}: defeated {win.Value} times");
                }

                int rounds = lines
                    .Where(line => LogLine.Event(line) == "foe.defeated" && LogLine.Value(line, "foe") == "F003")
                    .Sum(line => int.Parse(LogLine.Value(line, "rounds")));
                Console.WriteLine($"Rounds against F003: {rounds}");

                static class LogLine
                {
                    public static string Event(string line) => line.Split(' ')[2];

                    public static string Value(string line, string key)
                    {
                        string start = key + "=";
                        foreach (string part in line.Split(' '))
                        {
                            if (part.StartsWith(start, StringComparison.Ordinal))
                            {
                                return part.Substring(start.Length);
                            }
                        }

                        throw new FormatException($"No {key} in: {line}");
                    }
                }
                """,
                """
                This prints:

                ```text
                F001: defeated 1 times
                F003: defeated 2 times
                Rounds against F003: 5
                ```

                These lines came from a log, so no logger is needed: LogLine reads them. CountBy (lesson 3.9.9) counts the wins for each foe's id, and OrderBy sorts the pairs, because CountBy doesn't promise an order.

                The second search keeps only the wins against F003 and adds up their rounds. The && matters: for the gold line, the event check is false, so Value is never asked for a foe the line doesn't have.

                **Try this:** swap the && round, putting the foe check first. The gold line now reaches Value, which throws a FormatException: No foe in: 09:02:40 [Info] gold.earned amount=12 from=F001.
                """),
            new WorkedExample(
                "Following one quest",
                """
                string[] lines =
                [
                    "09:00:00 [Info] quest.taken quest=Z01-Q003 giver=P014",
                    "09:04:00 [Info] quest.taken quest=Z02-Q011 giver=P031",
                    "09:15:00 [Info] quest.step quest=Z01-Q003 step=2",
                    "09:20:00 [Info] gold.earned amount=25 from=Z01-Q003",
                    "09:20:00 [Info] quest.finished quest=Z01-Q003 reward=25",
                ];

                foreach (string line in lines.Where(entry => entry.Split(' ').Contains("quest=Z01-Q003")))
                {
                    Console.WriteLine(line);
                }
                """,
                """
                This prints:

                ```text
                09:00:00 [Info] quest.taken quest=Z01-Q003 giver=P014
                09:15:00 [Info] quest.step quest=Z01-Q003 step=2
                09:20:00 [Info] quest.finished quest=Z01-Q003 reward=25
                ```

                Because the quest's id is always written as `quest=Z01-Q003`, one exact part finds every line about it: taken, a step, finished. Split turns each line into its parts, and Contains (lesson 3.8.6) asks whether one part is exactly that.

                The gold line mentions Z01-Q003 too, but as `from=Z01-Q003`, so it isn't one of the quest's own events. A plain `entry.Contains("Z01-Q003")` on the whole line would have caught it.

                **Try this:** change the search to `from=Z01-Q003`, and only the gold line is printed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // LogLine is the Concept's.
                string line = "09:00:00 [Info] gold.spent amount=8 on=rope";
                Console.WriteLine($"{LogLine.Event(line)} {LogLine.Value(line, "on")}");
                """,
                "What does this print?",
                ["gold.spent rope", "[Info] rope", "gold.spent on=rope", "gold.spent 8"],
                0,
                "Part 2 of the line is the event's name. Value finds the part that starts with on= and gives back what follows the =."),
            new PredictQuestion(
                """
                string[] lines =
                [
                    "09:00:05 [Info] gold.earned amount=40 from=Z01-P004",
                    "09:04:10 [Info] gold.spent amount=8 on=healing-draught",
                    "09:12:30 [Info] gold.earned amount=25 from=Z01-Q003",
                ];
                Console.WriteLine(lines.Count(line => line.Contains("gold")));
                """,
                "What does this print?",
                ["3", "2", "1", "0"],
                0,
                "Every line has gold in it somewhere, the spent line included. To count gold earned, compare the event's name exactly."),
            new PredictQuestion(
                """
                // LogLevel, Logger, FakeClock and LogLine are the Concept's.
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                List<string> lines = [];
                Logger logger = new Logger(clock, lines.Add, LogLevel.Info);
                logger.Info("hero.levelled", ("hero", "Ayla Rose"), ("level", 6));
                Console.WriteLine(LogLine.Value(lines[0], "hero"));
                """,
                "What does this print?",
                ["Ayla", "Ayla Rose", "Ayla_Rose", "Nothing: Value throws a FormatException"],
                0,
                "The line is hero=Ayla Rose level=6. Split cuts it at every space, so the hero's part is hero=Ayla, and Rose is a part of its own. That's why values are single words."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.9.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Named values",
                Prompt = """
                    Write FakeClock, LogLevel and a Logger whose Debug, Info, Warning, Error and Log methods take an event name and `params (string Key, object Value)[] values`. Each line is the time, the level in square brackets, the name and each value as name=value, with a space between every part. With a minimum of Info and Console.WriteLine, log `game.started` with hero ayla, move the clock on 30 seconds, and log `quest.taken` with quest Z01-Q003 and giver P014:

                    ```text
                    09:00:00 [Info] game.started hero=ayla
                    09:00:30 [Info] quest.taken quest=Z01-Q003 giver=P014
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] game.started hero=ayla
                    09:00:30 [Info] quest.taken quest=Z01-Q003 giver=P014
                    """,
                MustContain = ["params (string Key, object Value)[] values", "(\"quest\", \"Z01-Q003\")", "string.Join(\" \""],
                MustNotContain = ["quest=", "hero=", "\"09:"],
                Hint = "Log builds a List<string> of parts: the time, the level, the name, then $\"{key}={value}\" for each tuple. string.Join(\" \", parts) makes the line.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Info("game.started", ("hero", "ayla"));
                    clock.Advance(TimeSpan.FromSeconds(30));
                    logger.Info("quest.taken", ("quest", "Z01-Q003"), ("giver", "P014"));

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.4.e2",
                Tier = ExerciseTier.Core,
                Title = "What happened?",
                Prompt = """
                    Put these four lines from a log into a string array:

                    ```text
                    09:00:00 [Info] game.started hero=ayla
                    09:00:40 [Info] room.entered room=R01
                    09:01:20 [Info] foe.defeated foe=F001 rounds=3
                    09:02:00 [Info] game.closed
                    ```

                    Write `static class LogLine` with `Event(string line)`, which gives back the event's name, and print the name of each line:

                    ```text
                    game.started
                    room.entered
                    foe.defeated
                    game.closed
                    ```
                    """,
                ExpectedOutput = """
                    game.started
                    room.entered
                    foe.defeated
                    game.closed
                    """,
                MustContain = ["static class LogLine", "LogLine.Event(", ".Split(' ')"],
                MustNotContain = ["WriteLine(\"game", "WriteLine(\"room"],
                Hint = "Split(' ') gives back the parts: 0 is the time, 1 the level and 2 the event's name.",
                Solution = """
                    string[] lines =
                    [
                        "09:00:00 [Info] game.started hero=ayla",
                        "09:00:40 [Info] room.entered room=R01",
                        "09:01:20 [Info] foe.defeated foe=F001 rounds=3",
                        "09:02:00 [Info] game.closed",
                    ];

                    foreach (string line in lines)
                    {
                        Console.WriteLine(LogLine.Event(line));
                    }

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Add up the gold",
                Prompt = """
                    Put these lines into a string array:

                    ```text
                    09:00:05 [Info] gold.earned amount=40 from=Z01-P004
                    09:04:10 [Info] gold.spent amount=8 on=healing-draught
                    09:12:30 [Info] gold.earned amount=25 from=Z01-Q003
                    09:15:00 [Info] gold.spent amount=15 on=iron-helm
                    09:20:00 [Info] gold.earned amount=12 from=F003
                    ```

                    Write LogLine with Event and Value, and a method `int Total(string name)` that adds up the amounts of every line with that event. Print the gold earned, the gold spent, and the change in the purse:

                    ```text
                    Earned: 77
                    Spent: 23
                    Change: 54
                    ```
                    """,
                ExpectedOutput = """
                    Earned: 77
                    Spent: 23
                    Change: 54
                    """,
                MustContain = ["int Total(string name)", "LogLine.Value(", ".Sum("],
                MustNotContain = ["77", "23", "54"],
                Hint = "Total is lines.Where(line => LogLine.Event(line) == name).Sum(line => int.Parse(LogLine.Value(line, \"amount\"))). Call it twice.",
                Solution = """
                    string[] lines =
                    [
                        "09:00:05 [Info] gold.earned amount=40 from=Z01-P004",
                        "09:04:10 [Info] gold.spent amount=8 on=healing-draught",
                        "09:12:30 [Info] gold.earned amount=25 from=Z01-Q003",
                        "09:15:00 [Info] gold.spent amount=15 on=iron-helm",
                        "09:20:00 [Info] gold.earned amount=12 from=F003",
                    ];

                    int earned = Total("gold.earned");
                    int spent = Total("gold.spent");
                    Console.WriteLine($"Earned: {earned}");
                    Console.WriteLine($"Spent: {spent}");
                    Console.WriteLine($"Change: {earned - spent}");

                    int Total(string name) => lines
                        .Where(line => LogLine.Event(line) == name)
                        .Sum(line => int.Parse(LogLine.Value(line, "amount")));

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From sentences to names",
                Prompt = """
                    This program logs sentences, which read well and can't be searched. Rewrite each call as an event name with named values, so the program prints:

                    ```text
                    09:00:00 [Info] quest.taken quest=Z02-Q011 hero=ayla
                    09:06:00 [Info] item.found item=silver-key room=R07
                    09:09:00 [Info] quest.finished quest=Z02-Q011 reward=30
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Info("Ayla took the quest Z02-Q011");
                    clock.Advance(TimeSpan.FromMinutes(6));
                    logger.Info("Ayla found the silver key in room R07");
                    clock.Advance(TimeSpan.FromMinutes(3));
                    logger.Info("Ayla finished Z02-Q011 for 30 gold");

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] quest.taken quest=Z02-Q011 hero=ayla
                    09:06:00 [Info] item.found item=silver-key room=R07
                    09:09:00 [Info] quest.finished quest=Z02-Q011 reward=30
                    """,
                MustContain = ["\"quest.taken\"", "\"item.found\"", "(\"reward\", 30)"],
                MustNotContain = ["Ayla took", "quest=", "item="],
                Hint = "Each sentence becomes a name and some tuples, such as logger.Info(\"quest.taken\", (\"quest\", \"Z02-Q011\"), (\"hero\", \"ayla\"));. The reward is a number, 30, not text.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Info("quest.taken", ("quest", "Z02-Q011"), ("hero", "ayla"));
                    clock.Advance(TimeSpan.FromMinutes(6));
                    logger.Info("item.found", ("item", "silver-key"), ("room", "R07"));
                    clock.Advance(TimeSpan.FromMinutes(3));
                    logger.Info("quest.finished", ("quest", "Z02-Q011"), ("reward", 30));

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Wins by foe",
                Prompt = """
                    Put these lines into a string array:

                    ```text
                    09:00:10 [Info] foe.defeated foe=F003 rounds=3
                    09:02:40 [Info] foe.defeated foe=F001 rounds=4
                    09:02:40 [Info] gold.earned amount=12 from=F001
                    09:07:30 [Info] foe.defeated foe=F003 rounds=2
                    09:11:00 [Info] foe.defeated foe=F007 rounds=6
                    09:15:20 [Info] foe.defeated foe=F001 rounds=3
                    09:19:45 [Info] foe.defeated foe=F003 rounds=5
                    09:20:00 [Info] game.saved slot=slot1
                    ```

                    Write LogLine with Event and Value. Count the wins against each foe with CountBy (lesson 3.9.9), and print them, most first, with ties in order of the foe's id:

                    ```text
                    F003: 3
                    F001: 2
                    F007: 1
                    ```
                    """,
                ExpectedOutput = """
                    F003: 3
                    F001: 2
                    F007: 1
                    """,
                MustContain = [".CountBy(", ".OrderByDescending(", "LogLine.Value("],
                MustNotContain = ["WriteLine(\"F0"],
                Hint = "Keep the foe.defeated lines first, then CountBy the foe's value. OrderByDescending on the Value, then ThenBy on the Key with StringComparer.Ordinal.",
                Solution = """
                    string[] lines =
                    [
                        "09:00:10 [Info] foe.defeated foe=F003 rounds=3",
                        "09:02:40 [Info] foe.defeated foe=F001 rounds=4",
                        "09:02:40 [Info] gold.earned amount=12 from=F001",
                        "09:07:30 [Info] foe.defeated foe=F003 rounds=2",
                        "09:11:00 [Info] foe.defeated foe=F007 rounds=6",
                        "09:15:20 [Info] foe.defeated foe=F001 rounds=3",
                        "09:19:45 [Info] foe.defeated foe=F003 rounds=5",
                        "09:20:00 [Info] game.saved slot=slot1",
                    ];

                    var wins = lines
                        .Where(line => LogLine.Event(line) == "foe.defeated")
                        .CountBy(line => LogLine.Value(line, "foe"))
                        .OrderByDescending(pair => pair.Value)
                        .ThenBy(pair => pair.Key, StringComparer.Ordinal);
                    foreach (var win in wins)
                    {
                        Console.WriteLine($"{win.Key}: {win.Value}");
                    }

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: one foe's fights",
                Prompt = """
                    Without looking back, write `static class LogLine` with Event and Value, where Value throws a FormatException when the line has no such name. Put these lines into a string array:

                    ```text
                    09:00:10 [Info] foe.defeated foe=F003 rounds=3
                    09:02:40 [Info] foe.defeated foe=F001 rounds=4
                    09:05:05 [Info] gold.earned amount=12 from=F001
                    09:07:30 [Info] foe.defeated foe=F003 rounds=2
                    09:11:00 [Info] foe.defeated foe=F003 rounds=5
                    ```

                    Make a list of the rounds of every win against F003, then print them, and the fewest:

                    ```text
                    F003 fights: 3, 2, 5
                    Fewest rounds: 2
                    ```
                    """,
                ExpectedOutput = """
                    F003 fights: 3, 2, 5
                    Fewest rounds: 2
                    """,
                MustContain = ["static class LogLine", "throw new FormatException(", ".Min()"],
                MustNotContain = ["\"3, 2, 5\"", "Fewest rounds: 2\""],
                Hint = "Check the event first and the foe second, joined with &&, so the gold line never reaches Value. Select parses each rounds value, and [.. ] makes the list.",
                Solution = """
                    string[] lines =
                    [
                        "09:00:10 [Info] foe.defeated foe=F003 rounds=3",
                        "09:02:40 [Info] foe.defeated foe=F001 rounds=4",
                        "09:05:05 [Info] gold.earned amount=12 from=F001",
                        "09:07:30 [Info] foe.defeated foe=F003 rounds=2",
                        "09:11:00 [Info] foe.defeated foe=F003 rounds=5",
                    ];

                    List<int> rounds =
                    [
                        .. lines
                            .Where(line => LogLine.Event(line) == "foe.defeated" && LogLine.Value(line, "foe") == "F003")
                            .Select(line => int.Parse(LogLine.Value(line, "rounds"))),
                    ];
                    Console.WriteLine($"F003 fights: {string.Join(", ", rounds)}");
                    Console.WriteLine($"Fewest rounds: {rounds.Min()}");

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No spaces in a value",
                Prompt = """
                    A careless call logs a name with a space in it, and the line splits in the wrong place: Value finds only `Ayla`. Make Log write every space in a value as `_`, with Replace (lesson 1.9.6), so a line always splits into the right parts:

                    ```text
                    09:00:00 [Info] hero.levelled hero=Ayla_Rose level=6
                    Hero: Ayla_Rose
                    Level: 6
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add, LogLevel.Info);

                    logger.Info("hero.levelled", ("hero", "Ayla Rose"), ("level", 6));
                    string line = lines[0];
                    Console.WriteLine(line);
                    Console.WriteLine($"Hero: {LogLine.Value(line, "hero")}");
                    Console.WriteLine($"Level: {LogLine.Value(line, "level")}");

                    static class LogLine
                    {
                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] hero.levelled hero=Ayla_Rose level=6
                    Hero: Ayla_Rose
                    Level: 6
                    """,
                MustContain = [".Replace(' ', '_')"],
                MustNotContain = ["Ayla_Rose\""],
                Hint = "$\"{value}\" turns the value into a string, whatever it is. Replace that string's spaces before it goes into $\"{key}={...}\".",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add, LogLevel.Info);

                    logger.Info("hero.levelled", ("hero", "Ayla Rose"), ("level", 6));
                    string line = lines[0];
                    Console.WriteLine(line);
                    Console.WriteLine($"Hero: {LogLine.Value(line, "hero")}");
                    Console.WriteLine($"Level: {LogLine.Value(line, "level")}");

                    static class LogLine
                    {
                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                string text = $"{value}".Replace(' ', '_');
                                parts.Add($"{key}={text}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The gold ledger",
                Prompt = """
                    Emberfall's designers check where the gold comes from. Put these lines into a string array:

                    ```text
                    09:00:00 [Info] game.loaded gold=50
                    09:03:00 [Info] gold.earned amount=25 source=quest
                    09:07:00 [Info] gold.earned amount=12 source=loot
                    09:09:00 [Info] gold.spent amount=8 on=healing-draught
                    09:15:00 [Info] gold.earned amount=30 source=sale
                    09:21:00 [Info] gold.earned amount=4 source=loot
                    09:30:00 [Info] game.saved gold=113
                    ```

                    Write LogLine with Event and Value. Group the gold earned by its source with GroupBy (lesson 3.9.2), and print each source's total, in order of the source's name. Then print the gold the game loaded with, the gold earned and spent, and the gold it saved with, and check them: if the loaded gold, plus what was earned, less what was spent, is the saved gold, print `The ledger balances.`, and otherwise `The ledger is out by 5.`, with the difference:

                    ```text
                    Income by source:
                      loot: 16
                      quest: 25
                      sale: 30
                    Loaded 50, earned 71, spent 8, saved 113
                    The ledger balances.
                    ```
                    """,
                ExpectedOutput = """
                    Income by source:
                      loot: 16
                      quest: 25
                      sale: 30
                    Loaded 50, earned 71, spent 8, saved 113
                    The ledger balances.
                    """,
                MustContain = [".GroupBy(", "LogLine.Value("],
                MustNotContain = ["loot: 16", "earned 71", "saved 113\""],
                Hint = "A method Amount(string line) that parses the line's amount can be handed to Sum, both for each group and for the totals. First finds the game.loaded and game.saved lines.",
                Solution = """
                    string[] lines =
                    [
                        "09:00:00 [Info] game.loaded gold=50",
                        "09:03:00 [Info] gold.earned amount=25 source=quest",
                        "09:07:00 [Info] gold.earned amount=12 source=loot",
                        "09:09:00 [Info] gold.spent amount=8 on=healing-draught",
                        "09:15:00 [Info] gold.earned amount=30 source=sale",
                        "09:21:00 [Info] gold.earned amount=4 source=loot",
                        "09:30:00 [Info] game.saved gold=113",
                    ];

                    Console.WriteLine("Income by source:");
                    var sources = lines
                        .Where(line => LogLine.Event(line) == "gold.earned")
                        .GroupBy(line => LogLine.Value(line, "source"))
                        .OrderBy(group => group.Key, StringComparer.Ordinal);
                    foreach (var source in sources)
                    {
                        Console.WriteLine($"  {source.Key}: {source.Sum(Amount)}");
                    }

                    int loaded = Gold("game.loaded");
                    int earned = Total("gold.earned");
                    int spent = Total("gold.spent");
                    int saved = Gold("game.saved");
                    Console.WriteLine($"Loaded {loaded}, earned {earned}, spent {spent}, saved {saved}");

                    int difference = saved - (loaded + earned - spent);
                    Console.WriteLine(difference == 0 ? "The ledger balances." : $"The ledger is out by {difference}.");

                    int Amount(string line) => int.Parse(LogLine.Value(line, "amount"));

                    int Total(string name) => lines.Where(line => LogLine.Event(line) == name).Sum(Amount);

                    int Gold(string name) => int.Parse(LogLine.Value(lines.First(line => LogLine.Event(line) == name), "gold"));

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.9.4.d1",
                Prompt = """
                    This search should add up the gold earned, 40 and 25, but it prints `Earned: 73`. Fix the Where, so it prints:

                    ```text
                    Earned: 65
                    ```
                    """,
                BrokenCode = """
                    string[] lines =
                    [
                        "09:00:05 [Info] gold.earned amount=40 from=Z01-P004",
                        "09:04:10 [Info] gold.spent amount=8 on=healing-draught",
                        "09:12:30 [Info] gold.earned amount=25 from=Z01-Q003",
                    ];

                    int earned = lines
                        .Where(line => line.Contains("gold"))
                        .Sum(line => int.Parse(LogLine.Value(line, "amount")));
                    Console.WriteLine($"Earned: {earned}");

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }
                    """,
                ExpectedOutput = "Earned: 65",
                Hint = "Which lines have gold in them? 73 is 40 + 8 + 25. Compare the event's name exactly.",
                Solution = """
                    string[] lines =
                    [
                        "09:00:05 [Info] gold.earned amount=40 from=Z01-P004",
                        "09:04:10 [Info] gold.spent amount=8 on=healing-draught",
                        "09:12:30 [Info] gold.earned amount=25 from=Z01-Q003",
                    ];

                    int earned = lines
                        .Where(line => LogLine.Event(line) == "gold.earned")
                        .Sum(line => int.Parse(LogLine.Value(line, "amount")));
                    Console.WriteLine($"Earned: {earned}");

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.9.4.d2",
                Prompt = """
                    This program stops with a FormatException: `No amount in: 09:00:00 [Info] gold.earned coins=12 from=F001`. One of the calls doesn't keep to the log's names. Fix it, so the program prints:

                    ```text
                    Earned: 77
                    ```
                    """,
                BrokenCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add, LogLevel.Info);

                    logger.Info("gold.earned", ("amount", 25), ("from", "Z01-Q003"));
                    logger.Info("gold.earned", ("coins", 12), ("from", "F001"));
                    logger.Info("gold.earned", ("amount", 40), ("from", "Z01-P004"));

                    int earned = lines
                        .Where(line => LogLine.Event(line) == "gold.earned")
                        .Sum(line => int.Parse(LogLine.Value(line, "amount")));
                    Console.WriteLine($"Earned: {earned}");

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = "Earned: 77",
                Hint = "The exception's message shows the line Value couldn't read. What name does every other gold.earned line use for its gold?",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add, LogLevel.Info);

                    logger.Info("gold.earned", ("amount", 25), ("from", "Z01-Q003"));
                    logger.Info("gold.earned", ("amount", 12), ("from", "F001"));
                    logger.Info("gold.earned", ("amount", 40), ("from", "Z01-P004"));

                    int earned = lines
                        .Where(line => LogLine.Event(line) == "gold.earned")
                        .Sum(line => int.Parse(LogLine.Value(line, "amount")));
                    Console.WriteLine($"Earned: {earned}");

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is structured logging?",
                null,
                ["Logging messages with named values, written the same way each time, so they're easy to search and count", "Logging in full sentences, so people can read them", "Keeping log lines in a list instead of a file", "Logging only errors"],
                0,
                "An event name and named values, such as gold.earned amount=40, in the same shape on every line, so code can search them."),
            new QuizQuestion(
                "Why log `quest=Z01-Q003` rather than the quest's title?",
                null,
                ["An id has no spaces and never changes, so it splits cleanly and always matches", "Titles can't be logged", "Ids are shorter, which makes the game faster", "The player can't read ids"],
                0,
                "A title can be reworded or shared, and its spaces break Split. The master tables turn the id back into a title when a person needs one."),
            new QuizQuestion(
                "What's wrong with `lines.Where(line => line.Contains(\"gold\"))` for finding gold earned?",
                null,
                ["It finds gold.spent lines too, and any line with gold in a value", "Contains can't search strings", "It only finds the first line", "Nothing: it finds exactly the gold earned"],
                0,
                "Contains looks anywhere in the line. Comparing the event's name exactly, LogLine.Event(line) == \"gold.earned\", finds only those."),
            new QuizQuestion(
                "Why does the logger write name=value itself, instead of each caller building the text?",
                null,
                ["So every line comes out in the same shape, and a change of format is one change in one place", "Callers aren't allowed to make strings", "It's faster for the logger to do it", "So the values can't be read later"],
                0,
                "Handed the values, the logger can't write amount = 40 in one place and Amount=40 in another."),
            new QuizQuestion(
                "What does LogLine.Event give back for this line?",
                "\"09:00:00 [Info] quest.taken quest=Z01-Q003\"",
                ["quest.taken", "[Info]", "quest=Z01-Q003", "09:00:00"],
                0,
                "Split(' ') gives the time at 0, the level at 1 and the event's name at 2."),
        ],
        RecapCards =
        [
            new RecapCard("4.9.4.c1", "What is structured logging?", "Logging messages with named values, such as gold=120, written the same way each time, so they're easy to search and count."),
            new RecapCard("4.9.4.c2", "How is a structured line laid out in this unit?", "The time, the level in brackets, the event's name, then name=value pairs, all with spaces between."),
            new RecapCard("4.9.4.c3", "Why must values be single words?", "Spaces separate the parts of a line, so a value with a space splits in two. Log ids and numbers."),
            new RecapCard("4.9.4.c4", "How do you add up the gold earned in a log?", "Keep the lines whose event is exactly gold.earned, read each one's amount, parse it, and Sum."),
        ],
    };

    private static LessonContent WritingALogFile() => new()
    {
        LessonId = "4.9.5",
        Concept = """
            So far the log has been kept in a list, or printed. Neither survives the game closing, and a log matters most when the game closed badly. A player who sends you a bug report needs a file to attach.

            So the logger writes each line to a log file the moment it's made, by appending it (lesson 4.7.3). Never keep the lines and write them all at the end: if the game crashes, the last lines before the crash are the ones you need most, and they'd be lost.

            **The smallest program:**

            ```
            FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
            Logger logger = new Logger(clock, line => File.AppendAllText("game.log", line + Environment.NewLine), LogLevel.Info);

            logger.Info("game.started", ("hero", "ayla"));
            clock.Advance(TimeSpan.FromMinutes(5));
            logger.Info("game.saved", ("slot", "slot1"));

            foreach (string line in File.ReadAllLines("game.log"))
            {
                Console.WriteLine(line);
            }
            ```

            ```text
            09:00:00 [Info] game.started hero=ayla
            09:05:00 [Info] game.saved slot=slot1
            ```

            The Logger, LogLevel and FakeClock are lesson 4.9.4's, unchanged. The logger is handed a lambda (lesson 3.6.1) that appends each line, with a line break, to game.log, which AppendAllText makes the first time.

            **A file that only grows.** A line every few seconds, for two hundred hours, is hundreds of thousands of lines, and a log that only grows fills the player's disk in the end. **Log rotation** is starting a new log file when the old one gets too big, and keeping only the last few. game.log is always the newest. When it's full, it becomes game.log.1, the old game.log.1 becomes game.log.2, and the oldest is deleted.

            Think of an inn's guest book. When it's full, the innkeeper starts a new one and puts the full book on the shelf. The shelf holds two old books; when a third arrives, the oldest goes on the fire.

            **A log file that rotates:**

            ```
            LogFile file = new LogFile("game.log", maxLines: 2, keep: 2);
            for (int turn = 1; turn <= 7; turn++)
            {
                file.Write($"turn {turn}");
            }

            string[] names = ["game.log", "game.log.1", "game.log.2"];
            foreach (string name in names)
            {
                Console.WriteLine($"{name}: {string.Join(", ", File.ReadAllLines(name))}");
            }

            sealed class LogFile
            {
                private readonly string _path;
                private readonly int _maxLines;
                private readonly int _keep;
                private int _lines;

                public LogFile(string path, int maxLines, int keep)
                {
                    _path = path;
                    _maxLines = maxLines;
                    _keep = keep;
                    _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                }

                public void Write(string line)
                {
                    if (_lines >= _maxLines)
                    {
                        Rotate();
                    }

                    File.AppendAllText(_path, line + Environment.NewLine);
                    _lines++;
                }

                private void Rotate()
                {
                    File.Delete(OldPath(_keep));
                    for (int number = _keep - 1; number >= 1; number--)
                    {
                        if (File.Exists(OldPath(number)))
                        {
                            File.Move(OldPath(number), OldPath(number + 1));
                        }
                    }

                    File.Move(_path, OldPath(1));
                    _lines = 0;
                }

                private string OldPath(int number) => $"{_path}.{number}";
            }
            ```

            ```text
            game.log: turn 7
            game.log.1: turn 5, turn 6
            game.log.2: turn 3, turn 4
            ```

            **Piece by piece:**

            - LogFile counts the lines in its file. A game that starts again finds a log already there, so the constructor counts what's in it.
            - Write rotates first if the file is full, then appends the line and counts it.
            - Rotate deletes the oldest file it keeps, game.log.2, which does nothing if it isn't there (lesson 4.7.2). Then it moves each old file up one number, oldest first, so every name is free before a file moves into it. Last, game.log becomes game.log.1, and the count starts again.
            - OldPath builds every old file's name in one place.
            - Turns 1 and 2 were in the oldest file when turn 7 came, so they're gone. Two old files are kept, as asked.

            The logger is handed `file.Write`, a method group, so it writes through the rotating file: `new Logger(clock, file.Write, LogLevel.Info)`.

            **The rules:**

            1. Write each line to the file as it's made, never all at the end.
            2. Append. Never overwrite the log.
            3. Rotate: when the file is full, it becomes .1, every old file moves up one, and the oldest is deleted.
            4. The newest log always has the same name, so it's easy to find and send.

            **Common mistakes:**

            - File.WriteAllText for each line. Every line replaces the whole file, so only the last one is left.
            - AppendAllText without a line break, so every line runs into the next.
            - Moving game.log.1 to game.log.2 while game.log.2 is still there. File.Move throws an IOException, because a file is already there: delete the oldest first, and move from the oldest down.
            - Starting the count at 0 when the file already has lines, so after a restart it grows past its limit.
            """,
        UnderTheHood = """
            **Why count lines.** Real loggers measure a log in bytes, with FileInfo's Length (lesson 4.7.4), and start a new file at a few megabytes. These lessons count lines instead, because a line break is one byte on a phone and two on Windows (lesson 4.7.3), and the checks must print the same on every device. The idea is the same either way.

            **Other ways to rotate.** Some games start a new log every time the game starts, and keep the last few runs, so a bug report attaches the log of the run that went wrong. Others start a new file each day. Logging libraries offer all of these.

            **AppendAllText or a StreamWriter.** AppendAllText opens the file, writes, and closes it, for every line. That's slower than keeping a StreamWriter open (lesson 4.7.8), but nothing waits in a buffer, so a crash can't lose a line, and nothing holds the file open when it's time to move it. A busy log keeps a StreamWriter open with AutoFlush switched on, and disposes it before it rotates.

            **When writing fails.** A disk can be full, or a folder gone. A log is there to help, so a logger that crashes the game whenever its file can't be written does more harm than good. Many logging libraries catch their own failures and carry on without the line. Whatever yours does, decide it on purpose.

            **Where logs live.** On a player's PC, a game keeps its log in a folder of its own, with its saves and settings. Unity does the same with its own log, Player.log (lesson 4.2.8).
            """,
        Examples =
        [
            new WorkedExample(
                "Lines that outlive the run",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, line => File.AppendAllText("game.log", line + Environment.NewLine), LogLevel.Info);

                logger.Info("game.started", ("hero", "ayla"));
                clock.Advance(TimeSpan.FromMinutes(5));
                logger.Info("game.saved", ("slot", "slot1"));

                foreach (string line in File.ReadAllLines("game.log"))
                {
                    Console.WriteLine(line);
                }

                enum LogLevel { Debug, Info, Warning, Error }

                sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                {
                    public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                    public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                    public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                    public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                    public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                    {
                        if (level < minimum)
                        {
                            return;
                        }

                        List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                        foreach ((string key, object value) in values)
                        {
                            parts.Add($"{key}={value}");
                        }

                        write(string.Join(" ", parts));
                    }
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                This prints:

                ```text
                09:00:00 [Info] game.started hero=ayla
                09:05:00 [Info] game.saved slot=slot1
                ```

                The program from the Concept. Each line is in game.log the moment Log hands it to the lambda: AppendAllText opens the file, adds the line and its line break, and closes it again. The foreach at the end reads the file back, as you would when a player sends it to you.

                Nothing about the logger changed. Only what it was handed to write with did.

                **Try this:** run the two logger calls twice, by copying them below the first two. The file holds four lines: appending never loses what's there.
                """),
            new WorkedExample(
                "Rotation, turn by turn",
                """
                LogFile file = new LogFile("game.log", maxLines: 2, keep: 2);
                for (int turn = 1; turn <= 7; turn++)
                {
                    file.Write($"turn {turn}");
                }

                string[] names = ["game.log", "game.log.1", "game.log.2"];
                foreach (string name in names)
                {
                    Console.WriteLine($"{name}: {string.Join(", ", File.ReadAllLines(name))}");
                }

                sealed class LogFile
                {
                    private readonly string _path;
                    private readonly int _maxLines;
                    private readonly int _keep;
                    private int _lines;

                    public LogFile(string path, int maxLines, int keep)
                    {
                        _path = path;
                        _maxLines = maxLines;
                        _keep = keep;
                        _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                    }

                    public void Write(string line)
                    {
                        if (_lines >= _maxLines)
                        {
                            Rotate();
                        }

                        File.AppendAllText(_path, line + Environment.NewLine);
                        _lines++;
                    }

                    private void Rotate()
                    {
                        File.Delete(OldPath(_keep));
                        for (int number = _keep - 1; number >= 1; number--)
                        {
                            if (File.Exists(OldPath(number)))
                            {
                                File.Move(OldPath(number), OldPath(number + 1));
                            }
                        }

                        File.Move(_path, OldPath(1));
                        _lines = 0;
                    }

                    private string OldPath(int number) => $"{_path}.{number}";
                }
                """,
                """
                This prints:

                ```text
                game.log: turn 7
                game.log.1: turn 5, turn 6
                game.log.2: turn 3, turn 4
                ```

                The program from the Concept. Follow the files turn by turn. Turns 1 and 2 fill game.log. Turn 3 finds it full, so it becomes game.log.1, and turn 3 starts a new game.log. At turn 5, game.log.1 moves up to game.log.2 first, then game.log becomes game.log.1. At turn 7, the oldest file, holding turns 1 and 2, is deleted before anything moves.

                The newest log is always game.log, and there are never more than two old ones.

                **Try this:** change keep to 1. game.log.2 is never made, so reading it at the end throws a FileNotFoundException: take it out of the names.
                """),
            new WorkedExample(
                "The logger writes through the file",
                """
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                LogFile file = new LogFile("game.log", maxLines: 3, keep: 1);
                Logger logger = new Logger(clock, file.Write, LogLevel.Info);

                logger.Info("game.started", ("hero", "ayla"));
                clock.Advance(TimeSpan.FromMinutes(1));
                logger.Info("room.entered", ("room", "R01"));
                clock.Advance(TimeSpan.FromMinutes(1));
                logger.Info("room.entered", ("room", "R02"));
                clock.Advance(TimeSpan.FromMinutes(1));
                logger.Info("foe.defeated", ("foe", "F001"));
                clock.Advance(TimeSpan.FromMinutes(1));
                logger.Info("game.saved", ("slot", "slot1"));

                string[] names = ["game.log.1", "game.log"];
                foreach (string name in names)
                {
                    Console.WriteLine($"{name}:");
                    foreach (string line in File.ReadAllLines(name))
                    {
                        Console.WriteLine($"  {line}");
                    }
                }

                sealed class LogFile
                {
                    private readonly string _path;
                    private readonly int _maxLines;
                    private readonly int _keep;
                    private int _lines;

                    public LogFile(string path, int maxLines, int keep)
                    {
                        _path = path;
                        _maxLines = maxLines;
                        _keep = keep;
                        _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                    }

                    public void Write(string line)
                    {
                        if (_lines >= _maxLines)
                        {
                            Rotate();
                        }

                        File.AppendAllText(_path, line + Environment.NewLine);
                        _lines++;
                    }

                    private void Rotate()
                    {
                        File.Delete(OldPath(_keep));
                        for (int number = _keep - 1; number >= 1; number--)
                        {
                            if (File.Exists(OldPath(number)))
                            {
                                File.Move(OldPath(number), OldPath(number + 1));
                            }
                        }

                        File.Move(_path, OldPath(1));
                        _lines = 0;
                    }

                    private string OldPath(int number) => $"{_path}.{number}";
                }

                enum LogLevel { Debug, Info, Warning, Error }

                sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                {
                    public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                    public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                    public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                    public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                    public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                    {
                        if (level < minimum)
                        {
                            return;
                        }

                        List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                        foreach ((string key, object value) in values)
                        {
                            parts.Add($"{key}={value}");
                        }

                        write(string.Join(" ", parts));
                    }
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                This prints:

                ```text
                game.log.1:
                  09:00:00 [Info] game.started hero=ayla
                  09:01:00 [Info] room.entered room=R01
                  09:02:00 [Info] room.entered room=R02
                game.log:
                  09:03:00 [Info] foe.defeated foe=F001
                  09:04:00 [Info] game.saved slot=slot1
                ```

                The logger is handed `file.Write`, so each line it makes goes through LogFile. The logger knows nothing about files, and LogFile knows nothing about levels or timestamps: each has one job (lesson 2.19.1).

                The fourth line found game.log full, so it moved to game.log.1, and the line started a new game.log. To read the whole run in order, read the old file first, then the new one.

                **Try this:** change maxLines to 2, and work out what each file holds before you run it. The fifth line finds game.log full for the second time, and keep is 1, so the old file holding the first two lines is deleted.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // LogLevel, Logger and FakeClock are lesson 4.9.4's.
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                Logger logger = new Logger(clock, line => File.WriteAllText("game.log", line), LogLevel.Info);
                logger.Info("game.started");
                logger.Info("game.saved");
                Console.WriteLine(File.ReadAllLines("game.log").Length);
                """,
                "What does this print?",
                ["1", "2", "0", "Nothing: WriteAllText throws because the file is already there"],
                0,
                "WriteAllText makes or overwrites the whole file each time, so the second line replaces the first. A log must append."),
            new PredictQuestion(
                """
                // LogFile is the Concept's.
                LogFile file = new LogFile("game.log", maxLines: 3, keep: 1);
                for (int turn = 1; turn <= 7; turn++)
                {
                    file.Write($"turn {turn}");
                }

                Console.WriteLine(string.Join(", ", File.ReadAllLines("game.log.1")));
                """,
                "What does this print?",
                ["turn 4, turn 5, turn 6", "turn 1, turn 2, turn 3", "turn 7", "turn 5, turn 6, turn 7"],
                0,
                "Turns 1 to 3 fill the file, and turn 4 moves them to game.log.1. Turns 4 to 6 fill the new file, and turn 7 deletes the old game.log.1 and moves them there. Only one old file is kept."),
            new PredictQuestion(
                """
                // LogFile is the Concept's.
                File.WriteAllLines("game.log", ["turn 1", "turn 2"]);
                LogFile file = new LogFile("game.log", maxLines: 2, keep: 1);
                file.Write("turn 3");
                Console.WriteLine(File.ReadAllLines("game.log").Length);
                Console.WriteLine(File.ReadAllLines("game.log.1").Length);
                """,
                "What does this print?",
                ["1, then 2", "3, then nothing: game.log.1 isn't there", "2, then 1", "1, then 0"],
                0,
                "The constructor counts the 2 lines already in the file, so the first Write finds it full and rotates. The old lines move to game.log.1, and turn 3 starts a new game.log."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.9.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Lines in a file",
                Prompt = """
                    Write lesson 4.9.4's FakeClock, LogLevel and Logger, and hand the logger a lambda that appends each line and a line break to game.log. With a minimum of Info, log `game.started` with hero ayla, move the clock on 5 minutes, and log `game.saved` with slot slot1. Then read the file back, and print how many lines it holds and each line:

                    ```text
                    game.log holds 2 lines:
                    09:00:00 [Info] game.started hero=ayla
                    09:05:00 [Info] game.saved slot=slot1
                    ```
                    """,
                ExpectedOutput = """
                    game.log holds 2 lines:
                    09:00:00 [Info] game.started hero=ayla
                    09:05:00 [Info] game.saved slot=slot1
                    """,
                MustContain = ["File.AppendAllText(\"game.log\"", "Environment.NewLine", "File.ReadAllLines(\"game.log\")"],
                MustNotContain = ["\"09:", "2 lines"],
                Hint = "The lambda is line => File.AppendAllText(\"game.log\", line + Environment.NewLine). Read the file once into an array, and print its Length and then each line.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, line => File.AppendAllText("game.log", line + Environment.NewLine), LogLevel.Info);

                    logger.Info("game.started", ("hero", "ayla"));
                    clock.Advance(TimeSpan.FromMinutes(5));
                    logger.Info("game.saved", ("slot", "slot1"));

                    string[] lines = File.ReadAllLines("game.log");
                    Console.WriteLine($"game.log holds {lines.Length} lines:");
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The game starts again",
                Prompt = """
                    Write FakeClock, LogLevel and the Logger, and a method `void Append(string line)` that appends a line and a line break to game.log. The morning's run makes a clock at 09:00 on 14 March 2026, UTC, and a logger handed Append. It logs `game.started` with hero ayla, moves its clock on 40 minutes, and logs `game.closed`. The evening's run makes a new clock at 18:30 and a new logger, also handed Append, and logs `game.started` with hero ayla. Then print the file:

                    ```text
                    09:00:00 [Info] game.started hero=ayla
                    09:40:00 [Info] game.closed
                    18:30:00 [Info] game.started hero=ayla
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] game.started hero=ayla
                    09:40:00 [Info] game.closed
                    18:30:00 [Info] game.started hero=ayla
                    """,
                MustContain = ["void Append(string line)", "File.AppendAllText(", "File.ReadAllLines("],
                MustNotContain = ["\"09:", "\"18:"],
                Hint = "Both loggers are handed Append, a method group, so both write to the same file. The evening's lines go after the morning's, because Append adds to the end.",
                Solution = """
                    FakeClock morning = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger first = new Logger(morning, Append, LogLevel.Info);
                    first.Info("game.started", ("hero", "ayla"));
                    morning.Advance(TimeSpan.FromMinutes(40));
                    first.Info("game.closed");

                    FakeClock evening = new FakeClock(new DateTimeOffset(2026, 3, 14, 18, 30, 0, TimeSpan.Zero));
                    Logger second = new Logger(evening, Append, LogLevel.Info);
                    second.Info("game.started", ("hero", "ayla"));

                    foreach (string line in File.ReadAllLines("game.log"))
                    {
                        Console.WriteLine(line);
                    }

                    void Append(string line) => File.AppendAllText("game.log", line + Environment.NewLine);

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Only the last line",
                Prompt = """
                    This log file only ever holds the last line logged. Fix the lambda the logger is handed, so the file keeps every line and the program prints:

                    ```text
                    09:00:00 [Info] game.started hero=bram
                    09:03:00 [Info] room.entered room=R01
                    09:06:00 [Info] game.saved slot=slot2
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, line => File.WriteAllText("game.log", line + Environment.NewLine), LogLevel.Info);

                    logger.Info("game.started", ("hero", "bram"));
                    clock.Advance(TimeSpan.FromMinutes(3));
                    logger.Info("room.entered", ("room", "R01"));
                    clock.Advance(TimeSpan.FromMinutes(3));
                    logger.Info("game.saved", ("slot", "slot2"));

                    foreach (string line in File.ReadAllLines("game.log"))
                    {
                        Console.WriteLine(line);
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] game.started hero=bram
                    09:03:00 [Info] room.entered room=R01
                    09:06:00 [Info] game.saved slot=slot2
                    """,
                MustContain = ["File.AppendAllText("],
                MustNotContain = ["WriteAllText("],
                Hint = "WriteAllText makes or overwrites the whole file (lesson 4.7.2). Which method adds to the end instead?",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, line => File.AppendAllText("game.log", line + Environment.NewLine), LogLevel.Info);

                    logger.Info("game.started", ("hero", "bram"));
                    clock.Advance(TimeSpan.FromMinutes(3));
                    logger.Info("room.entered", ("room", "R01"));
                    clock.Advance(TimeSpan.FromMinutes(3));
                    logger.Info("game.saved", ("slot", "slot2"));

                    foreach (string line in File.ReadAllLines("game.log"))
                    {
                        Console.WriteLine(line);
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A LogFile of your own",
                Prompt = """
                    Write FakeClock, LogLevel and the Logger, and `sealed class LogFile(string path)` with `Write(string line)`, which appends the line and a line break to its file, and `string[] ReadAll()`, which gives back the file's lines. Hand the logger `file.Write`, for the file bram.log. With a minimum of Info, log `game.started` with hero bram; 2 minutes later, a Warning `torch.low` with left 2; 30 seconds after that, `game.closed`. Then print the lines from ReadAll, and how many there are:

                    ```text
                    09:00:00 [Info] game.started hero=bram
                    09:02:00 [Warning] torch.low left=2
                    09:02:30 [Info] game.closed
                    3 lines in bram.log
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] game.started hero=bram
                    09:02:00 [Warning] torch.low left=2
                    09:02:30 [Info] game.closed
                    3 lines in bram.log
                    """,
                MustContain = ["class LogFile(string path)", "file.Write", "File.AppendAllText(path", "file.ReadAll()"],
                MustNotContain = ["\"09:", "3 lines"],
                Hint = "Both of LogFile's methods are one line, using path from the primary constructor. new Logger(clock, file.Write, LogLevel.Info) passes Write as a method group.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("bram.log");
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);

                    logger.Info("game.started", ("hero", "bram"));
                    clock.Advance(TimeSpan.FromMinutes(2));
                    logger.Warning("torch.low", ("left", 2));
                    clock.Advance(TimeSpan.FromSeconds(30));
                    logger.Info("game.closed");

                    string[] lines = file.ReadAll();
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"{lines.Length} lines in bram.log");

                    sealed class LogFile(string path)
                    {
                        public void Write(string line) => File.AppendAllText(path, line + Environment.NewLine);

                        public string[] ReadAll() => File.ReadAllLines(path);
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a log file that rotates",
                Prompt = """
                    Without looking back, write `sealed class LogFile` with a constructor taking `string path, int maxLines, int keep`, which counts the lines already in the file, and `Write(string line)`, which rotates when the file is full, keeping `keep` old files named like game.log.1 and game.log.2. Make one with 3 lines a file, keeping 2, and write `turn 1` to `turn 10`. Then print each file's lines, newest file first:

                    ```text
                    game.log: turn 10
                    game.log.1: turn 7, turn 8, turn 9
                    game.log.2: turn 4, turn 5, turn 6
                    ```
                    """,
                ExpectedOutput = """
                    game.log: turn 10
                    game.log.1: turn 7, turn 8, turn 9
                    game.log.2: turn 4, turn 5, turn 6
                    """,
                MustContain = ["class LogFile", "File.Move(", "File.Delete(", "File.AppendAllText("],
                MustNotContain = ["WriteLine(\"game.log", "turn 7, turn"],
                Hint = "Rotate deletes the oldest kept file, then moves the others up one number, starting with the oldest, then moves the log itself to .1 and sets the count back to 0.",
                Solution = """
                    LogFile file = new LogFile("game.log", maxLines: 3, keep: 2);
                    for (int turn = 1; turn <= 10; turn++)
                    {
                        file.Write($"turn {turn}");
                    }

                    string[] names = ["game.log", "game.log.1", "game.log.2"];
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {string.Join(", ", File.ReadAllLines(name))}");
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "After a restart",
                Prompt = """
                    The game runs twice, and each run makes its own LogFile for game.log, with 3 lines a file and 1 kept. But this LogFile always starts counting at 0, so after the restart game.log grows to 4 lines. Make the constructor count the lines already in the file, so the program prints:

                    ```text
                    game.log.1: run1 started, run1 saved, run2 started
                    game.log: run2 saved
                    ```
                    """,
                StarterCode = """
                    LogFile first = new LogFile("game.log", maxLines: 3, keep: 1);
                    first.Write("run1 started");
                    first.Write("run1 saved");

                    LogFile second = new LogFile("game.log", maxLines: 3, keep: 1);
                    second.Write("run2 started");
                    second.Write("run2 saved");

                    string[] names = ["game.log.1", "game.log"];
                    foreach (string name in names)
                    {
                        string lines = File.Exists(name) ? string.Join(", ", File.ReadAllLines(name)) : "(none)";
                        Console.WriteLine($"{name}: {lines}");
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }
                    """,
                ExpectedOutput = """
                    game.log.1: run1 started, run1 saved, run2 started
                    game.log: run2 saved
                    """,
                MustContain = ["File.Exists(path)"],
                Hint = "When the second LogFile is made, game.log already has 2 lines. File.Exists and File.ReadAllLines(path).Length tell the constructor how many.",
                Solution = """
                    LogFile first = new LogFile("game.log", maxLines: 3, keep: 1);
                    first.Write("run1 started");
                    first.Write("run1 saved");

                    LogFile second = new LogFile("game.log", maxLines: 3, keep: 1);
                    second.Write("run2 started");
                    second.Write("run2 saved");

                    string[] names = ["game.log.1", "game.log"];
                    foreach (string name in names)
                    {
                        string lines = File.Exists(name) ? string.Join(", ", File.ReadAllLines(name)) : "(none)";
                        Console.WriteLine($"{name}: {lines}");
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the file open",
                Prompt = """
                    A busy log keeps its file open, rather than opening it for every line. Write FakeClock, LogLevel and the Logger, and `sealed class LogWriter : IDisposable`, which holds a StreamWriter (lesson 4.7.8) for its file, made with `append: true` and AutoFlush switched on. Its `Write(string line)` writes the line with WriteLine, and Dispose disposes the StreamWriter.

                    In a using block, make a LogWriter for cora.log, hand the logger its Write, and log `game.started` with hero cora, then, 45 seconds later, `room.entered` with room R01. After the block, read the file back and print it:

                    ```text
                    09:00:00 [Info] game.started hero=cora
                    09:00:45 [Info] room.entered room=R01
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] game.started hero=cora
                    09:00:45 [Info] room.entered room=R01
                    """,
                MustContain = ["class LogWriter : IDisposable", "append: true", "AutoFlush = true", "using (LogWriter"],
                MustNotContain = ["\"09:"],
                Hint = "Make the StreamWriter in the constructor with an object initializer: new StreamWriter(path, append: true) { AutoFlush = true }. The file is closed when the using block ends, before it's read.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));

                    using (LogWriter file = new LogWriter("cora.log"))
                    {
                        Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                        logger.Info("game.started", ("hero", "cora"));
                        clock.Advance(TimeSpan.FromSeconds(45));
                        logger.Info("room.entered", ("room", "R01"));
                    }

                    foreach (string line in File.ReadAllLines("cora.log"))
                    {
                        Console.WriteLine(line);
                    }

                    sealed class LogWriter : IDisposable
                    {
                        private readonly StreamWriter _writer;

                        public LogWriter(string path)
                        {
                            _writer = new StreamWriter(path, append: true) { AutoFlush = true };
                        }

                        public void Write(string line) => _writer.WriteLine(line);

                        public void Dispose() => _writer.Dispose();
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rotation, tested",
                Prompt = """
                    Write the rotating LogFile, and `public class LogFileTests : IDisposable`. Its constructor makes the folder `test-logs` and keeps the path of `game.log` inside it, built with Path.Combine; Dispose deletes the folder and everything in it, so every test starts from nothing (lesson 4.6.7). Three tests:

                    - `A_full_log_moves_to_1`: 2 lines a file, keeping 2. Write turns 1 to 3, and check that game.log.1 holds turns 1 and 2, and game.log holds turn 3.
                    - `Only_the_last_few_are_kept`: 1 line a file, keeping 2. Write turns 1 to 5, and check that game.log.3 doesn't exist and game.log.2 holds only turn 3.
                    - `A_restart_counts_the_lines_already_there`: write turns 1 and 2 into game.log with File.WriteAllLines, then make a LogFile with 2 lines a file, keeping 1, and write turn 3. Check game.log holds only turn 3.

                    ```text
                    Passed: LogFileTests.A_full_log_moves_to_1
                    Passed: LogFileTests.Only_the_last_few_are_kept
                    Passed: LogFileTests.A_restart_counts_the_lines_already_there
                    ```
                    """,
                ExpectedOutput = """
                    Passed: LogFileTests.A_full_log_moves_to_1
                    Passed: LogFileTests.Only_the_last_few_are_kept
                    Passed: LogFileTests.A_restart_counts_the_lines_already_there
                    """,
                MustContain = ["public class LogFileTests : IDisposable", "Directory.Delete(", "Path.Combine(", "Assert.False(File.Exists("],
                Hint = "Each old file's path is the log's path with .1, .2 or .3 on the end, so _path + \".1\" finds it. Compare File.ReadAllLines with a string[] of what you expect.",
                Solution = """
                    using Xunit;

                    public class LogFileTests : IDisposable
                    {
                        private const string Folder = "test-logs";
                        private readonly string _path;

                        public LogFileTests()
                        {
                            Directory.CreateDirectory(Folder);
                            _path = Path.Combine(Folder, "game.log");
                        }

                        [Fact]
                        public void A_full_log_moves_to_1()
                        {
                            LogFile file = new LogFile(_path, maxLines: 2, keep: 2);

                            file.Write("turn 1");
                            file.Write("turn 2");
                            file.Write("turn 3");

                            string[] old = ["turn 1", "turn 2"];
                            Assert.Equal(old, File.ReadAllLines(_path + ".1"));
                            string[] current = ["turn 3"];
                            Assert.Equal(current, File.ReadAllLines(_path));
                        }

                        [Fact]
                        public void Only_the_last_few_are_kept()
                        {
                            LogFile file = new LogFile(_path, maxLines: 1, keep: 2);

                            for (int turn = 1; turn <= 5; turn++)
                            {
                                file.Write($"turn {turn}");
                            }

                            Assert.False(File.Exists(_path + ".3"));
                            string[] oldest = ["turn 3"];
                            Assert.Equal(oldest, File.ReadAllLines(_path + ".2"));
                        }

                        [Fact]
                        public void A_restart_counts_the_lines_already_there()
                        {
                            File.WriteAllLines(_path, ["turn 1", "turn 2"]);
                            LogFile file = new LogFile(_path, maxLines: 2, keep: 1);

                            file.Write("turn 3");

                            string[] current = ["turn 3"];
                            Assert.Equal(current, File.ReadAllLines(_path));
                        }

                        public void Dispose()
                        {
                            Directory.Delete(Folder, recursive: true);
                        }
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.9.5.d1",
                Prompt = """
                    This LogFile should keep two old files, but game.log.2 is never there at the end. Rotate deletes the oldest file at the wrong moment. Fix it, so the program prints:

                    ```text
                    game.log: turn 7
                    game.log.1: turn 5, turn 6
                    game.log.2: turn 3, turn 4
                    ```
                    """,
                BrokenCode = """
                    LogFile file = new LogFile("game.log", maxLines: 2, keep: 2);
                    for (int turn = 1; turn <= 7; turn++)
                    {
                        file.Write($"turn {turn}");
                    }

                    string[] names = ["game.log", "game.log.1", "game.log.2"];
                    foreach (string name in names)
                    {
                        string lines = File.Exists(name) ? string.Join(", ", File.ReadAllLines(name)) : "(none)";
                        Console.WriteLine($"{name}: {lines}");
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        private void Rotate()
                        {
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Delete(OldPath(_keep));
                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }
                    """,
                ExpectedOutput = """
                    game.log: turn 7
                    game.log.1: turn 5, turn 6
                    game.log.2: turn 3, turn 4
                    """,
                Hint = "Trace the second rotation: game.log.1 moves to game.log.2, and then what does File.Delete(OldPath(_keep)) delete?",
                Solution = """
                    LogFile file = new LogFile("game.log", maxLines: 2, keep: 2);
                    for (int turn = 1; turn <= 7; turn++)
                    {
                        file.Write($"turn {turn}");
                    }

                    string[] names = ["game.log", "game.log.1", "game.log.2"];
                    foreach (string name in names)
                    {
                        string lines = File.Exists(name) ? string.Join(", ", File.ReadAllLines(name)) : "(none)";
                        Console.WriteLine($"{name}: {lines}");
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.9.5.d2",
                Prompt = """
                    The file holds one long line instead of two. Fix the lambda the logger is handed, so the program prints:

                    ```text
                    2 lines
                    09:00:00 [Info] game.started hero=ayla
                    09:05:00 [Info] game.saved slot=slot1
                    ```
                    """,
                BrokenCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, line => File.AppendAllText("game.log", line), LogLevel.Info);

                    logger.Info("game.started", ("hero", "ayla"));
                    clock.Advance(TimeSpan.FromMinutes(5));
                    logger.Info("game.saved", ("slot", "slot1"));

                    string[] lines = File.ReadAllLines("game.log");
                    Console.WriteLine($"{lines.Length} lines");
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    2 lines
                    09:00:00 [Info] game.started hero=ayla
                    09:05:00 [Info] game.saved slot=slot1
                    """,
                Hint = "AppendAllText adds the text exactly as it is (lesson 4.7.3). What has to come after each line?",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, line => File.AppendAllText("game.log", line + Environment.NewLine), LogLevel.Info);

                    logger.Info("game.started", ("hero", "ayla"));
                    clock.Advance(TimeSpan.FromMinutes(5));
                    logger.Info("game.saved", ("slot", "slot1"));

                    string[] lines = File.ReadAllLines("game.log");
                    Console.WriteLine($"{lines.Length} lines");
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is log rotation?",
                null,
                ["Starting a new log file when the old one gets too big, and keeping only the last few", "Reading a log from the newest line to the oldest", "Writing the same line to several files", "Turning a log's lines into JSON"],
                0,
                "Without it, a log that only grows would fill the player's disk over hundreds of hours."),
            new QuizQuestion(
                "Why write each line to the file as it's made, rather than all at the end?",
                null,
                ["If the game crashes, the lines just before the crash are already in the file", "It uses less memory to write at the end", "Files can only hold one line at a time", "So the lines come out sorted"],
                0,
                "The last lines before a crash are the ones you most need, and lines still waiting in memory die with the game."),
            new QuizQuestion(
                "In what order does Rotate move the files?",
                null,
                ["Delete the oldest kept file, move each old file up one number starting with the oldest, then move the log to .1", "Move the log to .1 first, then the others", "Move .1 to .2 first, then delete the oldest", "Delete every old file, then move the log to .1"],
                0,
                "Each move needs its new name to be free. Deleting the oldest first, and moving from the oldest down, frees every name before it's used."),
            new QuizQuestion(
                "Why does LogFile's constructor count the lines already in the file?",
                null,
                ["After a restart, the file already has lines, and counting from 0 would let it grow past its limit", "So the logger can number its lines", "Because AppendAllText needs to know", "To check the file isn't damaged"],
                0,
                "A new LogFile is made every time the game starts, but the file it writes to may be half full from the last run."),
            new QuizQuestion(
                "Why do these lessons rotate by counting lines rather than bytes?",
                null,
                ["A line break is one byte on a phone and two on Windows, so a size in bytes would differ between devices", "Files have no size in bytes", "Counting bytes is impossible in C#", "Lines are always the same length"],
                0,
                "Real loggers rotate by size in bytes. Counting lines keeps the checks the same on every device, and the idea is the same."),
        ],
        RecapCards =
        [
            new RecapCard("4.9.5.c1", "What is log rotation?", "Starting a new log file when the old one gets too big, and keeping only the last few."),
            new RecapCard("4.9.5.c2", "Which file is the newest log?", "Always the one without a number, such as game.log. game.log.1 is the one before it, and so on."),
            new RecapCard("4.9.5.c3", "Why append each log line as it's made?", "So the file holds every line up to a crash, and nothing waits in memory to be lost."),
            new RecapCard("4.9.5.c4", "How does LogFile rotate?", "It deletes the oldest kept file, moves each old file up one number from the oldest down, moves game.log to game.log.1, and counts from 0 again."),
        ],
    };

    private static LessonContent ReadingALogToFindABug() => new()
    {
        LessonId = "4.9.6",
        Concept = """
            A log earns its keep on the day something goes wrong. A player writes: "I handed in the Drowned Bell and my purse went up by 50 gold. The reward is 25." Attached is their game.log. This lesson is about reading it: by eye at first, then with a few lines of code, which is how you'll read the logs of thousands of lines that real bug reports bring.

            **The method.** It's unit 4.3's way of finding a bug, with the log as your witness:

            1. Start at the symptom, not the top. Find the first Error or Warning, or the first line whose numbers are wrong.
            2. Read back to the last line that was right. The bug happened between the two.
            3. Follow one thing. Keep only the lines about one id: one quest, one item, one foe.
            4. Check the sums. Add up what the log says happened, and compare it with what the game says it has.
            5. Make a **hypothesis** (lesson 4.3.1) about the cause, and **reproduce** it (lesson 4.3.2) in a test that fails.
            6. Fix the **root cause** (lesson 4.3.10), and keep the test as a **regression test** (lesson 4.4.9).

            Think of a detective with a station's ledger of tickets. She doesn't read it from the first page. She starts on the night of the theft, works back to the last train everyone remembers, and follows one ticket through the pages.

            **The player's log:**

            ```text
            09:00:00 [Info] game.loaded gold=40
            09:02:10 [Info] quest.taken quest=Z01-Q003
            09:14:45 [Info] quest.step quest=Z01-Q003 step=2
            09:20:30 [Info] quest.finished quest=Z01-Q003 reward=25
            09:20:30 [Info] gold.earned amount=25 from=Z01-Q003
            09:20:31 [Info] quest.finished quest=Z01-Q003 reward=25
            09:20:31 [Info] gold.earned amount=25 from=Z01-Q003
            09:25:00 [Info] game.saved gold=90
            ```

            **Following the quest in code:**

            ```
            string[] lines = File.ReadAllLines("game.log");
            foreach (string line in lines.Where(entry => entry.Split(' ').Contains("quest=Z01-Q003")))
            {
                Console.WriteLine(line);
            }
            ```

            ```text
            09:02:10 [Info] quest.taken quest=Z01-Q003
            09:14:45 [Info] quest.step quest=Z01-Q003 step=2
            09:20:30 [Info] quest.finished quest=Z01-Q003 reward=25
            09:20:31 [Info] quest.finished quest=Z01-Q003 reward=25
            ```

            **Reading it.** The quest was finished twice, one second apart. One second is too quick for two choices: it's one press of Hand in, handled twice. The sums agree: 40 loaded, 25 earned twice, 90 saved. So the gold didn't go wrong in the save; it really was paid twice. The hypothesis: handing in a quest doesn't check whether it's already finished. A test that hands it in twice and expects 25 gold would fail today, and that's where the fix starts.

            **Code that reads logs.** Every line has the same shape (lesson 4.9.4), so the reading steps are a few lines each:

            - `File.ReadAllLines(path)` gives the lines; for a huge log, `File.ReadLines` (lesson 4.7.8).
            - An exact part, such as `quest=Z01-Q003`, finds every line about one id.
            - FindIndex on a list (lesson 3.5.5) finds the first Error, and a for loop prints the lines before it.
            - Index (lesson 3.9.9) numbers the lines, so you can say "line 412" in your notes.

            **What a log can't tell you.** Only what was logged. A missing line is a clue too: a save.started with no save.written after it means the save never finished. A line logged before a change shows the old value (lesson 4.9.1). When the log isn't enough, add a Debug line where the gap is, and ask the player for a detailed log next time (lesson 4.9.3).

            **The rules:**

            1. Start at the symptom, and read back to the last line that was right.
            2. Follow one id with an exact part.
            3. Check the sums against what the game says.
            4. Read the timestamps: they tell you how things happened, not just in what order.
            5. Turn your hypothesis into a failing test, then fix the cause.

            **Common mistakes:**

            - Reading the whole log from the top. The line that matters is usually near the end.
            - Stopping at the first odd line. It may be a symptom of something earlier.
            - Searching the whole line with Contains, which finds the id inside other values too.
            - Fixing the symptom, such as taking 25 gold back after a second hand-in, instead of stopping the second hand-in.
            - Ignoring the time. Two lines a second apart are one action handled twice; an hour apart, the player really did it twice.
            """,
        UnderTheHood = """
            **Time tells.** Timestamps show what the code alone can't. A gap of half an hour in a game that logs every room is where the game stopped, or the player did. A game.started with no game.closed before it means the last run ended without closing: a crash, or the power going off.

            **Logs from far away.** Emberfall is offline, so a log only reaches you when a player sends it with their bug report. Each one is worth reading properly, and worth making easy to send: a "Report a bug" button that opens the folder holding the log saves you both time.

            **A reader you write once.** The steps of this lesson are a few lines of LINQ (unit 3.8). Write them once, as a small tool, and run it on every log that comes in. The project does exactly that.

            **When the log is the bug.** A log line that lies is worse than none: logged before the change, at the wrong level, or with the wrong id. When the log and the game disagree, read the code that wrote the line too.
            """,
        Examples =
        [
            new WorkedExample(
                "Following one quest",
                """"
                File.WriteAllText("game.log", """
                    09:00:00 [Info] game.loaded gold=40
                    09:02:10 [Info] quest.taken quest=Z01-Q003
                    09:14:45 [Info] quest.step quest=Z01-Q003 step=2
                    09:20:30 [Info] quest.finished quest=Z01-Q003 reward=25
                    09:20:30 [Info] gold.earned amount=25 from=Z01-Q003
                    09:20:31 [Info] quest.finished quest=Z01-Q003 reward=25
                    09:20:31 [Info] gold.earned amount=25 from=Z01-Q003
                    09:25:00 [Info] game.saved gold=90
                    """);

                string[] lines = File.ReadAllLines("game.log");
                foreach (string line in lines.Where(entry => entry.Split(' ').Contains("quest=Z01-Q003")))
                {
                    Console.WriteLine(line);
                }
                """",
                """
                This prints:

                ```text
                09:02:10 [Info] quest.taken quest=Z01-Q003
                09:14:45 [Info] quest.step quest=Z01-Q003 step=2
                09:20:30 [Info] quest.finished quest=Z01-Q003 reward=25
                09:20:31 [Info] quest.finished quest=Z01-Q003 reward=25
                ```

                The first statement plays the player's part: it writes the log they sent, a raw string (lesson 1.9.10), to game.log. From there on, the program reads it the way you would.

                The search keeps only the quest's own events. Four lines out of eight, and the bug is plain: finished twice, a second apart. The gold lines name the quest too, as `from=Z01-Q003`, but they aren't the quest's events, so the exact part leaves them out.

                **Try this:** search for `from=Z01-Q003` instead, and see the gold paid twice.
                """),
            new WorkedExample(
                "The lines before the first error",
                """"
                File.WriteAllText("game.log", """
                    09:00:00 [Info] game.loaded slot=slot1
                    09:10:00 [Info] room.entered room=R04
                    09:10:20 [Info] foe.defeated foe=F003
                    09:10:20 [Info] loot.rolled foe=F003 table=T03
                    09:10:20 [Warning] loot.table.empty table=T03
                    09:10:21 [Error] loot.failed foe=F003 error=ContentException
                    09:11:00 [Info] room.entered room=R05
                    """);

                List<string> lines = [.. File.ReadAllLines("game.log")];
                int first = lines.FindIndex(line => line.Split(' ')[1] == "[Error]");
                if (first == -1)
                {
                    Console.WriteLine("No errors.");
                }
                else
                {
                    Console.WriteLine($"First error at line {first + 1}:");
                    for (int i = Math.Max(0, first - 3); i <= first; i++)
                    {
                        Console.WriteLine($"  {lines[i]}");
                    }
                }
                """",
                """
                This prints:

                ```text
                First error at line 6:
                  09:10:20 [Info] foe.defeated foe=F003
                  09:10:20 [Info] loot.rolled foe=F003 table=T03
                  09:10:20 [Warning] loot.table.empty table=T03
                  09:10:21 [Error] loot.failed foe=F003 error=ContentException
                ```

                FindIndex gives back the index of the first Error, 5, or -1 if there's none. The loop prints from three lines before it up to the error itself. Math.Max(0, ...) stops it starting before line 1 when the error is near the top.

                Read back from the error, and the Warning just before it is the cause: loot table T03 is empty. The bug is in the game's content, not in the loot code that failed.

                **Try this:** change the Error line to a Warning. The program says No errors., and the loop never runs.
                """),
            new WorkedExample(
                "From the log to a test",
                """
                using Xunit;

                sealed class Quest(string id, int reward)
                {
                    public string Id { get; } = id;

                    public bool Finished { get; private set; }

                    public int HandIn()
                    {
                        if (Finished)
                        {
                            return 0;
                        }

                        Finished = true;
                        return reward;
                    }
                }

                public class QuestTests
                {
                    [Fact]
                    public void Handing_in_twice_pays_once()
                    {
                        Quest bell = new Quest("Z01-Q003", 25);

                        int paid = bell.HandIn() + bell.HandIn();

                        Assert.Equal(25, paid);
                    }

                    [Fact]
                    public void A_quest_is_finished_once_handed_in()
                    {
                        Quest bell = new Quest("Z01-Q003", 25);

                        bell.HandIn();

                        Assert.True(bell.Finished);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: QuestTests.Handing_in_twice_pays_once
                Passed: QuestTests.A_quest_is_finished_once_handed_in
                ```

                The log showed two hand-ins and 50 gold. The first test does exactly what the log showed, twice in a row, and says what should happen: 25 gold, once. That's the bug reproduced, in code that runs in a moment.

                The fix is the guard at the top of HandIn: a finished quest pays nothing more. The cause is fixed, not the symptom, and the test stays, so the bug can never quietly come back.

                **Try this:** take out the if in HandIn. The first test fails with Expected: 25 and Actual: 50, the very numbers in the player's log.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> lines =
                [
                    "09:00:00 [Info] game.loaded gold=40",
                    "09:05:00 [Warning] save.slow seconds=4",
                    "09:06:00 [Info] room.entered room=R02",
                    "09:07:00 [Warning] torch.low left=1",
                ];
                Console.WriteLine(lines.FindIndex(line => line.Split(' ')[1] == "[Warning]"));
                """,
                "What does this print?",
                ["1", "2", "3", "4"],
                0,
                "FindIndex gives back the index of the first match, counting from 0. The first Warning is the second line, so its index is 1."),
            new PredictQuestion(
                """
                string[] lines =
                [
                    "10:15:02 [Info] quest.finished quest=Z05-Q020 reward=4",
                    "11:15:40 [Info] quest.finished quest=Z05-Q020 reward=4",
                ];
                """,
                "These two lines are in a player's log. What do the timestamps suggest?",
                ["The player finished it twice, an hour apart, so check whether the quest is meant to be repeatable", "One press of Hand in was handled twice", "The clock went wrong", "The logger wrote the same line twice"],
                0,
                "An hour between the lines means two separate hand-ins. A second apart would point at one press handled twice."),
            new PredictQuestion(
                """
                string[] lines =
                [
                    "09:10:20 [Info] foe.defeated foe=F003",
                    "09:10:20 [Info] loot.rolled foe=F003 table=T03",
                    "09:10:21 [Info] gold.earned amount=7 from=F003",
                ];
                Console.WriteLine(lines.Count(line => line.Split(' ').Contains("foe=F003")));
                """,
                "What does this print?",
                ["2", "3", "1", "0"],
                0,
                "The gold line names F003 as from=F003, which isn't the part being looked for. line.Contains(\"F003\") on the whole line would have counted 3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.9.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Errors only",
                Prompt = """
                    First play the player's part: write this log to game.log with File.WriteAllText and a raw string (lesson 1.9.10):

                    ```text
                    09:00:00 [Info] game.loaded slot=slot1
                    09:04:12 [Warning] settings.unreadable key=textSize
                    09:09:30 [Error] save.failed slot=slot1 error=IOException
                    09:10:00 [Info] room.entered room=R02
                    09:15:45 [Error] map.failed zone=Z02 error=ContentException
                    09:16:00 [Info] game.closed
                    ```

                    Then read it back with File.ReadAllLines, and print only the lines whose level is Error:

                    ```text
                    09:09:30 [Error] save.failed slot=slot1 error=IOException
                    09:15:45 [Error] map.failed zone=Z02 error=ContentException
                    ```
                    """,
                ExpectedOutput = """
                    09:09:30 [Error] save.failed slot=slot1 error=IOException
                    09:15:45 [Error] map.failed zone=Z02 error=ContentException
                    """,
                MustContain = ["File.WriteAllText(\"game.log\"", "File.ReadAllLines(\"game.log\")", ".Split(' ')[1]"],
                MustNotContain = ["WriteLine(\"09"],
                Hint = "Part 1 of each line, after Split(' '), is the level in its brackets. Compare it with \"[Error]\" in a Where, or an if inside a foreach.",
                Solution = """"
                    File.WriteAllText("game.log", """
                        09:00:00 [Info] game.loaded slot=slot1
                        09:04:12 [Warning] settings.unreadable key=textSize
                        09:09:30 [Error] save.failed slot=slot1 error=IOException
                        09:10:00 [Info] room.entered room=R02
                        09:15:45 [Error] map.failed zone=Z02 error=ContentException
                        09:16:00 [Info] game.closed
                        """);

                    string[] lines = File.ReadAllLines("game.log");
                    foreach (string line in lines.Where(entry => entry.Split(' ')[1] == "[Error]"))
                    {
                        Console.WriteLine(line);
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.9.6.e2",
                Tier = ExerciseTier.Core,
                Title = "One quest, numbered",
                Prompt = """
                    Write this log to game.log:

                    ```text
                    09:00:00 [Info] game.loaded slot=slot1
                    09:01:30 [Info] quest.taken quest=Z02-Q011 giver=P031
                    09:03:00 [Info] room.entered room=R07
                    09:05:10 [Info] item.found item=silver-key room=R07
                    09:06:00 [Info] quest.step quest=Z02-Q011 step=2
                    09:12:40 [Warning] quest.blocked quest=Z02-Q011 needs=silver-key
                    ```

                    Read it back, and print every line about the quest Z02-Q011, with its line number, counting from 1. Index (lesson 3.9.9) numbers the lines for you:

                    ```text
                    2: 09:01:30 [Info] quest.taken quest=Z02-Q011 giver=P031
                    5: 09:06:00 [Info] quest.step quest=Z02-Q011 step=2
                    6: 09:12:40 [Warning] quest.blocked quest=Z02-Q011 needs=silver-key
                    ```

                    Now read it: line 6 says the quest needs the silver key, but line 4 says it was found. That's the story the bug report will tell.
                    """,
                ExpectedOutput = """
                    2: 09:01:30 [Info] quest.taken quest=Z02-Q011 giver=P031
                    5: 09:06:00 [Info] quest.step quest=Z02-Q011 step=2
                    6: 09:12:40 [Warning] quest.blocked quest=Z02-Q011 needs=silver-key
                    """,
                MustContain = [".Index()", "Contains(\"quest=Z02-Q011\")"],
                MustNotContain = ["WriteLine(\"2:", "WriteLine(\"5:"],
                Hint = "foreach ((int index, string line) in lines.Index()) gives each line with its index from 0. Print index + 1 when the line's parts contain quest=Z02-Q011.",
                Solution = """"
                    File.WriteAllText("game.log", """
                        09:00:00 [Info] game.loaded slot=slot1
                        09:01:30 [Info] quest.taken quest=Z02-Q011 giver=P031
                        09:03:00 [Info] room.entered room=R07
                        09:05:10 [Info] item.found item=silver-key room=R07
                        09:06:00 [Info] quest.step quest=Z02-Q011 step=2
                        09:12:40 [Warning] quest.blocked quest=Z02-Q011 needs=silver-key
                        """);

                    string[] lines = File.ReadAllLines("game.log");
                    foreach ((int index, string line) in lines.Index())
                    {
                        if (line.Split(' ').Contains("quest=Z02-Q011"))
                        {
                            Console.WriteLine($"{index + 1}: {line}");
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.9.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Where the trouble starts",
                Prompt = """
                    Write this log to game.log:

                    ```text
                    09:00:00 [Info] game.loaded slot=slot2
                    09:20:00 [Info] room.entered room=R11
                    09:20:15 [Info] chest.opened chest=C04
                    09:20:15 [Info] item.taken item=iron-key
                    09:20:16 [Warning] item.unknown item=iron-key
                    09:25:00 [Info] room.entered room=R12
                    09:30:00 [Error] door.failed door=D09 error=ContentException
                    ```

                    Read it into a list, find the first line that's a Warning or an Error with FindIndex, and print its line number, then the two lines before it and the line itself:

                    ```text
                    Trouble starts at line 5:
                    09:20:15 [Info] chest.opened chest=C04
                    09:20:15 [Info] item.taken item=iron-key
                    09:20:16 [Warning] item.unknown item=iron-key
                    ```
                    """,
                ExpectedOutput = """
                    Trouble starts at line 5:
                    09:20:15 [Info] chest.opened chest=C04
                    09:20:15 [Info] item.taken item=iron-key
                    09:20:16 [Warning] item.unknown item=iron-key
                    """,
                MustContain = [".FindIndex(", "Math.Max(0,"],
                MustNotContain = ["WriteLine(\"Trouble starts at line 5", "WriteLine(\"09"],
                Hint = "line.Split(' ')[1] is \"[Warning]\" or \"[Error]\" checks the level against both (lesson 1.12.3). The loop runs from Math.Max(0, first - 2) up to first.",
                Solution = """"
                    File.WriteAllText("game.log", """
                        09:00:00 [Info] game.loaded slot=slot2
                        09:20:00 [Info] room.entered room=R11
                        09:20:15 [Info] chest.opened chest=C04
                        09:20:15 [Info] item.taken item=iron-key
                        09:20:16 [Warning] item.unknown item=iron-key
                        09:25:00 [Info] room.entered room=R12
                        09:30:00 [Error] door.failed door=D09 error=ContentException
                        """);

                    List<string> lines = [.. File.ReadAllLines("game.log")];
                    int first = lines.FindIndex(line => line.Split(' ')[1] is "[Warning]" or "[Error]");
                    Console.WriteLine($"Trouble starts at line {first + 1}:");
                    for (int i = Math.Max(0, first - 2); i <= first; i++)
                    {
                        Console.WriteLine(lines[i]);
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.9.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Paid twice",
                Prompt = """
                    Here is the game's code behind the player's bug report, and its log shows the quest finished twice and 50 gold paid. HashSet's Add gives back false when the item is already there (lesson 3.2.6). Use that in HandIn: a quest that's already finished logs a Warning, `quest.refused` with the quest and `reason=finished`, and pays nothing:

                    ```text
                    09:00:00 [Info] quest.taken quest=Z01-Q003
                    09:18:00 [Info] quest.finished quest=Z01-Q003 reward=25
                    09:18:01 [Warning] quest.refused quest=Z01-Q003 reason=finished
                    Gold: 25
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add, LogLevel.Info);
                    QuestBoard board = new QuestBoard(logger);

                    board.Take("Z01-Q003", 25);
                    clock.Advance(TimeSpan.FromMinutes(18));
                    board.HandIn("Z01-Q003");
                    clock.Advance(TimeSpan.FromSeconds(1));
                    board.HandIn("Z01-Q003");

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Gold: {board.Gold}");

                    sealed class QuestBoard(Logger logger)
                    {
                        private readonly Dictionary<string, int> _rewards = new();
                        private readonly HashSet<string> _finished = [];

                        public int Gold { get; private set; }

                        public void Take(string quest, int reward)
                        {
                            _rewards[quest] = reward;
                            logger.Info("quest.taken", ("quest", quest));
                        }

                        public void HandIn(string quest)
                        {
                            int reward = _rewards[quest];
                            _finished.Add(quest);
                            Gold += reward;
                            logger.Info("quest.finished", ("quest", quest), ("reward", reward));
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] quest.taken quest=Z01-Q003
                    09:18:00 [Info] quest.finished quest=Z01-Q003 reward=25
                    09:18:01 [Warning] quest.refused quest=Z01-Q003 reason=finished
                    Gold: 25
                    """,
                MustContain = ["if (!_finished.Add(quest))", "\"quest.refused\""],
                MustNotContain = ["Gold -= "],
                Hint = "Put the Add in an if: when it gives back false, log the Warning and return before any gold is paid. Fix the cause; don't take the gold back afterwards.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add, LogLevel.Info);
                    QuestBoard board = new QuestBoard(logger);

                    board.Take("Z01-Q003", 25);
                    clock.Advance(TimeSpan.FromMinutes(18));
                    board.HandIn("Z01-Q003");
                    clock.Advance(TimeSpan.FromSeconds(1));
                    board.HandIn("Z01-Q003");

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Gold: {board.Gold}");

                    sealed class QuestBoard(Logger logger)
                    {
                        private readonly Dictionary<string, int> _rewards = new();
                        private readonly HashSet<string> _finished = [];

                        public int Gold { get; private set; }

                        public void Take(string quest, int reward)
                        {
                            _rewards[quest] = reward;
                            logger.Info("quest.taken", ("quest", quest));
                        }

                        public void HandIn(string quest)
                        {
                            if (!_finished.Add(quest))
                            {
                                logger.Warning("quest.refused", ("quest", quest), ("reason", "finished"));
                                return;
                            }

                            int reward = _rewards[quest];
                            Gold += reward;
                            logger.Info("quest.finished", ("quest", quest), ("reward", reward));
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Check the sums",
                Prompt = """
                    A player says gold went missing. Write their log to game.log:

                    ```text
                    09:00:00 [Info] game.loaded gold=50
                    09:04:00 [Info] gold.earned amount=25 from=Z01-Q003
                    09:09:00 [Info] gold.spent amount=8 on=healing-draught
                    09:12:00 [Warning] shop.failed item=iron-helm price=12
                    09:20:00 [Info] game.saved gold=55
                    ```

                    Write LogLine with Event and Value. Read the log back, work out what the gold should be from the loaded gold, the gold earned and the gold spent, and compare it with the gold saved:

                    ```text
                    The log says 67, the save says 55
                    Missing: 12 gold
                    ```

                    Then read the Warning: 12 gold is exactly the helm's price. The shop took the gold for a sale that failed, without a gold.spent line.
                    """,
                ExpectedOutput = """
                    The log says 67, the save says 55
                    Missing: 12 gold
                    """,
                MustContain = ["LogLine.Value(", ".Sum(", "File.ReadAllLines(\"game.log\")"],
                MustNotContain = ["says 67", "Missing: 12"],
                Hint = "A method Gold(string name) reads the gold of the first line with that event; a method Total(string name) adds up the amounts of every line with it. Expected is loaded + earned - spent.",
                Solution = """"
                    File.WriteAllText("game.log", """
                        09:00:00 [Info] game.loaded gold=50
                        09:04:00 [Info] gold.earned amount=25 from=Z01-Q003
                        09:09:00 [Info] gold.spent amount=8 on=healing-draught
                        09:12:00 [Warning] shop.failed item=iron-helm price=12
                        09:20:00 [Info] game.saved gold=55
                        """);

                    string[] lines = File.ReadAllLines("game.log");
                    int expected = Gold("game.loaded") + Total("gold.earned") - Total("gold.spent");
                    int saved = Gold("game.saved");
                    Console.WriteLine($"The log says {expected}, the save says {saved}");
                    Console.WriteLine($"Missing: {expected - saved} gold");

                    int Gold(string name) => int.Parse(LogLine.Value(lines.First(line => LogLine.Event(line) == name), "gold"));

                    int Total(string name) => lines
                        .Where(line => LogLine.Event(line) == name)
                        .Sum(line => int.Parse(LogLine.Value(line, "amount")));

                    static class LogLine
                    {
                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "4.9.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a gap in the log",
                Prompt = """
                    Without looking back, write this log to game.log:

                    ```text
                    09:00:00 [Info] game.started hero=ayla
                    09:04:00 [Info] room.entered room=R01
                    09:07:30 [Info] room.entered room=R02
                    09:44:10 [Info] game.started hero=ayla
                    09:46:00 [Info] room.entered room=R01
                    ```

                    Read it back, and find every place where more than 10 minutes pass between one line and the next. Read each line's time with `TimeOnly.ParseExact` and the invariant culture (lesson 1.17.6), from its first 8 characters. Like two DateTimes (lesson 1.17.3), two TimeOnly values subtract to a TimeSpan. Print the gap in whole minutes and the line after it:

                    ```text
                    Gap of 36 minutes before line 4: 09:44:10 [Info] game.started hero=ayla
                    ```

                    The game started again with no game.closed before it: the first run ended in room R02, without closing.
                    """,
                ExpectedOutput = "Gap of 36 minutes before line 4: 09:44:10 [Info] game.started hero=ayla",
                MustContain = ["TimeOnly.ParseExact(", "CultureInfo.InvariantCulture", "TimeSpan.FromMinutes(10)"],
                MustNotContain = ["WriteLine(\"Gap of 36"],
                Hint = "Start the loop at 1, and compare each line's time with the one before it: two TimeOnly values subtract to a TimeSpan. (int)gap.TotalMinutes drops the part of a minute.",
                Solution = """"
                    using System.Globalization;

                    File.WriteAllText("game.log", """
                        09:00:00 [Info] game.started hero=ayla
                        09:04:00 [Info] room.entered room=R01
                        09:07:30 [Info] room.entered room=R02
                        09:44:10 [Info] game.started hero=ayla
                        09:46:00 [Info] room.entered room=R01
                        """);

                    string[] lines = File.ReadAllLines("game.log");
                    for (int i = 1; i < lines.Length; i++)
                    {
                        TimeSpan gap = Time(lines[i]) - Time(lines[i - 1]);
                        if (gap > TimeSpan.FromMinutes(10))
                        {
                            Console.WriteLine($"Gap of {(int)gap.TotalMinutes} minutes before line {i + 1}: {lines[i]}");
                        }
                    }

                    TimeOnly Time(string line) => TimeOnly.ParseExact(line.Substring(0, 8), "HH:mm:ss", CultureInfo.InvariantCulture);
                    """",
            },
            new Exercise
            {
                Id = "4.9.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A log that lies",
                Prompt = """
                    The shop logs `item.bought` before it checks the gold, so the log claims the iron helm was bought, though the hero couldn't pay. Make the log tell the truth: when the hero can't pay, log a Warning, `shop.refused` with the item, the price and the gold the hero has; only log `item.bought` once the sale has happened:

                    ```text
                    09:00:00 [Info] item.bought item=lantern price=12
                    09:00:00 [Warning] shop.refused item=iron-helm price=15 gold=8
                    ```
                    """,
                StarterCode = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add, LogLevel.Info);
                    Shop shop = new Shop(logger);

                    int gold = shop.Buy("lantern", 12, 20);
                    shop.Buy("iron-helm", 15, gold);

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    sealed class Shop(Logger logger)
                    {
                        public int Buy(string item, int price, int gold)
                        {
                            logger.Info("item.bought", ("item", item), ("price", price));
                            if (gold < price)
                            {
                                return gold;
                            }

                            return gold - price;
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] item.bought item=lantern price=12
                    09:00:00 [Warning] shop.refused item=iron-helm price=15 gold=8
                    """,
                MustContain = ["\"shop.refused\"", "logger.Warning("],
                Hint = "Move the item.bought line below the if, where the sale has really happened. Inside the if, log the Warning before returning.",
                Solution = """
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> lines = [];
                    Logger logger = new Logger(clock, lines.Add, LogLevel.Info);
                    Shop shop = new Shop(logger);

                    int gold = shop.Buy("lantern", 12, 20);
                    shop.Buy("iron-helm", 15, gold);

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    sealed class Shop(Logger logger)
                    {
                        public int Buy(string item, int price, int gold)
                        {
                            if (gold < price)
                            {
                                logger.Warning("shop.refused", ("item", item), ("price", price), ("gold", gold));
                                return gold;
                            }

                            logger.Info("item.bought", ("item", item), ("price", price));
                            return gold - price;
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A log report",
                Prompt = """
                    Build the small tool you'd run on every log a player sends. Write this log to game.log:

                    ```text
                    09:00:00 [Info] game.loaded slot=slot1
                    09:02:00 [Info] quest.taken quest=Z01-Q003
                    09:05:00 [Warning] quest.blocked quest=Z01-Q003 needs=bell-rope
                    09:06:00 [Info] item.found item=bell-rope
                    09:07:00 [Warning] quest.late quest=Z02-Q011 days=2
                    09:08:00 [Warning] quest.blocked quest=Z01-Q003 needs=bell-rope
                    09:09:00 [Error] quest.failed quest=Z01-Q003 error=QuestStateException
                    09:10:00 [Info] game.saved slot=slot1
                    ```

                    Read it into a list, and print:

                    - How many lines there are at each level, Info, Warning and Error, in that order.
                    - The first error's line number, then the two lines before it and the error, indented two spaces.
                    - Every quest named by a Warning or an Error line, once each, in order of id: SelectMany (lesson 3.9.1) and Distinct (lesson 3.9.5) help.

                    ```text
                    Info: 4
                    Warning: 3
                    Error: 1
                    First error, line 7:
                      09:07:00 [Warning] quest.late quest=Z02-Q011 days=2
                      09:08:00 [Warning] quest.blocked quest=Z01-Q003 needs=bell-rope
                      09:09:00 [Error] quest.failed quest=Z01-Q003 error=QuestStateException
                    Quests in trouble: Z01-Q003, Z02-Q011
                    ```

                    Read the report: the bell rope was found at 09:06, and the quest was still blocked on it at 09:08. The quest never noticed the rope.
                    """,
                ExpectedOutput = """
                    Info: 4
                    Warning: 3
                    Error: 1
                    First error, line 7:
                      09:07:00 [Warning] quest.late quest=Z02-Q011 days=2
                      09:08:00 [Warning] quest.blocked quest=Z01-Q003 needs=bell-rope
                      09:09:00 [Error] quest.failed quest=Z01-Q003 error=QuestStateException
                    Quests in trouble: Z01-Q003, Z02-Q011
                    """,
                MustContain = ["File.ReadAllLines(\"game.log\")", ".FindIndex(", ".Distinct()"],
                MustNotContain = ["Info: 4", "\"Z01-Q003, Z02"],
                Hint = "A method Level(string line) gives part 1 of the line. For the quests, keep the Warning and Error lines, SelectMany their parts, keep the parts that start with quest=, cut that off with Substring, then Distinct and sort.",
                Solution = """"
                    File.WriteAllText("game.log", """
                        09:00:00 [Info] game.loaded slot=slot1
                        09:02:00 [Info] quest.taken quest=Z01-Q003
                        09:05:00 [Warning] quest.blocked quest=Z01-Q003 needs=bell-rope
                        09:06:00 [Info] item.found item=bell-rope
                        09:07:00 [Warning] quest.late quest=Z02-Q011 days=2
                        09:08:00 [Warning] quest.blocked quest=Z01-Q003 needs=bell-rope
                        09:09:00 [Error] quest.failed quest=Z01-Q003 error=QuestStateException
                        09:10:00 [Info] game.saved slot=slot1
                        """);

                    List<string> lines = [.. File.ReadAllLines("game.log")];

                    string[] levels = ["Info", "Warning", "Error"];
                    foreach (string level in levels)
                    {
                        int count = lines.Count(line => Level(line) == $"[{level}]");
                        Console.WriteLine($"{level}: {count}");
                    }

                    int first = lines.FindIndex(line => Level(line) == "[Error]");
                    Console.WriteLine($"First error, line {first + 1}:");
                    for (int i = Math.Max(0, first - 2); i <= first; i++)
                    {
                        Console.WriteLine($"  {lines[i]}");
                    }

                    const string QuestKey = "quest=";
                    IEnumerable<string> quests = lines
                        .Where(line => Level(line) is "[Warning]" or "[Error]")
                        .SelectMany(line => line.Split(' '))
                        .Where(part => part.StartsWith(QuestKey, StringComparison.Ordinal))
                        .Select(part => part.Substring(QuestKey.Length))
                        .Distinct()
                        .Order(StringComparer.Ordinal);
                    Console.WriteLine($"Quests in trouble: {string.Join(", ", quests)}");

                    string Level(string line) => line.Split(' ')[1];
                    """",
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.9.6.d1",
                Prompt = """
                    This reader stops with an ArgumentOutOfRangeException, because the first error is near the top of the log and the loop starts before line 1. Fix where the loop starts, so the program prints:

                    ```text
                    First error at line 2:
                      09:00:00 [Info] game.loaded slot=slot1
                      09:00:02 [Error] save.unreadable slot=slot1 error=JsonException
                    ```
                    """,
                BrokenCode = """"
                    File.WriteAllText("game.log", """
                        09:00:00 [Info] game.loaded slot=slot1
                        09:00:02 [Error] save.unreadable slot=slot1 error=JsonException
                        09:00:02 [Info] save.loaded slot=slot1-backup
                        """);

                    List<string> lines = [.. File.ReadAllLines("game.log")];
                    int first = lines.FindIndex(line => line.Split(' ')[1] == "[Error]");
                    Console.WriteLine($"First error at line {first + 1}:");
                    for (int i = first - 3; i <= first; i++)
                    {
                        Console.WriteLine($"  {lines[i]}");
                    }
                    """",
                ExpectedOutput = """
                    First error at line 2:
                      09:00:00 [Info] game.loaded slot=slot1
                      09:00:02 [Error] save.unreadable slot=slot1 error=JsonException
                    """,
                Hint = "first is 1, so the loop starts at -2. Which index is the first one a list has, and how do you keep i from going below it?",
                Solution = """"
                    File.WriteAllText("game.log", """
                        09:00:00 [Info] game.loaded slot=slot1
                        09:00:02 [Error] save.unreadable slot=slot1 error=JsonException
                        09:00:02 [Info] save.loaded slot=slot1-backup
                        """);

                    List<string> lines = [.. File.ReadAllLines("game.log")];
                    int first = lines.FindIndex(line => line.Split(' ')[1] == "[Error]");
                    Console.WriteLine($"First error at line {first + 1}:");
                    for (int i = Math.Max(0, first - 3); i <= first; i++)
                    {
                        Console.WriteLine($"  {lines[i]}");
                    }
                    """",
            },
            new DebugDrill
            {
                Id = "4.9.6.d2",
                Prompt = """
                    This should print the quest's own events, but the gold line comes along too, because the search looks for the id anywhere in the line. Make it look for the exact part `quest=Z01-Q003`, so the program prints:

                    ```text
                    09:02:10 [Info] quest.taken quest=Z01-Q003
                    09:20:30 [Info] quest.finished quest=Z01-Q003 reward=25
                    ```
                    """,
                BrokenCode = """
                    string[] lines =
                    [
                        "09:00:00 [Info] game.loaded gold=40",
                        "09:02:10 [Info] quest.taken quest=Z01-Q003",
                        "09:20:30 [Info] quest.finished quest=Z01-Q003 reward=25",
                        "09:20:30 [Info] gold.earned amount=25 from=Z01-Q003",
                    ];

                    foreach (string line in lines.Where(entry => entry.Contains("Z01-Q003")))
                    {
                        Console.WriteLine(line);
                    }
                    """,
                ExpectedOutput = """
                    09:02:10 [Info] quest.taken quest=Z01-Q003
                    09:20:30 [Info] quest.finished quest=Z01-Q003 reward=25
                    """,
                Hint = "Split(' ') turns a line into its parts. Ask whether the parts contain exactly quest=Z01-Q003.",
                Solution = """
                    string[] lines =
                    [
                        "09:00:00 [Info] game.loaded gold=40",
                        "09:02:10 [Info] quest.taken quest=Z01-Q003",
                        "09:20:30 [Info] quest.finished quest=Z01-Q003 reward=25",
                        "09:20:30 [Info] gold.earned amount=25 from=Z01-Q003",
                    ];

                    foreach (string line in lines.Where(entry => entry.Split(' ').Contains("quest=Z01-Q003")))
                    {
                        Console.WriteLine(line);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Where should you start reading a player's log?",
                null,
                ["At the symptom: the first Error or Warning, or the first wrong number, then back to the last line that was right", "At the first line, reading every line in order", "At the last line, reading only that", "Wherever the player says the bug is"],
                0,
                "The bug happened between the last line that was right and the first that wasn't. Everything before and after is usually noise."),
            new QuizQuestion(
                "quest.finished appears twice for the same quest, one second apart. What's the likeliest story?",
                null,
                ["One action, such as a press of Hand in, was handled twice", "The player finished the quest twice on purpose", "The clock jumped back", "Two different quests have the same id"],
                0,
                "A second is too quick for two separate choices. An hour apart would mean the player really did it twice."),
            new QuizQuestion(
                "The log's gold adds up to 67, and the save says 55. What does that tell you?",
                null,
                ["Something changed the gold without logging it, so look for what happened between the lines", "The log is wrong and can be ignored", "The save is damaged", "Nothing: logs never add up"],
                0,
                "Checking the sums shows where the log and the game disagree. The difference, 12, is a clue to what happened unlogged."),
            new QuizQuestion(
                "You've found the cause in the log. What comes before the fix?",
                null,
                ["A test that reproduces the bug and fails", "Deleting the log", "A new log level for the bug", "Asking the player to stop playing"],
                0,
                "The failing test proves you've understood the bug, shows the fix works when it passes, and guards against the bug coming back."),
            new QuizQuestion(
                "A save.started line has no save.written after it. What does that suggest?",
                null,
                ["The save never finished: the game stopped or failed part-way through", "The save was written twice", "Nothing: missing lines mean nothing", "The logger's minimum was too high"],
                0,
                "A missing line is evidence too. Whatever was supposed to come next never happened."),
        ],
        RecapCards =
        [
            new RecapCard("4.9.6.c1", "What are the steps for reading a log to find a bug?", "Start at the symptom, read back to the last line that was right, follow one id, check the sums, then reproduce it in a failing test and fix the cause."),
            new RecapCard("4.9.6.c2", "How do you find every line about one quest?", "Split each line into its parts and keep the ones whose parts contain exactly quest= and the id."),
            new RecapCard("4.9.6.c3", "How do you print the lines before the first error?", "FindIndex gives its index; loop from Math.Max(0, index - n) up to the index."),
            new RecapCard("4.9.6.c4", "What can't a log tell you?", "Anything that wasn't logged. A missing line is a clue, and a line logged before a change shows the old value."),
        ],
    };

    private static LessonContent ProjectTheDungeonsFlightRecorder() => new()
    {
        LessonId = "4.9.7",
        Concept = """
            **What you'll build:** a flight recorder for a dungeon delve. Everything the delve does goes into its log, stamped by a clock you control, with a level and an event name and named values on every line. The lines go to a log file that rotates, so it never grows past its limit. When the delve meets a mistake in the game's content, the player gets a calm line, and the log gets an Error. Then the recorder reads its own files back and writes a bug report: a summary as JSON, and the last words before the error. Tests prove the parts.

            **A sample run.** The finished program walks four rooms. The fourth names a foe the bestiary doesn't have:

            ```text
            You walk through the Barrow Gate.
            In the Bone Hall you defeat a Barrow Rat and find 4 gold.
            In the Root Cellar you defeat a Grave Hound and find 9 gold.
            The way ahead is lost in the dark. The delve ends here.
            report.json: {"rooms":4,"foes":2,"gold":13,"errors":1}
            Last words:
              09:01:20 [Info] foe.defeated foe=F02 gold=9
              09:02:00 [Info] room.entered room=R04
              09:02:00 [Error] delve.failed error=ContentException
            ```

            Test it, and the report says:

            ```text
            Passed: RecorderTests.A_line_holds_the_time_level_event_and_values
            Passed: RecorderTests.Debug_lines_are_skipped_at_info
            Passed: RecorderTests.A_foe_the_bestiary_lacks_stops_the_delve
            Passed: RecorderTests.A_rotated_log_reads_back_oldest_first
            Passed: RecorderTests.The_summary_counts_what_the_log_says
            Passed: RecorderTests.Last_words_end_with_the_first_error
            ```

            **What it keeps on the disk:**

            ```text
            delve.log.2    the oldest lines kept
            delve.log.1    the lines after them
            delve.log      the newest lines
            report.json    the summary, for a bug report
            ```

            **The parts:**

            - FakeClock (lesson 4.5.5), and the Logger, with levels and named values (lessons 4.9.2 to 4.9.4).
            - The delve: records for foes and rooms, and Delve, which is handed the logger and logs as it goes (lesson 4.5.2).
            - LogFile, which appends every line and rotates (lesson 4.9.5), and reads all its files back, oldest first.
            - ContentException, and a top-level handler: a calm line for the player, an Error for you (lessons 4.1.7, 4.2.7 and 4.2.8).
            - LogLine and FlightReport: the summary, and the last words before the first error (lessons 4.9.4 and 4.9.6).
            - The summary as JSON (lesson 4.8.4).
            - RecorderTests, in a folder of their own (lesson 4.6.7).

            **The plan:**

            1. The recorder's logger.
            2. The delve.
            3. The log file.
            4. The crash.
            5. The summary.
            6. Last words.
            7. The bug report.
            8. Tests, each in a fresh folder.

            Each step starts from your code for the step before, and the comment `// The dungeon's flight recorder` stays at the top. In steps 1 to 7 the top-level statements show off the newest part, so their last lines change each time, while the classes grow. In step 8 the file gets tests, so the checks run them, as the Test button does, and the Run button still runs the delve. Every check starts in a fresh, empty folder.
            """,
        UnderTheHood = """
            **Decide what you'll ask the log.** Before writing a single line of logging, list the questions the log must answer: how far did the delve get, what did it win, what went wrong, and just before what. Each question names an event and its values: room.entered with the room, foe.defeated with the foe and its gold, delve.failed with the error. Log those, at the right level, and nothing that answers no question.

            **One job each.** The Logger formats lines, LogFile keeps them, Delve plays, and FlightReport reads. None knows how the others work: Delve has no idea its lines end up in a file, and FlightReport doesn't care how they got there. So each can be changed, and tested, on its own (lesson 2.19.1).

            **Write first, then read.** Build the writing side first, steps 1 to 4, and run it until the log looks right by eye. Only then write the code that reads it, steps 5 to 7: you can't read a log that doesn't exist yet, and the reader is only as good as the lines it's given.

            **Test what you'd hate to lose.** The tests pin down the line's format, which every reader depends on; the minimum level; the crash on bad content; the rotation, which deletes files; and the report's sums. A change that breaks any of them fails a test long before it reaches a player.

            **The end of Part 4.** Exceptions, debugging, tests, files, saves and now logs: the tools for a game that goes wrong gracefully and tells you why. Part 5 takes Emberfall to Unity, where Debug.Log does in the Editor's Console window what your logger does here.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller recorder: the smithy's day",
                """
                // The smithy's day
                FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 8, 0, 0, TimeSpan.Zero));
                List<string> lines = [];
                Logger logger = new Logger(clock, lines.Add, LogLevel.Info);
                Smithy smithy = new Smithy(logger);

                try
                {
                    smithy.Repair("iron-sword");
                    clock.Advance(TimeSpan.FromMinutes(30));
                    smithy.Repair("oak-shield");
                    clock.Advance(TimeSpan.FromMinutes(30));
                    smithy.Repair("glass-blade");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("The smith shakes her head. Your blade is still yours.");
                    logger.Error("smithy.failed", ("error", ex.GetType().Name));
                }

                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }

                int repairs = lines.Count(line => line.Split(' ')[2] == "item.repaired");
                Console.WriteLine($"Repairs: {repairs}");

                sealed class Smithy(Logger logger)
                {
                    private readonly Dictionary<string, int> _prices = new()
                    {
                        ["iron-sword"] = 6,
                        ["oak-shield"] = 4,
                    };

                    public void Repair(string item)
                    {
                        int price = _prices[item];
                        logger.Info("item.repaired", ("item", item), ("price", price));
                    }
                }

                enum LogLevel { Debug, Info, Warning, Error }

                sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                {
                    public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                    public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                    public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                    public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                    public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                    {
                        if (level < minimum)
                        {
                            return;
                        }

                        List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                        foreach ((string key, object value) in values)
                        {
                            parts.Add($"{key}={value}");
                        }

                        write(string.Join(" ", parts));
                    }
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                This prints:

                ```text
                The smith shakes her head. Your blade is still yours.
                08:00:00 [Info] item.repaired item=iron-sword price=6
                08:30:00 [Info] item.repaired item=oak-shield price=4
                09:00:00 [Error] smithy.failed error=KeyNotFoundException
                Repairs: 2
                ```

                The same shape as steps 1, 2 and 4, smaller and without files. The logger is made once and handed to the Smithy, which logs each repair as an event with named values. The glass blade has no price in the table, a mistake in the game's content, so the Dictionary throws a KeyNotFoundException (lesson 3.2.1). The top-level handler gives the player a calm line, and logs an Error with the exception's class.

                The last line reads the log back, the way FlightReport will: it counts the item.repaired events.

                **Try this:** add `["glass-blade"] = 9,` to the prices. There's no Error, the calm line goes, and there are three repairs.
                """),
            new WorkedExample(
                "Tests for the smithy's log",
                """
                // Tests for the smithy's day
                using Xunit;

                public class SmithyTests
                {
                    private readonly List<string> _lines = [];
                    private readonly Smithy _smithy;

                    public SmithyTests()
                    {
                        FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 8, 0, 0, TimeSpan.Zero));
                        _smithy = new Smithy(new Logger(clock, _lines.Add, LogLevel.Info));
                    }

                    [Fact]
                    public void A_repair_is_logged_with_its_price()
                    {
                        _smithy.Repair("iron-sword");

                        string[] expected = ["08:00:00 [Info] item.repaired item=iron-sword price=6"];
                        Assert.Equal(expected, _lines);
                    }

                    [Fact]
                    public void An_item_with_no_price_is_refused()
                    {
                        Assert.Throws<KeyNotFoundException>(() => _smithy.Repair("glass-blade"));
                    }
                }

                sealed class Smithy(Logger logger)
                {
                    private readonly Dictionary<string, int> _prices = new()
                    {
                        ["iron-sword"] = 6,
                        ["oak-shield"] = 4,
                    };

                    public void Repair(string item)
                    {
                        int price = _prices[item];
                        logger.Info("item.repaired", ("item", item), ("price", price));
                    }
                }

                enum LogLevel { Debug, Info, Warning, Error }

                sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                {
                    public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                    public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                    public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                    public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                    public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                    {
                        if (level < minimum)
                        {
                            return;
                        }

                        List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                        foreach ((string key, object value) in values)
                        {
                            parts.Add($"{key}={value}");
                        }

                        write(string.Join(" ", parts));
                    }
                }

                sealed class FakeClock(DateTimeOffset start) : TimeProvider
                {
                    private DateTimeOffset _now = start;

                    public override DateTimeOffset GetUtcNow() => _now;

                    public void Advance(TimeSpan time) => _now += time;
                }
                """,
                """
                The report:

                ```text
                Passed: SmithyTests.A_repair_is_logged_with_its_price
                Passed: SmithyTests.An_item_with_no_price_is_refused
                ```

                The same shape as step 8. Every test gets a new SmithyTests, so a fresh list and a fresh smithy, whose logger adds to the list. The first test checks the exact line, time and all, which is only possible because the clock is a fake. The second checks that an item with no price is refused with the exception the handler will see.

                These tests need no folder, because nothing touches a file. Step 8's tests do, for LogFile, so they make a folder of their own and delete it after every test.

                **Try this:** change the logger's minimum to Warning. The first test fails: the repair, an Info line, is skipped.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // The finished project, run as it is. The delve writes 8 lines, 3 to a file, keeping 2.
                LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                """,
                "After the run, which log files are on the disk?",
                ["delve.log, delve.log.1 and delve.log.2", "Only delve.log", "delve.log and delve.log.1", "delve.log.1 and delve.log.2"],
                0,
                "Lines 1 to 3 are rotated twice, to delve.log.2; lines 4 to 6 once, to delve.log.1; and lines 7 and 8 are in delve.log. Nothing has been deleted yet."),
            new PredictQuestion(
                """
                // FlightReport and LogLine are the finished project's.
                List<string> lines = ["09:00:00 [Info] delve.started hero=ayla", "09:00:00 [Info] room.entered room=R01"];
                Console.WriteLine(FlightReport.LastWords(lines, 2).Count);
                """,
                "What does this print?",
                ["0", "2", "1", "Nothing: FindIndex throws when there's no error"],
                0,
                "FindIndex gives back -1 when nothing matches, and LastWords gives back an empty list. A delve that went well has no last words."),
            new PredictQuestion(
                """
                // The finished project, with one change to the logger's minimum:
                Logger logger = new Logger(clock, file.Write, LogLevel.Debug);
                """,
                "How many lines does the run write now?",
                ["10", "8", "12", "9"],
                0,
                "The two foes each add a foe.seen line at Debug. The fourth room throws before its foe is seen, so there's no third."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.9.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the recorder's logger",
                Prompt = """
                    Without looking back, start the project from an empty file. Begin with the comment `// The dungeon's flight recorder`, which stays at the top in every step. Write FakeClock, `enum LogLevel { Debug, Info, Warning, Error }` and the Logger: handed a clock, where to write and a minimum level, with Debug, Info, Warning, Error and Log, each taking an event name and `params (string Key, object Value)[] values`. A line is the time as HH:mm:ss, the level in square brackets, the name, and each value as name=value, with spaces between.

                    In the top-level statements, start a clock at 09:00 on 14 March 2026, UTC, and make a logger that prints, at Info. Log `delve.started` with hero ayla, log `torch.lit` at Debug, move the clock on 40 seconds, and log a Warning, `torch.low` with left 2:

                    ```text
                    09:00:00 [Info] delve.started hero=ayla
                    09:00:40 [Warning] torch.low left=2
                    ```
                    """,
                ExpectedOutput = """
                    09:00:00 [Info] delve.started hero=ayla
                    09:00:40 [Warning] torch.low left=2
                    """,
                MustContain = ["// The dungeon's flight recorder", "params (string Key, object Value)[] values", "logger.Debug(\"torch.lit\")", "LogLevel.Info);"],
                MustNotContain = ["\"09:", "torch.low left"],
                Hint = "Log returns at once below the minimum. Otherwise it makes a List<string> of the time, the level and the name, adds $\"{key}={value}\" for each tuple, and hands string.Join(\" \", parts) to write.",
                Solution = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Info("delve.started", ("hero", "ayla"));
                    logger.Debug("torch.lit");
                    clock.Advance(TimeSpan.FromSeconds(40));
                    logger.Warning("torch.low", ("left", 2));

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the delve",
                Prompt = """
                    Add the delve. Write `record Foe(string Id, string Name, int Gold);`, `record Room(string Id, string Name, string? FoeId);` and `sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)` with `string Enter(Room room)`:

                    - It logs `room.entered` with the room's id.
                    - A room with no foe gives back `You walk through the Barrow Gate.`
                    - Otherwise it looks the foe up in the bestiary, logs `foe.seen` with the foe's id at Debug, logs `foe.defeated` with the foe's id and its gold, and gives back `In the Bone Hall you defeat a Barrow Rat and find 4 gold.`

                    Change the top-level statements. The logger now adds to a `List<string>` called `recording`. The bestiary holds F01, a Barrow Rat with 4 gold, and F02, a Grave Hound with 9. The rooms are R01, the Barrow Gate, with no foe; R02, the Bone Hall, with F01; and R03, the Root Cellar, with F02. Log `delve.started` with hero ayla, then enter each room, printing what Enter gives back, and moving the clock on 40 seconds after each. Then print `Recording:` and every line:

                    ```text
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    Recording:
                    09:00:00 [Info] delve.started hero=ayla
                    09:00:00 [Info] room.entered room=R01
                    09:00:40 [Info] room.entered room=R02
                    09:00:40 [Info] foe.defeated foe=F01 gold=4
                    09:01:20 [Info] room.entered room=R03
                    09:01:20 [Info] foe.defeated foe=F02 gold=9
                    ```
                    """,
                StarterCode = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    Logger logger = new Logger(clock, Console.WriteLine, LogLevel.Info);

                    logger.Info("delve.started", ("hero", "ayla"));
                    logger.Debug("torch.lit");
                    clock.Advance(TimeSpan.FromSeconds(40));
                    logger.Warning("torch.low", ("left", 2));

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    Recording:
                    09:00:00 [Info] delve.started hero=ayla
                    09:00:00 [Info] room.entered room=R01
                    09:00:40 [Info] room.entered room=R02
                    09:00:40 [Info] foe.defeated foe=F01 gold=4
                    09:01:20 [Info] room.entered room=R03
                    09:01:20 [Info] foe.defeated foe=F02 gold=9
                    """,
                MustContain = ["record Room(string Id, string Name, string? FoeId)", "class Delve(Logger logger, Dictionary<string, Foe> bestiary)", "recording.Add", "logger.Debug(\"foe.seen\""],
                MustNotContain = ["\"09:", "WriteLine(\"You walk"],
                Hint = "The Debug lines are skipped at Info, but they're there for a detailed log. Once Enter has checked room.FoeId is null, the compiler knows it isn't, so bestiary[room.FoeId] needs no !.",
                Solution = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> recording = [];
                    Logger logger = new Logger(clock, recording.Add, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    foreach (Room room in rooms)
                    {
                        Console.WriteLine(delve.Enter(room));
                        clock.Advance(TimeSpan.FromSeconds(40));
                    }

                    Console.WriteLine("Recording:");
                    foreach (string line in recording)
                    {
                        Console.WriteLine(line);
                    }

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            Foe foe = bestiary[room.FoeId];
                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the log file",
                Prompt = """
                    Give the recording a file. Add lesson 4.9.5's rotating LogFile, with one more method, `List<string> ReadAll()`, which gives back every line it keeps, oldest first: from the oldest kept file down to delve.log.1, then delve.log, skipping any that aren't there.

                    Change the top-level statements: make a LogFile for `delve.log`, with 3 lines a file, keeping 2, and hand the logger its Write. After the delve, print each file's name, oldest first, with how many lines it holds, or `none`. Then print the oldest line that ReadAll gives back:

                    ```text
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    delve.log.2: none
                    delve.log.1: 3 lines
                    delve.log: 3 lines
                    Oldest line: 09:00:00 [Info] delve.started hero=ayla
                    ```
                    """,
                StarterCode = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> recording = [];
                    Logger logger = new Logger(clock, recording.Add, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    foreach (Room room in rooms)
                    {
                        Console.WriteLine(delve.Enter(room));
                        clock.Advance(TimeSpan.FromSeconds(40));
                    }

                    Console.WriteLine("Recording:");
                    foreach (string line in recording)
                    {
                        Console.WriteLine(line);
                    }

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            Foe foe = bestiary[room.FoeId];
                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    delve.log.2: none
                    delve.log.1: 3 lines
                    delve.log: 3 lines
                    Oldest line: 09:00:00 [Info] delve.started hero=ayla
                    """,
                MustContain = ["class LogFile", "public List<string> ReadAll()", "file.Write", "maxLines: 3, keep: 2"],
                MustNotContain = ["\"09:", "WriteLine(\"delve.log"],
                Hint = "ReadAll's loop counts down from _keep to 1, adding each old file's lines with AddRange when it exists, then adds the current file's. The recording list isn't needed any more.",
                Solution = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    foreach (Room room in rooms)
                    {
                        Console.WriteLine(delve.Enter(room));
                        clock.Advance(TimeSpan.FromSeconds(40));
                    }

                    string[] names = ["delve.log.2", "delve.log.1", "delve.log"];
                    foreach (string name in names)
                    {
                        string size = File.Exists(name) ? $"{File.ReadAllLines(name).Length} lines" : "none";
                        Console.WriteLine($"{name}: {size}");
                    }

                    Console.WriteLine($"Oldest line: {file.ReadAll()[0]}");

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            Foe foe = bestiary[room.FoeId];
                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the crash",
                Prompt = """
                    Add room R04, the Sealed Crypt, whose foe is F09, which the bestiary doesn't have: a mistake in the game's content. Write `sealed class ContentException(string message) : Exception(message)`. Enter now looks the foe up with TryGetValue, and when it isn't there, throws a ContentException with the message `Room R04 names a foe the bestiary doesn't have: F09.`

                    Wrap the walk in a top-level handler (lesson 4.2.7). It catches any exception, prints `The way ahead is lost in the dark. The delve ends here.` for the player, and logs `delve.failed` at Error, with the exception's class as its `error`. Then print `delve.log:` and the newest file's lines:

                    ```text
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    delve.log:
                    09:02:00 [Info] room.entered room=R04
                    09:02:00 [Error] delve.failed error=ContentException
                    ```
                    """,
                StarterCode = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    foreach (Room room in rooms)
                    {
                        Console.WriteLine(delve.Enter(room));
                        clock.Advance(TimeSpan.FromSeconds(40));
                    }

                    string[] names = ["delve.log.2", "delve.log.1", "delve.log"];
                    foreach (string name in names)
                    {
                        string size = File.Exists(name) ? $"{File.ReadAllLines(name).Length} lines" : "none";
                        Console.WriteLine($"{name}: {size}");
                    }

                    Console.WriteLine($"Oldest line: {file.ReadAll()[0]}");

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            Foe foe = bestiary[room.FoeId];
                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    delve.log:
                    09:02:00 [Info] room.entered room=R04
                    09:02:00 [Error] delve.failed error=ContentException
                    """,
                MustContain = ["class ContentException(string message) : Exception(message)", "throw new ContentException(", "catch (Exception ex)", "logger.Error(\"delve.failed\""],
                MustNotContain = ["\"09:", "(\"error\", \"ContentException\")"],
                Hint = "if (!bestiary.TryGetValue(room.FoeId, out Foe? foe)) throws; after that, foe can't be null. ex.GetType().Name gives the class's name for the error value.",
                Solution = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                        new Room("R04", "the Sealed Crypt", "F09"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                            clock.Advance(TimeSpan.FromSeconds(40));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    Console.WriteLine("delve.log:");
                    foreach (string line in File.ReadAllLines("delve.log"))
                    {
                        Console.WriteLine(line);
                    }

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the summary",
                Prompt = """
                    Now the recorder reads its own files. Add lesson 4.9.4's `static class LogLine`, with `Level(string line)` as well as Event and Value. Write `record Summary(int Rooms, int Foes, int Gold, int Errors);` and `static class FlightReport` with `Summary Summarise(List<string> lines)`, which counts the room.entered lines, the foe.defeated lines and the Error lines, and adds up the foe.defeated lines' gold. Instead of printing delve.log, print the summary of everything ReadAll gives back:

                    ```text
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    Summary { Rooms = 4, Foes = 2, Gold = 13, Errors = 1 }
                    ```

                    Four rooms, although the player saw three: R04's room.entered was logged before its foe was looked up.
                    """,
                StarterCode = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                        new Room("R04", "the Sealed Crypt", "F09"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                            clock.Advance(TimeSpan.FromSeconds(40));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    Console.WriteLine("delve.log:");
                    foreach (string line in File.ReadAllLines("delve.log"))
                    {
                        Console.WriteLine(line);
                    }

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    Summary { Rooms = 4, Foes = 2, Gold = 13, Errors = 1 }
                    """,
                MustContain = ["static class LogLine", "record Summary(int Rooms, int Foes, int Gold, int Errors)", "FlightReport.Summarise(file.ReadAll())"],
                MustNotContain = ["new Summary(4", "Rooms = 4"],
                Hint = "Summarise is one new Summary(...) with four LINQ answers: three Counts and a Where followed by a Sum. A record prints its values for you.",
                Solution = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                        new Room("R04", "the Sealed Crypt", "F09"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                            clock.Advance(TimeSpan.FromSeconds(40));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    Console.WriteLine(FlightReport.Summarise(file.ReadAll()));

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    static class LogLine
                    {
                        public static string Level(string line) => line.Split(' ')[1];

                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    record Summary(int Rooms, int Foes, int Gold, int Errors);

                    static class FlightReport
                    {
                        public static Summary Summarise(List<string> lines) => new Summary(
                            lines.Count(line => LogLine.Event(line) == "room.entered"),
                            lines.Count(line => LogLine.Event(line) == "foe.defeated"),
                            lines.Where(line => LogLine.Event(line) == "foe.defeated").Sum(line => int.Parse(LogLine.Value(line, "gold"))),
                            lines.Count(line => LogLine.Level(line) == "[Error]"));
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: last words",
                Prompt = """
                    A flight recorder's most useful lines are the last ones before something went wrong. Give FlightReport `List<string> LastWords(List<string> lines, int count)`, which gives back the first Error line and the `count` lines before it, or an empty list when there's no Error. Instead of the summary, print `Last words:` and the last words of everything ReadAll gives back, with 2 lines before the error, each indented two spaces:

                    ```text
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    Last words:
                      09:01:20 [Info] foe.defeated foe=F02 gold=9
                      09:02:00 [Info] room.entered room=R04
                      09:02:00 [Error] delve.failed error=ContentException
                    ```

                    These lines came from two different files: ReadAll put them back in order.
                    """,
                StarterCode = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                        new Room("R04", "the Sealed Crypt", "F09"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                            clock.Advance(TimeSpan.FromSeconds(40));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    Console.WriteLine(FlightReport.Summarise(file.ReadAll()));

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    static class LogLine
                    {
                        public static string Level(string line) => line.Split(' ')[1];

                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    record Summary(int Rooms, int Foes, int Gold, int Errors);

                    static class FlightReport
                    {
                        public static Summary Summarise(List<string> lines) => new Summary(
                            lines.Count(line => LogLine.Event(line) == "room.entered"),
                            lines.Count(line => LogLine.Event(line) == "foe.defeated"),
                            lines.Where(line => LogLine.Event(line) == "foe.defeated").Sum(line => int.Parse(LogLine.Value(line, "gold"))),
                            lines.Count(line => LogLine.Level(line) == "[Error]"));
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    Last words:
                      09:01:20 [Info] foe.defeated foe=F02 gold=9
                      09:02:00 [Info] room.entered room=R04
                      09:02:00 [Error] delve.failed error=ContentException
                    """,
                MustContain = ["public static List<string> LastWords(List<string> lines, int count)", ".FindIndex(", "Math.Max(0,"],
                MustNotContain = ["WriteLine(\"  09"],
                Hint = "FindIndex gives the first Error's index, or -1. From Math.Max(0, error - count), Skip and Take (lesson 3.8.8) give the lines up to and including the error.",
                Solution = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                        new Room("R04", "the Sealed Crypt", "F09"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                            clock.Advance(TimeSpan.FromSeconds(40));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    Console.WriteLine("Last words:");
                    foreach (string line in FlightReport.LastWords(file.ReadAll(), 2))
                    {
                        Console.WriteLine($"  {line}");
                    }

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    static class LogLine
                    {
                        public static string Level(string line) => line.Split(' ')[1];

                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    record Summary(int Rooms, int Foes, int Gold, int Errors);

                    static class FlightReport
                    {
                        public static Summary Summarise(List<string> lines) => new Summary(
                            lines.Count(line => LogLine.Event(line) == "room.entered"),
                            lines.Count(line => LogLine.Event(line) == "foe.defeated"),
                            lines.Where(line => LogLine.Event(line) == "foe.defeated").Sum(line => int.Parse(LogLine.Value(line, "gold"))),
                            lines.Count(line => LogLine.Level(line) == "[Error]"));

                        public static List<string> LastWords(List<string> lines, int count)
                        {
                            int error = lines.FindIndex(line => LogLine.Level(line) == "[Error]");
                            if (error == -1)
                            {
                                return [];
                            }

                            int start = Math.Max(0, error - count);
                            return [.. lines.Skip(start).Take(error - start + 1)];
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the bug report",
                Prompt = """
                    A player's bug report needs a summary they can attach. Add `using System.Text.Json;` under the comment. Give FlightReport one private static readonly JsonSerializerOptions, with camelCase names (lesson 4.8.4), and `string ToJson(Summary summary)`. After the delve, write the summary's JSON to report.json, print `report.json: ` and the file's text, then the last words as in step 6:

                    ```text
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    report.json: {"rooms":4,"foes":2,"gold":13,"errors":1}
                    Last words:
                      09:01:20 [Info] foe.defeated foe=F02 gold=9
                      09:02:00 [Info] room.entered room=R04
                      09:02:00 [Error] delve.failed error=ContentException
                    ```
                    """,
                StarterCode = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                        new Room("R04", "the Sealed Crypt", "F09"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                            clock.Advance(TimeSpan.FromSeconds(40));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    Console.WriteLine("Last words:");
                    foreach (string line in FlightReport.LastWords(file.ReadAll(), 2))
                    {
                        Console.WriteLine($"  {line}");
                    }

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    static class LogLine
                    {
                        public static string Level(string line) => line.Split(' ')[1];

                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    record Summary(int Rooms, int Foes, int Gold, int Errors);

                    static class FlightReport
                    {
                        public static Summary Summarise(List<string> lines) => new Summary(
                            lines.Count(line => LogLine.Event(line) == "room.entered"),
                            lines.Count(line => LogLine.Event(line) == "foe.defeated"),
                            lines.Where(line => LogLine.Event(line) == "foe.defeated").Sum(line => int.Parse(LogLine.Value(line, "gold"))),
                            lines.Count(line => LogLine.Level(line) == "[Error]"));

                        public static List<string> LastWords(List<string> lines, int count)
                        {
                            int error = lines.FindIndex(line => LogLine.Level(line) == "[Error]");
                            if (error == -1)
                            {
                                return [];
                            }

                            int start = Math.Max(0, error - count);
                            return [.. lines.Skip(start).Take(error - start + 1)];
                        }
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    You walk through the Barrow Gate.
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    In the Root Cellar you defeat a Grave Hound and find 9 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    report.json: {"rooms":4,"foes":2,"gold":13,"errors":1}
                    Last words:
                      09:01:20 [Info] foe.defeated foe=F02 gold=9
                      09:02:00 [Info] room.entered room=R04
                      09:02:00 [Error] delve.failed error=ContentException
                    """,
                MustContain = ["using System.Text.Json;", "private static readonly JsonSerializerOptions", "JsonNamingPolicy.CamelCase", "File.WriteAllText(\"report.json\""],
                MustNotContain = ["{\"rooms\"", "\\\"rooms\\\""],
                Hint = "The options object is made once, in a field, as lesson 4.8.12's SaveFormat did. ToJson is one line: JsonSerializer.Serialize(summary, Options).",
                Solution = """
                    // The dungeon's flight recorder
                    using System.Text.Json;

                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                        new Room("R04", "the Sealed Crypt", "F09"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                            clock.Advance(TimeSpan.FromSeconds(40));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    string json = FlightReport.ToJson(FlightReport.Summarise(file.ReadAll()));
                    File.WriteAllText("report.json", json);
                    Console.WriteLine($"report.json: {File.ReadAllText("report.json")}");
                    Console.WriteLine("Last words:");
                    foreach (string line in FlightReport.LastWords(file.ReadAll(), 2))
                    {
                        Console.WriteLine($"  {line}");
                    }

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    static class LogLine
                    {
                        public static string Level(string line) => line.Split(' ')[1];

                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    record Summary(int Rooms, int Foes, int Gold, int Errors);

                    static class FlightReport
                    {
                        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        };

                        public static Summary Summarise(List<string> lines) => new Summary(
                            lines.Count(line => LogLine.Event(line) == "room.entered"),
                            lines.Count(line => LogLine.Event(line) == "foe.defeated"),
                            lines.Where(line => LogLine.Event(line) == "foe.defeated").Sum(line => int.Parse(LogLine.Value(line, "gold"))),
                            lines.Count(line => LogLine.Level(line) == "[Error]"));

                        public static List<string> LastWords(List<string> lines, int count)
                        {
                            int error = lines.FindIndex(line => LogLine.Level(line) == "[Error]");
                            if (error == -1)
                            {
                                return [];
                            }

                            int start = Math.Max(0, error - count);
                            return [.. lines.Skip(start).Take(error - start + 1)];
                        }

                        public static string ToJson(Summary summary) => JsonSerializer.Serialize(summary, Options);
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.9.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: tests, each in a fresh folder",
                Prompt = """
                    Add `using Xunit;` under the other using, and `public class RecorderTests : IDisposable`. Its constructor makes the folder `test-recorder`, and a logger at Info that adds to a list, with a clock at 09:00 on 14 March 2026, UTC. Dispose deletes the folder and everything in it. Six tests:

                    - `A_line_holds_the_time_level_event_and_values`: move the clock on 40 seconds, log foe.defeated with foe F01 and gold 4, and check the one line.
                    - `Debug_lines_are_skipped_at_info`: log foe.seen at Debug, and check the list is empty.
                    - `A_foe_the_bestiary_lacks_stops_the_delve`: a Delve with an empty bestiary throws a ContentException when it enters R04, the Sealed Crypt, whose foe is F09.
                    - `A_rotated_log_reads_back_oldest_first`: a LogFile for delve.log in the folder, with 2 lines a file, keeping 2, is written `turn 1` to `turn 5`, and ReadAll gives back all five, in order.
                    - `The_summary_counts_what_the_log_says`: three lines, R01 entered, F01 defeated for 4 gold, and an Error, summarise to `new Summary(1, 1, 4, 1)`.
                    - `Last_words_end_with_the_first_error`: of four lines, a start, R01 entered, an Error and a second start, the last words with 1 line before are R01's line and the Error.

                    ```text
                    Passed: RecorderTests.A_line_holds_the_time_level_event_and_values
                    Passed: RecorderTests.Debug_lines_are_skipped_at_info
                    Passed: RecorderTests.A_foe_the_bestiary_lacks_stops_the_delve
                    Passed: RecorderTests.A_rotated_log_reads_back_oldest_first
                    Passed: RecorderTests.The_summary_counts_what_the_log_says
                    Passed: RecorderTests.Last_words_end_with_the_first_error
                    ```
                    """,
                StarterCode = """
                    // The dungeon's flight recorder
                    using System.Text.Json;

                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                        new Room("R04", "the Sealed Crypt", "F09"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                            clock.Advance(TimeSpan.FromSeconds(40));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    string json = FlightReport.ToJson(FlightReport.Summarise(file.ReadAll()));
                    File.WriteAllText("report.json", json);
                    Console.WriteLine($"report.json: {File.ReadAllText("report.json")}");
                    Console.WriteLine("Last words:");
                    foreach (string line in FlightReport.LastWords(file.ReadAll(), 2))
                    {
                        Console.WriteLine($"  {line}");
                    }

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    static class LogLine
                    {
                        public static string Level(string line) => line.Split(' ')[1];

                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    record Summary(int Rooms, int Foes, int Gold, int Errors);

                    static class FlightReport
                    {
                        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        };

                        public static Summary Summarise(List<string> lines) => new Summary(
                            lines.Count(line => LogLine.Event(line) == "room.entered"),
                            lines.Count(line => LogLine.Event(line) == "foe.defeated"),
                            lines.Where(line => LogLine.Event(line) == "foe.defeated").Sum(line => int.Parse(LogLine.Value(line, "gold"))),
                            lines.Count(line => LogLine.Level(line) == "[Error]"));

                        public static List<string> LastWords(List<string> lines, int count)
                        {
                            int error = lines.FindIndex(line => LogLine.Level(line) == "[Error]");
                            if (error == -1)
                            {
                                return [];
                            }

                            int start = Math.Max(0, error - count);
                            return [.. lines.Skip(start).Take(error - start + 1)];
                        }

                        public static string ToJson(Summary summary) => JsonSerializer.Serialize(summary, Options);
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    Passed: RecorderTests.A_line_holds_the_time_level_event_and_values
                    Passed: RecorderTests.Debug_lines_are_skipped_at_info
                    Passed: RecorderTests.A_foe_the_bestiary_lacks_stops_the_delve
                    Passed: RecorderTests.A_rotated_log_reads_back_oldest_first
                    Passed: RecorderTests.The_summary_counts_what_the_log_says
                    Passed: RecorderTests.Last_words_end_with_the_first_error
                    """,
                MustContain = ["using Xunit;", "public class RecorderTests : IDisposable", "Assert.Throws<ContentException>(", "Directory.Delete("],
                Hint = "Assert.Throws<ContentException>(() => delve.Enter(...)) checks the exception (lesson 4.4.7). Records compare by value, so Assert.Equal can check a whole Summary. The rotation test builds its path with Path.Combine(Folder, \"delve.log\").",
                Solution = """
                    // The dungeon's flight recorder
                    using System.Text.Json;
                    using Xunit;

                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    LogFile file = new LogFile("delve.log", maxLines: 3, keep: 2);
                    Logger logger = new Logger(clock, file.Write, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                        ["F02"] = new Foe("F02", "Grave Hound", 9),
                    });
                    Room[] rooms =
                    [
                        new Room("R01", "the Barrow Gate", null),
                        new Room("R02", "the Bone Hall", "F01"),
                        new Room("R03", "the Root Cellar", "F02"),
                        new Room("R04", "the Sealed Crypt", "F09"),
                    ];

                    logger.Info("delve.started", ("hero", "ayla"));
                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                            clock.Advance(TimeSpan.FromSeconds(40));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    string json = FlightReport.ToJson(FlightReport.Summarise(file.ReadAll()));
                    File.WriteAllText("report.json", json);
                    Console.WriteLine($"report.json: {File.ReadAllText("report.json")}");
                    Console.WriteLine("Last words:");
                    foreach (string line in FlightReport.LastWords(file.ReadAll(), 2))
                    {
                        Console.WriteLine($"  {line}");
                    }

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }

                    static class LogLine
                    {
                        public static string Level(string line) => line.Split(' ')[1];

                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    record Summary(int Rooms, int Foes, int Gold, int Errors);

                    static class FlightReport
                    {
                        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
                        {
                            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                        };

                        public static Summary Summarise(List<string> lines) => new Summary(
                            lines.Count(line => LogLine.Event(line) == "room.entered"),
                            lines.Count(line => LogLine.Event(line) == "foe.defeated"),
                            lines.Where(line => LogLine.Event(line) == "foe.defeated").Sum(line => int.Parse(LogLine.Value(line, "gold"))),
                            lines.Count(line => LogLine.Level(line) == "[Error]"));

                        public static List<string> LastWords(List<string> lines, int count)
                        {
                            int error = lines.FindIndex(line => LogLine.Level(line) == "[Error]");
                            if (error == -1)
                            {
                                return [];
                            }

                            int start = Math.Max(0, error - count);
                            return [.. lines.Skip(start).Take(error - start + 1)];
                        }

                        public static string ToJson(Summary summary) => JsonSerializer.Serialize(summary, Options);
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }

                    public class RecorderTests : IDisposable
                    {
                        private const string Folder = "test-recorder";
                        private readonly FakeClock _clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                        private readonly List<string> _lines = [];
                        private readonly Logger _logger;

                        public RecorderTests()
                        {
                            Directory.CreateDirectory(Folder);
                            _logger = new Logger(_clock, _lines.Add, LogLevel.Info);
                        }

                        [Fact]
                        public void A_line_holds_the_time_level_event_and_values()
                        {
                            _clock.Advance(TimeSpan.FromSeconds(40));

                            _logger.Info("foe.defeated", ("foe", "F01"), ("gold", 4));

                            string[] expected = ["09:00:40 [Info] foe.defeated foe=F01 gold=4"];
                            Assert.Equal(expected, _lines);
                        }

                        [Fact]
                        public void Debug_lines_are_skipped_at_info()
                        {
                            _logger.Debug("foe.seen", ("foe", "F01"));

                            Assert.Empty(_lines);
                        }

                        [Fact]
                        public void A_foe_the_bestiary_lacks_stops_the_delve()
                        {
                            Delve delve = new Delve(_logger, new Dictionary<string, Foe>());

                            Assert.Throws<ContentException>(() => delve.Enter(new Room("R04", "the Sealed Crypt", "F09")));
                        }

                        [Fact]
                        public void A_rotated_log_reads_back_oldest_first()
                        {
                            LogFile file = new LogFile(Path.Combine(Folder, "delve.log"), maxLines: 2, keep: 2);

                            for (int turn = 1; turn <= 5; turn++)
                            {
                                file.Write($"turn {turn}");
                            }

                            string[] expected = ["turn 1", "turn 2", "turn 3", "turn 4", "turn 5"];
                            Assert.Equal(expected, file.ReadAll());
                        }

                        [Fact]
                        public void The_summary_counts_what_the_log_says()
                        {
                            List<string> lines =
                            [
                                "09:00:00 [Info] room.entered room=R01",
                                "09:00:40 [Info] foe.defeated foe=F01 gold=4",
                                "09:01:20 [Error] delve.failed error=ContentException",
                            ];

                            Assert.Equal(new Summary(1, 1, 4, 1), FlightReport.Summarise(lines));
                        }

                        [Fact]
                        public void Last_words_end_with_the_first_error()
                        {
                            List<string> lines =
                            [
                                "09:00:00 [Info] delve.started hero=ayla",
                                "09:00:00 [Info] room.entered room=R01",
                                "09:00:40 [Error] delve.failed error=ContentException",
                                "09:01:00 [Info] delve.started hero=ayla",
                            ];

                            string[] expected = ["09:00:00 [Info] room.entered room=R01", "09:00:40 [Error] delve.failed error=ContentException"];
                            Assert.Equal(expected, FlightReport.LastWords(lines, 1));
                        }

                        public void Dispose()
                        {
                            Directory.Delete(Folder, recursive: true);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.9.7.d1",
                Prompt = """
                    In this early version of the recorder, the delve fails, and the summary says there were no errors: the top-level handler tells the player but never tells the log. Fix the catch block, so the program prints:

                    ```text
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    Summary { Rooms = 2, Foes = 1, Gold = 4, Errors = 1 }
                    ```
                    """,
                BrokenCode = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> recording = [];
                    Logger logger = new Logger(clock, recording.Add, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                    });
                    Room[] rooms = [new Room("R02", "the Bone Hall", "F01"), new Room("R04", "the Sealed Crypt", "F09")];

                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                    }

                    Console.WriteLine(FlightReport.Summarise(recording));

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    static class LogLine
                    {
                        public static string Level(string line) => line.Split(' ')[1];

                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    record Summary(int Rooms, int Foes, int Gold, int Errors);

                    static class FlightReport
                    {
                        public static Summary Summarise(List<string> lines) => new Summary(
                            lines.Count(line => LogLine.Event(line) == "room.entered"),
                            lines.Count(line => LogLine.Event(line) == "foe.defeated"),
                            lines.Where(line => LogLine.Event(line) == "foe.defeated").Sum(line => int.Parse(LogLine.Value(line, "gold"))),
                            lines.Count(line => LogLine.Level(line) == "[Error]"));
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
                ExpectedOutput = """
                    In the Bone Hall you defeat a Barrow Rat and find 4 gold.
                    The way ahead is lost in the dark. The delve ends here.
                    Summary { Rooms = 2, Foes = 1, Gold = 4, Errors = 1 }
                    """,
                Hint = "A catch block that only speaks to the player swallows the details (lesson 4.2.8). Catch the exception as ex, and log delve.failed at Error with its class.",
                Solution = """
                    // The dungeon's flight recorder
                    FakeClock clock = new FakeClock(new DateTimeOffset(2026, 3, 14, 9, 0, 0, TimeSpan.Zero));
                    List<string> recording = [];
                    Logger logger = new Logger(clock, recording.Add, LogLevel.Info);
                    Delve delve = new Delve(logger, new Dictionary<string, Foe>
                    {
                        ["F01"] = new Foe("F01", "Barrow Rat", 4),
                    });
                    Room[] rooms = [new Room("R02", "the Bone Hall", "F01"), new Room("R04", "the Sealed Crypt", "F09")];

                    try
                    {
                        foreach (Room room in rooms)
                        {
                            Console.WriteLine(delve.Enter(room));
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("The way ahead is lost in the dark. The delve ends here.");
                        logger.Error("delve.failed", ("error", ex.GetType().Name));
                    }

                    Console.WriteLine(FlightReport.Summarise(recording));

                    record Foe(string Id, string Name, int Gold);

                    record Room(string Id, string Name, string? FoeId);

                    sealed class Delve(Logger logger, Dictionary<string, Foe> bestiary)
                    {
                        public string Enter(Room room)
                        {
                            logger.Info("room.entered", ("room", room.Id));
                            if (room.FoeId is null)
                            {
                                return $"You walk through {room.Name}.";
                            }

                            if (!bestiary.TryGetValue(room.FoeId, out Foe? foe))
                            {
                                throw new ContentException($"Room {room.Id} names a foe the bestiary doesn't have: {room.FoeId}.");
                            }

                            logger.Debug("foe.seen", ("foe", foe.Id));
                            logger.Info("foe.defeated", ("foe", foe.Id), ("gold", foe.Gold));
                            return $"In {room.Name} you defeat a {foe.Name} and find {foe.Gold} gold.";
                        }
                    }

                    sealed class ContentException(string message) : Exception(message)
                    {
                    }

                    static class LogLine
                    {
                        public static string Level(string line) => line.Split(' ')[1];

                        public static string Event(string line) => line.Split(' ')[2];

                        public static string Value(string line, string key)
                        {
                            string start = key + "=";
                            foreach (string part in line.Split(' '))
                            {
                                if (part.StartsWith(start, StringComparison.Ordinal))
                                {
                                    return part.Substring(start.Length);
                                }
                            }

                            throw new FormatException($"No {key} in: {line}");
                        }
                    }

                    record Summary(int Rooms, int Foes, int Gold, int Errors);

                    static class FlightReport
                    {
                        public static Summary Summarise(List<string> lines) => new Summary(
                            lines.Count(line => LogLine.Event(line) == "room.entered"),
                            lines.Count(line => LogLine.Event(line) == "foe.defeated"),
                            lines.Where(line => LogLine.Event(line) == "foe.defeated").Sum(line => int.Parse(LogLine.Value(line, "gold"))),
                            lines.Count(line => LogLine.Level(line) == "[Error]"));
                    }

                    enum LogLevel { Debug, Info, Warning, Error }

                    sealed class Logger(TimeProvider clock, Action<string> write, LogLevel minimum)
                    {
                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < minimum)
                            {
                                return;
                            }

                            List<string> parts = [$"{clock.GetUtcNow():HH:mm:ss}", $"[{level}]", name];
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            write(string.Join(" ", parts));
                        }
                    }

                    sealed class FakeClock(DateTimeOffset start) : TimeProvider
                    {
                        private DateTimeOffset _now = start;

                        public override DateTimeOffset GetUtcNow() => _now;

                        public void Advance(TimeSpan time) => _now += time;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.9.7.d2",
                Prompt = """
                    ReadAll should give back every line oldest first, but the turns come back jumbled: `turn 3, turn 4, turn 1, turn 2, turn 5`. Fix the order ReadAll reads the old files in, so the program prints:

                    ```text
                    turn 1, turn 2, turn 3, turn 4, turn 5
                    ```
                    """,
                BrokenCode = """
                    // The dungeon's flight recorder
                    LogFile file = new LogFile("delve.log", maxLines: 2, keep: 2);
                    for (int turn = 1; turn <= 5; turn++)
                    {
                        file.Write($"turn {turn}");
                    }

                    Console.WriteLine(string.Join(", ", file.ReadAll()));

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = 1; number <= _keep; number++)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }
                    """,
                ExpectedOutput = "turn 1, turn 2, turn 3, turn 4, turn 5",
                Hint = "Which old file holds the oldest lines, delve.log.1 or delve.log.2? Read that one first.",
                Solution = """
                    // The dungeon's flight recorder
                    LogFile file = new LogFile("delve.log", maxLines: 2, keep: 2);
                    for (int turn = 1; turn <= 5; turn++)
                    {
                        file.Write($"turn {turn}");
                    }

                    Console.WriteLine(string.Join(", ", file.ReadAll()));

                    sealed class LogFile
                    {
                        private readonly string _path;
                        private readonly int _maxLines;
                        private readonly int _keep;
                        private int _lines;

                        public LogFile(string path, int maxLines, int keep)
                        {
                            _path = path;
                            _maxLines = maxLines;
                            _keep = keep;
                            _lines = File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }

                        public void Write(string line)
                        {
                            if (_lines >= _maxLines)
                            {
                                Rotate();
                            }

                            File.AppendAllText(_path, line + Environment.NewLine);
                            _lines++;
                        }

                        public List<string> ReadAll()
                        {
                            List<string> lines = [];
                            for (int number = _keep; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    lines.AddRange(File.ReadAllLines(OldPath(number)));
                                }
                            }

                            if (File.Exists(_path))
                            {
                                lines.AddRange(File.ReadAllLines(_path));
                            }

                            return lines;
                        }

                        private void Rotate()
                        {
                            File.Delete(OldPath(_keep));
                            for (int number = _keep - 1; number >= 1; number--)
                            {
                                if (File.Exists(OldPath(number)))
                                {
                                    File.Move(OldPath(number), OldPath(number + 1));
                                }
                            }

                            File.Move(_path, OldPath(1));
                            _lines = 0;
                        }

                        private string OldPath(int number) => $"{_path}.{number}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does Delve never mention files?",
                null,
                ["It's handed a logger, and LogFile does the keeping, so each can change and be tested on its own", "Delve isn't allowed to use File", "Files are too slow for a delve", "The logger stores the lines inside Delve"],
                0,
                "One job each: Delve plays and logs, the Logger formats, LogFile keeps. Delve's tests can hand it a list, and LogFile's tests need no delve."),
            new QuizQuestion(
                "Why does ReadAll read delve.log.2 first?",
                null,
                ["It holds the oldest lines kept, so reading it first puts the whole run back in order", "Because 2 comes before 1 in the alphabet", "delve.log can't be read until the others are", "So the newest lines come first"],
                0,
                "Each rotation moves older lines up one number. Oldest file first, then down to delve.log, gives the lines in the order they were written."),
            new QuizQuestion(
                "The delve meets a foe the bestiary doesn't have. What do the player and the log each get?",
                null,
                ["The player gets a calm line in the game's voice; the log gets delve.failed at Error, with the exception's class", "Both get the exception's message", "The player gets the stack trace; the log gets nothing", "Neither: the handler swallows it"],
                0,
                "Two readers, two messages (lesson 4.2.8). The lines just before the Error show which room it was."),
            new QuizQuestion(
                "Why do the LogFile tests use a folder of their own, deleted after every test?",
                null,
                ["Files outlive a test, so lines left by one test would change what the next one sees", "LogFile can only write inside folders", "xUnit deletes the working directory between tests", "So the tests run faster"],
                0,
                "A new test object isn't a new disk. Teardown (lesson 4.6.7) gives every test a clean start."),
            new QuizQuestion(
                "The summary counts 4 rooms, but the player read about only 3. Why?",
                null,
                ["R04's room.entered was logged before its foe was looked up and the exception was thrown", "The summary counts the delve.started line as a room", "Rotation copied a line twice", "The fake clock logged a room by itself"],
                0,
                "Enter logs the room first. The log records that R04 was entered, which is exactly why the last words can show where the delve failed."),
        ],
        RecapCards =
        [
            new RecapCard("4.9.7.c1", "What are the flight recorder's parts?", "The Logger formats lines, LogFile keeps and rotates them, Delve plays and logs as it goes, and FlightReport reads the log back."),
            new RecapCard("4.9.7.c2", "How does the recorder show what led up to a failure?", "LastWords finds the first Error with FindIndex, and gives it back with the lines just before it."),
            new RecapCard("4.9.7.c3", "What does the top-level handler do when the delve fails?", "It catches the exception at the edge, gives the player a calm line, and logs delve.failed at Error with the exception's class."),
            new RecapCard("4.9.7.c4", "Why build the writing side before the reading side?", "You can't read a log that doesn't exist yet: run the writer until the lines look right by eye, then write the reader."),
        ],
    };
}
