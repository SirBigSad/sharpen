namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.12, Records: classes made for holding data, from the record keyword and positional records, through with
/// expressions, value equality, Deconstruct and record structs, to choosing between a class, a struct and a record, ending
/// with Emberfall's item catalogue, for someone who has just met structs and value types in unit 2.11. Generics and List
/// come later, so collections are arrays, grown with spreads where they must grow.
/// </summary>
internal static class Unit_2_12
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        RecordsDataWithLessCode(),
        PositionalRecords(),
        WithAChangedCopy(),
        ValueEquality(),
        DeconstructingObjects(),
        RecordStructs(),
        ClassStructOrRecord(),
        ProjectTheItemCatalogue(),
    ];

    private static LessonContent RecordsDataWithLessCode() => new()
    {
        LessonId = "2.12.1",
        Concept = """
            Much of what a game keeps is plain data: an item's template, a quest's reward, a line in the gold ledger. Nobody fights a reward or levels it up. You make it, read it, print it and compare it with others. A **record** is a class made for holding data like that. Write record instead of class, and C# writes the code that data needs: a ToString that shows what's inside, an == that compares the data, and a way to copy it.

            Think of a bounty notice. The guild prints it twice and pins one copy up in the tavern and one at the gate. They're two sheets of paper, but anyone reading them sees the same bounty, so for every purpose that matters they're the same notice. A hero is different: two heroes called Ayla with the same health are still two people, and a wolf that bites one doesn't bite the other.

            **A record:**

            ```
            var reward = new Reward { Item = "Wolf pelt", Gold = 12 };
            Console.WriteLine(reward);

            record Reward
            {
                public string Item { get; init; } = "";
                public int Gold { get; init; }
            }
            ```

            ```text
            Reward { Item = Wolf pelt, Gold = 12 }
            ```

            **Piece by piece:**

            - `record Reward` declares a record, exactly as `class Reward` would declare a class. The braces hold its members, here two auto-properties.
            - `{ get; init; }` is the init accessor from lesson 2.3.5: each value is set while the reward is made, then never again. A record's data is usually set once, like this.
            - `= ""` gives the string a starting value, as in any class, so the compiler has nothing to warn about.
            - `new Reward { Item = "Wolf pelt", Gold = 12 }` makes one with an object initializer (lesson 2.4.5). A record is made with new, like any class.
            - `Console.WriteLine(reward)` calls ToString, as in lesson 2.8.9. You didn't write a ToString, but the record has one already: the record's name, then each public property and its value, inside braces. Strings print without their quotes.

            **== compares the data.** On two references to your own class's objects, == asks whether they point at the same object (lesson 2.5.1). On two records, it asks whether their data matches:

            ```
            var first = new Reward { Item = "Wolf pelt", Gold = 12 };
            var second = new Reward { Item = "Wolf pelt", Gold = 12 };
            Console.WriteLine(first == second);
            ```

            That prints True: two objects, the same data. != asks the opposite. Lesson 2.12.4 looks closely at how records compare.

            **Still a class.** A record is a reference type, made with new and kept on the heap like any object. Everything a class can hold, a record can hold too: methods, constructors, static members, and interfaces it implements. The record keyword only adds the code that data needs.

            **The rules:**

            1. Write record where you'd write class.
            2. Give its data init properties, so each value is set as the record is made and never changes after that.
            3. Make one with new, as for any class.
            4. Printing one shows its name and every public property.
            5. == and != compare the data, not whether it's the same object.

            **Common mistakes:**

            - Changing a property after the record is made: `reward.Gold = 20;` is **CS8852**, Init-only property or indexer 'Reward.Gold' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor. To change a record's data, make a new record. Lesson 2.12.3 shows the short way.
            - A string property with no starting value: warning **CS8618**, as in any class. Give it `= ""`, or mark it required (lesson 2.4.6).
            - Making a record of something with an identity of its own, such as a hero whose health goes up and down. Lesson 2.12.7 is about choosing.
            """,
        UnderTheHood = """
            The runtime has never heard of records. A record is the compiler's work: `record Reward` becomes an ordinary class, with extra members written into it exactly as if you'd typed them yourself.

            - An override of ToString. It writes the record's name, then the name and value of every public property and public field. Computed properties (lesson 2.3.6) are listed too, because they're public properties you can read. Methods aren't.
            - An Equals method that compares the data, an override of GetHashCode to go with it, and the operators == and !=, which use Equals. Unit 2.15 explains Equals and GetHashCode; until then, == is the one to use.
            - A hidden method that copies the record, ready for the with of lesson 2.12.3.

            It's all ordinary code, so it costs nothing until it's used. If you'd rather print a record your own way, write `public override string ToString()` in it, as in lesson 2.8.9, and C# uses yours instead of writing one.

            Records arrived in C# 9, in 2020. You may also see `record class Reward`, which means exactly the same as `record Reward`. The longer spelling came with C# 10, alongside the record structs of lesson 2.12.6.
            """,
        Examples =
        [
            new WorkedExample(
                "A reward that prints itself",
                """
                var reward = new Reward { Item = "Wolf pelt", Gold = 12 };
                Console.WriteLine(reward);
                Console.WriteLine($"You earn {reward.Gold} gold.");

                record Reward
                {
                    public string Item { get; init; } = "";
                    public int Gold { get; init; }
                }
                """,
                """
                This prints:

                ```text
                Reward { Item = Wolf pelt, Gold = 12 }
                You earn 12 gold.
                ```

                The first line makes a reward with an object initializer, giving each init property its value. The second hands the whole record to WriteLine, which calls the ToString the record came with: its name, then each property and its value. The third reads one property, exactly as for a class.

                **Try this:** add a third property, `public int Xp { get; init; }`, and give the reward 30 XP. Run it, and see the new property appear in the printed record without you touching ToString.
                """),
            new WorkedExample(
                "A class and a record, side by side",
                """
                var noteA = new Note { Text = "Wolves at the mill" };
                var noteB = new Note { Text = "Wolves at the mill" };
                var bountyA = new Bounty { Target = "Grey wolf", Gold = 12 };
                var bountyB = new Bounty { Target = "Grey wolf", Gold = 12 };

                Console.WriteLine(noteA);
                Console.WriteLine(bountyA);
                Console.WriteLine(noteA == noteB);
                Console.WriteLine(bountyA == bountyB);

                class Note
                {
                    public string Text { get; init; } = "";
                }

                record Bounty
                {
                    public string Target { get; init; } = "";
                    public int Gold { get; init; }
                }
                """,
                """
                This prints:

                ```text
                Note
                Bounty { Target = Grey wolf, Gold = 12 }
                False
                True
                ```

                Note is a class with no ToString of its own, so it prints object's: just the class's name. Bounty is a record, so it prints its data.

                Each pair is two objects made by two news, with the same data. For the class, == asks whether they're the same object, and they aren't: False. For the record, == asks whether the data matches, and it does: True.

                **Try this:** change `class Note` to `record Note` and run it again. Now the first line shows the note's text, and the third says True.
                """),
            new WorkedExample(
                "A record with a method",
                """
                var tonic = new Potion { Name = "Minor tonic", Heal = 15, Price = 6 };
                var draught = new Potion { Name = "Troll draught", Heal = 60, Price = 30 };

                Console.WriteLine(tonic.Label());
                Console.WriteLine(draught.Label());
                Console.WriteLine(draught);

                record Potion
                {
                    public string Name { get; init; } = "";
                    public int Heal { get; init; }
                    public int Price { get; init; }

                    public string Label() => $"{Name}: heals {Heal}, {Price} gold";
                }
                """,
                """
                This prints:

                ```text
                Minor tonic: heals 15, 6 gold
                Troll draught: heals 60, 30 gold
                Potion { Name = Troll draught, Heal = 60, Price = 30 }
                ```

                A record can have methods, just like a class. Label reads the potion's own properties and hands back a line for the shop's shelf. The last line prints the whole record: its properties are listed, and its method isn't, because ToString only shows data.

                **Try this:** add a method `public int PricePerHeal() => Heal / Price;` and print it for each potion. The tonic gives 15 / 6, which is 2 with whole numbers.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var pelt = new Loot { Name = "Wolf pelt", Price = 4 };
                Console.WriteLine(pelt);

                record Loot
                {
                    public string Name { get; init; } = "";
                    public int Price { get; init; }
                }
                """,
                "What does this print?",
                ["Loot { Name = Wolf pelt, Price = 4 }", "Loot", "Loot { Name = \"Wolf pelt\", Price = 4 }", "Wolf pelt 4"],
                0,
                "A record comes with a ToString that shows its name and each public property with its value. Strings are printed without their quotes."),
            new PredictQuestion(
                """
                var a = new Reward { Item = "Iron key", Gold = 5 };
                var b = new Reward { Item = "Iron key", Gold = 5 };
                Console.WriteLine(a == b);

                record Reward
                {
                    public string Item { get; init; } = "";
                    public int Gold { get; init; }
                }
                """,
                "What does this print?",
                ["True", "False", "Error CS0019: == can't compare two rewards", "Iron key"],
                0,
                "a and b are two objects, but they're records, and == on records compares the data. Both hold an iron key and 5 gold, so they're equal."),
            new PredictQuestion(
                """
                var a = new Reward { Item = "Iron key", Gold = 5 };
                var b = new Reward { Item = "Iron key", Gold = 5 };
                Console.WriteLine(a == b);

                class Reward
                {
                    public string Item { get; init; } = "";
                    public int Gold { get; init; }
                }
                """,
                "This time Reward is a class. What does it print?",
                ["False", "True", "Error CS0019: == can't compare two rewards", "Reward"],
                0,
                "For your own classes, == asks whether two references point at the same object. Two news made two objects, so it's False, however alike they are."),
            new PredictQuestion(
                """
                var reward = new Reward { Item = "Wolf pelt", Gold = 12 };
                reward.Gold = 20;
                Console.WriteLine(reward.Gold);

                record Reward
                {
                    public string Item { get; init; } = "";
                    public int Gold { get; init; }
                }
                """,
                "What happens?",
                ["Error CS8852: Gold is init, so it can't be set after the reward is made", "It prints 20", "It prints 12", "It crashes when the program runs"],
                0,
                "Gold has an init accessor, so it can only be set while the reward is being made. The compiler refuses the second line, and nothing runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.1.e1",
                Tier = ExerciseTier.Core,
                Title = "From class to record",
                Prompt = """
                    This program prints `Reward`, because Reward is a class. Change one word so that Reward is a record, and the program prints:

                    ```text
                    Reward { Item = Boar tusk, Gold = 9 }
                    ```
                    """,
                StarterCode = """
                    var reward = new Reward { Item = "Boar tusk", Gold = 9 };
                    Console.WriteLine(reward);

                    class Reward
                    {
                        public string Item { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
                ExpectedOutput = "Reward { Item = Boar tusk, Gold = 9 }",
                MustContain = ["record Reward"],
                Hint = "A record is declared exactly like a class, with record in place of class.",
                Solution = """
                    var reward = new Reward { Item = "Boar tusk", Gold = 9 };
                    Console.WriteLine(reward);

                    record Reward
                    {
                        public string Item { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A potion record",
                Prompt = """
                    Write a record `Potion` with two init properties: a string `Name` and an int `Heal`. Make a potion called `Minor tonic` that heals 15, and print the whole record:

                    ```text
                    Potion { Name = Minor tonic, Heal = 15 }
                    ```
                    """,
                ExpectedOutput = "Potion { Name = Minor tonic, Heal = 15 }",
                MustContain = ["record Potion", "init;"],
                MustNotContain = ["Name = Minor"],
                Hint = "Copy the shape of the first example: record, the name, and two properties with { get; init; }. Then hand the potion itself to WriteLine.",
                Solution = """
                    var tonic = new Potion { Name = "Minor tonic", Heal = 15 };
                    Console.WriteLine(tonic);

                    record Potion
                    {
                        public string Name { get; init; } = "";
                        public int Heal { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Two scrolls of light",
                Prompt = """
                    Write a record `Scroll` with a string property `Spell` and an int property `Charges`, both init. Make three scrolls: `first` and `second` are both `Light` with 3 charges, and `third` is `Frost` with 1 charge. Print whether first == second, then whether first == third:

                    ```text
                    True
                    False
                    ```
                    """,
                ExpectedOutput = "True\nFalse",
                MustContain = ["record Scroll", "first == second", "first == third"],
                MustNotContain = ["True", "False"],
                Hint = "Print each comparison straight away, as in Console.WriteLine(first == second);. == on records compares their data.",
                Solution = """
                    var first = new Scroll { Spell = "Light", Charges = 3 };
                    var second = new Scroll { Spell = "Light", Charges = 3 };
                    var third = new Scroll { Spell = "Frost", Charges = 1 };

                    Console.WriteLine(first == second);
                    Console.WriteLine(first == third);

                    record Scroll
                    {
                        public string Spell { get; init; } = "";
                        public int Charges { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The quest board",
                Prompt = """
                    Quests in Emberfall have IDs that say where they are: Z01-Q004 is zone 1, quest 4. Write a record `Quest` with three init properties: a string `Id`, a string `Title` and an int `Xp`. Make these two quests and print each one:

                    ```text
                    Quest { Id = Z01-Q004, Title = Wolves at the mill, Xp = 120 }
                    Quest { Id = Z01-Q005, Title = The drowned bell, Xp = 150 }
                    ```
                    """,
                ExpectedOutput = "Quest { Id = Z01-Q004, Title = Wolves at the mill, Xp = 120 }\nQuest { Id = Z01-Q005, Title = The drowned bell, Xp = 150 }",
                MustContain = ["record Quest", "init;"],
                MustNotContain = ["Id = Z01"],
                Hint = "One record with three properties, two news with object initializers, and two WriteLines that each print a whole quest.",
                Solution = """
                    var wolves = new Quest { Id = "Z01-Q004", Title = "Wolves at the mill", Xp = 120 };
                    var bell = new Quest { Id = "Z01-Q005", Title = "The drowned bell", Xp = 150 };

                    Console.WriteLine(wolves);
                    Console.WriteLine(bell);

                    record Quest
                    {
                        public string Id { get; init; } = "";
                        public string Title { get; init; } = "";
                        public int Xp { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a bounty",
                Prompt = """
                    Without looking back, write a record `Bounty` with a string `Target` and an int `Gold`, both set once as the bounty is made. Make a bounty on a `Cave bear` for 25 gold and print it. Then make a second bounty with the same values, and print `Same bounty: ` followed by whether the two are equal:

                    ```text
                    Bounty { Target = Cave bear, Gold = 25 }
                    Same bounty: True
                    ```
                    """,
                ExpectedOutput = "Bounty { Target = Cave bear, Gold = 25 }\nSame bounty: True",
                MustContain = ["record Bounty", "init;", "=="],
                MustNotContain = ["Target = Cave", "True"],
                Hint = "Set once as it's made means { get; init; }. The second line can be an interpolated string with the comparison inside the braces.",
                Solution = """
                    var bear = new Bounty { Target = "Cave bear", Gold = 25 };
                    var poster = new Bounty { Target = "Cave bear", Gold = 25 };

                    Console.WriteLine(bear);
                    Console.WriteLine($"Same bounty: {bear == poster}");

                    record Bounty
                    {
                        public string Target { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Labels for the shop",
                Prompt = """
                    This won't run yet: the top of the program calls a method `Label` that Item doesn't have. Add it to the record. It takes nothing and hands back the item's name and price, as in `Iron sword - 40 gold`. Then the program prints:

                    ```text
                    Iron sword - 40 gold
                    Oak shield - 25 gold
                    Item { Name = Oak shield, Price = 25 }
                    ```
                    """,
                StarterCode = """
                    var sword = new Item { Name = "Iron sword", Price = 40 };
                    var shield = new Item { Name = "Oak shield", Price = 25 };

                    Console.WriteLine(sword.Label());
                    Console.WriteLine(shield.Label());
                    Console.WriteLine(shield);

                    record Item
                    {
                        public string Name { get; init; } = "";
                        public int Price { get; init; }

                        // Add Label here.
                    }
                    """,
                ExpectedOutput = "Iron sword - 40 gold\nOak shield - 25 gold\nItem { Name = Oak shield, Price = 25 }",
                MustContain = ["Label()"],
                MustNotContain = ["40 gold\"", "25 gold\""],
                Hint = "A method in a record is written just as in a class. An expression-bodied method with an interpolated string fits on one line.",
                Solution = """
                    var sword = new Item { Name = "Iron sword", Price = 40 };
                    var shield = new Item { Name = "Oak shield", Price = 25 };

                    Console.WriteLine(sword.Label());
                    Console.WriteLine(shield.Label());
                    Console.WriteLine(shield);

                    record Item
                    {
                        public string Name { get; init; } = "";
                        public int Price { get; init; }

                        public string Label() => $"{Name} - {Price} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The gold ledger",
                Prompt = """
                    Every coin the hero gains or spends goes in the gold ledger, with its reason. Write a record `LedgerLine` with a string `Reason` and an int `Amount`. Keep these three lines in an array, then print each line and the total of their amounts:

                    ```text
                    LedgerLine { Reason = Quest: Wolves at the mill, Amount = 25 }
                    LedgerLine { Reason = Sold a wolf pelt, Amount = 4 }
                    LedgerLine { Reason = A night at the inn, Amount = -1 }
                    Total: 28
                    ```
                    """,
                ExpectedOutput = "LedgerLine { Reason = Quest: Wolves at the mill, Amount = 25 }\nLedgerLine { Reason = Sold a wolf pelt, Amount = 4 }\nLedgerLine { Reason = A night at the inn, Amount = -1 }\nTotal: 28",
                MustContain = ["record LedgerLine", "LedgerLine[]", "foreach"],
                MustNotContain = ["Reason = Quest", "Total: 28"],
                Hint = "An array of records is written like any array of objects: LedgerLine[] ledger = [new LedgerLine { ... }, ...];. One foreach can print each line and add its Amount to a running total.",
                Solution = """
                    LedgerLine[] ledger =
                    [
                        new LedgerLine { Reason = "Quest: Wolves at the mill", Amount = 25 },
                        new LedgerLine { Reason = "Sold a wolf pelt", Amount = 4 },
                        new LedgerLine { Reason = "A night at the inn", Amount = -1 }
                    ];

                    int total = 0;
                    foreach (LedgerLine line in ledger)
                    {
                        Console.WriteLine(line);
                        total += line.Amount;
                    }

                    Console.WriteLine($"Total: {total}");

                    record LedgerLine
                    {
                        public string Reason { get; init; } = "";
                        public int Amount { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bounty board",
                Prompt = """
                    The guild's board has room for three bounties. Write a record `Bounty` with a string `Target` and an int `Gold`. Ask for three bounties, one at a time: print `Target?` and read the target, then print `Reward?` and read the gold as a number. Keep each bounty in an array of three. Then print every bounty on the board, and the biggest one.

                    If the player types `Grey wolf`, `12`, `Bandit chief`, `40`, `Cave bear` and `25`, it prints:

                    ```text
                    Target?
                    Reward?
                    Target?
                    Reward?
                    Target?
                    Reward?
                    Bounty { Target = Grey wolf, Gold = 12 }
                    Bounty { Target = Bandit chief, Gold = 40 }
                    Bounty { Target = Cave bear, Gold = 25 }
                    Biggest: Bandit chief, 40 gold
                    ```
                    """,
                ExpectedOutput = "Target?\nReward?\nTarget?\nReward?\nTarget?\nReward?\nBounty { Target = Grey wolf, Gold = 12 }\nBounty { Target = Bandit chief, Gold = 40 }\nBounty { Target = Cave bear, Gold = 25 }\nBiggest: Bandit chief, 40 gold",
                Input = ["Grey wolf", "12", "Bandit chief", "40", "Cave bear", "25"],
                MustContain = ["record Bounty", "Console.ReadLine()"],
                MustNotContain = ["Bandit chief,"],
                Hint = "Make the array with new Bounty[3], and fill it in a for loop that asks two questions each time round. Then start with biggest = board[0] and keep the best, as in lesson 1.8.6.",
                Solution = """
                    Bounty[] board = new Bounty[3];
                    for (int i = 0; i < board.Length; i++)
                    {
                        Console.WriteLine("Target?");
                        string target = Console.ReadLine() ?? "";
                        Console.WriteLine("Reward?");
                        int gold = int.Parse(Console.ReadLine() ?? "0");
                        board[i] = new Bounty { Target = target, Gold = gold };
                    }

                    Bounty biggest = board[0];
                    foreach (Bounty bounty in board)
                    {
                        Console.WriteLine(bounty);
                        if (bounty.Gold > biggest.Gold)
                        {
                            biggest = bounty;
                        }
                    }

                    Console.WriteLine($"Biggest: {biggest.Target}, {biggest.Gold} gold");

                    record Bounty
                    {
                        public string Target { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.1.d1",
                Prompt = """
                    The village raises the bounty to 20 gold, but this won't run: Sharpen reports **CS8852**, Init-only property or indexer 'Bounty.Gold' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor. Don't change the record. Instead, replace `bounty` with a new bounty that has the same target and 20 gold, so it prints:

                    ```text
                    Bounty { Target = Grey wolf, Gold = 20 }
                    ```
                    """,
                BrokenCode = """
                    var bounty = new Bounty { Target = "Grey wolf", Gold = 12 };
                    bounty.Gold = 20;
                    Console.WriteLine(bounty);

                    record Bounty
                    {
                        public string Target { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
                ExpectedOutput = "Bounty { Target = Grey wolf, Gold = 20 }",
                Hint = "A record's init properties are set as it's made. Make a new Bounty with an object initializer, reading the target from the old one, and store it in the same variable.",
                Solution = """
                    var bounty = new Bounty { Target = "Grey wolf", Gold = 12 };
                    bounty = new Bounty { Target = bounty.Target, Gold = 20 };
                    Console.WriteLine(bounty);

                    record Bounty
                    {
                        public string Target { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.1.d2",
                Prompt = """
                    The quartermaster checks each delivery against the order. This delivery holds exactly what was ordered, so the program should print the line below, but it prints `Delivery matches the order: False`. Fix the type, not the comparison:

                    ```text
                    Delivery matches the order: True
                    ```
                    """,
                BrokenCode = """
                    var order = new Crate { Contents = "Arrows", Count = 50 };
                    var delivery = new Crate { Contents = "Arrows", Count = 50 };
                    Console.WriteLine($"Delivery matches the order: {delivery == order}");

                    class Crate
                    {
                        public string Contents { get; init; } = "";
                        public int Count { get; init; }
                    }
                    """,
                ExpectedOutput = "Delivery matches the order: True",
                Hint = "For a class, == asks whether two references point at the same object. Which kind of type compares its data instead?",
                Solution = """
                    var order = new Crate { Contents = "Arrows", Count = 50 };
                    var delivery = new Crate { Contents = "Arrows", Count = 50 };
                    Console.WriteLine($"Delivery matches the order: {delivery == order}");

                    record Crate
                    {
                        public string Contents { get; init; } = "";
                        public int Count { get; init; }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a record?",
                null,
                ["A class made for holding data, with ToString, == and copying written for you", "A value type for small numbers", "A file where a program saves its data", "A class that can't have methods"],
                0,
                "A record is still a class, but C# writes the code data needs: a ToString that shows what's inside, an == that compares the data, and a way to copy it."),
            new QuizQuestion(
                "What does printing a record show?",
                "record Loot\n{\n    public string Name { get; init; } = \"\";\n    public int Price { get; init; }\n}",
                ["Its name, then each public property and its value, in braces", "Only its name, Loot", "Nothing, until you write a ToString", "Each property's value, with no names"],
                0,
                "The generated ToString writes the record's name, then Name = value for each public property, as in Loot { Name = Wolf pelt, Price = 4 }."),
            new QuizQuestion(
                "Two records are made by two news, with the same data. What does == say?",
                null,
                ["True: == on records compares the data", "False: they're two different objects", "It depends on which was made first", "It won't compile: records can't use =="],
                0,
                "For records, == asks whether the data matches, not whether it's the same object. Two separately made records with the same values are equal."),
            new QuizQuestion(
                "Is a record a reference type or a value type?",
                null,
                ["A reference type, like any class", "A value type, like int", "Neither: it's a kind of string", "A value type, but only if it has no methods"],
                0,
                "A record is a class with extra code written for it, so its variables hold references, and it's made with new and kept on the heap."),
            new QuizQuestion(
                "Why are a record's properties usually { get; init; }?",
                null,
                ["A record holds data that's set once, as it's made, and never changes", "Records can't have set accessors at all", "init makes the record print faster", "So that == can change the data"],
                0,
                "A record describes facts: this reward is a wolf pelt and 12 gold. Setting them once keeps them true. A set accessor is allowed, but a record whose data changes can stop being equal to what it equalled a moment ago."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.1.c1", "What is a record?", "A class made for holding data. Write record instead of class, and C# writes its ToString, its == and a way to copy it."),
            new RecapCard("2.12.1.c2", "What does a record's ToString print?", "Its name, then each public property and its value in braces, such as Reward { Item = Wolf pelt, Gold = 12 }."),
            new RecapCard("2.12.1.c3", "What does == compare on two records?", "Their data. Two records made separately with the same values are equal."),
            new RecapCard("2.12.1.c4", "How do you change a value in a record with init properties?", "You don't: setting one later is CS8852. Make a new record with the new value instead."),
        ],
    };

    private static LessonContent PositionalRecords() => new()
    {
        LessonId = "2.12.2",
        Concept = """
            Lesson 2.12.1's Reward took five lines to say "an item and some gold". Records are so often just a few values that C# has a shorter way to write them. A **positional record** lists its properties in brackets after its name, and that one line is the whole record:

            ```
            record Item(string Name, int Price);
            ```

            Think of a form with its boxes printed in order: Name, then Price. Whoever fills it in writes the values in the order of the boxes, and from then on the form holds them, each under its label.

            **A positional record:**

            ```
            var sword = new Item("Iron sword", 40);
            Console.WriteLine(sword.Name);
            Console.WriteLine(sword);

            record Item(string Name, int Price);
            ```

            ```text
            Iron sword
            Item { Name = Iron sword, Price = 40 }
            ```

            **Piece by piece:**

            - `record Item(string Name, int Price);` declares the record. The brackets hold parameters, like the primary constructors of lesson 2.4.7, and the line ends with a semicolon because there's no body.
            - From each parameter, C# makes a public property with the same name and type: `Name` and `Price`, each `{ get; init; }`. That's the difference from a class's primary constructor, whose parameters stay out of sight inside the class.
            - C# also writes a constructor that takes the values in the same order and sets the properties. So `new Item("Iron sword", 40)` passes the name, then the price.
            - Everything else a record gets comes too: the ToString on the last line, ==, and copying.

            **Capital letters.** The parameters become properties, so name them the way properties are named, in PascalCase: `Name`, not `name`.

            **Adding to it.** A positional record can still have a body. Put braces where the semicolon was, with methods and any other members inside:

            ```
            record Item(string Name, int Price)
            {
                public int SellPrice() => Price / 2;
            }
            ```

            Inside the body, Name and Price are the properties, used like any others.

            **Defaults and names.** The brackets are a parameter list, so everything from lesson 1.7.10 works there. `record Potion(string Name, int Heal = 25);` lets `new Potion("Minor tonic")` leave the heal out, and `new Item(Name: "Oak shield", Price: 25)` names each value as it's passed.

            **The rules:**

            1. Write record, the name, and the properties in brackets, each with its type: `record Item(string Name, int Price);`.
            2. Name them in PascalCase, because each one becomes a public property.
            3. Each property is `{ get; init; }`: set as the record is made, then never again.
            4. Make one with new, passing a value for each property in order, or by name.
            5. When the record needs methods, give it a body in braces instead of the semicolon.

            **Common mistakes:**

            - Leaving out a value: `new Item("Iron sword")` is **CS7036**, There is no argument given that corresponds to the required parameter 'Price' of 'Item.Item(string, int)'. Pass every value, or give that parameter a default.
            - Values in the wrong order: `new Item(40, "Iron sword")` is **CS1503**, Argument 1: cannot convert from 'int' to 'string'. When two parameters have the same type, the compiler can't catch a swap at all, so named arguments are worth using there.
            - Setting a property later: `sword.Price = 50;` is **CS8852**, as for any init property.
            - A class where you meant a record: `class Item(string Name, int Price)` compiles, but `sword.Name` is then **CS1061**, 'Item' does not contain a definition for 'Name', because a class's primary constructor makes no properties.
            """,
        UnderTheHood = """
            The one line `record Item(string Name, int Price);` is shorthand. The compiler writes the long form for you, much as if you'd typed this, with the constructor of lesson 2.4.1 setting each property from the parameter of the same name:

            ```
            record Item
            {
                public Item(string Name, int Price)
                {
                    this.Name = Name;
                    this.Price = Price;
                }

                public string Name { get; init; }
                public int Price { get; init; }
            }
            ```

            Then it adds all the members every record gets, and one more: a method called Deconstruct, which lesson 2.12.5 explains.

            Positional records came first, in C# 9. Classes got primary constructors three years later, in C# 12, with brackets that look just the same, but in a class the parameters stay parameters. In a record they become properties, because a record is data, and data is there to be read.

            **Positional or braces?** Most records in modern C# are positional: they're short, and new can't forget a value, because every parameter without a default must be passed. Write the properties in braces instead when a record has many values and most are usually left at their starting values, so an object initializer that names only the few that differ reads better.
            """,
        Examples =
        [
            new WorkedExample(
                "One line, one record",
                """
                var sword = new Item("Iron sword", 40);
                var shield = new Item("Oak shield", 25);

                Console.WriteLine(sword);
                Console.WriteLine($"{shield.Name} costs {shield.Price} gold.");

                record Item(string Name, int Price);
                """,
                """
                This prints:

                ```text
                Item { Name = Iron sword, Price = 40 }
                Oak shield costs 25 gold.
                ```

                The last line declares the whole record: two properties, a constructor, and everything a record gets. The first two lines use that constructor, passing a name and then a price. The rest reads the record two ways: whole, through its ToString, and one property at a time, as for any object.

                **Try this:** add a third parameter, `int Weight`, to the record. Both news now give CS7036 until you pass a weight to each, and the printed sword shows its weight too.
                """),
            new WorkedExample(
                "A body for the maths",
                """
                var wolf = new Foe("Grey wolf", 40, 6);
                var bear = new Foe("Cave bear", 90, 14);

                Console.WriteLine(wolf);
                Console.WriteLine($"{wolf.Name} falls in {wolf.HitsToBeat(12)} hits.");
                Console.WriteLine($"{bear.Name} falls in {bear.HitsToBeat(12)} hits.");

                record Foe(string Name, int Health, int Damage)
                {
                    public int HitsToBeat(int hit) => (Health + hit - 1) / hit;
                }
                """,
                """
                This prints:

                ```text
                Foe { Name = Grey wolf, Health = 40, Damage = 6 }
                Grey wolf falls in 4 hits.
                Cave bear falls in 8 hits.
                ```

                The record has a body, so braces take the place of the semicolon. Inside, HitsToBeat reads the Health property like any method in a class.

                The sum rounds up: dividing whole numbers rounds down (lesson 1.10.1), so adding hit - 1 first makes any part of a hit count as a whole one. The wolf needs 40 damage: three hits of 12 make 36, not enough, so it takes 4. The bear's 90 takes 8.

                **Try this:** add a method `public int RoundsToSurvive(int health) => (health + Damage - 1) / Damage;` and work out how many of the bear's hits a hero with 100 health can take.
                """),
            new WorkedExample(
                "Defaults and names",
                """
                var tonic = new Potion("Minor tonic");
                var draught = new Potion("Troll draught", 60);
                var salve = new Potion(Heal: 40, Name: "Bramble salve");

                Console.WriteLine(tonic);
                Console.WriteLine(draught);
                Console.WriteLine(salve);

                record Potion(string Name, int Heal = 25);
                """,
                """
                This prints:

                ```text
                Potion { Name = Minor tonic, Heal = 25 }
                Potion { Name = Troll draught, Heal = 60 }
                Potion { Name = Bramble salve, Heal = 40 }
                ```

                Heal has a default of 25, so the tonic can leave it out. The draught passes 60, in order. The salve names both values, so they can come in any order: the names match the parameters, and the parameters are the properties.

                **Try this:** give Name a default too, `string Name = "Plain water"`, and make a potion with `new Potion()`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var gem = new Gem("Ember opal", 75);
                Console.WriteLine($"{gem.Name}: {gem.Value} gold");

                record Gem(string Name, int Value);
                """,
                "What does this print?",
                ["Ember opal: 75 gold", "Gem { Name = Ember opal, Value = 75 }", "Error CS1061: Gem has no member called Name", ": gold"],
                0,
                "Each parameter of a positional record becomes a public property with the same name, so gem.Name and gem.Value can be read like any properties."),
            new PredictQuestion(
                """
                var axe = new Weapon("Hand axe");
                Console.WriteLine(axe);

                record Weapon(string Name, int Damage);
                """,
                "What happens?",
                ["Error CS7036: there's no value for Damage", "It prints Weapon { Name = Hand axe, Damage = 0 }", "It prints Weapon { Name = Hand axe }", "It crashes when it runs"],
                0,
                "The record's constructor needs a value for every parameter without a default. Damage has none, so new must pass it."),
            new PredictQuestion(
                """
                var wolf = new Foe("Grey wolf", 40);
                Console.WriteLine(wolf.Name);

                class Foe(string Name, int Health)
                {
                }
                """,
                "Foe is a class here, not a record. What happens?",
                ["Error CS1061: Foe has no member called Name", "It prints Grey wolf", "It prints Foe", "It prints nothing"],
                0,
                "A class's primary constructor makes parameters, not properties, so code outside can't see Name. A positional record would have made it a public property."),
            new PredictQuestion(
                """
                var torch = new Torch("Pitch torch");
                Console.WriteLine(torch.Hours);

                record Torch(string Name, int Hours = 4);
                """,
                "What does this print?",
                ["4", "0", "Error CS7036: there's no value for Hours", "Pitch torch"],
                0,
                "Hours has a default of 4, so new can leave it out, and the property gets the default."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Shorter",
                Prompt = """
                    This record is written the long way. Rewrite it as the one-line positional record `record Item(string Name, int Price);`, and make the sword with `new Item("Iron sword", 40)`. It still prints:

                    ```text
                    Item { Name = Iron sword, Price = 40 }
                    ```
                    """,
                StarterCode = """
                    var sword = new Item { Name = "Iron sword", Price = 40 };
                    Console.WriteLine(sword);

                    record Item
                    {
                        public string Name { get; init; } = "";
                        public int Price { get; init; }
                    }
                    """,
                ExpectedOutput = "Item { Name = Iron sword, Price = 40 }",
                MustContain = ["record Item(string Name, int Price);", "new Item(\"Iron sword\", 40)"],
                Hint = "The whole record becomes one line ending in a semicolon. new then passes the values in brackets, in order, instead of naming them in braces.",
                Solution = """
                    var sword = new Item("Iron sword", 40);
                    Console.WriteLine(sword);

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Two potions",
                Prompt = """
                    Write a positional record `Potion` with a string `Name` and an int `Heal`. Make a `Minor tonic` that heals 15 and a `Troll draught` that heals 60, and print each one:

                    ```text
                    Potion { Name = Minor tonic, Heal = 15 }
                    Potion { Name = Troll draught, Heal = 60 }
                    ```
                    """,
                ExpectedOutput = "Potion { Name = Minor tonic, Heal = 15 }\nPotion { Name = Troll draught, Heal = 60 }",
                MustContain = ["record Potion(string Name, int Heal);"],
                MustNotContain = ["Name = "],
                Hint = "One line declares the record. Each new passes the name, then the heal.",
                Solution = """
                    var tonic = new Potion("Minor tonic", 15);
                    var draught = new Potion("Troll draught", 60);

                    Console.WriteLine(tonic);
                    Console.WriteLine(draught);

                    record Potion(string Name, int Heal);
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Know your foe",
                Prompt = """
                    Write a positional record `Foe` with a string `Name`, an int `Health` and an int `Damage`. Make a grey wolf (40 health, 6 damage) and a cave bear (90 health, 14 damage), and print a line for each, reading its properties:

                    ```text
                    Grey wolf has 40 health and hits for 6.
                    Cave bear has 90 health and hits for 14.
                    ```
                    """,
                ExpectedOutput = "Grey wolf has 40 health and hits for 6.\nCave bear has 90 health and hits for 14.",
                MustContain = ["record Foe(", ".Health", ".Damage"],
                MustNotContain = ["40 health", "90 health"],
                Hint = "An interpolated string can read each property: {wolf.Name}, {wolf.Health} and {wolf.Damage}.",
                Solution = """
                    var wolf = new Foe("Grey wolf", 40, 6);
                    var bear = new Foe("Cave bear", 90, 14);

                    Console.WriteLine($"{wolf.Name} has {wolf.Health} health and hits for {wolf.Damage}.");
                    Console.WriteLine($"{bear.Name} has {bear.Health} health and hits for {bear.Damage}.");

                    record Foe(string Name, int Health, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Torches burn for four hours",
                Prompt = """
                    Write a positional record `Torch` with a string `Name` and an int `Hours` that's 4 unless new says otherwise. Make a `Pitch torch` with `new Torch("Pitch torch")`, leaving the hours out, and an `Oil lamp` that burns for 10. Print how long each burns:

                    ```text
                    Pitch torch burns for 4 hours.
                    Oil lamp burns for 10 hours.
                    ```
                    """,
                ExpectedOutput = "Pitch torch burns for 4 hours.\nOil lamp burns for 10 hours.",
                MustContain = ["int Hours = 4", "new Torch(\"Pitch torch\")"],
                MustNotContain = ["4 hours", "10 hours"],
                Hint = "A default goes after the parameter's name, as in lesson 1.7.10: int Hours = 4.",
                Solution = """
                    var torch = new Torch("Pitch torch");
                    var lamp = new Torch("Oil lamp", 10);

                    Console.WriteLine($"{torch.Name} burns for {torch.Hours} hours.");
                    Console.WriteLine($"{lamp.Name} burns for {lamp.Hours} hours.");

                    record Torch(string Name, int Hours = 4);
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest log",
                Prompt = """
                    Without looking back, write a positional record `Quest` with a string `Id`, a string `Title` and an int `Xp`. Keep these three quests in an array: `Z01-Q004`, `Wolves at the mill`, 120 XP; `Z01-Q005`, `The drowned bell`, 150 XP; and `Z01-Q006`, `Smoke on the ridge`, 90 XP. Print each title with its XP, then the total:

                    ```text
                    Wolves at the mill: 120 XP
                    The drowned bell: 150 XP
                    Smoke on the ridge: 90 XP
                    Total: 360 XP
                    ```
                    """,
                ExpectedOutput = "Wolves at the mill: 120 XP\nThe drowned bell: 150 XP\nSmoke on the ridge: 90 XP\nTotal: 360 XP",
                MustContain = ["record Quest(", "Quest[]"],
                MustNotContain = ["360"],
                Hint = "The array holds three news of the record, each passing an ID, a title and the XP. A foreach prints each title and adds its Xp to a running total.",
                Solution = """
                    Quest[] log =
                    [
                        new Quest("Z01-Q004", "Wolves at the mill", 120),
                        new Quest("Z01-Q005", "The drowned bell", 150),
                        new Quest("Z01-Q006", "Smoke on the ridge", 90)
                    ];

                    int total = 0;
                    foreach (Quest quest in log)
                    {
                        Console.WriteLine($"{quest.Title}: {quest.Xp} XP");
                        total += quest.Xp;
                    }

                    Console.WriteLine($"Total: {total} XP");

                    record Quest(string Id, string Title, int Xp);
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "An average hit",
                Prompt = """
                    This won't run yet: the top calls a method `Average` that the record doesn't have. Give Weapon a body with that method. It takes nothing and hands back the hit halfway between MinHit and MaxHit, with whole-number division. Then the program prints:

                    ```text
                    Hand axe hits for 6 on average.
                    War hammer hits for 11 on average.
                    ```
                    """,
                StarterCode = """
                    var axe = new Weapon("Hand axe", 4, 9);
                    var hammer = new Weapon("War hammer", 7, 16);

                    Console.WriteLine($"{axe.Name} hits for {axe.Average()} on average.");
                    Console.WriteLine($"{hammer.Name} hits for {hammer.Average()} on average.");

                    record Weapon(string Name, int MinHit, int MaxHit);
                    """,
                ExpectedOutput = "Hand axe hits for 6 on average.\nWar hammer hits for 11 on average.",
                MustContain = ["Average() =>"],
                Hint = "Replace the semicolon at the end of the record with braces, and write an expression-bodied method inside: add the two hits and divide by 2.",
                Solution = """
                    var axe = new Weapon("Hand axe", 4, 9);
                    var hammer = new Weapon("War hammer", 7, 16);

                    Console.WriteLine($"{axe.Name} hits for {axe.Average()} on average.");
                    Console.WriteLine($"{hammer.Name} hits for {hammer.Average()} on average.");

                    record Weapon(string Name, int MinHit, int MaxHit)
                    {
                        public int Average() => (MinHit + MaxHit) / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Copying from the spellbook",
                Prompt = """
                    Write a positional record `Spell` with a string `Name`, an int `Cost` and an int `Power`. The spellbook lists the cost first, so make the spell by naming every value, in this order: `Cost: 3`, then `Power: 12`, then `Name: "Ember dart"`. Print the spell, then how much power each point of mana buys:

                    ```text
                    Spell { Name = Ember dart, Cost = 3, Power = 12 }
                    Power per mana: 4
                    ```
                    """,
                ExpectedOutput = "Spell { Name = Ember dart, Cost = 3, Power = 12 }\nPower per mana: 4",
                MustContain = ["record Spell(string Name, int Cost, int Power);", "Cost: 3, Power: 12, Name: \"Ember dart\""],
                MustNotContain = ["Power per mana: 4"],
                Hint = "Named arguments can come in any order, as long as every one is named. Work out the second line from the spell's own Power and Cost.",
                Solution = """
                    var dart = new Spell(Cost: 3, Power: 12, Name: "Ember dart");

                    Console.WriteLine(dart);
                    Console.WriteLine($"Power per mana: {dart.Power / dart.Cost}");

                    record Spell(string Name, int Cost, int Power);
                    """,
            },
            new Exercise
            {
                Id = "2.12.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The stock list",
                Prompt = """
                    A trader reads you her stock, one item at a time, as a name and a price with a comma between. Write a positional record `Item` with a string `Name` and an int `Price`. Three times, print `Item and price?`, read a line, split it at the comma and make an Item from the two parts. Keep the items in an array. Then print every item, and the cheapest.

                    If the player types `Iron sword,40`, `Oak shield,25` and `Healing draught,12`, it prints:

                    ```text
                    Item and price?
                    Item and price?
                    Item and price?
                    Item { Name = Iron sword, Price = 40 }
                    Item { Name = Oak shield, Price = 25 }
                    Item { Name = Healing draught, Price = 12 }
                    Cheapest: Healing draught, 12 gold
                    ```
                    """,
                ExpectedOutput = "Item and price?\nItem and price?\nItem and price?\nItem { Name = Iron sword, Price = 40 }\nItem { Name = Oak shield, Price = 25 }\nItem { Name = Healing draught, Price = 12 }\nCheapest: Healing draught, 12 gold",
                Input = ["Iron sword,40", "Oak shield,25", "Healing draught,12"],
                MustContain = ["record Item(string Name, int Price);", "Split(','"],
                MustNotContain = ["Healing draught,"],
                Hint = "Split(',') gives an array of two strings: the name at [0] and the price at [1], which int.Parse turns into a number. Then keep the cheapest the way you'd keep the best.",
                Solution = """
                    Item[] stock = new Item[3];
                    for (int i = 0; i < stock.Length; i++)
                    {
                        Console.WriteLine("Item and price?");
                        string[] parts = (Console.ReadLine() ?? "").Split(',');
                        stock[i] = new Item(parts[0].Trim(), int.Parse(parts[1]));
                    }

                    Item cheapest = stock[0];
                    foreach (Item item in stock)
                    {
                        Console.WriteLine(item);
                        if (item.Price < cheapest.Price)
                        {
                            cheapest = item;
                        }
                    }

                    Console.WriteLine($"Cheapest: {cheapest.Name}, {cheapest.Price} gold");

                    record Item(string Name, int Price);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.2.d1",
                Prompt = """
                    A hand axe does 5 damage, so this should print the line below, but Sharpen reports **CS7036**: There is no argument given that corresponds to the required parameter 'Damage' of 'Weapon.Weapon(string, int)'. Fix the line that makes the axe:

                    ```text
                    Weapon { Name = Hand axe, Damage = 5 }
                    ```
                    """,
                BrokenCode = """
                    var axe = new Weapon("Hand axe");
                    Console.WriteLine(axe);

                    record Weapon(string Name, int Damage);
                    """,
                ExpectedOutput = "Weapon { Name = Hand axe, Damage = 5 }",
                Hint = "The record's constructor takes a value for each parameter, in order. Which one is missing?",
                Solution = """
                    var axe = new Weapon("Hand axe", 5);
                    Console.WriteLine(axe);

                    record Weapon(string Name, int Damage);
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.2.d2",
                Prompt = """
                    This should print `Grey wolf: 40 health`, but Sharpen reports **CS1061**: 'Foe' does not contain a definition for 'Name'. Foe is only data, so fix it by changing the kind of type it is, not the top of the program.
                    """,
                BrokenCode = """
                    var wolf = new Foe("Grey wolf", 40);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");

                    class Foe(string Name, int Health)
                    {
                    }
                    """,
                ExpectedOutput = "Grey wolf: 40 health",
                Hint = "A class's primary constructor makes parameters, which outside code can't see. Which kind of type turns each parameter into a public property?",
                Solution = """
                    var wolf = new Foe("Grey wolf", 40);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");

                    record Foe(string Name, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.2.d3",
                Prompt = """
                    This should print `Bramble salve heals 40.`, but Sharpen reports **CS1503**, Argument 1: cannot convert from 'int' to 'string', and another error for argument 2. Fix the line that makes the salve.
                    """,
                BrokenCode = """
                    var salve = new Potion(40, "Bramble salve");
                    Console.WriteLine($"{salve.Name} heals {salve.Heal}.");

                    record Potion(string Name, int Heal);
                    """,
                ExpectedOutput = "Bramble salve heals 40.",
                Hint = "Values are matched to the parameters by position. Look at the order in the record's brackets.",
                Solution = """
                    var salve = new Potion("Bramble salve", 40);
                    Console.WriteLine($"{salve.Name} heals {salve.Heal}.");

                    record Potion(string Name, int Heal);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this one line give you?",
                "record Item(string Name, int Price);",
                ["A record with public init properties Name and Price, and a constructor that takes both", "A record with two private parameters and no properties", "A method called Item that takes a name and a price", "A class with two public fields"],
                0,
                "Each parameter of a positional record becomes a public { get; init; } property, and C# writes a constructor that sets them, plus everything a record gets."),
            new QuizQuestion(
                "How is a positional record different from a class with a primary constructor?",
                null,
                ["The record's parameters become public properties; the class's stay parameters that outside code can't see", "There's no difference: record is just another word for class", "The class's parameters become properties; the record's don't", "A record can't have a body, but a class can"],
                0,
                "The brackets look the same, but only a record turns each parameter into a public property. That's why wolf.Name works for a record and is CS1061 for a class."),
            new QuizQuestion(
                "Why are a positional record's parameters written in PascalCase, like Name?",
                null,
                ["Each one becomes a public property, and properties are named in PascalCase", "The compiler refuses lower-case parameters", "PascalCase makes the record print faster", "So they can't be confused with the record's name"],
                0,
                "The parameter's name is the property's name, so it follows the naming convention for properties. name would compile, but item.name would look wrong to every C# programmer."),
            new QuizQuestion(
                "How do you add a method to a positional record?",
                null,
                ["Replace the semicolon at the end with braces, and write the method inside", "Write it inside the brackets with the parameters", "You can't: positional records only hold data", "Write it in a separate class called ItemMethods"],
                0,
                "record Item(string Name, int Price) { ... } has a body, just like a class, and its methods can use the properties."),
            new QuizQuestion(
                "What does new Potion(\"Minor tonic\") need to compile?",
                "record Potion(string Name, int Heal = 25);",
                ["Nothing more: Heal has a default, so it can be left out", "A value for Heal, or it's CS7036", "Named arguments for both values", "A body in braces"],
                0,
                "Parameters with defaults can be left out, and the property gets the default. Without = 25, leaving Heal out would be CS7036."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.2.c1", "What is a positional record?", "A record with its properties in brackets after its name, as in record Item(string Name, int Price);. One line declares the whole thing."),
            new RecapCard("2.12.2.c2", "What does each parameter of a positional record become?", "A public property with the same name and type, set with init: set once as the record is made."),
            new RecapCard("2.12.2.c3", "How do you make a positional record?", "With new and a value for each parameter, in order or by name: new Item(\"Iron sword\", 40)."),
            new RecapCard("2.12.2.c4", "How do you give a positional record a method?", "Put braces where the semicolon was, and write the method inside, as in a class."),
        ],
    };

    private static LessonContent WithAChangedCopy() => new()
    {
        LessonId = "2.12.3",
        Concept = """
            A record's data is set once. But games change: the smith sharpens your sword, the village raises a bounty, a quest moves on to its next stage. With records, you don't change the old one. You make a new one that's the same apart from what changed. The first drill of lesson 2.12.1 did that by hand, copying every value across. A **with expression** does it in one go: it makes a copy of a record with some properties changed.

            Think of a price list pinned up in a shop. When rope goes up by a copper, the shopkeeper doesn't scratch at the old list. She copies it out again with the one new price, and pins up the new list.

            **A changed copy:**

            ```
            var sword = new Item("Iron sword", 40);
            var sharpened = sword with { Price = 55 };

            Console.WriteLine(sword);
            Console.WriteLine(sharpened);

            record Item(string Name, int Price);
            ```

            ```text
            Item { Name = Iron sword, Price = 40 }
            Item { Name = Iron sword, Price = 55 }
            ```

            **Piece by piece:**

            - `sword with { ... }` starts from sword and makes a new record: a copy of it.
            - The braces list the properties to change, written like an object initializer (lesson 2.4.5): `Price = 55`. Everything not listed is copied as it is, so the name stays Iron sword.
            - The result is a new record, kept here in sharpened. sword itself doesn't change: it still costs 40.

            **Several at once.** List as many as you need, with commas between: `wolf with { Name = "Elder wolf", Health = 80 }`.

            **From the old values.** A new value can be worked out from the record you're copying: `bounty with { Gold = bounty.Gold + 10 }`.

            **Replacing.** To keep only the new version, store it back in the same variable: `sword = sword with { Price = 55 };`. The variable now refers to the new record. This is how a record "changes" as a game is played: each change is a new record that takes the old one's place.

            **Where with works.** On records, and on any struct from unit 2.11, where it copies the value and changes the copy. Not on an ordinary class, which has no copy for with to start from: copying a class's objects is up to you, with a Copy method like the ones in lesson 2.7.6.

            **The rules:**

            1. Write the record, with, and braces listing the properties to change: `sword with { Price = 55 }`.
            2. Every property not listed is copied as it is.
            3. The original never changes. with gives you a new record.
            4. Use the new record, or store it. A with on its own does nothing.
            5. You can only list properties that can be set while an object is being made: init or set.

            **Common mistakes:**

            - with on an ordinary class: **CS8858**, The receiver type 'Hero' is not a valid record type and is not a struct type.
            - A with on a line by itself, as in `sword with { Price = 55 };`: **CS0201**, Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement. The copy would be made and thrown away, so the compiler refuses. Store it: `sword = sword with { Price = 55 };`.
            - A value worked out from another property, but kept in a starting value: `public int SellPrice { get; } = Price / 2;`. with copies it as it was, so a copy with a new price keeps the old sell price. Work it out as it's read instead, with a computed property: `public int SellPrice => Price / 2;`.
            """,
        UnderTheHood = """
            Every record class has a hidden method that makes a copy of it, one of the members C# writes for you (lesson 2.12.1). It makes a new record of the same type and copies every field across, one by one. You can't call it yourself: with is how you use it.

            `sword with { Price = 55 }` runs in two steps:

            1. Make the copy: a new Item, with every field the same as sword's.
            2. Set each listed property on the copy, through its init accessor. That's allowed, because the copy is still being made, and that's the moment init is for.

            Then the finished copy is the result.

            **A shallow copy.** Each field is copied as it is, so a field that holds a reference copies the reference, not the object it points at. A record holding an array gets a copy that shares the very same array: change an element through one, and the other sees it. That's the shallow copy of lessons 1.15.5 and 2.7.6. To give the copy an array of its own, list it in the braces with a fresh one: `pack with { Items = [.. pack.Items] }`.

            **Why the stale value.** A property with a starting value, like `SellPrice { get; } = Price / 2`, works its value out once, when the record is first made, and keeps it in a field. with doesn't make the record again from the start: it copies the fields, that one included. A computed property keeps no field. It works its value out each time it's read, so it's always right.

            For a struct, with needs no hidden method: assigning a value type already copies it. with copies the value, then sets the listed properties on the copy.
            """,
        Examples =
        [
            new WorkedExample(
                "A sharper sword",
                """
                var sword = new Item("Iron sword", 40);
                var sharpened = sword with { Price = 55 };

                Console.WriteLine(sword);
                Console.WriteLine(sharpened);

                record Item(string Name, int Price);
                """,
                """
                This prints:

                ```text
                Item { Name = Iron sword, Price = 40 }
                Item { Name = Iron sword, Price = 55 }
                ```

                The second line makes a copy of sword, with Price set to 55, and keeps it in sharpened. Name isn't in the braces, so the copy keeps the original's. Printing both shows that sword itself is untouched: two records now, the old price and the new.

                **Try this:** change the second line to `var sharpened = sword with { Name = "Sharp iron sword", Price = 55 };` and run it again.
                """),
            new WorkedExample(
                "A quest moves on",
                """
                var quest = new QuestState("Z01-Q005", "Find the bell", 1);
                Console.WriteLine(quest);

                quest = quest with { Stage = "Raise the bell", Step = 2 };
                Console.WriteLine(quest);

                quest = quest with { Stage = "Ring the bell", Step = quest.Step + 1 };
                Console.WriteLine(quest);

                record QuestState(string Id, string Stage, int Step);
                """,
                """
                This prints:

                ```text
                QuestState { Id = Z01-Q005, Stage = Find the bell, Step = 1 }
                QuestState { Id = Z01-Q005, Stage = Raise the bell, Step = 2 }
                QuestState { Id = Z01-Q005, Stage = Ring the bell, Step = 3 }
                ```

                Each with makes a copy with two properties changed, and stores it back in quest, so the variable always holds the latest state. The ID is never listed, so every copy keeps it.

                The last one works out the new step from the old: `quest.Step + 1` reads the record being copied, which is at step 2, so the copy is at step 3.

                **Try this:** keep the very first state in a second variable, `var start = quest;`, before any changes, and print it at the end. It still says step 1.
                """),
            new WorkedExample(
                "Elite and aged",
                """
                var wolf = new Foe("Grey wolf", 40, 6);
                var elite = wolf with { Name = "Elite grey wolf", Health = wolf.Health * 2 };
                var aged = wolf with { Name = "Old grey wolf", Damage = wolf.Damage - 2 };

                Console.WriteLine(wolf);
                Console.WriteLine(elite);
                Console.WriteLine(aged);

                record Foe(string Name, int Health, int Damage);
                """,
                """
                This prints:

                ```text
                Foe { Name = Grey wolf, Health = 40, Damage = 6 }
                Foe { Name = Elite grey wolf, Health = 80, Damage = 6 }
                Foe { Name = Old grey wolf, Health = 40, Damage = 4 }
                ```

                Emberfall's foes come in variants: an elite with more health, an aged one that hits softer. Each variant is the base wolf with a few things changed, which is exactly what with makes. Both copies start from the same wolf, and the wolf itself is never changed, so it's still there to copy again.

                **Try this:** add a named variant, `Ashmaw`, with 60 health and 9 damage, made from the wolf in one with.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var bounty = new Bounty("Grey wolf", 12);
                var raised = bounty with { Gold = 20 };
                Console.WriteLine(bounty.Gold);
                Console.WriteLine(raised.Gold);

                record Bounty(string Target, int Gold);
                """,
                "What does this print?",
                ["12 / 20", "20 / 20", "12 / 12", "Error CS8852: Gold is init"],
                0,
                "with makes a new record and leaves the original alone. bounty still has 12 gold; raised is the copy with 20. Setting init properties is fine inside with, because the copy is still being made."),
            new PredictQuestion(
                """
                var reward = new Reward { Item = "Wolf pelt", Gold = 12 };
                var doubled = reward with { Gold = 24 };
                Console.WriteLine(doubled.Gold);

                class Reward
                {
                    public string Item { get; init; } = "";
                    public int Gold { get; init; }
                }
                """,
                "Reward is a class. What happens?",
                ["Error CS8858: with only works on records and structs", "It prints 24", "It prints 12", "Error CS8852: Gold is init"],
                0,
                "An ordinary class has no copy for with to start from, so the compiler refuses. Make Reward a record, and it prints 24."),
            new PredictQuestion(
                """
                var sword = new Item("Iron sword", 40);
                var fine = sword with { Price = 100 };
                Console.WriteLine(fine.SellPrice);

                record Item(string Name, int Price)
                {
                    public int SellPrice { get; } = Price / 2;
                }
                """,
                "What does this print?",
                ["20", "50", "0", "Error CS8852: SellPrice can't be set"],
                0,
                "SellPrice was worked out once, when sword was made: 40 / 2 = 20. with copies it as it is and only changes Price. A computed property, SellPrice => Price / 2, would give 50."),
            new PredictQuestion(
                """
                var torch = new Torch("Pitch torch", 4);
                torch with { Hours = 2 };
                Console.WriteLine(torch.Hours);

                record Torch(string Name, int Hours);
                """,
                "What happens?",
                ["Error CS0201: the copy would be made and thrown away", "It prints 2", "It prints 4", "Error CS8852: Hours is init"],
                0,
                "A with expression makes a value, and a value on a line by itself isn't a statement. Store it, as in torch = torch with { Hours = 2 };."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Rope on sale",
                Prompt = """
                    Rope is on sale for 7 gold, but this prints `Was 10, now 10`, because onSale is the same rope. Make onSale a copy of rope with its price set to 7, using with, so it prints:

                    ```text
                    Was 10, now 7
                    ```
                    """,
                StarterCode = """
                    var rope = new Item("Rope", 10);
                    var onSale = rope;
                    Console.WriteLine($"Was {rope.Price}, now {onSale.Price}");

                    record Item(string Name, int Price);
                    """,
                ExpectedOutput = "Was 10, now 7",
                MustContain = ["rope with { Price = 7 }"],
                Hint = "Write the record to copy, then with, then braces holding the property to change.",
                Solution = """
                    var rope = new Item("Rope", 10);
                    var onSale = rope with { Price = 7 };
                    Console.WriteLine($"Was {rope.Price}, now {onSale.Price}");

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A greater tonic",
                Prompt = """
                    Write a positional record `Potion` with a string `Name` and an int `Heal`. Make a `Minor tonic` that heals 15. Then make a greater one from it with with, changing its name to `Greater tonic` and its heal to 40. Print both:

                    ```text
                    Potion { Name = Minor tonic, Heal = 15 }
                    Potion { Name = Greater tonic, Heal = 40 }
                    ```
                    """,
                ExpectedOutput = "Potion { Name = Minor tonic, Heal = 15 }\nPotion { Name = Greater tonic, Heal = 40 }",
                MustContain = ["record Potion(", " with {"],
                MustNotContain = ["new Potion(\"Greater"],
                Hint = "Two properties change, so the braces after with hold both, with a comma between.",
                Solution = """
                    var tonic = new Potion("Minor tonic", 15);
                    var greater = tonic with { Name = "Greater tonic", Heal = 40 };

                    Console.WriteLine(tonic);
                    Console.WriteLine(greater);

                    record Potion(string Name, int Heal);
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The bounty grows",
                Prompt = """
                    Write a positional record `Bounty` with a string `Target` and an int `Gold`. Post a bounty of 12 gold on a `Grey wolf` and print it. Each night the wolf isn't caught, the village adds 10 gold: with a for loop that runs twice, replace the bounty with a copy worth 10 more, and print it each time:

                    ```text
                    Bounty { Target = Grey wolf, Gold = 12 }
                    Bounty { Target = Grey wolf, Gold = 22 }
                    Bounty { Target = Grey wolf, Gold = 32 }
                    ```
                    """,
                ExpectedOutput = "Bounty { Target = Grey wolf, Gold = 12 }\nBounty { Target = Grey wolf, Gold = 22 }\nBounty { Target = Grey wolf, Gold = 32 }",
                MustContain = ["record Bounty(", " with {", "+ 10", "for ("],
                MustNotContain = ["22", "32"],
                Hint = "Inside the loop, store the copy back in the same variable: bounty = bounty with { ... };. The new gold is the old bounty's Gold plus 10.",
                Solution = """
                    var bounty = new Bounty("Grey wolf", 12);
                    Console.WriteLine(bounty);

                    for (int night = 1; night <= 2; night++)
                    {
                        bounty = bounty with { Gold = bounty.Gold + 10 };
                        Console.WriteLine(bounty);
                    }

                    record Bounty(string Target, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e4",
                Tier = ExerciseTier.Core,
                Title = "A fine sword",
                Prompt = """
                    Write a positional record `Weapon` with a string `Name`, an int `Damage` and an int `Price`. Make an `Iron sword` with 8 damage that costs 40. A fine version is the same sword with the name `Fine iron sword`, 2 more damage and twice the price. Make it from the sword with one with, working the numbers out from the sword's own, and print both:

                    ```text
                    Weapon { Name = Iron sword, Damage = 8, Price = 40 }
                    Weapon { Name = Fine iron sword, Damage = 10, Price = 80 }
                    ```
                    """,
                ExpectedOutput = "Weapon { Name = Iron sword, Damage = 8, Price = 40 }\nWeapon { Name = Fine iron sword, Damage = 10, Price = 80 }",
                MustContain = ["record Weapon(", " with {", ".Damage + 2", ".Price * 2"],
                MustNotContain = ["10", "80"],
                Hint = "Three properties change, so list all three in the braces. The new damage is the sword's Damage + 2.",
                Solution = """
                    var sword = new Weapon("Iron sword", 8, 40);
                    var fine = sword with { Name = "Fine iron sword", Damage = sword.Damage + 2, Price = sword.Price * 2 };

                    Console.WriteLine(sword);
                    Console.WriteLine(fine);

                    record Weapon(string Name, int Damage, int Price);
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: step by step",
                Prompt = """
                    Without looking back, write a positional record `QuestState` with a string `Title` and an int `Step`. Start `The drowned bell` at step 1 and print it. Then move it on twice: each time, store a copy one step further on in the same variable, and print it again:

                    ```text
                    The drowned bell: step 1
                    The drowned bell: step 2
                    The drowned bell: step 3
                    ```
                    """,
                ExpectedOutput = "The drowned bell: step 1\nThe drowned bell: step 2\nThe drowned bell: step 3",
                MustContain = ["record QuestState(", " with {", "Step + 1"],
                MustNotContain = ["step 2", "step 3"],
                Hint = "quest = quest with { Step = quest.Step + 1 }; moves it on by one. Print with an interpolated string that reads Title and Step.",
                Solution = """
                    var quest = new QuestState("The drowned bell", 1);
                    Console.WriteLine($"{quest.Title}: step {quest.Step}");

                    quest = quest with { Step = quest.Step + 1 };
                    Console.WriteLine($"{quest.Title}: step {quest.Step}");

                    quest = quest with { Step = quest.Step + 1 };
                    Console.WriteLine($"{quest.Title}: step {quest.Step}");

                    record QuestState(string Title, int Step);
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A pack of his own",
                Prompt = """
                    Bram copies Ayla's pack, then swaps his rope for a lantern. But the copy shares Ayla's array, so her rope turns into a lantern too, and the program prints `Ayla: lantern, torch`. Fix the with so Bram's copy gets an array of its own: list Items in the braces too, set to a new array spread from Ayla's, `[.. aylaPack.Items]`. Then it prints:

                    ```text
                    Ayla: rope, torch
                    Bram: lantern, torch
                    ```
                    """,
                StarterCode = """
                    var aylaPack = new Pack("Ayla", ["rope", "torch"]);
                    var bramPack = aylaPack with { Owner = "Bram" };
                    bramPack.Items[0] = "lantern";

                    Console.WriteLine($"{aylaPack.Owner}: {string.Join(", ", aylaPack.Items)}");
                    Console.WriteLine($"{bramPack.Owner}: {string.Join(", ", bramPack.Items)}");

                    record Pack(string Owner, string[] Items);
                    """,
                ExpectedOutput = "Ayla: rope, torch\nBram: lantern, torch",
                MustContain = ["[.. aylaPack.Items]"],
                Hint = "with makes a shallow copy, so Items is the same array in both packs. Setting Items = [.. aylaPack.Items] in the same braces gives the copy a new array holding the same elements.",
                Solution = """
                    var aylaPack = new Pack("Ayla", ["rope", "torch"]);
                    var bramPack = aylaPack with { Owner = "Bram", Items = [.. aylaPack.Items] };
                    bramPack.Items[0] = "lantern";

                    Console.WriteLine($"{aylaPack.Owner}: {string.Join(", ", aylaPack.Items)}");
                    Console.WriteLine($"{bramPack.Owner}: {string.Join(", ", bramPack.Items)}");

                    record Pack(string Owner, string[] Items);
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The enchanter's bench",
                Prompt = """
                    Write an enum `Rarity` with `Common`, `Uncommon`, `Rare` and `Epic`, and a positional record `Ring` with a string `Name`, a Rarity `Rarity` and an int `Power`. Give Ring a method `Enchanted` that hands back a copy one rarity higher with 5 more power. Inside the record, `this with { ... }` copies the record the method was called on, and `(Rarity)((int)Rarity + 1)` is the next rarity up.

                    Make a common copper ring with 4 power, then enchant it twice, storing each result back, and print it each time:

                    ```text
                    Ring { Name = Copper ring, Rarity = Common, Power = 4 }
                    Ring { Name = Copper ring, Rarity = Uncommon, Power = 9 }
                    Ring { Name = Copper ring, Rarity = Rare, Power = 14 }
                    ```
                    """,
                ExpectedOutput = "Ring { Name = Copper ring, Rarity = Common, Power = 4 }\nRing { Name = Copper ring, Rarity = Uncommon, Power = 9 }\nRing { Name = Copper ring, Rarity = Rare, Power = 14 }",
                MustContain = ["enum Rarity", "record Ring(", "this with {", "Enchanted()"],
                MustNotContain = ["Rarity.Uncommon", "Rarity.Rare"],
                Hint = "The method's body is one with: public Ring Enchanted() => this with { Rarity = ..., Power = Power + 5 };. Then ring = ring.Enchanted(); moves it up.",
                Solution = """
                    var ring = new Ring("Copper ring", Rarity.Common, 4);
                    Console.WriteLine(ring);

                    ring = ring.Enchanted();
                    Console.WriteLine(ring);

                    ring = ring.Enchanted();
                    Console.WriteLine(ring);

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    record Ring(string Name, Rarity Rarity, int Power)
                    {
                        public Ring Enchanted() => this with { Rarity = (Rarity)((int)Rarity + 1), Power = Power + 5 };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "At the smithy",
                Prompt = """
                    Write a positional record `Weapon` with a string `Name`, an int `Damage` and an int `Price`. Start with an `Iron sword`: 8 damage, 40 gold. Keep it in `original`, and work on a second variable that starts as the same sword. Print the sword, then keep asking `What now? (sharpen, engrave <name> or done)` until the player types `done` or there's nothing more to read:

                    - `sharpen` makes the weapon a copy with 2 more damage and 5 more gold on its price, and prints `Sharpened: ` and the new damage.
                    - `engrave ` followed by a name makes it a copy with that name, and prints `Engraved: ` and the name.
                    - Anything else prints `The smith shrugs.`

                    At the end, print the original and the finished weapon. If the player types `sharpen`, `engrave Ashfang`, `sharpen` and `done`, it prints:

                    ```text
                    Weapon { Name = Iron sword, Damage = 8, Price = 40 }
                    What now? (sharpen, engrave <name> or done)
                    Sharpened: 10 damage.
                    What now? (sharpen, engrave <name> or done)
                    Engraved: Ashfang.
                    What now? (sharpen, engrave <name> or done)
                    Sharpened: 12 damage.
                    What now? (sharpen, engrave <name> or done)
                    Before: Weapon { Name = Iron sword, Damage = 8, Price = 40 }
                    After: Weapon { Name = Ashfang, Damage = 12, Price = 50 }
                    ```
                    """,
                ExpectedOutput = "Weapon { Name = Iron sword, Damage = 8, Price = 40 }\nWhat now? (sharpen, engrave <name> or done)\nSharpened: 10 damage.\nWhat now? (sharpen, engrave <name> or done)\nEngraved: Ashfang.\nWhat now? (sharpen, engrave <name> or done)\nSharpened: 12 damage.\nWhat now? (sharpen, engrave <name> or done)\nBefore: Weapon { Name = Iron sword, Damage = 8, Price = 40 }\nAfter: Weapon { Name = Ashfang, Damage = 12, Price = 50 }",
                Input = ["sharpen", "engrave Ashfang", "sharpen", "done"],
                MustContain = ["record Weapon(", " with {", "Console.ReadLine()"],
                MustNotContain = ["Ashfang\"", "Damage = 12"],
                Hint = "Read each command with ?? \"done\", so the loop ends when input runs out. StartsWith(\"engrave \") spots an engraving, and Substring(8) gives everything after those eight characters.",
                Solution = """
                    var original = new Weapon("Iron sword", 8, 40);
                    var weapon = original;
                    Console.WriteLine(weapon);

                    while (true)
                    {
                        Console.WriteLine("What now? (sharpen, engrave <name> or done)");
                        string command = (Console.ReadLine() ?? "done").Trim();
                        if (command == "done")
                        {
                            break;
                        }

                        if (command == "sharpen")
                        {
                            weapon = weapon with { Damage = weapon.Damage + 2, Price = weapon.Price + 5 };
                            Console.WriteLine($"Sharpened: {weapon.Damage} damage.");
                        }
                        else if (command.StartsWith("engrave "))
                        {
                            weapon = weapon with { Name = command.Substring(8) };
                            Console.WriteLine($"Engraved: {weapon.Name}.");
                        }
                        else
                        {
                            Console.WriteLine("The smith shrugs.");
                        }
                    }

                    Console.WriteLine($"Before: {original}");
                    Console.WriteLine($"After: {weapon}");

                    record Weapon(string Name, int Damage, int Price);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.3.d1",
                Prompt = """
                    A lucky find doubles the reward, so this should print `Wolf pelt: 12 -> 24`, but Sharpen reports **CS8858**: The receiver type 'Reward' is not a valid record type and is not a struct type. Fix the type, not the with.
                    """,
                BrokenCode = """
                    var reward = new Reward { Item = "Wolf pelt", Gold = 12 };
                    var doubled = reward with { Gold = reward.Gold * 2 };
                    Console.WriteLine($"{reward.Item}: {reward.Gold} -> {doubled.Gold}");

                    class Reward
                    {
                        public string Item { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
                ExpectedOutput = "Wolf pelt: 12 -> 24",
                Hint = "with needs a copy to start from, and only records and structs have one. Reward is plain data.",
                Solution = """
                    var reward = new Reward { Item = "Wolf pelt", Gold = 12 };
                    var doubled = reward with { Gold = reward.Gold * 2 };
                    Console.WriteLine($"{reward.Item}: {reward.Gold} -> {doubled.Gold}");

                    record Reward
                    {
                        public string Item { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.3.d2",
                Prompt = """
                    The bell has been found, so this should print `The drowned bell: step 2`, but Sharpen reports **CS0201**: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement. Fix the second line.
                    """,
                BrokenCode = """
                    var quest = new QuestState("The drowned bell", 1);
                    quest with { Step = 2 };
                    Console.WriteLine($"{quest.Title}: step {quest.Step}");

                    record QuestState(string Title, int Step);
                    """,
                ExpectedOutput = "The drowned bell: step 2",
                Hint = "with makes a new record. Where does it need to go for the next line to see it?",
                Solution = """
                    var quest = new QuestState("The drowned bell", 1);
                    quest = quest with { Step = 2 };
                    Console.WriteLine($"{quest.Title}: step {quest.Step}");

                    record QuestState(string Title, int Step);
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.3.d3",
                Prompt = """
                    The fine sword costs 100, and a trader buys at half price, so this should print `Fine iron sword sells for 50 gold.`. It prints `Fine iron sword sells for 20 gold.` instead. Fix SellPrice, so it's always half of the record's own price.
                    """,
                BrokenCode = """
                    var sword = new Item("Iron sword", 40);
                    var fine = sword with { Name = "Fine iron sword", Price = 100 };
                    Console.WriteLine($"{fine.Name} sells for {fine.SellPrice} gold.");

                    record Item(string Name, int Price)
                    {
                        public int SellPrice { get; } = Price / 2;
                    }
                    """,
                ExpectedOutput = "Fine iron sword sells for 50 gold.",
                Hint = "A starting value is worked out once, when the first sword is made, and with copies it as it is. A computed property works its value out each time it's read.",
                Solution = """
                    var sword = new Item("Iron sword", 40);
                    var fine = sword with { Name = "Fine iron sword", Price = 100 };
                    Console.WriteLine($"{fine.Name} sells for {fine.SellPrice} gold.");

                    record Item(string Name, int Price)
                    {
                        public int SellPrice => Price / 2;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this line do?",
                "var sharpened = sword with { Price = 55 };",
                ["Makes a new record, a copy of sword with Price set to 55, and leaves sword as it was", "Changes sword's price to 55", "Makes sharpened refer to sword, then changes the price of both", "Checks whether sword's price is 55"],
                0,
                "with always makes a new record. The original keeps its values; the copy has the changes listed in the braces."),
            new QuizQuestion(
                "What happens to the properties not listed in the braces?",
                null,
                ["They're copied from the original as they are", "They're set to their default values, such as 0", "They're left empty until you set them", "It won't compile until every property is listed"],
                0,
                "with copies everything, then changes only what you list. That's why it's so much shorter than making a new record by hand."),
            new QuizQuestion(
                "Why is with on an ordinary class an error (CS8858)?",
                null,
                ["A class has no copy for with to start from; only records and structs do", "Classes can't have init properties", "with only works on positional records", "Classes are value types"],
                0,
                "Every record gets a hidden copy method, and every struct is copied by assignment. A class has neither, so copying one is up to you."),
            new QuizQuestion(
                "How do you make a record \"change\" as the game goes on?",
                null,
                ["Store the copy back in the same variable, as in bounty = bounty with { Gold = 20 };", "Use with on a line by itself", "Change its init properties after it's made", "Records can never be replaced"],
                0,
                "The variable then refers to the new record. On a line by itself, a with is CS0201, because the copy would be thrown away."),
            new QuizQuestion(
                "Pack holds an array. After this line, what do the two packs share?",
                "var bramPack = aylaPack with { Owner = \"Bram\" };",
                ["The same array: with makes a shallow copy", "Nothing: with copies the array's elements too", "Only the first element", "Nothing, because with can't copy arrays"],
                0,
                "Each field is copied as it is, and an array field holds a reference. To give the copy its own array, set it in the braces too: Items = [.. aylaPack.Items]."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.3.c1", "What is a with expression?", "A copy of a record with some properties changed, as in sword with { Price = 55 }. The original doesn't change."),
            new RecapCard("2.12.3.c2", "How do you keep the changed version in the same variable?", "Store it back: sword = sword with { Price = 55 };. A with on a line by itself is CS0201."),
            new RecapCard("2.12.3.c3", "What can with be used on?", "Records and structs. On an ordinary class it's CS8858."),
            new RecapCard("2.12.3.c4", "Is a with copy shallow or deep?", "Shallow: fields are copied as they are, so a copy shares any array or object the original refers to."),
        ],
    };

    private static LessonContent ValueEquality() => new()
    {
        LessonId = "2.12.4",
        Concept = """
            Games compare things all the time. Is this the key the door wants? Is this potion already on the shelf? Did the player bring what the quest asked for? Lesson 2.12.1 showed that == on two records compares their data. This lesson looks at exactly what that means.

            Two things can be "the same" in two ways. They can be the very same object, or they can be two objects holding the same data. **Value equality** is the second: two objects count as equal when their data matches, even though they're different objects. Records have it. Your own classes don't, unless you write it, which unit 2.15 shows.

            Think of two copies of the same map, bought from two shops. They're two sheets of paper, and you can fold one without folding the other. But they show the same roads, so for finding your way they're equal. That's value equality. "Is this my map, the one I've written on?" is the other question, the one == asks of a class.

            **Value equality at work:**

            ```
            var wanted = new Key("Iron key", 3);
            var found = new Key("Iron key", 3);
            var spare = new Key("Iron key", 4);

            Console.WriteLine(found == wanted);
            Console.WriteLine(spare == wanted);
            Console.WriteLine(spare != wanted);

            record Key(string Name, int Teeth);
            ```

            ```text
            True
            False
            True
            ```

            - found and wanted are two objects, made by two news, but every value matches, so == says True.
            - spare has 4 teeth, not 3. One difference is enough: False.
            - != is the opposite of ==, so it's True when anything differs.

            Make Key a class instead, and the first line prints False: two news, two objects, and a class's == only asks whether they're the same one.

            **How each value compares.** A record compares its values one by one, and each compares in its own type's way:

            - Numbers, bool, char and enums: by value.
            - Strings: by their text, capitals and all, so `Iron key` isn't `iron key`.
            - Records inside a record: by their data too, so a record of records compares all the way down.
            - Arrays, and objects of your own classes: by whether they're the same object, not by what's in them.

            **Finding by value.** Anything that looks for an equal value uses this too. `Array.IndexOf` (lesson 1.8.8) gives the index of the first element equal to the one you hand it, so it finds a record in an array by its data:

            ```
            Key[] ring = [new Key("Brass key", 2), new Key("Iron key", 3)];
            Console.WriteLine(Array.IndexOf(ring, new Key("Iron key", 3)));
            ```

            That prints 1, even though the key handed to IndexOf is a new object that was never in the array.

            **The rules:**

            1. == on two records is True when every value in them matches; != is True when any differs.
            2. Each value compares in its own type's way: numbers, strings and records by value, arrays and class objects by whether they're the same object.
            3. Array.IndexOf finds records by their data.
            4. Keep a record's data fixed. If its properties have set, two records that are equal now may not be in a moment.

            **Common mistakes:**

            - An array inside a record. Two records whose arrays hold the same words aren't equal, unless both hold the very same array. There's no error and no warning: == just says False. Keep a record's data in values that compare by value, such as strings, numbers and other records, or compare the arrays element by element yourself.
            - Expecting == on a class to compare data. It asks about the object (lesson 2.5.1). If the thing is plain data, make it a record.
            - Forgetting that capitals count. `new Key("Iron key", 3)` and `new Key("iron key", 3)` hold different strings, so they're different keys.
            """,
        UnderTheHood = """
            The == a record comes with uses an Equals method that C# writes for it. It decides in this order:

            1. If both sides are the very same object, they're equal. There's nothing to compare.
            2. If one side is null, they're equal only if the other is null too.
            3. Both must be records of exactly the same type.
            4. Then each field is compared, in the order they're declared, using .NET's standard way of comparing that field's type. For an auto-property, the field is its backing field (lesson 2.3.3). The first difference makes the answer false.

            A computed property has no field, so it isn't compared. It couldn't differ anyway, when every field it's worked out from matches.

            C# also writes GetHashCode from the same fields, so two equal records always give the same hash code. Unit 2.15 explains what hash codes are for.

            **The declared type chooses ==.** The compiler picks which == to use from the declared types it can see (lesson 2.9.3), before the program runs. Hold two equal records in variables of an interface type, and the compiler only knows they're references to objects, so it uses the == every reference has, which asks whether they're the same object: False. Compare them as records, through record variables, when it's the data you care about.

            **The cost.** Comparing two references is one quick check. Comparing two records visits every field until one differs. For data that's what you want, and it's quick for a handful of values. It's one more reason to keep records small and plain.
            """,
        Examples =
        [
            new WorkedExample(
                "The right key",
                """
                var wanted = new Key("Iron key", 3);
                Key[] ring = [new Key("Brass key", 2), new Key("Iron key", 3), new Key("Iron key", 4)];

                foreach (Key key in ring)
                {
                    string verdict = key == wanted ? "fits" : "doesn't fit";
                    Console.WriteLine($"{key.Name} with {key.Teeth} teeth {verdict}.");
                }

                record Key(string Name, int Teeth);
                """,
                """
                This prints:

                ```text
                Brass key with 2 teeth doesn't fit.
                Iron key with 3 teeth fits.
                Iron key with 4 teeth doesn't fit.
                ```

                The door wants an iron key with 3 teeth. Each key on the ring is compared with that whole record. The brass key differs in both values, the last key only in its teeth, and only the middle one matches in every value.

                Comparing names alone, with `key.Name == wanted.Name`, would say the last key fits too. Comparing the records compares everything, so nothing gets missed when a record gains a new value later.

                **Try this:** add a third value to the record, `string Metal`, give every key one, and make the door want an iron key of `black iron`.
                """),
            new WorkedExample(
                "Found by value, or not at all",
                """
                Rune[] runes = [new Rune("Ember", 3), new Rune("Frost", 2)];
                Stone[] stones = [new Stone("Ember", 3), new Stone("Frost", 2)];

                Console.WriteLine(Array.IndexOf(runes, new Rune("Frost", 2)));
                Console.WriteLine(Array.IndexOf(stones, new Stone("Frost", 2)));

                record Rune(string Element, int Power);

                class Stone(string element, int power)
                {
                    public string Element { get; } = element;
                    public int Power { get; } = power;
                }
                """,
                """
                This prints:

                ```text
                1
                -1
                ```

                Rune and Stone hold the same data, but Rune is a record and Stone is a class. Array.IndexOf looks for an element equal to the one it's handed. For the runes, equal means the same data, so the frost rune is found at index 1. For the stones, equal means the same object, and the stone handed to IndexOf is a brand-new one that was never in the array, so it isn't found: -1.

                **Try this:** keep a stone in a variable, put that variable in the array, and search for the variable. Now IndexOf finds it, because it's the same object.
                """),
            new WorkedExample(
                "What's inside counts",
                """
                var a = new Loadout("Ayla", new Item("Iron sword", 40));
                var b = new Loadout("Ayla", new Item("Iron sword", 40));
                Console.WriteLine(a == b);

                string[] gear = ["rope", "torch"];
                var c = new Pack("Ayla", gear);
                var d = new Pack("Ayla", gear);
                var e = new Pack("Ayla", ["rope", "torch"]);
                Console.WriteLine(c == d);
                Console.WriteLine(c == e);

                record Item(string Name, int Price);
                record Loadout(string Hero, Item Weapon);
                record Pack(string Owner, string[] Items);
                """,
                """
                This prints:

                ```text
                True
                True
                False
                ```

                A Loadout holds an Item, which is a record too, so comparing two loadouts compares their items by data: the first line is True, though there are two separate swords.

                A Pack holds an array, and arrays compare as objects. c and d hold the very same array, gear, so they're equal. e holds a new array with the same two words, so c == e is False, even though printing them would show the same items.

                **Try this:** change Pack to hold its gear as one string, `string Items`, written `"rope, torch"`. Now all three packs are equal.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Coin("Silver", 1);
                var b = new Coin("Silver", 1);
                var c = a;
                Console.WriteLine(a == b);
                Console.WriteLine(a == c);

                record Coin(string Metal, int Value);
                """,
                "What does this print?",
                ["True / True", "False / True", "True / False", "False / False"],
                0,
                "a and b are two objects with the same data, so they're equal. c refers to the very same object as a, which is equal to itself."),
            new PredictQuestion(
                """
                var a = new Key("Iron key", 3);
                var b = new Key("iron key", 3);
                Console.WriteLine(a == b);

                record Key(string Name, int Teeth);
                """,
                "What does this print?",
                ["False", "True", "Error CS0019", "Iron key"],
                0,
                "Strings compare by their text, capitals and all. Iron key and iron key are different strings, so the keys differ."),
            new PredictQuestion(
                """
                Rune[] runes = [new Rune("Ember", 3), new Rune("Frost", 2), new Rune("Stone", 5)];
                Console.WriteLine(Array.IndexOf(runes, new Rune("Stone", 5)));

                record Rune(string Element, int Power);
                """,
                "What does this print?",
                ["2", "-1", "3", "0"],
                0,
                "IndexOf looks for the first element equal to the one it's given. Records are equal when their data matches, so the stone rune is found at index 2."),
            new PredictQuestion(
                """
                var a = new Recipe("Tonic", ["moss", "water"]);
                var b = new Recipe("Tonic", ["moss", "water"]);
                Console.WriteLine(a == b);

                record Recipe(string Name, string[] Herbs);
                """,
                "What does this print?",
                ["False", "True", "Error CS0019: arrays can't be compared", "Tonic"],
                0,
                "Each record holds its own array, and arrays compare by whether they're the same object, not by what's in them. So the records differ, with no warning."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Runes that can be found",
                Prompt = """
                    This prints `Frost 2 is at index -1`, because Rune is a class, so IndexOf can only find the very same object. Replace the class with the positional record `record Rune(string Element, int Power);`, so it prints:

                    ```text
                    Frost 2 is at index 1
                    ```
                    """,
                StarterCode = """
                    Rune[] runes = [new Rune("Ember", 3), new Rune("Frost", 2)];
                    int index = Array.IndexOf(runes, new Rune("Frost", 2));
                    Console.WriteLine($"Frost 2 is at index {index}");

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;
                    }
                    """,
                ExpectedOutput = "Frost 2 is at index 1",
                MustContain = ["record Rune(string Element, int Power);"],
                Hint = "The whole class becomes one line. The top of the program doesn't change.",
                Solution = """
                    Rune[] runes = [new Rune("Ember", 3), new Rune("Frost", 2)];
                    int index = Array.IndexOf(runes, new Rune("Frost", 2));
                    Console.WriteLine($"Frost 2 is at index {index}");

                    record Rune(string Element, int Power);
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Matching runes",
                Prompt = """
                    Write a positional record `Rune` with a string `Element` and an int `Power`. The altar needs an Ember rune of power 3. Make that, then two runes the player carved: Ember 3 and Frost 3. Print whether each carved rune equals the one the altar needs:

                    ```text
                    Ember 3 matches: True
                    Frost 3 matches: False
                    ```
                    """,
                ExpectedOutput = "Ember 3 matches: True\nFrost 3 matches: False",
                MustContain = ["record Rune(", "=="],
                MustNotContain = ["True", "False"],
                Hint = "Put the comparison inside the braces of an interpolated string: {ember == needed}.",
                Solution = """
                    var needed = new Rune("Ember", 3);
                    var ember = new Rune("Ember", 3);
                    var frost = new Rune("Frost", 3);

                    Console.WriteLine($"Ember 3 matches: {ember == needed}");
                    Console.WriteLine($"Frost 3 matches: {frost == needed}");

                    record Rune(string Element, int Power);
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Is it on the shelf?",
                Prompt = """
                    Write a positional record `Potion` with a string `Name` and an int `Heal`. The shelf holds three potions, in this order: `Minor tonic` (15), `Troll draught` (60) and `Bramble salve` (40). Use Array.IndexOf to look for a Troll draught that heals 60, then for one that heals 50, and print where each was found, or that it isn't stocked:

                    ```text
                    Troll draught, 60: slot 1
                    Troll draught, 50: not stocked
                    ```
                    """,
                ExpectedOutput = "Troll draught, 60: slot 1\nTroll draught, 50: not stocked",
                MustContain = ["record Potion(", "Array.IndexOf("],
                MustNotContain = ["slot 1"],
                Hint = "IndexOf gives -1 when nothing equal is found. Check for that with an if, or the conditional operator, before printing the slot.",
                Solution = """
                    Potion[] shelf = [new Potion("Minor tonic", 15), new Potion("Troll draught", 60), new Potion("Bramble salve", 40)];

                    int strong = Array.IndexOf(shelf, new Potion("Troll draught", 60));
                    int weak = Array.IndexOf(shelf, new Potion("Troll draught", 50));

                    Console.WriteLine(strong == -1 ? "Troll draught, 60: not stocked" : $"Troll draught, 60: slot {strong}");
                    Console.WriteLine(weak == -1 ? "Troll draught, 50: not stocked" : $"Troll draught, 50: slot {weak}");

                    record Potion(string Name, int Heal);
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Has the bounty changed?",
                Prompt = """
                    Write a positional record `Bounty` with a string `Target` and an int `Gold`. Yesterday's notice and today's first notice both offer 12 gold for a `Grey wolf`. Then the village raises today's to 20, with with. Use != to print whether the bounty changed overnight, and whether it changed today:

                    ```text
                    Changed overnight: False
                    Changed today: True
                    ```
                    """,
                ExpectedOutput = "Changed overnight: False\nChanged today: True",
                MustContain = ["record Bounty(", "!=", " with {"],
                MustNotContain = ["True", "False"],
                Hint = "Keep three bounties: yesterday's, this morning's, and the raised one made from this morning's. Compare the first two, then the last two.",
                Solution = """
                    var yesterday = new Bounty("Grey wolf", 12);
                    var morning = new Bounty("Grey wolf", 12);
                    var raised = morning with { Gold = 20 };

                    Console.WriteLine($"Changed overnight: {morning != yesterday}");
                    Console.WriteLine($"Changed today: {raised != morning}");

                    record Bounty(string Target, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: pelts for the tanner",
                Prompt = """
                    Without looking back, write a positional record `Item` with a string `Name` and an int `Price`. The tanner wants 3 wolf pelts worth 4 gold each. The hero's bag holds a wolf pelt (4), a boar tusk (9), another wolf pelt (4) and a torn wolf pelt worth only 3. Count the items in the bag that equal the pelt the tanner wants, and print:

                    ```text
                    Wolf pelts for the tanner: 2 of 3
                    ```
                    """,
                ExpectedOutput = "Wolf pelts for the tanner: 2 of 3",
                MustContain = ["record Item(", "=="],
                MustNotContain = ["2 of 3"],
                Hint = "Make the pelt the tanner wants as a record of its own, then count with a foreach and an if that compares each item with it.",
                Solution = """
                    var wanted = new Item("Wolf pelt", 4);
                    Item[] bag = [new Item("Wolf pelt", 4), new Item("Boar tusk", 9), new Item("Wolf pelt", 4), new Item("Wolf pelt", 3)];

                    int count = 0;
                    foreach (Item item in bag)
                    {
                        if (item == wanted)
                        {
                            count++;
                        }
                    }

                    Console.WriteLine($"Wolf pelts for the tanner: {count} of 3");

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Comparing recipes properly",
                Prompt = """
                    This prints `The brew matches the recipe: False`, because each Recipe holds its own array, and arrays compare as objects. Add a method `Matches(Recipe other)` to the record that hands back true when the names are equal and the two arrays have the same length and the same herb at every index. Then use it in place of ==, so the program prints:

                    ```text
                    The brew matches the recipe: True
                    Moss alone matches: False
                    ```
                    """,
                StarterCode = """
                    var recipe = new Recipe("Tonic", ["moss", "water"]);
                    var brew = new Recipe("Tonic", ["moss", "water"]);
                    var mossOnly = new Recipe("Tonic", ["moss"]);

                    Console.WriteLine($"The brew matches the recipe: {brew == recipe}");
                    Console.WriteLine($"Moss alone matches: {mossOnly == recipe}");

                    record Recipe(string Name, string[] Herbs);
                    """,
                ExpectedOutput = "The brew matches the recipe: True\nMoss alone matches: False",
                MustContain = ["bool Matches(Recipe other)", ".Matches(recipe)"],
                MustNotContain = ["== recipe"],
                Hint = "Start with a guard clause: if the names differ or the lengths differ, return false. Then a for loop returns false at the first index where the herbs differ, and after the loop, return true.",
                Solution = """
                    var recipe = new Recipe("Tonic", ["moss", "water"]);
                    var brew = new Recipe("Tonic", ["moss", "water"]);
                    var mossOnly = new Recipe("Tonic", ["moss"]);

                    Console.WriteLine($"The brew matches the recipe: {brew.Matches(recipe)}");
                    Console.WriteLine($"Moss alone matches: {mossOnly.Matches(recipe)}");

                    record Recipe(string Name, string[] Herbs)
                    {
                        public bool Matches(Recipe other)
                        {
                            if (Name != other.Name || Herbs.Length != other.Herbs.Length)
                            {
                                return false;
                            }

                            for (int i = 0; i < Herbs.Length; i++)
                            {
                                if (Herbs[i] != other.Herbs[i])
                                {
                                    return false;
                                }
                            }

                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Do we have a deal?",
                Prompt = """
                    Write a positional record `Item` with a string `Name` and an int `Price`, and a positional record `Offer` with an Item `Item` and an int `Count`. The quartermaster's order is 50 arrows at 1 gold each. Three traders offer: 40 arrows at 1 gold, 50 arrows at 2 gold, and 50 arrows at 1 gold. Keep the offers in an array, and print each offer followed by `deal` if it equals the order, or `no deal` if not:

                    ```text
                    Offer { Item = Item { Name = Arrow, Price = 1 }, Count = 40 }: no deal
                    Offer { Item = Item { Name = Arrow, Price = 2 }, Count = 50 }: no deal
                    Offer { Item = Item { Name = Arrow, Price = 1 }, Count = 50 }: deal
                    ```

                    Notice how the inner record prints itself inside the outer one.
                    """,
                ExpectedOutput = "Offer { Item = Item { Name = Arrow, Price = 1 }, Count = 40 }: no deal\nOffer { Item = Item { Name = Arrow, Price = 2 }, Count = 50 }: no deal\nOffer { Item = Item { Name = Arrow, Price = 1 }, Count = 50 }: deal",
                MustContain = ["record Item(", "record Offer(", "=="],
                MustNotContain = ["Name = Arrow"],
                Hint = "new Offer(new Item(\"Arrow\", 1), 50) makes a record holding a record. Comparing two offers compares their items by data too.",
                Solution = """
                    var order = new Offer(new Item("Arrow", 1), 50);
                    Offer[] offers =
                    [
                        new Offer(new Item("Arrow", 1), 40),
                        new Offer(new Item("Arrow", 2), 50),
                        new Offer(new Item("Arrow", 1), 50)
                    ];

                    foreach (Offer offer in offers)
                    {
                        string verdict = offer == order ? "deal" : "no deal";
                        Console.WriteLine($"{offer}: {verdict}");
                    }

                    record Item(string Name, int Price);
                    record Offer(Item Item, int Count);
                    """,
            },
            new Exercise
            {
                Id = "2.12.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The relic hunt",
                Prompt = """
                    The museum in Emberfall pays for three relics, listed in its catalogue: the `Ember crown`, 300 years old; the `Bell clapper`, 120; and the `Ash idol`, 80. Write a positional record `Relic` with a string `Name` and an int `Age`, and keep the catalogue in an array.

                    Then keep asking `Relic? (name,age or done)` until the player types `done` or there's nothing more to read. Split each answer at the comma into a Relic, and:

                    - if it's already been handed in, print `Already handed in.`;
                    - if it isn't in the catalogue, print `Not in the catalogue.`;
                    - otherwise print `Catalogue entry `, its number counting from 1, a colon and its name, and add it to an array of relics handed in, which starts empty. `handedIn = [.. handedIn, relic];` makes a new array one longer.

                    At the end, print how many were handed in. If the player types `Bell clapper,120`, `Ember crown,250`, `Bell clapper,120`, `Ash idol,80` and `done`, it prints:

                    ```text
                    Relic? (name,age or done)
                    Catalogue entry 2: Bell clapper.
                    Relic? (name,age or done)
                    Not in the catalogue.
                    Relic? (name,age or done)
                    Already handed in.
                    Relic? (name,age or done)
                    Catalogue entry 3: Ash idol.
                    Relic? (name,age or done)
                    Handed in: 2 of 3
                    ```
                    """,
                ExpectedOutput = "Relic? (name,age or done)\nCatalogue entry 2: Bell clapper.\nRelic? (name,age or done)\nNot in the catalogue.\nRelic? (name,age or done)\nAlready handed in.\nRelic? (name,age or done)\nCatalogue entry 3: Ash idol.\nRelic? (name,age or done)\nHanded in: 2 of 3",
                Input = ["Bell clapper,120", "Ember crown,250", "Bell clapper,120", "Ash idol,80", "done"],
                MustContain = ["record Relic(", "Array.IndexOf(", "Console.ReadLine()"],
                MustNotContain = ["entry 2", "entry 3"],
                Hint = "Array.IndexOf(handedIn, relic) >= 0 means it's been handed in already. Array.IndexOf(catalogue, relic) gives its place in the catalogue, or -1. The entry's number is that index + 1.",
                Solution = """
                    Relic[] catalogue = [new Relic("Ember crown", 300), new Relic("Bell clapper", 120), new Relic("Ash idol", 80)];
                    Relic[] handedIn = [];

                    while (true)
                    {
                        Console.WriteLine("Relic? (name,age or done)");
                        string answer = (Console.ReadLine() ?? "done").Trim();
                        if (answer == "done")
                        {
                            break;
                        }

                        string[] parts = answer.Split(',');
                        var relic = new Relic(parts[0].Trim(), int.Parse(parts[1]));

                        int entry = Array.IndexOf(catalogue, relic);
                        if (Array.IndexOf(handedIn, relic) >= 0)
                        {
                            Console.WriteLine("Already handed in.");
                        }
                        else if (entry == -1)
                        {
                            Console.WriteLine("Not in the catalogue.");
                        }
                        else
                        {
                            Console.WriteLine($"Catalogue entry {entry + 1}: {relic.Name}.");
                            handedIn = [.. handedIn, relic];
                        }
                    }

                    Console.WriteLine($"Handed in: {handedIn.Length} of {catalogue.Length}");

                    record Relic(string Name, int Age);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.4.d1",
                Prompt = """
                    The cellar door wants an iron key with 3 teeth, so this should print `The 3-toothed key turns.`. It prints `The 4-toothed key turns.` instead. Fix the comparison so it checks the whole key, not just part of it.
                    """,
                BrokenCode = """
                    var wanted = new Key("Iron key", 3);
                    Key[] ring = [new Key("Iron key", 4), new Key("Iron key", 3)];

                    foreach (Key key in ring)
                    {
                        if (key.Name == wanted.Name)
                        {
                            Console.WriteLine($"The {key.Teeth}-toothed key turns.");
                            break;
                        }
                    }

                    record Key(string Name, int Teeth);
                    """,
                ExpectedOutput = "The 3-toothed key turns.",
                Hint = "Key is a record, so == can compare two keys' data in one go.",
                Solution = """
                    var wanted = new Key("Iron key", 3);
                    Key[] ring = [new Key("Iron key", 4), new Key("Iron key", 3)];

                    foreach (Key key in ring)
                    {
                        if (key == wanted)
                        {
                            Console.WriteLine($"The {key.Teeth}-toothed key turns.");
                            break;
                        }
                    }

                    record Key(string Name, int Teeth);
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.4.d2",
                Prompt = """
                    Two tonics brewed from the same herbs should count as the same brew, so this should print `Same brew: True`. It prints `Same brew: False`, because each Brew holds its own array. Change Herbs to a single string, and give both brews the herbs as `"moss and water"`, so the records compare by text.
                    """,
                BrokenCode = """
                    var first = new Brew("Tonic", ["moss", "water"]);
                    var second = new Brew("Tonic", ["moss", "water"]);
                    Console.WriteLine($"Same brew: {first == second}");

                    record Brew(string Name, string[] Herbs);
                    """,
                ExpectedOutput = "Same brew: True",
                Hint = "Strings compare by their text, and arrays by whether they're the same object.",
                Solution = """
                    var first = new Brew("Tonic", "moss and water");
                    var second = new Brew("Tonic", "moss and water");
                    Console.WriteLine($"Same brew: {first == second}");

                    record Brew(string Name, string Herbs);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is value equality?",
                null,
                ["Two objects counting as equal when their data matches, even though they're different objects", "Two variables referring to the very same object", "Two numbers being the same size in memory", "An object being equal to its own copy only if nothing changed"],
                0,
                "Value equality compares what objects hold, not which objects they are. Records have it."),
            new QuizQuestion(
                "A record holds a string[]. Two records are made with new arrays holding the same words. What does == say?",
                null,
                ["False: arrays compare by whether they're the same object", "True: the words match", "It won't compile: records can't hold arrays", "True, but only if the arrays have the same length"],
                0,
                "A record compares each value in its own type's way, and arrays compare as objects. Only records holding the very same array are equal."),
            new QuizQuestion(
                "How does Array.IndexOf find a record in an array?",
                null,
                ["By its data: it finds the first element equal to the record it's handed", "Only if it's handed the very same object", "By the record's name", "It can't: IndexOf only works on numbers"],
                0,
                "IndexOf looks for an equal element, and records are equal when their data matches, so a newly made record with the same values is found."),
            new QuizQuestion(
                "A Loadout record holds an Item record. When are two loadouts equal?",
                null,
                ["When every value matches, including the items' data", "Only when they hold the very same Item object", "Never: records inside records can't be compared", "When their hero names match"],
                0,
                "Records inside a record are compared by their data too, so a record of records compares all the way down."),
            new QuizQuestion(
                "Two keys are made as new Key(\"Iron key\", 3) and new Key(\"iron key\", 3). Are they equal?",
                null,
                ["No: strings compare by their text, capitals and all", "Yes: capitals don't matter to records", "Yes: only the numbers are compared", "It depends on the culture"],
                0,
                "Iron key and iron key are different strings, so the records differ in one value, and one difference is enough."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.4.c1", "What is value equality?", "Two objects counting as equal when their data matches, even though they're different objects. Records have it; classes compare objects."),
            new RecapCard("2.12.4.c2", "How do the values inside a record compare?", "Each in its own type's way: numbers, strings and records by value; arrays and class objects by whether they're the same object."),
            new RecapCard("2.12.4.c3", "What does Array.IndexOf use to find a record?", "Equality: it finds the first element whose data matches the record it's handed, or gives -1."),
        ],
    };

    private static LessonContent DeconstructingObjects() => new()
    {
        LessonId = "2.12.5",
        Concept = """
            Lesson 1.16.6 unpacked a tuple into variables in one statement: `var (name, level) = hero;`. Objects can be unpacked the same way, and positional records come ready for it:

            ```
            var sword = new Item("Iron sword", 40);
            var (name, price) = sword;
            Console.WriteLine($"{name} costs {price} gold.");

            record Item(string Name, int Price);
            ```

            ```text
            Iron sword costs 40 gold.
            ```

            That works because of a method. **Deconstruct** is a method that lets an object be split into variables. When C# meets `var (name, price) = sword;`, it calls sword's Deconstruct, which hands back each value through an out parameter (lesson 1.13.4), and puts the values in the new variables. A positional record gets a Deconstruct written for it, with an out parameter for each property in its brackets, in the same order.

            Think of a lunch box with a compartment for each thing. Tip it out, and everything lands on the table in the order of the compartments, ready to pick up one at a time.

            **Matched by position.** The first variable gets the first value, the second gets the second, as with tuples. The variables' names are yours to choose; only the order counts. `var (price, name) = sword;` puts the name in price.

            **Everything from tuples works:**

            - Skip a value with the discard, `_`: `var (_, price) = sword;`.
            - Give the types: `(string name, int price) = sword;`.
            - Fill variables you already have, with no var: `(name, price) = sword;`.
            - Unpack in a foreach: `foreach (var (name, price) in stock)`.

            **Your own Deconstruct.** A class, or a record with its properties in braces, has no Deconstruct unless you write one. It's an ordinary method with a special name:

            ```
            class Hero
            {
                public string Name { get; init; } = "";
                public int Level { get; init; }

                public void Deconstruct(out string name, out int level)
                {
                    name = Name;
                    level = Level;
                }
            }
            ```

            Now `var (name, level) = ayla;` works on a Hero.

            - The name must be exactly Deconstruct: that's the name C# looks for.
            - It returns void, and every parameter is out. As for any out parameter, each one must be given a value before the method ends.
            - A type can have more than one, with different numbers of out parameters. The number of variables you unpack into picks which one runs.

            **The rules:**

            1. A positional record comes with a Deconstruct for the properties in its brackets, in order.
            2. `var (a, b) = thing;` calls thing's Deconstruct and puts each value in a new variable, by position.
            3. Use `_` for any value you don't need.
            4. Any class or record can have its own: `public void Deconstruct(out string a, out int b)`.
            5. The number of variables must match the number of out parameters of one of its Deconstructs.

            **Common mistakes:**

            - Unpacking a type that has no Deconstruct: **CS1061**, 'Hero' does not contain a definition for 'Deconstruct', together with **CS8129**, No suitable 'Deconstruct' instance or extension method was found for type 'Hero', with 2 out parameters and a void return type.
            - The wrong number of variables. Too many gives CS8129 with **CS1501**, No overload for method 'Deconstruct' takes 3 arguments; too few gives CS8129 with **CS7036**. Count the values, and use `_` for the ones you skip.
            - Expecting a positional record's other properties to be unpacked. Only the ones in its brackets are; properties written in its body aren't.
            """,
        UnderTheHood = """
            `var (name, price) = sword;` is shorthand. The compiler turns it into a call, much as if you'd written:

            ```
            sword.Deconstruct(out string name, out int price);
            ```

            That's all unpacking an object is: a call to a method with the right name and the right number of out parameters. The compiler looks for it by name, the same way on any type, which is why writing one on your own class is enough. Tuples are the one exception: the compiler unpacks them directly, value by value, with no method at all.

            For `record Item(string Name, int Price);`, the Deconstruct C# writes is just this:

            ```
            public void Deconstruct(out string Name, out int Price)
            {
                Name = this.Name;
                Price = this.Price;
            }
            ```

            It's an ordinary method call, so unpacking costs no more than reading each property yourself.

            You'll meet Deconstruct again. Unit 2.16 shows how to add methods, Deconstruct among them, to a type from outside it, and unit 2.17's positional patterns use Deconstruct to check an object's parts.
            """,
        Examples =
        [
            new WorkedExample(
                "Unpacking a record",
                """
                var sword = new Item("Iron sword", 40);
                var (name, price) = sword;

                Console.WriteLine($"{name} costs {price} gold.");
                Console.WriteLine($"Two of them cost {price * 2} gold.");

                record Item(string Name, int Price);
                """,
                """
                This prints:

                ```text
                Iron sword costs 40 gold.
                Two of them cost 80 gold.
                ```

                The second line calls the Deconstruct the record came with. It hands back the Name and the Price, in the order they're written in the brackets, and they land in two new variables, name and price. From then on, they're ordinary variables.

                **Try this:** swap the variables to `var (price, name) = sword;`. It won't compile, because the price is now a string and `price * 2` makes no sense. Deconstruction goes by position, not by name.
                """),
            new WorkedExample(
                "Unpacking in a foreach",
                """
                Foe[] foes = [new Foe("Grey wolf", 40, 6), new Foe("Cave bear", 90, 14), new Foe("Marsh troll", 120, 11)];

                foreach (var (name, health, _) in foes)
                {
                    Console.WriteLine($"{name,-12}{health,4} health");
                }

                record Foe(string Name, int Health, int Damage);
                """,
                """
                This prints:

                ```text
                Grey wolf     40 health
                Cave bear     90 health
                Marsh troll  120 health
                ```

                Each time round, the loop takes the next foe and unpacks it into name and health. This table doesn't need the damage, so the third value goes to the discard, `_`.

                The alignment from lesson 1.9.11 lines the columns up: `{name,-12}` pads the name to 12 characters on the right, and `{health,4}` pads the health to 4 on the left.

                **Try this:** add a damage column, by giving the third value a name and printing it.
                """),
            new WorkedExample(
                "A Deconstruct of your own",
                """
                var ayla = new Hero { Name = "Ayla", Level = 12, Gold = 85 };

                var (name, level) = ayla;
                Console.WriteLine($"{name} is level {level}.");

                var (_, _, gold) = ayla;
                Console.WriteLine($"She carries {gold} gold.");

                class Hero
                {
                    public string Name { get; init; } = "";
                    public int Level { get; init; }
                    public int Gold { get; init; }

                    public void Deconstruct(out string name, out int level)
                    {
                        name = Name;
                        level = Level;
                    }

                    public void Deconstruct(out string name, out int level, out int gold)
                    {
                        name = Name;
                        level = Level;
                        gold = Gold;
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla is level 12.
                She carries 85 gold.
                ```

                Hero is a class, so it gets no Deconstruct for free: it has two of its own, overloads with two and three out parameters. Unpacking into two variables picks the first; unpacking into three picks the second, even when two of the three are discards.

                **Try this:** delete the three-value Deconstruct and run it. The second unpacking now fails with CS1501 and CS8129, because nothing hands back three values.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var gem = new Gem("Ember opal", 75);
                var (value, name) = gem;
                Console.WriteLine(name);

                record Gem(string Name, int Value);
                """,
                "What does this print?",
                ["75", "Ember opal", "Error: the variables' names don't match the properties", "Gem"],
                0,
                "Deconstruction goes by position. The first value is the Name and lands in value; the second is the Value and lands in name. The names you choose make no difference."),
            new PredictQuestion(
                """
                var wolf = new Foe("Grey wolf", 40, 6);
                var (_, health, _) = wolf;
                Console.WriteLine(health);

                record Foe(string Name, int Health, int Damage);
                """,
                "What does this print?",
                ["40", "6", "Grey wolf", "Error: _ can only be used once"],
                0,
                "The record's Deconstruct hands back three values. The discards throw away the first and third, and the second, the health, goes into health. _ can be used as often as you like."),
            new PredictQuestion(
                """
                var chest = new Chest { Gold = 12, Gems = 2 };
                var (gold, gems) = chest;
                Console.WriteLine(gold + gems);

                class Chest
                {
                    public int Gold { get; init; }
                    public int Gems { get; init; }
                }
                """,
                "What happens?",
                ["Errors CS1061 and CS8129: Chest has no Deconstruct", "It prints 14", "It prints 122", "It prints 0"],
                0,
                "Chest is a class with no Deconstruct of its own, so there's nothing for the compiler to call. A positional record, or a Deconstruct written in Chest, would fix it."),
            new PredictQuestion(
                """
                var quest = new Quest("Z01-Q004", "Wolves at the mill") { Xp = 120 };
                var (id, title) = quest;
                Console.WriteLine($"{id}: {title}");

                record Quest(string Id, string Title)
                {
                    public int Xp { get; init; }
                }
                """,
                "What does this print?",
                ["Z01-Q004: Wolves at the mill", "Error CS8129: Quest has three properties", "Z01-Q004: 120", "Error CS8852: Xp is init"],
                0,
                "The record's Deconstruct only covers the properties in its brackets, Id and Title, so two variables are exactly right. Xp is set in the object initializer, which is allowed while the quest is being made."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Unpack the sword",
                Prompt = """
                    This program reads each property of the sword separately. Instead, unpack the sword into two variables in one statement, `var (name, price) = sword;`, and use them in the WriteLine. It still prints:

                    ```text
                    Iron sword costs 40 gold.
                    ```
                    """,
                StarterCode = """
                    var sword = new Item("Iron sword", 40);
                    Console.WriteLine($"{sword.Name} costs {sword.Price} gold.");

                    record Item(string Name, int Price);
                    """,
                ExpectedOutput = "Iron sword costs 40 gold.",
                MustContain = ["var (name, price) = sword;"],
                MustNotContain = ["sword.Name", "sword.Price"],
                Hint = "Write the unpacking line first, then print {name} and {price}.",
                Solution = """
                    var sword = new Item("Iron sword", 40);
                    var (name, price) = sword;
                    Console.WriteLine($"{name} costs {price} gold.");

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Unpack a potion",
                Prompt = """
                    Write a positional record `Potion` with a string `Name` and an int `Heal`. Make a `Minor tonic` that heals 15, unpack it into two variables, and print them:

                    ```text
                    Minor tonic heals 15.
                    ```
                    """,
                ExpectedOutput = "Minor tonic heals 15.",
                MustContain = ["record Potion(", "var ("],
                MustNotContain = [".Name", ".Heal"],
                Hint = "var (name, heal) = tonic; calls the Deconstruct the record came with.",
                Solution = """
                    var tonic = new Potion("Minor tonic", 15);
                    var (name, heal) = tonic;
                    Console.WriteLine($"{name} heals {heal}.");

                    record Potion(string Name, int Heal);
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The quest log, unpacked",
                Prompt = """
                    Write a positional record `Quest` with a string `Id`, a string `Title` and an int `Xp`. Keep two quests in an array: `Z01-Q004`, `Wolves at the mill`, 120 XP, and `Z01-Q005`, `The drowned bell`, 150 XP. Print each with a foreach that unpacks the quest as it takes it:

                    ```text
                    Z01-Q004: Wolves at the mill (120 XP)
                    Z01-Q005: The drowned bell (150 XP)
                    ```
                    """,
                ExpectedOutput = "Z01-Q004: Wolves at the mill (120 XP)\nZ01-Q005: The drowned bell (150 XP)",
                MustContain = ["record Quest(", "foreach (var ("],
                MustNotContain = [".Title", ".Xp"],
                Hint = "foreach (var (id, title, xp) in log) gives you three variables each time round.",
                Solution = """
                    Quest[] log = [new Quest("Z01-Q004", "Wolves at the mill", 120), new Quest("Z01-Q005", "The drowned bell", 150)];

                    foreach (var (id, title, xp) in log)
                    {
                        Console.WriteLine($"{id}: {title} ({xp} XP)");
                    }

                    record Quest(string Id, string Title, int Xp);
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Only the damage",
                Prompt = """
                    Write a positional record `Foe` with a string `Name`, an int `Health` and an int `Damage`. A pack of three attacks the hero at once: a grey wolf (40 health, 6 damage), a cave bear (90, 14) and a marsh troll (120, 11). Add up their damage with a foreach that unpacks each foe, keeping only the damage and throwing the rest away with discards:

                    ```text
                    Damage per round: 31
                    ```
                    """,
                ExpectedOutput = "Damage per round: 31",
                MustContain = ["record Foe(", "foreach (var (_, _, "],
                MustNotContain = [".Damage", "31"],
                Hint = "The damage is the third value, so the first two go to _: foreach (var (_, _, damage) in pack).",
                Solution = """
                    Foe[] pack = [new Foe("Grey wolf", 40, 6), new Foe("Cave bear", 90, 14), new Foe("Marsh troll", 120, 11)];

                    int total = 0;
                    foreach (var (_, _, damage) in pack)
                    {
                        total += damage;
                    }

                    Console.WriteLine($"Damage per round: {total}");

                    record Foe(string Name, int Health, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a chest of your own",
                Prompt = """
                    Without looking back, write a class `Chest` (a class, not a record) with two int init properties, `Gold` and `Gems`, and a Deconstruct that hands back the gold and then the gems. Make a chest with 12 gold and 2 gems, unpack it, and print:

                    ```text
                    The chest holds 12 gold and 2 gems.
                    ```
                    """,
                ExpectedOutput = "The chest holds 12 gold and 2 gems.",
                MustContain = ["class Chest", "public void Deconstruct(out int", "var ("],
                MustNotContain = ["record", "12 gold"],
                Hint = "Deconstruct returns void and has an out parameter for each value. Inside, give each out parameter its value from a property.",
                Solution = """
                    var chest = new Chest { Gold = 12, Gems = 2 };
                    var (gold, gems) = chest;
                    Console.WriteLine($"The chest holds {gold} gold and {gems} gems.");

                    class Chest
                    {
                        public int Gold { get; init; }
                        public int Gems { get; init; }

                        public void Deconstruct(out int gold, out int gems)
                        {
                            gold = Gold;
                            gems = Gems;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Three values, too",
                Prompt = """
                    This won't build: the program unpacks Ayla into three variables, but Hero's only Deconstruct hands back two values, so Sharpen reports **CS1501** and **CS8129**. Add a second Deconstruct to Hero that also hands back the gold, keeping the first one. Then it prints:

                    ```text
                    Ayla is level 12.
                    Ayla, level 12, carries 85 gold.
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero { Name = "Ayla", Level = 12, Gold = 85 };

                    var (name, level) = ayla;
                    Console.WriteLine($"{name} is level {level}.");

                    var (who, rank, gold) = ayla;
                    Console.WriteLine($"{who}, level {rank}, carries {gold} gold.");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; }
                        public int Gold { get; init; }

                        public void Deconstruct(out string name, out int level)
                        {
                            name = Name;
                            level = Level;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla is level 12.\nAyla, level 12, carries 85 gold.",
                MustContain = ["out int gold"],
                Hint = "Overloads have the same name and different parameters. Copy the first Deconstruct, and add a third out parameter for the gold.",
                Solution = """
                    var ayla = new Hero { Name = "Ayla", Level = 12, Gold = 85 };

                    var (name, level) = ayla;
                    Console.WriteLine($"{name} is level {level}.");

                    var (who, rank, gold) = ayla;
                    Console.WriteLine($"{who}, level {rank}, carries {gold} gold.");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public int Level { get; init; }
                        public int Gold { get; init; }

                        public void Deconstruct(out string name, out int level)
                        {
                            name = Name;
                            level = Level;
                        }

                        public void Deconstruct(out string name, out int level, out int gold)
                        {
                            name = Name;
                            level = Level;
                            gold = Gold;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The richest bounty",
                Prompt = """
                    Write a positional record `Bounty` with a string `Target` and an int `Gold`. The board holds three: `Grey wolf` for 12, `Bandit chief` for 40 and `Cave bear` for 25. Start with two variables, `string name = "nobody";` and `int gold = 0;`. Go through the board, and whenever a bounty beats the best so far, unpack it straight into those two variables with `(name, gold) = bounty;`. Then print:

                    ```text
                    Richest bounty: Bandit chief, 40 gold
                    ```
                    """,
                ExpectedOutput = "Richest bounty: Bandit chief, 40 gold",
                MustContain = ["record Bounty(", "(name, gold) = bounty;"],
                MustNotContain = ["Bandit chief,"],
                Hint = "Without var, deconstruction fills variables you already have. Compare bounty.Gold with gold before unpacking.",
                Solution = """
                    Bounty[] board = [new Bounty("Grey wolf", 12), new Bounty("Bandit chief", 40), new Bounty("Cave bear", 25)];

                    string name = "nobody";
                    int gold = 0;
                    foreach (Bounty bounty in board)
                    {
                        if (bounty.Gold > gold)
                        {
                            (name, gold) = bounty;
                        }
                    }

                    Console.WriteLine($"Richest bounty: {name}, {gold} gold");

                    record Bounty(string Target, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "2.12.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Reading the fight log",
                Prompt = """
                    A fight is kept as a log of hits. Write a positional record `Hit` with a string `Target` and an int `Damage`, and a class `Fighter`. Fighter has a constructor taking a name and a health, a read-only `Name`, a `Health` that only Fighter can change, a method `TakeHit(int damage)` that lowers the health but never below 0, and a Deconstruct that hands back the name and the health.

                    Ayla starts with 50 health and a grey wolf with 40. The log holds five hits: the wolf takes 12, Ayla 6, the wolf 14, Ayla 7, and the wolf 15. Go through the log, unpacking each hit in the foreach, and apply it to the fighter with that name, printing what happened. Then unpack each fighter to print the standings, and name whoever is still standing:

                    ```text
                    Grey wolf takes 12. 28 left.
                    Ayla takes 6. 44 left.
                    Grey wolf takes 14. 14 left.
                    Ayla takes 7. 37 left.
                    Grey wolf takes 15. 0 left.
                    Ayla: 37
                    Grey wolf: 0
                    Still standing: Ayla
                    ```
                    """,
                ExpectedOutput = "Grey wolf takes 12. 28 left.\nAyla takes 6. 44 left.\nGrey wolf takes 14. 14 left.\nAyla takes 7. 37 left.\nGrey wolf takes 15. 0 left.\nAyla: 37\nGrey wolf: 0\nStill standing: Ayla",
                MustContain = ["record Hit(", "class Fighter", "public void Deconstruct(out string", "foreach (var ("],
                MustNotContain = ["37", "28 left"],
                Hint = "For each hit, an inner foreach finds the fighter whose Name is the target. Math.Max(0, Health - damage) keeps the health from going below 0. A fighter with health above 0 is still standing.",
                Solution = """
                    Fighter[] fighters = [new Fighter("Ayla", 50), new Fighter("Grey wolf", 40)];
                    Hit[] log = [new Hit("Grey wolf", 12), new Hit("Ayla", 6), new Hit("Grey wolf", 14), new Hit("Ayla", 7), new Hit("Grey wolf", 15)];

                    foreach (var (target, damage) in log)
                    {
                        foreach (Fighter fighter in fighters)
                        {
                            if (fighter.Name == target)
                            {
                                fighter.TakeHit(damage);
                                Console.WriteLine($"{target} takes {damage}. {fighter.Health} left.");
                            }
                        }
                    }

                    foreach (var (name, health) in fighters)
                    {
                        Console.WriteLine($"{name}: {health}");
                    }

                    foreach (var (name, health) in fighters)
                    {
                        if (health > 0)
                        {
                            Console.WriteLine($"Still standing: {name}");
                        }
                    }

                    record Hit(string Target, int Damage);

                    class Fighter
                    {
                        public Fighter(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; }
                        public int Health { get; private set; }

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }

                        public void Deconstruct(out string name, out int health)
                        {
                            name = Name;
                            health = Health;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.5.d1",
                Prompt = """
                    This should print `12 gold and 2 gems`, but Sharpen reports **CS1061**: 'Chest' does not contain a definition for 'Deconstruct', and **CS8129**: No suitable 'Deconstruct' instance or extension method was found for type 'Chest', with 2 out parameters and a void return type. Give Chest what it needs, without changing the top of the program.
                    """,
                BrokenCode = """
                    var chest = new Chest { Gold = 12, Gems = 2 };
                    var (gold, gems) = chest;
                    Console.WriteLine($"{gold} gold and {gems} gems");

                    class Chest
                    {
                        public int Gold { get; init; }
                        public int Gems { get; init; }
                    }
                    """,
                ExpectedOutput = "12 gold and 2 gems",
                Hint = "Unpacking calls a method named Deconstruct, with an out parameter for each variable. Chest needs one that hands back the gold, then the gems.",
                Solution = """
                    var chest = new Chest { Gold = 12, Gems = 2 };
                    var (gold, gems) = chest;
                    Console.WriteLine($"{gold} gold and {gems} gems");

                    class Chest
                    {
                        public int Gold { get; init; }
                        public int Gems { get; init; }

                        public void Deconstruct(out int gold, out int gems)
                        {
                            gold = Gold;
                            gems = Gems;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.5.d2",
                Prompt = """
                    This should print `Ember opal is worth 75 gold.`, but it prints `75 is worth Ember opal gold.`. Fix the unpacking line.
                    """,
                BrokenCode = """
                    var gem = new Gem("Ember opal", 75);
                    var (value, name) = gem;
                    Console.WriteLine($"{name} is worth {value} gold.");

                    record Gem(string Name, int Value);
                    """,
                ExpectedOutput = "Ember opal is worth 75 gold.",
                Hint = "Deconstruction goes by position, not by name. What order are the properties in the record's brackets?",
                Solution = """
                    var gem = new Gem("Ember opal", 75);
                    var (name, value) = gem;
                    Console.WriteLine($"{name} is worth {value} gold.");

                    record Gem(string Name, int Value);
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.5.d3",
                Prompt = """
                    This should print `Iron sword: 40 gold`, but Sharpen reports **CS1501**, No overload for method 'Deconstruct' takes 3 arguments, and **CS8129**. Item has no weight, so unpack only what it has.
                    """,
                BrokenCode = """
                    var sword = new Item("Iron sword", 40);
                    var (name, price, weight) = sword;
                    Console.WriteLine($"{name}: {price} gold");

                    record Item(string Name, int Price);
                    """,
                ExpectedOutput = "Iron sword: 40 gold",
                Hint = "A positional record's Deconstruct has one out parameter for each property in its brackets. How many are there?",
                Solution = """
                    var sword = new Item("Iron sword", 40);
                    var (name, price) = sword;
                    Console.WriteLine($"{name}: {price} gold");

                    record Item(string Name, int Price);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is Deconstruct?",
                null,
                ["A method that lets an object be split into variables, handing back each value through an out parameter", "A method that destroys an object and frees its memory", "The opposite of a constructor, run when an object is no longer used", "A keyword that copies a record"],
                0,
                "Unpacking, as in var (name, price) = item;, calls the object's Deconstruct. It has nothing to do with freeing memory."),
            new QuizQuestion(
                "Which properties does a positional record's own Deconstruct hand back?",
                null,
                ["The ones in its brackets, in that order", "Every public property, including those in its body", "Only the first one", "None: you must always write Deconstruct yourself"],
                0,
                "C# writes a Deconstruct with an out parameter for each property in the brackets. Properties declared in the body aren't included."),
            new QuizQuestion(
                "How are the values matched to the variables in var (a, b) = item;?",
                null,
                ["By position: the first value goes in the first variable", "By name: a variable gets the property with the same name", "Alphabetically", "By type: strings first, then numbers"],
                0,
                "Deconstruction always goes by position. The variables' names are yours to choose."),
            new QuizQuestion(
                "How do you unpack only the third of three values?",
                null,
                ["var (_, _, third) = thing;", "var (third) = thing;", "var third = thing.Deconstruct(3);", "var (null, null, third) = thing;"],
                0,
                "The discard, _, throws a value away, and it can be used as many times as you need."),
            new QuizQuestion(
                "What must your own Deconstruct look like?",
                null,
                ["Named Deconstruct, returning void, with an out parameter for each value", "Named after the class, returning a tuple", "Named Deconstruct, returning the values as an array", "Static, with ref parameters"],
                0,
                "C# looks for a method named exactly Deconstruct that returns void and has only out parameters, as many as the variables being unpacked into."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.5.c1", "What is Deconstruct?", "A method that lets an object be split into variables, as in var (name, price) = item;. It hands back each value through an out parameter."),
            new RecapCard("2.12.5.c2", "Which types can be unpacked?", "Tuples, positional records, which come with a Deconstruct, and any type you write a Deconstruct for."),
            new RecapCard("2.12.5.c3", "How do you write a Deconstruct for two values?", "public void Deconstruct(out string name, out int level) { name = Name; level = Level; }"),
            new RecapCard("2.12.5.c4", "What decides which value goes in which variable?", "Position: the first value goes in the first variable, whatever the names."),
        ],
    };

    private static LessonContent RecordStructs() => new()
    {
        LessonId = "2.12.6",
        Concept = """
            Unit 2.11's structs are values: assigning one copies everything in it, so each variable has its own. But a plain struct leaves you two chores. == doesn't work on it until you write one yourself, and printing it shows only its name until you write a ToString. A **record struct** is a record that's a value type, so its variables hold the data itself. It's a struct that comes with a record's ToString, == and copying, written for you.

            Think of coins from the mint. Hand one over and it's theirs: you aren't sharing it. Two coins with the same stamp are worth exactly the same, and the stamp tells anyone what each one is.

            **A record struct:**

            ```
            var camp = new MapPos(4, 2);
            var shrine = new MapPos(4, 2);

            Console.WriteLine(camp);
            Console.WriteLine(camp == shrine);

            readonly record struct MapPos(int X, int Y);
            ```

            ```text
            MapPos { X = 4, Y = 2 }
            True
            ```

            **Piece by piece:**

            - `record struct MapPos(int X, int Y)` declares a record struct. With brackets, it's positional, like the records of lesson 2.12.2: X and Y become properties, with a constructor and a Deconstruct.
            - `readonly` in front makes it a readonly struct, as in lesson 2.11.5. Its properties are `{ get; init; }`: set as it's made, then never again.
            - Printing it shows its data, in the same format as any record.
            - == compares the values, so two positions on the same square are equal.

            **Three spellings:**

            - `record`, or `record class`: a record that's a reference type, as in this unit so far. `record class` means exactly the same as `record`; it only says so out loud.
            - `record struct`: a record that's a value type.
            - `readonly record struct`: a record that's a value type and can never change.

            **Leave out readonly, and it can change.** In a positional record struct without readonly, each property is `{ get; set; }`, not `{ get; init; }`. Then `camp.X = 5;` compiles, and so does every copying surprise of unit 2.11: change a copy, and the original stays as it was. That's why `readonly record struct` is the usual choice, with with (lesson 2.12.3) to make changed copies.

            **A value, through and through.** Like any struct, assigning one copies all of it: `var next = camp;` gives next its own MapPos. And like any struct, it can't inherit from anything or be inherited from, though it can implement interfaces.

            **When to use one.** Small values made of a few numbers that you'll compare and print: a map position, an amount of coins, a damage range, a pair of stats. Lesson 2.12.7 puts the whole choice together.

            **The rules:**

            1. Write readonly record struct, the name, and the properties in brackets: `readonly record struct MapPos(int X, int Y);`.
            2. It's a value type: each variable holds its own copy.
            3. It gets ToString, == and !=, Deconstruct and with, like any record.
            4. With readonly, its properties can't change after it's made. Without readonly, its positional properties have set.

            **Common mistakes:**

            - Changing a readonly record struct: `camp.X = 5;` is **CS8852**, Init-only property or indexer 'MapPos.X' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor. Make a changed copy with with instead.
            - == on a plain struct, expecting it to work like a record struct's: **CS0019**, Operator '==' cannot be applied to operands of type 'Spot' and 'Spot'.
            - Changing a copy of a record struct without readonly, and expecting the original to change too. It's a value: only the copy changed.
            """,
        UnderTheHood = """
            A record struct compiles to an ordinary struct with the record members added: the properties and constructor, Deconstruct, ToString, Equals, GetHashCode, == and !=. The runtime has no idea it was ever a record.

            **No hidden copy method.** A record class needs one for with (lesson 2.12.3). A record struct doesn't: copying a value type is what assigning it does anyway, so with copies the value and then sets the listed properties on the copy.

            **Faster equality.** A plain struct does have an Equals, inherited from the type every struct comes from. That one has to work for every struct ever written, so it takes the other value as an object, which means boxing (lesson 2.11.6), and it may then have to look the struct's fields up while the program runs. A record struct's Equals is written for its own fields and compares them directly, with no boxing. When a game compares positions thousands of times a second, that matters.

            **No type check.** A record class's equality checks that both sides are exactly the same type, because one record can inherit from another. Nothing can inherit from a struct, so a record struct skips that step.

            **The same size.** MapPos is two ints, 8 bytes, exactly like a hand-written struct with two int fields. The generated members are code, shared by every value; they add nothing to the size of each one.

            Record structs arrived in C# 10, in 2021, a year after record classes.
            """,
        Examples =
        [
            new WorkedExample(
                "A position that prints and compares",
                """
                var camp = new MapPos(4, 2);
                var shrine = new MapPos(4, 2);
                var well = new MapPos(1, 6);

                Console.WriteLine(camp);
                Console.WriteLine($"Camp is at the shrine: {camp == shrine}");
                Console.WriteLine($"Camp is at the well: {camp == well}");

                var (x, y) = well;
                Console.WriteLine($"The well is at column {x}, row {y}.");

                readonly record struct MapPos(int X, int Y);
                """,
                """
                This prints:

                ```text
                MapPos { X = 4, Y = 2 }
                Camp is at the shrine: True
                Camp is at the well: False
                The well is at column 1, row 6.
                ```

                One line declares the whole type: two properties, a constructor, ToString, ==, !=, Deconstruct and with. Printing shows the data, == compares the values, and the well unpacks into two variables, just as a record class would.

                **Try this:** make a fourth position with `var road = camp with { X = 5 };` and print it.
                """),
            new WorkedExample(
                "Without readonly, a copy can change",
                """
                var ayla = new Coins(3, 50);
                var bram = ayla;
                bram.Silver = 75;

                Console.WriteLine(ayla);
                Console.WriteLine(bram);
                Console.WriteLine(ayla == bram);

                record struct Coins(int Gold, int Silver);
                """,
                """
                This prints:

                ```text
                Coins { Gold = 3, Silver = 50 }
                Coins { Gold = 3, Silver = 75 }
                False
                ```

                Coins has no readonly, so its properties have set, and `bram.Silver = 75;` compiles. bram is a copy of ayla, because Coins is a value type, so only bram's silver changes. Their values now differ, so == says False.

                **Try this:** put readonly in front of record struct. The third line becomes CS8852. Change it to `bram = bram with { Silver = 75 };`, and the output is the same as before.
                """),
            new WorkedExample(
                "A plain struct and a record struct",
                """
                var spot = new Spot { X = 4, Y = 2 };
                var pos = new MapPos(4, 2);

                Console.WriteLine(spot);
                Console.WriteLine(pos);

                struct Spot
                {
                    public int X { get; init; }
                    public int Y { get; init; }
                }

                readonly record struct MapPos(int X, int Y);
                """,
                """
                This prints:

                ```text
                Spot
                MapPos { X = 4, Y = 2 }
                ```

                Both are value types holding two ints. The plain struct has no ToString of its own, so it prints only its name. The record struct prints its data.

                **Try this:** add `Console.WriteLine(spot == spot);`. It's CS0019: a plain struct has no == until you write one. `pos == pos` works, and is True.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var start = new MapPos(1, 1);
                var moved = start with { X = 3 };
                Console.WriteLine(start);
                Console.WriteLine(moved == new MapPos(3, 1));

                readonly record struct MapPos(int X, int Y);
                """,
                "What does this print?",
                ["MapPos { X = 1, Y = 1 } / True", "MapPos { X = 3, Y = 1 } / True", "MapPos { X = 1, Y = 1 } / False", "Error CS8852: X is init"],
                0,
                "with makes a changed copy and leaves start alone. The copy is at (3, 1), and == compares values, so it equals a new MapPos(3, 1)."),
            new PredictQuestion(
                """
                var camp = new MapPos(4, 2);
                camp.X = 5;
                Console.WriteLine(camp);

                readonly record struct MapPos(int X, int Y);
                """,
                "What happens?",
                ["Error CS8852: X can't be set after camp is made", "It prints MapPos { X = 5, Y = 2 }", "It prints MapPos { X = 4, Y = 2 }", "Error CS0019"],
                0,
                "In a readonly record struct, the positional properties are init. Make a changed copy instead: camp = camp with { X = 5 };."),
            new PredictQuestion(
                """
                var a = new Coins(3, 50);
                var b = a;
                b.Gold = 10;
                Console.WriteLine(a.Gold);

                record struct Coins(int Gold, int Silver);
                """,
                "What does this print?",
                ["3", "10", "Error CS8852: Gold is init", "0"],
                0,
                "Without readonly, Gold has set, so the third line compiles. But Coins is a value type: b is a copy of a, and changing it leaves a at 3."),
            new PredictQuestion(
                """
                var a = new Spot { X = 1, Y = 2 };
                var b = new Spot { X = 1, Y = 2 };
                Console.WriteLine(a == b);

                struct Spot
                {
                    public int X { get; init; }
                    public int Y { get; init; }
                }
                """,
                "Spot is a plain struct. What happens?",
                ["Error CS0019: a plain struct has no ==", "It prints True", "It prints False", "It prints Spot"],
                0,
                "A plain struct gets no == unless you write one. Make it a record struct, and == compares the values."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A position you can compare",
                Prompt = """
                    This won't build: MapPos is a plain struct, so `camp == shrine` is **CS0019**. Replace the struct with the one-line `readonly record struct MapPos(int X, int Y);`, so the program prints:

                    ```text
                    At the shrine: True
                    ```
                    """,
                StarterCode = """
                    var camp = new MapPos(4, 2);
                    var shrine = new MapPos(4, 2);
                    Console.WriteLine($"At the shrine: {camp == shrine}");

                    struct MapPos(int x, int y)
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;
                    }
                    """,
                ExpectedOutput = "At the shrine: True",
                MustContain = ["readonly record struct MapPos(int X, int Y);"],
                Hint = "The whole struct becomes one line ending in a semicolon. The top of the program doesn't change.",
                Solution = """
                    var camp = new MapPos(4, 2);
                    var shrine = new MapPos(4, 2);
                    Console.WriteLine($"At the shrine: {camp == shrine}");

                    readonly record struct MapPos(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Two purses",
                Prompt = """
                    Write a `readonly record struct` called `Coins` with an int `Gold` and an int `Silver`. Make Ayla's purse and Bram's purse, each holding 3 gold and 50 silver. Print Ayla's, then whether the two are equal:

                    ```text
                    Coins { Gold = 3, Silver = 50 }
                    Same purse: True
                    ```
                    """,
                ExpectedOutput = "Coins { Gold = 3, Silver = 50 }\nSame purse: True",
                MustContain = ["readonly record struct Coins(", "=="],
                MustNotContain = ["Gold = 3", "True"],
                Hint = "Declare it in one line with the values in brackets. Print the purse itself, then compare the two with == in an interpolated string.",
                Solution = """
                    var ayla = new Coins(3, 50);
                    var bram = new Coins(3, 50);

                    Console.WriteLine(ayla);
                    Console.WriteLine($"Same purse: {ayla == bram}");

                    readonly record struct Coins(int Gold, int Silver);
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A blessed blade",
                Prompt = """
                    Write a `readonly record struct` called `DamageRange` with an int `Min` and an int `Max`. A sword hits for 4 to 9. A blessing adds 4 to the top of the range: make the blessed range from the sword's with with, working out the new Max from the old one. Print both:

                    ```text
                    DamageRange { Min = 4, Max = 9 }
                    DamageRange { Min = 4, Max = 13 }
                    ```
                    """,
                ExpectedOutput = "DamageRange { Min = 4, Max = 9 }\nDamageRange { Min = 4, Max = 13 }",
                MustContain = ["readonly record struct DamageRange(", " with {", ".Max + 4"],
                MustNotContain = ["13", "Max = 9"],
                Hint = "var blessed = sword with { Max = sword.Max + 4 }; makes the changed copy.",
                Solution = """
                    var sword = new DamageRange(4, 9);
                    var blessed = sword with { Max = sword.Max + 4 };

                    Console.WriteLine(sword);
                    Console.WriteLine(blessed);

                    readonly record struct DamageRange(int Min, int Max);
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Where is the well?",
                Prompt = """
                    Write a `readonly record struct` called `MapPos` with an int `X` and an int `Y`. The well is at (1, 6). Unpack its position into two variables, and print:

                    ```text
                    The well is at column 1, row 6.
                    ```
                    """,
                ExpectedOutput = "The well is at column 1, row 6.",
                MustContain = ["readonly record struct MapPos(", "var ("],
                MustNotContain = [".X", ".Y"],
                Hint = "A positional record struct comes with a Deconstruct, just like a positional record: var (x, y) = well;.",
                Solution = """
                    var well = new MapPos(1, 6);
                    var (x, y) = well;
                    Console.WriteLine($"The well is at column {x}, row {y}.");

                    readonly record struct MapPos(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a blessing of might",
                Prompt = """
                    Without looking back, write a value type `Stats` that can never change, with an int `Might` and an int `Finesse`, and comes with ToString and == written for you. Ayla has 12 might and 9 finesse. A blessing gives her 5 more might: make the blessed stats as a changed copy. Print both, then whether they're equal:

                    ```text
                    Stats { Might = 12, Finesse = 9 }
                    Stats { Might = 17, Finesse = 9 }
                    Same as before: False
                    ```
                    """,
                ExpectedOutput = "Stats { Might = 12, Finesse = 9 }\nStats { Might = 17, Finesse = 9 }\nSame as before: False",
                MustContain = ["readonly record struct Stats(", " with {"],
                MustNotContain = ["17", "False"],
                Hint = "A value type that never changes and comes with a record's extras is a readonly record struct. The blessed copy is made with with, from Might + 5.",
                Solution = """
                    var stats = new Stats(12, 9);
                    var blessed = stats with { Might = stats.Might + 5 };

                    Console.WriteLine(stats);
                    Console.WriteLine(blessed);
                    Console.WriteLine($"Same as before: {stats == blessed}");

                    readonly record struct Stats(int Might, int Finesse);
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two steps east",
                Prompt = """
                    The hero walks two squares east, but this won't build: MapPos is a readonly record struct, so `pos.X += 2;` is **CS8852**. Replace that line with one that stores a changed copy back in pos, using with, so it prints:

                    ```text
                    MapPos { X = 6, Y = 2 }
                    ```
                    """,
                StarterCode = """
                    var pos = new MapPos(4, 2);
                    pos.X += 2;
                    Console.WriteLine(pos);

                    readonly record struct MapPos(int X, int Y);
                    """,
                ExpectedOutput = "MapPos { X = 6, Y = 2 }",
                MustContain = ["pos with {"],
                MustNotContain = ["pos.X +="],
                Hint = "pos = pos with { X = ... }; works the new X out from the old one.",
                Solution = """
                    var pos = new MapPos(4, 2);
                    pos = pos with { X = pos.X + 2 };
                    Console.WriteLine(pos);

                    readonly record struct MapPos(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Separate purses",
                Prompt = """
                    To see a record struct behave as a value, write `record struct Purse(int Gold);` without readonly, so its Gold has set. Ayla's purse holds 30 gold. Bram's starts as a copy of hers, `var bram = ayla;`, and then he spends 12 of it with `bram.Gold -= 12;`. Print both purses, and whether they're equal:

                    ```text
                    Ayla: Purse { Gold = 30 }
                    Bram: Purse { Gold = 18 }
                    Equal: False
                    ```
                    """,
                ExpectedOutput = "Ayla: Purse { Gold = 30 }\nBram: Purse { Gold = 18 }\nEqual: False",
                MustContain = ["record struct Purse(int Gold);", "var bram = ayla;", "bram.Gold -= 12;"],
                MustNotContain = ["readonly", "18", "False"],
                Hint = "Each variable of a value type holds its own copy, so changing bram leaves ayla as it was.",
                Solution = """
                    var ayla = new Purse(30);
                    var bram = ayla;
                    bram.Gold -= 12;

                    Console.WriteLine($"Ayla: {ayla}");
                    Console.WriteLine($"Bram: {bram}");
                    Console.WriteLine($"Equal: {ayla == bram}");

                    record struct Purse(int Gold);
                    """,
            },
            new Exercise
            {
                Id = "2.12.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Walking to the shrine",
                Prompt = """
                    Write a `readonly record struct` called `MapPos` with an int `X` and an int `Y`, and give it a method `Step(string direction)` that hands back the position one square away: `north` takes 1 from Y, `south` adds 1 to Y, `east` adds 1 to X, `west` takes 1 from X, and anything else hands back the same position. A switch expression whose arms are with expressions fits it well, and inside the struct, `this` is the position itself.

                    The hero starts at (2, 3) and the shrine is at (4, 1). Print where the hero is. Then, while the hero isn't at the shrine, ask `Which way? (north, south, east, west or stop)`, read a direction in lower case (or `stop` if there's nothing to read), stop if it's `stop`, and otherwise step and print where the hero is. If the hero reaches the shrine, finish with `You reach the shrine.`.

                    If the player types `east`, `east`, `north`, `dance` and `north`, it prints:

                    ```text
                    You are at MapPos { X = 2, Y = 3 }
                    Which way? (north, south, east, west or stop)
                    You are at MapPos { X = 3, Y = 3 }
                    Which way? (north, south, east, west or stop)
                    You are at MapPos { X = 4, Y = 3 }
                    Which way? (north, south, east, west or stop)
                    You are at MapPos { X = 4, Y = 2 }
                    Which way? (north, south, east, west or stop)
                    You are at MapPos { X = 4, Y = 2 }
                    Which way? (north, south, east, west or stop)
                    You are at MapPos { X = 4, Y = 1 }
                    You reach the shrine.
                    ```
                    """,
                ExpectedOutput = "You are at MapPos { X = 2, Y = 3 }\nWhich way? (north, south, east, west or stop)\nYou are at MapPos { X = 3, Y = 3 }\nWhich way? (north, south, east, west or stop)\nYou are at MapPos { X = 4, Y = 3 }\nWhich way? (north, south, east, west or stop)\nYou are at MapPos { X = 4, Y = 2 }\nWhich way? (north, south, east, west or stop)\nYou are at MapPos { X = 4, Y = 2 }\nWhich way? (north, south, east, west or stop)\nYou are at MapPos { X = 4, Y = 1 }\nYou reach the shrine.",
                Input = ["east", "east", "north", "dance", "north"],
                MustContain = ["readonly record struct MapPos(", "this with {", "!= shrine", "Console.ReadLine()"],
                MustNotContain = ["X = 4, Y = 1 }\""],
                Hint = "The loop's condition is pos != shrine. Inside Step, \"north\" => this with { Y = Y - 1 } is one arm, and _ => this is the last.",
                Solution = """
                    var shrine = new MapPos(4, 1);
                    var pos = new MapPos(2, 3);
                    Console.WriteLine($"You are at {pos}");

                    while (pos != shrine)
                    {
                        Console.WriteLine("Which way? (north, south, east, west or stop)");
                        string direction = (Console.ReadLine() ?? "stop").Trim().ToLower();
                        if (direction == "stop")
                        {
                            break;
                        }

                        pos = pos.Step(direction);
                        Console.WriteLine($"You are at {pos}");
                    }

                    if (pos == shrine)
                    {
                        Console.WriteLine("You reach the shrine.");
                    }

                    readonly record struct MapPos(int X, int Y)
                    {
                        public MapPos Step(string direction) => direction switch
                        {
                            "north" => this with { Y = Y - 1 },
                            "south" => this with { Y = Y + 1 },
                            "east" => this with { X = X + 1 },
                            "west" => this with { X = X - 1 },
                            _ => this,
                        };
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.6.d1",
                Prompt = """
                    The camp moves three rows south, so this should print `MapPos { X = 4, Y = 5 }`, but Sharpen reports **CS8852**: Init-only property or indexer 'MapPos.Y' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor. Keep MapPos readonly, and fix the second line.
                    """,
                BrokenCode = """
                    var camp = new MapPos(4, 2);
                    camp.Y = 5;
                    Console.WriteLine(camp);

                    readonly record struct MapPos(int X, int Y);
                    """,
                ExpectedOutput = "MapPos { X = 4, Y = 5 }",
                Hint = "A readonly record struct never changes, but you can replace it with a changed copy.",
                Solution = """
                    var camp = new MapPos(4, 2);
                    camp = camp with { Y = 5 };
                    Console.WriteLine(camp);

                    readonly record struct MapPos(int X, int Y);
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.6.d2",
                Prompt = """
                    The hero has stepped onto the trap's square, so this should print `Click. A trap!`, but Sharpen reports **CS0019**: Operator '==' cannot be applied to operands of type 'Spot' and 'Spot'. Make Spot a type that compares its values with ==, keeping its name and its two properties.
                    """,
                BrokenCode = """
                    var hero = new Spot(3, 3);
                    var trap = new Spot(3, 3);
                    Console.WriteLine(hero == trap ? "Click. A trap!" : "Safe.");

                    struct Spot(int x, int y)
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;
                    }
                    """,
                ExpectedOutput = "Click. A trap!",
                Hint = "A plain struct has no ==. Which kind of value type comes with one?",
                Solution = """
                    var hero = new Spot(3, 3);
                    var trap = new Spot(3, 3);
                    Console.WriteLine(hero == trap ? "Click. A trap!" : "Safe.");

                    readonly record struct Spot(int X, int Y);
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.6.d3",
                Prompt = """
                    The hero pays one gold piece, so this should print `Left: Coins { Gold = 2, Silver = 50 }`, but it prints 3 gold, because spending is a copy of the purse. Make Coins a readonly record struct, and replace purse with a copy one gold lighter, using with.
                    """,
                BrokenCode = """
                    var purse = new Coins(3, 50);
                    var spending = purse;
                    spending.Gold -= 1;
                    Console.WriteLine($"Left: {purse}");

                    record struct Coins(int Gold, int Silver);
                    """,
                ExpectedOutput = "Left: Coins { Gold = 2, Silver = 50 }",
                Hint = "Coins is a value type, so changing spending never touches purse. Store the changed copy in purse itself: purse = purse with { ... };.",
                Solution = """
                    var purse = new Coins(3, 50);
                    purse = purse with { Gold = purse.Gold - 1 };
                    Console.WriteLine($"Left: {purse}");

                    readonly record struct Coins(int Gold, int Silver);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a record struct?",
                null,
                ["A record that's a value type: a struct that comes with ToString, ==, Deconstruct and with", "A record that can only hold structs", "A struct that's kept on the heap", "Another name for a record class"],
                0,
                "Its variables hold the data itself, like any struct, and C# writes a record's extras for it."),
            new QuizQuestion(
                "In record struct Coins(int Gold, int Silver); with no readonly, what are the properties?",
                null,
                ["{ get; set; }: they can be changed after it's made", "{ get; init; }: they can't be changed", "{ get; }: only Coins can set them", "Fields, not properties"],
                0,
                "Positional record structs without readonly get set accessors. readonly record struct gives them init instead."),
            new QuizQuestion(
                "Which of these has == without you writing it?",
                null,
                ["readonly record struct Spot(int X, int Y);", "struct Spot { public int X { get; init; } public int Y { get; init; } }", "struct Spot(int x, int y) { }", "None of them: structs never have =="],
                0,
                "A plain struct has no == (CS0019). A record struct comes with == and != that compare its values."),
            new QuizQuestion(
                "After var b = a; where a is a record struct, what does b hold?",
                null,
                ["A copy of a's values: changing one never changes the other", "A reference to the same object as a", "Nothing until b is given a value with with", "The same values, but a change to a shows in b"],
                0,
                "A record struct is a value type, so assignment copies the whole value, exactly as for any struct."),
            new QuizQuestion(
                "Why is readonly record struct the usual choice over a plain record struct?",
                null,
                ["Its values can't change, so there are no copying surprises; with makes changed copies", "It's the only kind that has ToString", "Plain record structs can't be compared", "readonly makes it a reference type"],
                0,
                "Without readonly, a record struct's properties can be set, so a change to a copy can be mistaken for a change to the original. readonly rules that out."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.6.c1", "What is a record struct?", "A record that's a value type, as in readonly record struct MapPos(int X, int Y);. It gets ToString, ==, Deconstruct and with."),
            new RecapCard("2.12.6.c2", "What does readonly change in a positional record struct?", "Its properties become { get; init; } instead of { get; set; }, so it can't change after it's made."),
            new RecapCard("2.12.6.c3", "What are the three spellings of a record?", "record (or record class) is a reference type; record struct is a value type; readonly record struct is a value type that can't change."),
        ],
    };

    private static LessonContent ClassStructOrRecord() => new()
    {
        LessonId = "2.12.7",
        Concept = """
            Lesson 2.11.7 chose between a class and a struct. Records add more answers: a record, and a record struct, plain or readonly. Each fits a different kind of thing, and the wrong choice causes the bugs this Part has shown you: changes that vanish into a copy, changes that spread to someone else, and equal things that won't compare as equal. This lesson puts the whole choice together.

            **Three questions, in order:**

            1. Does it have an identity? Is there one of it that other code refers to, and should everyone see it when it changes? A hero, a wolf in a fight, a companion, a shop and its stock, a quest in progress. Make it a class. Two wolves with the same health are still two wolves: hit one, and the other doesn't flinch.
            2. Is it defined by its values? Would two with the same values be interchangeable? An item's template, a quest's reward, a line in the gold ledger, a message in the combat log. Make it a record: value equality, a ToString that shows it, with for changed copies, and init properties so it never changes behind your back.
            3. Is it also small, a single value made of a few numbers? A map position, an amount of coins, a damage range, a pair of stats. Make it a readonly record struct. It's the readonly struct of lesson 2.11.7, with == and ToString written for you.

            Think of the smithy. The smith is a class: there's one of her, she remembers who still owes her, and everyone who walks in meets the same smith. An order slip is a record: two slips that say "iron sword, 40 gold" are the same order, and when an order changes she writes a fresh slip rather than scratching at the old one. The coins on the counter are values: nobody asks which gold piece you paid with, only how much.

            **Families.** If it needs inheritance, it's a class or a record. A record can inherit from another record, though not from a class, and no class can inherit from a record. Structs and record structs can't inherit at all.

            **Kinds work together.** Real programs mix them. Here a Hero class holds a MapPos record struct for where she stands, and an Item record for her weapon:

            ```
            class Hero(string name, MapPos start, Item weapon)
            {
                public string Name { get; } = name;
                public MapPos Position { get; private set; } = start;
                public Item Weapon { get; private set; } = weapon;

                public void MoveTo(MapPos place) => Position = place;
                public void Equip(Item item) => Weapon = item;
            }

            record Item(string Name, int Damage);
            readonly record struct MapPos(int X, int Y);
            ```

            The hero changes, so she's a class, with methods that change her. Her position and her weapon never change themselves: she's given a new position, or a new weapon.

            **Keep structs small.** .NET's design guidelines from lesson 2.11.7 hold for record structs too: avoid one unless it stands for a single value, is under 16 bytes, which is two or three ints, not a dozen fields, never changes, and won't need boxing often.

            **Signs of a wrong choice:**

            - A value written as a class: two equal prices aren't ==, and two heroes handed the same stats object share every change made to it.
            - An identity written as a struct: damage dealt to a copy vanishes, and the wolf you meant to hit is untouched.
            - An identity written as a record: two wolves with the same name and health are ==, so code can't tell them apart, and Array.IndexOf finds the first when you meant the second.
            - A record with set properties: what it equals changes as its data does.
            - A big struct: every assignment and every call copies all of it.

            **The rules:**

            1. Something with an identity, whose state changes: a class.
            2. Data defined by its values: a record, with init properties.
            3. A small value of a few numbers: a readonly record struct.
            4. Mix them: classes can hold records and record structs, and records can hold record structs.

            **Codes that hint at a wrong choice:**

            - **CS0019** on == with a plain struct: a readonly record struct gets == for free.
            - **CS8852** when changing a record: make a changed copy with with, or, if the thing really changes in place, make it a class.
            - **CS8858**, with on a class: if it's data that gets copied with changes, make it a record.
            """,
        UnderTheHood = """
            **A class.** Each object is made on the heap, and variables hold references to it, so passing one around is cheap, and sharing it is the point. When nothing refers to it any more, the garbage collector frees it.

            **A record.** While the program runs, a record is a class, and everything above is true of it too. The compiler has added methods for equality, ToString and copying, and they cost nothing until they're called. Comparing two records visits their fields, which costs more than comparing two references.

            **A struct or record struct.** No object of its own: a local variable holds its value on the stack, and a field or an array element holds it right inside the object or array. An array of a thousand positions is one block of memory, not a thousand objects for the garbage collector to look after. The price is copying: every assignment, argument and return value copies the whole value, and keeping one in an object or interface variable boxes it.

            **Choose by meaning first:** identity, then values, then size. Turn a class into a struct for speed only when measuring shows it helps; unit 14.4 shows how to measure.

            Unity follows the same thinking. Its positions and directions, the Vector2 and Vector3 you'll meet in Part 5, are structs, because games make, copy and compare them by the million.
            """,
        Examples =
        [
            new WorkedExample(
                "Three kinds in one hero",
                """
                var ayla = new Hero("Ayla", new MapPos(2, 3), new Item("Iron sword", 8));

                ayla.MoveTo(ayla.Position with { X = 4 });
                ayla.Equip(ayla.Weapon with { Name = "Fine iron sword", Damage = 10 });

                Console.WriteLine($"{ayla.Name} stands at {ayla.Position}");
                Console.WriteLine($"She carries {ayla.Weapon}");
                Console.WriteLine($"Same as the smith's? {ayla.Weapon == new Item("Fine iron sword", 10)}");

                class Hero(string name, MapPos start, Item weapon)
                {
                    public string Name { get; } = name;
                    public MapPos Position { get; private set; } = start;
                    public Item Weapon { get; private set; } = weapon;

                    public void MoveTo(MapPos place) => Position = place;
                    public void Equip(Item item) => Weapon = item;
                }

                record Item(string Name, int Damage);
                readonly record struct MapPos(int X, int Y);
                """,
                """
                This prints:

                ```text
                Ayla stands at MapPos { X = 4, Y = 3 }
                She carries Item { Name = Fine iron sword, Damage = 10 }
                Same as the smith's? True
                ```

                Ayla is a class: one hero, who moves and changes her gear through her own methods. Her position is a small value, a readonly record struct, so moving means handing her a new one, made with with. Her weapon is data, a record, so a better sword is a changed copy, and it equals any other sword with the same values.

                **Try this:** make a second hero, Bram, at the same position with the same sword. `ayla.Position == bram.Position` is True, but Ayla and Bram are still two heroes.
                """),
            new WorkedExample(
                "An identity written as a record",
                """
                var first = new Wolf("Grey wolf", 40);
                var second = new Wolf("Grey wolf", 40);
                Wolf[] pack = [first, second];

                Console.WriteLine(first == second);
                Console.WriteLine(Array.IndexOf(pack, second));

                record Wolf(string Name, int Health);
                """,
                """
                This prints:

                ```text
                True
                0
                ```

                Two wolves in a pack are two creatures, but as records with the same values they count as equal. So IndexOf, asked to find the second wolf, finds the first one that's equal to it: index 0. Code that wanted to hit the second wolf would hit the first.

                **Try this:** make Wolf a class, with `class Wolf(string name, int health)` and properties made from the parameters. Now == is False and IndexOf finds index 1: each wolf is itself.
                """),
            new WorkedExample(
                "The smith and her order slips",
                """
                var greta = new Smith("Greta");
                var slip = new OrderSlip("Iron sword", 40);

                greta.Take(slip);
                greta.Take(slip with { Item = "Oak shield", Gold = 25 });

                var paid = new Coins(65, 0);
                Console.WriteLine($"Paid: {paid}");
                Console.WriteLine($"Same slip as a fresh one? {slip == new OrderSlip("Iron sword", 40)}");

                class Smith(string name)
                {
                    private int _orders;

                    public void Take(OrderSlip slip)
                    {
                        _orders++;
                        Console.WriteLine($"{name} takes order {_orders}: {slip.Item} for {slip.Gold} gold.");
                    }
                }

                record OrderSlip(string Item, int Gold);
                readonly record struct Coins(int Gold, int Silver);
                """,
                """
                This prints:

                ```text
                Greta takes order 1: Iron sword for 40 gold.
                Greta takes order 2: Oak shield for 25 gold.
                Paid: Coins { Gold = 65, Silver = 0 }
                Same slip as a fresh one? True
                ```

                The smith is a class: she counts the orders she's taken, so her state changes with each one, and the count carries on. An order slip is a record: the second order is a changed copy of the first, made with with, and a slip equals any fresh slip with the same values. The payment is a small value of two numbers, a readonly record struct.

                **Try this:** make a second smith, Bram, and give him one order. His count starts at 1, because he's a different smith with state of his own.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Wolf("Grey wolf", 40);
                var b = new Wolf("Grey wolf", 40);
                Wolf[] pack = [a, b];
                Console.WriteLine(Array.IndexOf(pack, b));

                record Wolf(string Name, int Health);
                """,
                "What does this print?",
                ["0", "1", "-1", "2"],
                0,
                "As records with the same values, the two wolves are equal, so IndexOf stops at the first one equal to b: index 0. Creatures with an identity belong in a class."),
            new PredictQuestion(
                """
                var wolf = new Foe(40);
                var target = wolf;
                target.Health -= 10;
                Console.WriteLine(wolf.Health);

                struct Foe(int health)
                {
                    public int Health { get; set; } = health;
                }
                """,
                "What does this print?",
                ["40", "30", "10", "Error CS8852"],
                0,
                "Foe is a struct, so target is a copy, and the damage goes to the copy. An identity written as a struct loses its changes like this; a class would print 30."),
            new PredictQuestion(
                """
                var a = new Price(12);
                var b = new Price(12);
                Console.WriteLine(a == b);

                class Price(int gold)
                {
                    public int Gold { get; } = gold;
                }
                """,
                "What does this print?",
                ["False", "True", "Error CS0019", "12"],
                0,
                "A price is a value, but this one is written as a class, so == asks whether a and b are the same object. They aren't. A readonly record struct would say True."),
            new PredictQuestion(
                """
                var ayla = new Hero(new MapPos(1, 1));
                var where = ayla.Position;
                where = where with { X = 5 };
                Console.WriteLine(ayla.Position);

                class Hero(MapPos start)
                {
                    public MapPos Position { get; private set; } = start;
                }

                readonly record struct MapPos(int X, int Y);
                """,
                "What does this print?",
                ["MapPos { X = 1, Y = 1 }", "MapPos { X = 5, Y = 1 }", "Error CS8852", "Error CS0272: Position's set is private"],
                0,
                "Reading ayla.Position gives a copy of the value, and with makes another copy. Nothing changes the hero's own position, which only Hero can set."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Each wolf is itself",
                Prompt = """
                    Two wolves with the same name and health are still two wolves, but this program finds the second wolf at index 0, because Wolf is a record. Make Wolf a class with a primary constructor and two read-only properties, `Name` and `Health`, so the program prints:

                    ```text
                    The second wolf is at index 1
                    ```
                    """,
                StarterCode = """
                    var first = new Wolf("Grey wolf", 40);
                    var second = new Wolf("Grey wolf", 40);
                    Wolf[] pack = [first, second];
                    Console.WriteLine($"The second wolf is at index {Array.IndexOf(pack, second)}");

                    record Wolf(string Name, int Health);
                    """,
                ExpectedOutput = "The second wolf is at index 1",
                MustContain = ["class Wolf("],
                MustNotContain = ["record"],
                Hint = "class Wolf(string name, int health) with public string Name { get; } = name; and the same for Health.",
                Solution = """
                    var first = new Wolf("Grey wolf", 40);
                    var second = new Wolf("Grey wolf", 40);
                    Wolf[] pack = [first, second];
                    Console.WriteLine($"The second wolf is at index {Array.IndexOf(pack, second)}");

                    class Wolf(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A quest reward",
                Prompt = """
                    A quest reward is plain data: an item and an amount of gold. Two rewards with the same values are the same reward. Choose the right kind of type, and write it as `Reward` with a string `Item` and an int `Gold`, in one line. Make two wolf-pelt rewards of 12 gold, and print one, then whether they're equal:

                    ```text
                    Reward { Item = Wolf pelt, Gold = 12 }
                    Same reward: True
                    ```
                    """,
                ExpectedOutput = "Reward { Item = Wolf pelt, Gold = 12 }\nSame reward: True",
                MustContain = ["record Reward("],
                MustNotContain = ["class", "struct", "True"],
                Hint = "Data defined by its values is a record. A positional record fits on one line.",
                Solution = """
                    var fromMarda = new Reward("Wolf pelt", 12);
                    var fromTheMill = new Reward("Wolf pelt", 12);

                    Console.WriteLine(fromMarda);
                    Console.WriteLine($"Same reward: {fromMarda == fromTheMill}");

                    record Reward(string Item, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "2.12.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A square on the map",
                Prompt = """
                    A square on the map is a small value of two numbers. Choose the right kind of type, and write it as `Tile` with an int `Column` and an int `Row`, so it can never change. The hero is on the tile at column 3, row 5. Print it, then the tile next door to the east, made as a changed copy:

                    ```text
                    Tile { Column = 3, Row = 5 }
                    Next door: Tile { Column = 4, Row = 5 }
                    ```
                    """,
                ExpectedOutput = "Tile { Column = 3, Row = 5 }\nNext door: Tile { Column = 4, Row = 5 }",
                MustContain = ["readonly record struct Tile(", " with {"],
                MustNotContain = ["Column = 4"],
                Hint = "A small value that never changes is a readonly record struct. The tile to the east has a Column one higher.",
                Solution = """
                    var here = new Tile(3, 5);
                    var east = here with { Column = here.Column + 1 };

                    Console.WriteLine(here);
                    Console.WriteLine($"Next door: {east}");

                    readonly record struct Tile(int Column, int Row);
                    """,
            },
            new Exercise
            {
                Id = "2.12.7.e4",
                Tier = ExerciseTier.Core,
                Title = "One chest, looted once",
                Prompt = """
                    A chest holds gold until someone loots it, and it's the same chest whoever comes along. Choose the right kind of type, and write `Chest` with a constructor that takes the gold, kept in a private field, and a method `Loot()` that prints what's found and empties the chest: `You find 30 gold.`, or `The chest is empty.` when there's nothing left.

                    Make one chest with 30 gold, and a second variable for the same chest, `var same = chest;`. Loot through each variable once:

                    ```text
                    You find 30 gold.
                    The chest is empty.
                    ```
                    """,
                ExpectedOutput = "You find 30 gold.\nThe chest is empty.",
                MustContain = ["class Chest", "var same = chest;", "same.Loot();"],
                MustNotContain = ["record", "struct", "30 gold"],
                Hint = "Something with an identity whose state changes is a class. Loot can check the field with an if, print, and set it to 0.",
                Solution = """
                    var chest = new Chest(30);
                    var same = chest;

                    chest.Loot();
                    same.Loot();

                    class Chest(int gold)
                    {
                        private int _gold = gold;

                        public void Loot()
                        {
                            if (_gold == 0)
                            {
                                Console.WriteLine("The chest is empty.");
                                return;
                            }

                            Console.WriteLine($"You find {_gold} gold.");
                            _gold = 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a price inside an item",
                Prompt = """
                    Without looking back, write a value type `Coins` with an int `Gold` and an int `Silver` that can never change and comes with ToString and ==, and a record `Item` with a string `Name` and a Coins `Price`, both in one line each. Make a dagger that costs 2 gold and 50 silver, and a knife with the same price. Print the dagger, then whether the two prices are equal:

                    ```text
                    Item { Name = Dagger, Price = Coins { Gold = 2, Silver = 50 } }
                    Same price as the knife: True
                    ```
                    """,
                ExpectedOutput = "Item { Name = Dagger, Price = Coins { Gold = 2, Silver = 50 } }\nSame price as the knife: True",
                MustContain = ["readonly record struct Coins(", "record Item("],
                MustNotContain = ["Gold = 2", "True"],
                Hint = "The item's record holds the coins' record struct as one of its values: new Item(\"Dagger\", new Coins(2, 50)).",
                Solution = """
                    var dagger = new Item("Dagger", new Coins(2, 50));
                    var knife = new Item("Knife", new Coins(2, 50));

                    Console.WriteLine(dagger);
                    Console.WriteLine($"Same price as the knife: {dagger.Price == knife.Price}");

                    readonly record struct Coins(int Gold, int Silver);
                    record Item(string Name, Coins Price);
                    """,
            },
            new Exercise
            {
                Id = "2.12.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Training shouldn't spread",
                Prompt = """
                    Ayla and Bram start with the same stats. Ayla trains and gains 2 might, but Bram gains it too, because Stats is a class and both heroes hold the same object. Stats is a small value, so make it `readonly record struct Stats(int Might, int Finesse);`, make the starting stats with `new Stats(10, 8)`, and change Train so it gives Ayla a changed copy, with with. Then it prints:

                    ```text
                    Ayla: 12 might
                    Bram: 10 might
                    ```
                    """,
                StarterCode = """
                    var start = new Stats { Might = 10, Finesse = 8 };
                    var ayla = new Hero("Ayla", start);
                    var bram = new Hero("Bram", start);

                    ayla.Train();
                    Console.WriteLine($"{ayla.Name}: {ayla.Stats.Might} might");
                    Console.WriteLine($"{bram.Name}: {bram.Stats.Might} might");

                    class Stats
                    {
                        public int Might { get; set; }
                        public int Finesse { get; set; }
                    }

                    class Hero(string name, Stats stats)
                    {
                        public string Name { get; } = name;
                        public Stats Stats { get; private set; } = stats;

                        public void Train()
                        {
                            Stats.Might += 2;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 12 might\nBram: 10 might",
                MustContain = ["readonly record struct Stats(int Might, int Finesse);", " with {"],
                MustNotContain = ["class Stats", "Might +="],
                Hint = "Train becomes one line: Stats = Stats with { Might = Stats.Might + 2 };. Each hero then holds its own value.",
                Solution = """
                    var start = new Stats(10, 8);
                    var ayla = new Hero("Ayla", start);
                    var bram = new Hero("Bram", start);

                    ayla.Train();
                    Console.WriteLine($"{ayla.Name}: {ayla.Stats.Might} might");
                    Console.WriteLine($"{bram.Name}: {bram.Stats.Might} might");

                    readonly record struct Stats(int Might, int Finesse);

                    class Hero(string name, Stats stats)
                    {
                        public string Name { get; } = name;
                        public Stats Stats { get; private set; } = stats;

                        public void Train()
                        {
                            Stats = Stats with { Might = Stats.Might + 2 };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "An explorer and her exits",
                Prompt = """
                    Write three types, each of the right kind:

                    - `MapPos`, a small value with an int `X` and an int `Y` that never changes;
                    - `Exit`, plain data: a string `Direction` and the ints `Dx` and `Dy` it moves you by;
                    - `Explorer`, who has a name and a position that changes, with a method `Take(Exit exit)` that moves her by the exit's Dx and Dy and prints where she went.

                    Ayla starts at (0, 0). The exits are east (1, 0) and north (0, -1). She takes east, north, then east again:

                    ```text
                    Ayla goes east to MapPos { X = 1, Y = 0 }
                    Ayla goes north to MapPos { X = 1, Y = -1 }
                    Ayla goes east to MapPos { X = 2, Y = -1 }
                    ```
                    """,
                ExpectedOutput = "Ayla goes east to MapPos { X = 1, Y = 0 }\nAyla goes north to MapPos { X = 1, Y = -1 }\nAyla goes east to MapPos { X = 2, Y = -1 }",
                MustContain = ["readonly record struct MapPos(", "record Exit(", "class Explorer", " with {"],
                MustNotContain = ["X = 2"],
                Hint = "In Take, Position = Position with { X = Position.X + exit.Dx, Y = Position.Y + exit.Dy }; then print.",
                Solution = """
                    var ayla = new Explorer("Ayla", new MapPos(0, 0));
                    var east = new Exit("east", 1, 0);
                    var north = new Exit("north", 0, -1);

                    ayla.Take(east);
                    ayla.Take(north);
                    ayla.Take(east);

                    readonly record struct MapPos(int X, int Y);

                    record Exit(string Direction, int Dx, int Dy);

                    class Explorer(string name, MapPos start)
                    {
                        public string Name { get; } = name;
                        public MapPos Position { get; private set; } = start;

                        public void Take(Exit exit)
                        {
                            Position = Position with { X = Position.X + exit.Dx, Y = Position.Y + exit.Dy };
                            Console.WriteLine($"{Name} goes {exit.Direction} to {Position}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Wolves at the mill",
                Prompt = """
                    A quest has two parts. Its definition is plain data, the same for every hero who takes it: an ID, a title, the foe to slay, how many, and the gold it pays. A hero's progress on it has an identity and changes as they play. Write each as the right kind:

                    - `QuestDefinition`, with a string `Id`, a string `Title`, a string `Target`, an int `Needed` and an int `Gold`;
                    - `QuestProgress`, made from a definition, with a read-only `Definition`, a `Count` that only it can change, a computed `IsDone` that's true once Count reaches Needed, a method `Status()` that gives the title and the count, as in `Wolves at the mill: 1/3`, and a method `Record(string slain)`.

                    Record prints `That isn't for this quest.` if what was slain isn't the target. Otherwise it adds 1 to Count and prints the status, and if that finishes the quest, prints `Quest complete! Reward: ` and the gold.

                    The notice board shows `Z01-Q004`, `Wolves at the mill`: slay 3 wolves, for 25 gold. Make the notice, then a progress made from a second definition with the same values, and print whether its definition equals the notice, then its status. Then, until the quest is done, ask `What did you slay?` and record the answer, in lower case; stop early if there's nothing more to read. If the player types `wolf`, `boar`, `wolf` and `wolf`, it prints:

                    ```text
                    Same quest as the notice: True
                    Wolves at the mill: 0/3
                    What did you slay?
                    Wolves at the mill: 1/3
                    What did you slay?
                    That isn't for this quest.
                    What did you slay?
                    Wolves at the mill: 2/3
                    What did you slay?
                    Wolves at the mill: 3/3
                    Quest complete! Reward: 25 gold
                    ```
                    """,
                ExpectedOutput = "Same quest as the notice: True\nWolves at the mill: 0/3\nWhat did you slay?\nWolves at the mill: 1/3\nWhat did you slay?\nThat isn't for this quest.\nWhat did you slay?\nWolves at the mill: 2/3\nWhat did you slay?\nWolves at the mill: 3/3\nQuest complete! Reward: 25 gold",
                Input = ["wolf", "boar", "wolf", "wolf"],
                MustContain = ["record QuestDefinition(", "class QuestProgress", "Console.ReadLine()"],
                MustNotContain = ["1/3", "25 gold"],
                Hint = "The loop is while (!progress.IsDone). Read with ?? \"\" and break when the answer is empty. Record starts with a guard clause for the wrong target.",
                Solution = """
                    var notice = new QuestDefinition("Z01-Q004", "Wolves at the mill", "wolf", 3, 25);
                    var progress = new QuestProgress(new QuestDefinition("Z01-Q004", "Wolves at the mill", "wolf", 3, 25));

                    Console.WriteLine($"Same quest as the notice: {progress.Definition == notice}");
                    Console.WriteLine(progress.Status());

                    while (!progress.IsDone)
                    {
                        Console.WriteLine("What did you slay?");
                        string slain = (Console.ReadLine() ?? "").Trim().ToLower();
                        if (slain == "")
                        {
                            break;
                        }

                        progress.Record(slain);
                    }

                    record QuestDefinition(string Id, string Title, string Target, int Needed, int Gold);

                    class QuestProgress(QuestDefinition definition)
                    {
                        public QuestDefinition Definition { get; } = definition;
                        public int Count { get; private set; }
                        public bool IsDone => Count >= Definition.Needed;

                        public string Status() => $"{Definition.Title}: {Count}/{Definition.Needed}";

                        public void Record(string slain)
                        {
                            if (slain != Definition.Target)
                            {
                                Console.WriteLine("That isn't for this quest.");
                                return;
                            }

                            Count++;
                            Console.WriteLine(Status());
                            if (IsDone)
                            {
                                Console.WriteLine($"Quest complete! Reward: {Definition.Gold} gold");
                            }
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.7.d1",
                Prompt = """
                    Ayla strikes the wolf for 12, so this should print `Grey wolf: 28 health`, but it prints 40. A wolf in a fight has an identity, and here it's written as a struct, so Strike hits a copy. Change the kind of type, and nothing else.
                    """,
                BrokenCode = """
                    var wolf = new Foe("Grey wolf", 40);
                    Strike(wolf, 12);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");

                    void Strike(Foe foe, int damage)
                    {
                        foe.TakeDamage(damage);
                    }

                    struct Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int damage)
                        {
                            Health -= damage;
                        }
                    }
                    """,
                ExpectedOutput = "Grey wolf: 28 health",
                Hint = "A struct parameter gets a copy of the value. Which kind of type passes a reference to the same object instead?",
                Solution = """
                    var wolf = new Foe("Grey wolf", 40);
                    Strike(wolf, 12);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");

                    void Strike(Foe foe, int damage)
                    {
                        foe.TakeDamage(damage);
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int damage)
                        {
                            Health -= damage;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.7.d2",
                Prompt = """
                    Two traders name the same price, so this should print `The traders agree: True`, but it prints False, because Price is a class. A price is a small value of two numbers: rewrite Price as the right kind of type, in one line, keeping its name and its properties.
                    """,
                BrokenCode = """
                    var asked = new Price(3, 50);
                    var offered = new Price(3, 50);
                    Console.WriteLine($"The traders agree: {asked == offered}");

                    class Price(int gold, int silver)
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;
                    }
                    """,
                ExpectedOutput = "The traders agree: True",
                Hint = "A small value that never changes, compared by its values, is a readonly record struct.",
                Solution = """
                    var asked = new Price(3, 50);
                    var offered = new Price(3, 50);
                    Console.WriteLine($"The traders agree: {asked == offered}");

                    readonly record struct Price(int Gold, int Silver);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A hero takes damage in fights, and many parts of the game refer to her. Which kind should Hero be?",
                null,
                ["A class: she has an identity, and everyone should see her change", "A record: she's defined by her values", "A readonly record struct: she's small", "A plain struct, so copies are cheap"],
                0,
                "Something with an identity whose state changes is a class. As a record, two heroes with the same values would be equal; as a struct, damage would go to copies."),
            new QuizQuestion(
                "An item's template has a name, a slot and a price, and two templates with the same values are interchangeable. Which kind fits?",
                null,
                ["A record", "A class", "A plain struct", "An enum"],
                0,
                "Data defined by its values is a record: value equality, a ToString that shows it, and with for changed copies."),
            new QuizQuestion(
                "A map position is two ints that you compare and print. Which kind fits best?",
                null,
                ["A readonly record struct", "A class", "A record class with set properties", "A plain struct with public fields"],
                0,
                "It's a small single value, so a struct; readonly so it never changes; and a record struct so it gets == and ToString for free."),
            new QuizQuestion(
                "What goes wrong when something with an identity, such as a wolf in a pack, is written as a record?",
                null,
                ["Two wolves with the same values are equal, so code can't tell them apart", "Its health can never change, so it can't be hurt", "It can't be put in an array", "Nothing: records and classes behave the same"],
                0,
                "Records compare by value, so == and Array.IndexOf treat two identical wolves as one. A class keeps each wolf itself."),
            new QuizQuestion(
                "Which of these does .NET's advice for structs NOT ask for?",
                null,
                ["That it has methods to change its fields", "That it stands for a single value", "That it's under 16 bytes", "That it never changes"],
                0,
                "The guidelines ask for a single value, under 16 bytes, that never changes and rarely needs boxing. Methods that change it are exactly what to avoid."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.7.c1", "What three questions choose between a class, a record and a record struct?", "Does it have an identity that changes? A class. Is it defined by its values? A record. Is it also a small value of a few numbers? A readonly record struct."),
            new RecapCard("2.12.7.c2", "Why not make everything a record?", "Records compare by value, so two things with an identity, such as two wolves with the same health, would count as one. Things with an identity whose state changes are classes."),
            new RecapCard("2.12.7.c3", "Can the kinds be mixed?", "Yes: a Hero class can hold a MapPos record struct and an Item record. Things that change hold values that don't."),
        ],
    };

    private static LessonContent ProjectTheItemCatalogue() => new()
    {
        LessonId = "2.12.8",
        Concept = """
            **What you'll build:** the start of Emberfall's item catalogue. A big RPG keeps every item in one master table, one row per item template, each with an ID that never changes and is never used for anything else. Your catalogue holds those rows, works out what each item is worth, refuses duplicates, makes upgraded versions, and answers the player's commands.

            It uses the whole unit, and no new C#: a positional record for each row, computed properties in its body, a readonly record struct for prices, value equality to catch a row added twice, with to make upgrades, Deconstruct to print the table and the cards, and a class for the catalogue itself, because the catalogue is the one thing here that changes.

            **The numbers.** Each item has a stat budget: its level × its rarity's multiplier × its slot's weight. Rarity multiplies by 1.0 for common, 1.35 for uncommon, 1.8 for rare and 2.4 for epic. A weapon weighs 1.6, a chest piece 1.2, a head piece 1.0, hands 0.8 and a trinket 0.6. To stay with whole numbers, both are kept as percentages, 100 for 1.0, and the product is divided by 100 × 100 = 10000 at the end. So a level 15 rare weapon has 15 × 180 × 160 / 10000 = 43 to spend. An item's price is 30 silver for each point of its budget, and 100 silver make a gold piece: 43 × 30 = 1290 silver, which is 12 gold and 90 silver.

            **A sample run.** The questions are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `list`, `show it-001`, `upgrade it-003 it-004` twice, `upgrade it-002 it-001`, `upgrade it-001 it-005`, `upgrade it-005 it-006`, `show it-009`, `dance`, `list` and `quit`, it prints:

            ```text
            THE ITEM CATALOGUE
            Added IT-001: Ashwood staff, Rare
            Added IT-002: Wolfhide jerkin, Common
            Added IT-003: Ember circlet, Uncommon
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            ID      Name            Slot    Rarity   Lvl    Price
            IT-001  Ashwood staff   Weapon  Rare      15  12g 90s
            IT-002  Wolfhide jerkin Chest   Common     4   1g 20s
            IT-003  Ember circlet   Head    Uncommon  10   3g 90s
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            IT-001 Ashwood staff
              Rare weapon, level 15
              Budget 43, price 12 gold and 90 silver
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            Added IT-004: Ember circlet, Rare
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            IT-004 is already in the catalogue.
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            IT-001 is taken by Ashwood staff.
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            Added IT-005: Ashwood staff, Epic
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            Ashwood staff is already epic.
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            IT-009: no such item
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            Try list, show IT-001 or upgrade IT-001 IT-004.
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            ID      Name            Slot    Rarity   Lvl    Price
            IT-001  Ashwood staff   Weapon  Rare      15  12g 90s
            IT-002  Wolfhide jerkin Chest   Common     4   1g 20s
            IT-003  Ember circlet   Head    Uncommon  10   3g 90s
            IT-004  Ember circlet   Head    Rare      10   5g 40s
            IT-005  Ashwood staff   Weapon  Epic      15  17g 10s
            Command? (list, show <id>, upgrade <id> <new id> or quit)
            The catalogue holds 5 items.
            ```

            **The plan:**

            1. The row: the Slot and Rarity enums, and a positional record for an item template.
            2. The budget, worked out in the record's body.
            3. Prices: a readonly record struct, Coins.
            4. The catalogue: a class that adds rows, refusing duplicates and taken IDs, and finds them by ID.
            5. The table: every row, unpacked with Deconstruct.
            6. Upgrades: a copy one rarity higher, under a new ID, made with with.
            7. The item card: one row in detail.
            8. The player's commands.

            Steps 1 to 7 test the types with a few lines at the top of the program. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Decide the kinds first.** Before writing any code, list the things in the program and ask lesson 2.12.7's three questions of each. An item template is defined by its values: a record. A price is a small value of two numbers: a readonly record struct. The catalogue has an identity, and changes as rows are added: a class. With the kinds right, much of the code follows, because each kind brings what it needs: the record its == and its with, the record struct its ToString and its ==.

            **Work the numbers by hand.** Before step 2 runs, work out the staff's budget on paper: 15 × 180 × 160 = 432000, and 432000 / 10000 is 43, with the rest dropped by whole-number division. Then its price: 43 × 30 = 1290 silver, 12 gold and 90 silver. If the program disagrees with your sums, one of you is wrong, and finding out which is how bugs get caught.

            **Test the edges.** Step 4 adds a row twice and reuses an ID on purpose, and looks for an ID that isn't there. Step 6 tries to upgrade an epic item and a missing one. Good tests try the cases that should be refused, not only the ones that should work.

            **Rows never change.** If a catalogue's rows could change, every ID would point at something that might not be what it was yesterday. Records with init properties make that impossible: an upgrade is a new row with a new ID, and the old row is still there, exactly as it was. Emberfall's design asks the same of all its master tables: one row per thing, and IDs never reused.

            **The player last.** Step 8 only reads commands and calls the methods that steps 4 to 7 built and tested. The catalogue doesn't know or care where its commands come from.
            """,
        Examples =
        [
            new WorkedExample(
                "The quest board",
                """
                var board = new QuestBoard();
                board.Post(new Quest("Z01-Q004", "Wolves at the mill", 120));
                board.Post(new Quest("Z01-Q005", "The drowned bell", 150));
                board.Post(new Quest("Z01-Q004", "Wolves at the mill", 120));
                board.Show();

                record Quest(string Id, string Title, int Xp);

                class QuestBoard
                {
                    private Quest[] _quests = [];

                    public void Post(Quest quest)
                    {
                        foreach (Quest posted in _quests)
                        {
                            if (posted == quest)
                            {
                                Console.WriteLine($"{quest.Id} is already on the board.");
                                return;
                            }
                        }

                        _quests = [.. _quests, quest];
                    }

                    public void Show()
                    {
                        foreach (var (id, title, xp) in _quests)
                        {
                            Console.WriteLine($"{id}  {title,-20}{xp,4} XP");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Z01-Q004 is already on the board.
                Z01-Q004  Wolves at the mill   120 XP
                Z01-Q005  The drowned bell     150 XP
                ```

                It's the catalogue's shape in miniature. Each quest is a record, so posting the same quest twice is caught with ==, even though the second is a new object. The board is a class, because it changes as quests are posted: `[.. _quests, quest]` makes a new array one longer, and the field then refers to it. Show unpacks each quest in its foreach, and alignment lines up the columns.

                **Try this:** post a quest with a taken ID but a different title, and add a second check in Post that refuses it.
                """),
            new WorkedExample(
                "Hours and minutes",
                """
                Duration[] trips = [Duration.FromMinutes(125), Duration.FromMinutes(45), Duration.FromMinutes(240)];
                foreach (Duration trip in trips)
                {
                    Console.WriteLine(trip);
                }

                Console.WriteLine(Duration.FromMinutes(125) == new Duration(2, 5));

                readonly record struct Duration(int Hours, int Minutes)
                {
                    public static Duration FromMinutes(int minutes) => new(minutes / 60, minutes % 60);

                    public override string ToString() => $"{Hours}h {Minutes:D2}m";
                }
                """,
                """
                This prints:

                ```text
                2h 05m
                0h 45m
                4h 00m
                True
                ```

                A travel time is a small value of two numbers, so it's a readonly record struct. FromMinutes is a static method that makes one from a total, with / and % splitting the minutes into whole hours and what's left. The record struct's own ToString is replaced by a shorter one, `D2` pads the minutes to two digits, and == still compares the values.

                **Try this:** add a static method `FromHours(int hours)`, and check that `Duration.FromHours(2) == Duration.FromMinutes(120)`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 10;
                int budget = level * 135 * 100 / 10000;
                Console.WriteLine(budget);
                """,
                "What does this print?",
                ["13", "13.5", "14", "135000"],
                0,
                "10 × 135 × 100 = 135000, and dividing two ints drops the remainder, so 135000 / 10000 is 13. That's the budget of a level 10 uncommon head piece."),
            new PredictQuestion(
                """
                var row = new ItemTemplate("IT-003", "Ember circlet", Rarity.Uncommon);
                var upgraded = row with { Id = "IT-004", Rarity = Rarity.Rare };
                var again = row with { Id = "IT-004", Rarity = Rarity.Rare };

                Console.WriteLine(row.Rarity);
                Console.WriteLine(upgraded == again);

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                }

                record ItemTemplate(string Id, string Name, Rarity Rarity);
                """,
                "What does this print?",
                ["Uncommon / True", "Rare / True", "Uncommon / False", "Rare / False"],
                0,
                "with leaves the original row as it was, so it's still Uncommon. The two copies are separate objects with the same values, and records compare values, so they're equal. That's how the catalogue spots an upgrade made twice."),
            new PredictQuestion(
                """
                Console.WriteLine(Coins.FromSilver(1710));

                readonly record struct Coins(int Gold, int Silver)
                {
                    public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                    public override string ToString() => $"{Gold}g {Silver}s";
                }
                """,
                "What does this print?",
                ["17g 10s", "1g 710s", "17g 1s", "Coins { Gold = 17, Silver = 10 }"],
                0,
                "1710 / 100 is 17 whole gold pieces, and 1710 % 100 leaves 10 silver. The struct's own ToString replaces the one a record struct would write."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.12.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the row",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The item catalogue`. Declare two enums: `Slot`, with `Weapon`, `Chest`, `Head`, `Hands` and `Trinket`, and `Rarity`, with `Common`, `Uncommon`, `Rare` and `Epic`. Then declare a positional record `ItemTemplate` with a string `Id`, a string `Name`, a Slot `Slot`, a Rarity `Rarity` and an int `Level`.

                    Make the Ashwood staff, `IT-001`, a rare weapon of level 15, and print it. Then make the same row again, as if someone typed it twice, and print whether the two are equal:

                    ```text
                    ItemTemplate { Id = IT-001, Name = Ashwood staff, Slot = Weapon, Rarity = Rare, Level = 15 }
                    Typed twice, same row: True
                    ```
                    """,
                ExpectedOutput = "ItemTemplate { Id = IT-001, Name = Ashwood staff, Slot = Weapon, Rarity = Rare, Level = 15 }\nTyped twice, same row: True",
                MustContain = ["// The item catalogue", "enum Slot", "enum Rarity", "record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)"],
                MustNotContain = ["Id = IT", "True"],
                Hint = "Enums and records go below the statements, enums first. Print the record itself to see its ToString, and compare the two rows with ==.",
                Solution = """
                    // The item catalogue
                    var staff = new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15);
                    var typedAgain = new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15);

                    Console.WriteLine(staff);
                    Console.WriteLine($"Typed twice, same row: {staff == typedAgain}");

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level);
                    """,
            },
            new Exercise
            {
                Id = "2.12.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the budget",
                Prompt = """
                    Every item has a stat budget: its level × its rarity's multiplier × its slot's weight, kept as whole-number percentages and divided by 10000 at the end. Give the record a body with two private methods, `RarityPercent()` and `SlotPercent()`. Each is a switch expression over the record's own Rarity or Slot, with an arm for every value and a `_` arm last that gives 100:

                    - Rarity: common 100, uncommon 135, rare 180, epic 240.
                    - Slot: weapon 160, chest 120, head 100, hands 80, trinket 60.

                    Then add a computed property `Budget`: Level × RarityPercent() × SlotPercent() / 10000. Replace the lines at the top with a test: make the staff and the Wolfhide jerkin, `IT-002`, a common chest piece of level 4, and print each one's budget:

                    ```text
                    Ashwood staff: 43 to spend
                    Wolfhide jerkin: 4 to spend
                    ```
                    """,
                StarterCode = """
                    // The item catalogue
                    var staff = new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15);
                    var typedAgain = new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15);

                    Console.WriteLine(staff);
                    Console.WriteLine($"Typed twice, same row: {staff == typedAgain}");

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level);
                    """,
                ExpectedOutput = "Ashwood staff: 43 to spend\nWolfhide jerkin: 4 to spend",
                MustContain = ["public int Budget =>", "Rarity switch", "Slot switch"],
                MustNotContain = ["43"],
                Hint = "Inside the record's body, Rarity and Slot are its own properties, so `Rarity switch { Rarity.Common => 100, ... }` works. Budget is computed, so write it with =>, and multiply before dividing.",
                Solution = """
                    // The item catalogue
                    var staff = new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15);
                    var jerkin = new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4);

                    Console.WriteLine($"{staff.Name}: {staff.Budget} to spend");
                    Console.WriteLine($"{jerkin.Name}: {jerkin.Budget} to spend");

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: prices",
                Prompt = """
                    A price is a small value of two numbers, so add a readonly record struct `Coins` with an int `Gold` and an int `Silver`. Give it a static method `FromSilver(int silver)` that makes a Coins from an amount of silver, with 100 silver to the gold piece, and override its ToString so a price prints as `12g 90s`.

                    Then give ItemTemplate a computed property `Price`: 30 silver for every point of its budget, as Coins. Test it: print both items' prices, then make a Coins of 12 gold and 90 silver by hand, `asking`, and print it with whether the staff's price equals it:

                    ```text
                    Ashwood staff: 12g 90s
                    Wolfhide jerkin: 1g 20s
                    Asking 12g 90s: True
                    ```
                    """,
                StarterCode = """
                    // The item catalogue
                    var staff = new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15);
                    var jerkin = new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4);

                    Console.WriteLine($"{staff.Name}: {staff.Budget} to spend");
                    Console.WriteLine($"{jerkin.Name}: {jerkin.Budget} to spend");

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }
                    """,
                ExpectedOutput = "Ashwood staff: 12g 90s\nWolfhide jerkin: 1g 20s\nAsking 12g 90s: True",
                MustContain = ["readonly record struct Coins(int Gold, int Silver)", "public Coins Price =>", "public override string ToString()"],
                MustNotContain = ["12g", "1g 20s"],
                Hint = "FromSilver can use new(...) with silver / 100 and silver % 100. ToString is `public override string ToString() => ...`. Price reads Budget, so it's always up to date.",
                Solution = """
                    // The item catalogue
                    var staff = new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15);
                    var jerkin = new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4);
                    var asking = new Coins(12, 90);

                    Console.WriteLine($"{staff.Name}: {staff.Price}");
                    Console.WriteLine($"{jerkin.Name}: {jerkin.Price}");
                    Console.WriteLine($"Asking {asking}: {staff.Price == asking}");

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.8.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the catalogue",
                Prompt = """
                    The catalogue has an identity, and it changes as rows are added, so it's a class. Write `class Catalogue` with the rows in a private array, `private ItemTemplate[] _rows = [];`, a read-only property `Count` that gives how many rows there are, and two methods:

                    - `Add(ItemTemplate row)` goes through the rows. If one equals the new row, it prints `IT-001 is already in the catalogue.`, with the new row's ID, and stops. If one has the same ID, it prints `IT-002 is taken by Wolfhide jerkin.`, with the existing row's name, and stops. Otherwise it adds the row with `_rows = [.. _rows, row];` and prints `Added `, the ID, a colon, the name, a comma and the rarity.
                    - `Find(string id)` hands back the row with that ID, or null if there isn't one, so its return type is `ItemTemplate?`.

                    Replace the test at the top: add the staff and the jerkin, then the staff again, then an Ember circlet (a level 10 uncommon head piece) under the jerkin's ID, IT-002. Then write a local function `Look(string id)` that prints `Found `, the ID, a colon and the name, or that there's no such item, use it for IT-002 and IT-009, and print the number of rows:

                    ```text
                    Added IT-001: Ashwood staff, Rare
                    Added IT-002: Wolfhide jerkin, Common
                    IT-001 is already in the catalogue.
                    IT-002 is taken by Wolfhide jerkin.
                    Found IT-002: Wolfhide jerkin
                    IT-009: no such item
                    Rows: 2
                    ```
                    """,
                StarterCode = """
                    // The item catalogue
                    var staff = new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15);
                    var jerkin = new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4);
                    var asking = new Coins(12, 90);

                    Console.WriteLine($"{staff.Name}: {staff.Price}");
                    Console.WriteLine($"{jerkin.Name}: {jerkin.Price}");
                    Console.WriteLine($"Asking {asking}: {staff.Price == asking}");

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }
                    """,
                ExpectedOutput = "Added IT-001: Ashwood staff, Rare\nAdded IT-002: Wolfhide jerkin, Common\nIT-001 is already in the catalogue.\nIT-002 is taken by Wolfhide jerkin.\nFound IT-002: Wolfhide jerkin\nIT-009: no such item\nRows: 2",
                MustContain = ["class Catalogue", "_rows = [.. _rows, row];", "ItemTemplate? Find(string id)", "void Look(string id)"],
                MustNotContain = ["Rows: 2", "is taken by Wolfhide"],
                Hint = "In Add, check for an equal row before checking the ID, so a row added twice gets the right message. Find is a foreach with an early return, and return null at the end.",
                Solution = """
                    // The item catalogue
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4));
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Ember circlet", Slot.Head, Rarity.Uncommon, 10));

                    Look("IT-002");
                    Look("IT-009");
                    Console.WriteLine($"Rows: {catalogue.Count}");

                    void Look(string id)
                    {
                        ItemTemplate? row = catalogue.Find(id);
                        Console.WriteLine(row is null ? $"{id}: no such item" : $"Found {id}: {row.Name}");
                    }

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public int Count => _rows.Length;

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}, {row.Rarity}");
                        }

                        public ItemTemplate? Find(string id)
                        {
                            foreach (ItemTemplate row in _rows)
                            {
                                if (row.Id == id)
                                {
                                    return row;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the table",
                Prompt = """
                    Add a method `Show()` to Catalogue that prints the table: first the header `ID      Name            Slot    Rarity   Lvl    Price`, then a line for each row. Unpack each row with `var (id, name, slot, rarity, level) = row;`, and line the columns up with alignment: `{id,-8}{name,-16}{slot,-8}{rarity,-9}{level,3}{row.Price,9}`.

                    Replace the test at the top: add three rows, the staff, the jerkin, and the Ember circlet as `IT-003`, then show the table:

                    ```text
                    Added IT-001: Ashwood staff, Rare
                    Added IT-002: Wolfhide jerkin, Common
                    Added IT-003: Ember circlet, Uncommon
                    ID      Name            Slot    Rarity   Lvl    Price
                    IT-001  Ashwood staff   Weapon  Rare      15  12g 90s
                    IT-002  Wolfhide jerkin Chest   Common     4   1g 20s
                    IT-003  Ember circlet   Head    Uncommon  10   3g 90s
                    ```
                    """,
                StarterCode = """
                    // The item catalogue
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4));
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Ember circlet", Slot.Head, Rarity.Uncommon, 10));

                    Look("IT-002");
                    Look("IT-009");
                    Console.WriteLine($"Rows: {catalogue.Count}");

                    void Look(string id)
                    {
                        ItemTemplate? row = catalogue.Find(id);
                        Console.WriteLine(row is null ? $"{id}: no such item" : $"Found {id}: {row.Name}");
                    }

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public int Count => _rows.Length;

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}, {row.Rarity}");
                        }

                        public ItemTemplate? Find(string id)
                        {
                            foreach (ItemTemplate row in _rows)
                            {
                                if (row.Id == id)
                                {
                                    return row;
                                }
                            }

                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "Added IT-001: Ashwood staff, Rare\nAdded IT-002: Wolfhide jerkin, Common\nAdded IT-003: Ember circlet, Uncommon\nID      Name            Slot    Rarity   Lvl    Price\nIT-001  Ashwood staff   Weapon  Rare      15  12g 90s\nIT-002  Wolfhide jerkin Chest   Common     4   1g 20s\nIT-003  Ember circlet   Head    Uncommon  10   3g 90s",
                MustContain = ["public void Show()", "var (id, name, slot, rarity, level) = row;"],
                MustNotContain = ["IT-001  Ashwood"],
                Hint = "Show prints the header once, then loops over _rows. Alignment pads each value: a minus sign pads on the right, so text lines up on the left.",
                Solution = """
                    // The item catalogue
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4));
                    catalogue.Add(new ItemTemplate("IT-003", "Ember circlet", Slot.Head, Rarity.Uncommon, 10));
                    catalogue.Show();

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public int Count => _rows.Length;

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}, {row.Rarity}");
                        }

                        public ItemTemplate? Find(string id)
                        {
                            foreach (ItemTemplate row in _rows)
                            {
                                if (row.Id == id)
                                {
                                    return row;
                                }
                            }

                            return null;
                        }

                        public void Show()
                        {
                            Console.WriteLine("ID      Name            Slot    Rarity   Lvl    Price");
                            foreach (ItemTemplate row in _rows)
                            {
                                var (id, name, slot, rarity, level) = row;
                                Console.WriteLine($"{id,-8}{name,-16}{slot,-8}{rarity,-9}{level,3}{row.Price,9}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: upgrades",
                Prompt = """
                    An upgrade is a new row: the same item one rarity higher, under a new ID, while the old row stays exactly as it was. Add `Upgrade(string id, string newId)` to Catalogue. It finds the row with Find. If there's none, it prints `IT-009: no such item`, with the ID. If the row is already epic, it prints `Ashwood staff is already epic.`, with its name. Otherwise it adds a copy made with with: the new ID, and the next rarity up, `(Rarity)((int)row.Rarity + 1)`. Add's own checks then catch a copy that's already there, or an ID that's taken.

                    Keep the three rows at the top, then upgrade IT-003 to IT-004 twice, IT-002 to IT-001, IT-001 to IT-005, IT-005 to IT-006 and IT-009 to IT-010, and show the table:

                    ```text
                    Added IT-001: Ashwood staff, Rare
                    Added IT-002: Wolfhide jerkin, Common
                    Added IT-003: Ember circlet, Uncommon
                    Added IT-004: Ember circlet, Rare
                    IT-004 is already in the catalogue.
                    IT-001 is taken by Ashwood staff.
                    Added IT-005: Ashwood staff, Epic
                    Ashwood staff is already epic.
                    IT-009: no such item
                    ID      Name            Slot    Rarity   Lvl    Price
                    IT-001  Ashwood staff   Weapon  Rare      15  12g 90s
                    IT-002  Wolfhide jerkin Chest   Common     4   1g 20s
                    IT-003  Ember circlet   Head    Uncommon  10   3g 90s
                    IT-004  Ember circlet   Head    Rare      10   5g 40s
                    IT-005  Ashwood staff   Weapon  Epic      15  17g 10s
                    ```
                    """,
                StarterCode = """
                    // The item catalogue
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4));
                    catalogue.Add(new ItemTemplate("IT-003", "Ember circlet", Slot.Head, Rarity.Uncommon, 10));
                    catalogue.Show();

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public int Count => _rows.Length;

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}, {row.Rarity}");
                        }

                        public ItemTemplate? Find(string id)
                        {
                            foreach (ItemTemplate row in _rows)
                            {
                                if (row.Id == id)
                                {
                                    return row;
                                }
                            }

                            return null;
                        }

                        public void Show()
                        {
                            Console.WriteLine("ID      Name            Slot    Rarity   Lvl    Price");
                            foreach (ItemTemplate row in _rows)
                            {
                                var (id, name, slot, rarity, level) = row;
                                Console.WriteLine($"{id,-8}{name,-16}{slot,-8}{rarity,-9}{level,3}{row.Price,9}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Added IT-001: Ashwood staff, Rare\nAdded IT-002: Wolfhide jerkin, Common\nAdded IT-003: Ember circlet, Uncommon\nAdded IT-004: Ember circlet, Rare\nIT-004 is already in the catalogue.\nIT-001 is taken by Ashwood staff.\nAdded IT-005: Ashwood staff, Epic\nAshwood staff is already epic.\nIT-009: no such item\nID      Name            Slot    Rarity   Lvl    Price\nIT-001  Ashwood staff   Weapon  Rare      15  12g 90s\nIT-002  Wolfhide jerkin Chest   Common     4   1g 20s\nIT-003  Ember circlet   Head    Uncommon  10   3g 90s\nIT-004  Ember circlet   Head    Rare      10   5g 40s\nIT-005  Ashwood staff   Weapon  Epic      15  17g 10s",
                MustContain = ["public void Upgrade(string id, string newId)", "row with { Id = newId"],
                MustNotContain = ["Ashwood staff is already", "Added IT-004"],
                Hint = "Start Upgrade with two guard clauses, one for a missing row and one for an epic one. The copy is row with { ... }, handed straight to Add.",
                Solution = """
                    // The item catalogue
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4));
                    catalogue.Add(new ItemTemplate("IT-003", "Ember circlet", Slot.Head, Rarity.Uncommon, 10));

                    catalogue.Upgrade("IT-003", "IT-004");
                    catalogue.Upgrade("IT-003", "IT-004");
                    catalogue.Upgrade("IT-002", "IT-001");
                    catalogue.Upgrade("IT-001", "IT-005");
                    catalogue.Upgrade("IT-005", "IT-006");
                    catalogue.Upgrade("IT-009", "IT-010");
                    catalogue.Show();

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public int Count => _rows.Length;

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}, {row.Rarity}");
                        }

                        public ItemTemplate? Find(string id)
                        {
                            foreach (ItemTemplate row in _rows)
                            {
                                if (row.Id == id)
                                {
                                    return row;
                                }
                            }

                            return null;
                        }

                        public void Show()
                        {
                            Console.WriteLine("ID      Name            Slot    Rarity   Lvl    Price");
                            foreach (ItemTemplate row in _rows)
                            {
                                var (id, name, slot, rarity, level) = row;
                                Console.WriteLine($"{id,-8}{name,-16}{slot,-8}{rarity,-9}{level,3}{row.Price,9}");
                            }
                        }

                        public void Upgrade(string id, string newId)
                        {
                            ItemTemplate? row = Find(id);
                            if (row is null)
                            {
                                Console.WriteLine($"{id}: no such item");
                                return;
                            }

                            if (row.Rarity == Rarity.Epic)
                            {
                                Console.WriteLine($"{row.Name} is already epic.");
                                return;
                            }

                            Add(row with { Id = newId, Rarity = (Rarity)((int)row.Rarity + 1) });
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the item card",
                Prompt = """
                    Add `ShowCard(string id)` to Catalogue, for one item in detail. If there's no row with that ID, it prints `IT-009: no such item`, with the ID. Otherwise it unpacks the row, skipping the ID with `_`, unpacks its price with `var (gold, silver) = row.Price;`, and prints three lines: the ID and the name; two spaces, the rarity, the slot in lower case, a comma and the level; and two spaces, the budget and the price in words.

                    Keep the three rows at the top, and replace the upgrades and the table with cards for IT-001, IT-002 and IT-009:

                    ```text
                    Added IT-001: Ashwood staff, Rare
                    Added IT-002: Wolfhide jerkin, Common
                    Added IT-003: Ember circlet, Uncommon
                    IT-001 Ashwood staff
                      Rare weapon, level 15
                      Budget 43, price 12 gold and 90 silver
                    IT-002 Wolfhide jerkin
                      Common chest, level 4
                      Budget 4, price 1 gold and 20 silver
                    IT-009: no such item
                    ```
                    """,
                StarterCode = """
                    // The item catalogue
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4));
                    catalogue.Add(new ItemTemplate("IT-003", "Ember circlet", Slot.Head, Rarity.Uncommon, 10));

                    catalogue.Upgrade("IT-003", "IT-004");
                    catalogue.Upgrade("IT-003", "IT-004");
                    catalogue.Upgrade("IT-002", "IT-001");
                    catalogue.Upgrade("IT-001", "IT-005");
                    catalogue.Upgrade("IT-005", "IT-006");
                    catalogue.Upgrade("IT-009", "IT-010");
                    catalogue.Show();

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public int Count => _rows.Length;

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}, {row.Rarity}");
                        }

                        public ItemTemplate? Find(string id)
                        {
                            foreach (ItemTemplate row in _rows)
                            {
                                if (row.Id == id)
                                {
                                    return row;
                                }
                            }

                            return null;
                        }

                        public void Show()
                        {
                            Console.WriteLine("ID      Name            Slot    Rarity   Lvl    Price");
                            foreach (ItemTemplate row in _rows)
                            {
                                var (id, name, slot, rarity, level) = row;
                                Console.WriteLine($"{id,-8}{name,-16}{slot,-8}{rarity,-9}{level,3}{row.Price,9}");
                            }
                        }

                        public void Upgrade(string id, string newId)
                        {
                            ItemTemplate? row = Find(id);
                            if (row is null)
                            {
                                Console.WriteLine($"{id}: no such item");
                                return;
                            }

                            if (row.Rarity == Rarity.Epic)
                            {
                                Console.WriteLine($"{row.Name} is already epic.");
                                return;
                            }

                            Add(row with { Id = newId, Rarity = (Rarity)((int)row.Rarity + 1) });
                        }
                    }
                    """,
                ExpectedOutput = "Added IT-001: Ashwood staff, Rare\nAdded IT-002: Wolfhide jerkin, Common\nAdded IT-003: Ember circlet, Uncommon\nIT-001 Ashwood staff\n  Rare weapon, level 15\n  Budget 43, price 12 gold and 90 silver\nIT-002 Wolfhide jerkin\n  Common chest, level 4\n  Budget 4, price 1 gold and 20 silver\nIT-009: no such item",
                MustContain = ["public void ShowCard(string id)", "var (gold, silver) = row.Price;"],
                MustNotContain = ["Rare weapon", "90 silver"],
                Hint = "ShowCard starts like Upgrade, with a guard clause for a missing row. slot.ToString().ToLower() gives the slot in lower case.",
                Solution = """
                    // The item catalogue
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4));
                    catalogue.Add(new ItemTemplate("IT-003", "Ember circlet", Slot.Head, Rarity.Uncommon, 10));

                    catalogue.ShowCard("IT-001");
                    catalogue.ShowCard("IT-002");
                    catalogue.ShowCard("IT-009");

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public int Count => _rows.Length;

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}, {row.Rarity}");
                        }

                        public ItemTemplate? Find(string id)
                        {
                            foreach (ItemTemplate row in _rows)
                            {
                                if (row.Id == id)
                                {
                                    return row;
                                }
                            }

                            return null;
                        }

                        public void Show()
                        {
                            Console.WriteLine("ID      Name            Slot    Rarity   Lvl    Price");
                            foreach (ItemTemplate row in _rows)
                            {
                                var (id, name, slot, rarity, level) = row;
                                Console.WriteLine($"{id,-8}{name,-16}{slot,-8}{rarity,-9}{level,3}{row.Price,9}");
                            }
                        }

                        public void Upgrade(string id, string newId)
                        {
                            ItemTemplate? row = Find(id);
                            if (row is null)
                            {
                                Console.WriteLine($"{id}: no such item");
                                return;
                            }

                            if (row.Rarity == Rarity.Epic)
                            {
                                Console.WriteLine($"{row.Name} is already epic.");
                                return;
                            }

                            Add(row with { Id = newId, Rarity = (Rarity)((int)row.Rarity + 1) });
                        }

                        public void ShowCard(string id)
                        {
                            ItemTemplate? row = Find(id);
                            if (row is null)
                            {
                                Console.WriteLine($"{id}: no such item");
                                return;
                            }

                            var (_, name, slot, rarity, level) = row;
                            var (gold, silver) = row.Price;
                            Console.WriteLine($"{id} {name}");
                            Console.WriteLine($"  {rarity} {slot.ToString().ToLower()}, level {level}");
                            Console.WriteLine($"  Budget {row.Budget}, price {gold} gold and {silver} silver");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.12.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player's commands",
                Prompt = """
                    Now the player. Replace the lines at the top that come after adding the three rows, and print `THE ITEM CATALOGUE` before the rows are added. Then keep asking `Command? (list, show <id>, upgrade <id> <new id> or quit)` until the player types `quit`, reading `quit` if there's nothing more to read. Split each answer at its spaces:

                    - `list` shows the table;
                    - `show` and an ID shows that item's card;
                    - `upgrade` and two IDs upgrades the first into the second;
                    - anything else prints `Try list, show IT-001 or upgrade IT-001 IT-004.`.

                    Put each ID in upper case before using it, so `it-001` works too. At the end, print how many items the catalogue holds. If the player types `list`, `show it-001`, `upgrade it-003 it-004` twice, `upgrade it-002 it-001`, `upgrade it-001 it-005`, `upgrade it-005 it-006`, `show it-009`, `dance`, `list` and `quit`, it prints:

                    ```text
                    THE ITEM CATALOGUE
                    Added IT-001: Ashwood staff, Rare
                    Added IT-002: Wolfhide jerkin, Common
                    Added IT-003: Ember circlet, Uncommon
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    ID      Name            Slot    Rarity   Lvl    Price
                    IT-001  Ashwood staff   Weapon  Rare      15  12g 90s
                    IT-002  Wolfhide jerkin Chest   Common     4   1g 20s
                    IT-003  Ember circlet   Head    Uncommon  10   3g 90s
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    IT-001 Ashwood staff
                      Rare weapon, level 15
                      Budget 43, price 12 gold and 90 silver
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    Added IT-004: Ember circlet, Rare
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    IT-004 is already in the catalogue.
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    IT-001 is taken by Ashwood staff.
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    Added IT-005: Ashwood staff, Epic
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    Ashwood staff is already epic.
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    IT-009: no such item
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    Try list, show IT-001 or upgrade IT-001 IT-004.
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    ID      Name            Slot    Rarity   Lvl    Price
                    IT-001  Ashwood staff   Weapon  Rare      15  12g 90s
                    IT-002  Wolfhide jerkin Chest   Common     4   1g 20s
                    IT-003  Ember circlet   Head    Uncommon  10   3g 90s
                    IT-004  Ember circlet   Head    Rare      10   5g 40s
                    IT-005  Ashwood staff   Weapon  Epic      15  17g 10s
                    Command? (list, show <id>, upgrade <id> <new id> or quit)
                    The catalogue holds 5 items.
                    ```
                    """,
                StarterCode = """
                    // The item catalogue
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4));
                    catalogue.Add(new ItemTemplate("IT-003", "Ember circlet", Slot.Head, Rarity.Uncommon, 10));

                    catalogue.ShowCard("IT-001");
                    catalogue.ShowCard("IT-002");
                    catalogue.ShowCard("IT-009");

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public int Count => _rows.Length;

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}, {row.Rarity}");
                        }

                        public ItemTemplate? Find(string id)
                        {
                            foreach (ItemTemplate row in _rows)
                            {
                                if (row.Id == id)
                                {
                                    return row;
                                }
                            }

                            return null;
                        }

                        public void Show()
                        {
                            Console.WriteLine("ID      Name            Slot    Rarity   Lvl    Price");
                            foreach (ItemTemplate row in _rows)
                            {
                                var (id, name, slot, rarity, level) = row;
                                Console.WriteLine($"{id,-8}{name,-16}{slot,-8}{rarity,-9}{level,3}{row.Price,9}");
                            }
                        }

                        public void Upgrade(string id, string newId)
                        {
                            ItemTemplate? row = Find(id);
                            if (row is null)
                            {
                                Console.WriteLine($"{id}: no such item");
                                return;
                            }

                            if (row.Rarity == Rarity.Epic)
                            {
                                Console.WriteLine($"{row.Name} is already epic.");
                                return;
                            }

                            Add(row with { Id = newId, Rarity = (Rarity)((int)row.Rarity + 1) });
                        }

                        public void ShowCard(string id)
                        {
                            ItemTemplate? row = Find(id);
                            if (row is null)
                            {
                                Console.WriteLine($"{id}: no such item");
                                return;
                            }

                            var (_, name, slot, rarity, level) = row;
                            var (gold, silver) = row.Price;
                            Console.WriteLine($"{id} {name}");
                            Console.WriteLine($"  {rarity} {slot.ToString().ToLower()}, level {level}");
                            Console.WriteLine($"  Budget {row.Budget}, price {gold} gold and {silver} silver");
                        }
                    }
                    """,
                ExpectedOutput = "THE ITEM CATALOGUE\nAdded IT-001: Ashwood staff, Rare\nAdded IT-002: Wolfhide jerkin, Common\nAdded IT-003: Ember circlet, Uncommon\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nID      Name            Slot    Rarity   Lvl    Price\nIT-001  Ashwood staff   Weapon  Rare      15  12g 90s\nIT-002  Wolfhide jerkin Chest   Common     4   1g 20s\nIT-003  Ember circlet   Head    Uncommon  10   3g 90s\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nIT-001 Ashwood staff\n  Rare weapon, level 15\n  Budget 43, price 12 gold and 90 silver\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nAdded IT-004: Ember circlet, Rare\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nIT-004 is already in the catalogue.\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nIT-001 is taken by Ashwood staff.\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nAdded IT-005: Ashwood staff, Epic\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nAshwood staff is already epic.\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nIT-009: no such item\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nTry list, show IT-001 or upgrade IT-001 IT-004.\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nID      Name            Slot    Rarity   Lvl    Price\nIT-001  Ashwood staff   Weapon  Rare      15  12g 90s\nIT-002  Wolfhide jerkin Chest   Common     4   1g 20s\nIT-003  Ember circlet   Head    Uncommon  10   3g 90s\nIT-004  Ember circlet   Head    Rare      10   5g 40s\nIT-005  Ashwood staff   Weapon  Epic      15  17g 10s\nCommand? (list, show <id>, upgrade <id> <new id> or quit)\nThe catalogue holds 5 items.",
                Input = ["list", "show it-001", "upgrade it-003 it-004", "upgrade it-003 it-004", "upgrade it-002 it-001", "upgrade it-001 it-005", "upgrade it-005 it-006", "show it-009", "dance", "list", "quit"],
                MustContain = ["Console.ReadLine()", "Split(' ')", "catalogue.Upgrade(", "catalogue.ShowCard("],
                MustNotContain = ["holds 5"],
                Hint = "Split(' ') gives the words; words[0] is the command, and words.Length says how many words there were. Check the length too, so `show` on its own doesn't read past the end.",
                Solution = """
                    // The item catalogue
                    Console.WriteLine("THE ITEM CATALOGUE");
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", Slot.Weapon, Rarity.Rare, 15));
                    catalogue.Add(new ItemTemplate("IT-002", "Wolfhide jerkin", Slot.Chest, Rarity.Common, 4));
                    catalogue.Add(new ItemTemplate("IT-003", "Ember circlet", Slot.Head, Rarity.Uncommon, 10));

                    while (true)
                    {
                        Console.WriteLine("Command? (list, show <id>, upgrade <id> <new id> or quit)");
                        string[] words = (Console.ReadLine() ?? "quit").Trim().Split(' ');
                        string command = words[0].ToLower();
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "list" && words.Length == 1)
                        {
                            catalogue.Show();
                        }
                        else if (command == "show" && words.Length == 2)
                        {
                            catalogue.ShowCard(words[1].ToUpper());
                        }
                        else if (command == "upgrade" && words.Length == 3)
                        {
                            catalogue.Upgrade(words[1].ToUpper(), words[2].ToUpper());
                        }
                        else
                        {
                            Console.WriteLine("Try list, show IT-001 or upgrade IT-001 IT-004.");
                        }
                    }

                    Console.WriteLine($"The catalogue holds {catalogue.Count} items.");

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }

                    record ItemTemplate(string Id, string Name, Slot Slot, Rarity Rarity, int Level)
                    {
                        public int Budget => Level * RarityPercent() * SlotPercent() / 10000;
                        public Coins Price => Coins.FromSilver(Budget * 30);

                        private int RarityPercent() => Rarity switch
                        {
                            Rarity.Common => 100,
                            Rarity.Uncommon => 135,
                            Rarity.Rare => 180,
                            Rarity.Epic => 240,
                            _ => 100,
                        };

                        private int SlotPercent() => Slot switch
                        {
                            Slot.Weapon => 160,
                            Slot.Chest => 120,
                            Slot.Head => 100,
                            Slot.Hands => 80,
                            Slot.Trinket => 60,
                            _ => 100,
                        };
                    }

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public int Count => _rows.Length;

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}, {row.Rarity}");
                        }

                        public ItemTemplate? Find(string id)
                        {
                            foreach (ItemTemplate row in _rows)
                            {
                                if (row.Id == id)
                                {
                                    return row;
                                }
                            }

                            return null;
                        }

                        public void Show()
                        {
                            Console.WriteLine("ID      Name            Slot    Rarity   Lvl    Price");
                            foreach (ItemTemplate row in _rows)
                            {
                                var (id, name, slot, rarity, level) = row;
                                Console.WriteLine($"{id,-8}{name,-16}{slot,-8}{rarity,-9}{level,3}{row.Price,9}");
                            }
                        }

                        public void Upgrade(string id, string newId)
                        {
                            ItemTemplate? row = Find(id);
                            if (row is null)
                            {
                                Console.WriteLine($"{id}: no such item");
                                return;
                            }

                            if (row.Rarity == Rarity.Epic)
                            {
                                Console.WriteLine($"{row.Name} is already epic.");
                                return;
                            }

                            Add(row with { Id = newId, Rarity = (Rarity)((int)row.Rarity + 1) });
                        }

                        public void ShowCard(string id)
                        {
                            ItemTemplate? row = Find(id);
                            if (row is null)
                            {
                                Console.WriteLine($"{id}: no such item");
                                return;
                            }

                            var (_, name, slot, rarity, level) = row;
                            var (gold, silver) = row.Price;
                            Console.WriteLine($"{id} {name}");
                            Console.WriteLine($"  {rarity} {slot.ToString().ToLower()}, level {level}");
                            Console.WriteLine($"  Budget {row.Budget}, price {gold} gold and {silver} silver");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.12.8.d1",
                Prompt = """
                    The second Add is the same row again, so it should be reported as already in the catalogue. The third has the staff's ID but a different item, so its ID is taken. This should print the lines below, but the second line says `IT-001 is taken by Ashwood staff.` instead. Fix Add.

                    ```text
                    Added IT-001: Ashwood staff
                    IT-001 is already in the catalogue.
                    IT-001 is taken by Ashwood staff.
                    ```
                    """,
                BrokenCode = """
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", 15));
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", 15));
                    catalogue.Add(new ItemTemplate("IT-001", "Bone wand", 12));

                    record ItemTemplate(string Id, string Name, int Level);

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }

                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}");
                        }
                    }
                    """,
                ExpectedOutput = "Added IT-001: Ashwood staff\nIT-001 is already in the catalogue.\nIT-001 is taken by Ashwood staff.",
                Hint = "A row that equals an existing one also has the same ID. Which check has to come first for the equal row to get its own message?",
                Solution = """
                    var catalogue = new Catalogue();
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", 15));
                    catalogue.Add(new ItemTemplate("IT-001", "Ashwood staff", 15));
                    catalogue.Add(new ItemTemplate("IT-001", "Bone wand", 12));

                    record ItemTemplate(string Id, string Name, int Level);

                    class Catalogue
                    {
                        private ItemTemplate[] _rows = [];

                        public void Add(ItemTemplate row)
                        {
                            foreach (ItemTemplate existing in _rows)
                            {
                                if (existing == row)
                                {
                                    Console.WriteLine($"{row.Id} is already in the catalogue.");
                                    return;
                                }

                                if (existing.Id == row.Id)
                                {
                                    Console.WriteLine($"{row.Id} is taken by {existing.Name}.");
                                    return;
                                }
                            }

                            _rows = [.. _rows, row];
                            Console.WriteLine($"Added {row.Id}: {row.Name}");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.12.8.d2",
                Prompt = """
                    The staff costs 1290 silver, so this should print `Ashwood staff: 12g 90s`, but it prints `Ashwood staff: 90g 12s`. Fix FromSilver.
                    """,
                BrokenCode = """
                    var staff = Coins.FromSilver(1290);
                    Console.WriteLine($"Ashwood staff: {staff}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver % 100, silver / 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
                ExpectedOutput = "Ashwood staff: 12g 90s",
                Hint = "new(...) passes values to the record struct's constructor by position, in the order of its brackets: Gold first, then Silver. Which sum gives the gold?",
                Solution = """
                    var staff = Coins.FromSilver(1290);
                    Console.WriteLine($"Ashwood staff: {staff}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public static Coins FromSilver(int silver) => new(silver / 100, silver % 100);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is ItemTemplate a record?",
                null,
                ["It's data defined by its values, so two rows with the same values should be equal, and a row should never change", "Records are the only types that can have IDs", "A class can't hold enums", "Records run faster than classes"],
                0,
                "An item template is a fact in a table. Value equality catches the same row added twice, and init properties keep every row as it was."),
            new QuizQuestion(
                "Why is Catalogue a class, not a record?",
                null,
                ["It has an identity and changes as rows are added", "Records can't hold arrays", "Records can't have methods", "Only classes can be made with new"],
                0,
                "There's one catalogue, and every part of the program should see the rows added to it. That's an identity whose state changes: a class."),
            new QuizQuestion(
                "Why is Coins a readonly record struct?",
                null,
                ["It's a small value of two numbers that never changes, and it gets == and Deconstruct for free", "Prices must be kept on the heap", "Only structs can override ToString", "A record class can't hold ints"],
                0,
                "Coins fits all of .NET's advice for structs: one value, two ints, never changing. As a record struct it compares and unpacks without extra code."),
            new QuizQuestion(
                "After Upgrade adds a copy one rarity higher, what has happened to the original row?",
                null,
                ["Nothing: with made a new row, and the original is still in the catalogue as it was", "It has been upgraded too, because records are reference types", "It has been removed and replaced by the copy", "Its ID has changed to the new one"],
                0,
                "with always makes a new record. The old row keeps its ID and rarity, and the copy is added under a new ID."),
            new QuizQuestion(
                "How does Add catch the same upgrade made twice?",
                null,
                ["The second copy equals the row the first one added, and == on records compares values", "It compares the copies' hash codes by hand", "It can't: two copies are two different objects", "It checks whether the names are equal"],
                0,
                "Both copies have the same ID, name, slot, rarity and level, so == says they're equal, even though they're separate objects."),
        ],
        RecapCards =
        [
            new RecapCard("2.12.8.c1", "In a data table such as an item catalogue, which kind is each part?", "Each row is a record, small values such as prices are readonly record structs, and the table that changes as rows are added is a class."),
            new RecapCard("2.12.8.c2", "How do you add an element to an array kept in a field?", "Make a new array one longer with a spread, and store it back: _rows = [.. _rows, row];."),
            new RecapCard("2.12.8.c3", "How does a catalogue make an upgraded item without changing the old one?", "With with: row with { Id = newId, Rarity = ... } is a new row, and the original stays as it was."),
        ],
    };
}
