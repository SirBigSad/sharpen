namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.14, Enums and tuples: named sets of values, and small groups of values without a type of their own.</summary>
internal static class Unit_1_14
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        Enums(),
        ConvertingAndParsingEnums(),
        FlagsEnums(),
        Tuples(),
        NamedTupleElements(),
        Deconstruction(),
        TuplesVsYourOwnTypes(),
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

    private static LessonContent FlagsEnums() => new()
    {
        LessonId = "1.14.3",
        Concept = """
            An ordinary enum holds one choice at a time: an item is Rare or Epic, never both. Some facts combine, though. A hero can be poisoned *and* burning *and* stunned at once. Lesson 1.4.8 packed yes-or-no facts like these into the bits of an int, with a `const` for each. A **flags enum** gives those bits names and a type of their own:

            ```
            [Flags]
            enum Status
            {
                None = 0,
                Poisoned = 1,
                Burning = 2,
                Stunned = 4,
                Frozen = 8,
            }
            ```

            Think of the badges pinned to an adventurer's sash. Each badge is either there or not, and any mix is possible: none, one, or all of them. A flags enum is the whole sash in one value.

            **Powers of two.** Each member gets a bit of its own, so its number is a power of two: 1, 2, 4, 8, 16 and on. Many people write them as shifts, `Poisoned = 1 << 0`, `Burning = 1 << 1`, so the bit is easy to see. Add `None = 0` for "no flags at all". C# doesn't number flags for you: left alone, the members count 0, 1, 2, 3, and `Poisoned | Burning` (1 | 2) quietly becomes 3, which is Stunned.

            **The attribute.** `[Flags]` is an **attribute**: a label in square brackets above a declaration that adds information about it. This one tells .NET that the values combine, so a combination prints as its names joined by commas: `Poisoned, Burning`. Without it, a combination that isn't a member prints as a number, `3`. Lesson 13.5.4 covers attributes in full.

            **The four moves**, with the bitwise operators of lesson 1.4.8:

            - Add with `|`: `effects |= Status.Burning;`
            - Remove with `&` and `~`: `effects &= ~Status.Burning;`
            - Toggle with `^`: `effects ^= Status.Frozen;`
            - Test with `HasFlag`: `effects.HasFlag(Status.Burning)` is true when that bit is on. The older test, `(effects & Status.Burning) != 0`, does the same.

            **Several at once.** `Status.Stunned | Status.Frozen` is one value with two bits on. Pass it to `HasFlag` and it's true only when **both** are on. To ask whether **any** of them is on, mask with `&` and compare with `Status.None`: `(effects & cantAct) != Status.None`.

            **No flags.** `effects == Status.None` asks whether nothing is set. Careful: `HasFlag(Status.None)` is always true, because there are no bits to check.

            **When to use one.** Only when the choices really combine: status effects, keys on a ring, the damage types a monster resists. A rarity is one at a time, so it stays an ordinary enum.

            **Common errors:**

            - Members that aren't powers of two. Nothing complains, but combinations land on other members.
            - **CS0019**: Operator '&' cannot be applied to operands of type 'Status' and 'bool', from `effects & Status.Burning != 0`. The `!=` goes first; add brackets, or use `HasFlag`.
            - `effects &= Status.Burning`, without the `~`, which keeps *only* Burning instead of removing it.
            - Forgetting `[Flags]`, so combinations print as numbers.
            """,
        UnderTheHood = """
            **Still just a number.** `[Flags]` changes nothing about how values are stored or combined. `Status.Poisoned | Status.Burning` is the number 3 either way, and `|`, `&`, `^` and `~` work on every enum, with or without the attribute. The compiler doesn't check that members are powers of two, either. The attribute only changes how a value is turned into text.

            **How a flags value prints.** If a member has exactly that number, you get its name. Otherwise .NET works down from the largest member, taking each one whose bits are all still on, and lists the names it took from smallest to largest, separated by `, `. If bits are left over that no member covers, it gives up and prints the number. You can name a common mix as a member, `CantAct = Stunned | Frozen`; it's larger than the flags it's made of, so it's taken before them and prints by its own name.

            **Reading it back.** `Enum.Parse<Status>("Poisoned, Burning")` splits at the commas and combines the members with `|`, so a flags value saves as text and loads again (lesson 1.14.2). `Enum.IsDefined` only knows single members, though: it says false for `Poisoned | Burning`, because no member has the number 3.

            **HasFlag is a plain bit test.** `effects.HasFlag(flag)` means `(effects & flag) == flag`. Old advice says to avoid it because it was slow. Since .NET Core 2.1, the JIT turns it into that same bit test, so use whichever reads better.

            **How many fit.** The default storage is an int, so 32 flags. `enum Status : byte` stores 8 in a single byte, and `: long` gives 64. Emberfall keeps to at most 6 to 8 status effects in the whole game, so a byte would do.

            **Flags text without the attribute.** The format string `"F"` prints a value as flags even when its enum hasn't got `[Flags]`: `plain.ToString("F")`. It's handy for enums you didn't write.

            **Built-in flags.** `StringSplitOptions` from lesson 1.12.4 is a flags enum, which is why `RemoveEmptyEntries | TrimEntries` asks for both. So are `FileAttributes` and `ConsoleModifiers`.
            """,
        Examples =
        [
            new WorkedExample(
                "Status effects with names",
                """
                Status effects = Status.None;
                Console.WriteLine($"Start: {effects}");

                effects |= Status.Poisoned;
                effects |= Status.Burning;
                Console.WriteLine($"After the trap: {effects}");

                effects &= ~Status.Poisoned;
                Console.WriteLine($"After the antidote: {effects}");

                Console.WriteLine($"Burning? {effects.HasFlag(Status.Burning)}");
                Console.WriteLine($"Poisoned? {effects.HasFlag(Status.Poisoned)}");

                [Flags]
                enum Status
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                    Frozen = 8,
                }
                """,
                """
                One value holds every effect the hero has.

                - `Start: None`, because the value is 0.
                - `|=` turns on Poisoned, then Burning: `After the trap: Poisoned, Burning`.
                - `~Status.Poisoned` is every bit except Poisoned's, so `&=` with it turns off just that one: `After the antidote: Burning`.
                - `HasFlag` tests a bit: `Burning? True` and `Poisoned? False`.

                Try `effects ^= Status.Frozen;` twice in a row, printing after each. The first turns Frozen on; the second turns it off again.
                """),
            new WorkedExample(
                "What [Flags] changes",
                """
                PlainStatus plain = PlainStatus.Poisoned | PlainStatus.Burning;
                Status named = Status.Poisoned | Status.Burning;

                Console.WriteLine($"Without [Flags]: {plain}");
                Console.WriteLine($"With [Flags]: {named}");
                Console.WriteLine($"Both are {(int)plain} underneath.");

                enum PlainStatus
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                }

                [Flags]
                enum Status
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                }
                """,
                """
                The two enums are identical except for the attribute.

                - `Without [Flags]: 3`. `|` still combines the bits, but no member has the number 3, so it prints the number.
                - `With [Flags]: Poisoned, Burning`. The attribute tells .NET to list the members that make up the value.
                - `Both are 3 underneath.` The attribute changes the text, not the number.

                Print `plain.ToString("F")`. The F format reads the value as flags even without the attribute.
                """),
            new WorkedExample(
                "Any of them, or all of them?",
                """
                Status effects = Status.Burning | Status.Frozen;
                Status cantAct = Status.Stunned | Status.Frozen;

                bool anyOf = (effects & cantAct) != Status.None;
                bool allOf = effects.HasFlag(cantAct);

                Console.WriteLine($"Effects: {effects}");
                Console.WriteLine($"Can act: {!anyOf}");
                Console.WriteLine($"Stunned and frozen: {allOf}");
                Console.WriteLine($"Number of effects: {int.PopCount((int)effects)}");

                [Flags]
                enum Status
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                    Frozen = 8,
                }
                """,
                """
                `cantAct` holds two flags, so it asks about both at once.

                - `Effects: Burning, Frozen`.
                - `effects & cantAct` keeps only the bits the two share: Frozen. That isn't None, so the hero can't act: `Can act: False`.
                - `HasFlag` with two flags needs both: Stunned is off, so `Stunned and frozen: False`.
                - `int.PopCount` from lesson 1.4.8 counts the bits that are on: `Number of effects: 2`.

                Change `effects` to `Status.Burning` alone. Now nothing in `cantAct` is on, and the hero can act.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Status hero = Status.Poisoned | Status.Stunned;
                Console.WriteLine(hero);

                [Flags]
                enum Status
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                }
                """,
                "What does this print?",
                ["Poisoned, Stunned", "5", "Poisoned | Stunned", "Stunned"],
                0,
                "With [Flags], a combination prints as the names of its members, smallest first, joined by commas."),
            new PredictQuestion(
                """
                Status hero = Status.Poisoned | Status.Stunned;
                Console.WriteLine(hero);

                enum Status
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                }
                """,
                "There's no [Flags] this time. What does this print?",
                ["5", "Poisoned, Stunned", "Stunned", "Nothing: | needs [Flags]"],
                0,
                "| works on any enum, so the value is 1 + 4 = 5. No member has the number 5, and without [Flags] .NET prints the number."),
            new PredictQuestion(
                """
                Status hero = Status.Burning;
                Console.WriteLine(hero.HasFlag(Status.Burning | Status.Stunned));

                [Flags]
                enum Status
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                }
                """,
                "What does this print?",
                ["False", "True", "Burning", "Nothing: HasFlag takes one member"],
                0,
                "HasFlag with several flags is true only when all of them are on. Stunned isn't."),
            new PredictQuestion(
                """
                Status hero = Status.Burning;
                hero &= Status.Poisoned;
                Console.WriteLine(hero);

                [Flags]
                enum Status
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                }
                """,
                "What does this print?",
                ["None", "Poisoned", "Burning", "Poisoned, Burning"],
                0,
                "& keeps only the bits that are on in both. Burning and Poisoned share none, so the result is 0, which is None. Adding needs |."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A bit each",
                Prompt = "This should print `Poisoned, Burning`, but it prints `Stunned`: left alone, the members count 0, 1, 2, 3, and 1 | 2 is 3. Add `[Flags]` above the enum, and number the members `None = 0`, `Poisoned = 1`, `Burning = 2` and `Stunned = 4`.",
                StarterCode = """
                    Status effects = Status.Poisoned | Status.Burning;
                    Console.WriteLine(effects);

                    enum Status
                    {
                        None,
                        Poisoned,
                        Burning,
                        Stunned,
                    }
                    """,
                ExpectedOutput = "Poisoned, Burning",
                MustContain = ["[Flags]", "Stunned = 4"],
                MustNotContain = ["\"Poisoned"],
                Hint = "Each member needs a bit of its own: 1, 2 and 4. [Flags] goes on the line straight above enum Status.",
                Solution = """
                    Status effects = Status.Poisoned | Status.Burning;
                    Console.WriteLine(effects);

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Trap and antidote",
                Prompt = "The hero is poisoned. A fire trap adds `Burning`: add it with `|=` and print the effects. Then an antidote removes `Poisoned`: remove it with `&=` and `~`, and print them again. The program should print `Poisoned, Burning` and then `Burning`.",
                StarterCode = """
                    Status effects = Status.Poisoned;

                    // Add Burning and print the effects. Then remove Poisoned and print them again.

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
                ExpectedOutput = "Poisoned, Burning\nBurning",
                MustContain = ["|= Status.Burning", "&= ~Status.Poisoned"],
                MustNotContain = ["\"Burning", "\"Poisoned"],
                Hint = "effects |= Status.Burning; turns one bit on. effects &= ~Status.Poisoned; turns one bit off and leaves the rest alone.",
                Solution = """
                    Status effects = Status.Poisoned;

                    effects |= Status.Burning;
                    Console.WriteLine(effects);

                    effects &= ~Status.Poisoned;
                    Console.WriteLine(effects);

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Check the sash",
                Prompt = """
                    For each status in `checks`, print its name and whether the hero has it, using `HasFlag`. The program should print:

                    ```
                    Poisoned: False
                    Burning: True
                    Stunned: True
                    Frozen: False
                    ```
                    """,
                StarterCode = """
                    Status effects = Status.Burning | Status.Stunned;
                    Status[] checks = [Status.Poisoned, Status.Burning, Status.Stunned, Status.Frozen];

                    // For each status in checks, print whether the hero has it.

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
                ExpectedOutput = "Poisoned: False\nBurning: True\nStunned: True\nFrozen: False",
                MustContain = ["HasFlag("],
                MustNotContain = ["True", "False"],
                Hint = "A foreach over checks, printing {check} and {effects.HasFlag(check)}. HasFlag returns a bool, which prints as True or False.",
                Solution = """
                    Status effects = Status.Burning | Status.Stunned;
                    Status[] checks = [Status.Poisoned, Status.Burning, Status.Stunned, Status.Frozen];

                    foreach (Status check in checks)
                    {
                        Console.WriteLine($"{check}: {effects.HasFlag(check)}");
                    }

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The cleansing draught",
                Prompt = "A cleansing draught removes both `Poisoned` and `Burning` in one statement, and leaves every other effect alone. Combine the two with `|`, flip them with `~`, and remove them with `&=`. The program should print `Before: Poisoned, Burning, Frozen` and `After: Frozen`.",
                StarterCode = """
                    Status effects = Status.Poisoned | Status.Burning | Status.Frozen;
                    Console.WriteLine($"Before: {effects}");

                    // Remove Poisoned and Burning in one statement.

                    Console.WriteLine($"After: {effects}");

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
                ExpectedOutput = "Before: Poisoned, Burning, Frozen\nAfter: Frozen",
                MustContain = ["&= ~("],
                MustNotContain = ["effects = Status.Frozen", "^="],
                Hint = "Bracket the pair so ~ flips both: ~(Status.Poisoned | Status.Burning). Then &= keeps every other bit.",
                Solution = """
                    Status effects = Status.Poisoned | Status.Burning | Status.Frozen;
                    Console.WriteLine($"Before: {effects}");

                    effects &= ~(Status.Poisoned | Status.Burning);

                    Console.WriteLine($"After: {effects}");

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The vault doors",
                Prompt = """
                    Each door needs every key in its lock. Write `bool CanOpen(Keys carried, Keys needed)` with `HasFlag`. For a locked door, print the keys you're missing: the needed keys with the carried ones taken out, `needed & ~carried`. The program should print:

                    ```
                    Cellar: open
                    Crypt: locked, missing Bone
                    Vault: open
                    Forge: locked, missing Ember
                    ```
                    """,
                StarterCode = """
                    Keys carried = Keys.Iron | Keys.Silver;
                    string[] doors = ["Cellar", "Crypt", "Vault", "Forge"];
                    Keys[] locks = [Keys.Iron, Keys.Iron | Keys.Bone, Keys.Silver | Keys.Iron, Keys.Ember];

                    // For each door, print whether it opens, and the missing keys if it doesn't.

                    // Write CanOpen here.

                    [Flags]
                    enum Keys
                    {
                        None = 0,
                        Iron = 1,
                        Bone = 2,
                        Silver = 4,
                        Ember = 8,
                    }
                    """,
                ExpectedOutput = "Cellar: open\nCrypt: locked, missing Bone\nVault: open\nForge: locked, missing Ember",
                MustContain = ["bool CanOpen(Keys carried, Keys needed)", "HasFlag(", "& ~carried"],
                MustNotContain = ["missing Bone", "missing Ember"],
                Hint = "CanOpen is carried.HasFlag(needed): true only when every needed key is on the ring. Loop over the doors with a for loop, so doors[i] and locks[i] line up, and print {locks[i] & ~carried} for the missing keys.",
                Solution = """
                    Keys carried = Keys.Iron | Keys.Silver;
                    string[] doors = ["Cellar", "Crypt", "Vault", "Forge"];
                    Keys[] locks = [Keys.Iron, Keys.Iron | Keys.Bone, Keys.Silver | Keys.Iron, Keys.Ember];

                    for (int i = 0; i < doors.Length; i++)
                    {
                        if (CanOpen(carried, locks[i]))
                        {
                            Console.WriteLine($"{doors[i]}: open");
                        }
                        else
                        {
                            Console.WriteLine($"{doors[i]}: locked, missing {locks[i] & ~carried}");
                        }
                    }

                    bool CanOpen(Keys carried, Keys needed) => carried.HasFlag(needed);

                    [Flags]
                    enum Keys
                    {
                        None = 0,
                        Iron = 1,
                        Bone = 2,
                        Silver = 4,
                        Ember = 8,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "List the effects",
                Prompt = """
                    Print how many effects the hero has with `int.PopCount((int)effects)`. Then print each effect on its own line, by looping over `Enum.GetValues<Status>()` and testing each with `HasFlag`. `HasFlag(Status.None)` is always true, so skip `None`. The program should print:

                    ```
                    3 effects
                    - Poisoned
                    - Stunned
                    - Frozen
                    ```
                    """,
                StarterCode = """
                    Status effects = Status.Frozen | Status.Poisoned | Status.Stunned;

                    // Print the number of effects, then each one on its own line.

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
                ExpectedOutput = "3 effects\n- Poisoned\n- Stunned\n- Frozen",
                MustContain = ["int.PopCount(", "Enum.GetValues<Status>()", "HasFlag("],
                MustNotContain = ["- Poisoned", "\"3"],
                Hint = "GetValues gives the members in order of their numbers: None, Poisoned, Burning, Stunned, Frozen. Print a member when it isn't None and effects.HasFlag(it) is true.",
                Solution = """
                    Status effects = Status.Frozen | Status.Poisoned | Status.Stunned;

                    Console.WriteLine($"{int.PopCount((int)effects)} effects");
                    foreach (Status status in Enum.GetValues<Status>())
                    {
                        if (status != Status.None && effects.HasFlag(status))
                        {
                            Console.WriteLine($"- {status}");
                        }
                    }

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Save the effects",
                Prompt = """
                    Save the effects as text with `ToString()`, then load them back with `Enum.Parse<Status>`, which reads names separated by commas. Print the saved text, the loaded value, and whether the loaded value equals the original. The program should print:

                    ```
                    Saved: Burning, Frozen
                    Loaded: Burning, Frozen
                    Same: True
                    ```
                    """,
                StarterCode = """
                    Status effects = Status.Burning | Status.Frozen;

                    // Save the effects as text, then load them back.

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
                ExpectedOutput = "Saved: Burning, Frozen\nLoaded: Burning, Frozen\nSame: True",
                MustContain = [".ToString()", "Enum.Parse<Status>(saved)"],
                MustNotContain = ["\"Burning", "True"],
                Hint = "string saved = effects.ToString(); then Status loaded = Enum.Parse<Status>(saved); and print loaded == effects.",
                Solution = """
                    Status effects = Status.Burning | Status.Frozen;

                    string saved = effects.ToString();
                    Console.WriteLine($"Saved: {saved}");

                    Status loaded = Enum.Parse<Status>(saved);
                    Console.WriteLine($"Loaded: {loaded}");
                    Console.WriteLine($"Same: {loaded == effects}");

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The state line",
                Prompt = """
                    Each round, the hero gains the effect in `gained` and loses the effects in `cured`. Then frost puts out fire: if the hero is Frozen, remove Burning. Then the effects hurt: write `int TickDamage(Status effects)`, where Poisoned costs 3 health and Burning 5. Last, print the state line. A hero who is Stunned or Frozen can't act. The program should print:

                    ```
                    Round 1 | Health 57/60 | Poisoned | can act
                    Round 2 | Health 49/60 | Poisoned, Burning | can act
                    Round 3 | Health 46/60 | Poisoned, Frozen | can't act
                    Round 4 | Health 43/60 | Poisoned, Stunned | can't act
                    Round 5 | Health 43/60 | None | can act
                    ```
                    """,
                StarterCode = """
                    Status[] gained = [Status.Poisoned, Status.Burning, Status.Frozen, Status.Stunned, Status.None];
                    Status[] cured = [Status.None, Status.None, Status.None, Status.Frozen, Status.Poisoned | Status.Stunned];
                    int maxHealth = 60;
                    int health = maxHealth;
                    Status effects = Status.None;

                    // Each round: gain, cure, let frost put out fire, take the damage, then print the state line.

                    // Write TickDamage here.

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
                ExpectedOutput = "Round 1 | Health 57/60 | Poisoned | can act\nRound 2 | Health 49/60 | Poisoned, Burning | can act\nRound 3 | Health 46/60 | Poisoned, Frozen | can't act\nRound 4 | Health 43/60 | Poisoned, Stunned | can't act\nRound 5 | Health 43/60 | None | can act",
                MustContain = ["int TickDamage(Status effects)", "HasFlag(", "&= ~"],
                MustNotContain = ["57", "49", "46", "43"],
                Hint = "In a for loop: effects |= gained[i]; then effects &= ~cured[i]; then the frost rule with HasFlag. TickDamage adds 3 and 5 with two ifs. For the last part of the line, mask the effects with Stunned | Frozen and compare with Status.None.",
                Solution = """
                    Status[] gained = [Status.Poisoned, Status.Burning, Status.Frozen, Status.Stunned, Status.None];
                    Status[] cured = [Status.None, Status.None, Status.None, Status.Frozen, Status.Poisoned | Status.Stunned];
                    int maxHealth = 60;
                    int health = maxHealth;
                    Status effects = Status.None;
                    Status cantAct = Status.Stunned | Status.Frozen;

                    for (int i = 0; i < gained.Length; i++)
                    {
                        effects |= gained[i];
                        effects &= ~cured[i];
                        if (effects.HasFlag(Status.Frozen))
                        {
                            effects &= ~Status.Burning;
                        }

                        health -= TickDamage(effects);
                        string action = (effects & cantAct) != Status.None ? "can't act" : "can act";
                        Console.WriteLine($"Round {i + 1} | Health {health}/{maxHealth} | {effects} | {action}");
                    }

                    int TickDamage(Status effects)
                    {
                        int damage = 0;
                        if (effects.HasFlag(Status.Poisoned))
                        {
                            damage += 3;
                        }
                        if (effects.HasFlag(Status.Burning))
                        {
                            damage += 5;
                        }
                        return damage;
                    }

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                        Frozen = 8,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.3.d1",
                Prompt = "Should print `Burning, Stunned`, but prints `Stunned`, with no error.",
                BrokenCode = """
                    Status effects = Status.Burning | Status.Stunned;
                    Console.WriteLine(effects);

                    [Flags]
                    enum Status
                    {
                        None,
                        Poisoned,
                        Burning,
                        Stunned,
                    }
                    """,
                ExpectedOutput = "Burning, Stunned",
                Hint = "Left alone, the members count 0, 1, 2, 3, and 2 | 3 is 3. Give each member a bit of its own.",
                Solution = """
                    Status effects = Status.Burning | Status.Stunned;
                    Console.WriteLine(effects);

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.3.d2",
                Prompt = "Should print `Drink an antidote.` The compiler says **CS0019**: Operator '&' cannot be applied to operands of type 'Status' and 'bool'.",
                BrokenCode = """
                    Status effects = Status.Poisoned | Status.Frozen;

                    if (effects & Status.Poisoned != 0)
                    {
                        Console.WriteLine("Drink an antidote.");
                    }

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Frozen = 4,
                    }
                    """,
                ExpectedOutput = "Drink an antidote.",
                Hint = "!= goes before &, so the compiler tries to AND a Status with a bool. HasFlag says what you mean with no brackets to forget.",
                Solution = """
                    Status effects = Status.Poisoned | Status.Frozen;

                    if (effects.HasFlag(Status.Poisoned))
                    {
                        Console.WriteLine("Drink an antidote.");
                    }

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Frozen = 4,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.3.d3",
                Prompt = "The hero rolls in the snow to put out the flames. This should remove Burning and print `Poisoned`, but it prints `Burning`.",
                BrokenCode = """
                    Status effects = Status.Poisoned | Status.Burning;
                    effects &= Status.Burning;
                    Console.WriteLine(effects);

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                    }
                    """,
                ExpectedOutput = "Poisoned",
                Hint = "& with Burning keeps only Burning. To remove a flag, AND with every bit except that one.",
                Solution = """
                    Status effects = Status.Poisoned | Status.Burning;
                    effects &= ~Status.Burning;
                    Console.WriteLine(effects);

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.3.d4",
                Prompt = "Should list the hero's effects, printing only `Burning`. It prints `None` first.",
                BrokenCode = """
                    Status effects = Status.Burning;

                    foreach (Status status in Enum.GetValues<Status>())
                    {
                        if (effects.HasFlag(status))
                        {
                            Console.WriteLine(status);
                        }
                    }

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                    }
                    """,
                ExpectedOutput = "Burning",
                Hint = "None is 0, and HasFlag(0) has no bits to check, so it's always true. Skip None.",
                Solution = """
                    Status effects = Status.Burning;

                    foreach (Status status in Enum.GetValues<Status>())
                    {
                        if (status != Status.None && effects.HasFlag(status))
                        {
                            Console.WriteLine(status);
                        }
                    }

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why are a flags enum's members numbered 1, 2, 4, 8 and so on?",
                null,
                ["So each member has a bit of its own, and combinations never overlap", "Because C# only allows even numbers", "So the members sort in order", "Because [Flags] rejects any other numbers"],
                0,
                "Each power of two is a single bit. With 1, 2 and 3 instead, Poisoned | Burning would be 3, which is another member."),
            new QuizQuestion(
                "What does the [Flags] attribute change?",
                null,
                ["How combined values are turned into text", "Whether | and & work on the enum", "It numbers the members as powers of two", "It lets a variable hold an array of members"],
                0,
                "The operators work on every enum, and you number the members yourself. [Flags] makes a combination print as its names, such as Poisoned, Burning."),
            new QuizQuestion(
                "Which statement removes Burning and leaves every other effect alone?",
                null,
                ["effects &= ~Status.Burning;", "effects &= Status.Burning;", "effects ^= Status.Burning;", "effects |= ~Status.Burning;"],
                0,
                "~ makes a mask with every bit on except Burning's, and & keeps the rest. & alone keeps only Burning, and ^ would turn Burning on if it was off."),
            new QuizQuestion(
                "When is `effects.HasFlag(Status.Stunned | Status.Frozen)` true?",
                null,
                ["When both Stunned and Frozen are on", "When either one is on", "When neither is on", "Never: HasFlag takes a single member"],
                0,
                "HasFlag checks that every bit in its argument is on. For \"either\", use (effects & mask) != Status.None."),
            new QuizQuestion(
                "Which of these should NOT be a flags enum?",
                null,
                ["An item's rarity", "A hero's status effects", "The keys on a keyring", "The damage types a monster resists"],
                0,
                "An item has exactly one rarity, so an ordinary enum fits. The others are any mix of yes-or-no facts."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.3.c1", "What is a flags enum?", "An enum marked [Flags] whose members are powers of two, so one value can hold any mix of them, such as Status.Poisoned | Status.Burning."),
            new RecapCard("1.14.3.c2", "How do you add, remove and test a flag?", "Add with effects |= flag, remove with effects &= ~flag, and test with effects.HasFlag(flag)."),
            new RecapCard("1.14.3.c3", "What does [Flags] change?", "Only how values print: a combination shows as its names joined by commas, such as Poisoned, Burning, instead of a number."),
            new RecapCard("1.14.3.c4", "Why skip None when testing each member with HasFlag?", "None is 0, and HasFlag(0) is always true, because there are no bits to check."),
        ],
    };

    private static LessonContent Tuples() => new()
    {
        LessonId = "1.14.4",
        Concept = """
            A method hands back one value (lesson 1.9.4). Often you want two: the weakest and the strongest hit, each hero's share of the gold and what's left over, a name and its health. `out` parameters (lesson 1.9.11) can do it, but they're clumsy. A **tuple** bundles a few values into one value, with no new type to declare:

            ```
            (string, int) hero = ("Ayla", 90);
            ```

            `("Ayla", 90)` is a **tuple literal**: values in brackets, separated by commas. Its type is written the same way, `(string, int)`: a string, then an int.

            Think of a parcel tied with string. You don't build a crate for two things that travel together for a short trip; you tie them up and go. A tuple is that parcel.

            **Reading the elements.** Each value is an **element**. Until you name them (next lesson), they're called `Item1`, `Item2`, `Item3` and so on, counting from **1**, not 0:

            ```
            Console.WriteLine(hero.Item1);   // Ayla
            Console.WriteLine(hero.Item2);   // 90
            ```

            **The rules:**

            - A tuple has at least two elements, of any types: `(int, int)`, `(string, bool, double)`, even arrays and other tuples.
            - `var` works: `var hero = ("Ayla", 90);` is a `(string, int)`.
            - Elements are variables, so you can change one: `hero.Item2 -= 15;`.
            - Printing a tuple shows its values in brackets: `(Ayla, 75)`.
            - `==` and `!=` compare tuples element by element: `(3, 4) == (3, 4)` is true.
            - A tuple is **copied** when you assign it, like an int. Change the copy and the original stays as it was.
            - Tuples go anywhere a type goes: variables, parameters, return types and arrays, such as `(string, int)[] party`.

            **Returning several values.** This is the main use:

            ```
            (int, int) MinMax(int[] values)
            {
                ...
                return (lowest, highest);
            }
            ```

            .NET does it too: `Math.DivRem(17, 5)` returns the quotient and the remainder together, `(3, 2)`.

            **Common errors:**

            - **CS1061**: '(string, int)' does not contain a definition for 'Item0'. Elements count from 1.
            - **CS0029**: Cannot implicitly convert type 'int' to 'string', from `(string, int) hero = (90, "Ayla");`. Values go in the order of the types.
            - Mixing up positions. If a method returns `(highest, lowest)` and the caller reads `Item1` as the lowest, nothing complains. Lesson 1.14.5 fixes that with names.
            """,
        UnderTheHood = """
            **A struct from .NET.** `(string, int)` is C#'s short way of writing `ValueTuple<string, int>`, a type built into .NET. It's a **struct**, a value type like `int`: the values live right inside the variable, and assigning it copies them. That's why changing a copy never touches the original, unlike the arrays of lesson 1.11.9, which are shared. Unit 2.9 explains value types in full.

            **Fields called Item.** A ValueTuple has public fields `Item1` to `Item7`, which is why you can assign to them. Past seven elements, .NET nests another tuple in a field called `Rest`, but C# hides that, and `Item8` still works. If you get anywhere near eight, though, you want a type of your own (lesson 1.14.7).

            **Equality without a method call.** `a == b` on two tuples is compiled into a comparison of each pair of elements, left to right, joined with `&&`: `a.Item1 == b.Item1 && a.Item2 == b.Item2`. Like any `&&`, it stops at the first pair that differs.

            **Printing.** ValueTuple's `ToString` writes the values in brackets with `, ` between them, which is what you see from `Console.WriteLine`.

            **The older Tuple.** .NET 4 had a class called `Tuple`, made with `Tuple.Create("Ayla", 90)`. It's a reference type whose elements can't be changed, and C#'s bracket syntax doesn't use it. You'll meet it in older code; in new code, write `("Ayla", 90)`.
            """,
        Examples =
        [
            new WorkedExample(
                "Your first tuple",
                """
                (string, int) hero = ("Ayla", 90);

                Console.WriteLine(hero);
                Console.WriteLine($"{hero.Item1} has {hero.Item2} health.");

                hero.Item2 -= 15;
                Console.WriteLine($"After the trap: {hero}");
                """,
                """
                One variable holds a name and a number.

                - Printing the whole tuple gives `(Ayla, 90)`.
                - `Item1` is the first element and `Item2` the second: `Ayla has 90 health.`
                - Elements can be changed like any variable: `After the trap: (Ayla, 75)`.

                Try `hero.Item3`. The tuple only has two elements, so the compiler reports CS1061.
                """),
            new WorkedExample(
                "Returning two values",
                """
                int[] hits = [12, 31, 8, 22];

                (int, int) range = MinMax(hits);
                Console.WriteLine($"Weakest hit: {range.Item1}, strongest: {range.Item2}");

                (int, int) MinMax(int[] values)
                {
                    int lowest = values[0];
                    int highest = values[0];
                    foreach (int value in values)
                    {
                        lowest = Math.Min(lowest, value);
                        highest = Math.Max(highest, value);
                    }
                    return (lowest, highest);
                }
                """,
                """
                One loop finds both answers, and one tuple carries them back.

                - The return type `(int, int)` promises two ints.
                - `return (lowest, highest);` builds a tuple literal from the two variables.
                - The caller reads them back: `Weakest hit: 8, strongest: 31`.

                With `out` parameters, the caller would declare two variables and pass both in. The tuple reads as one result.
                """),
            new WorkedExample(
                "A party in an array",
                """
                (string, int, int)[] party = [("Ayla", 90, 90), ("Bram", 41, 70), ("Cora", 12, 60)];

                foreach ((string, int, int) member in party)
                {
                    Console.WriteLine($"{member.Item1}: {member.Item2}/{member.Item3}");
                }
                """,
                """
                Each element of the array is a whole tuple: a name, the current health and the maximum.

                - `Ayla: 90/90`
                - `Bram: 41/70`
                - `Cora: 12/60`

                It works, but `member.Item2` and `member.Item3` are easy to swap by mistake. Which was the current health? Lesson 1.14.5 gives them names.
                """),
            new WorkedExample(
                "Compared, copied and from .NET",
                """
                (int, int) here = (3, 4);
                (int, int) goal = (3, 4);
                Console.WriteLine(here == goal);

                (int, int) copy = here;
                copy.Item1 = 9;
                Console.WriteLine($"{here} and {copy}");

                (int, int) split = Math.DivRem(17, 5);
                Console.WriteLine(split);
                """,
                """
                Three things tuples do for free.

                - `==` compares element by element: `True`.
                - Assigning copies: changing `copy` leaves `here` alone, so `(3, 4) and (9, 4)`.
                - `Math.DivRem` divides once and returns both answers: `(3, 2)`, because 17 is 3 fives with 2 left over.

                Change `goal` to `(4, 3)`. Same numbers, different order, so `==` says `False`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var pair = ("Ayla", 3);
                Console.WriteLine(pair);
                """,
                "What does this print?",
                ["(Ayla, 3)", "Ayla, 3", "Ayla3", "(\"Ayla\", 3)"],
                0,
                "A tuple prints its values in brackets, separated by a comma and a space. Text prints without its quotes."),
            new PredictQuestion(
                """
                (int, int) a = (1, 2);
                (int, int) b = a;
                b.Item1 = 5;
                Console.WriteLine(a.Item1);
                """,
                "What does this print?",
                ["1", "5", "2", "Nothing: tuple elements can't be changed"],
                0,
                "Assigning a tuple copies it, so b is a separate pair of values. Changing b leaves a alone."),
            new PredictQuestion(
                """
                (string, int) wolf = ("Wolf", 40);
                (string, int) other = ("Wolf", 40);
                Console.WriteLine(wolf == other);
                """,
                "What does this print?",
                ["True", "False", "Nothing: tuples can't be compared", "(Wolf, 40)"],
                0,
                "== compares tuples element by element. Both elements match, so it's True."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Pack a potion",
                Prompt = "Make a tuple `(string, int) potion` holding `\"Healing draught\"` and `25`. Then print it using `Item1` and `Item2`, so the program prints `Healing draught restores 25 health.`",
                StarterCode = "// Make the potion tuple, then print it.\n",
                ExpectedOutput = "Healing draught restores 25 health.",
                MustContain = ["(string, int) potion", ".Item1", ".Item2"],
                MustNotContain = ["restores 25"],
                Hint = "(string, int) potion = (\"Healing draught\", 25); then use {potion.Item1} and {potion.Item2} in an interpolated string.",
                Solution = """
                    (string, int) potion = ("Healing draught", 25);
                    Console.WriteLine($"{potion.Item1} restores {potion.Item2} health.");
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Share the gold",
                Prompt = "Write `(int, int) DivideLoot(int gold, int heroes)`, which returns each hero's share and the gold left over, using `/` and `%`. The program should print `Each hero gets 23 gold, 2 left over.`",
                StarterCode = """
                    (int, int) loot = DivideLoot(71, 3);
                    Console.WriteLine($"Each hero gets {loot.Item1} gold, {loot.Item2} left over.");

                    // Write DivideLoot here.
                    """,
                ExpectedOutput = "Each hero gets 23 gold, 2 left over.",
                MustContain = ["(int, int) DivideLoot(int gold, int heroes)"],
                MustNotContain = ["(23, 2)", "(23,2)"],
                Hint = "Integer division gives the share and the remainder gives what's left (lesson 1.4.2). Return both: => (gold / heroes, gold % heroes);",
                Solution = """
                    (int, int) loot = DivideLoot(71, 3);
                    Console.WriteLine($"Each hero gets {loot.Item1} gold, {loot.Item2} left over.");

                    (int, int) DivideLoot(int gold, int heroes) => (gold / heroes, gold % heroes);
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Hit the wolf",
                Prompt = """
                    Hit the wolf three times, taking `hit` from its health with `wolf.Item2 -= hit`, and print the whole tuple after each hit. The program should print:

                    ```
                    (Grey wolf, 28)
                    (Grey wolf, 16)
                    (Grey wolf, 4)
                    ```
                    """,
                StarterCode = """
                    (string, int) wolf = ("Grey wolf", 40);
                    int hit = 12;

                    // Hit the wolf three times, printing it after each hit.
                    """,
                ExpectedOutput = "(Grey wolf, 28)\n(Grey wolf, 16)\n(Grey wolf, 4)",
                MustContain = ["wolf.Item2 -= hit"],
                MustNotContain = ["28", "16"],
                Hint = "A for loop that runs three times. Inside, change Item2, then Console.WriteLine(wolf).",
                Solution = """
                    (string, int) wolf = ("Grey wolf", 40);
                    int hit = 12;

                    for (int i = 0; i < 3; i++)
                    {
                        wolf.Item2 -= hit;
                        Console.WriteLine(wolf);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Sprung traps",
                Prompt = """
                    The hero stands at `(2, 5)`. Compare each trap's position with the hero's using `==` on the whole tuples, not their elements, and print whether it's sprung. The program should print:

                    ```
                    Trap at (1, 5): safe
                    Trap at (2, 5): sprung!
                    Trap at (2, 4): safe
                    ```
                    """,
                StarterCode = """
                    (int, int) hero = (2, 5);
                    (int, int)[] traps = [(1, 5), (2, 5), (2, 4)];

                    // Print each trap, and whether it's sprung.
                    """,
                ExpectedOutput = "Trap at (1, 5): safe\nTrap at (2, 5): sprung!\nTrap at (2, 4): safe",
                MustContain = ["=="],
                MustNotContain = ["Item1", "Item2", "(1, 5):"],
                Hint = "foreach ((int, int) trap in traps), then trap == hero compares both numbers at once. Print {trap} to show its position.",
                Solution = """
                    (int, int) hero = (2, 5);
                    (int, int)[] traps = [(1, 5), (2, 5), (2, 4)];

                    foreach ((int, int) trap in traps)
                    {
                        string state = trap == hero ? "sprung!" : "safe";
                        Console.WriteLine($"Trap at {trap}: {state}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The strongest foe",
                Prompt = "Write `(string, int) Strongest((string, int)[] foes)`, which returns the foe with the most health. Start with the first foe as the best so far, then check each one. The program should print `Strongest: Cave bear with 110 health`.",
                StarterCode = """
                    (string, int)[] foes = [("Grey wolf", 40), ("Cave bear", 110), ("Bandit", 65)];

                    (string, int) strongest = Strongest(foes);
                    Console.WriteLine($"Strongest: {strongest.Item1} with {strongest.Item2} health");

                    // Write Strongest here.
                    """,
                ExpectedOutput = "Strongest: Cave bear with 110 health",
                MustContain = ["(string, int) Strongest((string, int)[] foes)"],
                MustNotContain = ["foes[1]", "return (\""],
                Hint = "Keep a (string, int) best = foes[0]; then in a foreach, replace it with any foe whose Item2 is bigger. Return best at the end.",
                Solution = """
                    (string, int)[] foes = [("Grey wolf", 40), ("Cave bear", 110), ("Bandit", 65)];

                    (string, int) strongest = Strongest(foes);
                    Console.WriteLine($"Strongest: {strongest.Item1} with {strongest.Item2} health");

                    (string, int) Strongest((string, int)[] foes)
                    {
                        (string, int) best = foes[0];
                        foreach ((string, int) foe in foes)
                        {
                            if (foe.Item2 > best.Item2)
                            {
                                best = foe;
                            }
                        }
                        return best;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count the rolls",
                Prompt = "Write `(int, int, int) Tally(int[] rolls)`, which counts the misses (below 10), the hits (10 to 19) and the critical hits (20) in some twenty-sided dice rolls, and returns all three. The program should print `Misses: 2, hits: 3, crits: 2`.",
                StarterCode = """
                    int[] rolls = [3, 20, 14, 9, 20, 11, 17];

                    (int, int, int) tally = Tally(rolls);
                    Console.WriteLine($"Misses: {tally.Item1}, hits: {tally.Item2}, crits: {tally.Item3}");

                    // Write Tally here.
                    """,
                ExpectedOutput = "Misses: 2, hits: 3, crits: 2",
                MustContain = ["(int, int, int) Tally(int[] rolls)"],
                MustNotContain = ["(2, 3, 2)", "(2,3,2)"],
                Hint = "Three counters, one loop, and an if / else if / else: check for 20 first, then 10 or more. Return (misses, hits, crits).",
                Solution = """
                    int[] rolls = [3, 20, 14, 9, 20, 11, 17];

                    (int, int, int) tally = Tally(rolls);
                    Console.WriteLine($"Misses: {tally.Item1}, hits: {tally.Item2}, crits: {tally.Item3}");

                    (int, int, int) Tally(int[] rolls)
                    {
                        int misses = 0;
                        int hits = 0;
                        int crits = 0;
                        foreach (int roll in rolls)
                        {
                            if (roll == 20)
                            {
                                crits++;
                            }
                            else if (roll >= 10)
                            {
                                hits++;
                            }
                            else
                            {
                                misses++;
                            }
                        }
                        return (misses, hits, crits);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A checkpoint",
                Prompt = """
                    Print the hero, then copy it into a tuple called `checkpoint`. The fight costs 70 health: take it from the hero and print it again. Then restore the hero from the checkpoint and print it a third time. Because a tuple is copied, the checkpoint still holds the old health. The program should print:

                    ```
                    Before: (Ayla, 90)
                    After the fight: (Ayla, 20)
                    Restored: (Ayla, 90)
                    ```
                    """,
                StarterCode = """
                    (string, int) hero = ("Ayla", 90);

                    // Save a checkpoint, fight, then restore the hero from the checkpoint.
                    """,
                ExpectedOutput = "Before: (Ayla, 90)\nAfter the fight: (Ayla, 20)\nRestored: (Ayla, 90)",
                MustContain = ["checkpoint = hero", "hero = checkpoint"],
                MustNotContain = ["Item2 = 90", "Item2 += 70", "(Ayla"],
                Hint = "(string, int) checkpoint = hero; copies both values. After the fight, hero = checkpoint; copies them back.",
                Solution = """
                    (string, int) hero = ("Ayla", 90);
                    Console.WriteLine($"Before: {hero}");

                    (string, int) checkpoint = hero;
                    hero.Item2 -= 70;
                    Console.WriteLine($"After the fight: {hero}");

                    hero = checkpoint;
                    Console.WriteLine($"Restored: {hero}");
                    """,
            },
            new Exercise
            {
                Id = "1.14.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The day's ledger",
                Prompt = """
                    Each ledger entry is a `(string, int)`: what happened, and the gold it brought in, or took out when it's negative. Write `(int, int) Totals((string, int)[] entries)`, returning the income and the spending (as a positive number), and `(string, int) BiggestCost((string, int)[] entries)`, returning the entry that cost the most. The program should print:

                    ```
                    Income: 52 gold
                    Spending: 15 gold
                    Net: 37 gold
                    Biggest cost: Repairs (9 gold)
                    ```
                    """,
                StarterCode = """
                    (string, int)[] ledger = [("Wolf pelts", 12), ("Inn room", -1), ("Quest reward", 40), ("Repairs", -9), ("Potion", -5)];

                    // Work out the totals and the biggest cost, then print the four lines.

                    // Write Totals and BiggestCost here.
                    """,
                ExpectedOutput = "Income: 52 gold\nSpending: 15 gold\nNet: 37 gold\nBiggest cost: Repairs (9 gold)",
                MustContain = ["(int, int) Totals((string, int)[] entries)", "(string, int) BiggestCost((string, int)[] entries)"],
                MustNotContain = ["52", "37", "15 gold"],
                Hint = "In Totals, add positive amounts to income, and subtract negative ones from spending so it grows. BiggestCost is the strongest-foe search, looking for the smallest amount. Print the cost with a minus sign in front to make it positive.",
                Solution = """
                    (string, int)[] ledger = [("Wolf pelts", 12), ("Inn room", -1), ("Quest reward", 40), ("Repairs", -9), ("Potion", -5)];

                    (int, int) totals = Totals(ledger);
                    (string, int) costliest = BiggestCost(ledger);

                    Console.WriteLine($"Income: {totals.Item1} gold");
                    Console.WriteLine($"Spending: {totals.Item2} gold");
                    Console.WriteLine($"Net: {totals.Item1 - totals.Item2} gold");
                    Console.WriteLine($"Biggest cost: {costliest.Item1} ({-costliest.Item2} gold)");

                    (int, int) Totals((string, int)[] entries)
                    {
                        int income = 0;
                        int spending = 0;
                        foreach ((string, int) entry in entries)
                        {
                            if (entry.Item2 > 0)
                            {
                                income += entry.Item2;
                            }
                            else
                            {
                                spending -= entry.Item2;
                            }
                        }
                        return (income, spending);
                    }

                    (string, int) BiggestCost((string, int)[] entries)
                    {
                        (string, int) biggest = entries[0];
                        foreach ((string, int) entry in entries)
                        {
                            if (entry.Item2 < biggest.Item2)
                            {
                                biggest = entry;
                            }
                        }
                        return biggest;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.4.d1",
                Prompt = "Should print `Ayla has 90 health.` The compiler says **CS1061**: '(string, int)' does not contain a definition for 'Item0'.",
                BrokenCode = """
                    (string, int) hero = ("Ayla", 90);
                    Console.WriteLine($"{hero.Item0} has {hero.Item1} health.");
                    """,
                ExpectedOutput = "Ayla has 90 health.",
                Hint = "Arrays count from 0, but tuple elements count from 1.",
                Solution = """
                    (string, int) hero = ("Ayla", 90);
                    Console.WriteLine($"{hero.Item1} has {hero.Item2} health.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.4.d2",
                Prompt = "Should print `(Ayla, 90)`. The compiler says **CS0029**: Cannot implicitly convert type 'int' to 'string'.",
                BrokenCode = """
                    (string, int) hero = (90, "Ayla");
                    Console.WriteLine(hero);
                    """,
                ExpectedOutput = "(Ayla, 90)",
                Hint = "The type says a string comes first, then an int. Put the values in the same order.",
                Solution = """
                    (string, int) hero = ("Ayla", 90);
                    Console.WriteLine(hero);
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.4.d3",
                Prompt = "Should print `Weakest: 8, strongest: 31`, but prints `Weakest: 31, strongest: 8`.",
                BrokenCode = """
                    int[] hits = [12, 31, 8, 22];
                    (int, int) range = MinMax(hits);
                    Console.WriteLine($"Weakest: {range.Item1}, strongest: {range.Item2}");

                    (int, int) MinMax(int[] values)
                    {
                        int lowest = values[0];
                        int highest = values[0];
                        foreach (int value in values)
                        {
                            lowest = Math.Min(lowest, value);
                            highest = Math.Max(highest, value);
                        }
                        return (highest, lowest);
                    }
                    """,
                ExpectedOutput = "Weakest: 8, strongest: 31",
                Hint = "The caller reads Item1 as the weakest. Which value does the method put first?",
                Solution = """
                    int[] hits = [12, 31, 8, 22];
                    (int, int) range = MinMax(hits);
                    Console.WriteLine($"Weakest: {range.Item1}, strongest: {range.Item2}");

                    (int, int) MinMax(int[] values)
                    {
                        int lowest = values[0];
                        int highest = values[0];
                        foreach (int value in values)
                        {
                            lowest = Math.Min(lowest, value);
                            highest = Math.Max(highest, value);
                        }
                        return (lowest, highest);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the type of `(\"Ayla\", 90)`?",
                null,
                ["(string, int)", "(int, string)", "string[]", "Tuple"],
                0,
                "A tuple's type lists its element types in order: a string, then an int."),
            new QuizQuestion(
                "How do you read the second element of an unnamed tuple `t`?",
                null,
                ["t.Item2", "t.Item1", "t[1]", "t.Second"],
                0,
                "Elements count from 1, so the second is Item2. Tuples don't use square brackets."),
            new QuizQuestion(
                "What does `(3, 4) == (3, 4)` give?",
                null,
                ["True", "False", "An error: tuples can't use ==", "(True, True)"],
                0,
                "== compares tuples element by element and gives a single bool."),
            new QuizQuestion(
                "`a` is a tuple. After `var b = a; b.Item1 = 5;`, what has happened to `a`?",
                null,
                ["Nothing: b is a copy", "a.Item1 is 5 too", "It's an error: tuple elements can't change", "a is empty"],
                0,
                "A tuple is a value type, so assigning it copies the values. The two tuples are separate."),
            new QuizQuestion(
                "What's the main reason to use a tuple?",
                null,
                ["To return a few values from a method without declaring a new type", "To store a long list of items", "To make values impossible to change", "To make loops faster"],
                0,
                "A tuple bundles two or three values for a short trip, such as a method's results. Long lists belong in arrays."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.4.c1", "What is a tuple?", "A few values bundled into one, such as (\"Ayla\", 90), with a type like (string, int). There's no new type to declare."),
            new RecapCard("1.14.4.c2", "How does a method return two values with a tuple?", "Give it a tuple return type and return a tuple literal: (int, int) MinMax(int[] values) { ... return (lowest, highest); }"),
            new RecapCard("1.14.4.c3", "What are an unnamed tuple's elements called?", "Item1, Item2, Item3 and so on, counting from 1."),
            new RecapCard("1.14.4.c4", "Is a tuple copied or shared when you assign it?", "Copied. A tuple is a value type, so changing the copy leaves the original alone."),
        ],
    };

    private static LessonContent NamedTupleElements() => new()
    {
        LessonId = "1.14.5",
        Concept = """
            `range.Item1` and `range.Item2` work, but they say nothing. Was Item1 the weakest hit or the strongest? You can give tuple elements **names**:

            ```
            (string Name, int Health) hero = ("Ayla", 90);
            Console.WriteLine(hero.Health);   // 90
            ```

            Think of sticky labels on the things in a parcel. The parcel and what's in it don't change; the labels just tell you which is which. Peel them off or swap them round, and nothing inside moves.

            **Three places names come from:**

            1. **The type.** `(string Name, int Health)` in a variable, a parameter, a return type or an array type.
            2. **The literal.** `var hero = (Name: "Ayla", Health: 90);` names each value as it's made.
            3. **The variables.** `var hero = (name, health);` borrows the names of the variables it's built from, so you get `hero.name` and `hero.health`. Members lend their names too: `(hero.Name, level)` gives `Name` and `level`.

            **Methods that explain themselves.** Name the elements of a return type, and callers read names instead of positions:

            ```
            (int Min, int Max) MinMax(int[] values) { ... }

            var range = MinMax(hits);
            Console.WriteLine(range.Max);
            ```

            With `var`, the names come with the value. The .NET libraries do this: `Math.DivRem(17, 5)` returns `(int Quotient, int Remainder)`, so `.Quotient` and `.Remainder` work.

            **The rules:**

            - Write names in PascalCase, the way .NET does, as in `Quotient`. Borrowed names keep the variable's spelling.
            - `Item1`, `Item2` and the rest still work on a named tuple.
            - Names are labels, not part of the value. Printing shows only the values, `(Ayla, 90)`. Two tuple types with the same element types match whatever their names, and assigning one to the other copies by **position**.
            - So names never reorder values. `(string Name, int Health) hero = (Health: 90, Name: "Ayla");` still puts 90 first, and doesn't compile.

            **Common errors:**

            - **CS1061**: '(string Name, int Health)' does not contain a definition for 'Heath'. A misspelt name.
            - **CS0029**: Cannot implicitly convert type 'int' to 'string', from a literal whose names suggest a different order from the type's.
            - Warning **CS8123**: The tuple element name 'Hp' is ignored because a different name or no name is specified by the target type. A literal's names that disagree with the variable's type are thrown away.
            """,
        UnderTheHood = """
            **Names exist only for the compiler.** When it compiles `hero.Health`, the compiler looks up which position `Health` is and writes `hero.Item2`. The running program holds a plain `ValueTuple<string, int>` with fields `Item1` and `Item2`. That's why printing shows no names, and why `Item2` still works.

            **How other code learns the names.** A method that returns `(int Min, int Max)` has to tell its callers the names, even callers in another project. The compiler writes them into the compiled program's metadata, in an attribute called `TupleElementNamesAttribute`, and a caller's compiler reads them back from there. Nothing at run time uses them.

            **One type, many labels.** Since names aren't part of the type, `(string Name, int Health)` and `(string Title, int Hp)` are the same type, `ValueTuple<string, int>`, and assigning one to the other just copies the fields in order. So are `(int Health, int Mana)` and `(int Mana, int Health)`, which is a trap: lesson 1.14.7 shows it.

            **Borrowed names.** C# 7.1 added names taken from variables and members. Before that, `(name, health)` had no names at all. A name isn't borrowed when it would clash with a built-in one such as `Item1` or `ToString`, or when two elements would get the same name.

            **Rules the compiler checks.** Names in one tuple must be different from each other, and `Item1` to `Item7` can only be used in their own position: `(int Item2, int Item1)` won't compile.
            """,
        Examples =
        [
            new WorkedExample(
                "Names instead of numbers",
                """
                (string Name, int Health, int MaxHealth) hero = ("Ayla", 64, 90);

                Console.WriteLine($"{hero.Name}: {hero.Health}/{hero.MaxHealth}");
                Console.WriteLine(hero.Item1);
                Console.WriteLine(hero);
                """,
                """
                The names live in the type, so every use reads like English.

                - `Ayla: 64/90`. No more guessing whether Item2 or Item3 is the maximum.
                - `Item1` still works: `Ayla`.
                - Printing shows only the values: `(Ayla, 64, 90)`.

                Misspell one, such as `hero.Heath`, and CS1061 points straight at it.
                """),
            new WorkedExample(
                "A method that says what it returns",
                """
                int[] hits = [12, 31, 8, 22, 15];

                var stats = HitStats(hits);
                Console.WriteLine($"Hits from {stats.Min} to {stats.Max}, averaging {stats.Average:F1}");

                (int Min, int Max, double Average) HitStats(int[] values)
                {
                    int lowest = values[0];
                    int highest = values[0];
                    int total = 0;
                    foreach (int value in values)
                    {
                        lowest = Math.Min(lowest, value);
                        highest = Math.Max(highest, value);
                        total += value;
                    }
                    return (lowest, highest, (double)total / values.Length);
                }
                """,
                """
                The return type names all three results, and `var` carries the names to the caller.

                - `stats.Min` is 8 and `stats.Max` is 31.
                - The total is 88, so the average is 88 / 5 = 17.6.
                - It prints `Hits from 8 to 31, averaging 17.6`.

                Inside the method, the values have other names, `lowest` and `highest`. That's fine: they go into the tuple by position, and the return type's names are the ones callers see.
                """),
            new WorkedExample(
                "Names from three places",
                """
                string name = "Bram";
                int level = 4;

                var fromVariables = (name, level);
                var fromLiteral = (Name: "Cora", Level: 7);
                (string Name, int Level) fromType = ("Dain", 2);

                Console.WriteLine($"{fromVariables.name} is level {fromVariables.level}");
                Console.WriteLine($"{fromLiteral.Name} is level {fromLiteral.Level}");
                Console.WriteLine($"{fromType.Name} is level {fromType.Level}");
                """,
                """
                Three tuples, three ways to name them.

                - `fromVariables` borrows `name` and `level` from the variables: `Bram is level 4`.
                - `fromLiteral` is named in the literal: `Cora is level 7`.
                - `fromType` is named in its type: `Dain is level 2`.

                All three have the same type underneath, `(string, int)`.
                """),
            new WorkedExample(
                "Names are only labels",
                """
                (string Name, int Health) hero = ("Ayla", 90);
                (string Title, int Hp) sameValues = hero;

                Console.WriteLine($"{sameValues.Title} has {sameValues.Hp} health");
                Console.WriteLine(hero == sameValues);
                """,
                """
                Different names, same type.

                - Assigning copies by position: Title gets Ayla and Hp gets 90, so `Ayla has 90 health`.
                - `==` compares values, not names: `True`.

                This is useful when two parts of a program name the same data differently. It's also how mix-ups happen, as lesson 1.14.7 shows.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = (Name: "Ayla", Level: 3);
                Console.WriteLine(hero);
                """,
                "What does this print?",
                ["(Ayla, 3)", "(Name: Ayla, Level: 3)", "(Name = Ayla, Level = 3)", "Ayla, 3"],
                0,
                "Names are for the compiler. The value holds only the two values, and that's what prints."),
            new PredictQuestion(
                """
                (int Health, int Mana) hero = (80, 30);
                Console.WriteLine(hero.Item2);
                """,
                "What does this print?",
                ["30", "80", "Nothing: named tuples have no Item2", "Mana"],
                0,
                "Item2 is the second element, which the type also calls Mana. Both names work."),
            new PredictQuestion(
                """
                string name = "Bram";
                int level = 5;
                var sheet = (name, level);
                Console.WriteLine(sheet.name);
                """,
                "What does this print?",
                ["Bram", "Nothing: sheet has no element called name", "name", "(Bram, 5)"],
                0,
                "A tuple built from variables borrows their names, so sheet.name is the first element."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Label the potion",
                Prompt = "Name the tuple's elements `Name` and `Healing` in its type, and use the names in the `WriteLine` instead of `Item1` and `Item2`. The output stays `Healing draught restores 25 health.`",
                StarterCode = """
                    (string, int) potion = ("Healing draught", 25);
                    Console.WriteLine($"{potion.Item1} restores {potion.Item2} health.");
                    """,
                ExpectedOutput = "Healing draught restores 25 health.",
                MustContain = ["(string Name, int Healing) potion", "potion.Name", "potion.Healing"],
                MustNotContain = ["Item1", "Item2"],
                Hint = "Put each name after its type inside the brackets: (string Name, int Healing).",
                Solution = """
                    (string Name, int Healing) potion = ("Healing draught", 25);
                    Console.WriteLine($"{potion.Name} restores {potion.Healing} health.");
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Arrows for the archers",
                Prompt = "`Math.DivRem` returns `(int Quotient, int Remainder)`. Share the arrows between the archers with it, and print the result using the names `Quotient` and `Remainder`. The program should print `14 arrows each, 2 left in the quiver`.",
                StarterCode = """
                    int arrows = 100;
                    int archers = 7;

                    // Share the arrows with Math.DivRem, then print the result using its element names.
                    """,
                ExpectedOutput = "14 arrows each, 2 left in the quiver",
                MustContain = ["Math.DivRem(arrows, archers)", ".Quotient", ".Remainder"],
                MustNotContain = ["14", "Item1"],
                Hint = "var share = Math.DivRem(arrows, archers); and var keeps the names, so share.Quotient works.",
                Solution = """
                    int arrows = 100;
                    int archers = 7;

                    var share = Math.DivRem(arrows, archers);
                    Console.WriteLine($"{share.Quotient} arrows each, {share.Remainder} left in the quiver");
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Name them in the literal",
                Prompt = "Make the quest with `var` and names in the literal: `Title` is `\"The drowned bell\"`, `Xp` is `120` and `Gold` is `15`. Then print it using the names, so the program prints `The drowned bell: 120 XP and 15 gold`.",
                StarterCode = "// Make the quest tuple with names in the literal, then print it.\n",
                ExpectedOutput = "The drowned bell: 120 XP and 15 gold",
                MustContain = ["var quest = (Title:", "quest.Title", "quest.Xp", "quest.Gold"],
                MustNotContain = ["120 XP"],
                Hint = "Each value gets its name and a colon in front: (Title: \"The drowned bell\", Xp: 120, Gold: 15).",
                Solution = """
                    var quest = (Title: "The drowned bell", Xp: 120, Gold: 15);
                    Console.WriteLine($"{quest.Title}: {quest.Xp} XP and {quest.Gold} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Borrowed names",
                Prompt = "Make `var sheet` from the three variables, `(name, level, heroClass)`, without writing any names. Then print it with the names it borrows: `sheet.name`, `sheet.level` and `sheet.heroClass`. The program should print `Ayla is a level 5 Ranger.`",
                StarterCode = """
                    string name = "Ayla";
                    int level = 5;
                    string heroClass = "Ranger";

                    // Make the sheet tuple from the variables, then print it using its borrowed names.
                    """,
                ExpectedOutput = "Ayla is a level 5 Ranger.",
                MustContain = ["var sheet = (name, level, heroClass);", "sheet.name", "sheet.level", "sheet.heroClass"],
                MustNotContain = ["Item"],
                Hint = "A tuple built from variables takes their names, spelling and all, so sheet.heroClass has a small h.",
                Solution = """
                    string name = "Ayla";
                    int level = 5;
                    string heroClass = "Ranger";

                    var sheet = (name, level, heroClass);
                    Console.WriteLine($"{sheet.name} is a level {sheet.level} {sheet.heroClass}.");
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e5",
                Tier = ExerciseTier.Core,
                Title = "Who needs healing?",
                Prompt = """
                    Name the elements in the party's type `Name`, `Health` and `MaxHealth`, and use the names in the loop instead of `Item1`, `Item2` and `Item3`. With `var` in the `foreach`, each member gets the names too. The output stays the same:

                    ```
                    Bram needs healing (22/70)
                    Cora needs healing (15/60)
                    ```
                    """,
                StarterCode = """
                    (string, int, int)[] party = [("Ayla", 81, 90), ("Bram", 22, 70), ("Cora", 15, 60)];

                    foreach (var member in party)
                    {
                        if (member.Item2 * 2 < member.Item3)
                        {
                            Console.WriteLine($"{member.Item1} needs healing ({member.Item2}/{member.Item3})");
                        }
                    }
                    """,
                ExpectedOutput = "Bram needs healing (22/70)\nCora needs healing (15/60)",
                MustContain = ["(string Name, int Health, int MaxHealth)[] party", "member.Name", "member.Health", "member.MaxHealth"],
                MustNotContain = ["Item1", "Item2", "Item3"],
                Hint = "Names go in the array's type: (string Name, int Health, int MaxHealth)[] party. The literals can stay as they are.",
                Solution = """
                    (string Name, int Health, int MaxHealth)[] party = [("Ayla", 81, 90), ("Bram", 22, 70), ("Cora", 15, 60)];

                    foreach (var member in party)
                    {
                        if (member.Health * 2 < member.MaxHealth)
                        {
                            Console.WriteLine($"{member.Name} needs healing ({member.Health}/{member.MaxHealth})");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Gold, silver and copper",
                Prompt = """
                    A purse holds copper. 100 copper make a silver, and 100 silver make a gold. Write `(int Gold, int Silver, int Copper) ToCoins(int copper)` with `/` and `%`, and print each purse using the element names. The program should print:

                    ```
                    123g 45s 67c
                    1g 2s 50c
                    0g 0s 50c
                    ```
                    """,
                StarterCode = """
                    int[] purses = [1_234_567, 10_250, 50];

                    foreach (int purse in purses)
                    {
                        var coins = ToCoins(purse);
                        // Print the coins using their names.
                    }

                    // Write ToCoins here.
                    """,
                ExpectedOutput = "123g 45s 67c\n1g 2s 50c\n0g 0s 50c",
                MustContain = ["(int Gold, int Silver, int Copper) ToCoins(int copper)", "coins.Gold", "coins.Silver", "coins.Copper"],
                MustNotContain = ["Item1", "123g"],
                Hint = "A gold is 10,000 copper, so copper / 10_000 is the gold. For silver, drop the copper with / 100, then keep what's under a gold with % 100. The copper left is copper % 100.",
                Solution = """
                    int[] purses = [1_234_567, 10_250, 50];

                    foreach (int purse in purses)
                    {
                        var coins = ToCoins(purse);
                        Console.WriteLine($"{coins.Gold}g {coins.Silver}s {coins.Copper}c");
                    }

                    (int Gold, int Silver, int Copper) ToCoins(int copper) =>
                        (copper / 10_000, copper / 100 % 100, copper % 100);
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "How long is the fight?",
                Prompt = """
                    Write `(int Rounds, int Taken) Duel(int yourHit, int foeHealth, int foeHit)`. Each round you hit first; if the foe is still standing (health above 0), it hits back. Count the rounds until it falls, and the health you lose. Print each foe's result using the names. The program should print:

                    ```
                    Grey wolf: 4 rounds, 21 health lost
                    Bandit: 5 rounds, 36 health lost
                    Cave bear: 10 rounds, 135 health lost
                    ```
                    """,
                StarterCode = """
                    (string Name, int Health, int Hit)[] foes = [("Grey wolf", 40, 7), ("Bandit", 60, 9), ("Cave bear", 110, 15)];
                    int yourHit = 12;

                    // For each foe, run the duel and print its result.

                    // Write Duel here.
                    """,
                ExpectedOutput = "Grey wolf: 4 rounds, 21 health lost\nBandit: 5 rounds, 36 health lost\nCave bear: 10 rounds, 135 health lost",
                MustContain = ["(int Rounds, int Taken) Duel(int yourHit, int foeHealth, int foeHit)", ".Rounds", ".Taken"],
                MustNotContain = ["135", "Item1", "Item2"],
                Hint = "In Duel, loop while foeHealth > 0: count a round, take your hit off, and only if the foe is still above 0 add its hit to the health you've lost. Return (rounds, taken).",
                Solution = """
                    (string Name, int Health, int Hit)[] foes = [("Grey wolf", 40, 7), ("Bandit", 60, 9), ("Cave bear", 110, 15)];
                    int yourHit = 12;

                    foreach (var foe in foes)
                    {
                        var result = Duel(yourHit, foe.Health, foe.Hit);
                        Console.WriteLine($"{foe.Name}: {result.Rounds} rounds, {result.Taken} health lost");
                    }

                    (int Rounds, int Taken) Duel(int yourHit, int foeHealth, int foeHit)
                    {
                        int rounds = 0;
                        int taken = 0;
                        while (foeHealth > 0)
                        {
                            rounds++;
                            foeHealth -= yourHit;
                            if (foeHealth > 0)
                            {
                                taken += foeHit;
                            }
                        }
                        return (rounds, taken);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Spend your energy wisely",
                Prompt = """
                    A shade's abilities cost energy. Write `(string Name, int Damage, int Cost) BestAffordable((string Name, int Damage, int Cost)[] options, int energy)`, which returns the most damaging ability you can afford, or `("Rest", 0, 0)` when you can't afford any. Each round, pick one, print the line, pay its cost and regain `regen` energy. After five rounds, print the total damage. The program should print:

                    ```
                    Round 1 | Energy 100 | Eviscerate (26 damage)
                    Round 2 | Energy 55 | Gouge (14 damage)
                    Round 3 | Energy 35 | Gouge (14 damage)
                    Round 4 | Energy 15 | Rest (0 damage)
                    Round 5 | Energy 30 | Quick stab (9 damage)
                    Total damage: 63
                    ```
                    """,
                StarterCode = """
                    (string Name, int Damage, int Cost)[] abilities = [("Quick stab", 9, 20), ("Gouge", 14, 35), ("Eviscerate", 26, 60)];
                    int energy = 100;
                    int regen = 15;

                    // Fight five rounds, choosing the best ability you can afford each time.

                    // Write BestAffordable here.
                    """,
                ExpectedOutput = "Round 1 | Energy 100 | Eviscerate (26 damage)\nRound 2 | Energy 55 | Gouge (14 damage)\nRound 3 | Energy 35 | Gouge (14 damage)\nRound 4 | Energy 15 | Rest (0 damage)\nRound 5 | Energy 30 | Quick stab (9 damage)\nTotal damage: 63",
                MustContain = ["(string Name, int Damage, int Cost) BestAffordable(", "(\"Rest\", 0, 0)"],
                MustNotContain = ["63", "Item1", "Item2", "Item3"],
                Hint = "Start the search with best = (\"Rest\", 0, 0). Replace it with any ability whose Cost is at most your energy and whose Damage beats the best so far. In the loop, var choice = BestAffordable(abilities, energy); keeps the names.",
                Solution = """
                    (string Name, int Damage, int Cost)[] abilities = [("Quick stab", 9, 20), ("Gouge", 14, 35), ("Eviscerate", 26, 60)];
                    int energy = 100;
                    int regen = 15;
                    int total = 0;

                    for (int round = 1; round <= 5; round++)
                    {
                        var choice = BestAffordable(abilities, energy);
                        Console.WriteLine($"Round {round} | Energy {energy} | {choice.Name} ({choice.Damage} damage)");
                        energy = energy - choice.Cost + regen;
                        total += choice.Damage;
                    }
                    Console.WriteLine($"Total damage: {total}");

                    (string Name, int Damage, int Cost) BestAffordable((string Name, int Damage, int Cost)[] options, int energy)
                    {
                        (string Name, int Damage, int Cost) best = ("Rest", 0, 0);
                        foreach (var option in options)
                        {
                            if (option.Cost <= energy && option.Damage > best.Damage)
                            {
                                best = option;
                            }
                        }
                        return best;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.5.d1",
                Prompt = "Should print `Ayla has 90 health.` The compiler says **CS1061**: '(string Name, int Health)' does not contain a definition for 'Heath'.",
                BrokenCode = """
                    (string Name, int Health) hero = ("Ayla", 90);
                    Console.WriteLine($"{hero.Name} has {hero.Heath} health.");
                    """,
                ExpectedOutput = "Ayla has 90 health.",
                Hint = "Compare the name in the WriteLine with the name in the type, letter by letter.",
                Solution = """
                    (string Name, int Health) hero = ("Ayla", 90);
                    Console.WriteLine($"{hero.Name} has {hero.Health} health.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.5.d2",
                Prompt = "Should print `Ayla has 90 health.` The compiler says **CS0029**: Cannot implicitly convert type 'int' to 'string'.",
                BrokenCode = """
                    (string Name, int Health) hero = (Health: 90, Name: "Ayla");
                    Console.WriteLine($"{hero.Name} has {hero.Health} health.");
                    """,
                ExpectedOutput = "Ayla has 90 health.",
                Hint = "Names in a literal are only labels: the values still go in by position. Which value does the type expect first?",
                Solution = """
                    (string Name, int Health) hero = ("Ayla", 90);
                    Console.WriteLine($"{hero.Name} has {hero.Health} health.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.5.d3",
                Prompt = "The save file stores mana first. This should print `Health 90, mana 30`, but prints `Health 30, mana 90`.",
                BrokenCode = """
                    (int Mana, int Health) loaded = (30, 90);
                    (int Health, int Mana) hero = loaded;
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");
                    """,
                ExpectedOutput = "Health 90, mana 30",
                Hint = "Assigning one tuple to another copies by position, whatever the names say. Build the hero from loaded's elements by name.",
                Solution = """
                    (int Mana, int Health) loaded = (30, 90);
                    (int Health, int Mana) hero = (loaded.Health, loaded.Mana);
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "After `(string Name, int Health) hero = (\"Ayla\", 90);`, which of these reads 90?",
                null,
                ["hero.Health", "hero.health", "hero[1]", "hero.Item1"],
                0,
                "Names are case-sensitive, tuples have no square brackets, and Item1 is Ayla. hero.Item2 would also work."),
            new QuizQuestion(
                "What does `Console.WriteLine((Name: \"Ayla\", Level: 3));` print?",
                null,
                ["(Ayla, 3)", "(Name: Ayla, Level: 3)", "Name = Ayla, Level = 3", "Ayla"],
                0,
                "Names are for the compiler only. The value holds just the two values."),
            new QuizQuestion(
                "What names does `var t = (name, level);` give its elements?",
                null,
                ["name and level, borrowed from the variables", "Only Item1 and Item2", "Name and Level", "None: it doesn't compile"],
                0,
                "A tuple built from variables borrows their names, spelling and all. Item1 and Item2 work as well."),
            new QuizQuestion(
                "A `(int Mana, int Health)` is assigned to a `(int Health, int Mana)` variable. What happens?",
                null,
                ["The values are copied by position, so Health gets the mana", "The values are matched up by name", "It doesn't compile", "Both elements become 0"],
                0,
                "Names aren't part of the type. Both are (int, int), so the first value goes first, whatever it's called."),
            new QuizQuestion(
                "Why name the elements of a method's return tuple?",
                null,
                ["So callers read result.Max instead of result.Item2", "It makes the method faster", "It stops callers using var", "Unnamed tuples can't be returned"],
                0,
                "Names make the results explain themselves. With var, the caller gets them automatically."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.5.c1", "Where can tuple element names come from?", "The type, (string Name, int Health); the literal, (Name: \"Ayla\", Health: 90); or the variables it's built from, (name, health)."),
            new RecapCard("1.14.5.c2", "Do names decide how tuple values match up?", "No. Values always go by position. Names are labels for the compiler and don't exist at run time."),
            new RecapCard("1.14.5.c3", "Does Item1 still work on a named tuple?", "Yes. Names are extra labels; Item1, Item2 and the rest are always there."),
            new RecapCard("1.14.5.c4", "How do you make a method's results explain themselves?", "Name the elements of its return type, as in (int Min, int Max) MinMax(int[] values). With var, callers get the names too."),
        ],
    };

    private static LessonContent Deconstruction() => new()
    {
        LessonId = "1.14.6",
        Concept = """
            Reading `range.Min` and `range.Max` is fine, but often you just want each value in a variable of its own. **Deconstruction** unpacks a tuple into separate variables in one statement:

            ```
            var (min, max) = MinMax(hits);
            Console.WriteLine($"From {min} to {max}");
            ```

            Think of unloading a cart at the market. The sacks come off in order and each goes to its own stall: one move, and everything is where you can reach it.

            **Three ways to write it:**

            - New variables with `var`: `var (name, health) = hero;`
            - New variables with their types: `(string name, int health) = hero;`
            - Variables you already have, with no types: `(name, health) = hero;`

            **Matched by position.** The first variable gets the first element, whatever either is called. The tuple's element names don't matter here.

            **Discards.** Write `_` for any element you don't want: `var (_, max) = MinMax(hits);`. A **discard** isn't a variable. The value is thrown away, and you can use `_` as many times as you like.

            **Swapping.** Lesson 1.11.2 swapped two array elements with a spare variable. A tuple does it in one line:

            ```
            (left, right) = (right, left);
            (party[0], party[2]) = (party[2], party[0]);
            ```

            The right side is worked out completely, both values, before anything is stored, so nothing is lost.

            **In a foreach.** Each tuple in an array can be unpacked as the loop takes it: `foreach (var (name, health) in foes)`.

            **Several at once.** `(gold, xp) = (gold + 15, xp + 120);` updates both from their old values. It's neat for two closely related values; for unrelated ones, separate lines read better.

            **Common errors:**

            - **CS8132**: Cannot deconstruct a tuple of '3' elements into '2' variables. Count the elements, and use `_` for the ones you skip.
            - **CS0128**: A local variable or function named 'min' is already defined in this scope, from `var (min, max) = ...` a second time. Leave out `var` to reuse the variables.
            - **CS8129**: No suitable 'Deconstruct' instance or extension method was found, from unpacking something that isn't a tuple, such as an int. Lesson 2.3.7 shows how your own classes can be unpacked.
            """,
        UnderTheHood = """
            **No method call for tuples.** `var (name, health) = hero;` compiles to plain field reads: the compiler keeps `hero` in a hidden variable, then sets `name` from its `Item1` and `health` from its `Item2`. Other types need a method called `Deconstruct`, which the compiler calls with `out` arguments (lesson 2.3.7).

            **Why swapping is safe.** For `(a, b) = (b, a)`, the compiler first works out everything on the right into hidden temporary variables, then assigns them in order. It's the same three steps as a swap with a spare variable, written for you. When the right side is a tuple literal like this, the compiler usually doesn't build a real tuple at all; it just uses the temporaries.

            **Discards aren't stored.** `_` reserves no variable, so the values you skip cost nothing to keep. One catch: if a real variable called `_` exists, `_` in `(_, x) = ...` assigns to it. Never name a variable `_`.

            **Nesting.** Tuples inside tuples unpack in one go: `var (name, (x, y)) = ("Ayla", (3, 4));`.

            **Mixing.** Since C# 10, one deconstruction can declare some variables and reuse others: `(var name, health) = hero;`, where `health` already exists.
            """,
        Examples =
        [
            new WorkedExample(
                "Unpacking a method's results",
                """
                int[] hits = [12, 31, 8, 22];

                var (min, max) = MinMax(hits);
                Console.WriteLine($"Hits from {min} to {max}");

                (int lowest, int highest) = MinMax([40, 25, 61]);
                Console.WriteLine($"The next fight: {lowest} to {highest}");

                (int Min, int Max) MinMax(int[] values)
                {
                    int smallest = values[0];
                    int largest = values[0];
                    foreach (int value in values)
                    {
                        smallest = Math.Min(smallest, value);
                        largest = Math.Max(largest, value);
                    }
                    return (smallest, largest);
                }
                """,
                """
                Two calls, two styles of deconstruction.

                - `var (min, max)` makes two new variables and lets the compiler work out their types: `Hits from 8 to 31`.
                - `(int lowest, int highest)` names the types itself, and picks its own variable names: `The next fight: 25 to 61`.

                The tuple's names, `Min` and `Max`, didn't matter. Values went in by position.
                """),
            new WorkedExample(
                "Swapping without a spare",
                """
                string[] party = ["Ayla", "Bram", "Cora"];
                (party[0], party[2]) = (party[2], party[0]);
                Console.WriteLine(string.Join(", ", party));

                int front = 3;
                int back = 8;
                (front, back) = (back, front);
                Console.WriteLine($"front {front}, back {back}");
                """,
                """
                Both swaps work out the right side first, then store.

                - The first and last heroes trade places: `Cora, Bram, Ayla`.
                - Two plain variables trade values: `front 8, back 3`.

                Try the swap the long way, `front = back; back = front;`. Both end up 8, because front's old value is gone before it can be copied.
                """),
            new WorkedExample(
                "Unpacking in a loop, with discards",
                """
                (string Name, int Health, int Xp)[] foes = [("Grey wolf", 0, 30), ("Bandit", 12, 45), ("Cave bear", 0, 90)];

                int earned = 0;
                foreach (var (name, health, xp) in foes)
                {
                    if (health == 0)
                    {
                        Console.WriteLine($"{name} defeated: +{xp} XP");
                        earned += xp;
                    }
                }
                Console.WriteLine($"Total: {earned} XP");

                var (_, _, bearXp) = foes[2];
                Console.WriteLine($"The bear alone was worth {bearXp}");
                """,
                """
                Each pass of the loop unpacks one foe into three variables.

                - The wolf and the bear are at 0 health: `Grey wolf defeated: +30 XP` and `Cave bear defeated: +90 XP`.
                - The bandit is still standing, so it's skipped: `Total: 120 XP`.
                - The last deconstruction wants only the XP, so the name and health are discarded: `The bear alone was worth 90`.
                """),
            new WorkedExample(
                "Walking the map",
                """
                (int X, int Y) position = (2, 3);
                (int, int)[] moves = [(1, 0), (0, -1), (1, 0)];

                foreach (var (dx, dy) in moves)
                {
                    position = (position.X + dx, position.Y + dy);
                }

                var (x, y) = position;
                Console.WriteLine($"The hero ends at column {x}, row {y}");
                """,
                """
                Each move is a pair: how far to go across, and how far down.

                - Unpacking each move into `dx` and `dy` keeps the arithmetic readable.
                - The position goes (2, 3), (3, 3), (3, 2), (4, 2).
                - Unpacking the final position prints `The hero ends at column 4, row 2`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int a = 1;
                int b = 2;
                (a, b) = (b, a);
                Console.WriteLine($"{a} {b}");
                """,
                "What does this print?",
                ["2 1", "1 2", "2 2", "1 1"],
                0,
                "The right side is worked out first, (2, 1), and then stored, so the values swap."),
            new PredictQuestion(
                """
                var (_, second, _) = (10, 20, 30);
                Console.WriteLine(second);
                """,
                "What does this print?",
                ["20", "10", "30", "Nothing: _ can't be used twice"],
                0,
                "Each _ discards one element, so second gets the middle one. Discards can be used as often as you like."),
            new PredictQuestion(
                """
                var (x, y) = (1, 2, 3);
                Console.WriteLine(x + y);
                """,
                "What happens?",
                ["Error CS8132: three elements don't fit two variables", "It prints 3, and the 3 is dropped", "It prints 5", "It prints 6"],
                0,
                "Deconstruction needs one variable, or one _, for every element."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Unpack the hero",
                Prompt = "Unpack `hero` into two new variables with `var (name, level) = hero;`, then print them, so the program prints `Ayla is level 5`.",
                StarterCode = """
                    (string Name, int Level) hero = ("Ayla", 5);

                    // Unpack the hero into name and level, then print them.
                    """,
                ExpectedOutput = "Ayla is level 5",
                MustContain = ["var (name, level) = hero;"],
                MustNotContain = ["hero.Name", "hero.Level", "Item1", "level 5"],
                Hint = "After the deconstruction, name and level are ordinary variables: {name} is level {level}.",
                Solution = """
                    (string Name, int Level) hero = ("Ayla", 5);

                    var (name, level) = hero;
                    Console.WriteLine($"{name} is level {level}");
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Swap the guards",
                Prompt = "Print the two guards, swap them with one tuple assignment, and print them again. The program should print `Bram | Cora` and then `Cora | Bram`.",
                StarterCode = """
                    string left = "Bram";
                    string right = "Cora";

                    // Print them, swap them in one line, then print them again.
                    """,
                ExpectedOutput = "Bram | Cora\nCora | Bram",
                MustContain = ["(left, right) = (right, left);"],
                MustNotContain = ["Cora | Bram"],
                Hint = "Print with $\"{left} | {right}\" before and after the swap.",
                Solution = """
                    string left = "Bram";
                    string right = "Cora";

                    Console.WriteLine($"{left} | {right}");
                    (left, right) = (right, left);
                    Console.WriteLine($"{left} | {right}");
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Only the total",
                Prompt = "`Stats` returns three values, but you only need the total. Deconstruct its result with discards for the first two, `var (_, _, total) = Stats(hits);`, and print `Total damage: 73`.",
                StarterCode = """
                    int[] hits = [12, 31, 8, 22];

                    // Take only the total from Stats, and print it.

                    (int Min, int Max, int Total) Stats(int[] values)
                    {
                        int lowest = values[0];
                        int highest = values[0];
                        int sum = 0;
                        foreach (int value in values)
                        {
                            lowest = Math.Min(lowest, value);
                            highest = Math.Max(highest, value);
                            sum += value;
                        }
                        return (lowest, highest, sum);
                    }
                    """,
                ExpectedOutput = "Total damage: 73",
                MustContain = ["var (_, _, total) = Stats(hits);"],
                MustNotContain = [".Total", "Item3", "73"],
                Hint = "The statements go above the method. After the deconstruction, total is a plain int.",
                Solution = """
                    int[] hits = [12, 31, 8, 22];

                    var (_, _, total) = Stats(hits);
                    Console.WriteLine($"Total damage: {total}");

                    (int Min, int Max, int Total) Stats(int[] values)
                    {
                        int lowest = values[0];
                        int highest = values[0];
                        int sum = 0;
                        foreach (int value in values)
                        {
                            lowest = Math.Min(lowest, value);
                            highest = Math.Max(highest, value);
                            sum += value;
                        }
                        return (lowest, highest, sum);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The price list",
                Prompt = "Rewrite the loop so it unpacks each item as it goes, `foreach (var (name, price) in stock)`, and uses `name` and `price` instead of `Item1` and `Item2`. The output stays the same.",
                StarterCode = """
                    (string, int)[] stock = [("Healing draught", 12), ("Rope", 3), ("Lantern", 8)];

                    foreach ((string, int) item in stock)
                    {
                        Console.WriteLine($"{item.Item1}: {item.Item2} gold");
                    }
                    """,
                ExpectedOutput = "Healing draught: 12 gold\nRope: 3 gold\nLantern: 8 gold",
                MustContain = ["foreach (var (name, price) in stock)"],
                MustNotContain = ["Item1", "Item2"],
                Hint = "Replace (string, int) item with var (name, price), then use the two variables in the WriteLine.",
                Solution = """
                    (string, int)[] stock = [("Healing draught", 12), ("Rope", 3), ("Lantern", 8)];

                    foreach (var (name, price) in stock)
                    {
                        Console.WriteLine($"{name}: {price} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The leader drops back",
                Prompt = "After each fight, the party's leader moves to the back and everyone else steps up one place. Do it by swapping neighbours with tuple assignments in a loop: places 0 and 1, then 1 and 2, then 2 and 3. Then print the party with `string.Join(\", \", party)`, so the program prints `Bram, Cora, Dain, Ayla`.",
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cora", "Dain"];

                    // Swap neighbours along the party, then print it.
                    """,
                ExpectedOutput = "Bram, Cora, Dain, Ayla",
                MustContain = [") = (party["],
                MustNotContain = ["temp", "Cora, Dain"],
                Hint = "A for loop from i = 0 while i < party.Length - 1, swapping party[i] and party[i + 1]. The leader is carried one place further back on every pass.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cora", "Dain"];

                    for (int i = 0; i < party.Length - 1; i++)
                    {
                        (party[i], party[i + 1]) = (party[i + 1], party[i]);
                    }
                    Console.WriteLine(string.Join(", ", party));
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Growing packs",
                Prompt = "Each spring, the number of wolf packs in the Thornwood is the last two springs' numbers added together. Start with `previous = 0` and `current = 1`, and step both at once with `(previous, current) = (current, previous + current);`. Store the first ten values of `current` in `springs`, so the program prints `1, 1, 2, 3, 5, 8, 13, 21, 34, 55`.",
                StarterCode = """
                    int[] springs = new int[10];
                    int previous = 0;
                    int current = 1;

                    // Fill springs with the first ten values of current, stepping with one tuple assignment.

                    Console.WriteLine(string.Join(", ", springs));
                    """,
                ExpectedOutput = "1, 1, 2, 3, 5, 8, 13, 21, 34, 55",
                MustContain = ["(previous, current) = (current, previous + current);"],
                MustNotContain = ["55", "34"],
                Hint = "In a for loop over springs, store current first, then step. The right side uses the old values of both, so no spare variable is needed.",
                Solution = """
                    int[] springs = new int[10];
                    int previous = 0;
                    int current = 1;

                    for (int i = 0; i < springs.Length; i++)
                    {
                        springs[i] = current;
                        (previous, current) = (current, previous + current);
                    }

                    Console.WriteLine(string.Join(", ", springs));
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The nearest foe",
                Prompt = """
                    Unpack the hero's position with `var (heroX, heroY) = hero;`. Then unpack each foe in the loop with `foreach (var (name, x, y) in foes)`, and print how many steps away it is: the difference in X plus the difference in Y, each made positive with `Math.Abs`. Finally, print the nearest. The program should print:

                    ```
                    Bandit: 5 steps
                    Grey wolf: 3 steps
                    Ghoul: 5 steps
                    Nearest: Grey wolf
                    ```
                    """,
                StarterCode = """
                    (int X, int Y) hero = (4, 4);
                    (string Name, int X, int Y)[] foes = [("Bandit", 1, 2), ("Grey wolf", 5, 6), ("Ghoul", 9, 4)];

                    // Print each foe's distance, then the nearest.
                    """,
                ExpectedOutput = "Bandit: 5 steps\nGrey wolf: 3 steps\nGhoul: 5 steps\nNearest: Grey wolf",
                MustContain = ["var (heroX, heroY) = hero;", "foreach (var (name, x, y) in foes)"],
                MustNotContain = ["Item", "hero.X", "Nearest: Grey"],
                Hint = "Keep the nearest so far in two variables, starting the steps at int.MaxValue. When a foe is closer, update both at once: (nearest, nearestSteps) = (name, steps);",
                Solution = """
                    (int X, int Y) hero = (4, 4);
                    (string Name, int X, int Y)[] foes = [("Bandit", 1, 2), ("Grey wolf", 5, 6), ("Ghoul", 9, 4)];

                    var (heroX, heroY) = hero;
                    string nearest = "";
                    int nearestSteps = int.MaxValue;

                    foreach (var (name, x, y) in foes)
                    {
                        int steps = Math.Abs(x - heroX) + Math.Abs(y - heroY);
                        Console.WriteLine($"{name}: {steps} steps");
                        if (steps < nearestSteps)
                        {
                            (nearest, nearestSteps) = (name, steps);
                        }
                    }
                    Console.WriteLine($"Nearest: {nearest}");
                    """,
            },
            new Exercise
            {
                Id = "1.14.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Who goes first?",
                Prompt = """
                    Sort the fighters by initiative, highest first, with a **bubble sort**: walk along the array comparing each fighter with the next, and swap the pair with one tuple assignment when they're in the wrong order. Repeat the walk until the whole array is sorted. Then print the turn order, unpacking each fighter with `var (name, initiative) = order[i];`. The program should print:

                    ```
                    1. Wolf (17)
                    2. Ayla (14)
                    3. Bandit (12)
                    4. Bram (9)
                    ```
                    """,
                StarterCode = """
                    (string Name, int Initiative)[] order = [("Ayla", 14), ("Wolf", 17), ("Bram", 9), ("Bandit", 12)];

                    // Sort the fighters, highest initiative first, then print the turn order.
                    """,
                ExpectedOutput = "1. Wolf (17)\n2. Ayla (14)\n3. Bandit (12)\n4. Bram (9)",
                MustContain = [") = (order[", "var (name, initiative) = order["],
                MustNotContain = ["Array.Sort", "Sort(", "Item1", "Item2"],
                Hint = "Two nested for loops (lesson 1.8.6). The outer one repeats the walk Length - 1 times; the inner one compares order[i].Initiative with order[i + 1].Initiative and swaps when the first is smaller. Each walk carries the smallest left to the end.",
                Solution = """
                    (string Name, int Initiative)[] order = [("Ayla", 14), ("Wolf", 17), ("Bram", 9), ("Bandit", 12)];

                    for (int pass = 0; pass < order.Length - 1; pass++)
                    {
                        for (int i = 0; i < order.Length - 1 - pass; i++)
                        {
                            if (order[i].Initiative < order[i + 1].Initiative)
                            {
                                (order[i], order[i + 1]) = (order[i + 1], order[i]);
                            }
                        }
                    }

                    for (int i = 0; i < order.Length; i++)
                    {
                        var (name, initiative) = order[i];
                        Console.WriteLine($"{i + 1}. {name} ({initiative})");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.6.d1",
                Prompt = "Should print `Ayla is a level 5 Ranger`. The compiler says **CS8132**: Cannot deconstruct a tuple of '3' elements into '2' variables.",
                BrokenCode = """
                    (string, int, string) hero = ("Ayla", 5, "Ranger");
                    var (name, level) = hero;
                    Console.WriteLine($"{name} is a level {level} {heroClass}");
                    """,
                ExpectedOutput = "Ayla is a level 5 Ranger",
                Hint = "The tuple has three elements, so the deconstruction needs three variables. The WriteLine already expects the third one's name.",
                Solution = """
                    (string, int, string) hero = ("Ayla", 5, "Ranger");
                    var (name, level, heroClass) = hero;
                    Console.WriteLine($"{name} is a level {level} {heroClass}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.6.d2",
                Prompt = "Swapping the front and back of the line should print `Bram, Ayla`, but it prints `Bram, Bram`.",
                BrokenCode = """
                    string front = "Ayla";
                    string back = "Bram";

                    front = back;
                    back = front;

                    Console.WriteLine($"{front}, {back}");
                    """,
                ExpectedOutput = "Bram, Ayla",
                Hint = "By the second assignment, front's old value is already gone. Swap both at once with a tuple.",
                Solution = """
                    string front = "Ayla";
                    string back = "Bram";

                    (front, back) = (back, front);

                    Console.WriteLine($"{front}, {back}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.6.d3",
                Prompt = "Should print `3-9` and then `2-12`. The compiler says **CS0128**: A local variable or function named 'min' is already defined in this scope.",
                BrokenCode = """
                    var (min, max) = MinMax([3, 9, 4]);
                    Console.WriteLine($"{min}-{max}");

                    var (min, max) = MinMax([12, 2, 7]);
                    Console.WriteLine($"{min}-{max}");

                    (int Min, int Max) MinMax(int[] values)
                    {
                        int smallest = values[0];
                        int largest = values[0];
                        foreach (int value in values)
                        {
                            smallest = Math.Min(smallest, value);
                            largest = Math.Max(largest, value);
                        }
                        return (smallest, largest);
                    }
                    """,
                ExpectedOutput = "3-9\n2-12",
                Hint = "var declares new variables. The second time, min and max already exist, so assign to them without var.",
                Solution = """
                    var (min, max) = MinMax([3, 9, 4]);
                    Console.WriteLine($"{min}-{max}");

                    (min, max) = MinMax([12, 2, 7]);
                    Console.WriteLine($"{min}-{max}");

                    (int Min, int Max) MinMax(int[] values)
                    {
                        int smallest = values[0];
                        int largest = values[0];
                        foreach (int value in values)
                        {
                            smallest = Math.Min(smallest, value);
                            largest = Math.Max(largest, value);
                        }
                        return (smallest, largest);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `(a, b) = (b, a);` do?",
                null,
                ["Swaps the values of a and b", "Sets both to b", "Sets both to a", "Nothing: it doesn't compile"],
                0,
                "The right side is worked out completely before anything is stored, so neither value is lost."),
            new QuizQuestion(
                "What is `_` in `var (_, max) = MinMax(hits);`?",
                null,
                ["A discard: the first value is thrown away", "A variable called _", "The minimum, kept for later", "An error: every value needs a name"],
                0,
                "A discard marks an element you don't need. It isn't a variable, and you can use it more than once."),
            new QuizQuestion(
                "How does deconstruction decide which value goes in which variable?",
                null,
                ["By position: first to first, second to second", "By matching variable names to element names", "Alphabetically", "By type"],
                0,
                "Element names are ignored. The first variable always gets the first element."),
            new QuizQuestion(
                "`min` and `max` already exist. How do you deconstruct into them again?",
                null,
                ["(min, max) = MinMax(other);", "var (min, max) = MinMax(other);", "(int min, int max) = MinMax(other);", "min, max = MinMax(other);"],
                0,
                "With var or types, you'd declare them a second time (CS0128). Without, it assigns to the variables you have."),
            new QuizQuestion(
                "What happens with `var (x, y) = (1, 2, 3);`?",
                null,
                ["Error CS8132: 3 elements don't fit 2 variables", "x is 1, y is 2, and 3 is dropped", "y gets (2, 3)", "x is 1 and y is 3"],
                0,
                "Every element needs a variable or a discard: var (x, y, _) would keep the first two."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.6.c1", "What is deconstruction?", "Unpacking a tuple into separate variables in one statement, such as var (name, health) = hero; Values go by position."),
            new RecapCard("1.14.6.c2", "How do you swap two variables in one line?", "(a, b) = (b, a); The right side is worked out completely before anything is stored."),
            new RecapCard("1.14.6.c3", "What does _ do in a deconstruction?", "It's a discard: that element is thrown away. var (_, max) = MinMax(hits); keeps only the maximum."),
            new RecapCard("1.14.6.c4", "How do you unpack each tuple in a foreach?", "foreach (var (name, health) in foes) gives you name and health as separate variables on each pass."),
        ],
    };

    private static LessonContent TuplesVsYourOwnTypes() => new()
    {
        LessonId = "1.14.7",
        Concept = """
            You now have two ways to group values: a tuple, made on the spot, and a type of your own, declared once with a name. So far your own types are enums; classes arrive in unit 2.1 and records in unit 2.9. This lesson is about choosing between them.

            Think of a sticky note and a printed form. A sticky note is perfect for "rope, lantern, 3 torches": quick, and thrown away tomorrow. Nobody runs a guild's accounts on sticky notes, though. A form has a title, labelled boxes and rules about what goes in them, and everyone fills it in the same way. Tuples are sticky notes; types are forms.

            **A tuple fits when:**

            - A method returns two or three values, especially a small helper inside your program: `(int Min, int Max)`, `(int Quotient, int Remainder)`.
            - Values travel together for a moment inside one method: a swap, a pair in a loop.
            - The pair is obvious from its shape: `(int X, int Y)` on a map.

            **A type of your own fits when:**

            - **The same shape turns up in many places.** Writing `(string Name, int Health, int Hit)` in ten method signatures means ten places to change when foes gain armour. A type is defined once.
            - **There are more than about three values.** By the fourth, positions blur and calls are easy to get wrong.
            - **The values have rules or behaviour.** Health should never go above the maximum, and taking damage is an action. A tuple can't enforce or do anything; classes can (unit 2.1).
            - **Meaning matters more than shape.** `(int Health, int Mana)` and `(int Mana, int Health)` are the same type to C#, so one can be assigned to the other and the values silently swap meaning (lesson 1.14.5). Two types with different names can't be mixed up.
            - **A value is one of a few cases.** A tuple holding `"poison"` or `"burn"` as a string is an enum waiting to happen: `(StatusEffect Effect, int Turns)`.

            **One row, not parallel arrays.** Before tuples, a list of foes meant one array of names and another of health, kept in step by index. That works until someone adds to one and forgets the other, or swaps two names but not their health. An array of tuples keeps each row together: `(string Name, int Health)[] foes`.

            **A first look ahead.** Unit 2.9 brings **records**, a type of your own in a single line:

            ```
            record Foe(string Name, int Health, int Hit);
            ```

            A `Foe` has named parts like a named tuple, but it's a real type with its own name, so a `Foe` can never be passed where a `Hero` is wanted. Until then, tuples and enums are your tools, and they work well together.

            **Common mistakes:**

            - Tuples with four, five or six elements, passed from method to method.
            - Copying a tuple into one with the same types but differently ordered names, which compiles and swaps the meaning.
            - Strings or bools in a tuple that really mean "which of a few cases". Use an enum, or a flags enum for yes-or-no facts.
            - Parallel arrays that drift out of step and crash with an **IndexOutOfRangeException**.
            """,
        UnderTheHood = """
            **Structural and nominal.** Tuple types are **structural**: C# treats two tuple types as the same when their element types match, in order. Every `(int, int)` is `ValueTuple<int, int>`, whatever its names say. Your own types are **nominal**: two types are the same only if they're the same declaration. `enum Rarity` and `enum Tier` with identical members are still two types, and assigning one to the other without a cast is a compile error.

            **What a record line generates.** `record Foe(string Name, int Health, int Hit);` makes the compiler write a whole class for you: a constructor taking the three values, properties to read them, an `==` that compares the values, a `ToString` that prints `Foe { Name = Grey wolf, Health = 40, Hit = 7 }`, and a `Deconstruct` method, so `var (name, health, hit) = wolf;` still works. Lessons 2.9.4 and 2.9.5 take it apart.

            **Copying costs.** A tuple is a struct, so passing one copies every element. Two or three ints is nothing. A dozen values copied into every call starts to add up, which is another reason big groups become types. Unit 2.9 explains when a struct or a class is the better home.

            **Changing your mind later.** Turning a tuple into a type is easy while the tuple stays inside one method or one helper. Once it's in every signature, each one has to change. That's why tuples suit private helpers better than the parts of a program that other code depends on.

            **What .NET does.** The .NET libraries rarely return tuples, mostly for small, obvious pairs such as `Math.DivRem`'s quotient and remainder. Almost everything else is a named type, because a library is read by thousands of people who weren't there when it was written.
            """,
        Examples =
        [
            new WorkedExample(
                "One row per foe",
                """
                string[] names = ["Bandit", "Grey wolf", "Cave bear"];
                int[] healths = [65, 40, 110];

                (names[0], names[2]) = (names[2], names[0]);
                (healths[0], healths[2]) = (healths[2], healths[0]);
                Console.WriteLine($"Parallel arrays: {names[0]} has {healths[0]}");

                (string Name, int Health)[] foes = [("Bandit", 65), ("Grey wolf", 40), ("Cave bear", 110)];
                (foes[0], foes[2]) = (foes[2], foes[0]);
                Console.WriteLine($"One array: {foes[0].Name} has {foes[0].Health}");
                """,
                """
                Both versions move the bear to the front, and both print the bear with 110 health.

                - With **parallel arrays**, a name and its health live in different arrays, so every move takes two swaps. Delete the second swap and run it: the bear now has the bandit's 65 health, and nothing warns you.
                - With **one array of tuples**, each foe's name and health are one element, so one swap moves the whole row.
                """),
            new WorkedExample(
                "Same shape, different meaning",
                """
                (int Health, int Mana) hero = (90, 30);
                (int Mana, int Health) potion = (25, 0);

                hero = (hero.Health + potion.Health, hero.Mana + potion.Mana);
                Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");

                (int Health, int Mana) careless = potion;
                Console.WriteLine($"Copied without care: health {careless.Health}, mana {careless.Mana}");
                """,
                """
                A mana potion is written mana first. Used by name, it works; copied whole, it doesn't.

                - Adding element by element, using the names, gives `Health 90, mana 55`.
                - Assigning the whole potion copies by position, so its 25 mana lands in `Health`: `Copied without care: health 25, mana 0`.

                It compiles because both are `(int, int)`. Two types of your own, `Hero` and `Potion`, could never be confused like this.
                """),
            new WorkedExample(
                "An enum inside a tuple",
                """
                (StatusEffect Effect, int Turns)[] effects = [(StatusEffect.Poisoned, 3), (StatusEffect.Burning, 2), (StatusEffect.Poisoned, 2)];

                int poisonTurns = 0;
                foreach (var (effect, turns) in effects)
                {
                    Console.WriteLine($"{effect} for {turns} turns");
                    if (effect == StatusEffect.Poisoned)
                    {
                        poisonTurns += turns;
                    }
                }
                Console.WriteLine($"Poisoned for {poisonTurns} turns in all");

                enum StatusEffect
                {
                    None,
                    Poisoned,
                    Burning,
                }
                """,
                """
                The tuple carries a type of your own: each effect is an enum, not a string.

                - Each line prints the enum's name and the turns: `Poisoned for 3 turns`, `Burning for 2 turns` and `Poisoned for 2 turns`.
                - The comparison can't be misspelt, so both poisons count: `Poisoned for 5 turns in all`.

                With strings, `"poison"` and `"Poison"` would be different, and one would quietly be missed.
                """),
            new WorkedExample(
                "A first look at a record",
                """
                Foe[] foes = [new Foe("Grey wolf", 40, 7), new Foe("Cave bear", 110, 15)];

                foreach (Foe foe in foes)
                {
                    Console.WriteLine($"{foe.Name}: {foe.Health} health, hits for {foe.Hit}");
                }
                Console.WriteLine(foes[0]);

                var (name, health, hit) = foes[1];
                Console.WriteLine($"Unpacked: {name}, {health}, {hit}");

                record Foe(string Name, int Health, int Hit);
                """,
                """
                A preview of unit 2.9: one line at the bottom declares a type called `Foe`.

                - `new Foe("Grey wolf", 40, 7)` makes one, much like a tuple literal with a name in front. Lesson 2.1.3 explains `new`.
                - Its parts read like a named tuple's: `Grey wolf: 40 health, hits for 7`, then the bear.
                - Printing it shows its type and every part by name: `Foe { Name = Grey wolf, Health = 40, Hit = 7 }`.
                - It still deconstructs: `Unpacked: Cave bear, 110, 15`.

                The difference is the name. A method that takes a `Foe` can't be handed a hero's tuple by mistake.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                (int Health, int Mana) hero = (80, 20);
                (int Mana, int Health) saved = hero;
                Console.WriteLine(saved.Health);
                """,
                "What does this print?",
                ["20", "80", "Nothing: the names don't match", "(80, 20)"],
                0,
                "Both are (int, int), so the copy goes by position: saved.Mana gets 80 and saved.Health gets 20."),
            new PredictQuestion(
                """
                string[] names = ["Wolf", "Bear"];
                int[] health = [40];
                Console.WriteLine($"{names[1]}: {health[1]}");
                """,
                "What happens?",
                ["It crashes with an IndexOutOfRangeException", "It prints Bear: 0", "It prints Bear: 40", "It prints Bear:"],
                0,
                "The two arrays have drifted out of step. health has no element 1, so reading it crashes."),
            new PredictQuestion(
                """
                (string Name, int Health)[] foes = [("Wolf", 40), ("Bear", 110)];
                (foes[0], foes[1]) = (foes[1], foes[0]);
                Console.WriteLine(foes[0]);
                """,
                "What does this print?",
                ["(Bear, 110)", "(Wolf, 40)", "(Bear, 40)", "(Wolf, 110)"],
                0,
                "Each element is a whole row, so the swap moves the name and the health together."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.14.7.e1",
                Tier = ExerciseTier.Core,
                Title = "One array, not two",
                Prompt = """
                    The shop keeps its names and prices in two arrays that could drift apart. Replace them with one array, `(string Name, int Price)[] stock`, and print it with a `foreach`. The output stays:

                    ```
                    Whetstone: 2 gold
                    Bedroll: 5 gold
                    Tinderbox: 1 gold
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Whetstone", "Bedroll", "Tinderbox"];
                    int[] prices = [2, 5, 1];

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]}: {prices[i]} gold");
                    }
                    """,
                ExpectedOutput = "Whetstone: 2 gold\nBedroll: 5 gold\nTinderbox: 1 gold",
                MustContain = ["(string Name, int Price)[] stock", "foreach"],
                MustNotContain = ["string[]", "int[]"],
                Hint = "Each row becomes a tuple literal: (\"Whetstone\", 2). Then foreach (var (name, price) in stock) unpacks each row.",
                Solution = """
                    (string Name, int Price)[] stock = [("Whetstone", 2), ("Bedroll", 5), ("Tinderbox", 1)];

                    foreach (var (name, price) in stock)
                    {
                        Console.WriteLine($"{name}: {price} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e2",
                Tier = ExerciseTier.Core,
                Title = "No more out parameters",
                Prompt = "`Count` hands back two results through `out` parameters. Change it to return a named tuple, `(int Hits, int Misses) Count(int[] values, int needed)`, and unpack the result with `var (hits, misses) = Count(rolls, 10);`. The output stays `3 hits, 2 misses`.",
                StarterCode = """
                    int[] rolls = [14, 3, 18, 9, 20];

                    Count(rolls, 10, out int hits, out int misses);
                    Console.WriteLine($"{hits} hits, {misses} misses");

                    void Count(int[] values, int needed, out int hitCount, out int missCount)
                    {
                        hitCount = 0;
                        missCount = 0;
                        foreach (int value in values)
                        {
                            if (value >= needed)
                            {
                                hitCount++;
                            }
                            else
                            {
                                missCount++;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "3 hits, 2 misses",
                MustContain = ["(int Hits, int Misses) Count(int[] values, int needed)", "var (hits, misses) = Count(rolls, 10);"],
                MustNotContain = ["out "],
                Hint = "Inside Count, declare the two counters as ordinary local variables and finish with return (hitCount, missCount);",
                Solution = """
                    int[] rolls = [14, 3, 18, 9, 20];

                    var (hits, misses) = Count(rolls, 10);
                    Console.WriteLine($"{hits} hits, {misses} misses");

                    (int Hits, int Misses) Count(int[] values, int needed)
                    {
                        int hitCount = 0;
                        int missCount = 0;
                        foreach (int value in values)
                        {
                            if (value >= needed)
                            {
                                hitCount++;
                            }
                            else
                            {
                                missCount++;
                            }
                        }
                        return (hitCount, missCount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Which effect?",
                Prompt = "The third effect is spelt `Poison`, so it's missed and this prints `Poisoned for 3 turns`. Declare `enum StatusEffect` with `Poisoned` and `Burning`, change the tuple type to `(StatusEffect Effect, int Turns)`, and compare with `StatusEffect.Poisoned`, so a typo can't compile. The program should print `Poisoned for 4 turns`.",
                StarterCode = """
                    (string Effect, int Turns)[] effects = [("poison", 3), ("burn", 2), ("Poison", 1)];

                    int poisonTurns = 0;
                    foreach (var (effect, turns) in effects)
                    {
                        if (effect == "poison")
                        {
                            poisonTurns += turns;
                        }
                    }
                    Console.WriteLine($"Poisoned for {poisonTurns} turns");
                    """,
                ExpectedOutput = "Poisoned for 4 turns",
                MustContain = ["enum StatusEffect", "(StatusEffect Effect, int Turns)[] effects", "== StatusEffect.Poisoned"],
                MustNotContain = ["\"poison\"", "\"Poison\"", "\"burn\""],
                Hint = "Each literal becomes (StatusEffect.Poisoned, 3) and so on. The enum goes at the bottom of the file.",
                Solution = """
                    (StatusEffect Effect, int Turns)[] effects = [(StatusEffect.Poisoned, 3), (StatusEffect.Burning, 2), (StatusEffect.Poisoned, 1)];

                    int poisonTurns = 0;
                    foreach (var (effect, turns) in effects)
                    {
                        if (effect == StatusEffect.Poisoned)
                        {
                            poisonTurns += turns;
                        }
                    }
                    Console.WriteLine($"Poisoned for {poisonTurns} turns");

                    enum StatusEffect
                    {
                        Poisoned,
                        Burning,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Three yes-or-no facts",
                Prompt = "A tuple of bools is a flags enum in disguise. Replace it with a `[Flags] enum Status` (`None = 0`, `Poisoned = 1`, `Burning = 2`, `Stunned = 4`), and make `effects` hold `Status.Poisoned | Status.Stunned`. The program should print `Effects: Poisoned, Stunned`.",
                StarterCode = """
                    (bool Poisoned, bool Burning, bool Stunned) effects = (true, false, true);

                    Console.WriteLine($"Effects: {effects}");
                    """,
                ExpectedOutput = "Effects: Poisoned, Stunned",
                MustContain = ["[Flags]", "Status.Poisoned | Status.Stunned"],
                MustNotContain = ["bool", "\"Poisoned"],
                Hint = "Lesson 1.14.3: [Flags] above the enum, a power of two for each member, and | to combine them.",
                Solution = """
                    Status effects = Status.Poisoned | Status.Stunned;

                    Console.WriteLine($"Effects: {effects}");

                    [Flags]
                    enum Status
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Steps on the map",
                Prompt = """
                    Declare `enum Direction` with `North`, `East`, `South` and `West`. Write `(int X, int Y) Step((int X, int Y) start, Direction direction)` as a switch expression: North takes 1 from Y, South adds 1 to Y, East adds 1 to X and West takes 1 from X, with a `_` arm that stays put. Walk the path from `(2, 2)`, printing each step. The program should print:

                    ```
                    North to (2, 1)
                    North to (2, 0)
                    East to (3, 0)
                    South to (3, 1)
                    East to (4, 1)
                    ```
                    """,
                StarterCode = """
                    (int X, int Y) position = (2, 2);
                    Direction[] path = [Direction.North, Direction.North, Direction.East, Direction.South, Direction.East];

                    // Walk the path, printing each step.

                    // Write Step here, then declare the Direction enum.
                    """,
                ExpectedOutput = "North to (2, 1)\nNorth to (2, 0)\nEast to (3, 0)\nSouth to (3, 1)\nEast to (4, 1)",
                MustContain = ["enum Direction", "(int X, int Y) Step((int X, int Y) start, Direction direction)", "Direction.North =>"],
                MustNotContain = ["(2, 1)", "(3, 0)", "(4, 1)"],
                Hint = "Each arm returns a new tuple: Direction.North => (start.X, start.Y - 1). In the loop, position = Step(position, direction); then print {direction} and {position}.",
                Solution = """
                    (int X, int Y) position = (2, 2);
                    Direction[] path = [Direction.North, Direction.North, Direction.East, Direction.South, Direction.East];

                    foreach (Direction direction in path)
                    {
                        position = Step(position, direction);
                        Console.WriteLine($"{direction} to {position}");
                    }

                    (int X, int Y) Step((int X, int Y) start, Direction direction) => direction switch
                    {
                        Direction.North => (start.X, start.Y - 1),
                        Direction.East => (start.X + 1, start.Y),
                        Direction.South => (start.X, start.Y + 1),
                        Direction.West => (start.X - 1, start.Y),
                        _ => start,
                    };

                    enum Direction
                    {
                        North,
                        East,
                        South,
                        West,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rebuild the quest log",
                Prompt = """
                    The quest log is three parallel arrays, with each status as a string. Rebuild it as one array, `(string Title, QuestStatus Status, int Xp)[] log`, with `enum QuestStatus` (`NotStarted`, `Active` and `Completed`). The statuses map across: `done` is Completed, `active` is Active and `new` is NotStarted. Print each quest, adding the XP for completed ones, then the total earned. The program should print:

                    ```
                    The drowned bell: Completed (+120 XP)
                    Wolves at the mill: Active
                    A letter for Hesk: NotStarted
                    Bones in the barrow: Completed (+80 XP)
                    Earned: 200 XP
                    ```
                    """,
                StarterCode = """
                    string[] titles = ["The drowned bell", "Wolves at the mill", "A letter for Hesk", "Bones in the barrow"];
                    string[] statuses = ["done", "active", "new", "done"];
                    int[] xp = [120, 60, 45, 80];

                    for (int i = 0; i < titles.Length; i++)
                    {
                        Console.WriteLine($"{titles[i]}: {statuses[i]}");
                    }
                    """,
                ExpectedOutput = "The drowned bell: Completed (+120 XP)\nWolves at the mill: Active\nA letter for Hesk: NotStarted\nBones in the barrow: Completed (+80 XP)\nEarned: 200 XP",
                MustContain = ["(string Title, QuestStatus Status, int Xp)[] log", "enum QuestStatus", "== QuestStatus.Completed"],
                MustNotContain = ["string[]", "\"done\"", "200"],
                Hint = "Write one tuple literal per quest, such as (\"The drowned bell\", QuestStatus.Completed, 120). Unpack each in the foreach, and add the XP to a running total only when the status is Completed.",
                Solution = """
                    (string Title, QuestStatus Status, int Xp)[] log =
                    [
                        ("The drowned bell", QuestStatus.Completed, 120),
                        ("Wolves at the mill", QuestStatus.Active, 60),
                        ("A letter for Hesk", QuestStatus.NotStarted, 45),
                        ("Bones in the barrow", QuestStatus.Completed, 80),
                    ];

                    int earned = 0;
                    foreach (var (title, status, xp) in log)
                    {
                        if (status == QuestStatus.Completed)
                        {
                            Console.WriteLine($"{title}: {status} (+{xp} XP)");
                            earned += xp;
                        }
                        else
                        {
                            Console.WriteLine($"{title}: {status}");
                        }
                    }
                    Console.WriteLine($"Earned: {earned} XP");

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
                Id = "1.14.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Read the dice",
                Prompt = """
                    Write `(int Count, int Sides, int Bonus) ParseDice(string text)`, which splits text like `2d6+3` at `d` and `+` and parses the three numbers. A private helper that hands back three values is exactly where a tuple shines. For each roll, unpack the result with `var (count, sides, bonus)` and print the lowest and highest totals: the lowest is every die showing 1, plus the bonus. The program should print:

                    ```
                    2d6+3: 5 to 15
                    1d20+0: 1 to 20
                    4d4+2: 6 to 18
                    ```
                    """,
                StarterCode = """
                    string[] dice = ["2d6+3", "1d20+0", "4d4+2"];

                    // For each, parse it and print the lowest and highest totals.

                    // Write ParseDice here.
                    """,
                ExpectedOutput = "2d6+3: 5 to 15\n1d20+0: 1 to 20\n4d4+2: 6 to 18",
                MustContain = ["(int Count, int Sides, int Bonus) ParseDice(string text)", "var (count, sides, bonus) = ParseDice("],
                MustNotContain = ["5 to 15", "18"],
                Hint = "text.Split('d', '+') splits at either character (lesson 1.12.4), giving three pieces to int.Parse. The lowest total is count + bonus, and the highest is count * sides + bonus.",
                Solution = """
                    string[] dice = ["2d6+3", "1d20+0", "4d4+2"];

                    foreach (string roll in dice)
                    {
                        var (count, sides, bonus) = ParseDice(roll);
                        Console.WriteLine($"{roll}: {count + bonus} to {count * sides + bonus}");
                    }

                    (int Count, int Sides, int Bonus) ParseDice(string text)
                    {
                        string[] parts = text.Split('d', '+');
                        return (int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]));
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.14.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bag report",
                Prompt = """
                    Each item in the bag is `(string Name, Rarity Rarity, int Value)`: three values, about as many as a tuple should hold. Write `(int Count, int Value) Summary(...)`, which counts the items of one rarity and adds up their value, and `MostValuable(...)`, which returns the most valuable item. Loop over `Enum.GetValues<Rarity>()`, printing a line only for the rarities you have, with `item` for one and `items` for more. Then print the totals, and the most valuable item, unpacked with deconstruction. The program should print:

                    ```
                    Common: 3 items, 14 gold
                    Uncommon: 1 item, 25 gold
                    Rare: 2 items, 180 gold
                    Total: 6 items, 219 gold
                    Most valuable: Emberglass ring (Rare, 120 gold)
                    ```
                    """,
                StarterCode = """
                    (string Name, Rarity Rarity, int Value)[] bag =
                    [
                        ("Wolf pelt", Rarity.Common, 4),
                        ("Iron dagger", Rarity.Common, 6),
                        ("Moonleaf", Rarity.Uncommon, 25),
                        ("Emberglass ring", Rarity.Rare, 120),
                        ("Rope", Rarity.Common, 4),
                        ("Stormglass vial", Rarity.Rare, 60),
                    ];

                    // Print a line for each rarity you have, then the totals and the most valuable item.

                    // Write Summary and MostValuable here.

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Common: 3 items, 14 gold\nUncommon: 1 item, 25 gold\nRare: 2 items, 180 gold\nTotal: 6 items, 219 gold\nMost valuable: Emberglass ring (Rare, 120 gold)",
                MustContain = ["(int Count, int Value) Summary(", "Enum.GetValues<Rarity>()", "MostValuable("],
                MustNotContain = ["219", "180", "Item1"],
                Hint = "Summary takes the bag and one rarity, and loops once, counting and adding the items that match. In the main loop, var (count, value) = Summary(bag, rarity); then skip the line when count is 0. MostValuable is the best-so-far search from lesson 1.14.4.",
                Solution = """
                    (string Name, Rarity Rarity, int Value)[] bag =
                    [
                        ("Wolf pelt", Rarity.Common, 4),
                        ("Iron dagger", Rarity.Common, 6),
                        ("Moonleaf", Rarity.Uncommon, 25),
                        ("Emberglass ring", Rarity.Rare, 120),
                        ("Rope", Rarity.Common, 4),
                        ("Stormglass vial", Rarity.Rare, 60),
                    ];

                    int totalCount = 0;
                    int totalValue = 0;
                    foreach (Rarity rarity in Enum.GetValues<Rarity>())
                    {
                        var (count, value) = Summary(bag, rarity);
                        if (count > 0)
                        {
                            string items = count == 1 ? "item" : "items";
                            Console.WriteLine($"{rarity}: {count} {items}, {value} gold");
                            totalCount += count;
                            totalValue += value;
                        }
                    }
                    Console.WriteLine($"Total: {totalCount} items, {totalValue} gold");

                    var (name, bestRarity, bestValue) = MostValuable(bag);
                    Console.WriteLine($"Most valuable: {name} ({bestRarity}, {bestValue} gold)");

                    (int Count, int Value) Summary((string Name, Rarity Rarity, int Value)[] items, Rarity wanted)
                    {
                        int matches = 0;
                        int worth = 0;
                        foreach (var item in items)
                        {
                            if (item.Rarity == wanted)
                            {
                                matches++;
                                worth += item.Value;
                            }
                        }
                        return (matches, worth);
                    }

                    (string Name, Rarity Rarity, int Value) MostValuable((string Name, Rarity Rarity, int Value)[] items)
                    {
                        var best = items[0];
                        foreach (var item in items)
                        {
                            if (item.Value > best.Value)
                            {
                                best = item;
                            }
                        }
                        return best;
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
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.14.7.d1",
                Prompt = "Someone added the bandit's name but not its health, so this crashes with an **IndexOutOfRangeException**. The bandit has 65 health. Keep each foe's name and health together in one array, so the program prints all three foes.",
                BrokenCode = """
                    string[] names = ["Grey wolf", "Bandit", "Cave bear"];
                    int[] healths = [40, 110];

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]}: {healths[i]}");
                    }
                    """,
                ExpectedOutput = "Grey wolf: 40\nBandit: 65\nCave bear: 110",
                Hint = "With an array of (string Name, int Health) tuples, a name can't be added without its health.",
                Solution = """
                    (string Name, int Health)[] foes = [("Grey wolf", 40), ("Bandit", 65), ("Cave bear", 110)];

                    foreach (var (name, health) in foes)
                    {
                        Console.WriteLine($"{name}: {health}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.7.d2",
                Prompt = "Should print `Completed: 2`, but prints `Completed: 1`, because one status is spelt `Complete`. Replace the status strings with an enum, so a typo can't compile.",
                BrokenCode = """
                    (string Title, string Status)[] quests = [("The drowned bell", "Completed"), ("Wolves at the mill", "Complete")];

                    int done = 0;
                    foreach (var (_, status) in quests)
                    {
                        if (status == "Completed")
                        {
                            done++;
                        }
                    }
                    Console.WriteLine($"Completed: {done}");
                    """,
                ExpectedOutput = "Completed: 2",
                Hint = "Declare enum QuestStatus { NotStarted, Active, Completed } at the bottom, and make the tuple type (string Title, QuestStatus Status).",
                Solution = """
                    (string Title, QuestStatus Status)[] quests = [("The drowned bell", QuestStatus.Completed), ("Wolves at the mill", QuestStatus.Completed)];

                    int done = 0;
                    foreach (var (_, status) in quests)
                    {
                        if (status == QuestStatus.Completed)
                        {
                            done++;
                        }
                    }
                    Console.WriteLine($"Completed: {done}");

                    enum QuestStatus
                    {
                        NotStarted,
                        Active,
                        Completed,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.14.7.d3",
                Prompt = "`LoadHero` returns mana first. This should print `Health 90, mana 30`, but prints `Health 30, mana 90`.",
                BrokenCode = """
                    (int Health, int Mana) hero = LoadHero();
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");

                    (int Mana, int Health) LoadHero() => (30, 90);
                    """,
                ExpectedOutput = "Health 90, mana 30",
                Hint = "The two tuple types match by position, not by name. Let var take the names from LoadHero's return type.",
                Solution = """
                    var hero = LoadHero();
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");

                    (int Mana, int Health) LoadHero() => (30, 90);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is a tuple the right choice?",
                null,
                ["A small helper method returning two or three values", "A hero with a name, health, mana, armour and gold, used everywhere", "Health that must never go above the maximum", "An item's rarity, which is one of five"],
                0,
                "Tuples suit small, short-lived groups. Big shapes used everywhere, values with rules, and one-of-a-few choices want types of their own."),
            new QuizQuestion(
                "Why can `(int Health, int Mana)` and `(int Mana, int Health)` be mixed up?",
                null,
                ["They're the same type, because tuple names aren't part of it", "C# sorts the elements by name", "Tuples can't hold two ints", "They can't: the compiler always catches it"],
                0,
                "Both are (int, int). Assigning one to the other copies by position, and nothing warns you."),
            new QuizQuestion(
                "A tuple holds a string that's always \"poison\", \"burn\" or \"frost\". What's better?",
                null,
                ["An enum for the effect", "A longer string", "A bool for each effect in the tuple", "An int code: 1, 2 or 3"],
                0,
                "An enum makes a typo a compile error and lists the choices as you type."),
            new QuizQuestion(
                "What's the risk of parallel arrays, such as `names` and `healths`?",
                null,
                ["They can drift out of step, so a name gets the wrong health", "They use twice the memory", "foreach can't loop over them", "Arrays of strings can't be swapped"],
                0,
                "Nothing ties names[i] to healths[i] except care. An array of tuples keeps each row together."),
            new QuizQuestion(
                "Which is a sign a tuple should become a type of your own?",
                null,
                ["The same tuple shape appears in many method signatures", "It has exactly two elements", "It's only used inside one method", "It's returned from a private helper"],
                0,
                "A shape repeated everywhere deserves one definition with a name. The others are exactly where tuples shine."),
        ],
        RecapCards =
        [
            new RecapCard("1.14.7.c1", "When is a tuple a good fit?", "Two or three values that travel together briefly: a helper's results, a swap, an obvious pair like (int X, int Y)."),
            new RecapCard("1.14.7.c2", "When should you make a type of your own instead?", "When the shape repeats in many places, has more than about three values, needs rules or behaviour, or could be confused with another of the same shape."),
            new RecapCard("1.14.7.c3", "Why prefer an array of tuples to parallel arrays?", "Each row stays together, so names and values can't drift apart when you add, remove or swap."),
            new RecapCard("1.14.7.c4", "What's the difference between structural and nominal types?", "Tuples are structural: the same element types make the same type. Your own types are nominal: different names are different types, so they can't be mixed up."),
        ],
    };
}
