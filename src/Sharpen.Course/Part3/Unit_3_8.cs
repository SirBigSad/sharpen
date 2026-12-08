namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.8, LINQ fundamentals: asking questions of sequences with a method call instead of a loop. What LINQ is, and
/// where its extension methods come from; Where for filtering, Select for projections, OrderBy and ThenBy with their
/// descending forms; First, Last and Single and their OrDefault forms, with what they throw when there's nothing to
/// give back; Any, All and Contains; Count, Sum, Average, Min and Max, with MinBy and MaxBy; Take and Skip for top lists
/// and paging; deferred execution, and ToList and ToArray to materialise a query; query syntax; and reading a chain of
/// calls step by step, ending with a search of Emberfall's bestiary. It's for someone who has finished Parts 1 and 2 and
/// units 3.1 to 3.7. Method syntax comes first, and query syntax waits for lesson 3.8.10; GroupBy, joins and the other
/// methods of LINQ in depth come in unit 3.9. Strings are sorted with StringComparer.Ordinal, so the order is the same on
/// every phone, and every program prints the same thing on every run.
/// </summary>
internal static class Unit_3_8
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhatLinqIs(),
        WhereKeepingWhatPasses(),
        SelectTurningEachItemIntoAnother(),
        OrderByThenByAndDescending(),
        FirstSingleLastAndOrDefault(),
        AnyAllAndContains(),
        CountSumAverageMinAndMax(),
        TakeAndSkip(),
        DeferredExecution(),
        QuerySyntax(),
        ReadingALinqPipeline(),
        ProjectTheBestiarySearch(),
    ];

    private static LessonContent WhatLinqIs() => new()
    {
        LessonId = "3.8.1",
        Concept = """
            Every question you've asked a collection so far has been a loop. Which levels are below 5? Make an empty list, walk the array with foreach, test each level with if, add the ones that pass, then walk the new list to print them. Lessons 3.5.5 and 3.6.2 made that shorter for lists, with FindAll and a lambda. C# has a bigger answer, for every kind of sequence at once. **LINQ** is Language Integrated Query: methods such as Where and Select that search and reshape sequences in a few words. A **query** is a question asked of some data, such as which monsters are below level 5.

            **Why you'd want it.** A game asks questions of its data all the time: which foes are still standing, which items the hero can afford, which quests are done, which monsters live in this zone. With loops, every question is six or seven lines of the same shape, and the question itself is hidden among them. With LINQ, each question is one line that says what it asks.

            Think of a library. You could walk every shelf yourself, pulling out each book about dragons. Or you could hand the librarian a note: "every book about dragons, please". The note says what you want, and the librarian does the walking.

            **The loop way, as you've written it since unit 1.8:**

            ```
            int[] levels = [3, 8, 1, 12, 4];
            List<int> low = [];
            foreach (int level in levels)
            {
                if (level < 5)
                {
                    low.Add(level);
                }
            }
            ```

            **The same question, with LINQ:**

            ```
            int[] levels = [3, 8, 1, 12, 4];
            IEnumerable<int> low = levels.Where(level => level < 5);

            foreach (int level in low)
            {
                Console.WriteLine(level);
            }
            ```

            ```text
            3
            1
            4
            ```

            **Piece by piece:**

            - `levels.Where(...)` calls a method called Where on the array. Where keeps the items that pass a test. The next lesson is all about it.
            - The test is the lambda `level => level < 5`. It's a predicate (lesson 3.5.5): one item in, true or false out. Where calls it once for each item, and keeps the item when it gives back true. On an int[], Where wants a Func<int, bool>, so C# knows that level is an int.
            - Where gives back a new sequence, an `IEnumerable<int>` (lesson 3.4.1): the levels that passed, in the order they came.
            - foreach walks it, like any sequence. string.Join can print it too: `string.Join(", ", low)` gives `3, 1, 4`.
            - The array isn't touched. levels still holds all five numbers, in their order. A query only reads.

            **Where the methods come from.** Where isn't a method of arrays. It's an extension method (lesson 2.16.1) on IEnumerable<T>, one of dozens in a static class called Enumerable, in the namespace System.Linq. That namespace is one of the implicit usings, so you never write a using for it. And because the methods extend IEnumerable<T>, they work on every sequence: arrays, lists, sets, queues, a dictionary's keys, a string (a sequence of chars), and the iterators you wrote in unit 3.4.

            **LINQ or FindAll?** A List<T> has FindAll (lesson 3.6.2), which does a similar job: `party.FindAll(hero => hero.Level < 5)`. But FindAll belongs to List<T> alone, and gives back a new List. Where works on any sequence. It's also only the first of many: this unit meets LINQ's most-used methods, about one a lesson: Where, Select, OrderBy, First, Any, Count, Take and more.

            **Two ways to write it.** What you see here is method syntax: ordinary method calls, with lambdas. LINQ can also be written with keywords that read a little like English, and lesson 3.8.10 shows that way. This unit starts with method calls, because they're what most C# code uses.

            **The rules:**

            1. A LINQ method is called on a sequence, with a dot: `levels.Where(...)`.
            2. Most LINQ methods take a lambda that says what to do with one item.
            3. Where gives back a new sequence of the items whose test gave back true, in their order.
            4. The source never changes. A query only reads it.
            5. LINQ works on any IEnumerable<T>, because its methods are extension methods from System.Linq.

            **Common mistakes:**

            - Printing the query: `Console.WriteLine(low);` doesn't print the levels. It prints the name of a .NET type, because a query is an object that can give you items, not the items themselves. Walk it with foreach, or print it with string.Join.
            - Putting the result in a list variable: `List<int> low = levels.Where(level => level < 5);` is **CS0266**, Cannot implicitly convert type 'System.Collections.Generic.IEnumerable<int>' to 'System.Collections.Generic.List<int>'. Where gives back an IEnumerable<int>. If you need a list, spread the query into one: `List<int> low = [.. levels.Where(level => level < 5)];` (lesson 3.4.7). Lesson 3.8.9 shows another way.
            - Indexing the query: `low[0]` is **CS0021**, Cannot apply indexing with [] to an expression of type 'IEnumerable<int>'. A sequence has no positions (lesson 3.4.1).
            - Leaving out the parameter: `levels.Where(level < 5)` is **CS0103**, The name 'level' does not exist in the current context. `level =>` is what brings the name in.
            """,
        UnderTheHood = """
            **An extension method, called with a dot.** `levels.Where(level => level < 5)` is really a call to a static method. The compiler turns it into this, exactly as it did for your own extension methods in lesson 2.16.1:

            ```
            int[] levels = [3, 8, 1, 12, 4];
            IEnumerable<int> low = Enumerable.Where(levels, level => level < 5);
            ```

            You could write it that way yourself, and it would work. Nobody does: the dot reads better, and it lets one call follow another, as you'll see from lesson 3.8.2.

            **Why "language integrated".** The questions are written in C# itself, so the compiler checks them like any other code. Ask for `level.Lenght`, or compare a name with a number, and it's an error before the program runs, not a surprise in the middle of a fight. LINQ arrived in C# 3, in 2007, together with lambdas (lesson 3.6.1), and it uses them everywhere.

            **Without the implicit using.** Sharpen's programs get System.Linq for free. A file without it, such as one in a project that turns implicit usings off, needs `using System.Linq;` at the top. Without it, an array simply has no Where: **CS1061**, 'int[]' does not contain a definition for 'Where' and no accessible extension method 'Where' accepting a first argument of type 'int[]' could be found.

            **Where doesn't search straight away.** Calling Where gives back an object that remembers the source and the test, and nothing more. The test runs when something walks that object, the way your iterators waited in lesson 3.4.5. Lesson 3.8.9 shows what that means for your programs.
            """,
        Examples =
        [
            new WorkedExample(
                "Low levels, the LINQ way",
                """
                int[] levels = [3, 8, 1, 12, 4];
                IEnumerable<int> low = levels.Where(level => level < 5);

                Console.WriteLine($"Low: {string.Join(", ", low)}");
                Console.WriteLine($"All: {string.Join(", ", levels)}");
                """,
                """
                This prints:

                ```text
                Low: 3, 1, 4
                All: 3, 8, 1, 12, 4
                ```

                The second line of the program asks the question: the levels where the level is below 5. Where calls the lambda for 3, 8, 1, 12 and 4 in turn, and keeps 3, 1 and 4, in that order. string.Join walks the query and puts commas between the levels it gives.

                The last line shows the array afterwards: all five levels are still there. Where made a new sequence and left the array alone.

                **Try this:** change the test to `level >= 8`, and then to `level != 1`. Only the first line changes.
                """),
            new WorkedExample(
                "One question, two ways",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                List<Monster> undeadByLoop = [];
                foreach (Monster monster in bestiary)
                {
                    if (monster.Family == "Undead")
                    {
                        undeadByLoop.Add(monster);
                    }
                }

                IEnumerable<Monster> undead = bestiary.Where(monster => monster.Family == "Undead");

                Console.WriteLine("By loop:");
                foreach (Monster monster in undeadByLoop)
                {
                    Console.WriteLine($"  {monster.Name}, level {monster.Level}");
                }

                Console.WriteLine("By LINQ:");
                foreach (Monster monster in undead)
                {
                    Console.WriteLine($"  {monster.Name}, level {monster.Level}");
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                By loop:
                  Ghoul, level 5
                  Grave knight, level 9
                By LINQ:
                  Ghoul, level 5
                  Grave knight, level 9
                ```

                This is Emberfall's bestiary, which you'll meet all through this unit: a list of Monster records, each with a name, a family, a level and its health.

                Both halves ask the same question: which monsters are undead? The loop needs a new list, a foreach, an if and an Add, and you have to read all of them to find the question. The query is one line, and it reads almost as English: the bestiary, where the monster's family is Undead.

                On a List<Monster>, Where wants a Func<Monster, bool>, so C# knows that monster is a Monster, and the query gives back an IEnumerable<Monster>. The answers match, in the same order.

                **Try this:** ask a second question with Where: the monsters with more than 80 health. Print their names with a foreach.
                """),
            new WorkedExample(
                "Any sequence will do",
                """
                int[] rolls = [6, 2, 5, 1];
                List<string> bag = ["rope", "red potion", "torch", "rusty key"];
                SortedSet<int> prices = [12, 3, 40, 7];
                string title = "Emberfall Chronicles";

                Console.WriteLine(string.Join(", ", rolls.Where(roll => roll >= 5)));
                Console.WriteLine(string.Join(", ", bag.Where(item => item.StartsWith("r"))));
                Console.WriteLine(string.Join(", ", prices.Where(price => price < 20)));
                Console.WriteLine(string.Join("", title.Where(char.IsUpper)));
                """,
                """
                This prints:

                ```text
                6, 5
                rope, red potion, rusty key
                3, 7, 12
                EC
                ```

                Four kinds of sequence, one method. The array and the list give their items in the order they hold them. The SortedSet keeps its numbers in order (lesson 3.2.8), so the cheap prices come out smallest first. A string is a sequence of chars, so Where tests each letter.

                The last test isn't a lambda: it's a method group (lesson 3.5.3). char.IsUpper (lesson 1.9.8) takes a char and gives back a bool, so it fits the Func<char, bool> that Where wants on a string. It keeps E and C, and string.Join with "" between them puts them together.

                Each query is written straight inside string.Join, which walks it. There's no variable for it, because it's only needed once.

                **Try this:** keep the chars of the title that are vowels, with the lambda `letter => "aeiou".Contains(letter)`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] damage = [14, 9, 22, 17, 5];
                IEnumerable<int> big = damage.Where(hit => hit > 15);
                Console.WriteLine(string.Join(" ", big));
                """,
                "What does this print?",
                ["22 17", "17 22", "14 22 17", "9 5"],
                0,
                "Where keeps each item whose test gives back true, in the order they came: 22, then 17. It never sorts them, and 14 isn't more than 15."),
            new PredictQuestion(
                """
                List<string> party = ["Ayla", "Bram", "Cole"];
                IEnumerable<string> withA = party.Where(name => name.Contains("a"));
                Console.WriteLine(string.Join(", ", withA));
                Console.WriteLine(party.Count);
                """,
                "What does this print?",
                ["Ayla, Bram, then 3", "Ayla, Bram, then 2", "Bram, then 3", "Ayla, Bram, Cole, then 3"],
                0,
                "Contains is case-sensitive, so Ayla passes because of the small a at her end, not her capital A. Bram passes, and Cole doesn't. Where never changes the list, so party still holds 3 names."),
            new PredictQuestion(
                """
                int[] levels = [3, 8, 1];
                Console.WriteLine(levels.Where(level => level > 2));
                """,
                "What does this print?",
                ["The name of a .NET type, not the levels", "3, 8", "8", "It doesn't compile: CS0029"],
                0,
                "Where gives back a query: an object that can give you the items when it's walked. WriteLine prints what that object's ToString gives, which is its type's name. Walk it with foreach, or use string.Join."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.1.e1",
                Tier = ExerciseTier.Core,
                Title = "High rolls",
                Prompt = """
                    Write a program with the array `int[] rolls = [6, 2, 5, 1, 4, 6];` and a query, `high`, made with Where, that keeps the rolls of 5 or more. Print it with string.Join:

                    ```text
                    High rolls: 6, 5, 6
                    ```
                    """,
                ExpectedOutput = "High rolls: 6, 5, 6",
                MustContain = [".Where(", "=>"],
                MustNotContain = ["6, 5, 6", "if ("],
                Hint = "Copy the shape of the first example: IEnumerable<int> high = rolls.Where(roll => ...);. The test for 5 or more is roll >= 5.",
                Solution = """
                    int[] rolls = [6, 2, 5, 1, 4, 6];
                    IEnumerable<int> high = rolls.Where(roll => roll >= 5);

                    Console.WriteLine($"High rolls: {string.Join(", ", high)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.1.e2",
                Tier = ExerciseTier.Core,
                Title = "From loop to query",
                Prompt = """
                    This program finds the prices under 20 gold with a loop. Replace the list, the foreach and the if with one query made with Where. It should still print:

                    ```text
                    Under 20 gold: 12, 3, 7
                    ```
                    """,
                StarterCode = """
                    int[] prices = [12, 3, 40, 7, 25];
                    List<int> cheap = [];
                    foreach (int price in prices)
                    {
                        if (price < 20)
                        {
                            cheap.Add(price);
                        }
                    }

                    Console.WriteLine($"Under 20 gold: {string.Join(", ", cheap)}");
                    """,
                ExpectedOutput = "Under 20 gold: 12, 3, 7",
                MustContain = [".Where(", "=>"],
                MustNotContain = ["cheap.Add(", "if ("],
                Hint = "The test the if makes, price < 20, becomes the lambda's body: prices.Where(price => price < 20). Its result is an IEnumerable<int>, not a List<int>.",
                Solution = """
                    int[] prices = [12, 3, 40, 7, 25];
                    IEnumerable<int> cheap = prices.Where(price => price < 20);

                    Console.WriteLine($"Under 20 gold: {string.Join(", ", cheap)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The beasts",
                Prompt = """
                    Write a program with this bestiary:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    Make a query, `beasts`, of the monsters whose Family is `Beast`, and print each one with foreach:

                    ```text
                    Rat swarm (level 1)
                    Wolf (level 2)
                    Cave bear (level 6)
                    ```
                    """,
                ExpectedOutput = "Rat swarm (level 1)\nWolf (level 2)\nCave bear (level 6)",
                MustContain = [".Where(", "foreach ("],
                MustNotContain = ["Rat swarm (", "if ("],
                Hint = "On a List<Monster>, the lambda takes a Monster: monster => monster.Family == \"Beast\". The query is an IEnumerable<Monster>, so the foreach variable is a Monster.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110)
                    ];

                    IEnumerable<Monster> beasts = bestiary.Where(monster => monster.Family == "Beast");

                    foreach (Monster monster in beasts)
                    {
                        Console.WriteLine($"{monster.Name} (level {monster.Level})");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The capitals of a title",
                Prompt = """
                    A string is a sequence of chars, so Where works on it. Write a program with `string title = "The Ash Road to Emberfall";` and a query, `capitals`, of its capital letters, using char.IsUpper. Print them with nothing between them:

                    ```text
                    Capitals: TARE
                    ```
                    """,
                ExpectedOutput = "Capitals: TARE",
                MustContain = [".Where(", "char.IsUpper"],
                MustNotContain = ["TARE"],
                Hint = "Where on a string tests each char, so the query is an IEnumerable<char>. char.IsUpper fits as a method group, or write letter => char.IsUpper(letter). string.Join(\"\", capitals) puts nothing between them.",
                Solution = """
                    string title = "The Ash Road to Emberfall";
                    IEnumerable<char> capitals = title.Where(char.IsUpper);

                    Console.WriteLine($"Capitals: {string.Join("", capitals)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest log",
                Prompt = """
                    Without looking back, write a program with this list:

                    ```
                    List<string> quests = ["The lost ring", "Wolves at the mill", "The silent bell", "Herbs for the healer"];
                    ```

                    Make a query of the quests whose title starts with `The`, and print each with a dash in front. Then print how many quests the list still holds, from its Count:

                    ```text
                    - The lost ring
                    - The silent bell
                    Quests in the log: 4
                    ```
                    """,
                ExpectedOutput = "- The lost ring\n- The silent bell\nQuests in the log: 4",
                MustContain = [".Where(", "StartsWith(", "quests.Count"],
                MustNotContain = ["- The lost ring", "- The silent bell", "Quests in the log: 4"],
                Hint = "The test is quest => quest.StartsWith(\"The\"). Walk the query with foreach and print $\"- {quest}\". The list itself never changes, so its Count is still 4.",
                Solution = """
                    List<string> quests = ["The lost ring", "Wolves at the mill", "The silent bell", "Herbs for the healer"];
                    IEnumerable<string> theQuests = quests.Where(quest => quest.StartsWith("The"));

                    foreach (string quest in theQuests)
                    {
                        Console.WriteLine($"- {quest}");
                    }

                    Console.WriteLine($"Quests in the log: {quests.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A level the player chooses",
                Prompt = """
                    This program asks the player for a level. Finish it: make a query of the monsters whose Level is at least the level typed, and print each as its name with its level in brackets. When the player types `5`, it prints:

                    ```text
                    Hunt monsters of at least level?
                    Ghoul (5)
                    Cave bear (6)
                    Ash wraith (7)
                    Grave knight (9)
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    Console.WriteLine("Hunt monsters of at least level?");
                    int minimum = int.Parse(Console.ReadLine() ?? "1");

                    // Keep the monsters whose Level is at least minimum, and print each one's name and level.

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Hunt monsters of at least level?\nGhoul (5)\nCave bear (6)\nAsh wraith (7)\nGrave knight (9)",
                Input = ["5"],
                MustContain = [".Where(", "minimum"],
                MustNotContain = ["Ghoul (5)", "if ("],
                Hint = "A lambda can use a variable from outside it (lesson 3.6.6): monster => monster.Level >= minimum. Then a foreach prints $\"{monster.Name} ({monster.Level})\".",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    Console.WriteLine("Hunt monsters of at least level?");
                    int minimum = int.Parse(Console.ReadLine() ?? "1");

                    IEnumerable<Monster> worthHunting = bestiary.Where(monster => monster.Level >= minimum);
                    foreach (Monster monster in worthHunting)
                    {
                        Console.WriteLine($"{monster.Name} ({monster.Level})");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two shops, one method",
                Prompt = """
                    The smith keeps his prices in an array, and the alchemist keeps hers in a list. Write a method `void ShowAffordable(string shop, IEnumerable<int> prices, int gold)` that prints the shop's name and, with Where and string.Join, the prices of at most gold. Call it for both shops with 30 gold:

                    ```
                    int[] smith = [12, 45, 30, 80];
                    List<int> alchemist = [8, 50, 15, 30];
                    ```

                    ```text
                    Smith: 12, 30
                    Alchemist: 8, 15, 30
                    ```
                    """,
                ExpectedOutput = "Smith: 12, 30\nAlchemist: 8, 15, 30",
                MustContain = ["IEnumerable<int> prices", ".Where("],
                MustNotContain = ["12, 30", "8, 15, 30"],
                Hint = "Inside the method, prices.Where(price => price <= gold) works whether prices is an array or a list: both are sequences. The lambda can use the parameter gold.",
                Solution = """
                    int[] smith = [12, 45, 30, 80];
                    List<int> alchemist = [8, 50, 15, 30];

                    ShowAffordable("Smith", smith, 30);
                    ShowAffordable("Alchemist", alchemist, 30);

                    void ShowAffordable(string shop, IEnumerable<int> prices, int gold)
                    {
                        IEnumerable<int> affordable = prices.Where(price => price <= gold);
                        Console.WriteLine($"{shop}: {string.Join(", ", affordable)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.8.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rat catcher's report",
                Prompt = """
                    The town's rat catcher writes down where rats were seen, and how many. Write a record `Sighting(string Place, int Rats)` and this list:

                    ```
                    List<Sighting> sightings =
                    [
                        new Sighting("Mill cellar", 24),
                        new Sighting("Bakery", 4),
                        new Sighting("Old granary", 31),
                        new Sighting("Town well", 9),
                        new Sighting("Harbour sheds", 12)
                    ];
                    ```

                    A place is infested when more than 10 rats were seen there. Make a query of the infested places with Where. Walk it once with foreach: print each place, and count the places and add up their rats as you go. Then print the totals:

                    ```text
                    Infested places:
                    - Mill cellar: 24 rats
                    - Old granary: 31 rats
                    - Harbour sheds: 12 rats
                    3 places, 67 rats to clear.
                    ```
                    """,
                ExpectedOutput = "Infested places:\n- Mill cellar: 24 rats\n- Old granary: 31 rats\n- Harbour sheds: 12 rats\n3 places, 67 rats to clear.",
                MustContain = [".Where(", "record Sighting"],
                MustNotContain = ["67", "- Mill cellar", "3 places"],
                Hint = "The query keeps sighting => sighting.Rats > 10. Before the foreach, start two running totals at 0; inside it, add 1 to one and sighting.Rats to the other.",
                Solution = """
                    List<Sighting> sightings =
                    [
                        new Sighting("Mill cellar", 24),
                        new Sighting("Bakery", 4),
                        new Sighting("Old granary", 31),
                        new Sighting("Town well", 9),
                        new Sighting("Harbour sheds", 12)
                    ];

                    IEnumerable<Sighting> infested = sightings.Where(sighting => sighting.Rats > 10);

                    int places = 0;
                    int rats = 0;
                    Console.WriteLine("Infested places:");
                    foreach (Sighting sighting in infested)
                    {
                        Console.WriteLine($"- {sighting.Place}: {sighting.Rats} rats");
                        places++;
                        rats += sighting.Rats;
                    }

                    Console.WriteLine($"{places} places, {rats} rats to clear.");

                    record Sighting(string Place, int Rats);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.1.d1",
                Prompt = """
                    This program should print `2 strong monsters. The first is the Cave bear.`, but it doesn't compile: error **CS0266**, Cannot implicitly convert type 'System.Collections.Generic.IEnumerable<Monster>' to 'System.Collections.Generic.List<Monster>'. The program needs a list, for Count and [0]. Keep strong a List<Monster>, and fix the line that fills it.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    List<Monster> strong = bestiary.Where(monster => monster.Health >= 100);
                    Console.WriteLine($"{strong.Count} strong monsters. The first is the {strong[0].Name}.");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "2 strong monsters. The first is the Cave bear.",
                Hint = "Where gives back an IEnumerable<Monster>, never a List. A spread in a collection expression walks any sequence into a new list: [.. something].",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    List<Monster> strong = [.. bestiary.Where(monster => monster.Health >= 100)];
                    Console.WriteLine($"{strong.Count} strong monsters. The first is the {strong[0].Name}.");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.1.d2",
                Prompt = """
                    This program should print the names of the monsters of level 2 or less, one to a line:

                    ```text
                    Rat swarm
                    Wolf
                    ```

                    It compiles, but it prints one line with the name of a .NET type instead. Fix it.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60)
                    ];

                    IEnumerable<Monster> weak = bestiary.Where(monster => monster.Level <= 2);
                    Console.WriteLine(weak);

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Rat swarm\nWolf",
                Hint = "The query is right. A query is an object that gives items when it's walked, so walk it with foreach and print each monster's Name.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60)
                    ];

                    IEnumerable<Monster> weak = bestiary.Where(monster => monster.Level <= 2);
                    foreach (Monster monster in weak)
                    {
                        Console.WriteLine(monster.Name);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is LINQ?",
                null,
                ["Methods such as Where and Select that ask questions of any sequence in a few words", "A new kind of collection that replaces List<T>", "A faster kind of foreach loop", "A file format for saving game data"],
                0,
                "Language Integrated Query: methods from System.Linq that search and reshape sequences, written in C# itself and checked by the compiler."),
            new QuizQuestion(
                "Why can you call Where on an array, a list and a string alike?",
                null,
                ["Where is an extension method on IEnumerable<T>, and all three are sequences", "Each of those types has a Where method of its own", "Arrays and strings are lists underneath", "The compiler copies each of them into a list first"],
                0,
                "LINQ's methods extend IEnumerable<T>, so anything that's a sequence has them: arrays, lists, sets, strings and your own iterators."),
            new QuizQuestion(
                "After these lines run, what does gold hold?",
                "int[] gold = [5, 50, 12];\nIEnumerable<int> rich = gold.Where(amount => amount > 10);",
                ["5, 50 and 12, as before", "50 and 12", "5", "Nothing: Where emptied it"],
                0,
                "A query only reads its source. rich is a new sequence that gives 50 and 12 when it's walked; the array never changes."),
            new QuizQuestion(
                "Why doesn't this line compile?",
                "List<string> names = party.Where(name => name.Length > 3);",
                ["Where gives back an IEnumerable<string>, not a List<string>: CS0266", "Where needs a Predicate<string>", "name needs a type", "Lambdas can't use Length"],
                0,
                "Where's result is a sequence, not a list. Keep it in an IEnumerable<string>, or spread it into a list: [.. party.Where(...)]."),
            new QuizQuestion(
                "Where do LINQ's methods come from?",
                null,
                ["The static class Enumerable, in System.Linq, which is one of the implicit usings", "List<T>, which every sequence turns into", "The Console class", "A package you download before using them"],
                0,
                "They're extension methods in the Enumerable class. With implicit usings, System.Linq is always there; without them, a file needs using System.Linq;."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.1.c1", "What is LINQ?", "Language Integrated Query: methods such as Where and Select, from System.Linq, that ask questions of any sequence in a few words."),
            new RecapCard("3.8.1.c2", "What does levels.Where(level => level < 5) give back?", "A new sequence, an IEnumerable<int>, of the levels whose test gave back true, in their order. levels doesn't change."),
            new RecapCard("3.8.1.c3", "Why doesn't Console.WriteLine(query) print the items?", "A query is an object that gives items when it's walked, so WriteLine prints its type's name. Walk it with foreach, or use string.Join."),
            new RecapCard("3.8.1.c4", "Why does LINQ work on arrays, lists, sets and strings?", "Its methods are extension methods on IEnumerable<T>, and every one of those is a sequence."),
        ],
    };

    private static LessonContent WhereKeepingWhatPasses() => new()
    {
        LessonId = "3.8.2",
        Concept = """
            Lesson 3.8.1 used Where to ask one simple question. This lesson looks at it closely, because it's the LINQ method you'll use more than any other. Where is a **filter**: to filter is to keep only the items that pass a test and leave out the rest.

            **Why you'd want it.** Most screens in a game show part of a collection, not all of it. The shop shows what the hero can afford. The hunting board shows monsters near the hero's level. The quest log hides the quests that are done. Each of those is a filter, and each is one Where.

            Think of panning for gold in a stream. You scoop up a pan of everything, swirl it, and only the gold stays in the pan. The stream isn't changed by it: what you didn't keep is still there.

            **Monsters near your level:**

            ```
            List<Monster> bestiary =
            [
                new Monster("Rat swarm", "Beast", 1, 25),
                new Monster("Wolf", "Beast", 2, 40),
                new Monster("Bandit", "Humanoid", 4, 60),
                new Monster("Ghoul", "Undead", 5, 75),
                new Monster("Cave bear", "Beast", 6, 110),
                new Monster("Ash wraith", "Spirit", 7, 90),
                new Monster("Grave knight", "Undead", 9, 180)
            ];

            int heroLevel = 5;
            IEnumerable<Monster> fairFights = bestiary.Where(monster => monster.Level >= heroLevel - 1 && monster.Level <= heroLevel + 1);

            foreach (Monster monster in fairFights)
            {
                Console.WriteLine($"{monster.Name} (level {monster.Level})");
            }

            record Monster(string Name, string Family, int Level, int Health);
            ```

            ```text
            Bandit (level 4)
            Ghoul (level 5)
            Cave bear (level 6)
            ```

            **Piece by piece:**

            - Where hands each monster to the lambda in turn, from the first to the last.
            - The test is any expression that gives back a bool. Here two comparisons are joined with && (lesson 1.4.7), so a monster passes only when its level is from 4 to 6.
            - The lambda uses heroLevel, a variable from outside it: it's a closure (lesson 3.6.6).
            - The monsters that pass come out in the order they went in. Where skips items, but never moves them.

            **Building the test.** Anything that gives back a bool will do:

            - Either of two: `monster => monster.Family == "Beast" || monster.Family == "Spirit"`.
            - Not something: `monster => monster.Family != "Undead"`, or `quest => !quest.Done`.
            - Text: `item => item.Name.StartsWith("potion", StringComparison.OrdinalIgnoreCase)` (lesson 1.9.7).
            - A method of your own, as a method group (lesson 3.5.3): `bestiary.Where(IsUndead)`, with `bool IsUndead(Monster monster) => monster.Family == "Undead";`.

            **Two Wheres in a row.** Where gives back a sequence, so you can call Where on it again: `bestiary.Where(monster => monster.Family == "Beast").Where(monster => monster.Health > 30)`. The second Where works on what the first gave back: it's method chaining (lesson 1.9.2). An item comes out only if it passes both tests, just as with &&. Use && for one rule, and a second Where when the rules are separate steps you'd like to read one at a time.

            **When nothing passes.** That's fine. You get a sequence with nothing in it: a foreach over it runs no times, and string.Join gives back an empty string. It's never null, and nothing stops the program.

            **Where, FindAll and RemoveAll.** FindAll (lesson 3.5.5) is a filter too, but only for lists, and it gives back a new List. RemoveAll does the opposite job: it takes every match out of the list for good. Where never changes anything. It reads its source and gives back what passes.

            **The rules:**

            1. Where keeps each item whose test gives back true, and leaves out the rest.
            2. The items that pass come out in the order they went in.
            3. The test is any lambda or method that takes one item and gives back a bool.
            4. Two Wheres in a row keep only what passes both.
            5. When nothing passes, you get an empty sequence, never an error.
            6. Where never changes its source.

            **Common mistakes:**

            - The test the wrong way round. `foes.Where(foe => foe.Health > 0)` keeps the foes still standing, not the fallen. Where keeps what passes; read the lambda aloud as "where the foe's health is above 0".
            - `=` where `==` was meant: `monster => monster.Family = "Beast"` tries to change the family instead of comparing it, and doesn't compile. A test compares.
            - Expecting Where to remove items: after `log.Where(quest => quest.Done);` the list holds everything it held before. To take items out, use RemoveAll.
            - A test that doesn't give back a bool, such as `monster => monster.Name`, doesn't compile. Where needs to know: keep it, or not?
            - Text in the wrong case: "beast" isn't "Beast". When the player types a word, compare with StringComparison.OrdinalIgnoreCase.
            """,
        UnderTheHood = """
            **Where is an iterator.** You could write Where yourself with what unit 3.4 taught: a foreach, an if, and a yield return. Here's a version called Keep, as a generic extension method (lessons 2.13 and 2.16.1):

            ```
            int[] rolls = [6, 2, 5];
            foreach (int high in rolls.Keep(roll => roll >= 5))
            {
                Console.WriteLine(high);
            }

            static class Filters
            {
                public static IEnumerable<T> Keep<T>(this IEnumerable<T> items, Func<T, bool> test)
                {
                    foreach (T item in items)
                    {
                        if (test(item))
                        {
                            yield return item;
                        }
                    }
                }
            }
            ```

            ```text
            6
            5
            ```

            The real Where works the same way, with extra code to go faster on arrays and lists. That's why the order never changes: items go out in the order the foreach meets them. And because it's an iterator, it does nothing until it's walked (lesson 3.4.5). Lesson 3.8.9 looks at what that means, and unit 3.9 writes more LINQ methods of your own.

            **Func, not Predicate.** List's FindAll and RemoveAll take a Predicate<T>. Where takes a Func<T, bool>: the same shape, but a different type (lesson 3.5.5). A lambda or a method group turns into either, so you'll rarely notice. It only matters with a delegate already in a variable, which must be the type the method asks for.

            **Each item is tested once.** As Where walks, it calls your test once for each item it reaches. Two Wheres in a row test an item a second time only if it passed the first.
            """,
        Examples =
        [
            new WorkedExample(
                "Fair fights",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                int heroLevel = 5;
                IEnumerable<Monster> fairFights = bestiary.Where(monster => monster.Level >= heroLevel - 1 && monster.Level <= heroLevel + 1);

                foreach (Monster monster in fairFights)
                {
                    Console.WriteLine($"{monster.Name} (level {monster.Level})");
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Bandit (level 4)
                Ghoul (level 5)
                Cave bear (level 6)
                ```

                The test passes a monster whose level is at least heroLevel - 1, which is 4, and at most heroLevel + 1, which is 6. The Rat swarm and the Wolf are too weak, and the Ash wraith and the Grave knight too strong.

                The three that pass come out in the bestiary's order. Where never sorts.

                **Try this:** change heroLevel to 8. Now only the Ash wraith and the Grave knight are fair fights, and the lambda didn't have to change.
                """),
            new WorkedExample(
                "The shop's shelves",
                """
                List<Item> shop =
                [
                    new Item("Healing potion", "Common", 1, 8),
                    new Item("Ember blade", "Rare", 6, 120),
                    new Item("Wolf-pelt cloak", "Uncommon", 3, 35),
                    new Item("Mana tonic", "Common", 2, 12),
                    new Item("Ward of ash", "Epic", 8, 400)
                ];
                int gold = 40;

                Show("Affordable", shop.Where(item => item.Price <= gold));
                Show("Rare or better", shop.Where(item => item.Rarity == "Rare" || item.Rarity == "Epic"));
                Show("Affordable, not Common", shop.Where(item => item.Price <= gold).Where(item => item.Rarity != "Common"));

                void Show(string heading, IEnumerable<Item> items)
                {
                    Console.WriteLine($"{heading}:");
                    foreach (Item item in items)
                    {
                        Console.WriteLine($"- {item.Name}");
                    }
                }

                record Item(string Name, string Rarity, int Level, int Price);
                """,
                """
                This prints:

                ```text
                Affordable:
                - Healing potion
                - Wolf-pelt cloak
                - Mana tonic
                Rare or better:
                - Ember blade
                - Ward of ash
                Affordable, not Common:
                - Wolf-pelt cloak
                ```

                Three filters over one shelf. The first captures gold. The second joins two tests with ||, so an item passes if either is true. The third is two Wheres in a row: the first keeps the three affordable items, and the second keeps the one of those that isn't Common.

                Show takes an IEnumerable<Item>, so any query of items can be handed to it, and it walks whatever it's given. The shop itself never changes.

                **Try this:** add a fourth shelf, the items of level 3 or less that cost more than 10 gold.
                """),
            new WorkedExample(
                "A named test, and none at all",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                Console.WriteLine($"Undead: {Names(bestiary.Where(IsUndead))}");
                Console.WriteLine($"Dragons: {Names(bestiary.Where(monster => monster.Family == "Dragon"))}");

                bool IsUndead(Monster monster) => monster.Family == "Undead";

                string Names(IEnumerable<Monster> monsters)
                {
                    List<string> names = [];
                    foreach (Monster monster in monsters)
                    {
                        names.Add(monster.Name);
                    }

                    return names.Count == 0 ? "none" : string.Join(", ", names);
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Undead: Ghoul, Grave knight
                Dragons: none
                ```

                `bestiary.Where(IsUndead)` passes a method group: IsUndead takes a Monster and gives back a bool, so it fits the Func<Monster, bool> that Where wants. A named test is worth it when the rule has a name worth reading, or is used in several places.

                No monster is a Dragon, so the second query is empty. Nothing goes wrong: the foreach in Names runs no times, the list stays empty, and Names says none.

                Names turns monsters into their names with a loop. Lesson 3.8.3 does that in one line.

                **Try this:** write a method `bool IsBig(Monster monster)` for 100 health or more, and print the big monsters with it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] hits = [12, 25, 18, 30, 9];
                IEnumerable<int> middling = hits.Where(hit => hit > 10).Where(hit => hit < 26);
                Console.WriteLine(string.Join(", ", middling));
                """,
                "What does this print?",
                ["12, 25, 18", "12, 18", "12, 25, 18, 30", "9, 30"],
                0,
                "The first Where keeps 12, 25, 18 and 30. The second keeps those under 26: 12, 25 and 18, still in their order. Two Wheres keep only what passes both."),
            new PredictQuestion(
                """
                List<string> bag = ["rope", "torch", "rope", "bread"];
                IEnumerable<string> notRope = bag.Where(item => item != "rope");
                Console.WriteLine($"{string.Join(", ", notRope)} | {bag.Count}");
                """,
                "What does this print?",
                ["torch, bread | 4", "torch, bread | 2", "rope, rope | 4", "torch, rope, bread | 3"],
                0,
                "Where keeps the items that aren't rope: torch and bread. It doesn't take the ropes out of the bag, so the bag still holds 4 items."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "bram", "Cole", "dara"];
                IEnumerable<string> proper = names.Where(name => char.IsUpper(name[0]));
                Console.WriteLine(string.Join(" ", proper));
                """,
                "What does this print?",
                ["Ayla Cole", "bram dara", "AYLA COLE", "Ayla bram Cole dara"],
                0,
                "The test looks at each name's first char. Ayla and Cole start with a capital, so they pass, in their order. Where never changes the items themselves."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Still standing",
                Prompt = """
                    Write a program with a record `Foe(string Name, int Health)` and a list of four foes: a Rat with 0 health, a Wolf with 12, a Bandit with 30 and a Ghoul with 0. With Where, keep the foes whose health is above 0, and print a line for each:

                    ```text
                    Wolf is still standing.
                    Bandit is still standing.
                    ```
                    """,
                ExpectedOutput = "Wolf is still standing.\nBandit is still standing.",
                MustContain = [".Where(", "record Foe("],
                MustNotContain = ["Wolf is still", "Bandit is still", "if ("],
                Hint = "The test is foe => foe.Health > 0. Walk the query with foreach, and print $\"{foe.Name} is still standing.\".",
                Solution = """
                    List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 30), new Foe("Ghoul", 0)];
                    IEnumerable<Foe> standing = foes.Where(foe => foe.Health > 0);

                    foreach (Foe foe in standing)
                    {
                        Console.WriteLine($"{foe.Name} is still standing.");
                    }

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Within two levels",
                Prompt = """
                    Write a program with the bestiary from this lesson's first example and `int heroLevel = 5;`. With one Where and &&, keep the monsters whose level is at least two below the hero's and at most two above, and print each:

                    ```text
                    Bandit (4)
                    Ghoul (5)
                    Cave bear (6)
                    Ash wraith (7)
                    ```
                    """,
                ExpectedOutput = "Bandit (4)\nGhoul (5)\nCave bear (6)\nAsh wraith (7)",
                MustContain = [".Where(", "&&", "heroLevel"],
                MustNotContain = ["Bandit (4)", "Ghoul (5)"],
                Hint = "Two comparisons joined by &&: monster.Level >= heroLevel - 2 && monster.Level <= heroLevel + 2. The lambda can use heroLevel.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    int heroLevel = 5;
                    IEnumerable<Monster> nearby = bestiary.Where(monster => monster.Level >= heroLevel - 2 && monster.Level <= heroLevel + 2);

                    foreach (Monster monster in nearby)
                    {
                        Console.WriteLine($"{monster.Name} ({monster.Level})");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Beasts or spirits",
                Prompt = """
                    The ranger's guild tracks beasts and spirits. This program only finds the beasts. Change the test so it keeps a monster whose Family is either `Beast` or `Spirit`, so it prints:

                    ```text
                    Rat swarm
                    Wolf
                    Cave bear
                    Ash wraith
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    IEnumerable<Monster> tracked = bestiary.Where(monster => monster.Family == "Beast");

                    foreach (Monster monster in tracked)
                    {
                        Console.WriteLine(monster.Name);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Rat swarm\nWolf\nCave bear\nAsh wraith",
                MustContain = [".Where(", "||"],
                Hint = "Either of two tests is ||: monster.Family == \"Beast\" || monster.Family == \"Spirit\". The Ash wraith comes last because that's where it is in the bestiary.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    IEnumerable<Monster> tracked = bestiary.Where(monster => monster.Family == "Beast" || monster.Family == "Spirit");

                    foreach (Monster monster in tracked)
                    {
                        Console.WriteLine(monster.Name);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Affordable, then worth a look",
                Prompt = """
                    Write a program with a record `Item(string Name, string Rarity, int Level, int Price)`, this stock, and `int gold = 50;`:

                    ```
                    List<Item> stock =
                    [
                        new Item("Healing potion", "Common", 1, 8),
                        new Item("Ember blade", "Rare", 6, 120),
                        new Item("Wolf-pelt cloak", "Uncommon", 3, 35),
                        new Item("Mana tonic", "Common", 2, 12),
                        new Item("Ring of embers", "Rare", 5, 48)
                    ];
                    ```

                    Make a query, `affordable`, of the items costing at most gold. Then make a second query, `worthALook`, by calling Where on affordable, that keeps the items that aren't Common. Print it:

                    ```text
                    Wolf-pelt cloak: 35 gold
                    Ring of embers: 48 gold
                    ```
                    """,
                ExpectedOutput = "Wolf-pelt cloak: 35 gold\nRing of embers: 48 gold",
                MustContain = ["affordable.Where(", "!="],
                MustNotContain = ["Wolf-pelt cloak:", "Ring of embers:"],
                Hint = "The first query is stock.Where(item => item.Price <= gold). The second starts from it: affordable.Where(item => item.Rarity != \"Common\").",
                Solution = """
                    List<Item> stock =
                    [
                        new Item("Healing potion", "Common", 1, 8),
                        new Item("Ember blade", "Rare", 6, 120),
                        new Item("Wolf-pelt cloak", "Uncommon", 3, 35),
                        new Item("Mana tonic", "Common", 2, 12),
                        new Item("Ring of embers", "Rare", 5, 48)
                    ];
                    int gold = 50;

                    IEnumerable<Item> affordable = stock.Where(item => item.Price <= gold);
                    IEnumerable<Item> worthALook = affordable.Where(item => item.Rarity != "Common");

                    foreach (Item item in worthALook)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                    }

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.8.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a named test",
                Prompt = """
                    Without looking back, write a program with the bestiary from this lesson's first example, a method `bool IsUndead(Monster monster)`, and a query made with `bestiary.Where(IsUndead)`. Print each undead monster with its health:

                    ```text
                    Ghoul: 75 health
                    Grave knight: 180 health
                    ```
                    """,
                ExpectedOutput = "Ghoul: 75 health\nGrave knight: 180 health",
                MustContain = ["bool IsUndead(Monster monster)", ".Where(IsUndead)"],
                MustNotContain = ["Ghoul: 75", "Grave knight: 180"],
                Hint = "A method written with => is enough: bool IsUndead(Monster monster) => monster.Family == \"Undead\";. Pass its name, with no brackets, to Where.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    IEnumerable<Monster> undead = bestiary.Where(IsUndead);
                    foreach (Monster monster in undead)
                    {
                        Console.WriteLine($"{monster.Name}: {monster.Health} health");
                    }

                    bool IsUndead(Monster monster) => monster.Family == "Undead";

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The family the player names",
                Prompt = """
                    This program asks the player twice which family of monsters to look up. Finish the loop: keep the monsters whose Family is the one typed, ignoring case, and print each name. If none match, print `No monsters of that family.` instead. When the player types `undead` and then `DRAGON`, it prints:

                    ```text
                    Which family?
                    Ghoul
                    Grave knight
                    Which family?
                    No monsters of that family.
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    for (int search = 0; search < 2; search++)
                    {
                        Console.WriteLine("Which family?");
                        string family = Console.ReadLine() ?? "";

                        // Keep the monsters whose Family is the one typed, ignoring case, and print each name.
                        // If there are none, say so.
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Which family?\nGhoul\nGrave knight\nWhich family?\nNo monsters of that family.",
                Input = ["undead", "DRAGON"],
                MustContain = [".Where(", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["WriteLine(\"Ghoul", "WriteLine(\"Grave"],
                Hint = "The test is monster => monster.Family.Equals(family, StringComparison.OrdinalIgnoreCase). Count the monsters as the foreach prints them; if the count is still 0 afterwards, nothing matched.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    for (int search = 0; search < 2; search++)
                    {
                        Console.WriteLine("Which family?");
                        string family = Console.ReadLine() ?? "";

                        IEnumerable<Monster> matches = bestiary.Where(monster => monster.Family.Equals(family, StringComparison.OrdinalIgnoreCase));
                        int found = 0;
                        foreach (Monster monster in matches)
                        {
                            Console.WriteLine(monster.Name);
                            found++;
                        }

                        if (found == 0)
                        {
                            Console.WriteLine("No monsters of that family.");
                        }
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Filter, then remove",
                Prompt = """
                    Write a program with a record `Quest(string Id, string Title, int Level, bool Done)` and this log:

                    ```
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "The lost ring", 2, true),
                        new Quest("Z01-Q002", "Wolves at the mill", 3, false),
                        new Quest("Z01-Q003", "Herbs for the healer", 1, true),
                        new Quest("Z01-Q004", "The silent bell", 5, false)
                    ];
                    ```

                    First, with Where and `!`, print the open quests, and then the log's Count, to show that Where changed nothing. Then take the finished quests out with RemoveAll, and print how many it removed and the Count again:

                    ```text
                    Open: Z01-Q002 Wolves at the mill
                    Open: Z01-Q004 The silent bell
                    In the log: 4
                    Removed: 2
                    In the log: 2
                    ```
                    """,
                ExpectedOutput = "Open: Z01-Q002 Wolves at the mill\nOpen: Z01-Q004 The silent bell\nIn the log: 4\nRemoved: 2\nIn the log: 2",
                MustContain = [".Where(", "!", ".RemoveAll("],
                MustNotContain = ["Open: Z01", "In the log: 4", "Removed: 2"],
                Hint = "Where keeps quest => !quest.Done and leaves the list alone. RemoveAll(quest => quest.Done) takes the done quests out, and gives back how many it took.",
                Solution = """
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "The lost ring", 2, true),
                        new Quest("Z01-Q002", "Wolves at the mill", 3, false),
                        new Quest("Z01-Q003", "Herbs for the healer", 1, true),
                        new Quest("Z01-Q004", "The silent bell", 5, false)
                    ];

                    IEnumerable<Quest> open = log.Where(quest => !quest.Done);
                    foreach (Quest quest in open)
                    {
                        Console.WriteLine($"Open: {quest.Id} {quest.Title}");
                    }

                    Console.WriteLine($"In the log: {log.Count}");

                    int removed = log.RemoveAll(quest => quest.Done);
                    Console.WriteLine($"Removed: {removed}");
                    Console.WriteLine($"In the log: {log.Count}");

                    record Quest(string Id, string Title, int Level, bool Done);
                    """,
            },
            new Exercise
            {
                Id = "3.8.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The hunting board",
                Prompt = """
                    The hunting board at the inn lists bounties. Write a record `Bounty(string Monster, string Zone, int Level, int Reward)`, this board, and the zones the hero has visited:

                    ```
                    List<Bounty> board =
                    [
                        new Bounty("Wolf pack", "Thornwood", 2, 15),
                        new Bounty("Bandit captain", "Old road", 5, 40),
                        new Bounty("Ghoul nest", "Barrow hills", 5, 45),
                        new Bounty("Rat king", "Thornwood", 3, 20),
                        new Bounty("Cave bear", "Greymoor", 4, 30)
                    ];
                    List<string> visited = ["Thornwood", "Barrow hills", "Old road"];
                    ```

                    Ask for the hero's level. A bounty is for the hero when its level is at most one above the hero's, and its zone is one the hero has visited. Make the query with two Wheres, one for each rule. Print each bounty and add up the rewards; if there are none, print `Nothing for you here yet.` instead of the total. When the player types `3`, it prints:

                    ```text
                    Your level?
                    Bounties for you:
                    - Wolf pack (Thornwood): 15 gold
                    - Rat king (Thornwood): 20 gold
                    Up to 35 gold to earn.
                    ```
                    """,
                ExpectedOutput = "Your level?\nBounties for you:\n- Wolf pack (Thornwood): 15 gold\n- Rat king (Thornwood): 20 gold\nUp to 35 gold to earn.",
                Input = ["3"],
                MustContain = [".Where(", "visited.Contains("],
                MustNotContain = ["35", "- Wolf pack"],
                Hint = "The first Where tests bounty.Level <= heroLevel + 1; the second, visited.Contains(bounty.Zone) (lesson 3.1.5). A running total that's still 0 after the foreach means nothing passed.",
                Solution = """
                    List<Bounty> board =
                    [
                        new Bounty("Wolf pack", "Thornwood", 2, 15),
                        new Bounty("Bandit captain", "Old road", 5, 40),
                        new Bounty("Ghoul nest", "Barrow hills", 5, 45),
                        new Bounty("Rat king", "Thornwood", 3, 20),
                        new Bounty("Cave bear", "Greymoor", 4, 30)
                    ];
                    List<string> visited = ["Thornwood", "Barrow hills", "Old road"];

                    Console.WriteLine("Your level?");
                    int heroLevel = int.Parse(Console.ReadLine() ?? "1");

                    IEnumerable<Bounty> forYou = board
                        .Where(bounty => bounty.Level <= heroLevel + 1)
                        .Where(bounty => visited.Contains(bounty.Zone));

                    int total = 0;
                    Console.WriteLine("Bounties for you:");
                    foreach (Bounty bounty in forYou)
                    {
                        Console.WriteLine($"- {bounty.Monster} ({bounty.Zone}): {bounty.Reward} gold");
                        total += bounty.Reward;
                    }

                    if (total == 0)
                    {
                        Console.WriteLine("Nothing for you here yet.");
                    }
                    else
                    {
                        Console.WriteLine($"Up to {total} gold to earn.");
                    }

                    record Bounty(string Monster, string Zone, int Level, int Reward);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.2.d1",
                Prompt = """
                    After the fight, the gravedigger wants the fallen foes. This program should print:

                    ```text
                    Bury the Rat.
                    Bury the Bandit.
                    ```

                    It runs, but it names the Wolf and the Bear, the foes still standing. Fix the test.
                    """,
                BrokenCode = """
                    List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];
                    IEnumerable<Foe> fallen = foes.Where(foe => foe.Health > 0);

                    foreach (Foe foe in fallen)
                    {
                        Console.WriteLine($"Bury the {foe.Name}.");
                    }

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "Bury the Rat.\nBury the Bandit.",
                Hint = "Where keeps the items that pass. Read the test aloud: which foes does it say yes to? The fallen have 0 health or less.",
                Solution = """
                    List<Foe> foes = [new Foe("Rat", 0), new Foe("Wolf", 12), new Foe("Bandit", 0), new Foe("Bear", 30)];
                    IEnumerable<Foe> fallen = foes.Where(foe => foe.Health <= 0);

                    foreach (Foe foe in fallen)
                    {
                        Console.WriteLine($"Bury the {foe.Name}.");
                    }

                    record Foe(string Name, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.2.d2",
                Prompt = "This program should take the finished quests out of the log and print `Quests left: 2`, but it prints `Quests left: 4`. Fix it.",
                BrokenCode = """
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "The lost ring", 2, true),
                        new Quest("Z01-Q002", "Wolves at the mill", 3, false),
                        new Quest("Z01-Q003", "Herbs for the healer", 1, true),
                        new Quest("Z01-Q004", "The silent bell", 5, false)
                    ];

                    log.Where(quest => quest.Done);
                    Console.WriteLine($"Quests left: {log.Count}");

                    record Quest(string Id, string Title, int Level, bool Done);
                    """,
                ExpectedOutput = "Quests left: 2",
                Hint = "Where never changes its source: it gives back a new sequence, which this program throws away. The list method that takes matches out is RemoveAll.",
                Solution = """
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "The lost ring", 2, true),
                        new Quest("Z01-Q002", "Wolves at the mill", 3, false),
                        new Quest("Z01-Q003", "Herbs for the healer", 1, true),
                        new Quest("Z01-Q004", "The silent bell", 5, false)
                    ];

                    log.RemoveAll(quest => quest.Done);
                    Console.WriteLine($"Quests left: {log.Count}");

                    record Quest(string Id, string Title, int Level, bool Done);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does it mean to filter a sequence?",
                null,
                ["To keep only the items that pass a test, and leave out the rest", "To put the items in order", "To turn every item into something else", "To take the items out of a list for good"],
                0,
                "A filter keeps what passes. Where is LINQ's filter: it keeps each item whose test gives back true."),
            new QuizQuestion(
                "What does this query give, in what order?",
                "List<string> bag = [\"rope\", \"torch\", \"map\", \"bread\"];\nIEnumerable<string> longer = bag.Where(item => item.Length > 4);",
                ["torch, bread", "bread, torch", "rope, map", "rope, torch, map, bread"],
                0,
                "torch and bread have more than 4 letters. Where keeps them in the order they were in the bag."),
            new QuizQuestion(
                "What do two Wheres one after the other keep?",
                null,
                ["Only the items that pass both tests", "The items that pass either test", "Only the items that pass the second test", "Nothing: Where can't follow Where"],
                0,
                "The second Where works on what the first gave back, so an item has to get through both, as with &&."),
            new QuizQuestion(
                "How is Where different from a list's RemoveAll?",
                null,
                ["Where leaves the list as it is and gives back what passes; RemoveAll takes the matches out of the list", "They do the same job", "Where only works on arrays", "RemoveAll gives back a sequence of what's left"],
                0,
                "Where only reads. RemoveAll changes the list, and gives back how many items it removed."),
            new QuizQuestion(
                "What happens when no item passes Where's test?",
                null,
                ["You get an empty sequence: a foreach over it runs no times", "The program stops with an exception", "Where gives back null", "Where gives back every item instead"],
                0,
                "An empty result is a normal answer. Nothing goes wrong, and string.Join of it gives an empty string."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.2.c1", "What is a filter?", "Keeping only the items that pass a test. Where is LINQ's filter: it keeps each item whose test gives back true."),
            new RecapCard("3.8.2.c2", "In what order does Where give back items?", "In the order they came from the source. It skips some, but never moves any."),
            new RecapCard("3.8.2.c3", "How do you keep the items that pass two tests?", "Join the tests with && in one Where, or write two Wheres one after the other."),
            new RecapCard("3.8.2.c4", "Does Where change the list it's called on?", "No. It only reads. RemoveAll is the list method that takes items out."),
        ],
    };

    private static LessonContent SelectTurningEachItemIntoAnother() => new()
    {
        LessonId = "3.8.3",
        Concept = """
            Where answers "which ones?". Often you want something different: not the monsters, but their names; not the hits, but the damage after armour; not the quests, but a line of text for each. Select turns each item of a sequence into something else. That's a **projection**: turning each item into something else, such as each monster into its name.

            **Why you'd want it.** Screens show text, not records. A menu needs a list of names, the combat log a line for each hit, the shop a label for each item with its price. Each of those is the same collection, turned item by item into what the screen needs. Without Select, that's a new list, a foreach and an Add each time, as in lesson 3.8.2's last example.

            Think of a scribe at the guild hall copying the bounty notices into the ledger. For each notice, she writes one line: the monster and the reward. One line out for each notice in, in the same order, and the notices stay on the board.

            **The names of the bestiary:**

            ```
            List<Monster> bestiary =
            [
                new Monster("Rat swarm", "Beast", 1, 25),
                new Monster("Wolf", "Beast", 2, 40),
                new Monster("Bandit", "Humanoid", 4, 60),
                new Monster("Ghoul", "Undead", 5, 75),
                new Monster("Cave bear", "Beast", 6, 110),
                new Monster("Ash wraith", "Spirit", 7, 90),
                new Monster("Grave knight", "Undead", 9, 180)
            ];

            IEnumerable<string> names = bestiary.Select(monster => monster.Name);
            Console.WriteLine(string.Join(", ", names));

            record Monster(string Name, string Family, int Level, int Health);
            ```

            ```text
            Rat swarm, Wolf, Bandit, Ghoul, Cave bear, Ash wraith, Grave knight
            ```

            **Piece by piece:**

            - Select calls the lambda once for each monster, and keeps whatever it gives back.
            - The lambda takes a Monster and gives back a string, so it's a Func<Monster, string>. C# works out the string part from the body: monster.Name is a string.
            - So the result is an IEnumerable<string>. The type of the items changed, from Monster to string.
            - One item comes out for each item that went in, in the same order. Select never skips an item and never adds one.
            - The bestiary isn't touched.

            **Projections of every kind.** The lambda can give back anything:

            - A number worked out from each item: `hits.Select(hit => Math.Max(1, hit - 4))`, the damage after 4 points of armour, never below 1.
            - Text: `bestiary.Select(monster => $"{monster.Name} (level {monster.Level})")`.
            - A tuple (lesson 1.16.5): `bestiary.Select(monster => (monster.Name, monster.Health))`. C# names the tuple's elements after the properties, so each item has a Name and a Health.
            - A new record: `bestiary.Select(monster => new Bounty(monster.Name, monster.Level * 10))`.

            **Where, then Select.** The two chain together: `bestiary.Where(monster => monster.Family == "Beast").Select(monster => monster.Name)`. Read it as "the names of the beasts". Filter first, while the items are still monsters; then turn what's left into names.

            **Numbering the items.** Select has a second form, whose lambda takes the item and its index, counting from 0: `names.Select((name, index) => $"{index + 1}. {name}")` gives `1. Rat swarm`, `2. Wolf` and so on. The brackets round the two parameters are needed, as for any lambda with two (lesson 3.6.1).

            **var for queries.** Query types get long: a Select that makes tuples gives an `IEnumerable<(string Name, int Health)>`. var (lesson 1.11.2) lets C# work the type out from the right-hand side: `var sizes = bestiary.Select(monster => (monster.Name, monster.Health));`. Nothing changes but the typing: sizes is still an IEnumerable, walked the same way. From here on, this unit writes var for a query whose type is long, or plain from the line it's on.

            **The rules:**

            1. Select runs its lambda on each item, and gives back a new sequence of what the lambda gave back.
            2. Same count, same order: one item out for each item in.
            3. The type of the items can change: Select(monster => monster.Name) turns monsters into strings.
            4. To filter and project, Where first, then Select.
            5. Select((item, index) => ...) also hands over each item's position, from 0.

            **Common mistakes:**

            - Select used to filter: `bestiary.Select(monster => monster.Level > 5)` doesn't keep the strong monsters. It turns each monster into a bool, so you get False, False, False, False, True, True, True. Where keeps items; Select changes them.
            - Using a property the projection threw away: `bestiary.Select(monster => monster.Name).Where(monster => monster.Level > 3)` is **CS1061**, 'string' does not contain a definition for 'Level'. After the Select, each item is a name, whatever the lambda's parameter is called. Put the Where first.
            - Keeping the result in the old type: `IEnumerable<Monster> names = bestiary.Select(monster => monster.Name);` doesn't compile, because the names are strings. Write IEnumerable<string>, or var.
            - Printing inside Select: Select is for making values. To print each item, walk the result with foreach. Lesson 3.8.9 shows why printing inside a Select can even happen at the wrong time, or not at all.
            """,
        UnderTheHood = """
            **Select is an iterator too.** Like Where (lesson 3.8.2), it's a foreach with a yield return inside. This time there's no if: it gives back what your lambda makes from each item. Written as a generic extension method of your own, with two type parameters, one for the items in and one for the items out:

            ```
            static class Changes
            {
                public static IEnumerable<TResult> Change<T, TResult>(this IEnumerable<T> items, Func<T, TResult> change)
                {
                    foreach (T item in items)
                    {
                        yield return change(item);
                    }
                }
            }
            ```

            **Where TResult comes from.** You never write it. Type inference (lesson 1.11.2) finds T from the sequence, then TResult from the lambda's body: `monster => monster.Name` gives back a string, so TResult is string. `level => level * 1.5` gives back a double, so you'd get an IEnumerable<double>.

            **Why "projection".** A lantern throws a monster's shadow onto a wall: a flat shape that keeps only part of what the monster is. Projecting a monster onto its name keeps the name and leaves the rest behind. Databases do the same: SQL, the language most of them use, picks the columns of a table to show with SELECT, and LINQ's Select does that job for a sequence.

            **Tuples or records.** For a quick shape used in one place, a tuple is enough. When the shape has a meaning in your game, such as a bounty, give it a record of its own: it has a name, and it can be passed around and printed. In other people's code you'll also meet types made for one query with no name at all, called anonymous types. A tuple or a record does the same job, and this course uses those.
            """,
        Examples =
        [
            new WorkedExample(
                "Names from monsters",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                IEnumerable<string> names = bestiary.Select(monster => monster.Name);
                Console.WriteLine(string.Join(", ", names));

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Rat swarm, Wolf, Bandit, Ghoul, Cave bear, Ash wraith, Grave knight
                ```

                Select hands each monster to the lambda, which gives back its Name. Seven monsters go in, and seven names come out, in the bestiary's order. The query is an IEnumerable<string>, which string.Join can print straight away: it couldn't print the monsters as names by itself.

                **Try this:** change the lambda to `monster => monster.Level`. The query is now a sequence of ints, so the variable's type must change to IEnumerable<int>.
                """),
            new WorkedExample(
                "Numbers, text and tuples",
                """
                int[] hits = [12, 3, 20, 7];
                IEnumerable<int> afterArmour = hits.Select(hit => Math.Max(1, hit - 4));
                Console.WriteLine($"After armour: {string.Join(", ", afterArmour)}");

                List<Monster> camp =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60)
                ];

                IEnumerable<string> labels = camp.Select(monster => $"{monster.Name} (level {monster.Level})");
                Console.WriteLine(string.Join(" | ", labels));

                var sizes = camp.Select(monster => (monster.Name, monster.Health));
                foreach (var size in sizes)
                {
                    Console.WriteLine($"{size.Name}: {size.Health}");
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                After armour: 8, 1, 16, 3
                Rat swarm (level 1) | Wolf (level 2) | Bandit (level 4)
                Rat swarm: 25
                Wolf: 40
                Bandit: 60
                ```

                Three projections. The first works out a number from each hit: 3 - 4 would be -1, so Math.Max makes it 1. The second makes a string for each monster with interpolation. The third makes a tuple of each monster's name and health; C# names its elements Name and Health after the properties, so the foreach can use size.Name and size.Health.

                The third query's type would be IEnumerable<(string Name, int Health)>, so var keeps the line short. The foreach uses var for each tuple too.

                **Try this:** add a fourth projection that turns each monster into how many hits of 20 it takes to fell it: `(monster.Health + 19) / 20`.
                """),
            new WorkedExample(
                "A bounty board from the bestiary",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                var bounties = bestiary
                    .Where(monster => monster.Level >= 5)
                    .Select(monster => new Bounty(monster.Name, monster.Level * 10));

                var board = bounties.Select((bounty, index) => $"{index + 1}. {bounty.Target}: {bounty.Reward} gold");
                foreach (string line in board)
                {
                    Console.WriteLine(line);
                }

                record Monster(string Name, string Family, int Level, int Health);
                record Bounty(string Target, int Reward);
                """,
                """
                This prints:

                ```text
                1. Ghoul: 50 gold
                2. Cave bear: 60 gold
                3. Ash wraith: 70 gold
                4. Grave knight: 90 gold
                ```

                The first query is a chain, written one call to a line so it reads from the top: the bestiary, where the level is 5 or more, each turned into a Bounty worth ten gold a level. Where runs first, so only the four strong monsters become bounties.

                The second query turns each bounty into a line of the board, with the two-parameter form of Select. index counts from 0, so index + 1 numbers the lines from 1. It counts the bounties, not the monsters: the Ghoul was the bestiary's fourth monster, but it's the board's first bounty.

                **Try this:** change the Where to keep the Undead instead. The board now has two lines, numbered 1 and 2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] levels = [2, 5, 9];
                IEnumerable<int> health = levels.Select(level => 50 + level * 10);
                Console.WriteLine(string.Join(", ", health));
                """,
                "What does this print?",
                ["70, 100, 140", "2, 5, 9", "70", "520, 550, 590"],
                0,
                "Each level becomes 50 plus ten times the level: 70, 100 and 140. * comes before +, so it isn't (50 + 2) * 10. One number out for each one in."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Bo", "Cole"];
                var longNames = names.Select(name => name.Length > 3);
                Console.WriteLine(string.Join(", ", longNames));
                """,
                "What does this print?",
                ["True, False, True", "Ayla, Cole", "Bo", "It doesn't compile: Select can't give back a bool"],
                0,
                "Select doesn't filter. It turns each name into what the lambda gives back, here a bool: True for Ayla, False for Bo, True for Cole. To keep the long names, use Where."),
            new PredictQuestion(
                """
                List<string> quests = ["Wolves at the mill", "The lost ring"];
                var log = quests.Select((title, index) => $"{index}: {title}");
                Console.WriteLine(string.Join(" / ", log));
                """,
                "What does this print?",
                ["0: Wolves at the mill / 1: The lost ring", "1: Wolves at the mill / 2: The lost ring", "Wolves at the mill: 0 / The lost ring: 1", "It doesn't compile: the lambda has two parameters"],
                0,
                "The two-parameter form of Select hands over each item's index, counting from 0. Nothing adds 1 here, so the first quest is numbered 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The party's names",
                Prompt = """
                    Write a program with a record `Hero(string Name, string Class, int Level)` and a list of three heroes: Ayla, a Ranger of level 4; Bram, a Guardian of level 5; and Cole, a Cleric of level 3. With Select, make a query of their names, and print it with string.Join:

                    ```text
                    Party: Ayla, Bram, Cole
                    ```
                    """,
                ExpectedOutput = "Party: Ayla, Bram, Cole",
                MustContain = [".Select(", "record Hero("],
                MustNotContain = ["Party: Ayla", "foreach ("],
                Hint = "The lambda takes a Hero and gives back its name: hero => hero.Name. The query is an IEnumerable<string>.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", "Ranger", 4), new Hero("Bram", "Guardian", 5), new Hero("Cole", "Cleric", 3)];
                    IEnumerable<string> names = party.Select(hero => hero.Name);

                    Console.WriteLine($"Party: {string.Join(", ", names)}");

                    record Hero(string Name, string Class, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.8.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Critical hits",
                Prompt = """
                    A critical hit deals double damage. Write a program with `int[] hits = [7, 12, 5];` and a query, made with Select, of each hit doubled. Print it:

                    ```text
                    Crits: 14, 24, 10
                    ```
                    """,
                ExpectedOutput = "Crits: 14, 24, 10",
                MustContain = [".Select(", "=>"],
                MustNotContain = ["14, 24, 10"],
                Hint = "hits.Select(hit => hit * 2). The query holds ints, so it's an IEnumerable<int>.",
                Solution = """
                    int[] hits = [7, 12, 5];
                    IEnumerable<int> crits = hits.Select(hit => hit * 2);

                    Console.WriteLine($"Crits: {string.Join(", ", crits)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.3.e3",
                Tier = ExerciseTier.Core,
                Title = "From loop to Select",
                Prompt = """
                    This program builds the shop's labels with a list, a foreach and Add. Replace the labels list and the first loop with one query made with Select, and keep the second loop. It should still print:

                    ```text
                    Torch: 2 gold
                    Rope: 3 gold
                    Lantern: 15 gold
                    ```
                    """,
                StarterCode = """
                    List<Item> shop =
                    [
                        new Item("Torch", "Common", 1, 2),
                        new Item("Rope", "Common", 1, 3),
                        new Item("Lantern", "Common", 2, 15)
                    ];

                    List<string> labels = [];
                    foreach (Item item in shop)
                    {
                        labels.Add($"{item.Name}: {item.Price} gold");
                    }

                    foreach (string label in labels)
                    {
                        Console.WriteLine(label);
                    }

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
                ExpectedOutput = "Torch: 2 gold\nRope: 3 gold\nLantern: 15 gold",
                MustContain = [".Select("],
                MustNotContain = ["labels.Add("],
                Hint = "What the loop adds for each item is what the lambda gives back: item => $\"{item.Name}: {item.Price} gold\". The query can still be called labels.",
                Solution = """
                    List<Item> shop =
                    [
                        new Item("Torch", "Common", 1, 2),
                        new Item("Rope", "Common", 1, 3),
                        new Item("Lantern", "Common", 2, 15)
                    ];

                    IEnumerable<string> labels = shop.Select(item => $"{item.Name}: {item.Price} gold");

                    foreach (string label in labels)
                    {
                        Console.WriteLine(label);
                    }

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.8.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The names of the beasts",
                Prompt = """
                    Write a program with the bestiary from this lesson's first example. With a Where and then a Select, make a query of the names of the monsters whose Family is `Beast`, and print it:

                    ```text
                    Beasts: Rat swarm, Wolf, Cave bear
                    ```
                    """,
                ExpectedOutput = "Beasts: Rat swarm, Wolf, Cave bear",
                MustContain = [".Where(", ".Select("],
                MustNotContain = ["Rat swarm, Wolf"],
                Hint = "Filter while the items are still monsters, then project: bestiary.Where(monster => monster.Family == \"Beast\").Select(monster => monster.Name).",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    IEnumerable<string> beasts = bestiary.Where(monster => monster.Family == "Beast").Select(monster => monster.Name);
                    Console.WriteLine($"Beasts: {string.Join(", ", beasts)}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a numbered list",
                Prompt = """
                    Without looking back, write a program with `string[] titles = ["The lost ring", "Wolves at the mill", "Herbs for the healer"];` and a query, made with the two-parameter form of Select, that numbers them from 1. Print each line:

                    ```text
                    1. The lost ring
                    2. Wolves at the mill
                    3. Herbs for the healer
                    ```
                    """,
                ExpectedOutput = "1. The lost ring\n2. Wolves at the mill\n3. Herbs for the healer",
                MustContain = [".Select(("],
                MustNotContain = ["1. The", "2. Wolves", "3. Herbs"],
                Hint = "The lambda takes two parameters in brackets, the item and its index: (title, index) => $\"{index + 1}. {title}\". The index starts at 0.",
                Solution = """
                    string[] titles = ["The lost ring", "Wolves at the mill", "Herbs for the healer"];
                    IEnumerable<string> lines = titles.Select((title, index) => $"{index + 1}. {title}");

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.8.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "How many hits?",
                Prompt = """
                    A hero's sword deals 20 damage a hit. Write a program with the bestiary from this lesson's first example, and a `var` called `rows` made with Select, whose lambda gives back a tuple of the monster's name and the hits it takes to fell it: `(monster.Name, Hits: (monster.Health + 19) / 20)`. Adding 19 before dividing rounds up, so 25 health takes 2 hits. Print each row:

                    ```text
                    Rat swarm: 2 hits
                    Wolf: 2 hits
                    Bandit: 3 hits
                    Ghoul: 4 hits
                    Cave bear: 6 hits
                    Ash wraith: 5 hits
                    Grave knight: 9 hits
                    ```
                    """,
                ExpectedOutput = "Rat swarm: 2 hits\nWolf: 2 hits\nBandit: 3 hits\nGhoul: 4 hits\nCave bear: 6 hits\nAsh wraith: 5 hits\nGrave knight: 9 hits",
                MustContain = ["var rows", ".Select(", "Hits:"],
                MustNotContain = ["2 hits", "9 hits"],
                Hint = "The first element's name comes from monster.Name; the second is named Hits because the tuple says so. Walk rows with foreach (var row in rows), and print row.Name and row.Hits.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var rows = bestiary.Select(monster => (monster.Name, Hits: (monster.Health + 19) / 20));
                    foreach (var row in rows)
                    {
                        Console.WriteLine($"{row.Name}: {row.Hits} hits");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ticks in the quest log",
                Prompt = """
                    This quest log prints only the titles. Change the projection so each line starts with `[x] ` for a quest that's done and `[ ] ` for one that isn't:

                    ```text
                    [x] The lost ring
                    [ ] Wolves at the mill
                    [x] Herbs for the healer
                    [ ] The silent bell
                    ```
                    """,
                StarterCode = """
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "The lost ring", 2, true),
                        new Quest("Z01-Q002", "Wolves at the mill", 3, false),
                        new Quest("Z01-Q003", "Herbs for the healer", 1, true),
                        new Quest("Z01-Q004", "The silent bell", 5, false)
                    ];

                    IEnumerable<string> lines = log.Select(quest => quest.Title);
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    record Quest(string Id, string Title, int Level, bool Done);
                    """,
                ExpectedOutput = "[x] The lost ring\n[ ] Wolves at the mill\n[x] Herbs for the healer\n[ ] The silent bell",
                MustContain = [".Select("],
                MustNotContain = ["[x] The lost ring", "[ ] Wolves"],
                Hint = "Only the lambda changes. A conditional (lesson 1.12.1) picks between two strings: quest.Done ? $\"[x] {quest.Title}\" : $\"[ ] {quest.Title}\".",
                Solution = """
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "The lost ring", 2, true),
                        new Quest("Z01-Q002", "Wolves at the mill", 3, false),
                        new Quest("Z01-Q003", "Herbs for the healer", 1, true),
                        new Quest("Z01-Q004", "The silent bell", 5, false)
                    ];

                    IEnumerable<string> lines = log.Select(quest => quest.Done ? $"[x] {quest.Title}" : $"[ ] {quest.Title}");
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    record Quest(string Id, string Title, int Level, bool Done);
                    """,
            },
            new Exercise
            {
                Id = "3.8.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The loot screen",
                Prompt = """
                    After a fight, the loot screen lists what's worth picking up. Write a record `Item(string Name, string Rarity, int Level, int Price)` and these drops:

                    ```
                    List<Item> drops =
                    [
                        new Item("Wolf pelt", "Common", 2, 4),
                        new Item("Bent nail", "Common", 1, 0),
                        new Item("Ember shard", "Rare", 6, 60),
                        new Item("Fang necklace", "Uncommon", 3, 18),
                        new Item("Broken arrow", "Common", 1, 0)
                    ];
                    ```

                    Items worth 0 gold are junk. With Where, keep the rest; then, with the two-parameter Select, turn each into a numbered line. After the name comes a marker for its rarity, from a method `string Marker(string rarity)` written with a switch expression: ` +` for Uncommon, ` ++` for Rare, ` +++` for Epic and nothing for anything else. Then add up what the kept items are worth:

                    ```text
                    1. Wolf pelt: 4 gold
                    2. Ember shard ++: 60 gold
                    3. Fang necklace +: 18 gold
                    Worth 82 gold in all.
                    ```
                    """,
                ExpectedOutput = "1. Wolf pelt: 4 gold\n2. Ember shard ++: 60 gold\n3. Fang necklace +: 18 gold\nWorth 82 gold in all.",
                MustContain = [".Where(", ".Select((", "switch"],
                MustNotContain = ["82", "1. Wolf pelt"],
                Hint = "Keep the Where's result in a variable, say worthKeeping, so you can Select from it for the lines and walk it again for the total. The index in Select counts the kept items, from 0.",
                Solution = """
                    List<Item> drops =
                    [
                        new Item("Wolf pelt", "Common", 2, 4),
                        new Item("Bent nail", "Common", 1, 0),
                        new Item("Ember shard", "Rare", 6, 60),
                        new Item("Fang necklace", "Uncommon", 3, 18),
                        new Item("Broken arrow", "Common", 1, 0)
                    ];

                    IEnumerable<Item> worthKeeping = drops.Where(item => item.Price > 0);
                    IEnumerable<string> lines = worthKeeping.Select((item, index) => $"{index + 1}. {item.Name}{Marker(item.Rarity)}: {item.Price} gold");

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    int total = 0;
                    foreach (Item item in worthKeeping)
                    {
                        total += item.Price;
                    }

                    Console.WriteLine($"Worth {total} gold in all.");

                    string Marker(string rarity) => rarity switch
                    {
                        "Uncommon" => " +",
                        "Rare" => " ++",
                        "Epic" => " +++",
                        _ => ""
                    };

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.3.d1",
                Prompt = """
                    This program should print `Cave bear, Ash wraith, Grave knight`, but it doesn't compile: error **CS1061**, 'string' does not contain a definition for 'Level' and no accessible extension method 'Level' accepting a first argument of type 'string' could be found. Fix the order of the steps.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var names = bestiary.Select(monster => monster.Name).Where(monster => monster.Level >= 6);
                    Console.WriteLine(string.Join(", ", names));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Cave bear, Ash wraith, Grave knight",
                Hint = "After the Select, each item is a string, so there's no Level left to test, whatever the lambda calls its parameter. Filter first, then turn the monsters into names.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var names = bestiary.Where(monster => monster.Level >= 6).Select(monster => monster.Name);
                    Console.WriteLine(string.Join(", ", names));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.3.d2",
                Prompt = """
                    This program should print the names of the monsters with 100 health or more, `Cave bear, Grave knight`. It runs, but it prints `False, False, False, False, True, False, True`. Fix it.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var strong = bestiary.Select(monster => monster.Health >= 100);
                    Console.WriteLine(string.Join(", ", strong));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Cave bear, Grave knight",
                Hint = "Select turned each monster into the answer to the test. Keeping items is Where's job; turning the ones kept into names is Select's.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var strong = bestiary.Where(monster => monster.Health >= 100).Select(monster => monster.Name);
                    Console.WriteLine(string.Join(", ", strong));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a projection?",
                null,
                ["Turning each item of a sequence into something else, such as each monster into its name", "Keeping only some of the items", "Putting the items in order", "Copying a list into an array"],
                0,
                "Select makes projections: one new value for each item, worked out by its lambda."),
            new QuizQuestion(
                "bestiary is a List<Monster>. What type is levels?",
                "var levels = bestiary.Select(monster => monster.Level);",
                ["IEnumerable<int>", "IEnumerable<Monster>", "List<int>", "int"],
                0,
                "The lambda gives back an int for each monster, so Select gives back a sequence of ints. var lets C# work that out."),
            new QuizQuestion(
                "Seven monsters go into a Select. How many items come out?",
                null,
                ["7, always: one for each item, in the same order", "However many pass the lambda's test", "1", "It depends on the type the lambda gives back"],
                0,
                "Select never skips or adds an item. Skipping items is Where's job."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "bestiary.Select(monster => monster.Name).Where(monster => monster.Health > 50)",
                ["After the Select each item is a string, and a string has no Health: CS1061", "Where can't come after Select", "The lambdas need types", "monster can't be used in two lambdas"],
                0,
                "The parameter's name doesn't matter: its type does. Put the Where first, while the items are still monsters."),
            new QuizQuestion(
                "In Select((name, index) => ...), what is index for the first item?",
                null,
                ["0", "1", "The number of items", "-1"],
                0,
                "The index counts from 0, like an array's. Write index + 1 to number a list from 1."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.3.c1", "What does Select do?", "It runs a lambda on each item, and gives back a new sequence of what the lambda gave back: one out for each one in, in the same order."),
            new RecapCard("3.8.3.c2", "What's a projection?", "Turning each item into something else: a monster into its name, a hit into its damage after armour, a quest into a line of text."),
            new RecapCard("3.8.3.c3", "To get the names of the strong monsters, which comes first, Where or Select?", "Where, while the items are still monsters. After Select(monster => monster.Name) there's no Level left to test."),
            new RecapCard("3.8.3.c4", "How do you number items with Select?", "With its second form, Select((item, index) => ...). index counts from 0, so write index + 1."),
        ],
    };

    private static LessonContent OrderByThenByAndDescending() => new()
    {
        LessonId = "3.8.4",
        Concept = """
            Lesson 3.6.2 sorted a list with a lambda that compared two items: `party.Sort((a, b) => a.Level.CompareTo(b.Level))`. That changed the list itself. LINQ sorts another way: you say which value to sort by, and you get back a new sequence in that order, while the source stays exactly as it was. The value you sort by is the **sort key**: the value items are sorted by, such as a monster's level.

            **Why you'd want it.** The bestiary keeps its monsters in the order you met them. But every screen wants its own order: the journal lists them by level, the hunter's notes by family, the trophy wall by health. If each screen sorted the list itself, each would undo the last one's work. With OrderBy, each screen asks for the order it wants, and the bestiary never moves.

            Think of a librarian. Ask her for the books in the order they were written, and she doesn't rearrange the shelves: she writes you a list in that order. Ask again by author, and you get another list. The shelves never change.

            **The smallest sort:**

            ```
            List<Monster> bestiary =
            [
                new Monster("Ghoul", "Undead", 5, 75),
                new Monster("Wolf", "Beast", 2, 40),
                new Monster("Grave knight", "Undead", 9, 180),
                new Monster("Bandit", "Humanoid", 4, 60)
            ];

            var byLevel = bestiary.OrderBy(m => m.Level);

            foreach (Monster m in byLevel)
            {
                Console.WriteLine($"{m.Level}: {m.Name}");
            }

            record Monster(string Name, string Family, int Level, int Health);
            ```

            ```text
            2: Wolf
            4: Bandit
            5: Ghoul
            9: Grave knight
            ```

            **Piece by piece:**

            - `m => m.Level` picks the sort key. It's a Func<Monster, int>: one monster in, its key out. OrderBy calls it for every monster and puts them in order of what it gives back, smallest first.
            - Unlike Sort's lambda, this one is handed one item, not two, and you never compare anything yourself. You say what to sort by; OrderBy does the comparing.
            - OrderBy gives back a new sequence. Its type is `IOrderedEnumerable<Monster>`: an IEnumerable<Monster> that also remembers how it was sorted, which the next part needs. var keeps it short.
            - The list isn't touched. After the loop, bestiary is still Ghoul, Wolf, Grave knight, Bandit.

            **Highest first.** `OrderByDescending(m => m.Health)` puts the largest key first.

            **Sorting by text.** For a string key, pass a comparer as a second argument: `bestiary.OrderBy(m => m.Name, StringComparer.Ordinal)`. Without one, strings are sorted by the rules of the culture the program runs in, as Sort's were in lesson 3.1.6, and those rules can differ between phones. StringComparer.Ordinal (lessons 3.1.6 and 3.2.9) sorts by each character's number, so the order is the same everywhere, with capitals before small letters.

            **Breaking ties.** When two monsters share a level, which comes first? Add a second key with ThenBy, which only decides between items whose first keys are equal. A **tie-breaker** (lesson 2.15.5) without writing a comparer:

            ```
            var journal = bestiary
                .OrderBy(m => m.Level)
                .ThenBy(m => m.Name, StringComparer.Ordinal);
            ```

            Each call goes on its own line, starting with its dot: method chaining (lesson 1.9.2), read from top to bottom. ThenByDescending breaks ties the other way, and you can add as many ThenBys as you need.

            **Ties without ThenBy.** OrderBy is a stable sort: items whose keys are equal keep the order they came in. List.Sort doesn't promise that (lesson 3.1.6).

            **Plain values.** When the items are their own keys, such as ints or names, `Order()` and `OrderDescending()` need no lambda: `rolls.Order()` does the same as `rolls.OrderBy(roll => roll)`, and `names.Order(StringComparer.Ordinal)` sorts names.

            **The rules:**

            1. `OrderBy(item => key)` gives back the items smallest key first; `OrderByDescending` largest first.
            2. For a string key, pass `StringComparer.Ordinal` as the second argument.
            3. `ThenBy` and `ThenByDescending` break ties. They go straight after an OrderBy, or after another ThenBy.
            4. The source is never changed: you get a new sequence in the order you asked for.
            5. Items with equal keys keep the order they came in.
            6. `Order()` and `OrderDescending()` sort plain values by themselves.

            **Common mistakes:**

            - ThenBy without an OrderBy before it: `bestiary.ThenBy(m => m.Name)` doesn't compile, and the error says 'List<Monster>' does not contain a definition for 'ThenBy'. ThenBy only exists on a sequence that OrderBy has sorted. The same happens straight after a Where.
            - OrderBy twice, when ThenBy was meant: `.OrderBy(m => m.Level).OrderBy(m => m.Name, StringComparer.Ordinal)` sorts everything again by name, so the second sort wins and level only settles ties.
            - Expecting the list to be sorted. `bestiary.OrderBy(m => m.Level);` on a line of its own runs without complaint, but the sorted sequence is thrown away, and the list stays as it was. Keep the result, or walk it.
            - Forgetting Descending, and getting the weakest monster at the top of the trophy wall.
            """,
        UnderTheHood = """
            **It has to see everything first.** Where and Select can hand on each item as soon as they've looked at it. OrderBy can't: the smallest key might belong to the very last item. So when you walk a sorted sequence, OrderBy first reads the whole source, works out each item's key once, sorts, and only then hands the items back one at a time. Lesson 3.8.9 looks at exactly when that work happens.

            **Stable, by design.** Microsoft's documentation says OrderBy "performs a stable sort; that is, if the keys of two elements are equal, the order of the elements is preserved". That's why a list that's already in a sensible order, such as the order monsters were met, keeps that order among ties.

            **ThenBy doesn't sort again.** ThenBy adds a tie-breaker to the order OrderBy described, and the whole sort still happens once, comparing the first keys and only looking at the second when the first are equal. That's why ThenBy needs an IOrderedEnumerable<T>: that type carries the keys chosen so far. A plain IEnumerable<T>, or a List<T>, has no order for ThenBy to add to.

            **Where the comparing is done.** For an int key, OrderBy compares with the int's own CompareTo (lesson 2.15.5). For a string, it uses the culture's rules unless you hand it a comparer. Any IComparer<T> works, including one of your own from lesson 3.1.6.
            """,
        Examples =
        [
            new WorkedExample(
                "Lowest level first",
                """
                List<Monster> bestiary =
                [
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Grave knight", "Undead", 9, 180),
                    new Monster("Bandit", "Humanoid", 4, 60)
                ];

                var byLevel = bestiary.OrderBy(m => m.Level);

                foreach (Monster m in byLevel)
                {
                    Console.WriteLine($"{m.Level}: {m.Name}");
                }

                Console.WriteLine($"The bestiary still starts with the {bestiary[0].Name}.");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                2: Wolf
                4: Bandit
                5: Ghoul
                9: Grave knight
                The bestiary still starts with the Ghoul.
                ```

                `m => m.Level` gives OrderBy each monster's level, and OrderBy hands the monsters back lowest level first. The foreach walks that new sequence. The last line shows that the list itself hasn't moved: the Ghoul is still at index 0, where it was put.

                **Try this:** change OrderBy to OrderByDescending, and the Grave knight leads the way.
                """),
            new WorkedExample(
                "Toughest first, names A to Z, and plain numbers",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                var toughest = bestiary.OrderByDescending(m => m.Health).Select(m => $"{m.Name} ({m.Health})");
                Console.WriteLine($"Toughest: {string.Join(", ", toughest)}");

                var names = bestiary.Select(m => m.Name).Order(StringComparer.Ordinal);
                Console.WriteLine($"A to Z: {string.Join(", ", names)}");

                int[] rolls = [14, 22, 9, 18];
                Console.WriteLine($"Rolls, lowest first: {string.Join(", ", rolls.Order())}");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Toughest: Grave knight (180), Cave bear (110), Ash wraith (90), Ghoul (75), Bandit (60), Wolf (40), Rat swarm (25)
                A to Z: Ash wraith, Bandit, Cave bear, Ghoul, Grave knight, Rat swarm, Wolf
                Rolls, lowest first: 9, 14, 18, 22
                ```

                The first query sorts by health, largest first, then turns each monster into a line of text with Select (lesson 3.8.3). The second turns each monster into its name first, so the items are plain strings, and Order sorts them by themselves, with StringComparer.Ordinal so the order is the same on every phone. Ghoul comes before Grave knight because they start with the same capital G, and h comes before r. The rolls are ints, their own keys, so Order needs nothing at all.

                **Try this:** sort the names with OrderDescending(StringComparer.Ordinal) instead, and the Wolf is first.
                """),
            new WorkedExample(
                "The hunter's notes: ties broken",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                var notes = bestiary
                    .OrderBy(m => m.Family, StringComparer.Ordinal)
                    .ThenByDescending(m => m.Level);

                foreach (Monster m in notes)
                {
                    Console.WriteLine($"{m.Family}: {m.Name}, level {m.Level}");
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Beast: Cave bear, level 6
                Beast: Wolf, level 2
                Beast: Rat swarm, level 1
                Humanoid: Bandit, level 4
                Spirit: Ash wraith, level 7
                Undead: Grave knight, level 9
                Undead: Ghoul, level 5
                ```

                The first key is the family, A to Z, so the three beasts come first and the two undead last. Inside each family, the families are tied, so ThenByDescending decides: highest level first. Read the chain from the top: sort by family, then, among equals, by level, highest first.

                **Try this:** change ThenByDescending to ThenBy, and each family starts with its weakest member. Then take the ThenBy call out altogether, keeping the semicolon: the beasts come out in the order they're in the list, because OrderBy keeps ties in the order they came.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [4, 12, 7];
                var sorted = rolls.OrderByDescending(roll => roll);
                Console.WriteLine($"{string.Join(", ", sorted)} | {string.Join(", ", rolls)}");
                """,
                "What does this print?",
                ["12, 7, 4 | 4, 12, 7", "12, 7, 4 | 12, 7, 4", "4, 7, 12 | 4, 12, 7", "4, 12, 7 | 4, 12, 7"],
                0,
                "OrderByDescending gives back a new sequence, largest first. The array itself is never changed, so it's still 4, 12, 7."),
            new PredictQuestion(
                """
                List<Hero> party = [new Hero("Cole", 3), new Hero("Ayla", 5), new Hero("Bram", 3)];
                var order = party.OrderBy(h => h.Level);
                Console.WriteLine(string.Join(", ", order.Select(h => h.Name)));

                record Hero(string Name, int Level);
                """,
                "What does this print?",
                ["Cole, Bram, Ayla", "Bram, Cole, Ayla", "Ayla, Bram, Cole", "Ayla, Cole, Bram"],
                0,
                "Cole and Bram are both level 3, so they're tied. OrderBy is a stable sort: tied items keep the order they came in, and Cole came first. Ayla, at level 5, comes last."),
            new PredictQuestion(
                """
                List<Hero> party = [new Hero("Cole", 3), new Hero("Ayla", 5), new Hero("Bram", 3)];
                var order = party
                    .OrderBy(h => h.Level)
                    .OrderBy(h => h.Name, StringComparer.Ordinal);
                Console.WriteLine(string.Join(", ", order.Select(h => h.Name)));

                record Hero(string Name, int Level);
                """,
                "What does this print?",
                ["Ayla, Bram, Cole", "Bram, Cole, Ayla", "Cole, Bram, Ayla", "It doesn't compile: a sequence can only be sorted once"],
                0,
                "The second OrderBy sorts the whole sequence again, by name, so the names come out A to Z and the levels only settle ties. Bram, Cole, Ayla is what ThenBy would have given."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Cheapest first",
                Prompt = """
                    Write a program with this shelf, and use OrderBy to print its items cheapest first:

                    ```
                    List<Item> shelf =
                    [
                        new Item("Lantern", "Common", 3, 12),
                        new Item("Healing draught", "Common", 1, 5),
                        new Item("Ashwood bow", "Rare", 6, 48),
                        new Item("Iron helm", "Uncommon", 4, 20)
                    ];

                    record Item(string Name, string Rarity, int Level, int Price);
                    ```

                    ```text
                    5 gold: Healing draught
                    12 gold: Lantern
                    20 gold: Iron helm
                    48 gold: Ashwood bow
                    ```
                    """,
                ExpectedOutput = "5 gold: Healing draught\n12 gold: Lantern\n20 gold: Iron helm\n48 gold: Ashwood bow",
                MustContain = [".OrderBy(", "=>"],
                MustNotContain = ["5 gold: Healing", "48 gold", ".Sort("],
                Hint = "The sort key is the price: shelf.OrderBy(item => item.Price). Walk the result with foreach and print each item's price and name.",
                Solution = """
                    List<Item> shelf =
                    [
                        new Item("Lantern", "Common", 3, 12),
                        new Item("Healing draught", "Common", 1, 5),
                        new Item("Ashwood bow", "Rare", 6, 48),
                        new Item("Iron helm", "Uncommon", 4, 20)
                    ];

                    var cheapestFirst = shelf.OrderBy(item => item.Price);

                    foreach (Item item in cheapestFirst)
                    {
                        Console.WriteLine($"{item.Price} gold: {item.Name}");
                    }

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.8.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Highest roll first",
                Prompt = """
                    Write a program with `int[] rolls = [14, 22, 9, 18];`. Print the rolls highest first, using OrderDescending, and then the array as it was rolled, to show it hasn't changed:

                    ```text
                    Highest first: 22, 18, 14, 9
                    As rolled: 14, 22, 9, 18
                    ```
                    """,
                ExpectedOutput = "Highest first: 22, 18, 14, 9\nAs rolled: 14, 22, 9, 18",
                MustContain = [".OrderDescending()"],
                MustNotContain = ["22, 18", "Array.Sort"],
                Hint = "An int is its own key, so OrderDescending needs no lambda. string.Join(\", \", ...) turns any sequence into one line.",
                Solution = """
                    int[] rolls = [14, 22, 9, 18];

                    var highestFirst = rolls.OrderDescending();
                    Console.WriteLine($"Highest first: {string.Join(", ", highestFirst)}");
                    Console.WriteLine($"As rolled: {string.Join(", ", rolls)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Keep the marching order",
                Prompt = """
                    This program shows the party in name order, but Sort changes the list itself, so the party's marching order is lost. Use Order with StringComparer.Ordinal to get a sorted sequence instead, and leave the list alone, so it prints:

                    ```text
                    Sorted: Ayla, Bram, Cole, Dara
                    Marching: Dara, Ayla, Cole, Bram
                    ```
                    """,
                StarterCode = """
                    List<string> party = ["Dara", "Ayla", "Cole", "Bram"];

                    party.Sort(StringComparer.Ordinal);
                    Console.WriteLine($"Sorted: {string.Join(", ", party)}");
                    Console.WriteLine($"Marching: {string.Join(", ", party)}");
                    """,
                ExpectedOutput = "Sorted: Ayla, Bram, Cole, Dara\nMarching: Dara, Ayla, Cole, Bram",
                MustContain = [".Order(StringComparer.Ordinal)"],
                MustNotContain = [".Sort(", "Ayla, Bram"],
                Hint = "Order gives back a new sequence and leaves the list alone. Keep it in a variable, and print that on the first line.",
                Solution = """
                    List<string> party = ["Dara", "Ayla", "Cole", "Bram"];

                    var sorted = party.Order(StringComparer.Ordinal);
                    Console.WriteLine($"Sorted: {string.Join(", ", sorted)}");
                    Console.WriteLine($"Marching: {string.Join(", ", party)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Level, then name",
                Prompt = """
                    Write a program with this party, and print it highest level first, with heroes of the same level in name order (use StringComparer.Ordinal for the names):

                    ```
                    List<Hero> party =
                    [
                        new Hero("Cole", "Warden", 4),
                        new Hero("Ayla", "Ranger", 6),
                        new Hero("Bram", "Guardian", 4),
                        new Hero("Dara", "Cleric", 6),
                        new Hero("Edda", "Ley-mage", 2)
                    ];

                    record Hero(string Name, string Class, int Level);
                    ```

                    ```text
                    Level 6: Ayla (Ranger)
                    Level 6: Dara (Cleric)
                    Level 4: Bram (Guardian)
                    Level 4: Cole (Warden)
                    Level 2: Edda (Ley-mage)
                    ```
                    """,
                ExpectedOutput = "Level 6: Ayla (Ranger)\nLevel 6: Dara (Cleric)\nLevel 4: Bram (Guardian)\nLevel 4: Cole (Warden)\nLevel 2: Edda (Ley-mage)",
                MustContain = [".OrderByDescending(", ".ThenBy(", "StringComparer.Ordinal"],
                MustNotContain = ["Level 6: Ayla", "Level 4: Bram"],
                Hint = "The first key is the level, highest first: OrderByDescending. The tie-breaker is the name, A to Z: ThenBy(hero => hero.Name, StringComparer.Ordinal).",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Cole", "Warden", 4),
                        new Hero("Ayla", "Ranger", 6),
                        new Hero("Bram", "Guardian", 4),
                        new Hero("Dara", "Cleric", 6),
                        new Hero("Edda", "Ley-mage", 2)
                    ];

                    var roster = party
                        .OrderByDescending(hero => hero.Level)
                        .ThenBy(hero => hero.Name, StringComparer.Ordinal);

                    foreach (Hero hero in roster)
                    {
                        Console.WriteLine($"Level {hero.Level}: {hero.Name} ({hero.Class})");
                    }

                    record Hero(string Name, string Class, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.8.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Rarest first",
                Prompt = """
                    Write a program with an enum `Rarity` with the values `Common`, `Uncommon`, `Rare` and `Epic`, in that order, and a record `Item(string Name, Rarity Rarity, int Price)`. Put these items on a shelf, in this order:

                    - Iron helm, Uncommon, 20 gold
                    - Ember staff, Epic, 140 gold
                    - Lantern, Common, 12 gold
                    - Ashwood bow, Rare, 48 gold
                    - Wolfhide boots, Uncommon, 16 gold
                    - Torch, Common, 2 gold

                    Print the shelf rarest first, and items of the same rarity cheapest first:

                    ```text
                    Epic: Ember staff, 140 gold
                    Rare: Ashwood bow, 48 gold
                    Uncommon: Wolfhide boots, 16 gold
                    Uncommon: Iron helm, 20 gold
                    Common: Torch, 2 gold
                    Common: Lantern, 12 gold
                    ```
                    """,
                ExpectedOutput = "Epic: Ember staff, 140 gold\nRare: Ashwood bow, 48 gold\nUncommon: Wolfhide boots, 16 gold\nUncommon: Iron helm, 20 gold\nCommon: Torch, 2 gold\nCommon: Lantern, 12 gold",
                MustContain = ["enum Rarity", ".OrderByDescending(", ".ThenBy("],
                MustNotContain = ["Epic: Ember", "Common: Torch"],
                Hint = "An enum sorts by its underlying value (lesson 1.16.3): Common is 0 and Epic is 3, so the rarest first is OrderByDescending(item => item.Rarity). Then ThenBy the price.",
                Solution = """
                    List<Item> shelf =
                    [
                        new Item("Iron helm", Rarity.Uncommon, 20),
                        new Item("Ember staff", Rarity.Epic, 140),
                        new Item("Lantern", Rarity.Common, 12),
                        new Item("Ashwood bow", Rarity.Rare, 48),
                        new Item("Wolfhide boots", Rarity.Uncommon, 16),
                        new Item("Torch", Rarity.Common, 2)
                    ];

                    var display = shelf
                        .OrderByDescending(item => item.Rarity)
                        .ThenBy(item => item.Price);

                    foreach (Item item in display)
                    {
                        Console.WriteLine($"{item.Rarity}: {item.Name}, {item.Price} gold");
                    }

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    record Item(string Name, Rarity Rarity, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.8.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the hunter's notes",
                Prompt = """
                    Without looking back, write a program with this bestiary, and print it by family, A to Z, and the monsters of each family by name, A to Z. Use StringComparer.Ordinal for both:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    ```text
                    Beast: Cave bear
                    Beast: Rat swarm
                    Beast: Wolf
                    Humanoid: Bandit
                    Spirit: Ash wraith
                    Undead: Ghoul
                    Undead: Grave knight
                    ```
                    """,
                ExpectedOutput = "Beast: Cave bear\nBeast: Rat swarm\nBeast: Wolf\nHumanoid: Bandit\nSpirit: Ash wraith\nUndead: Ghoul\nUndead: Grave knight",
                MustContain = [".OrderBy(", ".ThenBy(", "StringComparer.Ordinal"],
                MustNotContain = ["Beast: Cave", "Undead: Ghoul"],
                Hint = "Two keys, both strings: OrderBy the family with StringComparer.Ordinal, then ThenBy the name with it too.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var notes = bestiary
                        .OrderBy(m => m.Family, StringComparer.Ordinal)
                        .ThenBy(m => m.Name, StringComparer.Ordinal);

                    foreach (Monster m in notes)
                    {
                        Console.WriteLine($"{m.Family}: {m.Name}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The strongest, toughest first",
                Prompt = """
                    This program lists the monsters of level 5 or more in the order they're in the bestiary. Change the query so it lists them toughest first, by health, and number the lines from 1, as Select's (item, index) form did in lesson 3.8.3:

                    ```text
                    1. Grave knight (180)
                    2. Cave bear (110)
                    3. Ash wraith (90)
                    4. Ghoul (75)
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var strong = bestiary.Where(m => m.Level >= 5);

                    foreach (Monster m in strong)
                    {
                        Console.WriteLine($"{m.Name} ({m.Health})");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "1. Grave knight (180)\n2. Cave bear (110)\n3. Ash wraith (90)\n4. Ghoul (75)",
                MustContain = [".Where(", ".OrderByDescending("],
                MustNotContain = ["1. Grave", "Cave bear (110)"],
                Hint = "Filter first, then sort what's left: .Where(...) then .OrderByDescending(m => m.Health). Then .Select((m, i) => ...) can make each line, with i + 1 for the number.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var strong = bestiary
                        .Where(m => m.Level >= 5)
                        .OrderByDescending(m => m.Health)
                        .Select((m, i) => $"{i + 1}. {m.Name} ({m.Health})");

                    foreach (string line in strong)
                    {
                        Console.WriteLine(line);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The arena ladder",
                Prompt = """
                    The arena keeps a ladder of the fighters you've faced there. Write a record `Fighter(string Name, int Wins, int Losses)` and this list, in this order:

                    - Orin: 7 wins, 3 losses
                    - Ayla: 9 wins, 2 losses
                    - Tamsin: 7 wins, 1 loss
                    - Bram: 7 wins, 3 losses
                    - Kesh: 4 wins, 5 losses

                    The ladder puts the most wins first. Fighters with the same wins go fewest losses first, and fighters with the same wins and losses go by name, A to Z (with StringComparer.Ordinal). Print the title, then each place, numbered from 1, with the wins and losses after the name:

                    ```text
                    Arena ladder
                    1. Ayla (9-2)
                    2. Tamsin (7-1)
                    3. Bram (7-3)
                    4. Orin (7-3)
                    5. Kesh (4-5)
                    ```
                    """,
                ExpectedOutput = "Arena ladder\n1. Ayla (9-2)\n2. Tamsin (7-1)\n3. Bram (7-3)\n4. Orin (7-3)\n5. Kesh (4-5)",
                MustContain = ["record Fighter(string Name, int Wins, int Losses)", ".OrderByDescending(", ".ThenBy(", "StringComparer.Ordinal"],
                MustNotContain = ["1. Ayla", "Tamsin (7-1)", ".Sort("],
                Hint = "Three keys: OrderByDescending the wins, ThenBy the losses, and ThenBy the name. A counter, or Select's (item, index) form, numbers the places.",
                Solution = """
                    List<Fighter> fighters =
                    [
                        new Fighter("Orin", 7, 3),
                        new Fighter("Ayla", 9, 2),
                        new Fighter("Tamsin", 7, 1),
                        new Fighter("Bram", 7, 3),
                        new Fighter("Kesh", 4, 5)
                    ];

                    var ladder = fighters
                        .OrderByDescending(f => f.Wins)
                        .ThenBy(f => f.Losses)
                        .ThenBy(f => f.Name, StringComparer.Ordinal);

                    Console.WriteLine("Arena ladder");
                    int place = 1;
                    foreach (Fighter f in ladder)
                    {
                        Console.WriteLine($"{place}. {f.Name} ({f.Wins}-{f.Losses})");
                        place++;
                    }

                    record Fighter(string Name, int Wins, int Losses);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.4.d1",
                Prompt = """
                    The quest board should list its quests lowest level first, and quests of the same level by id. It lists them by id alone. Fix the query, so it prints:

                    ```text
                    1: Z01-Q002 The lost ring
                    1: Z01-Q005 A cold welcome
                    3: Z01-Q003 Herbs for the healer
                    3: Z01-Q004 Wolves at the mill
                    5: Z01-Q001 Bandits on the road
                    ```
                    """,
                BrokenCode = """
                    List<Quest> board =
                    [
                        new Quest("Z01-Q004", "Wolves at the mill", 3),
                        new Quest("Z01-Q002", "The lost ring", 1),
                        new Quest("Z01-Q003", "Herbs for the healer", 3),
                        new Quest("Z01-Q001", "Bandits on the road", 5),
                        new Quest("Z01-Q005", "A cold welcome", 1)
                    ];

                    var order = board
                        .OrderBy(q => q.Level)
                        .OrderBy(q => q.Id, StringComparer.Ordinal);

                    foreach (Quest q in order)
                    {
                        Console.WriteLine($"{q.Level}: {q.Id} {q.Title}");
                    }

                    record Quest(string Id, string Title, int Level);
                    """,
                ExpectedOutput = "1: Z01-Q002 The lost ring\n1: Z01-Q005 A cold welcome\n3: Z01-Q003 Herbs for the healer\n3: Z01-Q004 Wolves at the mill\n5: Z01-Q001 Bandits on the road",
                Hint = "A second OrderBy sorts everything again, so the last sort wins. Which method adds a tie-breaker to the first sort instead?",
                Solution = """
                    List<Quest> board =
                    [
                        new Quest("Z01-Q004", "Wolves at the mill", 3),
                        new Quest("Z01-Q002", "The lost ring", 1),
                        new Quest("Z01-Q003", "Herbs for the healer", 3),
                        new Quest("Z01-Q001", "Bandits on the road", 5),
                        new Quest("Z01-Q005", "A cold welcome", 1)
                    ];

                    var order = board
                        .OrderBy(q => q.Level)
                        .ThenBy(q => q.Id, StringComparer.Ordinal);

                    foreach (Quest q in order)
                    {
                        Console.WriteLine($"{q.Level}: {q.Id} {q.Title}");
                    }

                    record Quest(string Id, string Title, int Level);
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.4.d2",
                Prompt = """
                    This program should print the shop's stock in name order, `Lantern, Rope, Torch`, but it doesn't compile: the error says 'List<Item>' does not contain a definition for 'ThenBy'. Fix it.
                    """,
                BrokenCode = """
                    List<Item> stock = [new Item("Torch", 2), new Item("Lantern", 12), new Item("Rope", 3)];

                    var byName = stock.ThenBy(item => item.Name, StringComparer.Ordinal);
                    Console.WriteLine(string.Join(", ", byName.Select(item => item.Name)));

                    record Item(string Name, int Price);
                    """,
                ExpectedOutput = "Lantern, Rope, Torch",
                Hint = "ThenBy only breaks ties in a sequence that's already been sorted. The first key needs the method that starts a sort.",
                Solution = """
                    List<Item> stock = [new Item("Torch", 2), new Item("Lantern", 12), new Item("Rope", 3)];

                    var byName = stock.OrderBy(item => item.Name, StringComparer.Ordinal);
                    Console.WriteLine(string.Join(", ", byName.Select(item => item.Name)));

                    record Item(string Name, int Price);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the sort key in bestiary.OrderBy(m => m.Health)?",
                null,
                ["Each monster's health: the value the monsters are sorted by", "The bestiary list", "The first monster", "The number of monsters"],
                0,
                "The lambda takes one monster and gives back the value to sort it by. OrderBy calls it for every monster and puts them in order of those values."),
            new QuizQuestion(
                "What does bestiary.OrderBy(m => m.Level) do to the list bestiary?",
                null,
                ["Nothing: it gives back a new sequence in level order and leaves the list as it was", "It sorts the list itself, as Sort does", "It removes the monsters that are out of order", "It sorts the list and gives back how many moved"],
                0,
                "LINQ never changes its source. List.Sort changes the list; OrderBy hands you a sorted sequence to walk."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "var list = bestiary.Where(m => m.Level > 3).ThenBy(m => m.Name, StringComparer.Ordinal);",
                ["ThenBy only exists on a sequence OrderBy has sorted, and Where's result hasn't been sorted", "Where can't be followed by another method", "ThenBy needs a Descending", "A string key can't be sorted"],
                0,
                "ThenBy adds a tie-breaker to an order that's already been chosen, so it's only there after OrderBy, OrderByDescending or another ThenBy."),
            new QuizQuestion(
                "Two monsters both have level 4. After OrderBy(m => m.Level), which comes first?",
                null,
                ["The one that came first in the source: OrderBy keeps ties in their order", "The one whose name comes first", "Either: it changes from run to run", "The one with more health"],
                0,
                "OrderBy is a stable sort: items with equal keys keep the order they came in. Use ThenBy to choose the order of ties yourself."),
            new QuizQuestion(
                "Why pass StringComparer.Ordinal when sorting by a name?",
                null,
                ["So names are sorted by each character's number, giving the same order on every phone", "Because OrderBy can't sort strings without it", "To ignore capital letters", "To sort the names Z to A"],
                0,
                "Without a comparer, strings are sorted by the culture's rules, which can differ between devices. Ordinal compares the characters' numbers, so capitals come before small letters, everywhere."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.4.c1", "What is a sort key?", "The value items are sorted by, such as a monster's level. In OrderBy(m => m.Level), the lambda picks it."),
            new RecapCard("3.8.4.c2", "How do you sort highest first, and break ties?", "OrderByDescending(item => key) for the first key, then ThenBy or ThenByDescending for each tie-breaker."),
            new RecapCard("3.8.4.c3", "Does OrderBy change the list it's called on?", "No. It gives back a new sequence in order. List.Sort is the one that changes the list."),
            new RecapCard("3.8.4.c4", "How do you sort names the same way on every phone?", "Pass StringComparer.Ordinal as the second argument: OrderBy(m => m.Name, StringComparer.Ordinal), or names.Order(StringComparer.Ordinal)."),
        ],
    };

    private static LessonContent FirstSingleLastAndOrDefault() => new()
    {
        LessonId = "3.8.5",
        Concept = """
            Every query so far has given back a sequence: Where, Select and OrderBy all hand you items to walk. But many questions want one answer, not a list of them. Which is the first undead in the bestiary? Which quest has the id Z01-Q004? What was the last thing you killed? First, Last and Single give back one item, and each has an OrDefault form for when there might be nothing to give.

            **Why you'd want them.** A player types `look ghoul`, and the game needs the Ghoul's entry: one monster, not a sequence of one. A quest log finds a quest by its id, and two quests with one id would be a mistake worth knowing about. The hunting log shows your latest kill. Each is one item picked out of many.

            Think of asking at an inn. "Who arrived first today?" has an answer as long as someone came. "Who's staying in room 3?" should have exactly one answer: if two strangers both claim the room, something has gone wrong. And if nobody has come at all, a good innkeeper says "nobody yet" instead of staring at you.

            **The smallest program:**

            ```
            List<Monster> bestiary =
            [
                new Monster("Wolf", "Beast", 2, 40),
                new Monster("Ghoul", "Undead", 5, 75),
                new Monster("Grave knight", "Undead", 9, 180)
            ];

            Monster firstUndead = bestiary.First(m => m.Family == "Undead");
            Monster lastUndead = bestiary.Last(m => m.Family == "Undead");
            Console.WriteLine($"{firstUndead.Name}, then {lastUndead.Name}");

            record Monster(string Name, string Family, int Level, int Health);
            ```

            ```text
            Ghoul, then Grave knight
            ```

            **Piece by piece:**

            - `First(m => m.Family == "Undead")` takes a predicate, like Where, but gives back one item: the first that passes, in the sequence's order. Its type is Monster, not IEnumerable<Monster>.
            - `Last(...)` gives back the last item that passes.
            - With no lambda, `First()` and `Last()` give back the first and last items. After an OrderBy, they're the smallest and largest: `bestiary.OrderBy(m => m.Health).Last()` is the toughest monster.
            - `bestiary.Where(test).First()` does the same as `bestiary.First(test)`. The second is shorter.

            **When there's nothing to give.** First and Last need something to find. When they find nothing, the program stops with an InvalidOperationException: `Sequence contains no elements` when the sequence is empty, or `Sequence contains no matching element` when nothing passes the test.

            **The OrDefault forms.** FirstOrDefault and LastOrDefault give back the type's default value instead (lesson 2.13.9): null for a record or a class, 0 for an int, false for a bool. So keep their result in a nullable variable, and deal with null as unit 2.5 showed:

            ```
            Monster? dragon = bestiary.FirstOrDefault(m => m.Family == "Dragon");
            Console.WriteLine(dragon?.Name ?? "No dragons here.");
            ```

            You can also hand them a default of your own as the last argument. Then the result is never null, so it needs no `?`: `int roll = rolls.FirstOrDefault(r => r > 50, -1);` gives -1 when no roll is above 50.

            **Single: exactly one.** `log.Single(q => q.Id == "Z01-Q004")` gives back the one quest with that id. If there's none, it stops with the same messages as First. If there's more than one, it stops too: `Sequence contains more than one matching element`. Use it when two matches would mean a bug, such as two quests sharing an id: better to stop at once than to show the wrong quest. SingleOrDefault gives null when there's none, but still stops when there's more than one.

            **Which need something there:**

            - First and Last: at least one item, or one that passes the test.
            - Single: exactly one.
            - FirstOrDefault and LastOrDefault: never stop for an empty sequence.
            - SingleOrDefault: never stops for none, but does for two or more.

            List<T>'s Find (lesson 3.5.5) is FirstOrDefault for lists only. These work on any sequence.

            **The rules:**

            1. First, Last and Single give back one item, not a sequence, and run straight away.
            2. First and Last stop with an InvalidOperationException when there's nothing to give; Single also stops when there's more than one.
            3. The OrDefault forms give back the default value instead: keep it in a `Monster?`, and check it.
            4. A default of your own goes last: `FirstOrDefault(test, fallback)`.
            5. Use First when there must be one, FirstOrDefault when there might be none, and Single when there must be exactly one.

            **Common mistakes:**

            - First when nothing might match. It's fine while testing with a full bestiary, and stops the program the day a search finds nothing.
            - `Monster found = bestiary.FirstOrDefault(m => m.Level > 50);` without the `?`: warning **CS8600**, because the result might be null. Using `found.Name` without a check is warning **CS8602**.
            - Trusting FirstOrDefault on ints: when no roll is above 50, it gives 0, which looks just like a real roll of 0. Pass a default that can't be real, such as -1.
            - Single when several items can match, such as finding a monster by its family.
            """,
        UnderTheHood = """
            **They run at once.** Where and Select give back a sequence that does its work when it's walked. First, Last and Single give back an item, so there's nothing to walk later: they do their search right where you call them.

            **First stops early.** First walks the sequence from the start and stops at the first match. If the match is the third of a thousand monsters, it looks at three.

            **Last depends on the sequence.** On a list or an array, Last can use indexes and start from the end. On a sequence with no indexes, such as the result of a Where, the only way to know which item is last is to walk to the end and remember the latest match.

            **Single has to keep looking.** Finding one match isn't enough for Single: a second could be anywhere after it. So with a test, Single keeps walking after its first match, all the way to the end unless it meets a second. That's the price of the check, and on a quest log it's well worth paying.

            **Why the result is Monster?.** The OrDefault forms give back `default`, the value a variable of that type starts with, when they find nothing. For a record that's null, so their result type is the nullable one, and nullable analysis (unit 2.5) warns you if you use it without a check. The forms with a default of your own can never give back null, so their result type has no `?`.
            """,
        Examples =
        [
            new WorkedExample(
                "First and last",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                Monster firstUndead = bestiary.First(m => m.Family == "Undead");
                Monster lastBeast = bestiary.Last(m => m.Family == "Beast");
                Monster weakest = bestiary.OrderBy(m => m.Health).First();
                Monster toughest = bestiary.OrderBy(m => m.Health).Last();

                Console.WriteLine($"First undead: {firstUndead.Name}");
                Console.WriteLine($"Last beast: {lastBeast.Name}");
                Console.WriteLine($"Weakest: {weakest.Name} ({weakest.Health})");
                Console.WriteLine($"Toughest: {toughest.Name} ({toughest.Health})");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                First undead: Ghoul
                Last beast: Cave bear
                Weakest: Rat swarm (25)
                Toughest: Grave knight (180)
                ```

                First walks from the start and stops at the Ghoul, the first undead. Last gives back the last beast in the list, the Cave bear, not the weakest or the toughest one. With no lambda, First and Last take the ends of whatever they're given: after OrderBy by health, that's the weakest and the toughest.

                **Try this:** ask for `bestiary.First(m => m.Level > 9)`. No monster is above level 9, so the program stops with an InvalidOperationException: Sequence contains no matching element.
                """),
            new WorkedExample(
                "When nothing matches",
                """
                List<Monster> bestiary =
                [
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Ghoul", "Undead", 5, 75)
                ];

                Monster? dragon = bestiary.FirstOrDefault(m => m.Family == "Dragon");
                Console.WriteLine($"Dragon: {dragon?.Name ?? "none recorded"}");

                Monster unknown = new Monster("Unknown", "None", 0, 0);
                Monster imp = bestiary.FirstOrDefault(m => m.Name == "Imp", unknown);
                Console.WriteLine($"Imp: {imp.Name}");

                int[] rolls = [12, 7, 19];
                Console.WriteLine($"First roll above 50: {rolls.FirstOrDefault(r => r > 50)}");
                Console.WriteLine($"First roll above 50, or -1: {rolls.FirstOrDefault(r => r > 50, -1)}");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Dragon: none recorded
                Imp: Unknown
                First roll above 50: 0
                First roll above 50, or -1: -1
                ```

                No monster is a dragon, so FirstOrDefault gives back null, and `dragon?.Name ?? "none recorded"` turns that into text. The second search passes `unknown` as its own default, so imp is never null and needs no `?`. The last two lines show the trap with ints: with no match, FirstOrDefault gives 0, which looks like a real roll. -1 can't be a roll, so it can't be mistaken for one.

                **Try this:** take the `?` off `Monster? dragon`. The program still runs, but you get warning CS8600.
                """),
            new WorkedExample(
                "A quest by its id",
                """
                List<Quest> log =
                [
                    new Quest("Z01-Q001", "A cold welcome", 1),
                    new Quest("Z01-Q004", "Wolves at the mill", 3),
                    new Quest("Z02-Q001", "The drowned bell", 6)
                ];

                Quest wolves = log.Single(q => q.Id == "Z01-Q004");
                Console.WriteLine($"{wolves.Id}: {wolves.Title}, level {wolves.Level}");

                Quest? missing = log.SingleOrDefault(q => q.Id == "Z09-Q001");
                Console.WriteLine(missing is null ? "No quest Z09-Q001." : missing.Title);

                record Quest(string Id, string Title, int Level);
                """,
                """
                This prints:

                ```text
                Z01-Q004: Wolves at the mill, level 3
                No quest Z09-Q001.
                ```

                Ids tell the truth: Z01-Q004 is zone 1, quest 4, and no two quests share one. Single says so in code: it gives back the one quest with that id, and would stop the program if there were none, or two. SingleOrDefault is for an id that might not exist, such as one the player typed. It gives back null, which the conditional operator checks.

                **Try this:** change the third quest's id to Z01-Q004 as well. Single now stops with an InvalidOperationException: Sequence contains more than one matching element. It found a real mistake in the data.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [3, 18, 7, 22];
                Console.WriteLine(rolls.First(r => r > 10) + rolls.Last(r => r > 10));
                """,
                "What does this print?",
                ["40", "1822", "25", "It stops with an InvalidOperationException"],
                0,
                "The first roll above 10 is 18 and the last is 22. Both are ints, so + adds them: 40."),
            new PredictQuestion(
                """
                int[] prices = [5, 12, 8];
                int big = prices.FirstOrDefault(p => p > 20);
                Console.WriteLine($"Found: {big}");
                """,
                "What does this print?",
                ["Found: 0", "Found: null", "Found: ", "It stops with an InvalidOperationException"],
                0,
                "No price is above 20, so FirstOrDefault gives back the default value for int, which is 0. An int can't be null."),
            new PredictQuestion(
                """
                List<Quest> log = [new Quest("Z01-Q004", "Wolves at the mill"), new Quest("Z01-Q004", "The lost ring")];
                Quest? quest = log.SingleOrDefault(q => q.Id == "Z01-Q004");
                Console.WriteLine(quest?.Title ?? "none");

                record Quest(string Id, string Title);
                """,
                "What happens?",
                ["It stops with an InvalidOperationException: more than one quest matches", "It prints Wolves at the mill", "It prints none", "It prints The lost ring"],
                0,
                "SingleOrDefault forgives none, but not two. Both quests have the id Z01-Q004, so it stops with Sequence contains more than one matching element."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The first of its kind",
                Prompt = """
                    Write a program with this bestiary, and use First with a lambda to find the first monster above level 5, and the first beast:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    ```text
                    First above level 5: Cave bear
                    First beast: Rat swarm
                    ```
                    """,
                ExpectedOutput = "First above level 5: Cave bear\nFirst beast: Rat swarm",
                MustContain = [".First(", "=>"],
                MustNotContain = ["level 5: Cave", "beast: Rat", "bestiary["],
                Hint = "First takes a test, like Where, and gives back one monster: bestiary.First(m => m.Level > 5). Keep it in a Monster variable and print its Name.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    Monster strong = bestiary.First(m => m.Level > 5);
                    Monster beast = bestiary.First(m => m.Family == "Beast");

                    Console.WriteLine($"First above level 5: {strong.Name}");
                    Console.WriteLine($"First beast: {beast.Name}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.5.e2",
                Tier = ExerciseTier.Core,
                Title = "First and last kill",
                Prompt = """
                    Write a program with `string[] kills = ["Wolf", "Rat swarm", "Bandit", "Wolf", "Ghoul"];`, the day's kills in order. Use First() and Last(), with no lambdas and no indexes, to print:

                    ```text
                    First kill: Wolf
                    Last kill: Ghoul
                    ```
                    """,
                ExpectedOutput = "First kill: Wolf\nLast kill: Ghoul",
                MustContain = [".First()", ".Last()"],
                MustNotContain = ["kill: Wolf", "kill: Ghoul", "kills["],
                Hint = "With nothing in the brackets, First() gives back the first item and Last() the last.",
                Solution = """
                    string[] kills = ["Wolf", "Rat swarm", "Bandit", "Wolf", "Ghoul"];

                    Console.WriteLine($"First kill: {kills.First()}");
                    Console.WriteLine($"Last kill: {kills.Last()}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Out with the loop",
                Prompt = """
                    This program finds the first bargain on the shelf with a loop. Replace the loop with one call to FirstOrDefault, then add a second search for the first free item (a price of 0), which finds none. It should print:

                    ```text
                    First bargain: Torch
                    First free item: none
                    ```
                    """,
                StarterCode = """
                    List<Item> shelf = [new Item("Lantern", 12), new Item("Torch", 2), new Item("Rope", 3)];

                    Item? bargain = null;
                    foreach (Item item in shelf)
                    {
                        if (item.Price < 5)
                        {
                            bargain = item;
                            break;
                        }
                    }

                    Console.WriteLine($"First bargain: {bargain?.Name ?? "none"}");

                    record Item(string Name, int Price);
                    """,
                ExpectedOutput = "First bargain: Torch\nFirst free item: none",
                MustContain = [".FirstOrDefault("],
                MustNotContain = ["foreach", "break;", "item: none\""],
                Hint = "The loop's if is the test: shelf.FirstOrDefault(item => item.Price < 5). The result can be null, so it stays an Item?, and ?? \"none\" prints the second line.",
                Solution = """
                    List<Item> shelf = [new Item("Lantern", 12), new Item("Torch", 2), new Item("Rope", 3)];

                    Item? bargain = shelf.FirstOrDefault(item => item.Price < 5);
                    Item? free = shelf.FirstOrDefault(item => item.Price == 0);

                    Console.WriteLine($"First bargain: {bargain?.Name ?? "none"}");
                    Console.WriteLine($"First free item: {free?.Name ?? "none"}");

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.8.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Quests by id",
                Prompt = """
                    Write a program with this quest log. Use Single to find quest Z01-Q004, and SingleOrDefault to look for quest Z03-Q009, which isn't there:

                    ```
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "A cold welcome", 1),
                        new Quest("Z01-Q004", "Wolves at the mill", 3),
                        new Quest("Z02-Q001", "The drowned bell", 6)
                    ];

                    record Quest(string Id, string Title, int Level);
                    ```

                    ```text
                    Z01-Q004: Wolves at the mill (level 3)
                    No quest Z03-Q009.
                    ```
                    """,
                ExpectedOutput = "Z01-Q004: Wolves at the mill (level 3)\nNo quest Z03-Q009.",
                MustContain = [".Single(", ".SingleOrDefault("],
                MustNotContain = ["Wolves at the mill (level", "(level 3)"],
                Hint = "Single(q => q.Id == \"Z01-Q004\") gives back a Quest. SingleOrDefault gives back a Quest?, which is null when there's no such quest.",
                Solution = """
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "A cold welcome", 1),
                        new Quest("Z01-Q004", "Wolves at the mill", 3),
                        new Quest("Z02-Q001", "The drowned bell", 6)
                    ];

                    Quest wolves = log.Single(q => q.Id == "Z01-Q004");
                    Console.WriteLine($"{wolves.Id}: {wolves.Title} (level {wolves.Level})");

                    Quest? lost = log.SingleOrDefault(q => q.Id == "Z03-Q009");
                    Console.WriteLine(lost?.Title ?? "No quest Z03-Q009.");

                    record Quest(string Id, string Title, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.8.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: rolls that might not be there",
                Prompt = """
                    Without looking back, write a program with `int[] rolls = [12, 7, 19, 25, 14];`. Use First to find the first roll of 20 or more, Last to find the last roll under 10, and FirstOrDefault with -1 as your own default to look for a roll above 30. Print `none` when that search gives back -1:

                    ```text
                    First roll of 20 or more: 25
                    Last roll under 10: 7
                    First roll above 30: none
                    ```
                    """,
                ExpectedOutput = "First roll of 20 or more: 25\nLast roll under 10: 7\nFirst roll above 30: none",
                MustContain = [".First(", ".Last(", ".FirstOrDefault(", "-1"],
                MustNotContain = ["more: 25", "10: 7", "30: none"],
                Hint = "Your own default goes after the test: rolls.FirstOrDefault(r => r > 30, -1). A conditional operator can then choose between the roll and \"none\".",
                Solution = """
                    int[] rolls = [12, 7, 19, 25, 14];

                    int big = rolls.First(r => r >= 20);
                    int small = rolls.Last(r => r < 10);
                    int huge = rolls.FirstOrDefault(r => r > 30, -1);

                    Console.WriteLine($"First roll of 20 or more: {big}");
                    Console.WriteLine($"Last roll under 10: {small}");
                    Console.WriteLine($"First roll above 30: {(huge == -1 ? "none" : huge.ToString())}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Look it up",
                Prompt = """
                    Finish the method Describe, so it finds the monster whose name matches, ignoring capitals, with FirstOrDefault, and prints its entry, or `No entry for NAME.` when there's none. It should print:

                    ```text
                    Ghoul: Undead, level 5
                    No entry for dragon.
                    Wolf: Beast, level 2
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110)
                    ];

                    Describe("GHOUL");
                    Describe("dragon");
                    Describe("wolf");

                    void Describe(string name)
                    {
                        // Find the monster called name, ignoring capitals, and print its entry.
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Ghoul: Undead, level 5\nNo entry for dragon.\nWolf: Beast, level 2",
                MustContain = [".FirstOrDefault(", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["foreach", "Ghoul: Undead"],
                Hint = "The lambda can use the method's parameter: m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase). Keep the result in a Monster? and check it with is null.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110)
                    ];

                    Describe("GHOUL");
                    Describe("dragon");
                    Describe("wolf");

                    void Describe(string name)
                    {
                        Monster? found = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        if (found is null)
                        {
                            Console.WriteLine($"No entry for {name}.");
                        }
                        else
                        {
                            Console.WriteLine($"{found.Name}: {found.Family}, level {found.Level}");
                        }
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The hunting log",
                Prompt = """
                    Write a program with a record `Kill(string Foe, int Gold)` and this log of the day's kills, in order: a Wolf with 0 gold, a Bandit with 8, a Wolf with 0, a Ghoul with 3, and a Rat swarm with 0. Use LastOrDefault to find the last kill that dropped gold, Last() for the last kill of all, and LastOrDefault again to look for a dragon, which isn't there:

                    ```text
                    Last kill with gold: Ghoul, 3 gold
                    Last kill: Rat swarm
                    Last dragon: none
                    ```
                    """,
                ExpectedOutput = "Last kill with gold: Ghoul, 3 gold\nLast kill: Rat swarm\nLast dragon: none",
                MustContain = ["record Kill(string Foe, int Gold)", ".LastOrDefault(", ".Last()"],
                MustNotContain = ["gold: Ghoul", "kill: Rat", "dragon: none"],
                Hint = "LastOrDefault(k => k.Gold > 0) gives back a Kill?. Check it isn't null before printing its Foe and Gold. Last() with no lambda gives the last kill of all.",
                Solution = """
                    List<Kill> log =
                    [
                        new Kill("Wolf", 0),
                        new Kill("Bandit", 8),
                        new Kill("Wolf", 0),
                        new Kill("Ghoul", 3),
                        new Kill("Rat swarm", 0)
                    ];

                    Kill? paid = log.LastOrDefault(k => k.Gold > 0);
                    if (paid is not null)
                    {
                        Console.WriteLine($"Last kill with gold: {paid.Foe}, {paid.Gold} gold");
                    }

                    Console.WriteLine($"Last kill: {log.Last().Foe}");

                    Kill? dragon = log.LastOrDefault(k => k.Foe == "Dragon");
                    Console.WriteLine($"Last dragon: {dragon?.Foe ?? "none"}");

                    record Kill(string Foe, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.8.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bounty board",
                Prompt = """
                    The bounty board in Emberfall pays for proof of a kill. Write a record `Bounty(string Id, string Target, int Reward)` and a `List<Bounty>` with three bounties: B1 for a Wolf (10 gold), B2 for a Bandit (25) and B3 for a Ghoul (40).

                    Then, in a loop, print `Bounty id?` and read an id. Ignore spaces and capitals: `b2` means B2. Stop when the player types `done`, or when there's no more input. Find the bounty with SingleOrDefault, because ids are unique:

                    - If there's one, take it off the board, add its reward to the gold claimed so far, and print it with the total.
                    - If there isn't, print `No bounty called ID.`, with the id in capitals. A bounty already claimed is no longer on the board.

                    At the end, print the total. If the player types `b2`, `B9`, `B3`, `b2` and `done`, it prints:

                    ```text
                    Bounty id?
                    B2: Bandit, 25 gold. Total: 25.
                    Bounty id?
                    No bounty called B9.
                    Bounty id?
                    B3: Ghoul, 40 gold. Total: 65.
                    Bounty id?
                    No bounty called B2.
                    Bounty id?
                    You claimed 65 gold.
                    ```
                    """,
                Input = ["b2", "B9", "B3", "b2", "done"],
                ExpectedOutput = "Bounty id?\nB2: Bandit, 25 gold. Total: 25.\nBounty id?\nNo bounty called B9.\nBounty id?\nB3: Ghoul, 40 gold. Total: 65.\nBounty id?\nNo bounty called B2.\nBounty id?\nYou claimed 65 gold.",
                MustContain = ["record Bounty(string Id, string Target, int Reward)", ".SingleOrDefault(", "Console.ReadLine()"],
                MustNotContain = ["Total: 65", "B3: Ghoul", "claimed 65"],
                Hint = "Read with (Console.ReadLine() ?? \"done\").Trim().ToUpper(), so done becomes DONE. The lambda b => b.Id == id uses the id just read. board.Remove(bounty) takes a claimed bounty off the board.",
                Solution = """
                    List<Bounty> board =
                    [
                        new Bounty("B1", "Wolf", 10),
                        new Bounty("B2", "Bandit", 25),
                        new Bounty("B3", "Ghoul", 40)
                    ];

                    int total = 0;

                    while (true)
                    {
                        Console.WriteLine("Bounty id?");
                        string id = (Console.ReadLine() ?? "done").Trim().ToUpper();
                        if (id == "DONE")
                        {
                            break;
                        }

                        Bounty? bounty = board.SingleOrDefault(b => b.Id == id);
                        if (bounty is null)
                        {
                            Console.WriteLine($"No bounty called {id}.");
                        }
                        else
                        {
                            board.Remove(bounty);
                            total += bounty.Reward;
                            Console.WriteLine($"{bounty.Id}: {bounty.Target}, {bounty.Reward} gold. Total: {total}.");
                        }
                    }

                    Console.WriteLine($"You claimed {total} gold.");

                    record Bounty(string Id, string Target, int Reward);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.5.d1",
                Prompt = """
                    This program prints its first line, then stops with an InvalidOperationException: Sequence contains no matching element. There are no dragons in the bestiary, and that's allowed. Fix it so it prints:

                    ```text
                    First beast: Wolf
                    First dragon: none recorded
                    ```
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60)
                    ];

                    Monster beast = bestiary.First(m => m.Family == "Beast");
                    Console.WriteLine($"First beast: {beast.Name}");

                    Monster dragon = bestiary.First(m => m.Family == "Dragon");
                    Console.WriteLine($"First dragon: {dragon.Name}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "First beast: Wolf\nFirst dragon: none recorded",
                Hint = "First insists on finding something. Which form gives back null instead? Then the variable has to be a Monster?, and ?? can supply the words.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60)
                    ];

                    Monster beast = bestiary.First(m => m.Family == "Beast");
                    Console.WriteLine($"First beast: {beast.Name}");

                    Monster? dragon = bestiary.FirstOrDefault(m => m.Family == "Dragon");
                    Console.WriteLine($"First dragon: {dragon?.Name ?? "none recorded"}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.5.d2",
                Prompt = """
                    This program stops with an InvalidOperationException: Sequence contains more than one matching element. The query is right: Single has found a mistake in the data. The herbs quest was copied from the one above it and kept its id. Its id should be Z01-Q005. Fix the data, not the query, so it prints:

                    ```text
                    Z01-Q004: Wolves at the mill
                    Z01-Q005: Herbs for the healer
                    ```
                    """,
                BrokenCode = """
                    List<Quest> log =
                    [
                        new Quest("Z01-Q004", "Wolves at the mill"),
                        new Quest("Z01-Q004", "Herbs for the healer")
                    ];

                    Quest wolves = log.Single(q => q.Id == "Z01-Q004");
                    Quest herbs = log.Single(q => q.Title == "Herbs for the healer");

                    Console.WriteLine($"{wolves.Id}: {wolves.Title}");
                    Console.WriteLine($"{herbs.Id}: {herbs.Title}");

                    record Quest(string Id, string Title);
                    """,
                ExpectedOutput = "Z01-Q004: Wolves at the mill\nZ01-Q005: Herbs for the healer",
                Hint = "Two quests answer to Z01-Q004, and Single won't pick one. Give the herbs quest the id it should have had.",
                Solution = """
                    List<Quest> log =
                    [
                        new Quest("Z01-Q004", "Wolves at the mill"),
                        new Quest("Z01-Q005", "Herbs for the healer")
                    ];

                    Quest wolves = log.Single(q => q.Id == "Z01-Q004");
                    Quest herbs = log.Single(q => q.Title == "Herbs for the healer");

                    Console.WriteLine($"{wolves.Id}: {wolves.Title}");
                    Console.WriteLine($"{herbs.Id}: {herbs.Title}");

                    record Quest(string Id, string Title);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What's the difference between First and FirstOrDefault when nothing matches?",
                null,
                ["First stops with an InvalidOperationException; FirstOrDefault gives back the default value, such as null", "First gives back null; FirstOrDefault stops the program", "Both give back null", "Both give back the first item anyway"],
                0,
                "First insists that something is there. FirstOrDefault allows for nothing, and gives back the type's default value: null for a record, 0 for an int."),
            new QuizQuestion(
                "When does SingleOrDefault stop the program?",
                null,
                ["When more than one item matches", "When no item matches", "Never", "When exactly one item matches"],
                0,
                "SingleOrDefault gives back the default value when nothing matches, but two or more matches mean the data isn't what you said it was, so it stops with an InvalidOperationException."),
            new QuizQuestion(
                "What is big after this line?",
                "int[] rolls = [4, 9]; int big = rolls.FirstOrDefault(r => r > 10);",
                ["0", "null", "-1", "9"],
                0,
                "No roll is above 10, so FirstOrDefault gives back the default value for int, which is 0. Pass your own default, such as -1, when 0 could be a real answer."),
            new QuizQuestion(
                "Why is FirstOrDefault's result kept in a Monster? rather than a plain Monster?",
                "Monster? found = bestiary.FirstOrDefault(m => m.Level > 50);",
                ["It's null when nothing matches, and the ? says so, so nullable analysis makes you check", "Because FirstOrDefault always gives back null", "Because a ? makes the search faster", "It doesn't need to be: Monster works with no warning"],
                0,
                "The result can be null. Without the ?, you'd get warning CS8600, and using found.Name without a check would be warning CS8602."),
            new QuizQuestion(
                "Which should find a quest by an id that must be unique?",
                null,
                ["Single, which also catches two quests sharing the id", "First, which is faster", "Last", "Where"],
                0,
                "Single gives back the one match, and stops the program if there are two, so a duplicated id is caught at once instead of the wrong quest being shown."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.5.c1", "What do First and Last give back?", "One item: the first or last in the sequence, or the first or last that passes the test you give them. They stop the program if there's none."),
            new RecapCard("3.8.5.c2", "What does Single check?", "That exactly one item matches. It stops with an InvalidOperationException if there's none, or more than one."),
            new RecapCard("3.8.5.c3", "What do the OrDefault forms give back when there's nothing?", "The type's default value: null for a record or class, 0 for an int, false for a bool. Or the default you pass as the last argument."),
            new RecapCard("3.8.5.c4", "Which need a sequence that isn't empty?", "First and Last need at least one match, and Single exactly one. FirstOrDefault and LastOrDefault never stop; SingleOrDefault only stops for two or more."),
        ],
    };

    private static LessonContent AnyAllAndContains() => new()
    {
        LessonId = "3.8.6",
        Concept = """
            Some questions want neither a list nor one item, but a yes or a no. Is any monster in this cave undead? Is every hero in the party level 5 or more? Is the Wolf in the bestiary? Any, All and Contains answer with a bool, and they answer straight away.

            **Why you'd want them.** Games are full of yes-or-no checks. A crypt door opens only when every rune is lit. A warning appears if any foe nearby is awake. The journal asks whether you've ever met a Ghoul before it shows its entry. With a loop, each check is a bool, a foreach, an if and a break. With LINQ, each is one call that reads like the question.

            Think of a captain at the gate. "Is anyone here a healer?" She stops asking as soon as one hand goes up. "Is everyone ready?" She stops at the first person who says no. And "Is Bram here?" is a question about one name.

            **The smallest program:**

            ```
            List<Monster> cave =
            [
                new Monster("Wolf", "Beast", 2, 40),
                new Monster("Ghoul", "Undead", 5, 75),
                new Monster("Bandit", "Humanoid", 4, 60)
            ];

            bool anyUndead = cave.Any(m => m.Family == "Undead");
            bool allWeak = cave.All(m => m.Level < 5);
            Console.WriteLine($"Any undead: {anyUndead}. All below level 5: {allWeak}.");

            record Monster(string Name, string Family, int Level, int Health);
            ```

            ```text
            Any undead: True. All below level 5: False.
            ```

            **Piece by piece:**

            - `Any(m => m.Family == "Undead")` gives back true if at least one item passes the test. The Ghoul does, so it's true.
            - `All(m => m.Level < 5)` gives back true only if every item passes. The Ghoul is level 5, so it's false.
            - Both take a predicate, like Where and First, and both give back a bool: no sequence, no item.
            - `Any()` with no lambda asks whether there's anything at all. `cave.Where(m => m.Level > 8).Any()` asks whether the search found anything, the same as `cave.Any(m => m.Level > 8)`.

            **They stop early.** Any stops at the first item that passes, and All at the first that fails: once the answer is known, the rest aren't looked at. It's the **short-circuit** of && and || (lesson 1.12.6), for a whole sequence.

            **Empty sequences.** `Any()` of an empty sequence is false: there's nothing in it. And All of an empty sequence is true. All is looking for an item that fails, and with no items, it finds none. A quest with no objectives yet would count as complete, so check that there's something there first: `objectives.Any() && objectives.All(o => o.Done)`.

            **Contains.** `Contains(value)` asks whether a value is in the sequence: `cave.Select(m => m.Name).Contains("Wolf")` is true. It compares with the items' own idea of equality: strings by their characters, and records by their values (lesson 2.12.4), so `cave.Contains(new Monster("Wolf", "Beast", 2, 40))` is true, though it's a new object. To ignore capitals, hand it a comparer, as dictionaries took one in lesson 3.2.9: `names.Contains("wolf", StringComparer.OrdinalIgnoreCase)`.

            **List's own versions.** A list already has Exists and TrueForAll (lesson 3.6.2) and its own Contains (lesson 3.1.5). Any, All and LINQ's Contains do the same jobs for any sequence: an array, a set, or a query's result. For a list, `Count > 0` (lesson 3.1.2) asks the same as `Any()`; a query has no Count property, and Any() is how to ask it.

            **The rules:**

            1. `Any(test)` is true if at least one item passes; `Any()` is true if there are any items at all.
            2. `All(test)` is true if every item passes, and true for an empty sequence.
            3. `Contains(value)` is true if the value is in the sequence, compared by the items' own equality, or by a comparer you pass.
            4. All three give back a bool, straight away, and stop as soon as they know the answer.

            **Common mistakes:**

            - Not putting the ! in the right place. `!cave.All(m => m.Level < 5)` means not all are below 5, so at least one is 5 or more. `cave.All(m => m.Level >= 5)` means every one is. **De Morgan's laws** (lesson 1.12.6) turn one into the other: not all below 5 is the same as any at 5 or more.
            - Trusting All on an empty sequence. A door with no runes isn't a door whose runes are all lit.
            - `cave.Contains("Wolf")` on a list of monsters. It doesn't compile: the list holds Monsters, not names. Select the names first.
            - Forgetting capitals: `names.Contains("wolf")` is false when the name is Wolf. Pass StringComparer.OrdinalIgnoreCase.
            """,
        UnderTheHood = """
            **Stopping early.** Any and All stop as soon as they know: in the words of Microsoft's documentation for All, the walk "is stopped as soon as the result can be determined". On a sequence of a thousand monsters, Any finds a Ghoul at index 2 after looking at three, and All finds a level 9 monster in a list of weak ones the moment it reaches it. A loop you wrote yourself would need a break to do as well.

            **Contains uses the collection's own search when it can.** If the sequence is a collection that keeps the ICollection<T> promise (lesson 3.4.2), such as a list or a set, LINQ's Contains (the form without a comparer) calls that collection's own Contains. So a HashSet answers in one quick step, by hash code (lesson 3.2.10), and a list does its linear search. Any other sequence, such as the result of a Select, is walked from the start until a match turns up.

            **What equal means.** Contains asks each item whether it equals the value, using the default equality comparer for the type. A record answers with value equality: same type, same values. A class that doesn't define equality of its own answers with reference equality (lesson 2.15.1): only the very same object counts. That's why a new Monster record with the Wolf's values is found, but a new object of a plain class with the same data wouldn't be.

            **Why All of nothing is true.** All is really asking "is there an item that fails?" and answering the opposite. With no items, there's no failure, so the answer is true. Mathematicians call that vacuously true. It's correct, and it's surprising, which is why it catches people out.
            """,
        Examples =
        [
            new WorkedExample(
                "Is there? Are they all?",
                """
                List<Monster> cave =
                [
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Bandit", "Humanoid", 4, 60)
                ];

                if (cave.Any(m => m.Family == "Undead"))
                {
                    Console.WriteLine("Bring holy water.");
                }

                if (cave.All(m => m.Level <= 5))
                {
                    Console.WriteLine("Nothing here is above level 5.");
                }

                bool anyStrong = cave.Where(m => m.Health >= 100).Any();
                Console.WriteLine($"Anything with 100 health or more: {anyStrong}");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Bring holy water.
                Nothing here is above level 5.
                Anything with 100 health or more: False
                ```

                Any finds the Ghoul, the second monster, and stops there. All checks every monster's level against 5, and all three pass, so it's true. The last check runs a Where, then asks whether it found anything at all with Any(), which is the same as `cave.Any(m => m.Health >= 100)`.

                **Try this:** add a Cave bear, level 6 with 110 health. The first answer stays the same, and the other two change.
                """),
            new WorkedExample(
                "All of nothing",
                """
                List<Objective> wolves = [new Objective("Kill 3 wolves", true), new Objective("Return to the miller", false)];
                List<Objective> herbs = [new Objective("Pick 5 ember-moss", true)];
                List<Objective> bell = [];

                Console.WriteLine($"Wolves, all done: {wolves.All(o => o.Done)}");
                Console.WriteLine($"Herbs, all done: {herbs.All(o => o.Done)}");
                Console.WriteLine($"Bell, all done: {bell.All(o => o.Done)}");
                Console.WriteLine($"Bell, really complete: {bell.Any() && bell.All(o => o.Done)}");

                record Objective(string Text, bool Done);
                """,
                """
                This prints:

                ```text
                Wolves, all done: False
                Herbs, all done: True
                Bell, all done: True
                Bell, really complete: False
                ```

                The wolves quest has one objective still to do, so All is false. The herbs quest has only one, and it's done. The bell quest has no objectives at all, so All finds nothing that fails and says true. The last line asks the real question: is there something to do, and is all of it done? Any() is false, so && stops there.

                **Try this:** put the objective `new Objective("Find the bell", false)` in the bell quest. Both bell lines become False, and for the right reason.
                """),
            new WorkedExample(
                "Contains: names, records and capitals",
                """
                List<Monster> bestiary =
                [
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Ghoul", "Undead", 5, 75)
                ];

                var names = bestiary.Select(m => m.Name);
                Console.WriteLine($"Wolf: {names.Contains("Wolf")}");
                Console.WriteLine($"wolf: {names.Contains("wolf")}");
                Console.WriteLine($"wolf, any capitals: {names.Contains("wolf", StringComparer.OrdinalIgnoreCase)}");

                Monster sighting = new Monster("Ghoul", "Undead", 5, 75);
                Console.WriteLine($"Seen this Ghoul before: {bestiary.Contains(sighting)}");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Wolf: True
                wolf: False
                wolf, any capitals: True
                Seen this Ghoul before: True
                ```

                names is a query of strings, and Contains looks through it for one equal to the value. "wolf" isn't equal to "Wolf", because strings compare by their characters, capitals and all, until StringComparer.OrdinalIgnoreCase says otherwise. The last line makes a new Monster, a different object from the one in the list, but records compare by value, so it counts.

                **Try this:** change `record Monster` to a plain class with the same properties. The last line prints False: a class compares by reference unless it says otherwise.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [4, 9, 15];
                Console.WriteLine($"{rolls.Any(r => r > 10)} {rolls.All(r => r > 3)} {rolls.All(r => r > 5)}");
                """,
                "What does this print?",
                ["True True False", "True False False", "False True False", "15 True False"],
                0,
                "15 is above 10, so Any is true. Every roll is above 3, so the first All is true. 4 isn't above 5, so the second All is false. Any gives back a bool, not the roll it found."),
            new PredictQuestion(
                """
                List<int> wounds = [];
                Console.WriteLine($"{wounds.Any()} {wounds.All(w => w > 100)}");
                """,
                "What does this print?",
                ["False True", "False False", "True True", "It stops with an InvalidOperationException"],
                0,
                "An empty list has nothing in it, so Any() is false. All looks for a wound that fails the test, finds none, and gives back true. Neither needs the list to have anything in it."),
            new PredictQuestion(
                """
                List<Rune> runes = [new Rune("Fire"), new Rune("Ice")];
                List<Gem> gems = [new Gem("Ruby")];
                Console.WriteLine($"{runes.Contains(new Rune("Fire"))} {gems.Contains(new Gem("Ruby"))}");

                record Rune(string Name);

                class Gem(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                "What does this print?",
                ["True False", "True True", "False False", "False True"],
                0,
                "Contains compares with each type's own equality. A record compares its values, so the new Fire rune counts. Gem is a class with no equality of its own, so only the very same object would count, and the new Ruby is a different one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Ready for the crypt?",
                Prompt = """
                    Write a program with `int[] levels = [6, 8, 5, 7];`, the party's levels. Use Any and All to print:

                    ```text
                    Anyone level 8 or more: True
                    Everyone level 5 or more: True
                    Everyone level 6 or more: False
                    ```
                    """,
                ExpectedOutput = "Anyone level 8 or more: True\nEveryone level 5 or more: True\nEveryone level 6 or more: False",
                MustContain = [".Any(", ".All("],
                MustNotContain = ["more: True", "more: False"],
                Hint = "Any(level => level >= 8) is true if at least one passes; All(level => level >= 5) only if they all do. A bool prints as True or False.",
                Solution = """
                    int[] levels = [6, 8, 5, 7];

                    Console.WriteLine($"Anyone level 8 or more: {levels.Any(level => level >= 8)}");
                    Console.WriteLine($"Everyone level 5 or more: {levels.All(level => level >= 5)}");
                    Console.WriteLine($"Everyone level 6 or more: {levels.All(level => level >= 6)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Have we met?",
                Prompt = """
                    Write a program with this bestiary. Make `var names = bestiary.Select(m => m.Name);`, and use Contains on it to ask whether a Wolf and a Dragon are in the bestiary:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    ```text
                    Wolf in the bestiary: True
                    Dragon in the bestiary: False
                    ```
                    """,
                ExpectedOutput = "Wolf in the bestiary: True\nDragon in the bestiary: False",
                MustContain = [".Select(", ".Contains("],
                MustNotContain = ["bestiary: True", "bestiary: False"],
                Hint = "names is a sequence of strings, so names.Contains(\"Wolf\") asks whether that name is in it.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75)
                    ];

                    var names = bestiary.Select(m => m.Name);
                    Console.WriteLine($"Wolf in the bestiary: {names.Contains("Wolf")}");
                    Console.WriteLine($"Dragon in the bestiary: {names.Contains("Dragon")}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Out with the loop",
                Prompt = """
                    This program checks the cave for undead with a bool and a loop. Replace the loop with one call to Any. Then add a check with All: if every monster in the cave is below level 6, print `The cave is safe for a new hero.`, and otherwise `Too dangerous for a new hero.`. It should print:

                    ```text
                    Bring holy water.
                    The cave is safe for a new hero.
                    ```
                    """,
                StarterCode = """
                    List<Monster> cave =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25)
                    ];

                    bool undead = false;
                    foreach (Monster m in cave)
                    {
                        if (m.Family == "Undead")
                        {
                            undead = true;
                        }
                    }

                    Console.WriteLine(undead ? "Bring holy water." : "No undead here.");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Bring holy water.\nThe cave is safe for a new hero.",
                MustContain = [".Any(", ".All("],
                MustNotContain = ["foreach"],
                Hint = "The loop's if is the test: cave.Any(m => m.Family == \"Undead\"). The second check is All(m => m.Level < 6).",
                Solution = """
                    List<Monster> cave =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25)
                    ];

                    bool undead = cave.Any(m => m.Family == "Undead");
                    Console.WriteLine(undead ? "Bring holy water." : "No undead here.");

                    bool safe = cave.All(m => m.Level < 6);
                    Console.WriteLine(safe ? "The cave is safe for a new hero." : "Too dangerous for a new hero.");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Any capitals",
                Prompt = """
                    Write a program with `List<string> party = ["Ayla", "Bram", "Cole"];`. Print `Who are you looking for?`, read a name, and use Contains with StringComparer.OrdinalIgnoreCase to say whether that name is in the party, ignoring capitals. Print the name as it was typed. If the player types `BRAM`, it prints:

                    ```text
                    Who are you looking for?
                    BRAM is in the party.
                    ```

                    and if they type `dara`, the second line is `dara isn't in the party.`.
                    """,
                Input = ["BRAM"],
                ExpectedOutput = "Who are you looking for?\nBRAM is in the party.",
                MustContain = [".Contains(", "StringComparer.OrdinalIgnoreCase", "Console.ReadLine()"],
                MustNotContain = ["BRAM is"],
                Hint = "Read with Console.ReadLine() ?? \"\". Then party.Contains(name, StringComparer.OrdinalIgnoreCase) gives back a bool for an if.",
                Solution = """
                    List<string> party = ["Ayla", "Bram", "Cole"];

                    Console.WriteLine("Who are you looking for?");
                    string name = Console.ReadLine() ?? "";

                    if (party.Contains(name, StringComparer.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"{name} is in the party.");
                    }
                    else
                    {
                        Console.WriteLine($"{name} isn't in the party.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.8.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the rune doors",
                Prompt = """
                    Without looking back, write a program with a record `Rune(string Name, bool Lit)` and a method `void TryDoor(string side, List<Rune> runes)`. A door opens when every rune on it is lit, but a door with no runes at all is only a wall. Use Any() and All to print one line for each door:

                    - the north door has Fire (lit), Ice (lit) and Storm (not lit);
                    - the south door has no runes;
                    - the east door has Ember (lit) and Ash (lit).

                    ```text
                    The north door stays shut.
                    The south door has no runes: it's only a wall.
                    The east door opens.
                    ```
                    """,
                ExpectedOutput = "The north door stays shut.\nThe south door has no runes: it's only a wall.\nThe east door opens.",
                MustContain = ["record Rune(string Name, bool Lit)", ".Any()", ".All("],
                MustNotContain = ["north door", "east door opens"],
                Hint = "Check for no runes first, with !runes.Any(), because All of an empty list is true. Then All(rune => rune.Lit) decides between open and shut. [] makes an empty list for the south door.",
                Solution = """
                    TryDoor("north", [new Rune("Fire", true), new Rune("Ice", true), new Rune("Storm", false)]);
                    TryDoor("south", []);
                    TryDoor("east", [new Rune("Ember", true), new Rune("Ash", true)]);

                    void TryDoor(string side, List<Rune> runes)
                    {
                        if (!runes.Any())
                        {
                            Console.WriteLine($"The {side} door has no runes: it's only a wall.");
                        }
                        else if (runes.All(rune => rune.Lit))
                        {
                            Console.WriteLine($"The {side} door opens.");
                        }
                        else
                        {
                            Console.WriteLine($"The {side} door stays shut.");
                        }
                    }

                    record Rune(string Name, bool Lit);
                    """,
            },
            new Exercise
            {
                Id = "3.8.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Roll call",
                Prompt = """
                    The captain calls the roll, but the names on her list are in all sorts of capitals, so this program says everyone is missing. Fix the Contains so it ignores capitals. Then add a last line that uses All to say whether every hero in the party is level 4 or more. It should print:

                    ```text
                    AYLA: here
                    dara: missing
                    bram: here
                    Everyone here is level 4 or more: True
                    ```
                    """,
                StarterCode = """
                    List<Hero> party = [new Hero("Ayla", 6), new Hero("Bram", 4), new Hero("Cole", 5)];
                    string[] rollCall = ["AYLA", "dara", "bram"];
                    var names = party.Select(hero => hero.Name);

                    foreach (string name in rollCall)
                    {
                        string answer = names.Contains(name) ? "here" : "missing";
                        Console.WriteLine($"{name}: {answer}");
                    }

                    record Hero(string Name, int Level);
                    """,
                ExpectedOutput = "AYLA: here\ndara: missing\nbram: here\nEveryone here is level 4 or more: True",
                MustContain = ["StringComparer.OrdinalIgnoreCase", ".All("],
                MustNotContain = ["more: True"],
                Hint = "Contains takes a comparer as a second argument. The last line is party.All(hero => hero.Level >= 4), printed as a bool.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 6), new Hero("Bram", 4), new Hero("Cole", 5)];
                    string[] rollCall = ["AYLA", "dara", "bram"];
                    var names = party.Select(hero => hero.Name);

                    foreach (string name in rollCall)
                    {
                        string answer = names.Contains(name, StringComparer.OrdinalIgnoreCase) ? "here" : "missing";
                        Console.WriteLine($"{name}: {answer}");
                    }

                    Console.WriteLine($"Everyone here is level 4 or more: {party.All(hero => hero.Level >= 4)}");

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.8.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Safe to rest?",
                Prompt = """
                    Write a program with a record `Foe(string Name, bool Awake, int Distance)` and a method `void Camp(string place, List<Foe> foes)`. Resting is safe unless some foe is awake within 30 paces. Keep that test in a `Func<Foe, bool>` called `danger`, use Any to decide, and when it isn't safe, use First with the same test to name the threat. Try three camps:

                    - Mill road: a Wolf, awake, 50 paces away, and a Bandit, asleep, 10 paces away;
                    - Crypt steps: a Ghoul, awake, 20 paces away, and a Rat swarm, asleep, 5 paces away;
                    - Ash field: no foes at all.

                    ```text
                    Mill road: safe to rest.
                    Crypt steps: the Ghoul is awake nearby. Keep watch.
                    Ash field: safe to rest.
                    ```
                    """,
                ExpectedOutput = "Mill road: safe to rest.\nCrypt steps: the Ghoul is awake nearby. Keep watch.\nAsh field: safe to rest.",
                MustContain = ["record Foe(string Name, bool Awake, int Distance)", "Func<Foe, bool> danger", ".Any(danger)", ".First(danger)"],
                MustNotContain = ["Mill road: safe", "the Ghoul is"],
                Hint = "Func<Foe, bool> danger = foe => foe.Awake && foe.Distance <= 30; can be handed to Any and to First by name. First is safe to call once Any has said there's a match.",
                Solution = """
                    Func<Foe, bool> danger = foe => foe.Awake && foe.Distance <= 30;

                    Camp("Mill road", [new Foe("Wolf", true, 50), new Foe("Bandit", false, 10)]);
                    Camp("Crypt steps", [new Foe("Ghoul", true, 20), new Foe("Rat swarm", false, 5)]);
                    Camp("Ash field", []);

                    void Camp(string place, List<Foe> foes)
                    {
                        if (foes.Any(danger))
                        {
                            Foe threat = foes.First(danger);
                            Console.WriteLine($"{place}: the {threat.Name} is awake nearby. Keep watch.");
                        }
                        else
                        {
                            Console.WriteLine($"{place}: safe to rest.");
                        }
                    }

                    record Foe(string Name, bool Awake, int Distance);
                    """,
            },
            new Exercise
            {
                Id = "3.8.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The three pillars",
                Prompt = """
                    A sealed crypt has three pillars, Ash, Bone and Cinder, kept in a `string[]` in that order, and a `List<string>` of the ones burning, which starts empty. Write the puzzle. In a loop, print `Command?` and read a line:

                    - `look` prints the burning pillars in name order (with Order and StringComparer.Ordinal), or `none`, and then the dark ones in the array's order, found with Where.
                    - `light NAME`, with any capitals, finds the pillar with FirstOrDefault, ignoring capitals. If there's none, print `There's no pillar called NAME.`, with the name as typed. If it's already burning, say so. Otherwise light it, and if All the pillars are now burning, print `The crypt door grinds open!` and stop.
                    - Anything else prints `Try look or light NAME.`
                    - If the input runs out, print `You leave the crypt sealed.` and stop.

                    If the player types `look`, `light bone`, `light moon`, `dance`, `light BONE`, `light ash`, `look` and `light cinder`, it prints:

                    ```text
                    Command?
                    Burning: none. Dark: Ash, Bone, Cinder.
                    Command?
                    You light the Bone pillar.
                    Command?
                    There's no pillar called moon.
                    Command?
                    Try look or light NAME.
                    Command?
                    The Bone pillar is already burning.
                    Command?
                    You light the Ash pillar.
                    Command?
                    Burning: Ash, Bone. Dark: Cinder.
                    Command?
                    You light the Cinder pillar.
                    The crypt door grinds open!
                    ```
                    """,
                Input = ["look", "light bone", "light moon", "dance", "light BONE", "light ash", "look", "light cinder"],
                ExpectedOutput = "Command?\nBurning: none. Dark: Ash, Bone, Cinder.\nCommand?\nYou light the Bone pillar.\nCommand?\nThere's no pillar called moon.\nCommand?\nTry look or light NAME.\nCommand?\nThe Bone pillar is already burning.\nCommand?\nYou light the Ash pillar.\nCommand?\nBurning: Ash, Bone. Dark: Cinder.\nCommand?\nYou light the Cinder pillar.\nThe crypt door grinds open!",
                MustContain = [".All(", ".Any()", ".Where(", ".FirstOrDefault(", "Console.ReadLine()"],
                MustNotContain = ["Burning: none", "Dark: Ash"],
                Hint = "pillars.All(p => burning.Contains(p)) asks whether every pillar is burning. burning.Any() tells look whether to print none. For light, line.Substring(6).Trim() is the name typed after \"light \".",
                Solution = """
                    string[] pillars = ["Ash", "Bone", "Cinder"];
                    List<string> burning = [];

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string? line = Console.ReadLine();
                        if (line is null)
                        {
                            Console.WriteLine("You leave the crypt sealed.");
                            break;
                        }

                        line = line.Trim();
                        if (line.Equals("look", StringComparison.OrdinalIgnoreCase))
                        {
                            string lit = burning.Any() ? string.Join(", ", burning.Order(StringComparer.Ordinal)) : "none";
                            var dark = pillars.Where(p => !burning.Contains(p));
                            Console.WriteLine($"Burning: {lit}. Dark: {string.Join(", ", dark)}.");
                        }
                        else if (line.StartsWith("light ", StringComparison.OrdinalIgnoreCase))
                        {
                            string typed = line.Substring(6).Trim();
                            string? pillar = pillars.FirstOrDefault(p => p.Equals(typed, StringComparison.OrdinalIgnoreCase));
                            if (pillar is null)
                            {
                                Console.WriteLine($"There's no pillar called {typed}.");
                            }
                            else if (burning.Contains(pillar))
                            {
                                Console.WriteLine($"The {pillar} pillar is already burning.");
                            }
                            else
                            {
                                burning.Add(pillar);
                                Console.WriteLine($"You light the {pillar} pillar.");
                                if (pillars.All(p => burning.Contains(p)))
                                {
                                    Console.WriteLine("The crypt door grinds open!");
                                    break;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Try look or light NAME.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.6.d1",
                Prompt = """
                    The quest log says the drowned bell quest is complete, but the quest hasn't even started: it has no objectives yet. A quest with no objectives should show `not started`. Fix Report, so it prints:

                    ```text
                    Wolves at the mill: in progress
                    Herbs for the healer: complete
                    The drowned bell: not started
                    ```
                    """,
                BrokenCode = """
                    Report("Wolves at the mill", [new Objective("Kill 3 wolves", true), new Objective("Return to the miller", false)]);
                    Report("Herbs for the healer", [new Objective("Pick 5 ember-moss", true)]);
                    Report("The drowned bell", []);

                    void Report(string title, List<Objective> objectives)
                    {
                        if (objectives.All(o => o.Done))
                        {
                            Console.WriteLine($"{title}: complete");
                        }
                        else
                        {
                            Console.WriteLine($"{title}: in progress");
                        }
                    }

                    record Objective(string Text, bool Done);
                    """,
                ExpectedOutput = "Wolves at the mill: in progress\nHerbs for the healer: complete\nThe drowned bell: not started",
                Hint = "All of an empty list is true, because no objective fails. Ask first whether there are any objectives at all.",
                Solution = """
                    Report("Wolves at the mill", [new Objective("Kill 3 wolves", true), new Objective("Return to the miller", false)]);
                    Report("Herbs for the healer", [new Objective("Pick 5 ember-moss", true)]);
                    Report("The drowned bell", []);

                    void Report(string title, List<Objective> objectives)
                    {
                        if (!objectives.Any())
                        {
                            Console.WriteLine($"{title}: not started");
                        }
                        else if (objectives.All(o => o.Done))
                        {
                            Console.WriteLine($"{title}: complete");
                        }
                        else
                        {
                            Console.WriteLine($"{title}: in progress");
                        }
                    }

                    record Objective(string Text, bool Done);
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.6.d2",
                Prompt = """
                    The journal checks names the player has typed against the bestiary, but it says the Wolf isn't there. Players type in any capitals. Fix the check, so it prints:

                    ```text
                    WOLF: in the bestiary
                    dragon: not in the bestiary
                    ```
                    """,
                BrokenCode = """
                    List<Monster> bestiary = [new Monster("Wolf", "Beast", 2, 40), new Monster("Ghoul", "Undead", 5, 75)];
                    string[] typed = ["WOLF", "dragon"];
                    var names = bestiary.Select(m => m.Name);

                    foreach (string name in typed)
                    {
                        string answer = names.Contains(name) ? "in the bestiary" : "not in the bestiary";
                        Console.WriteLine($"{name}: {answer}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "WOLF: in the bestiary\ndragon: not in the bestiary",
                Hint = "Contains compares strings exactly, capitals and all, unless you hand it a comparer that ignores them.",
                Solution = """
                    List<Monster> bestiary = [new Monster("Wolf", "Beast", 2, 40), new Monster("Ghoul", "Undead", 5, 75)];
                    string[] typed = ["WOLF", "dragon"];
                    var names = bestiary.Select(m => m.Name);

                    foreach (string name in typed)
                    {
                        string answer = names.Contains(name, StringComparer.OrdinalIgnoreCase) ? "in the bestiary" : "not in the bestiary";
                        Console.WriteLine($"{name}: {answer}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does cave.Any(m => m.Family == \"Undead\") give back?",
                null,
                ["true if at least one monster in the cave is undead", "The first undead monster", "Every undead monster", "true only if every monster is undead"],
                0,
                "Any answers yes or no: is there at least one item that passes the test? It doesn't hand back the item itself; First does that."),
            new QuizQuestion(
                "What does All give back for an empty sequence?",
                null,
                ["true, because no item fails the test", "false, because there's nothing to pass", "null", "It stops with an InvalidOperationException"],
                0,
                "All looks for an item that fails. An empty sequence has none, so the answer is true. Check Any() first when nothing at all should count as false."),
            new QuizQuestion(
                "When does Any(test) stop walking the sequence?",
                null,
                ["At the first item that passes the test", "At the first item that fails the test", "Only at the end", "After every item has been checked twice"],
                0,
                "Once one item passes, the answer is true whatever comes after, so Any stops there. All stops at the first item that fails."),
            new QuizQuestion(
                "What does this print?",
                "List<Monster> cave = [new Monster(\"Wolf\", 2)];\nConsole.WriteLine(cave.Contains(new Monster(\"Wolf\", 2)));\n\nrecord Monster(string Name, int Level);",
                ["True: records compare by value", "False: it's a different object", "It doesn't compile", "Wolf"],
                0,
                "Contains uses the type's own equality. A record's is value equality, so a new Monster with the same name and level is equal to the one in the list."),
            new QuizQuestion(
                "Which asks the same question as !bestiary.All(m => m.Level <= 8)?",
                null,
                ["bestiary.Any(m => m.Level > 8)", "bestiary.All(m => m.Level > 8)", "bestiary.Any(m => m.Level <= 8)", "!bestiary.Any(m => m.Level > 8)"],
                0,
                "Not all are level 8 or less means at least one is above 8. That's De Morgan's laws, for a whole sequence."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.6.c1", "What's the difference between Any(test) and All(test)?", "Any is true if at least one item passes; All is true only if every item passes. Both give back a bool."),
            new RecapCard("3.8.6.c2", "What do Any() and All give back for an empty sequence?", "Any() gives false, and All gives true, because no item fails. Check Any() first when nothing should count as false."),
            new RecapCard("3.8.6.c3", "How does Contains decide whether a value is there?", "With the items' own equality: records by value, plain classes by reference. Pass a comparer, such as StringComparer.OrdinalIgnoreCase, to choose."),
            new RecapCard("3.8.6.c4", "When do Any and All stop walking?", "As soon as the answer is known: Any at the first item that passes, All at the first that fails."),
        ],
    };

    private static LessonContent CountSumAverageMinAndMax() => new()
    {
        LessonId = "3.8.7",
        Concept = """
            Some questions about a sequence want one answer, not a shorter sequence. How many of the monsters are beasts? How much health do they have between them? What's the party's average level? What's the hardest hit of the fight? An **aggregate** is one value worked out from a whole sequence, such as its total, its smallest item or its average. LINQ has a method for each of the common ones: Count, Sum, Average, Min and Max.

            **Why you'd want it.** A game's screens are full of aggregates: the gold in the bag, the damage dealt in a fight, the toughest monster in a zone, how many quests are done. Until now, each one took a loop: a **running total** for a sum (lesson 1.5.5), a "biggest so far" variable for a maximum, a counter for a count. Each loop is a few lines, and each is a chance to start from the wrong value. With LINQ, each is one call that says what it means.

            Think of the innkeeper at closing time. She doesn't want the list of every coin taken today: she wants the total, the number of guests, and the biggest bill. One number from a whole drawer.

            **The smallest program:**

            ```
            int[] hits = [12, 18, 15, 21];

            Console.WriteLine($"Total: {hits.Sum()}");
            Console.WriteLine($"Average: {hits.Average()}");
            Console.WriteLine($"Lowest: {hits.Min()}");
            Console.WriteLine($"Highest: {hits.Max()}");
            Console.WriteLine($"Big hits: {hits.Count(hit => hit >= 15)}");
            ```

            ```text
            Total: 66
            Average: 16.5
            Lowest: 12
            Highest: 21
            Big hits: 3
            ```

            **Piece by piece:**

            - `hits.Sum()` adds up every item: 12 + 18 + 15 + 21 is 66. On ints, it gives back an int.
            - `hits.Average()` adds them up and divides by how many there are. It gives back a double, so the answer is 16.5, not 16: there's no whole-number division to trip over.
            - `hits.Min()` and `hits.Max()` give back the smallest and the largest item.
            - `hits.Count(hit => hit >= 15)` counts the items that pass a test, a predicate like Where's. 18, 15 and 21 pass, so it's 3. `Count()` with no test counts every item.
            - None of them gives back a sequence. Each walks the whole sequence there and then, and hands back one number.

            **Records: say which number.** A monster isn't a number, so for a sequence of records you hand the method a lambda that picks the number out, a Func<Monster, int>:

            ```
            int totalHealth = bestiary.Sum(m => m.Health);
            double averageLevel = bestiary.Average(m => m.Level);
            int highestLevel = bestiary.Max(m => m.Level);
            ```

            That's the same as Select first, then the plain method: `bestiary.Select(m => m.Health).Sum()`. The lambda just saves the extra step.

            **The value, or the item that has it.** `bestiary.Max(m => m.Health)` gives back 180: a number. Often you want the monster itself, the Grave knight. That's MaxBy: `Monster? toughest = bestiary.MaxBy(m => m.Health);`. MinBy gives back the item with the smallest value. Their type has a `?` because a sequence with no monsters in it has no toughest monster, and then they give back null.

            **Count, the property, and Count(), the method.** A list has a Count property (lesson 3.1.2) and an array has Length. Use them for a list's or an array's size. Count() is for a sequence that has neither, such as the result of Where, and for counting with a test.

            **Empty sequences.** Some aggregates have an answer for nothing, and some don't:

            - Count() and Count(test) give 0.
            - Sum gives 0.
            - Average, Min and Max of numbers stop the program with an InvalidOperationException, Sequence contains no elements. There's no average of nothing.
            - MinBy and MaxBy of records give null. Of plain numbers, such as ints, they stop the program the same way.

            When a sequence might be empty, check with Any() (lesson 3.8.6) before you ask for its average, smallest or largest.

            **The rules:**

            1. Count, Sum, Average, Min and Max each work out one value from a whole sequence, straight away.
            2. For records, hand them a lambda that picks out the number: `Sum(m => m.Health)`.
            3. Average gives back a double.
            4. Min and Max give back the smallest or largest value; MinBy and MaxBy give back the item that has it, which can be null.
            5. Count(test) counts the items that pass. For a list's size, use Count; for an array's, Length.
            6. Count and Sum of an empty sequence are 0. Average, Min and Max of an empty sequence of numbers stop the program, so check with Any() first.

            **Common mistakes:**

            - Max when you wanted the monster: `Monster toughest = bestiary.Max(m => m.Health);` is **CS0029**, Cannot implicitly convert type 'int' to 'Monster'. Max gives back the health. Use MaxBy.
            - MaxBy's answer in a Monster without the `?`: warning **CS8600**, because it can be null. Write `Monster?`, and read it with `?.` or check it for null.
            - The average in an int: `int average = hits.Average();` is **CS0266**, Cannot implicitly convert type 'double' to 'int'. Keep it in a double, and format it when you print it, as in `{average:F1}`.
            - Average, Min or Max of a filter that found nothing: an InvalidOperationException. Check with Any() first.
            - Count without brackets on a query, `found.Count`: a query has no Count property, only the Count() method, so it doesn't compile.
            """,
        UnderTheHood = """
            **Loops you've written before.** Each aggregate is a loop over the sequence, written once, inside .NET. Sum keeps a running total. Min and Max keep the best so far, starting from the first item, which is why they need at least one. Count adds 1 for each item that passes. Average keeps a total and a count, and divides at the end as a double.

            **Straight away.** Where and Select give back a sequence that hasn't been walked yet. An aggregate can't do that: its answer is one number, and the only way to know it is to walk the whole sequence. So it walks there and then. Lesson 3.8.9 looks closely at which LINQ methods run straight away and which wait.

            **Count looks before it walks.** If the sequence is a collection that already knows how many items it holds, such as a List, Count() reads that number instead of walking. That's why `party.Count()` gives the same answer as `party.Count`: it just takes a roundabout way to get it. With a test, or on a query, it has to walk.

            **Sum is checked.** Sum adds in a checked context (lesson 1.10.7). If the total gets bigger than int.MaxValue, it stops with an OverflowException instead of quietly wrapping round to a negative number. A gold total that suddenly went negative would be a much harder bug to find.

            **Why MaxBy can give back null.** For a sequence of records, an empty sequence has no item to give back, so MaxBy and MinBy give back null, the "no object" value. An int can't be null, so for a sequence of ints there's nothing sensible to give back, and they stop the program instead.
            """,
        Examples =
        [
            new WorkedExample(
                "The numbers of a fight",
                """
                int[] hits = [12, 18, 15, 21];

                Console.WriteLine($"Total: {hits.Sum()}");
                Console.WriteLine($"Average: {hits.Average()}");
                Console.WriteLine($"Lowest: {hits.Min()}");
                Console.WriteLine($"Highest: {hits.Max()}");
                Console.WriteLine($"Big hits: {hits.Count(hit => hit >= 15)}");
                """,
                """
                This prints:

                ```text
                Total: 66
                Average: 16.5
                Lowest: 12
                Highest: 21
                Big hits: 3
                ```

                Four hits from one fight. Sum adds them, 66. Average divides 66 by 4 as a double, 16.5. Min and Max pick out 12 and 21. Count with a test counts the hits of 15 or more: 18, 15 and 21.

                Each line walks the array once more, start to finish. That's fine: four numbers are nothing to walk.

                **Try this:** add a hit of 30 to the array. Every line changes, and none of the code has to.
                """),
            new WorkedExample(
                "The bestiary's numbers",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                Console.WriteLine($"Monsters: {bestiary.Count}");
                Console.WriteLine($"Beasts: {bestiary.Count(m => m.Family == "Beast")}");
                Console.WriteLine($"Total health: {bestiary.Sum(m => m.Health)}");
                Console.WriteLine($"Average level: {bestiary.Average(m => m.Level):F1}");
                Console.WriteLine($"Highest level: {bestiary.Max(m => m.Level)}");

                Monster? toughest = bestiary.MaxBy(m => m.Health);
                Monster? weakest = bestiary.MinBy(m => m.Health);
                Console.WriteLine($"Toughest: {toughest?.Name}");
                Console.WriteLine($"Weakest: {weakest?.Name}");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Monsters: 7
                Beasts: 3
                Total health: 580
                Average level: 4.9
                Highest level: 9
                Toughest: Grave knight
                Weakest: Rat swarm
                ```

                The first line uses the list's Count property: no LINQ is needed to know a list's size. The second counts with a test: the Rat swarm, the Wolf and the Cave bear are beasts.

                Sum, Average and Max each get a lambda that picks the number out of a monster. The levels add up to 34, and 34 / 7 is 4.857..., which `:F1` shows as 4.9.

                MaxBy and MinBy give back monsters, not numbers. Their type is Monster?, because they'd give back null for an empty bestiary, so the names are read with `?.`.

                **Try this:** change `MaxBy(m => m.Health)` to `MaxBy(m => m.Level)`. The Grave knight is still the answer: he has the highest level too. Then try MinBy by level.
                """),
            new WorkedExample(
                "When there's nothing to count",
                """
                List<Monster> bestiary =
                [
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Bandit", "Humanoid", 4, 60)
                ];

                var dragons = bestiary.Where(m => m.Family == "Dragon");

                Console.WriteLine($"Dragons: {dragons.Count()}");
                Console.WriteLine($"Their health: {dragons.Sum(m => m.Health)}");

                Monster? biggest = dragons.MaxBy(m => m.Health);
                Console.WriteLine($"Biggest: {biggest?.Name ?? "none"}");

                if (dragons.Any())
                {
                    Console.WriteLine($"Average level: {dragons.Average(m => m.Level):F1}");
                }
                else
                {
                    Console.WriteLine("No dragons, so no average level.");
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Dragons: 0
                Their health: 0
                Biggest: none
                No dragons, so no average level.
                ```

                The filter finds no dragons. That's fine for Count and Sum, which both give 0, and for MaxBy, which gives back null, so `?? "none"` steps in.

                Average is different: an average of nothing doesn't exist, and asking for one would stop the program with an InvalidOperationException. `dragons.Any()` checks first, so Average is only called when there's something to average.

                **Try this:** add a dragon to the bestiary, `new Monster("Ember drake", "Dragon", 8, 160)`, and run it again. Every line has an answer now.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] gold = [5, 12, 0, 8];
                Console.WriteLine(gold.Count(g => g > 4) + gold.Sum());
                """,
                "What does this print?",
                ["28", "29", "25", "4"],
                0,
                "Three amounts are more than 4: 5, 12 and 8, so the Count is 3. The Sum of all four is 25. 3 + 25 is 28."),
            new PredictQuestion(
                """
                int[] levels = [3, 4];
                Console.WriteLine(levels.Average());
                """,
                "What does this print?",
                ["3.5", "3", "4", "7"],
                0,
                "Average gives back a double, so 7 divided by 2 is 3.5. No whole-number division happens, even though the items are ints."),
            new PredictQuestion(
                """
                List<Monster> foes = [new Monster("Wolf", 40), new Monster("Ghoul", 75)];
                Console.WriteLine(foes.Max(m => m.Health));
                Console.WriteLine(foes.MaxBy(m => m.Health)?.Name);

                record Monster(string Name, int Health);
                """,
                "What does this print?",
                ["75, then Ghoul", "Ghoul, then Ghoul", "75, then 75", "Ghoul, then 75"],
                0,
                "Max gives back the largest value the lambda picks out: the health, 75. MaxBy gives back the item with that value: the Ghoul, whose Name is printed."),
            new PredictQuestion(
                """
                int[] rolls = [];
                Console.WriteLine(rolls.Sum());
                Console.WriteLine(rolls.Max());
                """,
                "What happens?",
                ["It prints 0, then stops with an InvalidOperationException", "It prints 0, then 0", "It stops at once with an InvalidOperationException", "It prints nothing"],
                0,
                "The sum of no numbers is 0, so the first line is fine. There's no largest of no numbers, so Max stops the program: Sequence contains no elements."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A fight's totals",
                Prompt = """
                    Write a program with the hits `int[] hits = [14, 22, 9, 17];` that uses Sum, Max and Min to print:

                    ```text
                    Total damage: 62
                    Highest hit: 22
                    Lowest hit: 9
                    ```
                    """,
                ExpectedOutput = "Total damage: 62\nHighest hit: 22\nLowest hit: 9",
                MustContain = [".Sum()", ".Max()", ".Min()"],
                MustNotContain = ["62", "hit: 22", "hit: 9"],
                Hint = "Each one is the array's name, a dot, and the method with empty brackets, such as hits.Sum(). Put each inside an interpolated string.",
                Solution = """
                    int[] hits = [14, 22, 9, 17];

                    Console.WriteLine($"Total damage: {hits.Sum()}");
                    Console.WriteLine($"Highest hit: {hits.Max()}");
                    Console.WriteLine($"Lowest hit: {hits.Min()}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Good rolls",
                Prompt = """
                    Write a program with the rolls `int[] rolls = [3, 6, 2, 5, 6];` that prints their average, and how many rolls were 5 or more, with Count and a lambda:

                    ```text
                    Average roll: 4.4
                    Rolls of 5 or more: 3
                    ```
                    """,
                ExpectedOutput = "Average roll: 4.4\nRolls of 5 or more: 3",
                MustContain = [".Average()", ".Count(", "=>"],
                MustNotContain = ["4.4", "more: 3"],
                Hint = "Average needs no lambda for a sequence of ints. Count takes a test, like Where: roll => roll >= 5.",
                Solution = """
                    int[] rolls = [3, 6, 2, 5, 6];

                    Console.WriteLine($"Average roll: {rolls.Average()}");
                    Console.WriteLine($"Rolls of 5 or more: {rolls.Count(roll => roll >= 5)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.7.e3",
                Tier = ExerciseTier.Core,
                Title = "The bestiary's totals",
                Prompt = """
                    Write a program with this bestiary:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    Use Count with a test, Sum and Max, each with a lambda, to print how many are undead, their total health and the highest level:

                    ```text
                    Undead: 2
                    Total health: 355
                    Highest level: 9
                    ```
                    """,
                ExpectedOutput = "Undead: 2\nTotal health: 355\nHighest level: 9",
                MustContain = [".Count(", ".Sum(", ".Max(", "=>"],
                MustNotContain = ["355", "Undead: 2", "level: 9"],
                Hint = "A monster isn't a number, so hand Sum and Max a lambda that picks one out: m => m.Health. Count's lambda is a test: m => m.Family == \"Undead\".",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    Console.WriteLine($"Undead: {bestiary.Count(m => m.Family == "Undead")}");
                    Console.WriteLine($"Total health: {bestiary.Sum(m => m.Health)}");
                    Console.WriteLine($"Highest level: {bestiary.Max(m => m.Level)}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Which one, not how much",
                Prompt = """
                    This program prints `Toughest: 180`: the toughest monster's health, not the monster. Change it to use MaxBy, so it prints the monster's name, and add a line that uses MinBy to find the weakest:

                    ```text
                    Toughest: Grave knight
                    Weakest: Wolf
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    int toughest = bestiary.Max(m => m.Health);
                    Console.WriteLine($"Toughest: {toughest}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Toughest: Grave knight\nWeakest: Wolf",
                MustContain = [".MaxBy(", ".MinBy(", "Monster?"],
                MustNotContain = [".Max(", "Toughest: Grave", "Weakest: Wolf"],
                Hint = "MaxBy gives back a Monster?, so the variable's type changes too. Read the name with ?.Name.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    Monster? toughest = bestiary.MaxBy(m => m.Health);
                    Monster? weakest = bestiary.MinBy(m => m.Health);
                    Console.WriteLine($"Toughest: {toughest?.Name}");
                    Console.WriteLine($"Weakest: {weakest?.Name}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the party's levels",
                Prompt = """
                    Without looking back, write a program with `int[] levels = [7, 4, 9, 5];` that prints the size of the party, with Length, and then, with LINQ, the total, average, lowest and highest level:

                    ```text
                    Party of 4
                    Total levels: 25
                    Average level: 6.25
                    Lowest: 4
                    Highest: 9
                    ```
                    """,
                ExpectedOutput = "Party of 4\nTotal levels: 25\nAverage level: 6.25\nLowest: 4\nHighest: 9",
                MustContain = [".Length", ".Sum()", ".Average()", ".Min()", ".Max()"],
                MustNotContain = ["25", "6.25", "Lowest: 4", "Highest: 9"],
                Hint = "An array knows its own size, so Length needs no LINQ. The other four are methods with empty brackets. Average's answer is a double, and 6.25 prints as it is.",
                Solution = """
                    int[] levels = [7, 4, 9, 5];

                    Console.WriteLine($"Party of {levels.Length}");
                    Console.WriteLine($"Total levels: {levels.Sum()}");
                    Console.WriteLine($"Average level: {levels.Average()}");
                    Console.WriteLine($"Lowest: {levels.Min()}");
                    Console.WriteLine($"Highest: {levels.Max()}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What the haul is worth",
                Prompt = """
                    Write a program with this bag:

                    ```
                    List<Item> bag =
                    [
                        new Item("Wolf pelt", "Common", 2, 4),
                        new Item("Rusty sword", "Common", 3, 6),
                        new Item("Ghoul's ring", "Rare", 5, 45),
                        new Item("Bear claw", "Uncommon", 6, 12)
                    ];

                    record Item(string Name, string Rarity, int Level, int Price);
                    ```

                    Print the price of the whole bag, how many items are Common, and the price of everything that isn't Common, with Where and then Sum:

                    ```text
                    Bag value: 67 gold
                    Common items: 2
                    Worth keeping: 57 gold
                    ```
                    """,
                ExpectedOutput = "Bag value: 67 gold\nCommon items: 2\nWorth keeping: 57 gold",
                MustContain = [".Sum(", ".Count(", ".Where("],
                MustNotContain = ["67", "57", "items: 2"],
                Hint = "For the last line, filter first and add up what's left: bag.Where(...) keeps the items that aren't Common, then .Sum(item => item.Price) totals their prices.",
                Solution = """
                    List<Item> bag =
                    [
                        new Item("Wolf pelt", "Common", 2, 4),
                        new Item("Rusty sword", "Common", 3, 6),
                        new Item("Ghoul's ring", "Rare", 5, 45),
                        new Item("Bear claw", "Uncommon", 6, 12)
                    ];

                    Console.WriteLine($"Bag value: {bag.Sum(item => item.Price)} gold");
                    Console.WriteLine($"Common items: {bag.Count(item => item.Rarity == "Common")}");
                    Console.WriteLine($"Worth keeping: {bag.Where(item => item.Rarity != "Common").Sum(item => item.Price)} gold");

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.8.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The quest log's progress",
                Prompt = """
                    Write a program with this quest log:

                    ```
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "Wolves at the mill", 2, true),
                        new Quest("Z01-Q002", "The bandit toll", 4, true),
                        new Quest("Z01-Q003", "Ghouls in the barrow", 5, false),
                        new Quest("Z01-Q004", "The bear's cave", 6, false),
                        new Quest("Z01-Q005", "Ash on the wind", 7, false)
                    ];

                    record Quest(string Id, string Title, int Level, bool Done);
                    ```

                    Print how many quests are done out of all of them, the highest level of the quests done, and the average level of the quests left, with one decimal place:

                    ```text
                    Done: 2 of 5
                    Highest level done: 4
                    Average level left: 6.0
                    ```
                    """,
                ExpectedOutput = "Done: 2 of 5\nHighest level done: 4\nAverage level left: 6.0",
                MustContain = [".Count(", ".Max(", ".Average(", ":F1"],
                MustNotContain = ["Done: 2", "done: 4", "6.0"],
                Hint = "Done is already a bool, so it can be the whole test: quest => quest.Done. For the last two lines, filter with Where first, then ask Max or Average for the level.",
                Solution = """
                    List<Quest> log =
                    [
                        new Quest("Z01-Q001", "Wolves at the mill", 2, true),
                        new Quest("Z01-Q002", "The bandit toll", 4, true),
                        new Quest("Z01-Q003", "Ghouls in the barrow", 5, false),
                        new Quest("Z01-Q004", "The bear's cave", 6, false),
                        new Quest("Z01-Q005", "Ash on the wind", 7, false)
                    ];

                    Console.WriteLine($"Done: {log.Count(quest => quest.Done)} of {log.Count}");
                    Console.WriteLine($"Highest level done: {log.Where(quest => quest.Done).Max(quest => quest.Level)}");
                    Console.WriteLine($"Average level left: {log.Where(quest => !quest.Done).Average(quest => quest.Level):F1}");

                    record Quest(string Id, string Title, int Level, bool Done);
                    """,
            },
            new Exercise
            {
                Id = "3.8.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The battle report",
                Prompt = """
                    After a fight, the game shows a report built from its log. Write a program with this log:

                    ```
                    List<Hit> log =
                    [
                        new Hit("Ayla", 14, false),
                        new Hit("Wolf", 7, false),
                        new Hit("Ayla", 26, true),
                        new Hit("Wolf", 9, false),
                        new Hit("Ayla", 12, false),
                        new Hit("Wolf", 0, false)
                    ];

                    record Hit(string Attacker, int Damage, bool Critical);
                    ```

                    Print the number of rounds, then a line for each fighter, from a method `void ShowAttacker(string name)` that filters the log to that fighter's hits and prints their total damage, how many hits and their average a hit, with one decimal place. Then use MaxBy to print the biggest hit, adding ` (critical)` if it was one, and count the misses: hits of 0 damage.

                    ```text
                    Rounds: 6
                    Ayla: 52 damage in 3 hits, 17.3 a hit
                    Wolf: 16 damage in 3 hits, 5.3 a hit
                    Biggest hit: Ayla for 26 (critical)
                    Misses: 1
                    ```
                    """,
                ExpectedOutput = "Rounds: 6\nAyla: 52 damage in 3 hits, 17.3 a hit\nWolf: 16 damage in 3 hits, 5.3 a hit\nBiggest hit: Ayla for 26 (critical)\nMisses: 1",
                MustContain = ["void ShowAttacker(string name)", ".Sum(", ".Average(", ".MaxBy(", ".Count("],
                MustNotContain = ["52", "17.3", "Misses: 1", "Ayla for"],
                Hint = "Inside ShowAttacker, keep the filter in a variable, log.Where(hit => hit.Attacker == name), and ask it for Sum, Count() and Average. MaxBy gives back a Hit?, so check it isn't null before you read it.",
                Solution = """
                    List<Hit> log =
                    [
                        new Hit("Ayla", 14, false),
                        new Hit("Wolf", 7, false),
                        new Hit("Ayla", 26, true),
                        new Hit("Wolf", 9, false),
                        new Hit("Ayla", 12, false),
                        new Hit("Wolf", 0, false)
                    ];

                    Console.WriteLine($"Rounds: {log.Count}");
                    ShowAttacker("Ayla");
                    ShowAttacker("Wolf");

                    Hit? biggest = log.MaxBy(hit => hit.Damage);
                    if (biggest is not null)
                    {
                        string critical = biggest.Critical ? " (critical)" : "";
                        Console.WriteLine($"Biggest hit: {biggest.Attacker} for {biggest.Damage}{critical}");
                    }

                    Console.WriteLine($"Misses: {log.Count(hit => hit.Damage == 0)}");

                    void ShowAttacker(string name)
                    {
                        var hits = log.Where(hit => hit.Attacker == name);
                        Console.WriteLine($"{name}: {hits.Sum(hit => hit.Damage)} damage in {hits.Count()} hits, {hits.Average(hit => hit.Damage):F1} a hit");
                    }

                    record Hit(string Attacker, int Damage, bool Critical);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.7.d1",
                Prompt = """
                    This program stops with an InvalidOperationException: Sequence contains no elements. There are no spirits in this bestiary, so there's no highest level to find. Fix it so that, when there are none, it prints `No spirits to compare.` instead of the second line:

                    ```text
                    Spirits: 0
                    No spirits to compare.
                    ```
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60)
                    ];

                    var spirits = bestiary.Where(m => m.Family == "Spirit");

                    Console.WriteLine($"Spirits: {spirits.Count()}");
                    Console.WriteLine($"Strongest spirit: level {spirits.Max(m => m.Level)}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Spirits: 0\nNo spirits to compare.",
                Hint = "Max needs at least one item. Ask spirits.Any() first, and only call Max when it's true.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60)
                    ];

                    var spirits = bestiary.Where(m => m.Family == "Spirit");

                    Console.WriteLine($"Spirits: {spirits.Count()}");
                    if (spirits.Any())
                    {
                        Console.WriteLine($"Strongest spirit: level {spirits.Max(m => m.Level)}");
                    }
                    else
                    {
                        Console.WriteLine("No spirits to compare.");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.7.d2",
                Prompt = """
                    This program should print `Toughest: Grave knight`, but it doesn't compile: error **CS0029**, Cannot implicitly convert type 'int' to 'Monster'. Fix it so it finds the monster, not its health.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bandit", "Humanoid", 4, 60)
                    ];

                    Monster toughest = bestiary.Max(m => m.Health);
                    Console.WriteLine($"Toughest: {toughest.Name}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Toughest: Grave knight",
                Hint = "Max gives back the largest health, an int. The method that gives back the monster with the largest health ends in By, and its answer can be null.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bandit", "Humanoid", 4, 60)
                    ];

                    Monster? toughest = bestiary.MaxBy(m => m.Health);
                    Console.WriteLine($"Toughest: {toughest?.Name}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an aggregate?",
                null,
                ["One value worked out from a whole sequence, such as its total or its average", "A sequence with some items left out", "A sequence sorted from smallest to largest", "A list made from a query"],
                0,
                "Count, Sum, Average, Min and Max each walk a whole sequence and give back one value. Where and Select give back sequences instead."),
            new QuizQuestion(
                "What does bestiary.MaxBy(m => m.Health) give back?",
                null,
                ["The monster with the most health, or null if there are none", "The most health any monster has, as an int", "Every monster, sorted by health", "True if any monster has health"],
                0,
                "MaxBy gives back the item. Max(m => m.Health) would give back the number. MaxBy's type is Monster?, because an empty sequence has no toughest monster."),
            new QuizQuestion(
                "Which of these stops the program when hits is an empty int[]?",
                null,
                ["hits.Average()", "hits.Sum()", "hits.Count()", "hits.Count(h => h > 10)"],
                0,
                "Count of nothing is 0, and Sum of nothing is 0. There's no average of nothing, so Average stops with an InvalidOperationException. Check with Any() first."),
            new QuizQuestion(
                "What type does Average give back for a sequence of ints?",
                "int[] levels = [3, 4];",
                ["double, so levels.Average() is 3.5", "int, so levels.Average() is 3", "decimal", "The same type as the items"],
                0,
                "Average divides as a double, so there's no whole-number division. Store it in a double, and format it when you print it."),
            new QuizQuestion(
                "party is a List<Hero>. What's the best way to print how many heroes it holds?",
                null,
                ["party.Count, the list's own property", "party.Count(), the LINQ method", "party.Sum(h => 1)", "party.Length"],
                0,
                "A list already knows its size. Count() would get the same answer the roundabout way. Count() is for sequences with no Count of their own, such as a query, or for counting with a test."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.7.c1", "What is an aggregate?", "One value worked out from a whole sequence: its Count, Sum, Average, Min or Max."),
            new RecapCard("3.8.7.c2", "How do you add up a property of records?", "Hand Sum a lambda that picks it out: bestiary.Sum(m => m.Health). Average, Min and Max work the same way."),
            new RecapCard("3.8.7.c3", "What's the difference between Max and MaxBy?", "Max(m => m.Health) gives back the largest health, a number. MaxBy(m => m.Health) gives back the monster that has it, as a Monster?."),
            new RecapCard("3.8.7.c4", "What do the aggregates do with an empty sequence?", "Count and Sum give 0, and MinBy and MaxBy of records give null. Average, Min and Max of numbers stop with an InvalidOperationException, so check with Any() first."),
        ],
    };

    private static LessonContent TakeAndSkip() => new()
    {
        LessonId = "3.8.8",
        Concept = """
            Where keeps items by what they are. Sometimes you want items by where they are: the first three, everything after the first two, the last five lines of the log. `Take(n)` gives back the first n items of a sequence. `Skip(n)` leaves out the first n and gives back the rest. Together they cut any part you like out of a sequence.

            **Why you'd want it.** A bounty board shows the three biggest bounties, not all forty. A bestiary with sixty monsters doesn't fit on a phone's screen, so it shows a few at a time, with a page number. That's **paging**: showing a long list a part at a time, with Skip and Take.

            Think of a deck of cards. Take is dealing the top three. Skip is putting the top two aside and playing with the rest. A page is both: put aside the cards already seen, then deal the next handful.

            **The smallest program:**

            ```
            string[] line = ["Ayla", "Bram", "Cole", "Dara", "Eda"];

            Console.WriteLine(string.Join(", ", line.Take(2)));
            Console.WriteLine(string.Join(", ", line.Skip(2)));
            ```

            ```text
            Ayla, Bram
            Cole, Dara, Eda
            ```

            **Piece by piece:**

            - `line.Take(2)` gives back a sequence of the first two items: Ayla and Bram.
            - `line.Skip(2)` gives back a sequence of everything after the first two.
            - Like Where and Select, both give back an IEnumerable<string> and leave the array as it was.
            - Take(n) and Skip(n) with the same n split a sequence in two: between them, they hold every item once.

            **Top lists: sort, then take.** Take doesn't choose the best items, only the first ones. So for a top three, put the best first with OrderByDescending (lesson 3.8.4), then take: `bestiary.OrderByDescending(m => m.Health).Take(3)`.

            **Paging.** With pages of `size` items, numbered from 1, page `page` skips the pages before it and takes one page's worth:

            ```
            var onPage = bestiary.Skip((page - 1) * size).Take(size);
            ```

            Page 1 skips 0 items, page 2 skips one page, page 3 skips two. The number of pages is `(count + size - 1) / size`: whole-number division (lesson 1.10.1) rounded up, so 7 monsters at 3 a page make 3 pages, and the last holds only one.

            **From the end.** `TakeLast(n)` gives back the last n items, and `SkipLast(n)` everything but the last n. Take also takes a range (lesson 1.15.2): `line.Take(1..3)` gives back the items at indexes 1 and 2, Bram and Cole.

            **While a test passes.** `TakeWhile(test)` gives back items from the start for as long as they pass the test, and stops for good at the first one that fails. `SkipWhile(test)` skips those same items and gives back the rest, from the first failure on. Neither looks for more passing items after the first failure, which is how they differ from Where:

            ```
            int[] rolls = [6, 5, 2, 6, 4];
            Console.WriteLine(string.Join(", ", rolls.Where(roll => roll >= 5)));
            Console.WriteLine(string.Join(", ", rolls.TakeWhile(roll => roll >= 5)));
            Console.WriteLine(string.Join(", ", rolls.SkipWhile(roll => roll >= 5)));
            ```

            ```text
            6, 5, 6
            6, 5
            2, 6, 4
            ```

            **Too many, or too few.** None of these ever stops the program for asking too much. Take more than there are, and you get all of them. Take 0, or a negative number, and you get none. Skip past the end, and you get an empty sequence; Skip 0 and you get everything. A page past the last one is simply empty.

            **The rules:**

            1. Take(n) gives back the first n items; Skip(n) leaves out the first n and gives back the rest.
            2. Neither changes the source; both give back a sequence.
            3. For a top list, sort first, then Take.
            4. Page `page` of `size` items is `Skip((page - 1) * size).Take(size)`, and there are `(count + size - 1) / size` pages.
            5. TakeLast and SkipLast work from the end. TakeWhile and SkipWhile stop testing at the first item that fails.
            6. Asking for more items than there are is never an error: you get what there is.

            **Common mistakes:**

            - Taking before sorting: `bestiary.Take(3).OrderByDescending(m => m.Health)` sorts the first three monsters in the list, not the three toughest.
            - Skipping `page * size` with pages numbered from 1: page 1 then skips the whole first page.
            - Counting pages with `count / size`: 7 / 3 is 2, and the last monster never gets a page.
            - TakeWhile when you meant Where: it stops at the first item that fails, even if later ones would pass.
            - Indexing the result: `bestiary.Take(3)[0]` is **CS0021**, because a sequence has no positions. Lesson 3.8.5's First gives you the first item.
            """,
        UnderTheHood = """
            **Take stops asking.** Take hands out items one at a time, as they're asked for, and once it has handed out n, it tells whoever is walking it that the sequence is over. It never asks its source for item n + 1. That makes Take safe on a sequence that never ends, like lesson 3.4.5's XP table:

            ```
            foreach (int xp in XpTable().Take(4))
            {
                Console.WriteLine(xp);
            }

            IEnumerable<int> XpTable()
            {
                int xp = 165;
                while (true)
                {
                    yield return xp;
                    xp += xp / 10;
                }
            }
            ```

            That prints 165, 181, 199 and 218, with no counter and no break: Take does the stopping.

            **Skip still walks a lazy sequence.** On a lazy sequence, such as an iterator, Skip has to ask for the items it leaves out, one at a time, and throw them away. Whatever work makes those items is still done, even though you never see them.

            **Sorting reads everything.** OrderBy can't give back its first item until it has seen every item, because the last one might belong first. So `OrderByDescending(m => m.Health).Take(3)` still sorts the whole bestiary before Take gets its three. The answer is right; it's just worth knowing where the work goes.

            **TakeWhile is a while loop.** TakeWhile is a while loop over the sequence, ending at the first failure, and SkipWhile is the same loop, then the rest. Where is a foreach with an if inside: it tests every item, to the end.
            """,
        Examples =
        [
            new WorkedExample(
                "First in line, and the rest",
                """
                string[] line = ["Ayla", "Bram", "Cole", "Dara", "Eda"];

                Console.WriteLine($"Served now: {string.Join(", ", line.Take(2))}");
                Console.WriteLine($"Still waiting: {string.Join(", ", line.Skip(2))}");
                Console.WriteLine($"At the back: {string.Join(", ", line.TakeLast(1))}");
                """,
                """
                This prints:

                ```text
                Served now: Ayla, Bram
                Still waiting: Cole, Dara, Eda
                At the back: Eda
                ```

                Five travellers queue at the inn's counter, and the innkeeper serves two at a time. Take(2) gives back the two at the front. Skip(2) gives back everyone behind them. TakeLast(1) gives back the one at the very back.

                None of the three changes the array: each makes a sequence from it, and string.Join walks that sequence to make the text.

                **Try this:** change both 2s to 4. Then try 10: Take gives back all five, and Skip gives back nothing, so the second line ends after the colon.
                """),
            new WorkedExample(
                "The bounty board: the top three",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                var bounties = bestiary
                    .OrderByDescending(m => m.Health)
                    .Take(3)
                    .Select((m, i) => $"{i + 1}. {m.Name}: {m.Health} health");

                foreach (string bounty in bounties)
                {
                    Console.WriteLine(bounty);
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                1. Grave knight: 180 health
                2. Cave bear: 110 health
                3. Ash wraith: 90 health
                ```

                Three steps, one under another. OrderByDescending puts the toughest monster first. Take(3) keeps the first three of that order. Select, with the index form from lesson 3.8.3, turns each into a numbered line.

                The order of the steps matters. Take before sorting, and you'd get the first three monsters in the list, the Rat swarm, the Wolf and the Bandit, sorted among themselves.

                **Try this:** change OrderByDescending to OrderBy, and the board shows the three weakest instead.
                """),
            new WorkedExample(
                "The bestiary, a page at a time",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                int size = 3;
                int pages = (bestiary.Count + size - 1) / size;

                ShowPage(1);
                ShowPage(3);
                ShowPage(4);

                void ShowPage(int page)
                {
                    Console.WriteLine($"-- Page {page} of {pages} --");
                    var onPage = bestiary.Skip((page - 1) * size).Take(size);
                    if (!onPage.Any())
                    {
                        Console.WriteLine("(nothing here)");
                    }

                    foreach (Monster monster in onPage)
                    {
                        Console.WriteLine(monster.Name);
                    }
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                -- Page 1 of 3 --
                Rat swarm
                Wolf
                Bandit
                -- Page 3 of 3 --
                Grave knight
                -- Page 4 of 3 --
                (nothing here)
                ```

                Seven monsters at three a page: (7 + 3 - 1) / 3 is 9 / 3, so 3 pages. Page 1 skips 0 and takes 3. Page 3 skips 6, and only the Grave knight is left to take. Page 4 skips 9, past the end, and gets an empty sequence: no error, just nothing, which Any() spots.

                A real game wouldn't offer page 4 at all. It's here to show that asking past the end is safe.

                **Try this:** change size to 2. Now there are 4 pages, and page 4 holds the Grave knight.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] gold = [4, 9, 2, 7, 5];
                Console.WriteLine(string.Join(" ", gold.Skip(1).Take(3)));
                """,
                "What does this print?",
                ["9 2 7", "4 9 2", "9 2 7 5", "2 7 5"],
                0,
                "Skip(1) leaves out the 4. Take(3) then takes the first three of what's left: 9, 2 and 7."),
            new PredictQuestion(
                """
                int[] levels = [2, 3, 7, 1, 4];
                Console.WriteLine(string.Join(", ", levels.TakeWhile(level => level < 5)));
                """,
                "What does this print?",
                ["2, 3", "2, 3, 1, 4", "7, 1, 4", "2, 3, 7"],
                0,
                "TakeWhile stops for good at the first item that fails the test, the 7. The 1 and the 4 would pass, but TakeWhile never looks at them. Where would give 2, 3, 1, 4."),
            new PredictQuestion(
                """
                string[] party = ["Ayla", "Bram"];
                Console.WriteLine(party.Skip(5).Any());
                Console.WriteLine(string.Join(", ", party.Take(10)));
                """,
                "What does this print?",
                ["False, then Ayla, Bram", "True, then Ayla, Bram", "It stops: there aren't 5 items to skip", "False, then nothing"],
                0,
                "Skipping past the end gives an empty sequence, so Any() is False. Taking more than there are gives all of them. Neither is an error."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Two at the counter",
                Prompt = """
                    Write a program with the queue `string[] line = ["Ayla", "Bram", "Cole", "Dara", "Eda"];` that uses Take and Skip to print who is served now, the first two, and who is still waiting:

                    ```text
                    Next: Ayla, Bram
                    Waiting: Cole, Dara, Eda
                    ```
                    """,
                ExpectedOutput = "Next: Ayla, Bram\nWaiting: Cole, Dara, Eda",
                MustContain = [".Take(2)", ".Skip(2)"],
                MustNotContain = ["Next: Ayla", "Waiting: Cole"],
                Hint = "string.Join(\", \", line.Take(2)) makes the first line's names. Skip takes the same number.",
                Solution = """
                    string[] line = ["Ayla", "Bram", "Cole", "Dara", "Eda"];

                    Console.WriteLine($"Next: {string.Join(", ", line.Take(2))}");
                    Console.WriteLine($"Waiting: {string.Join(", ", line.Skip(2))}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.8.e2",
                Tier = ExerciseTier.Core,
                Title = "The three biggest bounties",
                Prompt = """
                    Write a program with the bounties `int[] bounties = [40, 120, 15, 90, 60, 75];` that prints the three biggest, biggest first, with OrderDescending and Take:

                    ```text
                    Top bounties: 120, 90, 75
                    ```
                    """,
                ExpectedOutput = "Top bounties: 120, 90, 75",
                MustContain = [".OrderDescending()", ".Take(3)"],
                MustNotContain = ["120, 90"],
                Hint = "Sort first, then take: bounties.OrderDescending() puts the biggest first, and .Take(3) keeps the first three of that order.",
                Solution = """
                    int[] bounties = [40, 120, 15, 90, 60, 75];

                    Console.WriteLine($"Top bounties: {string.Join(", ", bounties.OrderDescending().Take(3))}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Sort before you take",
                Prompt = """
                    This program should list the three toughest monsters, but it takes three first and sorts them afterwards, so it lists the Bandit, the Wolf and the Rat swarm. Put the steps in the right order so it prints:

                    ```text
                    Grave knight: 180
                    Cave bear: 110
                    Ash wraith: 90
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var toughest = bestiary.Take(3).OrderByDescending(m => m.Health);

                    foreach (Monster monster in toughest)
                    {
                        Console.WriteLine($"{monster.Name}: {monster.Health}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Grave knight: 180\nCave bear: 110\nAsh wraith: 90",
                MustContain = [".OrderByDescending(m => m.Health).Take(3)"],
                Hint = "Take only cuts; it doesn't choose. Sort the whole bestiary first, then keep the first three.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var toughest = bestiary.OrderByDescending(m => m.Health).Take(3);

                    foreach (Monster monster in toughest)
                    {
                        Console.WriteLine($"{monster.Name}: {monster.Health}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.8.e4",
                Tier = ExerciseTier.Core,
                Title = "A page of quests",
                Prompt = """
                    Write a program with these quests:

                    ```
                    string[] quests = ["Wolves at the mill", "The bandit toll", "Ghouls in the barrow", "The bear's cave", "Ash on the wind", "The knight's grave", "Rats in the cellar"];
                    ```

                    With `int page = 2;` and `int size = 3;`, use `Skip((page - 1) * size).Take(size)` to print page 2:

                    ```text
                    Page 2:
                    The bear's cave
                    Ash on the wind
                    The knight's grave
                    ```
                    """,
                ExpectedOutput = "Page 2:\nThe bear's cave\nAsh on the wind\nThe knight's grave",
                MustContain = ["(page - 1) * size", ".Skip(", ".Take(size)"],
                MustNotContain = ["Page 2:", ".Skip(3)"],
                Hint = "Page 2 skips one page, 3 quests, and takes the next 3. Print the heading with $\"Page {page}:\", then walk the page with foreach.",
                Solution = """
                    string[] quests = ["Wolves at the mill", "The bandit toll", "Ghouls in the barrow", "The bear's cave", "Ash on the wind", "The knight's grave", "Rats in the cellar"];
                    int page = 2;
                    int size = 3;

                    Console.WriteLine($"Page {page}:");
                    foreach (string quest in quests.Skip((page - 1) * size).Take(size))
                    {
                        Console.WriteLine(quest);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.8.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: every page",
                Prompt = """
                    Without looking back, write a program with `string[] names = ["Rat swarm", "Wolf", "Bandit", "Ghoul", "Cave bear", "Ash wraith", "Grave knight"];` and a page size of 2. Work out how many pages there are, then use a for loop to print every page on one line:

                    ```text
                    Page 1 of 4: Rat swarm, Wolf
                    Page 2 of 4: Bandit, Ghoul
                    Page 3 of 4: Cave bear, Ash wraith
                    Page 4 of 4: Grave knight
                    ```
                    """,
                ExpectedOutput = "Page 1 of 4: Rat swarm, Wolf\nPage 2 of 4: Bandit, Ghoul\nPage 3 of 4: Cave bear, Ash wraith\nPage 4 of 4: Grave knight",
                MustContain = [".Skip(", ".Take(", "for ("],
                MustNotContain = ["of 4", "Page 1"],
                Hint = "The pages are (names.Length + size - 1) / size. Loop page from 1 up to that, and join each page's names with string.Join.",
                Solution = """
                    string[] names = ["Rat swarm", "Wolf", "Bandit", "Ghoul", "Cave bear", "Ash wraith", "Grave knight"];
                    int size = 2;
                    int pages = (names.Length + size - 1) / size;

                    for (int page = 1; page <= pages; page++)
                    {
                        string onPage = string.Join(", ", names.Skip((page - 1) * size).Take(size));
                        Console.WriteLine($"Page {page} of {pages}: {onPage}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.8.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A hot streak",
                Prompt = """
                    A ranger's streak is the run of hits of 15 or more at the start of a fight. Write a program with `int[] hits = [22, 19, 25, 8, 21, 12];` that uses TakeWhile to find the streak, and SkipWhile to find the hits after it:

                    ```text
                    Streak: 22, 19, 25 (3 hits)
                    After the streak: 8, 21, 12
                    ```
                    """,
                ExpectedOutput = "Streak: 22, 19, 25 (3 hits)\nAfter the streak: 8, 21, 12",
                MustContain = [".TakeWhile(", ".SkipWhile("],
                MustNotContain = ["Streak: 22", "streak: 8", "(3 hits)"],
                Hint = "Both take the same test, hit => hit >= 15. The streak's Count() gives the number of hits. The 21 is 15 or more, but it comes after the streak has ended.",
                Solution = """
                    int[] hits = [22, 19, 25, 8, 21, 12];
                    var streak = hits.TakeWhile(hit => hit >= 15);
                    var rest = hits.SkipWhile(hit => hit >= 15);

                    Console.WriteLine($"Streak: {string.Join(", ", streak)} ({streak.Count()} hits)");
                    Console.WriteLine($"After the streak: {string.Join(", ", rest)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The end of the log",
                Prompt = """
                    The combat log only shows its last three lines. Write a program with this log:

                    ```
                    string[] log = ["You enter the barrow.", "A ghoul shambles out.", "You hit the ghoul for 18.", "The ghoul claws you for 9.", "You hit the ghoul for 21.", "The ghoul falls."];
                    ```

                    Use SkipLast and Count() to say how many older lines are hidden, then TakeLast to print the last three:

                    ```text
                    (3 older lines hidden)
                    The ghoul claws you for 9.
                    You hit the ghoul for 21.
                    The ghoul falls.
                    ```
                    """,
                ExpectedOutput = "(3 older lines hidden)\nThe ghoul claws you for 9.\nYou hit the ghoul for 21.\nThe ghoul falls.",
                MustContain = [".SkipLast(3)", ".TakeLast(3)", "foreach ("],
                MustNotContain = ["(3 older"],
                Hint = "log.SkipLast(3) is every line but the last three, so its Count() is how many are hidden. Then walk log.TakeLast(3) with foreach.",
                Solution = """
                    string[] log = ["You enter the barrow.", "A ghoul shambles out.", "You hit the ghoul for 18.", "The ghoul claws you for 9.", "You hit the ghoul for 21.", "The ghoul falls."];

                    Console.WriteLine($"({log.SkipLast(3).Count()} older lines hidden)");
                    foreach (string entry in log.TakeLast(3))
                    {
                        Console.WriteLine(entry);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.8.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bounty board, page by page",
                Prompt = """
                    Write a bounty board with these bounties:

                    ```
                    List<Bounty> board =
                    [
                        new Bounty("Wolf pack", 30, false),
                        new Bounty("Bandit chief", 120, false),
                        new Bounty("Rat king", 15, true),
                        new Bounty("Grave knight", 250, false),
                        new Bounty("Cave bear", 80, false),
                        new Bounty("Ash wraith", 95, false)
                    ];

                    record Bounty(string Target, int Reward, bool Claimed);
                    ```

                    The board shows only the bounties not yet claimed, biggest reward first, 2 to a page. Over and over, print `Which page?` and read a line. Stop when there's no more input. If the line is a page number that exists, print the page's heading and its bounties, numbered across the whole board, so page 3 starts at 5. Otherwise, print that there's no such page.

                    If the player types `1`, `3`, `9` and `two`, it prints:

                    ```text
                    Which page?
                    -- Page 1 of 3 --
                    1. Grave knight: 250 gold
                    2. Bandit chief: 120 gold
                    Which page?
                    -- Page 3 of 3 --
                    5. Wolf pack: 30 gold
                    Which page?
                    There's no page 9. Pages: 1 to 3.
                    Which page?
                    There's no page two. Pages: 1 to 3.
                    Which page?
                    ```
                    """,
                ExpectedOutput = "Which page?\n-- Page 1 of 3 --\n1. Grave knight: 250 gold\n2. Bandit chief: 120 gold\nWhich page?\n-- Page 3 of 3 --\n5. Wolf pack: 30 gold\nWhich page?\nThere's no page 9. Pages: 1 to 3.\nWhich page?\nThere's no page two. Pages: 1 to 3.\nWhich page?",
                Input = ["1", "3", "9", "two"],
                MustContain = [".Where(", ".OrderByDescending(", ".Skip(", ".Take("],
                MustNotContain = ["Grave knight: 250", "of 3 --", "Pages: 1 to 3"],
                Hint = "Keep the open bounties, sorted, in one variable, and work out the pages from its Count(). For each page, the number of a bounty is how many were skipped, plus its index on the page, plus 1: Select((bounty, i) => ...) gives you the index.",
                Solution = """
                    List<Bounty> board =
                    [
                        new Bounty("Wolf pack", 30, false),
                        new Bounty("Bandit chief", 120, false),
                        new Bounty("Rat king", 15, true),
                        new Bounty("Grave knight", 250, false),
                        new Bounty("Cave bear", 80, false),
                        new Bounty("Ash wraith", 95, false)
                    ];

                    int size = 2;
                    var open = board
                        .Where(bounty => !bounty.Claimed)
                        .OrderByDescending(bounty => bounty.Reward);
                    int pages = (open.Count() + size - 1) / size;

                    while (true)
                    {
                        Console.WriteLine("Which page?");
                        string? typed = Console.ReadLine();
                        if (typed is null)
                        {
                            break;
                        }

                        if (!int.TryParse(typed, out int page) || page < 1 || page > pages)
                        {
                            Console.WriteLine($"There's no page {typed}. Pages: 1 to {pages}.");
                            continue;
                        }

                        Console.WriteLine($"-- Page {page} of {pages} --");
                        int skipped = (page - 1) * size;
                        var lines = open
                            .Skip(skipped)
                            .Take(size)
                            .Select((bounty, i) => $"{skipped + i + 1}. {bounty.Target}: {bounty.Reward} gold");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    record Bounty(string Target, int Reward, bool Claimed);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.8.d1",
                Prompt = """
                    This program should print the first page of the bestiary, 3 to a page, but it prints the second page instead. Fix the paging so it prints:

                    ```text
                    Rat swarm, Wolf, Bandit
                    ```
                    """,
                BrokenCode = """
                    string[] names = ["Rat swarm", "Wolf", "Bandit", "Ghoul", "Cave bear", "Ash wraith", "Grave knight"];
                    int size = 3;
                    int page = 1;

                    Console.WriteLine(string.Join(", ", names.Skip(page * size).Take(size)));
                    """,
                ExpectedOutput = "Rat swarm, Wolf, Bandit",
                Hint = "Pages are numbered from 1, so page 1 should skip nothing. How many pages come before page 1?",
                Solution = """
                    string[] names = ["Rat swarm", "Wolf", "Bandit", "Ghoul", "Cave bear", "Ash wraith", "Grave knight"];
                    int size = 3;
                    int page = 1;

                    Console.WriteLine(string.Join(", ", names.Skip((page - 1) * size).Take(size)));
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.8.d2",
                Prompt = """
                    This program should list every roll of 5 or more, but it prints only `Good rolls: 6`. Fix it so it prints:

                    ```text
                    Good rolls: 6, 5, 6
                    ```
                    """,
                BrokenCode = """
                    int[] rolls = [6, 2, 5, 6, 1];
                    Console.WriteLine($"Good rolls: {string.Join(", ", rolls.TakeWhile(roll => roll >= 5))}");
                    """,
                ExpectedOutput = "Good rolls: 6, 5, 6",
                Hint = "TakeWhile stops for good at the first roll that fails, the 2. Which method tests every item, to the end?",
                Solution = """
                    int[] rolls = [6, 2, 5, 6, 1];
                    Console.WriteLine($"Good rolls: {string.Join(", ", rolls.Where(roll => roll >= 5))}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is paging?",
                null,
                ["Showing a long list a part at a time, with Skip and Take", "Sorting a list by a key", "Keeping only the items that pass a test", "Turning each item into a line of text"],
                0,
                "Each page skips the pages before it and takes one page's worth: Skip((page - 1) * size).Take(size)."),
            new QuizQuestion(
                "With 4 items to a page, numbered from 1, which call gives page 3?",
                null,
                ["Skip(8).Take(4)", "Skip(12).Take(4)", "Take(4).Skip(8)", "Skip(3).Take(4)"],
                0,
                "Page 3 skips the two pages before it, 2 × 4 = 8 items, then takes one page's worth. Taking first and skipping afterwards would leave nothing."),
            new QuizQuestion(
                "What does Take(10) give back for a list of 3 items?",
                null,
                ["All 3 items", "Nothing, because there aren't 10", "The 3 items, then 7 nulls", "It stops with an exception"],
                0,
                "Asking for more items than there are is never an error: Take gives back what there is."),
            new QuizQuestion(
                "What does this print?",
                "int[] rolls = [6, 2, 6]; Console.WriteLine(rolls.TakeWhile(r => r >= 5).Count());",
                ["1", "2", "3", "0"],
                0,
                "TakeWhile stops for good at the 2, the first roll that fails, so it gives back only the first 6. Where would give back both 6s."),
            new QuizQuestion(
                "Why doesn't bestiary.Take(3).OrderByDescending(m => m.Health) give the three toughest monsters?",
                null,
                ["It takes the first three in the list, then sorts only those", "Take can't come before OrderByDescending", "OrderByDescending puts the weakest first", "It does give the three toughest"],
                0,
                "Take doesn't choose: it cuts. Sort the whole bestiary first, then take three."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.8.c1", "What do Take(n) and Skip(n) do?", "Take(n) gives back the first n items. Skip(n) leaves out the first n and gives back the rest."),
            new RecapCard("3.8.8.c2", "How do you get page p, with s items to a page?", "Skip((p - 1) * s).Take(s). There are (count + s - 1) / s pages."),
            new RecapCard("3.8.8.c3", "How is TakeWhile different from Where?", "TakeWhile stops for good at the first item that fails its test. Where tests every item, to the end."),
            new RecapCard("3.8.8.c4", "What happens if you Take or Skip more items than there are?", "Nothing goes wrong: Take gives back all of them, and Skip gives back an empty sequence."),
        ],
    };

    private static LessonContent DeferredExecution() => new()
    {
        LessonId = "3.8.9",
        Concept = """
            When you write `var undead = bestiary.Where(m => m.Family == "Undead");`, no monster is looked at. Where gives back a plan: an object that knows the source and the test, and will use them later. The searching happens when something asks for the items: a foreach, string.Join, or a method such as Count. That's **deferred execution**: a query doesn't run when it's written, only when its results are asked for, such as by foreach or ToList. It's lesson 3.4.5's **lazy evaluation**, seen from LINQ's side.

            **Why you'd want it.** A plan costs nothing to make, so you can build a query a step at a time, adding a Where only if the player asked for one, and do the work once, at the end. Take(3) on a long list only looks at what it needs. And a query written once gives an up-to-date answer every time you walk it. But it surprises people: a query sees changes made after it was written, and it does all its work again every time it's walked.

            Think of an order slip at the inn: "all the undead, please". Writing the slip cooks nothing. Hand it to the kitchen and you get a plate; hand it in again and it's cooked again, from whatever is in the pantry by then. If you want to keep what you got, you put it in a box.

            **The smallest program:**

            ```
            List<string> party = ["Ayla", "Bram"];
            IEnumerable<string> shortNames = party.Where(name => name.Length <= 4);

            party.Add("Cole");
            Console.WriteLine(string.Join(", ", shortNames));
            ```

            ```text
            Ayla, Bram, Cole
            ```

            **Piece by piece:**

            - The second line makes the query. No name has been tested yet.
            - The third line adds Cole to the list, after the query was written.
            - string.Join walks the query, and only now does Where test each name: against the list as it is now, with three names in it. So Cole is there.

            **Watching the work happen.** A statement lambda (lesson 3.6.3) that prints a line each time it runs shows exactly when the testing happens:

            ```
            int[] levels = [3, 8, 5];
            var high = levels.Where(level =>
            {
                Console.WriteLine($"(testing {level})");
                return level > 4;
            });

            Console.WriteLine("Query written.");
            foreach (int found in high)
            {
                Console.WriteLine($"Found {found}");
            }
            ```

            ```text
            Query written.
            (testing 3)
            (testing 8)
            Found 8
            (testing 5)
            Found 5
            ```

            Nothing is tested until the foreach starts, and then the tests and the loop take turns: each item is tested when the foreach asks for the next one. Walk `high` a second time, and all three tests run again. (A real test should never print: it's here as a window.)

            **Captured variables are read late too.** A query's lambda is a closure (lesson 3.6.6), so it reads a **captured variable** when it runs, not when it was written. After `int minLevel = 3; var worthy = bestiary.Where(m => m.Level >= minLevel); minLevel = 6;`, walking worthy finds the monsters of level 6 and up.

            **Materialise: run it once and keep the results.** To **materialise** a query is to run it and keep its results in a list or an array, with ToList or ToArray:

            ```
            List<string> snapshot = party.Where(name => name.Length <= 4).ToList();
            ```

            ToList walks the query there and then, and puts what it found in a new List<string>. That list is a snapshot: change `party` afterwards and the snapshot stays as it was, and walking it does no testing at all. ToArray does the same into an array. (Lesson 3.1.9's ToArray was the list's own; LINQ's works on any sequence.)

            **At once, or later.** Methods whose answer is another query are deferred: Where, Select, OrderBy and ThenBy with their Descending forms, Take, Skip, TakeWhile and SkipWhile. Methods whose answer is one value, a list or an array run at once: First, Single, Last, Count, Sum, Average, Min, Max, Any, All, Contains, ToList and ToArray.

            **Don't change a list while a query over it is walked.** A query over a list walks the list. Removing from the list inside a foreach over the query stops the program with an InvalidOperationException, Collection was modified; enumeration operation may not execute, just as in lesson 3.1.7. Walk a materialised copy instead: `foreach (Monster fallen in foes.Where(foe => foe.Health == 0).ToList())`.

            **The rules:**

            1. A query that gives back a sequence is a plan: writing it runs nothing.
            2. It runs each time it's walked, and does all its work each time.
            3. It reads its source, and its captured variables, when it runs, not when it was written.
            4. Methods that give back one value, a list or an array run at once.
            5. ToList and ToArray materialise a query: they run it once and keep what it found.
            6. Materialise when you'll walk the results more than once, when the source will change and you want them as they are now, or before changing the list the query walks. Don't when you walk it once, or only need First, Any or Count.

            **Common mistakes:**

            - Expecting a query to remember the results from the moment it was written.
            - Removing from a list inside a foreach over a query of that list: InvalidOperationException, Collection was modified.
            - Walking a query with a slow test several times, and doing the slow work each time.
            - Calling ToList after every step "to be safe": it copies for nothing.
            - `List<Monster> weak = bestiary.Where(m => m.Level <= 3);` is **CS0266**: a query isn't a list. Add `.ToList()`.
            """,
        UnderTheHood = """
            **A plan, not a list.** Where gives back a small object that stores what it needs: the source and your lambda. It works like the iterators you wrote with yield return in lesson 3.4.4. When foreach calls GetEnumerator and then MoveNext on it, MoveNext asks the source for its next item and runs your lambda on it, one item at a time. Until then, the object just sits there, holding on to the list and the lambda.

            **A chain is plans inside plans.** Think of `bestiary.Where(...).Select(...)` as a Select plan wrapped round a Where plan wrapped round the list. When a foreach asks for an item, the Select step asks the Where step, and the Where step asks the list for items until one passes its test. That one item goes all the way through Select and out to the foreach before the next item is even looked at. That's why the tests and the loop take turns in the Concept's program.

            **Some steps must read everything.** Where, Select, Take and Skip pass items along one at a time. OrderBy can't: the item that belongs first might be the last one in the source, so the first time it's asked for an item, it reads the whole source and sorts it. It's still deferred, though: nothing is read until the query is walked.

            **What ToList does.** ToList makes a new list, walks the query to the end, and adds each item it gets. From then on, the list and the query have nothing to do with each other: the list holds what was found, and the query is still a plan you can run again.

            **Why LINQ works this way.** Plans cost nothing to build, so a query can be built a step at a time and run only when it's finished. A plan can be cut short, so Take(3) of a huge or endless sequence does only the work for three items. And one query, written once, gives an up-to-date answer every time it's walked.
            """,
        Examples =
        [
            new WorkedExample(
                "One query, two answers",
                """
                List<string> party = ["Ayla", "Bram"];
                IEnumerable<string> shortNames = party.Where(name => name.Length <= 4);

                Console.WriteLine($"At the gate: {string.Join(", ", shortNames)}");

                party.Add("Cole");
                party.Add("Desmond");

                Console.WriteLine($"At the inn: {string.Join(", ", shortNames)}");
                """,
                """
                This prints:

                ```text
                At the gate: Ayla, Bram
                At the inn: Ayla, Bram, Cole
                ```

                shortNames is written once, on the second line, but it runs twice: once for each string.Join. The first time, the list holds two names. By the second time, Cole and Desmond have joined, so the same query tests four names. Cole is short enough; Desmond, with 7 letters, isn't.

                The query never stored any names. It's a plan that says "the names in party of 4 letters or fewer", and each walk follows it again.

                **Try this:** add `party.Remove("Ayla");` just before the last line. The query's second answer loses her too.
                """),
            new WorkedExample(
                "Counting the work",
                """
                int[] levels = [3, 8, 5];
                int tests = 0;

                var high = levels.Where(level =>
                {
                    tests++;
                    return level > 4;
                });

                Console.WriteLine($"Tests so far: {tests}");
                Console.WriteLine($"High levels: {string.Join(", ", high)}");
                Console.WriteLine($"Tests so far: {tests}");
                Console.WriteLine($"How many: {high.Count()}");
                Console.WriteLine($"Tests so far: {tests}");
                """,
                """
                This prints:

                ```text
                Tests so far: 0
                High levels: 8, 5
                Tests so far: 3
                How many: 2
                Tests so far: 6
                ```

                The lambda captures tests (lesson 3.6.6) and adds 1 each time it runs. Writing the query runs it no times. string.Join walks the query: three levels, three tests. Count() walks it again from the start: three more.

                Three items cost six tests here. With a slow test, or a long list, walking a query twice does twice the work.

                **Try this:** add `.ToList()` after the closing bracket of Where, so high is a list. Now the first line says 3, because ToList ran the tests at once, and none of the lines after it add any.
                """),
            new WorkedExample(
                "A snapshot that stays put",
                """
                List<Hero> party =
                [
                    new Hero("Ayla", "Ranger", 4),
                    new Hero("Bram", "Guardian", 2),
                    new Hero("Cole", "Cleric", 3)
                ];

                var ready = party.Where(hero => hero.Level >= 3);
                List<Hero> readyAtDawn = ready.ToList();

                party.Add(new Hero("Dara", "Ley-mage", 5));

                Console.WriteLine($"Ready now: {string.Join(", ", ready.Select(hero => hero.Name))}");
                Console.WriteLine($"Ready at dawn: {string.Join(", ", readyAtDawn.Select(hero => hero.Name))}");
                Console.WriteLine($"Heroes ready at dawn: {readyAtDawn.Count}");

                record Hero(string Name, string Class, int Level);
                """,
                """
                This prints:

                ```text
                Ready now: Ayla, Cole, Dara
                Ready at dawn: Ayla, Cole
                Heroes ready at dawn: 2
                ```

                ready is a query, so it runs when it's printed, and finds Dara, who joined later. readyAtDawn was made by ToList before Dara arrived: ToList ran the query there and then, and kept the two heroes it found in a new list. Adding to party afterwards doesn't touch it.

                Because readyAtDawn is a List<Hero>, it has everything a list has, such as the Count property on the last line.

                **Try this:** change `ToList()` to `ToArray()`, and the type to `Hero[]`. The last line then needs Length instead of Count.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<int> gold = [5, 20];
                var big = gold.Where(g => g >= 10);
                gold.Add(50);
                Console.WriteLine(string.Join(", ", big));
                """,
                "What does this print?",
                ["20, 50", "20", "5, 20, 50", "50"],
                0,
                "The query runs when string.Join walks it, after 50 was added. So it tests three amounts and keeps 20 and 50."),
            new PredictQuestion(
                """
                List<int> gold = [5, 20];
                List<int> big = gold.Where(g => g >= 10).ToList();
                gold.Add(50);
                Console.WriteLine(big.Count);
                """,
                "What does this print?",
                ["1", "2", "3", "0"],
                0,
                "ToList ran the query at once, while gold held 5 and 20, and kept the one amount that passed. Adding 50 afterwards changes gold, not big."),
            new PredictQuestion(
                """
                int calls = 0;
                int[] rolls = [4, 6, 2];
                var doubled = rolls.Select(roll =>
                {
                    calls++;
                    return roll * 2;
                });
                Console.WriteLine(calls);
                """,
                "What does this print?",
                ["0", "3", "6", "1"],
                0,
                "Select is deferred, and nothing ever walks doubled, so the lambda never runs and calls stays 0."),
            new PredictQuestion(
                """
                int minLevel = 3;
                int[] levels = [2, 4, 7];
                var worthy = levels.Where(level => level >= minLevel);
                minLevel = 5;
                Console.WriteLine(string.Join(" ", worthy));
                """,
                "What does this print?",
                ["7", "4 7", "2 4 7", "Nothing"],
                0,
                "The lambda captures minLevel and reads it when the query runs, which is at string.Join. By then minLevel is 5, so only the 7 passes."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.9.e1",
                Tier = ExerciseTier.Core,
                Title = "A query and a snapshot",
                Prompt = """
                    Write a program with `List<int> levels = [3, 7, 5];`. Make a query, `high`, of the levels of 5 or more, and a snapshot of it with ToList. Then add 9 to the list, and print both:

                    ```text
                    Query: 7, 5, 9
                    Snapshot: 7, 5
                    ```
                    """,
                ExpectedOutput = "Query: 7, 5, 9\nSnapshot: 7, 5",
                MustContain = [".Where(", ".ToList()", ".Add(9)"],
                MustNotContain = ["7, 5, 9", "Snapshot: 7"],
                Hint = "Make the snapshot before you add the 9: List<int> snapshot = high.ToList();. The query runs again when it's printed, so it sees the 9.",
                Solution = """
                    List<int> levels = [3, 7, 5];
                    var high = levels.Where(level => level >= 5);
                    List<int> snapshot = high.ToList();

                    levels.Add(9);

                    Console.WriteLine($"Query: {string.Join(", ", high)}");
                    Console.WriteLine($"Snapshot: {string.Join(", ", snapshot)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Count the checks",
                Prompt = """
                    Write a program with `string[] names = ["Wolf", "Ghoul", "Bandit", "Imp"];` and `int checks = 0;`. Make a query of the names longer than 4 letters, with a statement lambda that adds 1 to checks each time it runs. Print checks, then the names, then checks, then the names again, then checks:

                    ```text
                    Checks: 0
                    Long names: Ghoul, Bandit
                    Checks: 4
                    Long names: Ghoul, Bandit
                    Checks: 8
                    ```
                    """,
                ExpectedOutput = "Checks: 0\nLong names: Ghoul, Bandit\nChecks: 4\nLong names: Ghoul, Bandit\nChecks: 8",
                MustContain = ["checks++", ".Where(", "return "],
                MustNotContain = ["Checks: 4", "Checks: 8", "Ghoul, Bandit"],
                Hint = "The lambda needs braces: name => { checks++; return name.Length > 4; }. Each walk tests all four names again.",
                Solution = """
                    string[] names = ["Wolf", "Ghoul", "Bandit", "Imp"];
                    int checks = 0;

                    var longNames = names.Where(name =>
                    {
                        checks++;
                        return name.Length > 4;
                    });

                    Console.WriteLine($"Checks: {checks}");
                    Console.WriteLine($"Long names: {string.Join(", ", longNames)}");
                    Console.WriteLine($"Checks: {checks}");
                    Console.WriteLine($"Long names: {string.Join(", ", longNames)}");
                    Console.WriteLine($"Checks: {checks}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.9.e3",
                Tier = ExerciseTier.Core,
                Title = "A query isn't a list",
                Prompt = """
                    This program doesn't compile: error **CS0266**, Cannot implicitly convert type 'System.Collections.Generic.IEnumerable<Monster>' to 'System.Collections.Generic.List<Monster>'. Materialise the query, so weak really is a list, and it prints:

                    ```text
                    Weak foes: 2
                    Rat swarm
                    Wolf
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    List<Monster> weak = bestiary.Where(m => m.Level <= 3);

                    Console.WriteLine($"Weak foes: {weak.Count}");
                    foreach (Monster monster in weak)
                    {
                        Console.WriteLine(monster.Name);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Weak foes: 2\nRat swarm\nWolf",
                MustContain = [".ToList()"],
                Hint = "Where gives back a query, not a list. One method call at the end of the line runs it and puts the results in a new List<Monster>.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    List<Monster> weak = bestiary.Where(m => m.Level <= 3).ToList();

                    Console.WriteLine($"Weak foes: {weak.Count}");
                    foreach (Monster monster in weak)
                    {
                        Console.WriteLine(monster.Name);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Clear the fallen",
                Prompt = """
                    Write a program with these foes:

                    ```
                    List<Monster> foes =
                    [
                        new Monster("Rat swarm", "Beast", 1, 0),
                        new Monster("Wolf", "Beast", 2, 12),
                        new Monster("Bandit", "Humanoid", 4, 0),
                        new Monster("Ghoul", "Undead", 5, 30)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    Use a foreach over a materialised query of the foes with 0 health to remove each one from the list with Remove, printing a line for each, then print who's still standing:

                    ```text
                    Rat swarm falls.
                    Bandit falls.
                    Standing: Wolf, Ghoul
                    ```
                    """,
                ExpectedOutput = "Rat swarm falls.\nBandit falls.\nStanding: Wolf, Ghoul",
                MustContain = [".ToList()", ".Remove(", "foreach ("],
                MustNotContain = ["RemoveAll", "Standing: Wolf"],
                Hint = "foreach over foes.Where(...) directly would stop with Collection was modified, because the query walks the list you're changing. Add .ToList() so the foreach walks a copy.",
                Solution = """
                    List<Monster> foes =
                    [
                        new Monster("Rat swarm", "Beast", 1, 0),
                        new Monster("Wolf", "Beast", 2, 12),
                        new Monster("Bandit", "Humanoid", 4, 0),
                        new Monster("Ghoul", "Undead", 5, 30)
                    ];

                    foreach (Monster fallen in foes.Where(foe => foe.Health == 0).ToList())
                    {
                        foes.Remove(fallen);
                        Console.WriteLine($"{fallen.Name} falls.");
                    }

                    Console.WriteLine($"Standing: {string.Join(", ", foes.Select(foe => foe.Name))}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the late test",
                Prompt = """
                    Without looking back, write a program with `int[] levels = [1, 4, 6, 9];` and `int minLevel = 2;`, and one query, written once, of the levels at minLevel or above. Print it, set minLevel to 6, and print the same query again:

                    ```text
                    Level 2 and up: 4, 6, 9
                    Level 6 and up: 6, 9
                    ```
                    """,
                ExpectedOutput = "Level 2 and up: 4, 6, 9\nLevel 6 and up: 6, 9",
                MustContain = [".Where(", "minLevel = 6"],
                MustNotContain = ["up: 4", "up: 6", "Level 2", "Level 6"],
                Hint = "The lambda captures minLevel, so the query reads it each time it runs. Print the heading with $\"Level {minLevel} and up: ...\".",
                Solution = """
                    int[] levels = [1, 4, 6, 9];
                    int minLevel = 2;
                    var worthy = levels.Where(level => level >= minLevel);

                    Console.WriteLine($"Level {minLevel} and up: {string.Join(", ", worthy)}");
                    minLevel = 6;
                    Console.WriteLine($"Level {minLevel} and up: {string.Join(", ", worthy)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A search built in steps",
                Prompt = """
                    Because a query is only a plan, you can build it a step at a time, and nothing runs until it's finished. Write a program with the standard bestiary:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    Write a method `void Search(string family, int maxLevel)`. It starts with `IEnumerable<Monster> found = bestiary;`, adds a Where for the family only if family isn't `""`, and a Where for the level only if maxLevel is more than 0, then prints the names it finds. Call it with `("Beast", 5)`, `("", 6)` and `("Undead", 0)`:

                    ```text
                    Rat swarm, Wolf
                    Rat swarm, Wolf, Bandit, Ghoul, Cave bear
                    Ghoul, Grave knight
                    ```
                    """,
                ExpectedOutput = "Rat swarm, Wolf\nRat swarm, Wolf, Bandit, Ghoul, Cave bear\nGhoul, Grave knight",
                MustContain = ["void Search(string family, int maxLevel)", "found = found.Where("],
                MustNotContain = ["Rat swarm, Wolf", "Ghoul, Grave"],
                Hint = "found = found.Where(m => m.Family == family); puts a new step on top of the plan so far. Nothing is searched until string.Join walks found at the end.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    Search("Beast", 5);
                    Search("", 6);
                    Search("Undead", 0);

                    void Search(string family, int maxLevel)
                    {
                        IEnumerable<Monster> found = bestiary;
                        if (family != "")
                        {
                            found = found.Where(m => m.Family == family);
                        }

                        if (maxLevel > 0)
                        {
                            found = found.Where(m => m.Level <= maxLevel);
                        }

                        Console.WriteLine(string.Join(", ", found.Select(m => m.Name)));
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Search the rooms once",
                Prompt = """
                    This program searches the rooms for treasure, but its query runs twice, once for Count() and once for the foreach, so every room is searched twice. Materialise the query so each room is searched once, and use the list's Count property instead of Count(). It should print:

                    ```text
                    (searching the gate)
                    (searching the hall)
                    (searching the vault)
                    (searching the crypt)
                    Rooms with treasure: 2
                    Loot the vault
                    Loot the crypt
                    ```
                    """,
                StarterCode = """
                    string[] rooms = ["gate", "hall", "vault", "crypt"];
                    var withTreasure = rooms.Where(room =>
                    {
                        Console.WriteLine($"(searching the {room})");
                        return room == "vault" || room == "crypt";
                    });

                    Console.WriteLine($"Rooms with treasure: {withTreasure.Count()}");
                    foreach (string treasure in withTreasure)
                    {
                        Console.WriteLine($"Loot the {treasure}");
                    }
                    """,
                ExpectedOutput = "(searching the gate)\n(searching the hall)\n(searching the vault)\n(searching the crypt)\nRooms with treasure: 2\nLoot the vault\nLoot the crypt",
                MustContain = [".ToList()", "withTreasure.Count}"],
                MustNotContain = [".Count()"],
                Hint = "Put .ToList() after the closing bracket of Where. withTreasure is then a List<string>, which knows its Count without searching again.",
                Solution = """
                    string[] rooms = ["gate", "hall", "vault", "crypt"];
                    var withTreasure = rooms.Where(room =>
                    {
                        Console.WriteLine($"(searching the {room})");
                        return room == "vault" || room == "crypt";
                    }).ToList();

                    Console.WriteLine($"Rooms with treasure: {withTreasure.Count}");
                    foreach (string treasure in withTreasure)
                    {
                        Console.WriteLine($"Loot the {treasure}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.8.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The hunt",
                Prompt = """
                    Write a hunt with a class whose health changes:

                    ```
                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; set; } = health;
                    }
                    ```

                    Start with a list of three foes: a Rat swarm with 25 health, a Wolf with 40 and a Bandit with 60. Write one query, `standing`, of the foes with more than 0 health, before the fight starts, and a snapshot of it with ToList, `atTheStart`. Print the snapshot's names. Then, while any foe is standing, hit the first standing foe for 30 damage, never taking its health below 0, and print the turn. When a foe reaches 0, print that it falls. At the end, use the snapshot to say how many foes there were:

                    ```text
                    Foes: Rat swarm, Wolf, Bandit
                    Turn 1: you hit the Rat swarm. 0 health left.
                    The Rat swarm falls.
                    Turn 2: you hit the Wolf. 10 health left.
                    Turn 3: you hit the Wolf. 0 health left.
                    The Wolf falls.
                    Turn 4: you hit the Bandit. 30 health left.
                    Turn 5: you hit the Bandit. 0 health left.
                    The Bandit falls.
                    All 3 foes are down after 5 turns.
                    ```
                    """,
                ExpectedOutput = "Foes: Rat swarm, Wolf, Bandit\nTurn 1: you hit the Rat swarm. 0 health left.\nThe Rat swarm falls.\nTurn 2: you hit the Wolf. 10 health left.\nTurn 3: you hit the Wolf. 0 health left.\nThe Wolf falls.\nTurn 4: you hit the Bandit. 30 health left.\nTurn 5: you hit the Bandit. 0 health left.\nThe Bandit falls.\nAll 3 foes are down after 5 turns.",
                MustContain = ["class Foe(string name, int health)", ".Any()", ".First()", ".ToList()"],
                MustNotContain = ["Turn 1:", "after 5 turns", "Rat swarm, Wolf, Bandit"],
                Hint = "Write standing once, before the loop: because it's deferred, while (standing.Any()) and standing.First() run it again each turn and see the new health. The snapshot, made with ToList before anyone is hit, keeps all three.",
                Solution = """
                    List<Foe> foes = [new Foe("Rat swarm", 25), new Foe("Wolf", 40), new Foe("Bandit", 60)];
                    IEnumerable<Foe> standing = foes.Where(foe => foe.Health > 0);
                    List<Foe> atTheStart = standing.ToList();

                    Console.WriteLine($"Foes: {string.Join(", ", atTheStart.Select(foe => foe.Name))}");

                    int turn = 0;
                    while (standing.Any())
                    {
                        turn++;
                        Foe target = standing.First();
                        target.Health = Math.Max(0, target.Health - 30);
                        Console.WriteLine($"Turn {turn}: you hit the {target.Name}. {target.Health} health left.");
                        if (target.Health == 0)
                        {
                            Console.WriteLine($"The {target.Name} falls.");
                        }
                    }

                    Console.WriteLine($"All {atTheStart.Count} foes are down after {turn} turns.");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; set; } = health;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.9.d1",
                Prompt = """
                    This program should clear away the fallen foes, but it stops with an InvalidOperationException: Collection was modified; enumeration operation may not execute. The foreach walks a query over the list it removes from. Fix it so it prints:

                    ```text
                    Standing: Bandit, Cave bear
                    ```
                    """,
                BrokenCode = """
                    List<Monster> foes =
                    [
                        new Monster("Wolf", "Beast", 2, 0),
                        new Monster("Bandit", "Humanoid", 4, 35),
                        new Monster("Ghoul", "Undead", 5, 0),
                        new Monster("Cave bear", "Beast", 6, 50)
                    ];

                    foreach (Monster fallen in foes.Where(foe => foe.Health == 0))
                    {
                        foes.Remove(fallen);
                    }

                    Console.WriteLine($"Standing: {string.Join(", ", foes.Select(foe => foe.Name))}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Standing: Bandit, Cave bear",
                Hint = "The query is deferred, so it's still walking foes while the loop removes from it. Run the query first, into a list of its own, and walk that.",
                Solution = """
                    List<Monster> foes =
                    [
                        new Monster("Wolf", "Beast", 2, 0),
                        new Monster("Bandit", "Humanoid", 4, 35),
                        new Monster("Ghoul", "Undead", 5, 0),
                        new Monster("Cave bear", "Beast", 6, 50)
                    ];

                    foreach (Monster fallen in foes.Where(foe => foe.Health == 0).ToList())
                    {
                        foes.Remove(fallen);
                    }

                    Console.WriteLine($"Standing: {string.Join(", ", foes.Select(foe => foe.Name))}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.9.d2",
                Prompt = """
                    This program should report the heroes who were ready at dawn, before Dara joined, but it lists Dara too: `Ready at dawn: Ayla, Cole, Dara`. Fix it so it prints:

                    ```text
                    Ready at dawn: Ayla, Cole
                    Party now: 4
                    ```
                    """,
                BrokenCode = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", "Ranger", 4),
                        new Hero("Bram", "Guardian", 2),
                        new Hero("Cole", "Cleric", 3)
                    ];

                    var readyAtDawn = party.Where(hero => hero.Level >= 3);
                    party.Add(new Hero("Dara", "Ley-mage", 5));

                    Console.WriteLine($"Ready at dawn: {string.Join(", ", readyAtDawn.Select(hero => hero.Name))}");
                    Console.WriteLine($"Party now: {party.Count}");

                    record Hero(string Name, string Class, int Level);
                    """,
                ExpectedOutput = "Ready at dawn: Ayla, Cole\nParty now: 4",
                Hint = "The query runs when it's printed, after Dara joined. Make it run at dawn, and keep what it found.",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", "Ranger", 4),
                        new Hero("Bram", "Guardian", 2),
                        new Hero("Cole", "Cleric", 3)
                    ];

                    var readyAtDawn = party.Where(hero => hero.Level >= 3).ToList();
                    party.Add(new Hero("Dara", "Ley-mage", 5));

                    Console.WriteLine($"Ready at dawn: {string.Join(", ", readyAtDawn.Select(hero => hero.Name))}");
                    Console.WriteLine($"Party now: {party.Count}");

                    record Hero(string Name, string Class, int Level);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is deferred execution?",
                null,
                ["A query doesn't run when it's written, only when its results are asked for", "A query runs once, when it's written, and keeps its results", "A query runs on another thread, later", "A query that stops at the first match"],
                0,
                "Where, Select, OrderBy and the like give back a plan. It runs when something walks it, such as foreach, string.Join, Count or ToList, and again each time."),
            new QuizQuestion(
                "Which of these runs straight away?",
                null,
                ["bestiary.Count(m => m.Level > 5)", "bestiary.Where(m => m.Level > 5)", "bestiary.OrderBy(m => m.Level)", "bestiary.Select(m => m.Name)"],
                0,
                "Count's answer is one number, so it has to walk the bestiary there and then. The other three give back queries, which wait until they're walked."),
            new QuizQuestion(
                "What does ToList do to a query?",
                null,
                ["Runs it once and keeps what it found in a new list, which doesn't change when the source does", "Makes the query run again every time the list is read", "Turns the source into a list", "Sorts the results"],
                0,
                "ToList materialises the query: a snapshot. Walking the list later does none of the query's work, and changes to the source don't reach it."),
            new QuizQuestion(
                "What does this print?",
                "List<int> gold = [5]; var big = gold.Where(g => g > 1); gold.Add(9); Console.WriteLine(big.Count());",
                ["2", "1", "0", "9"],
                0,
                "Count() runs the query when it's called, after 9 was added, so both 5 and 9 pass."),
            new QuizQuestion(
                "When is it worth calling ToList on a query?",
                null,
                ["When you'll walk the results more than once, or the source will change and you want them as they are now", "Always, straight after every Where", "Only when the query has OrderBy in it", "Never: a list and a query are the same"],
                0,
                "A snapshot saves work when the results are used again, and keeps them steady while the source changes. For one walk, or a single First or Any, it only copies for nothing."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.9.c1", "What is deferred execution?", "A query doesn't run when it's written, only when its results are asked for, by foreach, string.Join or a method such as Count or ToList. It runs again each time."),
            new RecapCard("3.8.9.c2", "Which LINQ methods run at once?", "Those whose answer is one value, a list or an array: First, Single, Last, Count, Sum, Average, Min, Max, Any, All, Contains, ToList and ToArray."),
            new RecapCard("3.8.9.c3", "What does it mean to materialise a query?", "To run it and keep its results in a list or an array, with ToList or ToArray, so later changes to the source don't touch them."),
            new RecapCard("3.8.9.c4", "How do you remove items from a list that a query over it finds?", "Walk a materialised copy, foreach (var x in list.Where(...).ToList()), so the list isn't changed while the query walks it."),
        ],
    };

    private static LessonContent QuerySyntax() => new()
    {
        LessonId = "3.8.10",
        Concept = """
            Every query in this unit so far has been method calls with lambdas: `bestiary.Where(m => m.Level > 4).Select(m => m.Name)`. C# has a second way to write the same thing, with keywords instead of methods and arrows. **Query syntax** is writing LINQ with keywords such as from, where and select, which C# turns into the method calls.

            **Why you'd want it.** A long query with a filter, a sort and a projection can read almost like a sentence, without `m =>` at every step. You'll also meet query syntax in other people's code and in Microsoft's examples, so you need to be able to read it.

            Think of a recipe. It can be a list of steps (take the apples, keep the ripe ones, peel them), or one sentence: "from the basket, the ripe apples, peeled". The dish is the same either way.

            **The smallest query in query syntax:**

            ```
            int[] levels = [3, 8, 1, 6];

            IEnumerable<int> high =
                from level in levels
                where level > 4
                select level;

            Console.WriteLine(string.Join(", ", high));
            ```

            ```text
            8, 6
            ```

            **Piece by piece:**

            - `from level in levels` says where the items come from, and gives each one a name, much as `foreach (int level in levels)` does. That name is the **range variable**: the name after from in query syntax, which stands for each item in turn, like a foreach loop's variable. C# works out its type, int, from the source.
            - `where level > 4` is the filter. It's the body of Where's lambda, without `level =>`: the range variable already has its name, so there's no arrow.
            - `select level` says what each item becomes. Here it's the item itself, unchanged. It's the body of Select's lambda.
            - Everything from `from` to the end of the select is one expression, whose value is an IEnumerable<int>, like Where's. One `;` ends it. One clause to a line isn't a rule, but it reads best.

            In method syntax, the same query is `levels.Where(level => level > 4)`.

            **Sorting and turning.** select can give back anything a Select lambda can: `select m.Name`, or `select $"{m.Name} (level {m.Level})"`. orderby sorts by a key. Put `descending` after a key for highest first; `ascending` is what you get if you write neither. A comma adds a tie-breaker:

            ```
            var byFamily =
                from m in bestiary
                orderby m.Family, m.Level descending
                select $"{m.Family}: {m.Name}";
            ```

            **What each clause becomes:**

            - `where test` becomes `.Where(m => test)`.
            - `orderby key` becomes `.OrderBy(m => key)`, and `orderby key descending` becomes `.OrderByDescending(m => key)`.
            - Each key after a comma becomes `.ThenBy(...)`, or `.ThenByDescending(...)`.
            - `select value` becomes `.Select(m => value)`.

            **No keyword for the rest.** Count, Sum, First, Any, Take, ToList and the others have no keyword. Put the query in brackets and call the method on it: `int undead = (from m in bestiary where m.Family == "Undead" select m).Count();`. Or keep the query in a variable, and call the method on the variable.

            **Names and orderby.** orderby has no place for a comparer, so it sorts strings by the culture's rules, as a list's Sort() does (lesson 3.1.6). This course sorts names with method syntax and StringComparer.Ordinal (lesson 3.8.4). In query syntax it only sorts strings that start with different capital letters, such as Beast, Humanoid, Spirit and Undead, where both orders agree.

            **Which to use.** Method syntax can do everything, because every LINQ method can be called that way, while only a few have a keyword. Query syntax can read better for a long query. Mixing them, a query in brackets with `.Count()` after it, is fine. This course mostly writes method syntax.

            **The rules:**

            1. A query starts with `from name in source` and ends with select, or with group, which makes groups (unit 3.9 meets grouping).
            2. where takes a test; orderby takes one or more keys, separated by commas, each ascending unless it says descending; select says what each item becomes.
            3. The range variable is named once, in from, and used with no arrow in every clause after it.
            4. C# turns the query into Where, OrderBy, ThenBy and Select calls, so it's lazy, like them: nothing happens until it's walked (lesson 3.8.9).
            5. For Count, First, Take, ToList and the rest, wrap the query in brackets and call the method.

            **Common mistakes:**

            - Leaving out select: **CS0742**, A query body must end with a select clause or a group clause.
            - Putting select first, as some other query languages do. In C#, from comes first, or it doesn't compile.
            - Two orderby clauses where you meant a comma: `orderby m.Family orderby m.Level` ends up sorted by level, as calling OrderBy twice did in lesson 3.8.4. Write `orderby m.Family, m.Level`.
            - Calling a method without the brackets round the query: `from m in bestiary select m.Name.Count()` calls Count on each name, a sequence of chars, so it gives each name's length, not how many monsters there are.
            """,
        UnderTheHood = """
            **A rewrite, clause by clause.** Before the compiler checks anything else about a query, it rewrites it as method calls. `where m.Level > 4` becomes `.Where(m => m.Level > 4)`: the range variable becomes the lambda's parameter, and the clause becomes its body. orderby becomes OrderBy or OrderByDescending, each key after a comma a ThenBy or ThenByDescending, and select a Select. Then the calls are compiled exactly as if you'd typed them. So the two styles make the same program: neither is faster, and both are lazy in the same way.

            **Only names.** The rewrite only writes the names of methods: Where, OrderBy, Select. Finding a Where to call happens afterwards, the usual way, as for any extension method (lesson 2.16.1). That's why query syntax needs System.Linq, one of the implicit usings, just as the method calls do.

            **Where it came from.** Query syntax arrived with LINQ itself, in C# 3. It looks a little like SQL, a language for asking databases questions, but in a different order: SQL starts with select, while C# starts with from. Because the source comes first, every clause after it can use the range variable, which has already been named and given its type.

            Query syntax has a few more keywords, such as let, group and join. Unit 3.9 meets grouping and joining, which many people find clearer in query syntax.
            """,
        Words =
        [
            new GlossaryWord("range variable", "The name after from in query syntax, which stands for each item in turn, like a foreach loop's variable."),
        ],
        Examples =
        [
            new WorkedExample(
                "One question, written both ways",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                var queryWay =
                    from m in bestiary
                    where m.Family == "Beast"
                    select m.Name;

                var methodWay = bestiary.Where(m => m.Family == "Beast").Select(m => m.Name);

                Console.WriteLine(string.Join(", ", queryWay));
                Console.WriteLine(string.Join(", ", methodWay));

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Rat swarm, Wolf, Cave bear
                Rat swarm, Wolf, Cave bear
                ```

                Both queries ask the same question of the bestiary: the names of the beasts. In the first, `from m in bestiary` names each monster m, `where m.Family == "Beast"` keeps the beasts, and `select m.Name` turns each one into its name. The second is the same question in method syntax, and the compiler turns the first into exactly those calls. Both give back an IEnumerable<string>, and string.Join walks each one.

                **Try this:** change the first query's where to `where m.Level >= 5`. Which method call would you have to change to make the second query match it?
                """),
            new WorkedExample(
                "Sorting, with a tie-breaker",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                var byFamily =
                    from m in bestiary
                    orderby m.Family, m.Level descending
                    select $"{m.Family}: {m.Name} (level {m.Level})";

                foreach (string line in byFamily)
                {
                    Console.WriteLine(line);
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Beast: Cave bear (level 6)
                Beast: Wolf (level 2)
                Beast: Rat swarm (level 1)
                Humanoid: Bandit (level 4)
                Spirit: Ash wraith (level 7)
                Undead: Grave knight (level 9)
                Undead: Ghoul (level 5)
                ```

                `orderby m.Family, m.Level descending` becomes `.OrderBy(m => m.Family).ThenByDescending(m => m.Level)`. The families come first, from A to Z. Within a family, the level breaks the tie, highest first, so the three beasts go Cave bear, Wolf, Rat swarm. There's no where, so every monster is kept, and select turns each into a line of text.

                The families start with B, H, S and U, all different capital letters, so the culture's order and the ordinal order agree, and orderby can sort them safely.

                **Try this:** take `descending` off. The beasts swap round to Rat swarm, Wolf, Cave bear, and the undead to Ghoul, Grave knight.
                """),
            new WorkedExample(
                "Brackets for the rest",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                int undead = (from m in bestiary where m.Family == "Undead" select m).Count();

                var toughest =
                    from m in bestiary
                    orderby m.Health descending
                    select m.Name;

                Console.WriteLine($"Undead in the bestiary: {undead}");
                Console.WriteLine($"The three toughest: {string.Join(", ", toughest.Take(3))}");
                Console.WriteLine($"The very toughest: {toughest.First()}");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Undead in the bestiary: 2
                The three toughest: Grave knight, Cave bear, Ash wraith
                The very toughest: Grave knight
                ```

                There's no keyword for Count, so the first query sits in brackets, on one line, and `.Count()` is called on the whole of it. The second query is kept in a variable, toughest, and methods are called on the variable: `Take(3)` for the top three, and `First()` for the top one. Each of those walks the query again, which is fine for seven monsters (lesson 3.8.9).

                **Try this:** add a line that prints the average health of the beasts, with `(from m in bestiary where m.Family == "Beast" select m.Health).Average()` and the format `:F1`. It's 58.3.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [4, 15, 9, 22];

                var big =
                    from roll in rolls
                    where roll > 8
                    select roll * 2;

                Console.WriteLine(string.Join(", ", big));
                """,
                "What does this print?",
                ["30, 18, 44", "15, 9, 22", "8, 30, 18, 44", "It doesn't compile: select can't do sums"],
                0,
                "where keeps 15, 9 and 22, in that order, and select turns each into double itself. select can give back anything a Select lambda can."),
            new PredictQuestion(
                """
                List<(string Name, int Level)> party = [("Cole", 3), ("Ayla", 5), ("Bram", 3)];

                var order =
                    from hero in party
                    orderby hero.Level descending, hero.Name
                    select hero.Name;

                Console.WriteLine(string.Join(", ", order));
                """,
                "What does this print?",
                ["Ayla, Bram, Cole", "Bram, Cole, Ayla", "Ayla, Cole, Bram", "Cole, Bram, Ayla"],
                0,
                "Highest level first puts Ayla, at level 5, at the front. Bram and Cole tie at level 3, so the name after the comma breaks the tie, from A to Z."),
            new PredictQuestion(
                """
                List<int> levels = [2, 7];

                var high = from level in levels where level > 5 select level;
                levels.Add(9);

                Console.WriteLine(string.Join(", ", high));
                """,
                "What does this print?",
                ["7, 9", "7", "2, 7, 9", "It stops with an InvalidOperationException"],
                0,
                "Query syntax becomes the same lazy method calls, so the query runs when string.Join walks it. By then 9 has been added, and it passes the test too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Big hits, in query syntax",
                Prompt = """
                    Write a program with `int[] rolls = [12, 25, 18, 9, 27];` and a query in query syntax that keeps the rolls of 18 or more. Print them with string.Join:

                    ```text
                    Big hits: 25, 18, 27
                    ```
                    """,
                ExpectedOutput = "Big hits: 25, 18, 27",
                MustContain = ["from ", " in rolls", "where ", "select "],
                MustNotContain = [".Where(", "Big hits: 25"],
                Hint = "Copy the shape of the smallest query: from roll in rolls, then a where with the test, then select roll. One ; after the select.",
                Solution = """
                    int[] rolls = [12, 25, 18, 9, 27];

                    IEnumerable<int> big =
                        from roll in rolls
                        where roll >= 18
                        select roll;

                    Console.WriteLine($"Big hits: {string.Join(", ", big)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.10.e2",
                Tier = ExerciseTier.Core,
                Title = "From methods to keywords",
                Prompt = """
                    This program finds the undead with method syntax. Write the same query in query syntax, with from, where and select, and no method calls. It should still print:

                    ```text
                    Ghoul, Grave knight
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var undead = bestiary.Where(m => m.Family == "Undead").Select(m => m.Name);
                    Console.WriteLine(string.Join(", ", undead));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Ghoul, Grave knight",
                MustContain = ["from ", " in bestiary", "where ", "select "],
                MustNotContain = [".Where(", ".Select("],
                Hint = "Where's lambda body becomes the where clause, and Select's becomes the select clause. Name the range variable m in the from, and drop the arrows.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var undead =
                        from m in bestiary
                        where m.Family == "Undead"
                        select m.Name;

                    Console.WriteLine(string.Join(", ", undead));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.10.e3",
                Tier = ExerciseTier.Core,
                Title = "The cheap shelf",
                Prompt = """
                    Write a program with this shop, and a query in query syntax that keeps the items under 50 gold, sorts them cheapest first, and turns each into a line of text. Print the lines with foreach:

                    ```
                    List<Item> shop =
                    [
                        new Item("Iron sword", "Common", 3, 40),
                        new Item("Healing draught", "Common", 1, 8),
                        new Item("Ranger's cloak", "Uncommon", 5, 65),
                        new Item("Silver ring", "Rare", 7, 120),
                        new Item("Oak shield", "Common", 2, 25)
                    ];

                    record Item(string Name, string Rarity, int Level, int Price);
                    ```

                    ```text
                    Healing draught: 8 gold
                    Oak shield: 25 gold
                    Iron sword: 40 gold
                    ```
                    """,
                ExpectedOutput = "Healing draught: 8 gold\nOak shield: 25 gold\nIron sword: 40 gold",
                MustContain = ["from ", "where ", "orderby ", "select "],
                MustNotContain = [".Where(", ".OrderBy(", "8 gold", "25 gold"],
                Hint = "The clauses go in the order you'd say them: from item in shop, where item.Price < 50, orderby item.Price, then a select with an interpolated string.",
                Solution = """
                    List<Item> shop =
                    [
                        new Item("Iron sword", "Common", 3, 40),
                        new Item("Healing draught", "Common", 1, 8),
                        new Item("Ranger's cloak", "Uncommon", 5, 65),
                        new Item("Silver ring", "Rare", 7, 120),
                        new Item("Oak shield", "Common", 2, 25)
                    ];

                    var cheap =
                        from item in shop
                        where item.Price < 50
                        orderby item.Price
                        select $"{item.Name}: {item.Price} gold";

                    foreach (string line in cheap)
                    {
                        Console.WriteLine(line);
                    }

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.8.10.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Highest level first",
                Prompt = """
                    Write a program with this party, and a query in query syntax that sorts it highest level first, with heroes of the same level in order of name, A to Z. Their names all start with different capital letters, so orderby can sort them. Print each hero as shown:

                    ```
                    List<Hero> party =
                    [
                        new Hero("Corin", "Cleric", 7),
                        new Hero("Edda", "Warden", 5),
                        new Hero("Ayla", "Ranger", 7),
                        new Hero("Dara", "Ley-mage", 3),
                        new Hero("Bram", "Warden", 5)
                    ];

                    record Hero(string Name, string Class, int Level);
                    ```

                    ```text
                    Ayla, level 7 Ranger
                    Corin, level 7 Cleric
                    Bram, level 5 Warden
                    Edda, level 5 Warden
                    Dara, level 3 Ley-mage
                    ```
                    """,
                ExpectedOutput = "Ayla, level 7 Ranger\nCorin, level 7 Cleric\nBram, level 5 Warden\nEdda, level 5 Warden\nDara, level 3 Ley-mage",
                MustContain = ["from ", "orderby ", " descending,", "select "],
                MustNotContain = [".OrderBy", "Ayla, level"],
                Hint = "One orderby, two keys: the level with descending after it, a comma, then the name. A second orderby would sort the whole party again.",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Corin", "Cleric", 7),
                        new Hero("Edda", "Warden", 5),
                        new Hero("Ayla", "Ranger", 7),
                        new Hero("Dara", "Ley-mage", 3),
                        new Hero("Bram", "Warden", 5)
                    ];

                    var roster =
                        from hero in party
                        orderby hero.Level descending, hero.Name
                        select $"{hero.Name}, level {hero.Level} {hero.Class}";

                    foreach (string line in roster)
                    {
                        Console.WriteLine(line);
                    }

                    record Hero(string Name, string Class, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.8.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: four letters",
                Prompt = """
                    Without looking back, write a program with `string[] party = ["Ayla", "Corin", "Bram", "Dara", "Thorne", "Edda"];` and a query in query syntax that keeps the names four letters long. Keep the query in a variable, and use it twice: `Count()` to say how many, and string.Join to list them:

                    ```text
                    4 names have four letters: Ayla, Bram, Dara, Edda
                    ```
                    """,
                ExpectedOutput = "4 names have four letters: Ayla, Bram, Dara, Edda",
                MustContain = ["from ", "where ", "select ", ".Count()"],
                MustNotContain = [".Where(", "4 names"],
                Hint = "A string's Length is its number of letters. The query itself has no Count keyword, so call .Count() on the variable that holds it.",
                Solution = """
                    string[] party = ["Ayla", "Corin", "Bram", "Dara", "Thorne", "Edda"];

                    var fourLetters =
                        from name in party
                        where name.Length == 4
                        select name;

                    Console.WriteLine($"{fourLetters.Count()} names have four letters: {string.Join(", ", fourLetters)}");
                    """,
            },
            new Exercise
            {
                Id = "3.8.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Back to methods",
                Prompt = """
                    Reading goes both ways. This query is written in query syntax. Rewrite it in method syntax, with Where, OrderByDescending and Select, and no query keywords. It should still print:

                    ```text
                    Grave knight: 180
                    Cave bear: 110
                    Ash wraith: 90
                    Ghoul: 75
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var strong =
                        from m in bestiary
                        where m.Health >= 75
                        orderby m.Health descending
                        select $"{m.Name}: {m.Health}";

                    foreach (string line in strong)
                    {
                        Console.WriteLine(line);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Grave knight: 180\nCave bear: 110\nAsh wraith: 90\nGhoul: 75",
                MustContain = [".Where(", ".OrderByDescending(", ".Select("],
                MustNotContain = [" in bestiary", "orderby "],
                Hint = "Each clause becomes a call with a lambda. The range variable m becomes each lambda's parameter: where m.Health >= 75 becomes .Where(m => m.Health >= 75).",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var strong = bestiary
                        .Where(m => m.Health >= 75)
                        .OrderByDescending(m => m.Health)
                        .Select(m => $"{m.Name}: {m.Health}");

                    foreach (string line in strong)
                    {
                        Console.WriteLine(line);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The hardest quest you can take",
                Prompt = """
                    Write a program with this quest log and a method `string Hardest(List<Quest> log, int heroLevel)`. It finds the hardest quest the hero can take: unfinished, at or below the hero's level, highest level first. Use a query in query syntax, in brackets, with `.FirstOrDefault()` after it, and give back a line saying what was found. Call it for levels 1, 3 and 9 with a foreach loop:

                    ```
                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "Rats in the cellar", 1, true),
                        new Quest("Z01-Q004", "The miller's wolves", 3, false),
                        new Quest("Z01-Q002", "A letter for the smith", 2, false),
                        new Quest("Z01-Q007", "The barrow's warden", 6, false),
                        new Quest("Z01-Q005", "Bandits on the bridge", 4, false)
                    ];

                    record Quest(string Id, string Title, int Level, bool Done);
                    ```

                    ```text
                    Level 1: nothing to take on yet.
                    Level 3: Z01-Q004 The miller's wolves (level 3)
                    Level 9: Z01-Q007 The barrow's warden (level 6)
                    ```
                    """,
                ExpectedOutput = "Level 1: nothing to take on yet.\nLevel 3: Z01-Q004 The miller's wolves (level 3)\nLevel 9: Z01-Q007 The barrow's warden (level 6)",
                MustContain = ["from ", "orderby ", "descending", ").FirstOrDefault()"],
                MustNotContain = [".Where(", "Z01-Q004 The", "Z01-Q007 The"],
                Hint = "The where needs two tests joined with &&: !q.Done, and the quest's level at most the hero's. FirstOrDefault gives back a Quest?, which is null when nothing is left, so check for null before using it.",
                Solution = """
                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "Rats in the cellar", 1, true),
                        new Quest("Z01-Q004", "The miller's wolves", 3, false),
                        new Quest("Z01-Q002", "A letter for the smith", 2, false),
                        new Quest("Z01-Q007", "The barrow's warden", 6, false),
                        new Quest("Z01-Q005", "Bandits on the bridge", 4, false)
                    ];

                    int[] levels = [1, 3, 9];
                    foreach (int level in levels)
                    {
                        Console.WriteLine(Hardest(quests, level));
                    }

                    string Hardest(List<Quest> log, int heroLevel)
                    {
                        Quest? quest =
                            (from q in log
                             where !q.Done && q.Level <= heroLevel
                             orderby q.Level descending
                             select q).FirstOrDefault();

                        return quest is null
                            ? $"Level {heroLevel}: nothing to take on yet."
                            : $"Level {heroLevel}: {quest.Id} {quest.Title} (level {quest.Level})";
                    }

                    record Quest(string Id, string Title, int Level, bool Done);
                    """,
            },
            new Exercise
            {
                Id = "3.8.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bounty board",
                Prompt = """
                    The inn's bounty board offers rewards for dangerous foes. Write a program with these bounties and a method `void ShowBoard(List<Bounty> board, int heroLevel)` that shows the bounties a hero can take: not yet claimed, and at or below the hero's level. Use a query in query syntax that sorts them biggest reward first, and bounties with the same reward lowest level first. Number the lines from 1 and print the total reward. When there are none, print a line that says so instead. Call it for levels 5 and 2:

                    ```
                    List<Bounty> bounties =
                    [
                        new Bounty("Wolf pack", 3, 30, false),
                        new Bounty("Bandit chief", 6, 80, false),
                        new Bounty("Rat king", 2, 15, true),
                        new Bounty("Barrow ghoul", 5, 55, false),
                        new Bounty("Marsh hag", 4, 45, false),
                        new Bounty("Goblin den", 3, 45, false)
                    ];

                    record Bounty(string Target, int Level, int Reward, bool Claimed);
                    ```

                    ```text
                    Bounties for level 5:
                    1. Barrow ghoul (level 5): 55 gold
                    2. Goblin den (level 3): 45 gold
                    3. Marsh hag (level 4): 45 gold
                    4. Wolf pack (level 3): 30 gold
                    Total: 175 gold
                    No bounties for level 2.
                    ```
                    """,
                ExpectedOutput = "Bounties for level 5:\n1. Barrow ghoul (level 5): 55 gold\n2. Goblin den (level 3): 45 gold\n3. Marsh hag (level 4): 45 gold\n4. Wolf pack (level 3): 30 gold\nTotal: 175 gold\nNo bounties for level 2.",
                MustContain = ["from ", "orderby ", " descending,", ".Sum("],
                MustNotContain = [".Where(", ".OrderBy", "175", "Barrow ghoul (level"],
                Hint = "orderby b.Reward descending, b.Level sorts by reward and breaks ties by level. The results are used three times (to check for none, to print, and to add up), so put the query in brackets and call .ToList() on it, as lesson 3.8.9 showed.",
                Solution = """
                    List<Bounty> bounties =
                    [
                        new Bounty("Wolf pack", 3, 30, false),
                        new Bounty("Bandit chief", 6, 80, false),
                        new Bounty("Rat king", 2, 15, true),
                        new Bounty("Barrow ghoul", 5, 55, false),
                        new Bounty("Marsh hag", 4, 45, false),
                        new Bounty("Goblin den", 3, 45, false)
                    ];

                    ShowBoard(bounties, 5);
                    ShowBoard(bounties, 2);

                    void ShowBoard(List<Bounty> board, int heroLevel)
                    {
                        List<Bounty> open =
                            (from b in board
                             where !b.Claimed && b.Level <= heroLevel
                             orderby b.Reward descending, b.Level
                             select b).ToList();

                        if (open.Count == 0)
                        {
                            Console.WriteLine($"No bounties for level {heroLevel}.");
                            return;
                        }

                        Console.WriteLine($"Bounties for level {heroLevel}:");
                        int number = 1;
                        foreach (Bounty bounty in open)
                        {
                            Console.WriteLine($"{number}. {bounty.Target} (level {bounty.Level}): {bounty.Reward} gold");
                            number++;
                        }

                        Console.WriteLine($"Total: {open.Sum(b => b.Reward)} gold");
                    }

                    record Bounty(string Target, int Level, int Reward, bool Claimed);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.10.d1",
                Prompt = """
                    This program should print `8, 6`, but it doesn't compile: error **CS0742**, A query body must end with a select clause or a group clause. Fix the query.
                    """,
                BrokenCode = """
                    int[] levels = [3, 8, 1, 6];

                    var high =
                        from level in levels
                        where level > 4;

                    Console.WriteLine(string.Join(", ", high));
                    """,
                ExpectedOutput = "8, 6",
                Hint = "Every query ends by saying what each item becomes, even when it's the item itself.",
                Solution = """
                    int[] levels = [3, 8, 1, 6];

                    var high =
                        from level in levels
                        where level > 4
                        select level;

                    Console.WriteLine(string.Join(", ", high));
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.10.d2",
                Prompt = """
                    The roster should list the party by class, A to Z, and within each class, highest level first:

                    ```text
                    Cleric: Edda (5)
                    Cleric: Corin (2)
                    Ranger: Dara (7)
                    Ranger: Ayla (4)
                    Warden: Bram (6)
                    ```

                    Instead it lists everyone by level, and the classes are all mixed up. Fix the orderby.
                    """,
                BrokenCode = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", "Ranger", 4),
                        new Hero("Bram", "Warden", 6),
                        new Hero("Corin", "Cleric", 2),
                        new Hero("Dara", "Ranger", 7),
                        new Hero("Edda", "Cleric", 5)
                    ];

                    var roster =
                        from hero in party
                        orderby hero.Class
                        orderby hero.Level descending
                        select $"{hero.Class}: {hero.Name} ({hero.Level})";

                    foreach (string line in roster)
                    {
                        Console.WriteLine(line);
                    }

                    record Hero(string Name, string Class, int Level);
                    """,
                ExpectedOutput = "Cleric: Edda (5)\nCleric: Corin (2)\nRanger: Dara (7)\nRanger: Ayla (4)\nWarden: Bram (6)",
                Hint = "Each orderby is a new OrderBy, which sorts the whole party again. A tie-breaker goes after a comma in the same orderby.",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", "Ranger", 4),
                        new Hero("Bram", "Warden", 6),
                        new Hero("Corin", "Cleric", 2),
                        new Hero("Dara", "Ranger", 7),
                        new Hero("Edda", "Cleric", 5)
                    ];

                    var roster =
                        from hero in party
                        orderby hero.Class, hero.Level descending
                        select $"{hero.Class}: {hero.Name} ({hero.Level})";

                    foreach (string line in roster)
                    {
                        Console.WriteLine(line);
                    }

                    record Hero(string Name, string Class, int Level);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What must a query in query syntax start and end with?",
                null,
                ["It starts with from and ends with select or group", "It starts with select and ends with from", "It starts with where and ends with select", "It can start and end with any clause"],
                0,
                "from comes first, naming the source and the range variable. The last clause is select, which says what each item becomes, or group, which makes groups. Without one, it's CS0742."),
            new QuizQuestion(
                "Which method calls does C# turn this query into?",
                "from m in bestiary orderby m.Level descending, m.Name select m.Name",
                ["OrderByDescending, then ThenBy, then Select", "OrderBy, then OrderByDescending, then Select", "OrderByDescending, then OrderBy, then Select", "Where, then Select"],
                0,
                "The first key, with descending, becomes OrderByDescending. A key after a comma is a tie-breaker, so it becomes ThenBy. select becomes Select."),
            new QuizQuestion(
                "How do you count the results of a query written in query syntax?",
                null,
                ["Put the query in brackets and call .Count() on it, or call it on a variable that holds the query", "Add a count clause after the select", "Write select count", "You can't: Count only works with method syntax"],
                0,
                "There's no keyword for Count, First, Take or ToList. A query in brackets is a sequence like any other, so you call the method on it."),
            new QuizQuestion(
                "In this query, what is hero?",
                "from hero in party where hero.Level > 3 select hero.Name",
                ["The range variable: it stands for each item of party in turn", "A list of heroes", "A method that party has", "The query's result"],
                0,
                "The name after from is the range variable, like a foreach loop's variable. C# works out its type from party."),
            new QuizQuestion(
                "Is a query in query syntax faster than the same query in method syntax?",
                null,
                ["No: the compiler turns it into the same method calls", "Yes: keywords are faster than methods", "Yes: query syntax isn't lazy", "No: query syntax is slower, because it's turned into SQL"],
                0,
                "Query syntax is rewritten into Where, OrderBy, Select and the rest before it's compiled. The two make the same program, and both are lazy."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.10.c1", "What is query syntax?", "Writing LINQ with keywords: from x in source, then where, orderby and select, which C# turns into Where, OrderBy and Select calls."),
            new RecapCard("3.8.10.c2", "What must a query in query syntax start and end with?", "from at the start, and select (or group) at the end. Without select, it's CS0742."),
            new RecapCard("3.8.10.c3", "How do you write a tie-breaker in an orderby clause?", "After a comma: orderby m.Family, m.Level descending is OrderBy, then ThenByDescending."),
            new RecapCard("3.8.10.c4", "How do you use Count, First or ToList with query syntax?", "Put the query in brackets and call the method on it, or keep the query in a variable and call the method on that."),
        ],
    };

    private static LessonContent ReadingALinqPipeline() => new()
    {
        LessonId = "3.8.11",
        Concept = """
            Real questions have several parts. Which beasts are in the bestiary, weakest first, and what are their names? That's a filter, a sort and a projection, one after another. LINQ writes them as a chain of calls, each working on what the one before it gave back, as method chaining did with `typed.Trim().ToLower()` in lesson 1.9.2. A chain like this is often called a pipeline: the items flow through it step by step, like water through pipes. This lesson is about reading one, and about writing one that's easy to read.

            **Why you'd want it.** A game's questions are rarely one step: the open bounties at your level, biggest reward first; the three cheapest potions you can afford. If you can read a chain a step at a time, you can write those without getting lost, and find the wrong step when the answer is wrong.

            Think of a kitchen line. One cook trims, the next cooks, the last plates. Each works only on what reaches them from the cook before, and if a plate comes out wrong, you check the stations one by one.

            **A chain of three steps:**

            ```
            var names = bestiary
                .Where(m => m.Family == "Beast")
                .OrderBy(m => m.Health)
                .Select(m => m.Name);

            Console.WriteLine(string.Join(", ", names));
            ```

            ```text
            Rat swarm, Wolf, Cave bear
            ```

            **Reading it, step by step.** Start at the top. At each step, ask two questions: what type is it now, and what's in it? Written down, the answers make a **trace table**:

            - `bestiary`: a List<Monster> holding all seven monsters.
            - `.Where(m => m.Family == "Beast")`: an IEnumerable<Monster> with Rat swarm, Wolf and Cave bear, in the bestiary's order.
            - `.OrderBy(m => m.Health)`: an IOrderedEnumerable<Monster> with the same three, weakest first: Rat swarm (25), Wolf (40), Cave bear (110).
            - `.Select(m => m.Name)`: an IEnumerable<string>: the three names, in that order.

            **Laying it out.** One call to a line, with the dot at the start, indented under the source: each line is one step, read down the page like a list. The `;` goes after the last call only.

            **From English to steps.** Take the question a phrase at a time:

            - "which…", "only the…": Where.
            - "weakest first", "sorted by name": OrderBy or OrderByDescending; "and then by": ThenBy.
            - "the top three", "the second page": Take and Skip, after the sort.
            - "their names", "as a line of text": Select.
            - "how many", "the total", "the average": Count, Sum or Average, at the end.
            - "is there any", "are they all": Any or All, at the end.
            - "the first", "the only one": First or Single, or their OrDefault forms, at the end.

            **Order matters.** Each step only sees what the step before gave it, so swapping two steps can change the answer:

            - Take(3) then OrderByDescending sorts the first three monsters in the list. OrderByDescending then Take(3) gives the three toughest of all.
            - Select(m => m.Name) then a Where that tests m.Level doesn't compile: after the Select, each item is a string, which has no Level. Filter while you still have the whole monster.
            - Where then OrderBy gives the same answer as OrderBy then Where, but the sort has fewer items to deal with. Filter first.

            **Naming the steps.** When a chain is long, or its answer is wrong, split it into variables with good names, one step each:

            ```
            var beasts = bestiary.Where(m => m.Family == "Beast");
            var weakestFirst = beasts.OrderBy(m => m.Health);
            var names = weakestFirst.Select(m => m.Name);
            ```

            It's the same program, but now you can print any step to see what's in it, and find the one that went wrong.

            **Where the work happens.** Where, OrderBy, Select, Take and Skip are lazy (lesson 3.8.9), so writing the chain does no work. The work happens at the end, when something walks it: a foreach, string.Join, ToList, or a method that gives back one value, such as Count, First or Any.

            **The rules:**

            1. A chain runs from top to bottom: each step works on what the step before gave back.
            2. One call to a line, the dot at the start, and the `;` after the last call.
            3. At each step, know its type and what's in it.
            4. Filter first; sort before you take the top few; turn items into what you need once you no longer need the rest of them.
            5. To read or debug a long chain, split it into named steps.

            **Common mistakes:**

            - Take before the sort: you get the first few items, sorted, not the top few.
            - Select too early, so a later step reaches for a property that's gone: **CS1061**, 'string' does not contain a definition for 'Level'.
            - ThenBy after anything but OrderBy, OrderByDescending or another ThenBy: it doesn't compile, because ThenBy only exists on a sorted sequence (lesson 3.8.4).
            - A `;` at the end of a line in the middle of the chain. The statement ends there, and the next line, which starts with a dot, doesn't compile.
            - Ending with First when the chain can come out empty: InvalidOperationException (lesson 3.8.5). Use FirstOrDefault.
            """,
        UnderTheHood = """
            **Each step wraps the one before.** Calling Where on the bestiary gives back an object that keeps the bestiary and Where's lambda. Calling OrderBy on that gives back an object that keeps Where's object and its own lambda, and Select's keeps OrderBy's. So a chain is objects inside objects, with the bestiary in the middle, and nothing has been looked at yet.

            **The items are pulled from the end.** When foreach asks Select for its first item, Select asks OrderBy. OrderBy can't know which item is smallest until it has seen them all, so it asks Where for every item it has. Where walks the bestiary one monster at a time, handing on only the beasts. Then OrderBy sorts them, gives Select the first, and Select turns it into a name. Where and Select work one item at a time; OrderBy has to read everything first. That's why filtering before sorting saves work: the sort only deals with what got through.

            **Splitting changes nothing.** Keeping each step in a variable makes exactly the same objects, joined the same way. A long chain and its named steps run the same, so choose whichever reads better.

            **Why the dot goes first.** C# doesn't mind where the line breaks: `bestiary.Where(...)` on one line and the dot on the next are the same to the compiler. The dot at the start of a line is for people. It shows at a glance that the line carries on the chain from above, and it lets you put a `//` in front of a step in the middle to switch it off while you look for a bug.
            """,
        Examples =
        [
            new WorkedExample(
                "The two toughest below level 8",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                var toughTargets = bestiary
                    .Where(m => m.Level < 8)
                    .OrderByDescending(m => m.Health)
                    .Take(2)
                    .Select(m => $"{m.Name} ({m.Health})");

                foreach (string target in toughTargets)
                {
                    Console.WriteLine(target);
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Cave bear (110)
                Ash wraith (90)
                ```

                Read it a step at a time:

                - `bestiary`: all seven monsters.
                - `.Where(m => m.Level < 8)`: six monsters; only the Grave knight, at level 9, is left out.
                - `.OrderByDescending(m => m.Health)`: the six, toughest first: Cave bear (110), Ash wraith (90), Ghoul (75), Bandit (60), Wolf (40), Rat swarm (25).
                - `.Take(2)`: the first two of those.
                - `.Select(...)`: each turned into a line of text.

                The question in English was "the two toughest monsters below level 8", and each phrase became one step: below level 8 is the Where, toughest is the sort, two is the Take.

                **Try this:** move `.Take(2)` up, above the OrderByDescending. Now it takes the first two monsters below level 8 in the list, and sorts just those: Wolf, then Rat swarm.
                """),
            new WorkedExample(
                "Order changes the answer",
                """
                List<Monster> bestiary =
                [
                    new Monster("Rat swarm", "Beast", 1, 25),
                    new Monster("Wolf", "Beast", 2, 40),
                    new Monster("Bandit", "Humanoid", 4, 60),
                    new Monster("Ghoul", "Undead", 5, 75),
                    new Monster("Cave bear", "Beast", 6, 110),
                    new Monster("Ash wraith", "Spirit", 7, 90),
                    new Monster("Grave knight", "Undead", 9, 180)
                ];

                var takeThenSort = bestiary
                    .Take(3)
                    .OrderByDescending(m => m.Health)
                    .Select(m => m.Name);

                var sortThenTake = bestiary
                    .OrderByDescending(m => m.Health)
                    .Take(3)
                    .Select(m => m.Name);

                Console.WriteLine($"Take, then sort: {string.Join(", ", takeThenSort)}");
                Console.WriteLine($"Sort, then take: {string.Join(", ", sortThenTake)}");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Take, then sort: Bandit, Wolf, Rat swarm
                Sort, then take: Grave knight, Cave bear, Ash wraith
                ```

                The same three calls, in two orders. In the first chain, Take(3) only sees the bestiary as it is, so it takes Rat swarm, Wolf and Bandit, and the sort puts those three toughest first. In the second, the sort sees every monster, so the Take gets the three toughest of all.

                Neither is wrong as C#. Only one answers "the three toughest monsters", and that's the one to check against the question.

                **Try this:** add `.Where(m => m.Family == "Undead")` as the first step of both chains. Now both print Grave knight, Ghoul: with only two undead, taking three keeps both, whichever comes first.
                """),
            new WorkedExample(
                "Naming the steps",
                """
                List<Quest> quests =
                [
                    new Quest("Z01-Q004", "The miller's wolves", 3, false),
                    new Quest("Z01-Q001", "Rats in the cellar", 1, true),
                    new Quest("Z01-Q007", "The barrow's warden", 6, false),
                    new Quest("Z01-Q003", "Herbs for the healer", 1, false),
                    new Quest("Z01-Q005", "Bandits on the bridge", 4, false),
                    new Quest("Z01-Q002", "A letter for the smith", 2, false)
                ];

                var open = quests.Where(q => !q.Done);
                var reachable = open.Where(q => q.Level <= 4);
                var easiestFirst = reachable.OrderBy(q => q.Level);
                var lines = easiestFirst.Select(q => $"{q.Id} {q.Title}");

                Console.WriteLine($"Open: {open.Count()}");
                Console.WriteLine($"Open at level 4 or below: {reachable.Count()}");
                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }

                record Quest(string Id, string Title, int Level, bool Done);
                """,
                """
                This prints:

                ```text
                Open: 5
                Open at level 4 or below: 4
                Z01-Q003 Herbs for the healer
                Z01-Q002 A letter for the smith
                Z01-Q004 The miller's wolves
                Z01-Q005 Bandits on the bridge
                ```

                One chain, split into four named steps. Each variable holds a query built on the one before: lines on easiestFirst, easiestFirst on reachable, reachable on open. Because each step has a name, the program can count what's in two of them on the way. If the final list were wrong, those counts would show which step lost or kept the wrong quests.

                Each Count walks its query again from the start, which costs nothing much for six quests (lesson 3.8.9).

                **Try this:** print `easiestFirst.Count()` too. It's 4, the same as reachable: a sort changes the order, never the number of items.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [14, 3, 22, 9, 17, 6];

                var result = rolls
                    .Where(roll => roll > 5)
                    .OrderBy(roll => roll)
                    .Take(3);

                Console.WriteLine(string.Join(", ", result));
                """,
                "What does this print?",
                ["6, 9, 14", "3, 6, 9", "14, 22, 9", "22, 17, 14"],
                0,
                "Where keeps 14, 22, 9, 17 and 6. OrderBy puts them smallest first: 6, 9, 14, 17, 22. Take(3) keeps the first three of those."),
            new PredictQuestion(
                """
                int[] rolls = [14, 3, 22, 9, 17, 6];

                var result = rolls
                    .Take(3)
                    .Where(roll => roll > 5);

                Console.WriteLine(string.Join(", ", result));
                """,
                "What does this print?",
                ["14, 22", "14, 22, 9", "14, 3, 22", "22, 14"],
                0,
                "Take(3) comes first, so Where only ever sees 14, 3 and 22, and keeps 14 and 22. With the steps the other way round, it would be 14, 22, 9."),
            new PredictQuestion(
                """
                List<Monster> bestiary = [new Monster("Wolf", "Beast", 2, 40), new Monster("Ghoul", "Undead", 5, 75)];

                var names = bestiary
                    .Select(m => m.Name)
                    .Where(m => m.Level > 3);

                record Monster(string Name, string Family, int Level, int Health);
                """,
                "What happens?",
                ["It doesn't compile: after the Select, each item is a string, which has no Level", "names holds Ghoul", "names holds Wolf and Ghoul", "It stops with an InvalidOperationException"],
                0,
                "Calling the Where's parameter m doesn't make it a monster. Select turned each monster into its name, so Where is handed strings, and 'string' does not contain a definition for 'Level': CS1061."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Big rolls, biggest first",
                Prompt = """
                    Write a program with `int[] rolls = [14, 3, 22, 9, 17, 6];` and a chain, one call to a line, that keeps the rolls of 10 or more and sorts them biggest first. Print them with string.Join:

                    ```text
                    22, 17, 14
                    ```
                    """,
                ExpectedOutput = "22, 17, 14",
                MustContain = [".Where(", ".OrderByDescending("],
                MustNotContain = ["22, 17"],
                Hint = "Two steps: a Where with the test, then OrderByDescending with roll => roll as the sort key. Put the ; after the last one.",
                Solution = """
                    int[] rolls = [14, 3, 22, 9, 17, 6];

                    var big = rolls
                        .Where(roll => roll >= 10)
                        .OrderByDescending(roll => roll);

                    Console.WriteLine(string.Join(", ", big));
                    """,
            },
            new Exercise
            {
                Id = "3.8.11.e2",
                Tier = ExerciseTier.Core,
                Title = "The three cheapest",
                Prompt = """
                    This program should list the three cheapest items in the shop, but it lists the wrong ones. Put its steps in the right order, so it prints:

                    ```text
                    Torch: 2 gold
                    Healing draught: 8 gold
                    Oak shield: 25 gold
                    ```
                    """,
                StarterCode = """
                    List<Item> shop =
                    [
                        new Item("Iron sword", "Common", 3, 40),
                        new Item("Silver ring", "Rare", 7, 120),
                        new Item("Oak shield", "Common", 2, 25),
                        new Item("Healing draught", "Common", 1, 8),
                        new Item("Ranger's cloak", "Uncommon", 5, 65),
                        new Item("Torch", "Common", 1, 2)
                    ];

                    var cheapest = shop
                        .Take(3)
                        .OrderBy(item => item.Price)
                        .Select(item => $"{item.Name}: {item.Price} gold");

                    foreach (string line in cheapest)
                    {
                        Console.WriteLine(line);
                    }

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
                ExpectedOutput = "Torch: 2 gold\nHealing draught: 8 gold\nOak shield: 25 gold",
                MustContain = [".OrderBy(", ".Take(3)"],
                MustNotContain = ["Torch: 2"],
                Hint = "Read the chain a step at a time. What does Take(3) see when it comes first? The sort has to see every item before the Take picks three.",
                Solution = """
                    List<Item> shop =
                    [
                        new Item("Iron sword", "Common", 3, 40),
                        new Item("Silver ring", "Rare", 7, 120),
                        new Item("Oak shield", "Common", 2, 25),
                        new Item("Healing draught", "Common", 1, 8),
                        new Item("Ranger's cloak", "Uncommon", 5, 65),
                        new Item("Torch", "Common", 1, 2)
                    ];

                    var cheapest = shop
                        .OrderBy(item => item.Price)
                        .Take(3)
                        .Select(item => $"{item.Name}: {item.Price} gold");

                    foreach (string line in cheapest)
                    {
                        Console.WriteLine(line);
                    }

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.8.11.e3",
                Tier = ExerciseTier.Core,
                Title = "From a question to a chain",
                Prompt = """
                    The question is: what are the names of the undead and the spirits, weakest first? Write a program with this bestiary and one chain that answers it, then print the answer with string.Join:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    ```text
                    Ghoul, Ash wraith, Grave knight
                    ```
                    """,
                ExpectedOutput = "Ghoul, Ash wraith, Grave knight",
                MustContain = [".Where(", ".OrderBy(", ".Select("],
                MustNotContain = ["Ghoul, Ash"],
                Hint = "Three phrases, three steps: \"the undead and the spirits\" is a Where with ||, \"weakest first\" is an OrderBy on Health, and \"the names\" is a Select, last.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var names = bestiary
                        .Where(m => m.Family == "Undead" || m.Family == "Spirit")
                        .OrderBy(m => m.Health)
                        .Select(m => m.Name);

                    Console.WriteLine(string.Join(", ", names));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.11.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Name each step",
                Prompt = """
                    This program answers its question in one chain. Split the chain into named steps, one variable for each, and print how many items the first two steps hold before the answer, like this:

                    ```text
                    Below level 8: 6
                    With 50 health or more: 4
                    Answer: Bandit, Ghoul, Ash wraith, Cave bear
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var answer = bestiary
                        .Where(m => m.Level < 8)
                        .Where(m => m.Health >= 50)
                        .OrderBy(m => m.Health)
                        .Select(m => m.Name);

                    Console.WriteLine($"Answer: {string.Join(", ", answer)}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Below level 8: 6\nWith 50 health or more: 4\nAnswer: Bandit, Ghoul, Ash wraith, Cave bear",
                MustContain = [".Count()"],
                MustNotContain = ["Bandit, Ghoul", "level 8: 6", "more: 4"],
                Hint = "Give each Where its own variable, building the second on the first: var belowEight = bestiary.Where(...); var strong = belowEight.Where(...);. Then .Count() on each says how many it holds.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var belowEight = bestiary.Where(m => m.Level < 8);
                    var strong = belowEight.Where(m => m.Health >= 50);
                    var weakestFirst = strong.OrderBy(m => m.Health);
                    var answer = weakestFirst.Select(m => m.Name);

                    Console.WriteLine($"Below level 8: {belowEight.Count()}");
                    Console.WriteLine($"With 50 health or more: {strong.Count()}");
                    Console.WriteLine($"Answer: {string.Join(", ", answer)}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest list",
                Prompt = """
                    Without looking back, write a program with this quest log and one chain that gives the titles of the unfinished quests at level 3 or below, lowest level first, numbered from 1. Use Select's (item, index) form for the numbers (lesson 3.8.3), and print each line with foreach:

                    ```
                    List<Quest> quests =
                    [
                        new Quest("Z02-Q006", "The drowned bell", 3, false),
                        new Quest("Z02-Q001", "Smoke over the ford", 1, true),
                        new Quest("Z02-Q003", "Eel traps", 2, false),
                        new Quest("Z02-Q009", "The ferryman's debt", 5, false),
                        new Quest("Z02-Q002", "Reeds for the thatcher", 1, false)
                    ];

                    record Quest(string Id, string Title, int Level, bool Done);
                    ```

                    ```text
                    1. Reeds for the thatcher
                    2. Eel traps
                    3. The drowned bell
                    ```
                    """,
                ExpectedOutput = "1. Reeds for the thatcher\n2. Eel traps\n3. The drowned bell",
                MustContain = [".Where(", ".OrderBy(", ".Select("],
                MustNotContain = ["1. Reeds", "2. Eel"],
                Hint = "Filter, then sort, then number: the numbers must be handed out after the sort, so the Select comes last. Its lambda takes (quest, index), and index starts at 0.",
                Solution = """
                    List<Quest> quests =
                    [
                        new Quest("Z02-Q006", "The drowned bell", 3, false),
                        new Quest("Z02-Q001", "Smoke over the ford", 1, true),
                        new Quest("Z02-Q003", "Eel traps", 2, false),
                        new Quest("Z02-Q009", "The ferryman's debt", 5, false),
                        new Quest("Z02-Q002", "Reeds for the thatcher", 1, false)
                    ];

                    var lines = quests
                        .Where(q => !q.Done && q.Level <= 3)
                        .OrderBy(q => q.Level)
                        .Select((q, index) => $"{index + 1}. {q.Title}");

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    record Quest(string Id, string Title, int Level, bool Done);
                    """,
            },
            new Exercise
            {
                Id = "3.8.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The weakest three",
                Prompt = """
                    Write a program with the bestiary from exercise 3 and one chain that adds up the health of the three weakest monsters that aren't beasts. It ends with Sum, so it gives back one number:

                    ```text
                    The three weakest non-beasts have 225 health between them.
                    ```
                    """,
                ExpectedOutput = "The three weakest non-beasts have 225 health between them.",
                MustContain = [".Where(", ".OrderBy(", ".Take(3)", ".Sum("],
                MustNotContain = ["225"],
                Hint = "Four steps: leave out the beasts, sort by health, take three, then Sum with m => m.Health. Sum runs the chain straight away and gives back an int.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    int total = bestiary
                        .Where(m => m.Family != "Beast")
                        .OrderBy(m => m.Health)
                        .Take(3)
                        .Sum(m => m.Health);

                    Console.WriteLine($"The three weakest non-beasts have {total} health between them.");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Worth buying",
                Prompt = """
                    Write a program with this shop and a method `string BestBuy(List<Item> stock, int gold)` that finds the dearest item the hero can afford that isn't Common. Use one chain ending in FirstOrDefault, and give back a line saying what was found. Call it for purses of 30, 100 and 200 gold with a foreach loop:

                    ```
                    List<Item> shop =
                    [
                        new Item("Iron sword", "Common", 3, 40),
                        new Item("Ranger's cloak", "Uncommon", 5, 65),
                        new Item("Silver ring", "Rare", 7, 120),
                        new Item("Oak shield", "Common", 2, 25),
                        new Item("Ember charm", "Uncommon", 4, 45)
                    ];

                    record Item(string Name, string Rarity, int Level, int Price);
                    ```

                    ```text
                    With 30 gold: nothing worth buying.
                    With 100 gold: Ranger's cloak (Uncommon, 65 gold)
                    With 200 gold: Silver ring (Rare, 120 gold)
                    ```
                    """,
                ExpectedOutput = "With 30 gold: nothing worth buying.\nWith 100 gold: Ranger's cloak (Uncommon, 65 gold)\nWith 200 gold: Silver ring (Rare, 120 gold)",
                MustContain = [".Where(", ".OrderByDescending(", ".FirstOrDefault()"],
                MustNotContain = ["Ranger's cloak (", "Silver ring ("],
                Hint = "Filter on both rules with &&, sort dearest first, then FirstOrDefault. It gives back an Item?, which is null when nothing passes, so check before you use it.",
                Solution = """
                    List<Item> shop =
                    [
                        new Item("Iron sword", "Common", 3, 40),
                        new Item("Ranger's cloak", "Uncommon", 5, 65),
                        new Item("Silver ring", "Rare", 7, 120),
                        new Item("Oak shield", "Common", 2, 25),
                        new Item("Ember charm", "Uncommon", 4, 45)
                    ];

                    int[] purses = [30, 100, 200];
                    foreach (int purse in purses)
                    {
                        Console.WriteLine(BestBuy(shop, purse));
                    }

                    string BestBuy(List<Item> stock, int gold)
                    {
                        Item? best = stock
                            .Where(item => item.Rarity != "Common" && item.Price <= gold)
                            .OrderByDescending(item => item.Price)
                            .FirstOrDefault();

                        return best is null
                            ? $"With {gold} gold: nothing worth buying."
                            : $"With {gold} gold: {best.Name} ({best.Rarity}, {best.Price} gold)";
                    }

                    record Item(string Name, string Rarity, int Level, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.8.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The hunt report",
                Prompt = """
                    After a day's hunting, the game shows a report built from the hunt log. Write a program with this log and a method `void Report(List<Kill> log)` that prints:

                    - how many kills and how much XP in all;
                    - how many of the kills were beasts, and their XP;
                    - the kill that gave the most XP, with MaxBy, or `none`;
                    - the kills at level 4 or more, most XP first, each indented by two spaces, or `  none` when there aren't any.

                    ```
                    List<Kill> hunt =
                    [
                        new Kill("Wolf", "Beast", 2, 20),
                        new Kill("Bandit", "Humanoid", 4, 45),
                        new Kill("Wolf", "Beast", 2, 20),
                        new Kill("Ghoul", "Undead", 5, 60),
                        new Kill("Rat swarm", "Beast", 1, 10),
                        new Kill("Cave bear", "Beast", 6, 85),
                        new Kill("Ghoul", "Undead", 5, 60)
                    ];

                    record Kill(string Name, string Family, int Level, int Xp);
                    ```

                    Call it for the hunt, then for a day with no kills at all, `Report([]);`:

                    ```text
                    Hunt report: 7 kills, 300 XP
                    Beasts: 4 kills, 135 XP
                    Best kill: Cave bear (85 XP)
                    Kills at level 4 or more, biggest first:
                      Cave bear: 85 XP
                      Ghoul: 60 XP
                      Ghoul: 60 XP
                      Bandit: 45 XP
                    Hunt report: 0 kills, 0 XP
                    Beasts: 0 kills, 0 XP
                    Best kill: none
                    Kills at level 4 or more, biggest first:
                      none
                    ```
                    """,
                ExpectedOutput = "Hunt report: 7 kills, 300 XP\nBeasts: 4 kills, 135 XP\nBest kill: Cave bear (85 XP)\nKills at level 4 or more, biggest first:\n  Cave bear: 85 XP\n  Ghoul: 60 XP\n  Ghoul: 60 XP\n  Bandit: 45 XP\nHunt report: 0 kills, 0 XP\nBeasts: 0 kills, 0 XP\nBest kill: none\nKills at level 4 or more, biggest first:\n  none",
                MustContain = [".Where(", ".OrderByDescending(", ".MaxBy("],
                MustNotContain = ["300", "135", "Cave bear (85"],
                Hint = "Each line is a short chain of its own. Sum of an empty log is 0, and MaxBy of an empty list of records gives back null, so a Kill? and a null check handle the empty day. The beasts are used twice, so keep them with ToList.",
                Solution = """
                    List<Kill> hunt =
                    [
                        new Kill("Wolf", "Beast", 2, 20),
                        new Kill("Bandit", "Humanoid", 4, 45),
                        new Kill("Wolf", "Beast", 2, 20),
                        new Kill("Ghoul", "Undead", 5, 60),
                        new Kill("Rat swarm", "Beast", 1, 10),
                        new Kill("Cave bear", "Beast", 6, 85),
                        new Kill("Ghoul", "Undead", 5, 60)
                    ];

                    Report(hunt);
                    Report([]);

                    void Report(List<Kill> log)
                    {
                        Console.WriteLine($"Hunt report: {log.Count} kills, {log.Sum(kill => kill.Xp)} XP");

                        List<Kill> beasts = log.Where(kill => kill.Family == "Beast").ToList();
                        Console.WriteLine($"Beasts: {beasts.Count} kills, {beasts.Sum(kill => kill.Xp)} XP");

                        Kill? best = log.MaxBy(kill => kill.Xp);
                        Console.WriteLine(best is null ? "Best kill: none" : $"Best kill: {best.Name} ({best.Xp} XP)");

                        var bigKills = log
                            .Where(kill => kill.Level >= 4)
                            .OrderByDescending(kill => kill.Xp)
                            .Select(kill => $"  {kill.Name}: {kill.Xp} XP");

                        Console.WriteLine("Kills at level 4 or more, biggest first:");
                        if (!bigKills.Any())
                        {
                            Console.WriteLine("  none");
                        }

                        foreach (string line in bigKills)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    record Kill(string Name, string Family, int Level, int Xp);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.11.d1",
                Prompt = """
                    This program should print the names of the monsters at level 5 or more, but it doesn't compile: error **CS1061**, 'string' does not contain a definition for 'Level'. Fix the order of the steps, so it prints `Ghoul, Cave bear, Ash wraith, Grave knight`.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var veterans = bestiary
                        .Select(m => m.Name)
                        .Where(m => m.Level >= 5);

                    Console.WriteLine(string.Join(", ", veterans));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Ghoul, Cave bear, Ash wraith, Grave knight",
                Hint = "Write down what each step holds. After the Select, every item is a name, a string, so the Where can't ask for its Level. Which step needs the whole monster?",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var veterans = bestiary
                        .Where(m => m.Level >= 5)
                        .Select(m => m.Name);

                    Console.WriteLine(string.Join(", ", veterans));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.11.d2",
                Prompt = """
                    This program should print the first three beasts in the bestiary, `Rat swarm, Wolf, Cave bear`, but it prints only `Rat swarm, Wolf`. Fix the order of the steps.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var firstBeasts = bestiary
                        .Take(3)
                        .Where(m => m.Family == "Beast")
                        .Select(m => m.Name);

                    Console.WriteLine(string.Join(", ", firstBeasts));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Rat swarm, Wolf, Cave bear",
                Hint = "Take(3) comes first, so the Where only ever sees the first three monsters, and one of them is the Bandit. Find the beasts, then take three of them.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    var firstBeasts = bestiary
                        .Where(m => m.Family == "Beast")
                        .Take(3)
                        .Select(m => m.Name);

                    Console.WriteLine(string.Join(", ", firstBeasts));

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In a chain of LINQ calls, what does each step work on?",
                null,
                ["What the step before it gave back", "The original collection, every time", "Whatever the last step gives back", "Only the first item"],
                0,
                "Each call is made on the result of the call above it. That's why the order of the steps matters."),
            new QuizQuestion(
                "What does this give back?",
                "bestiary.Take(3).OrderByDescending(m => m.Health)",
                ["The first three monsters in the list, toughest first", "The three toughest monsters", "Every monster, toughest first", "It doesn't compile: Take must come last"],
                0,
                "Take(3) runs on the bestiary as it is, so it keeps the first three. The sort only ever sees those three. For the three toughest, sort first, then take."),
            new QuizQuestion(
                "Why put a Where before an OrderBy?",
                null,
                ["The answer is the same, but the sort has fewer items to deal with", "OrderBy can't come first", "Where only works on sorted sequences", "It changes the order of the results"],
                0,
                "Filtering keeps the same items whichever comes first, and Where keeps their order. But OrderBy has to read and sort everything it's given, so giving it less saves work."),
            new QuizQuestion(
                "When does this chain do its work?",
                "var names = bestiary.Where(m => m.Level > 3).Select(m => m.Name);",
                ["When names is walked, such as by foreach or string.Join", "On this line, as it's written", "When the program starts", "Never: a chain needs ToList to run"],
                0,
                "Where and Select are lazy. The line only builds the chain; the work happens when something walks it."),
            new QuizQuestion(
                "Which question needs Count at the end of the chain?",
                null,
                ["How many undead are above level 4?", "Which undead are above level 4?", "What are the names of the undead?", "Which undead is the toughest?"],
                0,
                "\"How many\" asks for one number, so the chain ends with Count. \"Which\" asks for the items themselves, and \"the toughest\" for one item, with MaxBy."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.11.c1", "How do you read a chain of LINQ calls?", "From top to bottom: each step works on what the step before gave back. At each step, ask what type it is and what's in it."),
            new RecapCard("3.8.11.c2", "Why does the order of the steps matter?", "Each step only sees what the one before gave it. Take before OrderBy takes the first few, not the top few, and Select before Where throws away what Where needs."),
            new RecapCard("3.8.11.c3", "How is a long chain laid out?", "One call to a line, with the dot at the start of each line, and the ; after the last call."),
            new RecapCard("3.8.11.c4", "How do you find the step of a chain that goes wrong?", "Split it into variables with good names, one step each, and print what each one holds."),
        ],
    };

    private static LessonContent ProjectTheBestiarySearch() => new()
    {
        LessonId = "3.8.12",
        Concept = """
            **What you'll build:** a search for Emberfall's bestiary, the hunter's book of every monster met so far. The player types a command, and the program answers it with a LINQ query: the whole book in order, one family, a band of levels, one monster by name, the toughest few, a page at a time, and a few numbers about the lot. Every idea in this unit has a job: Where, Select with each item's position, OrderBy and ThenBy, FirstOrDefault, Any, Count, Sum, Average, MinBy and MaxBy, Skip and Take, a query in query syntax, and ToList wherever a result is walked more than once.

            **The bestiary.** Ten monsters, written down in the order the hunter met them:

            ```
            List<Monster> bestiary =
            [
                new Monster("Wolf", "Beast", 2, 40),
                new Monster("Ghoul", "Undead", 5, 75),
                new Monster("Rat swarm", "Beast", 1, 25),
                new Monster("Ash wraith", "Spirit", 7, 90),
                new Monster("Bandit", "Humanoid", 4, 60),
                new Monster("Grave knight", "Undead", 9, 180),
                new Monster("Bone archer", "Undead", 4, 45),
                new Monster("Cave bear", "Beast", 6, 110),
                new Monster("Marsh hag", "Humanoid", 6, 85),
                new Monster("Bog wisp", "Spirit", 2, 30)
            ];

            record Monster(string Name, string Family, int Level, int Health);
            ```

            **The commands:**

            - `list` shows every monster, lowest level first, and monsters of the same level by name.
            - `family NAME` shows the monsters of one family, in the same order. Capitals don't matter.
            - `levels LOW HIGH` shows the monsters from one level to another, both included.
            - `find NAME` shows one monster by its name. Capitals don't matter here either.
            - `top N` shows the N toughest monsters, most health first.
            - `stats` shows how many monsters there are, their average level, how many are level 6 or more, their total health, and the toughest and the weakest.
            - `page N` shows the list four monsters at a time.
            - `done` closes the book. Anything else gets a line saying what to try.

            **A sample run.** The prompts are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `list`, `page 2`, `page 4`, `family undead`, `family dragon`, `levels 3 5`, `levels 10 12`, `find cave bear`, `find WOLF`, `find hydra`, `TOP 3`, `top lots`, `stats`, `dance` and `done`, it prints:

            ```text
            Command?
            Rat swarm (Beast, level 1, 25 health)
            Bog wisp (Spirit, level 2, 30 health)
            Wolf (Beast, level 2, 40 health)
            Bandit (Humanoid, level 4, 60 health)
            Bone archer (Undead, level 4, 45 health)
            Ghoul (Undead, level 5, 75 health)
            Cave bear (Beast, level 6, 110 health)
            Marsh hag (Humanoid, level 6, 85 health)
            Ash wraith (Spirit, level 7, 90 health)
            Grave knight (Undead, level 9, 180 health)
            Command?
            Page 2 of 3:
            Bone archer (Undead, level 4, 45 health)
            Ghoul (Undead, level 5, 75 health)
            Cave bear (Beast, level 6, 110 health)
            Marsh hag (Humanoid, level 6, 85 health)
            Command?
            Pages run from 1 to 3.
            Command?
            Bone archer (Undead, level 4, 45 health)
            Ghoul (Undead, level 5, 75 health)
            Grave knight (Undead, level 9, 180 health)
            Command?
            The bestiary has no family called dragon.
            Command?
            Bandit (Humanoid, level 4, 60 health)
            Bone archer (Undead, level 4, 45 health)
            Ghoul (Undead, level 5, 75 health)
            Command?
            No monsters match.
            Command?
            Cave bear (Beast, level 6, 110 health)
            Command?
            Wolf (Beast, level 2, 40 health)
            Command?
            No monster called hydra.
            Command?
            1. Grave knight: 180 health
            2. Cave bear: 110 health
            3. Ash wraith: 90 health
            Command?
            Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.
            Command?
            10 monsters, average level 4.6.
            Level 6 or more: 4.
            Total health: 740.
            Toughest: Grave knight (180 health). Weakest: Rat swarm (25 health).
            Command?
            Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.
            Command?
            You close the bestiary.
            ```

            **The pieces:**

            - `record Monster(string Name, string Family, int Level, int Health)`, and the bestiary.
            - `byLevel`: the bestiary sorted by level and then by name, made once with ToList.
            - Describe, which gives back a monster's line, and Show, which prints a sequence of monsters, or `No monsters match.` when there are none.
            - A method for each command: ShowFamily, ShowLevels, FindMonster, ShowTop, ShowStats and ShowPage, each built round one or two LINQ calls.
            - Run, which reads one command, and the command loop.

            **The plan:**

            1. The bestiary: the record, the list, byLevel, Describe and Show.
            2. Families.
            3. Levels, in query syntax.
            4. Finding a monster by name.
            5. The toughest few.
            6. The numbers.
            7. Pages.
            8. Reading commands.
            9. The player's commands.

            Steps 1 to 8 test the program with a few lines after the setup, which each step replaces. From step 3, the last of those lines call each method written in the steps before once more, so none of them sits unused. Step 9 swaps the test lines for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the outside in.** Start from the sample run, and for each line ask which query makes it. `Page 2 of 3:` needs the number of pages and a slice of the sorted list: Skip and Take. `No monster called hydra.` needs a search that can come back empty without stopping the program: FirstOrDefault, not First. `Toughest: Grave knight (180 health).` needs the monster, not just its health: MaxBy, not Max.

            **Sort once, keep the result.** list, family, levels and page all want the monsters in the same order. byLevel sorts the bestiary once, and ToList keeps the result, so no command sorts again. Each command's own query, such as the Where in ShowFamily, is deferred: it runs when Show walks it. Show needs what it's handed twice, once to see whether it's empty and once to print it, so it materialises it first with ToList, and the query's work is done only once.

            **Guard the methods that need something.** Average, like Min and Max, stops the program on an empty sequence of numbers. ShowStats asks MaxBy first: on an empty list of records it gives back null instead, so one null check guards everything after it. FirstOrDefault and an `is null` check do the same job for find.

            **Test the edges.** Each step's tests try more than the easy path: a filter that matches nothing, a family in capitals and one that doesn't exist, a band of levels the wrong way round, a top list longer than the book, an empty list for the numbers, a page past the end and a page 0, a command with a word missing, and a command the program doesn't know.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller search: the quest board",
                """
                List<Quest> board =
                [
                    new Quest("Z01-Q004", "Wolves at the mill", 3),
                    new Quest("Z01-Q001", "A cart in the ditch", 1),
                    new Quest("Z01-Q007", "The drowned bell", 5),
                    new Quest("Z01-Q002", "Herbs for the healer", 1)
                ];

                List<Quest> byLevel = board
                    .OrderBy(q => q.Level)
                    .ThenBy(q => q.Id, StringComparer.Ordinal)
                    .ToList();

                Show(byLevel);
                Show(byLevel.Where(q => q.Level > 9));
                FindQuest("z01-q007");
                FindQuest("Z09-Q001");

                void Show(IEnumerable<Quest> quests)
                {
                    List<Quest> found = quests.ToList();
                    if (found.Count == 0)
                    {
                        Console.WriteLine("No quests match.");
                        return;
                    }

                    foreach (Quest quest in found)
                    {
                        Console.WriteLine($"{quest.Id} {quest.Title} (level {quest.Level})");
                    }
                }

                void FindQuest(string id)
                {
                    Quest? quest = board.FirstOrDefault(q => q.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
                    Console.WriteLine(quest is null ? $"No quest {id}." : $"{quest.Id}: {quest.Title}");
                }

                record Quest(string Id, string Title, int Level);
                """,
                """
                This prints:

                ```text
                Z01-Q001 A cart in the ditch (level 1)
                Z01-Q002 Herbs for the healer (level 1)
                Z01-Q004 Wolves at the mill (level 3)
                Z01-Q007 The drowned bell (level 5)
                No quests match.
                Z01-Q007: The drowned bell
                No quest Z09-Q001.
                ```

                The shape of steps 1 and 4, for the quest board. byLevel is sorted once, by level and then by id, and kept with ToList. Show materialises whatever it's handed, so it can ask whether there's anything in it and then print it, without running the query twice. FindQuest uses FirstOrDefault, so a quest id that isn't on the board gives back null and a polite line, not an exception. The id was typed in small letters, and OrdinalIgnoreCase finds it anyway.

                **Try this:** add a method `ShowUpTo(int level)` that shows the quests up to that level, with a Where on byLevel, and call it with 1.
                """),
            new WorkedExample(
                "A smaller report: the loot shelf",
                """
                const int PageSize = 2;

                List<Item> shelf =
                [
                    new Item("Iron dagger", 12),
                    new Item("Wolf pelt", 4),
                    new Item("Silver ring", 30),
                    new Item("Healing draught", 8),
                    new Item("Oak shield", 18)
                ];

                ShowDearest(3);
                ShowReport(shelf);
                ShowReport([]);
                ShowPage(3);
                ShowPage(4);

                void ShowDearest(int count)
                {
                    IEnumerable<string> lines = shelf
                        .OrderByDescending(item => item.Price)
                        .Take(count)
                        .Select((item, place) => $"{place + 1}. {item.Name}: {item.Price} gold");
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }
                }

                void ShowReport(List<Item> items)
                {
                    Item? dearest = items.MaxBy(item => item.Price);
                    if (dearest is null)
                    {
                        Console.WriteLine("The shelf is empty.");
                        return;
                    }

                    Console.WriteLine($"{items.Count} items worth {items.Sum(item => item.Price)} gold, {items.Average(item => item.Price):F1} on average. Dearest: {dearest.Name}.");
                }

                void ShowPage(int page)
                {
                    int pages = (shelf.Count + PageSize - 1) / PageSize;
                    if (page < 1 || page > pages)
                    {
                        Console.WriteLine($"Pages run from 1 to {pages}.");
                        return;
                    }

                    IEnumerable<string> names = shelf.Skip((page - 1) * PageSize).Take(PageSize).Select(item => item.Name);
                    Console.WriteLine($"Page {page} of {pages}: {string.Join(", ", names)}");
                }

                record Item(string Name, int Price);
                """,
                """
                This prints:

                ```text
                1. Silver ring: 30 gold
                2. Oak shield: 18 gold
                3. Iron dagger: 12 gold
                5 items worth 72 gold, 14.4 on average. Dearest: Silver ring.
                The shelf is empty.
                Page 3 of 3: Oak shield
                Pages run from 1 to 3.
                ```

                The shape of steps 5, 6 and 7, for a trader's shelf. ShowDearest sorts by price, most first, takes the first few, and numbers them with the form of Select that hands over each item's position, counted from 0. ShowReport asks MaxBy first: for an empty shelf it gives back null, and the method stops before Average, which would stop the program on an empty list. Five items at two a page make (5 + 2 − 1) / 2, which is 3 pages, and the last page holds only what's left: Take asks for two, and gets one.

                **Try this:** change PageSize to 3, and work out what pages 2 and 3 print before you run it.
                """),
            new WorkedExample(
                "A smaller command reader: the trader",
                """
                List<Item> shelf = [new Item("Wolf pelt", 4), new Item("Healing draught", 8), new Item("Iron dagger", 12), new Item("Oak shield", 18)];
                string[] script = ["under 10", "BETWEEN 5 15", "between 5", "under lots", "haggle"];

                foreach (string line in script)
                {
                    Console.WriteLine($"> {line}");
                    Run(line);
                }

                void Run(string command)
                {
                    int space = command.IndexOf(' ');
                    string verb = (space < 0 ? command : command.Substring(0, space)).ToLower();
                    string rest = space < 0 ? "" : command.Substring(space + 1);

                    if (verb == "under" && int.TryParse(rest, out int limit))
                    {
                        Show(shelf.Where(item => item.Price < limit));
                    }
                    else if (verb == "between" && rest.Split(' ') is [string low, string high] && int.TryParse(low, out int cheapest) && int.TryParse(high, out int dearest))
                    {
                        Show(shelf.Where(item => item.Price >= cheapest && item.Price <= dearest));
                    }
                    else
                    {
                        Console.WriteLine("Try under N or between LOW HIGH.");
                    }
                }

                void Show(IEnumerable<Item> items) => Console.WriteLine(string.Join(", ", items.Select(item => $"{item.Name} ({item.Price} gold)")));

                record Item(string Name, int Price);
                """,
                """
                This prints:

                ```text
                > under 10
                Wolf pelt (4 gold), Healing draught (8 gold)
                > BETWEEN 5 15
                Healing draught (8 gold), Iron dagger (12 gold)
                > between 5
                Try under N or between LOW HIGH.
                > under lots
                Try under N or between LOW HIGH.
                > haggle
                Try under N or between LOW HIGH.
                ```

                The shape of step 8. Run cuts the command at its first space: the verb before it, in lower case so `BETWEEN` works, and the rest after it, or `""` if there's no space. A list pattern (lesson 2.17.6) checks that the rest of a between command is exactly two words, and the TryParse calls check that both are numbers. Only then is the query run, and its lambda uses the numbers just read. Anything that doesn't fit falls through to the last line.

                **Try this:** add a command `over N`, for the items that cost more than N.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<Monster> bestiary = [new Monster("Wolf", 2), new Monster("Rat swarm", 1)];
                List<Monster> byLevel = bestiary.OrderBy(m => m.Level).ToList();
                bestiary.Add(new Monster("Imp", 0));

                Console.WriteLine(string.Join(", ", byLevel.Select(m => m.Name)));

                record Monster(string Name, int Level);
                """,
                "What does this print?",
                ["Rat swarm, Wolf", "Imp, Rat swarm, Wolf", "Wolf, Rat swarm", "Wolf, Rat swarm, Imp"],
                0,
                "ToList ran the sort there and then, and kept the result in a new list. The Imp joins the bestiary afterwards, so byLevel never sees it."),
            new PredictQuestion(
                """
                string[] names = ["Rat swarm", "Bog wisp", "Wolf", "Bandit", "Bone archer", "Ghoul"];
                int page = 2;
                Console.WriteLine(string.Join(", ", names.Skip((page - 1) * 4).Take(4)));
                """,
                "What does this print?",
                ["Bone archer, Ghoul", "Bandit, Bone archer, Ghoul", "Nothing: there aren't 4 names left", "It stops with an exception"],
                0,
                "Page 2 skips the first 4 names. Take(4) asks for four more, and when fewer are left, it gives back what there is."),
            new PredictQuestion(
                """
                List<string> families = ["Beast", "Undead", "Spirit"];
                string typed = "UNDEAD";
                bool known = families.Any(family => family.Equals(typed, StringComparison.OrdinalIgnoreCase));
                Console.WriteLine(known ? $"Showing {typed}." : $"No family called {typed}.");
                """,
                "What does this print?",
                ["Showing UNDEAD.", "No family called UNDEAD.", "Showing Undead.", "It doesn't compile: Any needs a sequence of monsters"],
                0,
                "OrdinalIgnoreCase lets UNDEAD match Undead, so Any gives back true. The line prints typed, as the player typed it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.8.12.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the bestiary",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The bestiary search` and has:

                    - a record `Monster(string Name, string Family, int Level, int Health)`;
                    - `bestiary`, a `List<Monster>` holding these ten monsters, in this order:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];
                    ```

                    - `byLevel`, a `List<Monster>` made from the bestiary with OrderBy, ThenBy and ToList: lowest level first, and monsters of the same level by name, with StringComparer.Ordinal;
                    - a method `string Describe(Monster monster)` that gives back a monster's line, such as `Wolf (Beast, level 2, 40 health)`;
                    - a method `void Show(IEnumerable<Monster> monsters)` that materialises what it's handed with ToList, then prints `No monsters match.` if there's nothing in it, and otherwise each monster's line from Describe.

                    Test it with these lines:

                    ```
                    Show(byLevel);
                    Show(bestiary.Where(m => m.Level > 20));
                    Console.WriteLine($"{bestiary[0].Name} comes first in the book, {byLevel[0].Name} in the list.");
                    ```

                    ```text
                    Rat swarm (Beast, level 1, 25 health)
                    Bog wisp (Spirit, level 2, 30 health)
                    Wolf (Beast, level 2, 40 health)
                    Bandit (Humanoid, level 4, 60 health)
                    Bone archer (Undead, level 4, 45 health)
                    Ghoul (Undead, level 5, 75 health)
                    Cave bear (Beast, level 6, 110 health)
                    Marsh hag (Humanoid, level 6, 85 health)
                    Ash wraith (Spirit, level 7, 90 health)
                    Grave knight (Undead, level 9, 180 health)
                    No monsters match.
                    Wolf comes first in the book, Rat swarm in the list.
                    ```
                    """,
                ExpectedOutput = "Rat swarm (Beast, level 1, 25 health)\nBog wisp (Spirit, level 2, 30 health)\nWolf (Beast, level 2, 40 health)\nBandit (Humanoid, level 4, 60 health)\nBone archer (Undead, level 4, 45 health)\nGhoul (Undead, level 5, 75 health)\nCave bear (Beast, level 6, 110 health)\nMarsh hag (Humanoid, level 6, 85 health)\nAsh wraith (Spirit, level 7, 90 health)\nGrave knight (Undead, level 9, 180 health)\nNo monsters match.\nWolf comes first in the book, Rat swarm in the list.",
                MustContain = ["// The bestiary search", "record Monster(string Name, string Family, int Level, int Health)", ".OrderBy(", ".ThenBy(", "StringComparer.Ordinal", ".ToList()", "string Describe(Monster monster)", "void Show(IEnumerable<Monster> monsters)"],
                MustNotContain = ["Rat swarm (Beast", "level 1, 25"],
                Hint = "byLevel is one chain: bestiary.OrderBy(m => m.Level).ThenBy(m => m.Name, StringComparer.Ordinal).ToList(). In Show, List<Monster> found = monsters.ToList(); gives you a Count to check before the foreach.",
                Solution = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    Show(byLevel);
                    Show(bestiary.Where(m => m.Level > 20));
                    Console.WriteLine($"{bestiary[0].Name} comes first in the book, {byLevel[0].Name} in the list.");

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.12.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: families",
                Prompt = """
                    Add a method `void ShowFamily(string family)`. It keeps its test in a `Func<Monster, bool> inFamily`: the monster's family equals family, ignoring case, with StringComparison.OrdinalIgnoreCase. If no monster in the bestiary passes the test, which Any can tell you, it prints `The bestiary has no family called FAMILY.`, with the family as it was typed. Otherwise it shows the family's monsters from byLevel, so they come out in order.

                    Replace the test lines with these:

                    ```
                    ShowFamily("undead");
                    ShowFamily("SPIRIT");
                    ShowFamily("dragon");
                    ```

                    It should print:

                    ```text
                    Bone archer (Undead, level 4, 45 health)
                    Ghoul (Undead, level 5, 75 health)
                    Grave knight (Undead, level 9, 180 health)
                    Bog wisp (Spirit, level 2, 30 health)
                    Ash wraith (Spirit, level 7, 90 health)
                    The bestiary has no family called dragon.
                    ```
                    """,
                StarterCode = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    Show(byLevel);
                    Show(bestiary.Where(m => m.Level > 20));
                    Console.WriteLine($"{bestiary[0].Name} comes first in the book, {byLevel[0].Name} in the list.");

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Bone archer (Undead, level 4, 45 health)\nGhoul (Undead, level 5, 75 health)\nGrave knight (Undead, level 9, 180 health)\nBog wisp (Spirit, level 2, 30 health)\nAsh wraith (Spirit, level 7, 90 health)\nThe bestiary has no family called dragon.",
                MustContain = ["void ShowFamily(string family)", "Func<Monster, bool> inFamily", "StringComparison.OrdinalIgnoreCase", ".Any(inFamily)", ".Where(inFamily)"],
                MustNotContain = ["Ghoul (Undead", "no family called dragon"],
                Hint = "A Func<Monster, bool> can be handed to both Any and Where, so the test is written once. Show already prints the lines, so ShowFamily only needs to pick the monsters.",
                Solution = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowFamily("undead");
                    ShowFamily("SPIRIT");
                    ShowFamily("dragon");

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.12.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: levels, in query syntax",
                Prompt = """
                    Add a method `void ShowLevels(int lowest, int highest)` that shows the monsters from the lowest level to the highest, both included. Write its query in query syntax, starting `from monster in byLevel`, with a where and a select, keep it in an `IEnumerable<Monster>`, and hand it to Show. byLevel is already in order, so the query needs no orderby.

                    Replace the test lines with these. The last of them call the methods from earlier steps once each, so every method is still in use:

                    ```
                    ShowLevels(3, 5);
                    ShowLevels(9, 20);
                    ShowLevels(6, 2);
                    ShowFamily("spirit");
                    ```

                    It should print:

                    ```text
                    Bandit (Humanoid, level 4, 60 health)
                    Bone archer (Undead, level 4, 45 health)
                    Ghoul (Undead, level 5, 75 health)
                    Grave knight (Undead, level 9, 180 health)
                    No monsters match.
                    Bog wisp (Spirit, level 2, 30 health)
                    Ash wraith (Spirit, level 7, 90 health)
                    ```
                    """,
                StarterCode = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowFamily("undead");
                    ShowFamily("SPIRIT");
                    ShowFamily("dragon");

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Bandit (Humanoid, level 4, 60 health)\nBone archer (Undead, level 4, 45 health)\nGhoul (Undead, level 5, 75 health)\nGrave knight (Undead, level 9, 180 health)\nNo monsters match.\nBog wisp (Spirit, level 2, 30 health)\nAsh wraith (Spirit, level 7, 90 health)",
                MustContain = ["void ShowLevels(int lowest, int highest)", "from monster in byLevel", "where ", "select monster"],
                MustNotContain = ["Bandit (Humanoid", "Grave knight (Undead"],
                Hint = "A query starts with from and ends with select: from monster in byLevel, then where monster.Level >= lowest && monster.Level <= highest, then select monster. Levels 6 to 2 match nothing, and Show already handles that.",
                Solution = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowLevels(3, 5);
                    ShowLevels(9, 20);
                    ShowLevels(6, 2);
                    ShowFamily("spirit");

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.12.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: finding a monster by name",
                Prompt = """
                    Add a method `void FindMonster(string name)`. It finds the first monster in the bestiary whose name equals name, ignoring case, with FirstOrDefault, and keeps it in a `Monster?`. Then it prints the monster's line from Describe, or `No monster called NAME.` if there's none, with the name as it was typed.

                    Replace the test lines with these. The last of them call the methods from earlier steps once each, so every method is still in use:

                    ```
                    FindMonster("Ghoul");
                    FindMonster("cave BEAR");
                    FindMonster("hydra");
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    ```

                    It should print:

                    ```text
                    Ghoul (Undead, level 5, 75 health)
                    Cave bear (Beast, level 6, 110 health)
                    No monster called hydra.
                    Bog wisp (Spirit, level 2, 30 health)
                    Ash wraith (Spirit, level 7, 90 health)
                    Grave knight (Undead, level 9, 180 health)
                    ```
                    """,
                StarterCode = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowLevels(3, 5);
                    ShowLevels(9, 20);
                    ShowLevels(6, 2);
                    ShowFamily("spirit");

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Ghoul (Undead, level 5, 75 health)\nCave bear (Beast, level 6, 110 health)\nNo monster called hydra.\nBog wisp (Spirit, level 2, 30 health)\nAsh wraith (Spirit, level 7, 90 health)\nGrave knight (Undead, level 9, 180 health)",
                MustContain = ["void FindMonster(string name)", "Monster? ", ".FirstOrDefault(", "is null"],
                MustNotContain = ["No monster called hydra", "Ghoul (Undead"],
                Hint = "FirstOrDefault gives back null when nothing passes, so its result goes in a Monster?. After an is null check, C# knows the monster is there, and Describe can have it.",
                Solution = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    FindMonster("Ghoul");
                    FindMonster("cave BEAR");
                    FindMonster("hydra");
                    ShowFamily("spirit");
                    ShowLevels(9, 9);

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.12.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the toughest few",
                Prompt = """
                    Add a method `void ShowTop(int count)` that prints the count toughest monsters in the bestiary, most health first, numbered from 1, as in `1. Grave knight: 180 health`. Make the lines in one chain, an `IEnumerable<string>`, with OrderByDescending, Take and the form of Select that hands you each item's position too, then print them with foreach.

                    Replace the test lines with these. The last of them call the methods from earlier steps once each, so every method is still in use:

                    ```
                    ShowTop(2);
                    ShowTop(12);
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    FindMonster("wolf");
                    ```

                    It should print:

                    ```text
                    1. Grave knight: 180 health
                    2. Cave bear: 110 health
                    1. Grave knight: 180 health
                    2. Cave bear: 110 health
                    3. Ash wraith: 90 health
                    4. Marsh hag: 85 health
                    5. Ghoul: 75 health
                    6. Bandit: 60 health
                    7. Bone archer: 45 health
                    8. Wolf: 40 health
                    9. Bog wisp: 30 health
                    10. Rat swarm: 25 health
                    Bog wisp (Spirit, level 2, 30 health)
                    Ash wraith (Spirit, level 7, 90 health)
                    Grave knight (Undead, level 9, 180 health)
                    Wolf (Beast, level 2, 40 health)
                    ```
                    """,
                StarterCode = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    FindMonster("Ghoul");
                    FindMonster("cave BEAR");
                    FindMonster("hydra");
                    ShowFamily("spirit");
                    ShowLevels(9, 9);

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "1. Grave knight: 180 health\n2. Cave bear: 110 health\n1. Grave knight: 180 health\n2. Cave bear: 110 health\n3. Ash wraith: 90 health\n4. Marsh hag: 85 health\n5. Ghoul: 75 health\n6. Bandit: 60 health\n7. Bone archer: 45 health\n8. Wolf: 40 health\n9. Bog wisp: 30 health\n10. Rat swarm: 25 health\nBog wisp (Spirit, level 2, 30 health)\nAsh wraith (Spirit, level 7, 90 health)\nGrave knight (Undead, level 9, 180 health)\nWolf (Beast, level 2, 40 health)",
                MustContain = ["void ShowTop(int count)", ".OrderByDescending(", ".Take(count)", ".Select(("],
                MustNotContain = ["1. Grave knight", "180 health"],
                Hint = "Select((m, place) => ...) hands you each monster and its position, counted from 0, so the number to print is place + 1. Take(12) asks for more than there are, and simply gives back all ten.",
                Solution = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowTop(2);
                    ShowTop(12);
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    FindMonster("wolf");

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    void ShowTop(int count)
                    {
                        IEnumerable<string> lines = bestiary
                            .OrderByDescending(m => m.Health)
                            .Take(count)
                            .Select((m, place) => $"{place + 1}. {m.Name}: {m.Health} health");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.12.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the numbers",
                Prompt = """
                    Add a method `void ShowStats(List<Monster> monsters)`. It finds the toughest and the weakest monster by health, with MaxBy and MinBy, each in a `Monster?`. If either is null, the list is empty, so it prints `No monsters to count.` and stops before Average can stop the program. Otherwise it prints four lines: how many monsters there are and their average level, to one decimal place; how many are level 6 or more, with Count; their total health, with Sum; and the toughest and the weakest.

                    Replace the test lines with these. The last of them call the methods from earlier steps once each, so every method is still in use:

                    ```
                    ShowStats(bestiary);
                    ShowStats([]);
                    ShowStats(bestiary.Where(m => m.Family == "Beast").ToList());
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    FindMonster("wolf");
                    ShowTop(1);
                    ```

                    It should print:

                    ```text
                    10 monsters, average level 4.6.
                    Level 6 or more: 4.
                    Total health: 740.
                    Toughest: Grave knight (180 health). Weakest: Rat swarm (25 health).
                    No monsters to count.
                    3 monsters, average level 3.0.
                    Level 6 or more: 1.
                    Total health: 175.
                    Toughest: Cave bear (110 health). Weakest: Rat swarm (25 health).
                    Bog wisp (Spirit, level 2, 30 health)
                    Ash wraith (Spirit, level 7, 90 health)
                    Grave knight (Undead, level 9, 180 health)
                    Wolf (Beast, level 2, 40 health)
                    1. Grave knight: 180 health
                    ```
                    """,
                StarterCode = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowTop(2);
                    ShowTop(12);
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    FindMonster("wolf");

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    void ShowTop(int count)
                    {
                        IEnumerable<string> lines = bestiary
                            .OrderByDescending(m => m.Health)
                            .Take(count)
                            .Select((m, place) => $"{place + 1}. {m.Name}: {m.Health} health");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "10 monsters, average level 4.6.\nLevel 6 or more: 4.\nTotal health: 740.\nToughest: Grave knight (180 health). Weakest: Rat swarm (25 health).\nNo monsters to count.\n3 monsters, average level 3.0.\nLevel 6 or more: 1.\nTotal health: 175.\nToughest: Cave bear (110 health). Weakest: Rat swarm (25 health).\nBog wisp (Spirit, level 2, 30 health)\nAsh wraith (Spirit, level 7, 90 health)\nGrave knight (Undead, level 9, 180 health)\nWolf (Beast, level 2, 40 health)\n1. Grave knight: 180 health",
                MustContain = ["void ShowStats(List<Monster> monsters)", ".MaxBy(", ".MinBy(", ".Average(", ":F1}", ".Count(", ".Sum("],
                MustNotContain = ["4.6", "740", "175"],
                Hint = "One check, if (toughest is null || weakest is null), guards the rest: after it, both are known to be there. A list has a Count property for how many there are, and Count(m => m.Level >= 6) counts the ones that pass.",
                Solution = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowStats(bestiary);
                    ShowStats([]);
                    ShowStats(bestiary.Where(m => m.Family == "Beast").ToList());
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    FindMonster("wolf");
                    ShowTop(1);

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    void ShowTop(int count)
                    {
                        IEnumerable<string> lines = bestiary
                            .OrderByDescending(m => m.Health)
                            .Take(count)
                            .Select((m, place) => $"{place + 1}. {m.Name}: {m.Health} health");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    void ShowStats(List<Monster> monsters)
                    {
                        Monster? toughest = monsters.MaxBy(m => m.Health);
                        Monster? weakest = monsters.MinBy(m => m.Health);
                        if (toughest is null || weakest is null)
                        {
                            Console.WriteLine("No monsters to count.");
                            return;
                        }

                        Console.WriteLine($"{monsters.Count} monsters, average level {monsters.Average(m => m.Level):F1}.");
                        Console.WriteLine($"Level 6 or more: {monsters.Count(m => m.Level >= 6)}.");
                        Console.WriteLine($"Total health: {monsters.Sum(m => m.Health)}.");
                        Console.WriteLine($"Toughest: {toughest.Name} ({toughest.Health} health). Weakest: {weakest.Name} ({weakest.Health} health).");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.12.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Step 7: pages",
                Prompt = """
                    Add `const int PageSize = 4;` under the first comment, and a method `void ShowPage(int page)`. The number of pages is (byLevel.Count + PageSize − 1) / PageSize. A page outside 1 to that number prints `Pages run from 1 to N.`. Otherwise it prints `Page P of N:` and then shows that page of byLevel, with Skip and Take.

                    Replace the test lines with these. The last of them call the methods from earlier steps once each, so every method is still in use:

                    ```
                    ShowPage(1);
                    ShowPage(3);
                    ShowPage(4);
                    ShowPage(0);
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    FindMonster("wolf");
                    ShowTop(1);
                    ShowStats([]);
                    ```

                    It should print:

                    ```text
                    Page 1 of 3:
                    Rat swarm (Beast, level 1, 25 health)
                    Bog wisp (Spirit, level 2, 30 health)
                    Wolf (Beast, level 2, 40 health)
                    Bandit (Humanoid, level 4, 60 health)
                    Page 3 of 3:
                    Ash wraith (Spirit, level 7, 90 health)
                    Grave knight (Undead, level 9, 180 health)
                    Pages run from 1 to 3.
                    Pages run from 1 to 3.
                    Bog wisp (Spirit, level 2, 30 health)
                    Ash wraith (Spirit, level 7, 90 health)
                    Grave knight (Undead, level 9, 180 health)
                    Wolf (Beast, level 2, 40 health)
                    1. Grave knight: 180 health
                    No monsters to count.
                    ```
                    """,
                StarterCode = """
                    // The bestiary search

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowStats(bestiary);
                    ShowStats([]);
                    ShowStats(bestiary.Where(m => m.Family == "Beast").ToList());
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    FindMonster("wolf");
                    ShowTop(1);

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    void ShowTop(int count)
                    {
                        IEnumerable<string> lines = bestiary
                            .OrderByDescending(m => m.Health)
                            .Take(count)
                            .Select((m, place) => $"{place + 1}. {m.Name}: {m.Health} health");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    void ShowStats(List<Monster> monsters)
                    {
                        Monster? toughest = monsters.MaxBy(m => m.Health);
                        Monster? weakest = monsters.MinBy(m => m.Health);
                        if (toughest is null || weakest is null)
                        {
                            Console.WriteLine("No monsters to count.");
                            return;
                        }

                        Console.WriteLine($"{monsters.Count} monsters, average level {monsters.Average(m => m.Level):F1}.");
                        Console.WriteLine($"Level 6 or more: {monsters.Count(m => m.Level >= 6)}.");
                        Console.WriteLine($"Total health: {monsters.Sum(m => m.Health)}.");
                        Console.WriteLine($"Toughest: {toughest.Name} ({toughest.Health} health). Weakest: {weakest.Name} ({weakest.Health} health).");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Page 1 of 3:\nRat swarm (Beast, level 1, 25 health)\nBog wisp (Spirit, level 2, 30 health)\nWolf (Beast, level 2, 40 health)\nBandit (Humanoid, level 4, 60 health)\nPage 3 of 3:\nAsh wraith (Spirit, level 7, 90 health)\nGrave knight (Undead, level 9, 180 health)\nPages run from 1 to 3.\nPages run from 1 to 3.\nBog wisp (Spirit, level 2, 30 health)\nAsh wraith (Spirit, level 7, 90 health)\nGrave knight (Undead, level 9, 180 health)\nWolf (Beast, level 2, 40 health)\n1. Grave knight: 180 health\nNo monsters to count.",
                MustContain = ["const int PageSize = 4;", "void ShowPage(int page)", ".Skip(", ".Take(PageSize)"],
                MustNotContain = ["Page 1 of 3", "from 1 to 3"],
                Hint = "Page 1 skips nothing and page 2 skips one page's worth, so page P skips (P − 1) × PageSize. The last page holds only what's left, and Take gives back what there is.",
                Solution = """
                    // The bestiary search

                    const int PageSize = 4;

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowPage(1);
                    ShowPage(3);
                    ShowPage(4);
                    ShowPage(0);
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    FindMonster("wolf");
                    ShowTop(1);
                    ShowStats([]);

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    void ShowTop(int count)
                    {
                        IEnumerable<string> lines = bestiary
                            .OrderByDescending(m => m.Health)
                            .Take(count)
                            .Select((m, place) => $"{place + 1}. {m.Name}: {m.Health} health");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    void ShowStats(List<Monster> monsters)
                    {
                        Monster? toughest = monsters.MaxBy(m => m.Health);
                        Monster? weakest = monsters.MinBy(m => m.Health);
                        if (toughest is null || weakest is null)
                        {
                            Console.WriteLine("No monsters to count.");
                            return;
                        }

                        Console.WriteLine($"{monsters.Count} monsters, average level {monsters.Average(m => m.Level):F1}.");
                        Console.WriteLine($"Level 6 or more: {monsters.Count(m => m.Level >= 6)}.");
                        Console.WriteLine($"Total health: {monsters.Sum(m => m.Health)}.");
                        Console.WriteLine($"Toughest: {toughest.Name} ({toughest.Health} health). Weakest: {weakest.Name} ({weakest.Health} health).");
                    }

                    void ShowPage(int page)
                    {
                        int pages = (byLevel.Count + PageSize - 1) / PageSize;
                        if (page < 1 || page > pages)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages}:");
                        Show(byLevel.Skip((page - 1) * PageSize).Take(PageSize));
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.12.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: reading commands",
                Prompt = """
                    Add a method `void Run(string command)`. It cuts the command at its first space, with IndexOf and Substring, into a verb, in lower case, and the rest, which is `""` when there's no space. Then:

                    - `list` shows byLevel;
                    - `family NAME` and `find NAME`, with something after them, call ShowFamily and FindMonster;
                    - `levels LOW HIGH` calls ShowLevels when the rest is exactly two numbers: a list pattern, `rest.Split(' ') is [string low, string high]`, checks for two words, and int.TryParse for numbers;
                    - `top N` calls ShowTop when N is a number above 0, and `page N` calls ShowPage when N is a number;
                    - `stats` calls ShowStats with the whole bestiary;
                    - anything else prints `Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.`

                    Replace the test lines with these:

                    ```
                    string[] script = ["FAMILY spirit", "levels 8 9", "levels 8", "find bandit", "find", "top 2", "top 0", "stats", "page 3", "page two", "sing"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }
                    ```

                    It should print:

                    ```text
                    > FAMILY spirit
                    Bog wisp (Spirit, level 2, 30 health)
                    Ash wraith (Spirit, level 7, 90 health)
                    > levels 8 9
                    Grave knight (Undead, level 9, 180 health)
                    > levels 8
                    Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.
                    > find bandit
                    Bandit (Humanoid, level 4, 60 health)
                    > find
                    Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.
                    > top 2
                    1. Grave knight: 180 health
                    2. Cave bear: 110 health
                    > top 0
                    Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.
                    > stats
                    10 monsters, average level 4.6.
                    Level 6 or more: 4.
                    Total health: 740.
                    Toughest: Grave knight (180 health). Weakest: Rat swarm (25 health).
                    > page 3
                    Page 3 of 3:
                    Ash wraith (Spirit, level 7, 90 health)
                    Grave knight (Undead, level 9, 180 health)
                    > page two
                    Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.
                    > sing
                    Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.
                    ```
                    """,
                StarterCode = """
                    // The bestiary search

                    const int PageSize = 4;

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    ShowPage(1);
                    ShowPage(3);
                    ShowPage(4);
                    ShowPage(0);
                    ShowFamily("spirit");
                    ShowLevels(9, 9);
                    FindMonster("wolf");
                    ShowTop(1);
                    ShowStats([]);

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    void ShowTop(int count)
                    {
                        IEnumerable<string> lines = bestiary
                            .OrderByDescending(m => m.Health)
                            .Take(count)
                            .Select((m, place) => $"{place + 1}. {m.Name}: {m.Health} health");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    void ShowStats(List<Monster> monsters)
                    {
                        Monster? toughest = monsters.MaxBy(m => m.Health);
                        Monster? weakest = monsters.MinBy(m => m.Health);
                        if (toughest is null || weakest is null)
                        {
                            Console.WriteLine("No monsters to count.");
                            return;
                        }

                        Console.WriteLine($"{monsters.Count} monsters, average level {monsters.Average(m => m.Level):F1}.");
                        Console.WriteLine($"Level 6 or more: {monsters.Count(m => m.Level >= 6)}.");
                        Console.WriteLine($"Total health: {monsters.Sum(m => m.Health)}.");
                        Console.WriteLine($"Toughest: {toughest.Name} ({toughest.Health} health). Weakest: {weakest.Name} ({weakest.Health} health).");
                    }

                    void ShowPage(int page)
                    {
                        int pages = (byLevel.Count + PageSize - 1) / PageSize;
                        if (page < 1 || page > pages)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages}:");
                        Show(byLevel.Skip((page - 1) * PageSize).Take(PageSize));
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "> FAMILY spirit\nBog wisp (Spirit, level 2, 30 health)\nAsh wraith (Spirit, level 7, 90 health)\n> levels 8 9\nGrave knight (Undead, level 9, 180 health)\n> levels 8\nTry list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.\n> find bandit\nBandit (Humanoid, level 4, 60 health)\n> find\nTry list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.\n> top 2\n1. Grave knight: 180 health\n2. Cave bear: 110 health\n> top 0\nTry list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.\n> stats\n10 monsters, average level 4.6.\nLevel 6 or more: 4.\nTotal health: 740.\nToughest: Grave knight (180 health). Weakest: Rat swarm (25 health).\n> page 3\nPage 3 of 3:\nAsh wraith (Spirit, level 7, 90 health)\nGrave knight (Undead, level 9, 180 health)\n> page two\nTry list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.\n> sing\nTry list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.",
                MustContain = ["void Run(string command)", ".IndexOf(' ')", ".ToLower()", "is [string low, string high]"],
                MustNotContain = ["Bog wisp (Spirit", "Page 3 of 3"],
                Hint = "An if and a chain of else if, one for each command. A condition can hold the checks and the reading together: verb == \"top\" && int.TryParse(rest, out int count) && count > 0. A command that fails its checks falls through to the last else.",
                Solution = """
                    // The bestiary search

                    const int PageSize = 4;

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    string[] script = ["FAMILY spirit", "levels 8 9", "levels 8", "find bandit", "find", "top 2", "top 0", "stats", "page 3", "page two", "sing"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    void ShowTop(int count)
                    {
                        IEnumerable<string> lines = bestiary
                            .OrderByDescending(m => m.Health)
                            .Take(count)
                            .Select((m, place) => $"{place + 1}. {m.Name}: {m.Health} health");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    void ShowStats(List<Monster> monsters)
                    {
                        Monster? toughest = monsters.MaxBy(m => m.Health);
                        Monster? weakest = monsters.MinBy(m => m.Health);
                        if (toughest is null || weakest is null)
                        {
                            Console.WriteLine("No monsters to count.");
                            return;
                        }

                        Console.WriteLine($"{monsters.Count} monsters, average level {monsters.Average(m => m.Level):F1}.");
                        Console.WriteLine($"Level 6 or more: {monsters.Count(m => m.Level >= 6)}.");
                        Console.WriteLine($"Total health: {monsters.Sum(m => m.Health)}.");
                        Console.WriteLine($"Toughest: {toughest.Name} ({toughest.Health} health). Weakest: {weakest.Name} ({weakest.Health} health).");
                    }

                    void ShowPage(int page)
                    {
                        int pages = (byLevel.Count + PageSize - 1) / PageSize;
                        if (page < 1 || page > pages)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages}:");
                        Show(byLevel.Skip((page - 1) * PageSize).Take(PageSize));
                    }

                    void Run(string command)
                    {
                        int space = command.IndexOf(' ');
                        string verb = (space < 0 ? command : command.Substring(0, space)).ToLower();
                        string rest = space < 0 ? "" : command.Substring(space + 1);

                        if (verb == "list")
                        {
                            Show(byLevel);
                        }
                        else if (verb == "family" && rest != "")
                        {
                            ShowFamily(rest);
                        }
                        else if (verb == "levels" && rest.Split(' ') is [string low, string high] && int.TryParse(low, out int lowest) && int.TryParse(high, out int highest))
                        {
                            ShowLevels(lowest, highest);
                        }
                        else if (verb == "find" && rest != "")
                        {
                            FindMonster(rest);
                        }
                        else if (verb == "top" && int.TryParse(rest, out int count) && count > 0)
                        {
                            ShowTop(count);
                        }
                        else if (verb == "stats")
                        {
                            ShowStats(bestiary);
                        }
                        else if (verb == "page" && int.TryParse(rest, out int page))
                        {
                            ShowPage(page);
                        }
                        else
                        {
                            Console.WriteLine("Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.");
                        }
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.8.12.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Step 9: the player's commands",
                Prompt = """
                    Replace the test lines with the player's commands. In a loop, print `Command?` and read a line, `done` if there's none. `done` leaves the loop; anything else goes to Run. After the loop, print `You close the bestiary.`. With the player typing `list`, `page 2`, `page 4`, `family undead`, `family dragon`, `levels 3 5`, `levels 10 12`, `find cave bear`, `find WOLF`, `find hydra`, `TOP 3`, `top lots`, `stats`, `dance` and `done`, it prints:

                    ```text
                    Command?
                    Rat swarm (Beast, level 1, 25 health)
                    Bog wisp (Spirit, level 2, 30 health)
                    Wolf (Beast, level 2, 40 health)
                    Bandit (Humanoid, level 4, 60 health)
                    Bone archer (Undead, level 4, 45 health)
                    Ghoul (Undead, level 5, 75 health)
                    Cave bear (Beast, level 6, 110 health)
                    Marsh hag (Humanoid, level 6, 85 health)
                    Ash wraith (Spirit, level 7, 90 health)
                    Grave knight (Undead, level 9, 180 health)
                    Command?
                    Page 2 of 3:
                    Bone archer (Undead, level 4, 45 health)
                    Ghoul (Undead, level 5, 75 health)
                    Cave bear (Beast, level 6, 110 health)
                    Marsh hag (Humanoid, level 6, 85 health)
                    Command?
                    Pages run from 1 to 3.
                    Command?
                    Bone archer (Undead, level 4, 45 health)
                    Ghoul (Undead, level 5, 75 health)
                    Grave knight (Undead, level 9, 180 health)
                    Command?
                    The bestiary has no family called dragon.
                    Command?
                    Bandit (Humanoid, level 4, 60 health)
                    Bone archer (Undead, level 4, 45 health)
                    Ghoul (Undead, level 5, 75 health)
                    Command?
                    No monsters match.
                    Command?
                    Cave bear (Beast, level 6, 110 health)
                    Command?
                    Wolf (Beast, level 2, 40 health)
                    Command?
                    No monster called hydra.
                    Command?
                    1. Grave knight: 180 health
                    2. Cave bear: 110 health
                    3. Ash wraith: 90 health
                    Command?
                    Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.
                    Command?
                    10 monsters, average level 4.6.
                    Level 6 or more: 4.
                    Total health: 740.
                    Toughest: Grave knight (180 health). Weakest: Rat swarm (25 health).
                    Command?
                    Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.
                    Command?
                    You close the bestiary.
                    ```
                    """,
                StarterCode = """
                    // The bestiary search

                    const int PageSize = 4;

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    string[] script = ["FAMILY spirit", "levels 8 9", "levels 8", "find bandit", "find", "top 2", "top 0", "stats", "page 3", "page two", "sing"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    void ShowTop(int count)
                    {
                        IEnumerable<string> lines = bestiary
                            .OrderByDescending(m => m.Health)
                            .Take(count)
                            .Select((m, place) => $"{place + 1}. {m.Name}: {m.Health} health");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    void ShowStats(List<Monster> monsters)
                    {
                        Monster? toughest = monsters.MaxBy(m => m.Health);
                        Monster? weakest = monsters.MinBy(m => m.Health);
                        if (toughest is null || weakest is null)
                        {
                            Console.WriteLine("No monsters to count.");
                            return;
                        }

                        Console.WriteLine($"{monsters.Count} monsters, average level {monsters.Average(m => m.Level):F1}.");
                        Console.WriteLine($"Level 6 or more: {monsters.Count(m => m.Level >= 6)}.");
                        Console.WriteLine($"Total health: {monsters.Sum(m => m.Health)}.");
                        Console.WriteLine($"Toughest: {toughest.Name} ({toughest.Health} health). Weakest: {weakest.Name} ({weakest.Health} health).");
                    }

                    void ShowPage(int page)
                    {
                        int pages = (byLevel.Count + PageSize - 1) / PageSize;
                        if (page < 1 || page > pages)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages}:");
                        Show(byLevel.Skip((page - 1) * PageSize).Take(PageSize));
                    }

                    void Run(string command)
                    {
                        int space = command.IndexOf(' ');
                        string verb = (space < 0 ? command : command.Substring(0, space)).ToLower();
                        string rest = space < 0 ? "" : command.Substring(space + 1);

                        if (verb == "list")
                        {
                            Show(byLevel);
                        }
                        else if (verb == "family" && rest != "")
                        {
                            ShowFamily(rest);
                        }
                        else if (verb == "levels" && rest.Split(' ') is [string low, string high] && int.TryParse(low, out int lowest) && int.TryParse(high, out int highest))
                        {
                            ShowLevels(lowest, highest);
                        }
                        else if (verb == "find" && rest != "")
                        {
                            FindMonster(rest);
                        }
                        else if (verb == "top" && int.TryParse(rest, out int count) && count > 0)
                        {
                            ShowTop(count);
                        }
                        else if (verb == "stats")
                        {
                            ShowStats(bestiary);
                        }
                        else if (verb == "page" && int.TryParse(rest, out int page))
                        {
                            ShowPage(page);
                        }
                        else
                        {
                            Console.WriteLine("Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.");
                        }
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Command?\nRat swarm (Beast, level 1, 25 health)\nBog wisp (Spirit, level 2, 30 health)\nWolf (Beast, level 2, 40 health)\nBandit (Humanoid, level 4, 60 health)\nBone archer (Undead, level 4, 45 health)\nGhoul (Undead, level 5, 75 health)\nCave bear (Beast, level 6, 110 health)\nMarsh hag (Humanoid, level 6, 85 health)\nAsh wraith (Spirit, level 7, 90 health)\nGrave knight (Undead, level 9, 180 health)\nCommand?\nPage 2 of 3:\nBone archer (Undead, level 4, 45 health)\nGhoul (Undead, level 5, 75 health)\nCave bear (Beast, level 6, 110 health)\nMarsh hag (Humanoid, level 6, 85 health)\nCommand?\nPages run from 1 to 3.\nCommand?\nBone archer (Undead, level 4, 45 health)\nGhoul (Undead, level 5, 75 health)\nGrave knight (Undead, level 9, 180 health)\nCommand?\nThe bestiary has no family called dragon.\nCommand?\nBandit (Humanoid, level 4, 60 health)\nBone archer (Undead, level 4, 45 health)\nGhoul (Undead, level 5, 75 health)\nCommand?\nNo monsters match.\nCommand?\nCave bear (Beast, level 6, 110 health)\nCommand?\nWolf (Beast, level 2, 40 health)\nCommand?\nNo monster called hydra.\nCommand?\n1. Grave knight: 180 health\n2. Cave bear: 110 health\n3. Ash wraith: 90 health\nCommand?\nTry list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.\nCommand?\n10 monsters, average level 4.6.\nLevel 6 or more: 4.\nTotal health: 740.\nToughest: Grave knight (180 health). Weakest: Rat swarm (25 health).\nCommand?\nTry list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.\nCommand?\nYou close the bestiary.",
                Input = ["list", "page 2", "page 4", "family undead", "family dragon", "levels 3 5", "levels 10 12", "find cave bear", "find WOLF", "find hydra", "TOP 3", "top lots", "stats", "dance", "done"],
                MustContain = ["while (true)", "Console.ReadLine()", "Run(command)"],
                MustNotContain = ["string[] script", "from 1 to 3"],
                Hint = "The loop is the same shape as every command loop so far: print the prompt, read with ?? \"done\", break on done. Run already knows every command.",
                Solution = """
                    // The bestiary search

                    const int PageSize = 4;

                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Ash wraith", "Spirit", 7, 90),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Marsh hag", "Humanoid", 6, 85),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    List<Monster> byLevel = bestiary
                        .OrderBy(m => m.Level)
                        .ThenBy(m => m.Name, StringComparer.Ordinal)
                        .ToList();

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "done";
                        if (command == "done")
                        {
                            break;
                        }

                        Run(command);
                    }

                    Console.WriteLine("You close the bestiary.");

                    string Describe(Monster monster) => $"{monster.Name} ({monster.Family}, level {monster.Level}, {monster.Health} health)";

                    void Show(IEnumerable<Monster> monsters)
                    {
                        List<Monster> found = monsters.ToList();
                        if (found.Count == 0)
                        {
                            Console.WriteLine("No monsters match.");
                            return;
                        }

                        foreach (Monster monster in found)
                        {
                            Console.WriteLine(Describe(monster));
                        }
                    }

                    void ShowFamily(string family)
                    {
                        Func<Monster, bool> inFamily = m => m.Family.Equals(family, StringComparison.OrdinalIgnoreCase);
                        if (!bestiary.Any(inFamily))
                        {
                            Console.WriteLine($"The bestiary has no family called {family}.");
                            return;
                        }

                        Show(byLevel.Where(inFamily));
                    }

                    void ShowLevels(int lowest, int highest)
                    {
                        IEnumerable<Monster> inRange =
                            from monster in byLevel
                            where monster.Level >= lowest && monster.Level <= highest
                            select monster;
                        Show(inRange);
                    }

                    void FindMonster(string name)
                    {
                        Monster? monster = bestiary.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                        Console.WriteLine(monster is null ? $"No monster called {name}." : Describe(monster));
                    }

                    void ShowTop(int count)
                    {
                        IEnumerable<string> lines = bestiary
                            .OrderByDescending(m => m.Health)
                            .Take(count)
                            .Select((m, place) => $"{place + 1}. {m.Name}: {m.Health} health");
                        foreach (string line in lines)
                        {
                            Console.WriteLine(line);
                        }
                    }

                    void ShowStats(List<Monster> monsters)
                    {
                        Monster? toughest = monsters.MaxBy(m => m.Health);
                        Monster? weakest = monsters.MinBy(m => m.Health);
                        if (toughest is null || weakest is null)
                        {
                            Console.WriteLine("No monsters to count.");
                            return;
                        }

                        Console.WriteLine($"{monsters.Count} monsters, average level {monsters.Average(m => m.Level):F1}.");
                        Console.WriteLine($"Level 6 or more: {monsters.Count(m => m.Level >= 6)}.");
                        Console.WriteLine($"Total health: {monsters.Sum(m => m.Health)}.");
                        Console.WriteLine($"Toughest: {toughest.Name} ({toughest.Health} health). Weakest: {weakest.Name} ({weakest.Health} health).");
                    }

                    void ShowPage(int page)
                    {
                        int pages = (byLevel.Count + PageSize - 1) / PageSize;
                        if (page < 1 || page > pages)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages}:");
                        Show(byLevel.Skip((page - 1) * PageSize).Take(PageSize));
                    }

                    void Run(string command)
                    {
                        int space = command.IndexOf(' ');
                        string verb = (space < 0 ? command : command.Substring(0, space)).ToLower();
                        string rest = space < 0 ? "" : command.Substring(space + 1);

                        if (verb == "list")
                        {
                            Show(byLevel);
                        }
                        else if (verb == "family" && rest != "")
                        {
                            ShowFamily(rest);
                        }
                        else if (verb == "levels" && rest.Split(' ') is [string low, string high] && int.TryParse(low, out int lowest) && int.TryParse(high, out int highest))
                        {
                            ShowLevels(lowest, highest);
                        }
                        else if (verb == "find" && rest != "")
                        {
                            FindMonster(rest);
                        }
                        else if (verb == "top" && int.TryParse(rest, out int count) && count > 0)
                        {
                            ShowTop(count);
                        }
                        else if (verb == "stats")
                        {
                            ShowStats(bestiary);
                        }
                        else if (verb == "page" && int.TryParse(rest, out int page))
                        {
                            ShowPage(page);
                        }
                        else
                        {
                            Console.WriteLine("Try list, family NAME, levels LOW HIGH, find NAME, top N, stats, page N or done.");
                        }
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.8.12.d1",
                Prompt = """
                    This program should show six names, four to a page, but page 1 shows the second page's names, and page 2 shows none. Fix it so it prints:

                    ```text
                    Page 1: Rat swarm, Bog wisp, Wolf, Bandit
                    Page 2: Bone archer, Ghoul
                    ```
                    """,
                BrokenCode = """
                    List<string> names = ["Rat swarm", "Bog wisp", "Wolf", "Bandit", "Bone archer", "Ghoul"];
                    const int PageSize = 4;

                    ShowPage(1);
                    ShowPage(2);

                    void ShowPage(int page) => Console.WriteLine($"Page {page}: {string.Join(", ", names.Skip(page * PageSize).Take(PageSize))}");
                    """,
                ExpectedOutput = "Page 1: Rat swarm, Bog wisp, Wolf, Bandit\nPage 2: Bone archer, Ghoul",
                Hint = "Pages are numbered from 1, but page 1 should skip nothing at all. How many pages come before page P?",
                Solution = """
                    List<string> names = ["Rat swarm", "Bog wisp", "Wolf", "Bandit", "Bone archer", "Ghoul"];
                    const int PageSize = 4;

                    ShowPage(1);
                    ShowPage(2);

                    void ShowPage(int page) => Console.WriteLine($"Page {page}: {string.Join(", ", names.Skip((page - 1) * PageSize).Take(PageSize))}");
                    """,
            },
            new DebugDrill
            {
                Id = "3.8.12.d2",
                Prompt = """
                    This program prints its first line, then stops with an InvalidOperationException: Sequence contains no elements. Make ShowStats print `No monsters to count.` for an empty list, so it prints:

                    ```text
                    2 monsters, average level 3.5.
                    No monsters to count.
                    ```
                    """,
                BrokenCode = """
                    ShowStats([new Monster("Wolf", 2), new Monster("Ghoul", 5)]);
                    ShowStats([]);

                    void ShowStats(List<Monster> monsters)
                    {
                        Console.WriteLine($"{monsters.Count} monsters, average level {monsters.Average(m => m.Level):F1}.");
                    }

                    record Monster(string Name, int Level);
                    """,
                ExpectedOutput = "2 monsters, average level 3.5.\nNo monsters to count.",
                Hint = "Average needs at least one number. Check how many monsters there are before you ask for it, and leave the method early if there are none.",
                Solution = """
                    ShowStats([new Monster("Wolf", 2), new Monster("Ghoul", 5)]);
                    ShowStats([]);

                    void ShowStats(List<Monster> monsters)
                    {
                        if (monsters.Count == 0)
                        {
                            Console.WriteLine("No monsters to count.");
                            return;
                        }

                        Console.WriteLine($"{monsters.Count} monsters, average level {monsters.Average(m => m.Level):F1}.");
                    }

                    record Monster(string Name, int Level);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is byLevel made once, at the start, with ToList?",
                null,
                ["Several commands walk it, so the sort is done once and kept, instead of again on every walk", "OrderBy can't be walked without ToList", "So that the bestiary itself ends up sorted", "ThenBy only works on a List"],
                0,
                "A query is worked out each time it's walked. ToList runs the sort there and then and keeps the result, so list, family, levels and page all reuse it."),
            new QuizQuestion(
                "Why does ShowStats check MaxBy's result for null before it calls Average?",
                null,
                ["On an empty list of records MaxBy gives back null, while Average would stop the program with an InvalidOperationException", "Average gives back null for an empty list", "MaxBy changes the list", "Because Average needs the toughest monster"],
                0,
                "Average, Min and Max need at least one number. MaxBy of an empty list of records gives back null instead, so checking it first guards the rest."),
            new QuizQuestion(
                "Why does this query have no orderby?",
                "IEnumerable<Monster> inRange =\n    from monster in byLevel\n    where monster.Level >= lowest && monster.Level <= highest\n    select monster;",
                ["It reads from byLevel, which is already sorted, and where keeps the items in the order they come", "Query syntax can't sort", "Show sorts the monsters itself", "The bestiary was written in order"],
                0,
                "A filter never changes the order of what passes it. byLevel is sorted, so whatever the where keeps comes out sorted too."),
            new QuizQuestion(
                "Why are the names sorted with ThenBy in method syntax, and not with orderby?",
                null,
                ["orderby has no place for a comparer, and the names are sorted with StringComparer.Ordinal, so the order is the same on every phone", "Query syntax can only sort numbers", "Query syntax has no way to sort by a second key", "Method syntax always runs faster"],
                0,
                "In query syntax a comma does what ThenBy does, but there's nowhere to hand over StringComparer.Ordinal. Method syntax takes it as a second argument."),
            new QuizQuestion(
                "In Run, what does this condition check?",
                "rest.Split(' ') is [string low, string high]",
                ["That the rest is exactly two words, and names them low and high", "That both words are numbers", "That low is less than high", "That the rest has at least two words"],
                0,
                "A list pattern matches the array element by element. Two patterns and no .. means exactly two elements. The TryParse calls after it check for numbers."),
        ],
        RecapCards =
        [
            new RecapCard("3.8.12.c1", "How did the program keep the monsters in order of level, then name?", "byLevel = bestiary.OrderBy(m => m.Level).ThenBy(m => m.Name, StringComparer.Ordinal).ToList(): sorted once, and kept in a list."),
            new RecapCard("3.8.12.c2", "How did find NAME deal with a name that isn't in the bestiary?", "FirstOrDefault gave back null into a Monster?, and an is null check printed No monster called NAME. instead."),
            new RecapCard("3.8.12.c3", "How did page N pick its monsters?", "byLevel.Skip((page - 1) * PageSize).Take(PageSize), with the number of pages worked out as (Count + PageSize - 1) / PageSize."),
            new RecapCard("3.8.12.c4", "How did stats avoid stopping the program on an empty list?", "MaxBy and MinBy give back null for an empty list of records, so ShowStats checked them for null before calling Average, Sum and Count."),
        ],
    };
}
