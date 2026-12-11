namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.18, Modelling choices with types: values that are always exactly one of a few kinds, each with its own data.
/// It builds the idea from classes, writes the kinds as records, switches over them, uses them for results and errors,
/// and chooses between enums, class families and record cases, for someone who has just finished unit 2.17's patterns.
/// </summary>
internal static class Unit_2_18
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        OneOfSeveralKinds(),
        RecordsAsCases(),
        SwitchingOverCases(),
        ResultsAndErrors(),
        EnumsInheritanceOrRecordCases(),
        ProjectTheLootResult(),
    ];

    private static LessonContent OneOfSeveralKinds() => new()
    {
        LessonId = "2.18.1",
        Concept = """
            Some values come in a few different kinds, and each kind carries different information. When a hero swings at a wolf, the outcome is one of three things: a miss, with nothing more to say; a hit, with the damage it did; or a critical hit, with its damage and an effect, such as `stunned`. Loot is the same: nothing at all, some coins, or an item with a name.

            **One class with everything.** The first idea most people have is one class with a property for every kind, and a string saying which kind it is:

            ```
            class Outcome
            {
                public string Kind { get; init; } = "";   // "miss", "hit" or "critical"
                public int Damage { get; init; }          // for hits and criticals
                public string Effect { get; init; } = ""; // for criticals only
            }
            ```

            It works, but the rules live in your head instead of in the code:

            - A miss still has a Damage. It's 0, which looks just like a real number.
            - Nothing stops a critical with no effect, or a kind spelt `"hti"`.
            - Every piece of code that reads an outcome has to remember which properties go with which kind.

            **A type for each kind.** Instead, give each kind a class of its own, holding only its own data, and derive them all from one abstract base class:

            ```
            abstract class Outcome
            {
            }

            class Miss : Outcome
            {
            }

            class Hit(int damage) : Outcome
            {
                public int Damage { get; } = damage;
            }

            class Critical(int damage, string effect) : Outcome
            {
                public int Damage { get; } = damage;
                public string Effect { get; } = effect;
            }
            ```

            **Piece by piece:**

            - Outcome is abstract (lesson 2.8.7), so there's no such thing as a plain outcome: every one is a Miss, a Hit or a Critical.
            - Each derived class holds exactly its own kind's data. A miss has no Damage to misread, and a critical can't be made without an effect, because its constructor asks for one.
            - Variables, parameters and return types use the base type, Outcome, so one variable can hold any of the kinds.

            **Which kind is it?** Ask with type patterns, as in lesson 2.9.4:

            ```
            Outcome swing = new Critical(18, "stunned");

            string line = swing switch
            {
                Miss => "You miss.",
                Hit hit => $"You hit for {hit.Damage}.",
                Critical critical => $"Critical! {critical.Damage} damage, and the wolf is {critical.Effect}.",
                _ => "",
            };
            Console.WriteLine(line);
            ```

            ```text
            Critical! 18 damage, and the wolf is stunned.
            ```

            Each arm names a kind, and only inside that arm can you use that kind's data: `critical.Effect` exists only in the Critical arm. Lesson 2.18.3 looks closely at switches like this one, and at why the `_` arm is there.

            **Making one.** A method that works out an outcome hands back the base type, so it can return whichever kind it decides on:

            ```
            Outcome Swing(int roll)
            {
                if (roll == 1)
                {
                    return new Miss();
                }

                return new Hit(roll);
            }
            ```

            **The name.** A type like Outcome, whose value is always exactly one of a fixed set of kinds, each with its own data, is called a **discriminated union**, and each kind is one of its cases. "Union" because it joins several kinds into one type; "discriminated" because you can always tell which case a value is. Some languages have a keyword for them. C# 14 doesn't, so you build one from an abstract base type with a derived type for each case, as above. Newer C# adds a shorter way, which unit 14.8 shows.

            Think of the parcel counter at a coaching inn. A parcel is a letter, a crate or a cask. A letter needs only an address, a crate its weight as well, and a cask what's inside it. One form with a space for everything would leave most spaces empty, and sooner or later someone would fill in the wrong one. So each kind of parcel gets its own slip, with only the spaces it needs.

            **The rules:**

            1. Make an abstract base class for the value.
            2. Make one derived class for each case, holding only that case's data, set by its constructor.
            3. Use the base type wherever any case could turn up: variables, arrays, parameters and return types.
            4. To use a case's data, first find out which case it is, with a type pattern.

            **Common mistakes:**

            - Forgetting abstract on the base class. Then `new Outcome()` makes an outcome that's none of the cases. With abstract, it's **CS0144**, Cannot create an instance of the abstract type or interface 'Outcome'.
            - Reading a case's data through the base type: `swing.Damage` is **CS1061**, 'Outcome' does not contain a definition for 'Damage'. Only hits and criticals have damage, so check the case first.
            - Moving a property up to the base class because some cases have it. That brings back every problem of one class with everything.
            """,
        UnderTheHood = """
            How does the program know which case it has? Every object on the heap carries a note of its own type, its runtime type (lesson 2.9.3), and a type pattern reads that note. Some languages store a hidden number in each union value, called a tag, that says which case it is. In C#, the object's own type is the tag, so there's nothing extra to keep in step.

            A variable of type Outcome holds a reference (lesson 2.5.1), so it's the same size whichever case it refers to. Each case's object holds only its own data: a Miss holds nothing of its own, a Hit holds one int, and a Critical holds an int and a reference to its string. With one class holding everything, every outcome carries every property, whether it means anything or not.

            A Critical isn't a Hit. They're separate classes that share a base, so `swing is Hit` is false for a critical, however much damage it did. If both should count as hits somewhere, say so in that place, with an arm or a condition for each.
            """,
        Words =
        [
            new GlossaryWord("discriminated union", "A type whose value is always exactly one of a fixed set of cases, each case holding its own data."),
        ],
        Examples =
        [
            new WorkedExample(
                "Open or locked",
                """
                Door[] doors = [new Open(), new Locked("iron key")];

                foreach (Door door in doors)
                {
                    string text = door switch
                    {
                        Open => "The door swings open.",
                        Locked locked => $"Locked. You need the {locked.Key}.",
                        _ => "",
                    };
                    Console.WriteLine(text);
                }

                abstract class Door
                {
                }

                class Open : Door
                {
                }

                class Locked(string key) : Door
                {
                    public string Key { get; } = key;
                }
                """,
                """
                This prints:

                ```text
                The door swings open.
                Locked. You need the iron key.
                ```

                The smallest union there is: two cases. An open door has nothing more to say, so Open holds nothing. A locked door needs a key, so Locked holds the key's name, and its constructor won't make a locked door without one.

                The array is a `Door[]`, so it can hold both cases. In the switch, `Open =>` checks the type and needs no name, because there's no data to use. `Locked locked =>` checks the type and names it, so the arm can read `locked.Key`.

                **Try this:** add a third case, `Barred`, with an int `Strength`, and an arm that prints `Barred. It would take strength 12 to break.` for `new Barred(12)`.
                """),
            new WorkedExample(
                "Three kinds of swing",
                """
                Outcome[] swings = [new Hit(9), new Miss(), new Critical(18, "stunned"), new Hit(4)];

                foreach (Outcome swing in swings)
                {
                    string line = swing switch
                    {
                        Miss => "You miss.",
                        Hit hit => $"You hit for {hit.Damage}.",
                        Critical critical => $"Critical! {critical.Damage} damage, and the wolf is {critical.Effect}.",
                        _ => "",
                    };
                    Console.WriteLine(line);
                }

                abstract class Outcome
                {
                }

                class Miss : Outcome
                {
                }

                class Hit(int damage) : Outcome
                {
                    public int Damage { get; } = damage;
                }

                class Critical(int damage, string effect) : Outcome
                {
                    public int Damage { get; } = damage;
                    public string Effect { get; } = effect;
                }
                """,
                """
                This prints:

                ```text
                You hit for 9.
                You miss.
                Critical! 18 damage, and the wolf is stunned.
                You hit for 4.
                ```

                The array holds four outcomes of three kinds. Each time round the loop, the switch finds the arm for the case in swing, and that arm reads only the data its case has.

                Compare it with one class holding everything. Here there's no Kind string to misspell, no Damage on a miss, and no way to make a critical without its effect.

                **Try this:** add `new Critical(25, "knocked down")` to the end of the array. One new line appears, and nothing else needs to change.
                """),
            new WorkedExample(
                "Counting the loot",
                """
                Drop[] drops = [new Coins(12), new NoDrop(), new Item("wolf pelt"), new Coins(5)];
                int gold = 0;

                foreach (Drop drop in drops)
                {
                    if (drop is Coins coins)
                    {
                        gold += coins.Gold;
                        Console.WriteLine($"{coins.Gold} gold");
                    }
                    else if (drop is Item item)
                    {
                        Console.WriteLine($"A {item.Name}");
                    }
                    else
                    {
                        Console.WriteLine("Nothing");
                    }
                }

                Console.WriteLine($"Gold found: {gold}");

                abstract class Drop
                {
                }

                class NoDrop : Drop
                {
                }

                class Coins(int gold) : Drop
                {
                    public int Gold { get; } = gold;
                }

                class Item(string name) : Drop
                {
                    public string Name { get; } = name;
                }
                """,
                """
                This prints:

                ```text
                12 gold
                Nothing
                A wolf pelt
                5 gold
                Gold found: 17
                ```

                A loot drop is nothing, some coins or an item. When each case needs to do something, rather than pick a value, if statements with type patterns work as well as a switch: `drop is Coins coins` checks the case and names it, so the block can add `coins.Gold` to the total.

                The last else catches the only case left, NoDrop.

                **Try this:** count the items as well, and print `Items found: 1` at the end.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Outcome swing = new Critical(20, "dazed");

                if (swing is Hit hit)
                {
                    Console.WriteLine($"Hit for {hit.Damage}");
                }
                else
                {
                    Console.WriteLine("Not a hit");
                }

                abstract class Outcome
                {
                }

                class Hit(int damage) : Outcome
                {
                    public int Damage { get; } = damage;
                }

                class Critical(int damage, string effect) : Outcome
                {
                    public int Damage { get; } = damage;
                    public string Effect { get; } = effect;
                }
                """,
                "What does this print?",
                ["Not a hit", "Hit for 20", "Hit for 0", "Error CS1061: Critical has no Damage"],
                0,
                "Critical and Hit are separate classes that share a base. A critical isn't a Hit, so the type pattern is false, whatever its damage."),
            new PredictQuestion(
                """
                Outcome swing = new Miss();
                Console.WriteLine(swing.Damage);

                abstract class Outcome
                {
                }

                class Miss : Outcome
                {
                }

                class Hit(int damage) : Outcome
                {
                    public int Damage { get; } = damage;
                }
                """,
                "What happens?",
                ["Error CS1061: Outcome has no Damage", "It prints 0", "It prints nothing", "It stops with a NullReferenceException"],
                0,
                "swing is declared as an Outcome, and Outcome has no Damage: only Hit does. The compiler refuses, which is the point: a miss can't be mistaken for a hit of 0."),
            new PredictQuestion(
                """
                Door[] doors = [new Locked("brass key"), new Open(), new Locked("bone key")];
                int locked = 0;

                foreach (Door door in doors)
                {
                    if (door is Locked)
                    {
                        locked++;
                    }
                }

                Console.WriteLine(locked);

                abstract class Door
                {
                }

                class Open : Door
                {
                }

                class Locked(string key) : Door
                {
                    public string Key { get; } = key;
                }
                """,
                "What does this print?",
                ["2", "3", "1", "0"],
                0,
                "Two of the three doors are Locked, whichever key they need. `door is Locked` only asks about the case."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.18.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first union",
                Prompt = """
                    A chest is either empty or holds some gold. Write an abstract class `Chest`, a class `EmptyChest` derived from it with nothing inside, and a class `GoldChest` derived from it with an int property `Gold`, set by its constructor.

                    Make an array holding an empty chest and a chest of 25 gold, and use a switch to print a line for each:

                    ```text
                    The chest is empty.
                    The chest holds 25 gold.
                    ```
                    """,
                ExpectedOutput = "The chest is empty.\nThe chest holds 25 gold.",
                MustContain = ["abstract class Chest", "class EmptyChest : Chest", "class GoldChest", "switch"],
                MustNotContain = ["holds 25"],
                Hint = "Copy the shape of the first example, with Chest in place of Door. The GoldChest arm needs a name, such as GoldChest full, so it can read full.Gold.",
                Solution = """
                    Chest[] chests = [new EmptyChest(), new GoldChest(25)];

                    foreach (Chest chest in chests)
                    {
                        string text = chest switch
                        {
                            EmptyChest => "The chest is empty.",
                            GoldChest full => $"The chest holds {full.Gold} gold.",
                            _ => "",
                        };
                        Console.WriteLine(text);
                    }

                    abstract class Chest
                    {
                    }

                    class EmptyChest : Chest
                    {
                    }

                    class GoldChest(int gold) : Chest
                    {
                        public int Gold { get; } = gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.18.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Add a case",
                Prompt = """
                    This union has a miss and a hit. Add a third case, `Critical`, derived from Outcome, with an int `Damage` and a string `Effect`, both set by its constructor. Add `new Critical(22, "stunned")` to the end of the array, and an arm for it, so the program prints:

                    ```text
                    You hit for 9.
                    You miss.
                    Critical! 22 damage, and the wolf is stunned.
                    ```
                    """,
                StarterCode = """
                    Outcome[] swings = [new Hit(9), new Miss()];

                    foreach (Outcome swing in swings)
                    {
                        string line = swing switch
                        {
                            Miss => "You miss.",
                            Hit hit => $"You hit for {hit.Damage}.",
                            _ => "",
                        };
                        Console.WriteLine(line);
                    }

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }
                    """,
                ExpectedOutput = "You hit for 9.\nYou miss.\nCritical! 22 damage, and the wolf is stunned.",
                MustContain = ["class Critical", "new Critical(22, \"stunned\")"],
                MustNotContain = ["22 damage", "is stunned"],
                Hint = "Critical looks like Hit with a second parameter and a second property. Its arm goes above the _ arm and names it, as in Critical critical, so it can read both values.",
                Solution = """
                    Outcome[] swings = [new Hit(9), new Miss(), new Critical(22, "stunned")];

                    foreach (Outcome swing in swings)
                    {
                        string line = swing switch
                        {
                            Miss => "You miss.",
                            Hit hit => $"You hit for {hit.Damage}.",
                            Critical critical => $"Critical! {critical.Damage} damage, and the wolf is {critical.Effect}.",
                            _ => "",
                        };
                        Console.WriteLine(line);
                    }

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }

                    class Critical(int damage, string effect) : Outcome
                    {
                        public int Damage { get; } = damage;
                        public string Effect { get; } = effect;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.18.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Counting the damage",
                Prompt = """
                    Write a union for a swing with two cases: `Miss`, with nothing inside, and `Hit`, with an int `Damage`. Put these swings in an array: a hit for 7, a miss, a hit for 12, a miss and a hit for 5. Loop over them, counting the hits and the misses and adding up the damage, then print:

                    ```text
                    Hits: 3, misses: 2
                    Total damage: 24
                    ```
                    """,
                ExpectedOutput = "Hits: 3, misses: 2\nTotal damage: 24",
                MustContain = ["abstract class Outcome", "is Hit"],
                MustNotContain = ["24", "Hits: 3"],
                Hint = "In the loop, if (swing is Hit hit) adds 1 to the hits and hit.Damage to the total; else adds 1 to the misses.",
                Solution = """
                    Outcome[] swings = [new Hit(7), new Miss(), new Hit(12), new Miss(), new Hit(5)];
                    int hits = 0;
                    int misses = 0;
                    int total = 0;

                    foreach (Outcome swing in swings)
                    {
                        if (swing is Hit hit)
                        {
                            hits++;
                            total += hit.Damage;
                        }
                        else
                        {
                            misses++;
                        }
                    }

                    Console.WriteLine($"Hits: {hits}, misses: {misses}");
                    Console.WriteLine($"Total damage: {total}");

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.18.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A method that picks the case",
                Prompt = """
                    Write the swing union with three cases: `Miss`; `Hit`, with an int `Damage`; and `Critical`, with an int `Damage` and a string `Effect`. Then write two methods:

                    - `Outcome Swing(int roll)`, which hands back a miss for a roll of 1, a critical for 30 damage that leaves the wolf `stunned` for a roll of 20, and otherwise a hit for the roll itself.
                    - `string Describe(Outcome swing)`, which gives the line for a swing, as in this lesson's examples.

                    Use them for the rolls 1, 14 and 20:

                    ```text
                    Roll 1: You miss.
                    Roll 14: You hit for 14.
                    Roll 20: Critical! 30 damage, and the wolf is stunned.
                    ```
                    """,
                ExpectedOutput = "Roll 1: You miss.\nRoll 14: You hit for 14.\nRoll 20: Critical! 30 damage, and the wolf is stunned.",
                MustContain = ["Outcome Swing(int roll)", "string Describe(Outcome swing)", "return new Miss()"],
                MustNotContain = ["for 14", "30 damage"],
                Hint = "Swing is the Making one method from the Concept, with one more if for a roll of 20. Describe can be one line with => and a switch. Loop over the array [1, 14, 20], printing $\"Roll {roll}: {Describe(Swing(roll))}\".",
                Solution = """
                    int[] rolls = [1, 14, 20];

                    foreach (int roll in rolls)
                    {
                        Console.WriteLine($"Roll {roll}: {Describe(Swing(roll))}");
                    }

                    Outcome Swing(int roll)
                    {
                        if (roll == 1)
                        {
                            return new Miss();
                        }

                        if (roll == 20)
                        {
                            return new Critical(30, "stunned");
                        }

                        return new Hit(roll);
                    }

                    string Describe(Outcome swing) => swing switch
                    {
                        Miss => "You miss.",
                        Hit hit => $"You hit for {hit.Damage}.",
                        Critical critical => $"Critical! {critical.Damage} damage, and the wolf is {critical.Effect}.",
                        _ => "",
                    };

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }

                    class Critical(int damage, string effect) : Outcome
                    {
                        public int Damage { get; } = damage;
                        public string Effect { get; } = effect;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.18.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: behind the door",
                Prompt = """
                    Without looking back, write a union for what a hero finds behind a door: an abstract class `Room`, with three cases derived from it: `Nothing`; `Treasure`, with an int `Gold`; and `Monster`, with a string `Name` and an int `Health`.

                    Put three rooms in an array: nothing, a treasure of 40 gold, and a cave troll with 85 health. Print a line for each:

                    ```text
                    An empty room.
                    Treasure! 40 gold.
                    A cave troll blocks the way (85 health).
                    ```
                    """,
                ExpectedOutput = "An empty room.\nTreasure! 40 gold.\nA cave troll blocks the way (85 health).",
                MustContain = ["abstract class", ": Room", "class Nothing", "class Treasure", "class Monster"],
                MustNotContain = ["40 gold", "85 health", "A cave troll"],
                Hint = "Monster's constructor takes two values and its body has two properties. In the switch, Monster monster => $\"A {monster.Name} blocks the way ({monster.Health} health).\"",
                Solution = """
                    Room[] rooms = [new Nothing(), new Treasure(40), new Monster("cave troll", 85)];

                    foreach (Room room in rooms)
                    {
                        string text = room switch
                        {
                            Nothing => "An empty room.",
                            Treasure treasure => $"Treasure! {treasure.Gold} gold.",
                            Monster monster => $"A {monster.Name} blocks the way ({monster.Health} health).",
                            _ => "",
                        };
                        Console.WriteLine(text);
                    }

                    abstract class Room
                    {
                    }

                    class Nothing : Room
                    {
                    }

                    class Treasure(int gold) : Room
                    {
                        public int Gold { get; } = gold;
                    }

                    class Monster(string name, int health) : Room
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.18.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One class with everything",
                Prompt = """
                    This program keeps every outcome in one class, with a Kind string. Rewrite it as a union: an abstract class `Outcome` with a class for each case, `Miss`, `Hit` and `Critical`, each holding only its own data. Leave out Kind altogether. The output stays the same:

                    ```text
                    You hit for 8.
                    You miss.
                    Critical! 20 damage, and the wolf is dazed.
                    ```
                    """,
                StarterCode = """
                    Outcome[] swings =
                    [
                        new Outcome { Kind = "hit", Damage = 8 },
                        new Outcome { Kind = "miss" },
                        new Outcome { Kind = "critical", Damage = 20, Effect = "dazed" },
                    ];

                    foreach (Outcome swing in swings)
                    {
                        if (swing.Kind == "miss")
                        {
                            Console.WriteLine("You miss.");
                        }
                        else if (swing.Kind == "hit")
                        {
                            Console.WriteLine($"You hit for {swing.Damage}.");
                        }
                        else
                        {
                            Console.WriteLine($"Critical! {swing.Damage} damage, and the wolf is {swing.Effect}.");
                        }
                    }

                    class Outcome
                    {
                        public string Kind { get; init; } = "";
                        public int Damage { get; init; }
                        public string Effect { get; init; } = "";
                    }
                    """,
                ExpectedOutput = "You hit for 8.\nYou miss.\nCritical! 20 damage, and the wolf is dazed.",
                MustContain = ["abstract class Outcome", "class Miss : Outcome", "new Critical(20, \"dazed\")"],
                MustNotContain = ["Kind"],
                Hint = "The array becomes [new Hit(8), new Miss(), new Critical(20, \"dazed\")]. The if and else if chain becomes a switch with an arm for each case.",
                Solution = """
                    Outcome[] swings = [new Hit(8), new Miss(), new Critical(20, "dazed")];

                    foreach (Outcome swing in swings)
                    {
                        string line = swing switch
                        {
                            Miss => "You miss.",
                            Hit hit => $"You hit for {hit.Damage}.",
                            Critical critical => $"Critical! {critical.Damage} damage, and the wolf is {critical.Effect}.",
                            _ => "",
                        };
                        Console.WriteLine(line);
                    }

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }

                    class Critical(int damage, string effect) : Outcome
                    {
                        public int Damage { get; } = damage;
                        public string Effect { get; } = effect;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.18.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The quest journal",
                Prompt = """
                    A quest in the journal is in one of three states. Write a union for it: `NotStarted`, with nothing inside; `InProgress`, with an int `Done` and an int `Needed`; and `Finished`, with an int `Reward` in gold. Write a method `string Describe(QuestState state)` for the journal's line, and use it on three quests:

                    ```text
                    Wolf pelts: not started.
                    Wolf pelts: 2 of 5 done.
                    Wolf pelts: finished, 30 gold earned.
                    ```
                    """,
                ExpectedOutput = "Wolf pelts: not started.\nWolf pelts: 2 of 5 done.\nWolf pelts: finished, 30 gold earned.",
                MustContain = ["abstract class QuestState", "string Describe(QuestState state)", "new InProgress(2, 5)", "new Finished(30)"],
                MustNotContain = ["2 of 5", "30 gold"],
                Hint = "Each line starts with \"Wolf pelts: \", so the loop can print that before Describe(state). The InProgress arm reads two properties: $\"{progress.Done} of {progress.Needed} done.\"",
                Solution = """
                    QuestState[] states = [new NotStarted(), new InProgress(2, 5), new Finished(30)];

                    foreach (QuestState state in states)
                    {
                        Console.WriteLine($"Wolf pelts: {Describe(state)}");
                    }

                    string Describe(QuestState state) => state switch
                    {
                        NotStarted => "not started.",
                        InProgress progress => $"{progress.Done} of {progress.Needed} done.",
                        Finished finished => $"finished, {finished.Reward} gold earned.",
                        _ => "",
                    };

                    abstract class QuestState
                    {
                    }

                    class NotStarted : QuestState
                    {
                    }

                    class InProgress(int done, int needed) : QuestState
                    {
                        public int Done { get; } = done;
                        public int Needed { get; } = needed;
                    }

                    class Finished(int reward) : QuestState
                    {
                        public int Reward { get; } = reward;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.18.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The duel",
                Prompt = """
                    A wolf has 40 health. Write the swing union with `Miss`, `Hit` (an int `Damage`) and `Critical` (an int `Damage` and a string `Effect`), and three methods:

                    - `Outcome Swing(int roll)`: a miss for a roll of 1, a critical for 25 damage that leaves the wolf `staggered` for a roll of 20, and otherwise a hit for the roll.
                    - `int DamageOf(Outcome swing)`: the damage a swing does, 0 for a miss.
                    - `string Describe(Outcome swing)`: the line for a swing, as in this lesson.

                    Swing with the rolls 7, 1, 20 and 12. After each swing, take its damage from the wolf's health, never going below 0, and print the line and the health left. When the wolf reaches 0, print `The wolf falls.` and stop:

                    ```text
                    You hit for 7. Wolf health: 33
                    You miss. Wolf health: 33
                    Critical! 25 damage, and the wolf is staggered. Wolf health: 8
                    You hit for 12. Wolf health: 0
                    The wolf falls.
                    ```
                    """,
                ExpectedOutput = "You hit for 7. Wolf health: 33\nYou miss. Wolf health: 33\nCritical! 25 damage, and the wolf is staggered. Wolf health: 8\nYou hit for 12. Wolf health: 0\nThe wolf falls.",
                MustContain = ["Outcome Swing(int roll)", "int DamageOf(Outcome swing)", "string Describe(Outcome swing)", "abstract class Outcome"],
                MustNotContain = ["health: 33", "health: 8", "health: 0"],
                Hint = "Math.Max(0, health - DamageOf(swing)) keeps the health from going below 0. DamageOf is a switch with an arm for Hit and one for Critical, and _ => 0 for everything else. Use break once the health is 0.",
                Solution = """
                    int health = 40;
                    int[] rolls = [7, 1, 20, 12];

                    foreach (int roll in rolls)
                    {
                        Outcome swing = Swing(roll);
                        health = Math.Max(0, health - DamageOf(swing));
                        Console.WriteLine($"{Describe(swing)} Wolf health: {health}");
                        if (health == 0)
                        {
                            Console.WriteLine("The wolf falls.");
                            break;
                        }
                    }

                    Outcome Swing(int roll)
                    {
                        if (roll == 1)
                        {
                            return new Miss();
                        }

                        if (roll == 20)
                        {
                            return new Critical(25, "staggered");
                        }

                        return new Hit(roll);
                    }

                    int DamageOf(Outcome swing) => swing switch
                    {
                        Hit hit => hit.Damage,
                        Critical critical => critical.Damage,
                        _ => 0,
                    };

                    string Describe(Outcome swing) => swing switch
                    {
                        Miss => "You miss.",
                        Hit hit => $"You hit for {hit.Damage}.",
                        Critical critical => $"Critical! {critical.Damage} damage, and the wolf is {critical.Effect}.",
                        _ => "",
                    };

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }

                    class Critical(int damage, string effect) : Outcome
                    {
                        public int Damage { get; } = damage;
                        public string Effect { get; } = effect;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.18.1.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1061**: 'Outcome' does not contain a definition for 'Damage'. Fix it so it adds up the damage of the hits and prints:

                    ```text
                    Total damage: 15
                    ```
                    """,
                BrokenCode = """
                    Outcome[] swings = [new Hit(6), new Miss(), new Hit(9)];
                    int total = 0;

                    foreach (Outcome swing in swings)
                    {
                        total += swing.Damage;
                    }

                    Console.WriteLine($"Total damage: {total}");

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }
                    """,
                ExpectedOutput = "Total damage: 15",
                Hint = "swing is an Outcome, and only one case has Damage. Find out which case it is first, with a type pattern that names it.",
                Solution = """
                    Outcome[] swings = [new Hit(6), new Miss(), new Hit(9)];
                    int total = 0;

                    foreach (Outcome swing in swings)
                    {
                        if (swing is Hit hit)
                        {
                            total += hit.Damage;
                        }
                    }

                    Console.WriteLine($"Total damage: {total}");

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.18.1.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS0144**: Cannot create an instance of the abstract type or interface 'Outcome'. The second swing should be a miss. Fix it so it prints:

                    ```text
                    You hit for 6.
                    You miss.
                    ```
                    """,
                BrokenCode = """
                    Outcome[] swings = [new Hit(6), new Outcome()];

                    foreach (Outcome swing in swings)
                    {
                        string line = swing switch
                        {
                            Miss => "You miss.",
                            Hit hit => $"You hit for {hit.Damage}.",
                            _ => "",
                        };
                        Console.WriteLine(line);
                    }

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }
                    """,
                ExpectedOutput = "You hit for 6.\nYou miss.",
                Hint = "There's no such thing as a plain outcome: every one is one of the cases. Which case is a miss?",
                Solution = """
                    Outcome[] swings = [new Hit(6), new Miss()];

                    foreach (Outcome swing in swings)
                    {
                        string line = swing switch
                        {
                            Miss => "You miss.",
                            Hit hit => $"You hit for {hit.Damage}.",
                            _ => "",
                        };
                        Console.WriteLine(line);
                    }

                    abstract class Outcome
                    {
                    }

                    class Miss : Outcome
                    {
                    }

                    class Hit(int damage) : Outcome
                    {
                        public int Damage { get; } = damage;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a discriminated union?",
                null,
                ["A type whose value is always exactly one of a fixed set of cases, each holding its own data", "A class that holds every property any kind could need", "An enum with a number for each value", "Two variables that refer to the same object"],
                0,
                "Each value is one case, and each case has only its own data. In C# 14 you build one from an abstract base type with a derived type for each case."),
            new QuizQuestion(
                "Why is the union's base class abstract?",
                null,
                ["So every value must be one of the cases: there's no plain Outcome", "So the cases can't hold any data", "So the switch doesn't need any arms", "Because derived classes can only come from abstract classes"],
                0,
                "With abstract, new Outcome() is error CS0144. The only outcomes that can exist are misses, hits and criticals."),
            new QuizQuestion(
                "Outcome has the cases Miss and Hit, and only Hit has Damage. What happens here?",
                "Outcome swing = new Hit(5);\nConsole.WriteLine(swing.Damage);",
                ["Error CS1061: Outcome has no Damage, so check the case first", "It prints 5", "It prints 0", "It stops with an exception"],
                0,
                "The declared type decides which members you can use (lesson 2.9.3). Through an Outcome, Damage isn't there, even when the object really is a Hit."),
            new QuizQuestion(
                "What's the main trouble with one Outcome class that has Kind, Damage and Effect?",
                null,
                ["Nothing stops properties that mean nothing for a kind, or a misspelt kind", "It can't be put in an array", "It uses too many switch expressions", "C# doesn't allow a class with three properties"],
                0,
                "A miss still has a Damage of 0, a critical can be made without an effect, and \"hti\" is a perfectly good string. A type for each case makes those mistakes impossible."),
            new QuizQuestion(
                "In the arm Hit hit => $\"You hit for {hit.Damage}.\", where can the name hit be used?",
                null,
                ["Only in that arm, where the case is known to be a Hit", "Anywhere after the switch", "In every arm of the switch", "Anywhere in the program"],
                0,
                "A type pattern's name only exists where the test is known to have passed: here, the one arm."),
        ],
        RecapCards =
        [
            new RecapCard("2.18.1.c1", "What is a discriminated union?", "A type whose value is always exactly one of a fixed set of cases, each case holding its own data, such as a miss, a hit or a critical."),
            new RecapCard("2.18.1.c2", "How do you build one in C# 14?", "An abstract base class, and one derived class for each case holding only that case's data."),
            new RecapCard("2.18.1.c3", "How do you use a case's data?", "Check the case first with a type pattern that names it, such as swing is Hit hit, then read hit.Damage."),
            new RecapCard("2.18.1.c4", "Why not one class with a Kind string?", "Properties that mean nothing for some kinds, misspelt kinds and missing data all compile. Separate cases make them impossible."),
        ],
    };

    private static LessonContent RecordsAsCases() => new()
    {
        LessonId = "2.18.2",
        Concept = """
            Lesson 2.18.1's outcome took four classes and about twenty lines, and most of them were ceremony: a constructor parameter, then a property with the same name, set from it. Each case is plain data, set once and never changed. Unit 2.12 has a tool made for exactly that: the record. Here's the same union, written with records:

            ```
            abstract record Outcome;
            sealed record Miss : Outcome;
            sealed record Hit(int Damage) : Outcome;
            sealed record Critical(int Damage, string Effect) : Outcome;
            ```

            Four lines, one for each type, and you can read the whole union at a glance.

            **Piece by piece:**

            - `abstract record Outcome;` is a record that can't be made on its own, just as an abstract class can't. It holds no data, so it has no brackets and no body: the semicolon ends it.
            - `sealed record Hit(int Damage) : Outcome;` is a positional record (lesson 2.12.2), with a Damage property, a constructor and a Deconstruct. `: Outcome` derives it from Outcome, exactly as a class derives from its base class.
            - `sealed` (lesson 2.8.8) means nothing can derive from Hit. A case is one kind, not a family: a Hit is always just a Hit.
            - `sealed record Miss : Outcome;` is a case with no data. It still has a constructor, with no parameters: `new Miss()`.

            Think of the order slips at a smithy. There's a slip for a repair, which names the blade; one for sharpening, which names the blade and how fine an edge; and one for forging, which names the thing and the metal. The slips are different, but they all go on the same spike, and once a slip is written, it stays as written.

            **What records add.** Each case gets everything unit 2.12 showed:

            ```
            Outcome first = new Hit(12);
            Outcome second = new Hit(12);
            Outcome third = new Critical(12, "dazed");

            Console.WriteLine(first);
            Console.WriteLine(new Miss());
            Console.WriteLine(first == second);
            Console.WriteLine(first == third);
            ```

            ```text
            Hit { Damage = 12 }
            Miss { }
            True
            False
            ```

            - Printing a case shows its name and its data. A Miss has no data, so its braces are empty.
            - == compares the case as well as the data. Two hits for 12 are equal, but a hit is never equal to a critical, even one with the same damage.
            - with (lesson 2.12.3) makes a changed copy of the same case: `crit with { Damage = 45 }` is still a Critical.

            **Data every case has.** Sometimes every case shares something: every outcome has an attacker. Put that in the base record's brackets, and have each case take it too and pass it on, in brackets after the base's name:

            ```
            abstract record Outcome(string Attacker);
            sealed record Miss(string Attacker) : Outcome(Attacker);
            sealed record Hit(string Attacker, int Damage) : Outcome(Attacker);
            ```

            `Outcome(Attacker)` hands the value to the base record's constructor, as `base(...)` does for a class (lesson 2.8.4). The property lives in the base, so code can read `swing.Attacker` on any Outcome without checking the case first. `new Hit("Ayla", 12)` prints as `Hit { Attacker = Ayla, Damage = 12 }`, with the base's data first. Only data that truly every case has belongs in the base.

            **The rules:**

            1. Write the base as `abstract record Name;`, with brackets only for data that every case shares.
            2. Write each case as `sealed record Case(...) : Name;`, holding only its own data.
            3. A case with no data is `sealed record Case : Name;`, made with `new Case()`.
            4. A record can only derive from another record, and only a record can derive from a record.

            **Common mistakes:**

            - A record derived from a class: **CS8864**, Records may only inherit from object or another record. And a class derived from a record: **CS8865**, Only records may inherit from records. Make the whole union out of records, or the whole of it out of classes.
            - Forgetting `: Outcome` on a case. It's a record of its own, unrelated to the union, so `Outcome swing = new Critical(18, "stunned");` is **CS0029**, Cannot implicitly convert type 'Critical' to 'Outcome'.
            - Deriving from a case: `record HeavyHit(int Damage) : Hit(Damage);` is **CS0509**, 'HeavyHit': cannot derive from sealed type 'Hit'. A new kind of outcome is a new case of Outcome.
            - Leaving out abstract. Then `new Outcome()` compiles, and makes an outcome that's none of the cases.
            """,
        UnderTheHood = """
            From the one line `sealed record Hit(int Damage) : Outcome;` the compiler writes all of this: the Damage property, a constructor, a Deconstruct, a ToString, Equals and GetHashCode, the == and != operators, and a hidden method that makes copies for with.

            **Equality checks the case.** Every record has a hidden property, EqualityContract, holding its runtime type. Equals compares those first, and the data only after that. So a Hit and a Critical are never equal, whatever their damage, and two records of the same case are equal only when all their data matches.

            **with copies the real case.** The hidden copy method is virtual (lesson 2.8.5), so `swing with { }` on an Outcome variable copies whichever case is really there: copy a Critical, and you get a Critical. But the braces can only name properties of the variable's declared type. On an Outcome variable, `with { Damage = 45 }` doesn't compile, because Outcome has no Damage. Find out the case first, then make the copy.

            **sealed helps the runtime too.** Checking whether an object is a sealed type is one quick comparison, because no derived type could also match. Sealed cases make every type pattern on them a little faster, as well as making the design clear.
            """,
        Examples =
        [
            new WorkedExample(
                "Four lines for a union",
                """
                Outcome[] swings = [new Hit(9), new Miss(), new Critical(18, "stunned")];

                foreach (Outcome swing in swings)
                {
                    Console.WriteLine(swing);
                }

                abstract record Outcome;
                sealed record Miss : Outcome;
                sealed record Hit(int Damage) : Outcome;
                sealed record Critical(int Damage, string Effect) : Outcome;
                """,
                """
                This prints:

                ```text
                Hit { Damage = 9 }
                Miss { }
                Critical { Damage = 18, Effect = stunned }
                ```

                The whole union is the last four lines. The array is an `Outcome[]`, so it holds all three cases, and printing each one calls the ToString its record wrote for it. Each line names the real case, not Outcome, because ToString is virtual.

                **Try this:** add a fourth case, `sealed record Graze(int Damage) : Outcome;`, and put `new Graze(2)` in the array. One line of code is the whole new case.
                """),
            new WorkedExample(
                "Who swung",
                """
                Outcome[] round = [new Hit("Ayla", 12), new Miss("The wolf"), new Hit("Bram", 7)];

                foreach (Outcome swing in round)
                {
                    string what = swing switch
                    {
                        Miss => "misses",
                        Hit hit => $"hits for {hit.Damage}",
                        _ => "",
                    };
                    Console.WriteLine($"{swing.Attacker} {what}.");
                }

                abstract record Outcome(string Attacker);
                sealed record Miss(string Attacker) : Outcome(Attacker);
                sealed record Hit(string Attacker, int Damage) : Outcome(Attacker);
                """,
                """
                This prints:

                ```text
                Ayla hits for 12.
                The wolf misses.
                Bram hits for 7.
                ```

                Every outcome has an attacker, so Attacker lives in the base record. Each case takes it as its first value and passes it on with `Outcome(Attacker)`.

                That's why the last line of the loop can use `swing.Attacker` with no check: whatever the case, it's there. Damage is only on Hit, so it's read inside the Hit arm.

                **Try this:** print one of the outcomes on its own, with `Console.WriteLine(round[0]);`. You'll see `Hit { Attacker = Ayla, Damage = 12 }`, the base's data first.
                """),
            new WorkedExample(
                "A blessed blade",
                """
                var strike = new Critical(20, "dazed");
                var blessed = strike with { Damage = strike.Damage * 2 };

                Console.WriteLine(strike);
                Console.WriteLine(blessed);
                Console.WriteLine(blessed == new Critical(40, "dazed"));
                Console.WriteLine(new Miss() == new Miss());

                abstract record Outcome;
                sealed record Miss : Outcome;
                sealed record Hit(int Damage) : Outcome;
                sealed record Critical(int Damage, string Effect) : Outcome;
                """,
                """
                This prints:

                ```text
                Critical { Damage = 20, Effect = dazed }
                Critical { Damage = 40, Effect = dazed }
                True
                True
                ```

                A blessed blade doubles a critical. `strike with { ... }` makes a copy of the critical with its damage doubled and its effect kept, and strike itself doesn't change.

                The copy is equal to a brand new `Critical(40, "dazed")`, because they're the same case with the same data. Two misses are always equal: same case, and no data to differ.

                **Try this:** compare `new Hit(40)` with `blessed`. It's False: the damage matches, but the case doesn't.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Outcome swing = new Miss();
                Console.WriteLine(swing);

                abstract record Outcome;
                sealed record Miss : Outcome;
                """,
                "What does this print?",
                ["Miss { }", "Outcome { }", "Miss", "Nothing: a miss has no data"],
                0,
                "ToString is virtual, so it's the real case's own: the name Miss, then its data in braces. It has none, so the braces are empty."),
            new PredictQuestion(
                """
                Outcome a = new Hit(10);
                Outcome b = new Critical(10, "dazed");
                Console.WriteLine(a == b);

                abstract record Outcome;
                sealed record Hit(int Damage) : Outcome;
                sealed record Critical(int Damage, string Effect) : Outcome;
                """,
                "What does this print?",
                ["False", "True", "Error: you can't compare two different cases", "10"],
                0,
                "== on records checks the case before the data. A Hit and a Critical are different cases, so they're never equal, even with the same damage."),
            new PredictQuestion(
                """
                abstract record Outcome;
                sealed record Hit(int Damage) : Outcome;
                record HeavyHit(int Damage) : Hit(Damage);
                """,
                "What does the compiler say?",
                ["Error CS0509: HeavyHit can't derive from the sealed type Hit", "Nothing: HeavyHit is a new case", "Error CS8864: records can't derive from records", "Warning CS8509: the union isn't exhaustive"],
                0,
                "Hit is sealed, so nothing can derive from it. A new kind of outcome should be a new case of Outcome itself."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.18.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A door, in two lines",
                Prompt = """
                    Write a union for a door with records: an abstract record `Door`, a sealed record `Open` with no data, and a sealed record `Locked` with a string `Key`. Put an open door and a door locked with the `iron key` in an array, and print each one as it is:

                    ```text
                    Open { }
                    Locked { Key = iron key }
                    ```
                    """,
                ExpectedOutput = "Open { }\nLocked { Key = iron key }",
                MustContain = ["abstract record Door", "sealed record Open : Door", "sealed record Locked(string Key) : Door"],
                MustNotContain = ["Key = ", "{ }"],
                Hint = "The union is three lines, each ending with a semicolon. Console.WriteLine(door) uses the ToString each record has.",
                Solution = """
                    Door[] doors = [new Open(), new Locked("iron key")];

                    foreach (Door door in doors)
                    {
                        Console.WriteLine(door);
                    }

                    abstract record Door;
                    sealed record Open : Door;
                    sealed record Locked(string Key) : Door;
                    """,
            },
            new Exercise
            {
                Id = "2.18.2.e2",
                Tier = ExerciseTier.Core,
                Title = "From classes to records",
                Prompt = """
                    Rewrite this union with records: an abstract record `Chest`, a sealed record `EmptyChest`, and a sealed positional record `GoldChest` with an int `Gold`. Leave the statements at the top as they are. The output stays the same:

                    ```text
                    The chest is empty.
                    The chest holds 25 gold.
                    ```
                    """,
                StarterCode = """
                    Chest[] chests = [new EmptyChest(), new GoldChest(25)];

                    foreach (Chest chest in chests)
                    {
                        string text = chest switch
                        {
                            EmptyChest => "The chest is empty.",
                            GoldChest full => $"The chest holds {full.Gold} gold.",
                            _ => "",
                        };
                        Console.WriteLine(text);
                    }

                    abstract class Chest
                    {
                    }

                    class EmptyChest : Chest
                    {
                    }

                    class GoldChest(int gold) : Chest
                    {
                        public int Gold { get; } = gold;
                    }
                    """,
                ExpectedOutput = "The chest is empty.\nThe chest holds 25 gold.",
                MustContain = ["abstract record Chest", "sealed record EmptyChest : Chest", "sealed record GoldChest(int Gold) : Chest"],
                MustNotContain = ["class"],
                Hint = "The three classes become three one-line records. The positional record makes the Gold property for you, so full.Gold still works.",
                Solution = """
                    Chest[] chests = [new EmptyChest(), new GoldChest(25)];

                    foreach (Chest chest in chests)
                    {
                        string text = chest switch
                        {
                            EmptyChest => "The chest is empty.",
                            GoldChest full => $"The chest holds {full.Gold} gold.",
                            _ => "",
                        };
                        Console.WriteLine(text);
                    }

                    abstract record Chest;
                    sealed record EmptyChest : Chest;
                    sealed record GoldChest(int Gold) : Chest;
                    """,
            },
            new Exercise
            {
                Id = "2.18.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Swings as records",
                Prompt = """
                    Write the swing union with records: `Outcome`, with the cases `Miss`, `Hit` (an int `Damage`) and `Critical` (an int `Damage` and a string `Effect`). Put a hit for 12, a miss and a critical for 30 that leaves the wolf `stunned` in an array, and print each one. Then print whether the first swing equals `new Hit(12)`:

                    ```text
                    Hit { Damage = 12 }
                    Miss { }
                    Critical { Damage = 30, Effect = stunned }
                    True
                    ```
                    """,
                ExpectedOutput = "Hit { Damage = 12 }\nMiss { }\nCritical { Damage = 30, Effect = stunned }\nTrue",
                MustContain = ["abstract record Outcome", "sealed record Hit(int Damage) : Outcome", "== new Hit(12)"],
                MustNotContain = ["Damage = ", "True"],
                Hint = "Print each swing in a foreach. For the last line, compare swings[0] with == new Hit(12): records compare their case and their data.",
                Solution = """
                    Outcome[] swings = [new Hit(12), new Miss(), new Critical(30, "stunned")];

                    foreach (Outcome swing in swings)
                    {
                        Console.WriteLine(swing);
                    }

                    Console.WriteLine(swings[0] == new Hit(12));

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    """,
            },
            new Exercise
            {
                Id = "2.18.2.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: what a spell does",
                Prompt = """
                    Without looking back, write a union with records for what happens when a spell is cast: an abstract record `Cast`, with the sealed cases `Fizzle` (no data), `Heal` (an int `Amount`) and `Burn` (an int `Damage` and an int `Turns`).

                    Cast a heal of 25, a fizzle and a burn of 6 damage for 3 turns, and print a line for each with a switch:

                    ```text
                    You heal 25 health.
                    The spell fizzles.
                    Flames do 6 damage a turn for 3 turns.
                    ```
                    """,
                ExpectedOutput = "You heal 25 health.\nThe spell fizzles.\nFlames do 6 damage a turn for 3 turns.",
                MustContain = ["abstract record Cast", "sealed record Fizzle : Cast", "sealed record Burn(int Damage, int Turns) : Cast"],
                MustNotContain = ["25 health", "6 damage", "3 turns"],
                Hint = "Burn burn => $\"Flames do {burn.Damage} damage a turn for {burn.Turns} turns.\" The other arms follow the same shape.",
                Solution = """
                    Cast[] casts = [new Heal(25), new Fizzle(), new Burn(6, 3)];

                    foreach (Cast cast in casts)
                    {
                        string line = cast switch
                        {
                            Fizzle => "The spell fizzles.",
                            Heal heal => $"You heal {heal.Amount} health.",
                            Burn burn => $"Flames do {burn.Damage} damage a turn for {burn.Turns} turns.",
                            _ => "",
                        };
                        Console.WriteLine(line);
                    }

                    abstract record Cast;
                    sealed record Fizzle : Cast;
                    sealed record Heal(int Amount) : Cast;
                    sealed record Burn(int Damage, int Turns) : Cast;
                    """,
            },
            new Exercise
            {
                Id = "2.18.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Who swung",
                Prompt = """
                    Every outcome should know who swung. Add a string `Attacker` to the base record, have each case take it first and pass it on, and change the array and the last line of the loop so the program prints:

                    ```text
                    Ayla hits for 12.
                    The wolf misses.
                    Bram hits for 7.
                    ```
                    """,
                StarterCode = """
                    Outcome[] round = [new Hit(12), new Miss(), new Hit(7)];

                    foreach (Outcome swing in round)
                    {
                        string what = swing switch
                        {
                            Miss => "misses",
                            Hit hit => $"hits for {hit.Damage}",
                            _ => "",
                        };
                        Console.WriteLine($"Someone {what}.");
                    }

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    """,
                ExpectedOutput = "Ayla hits for 12.\nThe wolf misses.\nBram hits for 7.",
                MustContain = ["abstract record Outcome(string Attacker)", ": Outcome(Attacker)", "swing.Attacker"],
                MustNotContain = ["Ayla hits", "wolf misses"],
                Hint = "The base becomes abstract record Outcome(string Attacker). Hit becomes sealed record Hit(string Attacker, int Damage) : Outcome(Attacker), and Miss the same without the damage.",
                Solution = """
                    Outcome[] round = [new Hit("Ayla", 12), new Miss("The wolf"), new Hit("Bram", 7)];

                    foreach (Outcome swing in round)
                    {
                        string what = swing switch
                        {
                            Miss => "misses",
                            Hit hit => $"hits for {hit.Damage}",
                            _ => "",
                        };
                        Console.WriteLine($"{swing.Attacker} {what}.");
                    }

                    abstract record Outcome(string Attacker);
                    sealed record Miss(string Attacker) : Outcome(Attacker);
                    sealed record Hit(string Attacker, int Damage) : Outcome(Attacker);
                    """,
            },
            new Exercise
            {
                Id = "2.18.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The blessed blade",
                Prompt = """
                    Write the swing union with records, as in this lesson. Make a critical for 20 damage that leaves the wolf `dazed`. A blessed blade doubles a critical's damage: use with to make the blessed copy. Print both, then whether each of them equals `new Critical(40, "dazed")`:

                    ```text
                    Critical { Damage = 20, Effect = dazed }
                    Critical { Damage = 40, Effect = dazed }
                    Blessed matches: True
                    Original matches: False
                    ```
                    """,
                ExpectedOutput = "Critical { Damage = 20, Effect = dazed }\nCritical { Damage = 40, Effect = dazed }\nBlessed matches: True\nOriginal matches: False",
                MustContain = ["abstract record Outcome", "with { Damage =", "new Critical(40, \"dazed\")"],
                MustNotContain = ["Damage = 40", "True", "False"],
                Hint = "var blessed = strike with { Damage = strike.Damage * 2 }; Keep new Critical(40, \"dazed\") in a variable so both comparisons can use it.",
                Solution = """
                    var strike = new Critical(20, "dazed");
                    var blessed = strike with { Damage = strike.Damage * 2 };
                    var wanted = new Critical(40, "dazed");

                    Console.WriteLine(strike);
                    Console.WriteLine(blessed);
                    Console.WriteLine($"Blessed matches: {blessed == wanted}");
                    Console.WriteLine($"Original matches: {strike == wanted}");

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    """,
            },
            new Exercise
            {
                Id = "2.18.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The scout's report",
                Prompt = """
                    A scout reports on each place she visits. Every report names its place, so write the union with that in the base: an abstract record `Report` with a string `Place`, and three sealed cases that each take the place first and pass it on: `AllClear` (nothing else), `Tracks` (a string `Animal`) and `Camp` (an int `Fires`).

                    Report on four places: the North road is all clear, the Old mill has wolf tracks, the Ford has a camp with 3 fires and the Ridge a camp with 2. Print a line for each, then the total number of fires seen:

                    ```text
                    North road: all clear.
                    Old mill: wolf tracks.
                    Ford: a camp with 3 fires.
                    Ridge: a camp with 2 fires.
                    Fires seen: 5
                    ```
                    """,
                ExpectedOutput = "North road: all clear.\nOld mill: wolf tracks.\nFord: a camp with 3 fires.\nRidge: a camp with 2 fires.\nFires seen: 5",
                MustContain = ["abstract record Report(string Place)", ": Report(Place)", "report.Place"],
                MustNotContain = ["Fires seen: 5", "3 fires", "2 fires"],
                Hint = "Print $\"{report.Place}: {what}\", where what comes from a switch on the case. Add to the total of fires with if (report is Camp camp).",
                Solution = """
                    Report[] reports =
                    [
                        new AllClear("North road"),
                        new Tracks("Old mill", "wolf"),
                        new Camp("Ford", 3),
                        new Camp("Ridge", 2),
                    ];
                    int fires = 0;

                    foreach (Report report in reports)
                    {
                        string what = report switch
                        {
                            AllClear => "all clear.",
                            Tracks tracks => $"{tracks.Animal} tracks.",
                            Camp camp => $"a camp with {camp.Fires} fires.",
                            _ => "",
                        };
                        Console.WriteLine($"{report.Place}: {what}");

                        if (report is Camp seen)
                        {
                            fires += seen.Fires;
                        }
                    }

                    Console.WriteLine($"Fires seen: {fires}");

                    abstract record Report(string Place);
                    sealed record AllClear(string Place) : Report(Place);
                    sealed record Tracks(string Place, string Animal) : Report(Place);
                    sealed record Camp(string Place, int Fires) : Report(Place);
                    """,
            },
            new Exercise
            {
                Id = "2.18.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest moves on",
                Prompt = """
                    Write a union with records for a quest to bring back 3 wolf pelts: an abstract record `QuestState`, with the sealed cases `NotStarted`, `InProgress` (an int `Done` and an int `Needed`) and `Finished` (an int `Reward`). Write two methods:

                    - `QuestState Advance(QuestState state)`, which gives the next state: a quest not started becomes `InProgress(0, 3)`; one in progress gains a pelt, made with with, unless that pelt is the last one needed, when it becomes `Finished(30)`; a finished quest stays as it is.
                    - `string Describe(QuestState state)`, the journal's line for a state.

                    Start with a quest not started, print its line, then advance it four times, printing the line after each:

                    ```text
                    Not started.
                    0 of 3 pelts.
                    1 of 3 pelts.
                    2 of 3 pelts.
                    Finished: 30 gold.
                    ```
                    """,
                ExpectedOutput = "Not started.\n0 of 3 pelts.\n1 of 3 pelts.\n2 of 3 pelts.\nFinished: 30 gold.",
                MustContain = ["abstract record QuestState", "QuestState Advance(QuestState state)", "with { Done ="],
                MustNotContain = ["1 of 3", "2 of 3", "30 gold"],
                Hint = "In Advance, if (state is InProgress progress) gives you the case's data. When progress.Done + 1 equals progress.Needed, return new Finished(30); otherwise return progress with { Done = progress.Done + 1 }.",
                Solution = """
                    QuestState quest = new NotStarted();
                    Console.WriteLine(Describe(quest));

                    for (int i = 0; i < 4; i++)
                    {
                        quest = Advance(quest);
                        Console.WriteLine(Describe(quest));
                    }

                    QuestState Advance(QuestState state)
                    {
                        if (state is NotStarted)
                        {
                            return new InProgress(0, 3);
                        }

                        if (state is InProgress progress)
                        {
                            if (progress.Done + 1 == progress.Needed)
                            {
                                return new Finished(30);
                            }

                            return progress with { Done = progress.Done + 1 };
                        }

                        return state;
                    }

                    string Describe(QuestState state) => state switch
                    {
                        NotStarted => "Not started.",
                        InProgress progress => $"{progress.Done} of {progress.Needed} pelts.",
                        Finished finished => $"Finished: {finished.Reward} gold.",
                        _ => "",
                    };

                    abstract record QuestState;
                    sealed record NotStarted : QuestState;
                    sealed record InProgress(int Done, int Needed) : QuestState;
                    sealed record Finished(int Reward) : QuestState;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.18.2.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0029**: Cannot implicitly convert type 'Critical' to 'Outcome'. Fix the union so it prints:

                    ```text
                    Hit { Damage = 9 }
                    Critical { Damage = 18, Effect = stunned }
                    ```
                    """,
                BrokenCode = """
                    Outcome first = new Hit(9);
                    Outcome second = new Critical(18, "stunned");
                    Console.WriteLine(first);
                    Console.WriteLine(second);

                    abstract record Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect);
                    """,
                ExpectedOutput = "Hit { Damage = 9 }\nCritical { Damage = 18, Effect = stunned }",
                Hint = "Compare the line for Critical with the line for Hit. What makes Hit one of Outcome's cases?",
                Solution = """
                    Outcome first = new Hit(9);
                    Outcome second = new Critical(18, "stunned");
                    Console.WriteLine(first);
                    Console.WriteLine(second);

                    abstract record Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    """,
            },
            new DebugDrill
            {
                Id = "2.18.2.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS8864**: Records may only inherit from object or another record. Fix it so it prints:

                    ```text
                    Coins { Gold = 12 }
                    Pelt { Count = 2 }
                    ```
                    """,
                BrokenCode = """
                    Drop[] drops = [new Coins(12), new Pelt(2)];

                    foreach (Drop drop in drops)
                    {
                        Console.WriteLine(drop);
                    }

                    abstract class Drop
                    {
                    }

                    sealed record Coins(int Gold) : Drop;
                    sealed record Pelt(int Count) : Drop;
                    """,
                ExpectedOutput = "Coins { Gold = 12 }\nPelt { Count = 2 }",
                Hint = "The cases are records. What must the type they derive from be?",
                Solution = """
                    Drop[] drops = [new Coins(12), new Pelt(2)];

                    foreach (Drop drop in drops)
                    {
                        Console.WriteLine(drop);
                    }

                    abstract record Drop;
                    sealed record Coins(int Gold) : Drop;
                    sealed record Pelt(int Count) : Drop;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does sealed say about a case such as sealed record Hit(int Damage) : Outcome;?",
                null,
                ["Nothing can derive from Hit: a case is one kind, not a family", "Hit's data can never be copied", "Hit can't be put in an Outcome variable", "Hit can't be printed"],
                0,
                "sealed (lesson 2.8.8) stops anything deriving from the case. A new kind of outcome is a new case of Outcome, not a kind of Hit."),
            new QuizQuestion(
                "What does this print?",
                "Console.WriteLine(new Hit(12));\n\nabstract record Outcome;\nsealed record Hit(int Damage) : Outcome;",
                ["Hit { Damage = 12 }", "Outcome { Damage = 12 }", "12", "Hit"],
                0,
                "Every record has a ToString that gives its own name and its data in braces."),
            new QuizQuestion(
                "Is new Hit(10) equal to new Critical(10, \"dazed\") when both are held in Outcome variables?",
                null,
                ["No: records compare the case before the data", "Yes: both have 10 damage", "Yes: both are Outcomes", "It doesn't compile"],
                0,
                "Equality checks that both are the same case, then that all their data matches. Different cases are never equal."),
            new QuizQuestion(
                "Every outcome has an attacker. Where does Attacker go?",
                null,
                ["In the base record's brackets, with each case taking it and passing it on", "In each case only, with no link to the base", "In a separate array beside the outcomes", "In the Miss case, since it comes first"],
                0,
                "abstract record Outcome(string Attacker); with each case written like sealed record Hit(string Attacker, int Damage) : Outcome(Attacker);. Then any Outcome has an Attacker."),
            new QuizQuestion(
                "A union's base is abstract class Drop, and its cases are records. What happens?",
                null,
                ["Error CS8864: a record can only derive from another record", "It works: records can derive from any class", "Warning only: the program still runs", "Error CS0509: Drop is sealed"],
                0,
                "Records and classes don't mix in one family. Make the base a record too: abstract record Drop;."),
        ],
        RecapCards =
        [
            new RecapCard("2.18.2.c1", "How do you write a union with records?", "abstract record Outcome; then one line per case, such as sealed record Hit(int Damage) : Outcome;."),
            new RecapCard("2.18.2.c2", "Why is each case sealed?", "A case is one kind, not a family, so nothing should derive from it. A new kind is a new case of the base."),
            new RecapCard("2.18.2.c3", "What do record cases give you for free?", "A ToString showing the case and its data, == that compares case and data, with for changed copies, and a Deconstruct."),
            new RecapCard("2.18.2.c4", "Where does data that every case has go?", "In the base record's brackets. Each case takes it and passes it on, as in : Outcome(Attacker)."),
        ],
    };

    private static LessonContent SwitchingOverCases() => new()
    {
        LessonId = "2.18.3",
        Concept = """
            A union is only useful once code can take it apart: the combat log has to say what happened, and the damage counter has to count. The tool is a switch expression with an arm for each case. Lesson 2.18.1 used type patterns with names. With record cases, positional patterns (lesson 2.17.5) do better: they check the case and take its data out in one go.

            **An arm for each case:**

            ```
            string Describe(Outcome swing) => swing switch
            {
                Miss => "You miss.",
                Hit(var damage) => $"You hit for {damage}.",
                Critical(var damage, var effect) => $"Critical! {damage} damage, and the wolf is {effect}.",
                _ => "(an outcome the log doesn't know)",
            };
            ```

            **Piece by piece:**

            - `Miss =>` is a type pattern with no name. A miss has no data to take out.
            - `Hit(var damage)` is a positional pattern with the case's name in front. It checks that swing is a Hit, then uses the record's Deconstruct (lesson 2.12.5) to put its damage in a new variable, damage.
            - `Critical(var damage, var effect)` takes out both values, in the order of the record's brackets.
            - The names are yours. `Hit(var amount)` works just as well: only the order counts. Each arm's names belong to that arm alone, so two arms can both use damage.
            - Skip a value you don't need with the discard: `Critical(var damage, _)`.
            - `_` is the last arm. There's more about it below.

            **Splitting a case.** Any pattern can go inside the brackets, so one case can have several arms. Put the narrowest first:

            ```
            string Describe(Outcome swing) => swing switch
            {
                Miss => "You miss.",
                Hit(>= 20) => "A crushing blow!",
                Hit(var damage) => $"You hit for {damage}.",
                Critical(var damage, "stunned") => $"Critical! {damage} damage. The wolf can't move.",
                Critical(var damage, var effect) => $"Critical! {damage} damage, and the wolf is {effect}.",
                _ => "(an outcome the log doesn't know)",
            };
            ```

            A hit of 20 or more matches `Hit(>= 20)`, and any other hit the arm below it. A critical whose effect is exactly `stunned` gets its own line, and every other critical the general one. Property patterns (lesson 2.17.3) do the same by name: `Hit { Damage: >= 20 }`.

            **With is.** The same patterns work as conditions, when you want true or false rather than a value: `if (swing is Critical(_, "stunned"))`.

            **Covering every case.** Lesson 2.17.8 showed that a switch expression should be exhaustive, with an arm for every possible value. Miss, Hit and Critical are every case, so it seems the switch above shouldn't need `_`. Leave it out, though, and you still get warning **CS8509**, The switch expression does not handle all possible values of its input type (it is not exhaustive). The compiler can't know that three cases are all there are: any other code could declare a fourth record derived from Outcome. So end every switch over a union with a `_` arm.

            **What should `_` give?** Something that makes a missed case easy to spot when it turns up, such as `"(an outcome the log doesn't know)"`, and never something that looks like a real answer. Unit 4.1 shows a better choice: an arm that stops the program at once with a message naming the case it missed, because a case nobody planned for is a bug. Newer C# can let the compiler see that a family of cases is complete, and check every switch for you; unit 14.8 shows how.

            **When you add a case.** Say you add `sealed record Graze(int Damage) : Outcome;`. Every switch over Outcome still compiles, and every one sends a graze to its `_` arm. The compiler won't point them out, so you have to add the new arm to each switch yourself. Two habits make that easy: keep the switches over one union close together, such as in one static class, and search your code for the union's name.

            Think of the sorting table in a post house: a tray for letters, one for crates, one for casks, and one marked "unknown". The unknown tray should always be empty. When something lands in it, someone has added a new kind of parcel without telling the sorters.

            **The rules:**

            1. Give each case its own arm. Use a positional pattern to take out its data, or a type pattern alone when it has none.
            2. Put narrower arms for a case, such as `Hit(>= 20)`, above the arm for the whole case.
            3. End with `_`, giving an answer that shows a case was missed.
            4. When you add a case, add an arm for it to every switch over the union.

            **Common mistakes:**

            - No `_` arm: warning **CS8509**, even when every case has an arm. If an unhandled case turns up, the program stops with a SwitchExpressionException.
            - An arm for a whole case above a narrower one: with `Hit(var damage)` above `Hit(>= 20)`, the second can never match. That's error **CS8510**.
            - The wrong number of values in the brackets, such as `Critical(var damage)` when Critical has two. It doesn't compile, because Critical's Deconstruct hands back two values, not one.
            """,
        UnderTheHood = """
            The compiler turns a switch expression into checks tried from the top. For `Hit(var damage)` it checks the type first. Only when the object is a Hit does it call Deconstruct and put the value in damage. A pattern on the data, such as `>= 20` in `Hit(>= 20)`, is then tried on the value Deconstruct gave back.

            **Why CS8509, when every case has an arm?** The compiler judges exhaustiveness from what the types promise, not from the cases you happen to have written. Outcome isn't sealed, and can't be, or there could be no cases. So as far as the compiler knows, some other code could add another record derived from it. Compare a switch on a bool: true and false are all a bool can ever be, so arms for both need no `_`.

            Without a `_`, the compiler adds a hidden last arm that stops the program with a SwitchExpressionException (lesson 1.12.2). That's why ignoring CS8509 turns a forgotten case into a crash at the worst moment: in the middle of a fight, the first time a graze happens.

            **Positional or property patterns?** Positional patterns depend on Deconstruct, and so on the order of the record's brackets. Property patterns, such as `Hit { Damage: >= 20 }`, read properties by name. If someone adds a value to a case's brackets, every positional pattern on that case needs another value or a `_`, while property patterns keep working. Positional patterns are shorter, and fine for small cases that rarely change.
            """,
        Examples =
        [
            new WorkedExample(
                "The combat log",
                """
                Outcome[] swings = [new Hit(9), new Miss(), new Critical(18, "stunned")];

                foreach (Outcome swing in swings)
                {
                    Console.WriteLine(Describe(swing));
                }

                string Describe(Outcome swing) => swing switch
                {
                    Miss => "You miss.",
                    Hit(var damage) => $"You hit for {damage}.",
                    Critical(var damage, var effect) => $"Critical! {damage} damage, and the wolf is {effect}.",
                    _ => "(an outcome the log doesn't know)",
                };

                abstract record Outcome;
                sealed record Miss : Outcome;
                sealed record Hit(int Damage) : Outcome;
                sealed record Critical(int Damage, string Effect) : Outcome;
                """,
                """
                This prints:

                ```text
                You hit for 9.
                You miss.
                Critical! 18 damage, and the wolf is stunned.
                ```

                Describe has an arm for each case. `Hit(var damage)` checks that the swing is a Hit and takes its damage out into damage, so the arm's text can use it straight away, with no `hit.` in front.

                The Critical arm takes out two values, in the order they're written in Critical's brackets: the damage first, then the effect.

                **Try this:** change `var effect` to `_`, and the text to `Critical! {damage} damage.` The discard skips a value you don't need.
                """),
            new WorkedExample(
                "Heavy hits and stuns",
                """
                Outcome[] swings = [new Hit(25), new Hit(6), new Critical(30, "stunned"), new Critical(18, "dazed")];
                int stuns = 0;

                foreach (Outcome swing in swings)
                {
                    Console.WriteLine(Describe(swing));
                    if (swing is Critical(_, "stunned"))
                    {
                        stuns++;
                    }
                }

                Console.WriteLine($"Stuns: {stuns}");

                string Describe(Outcome swing) => swing switch
                {
                    Miss => "You miss.",
                    Hit(>= 20) => "A crushing blow!",
                    Hit(var damage) => $"You hit for {damage}.",
                    Critical(var damage, "stunned") => $"Critical! {damage} damage. The wolf can't move.",
                    Critical(var damage, var effect) => $"Critical! {damage} damage, and the wolf is {effect}.",
                    _ => "(an outcome the log doesn't know)",
                };

                abstract record Outcome;
                sealed record Miss : Outcome;
                sealed record Hit(int Damage) : Outcome;
                sealed record Critical(int Damage, string Effect) : Outcome;
                """,
                """
                This prints:

                ```text
                A crushing blow!
                You hit for 6.
                Critical! 30 damage. The wolf can't move.
                Critical! 18 damage, and the wolf is dazed.
                Stuns: 1
                ```

                Each case has two arms here, the narrower one first. A hit of 25 matches `Hit(>= 20)`; a hit of 6 doesn't, so it falls to `Hit(var damage)`. A critical whose effect is exactly "stunned" matches the first Critical arm; any other effect, the second.

                In the loop, `swing is Critical(_, "stunned")` uses the same kind of pattern as a condition. The `_` says the damage doesn't matter.

                **Try this:** swap the two Hit arms. The compiler refuses with CS8510, because `Hit(var damage)` would catch every hit before `Hit(>= 20)` could see one.
                """),
            new WorkedExample(
                "A new case slips through",
                """
                Outcome[] swings = [new Hit(7), new Graze(2), new Miss()];

                foreach (Outcome swing in swings)
                {
                    Console.WriteLine(Describe(swing));
                }

                string Describe(Outcome swing) => swing switch
                {
                    Miss => "You miss.",
                    Hit(var damage) => $"You hit for {damage}.",
                    _ => "(an outcome the log doesn't know)",
                };

                abstract record Outcome;
                sealed record Miss : Outcome;
                sealed record Hit(int Damage) : Outcome;
                sealed record Graze(int Damage) : Outcome;
                """,
                """
                This prints:

                ```text
                You hit for 7.
                (an outcome the log doesn't know)
                You miss.
                ```

                Graze was added to the union, but not to Describe. The program compiles without a word, and the graze lands in the `_` arm. Because that arm's text is plainly wrong, the mistake shows up the first time anyone reads the log.

                If the `_` arm had said "You miss." instead, the graze would have quietly become a miss, and nobody might notice for weeks.

                **Try this:** add the missing arm, `Graze(var damage) => $"Your blade grazes the wolf for {damage}.",` above the `_` arm.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Outcome swing = new Hit(22);

                string line = swing switch
                {
                    Hit(>= 20) => "A crushing blow!",
                    Hit(var damage) => $"You hit for {damage}.",
                    _ => "?",
                };
                Console.WriteLine(line);

                abstract record Outcome;
                sealed record Hit(int Damage) : Outcome;
                """,
                "What does this print?",
                ["A crushing blow!", "You hit for 22.", "?", "Both lines, one after the other"],
                0,
                "Arms are tried from the top, and the first match wins. 22 is 20 or more, so the first arm matches."),
            new PredictQuestion(
                """
                Outcome swing = new Graze(3);

                string line = swing switch
                {
                    Miss => "You miss.",
                    Hit(var damage) => $"You hit for {damage}.",
                    _ => "(unknown)",
                };
                Console.WriteLine(line);

                abstract record Outcome;
                sealed record Miss : Outcome;
                sealed record Hit(int Damage) : Outcome;
                sealed record Graze(int Damage) : Outcome;
                """,
                "What does this print?",
                ["(unknown)", "You hit for 3.", "Error: Graze has no arm", "You miss."],
                0,
                "A Graze isn't a Hit, even though both have a Damage. No arm names it, so it falls to _. The compiler doesn't warn, because the _ arm covers it."),
            new PredictQuestion(
                """
                Outcome swing = new Critical(16, "dazed");

                string line = swing switch
                {
                    Critical(var damage, "stunned") => $"{damage} and stunned",
                    Critical(var damage, _) => $"{damage} damage",
                    _ => "?",
                };
                Console.WriteLine(line);

                abstract record Outcome;
                sealed record Critical(int Damage, string Effect) : Outcome;
                """,
                "What does this print?",
                ["16 damage", "16 and stunned", "?", "16 and dazed"],
                0,
                "The first arm needs the effect to be exactly \"stunned\", and it's \"dazed\". The second takes any effect, so it matches."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.18.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Taking out the key",
                Prompt = """
                    Write a union for a door with records: `Door`, with the cases `Open` (no data) and `Locked` (a string `Key`). Put an open door, a door locked with the `iron key` and one locked with the `bone key` in an array. Print a line for each with a switch, using a positional pattern to take out the key, and a `_` arm that gives `(a door nobody planned for)`:

                    ```text
                    The door swings open.
                    Locked. You need the iron key.
                    Locked. You need the bone key.
                    ```
                    """,
                ExpectedOutput = "The door swings open.\nLocked. You need the iron key.\nLocked. You need the bone key.",
                MustContain = ["abstract record Door", "Locked(var ", "_ =>"],
                MustNotContain = [".Key", "the iron key", "the bone key"],
                Hint = "The Locked arm is Locked(var key) => $\"Locked. You need the {key}.\". The Open arm needs no brackets.",
                Solution = """
                    Door[] doors = [new Open(), new Locked("iron key"), new Locked("bone key")];

                    foreach (Door door in doors)
                    {
                        string text = door switch
                        {
                            Open => "The door swings open.",
                            Locked(var key) => $"Locked. You need the {key}.",
                            _ => "(a door nobody planned for)",
                        };
                        Console.WriteLine(text);
                    }

                    abstract record Door;
                    sealed record Open : Door;
                    sealed record Locked(string Key) : Door;
                    """,
            },
            new Exercise
            {
                Id = "2.18.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Positional patterns",
                Prompt = """
                    This switch uses type patterns with names. Change the Hit and Critical arms to positional patterns, so the arms read the values straight from the brackets and nothing reads `hit.` or `critical.` any more. The output stays the same:

                    ```text
                    You hit for 9.
                    You miss.
                    Critical! 18 damage, and the wolf is stunned.
                    ```
                    """,
                StarterCode = """
                    Outcome[] swings = [new Hit(9), new Miss(), new Critical(18, "stunned")];

                    foreach (Outcome swing in swings)
                    {
                        string line = swing switch
                        {
                            Miss => "You miss.",
                            Hit hit => $"You hit for {hit.Damage}.",
                            Critical critical => $"Critical! {critical.Damage} damage, and the wolf is {critical.Effect}.",
                            _ => "(an outcome the log doesn't know)",
                        };
                        Console.WriteLine(line);
                    }

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    """,
                ExpectedOutput = "You hit for 9.\nYou miss.\nCritical! 18 damage, and the wolf is stunned.",
                MustContain = ["Hit(var ", "Critical(var "],
                MustNotContain = ["hit.", "critical."],
                Hint = "Hit hit => ... hit.Damage becomes Hit(var damage) => ... damage. Critical takes two values, in the order of its brackets.",
                Solution = """
                    Outcome[] swings = [new Hit(9), new Miss(), new Critical(18, "stunned")];

                    foreach (Outcome swing in swings)
                    {
                        string line = swing switch
                        {
                            Miss => "You miss.",
                            Hit(var damage) => $"You hit for {damage}.",
                            Critical(var damage, var effect) => $"Critical! {damage} damage, and the wolf is {effect}.",
                            _ => "(an outcome the log doesn't know)",
                        };
                        Console.WriteLine(line);
                    }

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    """,
            },
            new Exercise
            {
                Id = "2.18.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Counting the damage",
                Prompt = """
                    Write the swing union with records: `Outcome`, with `Miss`, `Hit` (an int `Damage`) and `Critical` (an int `Damage` and a string `Effect`). Write `int DamageOf(Outcome swing)`, a switch with an arm for each case and `_` last. Use positional patterns, with `_` for the critical's effect, which damage doesn't need.

                    Add up the damage of a hit for 8, a critical for 20 that leaves the wolf `dazed`, a miss and a hit for 5:

                    ```text
                    Total damage: 33
                    ```
                    """,
                ExpectedOutput = "Total damage: 33",
                MustContain = ["int DamageOf(Outcome swing)", "Hit(var ", ", _)", "_ =>"],
                MustNotContain = ["33"],
                Hint = "Miss => 0, Hit(var damage) => damage, Critical(var damage, _) => damage, and _ => 0. Then add DamageOf(swing) to a total in a foreach.",
                Solution = """
                    Outcome[] swings = [new Hit(8), new Critical(20, "dazed"), new Miss(), new Hit(5)];
                    int total = 0;

                    foreach (Outcome swing in swings)
                    {
                        total += DamageOf(swing);
                    }

                    Console.WriteLine($"Total damage: {total}");

                    int DamageOf(Outcome swing) => swing switch
                    {
                        Miss => 0,
                        Hit(var damage) => damage,
                        Critical(var damage, _) => damage,
                        _ => 0,
                    };

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    """,
            },
            new Exercise
            {
                Id = "2.18.3.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the spell log",
                Prompt = """
                    Without looking back, write a union with records for what a spell does: `Cast`, with the cases `Fizzle` (no data), `Heal` (an int `Amount`) and `Burn` (an int `Damage` and an int `Turns`). Write `string Describe(Cast cast)`, a switch that takes out each case's data with a positional pattern, and `_` last.

                    Describe a heal of 30, a burn of 4 damage for 2 turns, and a fizzle:

                    ```text
                    You heal 30 health.
                    Flames do 4 damage a turn for 2 turns.
                    The spell fizzles.
                    ```
                    """,
                ExpectedOutput = "You heal 30 health.\nFlames do 4 damage a turn for 2 turns.\nThe spell fizzles.",
                MustContain = ["abstract record Cast", "string Describe(Cast cast)", "Heal(var ", "Burn(var "],
                MustNotContain = [".Amount", ".Damage", ".Turns", "30 health", "2 turns"],
                Hint = "Burn(var damage, var turns) => $\"Flames do {damage} damage a turn for {turns} turns.\" The other arms follow the same shape.",
                Solution = """
                    Cast[] casts = [new Heal(30), new Burn(4, 2), new Fizzle()];

                    foreach (Cast cast in casts)
                    {
                        Console.WriteLine(Describe(cast));
                    }

                    string Describe(Cast cast) => cast switch
                    {
                        Fizzle => "The spell fizzles.",
                        Heal(var amount) => $"You heal {amount} health.",
                        Burn(var damage, var turns) => $"Flames do {damage} damage a turn for {turns} turns.",
                        _ => "(a spell nobody planned for)",
                    };

                    abstract record Cast;
                    sealed record Fizzle : Cast;
                    sealed record Heal(int Amount) : Cast;
                    sealed record Burn(int Damage, int Turns) : Cast;
                    """,
            },
            new Exercise
            {
                Id = "2.18.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Splitting the cases",
                Prompt = """
                    Give heavy blows and stuns their own lines. Add two arms to Describe:

                    - a hit of 20 or more prints `A crushing blow!`;
                    - a critical whose effect is exactly `stunned` prints `Critical! 30 damage. The wolf can't move.`, with the damage taken from the critical.

                    Put each above the arm for the whole case, so the program prints:

                    ```text
                    A crushing blow!
                    You hit for 6.
                    Critical! 30 damage. The wolf can't move.
                    Critical! 18 damage, and the wolf is dazed.
                    ```
                    """,
                StarterCode = """
                    Outcome[] swings = [new Hit(25), new Hit(6), new Critical(30, "stunned"), new Critical(18, "dazed")];

                    foreach (Outcome swing in swings)
                    {
                        Console.WriteLine(Describe(swing));
                    }

                    string Describe(Outcome swing) => swing switch
                    {
                        Miss => "You miss.",
                        Hit(var damage) => $"You hit for {damage}.",
                        Critical(var damage, var effect) => $"Critical! {damage} damage, and the wolf is {effect}.",
                        _ => "(an outcome the log doesn't know)",
                    };

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    """,
                ExpectedOutput = "A crushing blow!\nYou hit for 6.\nCritical! 30 damage. The wolf can't move.\nCritical! 18 damage, and the wolf is dazed.",
                MustContain = ["Hit(>= 20)", "\"stunned\")"],
                MustNotContain = ["30 damage"],
                Hint = "Hit(>= 20) => \"A crushing blow!\" goes above Hit(var damage). For the stun, put \"stunned\" in the second place: Critical(var damage, \"stunned\").",
                Solution = """
                    Outcome[] swings = [new Hit(25), new Hit(6), new Critical(30, "stunned"), new Critical(18, "dazed")];

                    foreach (Outcome swing in swings)
                    {
                        Console.WriteLine(Describe(swing));
                    }

                    string Describe(Outcome swing) => swing switch
                    {
                        Miss => "You miss.",
                        Hit(>= 20) => "A crushing blow!",
                        Hit(var damage) => $"You hit for {damage}.",
                        Critical(var damage, "stunned") => $"Critical! {damage} damage. The wolf can't move.",
                        Critical(var damage, var effect) => $"Critical! {damage} damage, and the wolf is {effect}.",
                        _ => "(an outcome the log doesn't know)",
                    };

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    """,
            },
            new Exercise
            {
                Id = "2.18.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A new case, everywhere",
                Prompt = """
                    Add a new case to the union: `Graze`, with an int `Damage`. Put `new Graze(2)` in the array, straight after the miss. Then add an arm for it to both switches, so that it's described and its damage counts:

                    ```text
                    You hit for 7.
                    You miss.
                    Your blade grazes the wolf for 2.
                    You hit for 11.
                    Total damage: 20
                    ```
                    """,
                StarterCode = """
                    Outcome[] swings = [new Hit(7), new Miss(), new Hit(11)];
                    int total = 0;

                    foreach (Outcome swing in swings)
                    {
                        Console.WriteLine(Describe(swing));
                        total += DamageOf(swing);
                    }

                    Console.WriteLine($"Total damage: {total}");

                    string Describe(Outcome swing) => swing switch
                    {
                        Miss => "You miss.",
                        Hit(var damage) => $"You hit for {damage}.",
                        _ => "(an outcome the log doesn't know)",
                    };

                    int DamageOf(Outcome swing) => swing switch
                    {
                        Miss => 0,
                        Hit(var damage) => damage,
                        _ => 0,
                    };

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    """,
                ExpectedOutput = "You hit for 7.\nYou miss.\nYour blade grazes the wolf for 2.\nYou hit for 11.\nTotal damage: 20",
                MustContain = ["sealed record Graze(int Damage) : Outcome", "new Graze(2)", "Graze(var "],
                MustNotContain = ["20", "wolf for 2"],
                Hint = "The compiler won't tell you which switches need the new case: every one of them does. Graze(var damage) => damage in DamageOf, and the line in Describe.",
                Solution = """
                    Outcome[] swings = [new Hit(7), new Miss(), new Graze(2), new Hit(11)];
                    int total = 0;

                    foreach (Outcome swing in swings)
                    {
                        Console.WriteLine(Describe(swing));
                        total += DamageOf(swing);
                    }

                    Console.WriteLine($"Total damage: {total}");

                    string Describe(Outcome swing) => swing switch
                    {
                        Miss => "You miss.",
                        Hit(var damage) => $"You hit for {damage}.",
                        Graze(var damage) => $"Your blade grazes the wolf for {damage}.",
                        _ => "(an outcome the log doesn't know)",
                    };

                    int DamageOf(Outcome swing) => swing switch
                    {
                        Miss => 0,
                        Hit(var damage) => damage,
                        Graze(var damage) => damage,
                        _ => 0,
                    };

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Graze(int Damage) : Outcome;
                    """,
            },
            new Exercise
            {
                Id = "2.18.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The bard's tally",
                Prompt = """
                    A bard writing a song about the fight wants two numbers: how many hits did 20 damage or more, and how many criticals left the enemy `stunned`. Write the swing union with records (`Miss`, `Hit` and `Critical`), and count both with is and positional patterns, for these swings: hits for 25, 9, 21 and 40, and criticals for 30 `stunned`, 18 `dazed` and 22 `stunned`.

                    ```text
                    Heavy hits: 3
                    Stuns: 2
                    ```
                    """,
                ExpectedOutput = "Heavy hits: 3\nStuns: 2",
                MustContain = ["is Hit(>= 20)", "is Critical(_, \"stunned\")"],
                MustNotContain = ["Heavy hits: 3", "Stuns: 2"],
                Hint = "In one foreach, if (swing is Hit(>= 20)) adds to one count, and if (swing is Critical(_, \"stunned\")) adds to the other.",
                Solution = """
                    Outcome[] swings =
                    [
                        new Hit(25),
                        new Critical(30, "stunned"),
                        new Hit(9),
                        new Critical(18, "dazed"),
                        new Hit(21),
                        new Critical(22, "stunned"),
                        new Hit(40),
                    ];
                    int heavy = 0;
                    int stuns = 0;

                    foreach (Outcome swing in swings)
                    {
                        if (swing is Hit(>= 20))
                        {
                            heavy++;
                        }

                        if (swing is Critical(_, "stunned"))
                        {
                            stuns++;
                        }
                    }

                    Console.WriteLine($"Heavy hits: {heavy}");
                    Console.WriteLine($"Stuns: {stuns}");

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    """,
            },
            new Exercise
            {
                Id = "2.18.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bandit's turn",
                Prompt = """
                    A bandit attacks Ayla, who has 60 health and a coat that turns 3 damage of every ordinary hit. Write a union with records for the bandit's swings: `Miss`, `Hit` (an int `Damage`), `Critical` (an int `Damage` and a string `Effect`) and `Graze` (an int `Damage`). Criticals and grazes go straight past the coat. Write:

                    - `int Taken(Outcome swing)`: the damage Ayla takes. A hit takes 3 off, but never goes below 0.
                    - `string Describe(Outcome swing)`: the log line, verb first, then the number, then what it means.

                    Both are switches with positional patterns and `_` last. The bandit's swings are a hit for 14, a miss, a critical for 20 that knocks Ayla down, a graze for 2 and a hit for 9. After each, print the line and Ayla's health, then how she stands at the end:

                    ```text
                    The bandit's blade bites - 11 damage. Your coat turns 3. Health: 49/60
                    The bandit's blade goes wide. Health: 49/60
                    A brutal blow - 20 damage - you are knocked down. Health: 29/60
                    A scratch - 2 damage. Health: 27/60
                    The bandit's blade bites - 6 damage. Your coat turns 3. Health: 21/60
                    Ayla stands with 21 health.
                    ```
                    """,
                ExpectedOutput = "The bandit's blade bites - 11 damage. Your coat turns 3. Health: 49/60\nThe bandit's blade goes wide. Health: 49/60\nA brutal blow - 20 damage - you are knocked down. Health: 29/60\nA scratch - 2 damage. Health: 27/60\nThe bandit's blade bites - 6 damage. Your coat turns 3. Health: 21/60\nAyla stands with 21 health.",
                MustContain = ["int Taken(Outcome swing)", "string Describe(Outcome swing)", "Hit(var ", "Critical(var ", "Graze(var "],
                MustNotContain = ["Health: 49", "21 health", "11 damage", "6 damage"],
                Hint = "Describe can call Taken(swing) for the number in a hit's line, so the coat's sum is written once. Taken's Hit arm is Hit(var damage) => Math.Max(0, damage - 3).",
                Solution = """
                    const int MaxHealth = 60;
                    int health = MaxHealth;
                    Outcome[] swings = [new Hit(14), new Miss(), new Critical(20, "knocked down"), new Graze(2), new Hit(9)];

                    foreach (Outcome swing in swings)
                    {
                        health -= Taken(swing);
                        Console.WriteLine($"{Describe(swing)} Health: {health}/{MaxHealth}");
                    }

                    Console.WriteLine($"Ayla stands with {health} health.");

                    int Taken(Outcome swing) => swing switch
                    {
                        Miss => 0,
                        Hit(var damage) => Math.Max(0, damage - 3),
                        Critical(var damage, _) => damage,
                        Graze(var damage) => damage,
                        _ => 0,
                    };

                    string Describe(Outcome swing) => swing switch
                    {
                        Miss => "The bandit's blade goes wide.",
                        Hit => $"The bandit's blade bites - {Taken(swing)} damage. Your coat turns 3.",
                        Critical(var damage, var effect) => $"A brutal blow - {damage} damage - you are {effect}.",
                        Graze(var damage) => $"A scratch - {damage} damage.",
                        _ => "(a swing nobody planned for)",
                    };

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Critical(int Damage, string Effect) : Outcome;
                    sealed record Graze(int Damage) : Outcome;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.18.3.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS8510**: The pattern has already been handled by a previous arm of the switch expression. Fix it so it prints:

                    ```text
                    A crushing blow!
                    You hit for 6.
                    ```
                    """,
                BrokenCode = """
                    Outcome[] swings = [new Hit(25), new Hit(6)];

                    foreach (Outcome swing in swings)
                    {
                        Console.WriteLine(Describe(swing));
                    }

                    string Describe(Outcome swing) => swing switch
                    {
                        Miss => "You miss.",
                        Hit(var damage) => $"You hit for {damage}.",
                        Hit(>= 20) => "A crushing blow!",
                        _ => "(an outcome the log doesn't know)",
                    };

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    """,
                ExpectedOutput = "A crushing blow!\nYou hit for 6.",
                Hint = "Arms are tried from the top. Which arm catches every hit before the other gets a chance?",
                Solution = """
                    Outcome[] swings = [new Hit(25), new Hit(6)];

                    foreach (Outcome swing in swings)
                    {
                        Console.WriteLine(Describe(swing));
                    }

                    string Describe(Outcome swing) => swing switch
                    {
                        Miss => "You miss.",
                        Hit(>= 20) => "A crushing blow!",
                        Hit(var damage) => $"You hit for {damage}.",
                        _ => "(an outcome the log doesn't know)",
                    };

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    """,
            },
            new DebugDrill
            {
                Id = "2.18.3.d2",
                Prompt = """
                    This program prints its first line, then stops with a SwitchExpressionException. Before it ran, Sharpen showed warning **CS8509**. Fix the switch so it handles every case and ends with a `_` arm, and prints:

                    ```text
                    You hit for 7.
                    Your blade grazes the wolf for 2.
                    ```
                    """,
                BrokenCode = """
                    Outcome[] swings = [new Hit(7), new Graze(2)];

                    foreach (Outcome swing in swings)
                    {
                        string line = swing switch
                        {
                            Miss => "You miss.",
                            Hit(var damage) => $"You hit for {damage}.",
                        };
                        Console.WriteLine(line);
                    }

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Graze(int Damage) : Outcome;
                    """,
                ExpectedOutput = "You hit for 7.\nYour blade grazes the wolf for 2.",
                Hint = "Which case has no arm? Add one for it, and a _ arm at the end for anything nobody planned for.",
                Solution = """
                    Outcome[] swings = [new Hit(7), new Graze(2)];

                    foreach (Outcome swing in swings)
                    {
                        string line = swing switch
                        {
                            Miss => "You miss.",
                            Hit(var damage) => $"You hit for {damage}.",
                            Graze(var damage) => $"Your blade grazes the wolf for {damage}.",
                            _ => "(an outcome the log doesn't know)",
                        };
                        Console.WriteLine(line);
                    }

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    sealed record Graze(int Damage) : Outcome;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A switch over Outcome has arms for Miss, Hit and Critical, which are all its cases. Why does it still need a _ arm?",
                null,
                ["The compiler can't know there are no other cases, so it warns CS8509 without one", "Because every switch needs exactly four arms", "Because Miss has no data", "It doesn't: the compiler sees that the three cases are all of them"],
                0,
                "Any code could declare another record derived from Outcome, so the compiler treats the switch as not exhaustive until _ covers the rest."),
            new QuizQuestion(
                "What does the arm Hit(var damage) => damage do?",
                null,
                ["Checks the value is a Hit, then takes its Damage out into a new variable called damage", "Makes a new Hit", "Checks that a variable called damage exists", "Changes the hit's damage"],
                0,
                "It's a positional pattern with the case's name in front. It checks the type, then uses the record's Deconstruct."),
            new QuizQuestion(
                "Which order of arms compiles and gives heavy hits their own line?",
                null,
                ["Hit(>= 20) first, then Hit(var damage)", "Hit(var damage) first, then Hit(>= 20)", "Either order works the same", "_ first, then the Hit arms"],
                0,
                "Arms are tried from the top. Hit(var damage) matches every hit, so anything below it for hits can never be reached: CS8510."),
            new QuizQuestion(
                "You add a case, sealed record Graze(int Damage) : Outcome;. What does the compiler tell you about switches that don't handle it?",
                null,
                ["Nothing: each sends a graze to its _ arm, so you add the arms yourself", "It lists every switch that needs a Graze arm", "It refuses to compile until every switch has one", "It adds the arms for you"],
                0,
                "The _ arm covers Graze, so there's no warning. Keep the switches over one union together, and search for the union's name when you add a case."),
            new QuizQuestion(
                "What makes a good answer for a union switch's _ arm?",
                null,
                ["Something that plainly shows a case was missed", "The answer for the most common case", "An empty string, so nothing shows", "Whatever the first arm gives"],
                0,
                "A _ arm that looks like a real answer hides a forgotten case. One that's plainly wrong shows it the first time it happens."),
        ],
        RecapCards =
        [
            new RecapCard("2.18.3.c1", "How do you take a case's data out in a switch?", "With a positional pattern: Hit(var damage) => ... checks the case and puts its Damage in damage."),
            new RecapCard("2.18.3.c2", "Why does a switch over a union need _ even when every case has an arm?", "The compiler can't know no other case will be added, so without _ it warns CS8509."),
            new RecapCard("2.18.3.c3", "How do you give part of a case its own arm?", "Put a pattern in the brackets, such as Hit(>= 20), above the arm for the whole case."),
            new RecapCard("2.18.3.c4", "What must you do when you add a case to a union?", "Add an arm for it to every switch over the union yourself: the _ arms hide the ones you miss."),
        ],
    };

    private static LessonContent ResultsAndErrors() => new()
    {
        LessonId = "2.18.4",
        Concept = """
            Plenty of game actions can fail, and fail in more than one way. Buying a lantern works, or you're short of gold, or the shop has none left. Learning a spell works, or your level is too low, or you know it already. You've met a few ways for a method to say "that didn't work":

            - Hand back a bool, with the answer in an out parameter, as int.TryParse does (lesson 1.4.8). The caller learns that it failed, but not why.
            - Hand back null (lesson 2.5.4). Nothing, but no reason either.
            - Hand back a sentinel value such as -1 (lesson 2.5.5), which is easy to mistake for a real answer.
            - Print a message inside the method. Then the method decides what the screen says, and code that only wanted to check can't keep quiet.

            A **result type** is a type whose value is either a success with its data or a failure with its reason. With this unit's tools, it's a union whose cases are the ways things can turn out:

            ```
            abstract record Purchase;
            sealed record Bought(string Item, int GoldLeft) : Purchase;
            sealed record TooPoor(int Shortfall) : Purchase;
            sealed record SoldOut(string Item) : Purchase;
            ```

            The method that does the work hands one back, and prints nothing:

            ```
            Purchase Buy(string item, int price, int stock, int gold)
            {
                if (stock == 0)
                {
                    return new SoldOut(item);
                }

                if (gold < price)
                {
                    return new TooPoor(price - gold);
                }

                return new Bought(item, gold - price);
            }
            ```

            The caller decides what each case means for it:

            ```
            string message = Buy("lantern", 12, 3, 9) switch
            {
                Bought(var item, var left) => $"You buy the {item}. {left} gold left.",
                TooPoor(var shortfall) => $"You're {shortfall} gold short.",
                SoldOut(var item) => $"The {item}s are sold out.",
                _ => "(a purchase nobody planned for)",
            };
            Console.WriteLine(message);
            ```

            ```text
            You're 3 gold short.
            ```

            **Piece by piece:**

            - Each failure is a case with its own data. TooPoor knows how short you are, so the message can say so.
            - The success is a case too, carrying what the caller needs next: here, the gold left.
            - Buy only works out what happened. The caller chooses the words, or no words at all.
            - The caller can't reach GoldLeft without matching Bought first, so it can't forget that buying might fail.

            Think of a letter back from the Ember Guild about joining. It always says which: "Accepted: report to the hall on Monday", or "Not yet: come back at level 5". It never just says "no", and it never makes you guess whether it said yes.

            **One result for many jobs.** When the only thing a failure needs to say is why, in words, one generic result type (unit 2.13) can serve every method:

            ```
            abstract record Result<T>;
            sealed record Ok<T>(T Value) : Result<T>;
            sealed record Failed<T>(string Reason) : Result<T>;
            ```

            A `Result<int>` is a whole number or a reason; a `Result<string>` is some text or a reason. Here's a method that reads a level the player typed:

            ```
            Result<int> ReadLevel(string text)
            {
                if (!int.TryParse(text, out int level))
                {
                    return new Failed<int>("That isn't a number.");
                }

                if (level is < 1 or > 60)
                {
                    return new Failed<int>("Levels go from 1 to 60.");
                }

                return new Ok<int>(level);
            }
            ```

            Match it with type patterns, type arguments and all: `Ok<int> ok => $"Level {ok.Value}."` and `Failed<int> failed => failed.Reason`. A specific result type such as Purchase says more, because TooPoor's Shortfall is a number the shop screen can use. Use specific ones for the game's important actions, and a generic one for simple checks. Units 3.10 and 4.2 come back to results.

            **Results or exceptions.** Unit 4.1 teaches exceptions, which stop the program when something goes wrong that nobody planned for. A result is for failures that are a normal part of play. Being short of gold isn't a crash; it's a message, and the game carries on.

            **The rules:**

            1. Give the result a case for success, holding what the caller needs, and a case for each way it can fail, holding the reason.
            2. Name each failure after what went wrong, such as TooPoor or SoldOut.
            3. The method hands back the result and prints nothing.
            4. The caller matches every case, success and failures alike.

            **Common mistakes:**

            - Using the success's data without matching it: `Buy("rope", 3, 5, 10).GoldLeft` is **CS1061**, 'Purchase' does not contain a definition for 'GoldLeft'.
            - A switch that makes different cases, stored in var: `var check = level switch { >= 1 => new Ok<int>(level), _ => new Failed<int>("Too low.") };` is **CS8506**, No best type was found for the switch expression. Neither case is the other, so the compiler can't choose. Say the type instead: `Result<int> check = ...`. The same switch is fine as the body of a method that returns `Result<int>`, because the return type says what it should be.
            - Printing inside the method as well as returning a result. Then every caller gets the message, wanted or not.
            """,
        UnderTheHood = """
            .NET's own TryParse methods are an older kind of result: a bool for success, and the value through an out parameter. They can't carry a reason, which is fine for "is this a number?", where there's only one way to fail. Game rules usually have several, and the player deserves to know which.

            Each result is a small object on the heap, made, matched and then dropped. The garbage collector (lesson 2.11.2) clears them away, and for a shop, a menu or a turn of combat, the cost is too small to notice.

            `Ok<int>` and `Ok<string>` are different types, made from one generic record, and each derives from the matching Result: `Ok<int>` from `Result<int>`, and `Ok<string>` from `Result<string>`. That's why a pattern has to name the type argument. An `Ok<string>` can never turn up in a `Result<int>`, and the compiler stops you trying to match one there.

            When a switch expression's arms make different cases, it has no type of its own. It takes the type from where its value goes: a variable declared with a type, or a method's return type. With var, there's nowhere to take a type from, and that's CS8506.
            """,
        Examples =
        [
            new WorkedExample(
                "The ferry",
                """
                Console.WriteLine(Describe(TakeFerry(10)));
                Console.WriteLine(Describe(TakeFerry(3)));

                Crossing TakeFerry(int gold)
                {
                    const int Fare = 4;
                    if (gold < Fare)
                    {
                        return new CantPay(Fare - gold);
                    }

                    return new Crossed(gold - Fare);
                }

                string Describe(Crossing crossing) => crossing switch
                {
                    Crossed(var left) => $"You cross the river. {left} gold left.",
                    CantPay(var shortfall) => $"The ferryman wants {shortfall} more gold.",
                    _ => "(a crossing nobody planned for)",
                };

                abstract record Crossing;
                sealed record Crossed(int GoldLeft) : Crossing;
                sealed record CantPay(int Shortfall) : Crossing;
                """,
                """
                This prints:

                ```text
                You cross the river. 6 gold left.
                The ferryman wants 1 more gold.
                ```

                The smallest result there is: one way to succeed and one way to fail. TakeFerry works out what happened and hands it back; Describe turns it into words.

                The failure carries its reason as data: how much gold is missing. That's what lets the message be exact, instead of a plain "you can't".

                **Try this:** add a third case, `sealed record NoFerry : Crossing;`, for when the river is in flood. Give TakeFerry a bool parameter for the flood, check it first, and add an arm for it.
                """),
            new WorkedExample(
                "The general store",
                """
                Console.WriteLine(Describe(Buy("lantern", 12, 3, 20)));
                Console.WriteLine(Describe(Buy("rope", 3, 0, 20)));
                Console.WriteLine(Describe(Buy("tent", 25, 1, 20)));

                Purchase Buy(string item, int price, int stock, int gold)
                {
                    if (stock == 0)
                    {
                        return new SoldOut(item);
                    }

                    if (gold < price)
                    {
                        return new TooPoor(price - gold);
                    }

                    return new Bought(item, gold - price);
                }

                string Describe(Purchase purchase) => purchase switch
                {
                    Bought(var item, var left) => $"You buy the {item}. {left} gold left.",
                    TooPoor(var shortfall) => $"You're {shortfall} gold short.",
                    SoldOut(var item) => $"Sorry, the {item} is sold out.",
                    _ => "(a purchase nobody planned for)",
                };

                abstract record Purchase;
                sealed record Bought(string Item, int GoldLeft) : Purchase;
                sealed record TooPoor(int Shortfall) : Purchase;
                sealed record SoldOut(string Item) : Purchase;
                """,
                """
                This prints:

                ```text
                You buy the lantern. 8 gold left.
                Sorry, the rope is sold out.
                You're 5 gold short.
                ```

                Each call ends a different way, and each line says exactly why. Buy checks the stock before the gold, so the rope is sold out even though you could afford it: the order of the checks decides which failure you hear about.

                **Try this:** buy a tent with 30 gold instead of 20. The same Describe now prints a success.
                """),
            new WorkedExample(
                "Reading a level",
                """
                string[] typed = ["12", "abc", "75"];

                foreach (string text in typed)
                {
                    string line = ReadLevel(text) switch
                    {
                        Ok<int> ok => $"level {ok.Value}",
                        Failed<int> failed => failed.Reason,
                        _ => "(a result nobody planned for)",
                    };
                    Console.WriteLine($"{text} -> {line}");
                }

                Result<int> ReadLevel(string text)
                {
                    if (!int.TryParse(text, out int level))
                    {
                        return new Failed<int>("not a number");
                    }

                    if (level is < 1 or > 60)
                    {
                        return new Failed<int>("levels go from 1 to 60");
                    }

                    return new Ok<int>(level);
                }

                abstract record Result<T>;
                sealed record Ok<T>(T Value) : Result<T>;
                sealed record Failed<T>(string Reason) : Result<T>;
                """,
                """
                This prints:

                ```text
                12 -> level 12
                abc -> not a number
                75 -> levels go from 1 to 60
                ```

                ReadLevel hands back a `Result<int>`. When the text is a level, the success holds the number; otherwise, the failure holds a reason in words.

                The switch names the type argument in each pattern, `Ok<int>` and `Failed<int>`, because they're the cases of `Result<int>` in particular. int.TryParse alone could only have said "no" to both abc and 75; the result says why.

                **Try this:** add "0" to the array. It's a number, so it gets past TryParse, and the range check turns it away.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Describe(Buy("rope", 3, 0, 2)));

                Purchase Buy(string item, int price, int stock, int gold)
                {
                    if (stock == 0)
                    {
                        return new SoldOut(item);
                    }

                    if (gold < price)
                    {
                        return new TooPoor(price - gold);
                    }

                    return new Bought(item, gold - price);
                }

                string Describe(Purchase purchase) => purchase switch
                {
                    Bought(var item, _) => $"Bought the {item}.",
                    TooPoor(var shortfall) => $"{shortfall} gold short.",
                    SoldOut(var item) => $"No {item} left.",
                    _ => "?",
                };

                abstract record Purchase;
                sealed record Bought(string Item, int GoldLeft) : Purchase;
                sealed record TooPoor(int Shortfall) : Purchase;
                sealed record SoldOut(string Item) : Purchase;
                """,
                "What does this print?",
                ["No rope left.", "1 gold short.", "Both lines", "Bought the rope."],
                0,
                "The stock is checked first, and it's 0, so Buy returns SoldOut straight away. The gold is never looked at."),
            new PredictQuestion(
                """
                Result<int> check = new Failed<int>("Too heavy.");

                string line = check switch
                {
                    Ok<int> ok => $"Carried: {ok.Value}",
                    Failed<int> failed => failed.Reason,
                    _ => "?",
                };
                Console.WriteLine(line);

                abstract record Result<T>;
                sealed record Ok<T>(T Value) : Result<T>;
                sealed record Failed<T>(string Reason) : Result<T>;
                """,
                "What does this print?",
                ["Too heavy.", "Carried: 0", "?", "Failed { Reason = Too heavy. }"],
                0,
                "check holds a Failed<int>, so the second arm matches, and it gives the reason."),
            new PredictQuestion(
                """
                int level = 75;
                var check = level switch
                {
                    >= 1 and <= 60 => new Ok<int>(level),
                    _ => new Failed<int>("Levels go from 1 to 60."),
                };

                abstract record Result<T>;
                sealed record Ok<T>(T Value) : Result<T>;
                sealed record Failed<T>(string Reason) : Result<T>;
                """,
                "What does the compiler say?",
                ["Error CS8506: no best type was found for the switch expression", "Nothing: check is a Result<int>", "Nothing: check is a Failed<int>", "Warning CS8509: the switch isn't exhaustive"],
                0,
                "The arms make an Ok<int> and a Failed<int>, and neither is the other. With var there's nothing to say they're both Result<int>, so write Result<int> check instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.18.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The ferry",
                Prompt = """
                    The ferry costs 4 gold. Write a result type for taking it: an abstract record `Crossing`, with the cases `Crossed` (an int `GoldLeft`) and `CantPay` (an int `Shortfall`). Write `Crossing TakeFerry(int gold)`, which hands back the right case and prints nothing, and a switch that turns a crossing into words. Try it with 10 gold and with 3:

                    ```text
                    You cross the river. 6 gold left.
                    The ferryman wants 1 more gold.
                    ```
                    """,
                ExpectedOutput = "You cross the river. 6 gold left.\nThe ferryman wants 1 more gold.",
                MustContain = ["abstract record Crossing", "Crossing TakeFerry(int gold)", "new CantPay("],
                MustNotContain = ["6 gold", "1 more"],
                Hint = "TakeFerry returns new CantPay(4 - gold) when gold is less than 4, and new Crossed(gold - 4) otherwise. The switch takes out each case's number with a positional pattern.",
                Solution = """
                    Console.WriteLine(Describe(TakeFerry(10)));
                    Console.WriteLine(Describe(TakeFerry(3)));

                    Crossing TakeFerry(int gold)
                    {
                        const int Fare = 4;
                        if (gold < Fare)
                        {
                            return new CantPay(Fare - gold);
                        }

                        return new Crossed(gold - Fare);
                    }

                    string Describe(Crossing crossing) => crossing switch
                    {
                        Crossed(var left) => $"You cross the river. {left} gold left.",
                        CantPay(var shortfall) => $"The ferryman wants {shortfall} more gold.",
                        _ => "(a crossing nobody planned for)",
                    };

                    abstract record Crossing;
                    sealed record Crossed(int GoldLeft) : Crossing;
                    sealed record CantPay(int Shortfall) : Crossing;
                    """,
            },
            new Exercise
            {
                Id = "2.18.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Sold out",
                Prompt = """
                    This shop can't yet say an item is sold out. Add a third failure: a sealed record `SoldOut`, with a string `Item`. Make Buy check the stock first, returning SoldOut when it's 0, and add an arm for it to Describe, so the program prints:

                    ```text
                    You buy the lantern. 8 gold left.
                    Sorry, the rope is sold out.
                    You're 5 gold short.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Describe(Buy("lantern", 12, 3, 20)));
                    Console.WriteLine(Describe(Buy("rope", 3, 0, 20)));
                    Console.WriteLine(Describe(Buy("tent", 25, 1, 20)));

                    Purchase Buy(string item, int price, int stock, int gold)
                    {
                        if (gold < price)
                        {
                            return new TooPoor(price - gold);
                        }

                        return new Bought(item, gold - price);
                    }

                    string Describe(Purchase purchase) => purchase switch
                    {
                        Bought(var item, var left) => $"You buy the {item}. {left} gold left.",
                        TooPoor(var shortfall) => $"You're {shortfall} gold short.",
                        _ => "(a purchase nobody planned for)",
                    };

                    abstract record Purchase;
                    sealed record Bought(string Item, int GoldLeft) : Purchase;
                    sealed record TooPoor(int Shortfall) : Purchase;
                    """,
                ExpectedOutput = "You buy the lantern. 8 gold left.\nSorry, the rope is sold out.\nYou're 5 gold short.",
                MustContain = ["sealed record SoldOut(string Item) : Purchase", "return new SoldOut(item)", "SoldOut(var "],
                MustNotContain = ["rope is sold"],
                Hint = "In Buy, if (stock == 0) return new SoldOut(item); goes before the gold check. The arm is SoldOut(var item) => $\"Sorry, the {item} is sold out.\"",
                Solution = """
                    Console.WriteLine(Describe(Buy("lantern", 12, 3, 20)));
                    Console.WriteLine(Describe(Buy("rope", 3, 0, 20)));
                    Console.WriteLine(Describe(Buy("tent", 25, 1, 20)));

                    Purchase Buy(string item, int price, int stock, int gold)
                    {
                        if (stock == 0)
                        {
                            return new SoldOut(item);
                        }

                        if (gold < price)
                        {
                            return new TooPoor(price - gold);
                        }

                        return new Bought(item, gold - price);
                    }

                    string Describe(Purchase purchase) => purchase switch
                    {
                        Bought(var item, var left) => $"You buy the {item}. {left} gold left.",
                        TooPoor(var shortfall) => $"You're {shortfall} gold short.",
                        SoldOut(var item) => $"Sorry, the {item} is sold out.",
                        _ => "(a purchase nobody planned for)",
                    };

                    abstract record Purchase;
                    sealed record Bought(string Item, int GoldLeft) : Purchase;
                    sealed record TooPoor(int Shortfall) : Purchase;
                    sealed record SoldOut(string Item) : Purchase;
                    """,
            },
            new Exercise
            {
                Id = "2.18.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The spell trainer",
                Prompt = """
                    Write a result type for learning a spell: an abstract record `Lesson`, with the cases `Learned` (a string `Spell`), `TooLow` (a string `Spell` and an int `LevelNeeded`) and `AlreadyKnown` (a string `Spell`). Write `Lesson Learn(string spell, int levelNeeded, int heroLevel, string[] known)`, which checks whether the hero knows the spell first, then the level.

                    A level 4 hero who already knows Spark asks to learn Spark (level 1), Frost lance (level 6) and Ward (level 3):

                    ```text
                    You already know Spark.
                    Frost lance needs level 6.
                    You learn Ward.
                    ```
                    """,
                ExpectedOutput = "You already know Spark.\nFrost lance needs level 6.\nYou learn Ward.",
                MustContain = ["abstract record Lesson", "Lesson Learn(string spell, int levelNeeded, int heroLevel, string[] known)", "new TooLow("],
                MustNotContain = ["know Spark", "level 6.", "learn Ward"],
                Hint = "Array.IndexOf(known, spell) >= 0 means the hero knows it (lesson 1.8.8). Then if heroLevel < levelNeeded, return new TooLow(spell, levelNeeded).",
                Solution = """
                    string[] spellbook = ["Spark"];
                    int level = 4;

                    Console.WriteLine(Describe(Learn("Spark", 1, level, spellbook)));
                    Console.WriteLine(Describe(Learn("Frost lance", 6, level, spellbook)));
                    Console.WriteLine(Describe(Learn("Ward", 3, level, spellbook)));

                    Lesson Learn(string spell, int levelNeeded, int heroLevel, string[] known)
                    {
                        if (Array.IndexOf(known, spell) >= 0)
                        {
                            return new AlreadyKnown(spell);
                        }

                        if (heroLevel < levelNeeded)
                        {
                            return new TooLow(spell, levelNeeded);
                        }

                        return new Learned(spell);
                    }

                    string Describe(Lesson lesson) => lesson switch
                    {
                        Learned(var spell) => $"You learn {spell}.",
                        TooLow(var spell, var needed) => $"{spell} needs level {needed}.",
                        AlreadyKnown(var spell) => $"You already know {spell}.",
                        _ => "(a lesson nobody planned for)",
                    };

                    abstract record Lesson;
                    sealed record Learned(string Spell) : Lesson;
                    sealed record TooLow(string Spell, int LevelNeeded) : Lesson;
                    sealed record AlreadyKnown(string Spell) : Lesson;
                    """,
            },
            new Exercise
            {
                Id = "2.18.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a general result",
                Prompt = """
                    Without looking back, write a generic result type: an abstract record `Result<T>`, with the cases `Ok<T>` (a `T Value`) and `Failed<T>` (a string `Reason`). Write `Result<int> ReadLevel(string text)`: a failure with the reason `not a number` when int.TryParse can't read the text, a failure with `levels go from 1 to 60` when the level is outside that range, and otherwise a success.

                    Read "12", "abc" and "75", and print each like this:

                    ```text
                    12 -> level 12
                    abc -> not a number
                    75 -> levels go from 1 to 60
                    ```
                    """,
                ExpectedOutput = "12 -> level 12\nabc -> not a number\n75 -> levels go from 1 to 60",
                MustContain = ["abstract record Result<T>", "sealed record Ok<T>(T Value) : Result<T>", "Result<int> ReadLevel(string text)", "Ok<int> "],
                MustNotContain = ["level 12"],
                Hint = "The cases are sealed record Ok<T>(T Value) : Result<T>; and the same for Failed<T> with a string Reason. Match with Ok<int> ok => $\"level {ok.Value}\" and Failed<int> failed => failed.Reason.",
                Solution = """
                    string[] typed = ["12", "abc", "75"];

                    foreach (string text in typed)
                    {
                        string line = ReadLevel(text) switch
                        {
                            Ok<int> ok => $"level {ok.Value}",
                            Failed<int> failed => failed.Reason,
                            _ => "(a result nobody planned for)",
                        };
                        Console.WriteLine($"{text} -> {line}");
                    }

                    Result<int> ReadLevel(string text)
                    {
                        if (!int.TryParse(text, out int level))
                        {
                            return new Failed<int>("not a number");
                        }

                        if (level is < 1 or > 60)
                        {
                            return new Failed<int>("levels go from 1 to 60");
                        }

                        return new Ok<int>(level);
                    }

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(string Reason) : Result<T>;
                    """,
            },
            new Exercise
            {
                Id = "2.18.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "No more -1",
                Prompt = """
                    DamageOf hands back -1, a sentinel value, for anything that isn't a weapon. Replace it with a result. Add the generic result type from this lesson, make DamageOf a `Result<int> DamageOf(string weapon)` whose failure says why, such as `a spoon is not a weapon`, and change the loop to match its cases. There should be no -1 left in the program:

                    ```text
                    sword: 8 damage
                    spoon: a spoon is not a weapon
                    axe: 10 damage
                    ```
                    """,
                StarterCode = """
                    string[] weapons = ["sword", "spoon", "axe"];

                    foreach (string weapon in weapons)
                    {
                        int damage = DamageOf(weapon);
                        if (damage == -1)
                        {
                            Console.WriteLine($"{weapon}: can't fight with that");
                        }
                        else
                        {
                            Console.WriteLine($"{weapon}: {damage} damage");
                        }
                    }

                    int DamageOf(string weapon) => weapon switch
                    {
                        "sword" => 8,
                        "axe" => 10,
                        _ => -1,
                    };
                    """,
                ExpectedOutput = "sword: 8 damage\nspoon: a spoon is not a weapon\naxe: 10 damage",
                MustContain = ["Result<int> DamageOf(string weapon)", "new Failed<int>(", "Ok<int> "],
                MustNotContain = ["-1"],
                Hint = "Each arm of DamageOf's switch makes a case: \"sword\" => new Ok<int>(8), and _ => new Failed<int>($\"a {weapon} is not a weapon\"). The return type tells the switch what type to be.",
                Solution = """
                    string[] weapons = ["sword", "spoon", "axe"];

                    foreach (string weapon in weapons)
                    {
                        string line = DamageOf(weapon) switch
                        {
                            Ok<int> ok => $"{ok.Value} damage",
                            Failed<int> failed => failed.Reason,
                            _ => "(a result nobody planned for)",
                        };
                        Console.WriteLine($"{weapon}: {line}");
                    }

                    Result<int> DamageOf(string weapon) => weapon switch
                    {
                        "sword" => new Ok<int>(8),
                        "axe" => new Ok<int>(10),
                        _ => new Failed<int>($"a {weapon} is not a weapon"),
                    };

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(string Reason) : Result<T>;
                    """,
            },
            new Exercise
            {
                Id = "2.18.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A room at the inn",
                Prompt = """
                    A room at the Ember Rest costs 5 gold. Write a result type for asking for one: an abstract record `Stay`, with the cases `Rested` (an int `GoldLeft`), `Full` (no data) and `CantPay` (an int `Shortfall`). Write `Stay Rest(int gold, int roomsFree)`, which checks for a free room first, then the gold. Ask three times: with 12 gold and 2 rooms free, with 12 gold and none free, and with 3 gold and 1 room free:

                    ```text
                    You sleep well. 7 gold left.
                    Sorry, every room is taken.
                    A room is 5 gold. You need 2 more.
                    ```
                    """,
                ExpectedOutput = "You sleep well. 7 gold left.\nSorry, every room is taken.\nA room is 5 gold. You need 2 more.",
                MustContain = ["abstract record Stay", "Stay Rest(int gold, int roomsFree)", "sealed record Full : Stay"],
                MustNotContain = ["7 gold", "2 more"],
                Hint = "Keep the price in a const so the sums and the message share it. The CantPay arm is $\"A room is {Price} gold. You need {shortfall} more.\"",
                Solution = """
                    const int Price = 5;

                    Console.WriteLine(Describe(Rest(12, 2)));
                    Console.WriteLine(Describe(Rest(12, 0)));
                    Console.WriteLine(Describe(Rest(3, 1)));

                    Stay Rest(int gold, int roomsFree)
                    {
                        if (roomsFree == 0)
                        {
                            return new Full();
                        }

                        if (gold < Price)
                        {
                            return new CantPay(Price - gold);
                        }

                        return new Rested(gold - Price);
                    }

                    string Describe(Stay stay) => stay switch
                    {
                        Rested(var left) => $"You sleep well. {left} gold left.",
                        Full => "Sorry, every room is taken.",
                        CantPay(var shortfall) => $"A room is {Price} gold. You need {shortfall} more.",
                        _ => "(a stay nobody planned for)",
                    };

                    abstract record Stay;
                    sealed record Rested(int GoldLeft) : Stay;
                    sealed record Full : Stay;
                    sealed record CantPay(int Shortfall) : Stay;
                    """,
            },
            new Exercise
            {
                Id = "2.18.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Which way?",
                Prompt = """
                    Write the generic result type from this lesson, and `Result<string> ReadDirection(string typed)`: n, s, e and w succeed with north, south, east and west, and anything else fails with the reason `There's no way "up". Try n, s, e or w.`, naming what was typed.

                    Ask `Which way?` three times. Print `You head north.` for a success, or the reason for a failure. If the player types `n`, `up` and `w`:

                    ```text
                    Which way?
                    You head north.
                    Which way?
                    There's no way "up". Try n, s, e or w.
                    Which way?
                    You head west.
                    ```
                    """,
                Input = ["n", "up", "w"],
                ExpectedOutput = "Which way?\nYou head north.\nWhich way?\nThere's no way \"up\". Try n, s, e or w.\nWhich way?\nYou head west.",
                MustContain = ["Result<string> ReadDirection(string typed)", "Ok<string>", "Failed<string>"],
                MustNotContain = ["head north", "head west"],
                Hint = "ReadDirection can be a switch: \"n\" => new Ok<string>(\"north\"), and so on, with _ => new Failed<string>(...) last. Write \\\" for each quote inside the reason.",
                Solution = """
                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine("Which way?");
                        string typed = Console.ReadLine() ?? "";
                        string line = ReadDirection(typed) switch
                        {
                            Ok<string> ok => $"You head {ok.Value}.",
                            Failed<string> failed => failed.Reason,
                            _ => "(a result nobody planned for)",
                        };
                        Console.WriteLine(line);
                    }

                    Result<string> ReadDirection(string typed) => typed switch
                    {
                        "n" => new Ok<string>("north"),
                        "s" => new Ok<string>("south"),
                        "e" => new Ok<string>("east"),
                        "w" => new Ok<string>("west"),
                        _ => new Failed<string>($"There's no way \"{typed}\". Try n, s, e or w."),
                    };

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(string Reason) : Result<T>;
                    """,
            },
            new Exercise
            {
                Id = "2.18.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The shopping trip",
                Prompt = """
                    Ayla has 20 gold and a shopping list. Write a result type `Purchase`, with the cases `Bought` (a string `Item` and an int `GoldLeft`), `TooPoor` (a string `Item` and an int `Shortfall`) and `SoldOut` (a string `Item`), and `Purchase Buy(string item, int price, int stock, int gold)`, which checks the stock first.

                    Keep the list as an array of `(string Item, int Price, int Stock)` tuples: rope at 3 with 2 in stock, a lantern at 12 with none, a tent at 25 with 1, and a torch at 1 with 5. Try to buy one of each in order. After each success, Ayla's gold is the GoldLeft it holds. Print a line for each, then how many she bought:

                    ```text
                    You buy the rope. 17 gold left.
                    The lanterns are sold out.
                    You're 8 gold short of the tent.
                    You buy the torch. 16 gold left.
                    Bought 2 of 4.
                    ```
                    """,
                ExpectedOutput = "You buy the rope. 17 gold left.\nThe lanterns are sold out.\nYou're 8 gold short of the tent.\nYou buy the torch. 16 gold left.\nBought 2 of 4.",
                MustContain = ["abstract record Purchase", "Purchase Buy(string item, int price, int stock, int gold)", "is Bought"],
                MustNotContain = ["17 gold", "16 gold", "8 gold", "Bought 2"],
                Hint = "foreach (var (item, price, stock) in shopping) unpacks each tuple. Keep the result in a Purchase variable; if (purchase is Bought success), set the gold to success.GoldLeft and count it. Then print Describe(purchase).",
                Solution = """
                    int purse = 20;
                    int bought = 0;
                    (string Item, int Price, int Stock)[] shopping = [("rope", 3, 2), ("lantern", 12, 0), ("tent", 25, 1), ("torch", 1, 5)];

                    foreach (var (item, price, stock) in shopping)
                    {
                        Purchase purchase = Buy(item, price, stock, purse);
                        if (purchase is Bought success)
                        {
                            purse = success.GoldLeft;
                            bought++;
                        }

                        Console.WriteLine(Describe(purchase));
                    }

                    Console.WriteLine($"Bought {bought} of {shopping.Length}.");

                    Purchase Buy(string item, int price, int stock, int gold)
                    {
                        if (stock == 0)
                        {
                            return new SoldOut(item);
                        }

                        if (gold < price)
                        {
                            return new TooPoor(item, price - gold);
                        }

                        return new Bought(item, gold - price);
                    }

                    string Describe(Purchase purchase) => purchase switch
                    {
                        Bought(var item, var left) => $"You buy the {item}. {left} gold left.",
                        TooPoor(var item, var shortfall) => $"You're {shortfall} gold short of the {item}.",
                        SoldOut(var item) => $"The {item}s are sold out.",
                        _ => "(a purchase nobody planned for)",
                    };

                    abstract record Purchase;
                    sealed record Bought(string Item, int GoldLeft) : Purchase;
                    sealed record TooPoor(string Item, int Shortfall) : Purchase;
                    sealed record SoldOut(string Item) : Purchase;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.18.4.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS1061**: 'Purchase' does not contain a definition for 'GoldLeft'. Fix it so it only reads GoldLeft when the purchase worked, and prints:

                    ```text
                    Gold left: 7
                    ```
                    """,
                BrokenCode = """
                    Purchase purchase = Buy("rope", 3, 10);
                    Console.WriteLine($"Gold left: {purchase.GoldLeft}");

                    Purchase Buy(string item, int price, int gold)
                    {
                        if (gold < price)
                        {
                            return new TooPoor(price - gold);
                        }

                        return new Bought(item, gold - price);
                    }

                    abstract record Purchase;
                    sealed record Bought(string Item, int GoldLeft) : Purchase;
                    sealed record TooPoor(int Shortfall) : Purchase;
                    """,
                ExpectedOutput = "Gold left: 7",
                Hint = "purchase is a Purchase, and only one of its cases has GoldLeft. Check for that case with a type pattern that names it.",
                Solution = """
                    Purchase purchase = Buy("rope", 3, 10);
                    if (purchase is Bought bought)
                    {
                        Console.WriteLine($"Gold left: {bought.GoldLeft}");
                    }

                    Purchase Buy(string item, int price, int gold)
                    {
                        if (gold < price)
                        {
                            return new TooPoor(price - gold);
                        }

                        return new Bought(item, gold - price);
                    }

                    abstract record Purchase;
                    sealed record Bought(string Item, int GoldLeft) : Purchase;
                    sealed record TooPoor(int Shortfall) : Purchase;
                    """,
            },
            new DebugDrill
            {
                Id = "2.18.4.d2",
                Prompt = """
                    This program won't run. Sharpen reports **CS8506**: No best type was found for the switch expression. Fix it so it prints:

                    ```text
                    Levels go from 1 to 60.
                    ```
                    """,
                BrokenCode = """
                    int level = 75;
                    var check = level switch
                    {
                        >= 1 and <= 60 => new Ok<int>(level),
                        _ => new Failed<int>("Levels go from 1 to 60."),
                    };

                    string line = check switch
                    {
                        Ok<int> ok => $"Level {ok.Value}.",
                        Failed<int> failed => failed.Reason,
                        _ => "(a result nobody planned for)",
                    };
                    Console.WriteLine(line);

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(string Reason) : Result<T>;
                    """,
                ExpectedOutput = "Levels go from 1 to 60.",
                Hint = "The two arms make two different cases. What single type are they both? Say it where var is.",
                Solution = """
                    int level = 75;
                    Result<int> check = level switch
                    {
                        >= 1 and <= 60 => new Ok<int>(level),
                        _ => new Failed<int>("Levels go from 1 to 60."),
                    };

                    string line = check switch
                    {
                        Ok<int> ok => $"Level {ok.Value}.",
                        Failed<int> failed => failed.Reason,
                        _ => "(a result nobody planned for)",
                    };
                    Console.WriteLine(line);

                    abstract record Result<T>;
                    sealed record Ok<T>(T Value) : Result<T>;
                    sealed record Failed<T>(string Reason) : Result<T>;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a result type?",
                null,
                ["A type whose value is either a success with its data or a failure with its reason", "A method's return type when it returns int", "The type of the last value a program prints", "An exception that carries a message"],
                0,
                "A result is a union of the ways an action can turn out. Every failure says why, and the success carries what the caller needs next."),
            new QuizQuestion(
                "Why is a result better than a bool for Buy?",
                null,
                ["A bool can only say it failed; a result says why, with data such as how much gold is missing", "A bool can't be returned from a method", "A result is always faster", "A bool needs an exception to work"],
                0,
                "true or false loses the reason. TooPoor(5) and SoldOut(\"rope\") each tell the caller exactly what went wrong."),
            new QuizQuestion(
                "Where should the message \"You're 5 gold short.\" be printed?",
                null,
                ["By the caller, after matching the result", "Inside Buy, before it returns", "In TooPoor's constructor", "Nowhere: results can't be turned into text"],
                0,
                "Buy only works out what happened. The caller decides what to say, or to say nothing at all."),
            new QuizQuestion(
                "When should a game use a result rather than an exception?",
                null,
                ["When the failure is a normal part of play, such as being short of gold", "Only when the program should stop", "Never: exceptions are always better", "Only for numbers"],
                0,
                "Exceptions (unit 4.1) are for things nobody planned for. A player short of gold is expected, so it's a result and a message."),
            new QuizQuestion(
                "How do you match the success of a Result<int>?",
                null,
                ["With Ok<int> ok => ..., naming the type argument", "With Ok ok => ..., leaving the type argument off", "With int value => ...", "With Result => ..."],
                0,
                "Ok<int> and Ok<string> are different types, so the pattern names the one this result can hold."),
        ],
        RecapCards =
        [
            new RecapCard("2.18.4.c1", "What is a result type?", "A type whose value is either a success with its data or a failure with its reason, written as a union of cases."),
            new RecapCard("2.18.4.c2", "Who prints the message when an action fails?", "The caller, after matching the result. The method only hands back what happened."),
            new RecapCard("2.18.4.c3", "What's a generic result type?", "abstract record Result<T>; with sealed record Ok<T>(T Value) and sealed record Failed<T>(string Reason), both deriving from Result<T>."),
            new RecapCard("2.18.4.c4", "Why does var check = level switch { ... new Ok<int>(...), _ => new Failed<int>(...) }; fail?", "CS8506: the arms make different cases and var gives no type to choose. Write Result<int> check instead."),
        ],
    };

    private static LessonContent EnumsInheritanceOrRecordCases() => new()
    {
        LessonId = "2.18.5",
        Concept = """
            You now have three ways to say "one of several kinds", and each fits a different job. Pick the wrong one and the code fights you every time the game grows. This lesson puts the choice together.

            **An enum.** A fixed list of names (lesson 1.16.1). Each value is only which one it is, with no data of its own. It fits rarity, the seasons, a direction, or the range in a fight: engaged, near or far.

            **A class family.** Each kind is a class that brings its own behaviour (lessons 2.8.7 and 2.9.6). Code that uses them says what to do, such as "attack", and each kind does it its own way. It fits monsters, abilities and usable items: kinds that do things, whose list keeps growing.

            **Record cases.** Each kind is a small record holding only its own data, as in this unit, and the code that uses them decides what to do, with a switch. They fit a swing's outcome, a purchase's result, a loot drop or a command the player typed: a short, settled list of kinds of data, which different parts of the program each handle their own way.

            **Two directions of change.** The real difference between a class family and record cases is what's easy to add later:

            - With a class family, a new kind is easy: one new class, and the compiler makes sure it has every abstract member (**CS0534** if one is missing). A new operation is harder: a new abstract member, written again in every class.
            - With record cases, a new operation is easy: one new method with a switch, all in one place. A new case is harder: an arm in every switch, and the `_` arms won't tell you which ones you've missed.

            So ask which will grow. Emberfall will gain monsters for years, so monsters are a class family. A swing will only ever miss, hit or crit, but the log, the damage counter, the bard's song and the achievements will each want to do something different with it, so outcomes are record cases.

            Think of a tavern. The list of ales chalked on the board is an enum: only names. The staff are a class family: the cook, the barkeep and the bard each know how to do their own job, and hiring a juggler changes nobody else's. The orders are record cases: a drink, a meal and how it's cooked, a room and for how many nights. Each order has a different shape, and the kitchen, the bar and the till each deal with every kind of order in their own way.

            **Four questions, in order:**

            1. Does it have an identity, and change as the game runs, like a hero or a wolf in a fight? Make it a class (lesson 2.12.7), never a record case.
            2. Do the kinds carry no data of their own? Make it an enum.
            3. Does each kind have behaviour of its own, and will new kinds keep coming? Make it a class family, with abstract or virtual members.
            4. Is it a short, settled list of kinds of data, which several parts of the program handle in their own ways? Make it record cases.

            **They mix.** An enum can sit inside a case, as in `sealed record Gear(string Name, Rarity Rarity) : Loot;`. A class family can hand back record cases:

            ```
            abstract class Monster
            {
                public abstract string Name { get; }
                public abstract Outcome Attack(int roll);
            }

            class Wolf : Monster
            {
                public override string Name => "The wolf";

                public override Outcome Attack(int roll) => roll switch
                {
                    >= 10 => new Hit(7),
                    _ => new Miss(),
                };
            }
            ```

            Each monster decides how it attacks: that's its behaviour. What the attack did is data, an Outcome, which the log and the damage counter each take apart their own way. As in lesson 2.18.4, the method's return type tells the switch what type to be.

            **Common mistakes:**

            - An enum with properties that only some of its values use, such as a Kind enum next to a Gold that only coins need. That's lesson 2.18.1's one class with everything. Once the kinds carry different data, make them record cases.
            - Record cases for kinds that keep growing and each behave their own way, such as monsters. Every new monster then means an arm in every switch. Make them a class family.
            - A record case for something with an identity. Two wolves with the same health would be equal, and damage to one would mean making a new wolf.
            - A class family for plain data. If Hit and Miss had virtual members for the log, the damage counter and the bard's song, every new screen would add a member to every class.
            """,
        UnderTheHood = """
            Programmers have a name for the trade-off between class families and record cases: the expression problem. One way makes new kinds cheap and new operations dear; the other, the opposite. Neither is better in general. The question is always which of the two your program will need more of.

            Underneath, a class family and record cases are built the same way: an abstract base, and a derived type for each kind. The difference is where the code lives. In a class family, the code for a kind sits in that kind's class, as overrides. With record cases, the code for an operation sits in one method, as a switch.

            All three are fast. A switch on an enum compares whole numbers, since each enum value is one (lesson 1.16.3), and the compiler can often turn it into a single jump to the right arm. A switch over cases checks types from the top, and checks against sealed types are quick. A virtual call looks up the override for the object's runtime type. For a game's rules, the differences are far too small to matter, so choose whatever makes the code clearest.
            """,
        Examples =
        [
            new WorkedExample(
                "Range is an enum",
                """
                Distance[] ranges = [Distance.Engaged, Distance.Near, Distance.Far];

                foreach (Distance range in ranges)
                {
                    Console.WriteLine($"{range}: {Weapons(range)}");
                }

                string Weapons(Distance range) => range switch
                {
                    Distance.Engaged => "swords and axes",
                    Distance.Near => "spears and spells",
                    Distance.Far => "bows and slings",
                    _ => "(a range nobody planned for)",
                };

                enum Distance
                {
                    Engaged,
                    Near,
                    Far,
                }
                """,
                """
                This prints:

                ```text
                Engaged: swords and axes
                Near: spears and spells
                Far: bows and slings
                ```

                The range in a fight is only which one it is: there's nothing more to know about "near". So it's an enum, and the switch picks a value for each name.

                It's called Distance rather than Range, because .NET already has a type called Range, the one that `..` uses (lesson 1.15.2), and a name of your own that clashes with one you use every day is confusing to read.

                **Try this:** add a fourth value, `Hidden`, for an enemy you can't see, with the weapons `none until it shows itself`.
                """),
            new WorkedExample(
                "Monsters that hand back outcomes",
                """
                (Monster Foe, int Roll)[] turns = [(new Wolf(), 14), (new Ghost(), 20), (new Wolf(), 3), (new Ghost(), 9)];

                foreach (var (foe, roll) in turns)
                {
                    Outcome outcome = foe.Attack(roll);
                    Console.WriteLine($"{foe.Name} {Describe(outcome)}");
                }

                string Describe(Outcome outcome) => outcome switch
                {
                    Miss => "misses.",
                    Hit(var damage) => $"hits you for {damage}.",
                    Critical(var damage, var effect) => $"lands a critical: {damage} damage, and you are {effect}.",
                    _ => "(an outcome the log doesn't know)",
                };

                abstract class Monster
                {
                    public abstract string Name { get; }
                    public abstract Outcome Attack(int roll);
                }

                class Wolf : Monster
                {
                    public override string Name => "The wolf";

                    public override Outcome Attack(int roll) => roll switch
                    {
                        >= 10 => new Hit(7),
                        _ => new Miss(),
                    };
                }

                class Ghost : Monster
                {
                    public override string Name => "The ghost";

                    public override Outcome Attack(int roll) => roll switch
                    {
                        20 => new Critical(12, "chilled"),
                        >= 8 => new Hit(5),
                        _ => new Miss(),
                    };
                }

                abstract record Outcome;
                sealed record Miss : Outcome;
                sealed record Hit(int Damage) : Outcome;
                sealed record Critical(int Damage, string Effect) : Outcome;
                """,
                """
                This prints:

                ```text
                The wolf hits you for 7.
                The ghost lands a critical: 12 damage, and you are chilled.
                The wolf misses.
                The ghost hits you for 5.
                ```

                Monsters are a class family: each one decides how it attacks, in its own override, and a new monster would be one new class. What an attack does is record cases, and Describe, at the call site, turns any of them into words. Neither needs to know about the other's insides.

                The turns are an array of tuples (lesson 1.16.5), each a monster and its roll, unpacked by the foreach.

                **Try this:** add a Spider class whose Attack hits for 6 on any roll of 5 or more. Nothing else in the program changes.
                """),
            new WorkedExample(
                "From an enum to cases",
                """
                Loot[] drops = [new Coins(12), new NoDrop(), new Item("wolf pelt")];

                foreach (Loot drop in drops)
                {
                    string text = drop switch
                    {
                        NoDrop => "nothing",
                        Coins(var gold) => $"{gold} gold",
                        Item(var name) => $"a {name}",
                        _ => "(a drop nobody planned for)",
                    };
                    Console.WriteLine(text);
                }

                abstract record Loot;
                sealed record NoDrop : Loot;
                sealed record Coins(int Gold) : Loot;
                sealed record Item(string Name) : Loot;
                """,
                """
                This prints:

                ```text
                12 gold
                nothing
                a wolf pelt
                ```

                This began life as an enum, `DropKind`, with the values Nothing, Coins and Item, and each drop was a tuple of a DropKind, a Gold and a Name. A drop of nothing still had a Gold and a Name, and coins still had a Name: data that meant nothing. Once the kinds carried different data, an enum was the wrong tool.

                As cases, each drop holds exactly what it needs. Coins can't be made without an amount, and an item can't be made without a name.

                **Try this:** add a case `Goods(string Name, int Count)` for things such as 3 bundles of herbs, and an arm for it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Monster foe = new Bat();
                string line = foe.Attack(12) switch
                {
                    Miss => "It misses.",
                    Hit(var damage) => $"It bites for {damage}.",
                    _ => "?",
                };
                Console.WriteLine(line);

                abstract class Monster
                {
                    public abstract Outcome Attack(int roll);
                }

                class Bat : Monster
                {
                    public override Outcome Attack(int roll) => roll switch
                    {
                        >= 15 => new Hit(4),
                        _ => new Miss(),
                    };
                }

                abstract record Outcome;
                sealed record Miss : Outcome;
                sealed record Hit(int Damage) : Outcome;
                """,
                "What does this print?",
                ["It misses.", "It bites for 4.", "?", "It bites for 12."],
                0,
                "The bat's own Attack decides: 12 isn't 15 or more, so it hands back a Miss. The switch at the call site turns that into words."),
            new PredictQuestion(
                """
                abstract class Monster
                {
                    public abstract string Name { get; }
                    public abstract int Damage();
                }

                class Spider : Monster
                {
                    public override string Name => "spider";
                }
                """,
                "What does the compiler say?",
                ["Error CS0534: Spider doesn't override Damage", "Nothing: Damage gives 0 for a spider", "Warning CS8509: the family isn't exhaustive", "Error CS0144: Monster is abstract"],
                0,
                "In a class family the compiler checks every new kind: each one must override every abstract member. That's why new kinds are easy to add safely."),
            new PredictQuestion(
                """
                Loot[] drops = [new Gear("Iron helm", Rarity.Common), new Coins(9), new Gear("Moonstone ring", Rarity.Epic)];
                int epics = 0;

                foreach (Loot drop in drops)
                {
                    if (drop is Gear(_, Rarity.Epic))
                    {
                        epics++;
                    }
                }

                Console.WriteLine(epics);

                enum Rarity
                {
                    Common,
                    Rare,
                    Epic,
                }

                abstract record Loot;
                sealed record Coins(int Gold) : Loot;
                sealed record Gear(string Name, Rarity Rarity) : Loot;
                """,
                "What does this print?",
                ["1", "2", "3", "0"],
                0,
                "Only the ring is Gear with the rarity Epic. The pattern checks the case, skips the name with _, and compares the enum value."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.18.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The seasons",
                Prompt = """
                    The seasons carry no data of their own, so they're an enum. Write an enum `Season` with Spring, Summer, Autumn and Winter, and a method `string RoadNote(Season season)` with a switch. Print a note for each season of the year:

                    ```text
                    Spring: muddy roads
                    Summer: dry roads
                    Autumn: fallen leaves
                    Winter: the passes are closed
                    ```
                    """,
                ExpectedOutput = "Spring: muddy roads\nSummer: dry roads\nAutumn: fallen leaves\nWinter: the passes are closed",
                MustContain = ["enum Season", "string RoadNote(Season season)"],
                MustNotContain = ["record", "class", "Spring:"],
                Hint = "Keep the year in an array, Season[] year = [Season.Spring, ...], and print $\"{season}: {RoadNote(season)}\" for each. An enum value prints as its name.",
                Solution = """
                    Season[] year = [Season.Spring, Season.Summer, Season.Autumn, Season.Winter];

                    foreach (Season season in year)
                    {
                        Console.WriteLine($"{season}: {RoadNote(season)}");
                    }

                    string RoadNote(Season season) => season switch
                    {
                        Season.Spring => "muddy roads",
                        Season.Summer => "dry roads",
                        Season.Autumn => "fallen leaves",
                        Season.Winter => "the passes are closed",
                        _ => "(a season nobody planned for)",
                    };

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
                Id = "2.18.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Typed commands",
                Prompt = """
                    A command the player types is one of a few kinds of data, so it's record cases. Write an abstract record `Command`, with the sealed cases `Move` (a string `Direction`), `Attack` (a string `Target`) and `Unknown` (a string `Text`). Write `Command Parse(string typed)`: text starting with `go ` is a Move, text starting with `attack ` is an Attack, and anything else is Unknown.

                    Parse three commands and print each one as it is:

                    ```text
                    go north -> Move { Direction = north }
                    attack wolf -> Attack { Target = wolf }
                    dance -> Unknown { Text = dance }
                    ```
                    """,
                ExpectedOutput = "go north -> Move { Direction = north }\nattack wolf -> Attack { Target = wolf }\ndance -> Unknown { Text = dance }",
                MustContain = ["abstract record Command", "Command Parse(string typed)", "StartsWith(\"go \")"],
                MustNotContain = ["Direction = ", "Target = "],
                Hint = "typed.Substring(3) is everything after \"go \", and typed.Substring(7) everything after \"attack \" (lesson 1.9.4). For each text, print $\"{text} -> {Parse(text)}\".",
                Solution = """
                    string[] commands = ["go north", "attack wolf", "dance"];

                    foreach (string text in commands)
                    {
                        Console.WriteLine($"{text} -> {Parse(text)}");
                    }

                    Command Parse(string typed)
                    {
                        if (typed.StartsWith("go "))
                        {
                            return new Move(typed.Substring(3));
                        }

                        if (typed.StartsWith("attack "))
                        {
                            return new Attack(typed.Substring(7));
                        }

                        return new Unknown(typed);
                    }

                    abstract record Command;
                    sealed record Move(string Direction) : Command;
                    sealed record Attack(string Target) : Command;
                    sealed record Unknown(string Text) : Command;
                    """,
            },
            new Exercise
            {
                Id = "2.18.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The ability bar",
                Prompt = """
                    Abilities each do something their own way, and the game will keep gaining them, so they're a class family. Write an abstract class `Ability` with an abstract string property `Name`, an abstract int property `Cost`, and an abstract method `string Use(string target)`. Write three abilities: Fireball (12 mana), Mend (8 mana) and Frost lance (10 mana). Use each on `the wolf`, with no switch anywhere:

                    ```text
                    Fireball (12 mana): Flames engulf the wolf.
                    Mend (8 mana): Your wounds close.
                    Frost lance (10 mana): Ice pins the wolf in place.
                    ```
                    """,
                ExpectedOutput = "Fireball (12 mana): Flames engulf the wolf.\nMend (8 mana): Your wounds close.\nFrost lance (10 mana): Ice pins the wolf in place.",
                MustContain = ["abstract class Ability", "public abstract string Use(string target)", "override"],
                MustNotContain = ["switch", "engulf the wolf", "pins the wolf"],
                Hint = "Each ability overrides all three members, as in lesson 2.9.6. Use can be one line: public override string Use(string target) => $\"Flames engulf {target}.\";",
                Solution = """
                    Ability[] bar = [new Fireball(), new Mend(), new FrostLance()];

                    foreach (Ability ability in bar)
                    {
                        Console.WriteLine($"{ability.Name} ({ability.Cost} mana): {ability.Use("the wolf")}");
                    }

                    abstract class Ability
                    {
                        public abstract string Name { get; }
                        public abstract int Cost { get; }
                        public abstract string Use(string target);
                    }

                    class Fireball : Ability
                    {
                        public override string Name => "Fireball";
                        public override int Cost => 12;
                        public override string Use(string target) => $"Flames engulf {target}.";
                    }

                    class Mend : Ability
                    {
                        public override string Name => "Mend";
                        public override int Cost => 8;
                        public override string Use(string target) => "Your wounds close.";
                    }

                    class FrostLance : Ability
                    {
                        public override string Name => "Frost lance";
                        public override int Cost => 10;
                        public override string Use(string target) => $"Ice pins {target} in place.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.18.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From an enum to cases",
                Prompt = """
                    Each drop here is a tuple of a DropKind, a Gold and a Name, and most drops carry data that means nothing for them. Rewrite it with record cases: an abstract record `Loot`, with `NoDrop`, `Coins` (an int `Gold`) and `Item` (a string `Name`). Remove DropKind altogether. The output stays the same:

                    ```text
                    12 gold
                    nothing
                    a wolf pelt
                    ```
                    """,
                StarterCode = """
                    (DropKind Kind, int Gold, string Name)[] drops = [(DropKind.Coins, 12, ""), (DropKind.Nothing, 0, ""), (DropKind.Item, 0, "wolf pelt")];

                    foreach (var drop in drops)
                    {
                        string text = drop.Kind switch
                        {
                            DropKind.Coins => $"{drop.Gold} gold",
                            DropKind.Item => $"a {drop.Name}",
                            _ => "nothing",
                        };
                        Console.WriteLine(text);
                    }

                    enum DropKind
                    {
                        Nothing,
                        Coins,
                        Item,
                    }
                    """,
                ExpectedOutput = "12 gold\nnothing\na wolf pelt",
                MustContain = ["abstract record Loot", "sealed record Coins(int Gold) : Loot", "Coins(var "],
                MustNotContain = ["DropKind", "enum"],
                Hint = "The array becomes Loot[] drops = [new Coins(12), new NoDrop(), new Item(\"wolf pelt\")];. Each arm of the switch takes out its own case's data.",
                Solution = """
                    Loot[] drops = [new Coins(12), new NoDrop(), new Item("wolf pelt")];

                    foreach (Loot drop in drops)
                    {
                        string text = drop switch
                        {
                            NoDrop => "nothing",
                            Coins(var gold) => $"{gold} gold",
                            Item(var name) => $"a {name}",
                            _ => "(a drop nobody planned for)",
                        };
                        Console.WriteLine(text);
                    }

                    abstract record Loot;
                    sealed record NoDrop : Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Item(string Name) : Loot;
                    """,
            },
            new Exercise
            {
                Id = "2.18.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: rarity inside a case",
                Prompt = """
                    Without looking back, write an enum `Rarity` with Common, Rare and Epic, and a loot union with records: `Loot`, with `Coins` (an int `Gold`) and `Gear` (a string `Name` and a `Rarity Rarity`). Describe each drop with a switch, putting a star after gear that's rare or epic. Use positional patterns, with the enum's values inside them:

                    ```text
                    14 gold
                    Iron helm
                    Moonstone ring *
                    Silver bow *
                    ```

                    The drops are 14 gold, a common Iron helm, an epic Moonstone ring and a rare Silver bow.
                    """,
                ExpectedOutput = "14 gold\nIron helm\nMoonstone ring *\nSilver bow *",
                MustContain = ["enum Rarity", "sealed record Gear(string Name, Rarity Rarity) : Loot", "Rarity.Rare or Rarity.Epic"],
                MustNotContain = ["ring *", "bow *"],
                Hint = "Gear(var name, Rarity.Rare or Rarity.Epic) => $\"{name} *\" goes above Gear(var name, _) => name.",
                Solution = """
                    Loot[] drops =
                    [
                        new Coins(14),
                        new Gear("Iron helm", Rarity.Common),
                        new Gear("Moonstone ring", Rarity.Epic),
                        new Gear("Silver bow", Rarity.Rare),
                    ];

                    foreach (Loot drop in drops)
                    {
                        string text = drop switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Gear(var name, Rarity.Rare or Rarity.Epic) => $"{name} *",
                            Gear(var name, _) => name,
                            _ => "(a drop nobody planned for)",
                        };
                        Console.WriteLine(text);
                    }

                    enum Rarity
                    {
                        Common,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Gear(string Name, Rarity Rarity) : Loot;
                    """,
            },
            new Exercise
            {
                Id = "2.18.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Monsters keep coming",
                Prompt = """
                    These monsters are record cases, with a switch for every way they differ. Monsters will keep coming, each behaving its own way, so they belong in a class family. Rewrite them as an abstract class `Monster` with abstract properties `Name`, `AttackText` and `Damage`, with a class for each monster and no switch anywhere. Then add a third monster, `Spider`: the spider sinks its fangs in, for 6 damage.

                    ```text
                    The wolf bites at your leg - 7 damage.
                    The ghost chills you to the bone - 5 damage.
                    The spider sinks its fangs in - 6 damage.
                    ```
                    """,
                StarterCode = """
                    Monster[] foes = [new Wolf(), new Ghost()];

                    foreach (Monster foe in foes)
                    {
                        Console.WriteLine($"The {Name(foe)} {AttackText(foe)} - {Damage(foe)} damage.");
                    }

                    string Name(Monster foe) => foe switch
                    {
                        Wolf => "wolf",
                        Ghost => "ghost",
                        _ => "(a monster nobody planned for)",
                    };

                    string AttackText(Monster foe) => foe switch
                    {
                        Wolf => "bites at your leg",
                        Ghost => "chills you to the bone",
                        _ => "(an attack nobody planned for)",
                    };

                    int Damage(Monster foe) => foe switch
                    {
                        Wolf => 7,
                        Ghost => 5,
                        _ => 0,
                    };

                    abstract record Monster;
                    sealed record Wolf : Monster;
                    sealed record Ghost : Monster;
                    """,
                ExpectedOutput = "The wolf bites at your leg - 7 damage.\nThe ghost chills you to the bone - 5 damage.\nThe spider sinks its fangs in - 6 damage.",
                MustContain = ["abstract class Monster", "class Spider : Monster", "override"],
                MustNotContain = ["switch", "record"],
                Hint = "This is lesson 2.9.6's change. Each switch becomes an abstract property, and each arm becomes an override in its monster's class: public override int Damage => 7;.",
                Solution = """
                    Monster[] foes = [new Wolf(), new Ghost(), new Spider()];

                    foreach (Monster foe in foes)
                    {
                        Console.WriteLine($"The {foe.Name} {foe.AttackText} - {foe.Damage} damage.");
                    }

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public abstract string AttackText { get; }
                        public abstract int Damage { get; }
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "wolf";
                        public override string AttackText => "bites at your leg";
                        public override int Damage => 7;
                    }

                    class Ghost : Monster
                    {
                        public override string Name => "ghost";
                        public override string AttackText => "chills you to the bone";
                        public override int Damage => 5;
                    }

                    class Spider : Monster
                    {
                        public override string Name => "spider";
                        public override string AttackText => "sinks its fangs in";
                        public override int Damage => 6;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.18.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Monsters that hand back outcomes",
                Prompt = """
                    Mix the two: monsters as a class family, and what their attacks do as record cases. Write an abstract class `Monster` with an abstract `Name` and an abstract method `Outcome Attack(int roll)`, and the outcome union `Outcome` with `Miss` and `Hit` (an int `Damage`). The wolf hits for 7 on a roll of 10 or more, and the bat hits for 4 on a roll of 15 or more; otherwise they miss. Write `string Describe(Outcome outcome)` at the call site.

                    The turns are the wolf rolling 14, the bat rolling 9 and the bat rolling 17:

                    ```text
                    The wolf hits you for 7.
                    The bat misses.
                    The bat hits you for 4.
                    ```
                    """,
                ExpectedOutput = "The wolf hits you for 7.\nThe bat misses.\nThe bat hits you for 4.",
                MustContain = ["abstract class Monster", "public abstract Outcome Attack(int roll)", "abstract record Outcome", "string Describe(Outcome outcome)"],
                MustNotContain = ["for 7", "for 4"],
                Hint = "Each override of Attack can be a switch on the roll: >= 10 => new Hit(7), _ => new Miss(). Keep the turns as an array of (Monster Foe, int Roll) tuples.",
                Solution = """
                    (Monster Foe, int Roll)[] turns = [(new Wolf(), 14), (new Bat(), 9), (new Bat(), 17)];

                    foreach (var (foe, roll) in turns)
                    {
                        Console.WriteLine($"{foe.Name} {Describe(foe.Attack(roll))}");
                    }

                    string Describe(Outcome outcome) => outcome switch
                    {
                        Miss => "misses.",
                        Hit(var damage) => $"hits you for {damage}.",
                        _ => "(an outcome the log doesn't know)",
                    };

                    abstract class Monster
                    {
                        public abstract string Name { get; }
                        public abstract Outcome Attack(int roll);
                    }

                    class Wolf : Monster
                    {
                        public override string Name => "The wolf";

                        public override Outcome Attack(int roll) => roll switch
                        {
                            >= 10 => new Hit(7),
                            _ => new Miss(),
                        };
                    }

                    class Bat : Monster
                    {
                        public override string Name => "The bat";

                        public override Outcome Attack(int roll) => roll switch
                        {
                            >= 15 => new Hit(4),
                            _ => new Miss(),
                        };
                    }

                    abstract record Outcome;
                    sealed record Miss : Outcome;
                    sealed record Hit(int Damage) : Outcome;
                    """,
            },
            new Exercise
            {
                Id = "2.18.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "What now?",
                Prompt = """
                    Build a small command loop. Ayla has 20 of her 30 health. Write the command union with records: `Command`, with `Move` (a string `Direction`), `Attack` (a string `Target`), `Rest`, `Quit` and `Unknown` (a string `Text`), and `Command Parse(string typed)`, where `rest` and `quit` are those commands, `go ` and `attack ` start the others, and anything else is Unknown.

                    Keep asking `What now?`. Quit says `Farewell.` and stops; so does running out of input. Rest heals 5, never above 30. The other commands print a line. If the player types `go north`, `rest`, `dance`, `attack wolf` and `quit`:

                    ```text
                    What now?
                    You walk north.
                    What now?
                    You rest. Health: 25/30
                    What now?
                    I don't know how to "dance".
                    What now?
                    You attack the wolf.
                    What now?
                    Farewell.
                    ```
                    """,
                Input = ["go north", "rest", "dance", "attack wolf", "quit"],
                ExpectedOutput = "What now?\nYou walk north.\nWhat now?\nYou rest. Health: 25/30\nWhat now?\nI don't know how to \"dance\".\nWhat now?\nYou attack the wolf.\nWhat now?\nFarewell.",
                MustContain = ["abstract record Command", "Command Parse(string typed)", "is Quit", "Move(var "],
                MustNotContain = ["walk north", "25/30"],
                Hint = "Read with Console.ReadLine() ?? \"quit\", so running out of input quits too. Handle Quit first with is, and break. Change the health for Rest with an if, then print the line for any command with a switch.",
                Solution = """
                    const int MaxHealth = 30;
                    int health = 20;

                    while (true)
                    {
                        Console.WriteLine("What now?");
                        Command command = Parse(Console.ReadLine() ?? "quit");
                        if (command is Quit)
                        {
                            Console.WriteLine("Farewell.");
                            break;
                        }

                        if (command is Rest)
                        {
                            health = Math.Min(MaxHealth, health + 5);
                        }

                        string line = command switch
                        {
                            Move(var direction) => $"You walk {direction}.",
                            Attack(var target) => $"You attack the {target}.",
                            Rest => $"You rest. Health: {health}/{MaxHealth}",
                            Unknown(var text) => $"I don't know how to \"{text}\".",
                            _ => "(a command nobody planned for)",
                        };
                        Console.WriteLine(line);
                    }

                    Command Parse(string typed)
                    {
                        if (typed == "rest")
                        {
                            return new Rest();
                        }

                        if (typed == "quit")
                        {
                            return new Quit();
                        }

                        if (typed.StartsWith("go "))
                        {
                            return new Move(typed.Substring(3));
                        }

                        if (typed.StartsWith("attack "))
                        {
                            return new Attack(typed.Substring(7));
                        }

                        return new Unknown(typed);
                    }

                    abstract record Command;
                    sealed record Move(string Direction) : Command;
                    sealed record Attack(string Target) : Command;
                    sealed record Rest : Command;
                    sealed record Quit : Command;
                    sealed record Unknown(string Text) : Command;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.18.5.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS0534**: 'Shield' does not implement inherited abstract member 'Ability.Use(string)'. Give the shield its own Use, so the program prints:

                    ```text
                    Fireball: Flames engulf the wolf.
                    Shield: A ward of light surrounds you.
                    ```
                    """,
                BrokenCode = """
                    Ability[] bar = [new Fireball(), new Shield()];

                    foreach (Ability ability in bar)
                    {
                        Console.WriteLine($"{ability.Name}: {ability.Use("the wolf")}");
                    }

                    abstract class Ability
                    {
                        public abstract string Name { get; }
                        public abstract string Use(string target);
                    }

                    class Fireball : Ability
                    {
                        public override string Name => "Fireball";
                        public override string Use(string target) => $"Flames engulf {target}.";
                    }

                    class Shield : Ability
                    {
                        public override string Name => "Shield";
                    }
                    """,
                ExpectedOutput = "Fireball: Flames engulf the wolf.\nShield: A ward of light surrounds you.",
                Hint = "In a class family, every kind must override every abstract member. Which one is Shield missing?",
                Solution = """
                    Ability[] bar = [new Fireball(), new Shield()];

                    foreach (Ability ability in bar)
                    {
                        Console.WriteLine($"{ability.Name}: {ability.Use("the wolf")}");
                    }

                    abstract class Ability
                    {
                        public abstract string Name { get; }
                        public abstract string Use(string target);
                    }

                    class Fireball : Ability
                    {
                        public override string Name => "Fireball";
                        public override string Use(string target) => $"Flames engulf {target}.";
                    }

                    class Shield : Ability
                    {
                        public override string Name => "Shield";
                        public override string Use(string target) => "A ward of light surrounds you.";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.18.5.d2",
                Prompt = """
                    Gems were added to the loot union last week, and each gem is worth 10 gold. These drops should be worth 47 gold, but the program prints `Worth: 17 gold`, with no error and no warning. Fix it so it prints:

                    ```text
                    Worth: 47 gold
                    ```
                    """,
                BrokenCode = """
                    Loot[] drops = [new Coins(12), new Gems(3), new Coins(5)];
                    int total = 0;

                    foreach (Loot drop in drops)
                    {
                        total += Worth(drop);
                    }

                    Console.WriteLine($"Worth: {total} gold");

                    int Worth(Loot drop) => drop switch
                    {
                        Coins(var gold) => gold,
                        _ => 0,
                    };

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Gems(int Count) : Loot;
                    """,
                ExpectedOutput = "Worth: 47 gold",
                Hint = "When a case is added, every switch over the union needs an arm for it. Where are the gems going instead?",
                Solution = """
                    Loot[] drops = [new Coins(12), new Gems(3), new Coins(5)];
                    int total = 0;

                    foreach (Loot drop in drops)
                    {
                        total += Worth(drop);
                    }

                    Console.WriteLine($"Worth: {total} gold");

                    int Worth(Loot drop) => drop switch
                    {
                        Coins(var gold) => gold,
                        Gems(var count) => count * 10,
                        _ => 0,
                    };

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Gems(int Count) : Loot;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "The seasons: Spring, Summer, Autumn and Winter, with no data of their own. Which fits best?",
                null,
                ["An enum", "Record cases", "A class family", "A class with a Kind string"],
                0,
                "Each season is only which one it is. An enum is a fixed list of names, which is exactly that."),
            new QuizQuestion(
                "Monsters: each attacks in its own way, and the game will gain new ones for years. Which fits best?",
                null,
                ["A class family with abstract members", "Record cases with a switch for every difference", "An enum", "One Monster record holding every monster's data"],
                0,
                "Kinds with their own behaviour, whose list keeps growing, belong in a class family. A new monster is one new class, and CS0534 makes sure it's complete."),
            new QuizQuestion(
                "A swing's outcome: a miss, a hit or a critical. The log, the damage counter and the bard's song each use it differently. Which fits best?",
                null,
                ["Record cases", "A class family with a virtual member for each use", "An enum", "Three separate bool variables"],
                0,
                "A short, settled list of kinds of data, handled in different ways in different places, is what record cases are for. Each use is one method with a switch."),
            new QuizQuestion(
                "With record cases, what's easy to add?",
                null,
                ["A new operation: one new method with a switch", "A new case: the compiler finds every switch that needs it", "Neither", "Both, equally"],
                0,
                "A new operation lives in one place. A new case needs an arm in every switch, and the _ arms hide any you miss."),
            new QuizQuestion(
                "Ayla's health goes up and down as she fights. What should Hero be?",
                null,
                ["A class: she has an identity and changes", "A record case", "An enum value", "A record struct"],
                0,
                "Things with an identity, whose state changes, are classes (lesson 2.12.7). Record cases are for data that's set once."),
        ],
        RecapCards =
        [
            new RecapCard("2.18.5.c1", "When is an enum the right tool?", "When the kinds carry no data of their own: each value is only which one it is, like a season or a range."),
            new RecapCard("2.18.5.c2", "When is a class family the right tool?", "When each kind has behaviour of its own and new kinds keep coming, like monsters or abilities."),
            new RecapCard("2.18.5.c3", "When are record cases the right tool?", "For a short, settled list of kinds of data that different parts of the program handle in their own ways, like outcomes or results."),
            new RecapCard("2.18.5.c4", "What's easy and what's hard with record cases?", "A new operation is easy: one method with a switch. A new case is hard: an arm in every switch, and _ hides the ones you miss."),
        ],
    };

    private static LessonContent ProjectTheLootResult() => new()
    {
        LessonId = "2.18.6",
        Concept = """
            **What you'll build:** Emberfall's loot roll. When an enemy falls, the game rolls a number from 1 to 1000 and looks it up in the drop table: coins, goods or a piece of gear of some rarity. Rare gear you already own becomes salvage, and whatever you pick up goes in a bag with only so many slots.

            It uses the whole unit, and no new C#: an enum inside record cases, a switch for each job, a result type for picking things up, and a class for the one thing that changes as you play, the bag.

            **The drop table.** It follows Emberfall's design:

            - A beast drops goods, never gold: a pelt named after it, and 1 + roll % 3 of them.
            - Anyone else drops coins on a roll of 1 to 700: their level × 3 + roll % 10 gold.
            - Above 700 it's gear: common up to 920, uncommon up to 985, rare up to 999, and epic only on 1000. That's 22%, 6.5%, 1.4% and 0.1% of rolls.
            - Rare or epic gear you already own becomes salvage, worth three times its price.
            - Coins go in the purse. Everything else takes a slot in the bag, and once the bag is full, it's left behind.

            **Loaded rolls.** Real rolls need randomness, which unit 6.2 covers. Here, each kill comes with its roll written in, so every run gives the same answer and you can check each line by hand.

            **A sample run.** The finished program rolls the loot from an ambush on the Ember Road: two wolves and four bandits. The hero already owns an Ember-forged blade, and the bag has 4 slots:

            ```text
            == Loot from the ambush ==
            Grey wolf, roll 412: 2 x Grey wolf pelt
            Road bandit, roll 87: 19 gold
            Road bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)
            Road bandit, roll 990: salvage from a spare Ember-forged blade (180 gold)
            Grey wolf, roll 656: 3 x Grey wolf pelt
            Road bandit, roll 733: Frayed hood (Common, 8 gold) - left behind, the bag is full
            Carried away: 5 of 6 drops, worth 449 gold.
            Left behind: worth 8 gold.
            Gold in the purse: 19. Free slots: 0.
            ```

            **The plan:**

            1. The loot union, and a method that describes any loot.
            2. Gear from a rarity: its name and its price.
            3. The roll: the drop table for an enemy.
            4. The loot log for the ambush.
            5. Salvage, for gear the hero already owns.
            6. The bag, with a result type for picking things up.
            7. What the loot was worth: a new operation on the union.
            8. The finished screen: what was carried away and what was left behind.

            Each step starts from your code for the step before. Steps 1 to 3 test what they add with a few lines at the top of the program, which the next step replaces. From step 4, the top of the program is the loot log itself.
            """,
        UnderTheHood = """
            **Data first.** Start from the things the program talks about: loot, rarities, enemies and pickups. Write them as types before any rules, and choose each kind the way lesson 2.18.5 showed. A rarity is only a name, so it's an enum. Loot and pickups are short, settled lists of kinds of data, so they're record cases. An enemy is plain data, so it's a record. The bag fills up as you play, so it's a class.

            **Keep a union's code together.** Every method that takes loot apart lives in LootTable: Describe, Check and Worth. When salvage arrives in step 5, there's one place to look for every switch that needs a new arm. And when step 7 needs a new operation, it's one new method in the same place.

            **Test with numbers you've worked out.** Before you run a step, work out a line or two by hand. A level 4 bandit rolling 87 drops 4 × 3 + 7 = 19 gold. 990 is between 986 and 999, so it's rare, priced 4 × 15 = 60. Then try the edges of each band: 700 and 701, 920 and 921, 999 and 1000. If an edge lands in the wrong band, the bug is in RarityOf and nowhere else, because that's the only place the bands are written.
            """,
        Examples =
        [
            new WorkedExample(
                "The fishing trip",
                """
                int[] rolls = [3, 15, 8, 20];

                foreach (int roll in rolls)
                {
                    Console.WriteLine($"Roll {roll}: {Describe(ReelIn(roll))}");
                }

                Haul ReelIn(int roll) => roll switch
                {
                    <= 5 => new NoBite(),
                    <= 10 => new Junk("an old boot"),
                    20 => new Fish("golden carp", 9),
                    _ => new Fish("river trout", 2),
                };

                string Describe(Haul haul) => haul switch
                {
                    NoBite => "Nothing bites.",
                    Junk(var what) => $"You reel in {what}.",
                    Fish(var kind, var weight) => $"A {kind}, {weight} lb!",
                    _ => "(a haul nobody planned for)",
                };

                abstract record Haul;
                sealed record NoBite : Haul;
                sealed record Junk(string What) : Haul;
                sealed record Fish(string Kind, int Weight) : Haul;
                """,
                """
                This prints:

                ```text
                Roll 3: Nothing bites.
                Roll 15: A river trout, 2 lb!
                Roll 8: You reel in an old boot.
                Roll 20: A golden carp, 9 lb!
                ```

                The loot roll's shape, smaller. ReelIn is the drop table: it turns a roll into one of the cases, and its return type, Haul, tells the switch what type to be. Describe turns any haul into words.

                The rolls are written in, so every run is the same, and you can check each line by hand: 15 isn't 5 or less, isn't 10 or less, and isn't 20, so it falls to the trout.

                **Try this:** add a case `Treasure(int Gold)` for a roll of 19, with a line such as `A sunken purse: 12 gold!`. It needs an arm in both switches.
                """),
            new WorkedExample(
                "The herb basket",
                """
                var basket = new Basket(2);
                string[] herbs = ["sage", "mint", "thyme"];

                foreach (string herb in herbs)
                {
                    string line = basket.Gather(herb) switch
                    {
                        Picked(var name) => $"You pick the {name}.",
                        NoRoom(var name) => $"No room for the {name}.",
                        _ => "(a gathering nobody planned for)",
                    };
                    Console.WriteLine(line);
                }

                Console.WriteLine($"Space left: {basket.Space}");

                class Basket(int space)
                {
                    public int Space { get; private set; } = space;

                    public Gathering Gather(string herb)
                    {
                        if (Space == 0)
                        {
                            return new NoRoom(herb);
                        }

                        Space--;
                        return new Picked(herb);
                    }
                }

                abstract record Gathering;
                sealed record Picked(string Herb) : Gathering;
                sealed record NoRoom(string Herb) : Gathering;
                """,
                """
                This prints:

                ```text
                You pick the sage.
                You pick the mint.
                No room for the thyme.
                Space left: 0
                ```

                The bag's shape, smaller. The basket is a class, because its space goes down as it fills: it has state. Gather hands back a result, Picked or NoRoom, and the code at the top decides what to say about each.

                Gather changes the basket only when the herb fits. When there's no room, it returns before Space-- is reached.

                **Try this:** make the basket hold 3, and add "nettle" to the herbs. Work out the four lines before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Enemy boar = new("Tusked boar", 5, IsBeast: true);
                Console.WriteLine(Roll(boar, 990));

                Loot Roll(Enemy enemy, int roll)
                {
                    if (enemy.IsBeast)
                    {
                        return new Goods($"{enemy.Name} hide", 1 + roll % 3);
                    }

                    return new Coins(enemy.Level * 3);
                }

                record Enemy(string Name, int Level, bool IsBeast);
                abstract record Loot;
                sealed record Coins(int Gold) : Loot;
                sealed record Goods(string Name, int Count) : Loot;
                """,
                "What does this print?",
                ["Goods { Name = Tusked boar hide, Count = 1 }", "Coins { Gold = 15 }", "Goods { Name = Tusked boar hide, Count = 3 }", "Goods { Name = Tusked boar hide, Count = 0 }"],
                0,
                "The boar is a beast, so it drops goods whatever the roll. 990 divides exactly by 3, so roll % 3 is 0, and the count is 1 + 0."),
            new PredictQuestion(
                """
                var bag = new Bag(1);
                Loot[] drops = [new Coins(5), new Goods("pelt", 1), new Goods("fang", 1)];

                foreach (Loot drop in drops)
                {
                    Console.Write((bag.PickUp(drop) is Taken) ? "T" : "L");
                }

                Console.WriteLine();

                class Bag(int slots)
                {
                    public int Gold { get; private set; }
                    public int FreeSlots { get; private set; } = slots;

                    public Pickup PickUp(Loot loot)
                    {
                        if (loot is Coins(var gold))
                        {
                            Gold += gold;
                            return new Taken(loot);
                        }

                        if (FreeSlots == 0)
                        {
                            return new LeftBehind(loot);
                        }

                        FreeSlots--;
                        return new Taken(loot);
                    }
                }

                abstract record Loot;
                sealed record Coins(int Gold) : Loot;
                sealed record Goods(string Name, int Count) : Loot;
                abstract record Pickup;
                sealed record Taken(Loot Item) : Pickup;
                sealed record LeftBehind(Loot Item) : Pickup;
                """,
                "What does this print?",
                ["TTL", "TLL", "TTT", "LTT"],
                0,
                "Coins go in the purse and take no slot. The pelt takes the one slot, so the fang is left behind."),
            new PredictQuestion(
                """
                string[] armoury = ["Silver bow"];
                Loot found = Check(new Gear("Ember-forged blade", Rarity.Rare, 60), armoury);
                Console.WriteLine(found);

                Loot Check(Loot loot, string[] owned)
                {
                    if (loot is Gear(var name, Rarity.Rare or Rarity.Epic, var price) && Array.IndexOf(owned, name) >= 0)
                    {
                        return new Salvage(name, price * 3);
                    }

                    return loot;
                }

                enum Rarity
                {
                    Common,
                    Rare,
                    Epic,
                }

                abstract record Loot;
                sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                sealed record Salvage(string Name, int Worth) : Loot;
                """,
                "What does this print?",
                ["Gear { Name = Ember-forged blade, Rarity = Rare, Price = 60 }", "Salvage { Name = Ember-forged blade, Worth = 180 }", "Salvage { Name = Silver bow, Worth = 180 }", "Gear { Name = Ember-forged blade, Rarity = 2, Price = 60 }"],
                0,
                "The blade is rare, but the hero doesn't own one: only a Silver bow. So Check hands it back unchanged. An enum value inside a record prints as its name."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.18.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the loot union",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// Emberfall: the loot result`. Below the statements, write:

                    - an enum `Rarity`, with Common, Uncommon, Rare and Epic;
                    - the loot union with records: an abstract record `Loot`, with the sealed cases `Coins` (an int `Gold`), `Goods` (a string `Name` and an int `Count`) and `Gear` (a string `Name`, a `Rarity Rarity` and an int `Price`);
                    - a static class `LootTable` holding `public static string Describe(Loot loot)`: a switch with a positional pattern for each case, and `_` last.

                    Test it with these lines after the comment:

                    ```
                    Console.WriteLine(LootTable.Describe(new Coins(19)));
                    Console.WriteLine(LootTable.Describe(new Goods("Grey wolf pelt", 2)));
                    Console.WriteLine(LootTable.Describe(new Gear("Frayed hood", Rarity.Common, 8)));
                    ```

                    It should print:

                    ```text
                    19 gold
                    2 x Grey wolf pelt
                    Frayed hood (Common, 8 gold)
                    ```
                    """,
                ExpectedOutput = "19 gold\n2 x Grey wolf pelt\nFrayed hood (Common, 8 gold)",
                MustContain = ["// Emberfall: the loot result", "enum Rarity", "abstract record Loot", "sealed record Gear(string Name, Rarity Rarity, int Price) : Loot", "static class LootTable", "Goods(var "],
                MustNotContain = ["2 x Grey", "(Common, 8 gold)"],
                Hint = "Describe is lesson 2.18.3's shape: Coins(var gold) => $\"{gold} gold\", and so on. An enum value prints as its name, so {rarity} gives Common.",
                Solution = """
                    // Emberfall: the loot result
                    Console.WriteLine(LootTable.Describe(new Coins(19)));
                    Console.WriteLine(LootTable.Describe(new Goods("Grey wolf pelt", 2)));
                    Console.WriteLine(LootTable.Describe(new Gear("Frayed hood", Rarity.Common, 8)));

                    static class LootTable
                    {
                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            _ => "(loot nobody planned for)",
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    """,
            },
            new Exercise
            {
                Id = "2.18.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: gear from a rarity",
                Prompt = """
                    Each rarity has its own piece of gear and its own price. Add to LootTable:

                    - `public static Gear MakeGear(Rarity rarity, int level)`, which makes the gear for a rarity, priced at the enemy's level times the rarity's multiplier;
                    - `private static string GearName(Rarity rarity)`: a Frayed hood for Common, Ranger's gloves for Uncommon, an Ember-forged blade for Rare and the Crown of the Low Road for Epic;
                    - `private static int PriceMultiplier(Rarity rarity)`: 2, 5, 15 and 60.

                    Give each switch an arm for every rarity, and a `_` arm that shows a mistake. Replace the test lines with these:

                    ```
                    Rarity[] rarities = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic];
                    foreach (Rarity rarity in rarities)
                    {
                        Console.WriteLine(LootTable.Describe(LootTable.MakeGear(rarity, 4)));
                    }
                    ```

                    It should print:

                    ```text
                    Frayed hood (Common, 8 gold)
                    Ranger's gloves (Uncommon, 20 gold)
                    Ember-forged blade (Rare, 60 gold)
                    Crown of the Low Road (Epic, 240 gold)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the loot result
                    Console.WriteLine(LootTable.Describe(new Coins(19)));
                    Console.WriteLine(LootTable.Describe(new Goods("Grey wolf pelt", 2)));
                    Console.WriteLine(LootTable.Describe(new Gear("Frayed hood", Rarity.Common, 8)));

                    static class LootTable
                    {
                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            _ => "(loot nobody planned for)",
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    """,
                ExpectedOutput = "Frayed hood (Common, 8 gold)\nRanger's gloves (Uncommon, 20 gold)\nEmber-forged blade (Rare, 60 gold)\nCrown of the Low Road (Epic, 240 gold)",
                MustContain = ["public static Gear MakeGear(Rarity rarity, int level)", "private static string GearName(Rarity rarity)", "private static int PriceMultiplier(Rarity rarity)"],
                MustNotContain = ["240", "(Rare, 60"],
                Hint = "MakeGear is one line: new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity)). The two helpers are switches on the enum, like lesson 1.16.2's.",
                Solution = """
                    // Emberfall: the loot result
                    Rarity[] rarities = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic];
                    foreach (Rarity rarity in rarities)
                    {
                        Console.WriteLine(LootTable.Describe(LootTable.MakeGear(rarity, 4)));
                    }

                    static class LootTable
                    {
                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    """,
            },
            new Exercise
            {
                Id = "2.18.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the roll",
                Prompt = """
                    Now the drop table. Add `record Enemy(string Name, int Level, bool IsBeast);` at the bottom, and to LootTable:

                    - `public static Loot Roll(Enemy enemy, int roll)`, for a roll from 1 to 1000. A beast always drops goods: a pelt named after it, such as `Grey wolf pelt`, and 1 + roll % 3 of them. Anyone else drops coins on a roll of 700 or less, worth level × 3 + roll % 10, and gear above that.
                    - `private static Rarity RarityOf(int roll)`: Common up to 920, Uncommon up to 985, Rare up to 999, and Epic on 1000.

                    Replace the test lines with these:

                    ```
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    Console.WriteLine(LootTable.Describe(LootTable.Roll(wolf, 412)));

                    int[] rolls = [87, 733, 960, 990, 1000];
                    foreach (int roll in rolls)
                    {
                        Console.WriteLine(LootTable.Describe(LootTable.Roll(bandit, roll)));
                    }
                    ```

                    It should print:

                    ```text
                    2 x Grey wolf pelt
                    19 gold
                    Frayed hood (Common, 8 gold)
                    Ranger's gloves (Uncommon, 20 gold)
                    Ember-forged blade (Rare, 60 gold)
                    Crown of the Low Road (Epic, 240 gold)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the loot result
                    Rarity[] rarities = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic];
                    foreach (Rarity rarity in rarities)
                    {
                        Console.WriteLine(LootTable.Describe(LootTable.MakeGear(rarity, 4)));
                    }

                    static class LootTable
                    {
                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    """,
                ExpectedOutput = "2 x Grey wolf pelt\n19 gold\nFrayed hood (Common, 8 gold)\nRanger's gloves (Uncommon, 20 gold)\nEmber-forged blade (Rare, 60 gold)\nCrown of the Low Road (Epic, 240 gold)",
                MustContain = ["record Enemy(string Name, int Level, bool IsBeast)", "public static Loot Roll(Enemy enemy, int roll)", "private static Rarity RarityOf(int roll)"],
                MustNotContain = ["19 gold\"", "Grey wolf pelt\""],
                Hint = "Check IsBeast first and return the goods; then return coins for roll <= 700; then return MakeGear(RarityOf(roll), enemy.Level). RarityOf is a switch with <= 920, <= 985 and <= 999 arms, in that order, and _ for 1000.",
                Solution = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    Console.WriteLine(LootTable.Describe(LootTable.Roll(wolf, 412)));

                    int[] rolls = [87, 733, 960, 990, 1000];
                    foreach (int roll in rolls)
                    {
                        Console.WriteLine(LootTable.Describe(LootTable.Roll(bandit, roll)));
                    }

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);
                    """,
            },
            new Exercise
            {
                Id = "2.18.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the loot log",
                Prompt = """
                    Replace the test lines with the loot log for an ambush on the Ember Road. Keep the two enemies, and make an array of `(Enemy Foe, int Roll)` tuples for the kills: the wolf rolling 412, the bandit 87, 1000 and 990, the wolf 656, and the bandit 733. Print a header, then a line for each kill:

                    ```text
                    == Loot from the ambush ==
                    Grey wolf, roll 412: 2 x Grey wolf pelt
                    Road bandit, roll 87: 19 gold
                    Road bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)
                    Road bandit, roll 990: Ember-forged blade (Rare, 60 gold)
                    Grey wolf, roll 656: 3 x Grey wolf pelt
                    Road bandit, roll 733: Frayed hood (Common, 8 gold)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    Console.WriteLine(LootTable.Describe(LootTable.Roll(wolf, 412)));

                    int[] rolls = [87, 733, 960, 990, 1000];
                    foreach (int roll in rolls)
                    {
                        Console.WriteLine(LootTable.Describe(LootTable.Roll(bandit, roll)));
                    }

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);
                    """,
                ExpectedOutput = "== Loot from the ambush ==\nGrey wolf, roll 412: 2 x Grey wolf pelt\nRoad bandit, roll 87: 19 gold\nRoad bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)\nRoad bandit, roll 990: Ember-forged blade (Rare, 60 gold)\nGrey wolf, roll 656: 3 x Grey wolf pelt\nRoad bandit, roll 733: Frayed hood (Common, 8 gold)",
                MustContain = ["(Enemy Foe, int Roll)[] kills", "== Loot from the ambush ==", "LootTable.Roll(foe, roll)"],
                MustNotContain = ["Grey wolf pelt\"", "Crown of the Low Road (Epic"],
                Hint = "foreach (var (foe, roll) in kills) unpacks each kill. Print $\"{foe.Name}, roll {roll}: {LootTable.Describe(loot)}\".",
                Solution = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    (Enemy Foe, int Roll)[] kills = [(wolf, 412), (bandit, 87), (bandit, 1000), (bandit, 990), (wolf, 656), (bandit, 733)];

                    Console.WriteLine("== Loot from the ambush ==");
                    foreach (var (foe, roll) in kills)
                    {
                        Loot loot = LootTable.Roll(foe, roll);
                        Console.WriteLine($"{foe.Name}, roll {roll}: {LootTable.Describe(loot)}");
                    }

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);
                    """,
            },
            new Exercise
            {
                Id = "2.18.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: salvage",
                Prompt = """
                    A rare or epic piece of gear the hero already owns becomes salvage, worth three times its price. Add a fourth case, `Salvage` (a string `Name` and an int `Worth`), and an arm for it in Describe: `salvage from a spare Ember-forged blade (180 gold)`. Add `public static Loot Check(Loot loot, string[] owned)` to LootTable, which turns owned rare or epic gear into salvage and hands back anything else as it is.

                    The hero already owns an Ember-forged blade. Keep that in a `string[] owned` at the top, and pass each roll's loot through Check:

                    ```text
                    == Loot from the ambush ==
                    Grey wolf, roll 412: 2 x Grey wolf pelt
                    Road bandit, roll 87: 19 gold
                    Road bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)
                    Road bandit, roll 990: salvage from a spare Ember-forged blade (180 gold)
                    Grey wolf, roll 656: 3 x Grey wolf pelt
                    Road bandit, roll 733: Frayed hood (Common, 8 gold)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    (Enemy Foe, int Roll)[] kills = [(wolf, 412), (bandit, 87), (bandit, 1000), (bandit, 990), (wolf, 656), (bandit, 733)];

                    Console.WriteLine("== Loot from the ambush ==");
                    foreach (var (foe, roll) in kills)
                    {
                        Loot loot = LootTable.Roll(foe, roll);
                        Console.WriteLine($"{foe.Name}, roll {roll}: {LootTable.Describe(loot)}");
                    }

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);
                    """,
                ExpectedOutput = "== Loot from the ambush ==\nGrey wolf, roll 412: 2 x Grey wolf pelt\nRoad bandit, roll 87: 19 gold\nRoad bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)\nRoad bandit, roll 990: salvage from a spare Ember-forged blade (180 gold)\nGrey wolf, roll 656: 3 x Grey wolf pelt\nRoad bandit, roll 733: Frayed hood (Common, 8 gold)",
                MustContain = ["sealed record Salvage(string Name, int Worth) : Loot", "public static Loot Check(Loot loot, string[] owned)", "Salvage(var ", "Rarity.Rare or Rarity.Epic"],
                MustNotContain = ["180", "salvage from a spare Ember"],
                Hint = "In Check, loot is Gear(var name, Rarity.Rare or Rarity.Epic, var price) checks the case and the rarity in one pattern. Add && Array.IndexOf(owned, name) >= 0, then return new Salvage(name, price * 3).",
                Solution = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    (Enemy Foe, int Roll)[] kills = [(wolf, 412), (bandit, 87), (bandit, 1000), (bandit, 990), (wolf, 656), (bandit, 733)];
                    string[] owned = ["Ember-forged blade"];

                    Console.WriteLine("== Loot from the ambush ==");
                    foreach (var (foe, roll) in kills)
                    {
                        Loot loot = LootTable.Check(LootTable.Roll(foe, roll), owned);
                        Console.WriteLine($"{foe.Name}, roll {roll}: {LootTable.Describe(loot)}");
                    }

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static Loot Check(Loot loot, string[] owned)
                        {
                            if (loot is Gear(var name, Rarity.Rare or Rarity.Epic, var price) && Array.IndexOf(owned, name) >= 0)
                            {
                                return new Salvage(name, price * 3);
                            }

                            return loot;
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            Salvage(var name, var worth) => $"salvage from a spare {name} ({worth} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    sealed record Salvage(string Name, int Worth) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);
                    """,
            },
            new Exercise
            {
                Id = "2.18.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the bag",
                Prompt = """
                    The hero's bag has 4 slots. Coins go in the purse and take no slot; anything else takes one, and when there are none left it's left behind. Add:

                    - a result type for picking something up: an abstract record `Pickup`, with the sealed cases `Taken` and `LeftBehind`, each holding a `Loot Item`;
                    - a class `Bag`, with a primary constructor taking its slots, properties `Gold` and `FreeSlots` with private set, and `public Pickup PickUp(Loot loot)`.

                    Bag is a class, not a record, because it changes as the game runs. In the loop, pick up each drop and match the result: a drop left behind ends with ` - left behind, the bag is full`. After the loop, print the purse and the free slots:

                    ```text
                    == Loot from the ambush ==
                    Grey wolf, roll 412: 2 x Grey wolf pelt
                    Road bandit, roll 87: 19 gold
                    Road bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)
                    Road bandit, roll 990: salvage from a spare Ember-forged blade (180 gold)
                    Grey wolf, roll 656: 3 x Grey wolf pelt
                    Road bandit, roll 733: Frayed hood (Common, 8 gold) - left behind, the bag is full
                    Gold in the purse: 19. Free slots: 0.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    (Enemy Foe, int Roll)[] kills = [(wolf, 412), (bandit, 87), (bandit, 1000), (bandit, 990), (wolf, 656), (bandit, 733)];
                    string[] owned = ["Ember-forged blade"];

                    Console.WriteLine("== Loot from the ambush ==");
                    foreach (var (foe, roll) in kills)
                    {
                        Loot loot = LootTable.Check(LootTable.Roll(foe, roll), owned);
                        Console.WriteLine($"{foe.Name}, roll {roll}: {LootTable.Describe(loot)}");
                    }

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static Loot Check(Loot loot, string[] owned)
                        {
                            if (loot is Gear(var name, Rarity.Rare or Rarity.Epic, var price) && Array.IndexOf(owned, name) >= 0)
                            {
                                return new Salvage(name, price * 3);
                            }

                            return loot;
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            Salvage(var name, var worth) => $"salvage from a spare {name} ({worth} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    sealed record Salvage(string Name, int Worth) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);
                    """,
                ExpectedOutput = "== Loot from the ambush ==\nGrey wolf, roll 412: 2 x Grey wolf pelt\nRoad bandit, roll 87: 19 gold\nRoad bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)\nRoad bandit, roll 990: salvage from a spare Ember-forged blade (180 gold)\nGrey wolf, roll 656: 3 x Grey wolf pelt\nRoad bandit, roll 733: Frayed hood (Common, 8 gold) - left behind, the bag is full\nGold in the purse: 19. Free slots: 0.",
                MustContain = ["abstract record Pickup", "sealed record Taken(Loot Item) : Pickup", "class Bag(int slots)", "public Pickup PickUp(Loot loot)", "LeftBehind(var "],
                MustNotContain = ["Gold in the purse: 19", "Free slots: 0"],
                Hint = "In PickUp, handle coins first: if (loot is Coins(var gold)), add to Gold and return new Taken(loot). Then return new LeftBehind(loot) if FreeSlots is 0; otherwise take a slot with FreeSlots-- and return new Taken(loot).",
                Solution = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    (Enemy Foe, int Roll)[] kills = [(wolf, 412), (bandit, 87), (bandit, 1000), (bandit, 990), (wolf, 656), (bandit, 733)];
                    string[] owned = ["Ember-forged blade"];
                    var bag = new Bag(4);

                    Console.WriteLine("== Loot from the ambush ==");
                    foreach (var (foe, roll) in kills)
                    {
                        Loot loot = LootTable.Check(LootTable.Roll(foe, roll), owned);
                        string line = bag.PickUp(loot) switch
                        {
                            Taken(var item) => LootTable.Describe(item),
                            LeftBehind(var item) => $"{LootTable.Describe(item)} - left behind, the bag is full",
                            _ => "(a pickup nobody planned for)",
                        };
                        Console.WriteLine($"{foe.Name}, roll {roll}: {line}");
                    }

                    Console.WriteLine($"Gold in the purse: {bag.Gold}. Free slots: {bag.FreeSlots}.");

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static Loot Check(Loot loot, string[] owned)
                        {
                            if (loot is Gear(var name, Rarity.Rare or Rarity.Epic, var price) && Array.IndexOf(owned, name) >= 0)
                            {
                                return new Salvage(name, price * 3);
                            }

                            return loot;
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            Salvage(var name, var worth) => $"salvage from a spare {name} ({worth} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    class Bag(int slots)
                    {
                        public int Gold { get; private set; }
                        public int FreeSlots { get; private set; } = slots;

                        public Pickup PickUp(Loot loot)
                        {
                            if (loot is Coins(var gold))
                            {
                                Gold += gold;
                                return new Taken(loot);
                            }

                            if (FreeSlots == 0)
                            {
                                return new LeftBehind(loot);
                            }

                            FreeSlots--;
                            return new Taken(loot);
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    sealed record Salvage(string Name, int Worth) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);

                    abstract record Pickup;
                    sealed record Taken(Loot Item) : Pickup;
                    sealed record LeftBehind(Loot Item) : Pickup;
                    """,
            },
            new Exercise
            {
                Id = "2.18.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: what it was all worth",
                Prompt = """
                    A new operation on the loot union is one new method. Add `public static int Worth(Loot loot)` to LootTable: coins are worth their gold, goods 2 gold each, gear its price, and salvage its worth. Add up the worth of every drop in the loop, and print it before the purse:

                    ```text
                    == Loot from the ambush ==
                    Grey wolf, roll 412: 2 x Grey wolf pelt
                    Road bandit, roll 87: 19 gold
                    Road bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)
                    Road bandit, roll 990: salvage from a spare Ember-forged blade (180 gold)
                    Grey wolf, roll 656: 3 x Grey wolf pelt
                    Road bandit, roll 733: Frayed hood (Common, 8 gold) - left behind, the bag is full
                    Dropped: worth 457 gold.
                    Gold in the purse: 19. Free slots: 0.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    (Enemy Foe, int Roll)[] kills = [(wolf, 412), (bandit, 87), (bandit, 1000), (bandit, 990), (wolf, 656), (bandit, 733)];
                    string[] owned = ["Ember-forged blade"];
                    var bag = new Bag(4);

                    Console.WriteLine("== Loot from the ambush ==");
                    foreach (var (foe, roll) in kills)
                    {
                        Loot loot = LootTable.Check(LootTable.Roll(foe, roll), owned);
                        string line = bag.PickUp(loot) switch
                        {
                            Taken(var item) => LootTable.Describe(item),
                            LeftBehind(var item) => $"{LootTable.Describe(item)} - left behind, the bag is full",
                            _ => "(a pickup nobody planned for)",
                        };
                        Console.WriteLine($"{foe.Name}, roll {roll}: {line}");
                    }

                    Console.WriteLine($"Gold in the purse: {bag.Gold}. Free slots: {bag.FreeSlots}.");

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static Loot Check(Loot loot, string[] owned)
                        {
                            if (loot is Gear(var name, Rarity.Rare or Rarity.Epic, var price) && Array.IndexOf(owned, name) >= 0)
                            {
                                return new Salvage(name, price * 3);
                            }

                            return loot;
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            Salvage(var name, var worth) => $"salvage from a spare {name} ({worth} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    class Bag(int slots)
                    {
                        public int Gold { get; private set; }
                        public int FreeSlots { get; private set; } = slots;

                        public Pickup PickUp(Loot loot)
                        {
                            if (loot is Coins(var gold))
                            {
                                Gold += gold;
                                return new Taken(loot);
                            }

                            if (FreeSlots == 0)
                            {
                                return new LeftBehind(loot);
                            }

                            FreeSlots--;
                            return new Taken(loot);
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    sealed record Salvage(string Name, int Worth) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);

                    abstract record Pickup;
                    sealed record Taken(Loot Item) : Pickup;
                    sealed record LeftBehind(Loot Item) : Pickup;
                    """,
                ExpectedOutput = "== Loot from the ambush ==\nGrey wolf, roll 412: 2 x Grey wolf pelt\nRoad bandit, roll 87: 19 gold\nRoad bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)\nRoad bandit, roll 990: salvage from a spare Ember-forged blade (180 gold)\nGrey wolf, roll 656: 3 x Grey wolf pelt\nRoad bandit, roll 733: Frayed hood (Common, 8 gold) - left behind, the bag is full\nDropped: worth 457 gold.\nGold in the purse: 19. Free slots: 0.",
                MustContain = ["public static int Worth(Loot loot)", "LootTable.Worth(loot)"],
                MustNotContain = ["457"],
                Hint = "Worth is a switch like Describe, with _ to skip the values it doesn't need: Goods(_, var count) => count * 2. Keep a running total in the loop (lesson 1.5.5).",
                Solution = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    (Enemy Foe, int Roll)[] kills = [(wolf, 412), (bandit, 87), (bandit, 1000), (bandit, 990), (wolf, 656), (bandit, 733)];
                    string[] owned = ["Ember-forged blade"];
                    var bag = new Bag(4);
                    int dropped = 0;

                    Console.WriteLine("== Loot from the ambush ==");
                    foreach (var (foe, roll) in kills)
                    {
                        Loot loot = LootTable.Check(LootTable.Roll(foe, roll), owned);
                        dropped += LootTable.Worth(loot);
                        string line = bag.PickUp(loot) switch
                        {
                            Taken(var item) => LootTable.Describe(item),
                            LeftBehind(var item) => $"{LootTable.Describe(item)} - left behind, the bag is full",
                            _ => "(a pickup nobody planned for)",
                        };
                        Console.WriteLine($"{foe.Name}, roll {roll}: {line}");
                    }

                    Console.WriteLine($"Dropped: worth {dropped} gold.");
                    Console.WriteLine($"Gold in the purse: {bag.Gold}. Free slots: {bag.FreeSlots}.");

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static Loot Check(Loot loot, string[] owned)
                        {
                            if (loot is Gear(var name, Rarity.Rare or Rarity.Epic, var price) && Array.IndexOf(owned, name) >= 0)
                            {
                                return new Salvage(name, price * 3);
                            }

                            return loot;
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            Salvage(var name, var worth) => $"salvage from a spare {name} ({worth} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static int Worth(Loot loot) => loot switch
                        {
                            Coins(var gold) => gold,
                            Goods(_, var count) => count * 2,
                            Gear(_, _, var price) => price,
                            Salvage(_, var worth) => worth,
                            _ => 0,
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    class Bag(int slots)
                    {
                        public int Gold { get; private set; }
                        public int FreeSlots { get; private set; } = slots;

                        public Pickup PickUp(Loot loot)
                        {
                            if (loot is Coins(var gold))
                            {
                                Gold += gold;
                                return new Taken(loot);
                            }

                            if (FreeSlots == 0)
                            {
                                return new LeftBehind(loot);
                            }

                            FreeSlots--;
                            return new Taken(loot);
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    sealed record Salvage(string Name, int Worth) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);

                    abstract record Pickup;
                    sealed record Taken(Loot Item) : Pickup;
                    sealed record LeftBehind(Loot Item) : Pickup;
                    """,
            },
            new Exercise
            {
                Id = "2.18.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the finished loot screen",
                Prompt = """
                    Split the total into what was carried away and what was left behind. Keep the Pickup in a variable, and use it to count the drops taken and to add up the worth of each kind separately. Replace the Dropped line with two lines, so the finished program prints:

                    ```text
                    == Loot from the ambush ==
                    Grey wolf, roll 412: 2 x Grey wolf pelt
                    Road bandit, roll 87: 19 gold
                    Road bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)
                    Road bandit, roll 990: salvage from a spare Ember-forged blade (180 gold)
                    Grey wolf, roll 656: 3 x Grey wolf pelt
                    Road bandit, roll 733: Frayed hood (Common, 8 gold) - left behind, the bag is full
                    Carried away: 5 of 6 drops, worth 449 gold.
                    Left behind: worth 8 gold.
                    Gold in the purse: 19. Free slots: 0.
                    ```

                    That's the whole project: a union of loot, a result for picking it up, a class with state, and switches that each do one job.
                    """,
                StarterCode = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    (Enemy Foe, int Roll)[] kills = [(wolf, 412), (bandit, 87), (bandit, 1000), (bandit, 990), (wolf, 656), (bandit, 733)];
                    string[] owned = ["Ember-forged blade"];
                    var bag = new Bag(4);
                    int dropped = 0;

                    Console.WriteLine("== Loot from the ambush ==");
                    foreach (var (foe, roll) in kills)
                    {
                        Loot loot = LootTable.Check(LootTable.Roll(foe, roll), owned);
                        dropped += LootTable.Worth(loot);
                        string line = bag.PickUp(loot) switch
                        {
                            Taken(var item) => LootTable.Describe(item),
                            LeftBehind(var item) => $"{LootTable.Describe(item)} - left behind, the bag is full",
                            _ => "(a pickup nobody planned for)",
                        };
                        Console.WriteLine($"{foe.Name}, roll {roll}: {line}");
                    }

                    Console.WriteLine($"Dropped: worth {dropped} gold.");
                    Console.WriteLine($"Gold in the purse: {bag.Gold}. Free slots: {bag.FreeSlots}.");

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static Loot Check(Loot loot, string[] owned)
                        {
                            if (loot is Gear(var name, Rarity.Rare or Rarity.Epic, var price) && Array.IndexOf(owned, name) >= 0)
                            {
                                return new Salvage(name, price * 3);
                            }

                            return loot;
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            Salvage(var name, var worth) => $"salvage from a spare {name} ({worth} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static int Worth(Loot loot) => loot switch
                        {
                            Coins(var gold) => gold,
                            Goods(_, var count) => count * 2,
                            Gear(_, _, var price) => price,
                            Salvage(_, var worth) => worth,
                            _ => 0,
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    class Bag(int slots)
                    {
                        public int Gold { get; private set; }
                        public int FreeSlots { get; private set; } = slots;

                        public Pickup PickUp(Loot loot)
                        {
                            if (loot is Coins(var gold))
                            {
                                Gold += gold;
                                return new Taken(loot);
                            }

                            if (FreeSlots == 0)
                            {
                                return new LeftBehind(loot);
                            }

                            FreeSlots--;
                            return new Taken(loot);
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    sealed record Salvage(string Name, int Worth) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);

                    abstract record Pickup;
                    sealed record Taken(Loot Item) : Pickup;
                    sealed record LeftBehind(Loot Item) : Pickup;
                    """,
                ExpectedOutput = "== Loot from the ambush ==\nGrey wolf, roll 412: 2 x Grey wolf pelt\nRoad bandit, roll 87: 19 gold\nRoad bandit, roll 1000: Crown of the Low Road (Epic, 240 gold)\nRoad bandit, roll 990: salvage from a spare Ember-forged blade (180 gold)\nGrey wolf, roll 656: 3 x Grey wolf pelt\nRoad bandit, roll 733: Frayed hood (Common, 8 gold) - left behind, the bag is full\nCarried away: 5 of 6 drops, worth 449 gold.\nLeft behind: worth 8 gold.\nGold in the purse: 19. Free slots: 0.",
                MustContain = ["Pickup pickup = bag.PickUp(loot)", "is Taken", "kills.Length"],
                MustNotContain = ["449", "5 of 6", "worth 8"],
                Hint = "Call PickUp once and keep its answer: Pickup pickup = bag.PickUp(loot);. if (pickup is Taken) counts it and adds to the carried worth; otherwise add to the worth left behind. Then switch on pickup for the line.",
                Solution = """
                    // Emberfall: the loot result
                    Enemy wolf = new("Grey wolf", 3, IsBeast: true);
                    Enemy bandit = new("Road bandit", 4, IsBeast: false);
                    (Enemy Foe, int Roll)[] kills = [(wolf, 412), (bandit, 87), (bandit, 1000), (bandit, 990), (wolf, 656), (bandit, 733)];
                    string[] owned = ["Ember-forged blade"];
                    var bag = new Bag(4);
                    int carried = 0;
                    int carriedWorth = 0;
                    int leftWorth = 0;

                    Console.WriteLine("== Loot from the ambush ==");
                    foreach (var (foe, roll) in kills)
                    {
                        Loot loot = LootTable.Check(LootTable.Roll(foe, roll), owned);
                        Pickup pickup = bag.PickUp(loot);
                        if (pickup is Taken)
                        {
                            carried++;
                            carriedWorth += LootTable.Worth(loot);
                        }
                        else
                        {
                            leftWorth += LootTable.Worth(loot);
                        }

                        string line = pickup switch
                        {
                            Taken(var item) => LootTable.Describe(item),
                            LeftBehind(var item) => $"{LootTable.Describe(item)} - left behind, the bag is full",
                            _ => "(a pickup nobody planned for)",
                        };
                        Console.WriteLine($"{foe.Name}, roll {roll}: {line}");
                    }

                    Console.WriteLine($"Carried away: {carried} of {kills.Length} drops, worth {carriedWorth} gold.");
                    Console.WriteLine($"Left behind: worth {leftWorth} gold.");
                    Console.WriteLine($"Gold in the purse: {bag.Gold}. Free slots: {bag.FreeSlots}.");

                    static class LootTable
                    {
                        public static Loot Roll(Enemy enemy, int roll)
                        {
                            if (enemy.IsBeast)
                            {
                                return new Goods($"{enemy.Name} pelt", 1 + roll % 3);
                            }

                            if (roll <= 700)
                            {
                                return new Coins(enemy.Level * 3 + roll % 10);
                            }

                            return MakeGear(RarityOf(roll), enemy.Level);
                        }

                        public static Loot Check(Loot loot, string[] owned)
                        {
                            if (loot is Gear(var name, Rarity.Rare or Rarity.Epic, var price) && Array.IndexOf(owned, name) >= 0)
                            {
                                return new Salvage(name, price * 3);
                            }

                            return loot;
                        }

                        public static string Describe(Loot loot) => loot switch
                        {
                            Coins(var gold) => $"{gold} gold",
                            Goods(var name, var count) => $"{count} x {name}",
                            Gear(var name, var rarity, var price) => $"{name} ({rarity}, {price} gold)",
                            Salvage(var name, var worth) => $"salvage from a spare {name} ({worth} gold)",
                            _ => "(loot nobody planned for)",
                        };

                        public static int Worth(Loot loot) => loot switch
                        {
                            Coins(var gold) => gold,
                            Goods(_, var count) => count * 2,
                            Gear(_, _, var price) => price,
                            Salvage(_, var worth) => worth,
                            _ => 0,
                        };

                        public static Gear MakeGear(Rarity rarity, int level) => new Gear(GearName(rarity), rarity, level * PriceMultiplier(rarity));

                        private static Rarity RarityOf(int roll) => roll switch
                        {
                            <= 920 => Rarity.Common,
                            <= 985 => Rarity.Uncommon,
                            <= 999 => Rarity.Rare,
                            _ => Rarity.Epic,
                        };

                        private static string GearName(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => "Frayed hood",
                            Rarity.Uncommon => "Ranger's gloves",
                            Rarity.Rare => "Ember-forged blade",
                            Rarity.Epic => "Crown of the Low Road",
                            _ => "(gear nobody planned for)",
                        };

                        private static int PriceMultiplier(Rarity rarity) => rarity switch
                        {
                            Rarity.Common => 2,
                            Rarity.Uncommon => 5,
                            Rarity.Rare => 15,
                            Rarity.Epic => 60,
                            _ => 0,
                        };
                    }

                    class Bag(int slots)
                    {
                        public int Gold { get; private set; }
                        public int FreeSlots { get; private set; } = slots;

                        public Pickup PickUp(Loot loot)
                        {
                            if (loot is Coins(var gold))
                            {
                                Gold += gold;
                                return new Taken(loot);
                            }

                            if (FreeSlots == 0)
                            {
                                return new LeftBehind(loot);
                            }

                            FreeSlots--;
                            return new Taken(loot);
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;
                    sealed record Gear(string Name, Rarity Rarity, int Price) : Loot;
                    sealed record Salvage(string Name, int Worth) : Loot;

                    record Enemy(string Name, int Level, bool IsBeast);

                    abstract record Pickup;
                    sealed record Taken(Loot Item) : Pickup;
                    sealed record LeftBehind(Loot Item) : Pickup;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.18.6.d1",
                Prompt = """
                    This program won't run. Sharpen reports **CS8510**: The pattern has already been handled by a previous arm of the switch expression. Fix RarityOf so it prints:

                    ```text
                    733: Common
                    960: Uncommon
                    990: Rare
                    1000: Epic
                    ```
                    """,
                BrokenCode = """
                    int[] rolls = [733, 960, 990, 1000];

                    foreach (int roll in rolls)
                    {
                        Console.WriteLine($"{roll}: {RarityOf(roll)}");
                    }

                    Rarity RarityOf(int roll) => roll switch
                    {
                        <= 999 => Rarity.Rare,
                        <= 920 => Rarity.Common,
                        <= 985 => Rarity.Uncommon,
                        _ => Rarity.Epic,
                    };

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "733: Common\n960: Uncommon\n990: Rare\n1000: Epic",
                Hint = "Arms are tried from the top. Every roll of 920 or less is also 999 or less, so which arm has to come first?",
                Solution = """
                    int[] rolls = [733, 960, 990, 1000];

                    foreach (int roll in rolls)
                    {
                        Console.WriteLine($"{roll}: {RarityOf(roll)}");
                    }

                    Rarity RarityOf(int roll) => roll switch
                    {
                        <= 920 => Rarity.Common,
                        <= 985 => Rarity.Uncommon,
                        <= 999 => Rarity.Rare,
                        _ => Rarity.Epic,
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
            new DebugDrill
            {
                Id = "2.18.6.d2",
                Prompt = """
                    Coins go in the purse, not the bag, so they shouldn't use up a slot. With a bag of 1 slot, this program leaves the pelt behind. Fix PickUp so it prints:

                    ```text
                    Taken: Coins { Gold = 12 }
                    Taken: Goods { Name = Grey wolf pelt, Count = 2 }
                    ```
                    """,
                BrokenCode = """
                    var bag = new Bag(1);
                    Loot[] drops = [new Coins(12), new Goods("Grey wolf pelt", 2)];

                    foreach (Loot drop in drops)
                    {
                        string line = bag.PickUp(drop) switch
                        {
                            Taken(var item) => $"Taken: {item}",
                            LeftBehind(var item) => $"Left behind: {item}",
                            _ => "(a pickup nobody planned for)",
                        };
                        Console.WriteLine(line);
                    }

                    class Bag(int slots)
                    {
                        public int Gold { get; private set; }
                        public int FreeSlots { get; private set; } = slots;

                        public Pickup PickUp(Loot loot)
                        {
                            if (FreeSlots == 0)
                            {
                                return new LeftBehind(loot);
                            }

                            FreeSlots--;
                            if (loot is Coins(var gold))
                            {
                                Gold += gold;
                            }

                            return new Taken(loot);
                        }
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;

                    abstract record Pickup;
                    sealed record Taken(Loot Item) : Pickup;
                    sealed record LeftBehind(Loot Item) : Pickup;
                    """,
                ExpectedOutput = "Taken: Coins { Gold = 12 }\nTaken: Goods { Name = Grey wolf pelt, Count = 2 }",
                Hint = "Trace the coins through PickUp. Which line uses up the slot, and should coins ever reach it?",
                Solution = """
                    var bag = new Bag(1);
                    Loot[] drops = [new Coins(12), new Goods("Grey wolf pelt", 2)];

                    foreach (Loot drop in drops)
                    {
                        string line = bag.PickUp(drop) switch
                        {
                            Taken(var item) => $"Taken: {item}",
                            LeftBehind(var item) => $"Left behind: {item}",
                            _ => "(a pickup nobody planned for)",
                        };
                        Console.WriteLine(line);
                    }

                    class Bag(int slots)
                    {
                        public int Gold { get; private set; }
                        public int FreeSlots { get; private set; } = slots;

                        public Pickup PickUp(Loot loot)
                        {
                            if (loot is Coins(var gold))
                            {
                                Gold += gold;
                                return new Taken(loot);
                            }

                            if (FreeSlots == 0)
                            {
                                return new LeftBehind(loot);
                            }

                            FreeSlots--;
                            return new Taken(loot);
                        }
                    }

                    abstract record Loot;
                    sealed record Coins(int Gold) : Loot;
                    sealed record Goods(string Name, int Count) : Loot;

                    abstract record Pickup;
                    sealed record Taken(Loot Item) : Pickup;
                    sealed record LeftBehind(Loot Item) : Pickup;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In the project, why is Bag a class while Loot and Pickup are records?",
                null,
                ["The bag changes as it fills; loot and pickups are data, set once", "Records can't have methods", "Classes are faster than records", "Bag has to be a class because it's in a static class"],
                0,
                "Something whose state changes as the game runs is a class. Data that's made once and only read is a record, and a short list of kinds of it is record cases."),
            new QuizQuestion(
                "Step 7 added Worth. Why was it so easy?",
                null,
                ["A new operation on record cases is one new method with a switch, in one place", "The compiler wrote it from Describe", "Every case already had a Worth property", "Worth didn't need a _ arm"],
                0,
                "With record cases, new operations are the easy direction (lesson 2.18.5). Worth sits beside Describe in LootTable, and nothing else changed."),
            new QuizQuestion(
                "What does Check do with an epic the hero doesn't own yet?",
                null,
                ["Hands it back unchanged, still Gear", "Turns it into salvage worth three times its price", "Turns it into coins", "Leaves it behind"],
                0,
                "Only rare or epic gear whose name is already owned becomes salvage. Anything else comes back as it went in."),
            new QuizQuestion(
                "Why does PickUp hand back a Pickup rather than a bool?",
                null,
                ["The result says what happened and carries the item, so the caller can describe it either way", "A bool can't be returned from a class's method", "Pickup is faster to make than a bool", "So that coins can be left behind"],
                0,
                "It's a result type (lesson 2.18.4): Taken or LeftBehind, each holding the loot, and the caller decides what to print for each."),
            new QuizQuestion(
                "Why does each kill come with its roll written in?",
                null,
                ["So every run gives the same output, which can be checked line by line", "Because C# can't make random numbers", "So the bag never fills up", "Because records can't hold random numbers"],
                0,
                "Fixed rolls make the program testable. Randomness comes in unit 6.2."),
        ],
        RecapCards =
        [
            new RecapCard("2.18.6.c1", "Which kind of type did the loot project use for each thing?", "An enum for rarity, record cases for loot and pickups, a record for an enemy, a class for the bag, and a static class for the drop table."),
            new RecapCard("2.18.6.c2", "Why do all the methods that take loot apart live in LootTable?", "So when a case is added, such as salvage, every switch that needs an arm is in one place."),
            new RecapCard("2.18.6.c3", "How do you add a new operation on a union, such as Worth?", "Write one new method with a switch over the cases, and a _ arm last. Nothing else changes."),
        ],
    };
}
