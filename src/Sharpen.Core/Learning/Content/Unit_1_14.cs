namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.14, Enums and tuples: named sets of values, and small groups of values without a type of their own.</summary>
internal static class Unit_1_14
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        Enums(),
        ConvertingAndParsingEnums(),
    ];

    private static LessonContent Enums() => new()
    {
        LessonId = "1.14.1",
        Concept = """
            An **enum**, short for enumeration, is a type with a fixed set of named values. You've already used several: `DayOfWeek`, `StringComparison`, `StringSplitOptions` and `MidpointRounding`. Now you'll make your own:

            ```
            enum Rarity
            {
                Common,
                Uncommon,
                Rare,
                Epic,
                Legendary,
            }
            ```

            Think of the coloured gems a loot table stamps on each item. There are exactly five, and everyone in the game agrees what they mean. Using strings for rarity is like letting every shopkeeper write the label by hand: "rare", "Rare", "rair". An enum is the stamp set: you can only stamp what's in the box.

            **Why not a string or a number?** `string rarity = "Rair";` compiles, and the bug waits until a player finds the item. `int rarity = 2;` is worse, because nobody can tell what 2 means. `Rarity.Rair` doesn't compile at all, the editor lists the members as you type, and a switch can tell you when you've missed one.

            **Declaring.** `enum`, a name, and the members in braces, separated by commas; a comma after the last member is allowed. The name and members are PascalCase, and the name is singular: `Rarity`, not `Rarities`. In a program with top-level statements, enums go at the bottom of the file, after the statements, like the static class in unit 1.9.

            **Using:**

            - A variable of the type: `Rarity drop = Rarity.Rare;`. Members are always written with the type's name in front.
            - Compare with `==` and `!=`. `<` and `>` compare in the order the members are declared, so `drop >= Rarity.Rare` means "rare or better".
            - Print it, and you get the member's name: `{drop}` is `Rare`.
            - Switch on it, with a switch statement (lesson 1.7.5) or a switch expression (lesson 1.7.6): `Rarity.Epic => 2.4`.
            - Arrays work as usual: `Rarity[] bag = [Rarity.Common, Rarity.Rare];`.

            **Numbers underneath.** Every member is a number in disguise. The first is 0 and each one after is one more, so `(int)Rarity.Rare` is 2. You can choose the numbers yourself, `Common = 1, Uncommon = 2`, which matters once they're saved anywhere. Lesson 1.14.2 converts in both directions.

            **The default is 0.** A new enum array, or any enum that hasn't been given a value, holds 0: the first member, unless you've numbered them yourself. So put a sensible default first, often `None` or `Unknown`.

            **Common errors:**

            - **CS8803**: Top-level statements must precede namespace and type declarations. The enum was written above the statements; move it to the bottom.
            - **CS0117**: 'Rarity' does not contain a definition for 'Legendery'. A typo, caught before the program runs.
            - **CS0103**: The name 'Rare' does not exist in the current context. Write `Rarity.Rare`.
            - **CS0266**: Cannot implicitly convert type 'int' to 'Rarity'. An explicit conversion exists (are you missing a cast?), from `Rarity drop = 2;`. Use the member's name, or the cast of lesson 1.14.2.
            - Warning **CS8509** from a switch expression that misses a member.
            """,
        UnderTheHood = """
            **A named int.** An enum is a value type whose values are stored as a whole number, an `int` unless you choose another: `enum Rarity : byte` stores each value in a single byte. A Rarity variable takes exactly the space of its number, and comparing two of them compares the numbers, which is why `<` follows the order of declaration.

            **Members are constants.** Each member is compiled as a constant (unit 2.5 shows the details). Wherever you write `Rarity.Epic`, the compiled program simply holds the number 3. That's fast, and it means `case Rarity.Epic:` is allowed, because case labels must be constants (lesson 1.7.5).

            **Printing looks the name up.** `ToString()` finds the member with the same number in the enum's description, which the compiler stores in the program, and returns its name. If no member has that number, it prints the number itself, as lesson 1.14.2 shows.

            **Any number fits.** An enum variable can hold any number its storage allows, not just the named ones. That's why a switch expression that names every member, but has no `_` arm, still gets a warning, **CS8524**: an unnamed value such as `(Rarity)9` would match no arm and throw a SwitchExpressionException. A `_` arm handles it.

            **Why the order matters once saved.** If a save file holds numbers, adding a member in the middle renumbers every member after it, and old saves change meaning. Give members explicit numbers once they're stored anywhere, or save names instead (lesson 1.14.2).

            **Only values, no code.** In C#, an enum holds named values and nothing else: no methods or fields of its own. When a choice needs behaviour attached, units 2.7 and 2.16 show types that carry it, and extension methods (unit 2.12) can add helpers to an enum from outside.

            **The built-in ones.** `DayOfWeek`, `DateTimeKind`, `StringComparison` and `MidpointRounding` are ordinary enums declared in .NET exactly the way you declare yours: `DayOfWeek.Sunday` is 0 and `DayOfWeek.Saturday` is 6.
            """,
        Examples =
        [
            new WorkedExample(
                "Your first enum",
                """
                Rarity drop = Rarity.Rare;

                Console.WriteLine($"You found a {drop} item.");
                Console.WriteLine(drop == Rarity.Rare);
                Console.WriteLine(drop >= Rarity.Uncommon);
                Console.WriteLine((int)drop);

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }
                """,
                """
                The enum is declared at the bottom, and used above it.

                - Printing gives the member's name: `You found a Rare item.`
                - `==` compares members: `True`.
                - Rare comes after Uncommon, so `>=` says `True`.
                - Underneath, Rare is the third member, numbered from 0: `2`.

                Change `Rarity.Rare` to `Rarity.Rair`. The program won't compile, and CS0117 points straight at the typo.
                """),
            new WorkedExample(
                "Switching on an enum",
                """
                Rarity[] drops = [Rarity.Common, Rarity.Rare, Rarity.Epic];
                int level = 15;
                double weaponWeight = 1.6;

                foreach (Rarity rarity in drops)
                {
                    double budget = level * Multiplier(rarity) * weaponWeight;
                    Console.WriteLine($"Level {level} {rarity} weapon: {budget:F0} stat points");
                }

                double Multiplier(Rarity rarity) => rarity switch
                {
                    Rarity.Common => 1.0,
                    Rarity.Uncommon => 1.35,
                    Rarity.Rare => 1.8,
                    Rarity.Epic => 2.4,
                    Rarity.Legendary => 3.2,
                    _ => 1.0,
                };

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }
                """,
                """
                Emberfall's item budget is the level times the rarity's multiplier times the slot's weight, and a weapon's weight is 1.6.

                - `Level 15 Common weapon: 24 stat points`.
                - `Level 15 Rare weapon: 43 stat points`: 15 × 1.8 × 1.6 is 43.2.
                - `Level 15 Epic weapon: 58 stat points`: 57.6, rounded by `F0`.

                Each arm names a member, so a misspelt one won't compile. The `_` arm catches numbers with no name. Delete both the `_` arm and the `Rarity.Legendary` arm, and the compiler warns with CS8509: a member has no arm.
                """),
            new WorkedExample(
                "The first member is the default",
                """
                Weather[] forecast = new Weather[3];
                forecast[1] = Weather.Rain;

                foreach (Weather day in forecast)
                {
                    Console.WriteLine(day);
                }

                enum Weather
                {
                    Clear,
                    Rain,
                    Fog,
                    Storm,
                }
                """,
                """
                A new array is filled with zeros (lesson 1.11.1), and for an enum, zero is the first member.

                - `Clear`, because nothing was put in the first slot.
                - `Rain`, set by the program.
                - `Clear` again.

                Clear is a sensible default for weather, so this is fine. If it weren't, you'd put a member such as `Unknown` first.
                """),
            new WorkedExample(
                "The enemy's intent",
                """
                Intent[] pattern = [Intent.Attack, Intent.WindUp, Intent.Attack, Intent.Flee];

                for (int round = 0; round < pattern.Length; round++)
                {
                    switch (pattern[round])
                    {
                        case Intent.Attack:
                            Console.WriteLine($"Round {round + 1}: the wolf lunges.");
                            break;
                        case Intent.WindUp:
                            Console.WriteLine($"Round {round + 1}: the wolf crouches low. Interrupt it!");
                            break;
                        case Intent.Defend:
                            Console.WriteLine($"Round {round + 1}: the wolf circles warily.");
                            break;
                        case Intent.Flee:
                            Console.WriteLine($"Round {round + 1}: the wolf bolts for the trees.");
                            break;
                    }
                }

                enum Intent
                {
                    Attack,
                    Defend,
                    WindUp,
                    Flee,
                }
                """,
                """
                Emberfall's combat round shows the enemy's intent in plain words before the player chooses. An enum names the intents, and a switch statement turns each into prose.

                - `Round 1: the wolf lunges.`
                - `Round 2: the wolf crouches low. Interrupt it!`
                - `Round 3: the wolf lunges.`
                - `Round 4: the wolf bolts for the trees.`

                The pattern is data now: give the wolf `Intent.Defend` in round 3 and its behaviour changes without touching the switch.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Season now = Season.Autumn;
                Console.WriteLine((int)now);

                enum Season
                {
                    Spring,
                    Summer,
                    Autumn,
                    Winter,
                }
                """,
                "What does this print?",
                ["2", "3", "Autumn", "1"],
                0,
                "Members are numbered from 0, so Spring is 0, Summer 1 and Autumn 2. The cast to int shows the number, not the name."),
            new PredictQuestion(
                """
                Season[] year = new Season[2];
                Console.WriteLine(year[1]);

                enum Season
                {
                    Spring,
                    Summer,
                    Autumn,
                    Winter,
                }
                """,
                "What does this print?",
                ["Spring", "0", "Nothing: the array is empty", "Summer"],
                0,
                "A new array holds zeros, and 0 is the first member, Spring. Printing an enum prints the name."),
            new PredictQuestion(
                """
                Rarity drop = Rarity.Epic;
                Console.WriteLine(drop > Rarity.Rare);

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }
                """,
                "What does this print?",
                ["True", "False", "Nothing: enums can't be compared with >", "Epic"],
                0,
                "Comparisons follow the order of declaration. Epic comes after Rare."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first enum",
                Prompt = "Declare `enum Element` at the bottom with the members `Fire`, `Frost`, `Storm` and `Earth`. Then make a variable holding `Element.Frost` and print it, so the program prints `The staff hums with Frost.`",
                StarterCode = """
                    // Make a variable holding Element.Frost, then print it.

                    // Declare the Element enum here.
                    """,
                ExpectedOutput = "The staff hums with Frost.",
                MustContain = ["enum Element", "Element.Frost"],
                MustNotContain = ["with Frost"],
                Hint = "enum Element { Fire, Frost, Storm, Earth } goes after the statements. Printing an enum value prints its name.",
                Solution = """
                    Element element = Element.Frost;
                    Console.WriteLine($"The staff hums with {element}.");

                    enum Element
                    {
                        Fire,
                        Frost,
                        Storm,
                        Earth,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Rare or better",
                Prompt = "Print the drop's number with a cast to `int`, then whether it's rare or better, comparing it with `Rarity.Rare`. The program should print `Epic is number 3` and `Rare or better: True`.",
                StarterCode = """
                    Rarity drop = Rarity.Epic;

                    // Print its number, then whether it's rare or better.

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Epic is number 3\nRare or better: True",
                MustContain = ["(int)drop", "drop >= Rarity.Rare"],
                MustNotContain = ["number 3", "True"],
                Hint = "{(int)drop} is the number. drop >= Rarity.Rare is a bool, so it prints True or False.",
                Solution = """
                    Rarity drop = Rarity.Epic;

                    Console.WriteLine($"{drop} is number {(int)drop}");
                    Console.WriteLine($"Rare or better: {drop >= Rarity.Rare}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e3",
                Tier = ExerciseTier.Core,
                Title = "What the bolt does",
                Prompt = """
                    Write `string Verb(Element element)` as a switch expression: Fire `burns`, Frost `chills`, Storm `shocks` and Earth `crushes`, with a `_` arm that `hits`. The program should print:

                    ```
                    The bolt burns.
                    The bolt chills.
                    The bolt shocks.
                    The bolt crushes.
                    ```
                    """,
                StarterCode = """
                    Element[] bolts = [Element.Fire, Element.Frost, Element.Storm, Element.Earth];

                    foreach (Element bolt in bolts)
                    {
                        Console.WriteLine($"The bolt {Verb(bolt)}.");
                    }

                    // Write Verb here.

                    enum Element
                    {
                        Fire,
                        Frost,
                        Storm,
                        Earth,
                    }
                    """,
                ExpectedOutput = "The bolt burns.\nThe bolt chills.\nThe bolt shocks.\nThe bolt crushes.",
                MustContain = ["string Verb(Element element)", "Element.Fire =>", "_ =>"],
                Hint = "string Verb(Element element) => element switch { Element.Fire => \"burns\", ... _ => \"hits\" }; Methods go after the statements and before the enum.",
                Solution = """
                    Element[] bolts = [Element.Fire, Element.Frost, Element.Storm, Element.Earth];

                    foreach (Element bolt in bolts)
                    {
                        Console.WriteLine($"The bolt {Verb(bolt)}.");
                    }

                    string Verb(Element element) => element switch
                    {
                        Element.Fire => "burns",
                        Element.Frost => "chills",
                        Element.Storm => "shocks",
                        Element.Earth => "crushes",
                        _ => "hits",
                    };

                    enum Element
                    {
                        Fire,
                        Frost,
                        Storm,
                        Earth,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e4",
                Tier = ExerciseTier.Core,
                Title = "No more typo strings",
                Prompt = "The quest's status is a string, and `\"Complete\"` never equals `\"Completed\"`, so this prints `Keep going.` Replace the strings with `enum QuestStatus` (members `NotStarted`, `Active` and `Completed`), so the program prints `Claim your reward!`",
                StarterCode = """
                    string status = "Complete";

                    if (status == "Completed")
                    {
                        Console.WriteLine("Claim your reward!");
                    }
                    else
                    {
                        Console.WriteLine("Keep going.");
                    }
                    """,
                ExpectedOutput = "Claim your reward!",
                MustContain = ["enum QuestStatus", "QuestStatus status = QuestStatus.Completed", "status == QuestStatus.Completed"],
                MustNotContain = ["\"Complete"],
                Hint = "Declare the enum at the bottom. The variable becomes QuestStatus status = QuestStatus.Completed; and the if compares with QuestStatus.Completed. A typo in either is now a compile error.",
                Solution = """
                    QuestStatus status = QuestStatus.Completed;

                    if (status == QuestStatus.Completed)
                    {
                        Console.WriteLine("Claim your reward!");
                    }
                    else
                    {
                        Console.WriteLine("Keep going.");
                    }

                    enum QuestStatus
                    {
                        NotStarted,
                        Active,
                        Completed,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A chest piece of every rarity",
                Prompt = """
                    Write `double Multiplier(Rarity rarity)` as a switch expression with Emberfall's multipliers: Common 1.0, Uncommon 1.35, Rare 1.8, Epic 2.4 and Legendary 3.2, and `_` giving 1.0. A chest piece's slot weight is 1.2. For each rarity in `all`, print the budget of a level 10 chest piece, level × multiplier × weight, with the format `F1`. The program should print:

                    ```
                    Common chest: 12.0
                    Uncommon chest: 16.2
                    Rare chest: 21.6
                    Epic chest: 28.8
                    Legendary chest: 38.4
                    ```
                    """,
                StarterCode = """
                    Rarity[] all = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic, Rarity.Legendary];
                    int level = 10;
                    double chestWeight = 1.2;

                    // Print each rarity's chest budget.

                    // Write Multiplier here.

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Common chest: 12.0\nUncommon chest: 16.2\nRare chest: 21.6\nEpic chest: 28.8\nLegendary chest: 38.4",
                MustContain = ["double Multiplier(Rarity rarity)", "Rarity.Legendary => 3.2", ":F1}"],
                MustNotContain = ["16.2", "21.6", "38.4"],
                Hint = "In a foreach over all, work out level * Multiplier(rarity) * chestWeight and print it with {budget:F1}.",
                Solution = """
                    Rarity[] all = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic, Rarity.Legendary];
                    int level = 10;
                    double chestWeight = 1.2;

                    foreach (Rarity rarity in all)
                    {
                        double budget = level * Multiplier(rarity) * chestWeight;
                        Console.WriteLine($"{rarity} chest: {budget:F1}");
                    }

                    double Multiplier(Rarity rarity) => rarity switch
                    {
                        Rarity.Common => 1.0,
                        Rarity.Uncommon => 1.35,
                        Rarity.Rare => 1.8,
                        Rarity.Epic => 2.4,
                        Rarity.Legendary => 3.2,
                        _ => 1.0,
                    };

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Market days",
                Prompt = """
                    `DayOfWeek` is an enum built into .NET. Write `string Stall(DayOfWeek day)` as a switch expression: Saturday and Sunday are `market day`, Monday is `closed`, and every other day is `open`. Print four days from `first` with the format `ddd d MMM`. The program should print:

                    ```
                    Fri 4 Dec: open
                    Sat 5 Dec: market day
                    Sun 6 Dec: market day
                    Mon 7 Dec: closed
                    ```
                    """,
                StarterCode = """
                    DateOnly first = new DateOnly(2026, 12, 4);

                    // Print four days, each with the stall's state.

                    // Write Stall here.
                    """,
                ExpectedOutput = "Fri 4 Dec: open\nSat 5 Dec: market day\nSun 6 Dec: market day\nMon 7 Dec: closed",
                MustContain = ["string Stall(DayOfWeek day)", "DayOfWeek.Saturday", "DayOfWeek.Monday =>"],
                MustNotContain = ["Sat 5", "Mon 7"],
                Hint = "Loop i from 0 to 3 with DateOnly day = first.AddDays(i), and pass day.DayOfWeek to Stall. An arm can match two members with or: DayOfWeek.Saturday or DayOfWeek.Sunday => \"market day\".",
                Solution = """
                    DateOnly first = new DateOnly(2026, 12, 4);

                    for (int i = 0; i < 4; i++)
                    {
                        DateOnly day = first.AddDays(i);
                        Console.WriteLine($"{day:ddd d MMM}: {Stall(day.DayOfWeek)}");
                    }

                    string Stall(DayOfWeek day) => day switch
                    {
                        DayOfWeek.Saturday or DayOfWeek.Sunday => "market day",
                        DayOfWeek.Monday => "closed",
                        _ => "open",
                    };
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Empty rune slots",
                Prompt = "A staff has three rune slots, and only the first has a rune. The empty slots print as `Fire`, because a new array holds the first member. Add a member `None` at the start of the enum, so the program prints `Fire`, `None` and `None`. Don't assign `None` to the slots yourself.",
                StarterCode = """
                    Rune[] slots = new Rune[3];
                    slots[0] = Rune.Fire;

                    foreach (Rune rune in slots)
                    {
                        Console.WriteLine(rune);
                    }

                    enum Rune
                    {
                        Fire,
                        Frost,
                        Storm,
                    }
                    """,
                ExpectedOutput = "Fire\nNone\nNone",
                MustContain = ["None,"],
                MustNotContain = ["= Rune.None", "slots[1]", "slots[2]"],
                Hint = "Members are numbered in order from 0, and an empty slot holds 0. Make None the member numbered 0.",
                Solution = """
                    Rune[] slots = new Rune[3];
                    slots[0] = Rune.Fire;

                    foreach (Rune rune in slots)
                    {
                        Console.WriteLine(rune);
                    }

                    enum Rune
                    {
                        None,
                        Fire,
                        Frost,
                        Storm,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The wolf's tells",
                Prompt = """
                    In Emberfall, every enemy has a tell in the same words each time, so players learn its pattern. Declare `enum Intent` with `Bite`, `Howl` and `Lunge`. Write `string Tell(Intent intent)`: Bite `bares its teeth.`, Howl `throws back its head.` and Lunge `crouches, ready to spring.` Write `int Damage(Intent intent)`: a bite costs 7 health, a howl 0 and a lunge 24. Give both a `_` arm (`watches you.` and 0). Print the state line each round, then take the damage. The program should print:

                    ```
                    Round 1 | Health 90/90 | The wolf bares its teeth.
                    Round 2 | Health 83/90 | The wolf throws back its head.
                    Round 3 | Health 83/90 | The wolf crouches, ready to spring.
                    Round 4 | Health 59/90 | The wolf bares its teeth.
                    After the fight: 52/90
                    ```
                    """,
                StarterCode = """
                    Intent[] pattern = [Intent.Bite, Intent.Howl, Intent.Lunge, Intent.Bite];
                    int maxHealth = 90;
                    int health = maxHealth;

                    // For each round, print the state line, then take the damage. Then print the health left.

                    // Write Tell and Damage here, then declare the Intent enum.
                    """,
                ExpectedOutput = "Round 1 | Health 90/90 | The wolf bares its teeth.\nRound 2 | Health 83/90 | The wolf throws back its head.\nRound 3 | Health 83/90 | The wolf crouches, ready to spring.\nRound 4 | Health 59/90 | The wolf bares its teeth.\nAfter the fight: 52/90",
                MustContain = ["enum Intent", "string Tell(Intent intent)", "int Damage(Intent intent)", "Intent.Lunge =>"],
                MustNotContain = ["83", "59", "52"],
                Hint = "A for loop over pattern gives the round number as i + 1. Print the line with Tell(pattern[i]) first, then health -= Damage(pattern[i]). Both methods are switch expressions with an arm per member and a _ arm.",
                Solution = """
                    Intent[] pattern = [Intent.Bite, Intent.Howl, Intent.Lunge, Intent.Bite];
                    int maxHealth = 90;
                    int health = maxHealth;

                    for (int i = 0; i < pattern.Length; i++)
                    {
                        Console.WriteLine($"Round {i + 1} | Health {health}/{maxHealth} | The wolf {Tell(pattern[i])}");
                        health -= Damage(pattern[i]);
                    }
                    Console.WriteLine($"After the fight: {health}/{maxHealth}");

                    string Tell(Intent intent) => intent switch
                    {
                        Intent.Bite => "bares its teeth.",
                        Intent.Howl => "throws back its head.",
                        Intent.Lunge => "crouches, ready to spring.",
                        _ => "watches you.",
                    };

                    int Damage(Intent intent) => intent switch
                    {
                        Intent.Bite => 7,
                        Intent.Howl => 0,
                        Intent.Lunge => 24,
                        _ => 0,
                    };

                    enum Intent
                    {
                        Bite,
                        Howl,
                        Lunge,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.1.d1",
                Prompt = "Should print `The ogre is Angry.` The compiler says **CS8803**: Top-level statements must precede namespace and type declarations.",
                BrokenCode = """
                    enum Mood
                    {
                        Calm,
                        Angry,
                    }

                    Mood ogre = Mood.Angry;
                    Console.WriteLine($"The ogre is {ogre}.");
                    """,
                ExpectedOutput = "The ogre is Angry.",
                Hint = "With top-level statements, the statements come first and types such as enums come after them.",
                Solution = """
                    Mood ogre = Mood.Angry;
                    Console.WriteLine($"The ogre is {ogre}.");

                    enum Mood
                    {
                        Calm,
                        Angry,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.1.d2",
                Prompt = "Should print `A Legendary blade!` The compiler says **CS0117**: 'Rarity' does not contain a definition for 'Legendery'.",
                BrokenCode = """
                    Rarity drop = Rarity.Legendery;
                    Console.WriteLine($"A {drop} blade!");

                    enum Rarity
                    {
                        Common,
                        Rare,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "A Legendary blade!",
                Hint = "Compare the member's spelling with the enum's, letter by letter.",
                Solution = """
                    Rarity drop = Rarity.Legendary;
                    Console.WriteLine($"A {drop} blade!");

                    enum Rarity
                    {
                        Common,
                        Rare,
                        Legendary,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.1.d3",
                Prompt = "Should print `Element: Frost`. The compiler says **CS0103**: The name 'Frost' does not exist in the current context.",
                BrokenCode = """
                    Element element = Frost;
                    Console.WriteLine($"Element: {element}");

                    enum Element
                    {
                        Fire,
                        Frost,
                    }
                    """,
                ExpectedOutput = "Element: Frost",
                Hint = "A member is always written with its enum's name in front.",
                Solution = """
                    Element element = Element.Frost;
                    Console.WriteLine($"Element: {element}");

                    enum Element
                    {
                        Fire,
                        Frost,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.1.d4",
                Prompt = "Should print `You found a Rare item.` The compiler says **CS0266**: Cannot implicitly convert type 'int' to 'Rarity'. An explicit conversion exists (are you missing a cast?)",
                BrokenCode = """
                    Rarity drop = 2;
                    Console.WriteLine($"You found a {drop} item.");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }
                    """,
                ExpectedOutput = "You found a Rare item.",
                Hint = "Say which member you mean by name, so nobody has to know that Rare is number 2.",
                Solution = """
                    Rarity drop = Rarity.Rare;
                    Console.WriteLine($"You found a {drop} item.");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `Console.WriteLine(Rarity.Epic)` print?",
                null,
                ["Epic", "3", "Rarity.Epic", "Rarity"],
                0,
                "An enum value prints as its member's name. Cast it to int to see the number."),
            new QuizQuestion(
                "Unless you choose otherwise, what number is an enum's first member?",
                null,
                ["0", "1", "-1", "It has no number"],
                0,
                "Members count up from 0, one each. You can set the numbers yourself, as in Common = 1."),
            new QuizQuestion(
                "Where does an enum go in a program with top-level statements?",
                null,
                ["After the statements, at the bottom of the file", "Before the statements", "Inside a method", "In its own program"],
                0,
                "Types come after top-level statements. Above them, it's CS8803."),
            new QuizQuestion(
                "Why use an enum for an item's rarity rather than a string?",
                null,
                ["A typo becomes a compile error, and the editor lists the choices", "Strings can't be compared", "Enums print faster", "Strings can't go in arrays"],
                0,
                "\"Rair\" compiles as a string and fails quietly later. Rarity.Rair never compiles."),
            new QuizQuestion(
                "What does `new Weather[3]` hold, if Clear is Weather's first member?",
                null,
                ["Clear, Clear and Clear", "Three nulls", "Nothing: it's empty", "0, 1 and 2"],
                0,
                "A new array holds zeros, and zero is the first member. Put a sensible default first."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.1.c1", "What is an enum?", "A type with a fixed set of named values, such as enum Rarity { Common, Uncommon, Rare }. Write its members as Rarity.Rare."),
            new RecapCard("1.14.1.c2", "What number does each enum member have?", "The first is 0 and each after is one more, unless you set them, as in Common = 1. (int)Rarity.Rare shows the number."),
            new RecapCard("1.14.1.c3", "Why put None first in an enum?", "The default is 0, the first member, so unset variables and new array slots get it. None makes an unset value obvious."),
            new RecapCard("1.14.1.c4", "Where do enums go with top-level statements?", "After the statements, at the bottom of the file. Above them, the compiler reports CS8803."),
        ],
    };

    private static LessonContent ConvertingAndParsingEnums() => new()
    {
        LessonId = "1.14.2",
        Concept = """
            An enum is a name on the outside and a number on the inside. Games cross between the two all the time: a save file stores `Epic`, a data file stores `3`, a menu needs every member listed, and a player types `frost`. This lesson moves between all three forms: the enum value, its number, and its text.

            Think of a book in a library. It has a title, a shelf number, and the book itself. Ask for the title or the shelf number and the librarian brings you the same book. But a shelf number that doesn't exist brings back an empty hand, and a misspelt title brings back nothing at all. Both need checking.

            **Enum and number:**

            - `(int)Rarity.Epic` is 3.
            - `(Rarity)3` is `Rarity.Epic`.
            - The cast never checks. `(Rarity)42` is a Rarity with no name, and it prints as `42`.
            - `Enum.IsDefined(value)` says whether a member has that number: `Enum.IsDefined((Rarity)42)` is false.

            **Enum and text:**

            - `rarity.ToString()`, or `{rarity}` in a string, gives the name.
            - `Enum.Parse<Rarity>("Epic")` gives `Rarity.Epic`. It's case-sensitive, and throws for text that isn't a member; `Enum.Parse<Rarity>("epic", ignoreCase: true)` ignores case, with the named argument of lesson 1.9.7.
            - `Enum.TryParse(text, ignoreCase: true, out Rarity rarity)` returns false instead of throwing, like `int.TryParse`. The type comes from the `out` variable.
            - Both also accept a number written as text: `"7"` parses to `(Rarity)7`. After parsing text a person typed, check `Enum.IsDefined` too.

            **Every member:**

            - `Enum.GetValues<Rarity>()` returns an array of every member, in order of their numbers, ready for a menu or a loop.
            - `Enum.GetNames<Rarity>()` returns their names as strings.

            The `<Rarity>` tells these methods which enum you mean; unit 2.14 explains the angle brackets. Older code writes `Enum.GetValues(typeof(Rarity))`.

            **Saving.** Save names, not numbers. A name keeps its meaning when members are added or reordered; a number only does if every member has a fixed number of its own.

            **Common errors:**

            - **CS0266**: Cannot implicitly convert type 'int' to 'Rarity'. An explicit conversion exists (are you missing a cast?), from `Rarity drop = number;`. Write `(Rarity)number`.
            - An **ArgumentException** from `Enum.Parse` with text that isn't a member, including the right name in the wrong case.
            - A number with no name, printing as a number, after a cast or a parse that nobody checked. Use `Enum.IsDefined`.
            """,
        UnderTheHood = """
            **Casting is free.** An enum value already is its number, so `(int)rarity` and `(Rarity)3` run no code at all: the same bits are simply read as the other type. That's why the cast can't check the range. Checking costs a lookup, and C# leaves the choice to you.

            **The zero exception.** The constant `0` converts to any enum without a cast, so `Rarity drop = 0;` compiles, while `Rarity drop = 2;` is CS0266. Every enum can hold 0, its default, so C# lets you write that one value without a cast. The rule covers only the constant 0, not an int variable that happens to hold it.

            **How Parse works.** `Enum.Parse` first tries to read the text as a number, and if it can, casts it without checking. Otherwise it compares the text with each member's name, exactly or ignoring case. It also accepts several names separated by commas, which is meant for flags enums (lesson 1.14.3).

            **Names from numbers.** `ToString()` and `Enum.GetName(value)` look up the name in the enum's description, which the compiler stores in the program. `GetName` returns null when no member has the number, while `ToString` falls back to the digits.

            **The generic versions.** `Enum.GetValues<Rarity>()`, `Enum.GetNames<Rarity>()` and `Enum.IsDefined` with a Rarity were added in .NET 5. The older forms take `typeof(Rarity)` and hand back plain `object` values, which then have to be cast back. The generic ones know the type, so the compiler checks it for you, and there's no conversion to `object` and back, a cost unit 2.9 explains.

            **Saving numbers safely.** If a file format needs numbers, give every member an explicit value, `Common = 1, Uncommon = 2`, never reuse or change one, and add new members with new numbers. Emberfall's design keeps the same rule for its ids: they never change, and retired ones are never reused.
            """,
        Examples =
        [
            new WorkedExample(
                "Name, number and back",
                """
                Rarity drop = Rarity.Epic;
                int number = (int)drop;
                Rarity back = (Rarity)number;

                Console.WriteLine($"{drop} is {number}");
                Console.WriteLine($"{number} is {back}");
                Console.WriteLine($"42 is {(Rarity)42}");
                Console.WriteLine($"Is 42 a rarity? {Enum.IsDefined((Rarity)42)}");

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }
                """,
                """
                Casts go both ways, and never check.

                - `Epic is 3`, and `3 is Epic`: the round trip.
                - `42 is 42`: the cast succeeds, but no member has that number, so it prints the digits.
                - `Is 42 a rarity? False`: `Enum.IsDefined` is the check the cast doesn't do.

                Try `(Rarity)4`. That's Legendary, the fifth member.
                """),
            new WorkedExample(
                "Every member, for a menu",
                """
                Rarity[] all = Enum.GetValues<Rarity>();

                for (int i = 0; i < all.Length; i++)
                {
                    Console.WriteLine($"[{i + 1}] {all[i]}");
                }

                Console.WriteLine(string.Join(", ", Enum.GetNames<Rarity>()));

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }
                """,
                """
                `GetValues` hands you every member, so menus never fall out of date.

                - Five numbered lines, `[1] Common` to `[5] Legendary`.
                - `GetNames` gives the names as strings, joined with `string.Join` (lesson 1.12.4): `Common, Uncommon, Rare, Epic, Legendary`.

                Add `Mythic` to the enum and run it again. The menu grows by itself.
                """),
            new WorkedExample(
                "Reading what a player typed",
                """
                string[] typed = ["Frost", "storm", "Lava", "7"];

                foreach (string text in typed)
                {
                    if (Enum.TryParse(text, ignoreCase: true, out Element element) && Enum.IsDefined(element))
                    {
                        Console.WriteLine($"{text}: {element}");
                    }
                    else
                    {
                        Console.WriteLine($"{text}: not an element");
                    }
                }

                enum Element
                {
                    Fire,
                    Frost,
                    Storm,
                    Earth,
                }
                """,
                """
                Two checks: does the text parse, and is the result a real member?

                - `Frost: Frost`.
                - `storm: Storm`, thanks to `ignoreCase: true`.
                - `Lava: not an element`: TryParse returns false.
                - `7: not an element`. TryParse accepts the number and gives `(Element)7`, but `IsDefined` says no member has it.

                Remove `&& Enum.IsDefined(element)` and the last line becomes `7: 7`, an element that doesn't exist.
                """),
            new WorkedExample(
                "Saving names, not numbers",
                """
                Rarity[] bag = [Rarity.Rare, Rarity.Common, Rarity.Legendary];

                string saved = string.Join(",", bag);
                Console.WriteLine($"Saved: {saved}");

                string[] names = saved.Split(',');
                Rarity[] loaded = new Rarity[names.Length];
                for (int i = 0; i < names.Length; i++)
                {
                    loaded[i] = Enum.Parse<Rarity>(names[i]);
                }
                Console.WriteLine($"Loaded {loaded.Length} items; the last is {loaded[^1]}");

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }
                """,
                """
                The bag goes out as names and comes back as enum values.

                - `string.Join` writes each value's name: `Saved: Rare,Common,Legendary`.
                - Splitting and parsing each name rebuilds the array: `Loaded 3 items; the last is Legendary`.

                If the file held numbers instead, adding `Junk` at the start of the enum would quietly turn every saved item one rarity worse. The names still read correctly.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine((Rarity)1);

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                }
                """,
                "What does this print?",
                ["Uncommon", "Common", "1", "Rarity.Uncommon"],
                0,
                "Members are numbered from 0, so 1 is the second member, Uncommon, and it prints by name."),
            new PredictQuestion(
                """
                Console.WriteLine((Rarity)7);

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                }
                """,
                "What does this print?",
                ["7", "Nothing: it throws", "Rare", "Common"],
                0,
                "The cast never checks. No member has the number 7, so it prints the number."),
            new PredictQuestion(
                """
                bool ok = Enum.TryParse("rare", out Rarity found);
                Console.WriteLine(ok);

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                }
                """,
                "What does this print?",
                ["False", "True", "Rare", "Nothing: it throws"],
                0,
                "Parsing is case-sensitive unless you pass ignoreCase: true, and TryParse never throws."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.2.e1",
                Tier = ExerciseTier.Core,
                Title = "From the data file",
                Prompt = "The loot table stores rarities as numbers. Cast `fromFile` to a Rarity and print it, so the program prints `Drop: Epic`.",
                StarterCode = """
                    int fromFile = 3;

                    // Turn the number into a Rarity, then print it.

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Drop: Epic",
                MustContain = ["(Rarity)fromFile"],
                MustNotContain = ["Rarity.Epic", "\"Epic", "Drop: Epic"],
                Hint = "Rarity drop = (Rarity)fromFile; then print drop.",
                Solution = """
                    int fromFile = 3;

                    Rarity drop = (Rarity)fromFile;
                    Console.WriteLine($"Drop: {drop}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Load the weather",
                Prompt = "The save file holds the weather's name. Read it with `Enum.Parse<Weather>`, then print it with its number, so the program prints `Loaded Fog, which is number 2`.",
                StarterCode = """
                    string saved = "Fog";

                    // Read the weather from the text, then print it and its number.

                    enum Weather
                    {
                        Clear,
                        Rain,
                        Fog,
                        Storm,
                    }
                    """,
                ExpectedOutput = "Loaded Fog, which is number 2",
                MustContain = ["Enum.Parse<Weather>(saved)", "(int)"],
                MustNotContain = ["Weather.Fog", "number 2"],
                Hint = "Weather weather = Enum.Parse<Weather>(saved); then {(int)weather} is its number.",
                Solution = """
                    string saved = "Fog";

                    Weather weather = Enum.Parse<Weather>(saved);
                    Console.WriteLine($"Loaded {weather}, which is number {(int)weather}");

                    enum Weather
                    {
                        Clear,
                        Rain,
                        Fog,
                        Storm,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The class menu",
                Prompt = """
                    Get every class with `Enum.GetValues<HeroClass>()` and print a numbered menu, starting from 1. The program should print:

                    ```
                    1. Guardian
                    2. Ranger
                    3. Shade
                    4. Cleric
                    ```
                    """,
                StarterCode = """
                    // Print a numbered line for every class.

                    enum HeroClass
                    {
                        Guardian,
                        Ranger,
                        Shade,
                        Cleric,
                    }
                    """,
                ExpectedOutput = "1. Guardian\n2. Ranger\n3. Shade\n4. Cleric",
                MustContain = ["Enum.GetValues<HeroClass>()"],
                MustNotContain = ["\"Guardian", "\"Ranger", "HeroClass.Shade"],
                Hint = "HeroClass[] classes = Enum.GetValues<HeroClass>(); then a for loop prints i + 1 and classes[i].",
                Solution = """
                    HeroClass[] classes = Enum.GetValues<HeroClass>();

                    for (int i = 0; i < classes.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {classes[i]}");
                    }

                    enum HeroClass
                    {
                        Guardian,
                        Ranger,
                        Shade,
                        Cleric,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Choose an element",
                Prompt = """
                    This crashes with an **ArgumentException** when the player types `lava`, and `Enum.Parse` wouldn't accept `frost` in lower case either. Use `Enum.TryParse` with `ignoreCase: true`, and print `There's no element called lava.` when it fails. The check types `lava`, then `frost`, so the program should print:

                    ```
                    Choose an element:
                    There's no element called lava.
                    Choose an element:
                    You chose Frost.
                    ```
                    """,
                StarterCode = """
                    for (int i = 0; i < 2; i++)
                    {
                        Console.WriteLine("Choose an element:");
                        string text = Console.ReadLine() ?? "";
                        Element element = Enum.Parse<Element>(text);
                        Console.WriteLine($"You chose {element}.");
                    }

                    enum Element
                    {
                        Fire,
                        Frost,
                        Storm,
                        Earth,
                    }
                    """,
                ExpectedOutput = "Choose an element:\nThere's no element called lava.\nChoose an element:\nYou chose Frost.",
                Input = ["lava", "frost"],
                MustContain = ["Enum.TryParse(text, ignoreCase: true, out "],
                MustNotContain = ["Enum.Parse"],
                Hint = "if (Enum.TryParse(text, ignoreCase: true, out Element element)) { ... } else { ... }",
                Solution = """
                    for (int i = 0; i < 2; i++)
                    {
                        Console.WriteLine("Choose an element:");
                        string text = Console.ReadLine() ?? "";
                        if (Enum.TryParse(text, ignoreCase: true, out Element element))
                        {
                            Console.WriteLine($"You chose {element}.");
                        }
                        else
                        {
                            Console.WriteLine($"There's no element called {text}.");
                        }
                    }

                    enum Element
                    {
                        Fire,
                        Frost,
                        Storm,
                        Earth,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Check the loot table",
                Prompt = """
                    The loot table has a bad row: 9 isn't a rarity. Cast each number, then use `Enum.IsDefined` to print the rarity, or `unknown rarity 9` for a number no member has. The program should print:

                    ```
                    Common
                    Epic
                    unknown rarity 9
                    Rare
                    ```
                    """,
                StarterCode = """
                    int[] fromFile = [0, 3, 9, 2];

                    foreach (int number in fromFile)
                    {
                        Console.WriteLine((Rarity)number);
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Common\nEpic\nunknown rarity 9\nRare",
                MustContain = ["Enum.IsDefined("],
                MustNotContain = ["number < 5", "number > 4", "number <= 4", "== 9"],
                Hint = "Rarity rarity = (Rarity)number; then if Enum.IsDefined(rarity), print it; otherwise print the unknown line with the number.",
                Solution = """
                    int[] fromFile = [0, 3, 9, 2];

                    foreach (int number in fromFile)
                    {
                        Rarity rarity = (Rarity)number;
                        if (Enum.IsDefined(rarity))
                        {
                            Console.WriteLine(rarity);
                        }
                        else
                        {
                            Console.WriteLine($"unknown rarity {number}");
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Save the bag",
                Prompt = "Save the bag as names joined with `,` using `string.Join`, and print the saved text. Then split it, read each name back with `Enum.Parse<Rarity>`, and count the items that are rare or better. The program should print `Saved: Rare,Common,Legendary,Uncommon,Epic` and `Rare or better: 3`.",
                StarterCode = """
                    Rarity[] bag = [Rarity.Rare, Rarity.Common, Rarity.Legendary, Rarity.Uncommon, Rarity.Epic];

                    // Save the bag as text, then load it back and count the rare-or-better items.

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Saved: Rare,Common,Legendary,Uncommon,Epic\nRare or better: 3",
                MustContain = ["string.Join(", ".Split(',')", "Enum.Parse<Rarity>("],
                MustNotContain = ["Saved: Rare", "better: 3"],
                Hint = "string saved = string.Join(\",\", bag); writes the names. Loop over saved.Split(','), parse each name, and add 1 when it's >= Rarity.Rare.",
                Solution = """
                    Rarity[] bag = [Rarity.Rare, Rarity.Common, Rarity.Legendary, Rarity.Uncommon, Rarity.Epic];

                    string saved = string.Join(",", bag);
                    Console.WriteLine($"Saved: {saved}");

                    int goodItems = 0;
                    foreach (string name in saved.Split(','))
                    {
                        Rarity rarity = Enum.Parse<Rarity>(name);
                        if (rarity >= Rarity.Rare)
                        {
                            goodItems++;
                        }
                    }
                    Console.WriteLine($"Rare or better: {goodItems}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The turning seasons",
                Prompt = """
                    Write `Season Next(Season season)`, which gives the following season, wrapping from Winter back to Spring. Do it with numbers: cast to int, add 1, wrap with `%` and the number of members from `Enum.GetValues<Season>().Length`, and cast back. The program should print:

                    ```
                    Autumn
                    Winter
                    Spring
                    Summer
                    Autumn
                    Winter
                    ```
                    """,
                StarterCode = """
                    Season season = Season.Autumn;

                    for (int i = 0; i < 6; i++)
                    {
                        Console.WriteLine(season);
                        season = Next(season);
                    }

                    // Write Next here.

                    enum Season
                    {
                        Spring,
                        Summer,
                        Autumn,
                        Winter,
                    }
                    """,
                ExpectedOutput = "Autumn\nWinter\nSpring\nSummer\nAutumn\nWinter",
                MustContain = ["Season Next(Season season)", "Enum.GetValues<Season>().Length", "(Season)("],
                MustNotContain = ["% 4", "Season.Winter =>"],
                Hint = "int count = Enum.GetValues<Season>().Length; then (Season)(((int)season + 1) % count). The remainder (lesson 1.4.2) brings 4 back round to 0.",
                Solution = """
                    Season season = Season.Autumn;

                    for (int i = 0; i < 6; i++)
                    {
                        Console.WriteLine(season);
                        season = Next(season);
                    }

                    Season Next(Season season)
                    {
                        int count = Enum.GetValues<Season>().Length;
                        return (Season)(((int)season + 1) % count);
                    }

                    enum Season
                    {
                        Spring,
                        Summer,
                        Autumn,
                        Winter,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The class picker",
                Prompt = """
                    Print `Choose a class:` and a numbered menu built with `Enum.GetValues<HeroClass>()`. Then read answers until one picks a class. An answer can be a menu number (check it with `int.TryParse`, then that it's on the menu) or a class name in any case (`Enum.TryParse` with `ignoreCase: true`). A number off the menu prints `There's no option N.`, and anything else `There's no class called X.` When a class is picked, print it with its resource from `Resource`. The check types `9`, `mage` and `shade`, so the program should print:

                    ```
                    Choose a class:
                    1. Guardian
                    2. Ranger
                    3. Shade
                    4. Cleric
                    There's no option 9.
                    There's no class called mage.
                    You are a Shade. Your resource is Energy.
                    ```
                    """,
                StarterCode = """
                    // Print the menu, then read answers until one picks a class.

                    string Resource(HeroClass heroClass) => heroClass switch
                    {
                        HeroClass.Guardian => "Rage",
                        HeroClass.Ranger => "Focus",
                        HeroClass.Shade => "Energy",
                        HeroClass.Cleric => "Devotion",
                        _ => "nothing",
                    };

                    enum HeroClass
                    {
                        Guardian,
                        Ranger,
                        Shade,
                        Cleric,
                    }
                    """,
                ExpectedOutput = "Choose a class:\n1. Guardian\n2. Ranger\n3. Shade\n4. Cleric\nThere's no option 9.\nThere's no class called mage.\nYou are a Shade. Your resource is Energy.",
                Input = ["9", "mage", "shade"],
                MustContain = ["Enum.GetValues<HeroClass>()", "int.TryParse(", "Enum.TryParse(", "ignoreCase: true"],
                MustNotContain = ["\"Guardian", "\"Shade", "1. Guardian"],
                Hint = "Keep a bool chosen = false and loop while (!chosen). Try the number first, because Enum.TryParse would accept \"9\" too. A good menu number n picks classes[n - 1]. A small method that prints the class and its resource saves writing the line twice.",
                Solution = """
                    HeroClass[] classes = Enum.GetValues<HeroClass>();

                    Console.WriteLine("Choose a class:");
                    for (int i = 0; i < classes.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {classes[i]}");
                    }

                    bool chosen = false;
                    while (!chosen)
                    {
                        string text = Console.ReadLine() ?? "";
                        if (int.TryParse(text, out int number))
                        {
                            if (number >= 1 && number <= classes.Length)
                            {
                                Announce(classes[number - 1]);
                                chosen = true;
                            }
                            else
                            {
                                Console.WriteLine($"There's no option {number}.");
                            }
                        }
                        else if (Enum.TryParse(text, ignoreCase: true, out HeroClass picked))
                        {
                            Announce(picked);
                            chosen = true;
                        }
                        else
                        {
                            Console.WriteLine($"There's no class called {text}.");
                        }
                    }

                    void Announce(HeroClass heroClass) =>
                        Console.WriteLine($"You are a {heroClass}. Your resource is {Resource(heroClass)}.");

                    string Resource(HeroClass heroClass) => heroClass switch
                    {
                        HeroClass.Guardian => "Rage",
                        HeroClass.Ranger => "Focus",
                        HeroClass.Shade => "Energy",
                        HeroClass.Cleric => "Devotion",
                        _ => "nothing",
                    };

                    enum HeroClass
                    {
                        Guardian,
                        Ranger,
                        Shade,
                        Cleric,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.2.d1",
                Prompt = "The save file wrote the rarity in lower case. This should print `Loaded: Epic`, but it crashes with an **ArgumentException**.",
                BrokenCode = """
                    string saved = "epic";
                    Rarity drop = Enum.Parse<Rarity>(saved);
                    Console.WriteLine($"Loaded: {drop}");

                    enum Rarity
                    {
                        Common,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Loaded: Epic",
                Hint = "Enum.Parse compares names exactly, case and all. It has a version that takes a second argument for case.",
                Solution = """
                    string saved = "epic";
                    Rarity drop = Enum.Parse<Rarity>(saved, ignoreCase: true);
                    Console.WriteLine($"Loaded: {drop}");

                    enum Rarity
                    {
                        Common,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.2.d2",
                Prompt = "Should print `Drop: Rare`. The compiler says **CS0266**: Cannot implicitly convert type 'int' to 'Rarity'. An explicit conversion exists (are you missing a cast?)",
                BrokenCode = """
                    int fromFile = 2;
                    Rarity drop = fromFile;
                    Console.WriteLine($"Drop: {drop}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }
                    """,
                ExpectedOutput = "Drop: Rare",
                Hint = "The compiler tells you the fix: the conversion exists, but you have to ask for it with a cast.",
                Solution = """
                    int fromFile = 2;
                    Rarity drop = (Rarity)fromFile;
                    Console.WriteLine($"Drop: {drop}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.2.d3",
                Prompt = "The second number in the file isn't a rarity, so this should print `Rarity: Uncommon` and `Rarity: unknown (5)`. It prints `Rarity: 5`, with no error.",
                BrokenCode = """
                    int[] fromFile = [1, 5];

                    foreach (int number in fromFile)
                    {
                        Rarity rarity = (Rarity)number;
                        Console.WriteLine($"Rarity: {rarity}");
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }
                    """,
                ExpectedOutput = "Rarity: Uncommon\nRarity: unknown (5)",
                Hint = "The cast never checks the number. Ask Enum.IsDefined before printing the rarity.",
                Solution = """
                    int[] fromFile = [1, 5];

                    foreach (int number in fromFile)
                    {
                        Rarity rarity = (Rarity)number;
                        if (Enum.IsDefined(rarity))
                        {
                            Console.WriteLine($"Rarity: {rarity}");
                        }
                        else
                        {
                            Console.WriteLine($"Rarity: unknown ({number})");
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `(Rarity)42` do, when Rarity has five members?",
                null,
                ["Makes a Rarity with no name, which prints as 42", "Throws an exception", "Gives the last member", "It doesn't compile"],
                0,
                "Casts never check. Enum.IsDefined tells you whether a member has the number."),
            new QuizQuestion(
                "Which turns the text `Epic` into `Rarity.Epic`?",
                null,
                ["Enum.Parse<Rarity>(\"Epic\")", "(Rarity)\"Epic\"", "Rarity.Parse(\"Epic\")", "int.Parse(\"Epic\")"],
                0,
                "Text can't be cast to an enum, and enums have no Parse of their own. The Enum class does the parsing."),
            new QuizQuestion(
                "Why check `Enum.IsDefined` after `Enum.TryParse` on text a player typed?",
                null,
                ["TryParse also accepts numbers, so \"7\" succeeds with no member behind it", "TryParse ignores case", "TryParse can never fail", "IsDefined fixes the case of the text"],
                0,
                "Numbers in text are cast without a check, just like a cast in code."),
            new QuizQuestion(
                "How do you get every member of an enum, to build a menu?",
                null,
                ["Enum.GetValues<Rarity>()", "Rarity.All", "new Rarity[]", "Rarity.Members()"],
                0,
                "GetValues returns an array of the members, in order of their numbers. GetNames returns their names."),
            new QuizQuestion(
                "Why save enum values by name rather than by number?",
                null,
                ["A name keeps its meaning if members are added or reordered", "Numbers can't be written to files", "Names are always shorter", "Parse can only read names"],
                0,
                "Adding a member in the middle renumbers the rest, so saved numbers would change meaning."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.2.c1", "How do you convert between an enum and its number?", "(int)Rarity.Epic gives 3, and (Rarity)3 gives Rarity.Epic. The cast never checks that a member has the number."),
            new RecapCard("1.14.2.c2", "How do you read an enum from text a person typed?", "Enum.TryParse(text, ignoreCase: true, out Rarity rarity), then Enum.IsDefined(rarity), because TryParse also accepts numbers."),
            new RecapCard("1.14.2.c3", "How do you list every member of an enum?", "Enum.GetValues<Rarity>() returns them as an array, in order. Enum.GetNames<Rarity>() returns their names."),
            new RecapCard("1.14.2.c4", "Should a save file store enum names or numbers?", "Names. They keep their meaning when members are added or reordered. Numbers only do if every member has a fixed value."),
        ],
    };
}
