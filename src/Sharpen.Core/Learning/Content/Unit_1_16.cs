namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.16, Enums and tuples: types of your own with a fixed set of named values, switching on them, turning them
/// into numbers and text and back, flags enums for values that combine, tuples for a few values grouped together, names
/// and deconstruction, and when a tuple is the right tool, ending with the quest board project. Each lesson adds one
/// thing, and the practice keeps the earlier ones in use.
/// </summary>
internal static class Unit_1_16
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        EnumsNamedChoices(),
        SwitchingOnEnums(),
        ConvertingAndParsingEnums(),
        FlagsEnums(),
        TuplesSeveralValuesTogether(),
        NamedElementsAndDeconstruction(),
        TuplesVersusYourOwnTypes(),
        QuestBoardProject(),
    ];

    private static LessonContent EnumsNamedChoices() => new()
    {
        LessonId = "1.16.1",
        Concept = """
            A hero in Emberfall is a warrior, a mage or a rogue. The weather is clear, rainy or stormy. A quest is open, taken or done. Each of these is one choice from a short list that never changes while the game runs. An **enum** is a type you make yourself for exactly that: a fixed set of named values. The word is short for enumeration, which means listing things one by one.

            **Why not a string?** You could keep the hero's class in a string, `"Mage"`. But `"Mgae"` is a string too, so a typo compiles, and the bug waits until a player meets it. An int is worse: in `int heroClass = 1;`, nobody can tell what 1 means. With an enum, only the names you listed exist. A misspelt name is an error before the program runs, and the editor suggests the names as you type.

            Think of a form with tick boxes. A blank line lets people write anything, spelt any way they like. Tick boxes only offer the choices that exist, so everyone's answer reads the same.

            You've used enums already: `StringComparison.OrdinalIgnoreCase` in lesson 1.9.7 and `MidpointRounding.AwayFromZero` in lesson 1.10.8 are values of enums that come with .NET. Now you'll make your own.

            **Your first enum:**

            ```
            HeroClass chosen = HeroClass.Mage;
            Console.WriteLine($"You chose the {chosen}.");

            enum HeroClass
            {
                Warrior,
                Mage,
                Rogue,
            }
            ```

            ```text
            You chose the Mage.
            ```

            **The enum, piece by piece:**

            - `enum` is a keyword. `enum HeroClass` makes a new type called HeroClass.
            - The braces hold its values: names, separated by commas. A comma after the last one is allowed, and makes adding another easier.
            - Start the enum's name and each value's name with a capital letter, as .NET does, and name the enum in the singular: HeroClass, not HeroClasses, because each value is one class.
            - The enum goes at the bottom of the file, below all the statements, just like the static classes of unit 1.13.

            **Using it:**

            - `HeroClass chosen` declares a variable of the new type. It can only hold one of the three values.
            - `HeroClass.Mage` is one of the values: the enum's name, a dot, and the value's name. The enum's name always goes in front.
            - Printing a value shows its name, `Mage`, without the enum's name.

            **The rules:**

            1. Declare an enum with `enum`, a name, and the values in braces, at the bottom of the file.
            2. Write a value as the enum's name, a dot and the value's name: `HeroClass.Rogue`.
            3. Compare values with `==` and `!=`, as you would numbers: `if (chosen == HeroClass.Mage)`.
            4. An enum is a type like any other, so it works for variables, arrays, parameters and return values.

            **Common mistakes:**

            - Leaving out the enum's name. `HeroClass chosen = Mage;` is **CS0103**, The name 'Mage' does not exist in the current context. Write `HeroClass.Mage`.
            - A typo, such as `HeroClass.Mgae`: **CS0117**, 'HeroClass' does not contain a definition for 'Mgae'. That's the enum doing its job, catching the mistake before the program runs.
            - The enum above the statements: **CS8803**, Top-level statements must precede namespace and type declarations. Move it to the bottom.
            - A string where a value should go: `HeroClass chosen = "Mage";` is **CS0029**, Cannot implicitly convert type 'string' to 'HeroClass'. Text isn't an enum value, even when it spells one. Lesson 1.16.3 shows how to turn one into the other.
            """,
        UnderTheHood = """
            **A number behind each name.** C# keeps a whole number for every value: the first is 0, the next 1, and so on. So HeroClass.Mage is stored as 1. That's why an enum takes no more room than an int, and why comparing two values is as quick as comparing two numbers. When you print a value, .NET looks up the name that goes with its number. Lesson 1.16.3 shows how to see and use those numbers.

            **The check comes first.** The compiler knows every name in HeroClass, so it checks each one you use before anything runs. A string can't get that check: there's no list of every string a program might mean. This is the main reason to use an enum.

            **Names only.** An enum holds named values and nothing else: you can't write methods inside one. Code that works with an enum goes in your methods, as you've always done.

            **Enums everywhere.** .NET has hundreds of enums. `ConsoleColor` lists the colours a console can show, and `DayOfWeek` lists the days of the week, from Sunday to Saturday.

            **When to use one.** Use an enum for a list that's fixed when you write the program, such as classes, rarities or the weather. A list that changes while the game runs, such as the names of the heroes in a party, belongs in an array.
            """,
        Examples =
        [
            new WorkedExample(
                "Your first enum",
                """
                HeroClass chosen = HeroClass.Mage;
                Console.WriteLine($"You chose the {chosen}.");

                enum HeroClass
                {
                    Warrior,
                    Mage,
                    Rogue,
                }
                """,
                """
                This prints `You chose the Mage.`

                The enum at the bottom makes a new type, HeroClass, with three values. The first line declares a variable of that type and puts `HeroClass.Mage` in it. The second prints it, and an enum value prints as its name.

                **Try this:** change the first line to `HeroClass.Rogue` and run it. Then try `HeroClass.Bard`, and read the error: the enum has no value called Bard.
                """),
            new WorkedExample(
                "Deciding with an enum",
                """
                Road road = Road.Risky;
                Console.WriteLine($"The road ahead is {road}.");

                if (road == Road.Deadly)
                {
                    Console.WriteLine("Turn back.");
                }
                else if (road == Road.Risky)
                {
                    Console.WriteLine("Keep your sword drawn.");
                }
                else
                {
                    Console.WriteLine("Enjoy the walk.");
                }

                road = Road.Safe;
                Console.WriteLine($"Past the bridge, the road is {road}.");

                enum Road
                {
                    Safe,
                    Risky,
                    Deadly,
                }
                """,
                """
                This prints:

                ```text
                The road ahead is Risky.
                Keep your sword drawn.
                Past the bridge, the road is Safe.
                ```

                `road == Road.Deadly` compares two Road values, just as `==` compares two numbers. The road is Risky, so the else if branch runs.

                An enum variable can be given a new value like any other variable: `road = Road.Safe;` replaces Risky. It can never hold anything but Safe, Risky or Deadly.

                **Try this:** start the road as `Road.Deadly`, and check the first message changes.
                """),
            new WorkedExample(
                "Enums in arrays and methods",
                """
                HeroClass[] party = [HeroClass.Warrior, HeroClass.Mage, HeroClass.Rogue, HeroClass.Mage];

                foreach (HeroClass member in party)
                {
                    Console.WriteLine($"{member}: {Weapon(member)}");
                }

                string Weapon(HeroClass heroClass)
                {
                    if (heroClass == HeroClass.Warrior)
                    {
                        return "axe";
                    }
                    if (heroClass == HeroClass.Mage)
                    {
                        return "staff";
                    }
                    return "daggers";
                }

                enum HeroClass
                {
                    Warrior,
                    Mage,
                    Rogue,
                }
                """,
                """
                This prints:

                ```text
                Warrior: axe
                Mage: staff
                Rogue: daggers
                Mage: staff
                ```

                `HeroClass[]` is an array of HeroClass values, filled with a collection expression as in unit 1.8. The foreach hands each one to `member` in turn.

                Weapon takes a HeroClass parameter and gives back a string. Because the parameter's type is HeroClass, nobody can call it with a misspelt class: `Weapon("Wizard")` wouldn't compile.

                Notice the order of the file: statements first, then the method, then the enum at the very bottom.

                **Try this:** add `Ranger` to the enum and to the party. It falls through to the last line of Weapon, so the ranger gets daggers. Give rangers a bow instead.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Weather today = Weather.Rain;
                Console.WriteLine($"Weather: {today}");

                enum Weather
                {
                    Clear,
                    Rain,
                    Storm,
                }
                """,
                "What does this print?",
                ["Weather: Rain", "Weather: Weather.Rain", "Weather: 1", "Weather: today"],
                0,
                "Printing an enum value shows its name, without the enum's name in front."),
            new PredictQuestion(
                """
                Weather today = Weather.Clear;
                today = Weather.Storm;

                if (today != Weather.Clear)
                {
                    Console.WriteLine("Find shelter.");
                }
                else
                {
                    Console.WriteLine("Clear skies.");
                }

                enum Weather
                {
                    Clear,
                    Rain,
                    Storm,
                }
                """,
                "What does this print?",
                ["Find shelter.", "Clear skies.", "Nothing: an enum variable can't be given a new value", "Both lines"],
                0,
                "today starts as Clear, then is given Storm. Storm isn't Clear, so the condition is true."),
            new PredictQuestion(
                """
                Weather today = Storm;
                Console.WriteLine(today);

                enum Weather
                {
                    Clear,
                    Rain,
                    Storm,
                }
                """,
                "What happens?",
                ["It doesn't compile: Storm on its own is a name C# can't find (CS0103)", "It prints Storm", "It prints Weather.Storm", "It compiles, but stops with an exception when it runs"],
                0,
                "Enum values are always written with the enum's name in front: Weather.Storm. On its own, Storm means nothing to the compiler."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.16.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Later in the day",
                Prompt = "This program has an enum for the time of day, and prints `It is Dawn.`. Change one value so it prints `It is Dusk.` instead.",
                StarterCode = """
                    TimeOfDay now = TimeOfDay.Dawn;
                    Console.WriteLine($"It is {now}.");

                    enum TimeOfDay
                    {
                        Dawn,
                        Day,
                        Dusk,
                        Night,
                    }
                    """,
                ExpectedOutput = "It is Dusk.",
                MustContain = ["TimeOfDay.Dusk"],
                MustNotContain = ["It is Dusk"],
                Hint = "Only the first line changes: the value after the dot.",
                Solution = """
                    TimeOfDay now = TimeOfDay.Dusk;
                    Console.WriteLine($"It is {now}.");

                    enum TimeOfDay
                    {
                        Dawn,
                        Day,
                        Dusk,
                        Night,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Choose a class",
                Prompt = """
                    Write a program with an enum called `HeroClass` holding `Warrior`, `Mage` and `Rogue`. Make a HeroClass variable called `chosen` holding Rogue, and print it:

                    ```text
                    Class: Rogue
                    ```
                    """,
                ExpectedOutput = "Class: Rogue",
                MustContain = ["enum HeroClass", "HeroClass.Rogue"],
                MustNotContain = ["Class: Rogue"],
                Hint = "Copy the shape of the first example: the variable and the WriteLine at the top, the enum at the bottom.",
                Solution = """
                    HeroClass chosen = HeroClass.Rogue;
                    Console.WriteLine($"Class: {chosen}");

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Something glows",
                Prompt = """
                    Write a program with an enum called `Rarity` holding `Common`, `Uncommon`, `Rare` and `Epic`. Make a Rarity variable called `drop` holding Epic. Print the drop, then, only if it's Epic, print a second line:

                    ```text
                    Loot: Epic
                    Something glows in the chest!
                    ```
                    """,
                ExpectedOutput = "Loot: Epic\nSomething glows in the chest!",
                MustContain = ["enum Rarity", "if ("],
                MustNotContain = ["Loot: Epic"],
                Hint = "Compare with ==, as you would two numbers: if (drop == Rarity.Epic).",
                Solution = """
                    Rarity drop = Rarity.Epic;
                    Console.WriteLine($"Loot: {drop}");

                    if (drop == Rarity.Epic)
                    {
                        Console.WriteLine("Something glows in the chest!");
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.1.e4",
                Tier = ExerciseTier.Core,
                Title = "From strings to an enum",
                Prompt = """
                    This program keeps the hero's stance in a string, so a typo like `"Defned"` would slip through without a word. Change it to use an enum called `Stance`, with the values `Attack` and `Defend`, and no strings for the stance at all. It should still print:

                    ```text
                    You raise your shield.
                    ```
                    """,
                StarterCode = """
                    string stance = "Defend";

                    if (stance == "Attack")
                    {
                        Console.WriteLine("You swing first.");
                    }
                    else if (stance == "Defend")
                    {
                        Console.WriteLine("You raise your shield.");
                    }
                    """,
                ExpectedOutput = "You raise your shield.",
                MustContain = ["enum Stance", "Stance.Defend"],
                MustNotContain = ["\"Defend\"", "\"Attack\""],
                Hint = "Add the enum at the bottom. Then the variable's type becomes Stance, and every \"Defend\" becomes Stance.Defend.",
                Solution = """
                    Stance stance = Stance.Defend;

                    if (stance == Stance.Attack)
                    {
                        Console.WriteLine("You swing first.");
                    }
                    else if (stance == Stance.Defend)
                    {
                        Console.WriteLine("You raise your shield.");
                    }

                    enum Stance
                    {
                        Attack,
                        Defend,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: difficulty",
                Prompt = """
                    Without looking back, write a program with an enum called `Difficulty` holding `Story`, `Classic` and `Heroic`. Make a variable holding Classic and print it. Then give the variable Heroic, and print it again:

                    ```text
                    Difficulty: Classic
                    Difficulty: Heroic
                    ```
                    """,
                ExpectedOutput = "Difficulty: Classic\nDifficulty: Heroic",
                MustContain = ["enum Difficulty", "Difficulty.Heroic"],
                MustNotContain = ["Difficulty: Classic", "Difficulty: Heroic"],
                Hint = "Statements at the top, enum at the bottom. Giving the variable a new value works like any other variable: name = new value;",
                Solution = """
                    Difficulty difficulty = Difficulty.Classic;
                    Console.WriteLine($"Difficulty: {difficulty}");

                    difficulty = Difficulty.Heroic;
                    Console.WriteLine($"Difficulty: {difficulty}");

                    enum Difficulty
                    {
                        Story,
                        Classic,
                        Heroic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "How far away?",
                Prompt = """
                    Write an enum called `Distance` holding `Engaged`, `Near` and `Far`, and a method `string Describe(Distance distance)` that gives back `toe to toe` for Engaged, `a few steps away` for Near and `across the field` for Far, using if statements. Put the three values in an array, and print each with its description in a foreach:

                    ```text
                    Engaged: toe to toe
                    Near: a few steps away
                    Far: across the field
                    ```
                    """,
                ExpectedOutput = "Engaged: toe to toe\nNear: a few steps away\nFar: across the field",
                MustContain = ["enum Distance", "Describe(Distance ", "foreach ("],
                MustNotContain = ["\"Engaged", "\"Near", "\"Far"],
                Hint = "The array is Distance[] distances = [Distance.Engaged, Distance.Near, Distance.Far]; Inside the loop, print the value and Describe(value) together.",
                Solution = """
                    Distance[] distances = [Distance.Engaged, Distance.Near, Distance.Far];

                    foreach (Distance distance in distances)
                    {
                        Console.WriteLine($"{distance}: {Describe(distance)}");
                    }

                    string Describe(Distance distance)
                    {
                        if (distance == Distance.Engaged)
                        {
                            return "toe to toe";
                        }
                        if (distance == Distance.Near)
                        {
                            return "a few steps away";
                        }
                        return "across the field";
                    }

                    enum Distance
                    {
                        Engaged,
                        Near,
                        Far,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Count the mages",
                Prompt = """
                    This program has a party of four. Add the code that counts the mages in it with a foreach, and print the party's size and the count:

                    ```text
                    Party of 4
                    Mages: 2
                    ```
                    """,
                StarterCode = """
                    HeroClass[] party = [HeroClass.Mage, HeroClass.Warrior, HeroClass.Mage, HeroClass.Rogue];
                    // Count the mages here.

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
                ExpectedOutput = "Party of 4\nMages: 2",
                MustContain = ["foreach (", "party.Length"],
                MustNotContain = ["Mages: 2", "of 4"],
                Hint = "Start a counter at 0. In the loop, add 1 when the member == HeroClass.Mage. The size is party.Length.",
                Solution = """
                    HeroClass[] party = [HeroClass.Mage, HeroClass.Warrior, HeroClass.Mage, HeroClass.Rogue];

                    int mages = 0;
                    foreach (HeroClass member in party)
                    {
                        if (member == HeroClass.Mage)
                        {
                            mages++;
                        }
                    }

                    Console.WriteLine($"Party of {party.Length}");
                    Console.WriteLine($"Mages: {mages}");

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Back the way you came",
                Prompt = """
                    When a hero flees a room, they go back out the way they came in, in the opposite direction. Write an enum called `Direction` holding `North`, `East`, `South` and `West`, and a method `Direction Opposite(Direction direction)` that gives back the opposite direction. Then print every direction with its opposite, from an array, in this order:

                    ```text
                    North <-> South
                    East <-> West
                    South <-> North
                    West <-> East
                    ```

                    The method must give back a Direction, not a string.
                    """,
                ExpectedOutput = "North <-> South\nEast <-> West\nSouth <-> North\nWest <-> East",
                MustContain = ["enum Direction", "Direction Opposite(Direction "],
                MustNotContain = ["\"North", "\"South", "\"East", "\"West"],
                Hint = "Opposite checks the direction with if statements and returns a value such as Direction.South. Then a foreach over all four prints each one next to Opposite of it.",
                Solution = """
                    Direction[] directions = [Direction.North, Direction.East, Direction.South, Direction.West];

                    foreach (Direction direction in directions)
                    {
                        Console.WriteLine($"{direction} <-> {Opposite(direction)}");
                    }

                    Direction Opposite(Direction direction)
                    {
                        if (direction == Direction.North)
                        {
                            return Direction.South;
                        }
                        if (direction == Direction.South)
                        {
                            return Direction.North;
                        }
                        if (direction == Direction.East)
                        {
                            return Direction.West;
                        }
                        return Direction.East;
                    }

                    enum Direction
                    {
                        North,
                        East,
                        South,
                        West,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.16.1.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0103**: The name 'Warrior' does not exist in the current context. Fix it so it prints:

                    ```text
                    You chose the Warrior.
                    ```
                    """,
                BrokenCode = """
                    HeroClass chosen = Warrior;
                    Console.WriteLine($"You chose the {chosen}.");

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
                ExpectedOutput = "You chose the Warrior.",
                Hint = "Warrior lives inside HeroClass. How do you write a value so C# knows which enum it belongs to?",
                Solution = """
                    HeroClass chosen = HeroClass.Warrior;
                    Console.WriteLine($"You chose the {chosen}.");

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.16.1.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS8803**: Top-level statements must precede namespace and type declarations. Fix it so it prints:

                    ```text
                    Today: Rain
                    ```
                    """,
                BrokenCode = """
                    enum Weather
                    {
                        Clear,
                        Rain,
                    }

                    Weather today = Weather.Rain;
                    Console.WriteLine($"Today: {today}");
                    """,
                ExpectedOutput = "Today: Rain",
                Hint = "An enum is a type declaration. Where in the file do they go?",
                Solution = """
                    Weather today = Weather.Rain;
                    Console.WriteLine($"Today: {today}");

                    enum Weather
                    {
                        Clear,
                        Rain,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an enum?",
                null,
                ["A type you make with a fixed set of named values", "A variable that can hold any text", "A method that lists things", "An array of strings that can't change"],
                0,
                "An enum is a type of your own, such as HeroClass, whose only values are the names you list, such as Warrior, Mage and Rogue."),
            new QuizQuestion(
                "Where does an enum go in a program with top-level statements?",
                null,
                ["At the bottom of the file, after the statements", "At the top, before the statements", "Inside the first statement", "Anywhere: the order doesn't matter"],
                0,
                "Types, including enums and static classes, go below all the statements. Above them, it's error CS8803."),
            new QuizQuestion(
                "Which line stores Mage in a HeroClass variable?",
                null,
                ["HeroClass chosen = HeroClass.Mage;", "HeroClass chosen = Mage;", "HeroClass chosen = \"Mage\";", "string chosen = HeroClass;"],
                0,
                "A value is written with the enum's name in front. Mage on its own is CS0103, and the string \"Mage\" is CS0029."),
            new QuizQuestion(
                "Why is an enum safer than a string for a hero's class?",
                null,
                ["A misspelt value is an error before the program runs", "An enum can hold any text you like", "Strings can't be compared with ==", "Enums print faster than strings"],
                0,
                "The compiler knows every name in the enum, so HeroClass.Mgae doesn't compile. The string \"Mgae\" compiles, and the bug hides until someone meets it."),
            new QuizQuestion(
                "What does this print?",
                """
                Rarity drop = Rarity.Epic;
                Console.WriteLine(drop);

                enum Rarity
                {
                    Common,
                    Rare,
                    Epic,
                }
                """,
                ["Epic", "Rarity.Epic", "2", "drop"],
                0,
                "Printing an enum value shows its name, on its own."),
        ],
        RecapCards =
        [
            new RecapCard("1.16.1.c1", "What is an enum?", "A type you make with a fixed set of named values, such as Warrior, Mage and Rogue."),
            new RecapCard("1.16.1.c2", "How do you write one of an enum's values?", "The enum's name, a dot, and the value's name: HeroClass.Mage."),
            new RecapCard("1.16.1.c3", "What does printing an enum value show?", "Its name, such as Mage, without the enum's name in front."),
            new RecapCard("1.16.1.c4", "Where does an enum go in a file with top-level statements?", "At the bottom, after all the statements. Above them, it's error CS8803."),
        ],
    };

    private static LessonContent SwitchingOnEnums() => new()
    {
        LessonId = "1.16.2",
        Concept = """
            An enum's values are a short list you know in advance, so the natural way to act on one is to go through the list: one answer for each value. That's exactly what a switch does. Both kinds you know work with enums: the switch statement of lesson 1.4.10 and the switch expression of lesson 1.12.2.

            In Emberfall, each rarity multiplies an item's power: 1.0 for common, 1.35 for uncommon, 1.8 for rare and 2.4 for epic. Each class starts with its own weapon and its own way of fighting. Each of these is a small table, from every value of an enum to its answer.

            Think of the key board behind an inn's counter: one hook for each room, with that room's key on it. Ask for a room, and the innkeeper takes the key from its hook.

            **A switch expression on an enum:**

            ```
            Rarity drop = Rarity.Rare;
            double multiplier = drop switch
            {
                Rarity.Common => 1.0,
                Rarity.Uncommon => 1.35,
                Rarity.Rare => 1.8,
                Rarity.Epic => 2.4,
                _ => 1.0,
            };
            Console.WriteLine($"{drop} loot: power x{multiplier}");

            enum Rarity
            {
                Common,
                Uncommon,
                Rare,
                Epic,
            }
            ```

            ```text
            Rare loot: power x1.8
            ```

            **Piece by piece:**

            - Each arm matches one value, written in full: `Rarity.Rare => 1.8` means "when drop is Rarity.Rare, the answer is 1.8".
            - Every value of the enum has an arm of its own.
            - The `_` arm comes last. An enum variable can hold a number that has no name, as lesson 1.16.3 shows, and `_` gives that an answer too.

            **Switch statements too.** A switch statement works the same way, with `case Rarity.Epic:` and a `break` at the end of each case. Use it when each value needs several statements, such as printing a few lines.

            **Several values, one answer.** Join values with `or`, from lesson 1.12.3: `Weather.Rain or Weather.Fog => "bring a cloak"`.

            **The compiler checks the list.** It knows every value of the enum, so it can tell when a switch expression misses one. Leave out Epic, with no `_` arm, and you get warning **CS8509**: The switch expression does not handle all possible values of its input type (it is not exhaustive). The message goes on to name a value you missed: `Rarity.Epic`. A string can never get this check, because nobody can list every string.

            **The rules:**

            1. When each value needs its own answer, give each value its own arm, by name.
            2. Finish with a `_` arm, for numbers with no name. If every value has an arm but there's no `_`, you get warning **CS8524**, which is about exactly those numbers.
            3. Don't let `_` stand in for a real value by accident. When Legendary is added to the enum later, a `_` arm quietly gives it Common's answer, and no warning says so. Use `_` for "everything else" only when that's what you mean.
            4. Use a switch expression to pick a value, and a switch statement to do things.

            **Common mistakes:**

            - Leaving out the enum's name in an arm or a case: `Rare => 1.8` is **CS0103**, The name 'Rare' does not exist in the current context.
            - A case with no `break`: **CS0163**, Control cannot fall through from one case label to another, as in lesson 1.4.10.
            - A switch statement with no case for a value. That's not an error, and there's no warning: nothing in the switch runs. When every value needs an answer, a switch expression is safer, because the compiler checks it.
            """,
        UnderTheHood = """
            **A switch on numbers.** Underneath, each enum value is a whole number, so a switch on an enum is a switch on numbers. When the numbers run 0, 1, 2, 3 with no gaps, the compiler can often build a jump table: it uses the number to jump straight to the right arm, without trying the others one by one. That's why a switch on an enum is fast, however many values it has.

            **Why the compiler wants `_`.** A cast, which lesson 1.16.3 covers, can put any whole number into an enum variable, even one with no name. If such a value reaches a switch expression with no `_` arm, there's no answer to give, so the program stops with a SwitchExpressionException, as in lesson 1.12.2. Warning CS8524 is the compiler pointing that out.

            **How the check works.** The compiler compares the arms with the list of values in the enum. If a value has no arm and there's no `_` to catch it, that's CS8509. If every named value has an arm but there's no `_`, the only gap left is numbers with no name, and that's CS8524. With a `_` arm, there's no gap at all, so neither warning appears.

            **Statements don't check.** A switch statement isn't expected to give an answer for every value, so the compiler doesn't look for missing cases. That's one more reason to pick a switch expression whenever you're choosing a value.
            """,
        Examples =
        [
            new WorkedExample(
                "A multiplier for each rarity",
                """
                Rarity drop = Rarity.Rare;
                double multiplier = drop switch
                {
                    Rarity.Common => 1.0,
                    Rarity.Uncommon => 1.35,
                    Rarity.Rare => 1.8,
                    Rarity.Epic => 2.4,
                    _ => 1.0,
                };
                Console.WriteLine($"{drop} loot: power x{multiplier}");

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                }
                """,
                """
                This prints `Rare loot: power x1.8`.

                The switch expression tries the arms from the top. `Rarity.Common` doesn't match a Rare drop, nor does `Rarity.Uncommon`, but `Rarity.Rare` does, so the whole switch expression works out to 1.8, which goes into `multiplier`.

                Every rarity has its own arm, and the `_` arm at the end only catches numbers with no name.

                **Try this:** delete the `Rarity.Epic` arm and the `_` arm, and read the warning. It names the value you left out.
                """),
            new WorkedExample(
                "A switch statement for each class",
                """
                HeroClass chosen = HeroClass.Mage;

                switch (chosen)
                {
                    case HeroClass.Warrior:
                        Console.WriteLine("You take up an axe.");
                        Console.WriteLine("Rage builds as you fight.");
                        break;
                    case HeroClass.Mage:
                        Console.WriteLine("You take up a staff.");
                        Console.WriteLine("Mana fuels your spells.");
                        break;
                    case HeroClass.Rogue:
                        Console.WriteLine("You take up two daggers.");
                        Console.WriteLine("Energy refills every turn.");
                        break;
                }

                enum HeroClass
                {
                    Warrior,
                    Mage,
                    Rogue,
                }
                """,
                """
                This prints:

                ```text
                You take up a staff.
                Mana fuels your spells.
                ```

                Each class needs two lines printed, not one value picked, so this is a job for a switch statement. Each case names a value in full, `case HeroClass.Mage:`, and ends with `break;`.

                **Try this:** add `Cleric` to the enum without adding a case, and choose it. Nothing in the switch runs, and nothing warns you: a switch statement doesn't check its cases.
                """),
            new WorkedExample(
                "Several values, one answer",
                """
                Weather[] week = [Weather.Clear, Weather.Rain, Weather.Storm, Weather.Fog, Weather.Clear];

                foreach (Weather day in week)
                {
                    Console.WriteLine($"{day}: {Advice(day)}");
                }

                string Advice(Weather weather) => weather switch
                {
                    Weather.Clear => "a good day for the road",
                    Weather.Rain or Weather.Fog => "bring a cloak",
                    Weather.Storm => "stay at the inn",
                    _ => "look outside",
                };

                enum Weather
                {
                    Clear,
                    Rain,
                    Fog,
                    Storm,
                }
                """,
                """
                This prints:

                ```text
                Clear: a good day for the road
                Rain: bring a cloak
                Storm: stay at the inn
                Fog: bring a cloak
                Clear: a good day for the road
                ```

                Advice is a one-line method whose body is a switch expression, as in lesson 1.12.2. Rain and Fog share an arm, joined with `or`, so both get the same advice. Every value is still named somewhere, so the compiler would warn if a new kind of weather were added with no arm.

                **Try this:** add `Snow` to the enum and to the week, delete the `_` arm, and read the warning. Then give Snow an arm of its own.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Rarity drop = Rarity.Epic;
                string colour = drop switch
                {
                    Rarity.Common => "grey",
                    Rarity.Uncommon => "green",
                    Rarity.Rare => "blue",
                    Rarity.Epic => "purple",
                    _ => "white",
                };
                Console.WriteLine(colour);

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                }
                """,
                "What does this print?",
                ["purple", "white", "Epic", "grey"],
                0,
                "The Rarity.Epic arm matches, so the answer is purple. The _ arm only answers when no arm above it matches."),
            new PredictQuestion(
                """
                HeroClass chosen = HeroClass.Rogue;

                switch (chosen)
                {
                    case HeroClass.Warrior:
                        Console.WriteLine("Axe");
                        break;
                    case HeroClass.Mage:
                        Console.WriteLine("Staff");
                        break;
                }
                Console.WriteLine("Done");

                enum HeroClass
                {
                    Warrior,
                    Mage,
                    Rogue,
                }
                """,
                "What does this print?",
                ["Done", "Axe, then Done", "Nothing: it doesn't compile, because Rogue has no case", "It stops with an exception"],
                0,
                "No case matches Rogue, so nothing in the switch runs and the program carries on. A switch statement doesn't check that every value has a case."),
            new PredictQuestion(
                """
                Weather today = Weather.Fog;
                bool indoors = today switch
                {
                    Weather.Rain or Weather.Storm => true,
                    _ => false,
                };
                Console.WriteLine(indoors);

                enum Weather
                {
                    Clear,
                    Rain,
                    Fog,
                    Storm,
                }
                """,
                "What does this print?",
                ["False", "True", "Fog", "Nothing: it doesn't compile, because an arm can't hold two values"],
                0,
                "The first arm matches Rain or Storm, and Fog is neither, so the _ arm gives false. A bool prints as False."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.16.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The missing arm",
                Prompt = "This switch expression has no arm for Epic, so an Epic drop falls through to `_` and prints `Multiplier: 1`. Add the missing arm, so it prints `Multiplier: 2.4`.",
                StarterCode = """
                    Rarity drop = Rarity.Epic;
                    double multiplier = drop switch
                    {
                        Rarity.Common => 1.0,
                        Rarity.Uncommon => 1.35,
                        Rarity.Rare => 1.8,
                        _ => 1.0,
                    };
                    Console.WriteLine($"Multiplier: {multiplier}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Multiplier: 2.4",
                MustContain = ["Rarity.Epic =>"],
                MustNotContain = ["Multiplier: 2.4"],
                Hint = "Add an arm like the others, above the _ arm: Rarity.Epic => 2.4,",
                Solution = """
                    Rarity drop = Rarity.Epic;
                    double multiplier = drop switch
                    {
                        Rarity.Common => 1.0,
                        Rarity.Uncommon => 1.35,
                        Rarity.Rare => 1.8,
                        Rarity.Epic => 2.4,
                        _ => 1.0,
                    };
                    Console.WriteLine($"Multiplier: {multiplier}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Armour by slot",
                Prompt = """
                    Write an enum called `Slot` holding `Head`, `Chest`, `Hands` and `Feet`. Make a Slot variable holding Chest, and use a switch expression to work out its armour: Head 3, Chest 8, Hands 2 and Feet 2, with `_ => 0` last. Print:

                    ```text
                    Chest armour: 8
                    ```
                    """,
                ExpectedOutput = "Chest armour: 8",
                MustContain = ["enum Slot", " switch", "Slot.Chest"],
                MustNotContain = ["armour: 8"],
                Hint = "int armour = slot switch { Slot.Head => 3, ... }; with one arm per slot, then print the slot and the armour.",
                Solution = """
                    Slot slot = Slot.Chest;
                    int armour = slot switch
                    {
                        Slot.Head => 3,
                        Slot.Chest => 8,
                        Slot.Hands => 2,
                        Slot.Feet => 2,
                        _ => 0,
                    };
                    Console.WriteLine($"{slot} armour: {armour}");

                    enum Slot
                    {
                        Head,
                        Chest,
                        Hands,
                        Feet,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Orders for a companion",
                Prompt = """
                    Write an enum called `Order` holding `Focus`, `Protect` and `Hold`: the orders you give your companion, Bram. Make an Order variable holding Protect, print it, then use a switch statement to print what Bram does:

                    ```text
                    Order: Protect
                    Bram moves in front of you.
                    ```

                    For the other orders, Focus prints `Bram attacks your target.` and Hold prints `Bram stays where he is.`
                    """,
                ExpectedOutput = "Order: Protect\nBram moves in front of you.",
                MustContain = ["enum Order", "switch (", "case Order.Protect:"],
                MustNotContain = ["Order: Protect"],
                Hint = "switch (order) { case Order.Focus: ... break; ... } with one case for each order, each ending with break;.",
                Solution = """
                    Order order = Order.Protect;
                    Console.WriteLine($"Order: {order}");

                    switch (order)
                    {
                        case Order.Focus:
                            Console.WriteLine("Bram attacks your target.");
                            break;
                        case Order.Protect:
                            Console.WriteLine("Bram moves in front of you.");
                            break;
                        case Order.Hold:
                            Console.WriteLine("Bram stays where he is.");
                            break;
                    }

                    enum Order
                    {
                        Focus,
                        Protect,
                        Hold,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.2.e4",
                Tier = ExerciseTier.Core,
                Title = "From ifs to a switch",
                Prompt = """
                    Travel works out its answer with a chain of if statements. Rewrite it as a one-line method, `string Travel(Weather weather) => weather switch { ... };`, with an arm for each kind of weather and `_ => "normal"` last. It should still print:

                    ```text
                    Storm: impossible
                    ```
                    """,
                StarterCode = """
                    Weather today = Weather.Storm;
                    Console.WriteLine($"{today}: {Travel(today)}");

                    string Travel(Weather weather)
                    {
                        if (weather == Weather.Clear)
                        {
                            return "fast";
                        }
                        if (weather == Weather.Rain)
                        {
                            return "slow";
                        }
                        if (weather == Weather.Storm)
                        {
                            return "impossible";
                        }
                        return "normal";
                    }

                    enum Weather
                    {
                        Clear,
                        Rain,
                        Storm,
                    }
                    """,
                ExpectedOutput = "Storm: impossible",
                MustContain = ["weather switch"],
                MustNotContain = ["if ("],
                Hint = "Each if becomes an arm: Weather.Clear => \"fast\", and the last return becomes the _ arm.",
                Solution = """
                    Weather today = Weather.Storm;
                    Console.WriteLine($"{today}: {Travel(today)}");

                    string Travel(Weather weather) => weather switch
                    {
                        Weather.Clear => "fast",
                        Weather.Rain => "slow",
                        Weather.Storm => "impossible",
                        _ => "normal",
                    };

                    enum Weather
                    {
                        Clear,
                        Rain,
                        Storm,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: what each stat does",
                Prompt = """
                    Without looking back, write an enum called `Stat` holding `Might`, `Finesse` and `Lore`, and a one-line method `string Describe(Stat stat)` with a switch expression: Might gives `hits harder`, Finesse `strikes first`, Lore `knows more spells`, and `_` gives `does something`. Put the three stats in an array, and print each with a foreach:

                    ```text
                    Might hits harder.
                    Finesse strikes first.
                    Lore knows more spells.
                    ```
                    """,
                ExpectedOutput = "Might hits harder.\nFinesse strikes first.\nLore knows more spells.",
                MustContain = ["enum Stat", "stat switch", "foreach ("],
                MustNotContain = ["\"Might", "\"Finesse", "\"Lore"],
                Hint = "The method is string Describe(Stat stat) => stat switch { ... }; In the loop, print the stat, a space, Describe of it, and a full stop.",
                Solution = """
                    Stat[] stats = [Stat.Might, Stat.Finesse, Stat.Lore];

                    foreach (Stat stat in stats)
                    {
                        Console.WriteLine($"{stat} {Describe(stat)}.");
                    }

                    string Describe(Stat stat) => stat switch
                    {
                        Stat.Might => "hits harder",
                        Stat.Finesse => "strikes first",
                        Stat.Lore => "knows more spells",
                        _ => "does something",
                    };

                    enum Stat
                    {
                        Might,
                        Finesse,
                        Lore,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Days on the road",
                Prompt = """
                    Write an enum called `Weather` holding `Clear`, `Rain`, `Fog` and `Storm`, and a one-line method `bool CanTravel(Weather weather)` with a switch expression: Storm or Fog, in one arm joined with `or`, gives false, and `_` gives true. Then count the days you can travel in this week:

                    ```
                    Weather[] week = [Weather.Clear, Weather.Rain, Weather.Storm, Weather.Clear, Weather.Fog, Weather.Rain, Weather.Storm];
                    ```

                    and print:

                    ```text
                    Days on the road: 4 of 7
                    ```
                    """,
                ExpectedOutput = "Days on the road: 4 of 7",
                MustContain = ["enum Weather", " or Weather.", "CanTravel("],
                MustNotContain = ["road: 4"],
                Hint = "The first arm is Weather.Storm or Weather.Fog => false. Loop over the week with a counter, adding 1 when CanTravel(day) is true. The 7 is week.Length.",
                Solution = """
                    Weather[] week = [Weather.Clear, Weather.Rain, Weather.Storm, Weather.Clear, Weather.Fog, Weather.Rain, Weather.Storm];

                    int travelDays = 0;
                    foreach (Weather day in week)
                    {
                        if (CanTravel(day))
                        {
                            travelDays++;
                        }
                    }
                    Console.WriteLine($"Days on the road: {travelDays} of {week.Length}");

                    bool CanTravel(Weather weather) => weather switch
                    {
                        Weather.Storm or Weather.Fog => false,
                        _ => true,
                    };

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
                Id = "1.16.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "What's the bag worth?",
                Prompt = """
                    The bag holds five items of different rarities. Write a one-line method `int Price(Rarity rarity)` with a switch expression: Common 5, Uncommon 12, Rare 40, Epic 150, and `_` 0. Then print each item's price and the total:

                    ```text
                    Common: 5 gold
                    Rare: 40 gold
                    Common: 5 gold
                    Epic: 150 gold
                    Uncommon: 12 gold
                    Bag worth: 212 gold
                    ```
                    """,
                StarterCode = """
                    Rarity[] bag = [Rarity.Common, Rarity.Rare, Rarity.Common, Rarity.Epic, Rarity.Uncommon];

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Common: 5 gold\nRare: 40 gold\nCommon: 5 gold\nEpic: 150 gold\nUncommon: 12 gold\nBag worth: 212 gold",
                MustContain = ["int Price(Rarity ", "rarity switch"],
                MustNotContain = ["212"],
                Hint = "Write Price below the statements and above the enum. Then a foreach over the bag prints each item with Price(item), and adds it to a running total.",
                Solution = """
                    Rarity[] bag = [Rarity.Common, Rarity.Rare, Rarity.Common, Rarity.Epic, Rarity.Uncommon];

                    int total = 0;
                    foreach (Rarity item in bag)
                    {
                        int price = Price(item);
                        Console.WriteLine($"{item}: {price} gold");
                        total += price;
                    }
                    Console.WriteLine($"Bag worth: {total} gold");

                    int Price(Rarity rarity) => rarity switch
                    {
                        Rarity.Common => 5,
                        Rarity.Uncommon => 12,
                        Rarity.Rare => 40,
                        Rarity.Epic => 150,
                        _ => 0,
                    };

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Read the wolf",
                Prompt = """
                    In Emberfall's fights, the enemy shows what it's about to do, and the right answer depends on it. Write an enum called `Intent` holding `Strike`, `Guard`, `WindUp` and `Flee`, and two one-line methods with switch expressions:

                    - `string Tell(Intent intent)`: Strike gives `The wolf bares its teeth.`, Guard `The wolf crouches low.`, WindUp `The wolf gathers itself to leap.`, Flee `The wolf glances at the trees.`, and `_` gives `The wolf waits.`
                    - `string BestMove(Intent intent)`: Strike or WindUp, in one arm, gives `defend`, Flee gives `attack`, and anything else `wait`.

                    Then go through `Intent[] rounds = [Intent.Strike, Intent.WindUp, Intent.Guard, Intent.Flee];` with a for loop, and print:

                    ```text
                    Round 1: The wolf bares its teeth. Best move: defend
                    Round 2: The wolf gathers itself to leap. Best move: defend
                    Round 3: The wolf crouches low. Best move: wait
                    Round 4: The wolf glances at the trees. Best move: attack
                    ```
                    """,
                ExpectedOutput = "Round 1: The wolf bares its teeth. Best move: defend\nRound 2: The wolf gathers itself to leap. Best move: defend\nRound 3: The wolf crouches low. Best move: wait\nRound 4: The wolf glances at the trees. Best move: attack",
                MustContain = ["enum Intent", "intent switch", " or Intent."],
                MustNotContain = ["Round 1", "Round 2"],
                Hint = "The round number is i + 1. Each line puts Tell(rounds[i]) and BestMove(rounds[i]) into one interpolated string.",
                Solution = """
                    Intent[] rounds = [Intent.Strike, Intent.WindUp, Intent.Guard, Intent.Flee];

                    for (int i = 0; i < rounds.Length; i++)
                    {
                        Console.WriteLine($"Round {i + 1}: {Tell(rounds[i])} Best move: {BestMove(rounds[i])}");
                    }

                    string Tell(Intent intent) => intent switch
                    {
                        Intent.Strike => "The wolf bares its teeth.",
                        Intent.Guard => "The wolf crouches low.",
                        Intent.WindUp => "The wolf gathers itself to leap.",
                        Intent.Flee => "The wolf glances at the trees.",
                        _ => "The wolf waits.",
                    };

                    string BestMove(Intent intent) => intent switch
                    {
                        Intent.Strike or Intent.WindUp => "defend",
                        Intent.Flee => "attack",
                        _ => "wait",
                    };

                    enum Intent
                    {
                        Strike,
                        Guard,
                        WindUp,
                        Flee,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.16.2.d1",
                Prompt = """
                    Legendary was added to the enum after this switch was written, and nobody gave it an arm, so it quietly gets Common's answer from `_`. This prints `Legendary: x1`. Fix it so it prints:

                    ```text
                    Legendary: x3.2
                    ```
                    """,
                BrokenCode = """
                    Rarity drop = Rarity.Legendary;
                    double multiplier = drop switch
                    {
                        Rarity.Common => 1.0,
                        Rarity.Uncommon => 1.35,
                        Rarity.Rare => 1.8,
                        Rarity.Epic => 2.4,
                        _ => 1.0,
                    };
                    Console.WriteLine($"{drop}: x{multiplier}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Legendary: x3.2",
                Hint = "Every value should have an arm of its own. Which value hasn't?",
                Solution = """
                    Rarity drop = Rarity.Legendary;
                    double multiplier = drop switch
                    {
                        Rarity.Common => 1.0,
                        Rarity.Uncommon => 1.35,
                        Rarity.Rare => 1.8,
                        Rarity.Epic => 2.4,
                        Rarity.Legendary => 3.2,
                        _ => 1.0,
                    };
                    Console.WriteLine($"{drop}: x{multiplier}");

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
            new DebugDrill
            {
                Id = "1.16.2.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0163**: Control cannot fall through from one case label ('case HeroClass.Warrior:') to another. Fix it so it prints:

                    ```text
                    You take up an axe.
                    ```
                    """,
                BrokenCode = """
                    HeroClass chosen = HeroClass.Warrior;

                    switch (chosen)
                    {
                        case HeroClass.Warrior:
                            Console.WriteLine("You take up an axe.");
                        case HeroClass.Mage:
                            Console.WriteLine("You take up a staff.");
                            break;
                    }

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                    }
                    """,
                ExpectedOutput = "You take up an axe.",
                Hint = "Every case in a switch statement must end with something that leaves the switch.",
                Solution = """
                    HeroClass chosen = HeroClass.Warrior;

                    switch (chosen)
                    {
                        case HeroClass.Warrior:
                            Console.WriteLine("You take up an axe.");
                            break;
                        case HeroClass.Mage:
                            Console.WriteLine("You take up a staff.");
                            break;
                    }

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which arm matches Rarity.Rare in a switch expression?",
                null,
                ["Rarity.Rare => 1.8,", "Rare => 1.8,", "case Rarity.Rare: 1.8", "\"Rare\" => 1.8,"],
                0,
                "An arm names the value in full, with the enum's name in front. Rare on its own is CS0103, and \"Rare\" is a string, not a Rarity."),
            new QuizQuestion(
                "In a switch expression on an enum with no _ arm, what does warning CS8509 tell you?",
                null,
                ["A value has no arm, and the message names one", "The switch has too many arms", "The enum has no values", "An arm can never be reached"],
                0,
                "The compiler knows every value of the enum, so it can spot one with no arm, and its message names it, such as Rarity.Epic."),
            new QuizQuestion(
                "Why end a switch expression on an enum with _, even when every value has an arm?",
                null,
                ["An enum variable can also hold a number with no name", "The compiler can't read the names of enum values", "Without it, the first arm always matches", "It makes the switch run faster"],
                0,
                "A cast can put any whole number into an enum variable. Without _, such a number would stop the program, and the compiler warns with CS8524."),
            new QuizQuestion(
                "How do you give Rain and Fog the same answer in one arm?",
                null,
                ["Weather.Rain or Weather.Fog => \"cloak\",", "Weather.Rain, Weather.Fog => \"cloak\",", "Weather.Rain && Weather.Fog => \"cloak\",", "Weather.Rain || Weather.Fog => \"cloak\","],
                0,
                "Patterns are joined with the word or, as in lesson 1.12.3. && and || work on true and false, not on enum values."),
            new QuizQuestion(
                "What happens when a switch statement has no case for the value?",
                null,
                ["Nothing in the switch runs, and the program carries on", "The program stops with an exception", "It doesn't compile", "The first case runs"],
                0,
                "A switch statement doesn't have to handle every value. That's why a switch expression, which the compiler checks, is safer for picking a value."),
        ],
        RecapCards =
        [
            new RecapCard("1.16.2.c1", "How does a switch arm match an enum value?", "By the value's full name: Rarity.Epic => 2.4, or case Rarity.Epic: in a switch statement."),
            new RecapCard("1.16.2.c2", "What does warning CS8509 mean in a switch expression on an enum?", "A value has no arm and there's no _ to catch it. The message names a value you missed."),
            new RecapCard("1.16.2.c3", "Why end a switch expression on an enum with _?", "An enum variable can hold a number with no name. The _ arm gives it an answer, instead of a crash."),
            new RecapCard("1.16.2.c4", "How do you give two enum values the same answer?", "Join them with or in one arm: Weather.Rain or Weather.Fog => \"bring a cloak\","),
        ],
    };

    private static LessonContent ConvertingAndParsingEnums() => new()
    {
        LessonId = "1.16.3",
        Concept = """
            Inside the computer, every enum value is a whole number. That number is the value's **underlying value**: 0 for the first value, 1 for the next, and so on, unless you choose the numbers yourself. This lesson moves between the three forms an enum value can take: the value itself, its number, and its name as text.

            Games cross between them all the time. A save file stores the class a hero picked. A player types `mage` at a prompt. A menu lists every class with a number to choose by.

            Think of a cloakroom. Your coat goes on a hook, and you get a ticket with the hook's number. Hand the number back, and you get the coat. But a ticket number nobody used gets you an empty hook, so it's worth checking.

            **To a number and back:**

            ```
            HeroClass chosen = HeroClass.Rogue;
            int number = (int)chosen;
            Console.WriteLine($"{chosen} is number {number}");

            HeroClass fromSave = (HeroClass)1;
            Console.WriteLine($"Number 1 is {fromSave}");

            enum HeroClass
            {
                Warrior,
                Mage,
                Rogue,
            }
            ```

            ```text
            Rogue is number 2
            Number 1 is Mage
            ```

            - `(int)chosen` is a cast, from lesson 1.11.4. It gives the value's number: Rogue is third, so it's 2.
            - `(HeroClass)1` casts the other way, and gives the value whose number is 1.
            - A cast never checks. `(HeroClass)7` is a HeroClass with no name, and it prints as `7`. `Enum.IsDefined(value)` gives true only when the value has a name.

            **Choosing the numbers.** Write `= number` after a value: `Common = 1, Uncommon = 2`. A value with no number gets one more than the value before it.

            **Comparing.** `<`, `>`, `<=` and `>=` compare the numbers, so with rarities in order from Common to Epic, `drop >= Rarity.Rare` means "rare or better".

            **To text and back.** `chosen.ToString()`, or `{chosen}` in a string, gives the name. Going the other way is like int.TryParse from lesson 1.4.8:

            ```
            string typed = "rogue";
            if (Enum.TryParse(typed, ignoreCase: true, out HeroClass parsed))
            {
                Console.WriteLine($"You are a {parsed}.");
            }
            ```

            - `Enum.TryParse` gives back true and fills in the out variable when the text is one of the names, and false when it isn't.
            - `out HeroClass parsed` also tells it which enum to look in.
            - `ignoreCase: true` is a named argument, from lesson 1.7.10, that lets `rogue` match `Rogue`. Without it, the case must match exactly.
            - Careful: TryParse also accepts digits. `"7"` gives true and `(HeroClass)7`. For text a player typed, check `Enum.IsDefined` as well.

            **Every value.** `Enum.GetValues<HeroClass>()` gives an array of every value, in order of their numbers: ready for a menu or a loop. The name in angle brackets says which enum you mean; unit 2.13 explains angle brackets.

            **Common mistakes:**

            - A number where an enum value should go: `HeroClass loaded = number;` is **CS0266**, Cannot implicitly convert type 'int' to 'HeroClass'. An explicit conversion exists (are you missing a cast?). Write `(HeroClass)number`. The other way round, `int n = chosen;` is CS0266 too.
            - A number with no name, let in by a cast or by TryParse, that later prints as a number. Check it with `Enum.IsDefined`.
            - Saving numbers, then adding a value in the middle of the enum. Every value after it gets a new number, and old saves change meaning. Give values fixed numbers, or save their names.
            """,
        UnderTheHood = """
            **A cast costs nothing.** An enum value is stored as its number, so `(int)chosen` and `(HeroClass)2` don't change anything: the same number is simply read as the other type. That's also why a cast can't tell whether a number has a name. Checking is a separate step, `Enum.IsDefined`, that you choose to do.

            **Zero needs no cast.** The number 0, written in the code, is the only one you can put in an enum variable without a cast: `HeroClass first = 0;` compiles. Every enum can hold 0, because it's what an enum variable starts as, such as each element of `new HeroClass[3]`. That's why the value numbered 0 is a good home for a sensible default, such as `None`.

            **How TryParse reads text.** If the text is a number, TryParse treats it like a cast: it gives you a value with that number, without checking for a name. Otherwise it compares the text with each value's name. There's also `Enum.Parse`, which stops the program with an exception when the text isn't a name; for anything a player types, TryParse is the safe choice.

            **Names or numbers in a save.** A name, such as `Mage`, keeps its meaning when values are added or moved. A number only does if every value has a fixed number written next to it. Emberfall's rule for its ids applies here too: once a number is used, it never changes, and it's never reused.

            **Older code.** GetValues with angle brackets arrived in .NET 5, in 2020. Older code lists an enum's values a longer way, with a word you'll meet later, typeof, and then has to cast each value back.
            """,
        Examples =
        [
            new WorkedExample(
                "Names and numbers",
                """
                HeroClass chosen = HeroClass.Rogue;
                Console.WriteLine($"{chosen} is number {(int)chosen}");

                HeroClass fromSave = (HeroClass)1;
                Console.WriteLine($"The save says {fromSave}");

                HeroClass broken = (HeroClass)7;
                Console.WriteLine($"A broken save says {broken}");
                Console.WriteLine($"Is it a real class? {Enum.IsDefined(broken)}");

                enum HeroClass
                {
                    Warrior,
                    Mage,
                    Rogue,
                }
                """,
                """
                This prints:

                ```text
                Rogue is number 2
                The save says Mage
                A broken save says 7
                Is it a real class? False
                ```

                Line 2 casts Rogue to an int inside the interpolation: Warrior is 0, Mage 1, Rogue 2.

                Line 4 casts 1 to a HeroClass, which is Mage. Line 7 casts 7, and the cast doesn't complain, even though no class has that number. Printed, it shows `7`, and `Enum.IsDefined` says it isn't a real class.

                **Try this:** add `Ranger` at the end of the enum and run it again. Ranger gets 3, and 7 still has no name.
                """),
            new WorkedExample(
                "Reading what the player typed",
                """
                string[] typed = ["Mage", "rogue", "Bard", "7"];

                foreach (string text in typed)
                {
                    if (Enum.TryParse(text, ignoreCase: true, out HeroClass chosen) && Enum.IsDefined(chosen))
                    {
                        Console.WriteLine($"{text}: you are a {chosen}.");
                    }
                    else
                    {
                        Console.WriteLine($"{text}: there's no such class.");
                    }
                }

                enum HeroClass
                {
                    Warrior,
                    Mage,
                    Rogue,
                }
                """,
                """
                This prints:

                ```text
                Mage: you are a Mage.
                rogue: you are a Rogue.
                Bard: there's no such class.
                7: there's no such class.
                ```

                The array stands in for four things a player might type. `Mage` matches a name exactly. `rogue` matches because of `ignoreCase: true`. `Bard` isn't a name, so TryParse gives false.

                `7` is the sneaky one. TryParse reads it as a number and gives true, with the value 7. It's `Enum.IsDefined` that turns it away.

                **Try this:** take out `&& Enum.IsDefined(chosen)` and run it. The last line becomes `7: you are a 7.`
                """),
            new WorkedExample(
                "Every value, numbered",
                """
                foreach (Rarity rarity in Enum.GetValues<Rarity>())
                {
                    string note = rarity >= Rarity.Rare ? " (worth showing off)" : "";
                    Console.WriteLine($"{(int)rarity}. {rarity}{note}");
                }

                enum Rarity
                {
                    Common = 1,
                    Uncommon = 2,
                    Rare = 3,
                    Epic = 4,
                }
                """,
                """
                This prints:

                ```text
                1. Common
                2. Uncommon
                3. Rare (worth showing off)
                4. Epic (worth showing off)
                ```

                The enum chooses its own numbers, starting from 1, so they can be saved and never change.

                `Enum.GetValues<Rarity>()` gives an array of all four values, and the foreach goes through it. `rarity >= Rarity.Rare` compares the numbers: 3 and 4 are at least 3.

                **Try this:** add `Legendary = 5` to the enum. The list grows by itself, with no other change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine((int)Weather.Storm);

                enum Weather
                {
                    Clear,
                    Rain,
                    Storm,
                }
                """,
                "What does this print?",
                ["2", "3", "Storm", "1"],
                0,
                "The numbers start at 0: Clear is 0, Rain 1 and Storm 2."),
            new PredictQuestion(
                """
                Weather today = (Weather)5;
                Console.WriteLine(today);

                enum Weather
                {
                    Clear,
                    Rain,
                    Storm,
                }
                """,
                "What does this print?",
                ["5", "Storm", "Clear", "Nothing: it stops with an exception"],
                0,
                "A cast never checks. today holds 5, which has no name, so it prints as the number."),
            new PredictQuestion(
                """
                bool found = Enum.TryParse("storm", out Weather today);
                Console.WriteLine(found);

                enum Weather
                {
                    Clear,
                    Rain,
                    Storm,
                }
                """,
                "What does this print?",
                ["False", "True", "Storm", "storm"],
                0,
                "Without ignoreCase: true, the case must match exactly. storm isn't Storm, so TryParse gives false."),
            new PredictQuestion(
                """
                Console.WriteLine((int)Rank.Captain);

                enum Rank
                {
                    Recruit = 1,
                    Soldier,
                    Sergeant = 10,
                    Captain,
                }
                """,
                "What does this print?",
                ["11", "4", "3", "10"],
                0,
                "A value with no number gets one more than the value before it. Sergeant is 10, so Captain is 11."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.16.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Show the number",
                Prompt = "This program prints `Epic is rarity number Epic`. Change the second `{drop}` to a cast, so it prints `Epic is rarity number 3`.",
                StarterCode = """
                    Rarity drop = Rarity.Epic;
                    Console.WriteLine($"{drop} is rarity number {drop}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Epic is rarity number 3",
                MustContain = ["(int)"],
                MustNotContain = ["number 3"],
                Hint = "(int)drop gives the number. It can go straight inside the braces.",
                Solution = """
                    Rarity drop = Rarity.Epic;
                    Console.WriteLine($"{drop} is rarity number {(int)drop}");

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Load the class",
                Prompt = """
                    A save file stores the hero's class as a number. Write an enum called `HeroClass` holding `Warrior`, `Mage` and `Rogue`. Start with `int saved = 2;`, turn it into a HeroClass with a cast, and print:

                    ```text
                    Loaded class: Rogue
                    ```
                    """,
                ExpectedOutput = "Loaded class: Rogue",
                MustContain = ["int saved = 2;", "(HeroClass)saved"],
                MustNotContain = ["HeroClass.Rogue", "class: Rogue"],
                Hint = "HeroClass loaded = (HeroClass)saved; then print loaded.",
                Solution = """
                    int saved = 2;
                    HeroClass loaded = (HeroClass)saved;
                    Console.WriteLine($"Loaded class: {loaded}");

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Type your class",
                Prompt = """
                    Write a program with the same HeroClass enum: `Warrior`, `Mage` and `Rogue`. Print `Choose a class:`, read a line, and turn it into a HeroClass with Enum.TryParse, ignoring case. If it works, print `You are a ` and the class with a full stop; if not, print `No such class.`

                    The check types `mage`, so the output should be:

                    ```text
                    Choose a class:
                    You are a Mage.
                    ```
                    """,
                ExpectedOutput = "Choose a class:\nYou are a Mage.",
                Input = ["mage"],
                MustContain = ["Enum.TryParse("],
                MustNotContain = ["You are a Mage"],
                Hint = "Read the line with Console.ReadLine() ?? \"\". Then if (Enum.TryParse(typed, ignoreCase: true, out HeroClass chosen)) { ... } else { ... }",
                Solution = """
                    Console.WriteLine("Choose a class:");
                    string typed = Console.ReadLine() ?? "";

                    if (Enum.TryParse(typed, ignoreCase: true, out HeroClass chosen))
                    {
                        Console.WriteLine($"You are a {chosen}.");
                    }
                    else
                    {
                        Console.WriteLine("No such class.");
                    }

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.3.e4",
                Tier = ExerciseTier.Core,
                Title = "A menu of every value",
                Prompt = """
                    Write an enum called `Difficulty` holding `Story`, `Classic` and `Heroic`. Get all its values with `Enum.GetValues<Difficulty>()`, and print them as a numbered menu with a for loop:

                    ```text
                    1. Story
                    2. Classic
                    3. Heroic
                    ```
                    """,
                ExpectedOutput = "1. Story\n2. Classic\n3. Heroic",
                MustContain = ["Enum.GetValues<Difficulty>()", "for ("],
                MustNotContain = ["\"Story", "\"Classic", "1. Story"],
                Hint = "Difficulty[] all = Enum.GetValues<Difficulty>(); then loop from 0 and print i + 1, a full stop and all[i].",
                Solution = """
                    Difficulty[] all = Enum.GetValues<Difficulty>();
                    for (int i = 0; i < all.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {all[i]}");
                    }

                    enum Difficulty
                    {
                        Story,
                        Classic,
                        Heroic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: numbered rarities",
                Prompt = """
                    Without looking back, write an enum called `Rarity` where Common is 1, Uncommon 2, Rare 3 and Epic 4, choosing the numbers yourself. Then print every value with its number, using Enum.GetValues and a foreach:

                    ```text
                    1 Common
                    2 Uncommon
                    3 Rare
                    4 Epic
                    ```
                    """,
                ExpectedOutput = "1 Common\n2 Uncommon\n3 Rare\n4 Epic",
                MustContain = ["Common = 1", "Enum.GetValues<Rarity>()", "(int)"],
                MustNotContain = ["\"1 ", "1 Common"],
                Hint = "Write = 1 after Common, and so on. In the loop, (int)rarity gives each number.",
                Solution = """
                    foreach (Rarity rarity in Enum.GetValues<Rarity>())
                    {
                        Console.WriteLine($"{(int)rarity} {rarity}");
                    }

                    enum Rarity
                    {
                        Common = 1,
                        Uncommon = 2,
                        Rare = 3,
                        Epic = 4,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rare or better?",
                Prompt = """
                    Write an enum called `Rarity` holding `Common`, `Uncommon`, `Rare` and `Epic`. Three times, print `Rarity?` and read a line. Turn it into a Rarity with TryParse, ignoring case, and check it with Enum.IsDefined too, since TryParse lets digits through. Then:

                    - if it isn't a rarity, print what was typed and `: not a rarity.`
                    - if it's rare or better, which you check with `>=`, print the rarity and `: worth showing off!`
                    - otherwise, print the rarity and `: keep looking.`

                    The check types `epic`, `common` and `golden`, so the output should be:

                    ```text
                    Rarity?
                    Epic: worth showing off!
                    Rarity?
                    Common: keep looking.
                    Rarity?
                    golden: not a rarity.
                    ```
                    """,
                ExpectedOutput = "Rarity?\nEpic: worth showing off!\nRarity?\nCommon: keep looking.\nRarity?\ngolden: not a rarity.",
                Input = ["epic", "common", "golden"],
                MustContain = ["Enum.TryParse(", "Enum.IsDefined(", ">= Rarity.Rare"],
                MustNotContain = ["Epic: worth"],
                Hint = "Put the reading and checking inside a for loop that runs 3 times. The first check is: if (!Enum.TryParse(typed, ignoreCase: true, out Rarity rarity) || !Enum.IsDefined(rarity)).",
                Solution = """
                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine("Rarity?");
                        string typed = Console.ReadLine() ?? "";

                        if (!Enum.TryParse(typed, ignoreCase: true, out Rarity rarity) || !Enum.IsDefined(rarity))
                        {
                            Console.WriteLine($"{typed}: not a rarity.");
                        }
                        else if (rarity >= Rarity.Rare)
                        {
                            Console.WriteLine($"{rarity}: worth showing off!");
                        }
                        else
                        {
                            Console.WriteLine($"{rarity}: keep looking.");
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Numbers that never change",
                Prompt = """
                    A save file stores a party's classes as numbers: 1 for Warrior, 2 for Mage and 3 for Rogue. Then someone added Cleric to the enum, between Warrior and Mage, and the old save now loads wrongly. Without moving any lines, give every value a fixed number: None 0, Warrior 1, Mage 2, Rogue 3, and Cleric, the newest, 4. Then it prints:

                    ```text
                    Warrior
                    Mage
                    Rogue
                    ```
                    """,
                StarterCode = """
                    int[] saved = [1, 2, 3];
                    foreach (int number in saved)
                    {
                        Console.WriteLine((HeroClass)number);
                    }

                    enum HeroClass
                    {
                        None,
                        Warrior,
                        Cleric,
                        Mage,
                        Rogue,
                    }
                    """,
                ExpectedOutput = "Warrior\nMage\nRogue",
                MustContain = ["Cleric = 4", "Mage = 2", "Rogue = 3"],
                MustNotContain = ["\"Warrior"],
                Hint = "Write = and the number after each value, in the enum. Nothing above it needs to change.",
                Solution = """
                    int[] saved = [1, 2, 3];
                    foreach (int number in saved)
                    {
                        Console.WriteLine((HeroClass)number);
                    }

                    enum HeroClass
                    {
                        None = 0,
                        Warrior = 1,
                        Cleric = 4,
                        Mage = 2,
                        Rogue = 3,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Choose your class",
                Prompt = """
                    Write the character creator's first screen. With a HeroClass enum holding `Warrior`, `Mage` and `Rogue`:

                    1. Print a numbered menu of every class, from `Enum.GetValues<HeroClass>()`.
                    2. Ask `Pick a class:` and read a number, until the player types a number on the menu. For anything else, print `That's not on the list.` and ask again.
                    3. Take the class from the array, work out its starting health with a switch expression (Warrior 120, Mage 90, Rogue 100, and `_` 100), and print it.

                    The check types `4`, `x` and `2`, so the output should be:

                    ```text
                    1. Warrior
                    2. Mage
                    3. Rogue
                    Pick a class:
                    That's not on the list.
                    Pick a class:
                    That's not on the list.
                    Pick a class:
                    You are a Mage with 90 health.
                    ```
                    """,
                ExpectedOutput = "1. Warrior\n2. Mage\n3. Rogue\nPick a class:\nThat's not on the list.\nPick a class:\nThat's not on the list.\nPick a class:\nYou are a Mage with 90 health.",
                Input = ["4", "x", "2"],
                MustContain = ["Enum.GetValues<HeroClass>()", "int.TryParse("],
                MustNotContain = ["\"1. ", "Mage with 90"],
                Hint = "Keep picked at 0 until a good number arrives: while (picked == 0) { ... }. A good number parses, and is from 1 to classes.Length. Then classes[picked - 1] is the class.",
                Solution = """
                    HeroClass[] classes = Enum.GetValues<HeroClass>();
                    for (int i = 0; i < classes.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {classes[i]}");
                    }

                    int picked = 0;
                    while (picked == 0)
                    {
                        Console.WriteLine("Pick a class:");
                        string typed = Console.ReadLine() ?? "";
                        if (int.TryParse(typed, out int number) && number >= 1 && number <= classes.Length)
                        {
                            picked = number;
                        }
                        else
                        {
                            Console.WriteLine("That's not on the list.");
                        }
                    }

                    HeroClass chosen = classes[picked - 1];
                    int health = chosen switch
                    {
                        HeroClass.Warrior => 120,
                        HeroClass.Mage => 90,
                        HeroClass.Rogue => 100,
                        _ => 100,
                    };
                    Console.WriteLine($"You are a {chosen} with {health} health.");

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.16.3.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0266**: Cannot implicitly convert type 'int' to 'HeroClass'. An explicit conversion exists (are you missing a cast?). Fix it so it prints:

                    ```text
                    Loaded: Mage
                    ```
                    """,
                BrokenCode = """
                    int saved = 1;
                    HeroClass loaded = saved;
                    Console.WriteLine($"Loaded: {loaded}");

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
                ExpectedOutput = "Loaded: Mage",
                Hint = "An int doesn't turn into an enum value by itself. What do you write to ask for the conversion?",
                Solution = """
                    int saved = 1;
                    HeroClass loaded = (HeroClass)saved;
                    Console.WriteLine($"Loaded: {loaded}");

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.16.3.d2",
                Prompt = """
                    The player typed `rogue`, but this prints `No such class.`. Fix it so it prints:

                    ```text
                    You are a Rogue.
                    ```
                    """,
                BrokenCode = """
                    string typed = "rogue";

                    if (Enum.TryParse(typed, out HeroClass chosen))
                    {
                        Console.WriteLine($"You are a {chosen}.");
                    }
                    else
                    {
                        Console.WriteLine("No such class.");
                    }

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
                ExpectedOutput = "You are a Rogue.",
                Hint = "By default, TryParse wants the capitals to match exactly. Which named argument changes that?",
                Solution = """
                    string typed = "rogue";

                    if (Enum.TryParse(typed, ignoreCase: true, out HeroClass chosen))
                    {
                        Console.WriteLine($"You are a {chosen}.");
                    }
                    else
                    {
                        Console.WriteLine("No such class.");
                    }

                    enum HeroClass
                    {
                        Warrior,
                        Mage,
                        Rogue,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an enum value's underlying value?",
                null,
                ["The whole number C# stores for it", "Its name as text", "The enum it belongs to", "How many values the enum has"],
                0,
                "Every enum value is stored as a whole number: 0 for the first, 1 for the next, unless you choose them yourself."),
            new QuizQuestion(
                "With enum HeroClass { Warrior, Mage, Rogue }, what is (int)HeroClass.Rogue?",
                null,
                ["2", "3", "1", "Rogue"],
                0,
                "The numbers start at 0, so Rogue, the third value, is 2."),
            new QuizQuestion(
                "With the same enum, what does (HeroClass)9 give?",
                null,
                ["A HeroClass with no name, which prints as 9", "Error CS0266", "Rogue, the last value", "An exception when it runs"],
                0,
                "A cast never checks whether the number has a name. Enum.IsDefined is how you check."),
            new QuizQuestion(
                "Which line turns the text in typed into a HeroClass, ignoring capitals?",
                null,
                ["Enum.TryParse(typed, ignoreCase: true, out HeroClass chosen)", "HeroClass chosen = (HeroClass)typed;", "HeroClass chosen = typed;", "Enum.TryParse(typed, out string chosen)"],
                0,
                "Enum.TryParse reads text into an enum value. The out variable's type says which enum, and ignoreCase: true lets rogue match Rogue."),
            new QuizQuestion(
                "Why give enum values fixed numbers, or save their names, rather than rely on the automatic numbers?",
                null,
                ["Adding a value in the middle gives every value after it a new number", "Names take less room than numbers", "The automatic numbers change every time the program runs", "The automatic numbers can't be cast"],
                0,
                "The automatic numbers follow the order of the values. Insert one, and old saves that stored numbers now point at different values."),
        ],
        RecapCards =
        [
            new RecapCard("1.16.3.c1", "How do you get an enum value's number, and back?", "(int)value gives its underlying value, and (HeroClass)number gives the value with that number."),
            new RecapCard("1.16.3.c2", "Does a cast to an enum check the number?", "No. (HeroClass)9 is a HeroClass with no name. Enum.IsDefined(value) says whether it has one."),
            new RecapCard("1.16.3.c3", "How do you turn typed text into an enum value safely?", "Enum.TryParse(text, ignoreCase: true, out HeroClass chosen) gives true and the value, or false. Check Enum.IsDefined too, because digits get through."),
            new RecapCard("1.16.3.c4", "How do you get every value of an enum?", "Enum.GetValues<HeroClass>() gives an array of them all, in order of their numbers."),
        ],
    };

    private static LessonContent FlagsEnums() => new()
    {
        LessonId = "1.16.4",
        Concept = """
            An ordinary enum holds one value at a time: an item is Rare or Epic, never both. Some facts combine, though. A hero can be poisoned and burning and stunned, all at once. Lesson 1.10.10 kept facts like these in the bits of an int, with a constant for each bit. A **flags enum** gives those bits names and a type of their own: it's an enum whose values are single bits, so one value can hold several of them at once.

            Think of the badges pinned to an adventurer's sash. Each badge is either there or not, and any mix is possible: none, one, or all of them. A flags enum value is the whole sash.

            **A flags enum:**

            ```
            Effects effects = Effects.None;
            effects |= Effects.Poisoned;
            effects |= Effects.Burning;
            Console.WriteLine($"Effects: {effects}");
            Console.WriteLine($"Burning? {effects.HasFlag(Effects.Burning)}");
            Console.WriteLine($"Stunned? {effects.HasFlag(Effects.Stunned)}");

            [Flags]
            enum Effects
            {
                None = 0,
                Poisoned = 1,
                Burning = 2,
                Stunned = 4,
                Frozen = 8,
            }
            ```

            ```text
            Effects: Poisoned, Burning
            Burning? True
            Stunned? False
            ```

            **Piece by piece:**

            - `[Flags]` is an **attribute**: extra information about code, written in square brackets just above it. This one tells .NET that the enum's values combine, so a mix prints as the names in it, separated by commas. Without it, `Poisoned | Burning` would print as `3`.
            - Each value is a different power of two, 1, 2, 4 and 8, so each has a bit of its own, just like the constants in lesson 1.10.10.
            - `None = 0` names the value with nothing switched on.
            - `|=` switches a flag on, exactly as it did for ints.
            - `HasFlag` gives true when a flag is on.
            - Name a flags enum in the plural, Effects rather than Effect, because one value can hold several.

            **You choose the numbers.** C# doesn't number flags for you. Left alone, the values would be 0, 1, 2 and 3, and `Poisoned | Burning`, which is 1 | 2, would be 3: the same as Stunned.

            **The four moves:**

            - Switch on: `effects |= Effects.Burning;`
            - Switch off: `effects &= ~Effects.Burning;`
            - Flip: `effects ^= Effects.Frozen;`
            - Test: `effects.HasFlag(Effects.Burning)`

            To ask whether nothing at all is switched on, compare with None: `effects == Effects.None`.

            **Several at once.** `Effects.Stunned | Effects.Frozen` is one value with two bits on. Given that, HasFlag is true only when both are on. To ask whether either is on, keep only those bits with `&` and compare with None: `(effects & cantAct) != Effects.None`.

            **When to use one.** Only when the values really combine: status effects, the keys on a ring, the kinds of damage a monster resists. A rarity is one at a time, so it stays an ordinary enum. You've met a flags enum from .NET already: StringSplitOptions, from lesson 1.9.5, which is why `StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries` asks for both.

            **Common mistakes:**

            - Values that aren't powers of two. Nothing complains, but mixes land on other values.
            - `effects &= Effects.Burning;` without the `~`. That keeps only Burning, instead of switching it off.
            - No brackets round a test: `effects & Effects.Burning != Effects.None` is **CS0019**, Operator '&' cannot be applied to operands of type 'Effects' and 'bool'. The `!=` goes first, as in lesson 1.10.10. Add brackets, or use HasFlag.
            - Forgetting `[Flags]`, so mixes print as numbers.
            - `HasFlag(Effects.None)`, which is always true, because there are no bits to check. Use `== Effects.None`.
            """,
        UnderTheHood = """
            **Still just a number.** `[Flags]` changes nothing about how values are stored or combined. `Effects.Poisoned | Effects.Burning` is the number 3 either way, and `|`, `&`, `^` and `~` work on every enum, with the attribute or without it. The compiler doesn't check that the values are powers of two, either. What the attribute changes is how a value is turned into text.

            **How a mix prints.** If one value has exactly that number, you get its name. Otherwise .NET finds the values whose bits are all on, and lists their names, smallest number first, separated by commas. If some bits belong to no value at all, it gives up and prints the number.

            **Naming a mix.** A flags enum can name a common mix as a value of its own: `CantAct = Stunned | Frozen`. When exactly those two are on, the value prints as `CantAct`.

            **Reading it back.** Enum.TryParse, from lesson 1.16.3, understands names separated by commas, so `"Poisoned, Burning"` reads back as both flags. A flags value can be saved as text and loaded again.

            **HasFlag is a bit test.** `effects.HasFlag(flag)` means `(effects & flag) == flag`: are all of flag's bits on? Old advice says to avoid HasFlag because it was slow. Since .NET Core 2.1, .NET turns it into that same bit test while your program runs, so use whichever reads better.

            **How many fit.** An enum is stored as an int unless you say otherwise, so it has room for 32 flags. Emberfall keeps to at most 6 to 8 status effects in the whole game, so there's plenty of room.
            """,
        Examples =
        [
            new WorkedExample(
                "Effects on and off",
                """
                Effects effects = Effects.None;
                effects |= Effects.Poisoned;
                effects |= Effects.Burning;
                Console.WriteLine($"After the fire trap: {effects}");

                effects &= ~Effects.Poisoned;
                Console.WriteLine($"After an antidote: {effects}");

                effects ^= Effects.Stunned;
                Console.WriteLine($"A blow to the head: {effects}");

                effects ^= Effects.Stunned;
                effects &= ~Effects.Burning;
                Console.WriteLine($"After a rest: {effects}");

                [Flags]
                enum Effects
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                }
                """,
                """
                This prints:

                ```text
                After the fire trap: Poisoned, Burning
                After an antidote: Burning
                A blow to the head: Burning, Stunned
                After a rest: None
                ```

                The hero starts with no effects. Two `|=` lines switch on Poisoned and Burning, and the mix prints as both names.

                `&= ~Effects.Poisoned` keeps every bit except Poisoned's, which switches poison off and leaves the fire burning. `^=` flips Stunned on, and the second `^=` flips it off again. Once everything is off, the value is 0, which is None, so it prints as None.

                **Try this:** delete the `[Flags]` line and run it again. The mixes print as numbers: 3, then 6.
                """),
            new WorkedExample(
                "One, all or any",
                """
                Effects effects = Effects.Stunned | Effects.Poisoned;
                Effects cantAct = Effects.Stunned | Effects.Frozen;

                Console.WriteLine($"Poisoned? {effects.HasFlag(Effects.Poisoned)}");
                Console.WriteLine($"Stunned and frozen? {effects.HasFlag(cantAct)}");
                Console.WriteLine($"Stunned or frozen? {(effects & cantAct) != Effects.None}");
                Console.WriteLine($"Healthy? {effects == Effects.None}");

                [Flags]
                enum Effects
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                    Frozen = 8,
                }
                """,
                """
                This prints:

                ```text
                Poisoned? True
                Stunned and frozen? False
                Stunned or frozen? True
                Healthy? False
                ```

                `cantAct` holds two flags in one value. HasFlag with it asks whether both are on, and only Stunned is, so the answer is false.

                `effects & cantAct` keeps only the bits that are on in both: here, Stunned. That isn't None, so at least one of them is on, and the hero can't act this turn.

                **Try this:** switch Frozen on too, with `effects |= Effects.Frozen;` before the first WriteLine, and watch the second answer change.
                """),
            new WorkedExample(
                "A flags enum from .NET",
                """
                string list = " bread , cheese,, apples ";
                string[] items = list.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                foreach (string item in items)
                {
                    Console.WriteLine($"[{item}]");
                }
                """,
                """
                This prints:

                ```text
                [bread]
                [cheese]
                [apples]
                ```

                StringSplitOptions is a flags enum that comes with .NET. Joining two of its values with `|` makes one value that asks Split for both: trim the spaces off each piece, and leave out the empty one between the two commas.

                **Try this:** pass only `StringSplitOptions.TrimEntries`, and see the empty piece come back as `[]`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Effects effects = Effects.Burning | Effects.Frozen;
                Console.WriteLine(effects);

                [Flags]
                enum Effects
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                    Stunned = 4,
                    Frozen = 8,
                }
                """,
                "What does this print?",
                ["Burning, Frozen", "10", "Burning | Frozen", "Frozen"],
                0,
                "With [Flags], a mix prints as the names in it, smallest number first, separated by commas."),
            new PredictQuestion(
                """
                Effects effects = Effects.Poisoned | Effects.Burning;
                effects &= ~Effects.Poisoned;
                Console.WriteLine(effects.HasFlag(Effects.Poisoned));

                [Flags]
                enum Effects
                {
                    None = 0,
                    Poisoned = 1,
                    Burning = 2,
                }
                """,
                "What does this print?",
                ["False", "True", "Burning", "Poisoned"],
                0,
                "&= ~Effects.Poisoned switches Poisoned off and leaves Burning on, so HasFlag(Effects.Poisoned) is false."),
            new PredictQuestion(
                """
                Effects effects = Effects.Poisoned | Effects.Burning;
                Console.WriteLine(effects);

                [Flags]
                enum Effects
                {
                    None,
                    Poisoned,
                    Burning,
                    Stunned,
                }
                """,
                "What does this print?",
                ["Stunned", "Poisoned, Burning", "3", "None"],
                0,
                "Nobody chose the numbers, so they're 0, 1, 2 and 3. Poisoned | Burning is 1 | 2, which is 3: exactly Stunned's number."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.16.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Catch fire",
                Prompt = "The hero is poisoned. Add one line that switches Burning on too, with `|=`, so it prints `Effects: Poisoned, Burning`.",
                StarterCode = """
                    Effects effects = Effects.None;
                    effects |= Effects.Poisoned;
                    Console.WriteLine($"Effects: {effects}");

                    [Flags]
                    enum Effects
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                    }
                    """,
                ExpectedOutput = "Effects: Poisoned, Burning",
                MustContain = ["|= Effects.Burning"],
                MustNotContain = ["Effects: Poisoned"],
                Hint = "Copy the line that switches Poisoned on, and change the flag. It goes before the WriteLine.",
                Solution = """
                    Effects effects = Effects.None;
                    effects |= Effects.Poisoned;
                    effects |= Effects.Burning;
                    Console.WriteLine($"Effects: {effects}");

                    [Flags]
                    enum Effects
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
                Id = "1.16.4.e2",
                Tier = ExerciseTier.Core,
                Title = "What the bear resists",
                Prompt = """
                    Write a flags enum called `Resists` with `None` 0, `Fire` 1, `Frost` 2 and `Poison` 4. A cave bear resists fire and poison: make a Resists variable holding both, joined with `|`, and print it:

                    ```text
                    Cave bear resists: Fire, Poison
                    ```
                    """,
                ExpectedOutput = "Cave bear resists: Fire, Poison",
                MustContain = ["[Flags]", "enum Resists", " | "],
                MustNotContain = ["resists: Fire"],
                Hint = "Put [Flags] on the line above enum Resists, and give each value its number with =. The variable is Resists bear = Resists.Fire | Resists.Poison;",
                Solution = """
                    Resists bear = Resists.Fire | Resists.Poison;
                    Console.WriteLine($"Cave bear resists: {bear}");

                    [Flags]
                    enum Resists
                    {
                        None = 0,
                        Fire = 1,
                        Frost = 2,
                        Poison = 4,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Check each flag",
                Prompt = """
                    Write a flags enum called `Effects` with `None` 0, `Poisoned` 1, `Burning` 2 and `Stunned` 4. Start with a variable holding Burning and Stunned, and print whether each of the three is on, with HasFlag:

                    ```text
                    Poisoned: False
                    Burning: True
                    Stunned: True
                    ```
                    """,
                ExpectedOutput = "Poisoned: False\nBurning: True\nStunned: True",
                MustContain = ["[Flags]", ".HasFlag("],
                MustNotContain = ["True", "False"],
                Hint = "effects.HasFlag(Effects.Poisoned) gives true or false. Put it inside an interpolated string, once for each flag.",
                Solution = """
                    Effects effects = Effects.Burning | Effects.Stunned;
                    Console.WriteLine($"Poisoned: {effects.HasFlag(Effects.Poisoned)}");
                    Console.WriteLine($"Burning: {effects.HasFlag(Effects.Burning)}");
                    Console.WriteLine($"Stunned: {effects.HasFlag(Effects.Stunned)}");

                    [Flags]
                    enum Effects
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
                Id = "1.16.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The antidote",
                Prompt = "An antidote cures poison, and only poison. Add one line where the comment is that switches Poisoned off, so it prints `After the antidote: Burning, Stunned`.",
                StarterCode = """
                    Effects effects = Effects.Poisoned | Effects.Burning | Effects.Stunned;
                    // Drink the antidote here.
                    Console.WriteLine($"After the antidote: {effects}");

                    [Flags]
                    enum Effects
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                        Stunned = 4,
                    }
                    """,
                ExpectedOutput = "After the antidote: Burning, Stunned",
                MustContain = ["~Effects.Poisoned"],
                MustNotContain = ["effects = Effects.Burning"],
                Hint = "&= with ~ keeps every bit except the one you name.",
                Solution = """
                    Effects effects = Effects.Poisoned | Effects.Burning | Effects.Stunned;
                    effects &= ~Effects.Poisoned;
                    Console.WriteLine($"After the antidote: {effects}");

                    [Flags]
                    enum Effects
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
                Id = "1.16.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the key ring",
                Prompt = """
                    Without looking back, write a flags enum called `Keys` with `None` 0, `Copper` 1, `Silver` 2 and `Gold` 4. The hero starts with no keys, finds the copper key, finds the gold key, then uses the copper key up. Print the ring at the start and after each step:

                    ```text
                    Ring: None
                    Ring: Copper
                    Ring: Copper, Gold
                    Ring: Gold
                    ```
                    """,
                ExpectedOutput = "Ring: None\nRing: Copper\nRing: Copper, Gold\nRing: Gold",
                MustContain = ["[Flags]", "|=", "&= ~"],
                MustNotContain = ["Ring: None", "Ring: Copper", "Ring: Gold"],
                Hint = "Start with Keys ring = Keys.None; Finding a key is |=, and using one up is &= ~.",
                Solution = """
                    Keys ring = Keys.None;
                    Console.WriteLine($"Ring: {ring}");

                    ring |= Keys.Copper;
                    Console.WriteLine($"Ring: {ring}");

                    ring |= Keys.Gold;
                    Console.WriteLine($"Ring: {ring}");

                    ring &= ~Keys.Copper;
                    Console.WriteLine($"Ring: {ring}");

                    [Flags]
                    enum Keys
                    {
                        None = 0,
                        Copper = 1,
                        Silver = 2,
                        Gold = 4,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Who can act?",
                Prompt = """
                    A hero who is stunned or frozen loses their turn. Write a flags enum called `Effects` with `None` 0, `Poisoned` 1, `Burning` 2, `Stunned` 4 and `Frozen` 8, and this party:

                    ```
                    Effects[] party = [Effects.Poisoned, Effects.Burning | Effects.Stunned, Effects.None, Effects.Frozen];
                    ```

                    Make `Effects cantAct = Effects.Stunned | Effects.Frozen;`, and with a for loop, print each hero's effects and whether they can act:

                    ```text
                    Hero 1 (Poisoned): can act
                    Hero 2 (Burning, Stunned): can't act
                    Hero 3 (None): can act
                    Hero 4 (Frozen): can't act
                    ```
                    """,
                ExpectedOutput = "Hero 1 (Poisoned): can act\nHero 2 (Burning, Stunned): can't act\nHero 3 (None): can act\nHero 4 (Frozen): can't act",
                MustContain = ["[Flags]", "cantAct", "for ("],
                MustNotContain = ["(Poisoned)", "(Burning, Stunned)"],
                Hint = "A hero can't act when (party[i] & cantAct) != Effects.None. Pick the words with ?:, and number the heroes with i + 1.",
                Solution = """
                    Effects[] party = [Effects.Poisoned, Effects.Burning | Effects.Stunned, Effects.None, Effects.Frozen];
                    Effects cantAct = Effects.Stunned | Effects.Frozen;

                    for (int i = 0; i < party.Length; i++)
                    {
                        bool blocked = (party[i] & cantAct) != Effects.None;
                        string verdict = blocked ? "can't act" : "can act";
                        Console.WriteLine($"Hero {i + 1} ({party[i]}): {verdict}");
                    }

                    [Flags]
                    enum Effects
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
                Id = "1.16.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Give each flag a bit",
                Prompt = """
                    Nobody chose this flags enum's numbers, so Poisoned and Burning together come out as Stunned. Give each value its own number: None 0, Poisoned 1, Burning 2 and Stunned 4. Then it prints:

                    ```text
                    Effects: Poisoned, Burning
                    ```
                    """,
                StarterCode = """
                    Effects effects = Effects.Poisoned | Effects.Burning;
                    Console.WriteLine($"Effects: {effects}");

                    [Flags]
                    enum Effects
                    {
                        None,
                        Poisoned,
                        Burning,
                        Stunned,
                    }
                    """,
                ExpectedOutput = "Effects: Poisoned, Burning",
                MustContain = ["Stunned = 4"],
                MustNotContain = ["Effects: Poisoned"],
                Hint = "Write = and the number after each value. Each must be a power of two, so no two mixes can land on the same number.",
                Solution = """
                    Effects effects = Effects.Poisoned | Effects.Burning;
                    Console.WriteLine($"Effects: {effects}");

                    [Flags]
                    enum Effects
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
                Id = "1.16.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Four rounds of trouble",
                Prompt = """
                    A hero with 50 health walks through four rounds of trouble. Write a flags enum called `Effects` with `None` 0, `Poisoned` 1 and `Burning` 2, and start with no effects. The rounds are:

                    ```
                    string[] happenings = ["poison dart", "fire trap", "river", "antidote"];
                    ```

                    Each round, update the effects with a switch expression on what happens: a poison dart switches Poisoned on, a fire trap switches Burning on, a river puts out Burning, an antidote cures Poisoned, and anything else changes nothing. Then, still in that round, poison takes 3 health and burning takes 5. Print a line for each round:

                    ```text
                    Round 1: health 47 (Poisoned)
                    Round 2: health 39 (Poisoned, Burning)
                    Round 3: health 36 (Poisoned)
                    Round 4: health 36 (None)
                    ```
                    """,
                ExpectedOutput = "Round 1: health 47 (Poisoned)\nRound 2: health 39 (Poisoned, Burning)\nRound 3: health 36 (Poisoned)\nRound 4: health 36 (None)",
                MustContain = ["[Flags]", "HasFlag(", "~Effects."],
                MustNotContain = ["health 47", "(Poisoned)"],
                Hint = "Each arm gives the new effects, such as \"fire trap\" => effects | Effects.Burning, and _ => effects keeps them as they are. Then two ifs with HasFlag take the health.",
                Solution = """
                    string[] happenings = ["poison dart", "fire trap", "river", "antidote"];
                    Effects effects = Effects.None;
                    int health = 50;

                    for (int round = 1; round <= happenings.Length; round++)
                    {
                        effects = happenings[round - 1] switch
                        {
                            "poison dart" => effects | Effects.Poisoned,
                            "fire trap" => effects | Effects.Burning,
                            "river" => effects & ~Effects.Burning,
                            "antidote" => effects & ~Effects.Poisoned,
                            _ => effects,
                        };

                        if (effects.HasFlag(Effects.Poisoned))
                        {
                            health -= 3;
                        }
                        if (effects.HasFlag(Effects.Burning))
                        {
                            health -= 5;
                        }
                        Console.WriteLine($"Round {round}: health {health} ({effects})");
                    }

                    [Flags]
                    enum Effects
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.16.4.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0019**: Operator '&' cannot be applied to operands of type 'Effects' and 'bool'. Fix the test so it prints:

                    ```text
                    You're on fire!
                    ```
                    """,
                BrokenCode = """
                    Effects effects = Effects.Burning;

                    if (effects & Effects.Burning != Effects.None)
                    {
                        Console.WriteLine("You're on fire!");
                    }

                    [Flags]
                    enum Effects
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                    }
                    """,
                ExpectedOutput = "You're on fire!",
                Hint = "!= is worked out before &. Brackets change the order, or HasFlag does the test for you.",
                Solution = """
                    Effects effects = Effects.Burning;

                    if (effects.HasFlag(Effects.Burning))
                    {
                        Console.WriteLine("You're on fire!");
                    }

                    [Flags]
                    enum Effects
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.16.4.d2",
                Prompt = """
                    The antidote should cure the poison and leave the fire burning, but this prints `After the antidote: Poisoned`. Fix it so it prints:

                    ```text
                    After the antidote: Burning
                    ```
                    """,
                BrokenCode = """
                    Effects effects = Effects.Poisoned | Effects.Burning;
                    effects &= Effects.Poisoned;
                    Console.WriteLine($"After the antidote: {effects}");

                    [Flags]
                    enum Effects
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                    }
                    """,
                ExpectedOutput = "After the antidote: Burning",
                Hint = "&= with a flag keeps only that flag. To keep everything except it, what goes in front of the flag?",
                Solution = """
                    Effects effects = Effects.Poisoned | Effects.Burning;
                    effects &= ~Effects.Poisoned;
                    Console.WriteLine($"After the antidote: {effects}");

                    [Flags]
                    enum Effects
                    {
                        None = 0,
                        Poisoned = 1,
                        Burning = 2,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a flags enum?",
                null,
                ["An enum whose values are single bits, so one value can hold several of them", "An enum with exactly two values", "An enum that can't be printed", "An enum whose values are strings"],
                0,
                "Each value has a bit of its own, so they can be combined with | and tested one by one."),
            new QuizQuestion(
                "What is an attribute, such as [Flags]?",
                null,
                ["Extra information about code, written in square brackets above it", "One of an enum's values", "A comment the compiler skips", "A kind of variable"],
                0,
                "An attribute adds information to the code below it. [Flags] tells .NET that the enum's values combine."),
            new QuizQuestion(
                "Why are a flags enum's values 1, 2, 4 and 8, and not 1, 2, 3 and 4?",
                null,
                ["Each needs a bit of its own, so mixes don't land on other values", "Odd numbers aren't allowed in enums", "Otherwise it doesn't compile", "So they print faster"],
                0,
                "With 1, 2 and 3, the mix 1 | 2 is 3, the same as the third value. Powers of two never overlap."),
            new QuizQuestion(
                "Which line switches Burning off, and leaves the rest as they are?",
                null,
                ["effects &= ~Effects.Burning;", "effects &= Effects.Burning;", "effects |= Effects.Burning;", "effects = Effects.None;"],
                0,
                "~ flips every bit, so & ~Effects.Burning keeps everything except Burning. Without the ~, only Burning would be kept."),
            new QuizQuestion(
                "What does a mix of values print as, when the enum has [Flags]?",
                null,
                ["The names in it, separated by commas", "Its number", "Only the first name", "The enum's name"],
                0,
                "Poisoned | Burning prints as Poisoned, Burning. Without [Flags], it would print as 3."),
        ],
        RecapCards =
        [
            new RecapCard("1.16.4.c1", "What is a flags enum?", "An enum marked [Flags] whose values are single bits, 1, 2, 4, 8 and so on, so one value can hold several at once."),
            new RecapCard("1.16.4.c2", "What are the four moves with flags?", "Switch on with |=, switch off with &= ~, flip with ^=, and test with HasFlag."),
            new RecapCard("1.16.4.c3", "What does the [Flags] attribute change?", "Only how a mix prints: as names separated by commas, instead of a number. The operators work without it."),
            new RecapCard("1.16.4.c4", "How do you ask whether any of several flags is on?", "Keep only those bits with & and compare with None: (effects & cantAct) != Effects.None."),
        ],
    };

    private static LessonContent TuplesSeveralValuesTogether() => new()
    {
        LessonId = "1.16.5",
        Concept = """
            A method gives back one value. Often you want two: the weakest and the strongest hit of a fight, each hero's share of the gold and what's left over, a foe's name and its health. Lesson 1.13.4 did it with out parameters, which works, but takes a variable for every value and an out on every one. A **tuple** is simpler: it groups a few values together as one value, without making a type of your own.

            Think of two things tied up with string into one parcel. You don't build a crate for a short trip; you tie them together, carry them as one, and untie them when you arrive.

            **Your first tuple:**

            ```
            (string, int) hero = ("Ayla", 12);
            Console.WriteLine(hero);
            Console.WriteLine($"{hero.Item1} is level {hero.Item2}.");
            ```

            ```text
            (Ayla, 12)
            Ayla is level 12.
            ```

            **Piece by piece:**

            - `("Ayla", 12)` makes a tuple: values in brackets, separated by commas.
            - `(string, int)` is its type, written the same way: a string, then an int, in that order.
            - `hero.Item1` is the first value and `hero.Item2` the second. They count from 1, not from 0 as array indexes do.
            - Printing a whole tuple shows its values in brackets, with a comma between them.

            **Two values from one method.** This is what tuples are for most of all. The return type is a tuple type, and the return statement makes the tuple:

            ```
            (int, int) LowestAndHighest(int[] values)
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
            ```

            The caller gets both at once: `(int, int) range = LowestAndHighest(rolls);`, then `range.Item1` and `range.Item2`. .NET does the same: `Math.DivRem(17, 5)` gives back the tuple `(3, 2)`, the result of the division and the remainder.

            **The rules:**

            1. A tuple holds two or more values, of any types: `(int, int)`, `(string, bool, double)`.
            2. Its type lists the types in brackets, in the same order as the values.
            3. Read the values with Item1, Item2, Item3 and so on.
            4. `var` works: `var hero = ("Ayla", 12);` makes a `(string, int)`.
            5. A tuple's values can be changed: `hero.Item2++;`.
            6. A tuple is copied when you assign it, like an int. Change the copy, and the original stays as it was. That's the opposite of the arrays in lesson 1.15.5.
            7. `==` and `!=` compare two tuples value by value: `(3, 4) == (3, 4)` is true.
            8. A tuple type goes anywhere a type goes: variables, parameters, return types, and arrays such as `(string, int)[]`.

            **Common mistakes:**

            - Counting from 0. `hero.Item0` is **CS1061**, '(string, int)' does not contain a definition for 'Item0'.
            - Values in the wrong order. `(string, int) hero = (12, "Ayla");` is **CS0029**, Cannot implicitly convert type 'int' to 'string'.
            - Mixing up which is which. If a method gives back the highest first and the caller reads Item1 as the lowest, nothing complains: they're both ints. The next lesson fixes that, with names.
            """,
        UnderTheHood = """
            **A type that comes with .NET.** `(string, int)` is C#'s short way of writing a type called ValueTuple, built into .NET. Its values are kept in parts called Item1, Item2 and so on, which is why those are the names you use, and why you can change them.

            **Copied, like a number.** A tuple's values are kept right inside the variable, the way an int's are, not somewhere else with the variable pointing at them, as an array's are. So `b = a` copies the values themselves, and changing b can't touch a. Unit 2.11 explains these two ways of storing values.

            **How == works.** `a == b` on two tuples is turned into a comparison of each pair of values, from left to right, joined with `&&`: first `a.Item1 == b.Item1`, then `a.Item2 == b.Item2`. Like any `&&`, it stops at the first pair that differs.

            **How big can it get?** A tuple can hold many values, but past three or so, nobody remembers which Item is which. Lesson 1.16.7 looks at when a group of values deserves a type of its own instead.

            **The older Tuple.** Before C# 7 brought these tuples, in 2017, .NET already had a different class called Tuple, made with `Tuple.Create("Ayla", 12)`, whose values can't be changed. You'll see it in older code. In new code, write `("Ayla", 12)`.
            """,
        Examples =
        [
            new WorkedExample(
                "Your first tuple",
                """
                (string, int) hero = ("Ayla", 12);
                Console.WriteLine(hero);
                Console.WriteLine($"{hero.Item1} is level {hero.Item2}.");

                hero.Item2++;
                Console.WriteLine($"Level up! {hero.Item1} is level {hero.Item2}.");
                """,
                """
                This prints:

                ```text
                (Ayla, 12)
                Ayla is level 12.
                Level up! Ayla is level 13.
                ```

                Line 1 makes a tuple of a string and an int, and keeps it in `hero`, whose type is `(string, int)`. Line 2 prints the whole tuple; line 3 prints its two values separately, Item1 and Item2.

                `hero.Item2++` adds 1 to the second value, just as `++` adds 1 to any int variable.

                **Try this:** add a third value, the hero's class, so the type becomes `(string, int, string)`, and print it with Item3.
                """),
            new WorkedExample(
                "Two answers from one method",
                """
                int[] rolls = [7, 19, 3, 12, 15];
                (int, int) range = LowestAndHighest(rolls);
                Console.WriteLine($"Lowest roll: {range.Item1}");
                Console.WriteLine($"Highest roll: {range.Item2}");

                (int, int) LowestAndHighest(int[] values)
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
                This prints:

                ```text
                Lowest roll: 3
                Highest roll: 19
                ```

                The method's return type is `(int, int)`, so it gives back two ints in one value. `return (lowest, highest);` makes that tuple from the two local variables.

                The caller keeps the result in `range`, and reads the lowest as Item1 and the highest as Item2, in the order the method put them in.

                **Try this:** make the method give back three values, adding the total of the rolls, and print it with Item3.
                """),
            new WorkedExample(
                "Copied, and compared by value",
                """
                (int, int) camp = (3, 4);
                (int, int) scout = camp;
                scout.Item1 += 2;

                Console.WriteLine($"Camp: {camp}");
                Console.WriteLine($"Scout: {scout}");
                Console.WriteLine($"Same place? {camp == scout}");

                scout.Item1 -= 2;
                Console.WriteLine($"Back at camp? {camp == scout}");
                """,
                """
                This prints:

                ```text
                Camp: (3, 4)
                Scout: (5, 4)
                Same place? False
                Back at camp? True
                ```

                `scout = camp` copies both values into scout. Moving the scout two squares east changes scout's Item1, and the camp stays where it was.

                `==` compares the tuples value by value. After the scout walks back, both values match again, so they're equal.

                **Try this:** make `camp` and `scout` arrays, `int[] camp = [3, 4];`, and do the same. This time, moving the scout moves the camp too, because both names refer to one array.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                (string, int) potion = ("Healing draught", 30);
                Console.WriteLine(potion.Item2);
                """,
                "What does this print?",
                ["30", "Healing draught", "(Healing draught, 30)", "Nothing: it doesn't compile, because the values count from 0"],
                0,
                "Item1 is the first value and Item2 the second, so Item2 is 30."),
            new PredictQuestion(
                """
                (int, int) a = (2, 5);
                (int, int) b = a;
                b.Item2 = 9;
                Console.WriteLine(a);
                """,
                "What does this print?",
                ["(2, 5)", "(2, 9)", "(9, 5)", "2, 5"],
                0,
                "b = a copies the values. Changing b afterwards leaves a as it was, and a whole tuple prints in brackets."),
            new PredictQuestion(
                """
                var loot = ("Iron key", 1, true);
                Console.WriteLine(loot.Item3);
                """,
                "What does this print?",
                ["True", "1", "Iron key", "Nothing: a tuple can only hold two values"],
                0,
                "A tuple can hold more than two values. The third is the bool true, which prints as True."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.16.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Both values",
                Prompt = "This program prints only the potion's name. Change the WriteLine so it uses both of the tuple's values and prints `Healing draught heals 30.`",
                StarterCode = """
                    (string, int) potion = ("Healing draught", 30);
                    Console.WriteLine(potion.Item1);
                    """,
                ExpectedOutput = "Healing draught heals 30.",
                MustContain = ["potion.Item1", "potion.Item2"],
                MustNotContain = ["heals 30"],
                Hint = "Put both inside an interpolated string: $\"{potion.Item1} heals {potion.Item2}.\"",
                Solution = """
                    (string, int) potion = ("Healing draught", 30);
                    Console.WriteLine($"{potion.Item1} heals {potion.Item2}.");
                    """,
            },
            new Exercise
            {
                Id = "1.16.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A foe in a tuple",
                Prompt = """
                    Write a program with a `(string, int)` tuple holding `Grey wolf` and `40`: a foe's name and health. Print the whole tuple, then a sentence made from its values:

                    ```text
                    (Grey wolf, 40)
                    The Grey wolf has 40 health.
                    ```
                    """,
                ExpectedOutput = "(Grey wolf, 40)\nThe Grey wolf has 40 health.",
                MustContain = ["(string, int)", ".Item1", ".Item2"],
                MustNotContain = ["has 40", "The Grey wolf"],
                Hint = "Console.WriteLine(foe); prints the whole tuple. For the sentence, use foe.Item1 and foe.Item2 in an interpolated string.",
                Solution = """
                    (string, int) foe = ("Grey wolf", 40);
                    Console.WriteLine(foe);
                    Console.WriteLine($"The {foe.Item1} has {foe.Item2} health.");
                    """,
            },
            new Exercise
            {
                Id = "1.16.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Share the gold",
                Prompt = """
                    Write a method `(int, int) Share(int gold, int heroes)` that gives back each hero's share of the gold and what's left over, with `/` and `%`. Use it to share 50 gold between 3 heroes, and print:

                    ```text
                    Each share: 16
                    Left over: 2
                    ```
                    """,
                ExpectedOutput = "Each share: 16\nLeft over: 2",
                MustContain = ["(int, int) Share(int ", "return ("],
                MustNotContain = ["share: 16", "over: 2"],
                Hint = "The method's body can be one line: return (gold / heroes, gold % heroes); The caller reads Item1 and Item2.",
                Solution = """
                    (int, int) result = Share(50, 3);
                    Console.WriteLine($"Each share: {result.Item1}");
                    Console.WriteLine($"Left over: {result.Item2}");

                    (int, int) Share(int gold, int heroes)
                    {
                        return (gold / heroes, gold % heroes);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Math.DivRem",
                Prompt = """
                    .NET's `Math.DivRem` does the same job as Share: `Math.DivRem(50, 3)` gives back a tuple of the result of the division and the remainder. Write a program with `int gold = 125;` and `int heroes = 4;`, share them with Math.DivRem, and print:

                    ```text
                    125 gold, 4 heroes: 31 each, 1 left
                    ```
                    """,
                ExpectedOutput = "125 gold, 4 heroes: 31 each, 1 left",
                MustContain = ["Math.DivRem(gold, heroes)"],
                MustNotContain = ["31 each", "1 left"],
                Hint = "(int, int) shares = Math.DivRem(gold, heroes); Then the share is shares.Item1 and the rest is shares.Item2.",
                Solution = """
                    int gold = 125;
                    int heroes = 4;
                    (int, int) shares = Math.DivRem(gold, heroes);
                    Console.WriteLine($"{gold} gold, {heroes} heroes: {shares.Item1} each, {shares.Item2} left");
                    """,
            },
            new Exercise
            {
                Id = "1.16.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: weakest and strongest",
                Prompt = """
                    Without looking back, write a method `(int, int) LowestAndHighest(int[] values)` that gives back the lowest and the highest value in an array, in that order. Use it on the damage rolls `[12, 4, 27, 9, 18]`, and print:

                    ```text
                    Weakest hit: 4
                    Strongest hit: 27
                    ```
                    """,
                ExpectedOutput = "Weakest hit: 4\nStrongest hit: 27",
                MustContain = ["(int, int) LowestAndHighest(int[] ", "return ("],
                MustNotContain = ["hit: 4", "hit: 27"],
                Hint = "Start lowest and highest at values[0]. In a foreach, Math.Min and Math.Max keep them up to date. Then return both in brackets.",
                Solution = """
                    int[] hits = [12, 4, 27, 9, 18];
                    (int, int) range = LowestAndHighest(hits);
                    Console.WriteLine($"Weakest hit: {range.Item1}");
                    Console.WriteLine($"Strongest hit: {range.Item2}");

                    (int, int) LowestAndHighest(int[] values)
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
            new Exercise
            {
                Id = "1.16.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The shop's shelf",
                Prompt = """
                    A tuple type can be the type of an array's elements. Write an array of `(string, int)` tuples, the shop's items and their prices: `("Rope", 3)`, `("Lantern", 12)` and `("Healing draught", 25)`. Print each one with a foreach, then the total:

                    ```text
                    Rope: 3 gold
                    Lantern: 12 gold
                    Healing draught: 25 gold
                    Total: 40 gold
                    ```
                    """,
                ExpectedOutput = "Rope: 3 gold\nLantern: 12 gold\nHealing draught: 25 gold\nTotal: 40 gold",
                MustContain = ["(string, int)[]", "foreach ("],
                MustNotContain = ["Total: 40", "Rope: 3"],
                Hint = "(string, int)[] shelf = [(\"Rope\", 3), ...]; Each element is a tuple, so the loop is foreach ((string, int) item in shelf), with item.Item1 and item.Item2 inside.",
                Solution = """
                    (string, int)[] shelf = [("Rope", 3), ("Lantern", 12), ("Healing draught", 25)];

                    int total = 0;
                    foreach ((string, int) item in shelf)
                    {
                        Console.WriteLine($"{item.Item1}: {item.Item2} gold");
                        total += item.Item2;
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.16.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Back at camp?",
                Prompt = """
                    The scout's position is a tuple of two ints, which this program moves around the map. Add a line at the end that compares the scout's position with the camp's, using `scout == camp`, and prints:

                    ```text
                    The scout is at (2, 3).
                    Back at camp: True
                    ```
                    """,
                StarterCode = """
                    (int, int) camp = (2, 3);
                    (int, int) scout = camp;
                    string[] moves = ["e", "e", "n", "w", "s", "w"];

                    foreach (string move in moves)
                    {
                        if (move == "e")
                        {
                            scout.Item1++;
                        }
                        else if (move == "w")
                        {
                            scout.Item1--;
                        }
                        else if (move == "n")
                        {
                            scout.Item2--;
                        }
                        else
                        {
                            scout.Item2++;
                        }
                    }
                    Console.WriteLine($"The scout is at {scout}.");
                    """,
                ExpectedOutput = "The scout is at (2, 3).\nBack at camp: True",
                MustContain = ["scout == camp"],
                MustNotContain = ["True"],
                Hint = "scout == camp is true or false, so it can go straight inside the braces of an interpolated string.",
                Solution = """
                    (int, int) camp = (2, 3);
                    (int, int) scout = camp;
                    string[] moves = ["e", "e", "n", "w", "s", "w"];

                    foreach (string move in moves)
                    {
                        if (move == "e")
                        {
                            scout.Item1++;
                        }
                        else if (move == "w")
                        {
                            scout.Item1--;
                        }
                        else if (move == "n")
                        {
                            scout.Item2--;
                        }
                        else
                        {
                            scout.Item2++;
                        }
                    }
                    Console.WriteLine($"The scout is at {scout}.");
                    Console.WriteLine($"Back at camp: {scout == camp}");
                    """,
            },
            new Exercise
            {
                Id = "1.16.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Two fights in a row",
                Prompt = """
                    Write a method `(int, int) Fight(int heroHealth, int heroHit, int foeHealth, int foeHit)` that plays out a fight. Each round, the hero hits first, and the foe hits back only if it's still standing. The fight ends when either health reaches 0 or below. The method gives back the number of rounds and the hero's health at the end.

                    Then write `void Report(string foe, (int, int) result)`, which prints `won in`, the rounds and the health left when the hero's health is above 0, and `lost in` and the rounds when it isn't.

                    The hero, with 100 health and a hit of 12, fights a grey wolf (40 health, hits for 7), then a cave bear (110 health, hits for 15) with the health left after the wolf:

                    ```text
                    Grey wolf: won in 4 rounds, 79 health left
                    Cave bear: lost in 6 rounds
                    ```
                    """,
                ExpectedOutput = "Grey wolf: won in 4 rounds, 79 health left\nCave bear: lost in 6 rounds",
                MustContain = ["(int, int) Fight(int ", "Report(string ", "return ("],
                MustNotContain = ["4 rounds", "79 health"],
                Hint = "In Fight, count rounds in a while loop that runs while both healths are above 0. The second fight starts with wolf.Item2, the hero's health after the first.",
                Solution = """
                    (int, int) wolf = Fight(100, 12, 40, 7);
                    Report("Grey wolf", wolf);

                    (int, int) bear = Fight(wolf.Item2, 12, 110, 15);
                    Report("Cave bear", bear);

                    (int, int) Fight(int heroHealth, int heroHit, int foeHealth, int foeHit)
                    {
                        int rounds = 0;
                        while (heroHealth > 0 && foeHealth > 0)
                        {
                            rounds++;
                            foeHealth -= heroHit;
                            if (foeHealth > 0)
                            {
                                heroHealth -= foeHit;
                            }
                        }
                        return (rounds, heroHealth);
                    }

                    void Report(string foe, (int, int) result)
                    {
                        if (result.Item2 > 0)
                        {
                            Console.WriteLine($"{foe}: won in {result.Item1} rounds, {result.Item2} health left");
                        }
                        else
                        {
                            Console.WriteLine($"{foe}: lost in {result.Item1} rounds");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.16.5.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1061**: '(string, int)' does not contain a definition for 'Item0'. Fix it so it prints:

                    ```text
                    Ayla is level 12.
                    ```
                    """,
                BrokenCode = """
                    (string, int) hero = ("Ayla", 12);
                    Console.WriteLine($"{hero.Item0} is level {hero.Item1}.");
                    """,
                ExpectedOutput = "Ayla is level 12.",
                Hint = "A tuple's values aren't counted the way an array's are. What number does the first one have?",
                Solution = """
                    (string, int) hero = ("Ayla", 12);
                    Console.WriteLine($"{hero.Item1} is level {hero.Item2}.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.16.5.d2",
                Prompt = """
                    This should print the range of the rolls from lowest to highest, but it prints `From 14 to 3`. Fix the method so it prints:

                    ```text
                    From 3 to 14
                    ```
                    """,
                BrokenCode = """
                    int[] rolls = [8, 3, 14];
                    (int, int) range = LowestAndHighest(rolls);
                    Console.WriteLine($"From {range.Item1} to {range.Item2}");

                    (int, int) LowestAndHighest(int[] values)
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
                ExpectedOutput = "From 3 to 14",
                Hint = "Both values are ints, so the compiler can't tell them apart. Which order does the method's name promise?",
                Solution = """
                    int[] rolls = [8, 3, 14];
                    (int, int) range = LowestAndHighest(rolls);
                    Console.WriteLine($"From {range.Item1} to {range.Item2}");

                    (int, int) LowestAndHighest(int[] values)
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
                "What is a tuple?",
                null,
                ["A few values grouped together as one, without making a type of your own", "An array that can't change size", "A method that gives back nothing", "A kind of enum"],
                0,
                "A tuple such as (\"Ayla\", 12) carries a few values together as one value."),
            new QuizQuestion(
                "What type is (\"Ayla\", 12)?",
                null,
                ["(string, int)", "(int, string)", "string[]", "string"],
                0,
                "A tuple's type lists the types of its values, in the same order: a string, then an int."),
            new QuizQuestion(
                "How do you read the first value of the tuple in hero?",
                null,
                ["hero.Item1", "hero.Item0", "hero[0]", "hero.First"],
                0,
                "A tuple's values are Item1, Item2 and so on, counting from 1. hero.Item0 is CS1061."),
            new QuizQuestion(
                "a and b are tuples. After b = a;, the program changes b. What happens to a?",
                null,
                ["Nothing: b is a copy", "a changes too", "It doesn't compile", "a becomes empty"],
                0,
                "Assigning a tuple copies its values, like an int. Arrays are different: they're shared, as lesson 1.15.5 showed."),
            new QuizQuestion(
                "Which method header gives back two whole numbers?",
                null,
                ["(int, int) MinMax(int[] values)", "int, int MinMax(int[] values)", "int[2] MinMax(int[] values)", "void MinMax(int[] values, int, int)"],
                0,
                "The return type is a tuple type, (int, int), and the method ends with a return such as return (lowest, highest);."),
        ],
        RecapCards =
        [
            new RecapCard("1.16.5.c1", "What is a tuple?", "A few values grouped as one, without a type of your own, such as (\"Ayla\", 12), whose type is (string, int)."),
            new RecapCard("1.16.5.c2", "How do you read a tuple's values?", "With Item1, Item2 and so on, counting from 1."),
            new RecapCard("1.16.5.c3", "How does a method give back two values with a tuple?", "Its return type is a tuple type, such as (int, int), and it returns both in brackets: return (lowest, highest);"),
            new RecapCard("1.16.5.c4", "What happens when you assign one tuple to another?", "The values are copied, like an int's, so changing one tuple leaves the other alone."),
        ],
    };

    private static LessonContent NamedElementsAndDeconstruction() => new()
    {
        LessonId = "1.16.6",
        Concept = """
            `range.Item1` and `range.Item2` work, but they don't say what they hold. Was Item1 the weakest hit or the strongest? This lesson gives you two ways to make tuples read clearly: names for their values, and unpacking them into variables of their own.

            **Names.** Write a name after each type in a tuple type, and use the names instead of Item1 and Item2:

            ```
            (string Name, int Level) hero = ("Ayla", 12);
            Console.WriteLine($"{hero.Name} is level {hero.Level}.");
            ```

            ```text
            Ayla is level 12.
            ```

            Think of labels stuck on the things in a parcel. The labels tell you which is which, but the things inside are the same as before.

            Names can come from three places:

            1. The type: `(string Name, int Level)`, in a variable, a parameter, a return type or an array.
            2. The value: `var potion = (Name: "Healing draught", Heals: 30);` names each value as it's made.
            3. Variables: `var hero = (name, level);` borrows the names of the variables it's made from, so you get `hero.name` and `hero.level`.

            Names are most useful on a method's return type, because then every caller can read them:

            ```
            (int Lowest, int Highest) LowAndHigh(int[] values)
            ```

            `LowAndHigh(rolls).Highest` says exactly what it is. .NET does this too: Math.DivRem's tuple has the names Quotient and Remainder. Start each name with a capital letter, as .NET does.

            Names are only labels. Printing a tuple shows only its values, `(Ayla, 12)`, and Item1 and Item2 still work.

            **Unpacking.** Often you want each value in a variable of its own. **Deconstruction** unpacks a tuple's values into separate variables, in one statement:

            ```
            var (lowest, highest) = LowAndHigh(rolls);
            Console.WriteLine($"From {lowest} to {highest}");
            ```

            Think of unloading a cart at the market: everything comes off in one go, and each sack goes to its own stall.

            **Three ways to write it:**

            - New variables, with var: `var (name, level) = hero;`
            - New variables, with their types: `(string name, int level) = hero;`
            - Variables you already have, with no types: `(name, level) = hero;`

            **Matched by position.** The first variable gets the first value, the second gets the second, whatever anything is called. Names on the tuple make no difference here.

            **Skipping a value.** Write `_`, the discard from lesson 1.12.2, for any value you don't need: `var (_, highest) = LowAndHigh(rolls);`.

            **Swapping.** Two values swap in one line, with no spare variable:

            ```
            (first, last) = (last, first);
            ```

            The right side is worked out completely, both values, before anything is stored, so nothing is lost.

            **In a foreach.** Each tuple in an array can be unpacked as the loop takes it: `foreach (var (name, health) in foes)`.

            **Common mistakes:**

            - A different number of variables and values: `var (name, health) = foe;` for a tuple of three is **CS8132**, Cannot deconstruct a tuple of '3' elements into '2' variables. Count them, and use `_` for any you skip.
            - Writing `var` again for variables that exist: **CS0128**, A local variable or function named 'name' is already defined in this scope. Leave out `var` to reuse them.
            - A misspelt name, such as `hero.Levle`: **CS1061**, '(string Name, int Level)' does not contain a definition for 'Levle'.
            """,
        UnderTheHood = """
            **Names are for the compiler.** When it compiles `hero.Level`, the compiler looks up which position Level is, and writes `hero.Item2`. The running program has no names at all, just Item1 and Item2. That's why printing shows no names.

            **One type, many labels.** Because names aren't stored, `(string Name, int Level)` and `(string Title, int Rank)` are the same type, and one can be put in a variable of the other: the values are copied in order. Lesson 1.16.7 shows when that's a trap.

            **No magic in unpacking.** `var (name, level) = hero;` becomes two plain statements: name gets hero.Item1, then level gets hero.Item2.

            **Why swapping is safe.** For `(a, b) = (b, a)`, the compiler first keeps both values on the right in hidden variables of its own, then stores them in order. It's the same three steps as a swap with a spare variable, written for you.

            **Nesting.** A tuple can hold another tuple, and one deconstruction unpacks both: `var (name, (x, y)) = ("Ayla", (3, 4));`.

            **Mixing.** Since C# 10, one deconstruction can make some new variables and reuse others: `(var name, level) = hero;` makes name and reuses level.

            **Other types too.** Deconstruction isn't only for tuples. Lesson 2.12.5 shows how classes you write can be unpacked the same way.
            """,
        Examples =
        [
            new WorkedExample(
                "Names instead of numbers",
                """
                (string Name, int Level) hero = ("Ayla", 12);
                Console.WriteLine($"{hero.Name} is level {hero.Level}.");

                hero.Level++;
                Console.WriteLine($"{hero.Name} reaches level {hero.Level}!");
                Console.WriteLine(hero);
                """,
                """
                This prints:

                ```text
                Ayla is level 12.
                Ayla reaches level 13!
                (Ayla, 13)
                ```

                The type `(string Name, int Level)` names both values, so the code reads `hero.Name` and `hero.Level`, never Item1 and Item2. A named value can change, just as Item2 could.

                The last line prints the whole tuple, and shows that the names aren't part of what's printed.

                **Try this:** print `hero.Item1`. It still works, and gives Ayla.
                """),
            new WorkedExample(
                "A method that says what it gives back",
                """
                int[] rolls = [7, 19, 3, 12, 15];

                var range = LowAndHigh(rolls);
                Console.WriteLine($"From {range.Lowest} to {range.Highest}");

                var (lowest, highest) = LowAndHigh(rolls);
                Console.WriteLine($"Spread: {highest - lowest}");

                (int Lowest, int Highest) LowAndHigh(int[] values)
                {
                    int low = values[0];
                    int high = values[0];
                    foreach (int value in values)
                    {
                        low = Math.Min(low, value);
                        high = Math.Max(high, value);
                    }
                    return (low, high);
                }
                """,
                """
                This prints:

                ```text
                From 3 to 19
                Spread: 16
                ```

                The return type names the values, so the caller can read `range.Lowest` and `range.Highest`. `var` gives range the same tuple type, names and all.

                The second call is deconstructed straight away: lowest gets the first value and highest the second, each in a variable of its own.

                **Try this:** write `var (_, top) = LowAndHigh(rolls);` and print top. The discard skips the lowest.
                """),
            new WorkedExample(
                "Swapping and skipping",
                """
                string[] party = ["Wren", "Bram", "Ayla"];
                (party[0], party[2]) = (party[2], party[0]);
                Console.WriteLine(string.Join(", ", party));

                (string, int, int) foe = ("Cave bear", 110, 15);
                var (name, _, hit) = foe;
                Console.WriteLine($"The {name} hits for {hit}.");
                """,
                """
                This prints:

                ```text
                Ayla, Bram, Wren
                The Cave bear hits for 15.
                ```

                The second line swaps the first and last members of the party. The right side makes a tuple of Ayla and Wren before anything changes, then the left side stores them, the other way round.

                The foe has three values, so the deconstruction needs three places. The `_` in the middle skips the health, which isn't needed.

                **Try this:** remove the `_, ` and read the error: CS8132, because three values won't go into two variables.
                """),
            new WorkedExample(
                "Unpacking in a foreach",
                """
                (string Name, int Health)[] foes = [("Bandit", 65), ("Grey wolf", 40), ("Cave bear", 110)];

                int total = 0;
                foreach (var (name, health) in foes)
                {
                    Console.WriteLine($"{name}: {health}");
                    total += health;
                }
                Console.WriteLine($"Total health: {total}");
                """,
                """
                This prints:

                ```text
                Bandit: 65
                Grey wolf: 40
                Cave bear: 110
                Total health: 215
                ```

                The array holds three tuples, each with a name and health. `foreach (var (name, health) in foes)` unpacks each tuple as the loop takes it, so the body uses two plain variables.

                **Try this:** change the loop to `foreach (var foe in foes)`, and use `foe.Name` and `foe.Health` instead. Both ways work; pick whichever reads better.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                (string Name, int Gold) merchant = ("Tam", 80);
                Console.WriteLine(merchant);
                """,
                "What does this print?",
                ["(Tam, 80)", "(Name: Tam, Gold: 80)", "Tam", "(Name, Gold)"],
                0,
                "Names are only labels for the code. Printing a tuple shows just its values."),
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
                "The right side, (2, 1), is worked out completely before anything is stored, so the values swap."),
            new PredictQuestion(
                """
                var (x, y) = (4, 9);
                var (_, z) = (x + y, x * y);
                Console.WriteLine(z);
                """,
                "What does this print?",
                ["36", "13", "9", "4"],
                0,
                "x is 4 and y is 9. The second tuple is (13, 36); the _ skips 13, so z is 36."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.16.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Give them names",
                Prompt = "Name the tuple's values `Name` and `Heals` in its type, and use the names instead of Item1 and Item2. It should still print `Healing draught heals 30.`",
                StarterCode = """
                    (string, int) potion = ("Healing draught", 30);
                    Console.WriteLine($"{potion.Item1} heals {potion.Item2}.");
                    """,
                ExpectedOutput = "Healing draught heals 30.",
                MustContain = ["(string Name, int Heals)", "potion.Name", "potion.Heals"],
                MustNotContain = ["Item1", "Item2"],
                Hint = "Each name goes straight after its type: (string Name, int Heals).",
                Solution = """
                    (string Name, int Heals) potion = ("Healing draught", 30);
                    Console.WriteLine($"{potion.Name} heals {potion.Heals}.");
                    """,
            },
            new Exercise
            {
                Id = "1.16.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A quest with names",
                Prompt = """
                    Write a tuple whose type is `(string Title, int Gold, int Xp)`, holding `Wolves at the mill`, `15` and `120`. Print it with its names:

                    ```text
                    Quest: Wolves at the mill
                    Reward: 15 gold, 120 XP
                    ```
                    """,
                ExpectedOutput = "Quest: Wolves at the mill\nReward: 15 gold, 120 XP",
                MustContain = ["(string Title, int Gold, int Xp)", ".Title", ".Gold", ".Xp"],
                MustNotContain = ["15 gold", "120 XP"],
                Hint = "(string Title, int Gold, int Xp) quest = (\"Wolves at the mill\", 15, 120); Then quest.Title, quest.Gold and quest.Xp.",
                Solution = """
                    (string Title, int Gold, int Xp) quest = ("Wolves at the mill", 15, 120);
                    Console.WriteLine($"Quest: {quest.Title}");
                    Console.WriteLine($"Reward: {quest.Gold} gold, {quest.Xp} XP");
                    """,
            },
            new Exercise
            {
                Id = "1.16.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Unpack the hero",
                Prompt = """
                    Write a program that starts with `var hero = ("Bram", 95, 40);`: a name, health and mana. Deconstruct it into three variables in one statement, and print them:

                    ```text
                    Bram: 95 health, 40 mana
                    ```
                    """,
                ExpectedOutput = "Bram: 95 health, 40 mana",
                MustContain = ["var (", ") = hero;"],
                MustNotContain = ["Item1", "95 health"],
                Hint = "var (name, health, mana) = hero; makes all three variables at once.",
                Solution = """
                    var hero = ("Bram", 95, 40);
                    var (name, health, mana) = hero;
                    Console.WriteLine($"{name}: {health} health, {mana} mana");
                    """,
            },
            new Exercise
            {
                Id = "1.16.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Change the lead",
                Prompt = """
                    The party marches in the order `string[] order = ["Ayla", "Bram", "Wren"];`. Wren takes the lead: swap the first and last with one deconstruction, with no spare variable, and print the new order with string.Join:

                    ```text
                    Wren, Bram, Ayla
                    ```
                    """,
                ExpectedOutput = "Wren, Bram, Ayla",
                MustContain = [") = (", "string.Join("],
                MustNotContain = ["\"Wren\", \"Bram\""],
                Hint = "(order[0], order[2]) = (order[2], order[0]);",
                Solution = """
                    string[] order = ["Ayla", "Bram", "Wren"];
                    (order[0], order[2]) = (order[2], order[0]);
                    Console.WriteLine(string.Join(", ", order));
                    """,
            },
            new Exercise
            {
                Id = "1.16.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: critical hits",
                Prompt = """
                    Without looking back, write a method `(int Damage, bool Critical) Strike(int roll)`. A roll of 18 or more is a critical hit, which does double the roll in damage; any other roll does the roll in damage. For the rolls `[7, 18, 12, 20]`, deconstruct each result in a foreach, and print:

                    ```text
                    Roll 7: 7 damage
                    Roll 18: 36 damage, critical!
                    Roll 12: 12 damage
                    Roll 20: 40 damage, critical!
                    ```
                    """,
                ExpectedOutput = "Roll 7: 7 damage\nRoll 18: 36 damage, critical!\nRoll 12: 12 damage\nRoll 20: 40 damage, critical!",
                MustContain = ["(int Damage, bool Critical) Strike(int ", "var ("],
                MustNotContain = ["36", "40 damage"],
                Hint = "In the loop: var (damage, critical) = Strike(roll); Then add \", critical!\" to the line only when critical is true, with ?:.",
                Solution = """
                    int[] rolls = [7, 18, 12, 20];

                    foreach (int roll in rolls)
                    {
                        var (damage, critical) = Strike(roll);
                        string note = critical ? ", critical!" : "";
                        Console.WriteLine($"Roll {roll}: {damage} damage{note}");
                    }

                    (int Damage, bool Critical) Strike(int roll)
                    {
                        bool critical = roll >= 18;
                        int damage = critical ? roll * 2 : roll;
                        return (damage, critical);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The bounty board",
                Prompt = """
                    Write this array of bounties:

                    ```
                    (string Foe, int Bounty)[] bounties = [("Bandit", 12), ("Grey wolf", 5), ("Cave bear", 30)];
                    ```

                    Print each one with a foreach that deconstructs it, keep track of the best bounty as you go, and print it at the end:

                    ```text
                    Bandit: 12 gold
                    Grey wolf: 5 gold
                    Cave bear: 30 gold
                    Best bounty: Cave bear for 30 gold
                    ```
                    """,
                ExpectedOutput = "Bandit: 12 gold\nGrey wolf: 5 gold\nCave bear: 30 gold\nBest bounty: Cave bear for 30 gold",
                MustContain = ["foreach (var ("],
                MustNotContain = ["Best bounty: Cave", "Bandit: 12"],
                Hint = "Start with var best = bounties[0]; In the loop, when bounty > best.Bounty, store the new best: best = (foe, bounty);",
                Solution = """
                    (string Foe, int Bounty)[] bounties = [("Bandit", 12), ("Grey wolf", 5), ("Cave bear", 30)];

                    var best = bounties[0];
                    foreach (var (foe, bounty) in bounties)
                    {
                        Console.WriteLine($"{foe}: {bounty} gold");
                        if (bounty > best.Bounty)
                        {
                            best = (foe, bounty);
                        }
                    }
                    Console.WriteLine($"Best bounty: {best.Foe} for {best.Bounty} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.16.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step by step",
                Prompt = """
                    The hero walks the map one step at a time. For each move, work out the step with a switch expression that gives a tuple: `n` gives `(0, -1)`, `s` gives `(0, 1)`, `e` gives `(1, 0)`, `w` gives `(-1, 0)`, and anything else `(0, 0)`. Deconstruct it into `dx` and `dy`, and add them to the hero's X and Y. It should print:

                    ```text
                    The hero ends at (3, -1).
                    ```
                    """,
                StarterCode = """
                    (int X, int Y) hero = (0, 0);
                    string[] moves = ["n", "n", "e", "s", "e", "e"];

                    foreach (string move in moves)
                    {
                        // Work out the step, and move the hero.
                    }
                    Console.WriteLine($"The hero ends at {hero}.");
                    """,
                ExpectedOutput = "The hero ends at (3, -1).",
                MustContain = ["var (dx, dy)", " switch"],
                MustNotContain = ["(3, -1)"],
                Hint = "var (dx, dy) = move switch { \"n\" => (0, -1), ... }; Then hero.X += dx; and hero.Y += dy;",
                Solution = """
                    (int X, int Y) hero = (0, 0);
                    string[] moves = ["n", "n", "e", "s", "e", "e"];

                    foreach (string move in moves)
                    {
                        var (dx, dy) = move switch
                        {
                            "n" => (0, -1),
                            "s" => (0, 1),
                            "e" => (1, 0),
                            "w" => (-1, 0),
                            _ => (0, 0),
                        };
                        hero.X += dx;
                        hero.Y += dy;
                    }
                    Console.WriteLine($"The hero ends at {hero}.");
                    """,
            },
            new Exercise
            {
                Id = "1.16.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Round by round",
                Prompt = """
                    Write a method `(int Hero, int Foe) Round(int heroHealth, int foeHealth)` for one round of a fight with a bandit: the hero hits for 14, and if the bandit is still standing, it hits back for 9. It gives back both healths.

                    Start with `int hero = 60;` and `int foe = 65;`. Call Round in a loop until one of them falls, putting the results back into hero and foe with one deconstruction each round, and print each round. At the end, say who fell:

                    ```text
                    Round 1: hero 51, bandit 51
                    Round 2: hero 42, bandit 37
                    Round 3: hero 33, bandit 23
                    Round 4: hero 24, bandit 9
                    Round 5: hero 24, bandit -5
                    The bandit falls.
                    ```

                    If the hero's health ran out first, the last line would be `The hero falls.`
                    """,
                ExpectedOutput = "Round 1: hero 51, bandit 51\nRound 2: hero 42, bandit 37\nRound 3: hero 33, bandit 23\nRound 4: hero 24, bandit 9\nRound 5: hero 24, bandit -5\nThe bandit falls.",
                MustContain = ["(int Hero, int Foe) Round(int ", "(hero, foe) = Round("],
                MustNotContain = ["bandit 51", "hero 51"],
                Hint = "Loop while (hero > 0 && foe > 0), counting rounds. Inside, (hero, foe) = Round(hero, foe); stores both results in the variables you already have.",
                Solution = """
                    int hero = 60;
                    int foe = 65;
                    int round = 0;

                    while (hero > 0 && foe > 0)
                    {
                        round++;
                        (hero, foe) = Round(hero, foe);
                        Console.WriteLine($"Round {round}: hero {hero}, bandit {foe}");
                    }

                    string ending = foe <= 0 ? "The bandit falls." : "The hero falls.";
                    Console.WriteLine(ending);

                    (int Hero, int Foe) Round(int heroHealth, int foeHealth)
                    {
                        foeHealth -= 14;
                        if (foeHealth > 0)
                        {
                            heroHealth -= 9;
                        }
                        return (heroHealth, foeHealth);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.16.6.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS8132**: Cannot deconstruct a tuple of '3' elements into '2' variables. The health is all it needs, besides the name. Fix it so it prints:

                    ```text
                    Cave bear has 110 health.
                    ```
                    """,
                BrokenCode = """
                    var foe = ("Cave bear", 110, 15);
                    var (name, health) = foe;
                    Console.WriteLine($"{name} has {health} health.");
                    """,
                ExpectedOutput = "Cave bear has 110 health.",
                Hint = "Every value needs a place to go, even one you don't want. What can stand in for a value you skip?",
                Solution = """
                    var foe = ("Cave bear", 110, 15);
                    var (name, health, _) = foe;
                    Console.WriteLine($"{name} has {health} health.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.16.6.d2",
                Prompt = """
                    The reward is 25 gold and 300 XP, but this prints `Gold: 300, XP: 25`. Fix it so it prints:

                    ```text
                    Gold: 25, XP: 300
                    ```
                    """,
                BrokenCode = """
                    (int Gold, int Xp) reward = (25, 300);
                    var (xp, gold) = reward;
                    Console.WriteLine($"Gold: {gold}, XP: {xp}");
                    """,
                ExpectedOutput = "Gold: 25, XP: 300",
                Hint = "Deconstruction matches by position, not by name. Which value comes first in the tuple?",
                Solution = """
                    (int Gold, int Xp) reward = (25, 300);
                    var (gold, xp) = reward;
                    Console.WriteLine($"Gold: {gold}, XP: {xp}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is deconstruction?",
                null,
                ["Unpacking a tuple's values into separate variables in one statement", "Deleting a tuple", "Giving a tuple's values names", "Turning a tuple into an array"],
                0,
                "var (name, level) = hero; makes two variables and fills them from the tuple, in one go."),
            new QuizQuestion(
                "After (string Name, int Level) hero = (\"Ayla\", 12);, what is hero.Level?",
                null,
                ["12", "Ayla", "Level", "Nothing: tuples can't have names"],
                0,
                "Level names the second value, so hero.Level is 12, the same as hero.Item2."),
            new QuizQuestion(
                "How are values matched in var (a, b) = pair;?",
                null,
                ["By position: a gets the first value and b the second", "By name: a gets the value called a", "In alphabetical order", "By type: ints first"],
                0,
                "Deconstruction always goes by position. The tuple's names make no difference."),
            new QuizQuestion(
                "What does the _ do in var (name, _, hit) = foe;?",
                null,
                ["Skips the second value, which isn't needed", "Makes a variable called _", "Copies all three values into name", "Swaps name and hit"],
                0,
                "_ is the discard: it stands in for a value you don't want, so no variable is made for it."),
            new QuizQuestion(
                "a and b are int variables that already exist. Which line swaps them?",
                null,
                ["(a, b) = (b, a);", "a = b; b = a;", "(a, b) = (a, b);", "var (a, b) = (b, a);"],
                0,
                "The right side is worked out before anything is stored. a = b; b = a; loses a's value, and var (a, b) tries to make new variables with names already in use, CS0128."),
        ],
        RecapCards =
        [
            new RecapCard("1.16.6.c1", "How do you give a tuple's values names?", "In its type, such as (string Name, int Level), or in the value, such as (Name: \"Ayla\", Level: 12)."),
            new RecapCard("1.16.6.c2", "What is deconstruction?", "Unpacking a tuple's values into separate variables in one statement, such as var (name, level) = hero;."),
            new RecapCard("1.16.6.c3", "How are values matched in a deconstruction?", "By position: the first variable gets the first value, whatever anything is called."),
            new RecapCard("1.16.6.c4", "How do you swap two variables with a tuple?", "(a, b) = (b, a); The right side is worked out completely before anything is stored."),
        ],
    };

    private static LessonContent TuplesVersusYourOwnTypes() => new()
    {
        LessonId = "1.16.7",
        Concept = """
            You now have two ways to describe a group of things: a tuple, made on the spot, and a type with a name of its own, declared once. So far the only types you've made are enums; classes arrive in unit 2.1, and records, which are made for grouping values, in unit 2.12. This lesson is about choosing between them, and about using tuples well until then.

            Think of a sticky note and a printed form. A sticky note is perfect for "rope, lantern, three torches": quick to write, and thrown away tomorrow. Nobody keeps a guild's accounts on sticky notes, though. A form has a title and labelled boxes, and everyone fills it in the same way. Tuples are sticky notes; types of your own are forms.

            **A tuple fits when:**

            - A method gives back two or three values, such as `(int Lowest, int Highest)`.
            - Values travel together for a moment inside one method: a swap, or a pair in a loop.
            - The group is obvious from its shape, such as `(int X, int Y)` on a map.

            **One row, not parallel arrays.** Before tuples, a list of foes often meant **parallel arrays**: an array of names and an array of healths, kept in step by index, so that `names[1]` and `healths[1]` describe the same foe. Nothing keeps them in step, though. Sort one, swap two names, or add a foe to one array and forget the other, and every name points at the wrong health. An array of tuples keeps each row together:

            ```
            (string Name, int Health)[] foes = [("Bandit", 65), ("Grey wolf", 40)];
            foes[1].Health -= 15;
            ```

            `foes[1]` is the element itself, so `foes[1].Health -= 15;` changes that row in the array. A foreach is different: it hands you a copy of each element, and won't let you change it. Use a for loop to change rows.

            **An enum inside, not a string.** A tuple holding `"poison"` or `"burn"` as a string has the problems lesson 1.16.1 solved. Put an enum in it instead: `(Ailment Effect, int Turns)`. Tuples and enums work well together.

            **A type of your own fits better when:**

            - The same group turns up in many places. Writing `(string Name, int Health, int Hit)` in the headers of ten methods means ten places to change when foes gain armour. A type is declared once.
            - There are more than about three values. By the fourth, it's easy to lose track of which is which.
            - The values have rules or actions. Health should never go above its maximum, and taking damage is something a foe does. A tuple can't stop anyone breaking a rule; the classes of unit 2.1 can.
            - What the values mean matters more than their types. To C#, `(int Health, int Mana)` and `(int Mana, int Health)` are the same type, because names aren't part of it. So one can be stored in the other, and the values swap meanings without a word:

            ```
            (int Mana, int Health) fromSave = (30, 90);
            (int Health, int Mana) hero = fromSave;
            Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");
            ```

            ```text
            Health 30, mana 90
            ```

            Two types with names of their own could never be mixed up like that.

            **Until then.** Tuples and enums are your tools. Keep each tuple small, and close to where it's made.

            **Common mistakes:**

            - Tuples of four, five or six values, passed from method to method.
            - Storing a tuple in one whose names are in a different order, so the values change meaning.
            - Parallel arrays that drift out of step.
            - Changing a tuple in a foreach: `foe.Health -= 15;` inside `foreach (var foe in foes)` is **CS1654**, Cannot modify members of 'foe' because it is a 'foreach iteration variable'.
            """,
        UnderTheHood = """
            **Same shape, same type.** C# decides whether two tuple types are the same from their values' types, in order. Every `(int, int)` is the same type, whatever its names say. Types you declare work the other way: two enums are different types even if their values have the same names, and you can't store one in the other without a cast.

            **Copies everywhere.** A tuple is copied whenever it's stored or passed to a method, every value of it. For two or three values, that's nothing. A dozen values copied into every call starts to add up, which is one more reason big groups become types. Unit 2.11 explains how types choose between being copied and being shared.

            **Why a foreach won't let you change it.** The loop variable is a copy of each element. If C# let you change the copy, the change would vanish with it at the end of the trip round the loop, and the array would never see it. So it refuses, with CS1654, and saves you a confusing bug.

            **Changing your mind later.** Turning a tuple into a type of your own is easy while the tuple lives inside one method. Once it's in the headers of many methods, every one of them has to change. That's why tuples suit small helpers better than the parts of a program that everything else uses.

            **What .NET does.** The .NET libraries rarely give back tuples, mostly for small, obvious pairs, such as Math.DivRem's result and remainder. Almost everything else is a type with a name, because a library is read by thousands of people who weren't there when it was written.
            """,
        Words =
        [
            new GlossaryWord("parallel arrays", "Two or more arrays kept in step, where the same index in each describes the same thing, such as names[1] and healths[1]."),
        ],
        Examples =
        [
            new WorkedExample(
                "Parallel arrays drift; rows don't",
                """
                string[] names = ["Bandit", "Grey wolf", "Cave bear"];
                int[] healths = [65, 40, 110];
                (names[0], names[2]) = (names[2], names[0]);
                Console.WriteLine($"{names[0]} has {healths[0]} health");

                (string Name, int Health)[] foes = [("Bandit", 65), ("Grey wolf", 40), ("Cave bear", 110)];
                (foes[0], foes[2]) = (foes[2], foes[0]);
                Console.WriteLine($"{foes[0].Name} has {foes[0].Health} health");
                """,
                """
                This prints:

                ```text
                Cave bear has 65 health
                Cave bear has 110 health
                ```

                The first half keeps the foes in parallel arrays and swaps the first and last names, but nobody swaps the healths. Now the cave bear has the bandit's 65 health, and nothing warns you.

                The second half keeps each foe as one row, a tuple. Swapping two rows moves each name and its health together, so the cave bear keeps its 110.

                **Try this:** add a swap of `healths[0]` and `healths[2]` to the first half. It's fixed, but only because you remembered, and every change from now on has to remember too.
                """),
            new WorkedExample(
                "Changing a row",
                """
                (string Name, int Health)[] foes = [("Bandit", 65), ("Grey wolf", 40), ("Cave bear", 110)];

                for (int i = 0; i < foes.Length; i++)
                {
                    foes[i].Health -= 45;
                }

                foreach (var (name, health) in foes)
                {
                    string state = health > 0 ? $"{health} health" : "defeated";
                    Console.WriteLine($"{name}: {state}");
                }
                """,
                """
                A fireball hits every foe for 45. This prints:

                ```text
                Bandit: 20 health
                Grey wolf: defeated
                Cave bear: 65 health
                ```

                The for loop changes each row in the array through its index: `foes[i].Health -= 45;` changes the Health of the tuple stored at `foes[i]`.

                The foreach only reads, so it can unpack each row into two variables.

                **Try this:** change the for loop to `foreach (var foe in foes) { foe.Health -= 45; }` and read the error, CS1654.
                """),
            new WorkedExample(
                "Same shape, different meaning",
                """
                (int Mana, int Health) fromSave = (30, 90);
                (int Health, int Mana) hero = fromSave;
                Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");

                hero = (fromSave.Health, fromSave.Mana);
                Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");
                """,
                """
                This prints:

                ```text
                Health 30, mana 90
                Health 90, mana 30
                ```

                Both tuples are two ints, so C# sees one type, and `hero = fromSave` copies by position: the 30 that was mana becomes health. No error, no warning.

                The fix on line 5 builds a new tuple, choosing each value by name, in the order hero's type expects.

                **Try this:** imagine this tuple in twenty methods' headers, and a teammate who writes them in the other order. That's when it's time for a type of its own.
                """),
            new WorkedExample(
                "An enum inside a tuple",
                """
                (Ailment Effect, int Turns)[] effects = [(Ailment.Poison, 3), (Ailment.Burn, 2)];

                int total = 0;
                foreach (var (effect, turns) in effects)
                {
                    int damage = turns * DamagePerTurn(effect);
                    Console.WriteLine($"{effect}: {turns} turns, {damage} damage");
                    total += damage;
                }
                Console.WriteLine($"Total: {total} damage");

                int DamagePerTurn(Ailment ailment) => ailment switch
                {
                    Ailment.Poison => 3,
                    Ailment.Burn => 5,
                    Ailment.Chill => 0,
                    _ => 0,
                };

                enum Ailment
                {
                    Poison,
                    Burn,
                    Chill,
                }
                """,
                """
                This prints:

                ```text
                Poison: 3 turns, 9 damage
                Burn: 2 turns, 10 damage
                Total: 19 damage
                ```

                Each row pairs an Ailment, a choice from a fixed list, with a number of turns. The enum means a row can't say `"posion"`, and the switch expression has an arm for every ailment.

                **Try this:** add `(Ailment.Chill, 4)` to the array. It lasts four turns but does no damage, so the total stays 19.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                (int Gold, int Gems) purse = (5, 40);
                (int Gems, int Gold) chest = purse;
                Console.WriteLine(chest.Gold);
                """,
                "What does this print?",
                ["40", "5", "Nothing: it doesn't compile, because the names don't match", "45"],
                0,
                "Both are two ints, so they're the same type, and the values are copied by position. chest's second value, which it calls Gold, is 40."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Bram"];
                int[] levels = [12, 9];
                Array.Reverse(names);
                Console.WriteLine($"{names[0]} is level {levels[0]}");
                """,
                "What does this print?",
                ["Bram is level 12", "Bram is level 9", "Ayla is level 12", "Ayla is level 9"],
                0,
                "Only names was reversed. The parallel arrays are now out of step, so Bram is paired with Ayla's level."),
            new PredictQuestion(
                """
                (string Name, int Health)[] party = [("Ayla", 90), ("Bram", 70)];
                party[1].Health += 20;
                Console.WriteLine(party[1]);
                """,
                "What does this print?",
                ["(Bram, 90)", "(Bram, 70)", "Nothing: tuples in an array can't be changed", "(Bram, 20)"],
                0,
                "party[1] is the element itself, so += 20 changes the Health stored in the array: 70 becomes 90."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.16.7.e1",
                Tier = ExerciseTier.Core,
                Title = "One array of rows",
                Prompt = """
                    This shop keeps its names and prices in parallel arrays. Change it to one array of `(string Name, int Price)` tuples, and print it with a foreach. It should still print:

                    ```text
                    Rope: 3 gold
                    Lantern: 12 gold
                    Map: 5 gold
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Rope", "Lantern", "Map"];
                    int[] prices = [3, 12, 5];

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]}: {prices[i]} gold");
                    }
                    """,
                ExpectedOutput = "Rope: 3 gold\nLantern: 12 gold\nMap: 5 gold",
                MustContain = ["(string Name, int Price)[]", "foreach ("],
                MustNotContain = ["int[] prices", "string[] names"],
                Hint = "(string Name, int Price)[] stock = [(\"Rope\", 3), ...]; Then foreach (var (name, price) in stock) prints each row.",
                Solution = """
                    (string Name, int Price)[] stock = [("Rope", 3), ("Lantern", 12), ("Map", 5)];

                    foreach (var (name, price) in stock)
                    {
                        Console.WriteLine($"{name}: {price} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The healing spring",
                Prompt = """
                    Write an array of `(string Name, int Health)` tuples for the party: Ayla 90, Bram 70 and Wren 60. A healing spring gives everyone 15 health: change each row with a for loop and `party[i].Health += 15;`, then print the party with a foreach:

                    ```text
                    Ayla: 105
                    Bram: 85
                    Wren: 75
                    ```
                    """,
                ExpectedOutput = "Ayla: 105\nBram: 85\nWren: 75",
                MustContain = ["(string Name, int Health)[]", "Health += 15", "for ("],
                MustNotContain = ["105", "Ayla: "],
                Hint = "A foreach can't change the rows, so the healing needs for (int i = 0; i < party.Length; i++). The printing can use a foreach.",
                Solution = """
                    (string Name, int Health)[] party = [("Ayla", 90), ("Bram", 70), ("Wren", 60)];

                    for (int i = 0; i < party.Length; i++)
                    {
                        party[i].Health += 15;
                    }

                    foreach (var (name, health) in party)
                    {
                        Console.WriteLine($"{name}: {health}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.7.e3",
                Tier = ExerciseTier.Core,
                Title = "What's in the chest",
                Prompt = """
                    Write an enum called `Rarity` holding `Common`, `Rare` and `Epic`, and an array of `(string Name, Rarity Rarity)` tuples for a chest: an Iron sword that's Common, a Moonstone ring that's Epic, and a Silver bow that's Rare. Print each item with its rarity, and put a star after the ones that are rare or better:

                    ```text
                    Iron sword (Common)
                    Moonstone ring (Epic) *
                    Silver bow (Rare) *
                    ```
                    """,
                ExpectedOutput = "Iron sword (Common)\nMoonstone ring (Epic) *\nSilver bow (Rare) *",
                MustContain = ["enum Rarity", "Rarity Rarity)[]", ">= Rarity.Rare"],
                MustNotContain = ["(Epic)", "(Common)"],
                Hint = "In the foreach, string star = rarity >= Rarity.Rare ? \" *\" : \"\"; then print the name, the rarity in brackets, and the star.",
                Solution = """
                    (string Name, Rarity Rarity)[] chest =
                    [
                        ("Iron sword", Rarity.Common),
                        ("Moonstone ring", Rarity.Epic),
                        ("Silver bow", Rarity.Rare),
                    ];

                    foreach (var (name, rarity) in chest)
                    {
                        string star = rarity >= Rarity.Rare ? " *" : "";
                        Console.WriteLine($"{name} ({rarity}){star}");
                    }

                    enum Rarity
                    {
                        Common,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Two bools, one enum",
                Prompt = """
                    This gem's rarity is kept in two bools. They can say four things, but a gem has only three rarities, and nothing stops both being true. Replace them with an enum called `Rarity`, holding `Common`, `Rare` and `Epic`, and pick the colour with a switch expression: grey, blue and purple, and white for `_`. It should still print:

                    ```text
                    The gem glows purple.
                    ```
                    """,
                StarterCode = """
                    bool isRare = false;
                    bool isEpic = true;
                    string colour = isEpic ? "purple" : isRare ? "blue" : "grey";
                    Console.WriteLine($"The gem glows {colour}.");
                    """,
                ExpectedOutput = "The gem glows purple.",
                MustContain = ["enum Rarity", " switch"],
                MustNotContain = ["bool "],
                Hint = "Rarity gem = Rarity.Epic; then string colour = gem switch { Rarity.Common => \"grey\", ... };",
                Solution = """
                    Rarity gem = Rarity.Epic;
                    string colour = gem switch
                    {
                        Rarity.Common => "grey",
                        Rarity.Rare => "blue",
                        Rarity.Epic => "purple",
                        _ => "white",
                    };
                    Console.WriteLine($"The gem glows {colour}.");

                    enum Rarity
                    {
                        Common,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the hardest hitter",
                Prompt = """
                    Without looking back, write an array of `(string Name, int Hit)` tuples for three foes: Bandit 9, Grey wolf 7 and Cave bear 15. Write a method `(string Name, int Hit) Strongest((string Name, int Hit)[] all)` that gives back the foe that hits hardest, and print:

                    ```text
                    Watch out for the Cave bear: it hits for 15.
                    ```
                    """,
                ExpectedOutput = "Watch out for the Cave bear: it hits for 15.",
                MustContain = ["(string Name, int Hit) Strongest(("],
                MustNotContain = ["the Cave bear", "for 15"],
                Hint = "Start with the first foe as the best. Loop over the rest, and keep any foe whose Hit is bigger. Return the best.",
                Solution = """
                    (string Name, int Hit)[] foes = [("Bandit", 9), ("Grey wolf", 7), ("Cave bear", 15)];

                    var strongest = Strongest(foes);
                    Console.WriteLine($"Watch out for the {strongest.Name}: it hits for {strongest.Hit}.");

                    (string Name, int Hit) Strongest((string Name, int Hit)[] all)
                    {
                        var best = all[0];
                        foreach (var foe in all)
                        {
                            if (foe.Hit > best.Hit)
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
                Id = "1.16.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Damage over time",
                Prompt = """
                    Write an enum called `Ailment` holding `Poison` and `Burn`, and a one-line method `int PerTurn(Ailment ailment)` with a switch expression: Poison does 4 a turn, Burn 6, and `_` 0. The hero suffers these, as an array of `(Ailment Effect, int Turns)` tuples:

                    ```
                    (Ailment Effect, int Turns)[] suffered = [(Ailment.Poison, 2), (Ailment.Burn, 3), (Ailment.Poison, 1)];
                    ```

                    Deconstruct each row in a foreach, and print its damage, then the total:

                    ```text
                    Poison x2: 8
                    Burn x3: 18
                    Poison x1: 4
                    Total: 30
                    ```
                    """,
                ExpectedOutput = "Poison x2: 8\nBurn x3: 18\nPoison x1: 4\nTotal: 30",
                MustContain = ["enum Ailment", "(Ailment Effect, int Turns)[]", "foreach (var ("],
                MustNotContain = ["Total: 30", "Poison x"],
                Hint = "Each row's damage is turns * PerTurn(effect). Add it to a total as you go.",
                Solution = """
                    (Ailment Effect, int Turns)[] suffered = [(Ailment.Poison, 2), (Ailment.Burn, 3), (Ailment.Poison, 1)];

                    int total = 0;
                    foreach (var (effect, turns) in suffered)
                    {
                        int damage = turns * PerTurn(effect);
                        Console.WriteLine($"{effect} x{turns}: {damage}");
                        total += damage;
                    }
                    Console.WriteLine($"Total: {total}");

                    int PerTurn(Ailment ailment) => ailment switch
                    {
                        Ailment.Poison => 4,
                        Ailment.Burn => 6,
                        _ => 0,
                    };

                    enum Ailment
                    {
                        Poison,
                        Burn,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Sort the rows, not the names",
                Prompt = """
                    This program sorts the foes by health, weakest first, but it swaps the names and not the healths, so they drift apart. Change it to one array of `(string Name, int Health)` tuples, and swap whole rows, so it prints:

                    ```text
                    Grey wolf: 40
                    Bandit: 65
                    Cave bear: 110
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Cave bear", "Bandit", "Grey wolf"];
                    int[] healths = [110, 65, 40];

                    for (int pass = 0; pass < names.Length - 1; pass++)
                    {
                        for (int i = 0; i < names.Length - 1; i++)
                        {
                            if (healths[i] > healths[i + 1])
                            {
                                (names[i], names[i + 1]) = (names[i + 1], names[i]);
                            }
                        }
                    }

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]}: {healths[i]}");
                    }
                    """,
                ExpectedOutput = "Grey wolf: 40\nBandit: 65\nCave bear: 110",
                MustContain = ["(string Name, int Health)[]"],
                MustNotContain = ["int[] healths"],
                Hint = "Compare foes[i].Health with foes[i + 1].Health, and swap foes[i] with foes[i + 1]: each is a whole row.",
                Solution = """
                    (string Name, int Health)[] foes = [("Cave bear", 110), ("Bandit", 65), ("Grey wolf", 40)];

                    for (int pass = 0; pass < foes.Length - 1; pass++)
                    {
                        for (int i = 0; i < foes.Length - 1; i++)
                        {
                            if (foes[i].Health > foes[i + 1].Health)
                            {
                                (foes[i], foes[i + 1]) = (foes[i + 1], foes[i]);
                            }
                        }
                    }

                    foreach (var (name, health) in foes)
                    {
                        Console.WriteLine($"{name}: {health}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Hire a party",
                Prompt = """
                    Write an enum called `Role` holding `Tank`, `Healer` and `Damage`. The tavern's hirelings are rows of `(string Name, Role Role, int Wage)`:

                    ```
                    (string Name, Role Role, int Wage)[] tavern =
                    [
                        ("Holt", Role.Tank, 20),
                        ("Ivy", Role.Healer, 25),
                        ("Rook", Role.Damage, 15),
                        ("Sela", Role.Healer, 18),
                        ("Dane", Role.Damage, 12),
                    ];
                    ```

                    Write a method `(string Name, int Wage) Cheapest((string Name, Role Role, int Wage)[] hirelings, Role wanted)` that gives back the cheapest hireling with that role. Then hire the cheapest of each role, going through `Enum.GetValues<Role>()`, and print what the party costs:

                    ```text
                    Tank: Holt for 20 gold
                    Healer: Sela for 18 gold
                    Damage: Dane for 12 gold
                    Total: 50 gold a day
                    ```
                    """,
                ExpectedOutput = "Tank: Holt for 20 gold\nHealer: Sela for 18 gold\nDamage: Dane for 12 gold\nTotal: 50 gold a day",
                MustContain = ["enum Role", "(string Name, Role Role, int Wage)[]", "Cheapest(", "Enum.GetValues<Role>()"],
                MustNotContain = ["Total: 50", "Sela for"],
                Hint = "In Cheapest, start the best at (\"nobody\", int.MaxValue), so any real wage beats it. Deconstruct each row, and keep it when its role is the one wanted and its wage is lower.",
                Solution = """
                    (string Name, Role Role, int Wage)[] tavern =
                    [
                        ("Holt", Role.Tank, 20),
                        ("Ivy", Role.Healer, 25),
                        ("Rook", Role.Damage, 15),
                        ("Sela", Role.Healer, 18),
                        ("Dane", Role.Damage, 12),
                    ];

                    int total = 0;
                    foreach (Role role in Enum.GetValues<Role>())
                    {
                        var (name, wage) = Cheapest(tavern, role);
                        Console.WriteLine($"{role}: {name} for {wage} gold");
                        total += wage;
                    }
                    Console.WriteLine($"Total: {total} gold a day");

                    (string Name, int Wage) Cheapest((string Name, Role Role, int Wage)[] hirelings, Role wanted)
                    {
                        (string Name, int Wage) best = ("nobody", int.MaxValue);
                        foreach (var (name, role, wage) in hirelings)
                        {
                            if (role == wanted && wage < best.Wage)
                            {
                                best = (name, wage);
                            }
                        }
                        return best;
                    }

                    enum Role
                    {
                        Tank,
                        Healer,
                        Damage,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.16.7.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1654**: Cannot modify members of 'hero' because it is a 'foreach iteration variable'. Fix the healing so it prints:

                    ```text
                    Ayla: 100
                    Bram: 80
                    ```
                    """,
                BrokenCode = """
                    (string Name, int Health)[] party = [("Ayla", 90), ("Bram", 70)];

                    foreach (var hero in party)
                    {
                        hero.Health += 10;
                    }

                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Health}");
                    }
                    """,
                ExpectedOutput = "Ayla: 100\nBram: 80",
                Hint = "A foreach hands you a copy. To change the rows in the array, reach them through their index.",
                Solution = """
                    (string Name, int Health)[] party = [("Ayla", 90), ("Bram", 70)];

                    for (int i = 0; i < party.Length; i++)
                    {
                        party[i].Health += 10;
                    }

                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Health}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.16.7.d2",
                Prompt = """
                    After a rest, the hero should have 140 health and 80 mana, but this prints `Health 80, mana 140`. Fix it so it prints:

                    ```text
                    Health 140, mana 80
                    ```
                    """,
                BrokenCode = """
                    (int Health, int Mana) hero = (120, 50);
                    (int Mana, int Health) restored = (80, 140);
                    hero = restored;
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");
                    """,
                ExpectedOutput = "Health 140, mana 80",
                Hint = "Storing one tuple in the other copies by position, not by name. Build a new tuple for hero, taking each value by its name.",
                Solution = """
                    (int Health, int Mana) hero = (120, 50);
                    (int Mana, int Health) restored = (80, 140);
                    hero = (restored.Health, restored.Mana);
                    Console.WriteLine($"Health {hero.Health}, mana {hero.Mana}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a tuple fit best?",
                null,
                ["A method gives back two or three values that belong together", "Describing a hero that's used all over a big game", "Holding a dozen stats", "Values that must follow rules, like health never going above its maximum"],
                0,
                "Tuples are for small groups used close to where they're made. The others are jobs for a type of your own."),
            new QuizQuestion(
                "What are parallel arrays?",
                null,
                ["Arrays kept in step, where the same index in each describes the same thing", "Two arrays with the same length", "An array with rows and columns", "Two arrays sorted the same way"],
                0,
                "names[1] and healths[1] describe the same foe, but only as long as every change keeps both arrays in step."),
            new QuizQuestion(
                "Why can (int Health, int Mana) be risky when it's used in many places?",
                null,
                ["(int Mana, int Health) is the same type, so values can swap meanings with no error", "Tuples can't hold ints", "Names make tuples slow", "Tuples can't be passed to methods"],
                0,
                "Names aren't part of a tuple's type. One can be stored in the other, and it copies by position."),
            new QuizQuestion(
                "foes is a (string Name, int Health)[]. How do you take 10 health from the second foe?",
                null,
                ["foes[1].Health -= 10;", "foreach (var foe in foes) { foe.Health -= 10; }", "foes.Health[1] -= 10;", "foes[2].Health -= 10;"],
                0,
                "foes[1] is the second element itself, so changing its Health changes the array. A foreach can't change rows (CS1654), and indexes start at 0."),
            new QuizQuestion(
                "A tuple holds \"poison\" or \"burn\" as a string. What should replace the string?",
                null,
                ["An enum", "Another tuple", "A longer string", "An int with a comment"],
                0,
                "A choice from a fixed list is what enums are for: misspellings stop compiling, and switches can check every value."),
        ],
        RecapCards =
        [
            new RecapCard("1.16.7.c1", "When does a tuple fit?", "For two or three values that travel together for a short while, such as a method's results."),
            new RecapCard("1.16.7.c2", "When does a type of your own fit better?", "When the same group is used in many places, has more than about three values, or has rules. Classes arrive in unit 2.1."),
            new RecapCard("1.16.7.c3", "What's wrong with parallel arrays?", "Nothing keeps them in step: change one and forget the other, and rows mix up. An array of tuples keeps each row together."),
            new RecapCard("1.16.7.c4", "Why can't you change a tuple in a foreach?", "The loop variable is a copy, so C# refuses with CS1654. Use a for loop and change foes[i] in the array."),
        ],
    };

    private static LessonContent QuestBoardProject() => new()
    {
        LessonId = "1.16.8",
        Concept = """
            Time to put the whole unit to work. In this project you'll build the quest board that hangs in the inn of Emberfall's first town: a list of jobs the player can read, take on and finish, for gold, experience and badges.

            **What you'll build.** The board holds six quests. Each has a title, a type (kill, gather, deliver, escort or explore) and a state (open, taken or done), and its type decides its reward. The program shows the board, then reads commands until the player types `quit`:

            - `board` shows the whole board again.
            - `show kill` shows only the quests of one type.
            - `take 2` takes quest 2, if it's open.
            - `done 2` finishes quest 2, if it's been taken, and pays its reward.
            - `badges` shows the badges earned: one for each type of quest finished.
            - Anything else gets `Unknown command.`

            At the end, the program reports how the board stands and what the player earned.

            **A sample run.** If you type `take 1`, `take 2`, `take 1`, `done 2`, `done 3`, `show kill`, `show dragons`, `take 9`, `done 1`, `badges`, `dance` and then `quit`, the program prints:

            ```text
            THE QUEST BOARD
            1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
            2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP
            3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
            4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
            5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
            6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
            Command?
            You take: Wolves at the mill
            Command?
            You take: Herbs for the healer
            Command?
            That quest isn't open.
            Command?
            Quest complete: Herbs for the healer! +8 gold, +90 XP
            Command?
            You haven't taken that quest.
            Command?
            1. [Taken] Wolves at the mill (Kill) - 15 gold, 120 XP
            4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
            Command?
            There's no quest type called dragons.
            Command?
            There's no quest 9.
            Command?
            Quest complete: Wolves at the mill! +15 gold, +120 XP
            Command?
            Badges: Hunter, Herbalist
            Command?
            Unknown command.
            Command?
            Board: 4 open, 0 taken, 2 done
            Gold earned: 23
            XP earned: 210
            Badges: Hunter, Herbalist
            ```

            **The plan.** You'll build it in eight steps, running it after each one:

            1. Declare the two enums and the board, an array of tuples, and print the board.
            2. Move the printing into methods, and add each quest's reward from a method that gives back a tuple.
            3. Add the command loop, with a method that splits each command into a verb and an argument.
            4. Take quests, with a method that turns the quest number into an index.
            5. Finish quests, and add up the gold and XP with a deconstruction.
            6. Earn badges, kept in a flags enum.
            7. Show one type of quest, reading the type the player typed with Enum.TryParse.
            8. Count the board, and finish the report.

            Every step uses something from this unit or earlier, and nothing new. If a step goes wrong, the lesson it comes from is the place to look.
            """,
        UnderTheHood = """
            This project is built the way programmers build real programs: the smallest piece that runs, then one change at a time, running it after every change.

            **Data first.** The enums and the board come before anything else, because every other part reads them, and the printing comes straight after, so you can see the data is right. From then on, `board` is your window into the program: whenever a command seems to do the wrong thing, look at the board.

            **Enums for choices, tuples for rows.** A quest's type and state are each one of a fixed list, so they're enums, and a misspelt state can't even compile. A quest's three details travel together, so each quest is one row in an array of tuples, and nothing can drift apart. Rewards and badges come from methods that switch on the type, so two quests of the same type can never disagree.

            **Methods that change the board.** Take and Complete change `board[index].State`. An array is shared, as lesson 1.15.5 showed, so the board a method is handed is the program's own board, not a copy, and the change sticks.

            **Test the bad answers too.** The checks take a quest twice, finish one that was never taken, ask for quest 9 and for a type that doesn't exist, as well as playing well. A program that only works when the player does everything right isn't finished.

            **A sign of things to come.** By the end, the quest's tuple type, `(string Title, QuestType Type, QuestState State)`, is written in the headers of six methods. Lesson 1.16.7 said that's the moment a group of values deserves a type of its own. In Part 2, a quest becomes a class, and that long type becomes one word: Quest.
            """,
        Examples =
        [
            new WorkedExample(
                "The innkeeper's chores",
                """
                (string Name, ChoreState State)[] chores =
                [
                    ("Sweep the hall", ChoreState.Waiting),
                    ("Feed the horses", ChoreState.Waiting),
                    ("Fetch water", ChoreState.Waiting),
                ];

                int[] finished = [2, 2, 7];
                foreach (int number in finished)
                {
                    Console.WriteLine(Finish(chores, number));
                }

                for (int i = 0; i < chores.Length; i++)
                {
                    var (name, state) = chores[i];
                    Console.WriteLine($"{i + 1}. [{state}] {name}");
                }

                string Finish((string Name, ChoreState State)[] list, int chore)
                {
                    if (chore < 1 || chore > list.Length)
                    {
                        return $"There's no chore {chore}.";
                    }
                    if (list[chore - 1].State == ChoreState.Done)
                    {
                        return "That's done already.";
                    }

                    list[chore - 1].State = ChoreState.Done;
                    return $"Done: {list[chore - 1].Name}";
                }

                enum ChoreState
                {
                    Waiting,
                    Done,
                }
                """,
                """
                A smaller program with the project's shape: rows of tuples with an enum for each row's state, and a method that changes a row of the array it's handed.

                This prints:

                ```text
                Done: Feed the horses
                That's done already.
                There's no chore 7.
                1. [Waiting] Sweep the hall
                2. [Done] Feed the horses
                3. [Waiting] Fetch water
                ```

                The chore numbers come from an array instead of the player, so the run is the same every time. Finish checks the bad cases first, a number off the list and a chore already done, and only then changes the row. Because the array is shared, the list at the end shows the change.

                **Try this:** add 1 to the finished array, and check that two chores end up done.
                """),
            new WorkedExample(
                "A purse that adds up",
                """
                (int Gold, int Xp)[] rewards = [(15, 120), (8, 90), (5, 60)];
                int gold = 0;
                int xp = 0;

                foreach (var (rewardGold, rewardXp) in rewards)
                {
                    (gold, xp) = (gold + rewardGold, xp + rewardXp);
                    Console.WriteLine($"+{rewardGold} gold, +{rewardXp} XP: now {gold} gold, {xp} XP");
                }
                """,
                """
                The idea behind the project's totals. This prints:

                ```text
                +15 gold, +120 XP: now 15 gold, 120 XP
                +8 gold, +90 XP: now 23 gold, 210 XP
                +5 gold, +60 XP: now 28 gold, 270 XP
                ```

                Each reward is a tuple, unpacked by the foreach. `(gold, xp) = (gold + rewardGold, xp + rewardXp);` works out both new totals from the old ones, then stores both: one statement for two closely related values.

                **Try this:** add a reward of `(20, 150)` to the array, and check the last line says 48 gold and 420 XP.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var command = Parse("  TAKE   3 ");
                Console.WriteLine($"{command.Verb}/{command.Argument}");

                (string Verb, string Argument) Parse(string line)
                {
                    string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    string verb = words.Length > 0 ? words[0].ToLower() : "";
                    string argument = words.Length > 1 ? words[1] : "";
                    return (verb, argument);
                }
                """,
                "What does this print?",
                ["take/3", "TAKE/3", "/TAKE", "take/"],
                0,
                "RemoveEmptyEntries drops the empty pieces between the spaces, leaving TAKE and 3. The verb is made lower case; the argument isn't."),
            new PredictQuestion(
                """
                var (found, index) = Find("4", 6);
                Console.WriteLine($"{found} {index}");

                (bool Found, int Index) Find(string number, int count)
                {
                    bool ok = int.TryParse(number, out int position) && position >= 1 && position <= count;
                    return (ok, position - 1);
                }
                """,
                "What does this print?",
                ["True 3", "True 4", "False -1", "False 3"],
                0,
                "4 is a number from 1 to 6, so it's found. Quest 4 is at index 3, because indexes start at 0."),
            new PredictQuestion(
                """
                Badges badges = Badges.None;
                badges |= Badges.Courier;
                badges |= Badges.Hunter;
                badges |= Badges.Courier;
                Console.WriteLine(badges);

                [Flags]
                enum Badges
                {
                    None = 0,
                    Hunter = 1,
                    Herbalist = 2,
                    Courier = 4,
                }
                """,
                "What does this print?",
                ["Hunter, Courier", "Courier, Hunter, Courier", "Courier, Hunter", "5"],
                0,
                "Switching a flag on twice changes nothing the second time. A mix prints smallest number first, so Hunter comes before Courier."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.16.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the board",
                Prompt = """
                    Without looking back, start the quest board. At the bottom of the file, declare two enums: `QuestType`, holding `Kill`, `Gather`, `Deliver`, `Escort` and `Explore`, and `QuestState`, holding `Open`, `Taken` and `Done`.

                    Make the board: an array called `quests` of `(string Title, QuestType Type, QuestState State)` tuples, holding these six rows:

                    ```
                    ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                    ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                    ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                    ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                    ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                    ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ```

                    Print the title, then every quest, numbered from 1, with a for loop that deconstructs each row into `title`, `type` and `state`:

                    ```text
                    THE QUEST BOARD
                    1. [Open] Wolves at the mill (Kill)
                    2. [Open] Herbs for the healer (Gather)
                    3. [Open] A letter for the ferryman (Deliver)
                    4. [Open] Bandits on the ridge (Kill)
                    5. [Open] The pilgrim's road (Escort)
                    6. [Open] The drowned tower (Explore)
                    ```
                    """,
                ExpectedOutput = "THE QUEST BOARD\n1. [Open] Wolves at the mill (Kill)\n2. [Open] Herbs for the healer (Gather)\n3. [Open] A letter for the ferryman (Deliver)\n4. [Open] Bandits on the ridge (Kill)\n5. [Open] The pilgrim's road (Escort)\n6. [Open] The drowned tower (Explore)",
                MustContain = ["enum QuestType", "enum QuestState", "(string Title, QuestType Type, QuestState State)[]", "var ("],
                MustNotContain = ["[Open]", "(Kill)"],
                Hint = "The board is (string Title, QuestType Type, QuestState State)[] quests = [ ... ]; with one row per line. In the loop, var (title, type, state) = quests[i]; then print i + 1, the state in square brackets, the title, and the type in round brackets.",
                Solution = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    Console.WriteLine("THE QUEST BOARD");
                    for (int i = 0; i < quests.Length; i++)
                    {
                        var (title, type, state) = quests[i];
                        Console.WriteLine($"{i + 1}. [{state}] {title} ({type})");
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: methods and rewards",
                Prompt = """
                    Move the printing into methods, below the statements:

                    - `void ShowBoard((string Title, QuestType Type, QuestState State)[] board)` shows every quest, by calling ShowLine for each index.
                    - `void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)` prints one quest.

                    Then add `(int Gold, int Xp) Reward(QuestType type)`, a one-line method with a switch expression: Kill gives `(15, 120)`, Gather `(8, 90)`, Deliver `(5, 60)`, Escort `(20, 150)`, Explore `(10, 100)`, and `_` gives `(0, 0)`. ShowLine deconstructs the reward into `questGold` and `questXp`, and each line ends with it:

                    ```text
                    THE QUEST BOARD
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP
                    3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    ```
                    """,
                StarterCode = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    Console.WriteLine("THE QUEST BOARD");
                    for (int i = 0; i < quests.Length; i++)
                    {
                        var (title, type, state) = quests[i];
                        Console.WriteLine($"{i + 1}. [{state}] {title} ({type})");
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
                ExpectedOutput = "THE QUEST BOARD\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP\n3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\n5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP",
                MustContain = ["void ShowBoard(", "void ShowLine(", "(int Gold, int Xp) Reward(QuestType ", "type switch"],
                MustNotContain = ["15 gold", "120 XP"],
                Hint = "ShowLine is the body of step 1's loop, reading board[index] instead of quests[i], plus var (questGold, questXp) = Reward(type); The statements at the top shrink to the title and ShowBoard(quests);.",
                Solution = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the command loop",
                Prompt = """
                    Add the command loop after the board. Again and again, print `Command?` and read a line, with `?? "quit"` so the loop ends if the input runs out.

                    Split each line with a method `(string Verb, string Argument) ParseCommand(string line)`: the first word, in lower case, is the verb, and the second word is the argument. When a word is missing, use `""`. Deconstruct its result into `verb` and `argument`.

                    `quit` leaves the loop, `board` shows the board again, and anything else prints `Unknown command.` The argument isn't used yet: the next step needs it.

                    The check types `board`, `dance` and `quit`, so the output should be:

                    ```text
                    THE QUEST BOARD
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP
                    3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    Command?
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP
                    3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    Command?
                    Unknown command.
                    Command?
                    ```
                    """,
                StarterCode = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
                ExpectedOutput = "THE QUEST BOARD\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP\n3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\n5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP\nCommand?\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP\n3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\n5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP\nCommand?\nUnknown command.\nCommand?",
                Input = ["board", "dance", "quit"],
                MustContain = ["(string Verb, string Argument) ParseCommand(string ", "var (verb, argument)", "while ("],
                Hint = "In ParseCommand, line.Split(' ', StringSplitOptions.RemoveEmptyEntries) gives the words, and words.Length says how many there are. The loop is while (true), with break for quit and an if / else if chain for the rest.",
                Solution = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: take a quest",
                Prompt = """
                    Add `take`, which takes a quest by its number: `take 2` takes quest 2.

                    - `(bool Found, int Index) FindQuest(string number, int count)` turns the number into an index into the board. When the text isn't a number from 1 to count, it prints `There's no quest 9.`, with whatever was typed in place of 9, and gives back false.
                    - `void Take((string Title, QuestType Type, QuestState State)[] board, string number)` uses FindQuest. When the quest is found, it prints `That quest isn't open.` if its state isn't Open; otherwise it changes the state to Taken and prints `You take: ` and the title.

                    The check types `take 2`, `take 2`, `take 9`, `board` and `quit`, so the output should be:

                    ```text
                    THE QUEST BOARD
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP
                    3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    Command?
                    You take: Herbs for the healer
                    Command?
                    That quest isn't open.
                    Command?
                    There's no quest 9.
                    Command?
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    2. [Taken] Herbs for the healer (Gather) - 8 gold, 90 XP
                    3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    Command?
                    ```
                    """,
                StarterCode = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
                ExpectedOutput = "THE QUEST BOARD\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP\n3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\n5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP\nCommand?\nYou take: Herbs for the healer\nCommand?\nThat quest isn't open.\nCommand?\nThere's no quest 9.\nCommand?\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n2. [Taken] Herbs for the healer (Gather) - 8 gold, 90 XP\n3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\n5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP\nCommand?",
                Input = ["take 2", "take 2", "take 9", "board", "quit"],
                MustContain = ["(bool Found, int Index) FindQuest(string ", "void Take(", "QuestState.Taken"],
                Hint = "In FindQuest: bool found = int.TryParse(number, out int position) && position >= 1 && position <= count; and the index is position - 1. In Take, guard clauses return early, and board[index].State = QuestState.Taken; changes the board.",
                Solution = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else if (verb == "take")
                        {
                            Take(quests, argument);
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    (bool Found, int Index) FindQuest(string number, int count)
                    {
                        bool found = int.TryParse(number, out int position) && position >= 1 && position <= count;
                        if (!found)
                        {
                            Console.WriteLine($"There's no quest {number}.");
                        }
                        return (found, position - 1);
                    }

                    void Take((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return;
                        }

                        if (board[index].State != QuestState.Open)
                        {
                            Console.WriteLine("That quest isn't open.");
                            return;
                        }

                        board[index].State = QuestState.Taken;
                        Console.WriteLine($"You take: {board[index].Title}");
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: finish a quest",
                Prompt = """
                    Add `done`, which finishes a quest the player has taken.

                    Write `(int Gold, int Xp) Complete((string Title, QuestType Type, QuestState State)[] board, string number)`. It uses FindQuest, and gives back `(0, 0)` when nothing is finished. When the quest is found but its state isn't Taken, it prints `You haven't taken that quest.` Otherwise it changes the state to Done, prints `Quest complete: `, the title, `!` and the reward, and gives back the reward.

                    Keep two totals, `int gold` and `int xp`, starting at 0. After each `done`, add the result to both in one deconstruction, and print the totals after the loop.

                    The check types `take 1`, `done 1`, `done 1`, `done 3` and `quit`, so the output should be:

                    ```text
                    THE QUEST BOARD
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP
                    3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    Command?
                    You take: Wolves at the mill
                    Command?
                    Quest complete: Wolves at the mill! +15 gold, +120 XP
                    Command?
                    You haven't taken that quest.
                    Command?
                    You haven't taken that quest.
                    Command?
                    Gold earned: 15
                    XP earned: 120
                    ```
                    """,
                StarterCode = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else if (verb == "take")
                        {
                            Take(quests, argument);
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    (bool Found, int Index) FindQuest(string number, int count)
                    {
                        bool found = int.TryParse(number, out int position) && position >= 1 && position <= count;
                        if (!found)
                        {
                            Console.WriteLine($"There's no quest {number}.");
                        }
                        return (found, position - 1);
                    }

                    void Take((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return;
                        }

                        if (board[index].State != QuestState.Open)
                        {
                            Console.WriteLine("That quest isn't open.");
                            return;
                        }

                        board[index].State = QuestState.Taken;
                        Console.WriteLine($"You take: {board[index].Title}");
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
                ExpectedOutput = "THE QUEST BOARD\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP\n3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\n5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP\nCommand?\nYou take: Wolves at the mill\nCommand?\nQuest complete: Wolves at the mill! +15 gold, +120 XP\nCommand?\nYou haven't taken that quest.\nCommand?\nYou haven't taken that quest.\nCommand?\nGold earned: 15\nXP earned: 120",
                Input = ["take 1", "done 1", "done 1", "done 3", "quit"],
                MustContain = ["(int Gold, int Xp) Complete(", "(gold, xp) = ("],
                MustNotContain = ["earned: 15"],
                Hint = "Complete has the shape of Take, with return (0, 0); in the guard clauses. In the loop: var (questGold, questXp) = Complete(quests, argument); then (gold, xp) = (gold + questGold, xp + questXp);",
                Solution = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    int gold = 0;
                    int xp = 0;

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else if (verb == "take")
                        {
                            Take(quests, argument);
                        }
                        else if (verb == "done")
                        {
                            var (questGold, questXp) = Complete(quests, argument);
                            (gold, xp) = (gold + questGold, xp + questXp);
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    Console.WriteLine($"Gold earned: {gold}");
                    Console.WriteLine($"XP earned: {xp}");

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    (bool Found, int Index) FindQuest(string number, int count)
                    {
                        bool found = int.TryParse(number, out int position) && position >= 1 && position <= count;
                        if (!found)
                        {
                            Console.WriteLine($"There's no quest {number}.");
                        }
                        return (found, position - 1);
                    }

                    void Take((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return;
                        }

                        if (board[index].State != QuestState.Open)
                        {
                            Console.WriteLine("That quest isn't open.");
                            return;
                        }

                        board[index].State = QuestState.Taken;
                        Console.WriteLine($"You take: {board[index].Title}");
                    }

                    (int Gold, int Xp) Complete((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return (0, 0);
                        }

                        if (board[index].State != QuestState.Taken)
                        {
                            Console.WriteLine("You haven't taken that quest.");
                            return (0, 0);
                        }

                        board[index].State = QuestState.Done;
                        var (questGold, questXp) = Reward(board[index].Type);
                        Console.WriteLine($"Quest complete: {board[index].Title}! +{questGold} gold, +{questXp} XP");
                        return (questGold, questXp);
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: badges",
                Prompt = """
                    Each type of quest finished earns a badge, and a player can hold several. Add a flags enum called `Badges`, with `None` 0, `Hunter` 1, `Herbalist` 2, `Courier` 4, `Guardian` 8 and `Pathfinder` 16, and a one-line method `Badges BadgeFor(QuestType type)` with a switch expression: Kill gives Hunter, Gather Herbalist, Deliver Courier, Escort Guardian and Explore Pathfinder, and `_` gives None.

                    Complete now gives back `(int Gold, int Xp, Badges Badge)`, with `Badges.None` when nothing is finished. Keep `Badges badges`, starting at None, and add each badge to it with `|=`. A `badges` command prints them, and the report after the loop prints them too.

                    The check types `take 2`, `done 2`, `take 4`, `done 4`, `badges` and `quit`, so the output should be:

                    ```text
                    THE QUEST BOARD
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP
                    3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    Command?
                    You take: Herbs for the healer
                    Command?
                    Quest complete: Herbs for the healer! +8 gold, +90 XP
                    Command?
                    You take: Bandits on the ridge
                    Command?
                    Quest complete: Bandits on the ridge! +15 gold, +120 XP
                    Command?
                    Badges: Hunter, Herbalist
                    Command?
                    Gold earned: 23
                    XP earned: 210
                    Badges: Hunter, Herbalist
                    ```
                    """,
                StarterCode = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    int gold = 0;
                    int xp = 0;

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else if (verb == "take")
                        {
                            Take(quests, argument);
                        }
                        else if (verb == "done")
                        {
                            var (questGold, questXp) = Complete(quests, argument);
                            (gold, xp) = (gold + questGold, xp + questXp);
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    Console.WriteLine($"Gold earned: {gold}");
                    Console.WriteLine($"XP earned: {xp}");

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    (bool Found, int Index) FindQuest(string number, int count)
                    {
                        bool found = int.TryParse(number, out int position) && position >= 1 && position <= count;
                        if (!found)
                        {
                            Console.WriteLine($"There's no quest {number}.");
                        }
                        return (found, position - 1);
                    }

                    void Take((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return;
                        }

                        if (board[index].State != QuestState.Open)
                        {
                            Console.WriteLine("That quest isn't open.");
                            return;
                        }

                        board[index].State = QuestState.Taken;
                        Console.WriteLine($"You take: {board[index].Title}");
                    }

                    (int Gold, int Xp) Complete((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return (0, 0);
                        }

                        if (board[index].State != QuestState.Taken)
                        {
                            Console.WriteLine("You haven't taken that quest.");
                            return (0, 0);
                        }

                        board[index].State = QuestState.Done;
                        var (questGold, questXp) = Reward(board[index].Type);
                        Console.WriteLine($"Quest complete: {board[index].Title}! +{questGold} gold, +{questXp} XP");
                        return (questGold, questXp);
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
                ExpectedOutput = "THE QUEST BOARD\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP\n3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\n5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP\nCommand?\nYou take: Herbs for the healer\nCommand?\nQuest complete: Herbs for the healer! +8 gold, +90 XP\nCommand?\nYou take: Bandits on the ridge\nCommand?\nQuest complete: Bandits on the ridge! +15 gold, +120 XP\nCommand?\nBadges: Hunter, Herbalist\nCommand?\nGold earned: 23\nXP earned: 210\nBadges: Hunter, Herbalist",
                Input = ["take 2", "done 2", "take 4", "done 4", "badges", "quit"],
                MustContain = ["[Flags]", "enum Badges", "Badges BadgeFor(QuestType ", "badges |= "],
                MustNotContain = ["Hunter, Herbalist"],
                Hint = "Complete's last line becomes return (questGold, questXp, BadgeFor(board[index].Type)); In the loop, deconstruct three values, and add the badge with badges |= badge;",
                Solution = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    int gold = 0;
                    int xp = 0;
                    Badges badges = Badges.None;

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else if (verb == "take")
                        {
                            Take(quests, argument);
                        }
                        else if (verb == "done")
                        {
                            var (questGold, questXp, badge) = Complete(quests, argument);
                            (gold, xp) = (gold + questGold, xp + questXp);
                            badges |= badge;
                        }
                        else if (verb == "badges")
                        {
                            Console.WriteLine($"Badges: {badges}");
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    Console.WriteLine($"Gold earned: {gold}");
                    Console.WriteLine($"XP earned: {xp}");
                    Console.WriteLine($"Badges: {badges}");

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    (bool Found, int Index) FindQuest(string number, int count)
                    {
                        bool found = int.TryParse(number, out int position) && position >= 1 && position <= count;
                        if (!found)
                        {
                            Console.WriteLine($"There's no quest {number}.");
                        }
                        return (found, position - 1);
                    }

                    void Take((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return;
                        }

                        if (board[index].State != QuestState.Open)
                        {
                            Console.WriteLine("That quest isn't open.");
                            return;
                        }

                        board[index].State = QuestState.Taken;
                        Console.WriteLine($"You take: {board[index].Title}");
                    }

                    (int Gold, int Xp, Badges Badge) Complete((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return (0, 0, Badges.None);
                        }

                        if (board[index].State != QuestState.Taken)
                        {
                            Console.WriteLine("You haven't taken that quest.");
                            return (0, 0, Badges.None);
                        }

                        board[index].State = QuestState.Done;
                        var (questGold, questXp) = Reward(board[index].Type);
                        Console.WriteLine($"Quest complete: {board[index].Title}! +{questGold} gold, +{questXp} XP");
                        return (questGold, questXp, BadgeFor(board[index].Type));
                    }

                    Badges BadgeFor(QuestType type) => type switch
                    {
                        QuestType.Kill => Badges.Hunter,
                        QuestType.Gather => Badges.Herbalist,
                        QuestType.Deliver => Badges.Courier,
                        QuestType.Escort => Badges.Guardian,
                        QuestType.Explore => Badges.Pathfinder,
                        _ => Badges.None,
                    };

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }

                    [Flags]
                    enum Badges
                    {
                        None = 0,
                        Hunter = 1,
                        Herbalist = 2,
                        Courier = 4,
                        Guardian = 8,
                        Pathfinder = 16,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: one type of quest",
                Prompt = """
                    Add `show`, which shows only the quests of one type, such as `show kill`.

                    Write `void ShowType((string Title, QuestType Type, QuestState State)[] board, string typeName)`. It turns the name into a QuestType with Enum.TryParse, ignoring case, and checks it with Enum.IsDefined. If it isn't a quest type, it prints `There's no quest type called dragons.`, with whatever was typed in place of dragons. Otherwise it shows each quest of that type with ShowLine, so each keeps its number from the board.

                    The check types `take 4`, `show kill`, `show Explore`, `show dragons` and `quit`, so the output should be:

                    ```text
                    THE QUEST BOARD
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP
                    3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    Command?
                    You take: Bandits on the ridge
                    Command?
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    4. [Taken] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    Command?
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    Command?
                    There's no quest type called dragons.
                    Command?
                    Gold earned: 0
                    XP earned: 0
                    Badges: None
                    ```
                    """,
                StarterCode = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    int gold = 0;
                    int xp = 0;
                    Badges badges = Badges.None;

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else if (verb == "take")
                        {
                            Take(quests, argument);
                        }
                        else if (verb == "done")
                        {
                            var (questGold, questXp, badge) = Complete(quests, argument);
                            (gold, xp) = (gold + questGold, xp + questXp);
                            badges |= badge;
                        }
                        else if (verb == "badges")
                        {
                            Console.WriteLine($"Badges: {badges}");
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    Console.WriteLine($"Gold earned: {gold}");
                    Console.WriteLine($"XP earned: {xp}");
                    Console.WriteLine($"Badges: {badges}");

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    (bool Found, int Index) FindQuest(string number, int count)
                    {
                        bool found = int.TryParse(number, out int position) && position >= 1 && position <= count;
                        if (!found)
                        {
                            Console.WriteLine($"There's no quest {number}.");
                        }
                        return (found, position - 1);
                    }

                    void Take((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return;
                        }

                        if (board[index].State != QuestState.Open)
                        {
                            Console.WriteLine("That quest isn't open.");
                            return;
                        }

                        board[index].State = QuestState.Taken;
                        Console.WriteLine($"You take: {board[index].Title}");
                    }

                    (int Gold, int Xp, Badges Badge) Complete((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return (0, 0, Badges.None);
                        }

                        if (board[index].State != QuestState.Taken)
                        {
                            Console.WriteLine("You haven't taken that quest.");
                            return (0, 0, Badges.None);
                        }

                        board[index].State = QuestState.Done;
                        var (questGold, questXp) = Reward(board[index].Type);
                        Console.WriteLine($"Quest complete: {board[index].Title}! +{questGold} gold, +{questXp} XP");
                        return (questGold, questXp, BadgeFor(board[index].Type));
                    }

                    Badges BadgeFor(QuestType type) => type switch
                    {
                        QuestType.Kill => Badges.Hunter,
                        QuestType.Gather => Badges.Herbalist,
                        QuestType.Deliver => Badges.Courier,
                        QuestType.Escort => Badges.Guardian,
                        QuestType.Explore => Badges.Pathfinder,
                        _ => Badges.None,
                    };

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }

                    [Flags]
                    enum Badges
                    {
                        None = 0,
                        Hunter = 1,
                        Herbalist = 2,
                        Courier = 4,
                        Guardian = 8,
                        Pathfinder = 16,
                    }
                    """,
                ExpectedOutput = "THE QUEST BOARD\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP\n3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\n5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP\nCommand?\nYou take: Bandits on the ridge\nCommand?\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n4. [Taken] Bandits on the ridge (Kill) - 15 gold, 120 XP\nCommand?\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP\nCommand?\nThere's no quest type called dragons.\nCommand?\nGold earned: 0\nXP earned: 0\nBadges: None",
                Input = ["take 4", "show kill", "show Explore", "show dragons", "quit"],
                MustContain = ["void ShowType(", "Enum.TryParse(", "Enum.IsDefined("],
                MustNotContain = ["called dragons"],
                Hint = "if (!Enum.TryParse(typeName, ignoreCase: true, out QuestType wanted) || !Enum.IsDefined(wanted)) is the guard clause. Then loop over the indexes, and call ShowLine(board, i) when board[i].Type == wanted.",
                Solution = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    int gold = 0;
                    int xp = 0;
                    Badges badges = Badges.None;

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else if (verb == "show")
                        {
                            ShowType(quests, argument);
                        }
                        else if (verb == "take")
                        {
                            Take(quests, argument);
                        }
                        else if (verb == "done")
                        {
                            var (questGold, questXp, badge) = Complete(quests, argument);
                            (gold, xp) = (gold + questGold, xp + questXp);
                            badges |= badge;
                        }
                        else if (verb == "badges")
                        {
                            Console.WriteLine($"Badges: {badges}");
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    Console.WriteLine($"Gold earned: {gold}");
                    Console.WriteLine($"XP earned: {xp}");
                    Console.WriteLine($"Badges: {badges}");

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    (bool Found, int Index) FindQuest(string number, int count)
                    {
                        bool found = int.TryParse(number, out int position) && position >= 1 && position <= count;
                        if (!found)
                        {
                            Console.WriteLine($"There's no quest {number}.");
                        }
                        return (found, position - 1);
                    }

                    void Take((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return;
                        }

                        if (board[index].State != QuestState.Open)
                        {
                            Console.WriteLine("That quest isn't open.");
                            return;
                        }

                        board[index].State = QuestState.Taken;
                        Console.WriteLine($"You take: {board[index].Title}");
                    }

                    (int Gold, int Xp, Badges Badge) Complete((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return (0, 0, Badges.None);
                        }

                        if (board[index].State != QuestState.Taken)
                        {
                            Console.WriteLine("You haven't taken that quest.");
                            return (0, 0, Badges.None);
                        }

                        board[index].State = QuestState.Done;
                        var (questGold, questXp) = Reward(board[index].Type);
                        Console.WriteLine($"Quest complete: {board[index].Title}! +{questGold} gold, +{questXp} XP");
                        return (questGold, questXp, BadgeFor(board[index].Type));
                    }

                    Badges BadgeFor(QuestType type) => type switch
                    {
                        QuestType.Kill => Badges.Hunter,
                        QuestType.Gather => Badges.Herbalist,
                        QuestType.Deliver => Badges.Courier,
                        QuestType.Escort => Badges.Guardian,
                        QuestType.Explore => Badges.Pathfinder,
                        _ => Badges.None,
                    };

                    void ShowType((string Title, QuestType Type, QuestState State)[] board, string typeName)
                    {
                        if (!Enum.TryParse(typeName, ignoreCase: true, out QuestType wanted) || !Enum.IsDefined(wanted))
                        {
                            Console.WriteLine($"There's no quest type called {typeName}.");
                            return;
                        }

                        for (int i = 0; i < board.Length; i++)
                        {
                            if (board[i].Type == wanted)
                            {
                                ShowLine(board, i);
                            }
                        }
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }

                    [Flags]
                    enum Badges
                    {
                        None = 0,
                        Hunter = 1,
                        Herbalist = 2,
                        Courier = 4,
                        Guardian = 8,
                        Pathfinder = 16,
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.16.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the report",
                Prompt = """
                    Finish the quest board. Write `(int Open, int Taken, int Done) Count((string Title, QuestType Type, QuestState State)[] board)`, which counts the quests in each state, with a switch statement on each quest's State. After the loop, deconstruct its result, and print it first in the report: `Board: 4 open, 0 taken, 2 done`.

                    The check plays the sample run from the brief, so the output should be:

                    ```text
                    THE QUEST BOARD
                    1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP
                    2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP
                    3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP
                    6. [Open] The drowned tower (Explore) - 10 gold, 100 XP
                    Command?
                    You take: Wolves at the mill
                    Command?
                    You take: Herbs for the healer
                    Command?
                    That quest isn't open.
                    Command?
                    Quest complete: Herbs for the healer! +8 gold, +90 XP
                    Command?
                    You haven't taken that quest.
                    Command?
                    1. [Taken] Wolves at the mill (Kill) - 15 gold, 120 XP
                    4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP
                    Command?
                    There's no quest type called dragons.
                    Command?
                    There's no quest 9.
                    Command?
                    Quest complete: Wolves at the mill! +15 gold, +120 XP
                    Command?
                    Badges: Hunter, Herbalist
                    Command?
                    Unknown command.
                    Command?
                    Board: 4 open, 0 taken, 2 done
                    Gold earned: 23
                    XP earned: 210
                    Badges: Hunter, Herbalist
                    ```
                    """,
                StarterCode = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    int gold = 0;
                    int xp = 0;
                    Badges badges = Badges.None;

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else if (verb == "show")
                        {
                            ShowType(quests, argument);
                        }
                        else if (verb == "take")
                        {
                            Take(quests, argument);
                        }
                        else if (verb == "done")
                        {
                            var (questGold, questXp, badge) = Complete(quests, argument);
                            (gold, xp) = (gold + questGold, xp + questXp);
                            badges |= badge;
                        }
                        else if (verb == "badges")
                        {
                            Console.WriteLine($"Badges: {badges}");
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    Console.WriteLine($"Gold earned: {gold}");
                    Console.WriteLine($"XP earned: {xp}");
                    Console.WriteLine($"Badges: {badges}");

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    (bool Found, int Index) FindQuest(string number, int count)
                    {
                        bool found = int.TryParse(number, out int position) && position >= 1 && position <= count;
                        if (!found)
                        {
                            Console.WriteLine($"There's no quest {number}.");
                        }
                        return (found, position - 1);
                    }

                    void Take((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return;
                        }

                        if (board[index].State != QuestState.Open)
                        {
                            Console.WriteLine("That quest isn't open.");
                            return;
                        }

                        board[index].State = QuestState.Taken;
                        Console.WriteLine($"You take: {board[index].Title}");
                    }

                    (int Gold, int Xp, Badges Badge) Complete((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return (0, 0, Badges.None);
                        }

                        if (board[index].State != QuestState.Taken)
                        {
                            Console.WriteLine("You haven't taken that quest.");
                            return (0, 0, Badges.None);
                        }

                        board[index].State = QuestState.Done;
                        var (questGold, questXp) = Reward(board[index].Type);
                        Console.WriteLine($"Quest complete: {board[index].Title}! +{questGold} gold, +{questXp} XP");
                        return (questGold, questXp, BadgeFor(board[index].Type));
                    }

                    Badges BadgeFor(QuestType type) => type switch
                    {
                        QuestType.Kill => Badges.Hunter,
                        QuestType.Gather => Badges.Herbalist,
                        QuestType.Deliver => Badges.Courier,
                        QuestType.Escort => Badges.Guardian,
                        QuestType.Explore => Badges.Pathfinder,
                        _ => Badges.None,
                    };

                    void ShowType((string Title, QuestType Type, QuestState State)[] board, string typeName)
                    {
                        if (!Enum.TryParse(typeName, ignoreCase: true, out QuestType wanted) || !Enum.IsDefined(wanted))
                        {
                            Console.WriteLine($"There's no quest type called {typeName}.");
                            return;
                        }

                        for (int i = 0; i < board.Length; i++)
                        {
                            if (board[i].Type == wanted)
                            {
                                ShowLine(board, i);
                            }
                        }
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }

                    [Flags]
                    enum Badges
                    {
                        None = 0,
                        Hunter = 1,
                        Herbalist = 2,
                        Courier = 4,
                        Guardian = 8,
                        Pathfinder = 16,
                    }
                    """,
                ExpectedOutput = "THE QUEST BOARD\n1. [Open] Wolves at the mill (Kill) - 15 gold, 120 XP\n2. [Open] Herbs for the healer (Gather) - 8 gold, 90 XP\n3. [Open] A letter for the ferryman (Deliver) - 5 gold, 60 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\n5. [Open] The pilgrim's road (Escort) - 20 gold, 150 XP\n6. [Open] The drowned tower (Explore) - 10 gold, 100 XP\nCommand?\nYou take: Wolves at the mill\nCommand?\nYou take: Herbs for the healer\nCommand?\nThat quest isn't open.\nCommand?\nQuest complete: Herbs for the healer! +8 gold, +90 XP\nCommand?\nYou haven't taken that quest.\nCommand?\n1. [Taken] Wolves at the mill (Kill) - 15 gold, 120 XP\n4. [Open] Bandits on the ridge (Kill) - 15 gold, 120 XP\nCommand?\nThere's no quest type called dragons.\nCommand?\nThere's no quest 9.\nCommand?\nQuest complete: Wolves at the mill! +15 gold, +120 XP\nCommand?\nBadges: Hunter, Herbalist\nCommand?\nUnknown command.\nCommand?\nBoard: 4 open, 0 taken, 2 done\nGold earned: 23\nXP earned: 210\nBadges: Hunter, Herbalist",
                Input = ["take 1", "take 2", "take 1", "done 2", "done 3", "show kill", "show dragons", "take 9", "done 1", "badges", "dance", "quit"],
                MustContain = ["(int Open, int Taken, int Done) Count(", "switch ("],
                MustNotContain = ["4 open"],
                Hint = "Start with (int Open, int Taken, int Done) counts = (0, 0, 0); and, in a foreach over the board, switch (quest.State) with a case for each state that adds 1 to the right count.",
                Solution = """
                    (string Title, QuestType Type, QuestState State)[] quests =
                    [
                        ("Wolves at the mill", QuestType.Kill, QuestState.Open),
                        ("Herbs for the healer", QuestType.Gather, QuestState.Open),
                        ("A letter for the ferryman", QuestType.Deliver, QuestState.Open),
                        ("Bandits on the ridge", QuestType.Kill, QuestState.Open),
                        ("The pilgrim's road", QuestType.Escort, QuestState.Open),
                        ("The drowned tower", QuestType.Explore, QuestState.Open),
                    ];

                    int gold = 0;
                    int xp = 0;
                    Badges badges = Badges.None;

                    Console.WriteLine("THE QUEST BOARD");
                    ShowBoard(quests);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        var (verb, argument) = ParseCommand(Console.ReadLine() ?? "quit");

                        if (verb == "quit")
                        {
                            break;
                        }
                        else if (verb == "board")
                        {
                            ShowBoard(quests);
                        }
                        else if (verb == "show")
                        {
                            ShowType(quests, argument);
                        }
                        else if (verb == "take")
                        {
                            Take(quests, argument);
                        }
                        else if (verb == "done")
                        {
                            var (questGold, questXp, badge) = Complete(quests, argument);
                            (gold, xp) = (gold + questGold, xp + questXp);
                            badges |= badge;
                        }
                        else if (verb == "badges")
                        {
                            Console.WriteLine($"Badges: {badges}");
                        }
                        else
                        {
                            Console.WriteLine("Unknown command.");
                        }
                    }

                    var (open, taken, done) = Count(quests);
                    Console.WriteLine($"Board: {open} open, {taken} taken, {done} done");
                    Console.WriteLine($"Gold earned: {gold}");
                    Console.WriteLine($"XP earned: {xp}");
                    Console.WriteLine($"Badges: {badges}");

                    void ShowBoard((string Title, QuestType Type, QuestState State)[] board)
                    {
                        for (int i = 0; i < board.Length; i++)
                        {
                            ShowLine(board, i);
                        }
                    }

                    void ShowLine((string Title, QuestType Type, QuestState State)[] board, int index)
                    {
                        var (title, type, state) = board[index];
                        var (questGold, questXp) = Reward(type);
                        Console.WriteLine($"{index + 1}. [{state}] {title} ({type}) - {questGold} gold, {questXp} XP");
                    }

                    (int Gold, int Xp) Reward(QuestType type) => type switch
                    {
                        QuestType.Kill => (15, 120),
                        QuestType.Gather => (8, 90),
                        QuestType.Deliver => (5, 60),
                        QuestType.Escort => (20, 150),
                        QuestType.Explore => (10, 100),
                        _ => (0, 0),
                    };

                    (string Verb, string Argument) ParseCommand(string line)
                    {
                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        string verb = words.Length > 0 ? words[0].ToLower() : "";
                        string argument = words.Length > 1 ? words[1] : "";
                        return (verb, argument);
                    }

                    (bool Found, int Index) FindQuest(string number, int count)
                    {
                        bool found = int.TryParse(number, out int position) && position >= 1 && position <= count;
                        if (!found)
                        {
                            Console.WriteLine($"There's no quest {number}.");
                        }
                        return (found, position - 1);
                    }

                    void Take((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return;
                        }

                        if (board[index].State != QuestState.Open)
                        {
                            Console.WriteLine("That quest isn't open.");
                            return;
                        }

                        board[index].State = QuestState.Taken;
                        Console.WriteLine($"You take: {board[index].Title}");
                    }

                    (int Gold, int Xp, Badges Badge) Complete((string Title, QuestType Type, QuestState State)[] board, string number)
                    {
                        var (found, index) = FindQuest(number, board.Length);
                        if (!found)
                        {
                            return (0, 0, Badges.None);
                        }

                        if (board[index].State != QuestState.Taken)
                        {
                            Console.WriteLine("You haven't taken that quest.");
                            return (0, 0, Badges.None);
                        }

                        board[index].State = QuestState.Done;
                        var (questGold, questXp) = Reward(board[index].Type);
                        Console.WriteLine($"Quest complete: {board[index].Title}! +{questGold} gold, +{questXp} XP");
                        return (questGold, questXp, BadgeFor(board[index].Type));
                    }

                    Badges BadgeFor(QuestType type) => type switch
                    {
                        QuestType.Kill => Badges.Hunter,
                        QuestType.Gather => Badges.Herbalist,
                        QuestType.Deliver => Badges.Courier,
                        QuestType.Escort => Badges.Guardian,
                        QuestType.Explore => Badges.Pathfinder,
                        _ => Badges.None,
                    };

                    void ShowType((string Title, QuestType Type, QuestState State)[] board, string typeName)
                    {
                        if (!Enum.TryParse(typeName, ignoreCase: true, out QuestType wanted) || !Enum.IsDefined(wanted))
                        {
                            Console.WriteLine($"There's no quest type called {typeName}.");
                            return;
                        }

                        for (int i = 0; i < board.Length; i++)
                        {
                            if (board[i].Type == wanted)
                            {
                                ShowLine(board, i);
                            }
                        }
                    }

                    (int Open, int Taken, int Done) Count((string Title, QuestType Type, QuestState State)[] board)
                    {
                        (int Open, int Taken, int Done) counts = (0, 0, 0);
                        foreach (var quest in board)
                        {
                            switch (quest.State)
                            {
                                case QuestState.Open:
                                    counts.Open++;
                                    break;
                                case QuestState.Taken:
                                    counts.Taken++;
                                    break;
                                case QuestState.Done:
                                    counts.Done++;
                                    break;
                            }
                        }
                        return counts;
                    }

                    enum QuestType
                    {
                        Kill,
                        Gather,
                        Deliver,
                        Escort,
                        Explore,
                    }

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }

                    [Flags]
                    enum Badges
                    {
                        None = 0,
                        Hunter = 1,
                        Herbalist = 2,
                        Courier = 4,
                        Guardian = 8,
                        Pathfinder = 16,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.16.8.d1",
                Prompt = """
                    This should take quest 2, but the board still says it's open: it prints `Herbs for the healer: Open`. Fix it so it prints:

                    ```text
                    Herbs for the healer: Taken
                    ```
                    """,
                BrokenCode = """
                    (string Title, QuestState State)[] board = [("Wolves at the mill", QuestState.Open), ("Herbs for the healer", QuestState.Open)];

                    var quest = board[1];
                    quest.State = QuestState.Taken;
                    Console.WriteLine($"{board[1].Title}: {board[1].State}");

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
                ExpectedOutput = "Herbs for the healer: Taken",
                Hint = "var quest = board[1]; copies the tuple, like an int. Change the element in the array itself.",
                Solution = """
                    (string Title, QuestState State)[] board = [("Wolves at the mill", QuestState.Open), ("Herbs for the healer", QuestState.Open)];

                    board[1].State = QuestState.Taken;
                    Console.WriteLine($"{board[1].Title}: {board[1].State}");

                    enum QuestState
                    {
                        Open,
                        Taken,
                        Done,
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.16.8.d2",
                Prompt = """
                    The player has earned two badges, but this prints `Badges: Courier`, as if the first had been lost. Fix it so it prints:

                    ```text
                    Badges: Hunter, Courier
                    ```
                    """,
                BrokenCode = """
                    Badges badges = Badges.None;
                    Badges[] earned = [Badges.Hunter, Badges.Courier];

                    foreach (Badges badge in earned)
                    {
                        badges = badge;
                    }
                    Console.WriteLine($"Badges: {badges}");

                    [Flags]
                    enum Badges
                    {
                        None = 0,
                        Hunter = 1,
                        Herbalist = 2,
                        Courier = 4,
                    }
                    """,
                ExpectedOutput = "Badges: Hunter, Courier",
                Hint = "= replaces every flag with the new one. Which operator switches a flag on and keeps the others?",
                Solution = """
                    Badges badges = Badges.None;
                    Badges[] earned = [Badges.Hunter, Badges.Courier];

                    foreach (Badges badge in earned)
                    {
                        badges |= badge;
                    }
                    Console.WriteLine($"Badges: {badges}");

                    [Flags]
                    enum Badges
                    {
                        None = 0,
                        Hunter = 1,
                        Herbalist = 2,
                        Courier = 4,
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is a quest's state an enum rather than a string?",
                null,
                ["It's one of a fixed list, so a misspelt state can't compile and a switch can check every value", "Strings can't be stored in tuples", "Enums take up more room, which makes them safer", "A string can't be compared with =="],
                0,
                "Open, Taken and Done are the only states a quest can be in: exactly what an enum is for."),
            new QuizQuestion(
                "Why are the badges a flags enum?",
                null,
                ["A player can hold several badges at once", "There are exactly five of them", "Flags enums print faster", "Each badge needs a price"],
                0,
                "Badges combine: a player can be a Hunter and a Herbalist. One flags value holds them all, and |= adds another."),
            new QuizQuestion(
                "Why does a change made by Take show up in the program's own board?",
                null,
                ["An array is shared, and board[index].State changes the element inside it", "Tuples are always shared", "Take makes a new board and swaps it in", "Methods can change any variable in the program"],
                0,
                "The method is handed the same array, not a copy. Changing an element through its index changes the array everyone shares."),
            new QuizQuestion(
                "What does FindQuest give back when the player types take x?",
                null,
                ["(False, -1), after printing There's no quest x.", "(True, 0)", "Nothing: the program stops with an exception", "(False, 0), without printing anything"],
                0,
                "int.TryParse fails on x and sets position to 0, so found is false and the index is -1. FindQuest says so before giving back."),
            new QuizQuestion(
                "The quest's tuple type is written in six method headers. What does that suggest?",
                null,
                ["A quest deserves a type of its own, which Part 2 makes possible", "The tuple needs more values", "The six methods should be one method", "Nothing: that's how tuples are meant to be used"],
                0,
                "A group of values used in many places is the sign lesson 1.16.7 described. In Part 2, Quest becomes a class."),
        ],
        RecapCards =
        [
            new RecapCard("1.16.8.c1", "How does the quest board keep a quest's details together?", "Each quest is one row in an array of (string Title, QuestType Type, QuestState State) tuples."),
            new RecapCard("1.16.8.c2", "How does Take change a quest's state on the board?", "board[index].State = QuestState.Taken; changes the element inside the array, which the caller shares."),
            new RecapCard("1.16.8.c3", "How are a quest's gold and XP added to the totals in one statement?", "With a deconstruction into the existing variables: (gold, xp) = (gold + questGold, xp + questXp);"),
            new RecapCard("1.16.8.c4", "Why is Badges a flags enum?", "A player can earn several badges, so one value holds them all, and badges |= badge adds one."),
        ],
    };
}
