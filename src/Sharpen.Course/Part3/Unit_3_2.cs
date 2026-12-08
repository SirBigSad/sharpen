namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.2, Dictionaries and sets: Dictionary&lt;TKey, TValue&gt;, finding a value by its key; adding, changing and
/// removing entries; safe lookups with TryGetValue; looping over a dictionary in a reliable order; counting with a
/// dictionary; HashSet&lt;T&gt; and set operations; SortedDictionary and SortedSet; keys and equality comparers of your
/// own; and how hash tables perform, ending with the trader's ledger. It's for someone who has finished Parts 1 and 2
/// and unit 3.1, and uses no delegates, lambdas or LINQ, which come later in Part 3: it counts, groups and searches with
/// loops, and sorts keys before printing, because dictionaries and sets promise no order.
/// </summary>
internal static class Unit_3_2
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        DictionariesFindingByKey(),
        AddingChangingAndRemoving(),
        TryGetValueAndSafeLookups(),
        LoopingOverADictionary(),
        CountingWithADictionary(),
        HashSetNoRepeats(),
        SetOperations(),
        SortedDictionaryAndSortedSet(),
        YourOwnKeysAndComparers(),
        HowHashingPerforms(),
        ProjectTheTradersLedger(),
    ];


    private static LessonContent DictionariesFindingByKey() => new()
    {
        LessonId = "3.2.1",
        Concept = """
            A list finds an item by its position. Often, though, you don't know a position: you know a name. The trader is asked for a lantern, not for item 2. A **dictionary** is a collection that finds a value quickly by its **key**, the way you find a word's meaning by the word. Here the key is the item's name, and the value is its price. Each entry is a **key-value pair**: a key and the value stored with it, kept together.

            **Why you'd want it.** With what you know so far, a price list is two parallel arrays (lesson 1.16.7), one of names and one of prices, and every lookup is a linear search (lesson 3.1.5): check the names one by one until you find "lantern", then read the price at the same index. Nothing keeps the two arrays in step, and every lookup searches. A dictionary keeps each name with its price, and goes straight to it.

            Think of a word dictionary. You don't read it from the first page until you reach the word you want: you go straight to the word, and its meaning is printed right beside it. Each word is listed once.

            **A dictionary in action:**

            ```
            Dictionary<string, int> prices = new()
            {
                ["rope"] = 2,
                ["torch"] = 1,
                ["lantern"] = 8,
            };

            Console.WriteLine(prices["lantern"]);
            Console.WriteLine($"{prices.Count} things for sale");
            ```

            ```text
            8
            3 things for sale
            ```

            **Piece by piece:**

            - `Dictionary<string, int>` is the type: a dictionary whose keys are strings and whose values are ints. Dictionary<TKey, TValue> is a generic class from .NET with two type parameters, like the ones in lesson 2.13.6. The key's type comes first, the value's second.
            - `new()` makes the dictionary, taking its type from the left (lesson 2.1.3).
            - The braces fill it, like an object initializer (lesson 2.4.5). Each line, such as `["rope"] = 2,`, puts in one key-value pair: the key in square brackets, then its value. A comma after the last line is allowed.
            - `prices["lantern"]` looks up the value stored with the key "lantern", and gives back 8. It looks like an index, but what goes in the brackets is a key, here a string, not a position.
            - `prices.Count` is how many key-value pairs the dictionary holds, as a list's Count is how many items it holds.

            **Keys are unique.** Each key appears only once in a dictionary, because the key decides which value you get back. Values can repeat: a rope and a map could both cost 2.

            **Any types.** Keys and values can be any types. A `Dictionary<int, string>` could find a quest's title from its number: `quests[12]` gives the quest whose key is 12, even if there are only three quests, because 12 is a key, not a position. A `Dictionary<string, Foe>` could find a whole record from a foe's name. And `[]` makes an empty dictionary, which lesson 3.2.2 fills as the game goes.

            **The rules:**

            1. Write two types: `Dictionary<TKey, TValue>`, the key's type first.
            2. Fill it with `new()` and braces, one `[key] = value,` for each pair.
            3. `dictionary[key]` gives back the value stored with that key.
            4. Count says how many pairs it holds.
            5. Each key appears once. There's no first or last pair, and no positions.

            **Common mistakes:**

            - Looking up a key that isn't there. `prices["lamp"]` stops the program with a KeyNotFoundException, whose message is The given key 'lamp' was not present in the dictionary. Lesson 3.2.3 shows how to check first.
            - Capitals that don't match. Keys must match exactly, so `prices["Lantern"]` doesn't find `"lantern"`. Lesson 3.2.9 shows how to ignore capitals.
            - Reading by position. `prices[0]` is **CS1503**, Argument 1: cannot convert from 'int' to 'string', because this dictionary's keys are strings.
            - Writing one type: `Dictionary<string> prices` is **CS0305**, which says the generic type Dictionary<TKey, TValue> needs 2 type arguments.
            - Printing the dictionary. `Console.WriteLine(prices);` prints its type's name, not its pairs:

            ```text
            System.Collections.Generic.Dictionary`2[System.String,System.Int32]
            ```
            """,
        UnderTheHood = """
            **Straight to it.** How can a dictionary skip the search? With hash codes (lesson 2.15.2). When a pair goes in, the dictionary works out its key's hash code and files the pair in one of many small groups, picked by that number. To look a key up, it works out the same hash code, goes to that one group, and uses Equals on the few keys it finds there. So a lookup takes about as long with 10 pairs as with 10,000. Lesson 3.2.10 shows exactly how.

            **Why keys are unique.** A lookup gives back one value. If two pairs had the same key, the dictionary couldn't say which one you meant, so it keeps only one pair for each key.

            **Equal keys.** Keys are compared with Equals. Strings are equal when their text is the same, character for character, so capitals count, as in an ordinal comparison (lesson 1.9.7).

            **The braces are the indexer.** Each `["rope"] = 2` in the braces is the dictionary's indexer (lesson 2.14.4) setting a value, written inside the initializer. So if the same key appears twice in the braces, the second value replaces the first. Lesson 3.2.2 uses the same indexer outside the braces.

            **Where it comes from.** Dictionary<TKey, TValue> is a class in System.Collections.Generic, like List<T>, so it's a reference type and needs no using directive. Unity games use dictionaries all the time, to find things by name or by ID.
            """,
        Examples =
        [
            new WorkedExample(
                "The trader's price list",
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                    ["torch"] = 1,
                    ["lantern"] = 8,
                };

                Console.WriteLine($"Rope: {prices["rope"]} gold");
                Console.WriteLine($"Lantern: {prices["lantern"]} gold");

                int cost = prices["rope"] + prices["lantern"];
                Console.WriteLine($"Both together: {cost} gold");
                """,
                """
                This prints:

                ```text
                Rope: 2 gold
                Lantern: 8 gold
                Both together: 10 gold
                ```

                The braces put three key-value pairs in the dictionary. Each lookup names a key and gets its price back, with no searching. A lookup gives an int here, so you can use it anywhere an int goes, such as in a sum.

                **Try this:** add `["map"] = 5,` inside the braces, and a line that prints the map's price.
                """),
            new WorkedExample(
                "Quest numbers and titles",
                """
                Dictionary<int, string> quests = new()
                {
                    [3] = "Wolves at the mill",
                    [7] = "The lost ring",
                    [12] = "Herbs for the healer",
                };

                Console.WriteLine($"Quest 12: {quests[12]}");
                Console.WriteLine($"Quest 3: {quests[3]}");
                Console.WriteLine($"{quests.Count} quests on the board");
                """,
                """
                This prints:

                ```text
                Quest 12: Herbs for the healer
                Quest 3: Wolves at the mill
                3 quests on the board
                ```

                The keys are ints this time, and the values are strings. `quests[12]` works although there are only three quests, because 12 isn't a position: it's the key the title was stored with.

                **Try this:** print `quests[0]`. The program stops with a KeyNotFoundException, The given key '0' was not present in the dictionary. There's no quest 0, and no "first pair" either.
                """),
            new WorkedExample(
                "A bestiary of records",
                """
                Dictionary<string, Foe> bestiary = new()
                {
                    ["wolf"] = new Foe("Grey wolf", 40, 6),
                    ["bandit"] = new Foe("Road bandit", 55, 8),
                    ["boar"] = new Foe("Tusked boar", 70, 9),
                };

                Foe foe = bestiary["bandit"];
                Console.WriteLine($"{foe.Name}: {foe.Health} health, hits for {foe.Damage}");
                Console.WriteLine($"A boar has {bestiary["boar"].Health} health.");

                record Foe(string Name, int Health, int Damage);
                """,
                """
                This prints:

                ```text
                Road bandit: 55 health, hits for 8
                A boar has 70 health.
                ```

                A value can be anything, including a record of your own. `bestiary["bandit"]` gives back the whole Foe stored with that key, so you can keep it in a variable, or reach straight into it with a dot, as the last line does.

                **Try this:** add a cave bear with 120 health and 14 damage under the key `bear`, and print its line.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                    ["torch"] = 1,
                };

                Console.WriteLine(prices["torch"] + prices["rope"]);
                """,
                "What does this print?",
                ["3", "12", "21", "torch rope"],
                0,
                "Each lookup gives back an int, the value stored with that key: 1 for the torch and 2 for the rope. + adds the two ints."),
            new PredictQuestion(
                """
                Dictionary<int, string> heroes = new()
                {
                    [1] = "Ayla",
                    [5] = "Bram",
                };

                Console.WriteLine(heroes[5]);
                """,
                "What does this print?",
                ["Bram", "Ayla", "5", "Nothing: it stops, because two pairs have no position 5"],
                0,
                "5 is a key, not a position. The dictionary goes straight to the pair whose key is 5, and that's Bram."),
            new PredictQuestion(
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                };

                Console.WriteLine(prices["Rope"]);
                """,
                "What happens when you run this?",
                ["It stops with a KeyNotFoundException: the key is \"rope\", not \"Rope\"", "It prints 2", "It prints 0", "Error CS1503 before it runs"],
                0,
                "Keys must match exactly, and capitals count. There's no key \"Rope\", so the lookup stops the program."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first dictionary",
                Prompt = """
                    Write a program that makes a `Dictionary<string, int>` called `prices`, with the keys `rope` at 2 gold, `torch` at 1 and `lantern` at 8. Then look up the lantern and the torch, and print:

                    ```text
                    A lantern costs 8 gold.
                    A torch costs 1 gold.
                    ```
                    """,
                ExpectedOutput = "A lantern costs 8 gold.\nA torch costs 1 gold.",
                MustContain = ["Dictionary<string, int>", "prices[\"lantern\"]", "prices[\"torch\"]"],
                MustNotContain = ["costs 8", "costs 1"],
                Hint = "Start with Dictionary<string, int> prices = new() and braces holding [\"rope\"] = 2, and the rest. Then prices[\"lantern\"] inside $\"...\" gives the lantern's price.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                    };

                    Console.WriteLine($"A lantern costs {prices["lantern"]} gold.");
                    Console.WriteLine($"A torch costs {prices["torch"]} gold.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.1.e2",
                Tier = ExerciseTier.Core,
                Title = "From parallel arrays to a dictionary",
                Prompt = """
                    This program keeps the price list in two parallel arrays, and searches the names for the lantern. Replace the two arrays and the loop with one `Dictionary<string, int>` called `prices`, and look the lantern up by its key. It should still print:

                    ```text
                    A lantern costs 8 gold.
                    ```
                    """,
                StarterCode = """
                    string[] names = ["rope", "torch", "lantern"];
                    int[] prices = [2, 1, 8];

                    for (int i = 0; i < names.Length; i++)
                    {
                        if (names[i] == "lantern")
                        {
                            Console.WriteLine($"A lantern costs {prices[i]} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "A lantern costs 8 gold.",
                MustContain = ["Dictionary<string, int>", "prices[\"lantern\"]"],
                MustNotContain = ["for ("],
                Hint = "One dictionary replaces both arrays, with each name as a key and each price as its value. Then prices[\"lantern\"] replaces the whole loop.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                    };

                    Console.WriteLine($"A lantern costs {prices["lantern"]} gold.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Quest numbers",
                Prompt = """
                    Write a program with a `Dictionary<int, string>` called `quests`: quest 4 is `Clear the wolf den`, quest 9 is `Find the lost ring` and quest 15 is `Guard the caravan`. Look up quests 9 and 15, then print how many quests there are with Count:

                    ```text
                    Quest 9: Find the lost ring
                    Quest 15: Guard the caravan
                    3 quests
                    ```
                    """,
                ExpectedOutput = "Quest 9: Find the lost ring\nQuest 15: Guard the caravan\n3 quests",
                MustContain = ["Dictionary<int, string>", "quests[9]", "quests[15]", ".Count"],
                MustNotContain = ["3 quests"],
                Hint = "The keys are ints this time: [4] = \"Clear the wolf den\", and so on. quests[9] finds the title stored with the key 9.",
                Solution = """
                    Dictionary<int, string> quests = new()
                    {
                        [4] = "Clear the wolf den",
                        [9] = "Find the lost ring",
                        [15] = "Guard the caravan",
                    };

                    Console.WriteLine($"Quest 9: {quests[9]}");
                    Console.WriteLine($"Quest 15: {quests[15]}");
                    Console.WriteLine($"{quests.Count} quests");
                    """,
            },
            new Exercise
            {
                Id = "3.2.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Ask the trader",
                Prompt = """
                    Write a program with the price list from before: rope at 2 gold, torch at 1 and lantern at 8. It asks `What would you like?`, reads what the player types, and looks that up to print its price. The player always asks for something on sale here; lesson 3.2.3 deals with things she doesn't sell.

                    If the player types `torch`, it prints:

                    ```text
                    What would you like?
                    A torch costs 1 gold.
                    ```
                    """,
                ExpectedOutput = "What would you like?\nA torch costs 1 gold.",
                Input = ["torch"],
                MustContain = ["Dictionary<string, int>", "Console.ReadLine()", "prices["],
                MustNotContain = ["costs 1"],
                Hint = "Read the answer with string item = Console.ReadLine() ?? \"\";. A key can be a variable, so prices[item] is the price of whatever was typed.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                    };

                    Console.WriteLine("What would you like?");
                    string item = Console.ReadLine() ?? "";
                    Console.WriteLine($"A {item} costs {prices[item]} gold.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The basket",
                Prompt = """
                    Write a program with a price list, rope at 2 gold, torch at 1, lantern at 8 and map at 5, and a basket: the array `["rope", "torch", "torch", "lantern"]`. Use foreach to go through the basket, printing each item with its price and adding the price to a total. Then print the total:

                    ```text
                    rope: 2
                    torch: 1
                    torch: 1
                    lantern: 8
                    Total: 12 gold
                    ```
                    """,
                ExpectedOutput = "rope: 2\ntorch: 1\ntorch: 1\nlantern: 8\nTotal: 12 gold",
                MustContain = ["Dictionary<string, int>", "foreach", "prices["],
                MustNotContain = ["12"],
                Hint = "Keep a running total that starts at 0. Inside the foreach, prices[item] is the price of the item you're on.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                        ["map"] = 5,
                    };

                    string[] basket = ["rope", "torch", "torch", "lantern"];
                    int total = 0;

                    foreach (string item in basket)
                    {
                        Console.WriteLine($"{item}: {prices[item]}");
                        total += prices[item];
                    }

                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "3.2.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the bestiary",
                Prompt = """
                    Without looking back, write a program with a record `Foe(string Name, int Health, int Damage)` and a `Dictionary<string, Foe>` called `bestiary` holding three foes: the key `wolf` for a Grey wolf with 40 health and 6 damage, `bandit` for a Road bandit (55, 8) and `boar` for a Tusked boar (70, 9). Look up the wolf and the boar, and print:

                    ```text
                    Grey wolf: 40 health, 6 damage
                    Tusked boar: 70 health, 9 damage
                    ```
                    """,
                ExpectedOutput = "Grey wolf: 40 health, 6 damage\nTusked boar: 70 health, 9 damage",
                MustContain = ["Dictionary<string, Foe>", "record Foe(", "bestiary["],
                MustNotContain = ["40 health", "70 health"],
                Hint = "Each value is a whole record: [\"wolf\"] = new Foe(\"Grey wolf\", 40, 6). bestiary[\"wolf\"] gives you that Foe, with its Name, Health and Damage. A small method that prints one foe saves writing the line twice.",
                Solution = """
                    Dictionary<string, Foe> bestiary = new()
                    {
                        ["wolf"] = new Foe("Grey wolf", 40, 6),
                        ["bandit"] = new Foe("Road bandit", 55, 8),
                        ["boar"] = new Foe("Tusked boar", 70, 9),
                    };

                    Describe(bestiary["wolf"]);
                    Describe(bestiary["boar"]);

                    void Describe(Foe foe) => Console.WriteLine($"{foe.Name}: {foe.Health} health, {foe.Damage} damage");

                    record Foe(string Name, int Health, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "3.2.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Health from stats",
                Prompt = """
                    In Emberfall, a hero's health is 50 + level × 14 + Vigour × 10, and this hero's attack is twice their Might. Finish this program: look up Vigour and Might in the `stats` dictionary, work out the health and attack of this level 3 hero, and print:

                    ```text
                    Health: 232
                    Attack: 24
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> stats = new()
                    {
                        ["Might"] = 12,
                        ["Finesse"] = 9,
                        ["Vigour"] = 14,
                    };
                    int level = 3;

                    // Work out health and attack here.
                    """,
                ExpectedOutput = "Health: 232\nAttack: 24",
                MustContain = ["stats[\"Vigour\"]", "stats[\"Might\"]"],
                MustNotContain = ["232", "24"],
                Hint = "stats[\"Vigour\"] is 14 and stats[\"Might\"] is 12. Put the lookups straight into the sums: 50 + level * 14 + stats[\"Vigour\"] * 10.",
                Solution = """
                    Dictionary<string, int> stats = new()
                    {
                        ["Might"] = 12,
                        ["Finesse"] = 9,
                        ["Vigour"] = 14,
                    };
                    int level = 3;

                    int health = 50 + level * 14 + stats["Vigour"] * 10;
                    int attack = stats["Might"] * 2;
                    Console.WriteLine($"Health: {health}");
                    Console.WriteLine($"Attack: {attack}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The road to Ember Keep",
                Prompt = """
                    Each town on the road knows the next one. Write a program with a `Dictionary<string, string>` called `next`: Ashford leads to Millbrook, Millbrook to Greywater, and Greywater to Ember Keep. Start in Ashford and follow the road with a while loop until you reach Ember Keep, printing each day's journey, and then how many days it took:

                    ```text
                    Day 1: Ashford to Millbrook
                    Day 2: Millbrook to Greywater
                    Day 3: Greywater to Ember Keep
                    You reach Ember Keep in 3 days.
                    ```
                    """,
                ExpectedOutput = "Day 1: Ashford to Millbrook\nDay 2: Millbrook to Greywater\nDay 3: Greywater to Ember Keep\nYou reach Ember Keep in 3 days.",
                MustContain = ["Dictionary<string, string>", "while", "next["],
                MustNotContain = ["Day 1", "Day 2", "in 3 days"],
                Hint = "Keep the current place in a variable that starts as Ashford, and a day counter. Each time round, look up next[place], print the day, then move there. Stop when the place is Ember Keep.",
                Solution = """
                    Dictionary<string, string> next = new()
                    {
                        ["Ashford"] = "Millbrook",
                        ["Millbrook"] = "Greywater",
                        ["Greywater"] = "Ember Keep",
                    };

                    string place = "Ashford";
                    int day = 0;

                    while (place != "Ember Keep")
                    {
                        day++;
                        string arrival = next[place];
                        Console.WriteLine($"Day {day}: {place} to {arrival}");
                        place = arrival;
                    }

                    Console.WriteLine($"You reach {place} in {day} days.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.1.d1",
                Prompt = """
                    This program prints the rope's price, then stops with a KeyNotFoundException: The given key 'Lantern' was not present in the dictionary. Fix it so it prints:

                    ```text
                    Rope: 2 gold
                    Lantern: 8 gold
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                    };

                    Console.WriteLine($"Rope: {prices["rope"]} gold");
                    Console.WriteLine($"Lantern: {prices["Lantern"]} gold");
                    """,
                ExpectedOutput = "Rope: 2 gold\nLantern: 8 gold",
                Hint = "Keys must match exactly, capitals included. How is the lantern's key written in the braces?",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                    };

                    Console.WriteLine($"Rope: {prices["rope"]} gold");
                    Console.WriteLine($"Lantern: {prices["lantern"]} gold");
                    """,
            },
            new DebugDrill
            {
                Id = "3.2.1.d2",
                Prompt = """
                    The writer wanted the first quest in the log, Z01-Q001, so they asked for position 0. This program won't run: the compiler reports **CS1503**, Argument 1: cannot convert from 'int' to 'string'. Fix it so it prints:

                    ```text
                    Clear the wolf den
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, string> quests = new()
                    {
                        ["Z01-Q001"] = "Clear the wolf den",
                        ["Z01-Q002"] = "Find the lost ring",
                    };

                    Console.WriteLine(quests[0]);
                    """,
                ExpectedOutput = "Clear the wolf den",
                Hint = "A dictionary has keys, not positions, and this one's keys are strings. What's the key of the quest you want?",
                Solution = """
                    Dictionary<string, string> quests = new()
                    {
                        ["Z01-Q001"] = "Clear the wolf den",
                        ["Z01-Q002"] = "Find the lost ring",
                    };

                    Console.WriteLine(quests["Z01-Q001"]);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How does a dictionary find a value?",
                null,
                ["By its key, such as an item's name", "By its position, counting from 0", "By checking every value until one matches", "By the order the pairs were put in"],
                0,
                "You hand the dictionary a key, and it goes straight to the value stored with it. There are no positions to count."),
            new QuizQuestion(
                "In Dictionary<string, int>, what do the two types say?",
                null,
                ["The keys are strings and the values are ints", "The keys are ints and the values are strings", "It holds strings and ints, mixed in any order", "It holds one string and one int"],
                0,
                "The key's type always comes first and the value's second, as in Dictionary<TKey, TValue>."),
            new QuizQuestion(
                "What does quests[12] give back here?",
                "Dictionary<int, string> quests = new() { [12] = \"The lost ring\" };",
                ["\"The lost ring\", the value stored with the key 12", "The 13th quest", "The 12th quest", "Nothing: there's only one pair, so 12 is out of range"],
                0,
                "12 is a key, not a position. The dictionary has a pair whose key is 12, so it gives back that pair's value."),
            new QuizQuestion(
                "What happens when you look up a key that isn't in the dictionary, such as prices[\"lamp\"]?",
                null,
                ["The program stops with a KeyNotFoundException", "You get 0", "You get null", "The key is added, with an empty value"],
                0,
                "Reading a missing key with the brackets stops the program. Lesson 3.2.3 shows how to check first."),
            new QuizQuestion(
                "Why can't a dictionary hold the key \"rope\" twice?",
                null,
                ["A lookup gives back one value, so each key can appear only once", "Strings can only be used once in a program", "Because rope is a reserved word", "It can: the second is kept after the first"],
                0,
                "The key decides which value you get back. With two \"rope\" keys, the dictionary couldn't say which you meant, so each key appears once. Values can repeat."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.1.c1", "What is a dictionary?", "A collection that finds a value quickly by its key. Dictionary<TKey, TValue> has keys of type TKey and values of type TValue."),
            new RecapCard("3.2.1.c2", "How do you make a dictionary that starts with pairs in it?", "Dictionary<string, int> prices = new() { [\"rope\"] = 2, [\"torch\"] = 1 }; with one [key] = value for each pair."),
            new RecapCard("3.2.1.c3", "What does prices[\"rope\"] do?", "It gives back the value stored with the key \"rope\". If there's no such key, the program stops with a KeyNotFoundException."),
            new RecapCard("3.2.1.c4", "What is a key-value pair?", "One entry in a dictionary: a key and the value stored with it. Each key appears only once."),
        ],
    };

    private static LessonContent AddingChangingAndRemoving() => new()
    {
        LessonId = "3.2.2",
        Concept = """
            A dictionary doesn't have to stay as it was made. As the game goes on, you can add a key-value pair, change the value stored with a key, or take a pair out. The square brackets that read a value can also set one, and the methods Add, TryAdd and Remove do the rest.

            **Why you'd want it.** The trader's stock changes all day: new goods arrive, counts go up and down, and things sell out. The quest log gains a quest when you accept it, and loses it when you hand it in. A dictionary that can change keeps up with all of it.

            Think of the board of hooks behind the inn's counter, each with a name tag. A new guest gets a new tag on a free hook. What hangs on a hook can be swapped for something else. When a guest leaves, their tag comes down. And there are never two tags with the same name.

            **Adding, changing and removing:**

            ```
            Dictionary<string, int> stock = [];
            stock["rope"] = 3;
            stock["torch"] = 5;
            Console.WriteLine($"{stock.Count} kinds, {stock["rope"]} rope");

            stock["rope"] = 1;
            Console.WriteLine($"{stock.Count} kinds, {stock["rope"]} rope");

            stock.Remove("torch");
            Console.WriteLine($"{stock.Count} kind left");
            ```

            ```text
            2 kinds, 3 rope
            2 kinds, 1 rope
            1 kind left
            ```

            **Piece by piece:**

            - `[]` makes an empty dictionary, just as it makes an empty list (lesson 3.1.1).
            - `stock["rope"] = 3` sets the value for the key "rope". There's no such key yet, so the pair is added, and Count goes up. The braces in lesson 3.2.1 did exactly this.
            - `stock["rope"] = 1` sets it again. This time the key is there, so its value is replaced, and Count stays at 2. One line, two jobs: it adds the pair if the key is new, and replaces the value if it isn't.
            - `stock.Remove("torch")` takes the torch's pair out, and Count goes down.

            **Add, for when a repeat would be a bug.** `quests.Add("Z01-Q003", "Herbs for the healer");` adds a pair too, but only a new one. If the key is already there, it stops the program with an ArgumentException: An item with the same key has already been added. Key: Z01-Q003. Use Add when the same key twice would be a mistake, such as two quests with one ID: the crash tells you about it straight away.

            **TryAdd, for when the first one wins.** TryAdd adds the pair and gives back true; if the key is already there, it changes nothing and gives back false:

            ```
            if (entrants.TryAdd("Ayla", 7))
            {
                Console.WriteLine("Ayla signs up.");
            }
            else
            {
                Console.WriteLine("Ayla has already signed up.");
            }
            ```

            **Remove tells you whether it worked.** It gives back true if the key was there and its pair is gone, or false if there was no such key. `Remove(key, out value)` also hands back the value it took out. `Clear()` takes every pair out at once.

            **Changing a value in place.** `stock["rope"] += 2;` and `stock["torch"]--;` read the value, change it and store it back, as += and -- do on a variable. They only work for keys that are there: they read first, so on a missing key they stop the program with a KeyNotFoundException.

            **The rules:**

            1. `dictionary[key] = value` adds the pair if the key is new, or replaces the value if it's there.
            2. `Add(key, value)` adds a new pair, and stops the program if the key is already there.
            3. `TryAdd(key, value)` adds a new pair and gives back true, or changes nothing and gives back false.
            4. `Remove(key)` takes a pair out and gives back true, or false if there was no such key. `Clear()` empties the dictionary.
            5. `dictionary[key] += n` and `dictionary[key]++` change a value that's already there.

            **Common mistakes:**

            - Adding a key twice with Add: ArgumentException, An item with the same key has already been added. To change a value, use the square brackets.
            - Using += or ++ on a key that isn't there: KeyNotFoundException.
            - Expecting the square brackets to refuse a key that's already there. They replace its value without a word. TryAdd is the one that refuses.
            - Arguments the wrong way round. On a `Dictionary<string, int>`, `stock.Add(3, "rope");` is **CS1503**, starting with Argument 1: cannot convert from 'int' to 'string'. The key comes first.
            - Ignoring Remove's answer, and telling the player they sold something they never had.
            """,
        UnderTheHood = """
            **One insert, three rules.** The square brackets, Add and TryAdd all start the same way: work out the key's hash code, look in that one small group for the key (lesson 3.2.1), and if it isn't there, add the pair. They only differ in what they do when the key is already there. The square brackets replace the value, Add stops the program, and TryAdd changes nothing and gives back false.

            **Count is kept, not counted.** As with a list, the dictionary keeps its Count in a field and changes it on every add and remove, so reading Count is instant however big the dictionary is.

            **A removed pair leaves a gap.** Inside, the pairs sit in an array. Remove marks a pair's place as free, and the next new pair goes into that place instead of after the others. That's one reason a dictionary promises no order, which lesson 3.2.4 looks at.

            **The older way to fill one.** In older code you'll see `new Dictionary<string, int> { { "rope", 2 }, { "torch", 1 } }`. Each pair in its own braces is handed to Add, so a repeated key there stops the program, where the `["rope"] = 2` way of lesson 3.2.1 replaces the value.

            **Growing.** Like a list, a dictionary makes more room when it's full, without you asking. Lesson 3.2.10 shows how.
            """,
        Examples =
        [
            new WorkedExample(
                "Restocking the trader",
                """
                Dictionary<string, int> stock = [];
                stock["arrows"] = 20;
                stock["rope"] = 3;
                stock["torch"] = 5;
                Console.WriteLine($"Arrows: {stock["arrows"]}, kinds of goods: {stock.Count}");

                stock["arrows"] = 50;
                Console.WriteLine($"Arrows: {stock["arrows"]}, kinds of goods: {stock.Count}");

                stock["arrows"] -= 12;
                stock["torch"]++;
                Console.WriteLine($"Arrows: {stock["arrows"]}, torches: {stock["torch"]}");
                """,
                """
                This prints:

                ```text
                Arrows: 20, kinds of goods: 3
                Arrows: 50, kinds of goods: 3
                Arrows: 38, torches: 6
                ```

                The first three lines after `[]` each add a pair, because each key is new. `stock["arrows"] = 50` finds the key already there, so it replaces 20 with 50, and Count stays at 3. Then -= takes 12 arrows away, and ++ adds one torch: each reads the value, changes it and stores it back.

                **Try this:** add `stock["lantern"]++;` before the last line. The program stops with a KeyNotFoundException, The given key 'lantern' was not present in the dictionary, because ++ has to read the lantern's count first, and there isn't one.
                """),
            new WorkedExample(
                "The quest log",
                """
                Dictionary<string, string> quests = [];
                quests.Add("Z01-Q001", "Clear the wolf den");
                quests.Add("Z01-Q002", "Find the lost ring");

                if (quests.TryAdd("Z01-Q001", "Wolves again"))
                {
                    Console.WriteLine("New quest added.");
                }
                else
                {
                    Console.WriteLine($"Z01-Q001 is already in the log: {quests["Z01-Q001"]}");
                }

                if (quests.Remove("Z01-Q002", out string? title))
                {
                    Console.WriteLine($"Quest complete: {title}");
                }

                Console.WriteLine($"{quests.Count} quest left");
                """,
                """
                This prints:

                ```text
                Z01-Q001 is already in the log: Clear the wolf den
                Quest complete: Find the lost ring
                1 quest left
                ```

                A quest ID should only ever be used once, so the quests go in with Add: a mistake would stop the program at once. TryAdd finds Z01-Q001 already there, so it changes nothing and gives back false, and the else branch shows the title that's still stored. Remove finds Z01-Q002, takes it out, gives back true, and hands back its title through the out argument. The ? on `string?` is there because when Remove gives back false, there's no title to hand back; lesson 3.2.3 says more about that.

                **Try this:** replace the whole if and else around TryAdd with just `quests.Add("Z01-Q001", "Wolves again");`. The program stops with an ArgumentException: An item with the same key has already been added. Key: Z01-Q001.
                """),
            new WorkedExample(
                "The tournament list",
                """
                Dictionary<string, int> entrants = [];
                SignUp("Ayla", 7);
                SignUp("Bram", 5);
                SignUp("Ayla", 9);
                Console.WriteLine($"Ayla fights at level {entrants["Ayla"]}. Entrants: {entrants.Count}");

                entrants.Clear();
                Console.WriteLine($"After the tournament: {entrants.Count}");

                void SignUp(string name, int level)
                {
                    if (entrants.TryAdd(name, level))
                    {
                        Console.WriteLine($"{name} signs up at level {level}.");
                    }
                    else
                    {
                        Console.WriteLine($"{name} has already signed up.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla signs up at level 7.
                Bram signs up at level 5.
                Ayla has already signed up.
                Ayla fights at level 7. Entrants: 2
                After the tournament: 0
                ```

                The second time Ayla signs up, TryAdd gives back false and leaves her first entry alone, so she still fights at level 7. Clear then empties the dictionary in one go.

                **Try this:** replace everything inside SignUp with `entrants[name] = level;`. Ayla's second sign-up now replaces her level, so she fights at level 9, and nobody is told she was already there.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Dictionary<string, int> stock = [];
                stock["rope"] = 3;
                stock["rope"] = 5;
                Console.WriteLine($"{stock.Count} {stock["rope"]}");
                """,
                "What does this print?",
                ["1 5", "2 5", "1 3", "1 8"],
                0,
                "The first line adds the rope. The second finds the key already there, so it replaces 3 with 5. There's still only one pair."),
            new PredictQuestion(
                """
                Dictionary<string, int> entrants = [];
                bool first = entrants.TryAdd("Ayla", 7);
                bool second = entrants.TryAdd("Ayla", 9);
                Console.WriteLine($"{first} {second} {entrants["Ayla"]}");
                """,
                "What does this print?",
                ["True False 7", "True True 9", "True False 9", "False False 7"],
                0,
                "The first TryAdd adds Ayla and gives back true. The second finds her already there, so it changes nothing and gives back false. Her level stays 7."),
            new PredictQuestion(
                """
                Dictionary<string, string> quests = [];
                quests.Add("Z01-Q001", "Clear the wolf den");
                quests.Add("Z01-Q001", "Find the lost ring");
                Console.WriteLine(quests.Count);
                """,
                "What happens when you run this?",
                ["It stops with an ArgumentException: an item with the same key has already been added", "It prints 2", "It prints 1: the second Add replaces the first", "It prints 1: the second Add is quietly ignored"],
                0,
                "Add only adds new keys, and refuses loudly. The square brackets would replace the value, and TryAdd would quietly give back false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Filling the stock",
                Prompt = """
                    Write a program that starts an empty `Dictionary<string, int>` called `stock`, and with the square brackets puts in 4 of `rope`, 10 of `torch` and 2 of `lantern`. Then set the torches to 6. Print how many torches there are, and how many kinds of goods:

                    ```text
                    Torches: 6
                    Kinds of goods: 3
                    ```
                    """,
                ExpectedOutput = "Torches: 6\nKinds of goods: 3",
                MustContain = ["Dictionary<string, int>", "= [];", "stock[\"torch\"]", ".Count"],
                MustNotContain = ["Torches: 6", "goods: 3"],
                Hint = "Dictionary<string, int> stock = []; makes it empty, and stock[\"rope\"] = 4; adds the rope. Setting stock[\"torch\"] a second time replaces its value.",
                Solution = """
                    Dictionary<string, int> stock = [];
                    stock["rope"] = 4;
                    stock["torch"] = 10;
                    stock["lantern"] = 2;
                    stock["torch"] = 6;

                    Console.WriteLine($"Torches: {stock["torch"]}");
                    Console.WriteLine($"Kinds of goods: {stock.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A new price, not a new item",
                Prompt = """
                    The trader puts the lantern's price up, but this program stops with an ArgumentException: An item with the same key has already been added. Key: lantern. Change the price with the square brackets instead, so it prints:

                    ```text
                    A lantern now costs 10 gold.
                    She sells 2 kinds of goods.
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> prices = [];
                    prices.Add("rope", 2);
                    prices.Add("lantern", 8);

                    // The trader puts the lantern's price up.
                    prices.Add("lantern", 10);

                    Console.WriteLine($"A lantern now costs {prices["lantern"]} gold.");
                    Console.WriteLine($"She sells {prices.Count} kinds of goods.");
                    """,
                ExpectedOutput = "A lantern now costs 10 gold.\nShe sells 2 kinds of goods.",
                MustContain = ["prices[\"lantern\"] = 10"],
                Hint = "Add only adds keys that are new. The square brackets, prices[\"lantern\"] = 10;, replace the value of a key that's already there.",
                Solution = """
                    Dictionary<string, int> prices = [];
                    prices.Add("rope", 2);
                    prices.Add("lantern", 8);

                    // The trader puts the lantern's price up.
                    prices["lantern"] = 10;

                    Console.WriteLine($"A lantern now costs {prices["lantern"]} gold.");
                    Console.WriteLine($"She sells {prices.Count} kinds of goods.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Leaving the party",
                Prompt = """
                    Write a program with a `Dictionary<string, string>` called `party`, from each companion's name to their role: Bram the guardian, Wren the healer and Cole the scout. Write a method `Dismiss` that removes a companion and uses Remove's answer to say what happened. Dismiss Bram twice, then print how many companions are left:

                    ```text
                    Bram leaves the party.
                    Bram isn't in the party.
                    2 companions left
                    ```
                    """,
                ExpectedOutput = "Bram leaves the party.\nBram isn't in the party.\n2 companions left",
                MustContain = ["Dictionary<string, string>", "Remove(", "void Dismiss("],
                MustNotContain = ["2 companions"],
                Hint = "Remove gives back true if it took the companion out, and false if there was no such key. Put the call inside the if's brackets.",
                Solution = """
                    Dictionary<string, string> party = new()
                    {
                        ["Bram"] = "guardian",
                        ["Wren"] = "healer",
                        ["Cole"] = "scout",
                    };

                    Dismiss("Bram");
                    Dismiss("Bram");
                    Console.WriteLine($"{party.Count} companions left");

                    void Dismiss(string name)
                    {
                        if (party.Remove(name))
                        {
                            Console.WriteLine($"{name} leaves the party.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} isn't in the party.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.2.e4",
                Tier = ExerciseTier.Core,
                Title = "First come, first served",
                Prompt = """
                    The inn's bunks go to whoever claims them first. Write a program with an empty `Dictionary<int, string>` called `bunks`, from bunk number to hero, and a method `Claim(int bunk, string hero)` that uses TryAdd. If the bunk is free, the hero takes it; if not, it says who has it. Ayla claims bunk 2, Bram bunk 3, then Cole bunk 2:

                    ```text
                    Ayla takes bunk 2.
                    Bram takes bunk 3.
                    Bunk 2 is taken by Ayla.
                    ```
                    """,
                ExpectedOutput = "Ayla takes bunk 2.\nBram takes bunk 3.\nBunk 2 is taken by Ayla.",
                MustContain = ["Dictionary<int, string>", "TryAdd("],
                MustNotContain = ["by Ayla"],
                Hint = "TryAdd gives back false when the bunk is already taken, and changes nothing. Then bunks[bunk] is the hero who has it.",
                Solution = """
                    Dictionary<int, string> bunks = [];
                    Claim(2, "Ayla");
                    Claim(3, "Bram");
                    Claim(2, "Cole");

                    void Claim(int bunk, string hero)
                    {
                        if (bunks.TryAdd(bunk, hero))
                        {
                            Console.WriteLine($"{hero} takes bunk {bunk}.");
                        }
                        else
                        {
                            Console.WriteLine($"Bunk {bunk} is taken by {bunks[bunk]}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The gold ledger",
                Prompt = """
                    Write a program that keeps a gold ledger: a `Dictionary<string, int>` with the keys `quests`, `loot` and `repairs`, each starting at 0. Go through these events with foreach, adding each one's gold to its reason's total with +=, and keeping a net total as you go:

                    ```
                    (string Reason, int Gold)[] events = [("quests", 40), ("loot", 12), ("repairs", -15), ("quests", 25), ("loot", 8)];
                    ```

                    Then print each reason's total, looked up by its key, and the net:

                    ```text
                    Quests: 65
                    Loot: 20
                    Repairs: -15
                    Net: 70
                    ```
                    """,
                ExpectedOutput = "Quests: 65\nLoot: 20\nRepairs: -15\nNet: 70",
                MustContain = ["Dictionary<string, int>", "+=", "foreach"],
                MustNotContain = ["65", "70"],
                Hint = "Start each reason at 0 in the braces. foreach (var (reason, gold) in events) unpacks each event, and ledger[reason] += gold; changes that reason's total.",
                Solution = """
                    Dictionary<string, int> ledger = new()
                    {
                        ["quests"] = 0,
                        ["loot"] = 0,
                        ["repairs"] = 0,
                    };

                    (string Reason, int Gold)[] events = [("quests", 40), ("loot", 12), ("repairs", -15), ("quests", 25), ("loot", 8)];
                    int net = 0;

                    foreach (var (reason, gold) in events)
                    {
                        ledger[reason] += gold;
                        net += gold;
                    }

                    Console.WriteLine($"Quests: {ledger["quests"]}");
                    Console.WriteLine($"Loot: {ledger["loot"]}");
                    Console.WriteLine($"Repairs: {ledger["repairs"]}");
                    Console.WriteLine($"Net: {net}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest log",
                Prompt = """
                    Without looking back, write a program that keeps a quest log in a `Dictionary<string, string>` from quest ID to title. Start it empty, and Add three quests: `Z01-Q001` is `Clear the wolf den`, `Z01-Q002` is `Find the lost ring` and `Z01-Q003` is `Herbs for the healer`. Then hand in Z01-Q002 with `Remove(id, out ...)`, printing the title Remove hands back, and print how many quests are left:

                    ```text
                    Quest complete: Find the lost ring
                    2 quests left
                    ```
                    """,
                ExpectedOutput = "Quest complete: Find the lost ring\n2 quests left",
                MustContain = ["Dictionary<string, string>", ".Add(", ".Remove(\"Z01-Q002\", out"],
                MustNotContain = ["Quest complete: Find"],
                Hint = "quests.Remove(\"Z01-Q002\", out string? title) gives back true, and puts the title it took out into title.",
                Solution = """
                    Dictionary<string, string> quests = [];
                    quests.Add("Z01-Q001", "Clear the wolf den");
                    quests.Add("Z01-Q002", "Find the lost ring");
                    quests.Add("Z01-Q003", "Herbs for the healer");

                    if (quests.Remove("Z01-Q002", out string? title))
                    {
                        Console.WriteLine($"Quest complete: {title}");
                    }

                    Console.WriteLine($"{quests.Count} quests left");
                    """,
            },
            new Exercise
            {
                Id = "3.2.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A foe it hasn't seen",
                Prompt = """
                    This program counts kills for the bounty board, but it stops with a KeyNotFoundException at the first bandit, because there's no `bandit` key for ++ to read. Make it work for foes it hasn't seen yet: use TryAdd to start a new foe's count at 1, and only add one to the count when TryAdd says the foe is already there. It should print:

                    ```text
                    Wolves: 4
                    Bandits: 3
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> kills = new()
                    {
                        ["wolf"] = 2,
                    };

                    string[] fight = ["wolf", "bandit", "wolf", "bandit", "bandit"];
                    foreach (string foe in fight)
                    {
                        kills[foe]++;
                    }

                    Console.WriteLine($"Wolves: {kills["wolf"]}");
                    Console.WriteLine($"Bandits: {kills["bandit"]}");
                    """,
                ExpectedOutput = "Wolves: 4\nBandits: 3",
                MustContain = ["TryAdd("],
                Hint = "TryAdd(foe, 1) starts a new foe's count at 1 and gives back true. When it gives back false, the foe is already there, so add one to its count.",
                Solution = """
                    Dictionary<string, int> kills = new()
                    {
                        ["wolf"] = 2,
                    };

                    string[] fight = ["wolf", "bandit", "wolf", "bandit", "bandit"];
                    foreach (string foe in fight)
                    {
                        if (!kills.TryAdd(foe, 1))
                        {
                            kills[foe]++;
                        }
                    }

                    Console.WriteLine($"Wolves: {kills["wolf"]}");
                    Console.WriteLine($"Bandits: {kills["bandit"]}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The stable",
                Prompt = """
                    Write the stable master's program. Keep the horses in a `Dictionary<string, int>` from name to stall number. It asks `Command?` again and again, until the player types `done` or the input runs out, and then prints `The stable doors close.`

                    - `stable NAME` puts the horse in the next stall, numbered 1, 2, 3 and on in turn, and prints `Bess goes into stall 1.` A horse that's already there gets `Bess is already in stall 1.`
                    - `ride NAME` takes the horse out: `You ride out on Bess from stall 1.`, or `There's no Bess here.`
                    - `count` prints how many horses there are, such as `2 horses in the stable.`
                    - Anything else prints `Try stable NAME, ride NAME, count or done.`

                    A stall number is only handed out once, even after its horse leaves. If the player types `stable Bess`, `stable Dart`, `stable Bess`, `ride Bess`, `ride Bess`, `stable Moss`, `count`, `whistle` and `done`, it prints:

                    ```text
                    Command?
                    Bess goes into stall 1.
                    Command?
                    Dart goes into stall 2.
                    Command?
                    Bess is already in stall 1.
                    Command?
                    You ride out on Bess from stall 1.
                    Command?
                    There's no Bess here.
                    Command?
                    Moss goes into stall 3.
                    Command?
                    2 horses in the stable.
                    Command?
                    Try stable NAME, ride NAME, count or done.
                    Command?
                    The stable doors close.
                    ```
                    """,
                ExpectedOutput = "Command?\nBess goes into stall 1.\nCommand?\nDart goes into stall 2.\nCommand?\nBess is already in stall 1.\nCommand?\nYou ride out on Bess from stall 1.\nCommand?\nThere's no Bess here.\nCommand?\nMoss goes into stall 3.\nCommand?\n2 horses in the stable.\nCommand?\nTry stable NAME, ride NAME, count or done.\nCommand?\nThe stable doors close.",
                Input = ["stable Bess", "stable Dart", "stable Bess", "ride Bess", "ride Bess", "stable Moss", "count", "whistle", "done"],
                MustContain = ["Dictionary<string, int>", "TryAdd(", "Remove("],
                MustNotContain = ["stall 1.", "stall 3."],
                Hint = "Keep a variable for the next stall number. TryAdd the horse with that number, and move the number on only when TryAdd worked. Remove(name, out int stall) hands back the stall the horse was in. line.Substring(7) is everything after \"stable \".",
                Solution = """
                    Dictionary<string, int> stalls = [];
                    int nextStall = 1;

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        if (line.StartsWith("stable "))
                        {
                            Stable(line.Substring(7));
                        }
                        else if (line.StartsWith("ride "))
                        {
                            Ride(line.Substring(5));
                        }
                        else if (line == "count")
                        {
                            Console.WriteLine($"{stalls.Count} horses in the stable.");
                        }
                        else
                        {
                            Console.WriteLine("Try stable NAME, ride NAME, count or done.");
                        }
                    }

                    Console.WriteLine("The stable doors close.");

                    void Stable(string horse)
                    {
                        if (stalls.TryAdd(horse, nextStall))
                        {
                            Console.WriteLine($"{horse} goes into stall {nextStall}.");
                            nextStall++;
                        }
                        else
                        {
                            Console.WriteLine($"{horse} is already in stall {stalls[horse]}.");
                        }
                    }

                    void Ride(string horse)
                    {
                        if (stalls.Remove(horse, out int stall))
                        {
                            Console.WriteLine($"You ride out on {horse} from stall {stall}.");
                        }
                        else
                        {
                            Console.WriteLine($"There's no {horse} here.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.2.d1",
                Prompt = """
                    This program won't run. The compiler reports **CS1503**, starting with Argument 1: cannot convert from 'int' to 'string'. Fix it so it prints:

                    ```text
                    Ayla is level 7.
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> levels = [];
                    levels.Add(7, "Ayla");

                    Console.WriteLine($"Ayla is level {levels["Ayla"]}.");
                    """,
                ExpectedOutput = "Ayla is level 7.",
                Hint = "In Add, the key comes first and the value second. In a Dictionary<string, int>, which one is the key?",
                Solution = """
                    Dictionary<string, int> levels = [];
                    levels.Add("Ayla", 7);

                    Console.WriteLine($"Ayla is level {levels["Ayla"]}.");
                    """,
            },
            new DebugDrill
            {
                Id = "3.2.2.d2",
                Prompt = """
                    The player tries to sell the lantern twice, but only has one. This program says `You sell the lantern.` both times. Use Remove's answer, so it prints:

                    ```text
                    You sell the lantern.
                    You have no lantern to sell.
                    Items left: 1
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> bag = new()
                    {
                        ["lantern"] = 8,
                        ["rope"] = 2,
                    };

                    Sell("lantern");
                    Sell("lantern");
                    Console.WriteLine($"Items left: {bag.Count}");

                    void Sell(string item)
                    {
                        bag.Remove(item);
                        Console.WriteLine($"You sell the {item}.");
                    }
                    """,
                ExpectedOutput = "You sell the lantern.\nYou have no lantern to sell.\nItems left: 1",
                Hint = "Remove gives back true only when it found the item and took it out. Use that answer in an if.",
                Solution = """
                    Dictionary<string, int> bag = new()
                    {
                        ["lantern"] = 8,
                        ["rope"] = 2,
                    };

                    Sell("lantern");
                    Sell("lantern");
                    Console.WriteLine($"Items left: {bag.Count}");

                    void Sell(string item)
                    {
                        if (bag.Remove(item))
                        {
                            Console.WriteLine($"You sell the {item}.");
                        }
                        else
                        {
                            Console.WriteLine($"You have no {item} to sell.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "The dictionary stock already has the key \"map\". What does this line do?",
                "stock[\"map\"] = 3;",
                ["Replaces the map's value with 3", "Stops the program with an ArgumentException", "Adds a second pair with the key \"map\"", "Nothing: the key is already there"],
                0,
                "Setting with the square brackets adds the pair if the key is new, and replaces the value if it's there."),
            new QuizQuestion(
                "When should you use Add, rather than the square brackets, to put a pair in?",
                null,
                ["When the same key twice would be a bug, so you want the program to stop and tell you", "Always: the square brackets can only read", "Only when the value is a number", "Only when the dictionary is empty"],
                0,
                "Add stops the program on a repeated key, which catches mistakes such as two quests with one ID. The square brackets would replace the value without a word."),
            new QuizQuestion(
                "entrants already holds Ayla at level 7. What happens here?",
                "bool added = entrants.TryAdd(\"Ayla\", 9);",
                ["added is false, and Ayla stays at level 7", "added is true, and Ayla is now level 9", "It stops with an ArgumentException", "added is false, and Ayla is now level 9"],
                0,
                "TryAdd only adds new keys. When the key is already there, it changes nothing and says so by giving back false."),
            new QuizQuestion(
                "What does Remove(key) give back?",
                null,
                ["true if the key was there and its pair is gone, false if there was no such key", "The value it took out", "How many pairs are left", "Nothing: it's void"],
                0,
                "Remove's bool is its own check. To get the removed value as well, use Remove(key, out value)."),
            new QuizQuestion(
                "stock has no key \"lantern\". What happens here?",
                "stock[\"lantern\"] += 1;",
                ["It stops with a KeyNotFoundException, because += reads the value first", "The lantern is added with a value of 1", "The lantern is added with a value of 0", "Nothing happens"],
                0,
                "+= means read, add, then store. The read comes first, and reading a missing key stops the program."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.2.c1", "What does dictionary[key] = value do?", "Adds the pair if the key is new, or replaces the value if the key is already there."),
            new RecapCard("3.2.2.c2", "How do Add and TryAdd differ when the key is already there?", "Add stops the program with an ArgumentException. TryAdd changes nothing and gives back false."),
            new RecapCard("3.2.2.c3", "What does Remove(key) give back?", "true if it found the key and took its pair out, false if there was no such key. Remove(key, out value) also hands back the value."),
            new RecapCard("3.2.2.c4", "Why does stock[\"lantern\"]++ stop the program when there's no lantern?", "++ and += read the value first, and reading a missing key is a KeyNotFoundException."),
        ],
    };

    private static LessonContent TryGetValueAndSafeLookups() => new()
    {
        LessonId = "3.2.3",
        Concept = """
            Reading a key that isn't there stops the program with a KeyNotFoundException (lesson 3.2.1). That's fine for keys your own code put in. But when a name comes from the player, it may not be there, and a typo mustn't crash the game. A dictionary has three safe ways to look: `ContainsKey` asks whether a key is there, `TryGetValue` asks and reads the value in one go, and `GetValueOrDefault` reads the value with a fallback for when it's missing.

            **Why you'd want it.** The player types `saddle` at the trader's stall. She doesn't sell saddles, so the game should say so and carry on, not stop. A spell the hero hasn't learned, a door with no key, a bag with no torches in it: each is a missing key, and each needs an answer, not a crash.

            Think of asking for a letter at the inn's counter. The innkeeper checks the pigeonhole with your name on it. If there's a letter, she hands it over in the same move; if there isn't, she says so. She doesn't check, walk away, and then come back to fetch it.

            **Asking and reading in one go:**

            ```
            Dictionary<string, int> prices = new()
            {
                ["rope"] = 2,
                ["torch"] = 1,
            };

            string item = "lantern";
            if (prices.TryGetValue(item, out int price))
            {
                Console.WriteLine($"A {item} costs {price} gold.");
            }
            else
            {
                Console.WriteLine($"She doesn't sell a {item}.");
            }
            ```

            ```text
            She doesn't sell a lantern.
            ```

            With `item` set to `"torch"`, it prints `A torch costs 1 gold.` instead.

            **Piece by piece:**

            - `prices.TryGetValue(item, out int price)` looks the key up once. It gives back true if the key is there, and puts its value into price. It's the shape of int.TryParse from lesson 1.4.8: a bool for the answer, and the value through an out argument.
            - `out int price` declares the variable right there in the brackets.
            - When the key isn't there, TryGetValue gives back false, and price is 0, the default value for an int (lesson 2.1.4). That 0 isn't a price, so use price only where the answer was true.
            - Either way, nothing stops: a missing key just takes the else branch.

            **Yes or no: ContainsKey.** When you only need to know whether a key is there, `prices.ContainsKey("rope")` gives back true or false. If you then need the value as well, use TryGetValue instead, which does both with one search.

            **A fallback: GetValueOrDefault.** `bag.GetValueOrDefault("torches")` gives back the value if the key is there, and the type's default value if not: 0 for an int, null for a string. `exits.GetValueOrDefault("west", "a wall")` gives back your own fallback, `"a wall"`, instead. It suits counts, where a missing key really does mean 0.

            **Values that are objects.** For a `Dictionary<string, Foe>`, write `out Foe? foe`. The ? says honestly that foe can be null, which it is when the answer is false. Inside the true branch, the compiler knows TryGetValue found it, so `foe.Name` gets no warning.

            **Searching the values.** `ContainsValue(8)` asks whether any key has the value 8. A dictionary only goes straight to keys, so this checks every value in turn: a linear search (lesson 3.1.5). It's fine now and then, but slow on a big dictionary.

            **The rules:**

            1. When a key might not be there, don't read it with square brackets alone.
            2. `TryGetValue(key, out value)` gives back true and the value, or false. Use the value only when it said true.
            3. `ContainsKey(key)` answers yes or no.
            4. `GetValueOrDefault(key)` gives the value or the type's default; `GetValueOrDefault(key, fallback)` gives the value or your fallback.
            5. `ContainsValue(value)` searches every value, so it's slow.

            **Common mistakes:**

            - Forgetting the out keyword: `prices.TryGetValue("rope", price)` is **CS1620**, Argument 2 must be passed with the 'out' keyword.
            - Using the value when the answer was false. It's 0 or null, not a real value.
            - Two lookups side by side, each with `out int price`: **CS0128**, which says a local variable named 'price' is already defined in this scope. As with TryParse, the variable belongs to the whole block around the if, so give each its own name, or look up inside a loop.
            - ContainsKey followed by square brackets. It works, but it searches twice where TryGetValue searches once.
            - One-argument GetValueOrDefault on a `Dictionary<string, string>`. It gives back `string?`, which is null when the key is missing, so storing it in a `string` is warning **CS8600**. Give it a fallback.
            """,
        UnderTheHood = """
            **One search or two.** Each lookup works out the key's hash code and looks in the small group it points to (lesson 2.15.2). ContainsKey followed by square brackets does that whole job twice: once to answer, once to read. TryGetValue does it once and hands back what it found. For a single lookup the difference is nothing; in code that runs every turn, it's the habit worth having.

            **How the compiler knows.** TryGetValue's out parameter carries an attribute (lesson 1.16.4), `[MaybeNullWhen(false)]`, which tells the compiler that the value may be null when the method gives back false. That's why foe needs no `!` in the true branch, and why using it in the false branch gets a warning that it may be null.

            **GetValueOrDefault is built on TryGetValue.** It's an extension method (lesson 2.16.1) that comes with .NET, in System.Collections.Generic. Inside, it calls TryGetValue and gives back the value it found, or the fallback.

            **out var.** `out var price` works too: var takes the type from TryGetValue's parameter, here int (lesson 1.11.2). You'll see it often in other people's code.
            """,
        Examples =
        [
            new WorkedExample(
                "Asking before buying",
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                    ["torch"] = 1,
                    ["lantern"] = 8,
                };

                string[] requests = ["rope", "saddle", "lantern"];
                foreach (string item in requests)
                {
                    if (prices.TryGetValue(item, out int price))
                    {
                        Console.WriteLine($"{item}: {price} gold");
                    }
                    else
                    {
                        Console.WriteLine($"{item}: not for sale");
                    }
                }
                """,
                """
                This prints:

                ```text
                rope: 2 gold
                saddle: not for sale
                lantern: 8 gold
                ```

                The foreach goes through the array of requests in order. For each one, TryGetValue answers whether it's for sale and, when it is, hands over the price. The saddle isn't a key, so that time round TryGetValue gives back false and the else branch speaks. The program never stops.

                Each time round the loop is a new block, so `out int price` makes a fresh price each time, with no clash.

                **Try this:** replace the if and else inside the loop with just `Console.WriteLine($"{item}: {prices[item]} gold");`. The rope works, then the saddle stops the program with a KeyNotFoundException.
                """),
            new WorkedExample(
                "Reading with a fallback",
                """
                Dictionary<string, int> bag = new()
                {
                    ["arrows"] = 12,
                    ["potions"] = 2,
                };

                Console.WriteLine($"Arrows: {bag.GetValueOrDefault("arrows")}");
                Console.WriteLine($"Torches: {bag.GetValueOrDefault("torches")}");

                Dictionary<string, string> exits = new()
                {
                    ["north"] = "the mill",
                };

                Console.WriteLine($"North: {exits.GetValueOrDefault("north", "a wall")}");
                Console.WriteLine($"West: {exits.GetValueOrDefault("west", "a wall")}");
                """,
                """
                This prints:

                ```text
                Arrows: 12
                Torches: 0
                North: the mill
                West: a wall
                ```

                The bag has 12 arrows, so that's what comes back. It has no torches, so GetValueOrDefault gives the default value for an int, 0, which is exactly the right answer for a count.

                For the exits, a missing direction should say something useful, so each call passes a fallback. North is a key, so its value comes back; west isn't, so the fallback does.

                **Try this:** look up `bag.GetValueOrDefault("torches", 3)`. It prints 3, because the fallback replaces the default.
                """),
            new WorkedExample(
                "A bestiary that might not know",
                """
                Dictionary<string, Foe> bestiary = new()
                {
                    ["wolf"] = new Foe("Grey wolf", 40, 6),
                    ["bandit"] = new Foe("Road bandit", 55, 8),
                };

                Describe("wolf");
                Describe("dragon");

                void Describe(string name)
                {
                    if (bestiary.TryGetValue(name, out Foe? foe))
                    {
                        Console.WriteLine($"{foe.Name}: {foe.Health} health, hits for {foe.Damage}.");
                    }
                    else
                    {
                        Console.WriteLine($"Nothing is known of the {name}.");
                    }
                }

                record Foe(string Name, int Health, int Damage);
                """,
                """
                This prints:

                ```text
                Grey wolf: 40 health, hits for 6.
                Nothing is known of the dragon.
                ```

                The values are Foe records, so the out variable is a `Foe?`: when TryGetValue gives back false, foe is null. In the true branch, the compiler knows it was found, so reading `foe.Name` gets no warning.

                Describe is a local function (lesson 1.13.6) that uses the bestiary from the top-level statements, so each look-up is one call.

                **Try this:** add `Console.WriteLine(foe.Name);` to the else branch. Sharpen shows a warning that foe may be null there, and when it runs, the dragon's turn stops the program with a NullReferenceException, because there's no foe to read.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                };

                bool found = prices.TryGetValue("lantern", out int price);
                Console.WriteLine($"{found} {price}");
                """,
                "What does this print?",
                ["False 0", "True 0", "False 2", "It stops with a KeyNotFoundException"],
                0,
                "There's no lantern, so TryGetValue gives back false instead of stopping, and price gets the default value for an int, 0."),
            new PredictQuestion(
                """
                Dictionary<string, int> bag = new()
                {
                    ["arrows"] = 12,
                };

                int total = bag.GetValueOrDefault("arrows", 5) + bag.GetValueOrDefault("bolts", 5);
                Console.WriteLine(total);
                """,
                "What does this print?",
                ["17", "10", "12", "It stops with a KeyNotFoundException"],
                0,
                "The arrows are there, so their 12 comes back and the fallback isn't used. There are no bolts, so that call gives the fallback, 5. 12 + 5 is 17."),
            new PredictQuestion(
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                };

                Console.WriteLine(prices.ContainsKey("Rope"));
                """,
                "What does this print?",
                ["False", "True", "2", "It stops with a KeyNotFoundException"],
                0,
                "Keys are compared exactly, capitals and all, so \"Rope\" isn't the key \"rope\". ContainsKey never stops the program: it just answers false."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.3.e1",
                Tier = ExerciseTier.Core,
                Title = "There or not",
                Prompt = """
                    Write a program with the trader's prices: rope 2, torch 1 and lantern 8. Use TryGetValue in a foreach over the names `lantern` and `saddle`, printing the price when she sells it and saying so when she doesn't:

                    ```text
                    A lantern costs 8 gold.
                    She doesn't sell a saddle.
                    ```
                    """,
                ExpectedOutput = "A lantern costs 8 gold.\nShe doesn't sell a saddle.",
                MustContain = ["Dictionary<string, int>", "TryGetValue(", "out int"],
                MustNotContain = ["costs 8"],
                Hint = "Put the two names in an array and loop over it. Inside, if (prices.TryGetValue(item, out int price)) prints the price, and the else prints that she doesn't sell it.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                    };

                    string[] wanted = ["lantern", "saddle"];
                    foreach (string item in wanted)
                    {
                        if (prices.TryGetValue(item, out int price))
                        {
                            Console.WriteLine($"A {item} costs {price} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"She doesn't sell a {item}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.3.e2",
                Tier = ExerciseTier.Core,
                Title = "No crash at the stall",
                Prompt = """
                    This program asks the player twice what they want. When they type something the trader doesn't sell, it stops with a KeyNotFoundException: The given key 'saddle' was not present in the dictionary. Use TryGetValue so it says so instead. If the player types `rope` and then `saddle`, it should print:

                    ```text
                    What do you want to buy?
                    The rope costs 2 gold.
                    What do you want to buy?
                    She doesn't sell a saddle.
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                    };

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        Console.WriteLine("What do you want to buy?");
                        string item = Console.ReadLine() ?? "";
                        Console.WriteLine($"The {item} costs {prices[item]} gold.");
                    }
                    """,
                ExpectedOutput = "What do you want to buy?\nThe rope costs 2 gold.\nWhat do you want to buy?\nShe doesn't sell a saddle.",
                Input = ["rope", "saddle"],
                MustContain = ["TryGetValue(item, out int price)"],
                Hint = "Replace the last line of the loop with an if: when prices.TryGetValue(item, out int price) is true, print the price; otherwise print that she doesn't sell it.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                    };

                    for (int turn = 1; turn <= 2; turn++)
                    {
                        Console.WriteLine("What do you want to buy?");
                        string item = Console.ReadLine() ?? "";
                        if (prices.TryGetValue(item, out int price))
                        {
                            Console.WriteLine($"The {item} costs {price} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"She doesn't sell a {item}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Do you know the spell?",
                Prompt = """
                    The hero's spellbook is a `Dictionary<string, int>` of spell names and their mana costs: Fireball 12, Frost nova 8 and Mend 5. Write a program that loops over the spells the hero tries, `Fireball`, `Lightning` and `Mend`, and uses ContainsKey to say whether each is known, then how many were:

                    ```text
                    You know Fireball.
                    You don't know Lightning.
                    You know Mend.
                    You know 2 of 3.
                    ```
                    """,
                ExpectedOutput = "You know Fireball.\nYou don't know Lightning.\nYou know Mend.\nYou know 2 of 3.",
                MustContain = ["ContainsKey("],
                MustNotContain = ["2 of 3"],
                Hint = "Keep a counter that starts at 0. In the loop, if spellbook.ContainsKey(spell) is true, print that it's known and add 1. At the end, the second number is the array's Length.",
                Solution = """
                    Dictionary<string, int> spellbook = new()
                    {
                        ["Fireball"] = 12,
                        ["Frost nova"] = 8,
                        ["Mend"] = 5,
                    };

                    string[] tries = ["Fireball", "Lightning", "Mend"];
                    int known = 0;
                    foreach (string spell in tries)
                    {
                        if (spellbook.ContainsKey(spell))
                        {
                            Console.WriteLine($"You know {spell}.");
                            known++;
                        }
                        else
                        {
                            Console.WriteLine($"You don't know {spell}.");
                        }
                    }

                    Console.WriteLine($"You know {known} of {tries.Length}.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Nothing means 0",
                Prompt = """
                    The hero's bag is a `Dictionary<string, int>` holding 12 arrows and 2 potions. Write a program that prints how many arrows, potions and torches there are, using GetValueOrDefault in a loop, so the missing torches come out as 0:

                    ```text
                    arrows: 12
                    potions: 2
                    torches: 0
                    ```
                    """,
                ExpectedOutput = "arrows: 12\npotions: 2\ntorches: 0",
                MustContain = ["GetValueOrDefault("],
                MustNotContain = ["torches: 0"],
                Hint = "Loop over an array of the three names, and print $\"{name}: {bag.GetValueOrDefault(name)}\" for each.",
                Solution = """
                    Dictionary<string, int> bag = new()
                    {
                        ["arrows"] = 12,
                        ["potions"] = 2,
                    };

                    string[] names = ["arrows", "potions", "torches"];
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {bag.GetValueOrDefault(name)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Shopping until done",
                Prompt = """
                    Write a shop for the trader, who sells rope for 2 gold, a torch for 1 and a lantern for 8. It asks `What do you want? (done to finish)` again and again. For each name typed, it prints the price and adds it to a total, or says she doesn't sell it. `done` stops, and so does running out of input. At the end it prints the total.

                    If the player types `rope`, `saddle`, `lantern` and then `done`, it prints:

                    ```text
                    What do you want? (done to finish)
                    The rope costs 2 gold.
                    What do you want? (done to finish)
                    She doesn't sell a saddle.
                    What do you want? (done to finish)
                    The lantern costs 8 gold.
                    What do you want? (done to finish)
                    Your total is 10 gold.
                    ```
                    """,
                ExpectedOutput = "What do you want? (done to finish)\nThe rope costs 2 gold.\nWhat do you want? (done to finish)\nShe doesn't sell a saddle.\nWhat do you want? (done to finish)\nThe lantern costs 8 gold.\nWhat do you want? (done to finish)\nYour total is 10 gold.",
                Input = ["rope", "saddle", "lantern", "done"],
                MustContain = ["TryGetValue(", "Console.ReadLine()"],
                MustNotContain = ["is 10"],
                Hint = "A while (true) loop: ask, read with ?? \"done\", and break on done. Then TryGetValue decides between adding the price to the total and saying she doesn't sell it.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                        ["lantern"] = 8,
                    };

                    int total = 0;
                    while (true)
                    {
                        Console.WriteLine("What do you want? (done to finish)");
                        string item = Console.ReadLine() ?? "done";
                        if (item == "done")
                        {
                            break;
                        }

                        if (prices.TryGetValue(item, out int price))
                        {
                            Console.WriteLine($"The {item} costs {price} gold.");
                            total += price;
                        }
                        else
                        {
                            Console.WriteLine($"She doesn't sell a {item}.");
                        }
                    }

                    Console.WriteLine($"Your total is {total} gold.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the bestiary",
                Prompt = """
                    Without looking back, write a program with a record `Foe(string Name, int Health, int Damage)` and a `Dictionary<string, Foe>` bestiary: `wolf` is a Grey wolf with 40 health hitting for 6, `bandit` a Road bandit with 55 health hitting for 8, and `boar` a Tusked boar with 70 health hitting for 9. Look up `bandit` and then `troll` with TryGetValue, in a loop:

                    ```text
                    Road bandit: 55 health, hits for 8.
                    The bestiary has no troll.
                    ```
                    """,
                ExpectedOutput = "Road bandit: 55 health, hits for 8.\nThe bestiary has no troll.",
                MustContain = ["Dictionary<string, Foe>", "TryGetValue(", "record Foe"],
                MustNotContain = ["has no troll"],
                Hint = "The out variable is a Foe?, because it's null when the key isn't there: if (bestiary.TryGetValue(name, out Foe? foe)). Inside the true branch, foe.Name and the rest are safe to use.",
                Solution = """
                    Dictionary<string, Foe> bestiary = new()
                    {
                        ["wolf"] = new Foe("Grey wolf", 40, 6),
                        ["bandit"] = new Foe("Road bandit", 55, 8),
                        ["boar"] = new Foe("Tusked boar", 70, 9),
                    };

                    string[] lookups = ["bandit", "troll"];
                    foreach (string name in lookups)
                    {
                        if (bestiary.TryGetValue(name, out Foe? foe))
                        {
                            Console.WriteLine($"{foe.Name}: {foe.Health} health, hits for {foe.Damage}.");
                        }
                        else
                        {
                            Console.WriteLine($"The bestiary has no {name}.");
                        }
                    }

                    record Foe(string Name, int Health, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "3.2.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One search, not two",
                Prompt = """
                    This program works, but for each name it searches the dictionary twice: once in ContainsKey and again in the square brackets. Rewrite the if so it uses TryGetValue instead, with no ContainsKey. It should still print:

                    ```text
                    Bram is level 5.
                    Wren isn't in the party.
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> levels = new()
                    {
                        ["Ayla"] = 7,
                        ["Bram"] = 5,
                    };

                    string[] callers = ["Bram", "Wren"];
                    foreach (string name in callers)
                    {
                        if (levels.ContainsKey(name))
                        {
                            Console.WriteLine($"{name} is level {levels[name]}.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} isn't in the party.");
                        }
                    }
                    """,
                ExpectedOutput = "Bram is level 5.\nWren isn't in the party.",
                MustContain = ["TryGetValue(name, out int level)"],
                MustNotContain = ["ContainsKey"],
                Hint = "The condition becomes levels.TryGetValue(name, out int level), and the true branch prints level instead of levels[name].",
                Solution = """
                    Dictionary<string, int> levels = new()
                    {
                        ["Ayla"] = 7,
                        ["Bram"] = 5,
                    };

                    string[] callers = ["Bram", "Wren"];
                    foreach (string name in callers)
                    {
                        if (levels.TryGetValue(name, out int level))
                        {
                            Console.WriteLine($"{name} is level {level}.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} isn't in the party.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Finding your way",
                Prompt = """
                    Write a program that lets the player walk between rooms. The paths are a `Dictionary<string, string>` whose keys are a room and a direction, joined with a colon, and whose values are where that leads:

                    - `hall:north` leads to the `library`, and `library:south` back to the `hall`;
                    - `hall:east` leads to the `kitchen`, and `kitchen:west` back to the `hall`;
                    - `kitchen:north` leads to the `pantry`.

                    The player starts in the hall. The program says where they are, then asks `Which way?` again and again. It builds the key from the room and the direction typed, and uses TryGetValue to walk there or to say they can't. `quit` stops, and so does running out of input; then it says where they stopped.

                    If the player types `north`, `west`, `south`, `east`, `north` and `quit`, it prints:

                    ```text
                    You are in the hall.
                    Which way?
                    You walk to the library.
                    Which way?
                    You can't go west from the library.
                    Which way?
                    You walk to the hall.
                    Which way?
                    You walk to the kitchen.
                    Which way?
                    You walk to the pantry.
                    Which way?
                    You stop in the pantry.
                    ```
                    """,
                ExpectedOutput = "You are in the hall.\nWhich way?\nYou walk to the library.\nWhich way?\nYou can't go west from the library.\nWhich way?\nYou walk to the hall.\nWhich way?\nYou walk to the kitchen.\nWhich way?\nYou walk to the pantry.\nWhich way?\nYou stop in the pantry.",
                Input = ["north", "west", "south", "east", "north", "quit"],
                MustContain = ["Dictionary<string, string>", "TryGetValue("],
                MustNotContain = ["stop in the pantry"],
                Hint = "Keep the current room in a variable. The key is $\"{room}:{direction}\". TryGetValue's out variable is a string?, and when it gives back true, that's the new room.",
                Solution = """
                    Dictionary<string, string> paths = new()
                    {
                        ["hall:north"] = "library",
                        ["library:south"] = "hall",
                        ["hall:east"] = "kitchen",
                        ["kitchen:west"] = "hall",
                        ["kitchen:north"] = "pantry",
                    };

                    string room = "hall";
                    Console.WriteLine($"You are in the {room}.");

                    while (true)
                    {
                        Console.WriteLine("Which way?");
                        string direction = Console.ReadLine() ?? "quit";
                        if (direction == "quit")
                        {
                            break;
                        }

                        if (paths.TryGetValue($"{room}:{direction}", out string? next))
                        {
                            room = next;
                            Console.WriteLine($"You walk to the {room}.");
                        }
                        else
                        {
                            Console.WriteLine($"You can't go {direction} from the {room}.");
                        }
                    }

                    Console.WriteLine($"You stop in the {room}.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.3.d1",
                Prompt = """
                    This program won't run. The compiler reports **CS1620**: Argument 2 must be passed with the 'out' keyword. Fix it so it prints:

                    ```text
                    A torch costs 1 gold.
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                    };

                    int price = 0;
                    if (prices.TryGetValue("torch", price))
                    {
                        Console.WriteLine($"A torch costs {price} gold.");
                    }
                    """,
                ExpectedOutput = "A torch costs 1 gold.",
                Hint = "TryGetValue hands the value back through its second argument, the way int.TryParse does. What must the call say in front of that argument?",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                    };

                    if (prices.TryGetValue("torch", out int price))
                    {
                        Console.WriteLine($"A torch costs {price} gold.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.2.3.d2",
                Prompt = """
                    The trader doesn't sell lanterns, but this program prints `A lantern costs 0 gold.` It ignores TryGetValue's answer. Fix it so it prints:

                    ```text
                    She doesn't sell lanterns.
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                    };

                    prices.TryGetValue("lantern", out int price);
                    Console.WriteLine($"A lantern costs {price} gold.");
                    """,
                ExpectedOutput = "She doesn't sell lanterns.",
                Hint = "When the key isn't there, price is just the default value, 0. Put the TryGetValue call in an if, and use price only when it gives back true.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["torch"] = 1,
                    };

                    if (prices.TryGetValue("lantern", out int price))
                    {
                        Console.WriteLine($"A lantern costs {price} gold.");
                    }
                    else
                    {
                        Console.WriteLine("She doesn't sell lanterns.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "The player might type a name that isn't in prices. Which is safe?",
                null,
                ["if (prices.TryGetValue(name, out int price)) { ... }", "int price = prices[name];", "int price = prices.ContainsValue(name);", "if (prices.TryGetValue(name)) { ... }"],
                0,
                "TryGetValue answers whether the key is there and hands over the value in one go. Square brackets stop the program on a missing key, ContainsValue searches values and gives back a bool, and TryGetValue needs its out argument."),
            new QuizQuestion(
                "There's no saddle in prices. What is price after this line?",
                "bool found = prices.TryGetValue(\"saddle\", out int price);",
                ["0, the default value for an int", "null", "Nothing: the line stops the program", "The price of the last item looked up"],
                0,
                "When the key is missing, TryGetValue gives back false and fills the out variable with the type's default value. For an int that's 0, which isn't a real price, so don't use it."),
            new QuizQuestion(
                "Why use TryGetValue instead of ContainsKey followed by prices[name]?",
                null,
                ["It looks the key up once instead of twice", "ContainsKey ignores capitals", "prices[name] can still stop the program after ContainsKey said true", "ContainsKey only works on string keys"],
                0,
                "Both ways are safe and give the same answer, but ContainsKey then the square brackets searches twice. TryGetValue searches once and hands back what it found."),
            new QuizQuestion(
                "The bag has no torches. What does this give back?",
                "bag.GetValueOrDefault(\"torches\", 1)",
                ["1", "0", "null", "Nothing: it stops with a KeyNotFoundException"],
                0,
                "The key is missing, so GetValueOrDefault gives back the fallback you passed, 1. Without a fallback, it would give the default value, 0."),
            new QuizQuestion(
                "Why is ContainsValue slow on a big dictionary?",
                null,
                ["A dictionary only goes straight to keys, so it has to check every value in turn", "It sorts the values first", "It copies the dictionary before searching", "It looks every value up twice"],
                0,
                "Hash codes lead to keys, not values. ContainsValue is a linear search through all the values, like a list's Contains."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.3.c1", "What does TryGetValue(key, out value) give back?", "true, with the key's value in the out variable, or false, with the type's default value there, which you shouldn't use."),
            new RecapCard("3.2.3.c2", "When is ContainsKey the right choice?", "When you only need yes or no. If you need the value too, TryGetValue does both with one search."),
            new RecapCard("3.2.3.c3", "What does GetValueOrDefault give back for a missing key?", "The type's default, such as 0 or null, or the fallback you pass: GetValueOrDefault(key, fallback)."),
            new RecapCard("3.2.3.c4", "What does CS1620 on a TryGetValue call mean?", "The out keyword is missing in front of the second argument. Write TryGetValue(key, out int value)."),
        ],
    };

    private static LessonContent LoopingOverADictionary() => new()
    {
        LessonId = "3.2.4",
        Concept = """
            So far you've gone to one entry at a time, by its key. Sometimes you want them all: every item on the trader's list, every hero's gold. foreach walks through a dictionary just as it walks through a list, and each time round it hands you one entry as a **KeyValuePair**: the type of one entry in a dictionary, with a Key property and a Value property.

            **Why you'd want it.** The trader's screen lists all her wares. The party screen adds up everyone's gold. A sale knocks something off every price. Each of those needs every entry, not just one you can name.

            Think of the coat check at the inn at closing time. The attendant takes every coat off the rack, each with its ticket, so nothing is missed. But the coats come off in whatever order they happen to hang, not in ticket order.

            **Every entry:**

            ```
            Dictionary<string, int> gold = new()
            {
                ["Ayla"] = 20,
                ["Bram"] = 15,
                ["Cole"] = 12,
            };

            int total = 0;
            foreach (KeyValuePair<string, int> entry in gold)
            {
                total += entry.Value;
            }

            Console.WriteLine($"The party has {total} gold.");
            ```

            ```text
            The party has 47 gold.
            ```

            **Piece by piece:**

            - `KeyValuePair<string, int>` is the type of each entry. Its two type arguments match the dictionary's.
            - `entry.Key` is the key, here a hero's name, and `entry.Value` is its value, their gold. You can read both, but not change them.
            - The loop visits every entry exactly once.

            **Unpacking each entry.** KeyValuePair has a Deconstruct, as a positional record does (lesson 2.12.5), so foreach can unpack each entry into two variables: `foreach (var (name, coins) in gold)`.

            **Just the keys, or just the values.** `gold.Keys` holds every key and `gold.Values` every value, and foreach walks either. `foreach (int coins in gold.Values)` adds up the gold with no entries at all.

            **There is no promised order.** Microsoft's documentation says the order a dictionary gives its entries in is undefined. They often come out in the order they went in, but not always, and nothing promises it. So never print a dictionary in the order foreach gives you: a program that does could print something different one day. The total above is safe, because adding up gives the same answer in any order. To print in order, copy the keys into a list, sort it (lesson 3.1.6), and look each one up:

            ```
            List<string> names = new List<string>(gold.Keys);
            names.Sort();

            foreach (string name in names)
            {
                Console.WriteLine($"{name}: {gold[name]} gold");
            }
            ```

            ```text
            Ayla: 20 gold
            Bram: 15 gold
            Cole: 12 gold
            ```

            `new List<string>(gold.Keys)` makes a new list holding a copy of the keys, just as `new List<string>(starters)` copied an array in lesson 3.1.9.

            **Changing a dictionary while looping.** Adding an entry while foreach walks the dictionary stops the program at the next step of the loop with an InvalidOperationException: Collection was modified; enumeration operation may not execute. It's the rule you met for lists in lesson 3.1.7. To change entries as you go, loop over a copy of the keys instead. The loop walks the copy, so the dictionary is free to change:

            ```
            foreach (string name in new List<string>(gold.Keys))
            {
                gold[name] += 5;
            }
            ```

            **The rules:**

            1. foreach over a dictionary gives KeyValuePair entries, with Key and Value.
            2. `foreach (var (key, value) in dictionary)` unpacks each entry.
            3. `Keys` and `Values` give just the keys or just the values.
            4. The order is undefined. For output in order, sort a copy of the keys and look each one up.
            5. Never add to a dictionary inside a foreach over it. To change entries in a loop, loop over a copy of the keys.

            **Common mistakes:**

            - Printing entries in the order foreach gives them, and trusting that order.
            - `entry.Value = 0;` is **CS0200**: Key and Value are read only. Change the dictionary itself, `gold[name] = 0`, in a loop over a copy of the keys.
            - `foreach (string entry in gold)` is **CS0030**, because an entry is a KeyValuePair, which can't be turned into a string. Write `KeyValuePair<string, int>`, or loop over `gold.Keys`.
            - Adding inside a foreach over the same dictionary: InvalidOperationException.
            """,
        UnderTheHood = """
            **Undefined means undefined.** Today's Dictionary keeps its entries in an array, and foreach walks that array. New entries usually go on the end, which is why the order often looks like the order they were added. But a removed entry leaves a gap, and the next new entry fills it, out of turn. Nothing in the documentation promises any of this, and a later .NET may do it differently. A sorted copy of the keys is an order you can count on; lesson 3.2.8 brings collections that keep themselves sorted.

            **Keys and Values are views, not copies.** `gold.Keys` reads the dictionary as it is at the moment you use it. That's why, to keep the keys still while the dictionary changes, you copy them into a list of their own.

            **Removing during a loop.** Since .NET Core 3.0, Dictionary's Remove and Clear are documented as safe during a foreach over it. Adding isn't. Looping over a copy of the keys is safe whatever you do, so it's the habit worth keeping.

            **Printing an entry.** KeyValuePair has a ToString of its own, so `Console.WriteLine(entry)` prints `[Ayla, 20]`: handy while you're hunting a bug, not something to show the player.

            **A small struct.** KeyValuePair is a struct (lesson 2.11.3) holding a key and a value. foreach hands you a copy of each entry, with no setters, which is why changing Key or Value is an error rather than a change to the dictionary.
            """,
        Examples =
        [
            new WorkedExample(
                "Counting the stock",
                """
                Dictionary<string, int> stock = new()
                {
                    ["torch"] = 5,
                    ["rope"] = 3,
                    ["lantern"] = 1,
                };

                int items = 0;
                foreach (int count in stock.Values)
                {
                    items += count;
                }

                Console.WriteLine($"{stock.Count} kinds, {items} items in all");

                List<string> names = new List<string>(stock.Keys);
                names.Sort();
                foreach (string name in names)
                {
                    Console.WriteLine($"- {name} x{stock[name]}");
                }
                """,
                """
                This prints:

                ```text
                3 kinds, 9 items in all
                - lantern x1
                - rope x3
                - torch x5
                ```

                The first loop only needs the counts, so it walks `stock.Values`. Adding up doesn't care about order, so the total is the same however the values come.

                The list needs an order, so the keys are copied into a list and sorted A to Z. The second loop walks that list, and looks each name up to get its count.

                **Try this:** add `["map"] = 2` to the dictionary. The total becomes 11, and the map appears between the lantern and the rope, wherever it was added.
                """),
            new WorkedExample(
                "Unpacking each entry",
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                    ["lantern"] = 8,
                    ["moss salve"] = 6,
                    ["torch"] = 1,
                };

                string dearest = "";
                int highest = 0;
                int cheap = 0;
                foreach (var (name, price) in prices)
                {
                    if (price > highest)
                    {
                        dearest = name;
                        highest = price;
                    }

                    if (price <= 2)
                    {
                        cheap++;
                    }
                }

                Console.WriteLine($"Dearest: {dearest} at {highest} gold");
                Console.WriteLine($"{cheap} things cost 2 gold or less");
                """,
                """
                This prints `Dearest: lantern at 8 gold`, then `2 things cost 2 gold or less`.

                `var (name, price)` unpacks each KeyValuePair into two variables, so the loop body reads like plain English. Keeping the best so far is the pattern from lesson 1.5.5, and counting is the counter from lesson 1.5.2.

                Neither answer depends on the order: the lantern is the dearest whichever entry comes first, because no two prices are the same. If two items could share the top price, the one found first would win, and that would depend on the order, so you'd need a tie-breaker such as the name.

                **Try this:** change the moss salve's price to 9. Now it's the dearest, and the second line doesn't change.
                """),
            new WorkedExample(
                "A sale on everything",
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 4,
                    ["lantern"] = 10,
                    ["torch"] = 2,
                };

                foreach (string name in new List<string>(prices.Keys))
                {
                    prices[name] /= 2;
                }

                List<string> names = new List<string>(prices.Keys);
                names.Sort();
                foreach (string name in names)
                {
                    Console.WriteLine($"{name}: {prices[name]} gold");
                }
                """,
                """
                This prints:

                ```text
                lantern: 5 gold
                rope: 2 gold
                torch: 1 gold
                ```

                The first loop halves every price. It walks a copy of the keys, made fresh in the foreach line, so changing the dictionary inside it is safe. The second loop prints the new prices A to Z.

                **Try this:** inside the first loop, add `prices["map"] = 3;`. The copy of the keys doesn't change, so the program still runs, and the map is in the list with 3 gold. Now change the loop to `foreach (string name in prices.Keys)`: the program stops with an InvalidOperationException, because an entry was added while foreach walked the dictionary itself.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Dictionary<string, int> kills = new()
                {
                    ["wolf"] = 3,
                    ["bandit"] = 2,
                };

                int total = 0;
                foreach (int count in kills.Values)
                {
                    total += count;
                }

                Console.WriteLine($"{kills.Count} {total}");
                """,
                "What does this print?",
                ["2 5", "5 2", "2 2", "3 5"],
                0,
                "There are two entries, so Count is 2. The loop walks the values, 3 and 2, and adds them up to 5."),
            new PredictQuestion(
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                };

                foreach (KeyValuePair<string, int> entry in prices)
                {
                    Console.WriteLine(entry);
                }
                """,
                "What does this print?",
                ["[rope, 2]", "rope", "2", "System.Collections.Generic.KeyValuePair`2[System.String,System.Int32]"],
                0,
                "Unlike a dictionary, a KeyValuePair has a ToString of its own, which shows the key and the value in square brackets."),
            new PredictQuestion(
                """
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 2,
                    ["torch"] = 1,
                };

                foreach (var (name, price) in prices)
                {
                    prices[name + " bundle"] = price * 5;
                }

                Console.WriteLine(prices.Count);
                """,
                "What happens when you run this?",
                ["It stops with an InvalidOperationException: Collection was modified", "It prints 4", "It prints 2", "It never ends: the loop keeps finding the new bundles"],
                0,
                "The first time round, a new entry is added while foreach is walking the dictionary, so the next step of the loop stops the program. Looping over new List<string>(prices.Keys) would make it print 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The party's purse",
                Prompt = """
                    Write a program with a `Dictionary<string, int>` of each hero's gold: Ayla 20, Bram 15, Cole 12 and Wren 9. Use foreach to add it all up, and print:

                    ```text
                    The party has 56 gold.
                    ```
                    """,
                ExpectedOutput = "The party has 56 gold.",
                MustContain = ["Dictionary<string, int>", "foreach ("],
                MustNotContain = ["56"],
                Hint = "Start a total at 0, then foreach over the dictionary (or its Values) and add each hero's gold to it.",
                Solution = """
                    Dictionary<string, int> gold = new()
                    {
                        ["Ayla"] = 20,
                        ["Bram"] = 15,
                        ["Cole"] = 12,
                        ["Wren"] = 9,
                    };

                    int total = 0;
                    foreach (KeyValuePair<string, int> entry in gold)
                    {
                        total += entry.Value;
                    }

                    Console.WriteLine($"The party has {total} gold.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The price list, A to Z",
                Prompt = """
                    Write a program with the trader's prices, added in this order: torch 1, rope 2, lantern 8 and map 5. Print them A to Z by copying the keys into a list, sorting it, and looking each one up:

                    ```text
                    lantern: 8 gold
                    map: 5 gold
                    rope: 2 gold
                    torch: 1 gold
                    ```
                    """,
                ExpectedOutput = "lantern: 8 gold\nmap: 5 gold\nrope: 2 gold\ntorch: 1 gold",
                MustContain = [".Keys", ".Sort()"],
                MustNotContain = ["lantern: 8"],
                Hint = "List<string> names = new List<string>(prices.Keys); then names.Sort();. A foreach over names prints each one with prices[name].",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["torch"] = 1,
                        ["rope"] = 2,
                        ["lantern"] = 8,
                        ["map"] = 5,
                    };

                    List<string> names = new List<string>(prices.Keys);
                    names.Sort();

                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {prices[name]} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Don't trust the order",
                Prompt = """
                    This program prints the party in whatever order foreach gives, which nothing promises. Change it to print the heroes A to Z, with a sorted copy of the keys:

                    ```text
                    Ayla: level 7
                    Bram: level 3
                    Cole: level 5
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> levels = new()
                    {
                        ["Cole"] = 5,
                        ["Ayla"] = 7,
                        ["Bram"] = 3,
                    };

                    foreach (var (name, level) in levels)
                    {
                        Console.WriteLine($"{name}: level {level}");
                    }
                    """,
                ExpectedOutput = "Ayla: level 7\nBram: level 3\nCole: level 5",
                MustContain = [".Sort()"],
                Hint = "Copy levels.Keys into a new List<string>, sort it, and loop over that list instead, reading each level with levels[name].",
                Solution = """
                    Dictionary<string, int> levels = new()
                    {
                        ["Cole"] = 5,
                        ["Ayla"] = 7,
                        ["Bram"] = 3,
                    };

                    List<string> names = new List<string>(levels.Keys);
                    names.Sort();

                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: level {levels[name]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The dear end of the stall",
                Prompt = """
                    Write a program with the trader's prices: rope 2, lantern 8, moss salve 6, torch 1 and iron pot 12. Loop over the dictionary and count the things that cost more than 5 gold:

                    ```text
                    3 things cost more than 5 gold.
                    ```
                    """,
                ExpectedOutput = "3 things cost more than 5 gold.",
                MustContain = ["foreach ("],
                MustNotContain = ["3 things"],
                Hint = "A counter that starts at 0, and a foreach over prices.Values (or the whole dictionary) that adds 1 whenever a price is more than 5.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["lantern"] = 8,
                        ["moss salve"] = 6,
                        ["torch"] = 1,
                        ["iron pot"] = 12,
                    };

                    int dear = 0;
                    foreach (int price in prices.Values)
                    {
                        if (price > 5)
                        {
                            dear++;
                        }
                    }

                    Console.WriteLine($"{dear} things cost more than 5 gold.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the highest level",
                Prompt = """
                    Without looking back, write a program with a `Dictionary<string, int>` of hero levels, Ayla 7, Bram 5, Cole 9 and Wren 6, and use `foreach (var (name, level) in ...)` to find the highest-level hero:

                    ```text
                    Cole is the highest level: 9.
                    ```
                    """,
                ExpectedOutput = "Cole is the highest level: 9.",
                MustContain = ["foreach (var ("],
                MustNotContain = ["Cole is", "level: 9"],
                Hint = "Keep the best name and the best level so far, starting at \"\" and 0. Whenever a level is higher, remember both. No two levels are the same, so the order doesn't matter.",
                Solution = """
                    Dictionary<string, int> levels = new()
                    {
                        ["Ayla"] = 7,
                        ["Bram"] = 5,
                        ["Cole"] = 9,
                        ["Wren"] = 6,
                    };

                    string best = "";
                    int highest = 0;
                    foreach (var (name, level) in levels)
                    {
                        if (level > highest)
                        {
                            best = name;
                            highest = level;
                        }
                    }

                    Console.WriteLine($"{best} is the highest level: {highest}.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Silver versions",
                Prompt = """
                    The smith wants a silver version of every weapon, at double the price. This program adds them while foreach walks the dictionary, so it stops with an InvalidOperationException: Collection was modified; enumeration operation may not execute. Make the first loop walk a copy of the keys instead, so it prints:

                    ```text
                    dagger: 12 gold
                    silver dagger: 24 gold
                    silver sword: 60 gold
                    sword: 30 gold
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> prices = new()
                    {
                        ["sword"] = 30,
                        ["dagger"] = 12,
                    };

                    foreach (var (name, price) in prices)
                    {
                        prices[$"silver {name}"] = price * 2;
                    }

                    List<string> names = new List<string>(prices.Keys);
                    names.Sort();
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {prices[name]} gold");
                    }
                    """,
                ExpectedOutput = "dagger: 12 gold\nsilver dagger: 24 gold\nsilver sword: 60 gold\nsword: 30 gold",
                MustContain = ["in new List<string>(prices.Keys))"],
                Hint = "foreach (string name in new List<string>(prices.Keys)) walks a copy. Inside, the price is no longer handed to you, so read it with prices[name].",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["sword"] = 30,
                        ["dagger"] = 12,
                    };

                    foreach (string name in new List<string>(prices.Keys))
                    {
                        prices[$"silver {name}"] = prices[name] * 2;
                    }

                    List<string> names = new List<string>(prices.Keys);
                    names.Sort();
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}: {prices[name]} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Dearest first",
                Prompt = """
                    Write a program with the prices rope 2, lantern 8, moss salve 6, torch 2 and map 5, and print them dearest first. Copy the entries into a `List<KeyValuePair<string, int>>`, and sort it with a comparer class `DearestFirst` that puts higher values first and, when two prices are the same, orders those by key A to Z:

                    ```text
                    lantern: 8 gold
                    moss salve: 6 gold
                    map: 5 gold
                    rope: 2 gold
                    torch: 2 gold
                    ```
                    """,
                ExpectedOutput = "lantern: 8 gold\nmoss salve: 6 gold\nmap: 5 gold\nrope: 2 gold\ntorch: 2 gold",
                MustContain = ["List<KeyValuePair<string, int>>", "IComparer<KeyValuePair<string, int>>", ".Sort(new DearestFirst())"],
                MustNotContain = ["lantern: 8"],
                Hint = "new List<KeyValuePair<string, int>>(prices) copies every entry. KeyValuePair is a struct, so Compare needs no null checks: compare y.Value with x.Value, and if that's 0, compare the keys with string.Compare and StringComparison.Ordinal.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["lantern"] = 8,
                        ["moss salve"] = 6,
                        ["torch"] = 2,
                        ["map"] = 5,
                    };

                    List<KeyValuePair<string, int>> entries = new List<KeyValuePair<string, int>>(prices);
                    entries.Sort(new DearestFirst());

                    foreach (var (name, price) in entries)
                    {
                        Console.WriteLine($"{name}: {price} gold");
                    }

                    class DearestFirst : IComparer<KeyValuePair<string, int>>
                    {
                        public int Compare(KeyValuePair<string, int> x, KeyValuePair<string, int> y)
                        {
                            int byPrice = y.Value.CompareTo(x.Value);
                            if (byPrice != 0)
                            {
                                return byPrice;
                            }

                            return string.Compare(x.Key, y.Key, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The stock report",
                Prompt = """
                    The trader keeps two dictionaries with the same keys: how many of each thing she has, and its price. Counts: rope 3, lantern 0, moss salve 3, torch 5, iron pot 1. Prices: rope 2, lantern 8, moss salve 6, torch 1, iron pot 12.

                    Write a program that prints a report A to Z. Each line shows the count, the price and what that stock is worth (count times price). Skip anything sold out. Then print what all the stock is worth, and the most valuable line:

                    ```text
                    iron pot: 1 x 12 gold = 12 gold
                    moss salve: 3 x 6 gold = 18 gold
                    rope: 3 x 2 gold = 6 gold
                    torch: 5 x 1 gold = 5 gold
                    Stock worth 41 gold.
                    Most valuable: moss salve (18 gold)
                    ```
                    """,
                ExpectedOutput = "iron pot: 1 x 12 gold = 12 gold\nmoss salve: 3 x 6 gold = 18 gold\nrope: 3 x 2 gold = 6 gold\ntorch: 5 x 1 gold = 5 gold\nStock worth 41 gold.\nMost valuable: moss salve (18 gold)",
                MustContain = [".Keys", ".Sort()"],
                MustNotContain = ["worth 41", "18 gold)"],
                Hint = "Sort a copy of the counts' keys and loop over it. continue past a count of 0. For each line, work out the worth, add it to a total, and keep the best line so far, as in lesson 1.5.5.",
                Solution = """
                    Dictionary<string, int> counts = new()
                    {
                        ["rope"] = 3,
                        ["lantern"] = 0,
                        ["moss salve"] = 3,
                        ["torch"] = 5,
                        ["iron pot"] = 1,
                    };

                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 2,
                        ["lantern"] = 8,
                        ["moss salve"] = 6,
                        ["torch"] = 1,
                        ["iron pot"] = 12,
                    };

                    List<string> names = new List<string>(counts.Keys);
                    names.Sort();

                    int total = 0;
                    string best = "";
                    int bestWorth = 0;
                    foreach (string name in names)
                    {
                        int count = counts[name];
                        if (count == 0)
                        {
                            continue;
                        }

                        int worth = count * prices[name];
                        Console.WriteLine($"{name}: {count} x {prices[name]} gold = {worth} gold");
                        total += worth;
                        if (worth > bestWorth)
                        {
                            best = name;
                            bestWorth = worth;
                        }
                    }

                    Console.WriteLine($"Stock worth {total} gold.");
                    Console.WriteLine($"Most valuable: {best} ({bestWorth} gold)");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.4.d1",
                Prompt = """
                    A new bounty week starts, so every kill count should go back to 0. This program won't run: the compiler reports **CS0200**, Property or indexer 'KeyValuePair<string, int>.Value' cannot be assigned to -- it is read only. Fix it so it prints:

                    ```text
                    wolf: 0, bandit: 0
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> kills = new()
                    {
                        ["wolf"] = 3,
                        ["bandit"] = 2,
                    };

                    foreach (KeyValuePair<string, int> entry in kills)
                    {
                        entry.Value = 0;
                    }

                    Console.WriteLine($"wolf: {kills["wolf"]}, bandit: {kills["bandit"]}");
                    """,
                ExpectedOutput = "wolf: 0, bandit: 0",
                Hint = "An entry is only a read-only copy, handed to you by foreach. Change the dictionary itself, with kills[name] = 0, in a loop over a copy of the keys.",
                Solution = """
                    Dictionary<string, int> kills = new()
                    {
                        ["wolf"] = 3,
                        ["bandit"] = 2,
                    };

                    foreach (string name in new List<string>(kills.Keys))
                    {
                        kills[name] = 0;
                    }

                    Console.WriteLine($"wolf: {kills["wolf"]}, bandit: {kills["bandit"]}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When foreach walks a Dictionary<string, int>, what is each item?",
                null,
                ["A KeyValuePair<string, int>, with Key and Value", "A string: the key", "An int: the value", "A Dictionary<string, int> holding one entry"],
                0,
                "Each entry comes as a KeyValuePair whose type arguments match the dictionary's. To get just the keys or the values, loop over Keys or Values."),
            new QuizQuestion(
                "Why copy the keys into a list and sort it before printing a dictionary?",
                null,
                ["The order foreach gives is undefined, so it could change; sorted keys come out the same every time", "foreach can't print strings", "Sorting makes each lookup quicker", "A dictionary's keys can only be read once"],
                0,
                "Nothing promises the order a dictionary's entries come out in. A sorted copy of the keys is an order you choose, and it never changes."),
            new QuizQuestion(
                "Which loop can safely add new entries to prices inside it?",
                null,
                ["foreach (string name in new List<string>(prices.Keys))", "foreach (var (name, price) in prices)", "foreach (string name in prices.Keys)", "foreach (int price in prices.Values)"],
                0,
                "Only the copy is separate from the dictionary. Keys and Values are views of the dictionary itself, so adding while walking them stops the program with an InvalidOperationException, just as walking the dictionary does."),
            new QuizQuestion(
                "Which raises every price in prices by 1?",
                null,
                ["foreach (string name in new List<string>(prices.Keys)) { prices[name] += 1; }", "foreach (var entry in prices) { entry.Value += 1; }", "foreach (int price in prices.Values) { price++; }", "prices.Values += 1;"],
                0,
                "Changing the dictionary means using its indexer with each key, and a copy of the keys keeps the loop safe. An entry's Value is read only, and changing a foreach variable doesn't change the dictionary (C# won't allow it at all)."),
            new QuizQuestion(
                "What do prices.Keys and prices.Values give you?",
                null,
                ["Every key, and every value, for foreach to walk", "The first key, and its value", "Sorted copies of the keys and the values", "How many keys and values there are"],
                0,
                "Keys holds every key and Values every value, in the same undefined order as the entries. They aren't sorted, and they aren't copies: they show the dictionary as it is now."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.4.c1", "What does foreach give you for each entry of a Dictionary<string, int>?", "A KeyValuePair<string, int>, with read-only Key and Value. foreach (var (key, value) in dict) unpacks it into two variables."),
            new RecapCard("3.2.4.c2", "In what order does foreach walk a dictionary?", "An undefined one. For a fixed order, copy the keys into a list, Sort it, and look each one up."),
            new RecapCard("3.2.4.c3", "How do you change every value of a dictionary in a loop?", "Loop over a copy of the keys, new List<string>(dict.Keys), and set dict[key] inside the loop."),
            new RecapCard("3.2.4.c4", "What happens if you add to a dictionary inside a foreach over it?", "The next step of the loop stops the program with an InvalidOperationException: Collection was modified."),
        ],
    };

    private static LessonContent CountingWithADictionary() => new()
    {
        LessonId = "3.2.5",
        Concept = """
            Counting how many there are of each kind is one of the jobs programs do most. A count kept for each kind of thing is called a **tally**: how many wolf pelts, fangs and coins a dungeon gave you, or how many of each foe you've slain. A dictionary is made for it: the kind is the key, and its count is the value.

            **Why you'd want it.** After a fight, the loot comes as one long list: pelt, fang, pelt, coin, pelt. The player wants to read pelt x3, fang x1, coin x1. The bounty board wants to know how many wolves you've slain, and the inn wants to know which drink sold best tonight. Every one of those is a tally.

            Think of the slate behind the inn's bar. There's a row for each drink, and the innkeeper adds a mark to its row each time one is sold. The first time someone orders something new, she starts a new row for it.

            **Counting the loot:**

            ```
            string[] loot = ["pelt", "fang", "pelt", "coin", "pelt"];
            Dictionary<string, int> counts = [];

            foreach (string item in loot)
            {
                counts[item] = counts.GetValueOrDefault(item) + 1;
            }

            Console.WriteLine($"pelt: {counts["pelt"]}");
            Console.WriteLine($"fang: {counts["fang"]}");
            Console.WriteLine($"{counts.Count} kinds");
            ```

            ```text
            pelt: 3
            fang: 1
            3 kinds
            ```

            **Piece by piece:**

            - `counts` starts empty: no kinds yet.
            - For each item, `counts.GetValueOrDefault(item)` gives the count so far, or 0 if this kind hasn't been seen yet (lesson 3.2.3).
            - `+ 1` counts this one, and `counts[item] =` stores the new count. The indexer adds the key the first time and replaces its value after that (lesson 3.2.2), so one line does both jobs.
            - Five items went in, but there are only three keys, one for each kind, so `counts.Count` is 3.

            That one line, `counts[item] = counts.GetValueOrDefault(item) + 1;`, is the whole pattern. You'll write it many times.

            **The same with TryGetValue.** You'll also see it written out in full. It does exactly the same job in more lines:

            ```
            if (counts.TryGetValue(item, out int count))
            {
                counts[item] = count + 1;
            }
            else
            {
                counts[item] = 1;
            }
            ```

            **Printing a tally in order.** A dictionary promises no order (lesson 3.2.4), so copy the keys into a list, sort it, and look each one up:

            ```
            List<string> kinds = new List<string>(counts.Keys);
            kinds.Sort();

            foreach (string kind in kinds)
            {
                Console.WriteLine($"{kind} x{counts[kind]}");
            }
            ```

            **The most common.** Go through the sorted names, keeping the best so far, and replace it only when a count is bigger. If two kinds tie, the one that comes first A to Z wins, the same every run.

            **Not just counts.** The same shape adds up amounts: `gold[hero] = gold.GetValueOrDefault(hero) + share;` keeps each hero's total. It can also keep a list for each key, such as the gear for each slot:

            ```
            if (!bySlot.TryGetValue(slot, out List<string>? items))
            {
                items = [];
                bySlot[slot] = items;
            }

            items.Add(item);
            ```

            If the slot has no list yet, make an empty one and put it in the dictionary. Then add the item to whichever list you have. A list is a reference type (lesson 2.5.1), so `items` and the list in the dictionary are the same list.

            **The rules:**

            1. The kind is the key; its count is the value.
            2. Count each one with `counts[kind] = counts.GetValueOrDefault(kind) + 1;`.
            3. For totals, add the amount instead of 1.
            4. For a list per key, look it up, make and store a new list if there isn't one, then Add to it.
            5. To print in order, sort a copy of the keys. Break ties by name.

            **Common mistakes:**

            - `counts[item]++;` for a kind not seen yet. ++ reads the old count first, and there isn't one, so the program stops with a KeyNotFoundException: The given key 'fang' was not present in the dictionary.
            - `counts[item] = 1;` every time. There's no error, but each one replaces the count, so every count is 1.
            - Printing the tally in the order foreach gives it. It may look right today, but the order isn't promised.
            - Making a new list for a missing key and never putting it in the dictionary. Everything added to it is lost.
            - Counting `Pelt` and `pelt` as two kinds. Keys are compared exactly, capitals included, so keep names in one style, such as lower case.
            """,
        UnderTheHood = """
            **One or two lookups per item.** GetValueOrDefault finds the key once, and the indexer finds it again to store the new count. Each lookup goes straight to the key through its hash code, so every item costs about the same, whether there are 3 kinds or 3,000.

            **The slow way, for comparison.** Without a dictionary, you'd keep a list of kinds and a list of counts in step, and for every item search the kinds one by one (lesson 3.1.5). With 3,000 kinds, a single item could mean 3,000 comparisons.

            **Why a count is stored back, but a list isn't.** An int is a value type: reading `counts[item]` gives you a copy of the number, so the new count has to be stored with `counts[item] =`. A List is a reference type: TryGetValue hands you a reference to the very list in the dictionary, so Add changes it where it is, and nothing needs storing back.

            **Shorter, later.** LINQ's CountBy (lesson 3.9.9) makes a whole tally in one line. It does what you've written here, so you'll know exactly what it's doing.
            """,
        Examples =
        [
            new WorkedExample(
                "Counting the loot",
                """
                string[] loot = ["wolf pelt", "fang", "wolf pelt", "copper coin", "wolf pelt", "fang"];
                Dictionary<string, int> counts = [];

                foreach (string item in loot)
                {
                    counts[item] = counts.GetValueOrDefault(item) + 1;
                }

                List<string> kinds = new List<string>(counts.Keys);
                kinds.Sort();

                foreach (string kind in kinds)
                {
                    Console.WriteLine($"{kind} x{counts[kind]}");
                }
                """,
                """
                This prints:

                ```text
                copper coin x1
                fang x2
                wolf pelt x3
                ```

                The first loop is the tally. The first wolf pelt finds no count, so GetValueOrDefault gives 0 and the pelt is stored with 1. The second finds 1 and stores 2, and the third stores 3.

                The second half prints the tally A to Z. The keys are copied into a list, the list is sorted, and each name is looked up in the dictionary to find its count. The dictionary itself is never printed in its own order.

                **Try this:** add `"Fang"` with a capital F to the loot. It gets a row of its own, `Fang x1`, because keys are compared exactly.
                """),
            new WorkedExample(
                "Kills for the bounty board",
                """
                string[] log = ["wolf", "bandit", "wolf", "spider", "bandit", "wolf"];
                Dictionary<string, int> kills = [];

                foreach (string foe in log)
                {
                    kills[foe] = kills.GetValueOrDefault(foe) + 1;
                }

                Console.WriteLine($"Wolves slain: {kills.GetValueOrDefault("wolf")} of 5");
                Console.WriteLine($"Bears slain: {kills.GetValueOrDefault("bear")} of 2");

                List<string> foes = new List<string>(kills.Keys);
                foes.Sort();

                string most = "";
                foreach (string foe in foes)
                {
                    if (most == "" || kills[foe] > kills[most])
                    {
                        most = foe;
                    }
                }

                Console.WriteLine($"Most slain: {most}, {kills[most]} times");
                """,
                """
                This prints:

                ```text
                Wolves slain: 3 of 5
                Bears slain: 0 of 2
                Most slain: wolf, 3 times
                ```

                The bounty board reads the tally with GetValueOrDefault, so a foe you've never fought, such as a bear, counts as 0 instead of stopping the program.

                To find the most slain, the loop goes through the names A to Z: bandit, spider, wolf. The first becomes the best so far, and after that a foe only takes its place with a bigger count. Wolf's 3 beats bandit's 2.

                **Try this:** add another `"bandit"` to the log. Now bandit and wolf both have 3, and bandit wins, because it comes first A to Z and a tie never replaces the best. Without the sort, the winner would depend on the dictionary's order, which isn't promised.
                """),
            new WorkedExample(
                "A list for each role",
                """
                (string Name, string Role)[] party = [("Ayla", "ranger"), ("Bram", "guardian"), ("Cole", "ranger"), ("Wren", "cleric"), ("Dara", "guardian")];
                Dictionary<string, List<string>> byRole = [];

                foreach (var (name, role) in party)
                {
                    if (!byRole.TryGetValue(role, out List<string>? names))
                    {
                        names = [];
                        byRole[role] = names;
                    }

                    names.Add(name);
                }

                List<string> roles = new List<string>(byRole.Keys);
                roles.Sort();

                foreach (string role in roles)
                {
                    Console.WriteLine($"{role}: {string.Join(", ", byRole[role])}");
                }
                """,
                """
                This prints:

                ```text
                cleric: Wren
                guardian: Bram, Dara
                ranger: Ayla, Cole
                ```

                Each value is a whole list of names. For Ayla, there's no ranger list yet, so TryGetValue gives back false: the program makes an empty list, puts it in the dictionary under ranger, and adds Ayla. For Cole, TryGetValue finds that same list and hands it over, so Cole goes in beside Ayla. Inside each list, the names keep the order they were added in, because lists keep their order.

                **Try this:** take out the line `byRole[role] = names;`. Every name goes into a list the dictionary never sees, so the dictionary stays empty and nothing is printed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] words = ["go", "north", "go"];
                Dictionary<string, int> counts = [];

                foreach (string word in words)
                {
                    counts[word] = counts.GetValueOrDefault(word) + 1;
                }

                Console.WriteLine($"{counts["go"]} {counts["north"]} {counts.Count}");
                """,
                "What does this print?",
                ["2 1 2", "2 1 3", "1 1 2", "It stops with a KeyNotFoundException"],
                0,
                "go is counted twice and north once. There are two different words, so there are two keys, and Count is 2. GetValueOrDefault gives 0 for a new word, so nothing stops the program."),
            new PredictQuestion(
                """
                string[] drops = ["fang", "fang", "pelt"];
                Dictionary<string, int> counts = [];

                foreach (string drop in drops)
                {
                    counts[drop] = 1;
                }

                Console.WriteLine(counts["fang"]);
                """,
                "What does this print?",
                ["1", "2", "3", "It stops with an ArgumentException, because fang was already added"],
                0,
                "Setting with the indexer replaces the value, so the second fang stores 1 again. Every count is 1. A tally must add one to the count so far."),
            new PredictQuestion(
                """
                Dictionary<string, int> counts = [];
                counts["fang"]++;
                Console.WriteLine(counts["fang"]);
                """,
                "What happens when you run this?",
                ["It stops with a KeyNotFoundException: there's no count for fang to add one to", "It prints 1", "It prints 0", "Error CS0165 before it runs"],
                0,
                "++ reads the old value first, then stores one more. There's no fang yet, so the read fails. counts[\"fang\"] = counts.GetValueOrDefault(\"fang\") + 1; works for new kinds too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first tally",
                Prompt = """
                    Write a program that counts this loot into a `Dictionary<string, int>` called `counts`, using GetValueOrDefault, and then prints the count for each kind, looked up by its key:

                    ```
                    string[] loot = ["pelt", "fang", "pelt", "claw", "pelt", "fang"];
                    ```

                    ```text
                    pelt: 3
                    fang: 2
                    claw: 1
                    ```
                    """,
                ExpectedOutput = "pelt: 3\nfang: 2\nclaw: 1",
                MustContain = ["Dictionary<string, int>", "GetValueOrDefault(", "foreach"],
                MustNotContain = ["pelt: 3", "= 3"],
                Hint = "Start with Dictionary<string, int> counts = [];. Inside a foreach over the loot, counts[item] = counts.GetValueOrDefault(item) + 1;. Then print each count with counts[\"pelt\"] and so on.",
                Solution = """
                    string[] loot = ["pelt", "fang", "pelt", "claw", "pelt", "fang"];
                    Dictionary<string, int> counts = [];

                    foreach (string item in loot)
                    {
                        counts[item] = counts.GetValueOrDefault(item) + 1;
                    }

                    Console.WriteLine($"pelt: {counts["pelt"]}");
                    Console.WriteLine($"fang: {counts["fang"]}");
                    Console.WriteLine($"claw: {counts["claw"]}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Every count is 1",
                Prompt = """
                    This program should count the hits and misses, but it prints `Hits: 1` and `Misses: 1`. Fix the line inside the loop so it adds one to the count so far, and it prints:

                    ```text
                    Hits: 3
                    Misses: 2
                    ```
                    """,
                StarterCode = """
                    string[] rolls = ["hit", "miss", "hit", "hit", "miss"];
                    Dictionary<string, int> counts = [];

                    foreach (string roll in rolls)
                    {
                        counts[roll] = 1;
                    }

                    Console.WriteLine($"Hits: {counts["hit"]}");
                    Console.WriteLine($"Misses: {counts["miss"]}");
                    """,
                ExpectedOutput = "Hits: 3\nMisses: 2",
                MustContain = ["GetValueOrDefault("],
                MustNotContain = ["= 3"],
                Hint = "Each roll should store the count so far plus one. GetValueOrDefault(roll) gives the count so far, or 0 the first time.",
                Solution = """
                    string[] rolls = ["hit", "miss", "hit", "hit", "miss"];
                    Dictionary<string, int> counts = [];

                    foreach (string roll in rolls)
                    {
                        counts[roll] = counts.GetValueOrDefault(roll) + 1;
                    }

                    Console.WriteLine($"Hits: {counts["hit"]}");
                    Console.WriteLine($"Misses: {counts["miss"]}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Dice faces",
                Prompt = """
                    Write a program that tallies these dice rolls in a `Dictionary<int, int>`, with the face as the key. Then use a for loop to print every face from 1 to 6 with its count. Faces that never came up have no key, so read every count with GetValueOrDefault:

                    ```
                    int[] rolls = [4, 2, 6, 4, 1, 4, 6, 2];
                    ```

                    ```text
                    1: 1
                    2: 2
                    3: 0
                    4: 3
                    5: 0
                    6: 2
                    ```
                    """,
                ExpectedOutput = "1: 1\n2: 2\n3: 0\n4: 3\n5: 0\n6: 2",
                MustContain = ["Dictionary<int, int>", "GetValueOrDefault(", "for ("],
                MustNotContain = ["4: 3"],
                Hint = "The tally works for int keys exactly as for strings. Then for (int face = 1; face <= 6; face++) prints $\"{face}: {counts.GetValueOrDefault(face)}\".",
                Solution = """
                    int[] rolls = [4, 2, 6, 4, 1, 4, 6, 2];
                    Dictionary<int, int> counts = [];

                    foreach (int roll in rolls)
                    {
                        counts[roll] = counts.GetValueOrDefault(roll) + 1;
                    }

                    for (int face = 1; face <= 6; face++)
                    {
                        Console.WriteLine($"{face}: {counts.GetValueOrDefault(face)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.5.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Counting words",
                Prompt = """
                    Write a program that splits this line into words with `Split(' ')`, tallies them, and prints every word with its count, A to Z:

                    ```
                    string line = "the wolf and the bear and the wolf";
                    ```

                    ```text
                    and: 2
                    bear: 1
                    the: 3
                    wolf: 2
                    ```
                    """,
                ExpectedOutput = "and: 2\nbear: 1\nthe: 3\nwolf: 2",
                MustContain = [".Split(", "GetValueOrDefault(", ".Sort()"],
                MustNotContain = ["the: 3"],
                Hint = "foreach (string word in line.Split(' ')) gives one word at a time to tally. Then copy the keys with new List<string>(counts.Keys), Sort it, and look each word up.",
                Solution = """
                    string line = "the wolf and the bear and the wolf";
                    Dictionary<string, int> counts = [];

                    foreach (string word in line.Split(' '))
                    {
                        counts[word] = counts.GetValueOrDefault(word) + 1;
                    }

                    List<string> words = new List<string>(counts.Keys);
                    words.Sort();

                    foreach (string word in words)
                    {
                        Console.WriteLine($"{word}: {counts[word]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the bounty board",
                Prompt = """
                    Without looking back, write a program that tallies the foes in this combat log, then prints the bounty board. Write a method `Bounty(string foe, string label, int needed)` that prints how many of that foe were slain out of how many the bounty needs, adding `, complete!` once there are enough. The board asks for 5 wolves, 2 bandits and 1 bear:

                    ```
                    string[] log = ["wolf", "bandit", "wolf", "spider", "wolf", "bandit"];
                    ```

                    ```text
                    Wolves: 3 of 5
                    Bandits: 2 of 2, complete!
                    Bears: 0 of 1
                    ```
                    """,
                ExpectedOutput = "Wolves: 3 of 5\nBandits: 2 of 2, complete!\nBears: 0 of 1",
                MustContain = ["Dictionary<string, int>", "GetValueOrDefault(", "void Bounty("],
                MustNotContain = ["3 of 5", "2 of 2"],
                Hint = "Tally the log with GetValueOrDefault. In Bounty, read the count with GetValueOrDefault too, because no bear was ever slain, and use ?: to choose between \", complete!\" and \"\".",
                Solution = """
                    string[] log = ["wolf", "bandit", "wolf", "spider", "wolf", "bandit"];
                    Dictionary<string, int> kills = [];

                    foreach (string foe in log)
                    {
                        kills[foe] = kills.GetValueOrDefault(foe) + 1;
                    }

                    Bounty("wolf", "Wolves", 5);
                    Bounty("bandit", "Bandits", 2);
                    Bounty("bear", "Bears", 1);

                    void Bounty(string foe, string label, int needed)
                    {
                        int slain = kills.GetValueOrDefault(foe);
                        string done = slain >= needed ? ", complete!" : "";
                        Console.WriteLine($"{label}: {slain} of {needed}{done}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Each hero's share",
                Prompt = """
                    This program should add up the gold each hero picked up and print the totals A to Z, but it prints nothing: the dictionary is never filled. Where the comment is, write a loop that adds each share to its hero's total, so it prints:

                    ```text
                    Ayla: 25 gold
                    Bram: 15 gold
                    Cole: 8 gold
                    ```
                    """,
                StarterCode = """
                    (string Hero, int Gold)[] loot = [("Bram", 12), ("Ayla", 5), ("Cole", 8), ("Ayla", 20), ("Bram", 3)];
                    Dictionary<string, int> gold = [];

                    // Add each share to its hero's total here.

                    List<string> heroes = new List<string>(gold.Keys);
                    heroes.Sort();

                    foreach (string hero in heroes)
                    {
                        Console.WriteLine($"{hero}: {gold[hero]} gold");
                    }
                    """,
                ExpectedOutput = "Ayla: 25 gold\nBram: 15 gold\nCole: 8 gold",
                MustContain = ["GetValueOrDefault("],
                MustNotContain = ["25"],
                Hint = "It's the tally pattern, adding the share instead of 1. foreach (var (hero, share) in loot) unpacks each tuple.",
                Solution = """
                    (string Hero, int Gold)[] loot = [("Bram", 12), ("Ayla", 5), ("Cole", 8), ("Ayla", 20), ("Bram", 3)];
                    Dictionary<string, int> gold = [];

                    foreach (var (hero, share) in loot)
                    {
                        gold[hero] = gold.GetValueOrDefault(hero) + share;
                    }

                    List<string> heroes = new List<string>(gold.Keys);
                    heroes.Sort();

                    foreach (string hero in heroes)
                    {
                        Console.WriteLine($"{hero}: {gold[hero]} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Gear by slot",
                Prompt = """
                    Write a program that files this gear by slot in a `Dictionary<string, List<string>>`: a list of items for each slot. Use TryGetValue, and when a slot has no list yet, make one and put it in the dictionary. Then print each slot A to Z with its items, in the order they were filed:

                    ```
                    (string Slot, string Item)[] gear = [("head", "iron helm"), ("hands", "leather gloves"), ("head", "wolf hood"), ("feet", "riding boots"), ("hands", "chain mitts")];
                    ```

                    ```text
                    feet: riding boots
                    hands: leather gloves, chain mitts
                    head: iron helm, wolf hood
                    ```
                    """,
                ExpectedOutput = "feet: riding boots\nhands: leather gloves, chain mitts\nhead: iron helm, wolf hood",
                MustContain = ["Dictionary<string, List<string>>", "TryGetValue(", ".Sort()"],
                MustNotContain = ["iron helm, wolf hood"],
                Hint = "if (!bySlot.TryGetValue(slot, out List<string>? items)) { items = []; bySlot[slot] = items; } and then items.Add(item);. Print each slot's list with string.Join.",
                Solution = """
                    (string Slot, string Item)[] gear = [("head", "iron helm"), ("hands", "leather gloves"), ("head", "wolf hood"), ("feet", "riding boots"), ("hands", "chain mitts")];
                    Dictionary<string, List<string>> bySlot = [];

                    foreach (var (slot, item) in gear)
                    {
                        if (!bySlot.TryGetValue(slot, out List<string>? items))
                        {
                            items = [];
                            bySlot[slot] = items;
                        }

                        items.Add(item);
                    }

                    List<string> slots = new List<string>(bySlot.Keys);
                    slots.Sort();

                    foreach (string slot in slots)
                    {
                        Console.WriteLine($"{slot}: {string.Join(", ", bySlot[slot])}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The tavern's favourite",
                Prompt = """
                    Write a program for the innkeeper. It asks `Order?` again and again, and says `One ale coming up.` (with whatever drink was ordered), until she types `close`. Then it prints tonight's tally, A to Z and indented by two spaces, and the favourite drink. If two drinks tie, the favourite is the one that comes first A to Z.

                    If the orders are `ale`, `mead`, `ale`, `cider`, `mead`, `ale`, `mead` and then `close`, it prints:

                    ```text
                    Order?
                    One ale coming up.
                    Order?
                    One mead coming up.
                    Order?
                    One ale coming up.
                    Order?
                    One cider coming up.
                    Order?
                    One mead coming up.
                    Order?
                    One ale coming up.
                    Order?
                    One mead coming up.
                    Order?
                    Tonight's orders:
                      ale: 3
                      cider: 1
                      mead: 3
                    Favourite: ale
                    ```
                    """,
                ExpectedOutput = "Order?\nOne ale coming up.\nOrder?\nOne mead coming up.\nOrder?\nOne ale coming up.\nOrder?\nOne cider coming up.\nOrder?\nOne mead coming up.\nOrder?\nOne ale coming up.\nOrder?\nOne mead coming up.\nOrder?\nTonight's orders:\n  ale: 3\n  cider: 1\n  mead: 3\nFavourite: ale",
                Input = ["ale", "mead", "ale", "cider", "mead", "ale", "mead", "close"],
                MustContain = ["Console.ReadLine()", "GetValueOrDefault(", ".Sort()"],
                MustNotContain = ["ale: 3", "Favourite: ale"],
                Hint = "Read with ?? \"close\" so the loop ends when input runs out. After the loop, sort a copy of the keys. While printing them, keep the favourite so far, and replace it only when a count is bigger, so a tie keeps the name that came first.",
                Solution = """
                    Dictionary<string, int> orders = [];

                    while (true)
                    {
                        Console.WriteLine("Order?");
                        string drink = Console.ReadLine() ?? "close";
                        if (drink == "close")
                        {
                            break;
                        }

                        orders[drink] = orders.GetValueOrDefault(drink) + 1;
                        Console.WriteLine($"One {drink} coming up.");
                    }

                    List<string> drinks = new List<string>(orders.Keys);
                    drinks.Sort();

                    Console.WriteLine("Tonight's orders:");
                    string favourite = "";
                    int most = 0;
                    foreach (string drink in drinks)
                    {
                        Console.WriteLine($"  {drink}: {orders[drink]}");
                        if (orders[drink] > most)
                        {
                            favourite = drink;
                            most = orders[drink];
                        }
                    }

                    Console.WriteLine($"Favourite: {favourite}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.5.d1",
                Prompt = """
                    This program stops with a KeyNotFoundException: The given key 'herb' was not present in the dictionary. Fix the line inside the loop so it counts kinds it hasn't seen yet too, and prints:

                    ```text
                    herb: 2, stone: 1
                    ```
                    """,
                BrokenCode = """
                    string[] haul = ["herb", "stone", "herb"];
                    Dictionary<string, int> counts = [];

                    foreach (string item in haul)
                    {
                        counts[item]++;
                    }

                    Console.WriteLine($"herb: {counts["herb"]}, stone: {counts["stone"]}");
                    """,
                ExpectedOutput = "herb: 2, stone: 1",
                Hint = "++ reads the old count before it adds one, and the first herb has no count to read. What gives 0 for a key that isn't there?",
                Solution = """
                    string[] haul = ["herb", "stone", "herb"];
                    Dictionary<string, int> counts = [];

                    foreach (string item in haul)
                    {
                        counts[item] = counts.GetValueOrDefault(item) + 1;
                    }

                    Console.WriteLine($"herb: {counts["herb"]}, stone: {counts["stone"]}");
                    """,
            },
            new DebugDrill
            {
                Id = "3.2.5.d2",
                Prompt = """
                    This program should file each piece of gear under its slot. Instead it prints `Slots: 0`, then stops with a KeyNotFoundException: The given key 'head' was not present in the dictionary. Fix it so it prints:

                    ```text
                    Slots: 2
                    head: iron helm, wolf hood
                    ```
                    """,
                BrokenCode = """
                    (string Slot, string Item)[] gear = [("head", "iron helm"), ("feet", "riding boots"), ("head", "wolf hood")];
                    Dictionary<string, List<string>> bySlot = [];

                    foreach (var (slot, item) in gear)
                    {
                        if (!bySlot.TryGetValue(slot, out List<string>? items))
                        {
                            items = [];
                        }

                        items.Add(item);
                    }

                    Console.WriteLine($"Slots: {bySlot.Count}");
                    Console.WriteLine($"head: {string.Join(", ", bySlot["head"])}");
                    """,
                ExpectedOutput = "Slots: 2\nhead: iron helm, wolf hood",
                Hint = "The new list is made, and items are added to it, but where does the dictionary find out about it?",
                Solution = """
                    (string Slot, string Item)[] gear = [("head", "iron helm"), ("feet", "riding boots"), ("head", "wolf hood")];
                    Dictionary<string, List<string>> bySlot = [];

                    foreach (var (slot, item) in gear)
                    {
                        if (!bySlot.TryGetValue(slot, out List<string>? items))
                        {
                            items = [];
                            bySlot[slot] = items;
                        }

                        items.Add(item);
                    }

                    Console.WriteLine($"Slots: {bySlot.Count}");
                    Console.WriteLine($"head: {string.Join(", ", bySlot["head"])}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a tally?",
                null,
                ["A count kept for each kind of thing, such as how many of each item a bag holds", "One running total of everything", "A list of every item in the order it came", "The kinds that were seen more than once"],
                0,
                "In C#, a tally is usually a Dictionary<string, int>: the kind is the key, and how many of it is the value."),
            new QuizQuestion(
                "What does this line do the first time it meets an item?",
                "counts[item] = counts.GetValueOrDefault(item) + 1;",
                ["GetValueOrDefault gives back 0, so the item is added with a count of 1", "It stops with a KeyNotFoundException", "It adds the item with a count of 0", "Nothing, because the key isn't there yet"],
                0,
                "With no key there yet, GetValueOrDefault gives back 0. Adding 1 makes 1, and the indexer adds the key with that count."),
            new QuizQuestion(
                "Why does counts[item]++ stop the program for an item seen for the first time?",
                null,
                ["++ reads the count first, and there's no count to read yet", "++ only works on variables, never on a dictionary", "A dictionary's values can't be changed", "The dictionary needs Add first, then ++ works for every key"],
                0,
                "counts[item]++ reads, adds one and stores. The read is what fails for a missing key, with a KeyNotFoundException."),
            new QuizQuestion(
                "How do you print a tally A to Z, the same every run?",
                null,
                ["Copy the keys into a list, sort it, and look each key up", "foreach over the dictionary, which keeps its keys A to Z", "Call counts.Sort() first", "Print counts.Keys with string.Join"],
                0,
                "A dictionary promises no order, and it has no Sort. A sorted copy of its keys gives a fixed order, and each count is looked up by its key."),
            new QuizQuestion(
                "The loop goes through the drinks A to Z, and replaces the favourite only when a count is bigger. Ale and mead both have 3. Which is the favourite?",
                null,
                ["Ale, because it comes first and a tie never replaces it", "Mead, because it comes last", "Whichever the dictionary happened to store first", "Neither: the program stops on a tie"],
                0,
                "Ale becomes the favourite first. Mead's 3 isn't bigger than 3, so it doesn't take its place. Sorting first is what makes the answer the same every run."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.5.c1", "What is a tally, and how do you keep one in C#?", "A count kept for each kind of thing. Use a Dictionary<string, int>: the kind is the key and its count is the value."),
            new RecapCard("3.2.5.c2", "How do you add one to the tally for item?", "counts[item] = counts.GetValueOrDefault(item) + 1; GetValueOrDefault gives 0 the first time, so the count starts at 1."),
            new RecapCard("3.2.5.c3", "Why does counts[item]++ fail for a kind not seen yet?", "++ reads the old count first, and reading a missing key stops the program with a KeyNotFoundException."),
            new RecapCard("3.2.5.c4", "How do you keep a list for each key?", "TryGetValue the list. If there isn't one, make an empty list and store it under the key. Then Add to the list."),
        ],
    };

    private static LessonContent HashSetNoRepeats() => new()
    {
        LessonId = "3.2.6",
        Concept = """
            A **set** is a collection that holds each value at most once and can tell quickly whether a value is in it. .NET's is `HashSet<T>`. It has no positions and no order: it just knows what's in it, and adding something that's already there changes nothing.

            **Why you'd want it.** Some questions are only ever "have I seen this before?" Has the hero been in this room? Is this recipe already in the book? Is this achievement already unlocked? A second visit to the cellar doesn't make it more visited, and knowing a recipe twice is the same as knowing it once. A set keeps those answers, and finds them fast, however many there are.

            Think of a stamp album with one space for each stamp. When you find a stamp, you check its space: if it's empty, the stamp goes in; if it's filled, a second copy adds nothing. And a glance tells you whether you've got one.

            **A set in action:**

            ```
            HashSet<string> visited = [];
            visited.Add("hall");
            visited.Add("cellar");
            bool isNew = visited.Add("hall");

            Console.WriteLine(isNew);
            Console.WriteLine(visited.Count);
            Console.WriteLine(visited.Contains("cellar"));
            ```

            ```text
            False
            2
            True
            ```

            **Piece by piece:**

            - `HashSet<string>` is a set of strings. Like List<T>, it's a generic class from .NET, in System.Collections.Generic. `[]` makes an empty one, and `["hall", "cellar"]` would start it with two values.
            - `Add` puts a value in and gives back true. If the value is already there, it adds nothing and gives back false. So the second `Add("hall")` changes nothing, and isNew is false.
            - `Count` is how many values the set holds: 2.
            - `Contains` gives back true or false, and it's quick, whatever the size.
            - `Remove(value)` takes a value out and gives back true, or false if it wasn't there. `Clear()` empties the set.

            **Like a dictionary with only keys.** A set finds a value the way a dictionary finds a key, through its hash code (lesson 2.15.2), so it's just as quick. It simply has no values to go with them.

            **No positions, no order.** A set has no index, so `visited[0]` means nothing. foreach gives you every value, but in no promised order. To print a set A to Z, copy it into a list and sort that:

            ```
            List<string> rooms = new List<string>(visited);
            rooms.Sort();
            Console.WriteLine(string.Join(", ", rooms));
            ```

            **One of each.** `new HashSet<string>(names)` makes a set from an array or a list, keeping one of each value. Its Count tells you how many different values there were.

            **Set or list?** A list's Contains is a linear search (lesson 3.1.5): it checks item after item. A set goes straight to the place a value would be. Choose a set when the question is "is it in there?" and repeats mean nothing. Choose a list when the order or the repeats matter: a bag with two potions really holds two.

            **The rules:**

            1. `HashSet<T>` holds each value at most once.
            2. `Add` gives back true if the value went in, and false if it was already there.
            3. `Contains` and `Remove` are quick, and Count is how many values there are.
            4. There's no index and no order. To print in order, copy into a list and sort it.
            5. `new HashSet<T>(items)` keeps one of each.

            **Common mistakes:**

            - `visited[0]` is **CS0021**, Cannot apply indexing with [] to an expression of type 'HashSet<string>'. A set has no positions.
            - `visited.Sort()` is **CS1061**: a set has no Sort. Sort a copy in a list.
            - Expecting Add to keep a second copy. If how many matters, use a list, or a tally from lesson 3.2.5.
            - Printing a set in the order foreach gives it. The order isn't promised.
            - Keeping a list free of repeats by calling Contains before every Add. It works, but every check is a search. That's the job a set does better.
            """,
        UnderTheHood = """
            **The same machinery as a dictionary.** A HashSet works out each value's hash code to know where to look, then uses Equals to be sure. So it treats values the way a dictionary treats keys: strings are equal when their text is, capitals included, so "Hall" and "hall" are two values; records compare their data; and two objects of your own class are two values unless the class defines Equals and GetHashCode. Lesson 3.2.9 shows how to choose what counts as the same, and lesson 3.2.10 how hashing works inside.

            **Brackets call Add.** `HashSet<string> rooms = ["hall", "cellar", "hall"];` calls Add for each value in the brackets. The second "hall" is simply not added, so the set holds 2.

            **Printing a set.** `Console.WriteLine(visited)` prints the name of the set's type, not its values, just as it does for a list (lesson 3.1.1). Copy it into a list and use string.Join.

            **Why not always a list?** For ten names, nobody would notice the difference. For a map of 100,000 squares, checked at every step, a list's Contains may compare against every square it holds before it has an answer, while a set's takes about the same time however many squares it holds.
            """,
        Examples =
        [
            new WorkedExample(
                "Rooms visited",
                """
                string[] path = ["hall", "cellar", "hall", "armoury", "cellar"];
                HashSet<string> visited = [];

                foreach (string room in path)
                {
                    if (visited.Add(room))
                    {
                        Console.WriteLine($"You enter the {room} for the first time.");
                    }
                    else
                    {
                        Console.WriteLine($"You're back in the {room}.");
                    }
                }

                Console.WriteLine($"Rooms explored: {visited.Count}");
                """,
                """
                This prints:

                ```text
                You enter the hall for the first time.
                You enter the cellar for the first time.
                You're back in the hall.
                You enter the armoury for the first time.
                You're back in the cellar.
                Rooms explored: 3
                ```

                Add does two jobs at once here. It puts the room in the set, and its answer says whether the room was new. So the if needs no separate Contains: true means a first visit, false means the room was already there. Five steps, but only three rooms, so Count is 3.

                **Try this:** add `"tower"` to the end of the path. It's a first visit, and Rooms explored becomes 4.
                """),
            new WorkedExample(
                "One of each",
                """
                string[] met = ["wolf", "bandit", "wolf", "spider", "wolf", "bandit"];
                HashSet<string> kinds = new HashSet<string>(met);

                List<string> bestiary = new List<string>(kinds);
                bestiary.Sort();

                Console.WriteLine($"{met.Length} fights, {kinds.Count} kinds of foe");
                Console.WriteLine($"Bestiary: {string.Join(", ", bestiary)}");
                """,
                """
                This prints:

                ```text
                6 fights, 3 kinds of foe
                Bestiary: bandit, spider, wolf
                ```

                Making the set from the array keeps one of each name, so the six fights shrink to three kinds. The set has no order, so the bestiary is a sorted list copied from it, and that's what gets printed.

                **Try this:** add `"Wolf"`, with a capital W, to the array. Now there are 4 kinds, because strings that differ in capitals are different values.
                """),
            new WorkedExample(
                "Set or list",
                """
                List<string> bag = ["potion", "rope", "potion"];
                HashSet<string> recipes = ["moss tea", "fire salve", "moss tea"];

                Console.WriteLine($"Bag: {bag.Count} items, potion in it: {bag.Contains("potion")}");
                Console.WriteLine($"Recipes: {recipes.Count} known, moss tea known: {recipes.Contains("moss tea")}");

                recipes.Remove("fire salve");
                Console.WriteLine($"After forgetting one: {recipes.Count} known");
                """,
                """
                This prints:

                ```text
                Bag: 3 items, potion in it: True
                Recipes: 2 known, moss tea known: True
                After forgetting one: 1 known
                ```

                The bag is a list, and rightly so: two potions are two potions, and the list keeps both. The recipe book is a set, because knowing moss tea twice is the same as knowing it once, so the repeat in the brackets is never added. Contains gives the same kind of answer on both, but the list searches item by item, while the set goes straight there.

                **Try this:** print what `recipes.Remove("fire salve")` gives back, and call it a second time. The first call gives True, and the second False, because it's already gone.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                HashSet<string> found = [];
                Console.WriteLine(found.Add("ruby"));
                Console.WriteLine(found.Add("pearl"));
                Console.WriteLine(found.Add("ruby"));
                Console.WriteLine(found.Count);
                """,
                "What does this print, line by line?",
                ["True, True, False, 2", "True, True, True, 3", "True, True, False, 3", "True, False, True, 2"],
                0,
                "Each new gem goes in and Add gives back true. The second ruby is already there, so Add gives back false and changes nothing, leaving 2 gems."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Bram", "Ayla", "Cole", "Bram"];
                HashSet<string> party = new HashSet<string>(names);
                Console.WriteLine(party.Count);
                """,
                "What does this print?",
                ["3", "5", "2", "It stops with an ArgumentException, because Ayla is added twice"],
                0,
                "The set keeps one of each name: Ayla, Bram and Cole. A repeat is never an error for a set; it just isn't added."),
            new PredictQuestion(
                """
                HashSet<string> visited = ["hall", "cellar"];
                Console.WriteLine(visited[0]);
                """,
                "What happens when you run this?",
                ["Error CS0021: a set has no index, so [0] can't be used", "It prints hall", "It prints cellar", "It stops with an ArgumentOutOfRangeException"],
                0,
                "A set has no positions, so it has no indexer at all, and the compiler refuses the [0]. To get one value, copy the set into a list first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Recipes you know",
                Prompt = """
                    Write a program that makes an empty `HashSet<string>` called `recipes`, then adds `moss tea`, `fire salve` and `moss tea` again, printing what each Add gives back. Then print how many recipes are known:

                    ```text
                    True
                    True
                    False
                    Recipes known: 2
                    ```
                    """,
                ExpectedOutput = "True\nTrue\nFalse\nRecipes known: 2",
                MustContain = ["HashSet<string>", ".Add(", ".Count"],
                MustNotContain = ["known: 2"],
                Hint = "Console.WriteLine(recipes.Add(\"moss tea\")); prints Add's answer. Then $\"Recipes known: {recipes.Count}\".",
                Solution = """
                    HashSet<string> recipes = [];
                    Console.WriteLine(recipes.Add("moss tea"));
                    Console.WriteLine(recipes.Add("fire salve"));
                    Console.WriteLine(recipes.Add("moss tea"));
                    Console.WriteLine($"Recipes known: {recipes.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Been here before",
                Prompt = """
                    Write a program that walks this path and keeps the places visited in a `HashSet<string>` called `visited`. For each place, use Add's answer to print `First visit:` or `Been here:` with its name, and at the end print how many places were explored:

                    ```
                    string[] path = ["gate", "yard", "gate", "tower", "yard", "gate"];
                    ```

                    ```text
                    First visit: gate
                    First visit: yard
                    Been here: gate
                    First visit: tower
                    Been here: yard
                    Been here: gate
                    Explored 3 places.
                    ```
                    """,
                ExpectedOutput = "First visit: gate\nFirst visit: yard\nBeen here: gate\nFirst visit: tower\nBeen here: yard\nBeen here: gate\nExplored 3 places.",
                MustContain = ["HashSet<string>", "if (visited.Add("],
                MustNotContain = ["Explored 3", ".Contains("],
                Hint = "Call the set visited. if (visited.Add(place)) is true only for a place that wasn't there yet, so there's no need for Contains.",
                Solution = """
                    string[] path = ["gate", "yard", "gate", "tower", "yard", "gate"];
                    HashSet<string> visited = [];

                    foreach (string place in path)
                    {
                        if (visited.Add(place))
                        {
                            Console.WriteLine($"First visit: {place}");
                        }
                        else
                        {
                            Console.WriteLine($"Been here: {place}");
                        }
                    }

                    Console.WriteLine($"Explored {visited.Count} places.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.6.e3",
                Tier = ExerciseTier.Core,
                Title = "From a list to a set",
                Prompt = """
                    This program keeps a list free of repeats by checking Contains before every Add. Change `kinds` to a `HashSet<string>`. Add already ignores repeats, so the check before it can go. It should still print:

                    ```text
                    Kinds of foe met: 3
                    Met a spider: True
                    ```
                    """,
                StarterCode = """
                    string[] met = ["wolf", "bandit", "wolf", "spider", "bandit", "wolf"];
                    List<string> kinds = [];

                    foreach (string foe in met)
                    {
                        if (!kinds.Contains(foe))
                        {
                            kinds.Add(foe);
                        }
                    }

                    Console.WriteLine($"Kinds of foe met: {kinds.Count}");
                    Console.WriteLine($"Met a spider: {kinds.Contains("spider")}");
                    """,
                ExpectedOutput = "Kinds of foe met: 3\nMet a spider: True",
                MustContain = ["HashSet<string> kinds"],
                MustNotContain = ["List<", "!kinds.Contains"],
                Hint = "Only the type on the second line has to change, and the if around the Add can go. Count and Contains work the same on a set.",
                Solution = """
                    string[] met = ["wolf", "bandit", "wolf", "spider", "bandit", "wolf"];
                    HashSet<string> kinds = [];

                    foreach (string foe in met)
                    {
                        kinds.Add(foe);
                    }

                    Console.WriteLine($"Kinds of foe met: {kinds.Count}");
                    Console.WriteLine($"Met a spider: {kinds.Contains("spider")}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Herbs, one of each",
                Prompt = """
                    Write a program that makes a set from this array of herbs gathered, then prints how many were gathered, how many kinds there are, and the kinds A to Z:

                    ```
                    string[] gathered = ["mint", "sage", "mint", "thyme", "sage", "mint", "rue"];
                    ```

                    ```text
                    Herbs gathered: 7
                    Kinds: 4
                    mint, rue, sage, thyme
                    ```
                    """,
                ExpectedOutput = "Herbs gathered: 7\nKinds: 4\nmint, rue, sage, thyme",
                MustContain = ["new HashSet<string>(gathered)", ".Sort()"],
                MustNotContain = ["Kinds: 4", "mint, rue"],
                Hint = "new HashSet<string>(gathered) keeps one of each. The array's Length is how many were gathered. To print A to Z, copy the set into a list with new List<string>(...) and Sort it.",
                Solution = """
                    string[] gathered = ["mint", "sage", "mint", "thyme", "sage", "mint", "rue"];
                    HashSet<string> kinds = new HashSet<string>(gathered);

                    List<string> sorted = new List<string>(kinds);
                    sorted.Sort();

                    Console.WriteLine($"Herbs gathered: {gathered.Length}");
                    Console.WriteLine($"Kinds: {kinds.Count}");
                    Console.WriteLine(string.Join(", ", sorted));
                    """,
            },
            new Exercise
            {
                Id = "3.2.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: achievements",
                Prompt = """
                    Without looking back, write a program that goes through these game events and announces an achievement only the first time its event happens, using a set and Add's answer. At the end, print how many achievements were unlocked:

                    ```
                    string[] events = ["first blood", "treasure", "first blood", "explorer", "treasure", "first blood"];
                    ```

                    ```text
                    Achievement unlocked: first blood
                    Achievement unlocked: treasure
                    Achievement unlocked: explorer
                    3 achievements
                    ```
                    """,
                ExpectedOutput = "Achievement unlocked: first blood\nAchievement unlocked: treasure\nAchievement unlocked: explorer\n3 achievements",
                MustContain = ["HashSet<string>", ".Add("],
                MustNotContain = ["3 achievements"],
                Hint = "Start with an empty set. Inside a foreach over the events, if (unlocked.Add(name)) is true only the first time, so print inside that if.",
                Solution = """
                    string[] events = ["first blood", "treasure", "first blood", "explorer", "treasure", "first blood"];
                    HashSet<string> unlocked = [];

                    foreach (string name in events)
                    {
                        if (unlocked.Add(name))
                        {
                            Console.WriteLine($"Achievement unlocked: {name}");
                        }
                    }

                    Console.WriteLine($"{unlocked.Count} achievements");
                    """,
            },
            new Exercise
            {
                Id = "3.2.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Douse the braziers",
                Prompt = """
                    In the puzzle room, four braziers burn: north, east, south and west. Write a program that keeps the lit ones in a set, starting with all four. Douse east twice, printing what Remove gives back each time, then douse west. Print the braziers still lit, A to Z, and whether north is lit:

                    ```text
                    True
                    False
                    Still lit: north, south
                    North lit: True
                    ```
                    """,
                ExpectedOutput = "True\nFalse\nStill lit: north, south\nNorth lit: True",
                MustContain = ["HashSet<string>", ".Remove(", ".Contains(", ".Sort()"],
                MustNotContain = ["north, south"],
                Hint = "HashSet<string> lit = [\"north\", \"east\", \"south\", \"west\"];. Remove gives back true only if it took something out. Copy the set into a list and Sort it to print the rest.",
                Solution = """
                    HashSet<string> lit = ["north", "east", "south", "west"];

                    Console.WriteLine(lit.Remove("east"));
                    Console.WriteLine(lit.Remove("east"));
                    lit.Remove("west");

                    List<string> still = new List<string>(lit);
                    still.Sort();
                    Console.WriteLine($"Still lit: {string.Join(", ", still)}");
                    Console.WriteLine($"North lit: {lit.Contains("north")}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Names used twice",
                Prompt = """
                    The new recruits wrote their names in the muster roll, and some wrote theirs more than once. Write a program that finds the names used more than once, with two sets: one of every name seen, and one of the repeats. When Add says a name was already seen, put it in the repeats. Print how many names and how many different names there are, then the repeats A to Z:

                    ```
                    string[] roll = ["Ayla", "Bram", "Cole", "Ayla", "Wren", "Bram", "Ayla"];
                    ```

                    ```text
                    7 names, 4 different
                    Used more than once: Ayla, Bram
                    ```
                    """,
                ExpectedOutput = "7 names, 4 different\nUsed more than once: Ayla, Bram",
                MustContain = ["HashSet<string>", ".Add(", ".Sort()"],
                MustNotContain = ["Ayla, Bram", "4 different"],
                Hint = "if (!seen.Add(name)) is true when the name was already there: that's when it goes into repeats. Ayla comes three times, but the repeats set holds her once.",
                Solution = """
                    string[] roll = ["Ayla", "Bram", "Cole", "Ayla", "Wren", "Bram", "Ayla"];
                    HashSet<string> seen = [];
                    HashSet<string> repeats = [];

                    foreach (string name in roll)
                    {
                        if (!seen.Add(name))
                        {
                            repeats.Add(name);
                        }
                    }

                    List<string> sorted = new List<string>(repeats);
                    sorted.Sort();

                    Console.WriteLine($"{roll.Length} names, {seen.Count} different");
                    Console.WriteLine($"Used more than once: {string.Join(", ", sorted)}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fog of war",
                Prompt = """
                    The hero explores a dark map 5 squares wide and 5 high. Columns x and rows y both go from 0 to 4, with row 0 at the top. The hero starts at x 2, y 2, and follows these moves, one letter each: N is up (y goes down by one), S is down, E is right and W is left:

                    ```
                    string moves = "NNWSSSEEENWWNNN";
                    ```

                    Keep the squares explored in a `HashSet<string>`, each written as `"x,y"`, such as `"2,2"`, starting with the square the hero stands on. A move that would leave the map prints `You bump into a wall.` and the hero stays put.

                    Then draw the map, a row of 5 characters for each y from 0 to 4: `@` where the hero ends up, `#` for an explored square, and `.` for one still in the dark. Last, print how many squares were explored:

                    ```text
                    You bump into a wall.
                    .#@..
                    .##..
                    .####
                    .####
                    .....
                    Explored 12 of 25 squares.
                    ```
                    """,
                ExpectedOutput = "You bump into a wall.\n.#@..\n.##..\n.####\n.####\n.....\nExplored 12 of 25 squares.",
                MustContain = ["HashSet<string>", ".Contains(", "foreach (char"],
                MustNotContain = ["Explored 12", ".####"],
                Hint = "foreach (char move in moves) gives one letter at a time. Work out the next square in two new variables, check it's on the map, then move and Add $\"{x},{y}\". To draw, two nested for loops build each row, asking explored.Contains($\"{col},{row}\").",
                Solution = """
                    string moves = "NNWSSSEEENWWNNN";
                    int x = 2;
                    int y = 2;
                    HashSet<string> explored = [];
                    explored.Add($"{x},{y}");

                    foreach (char move in moves)
                    {
                        int nextX = x;
                        int nextY = y;
                        if (move == 'N')
                        {
                            nextY--;
                        }
                        else if (move == 'S')
                        {
                            nextY++;
                        }
                        else if (move == 'E')
                        {
                            nextX++;
                        }
                        else if (move == 'W')
                        {
                            nextX--;
                        }

                        if (nextX < 0 || nextX > 4 || nextY < 0 || nextY > 4)
                        {
                            Console.WriteLine("You bump into a wall.");
                        }
                        else
                        {
                            x = nextX;
                            y = nextY;
                            explored.Add($"{x},{y}");
                        }
                    }

                    for (int row = 0; row < 5; row++)
                    {
                        string line = "";
                        for (int col = 0; col < 5; col++)
                        {
                            if (col == x && row == y)
                            {
                                line += "@";
                            }
                            else if (explored.Contains($"{col},{row}"))
                            {
                                line += "#";
                            }
                            else
                            {
                                line += ".";
                            }
                        }

                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Explored {explored.Count} of 25 squares.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.6.d1",
                Prompt = """
                    This program won't run. The compiler reports **CS0021**, Cannot apply indexing with [] to an expression of type 'HashSet<string>'. Fix it so it prints the recipe that comes first A to Z:

                    ```text
                    First recipe A to Z: ember stew
                    ```
                    """,
                BrokenCode = """
                    HashSet<string> recipes = ["moss tea", "fire salve", "ember stew"];
                    Console.WriteLine($"First recipe A to Z: {recipes[0]}");
                    """,
                ExpectedOutput = "First recipe A to Z: ember stew",
                Hint = "A set has no positions and no order. Copy it into a list, which has both, and sort the list before you read index 0.",
                Solution = """
                    HashSet<string> recipes = ["moss tea", "fire salve", "ember stew"];
                    List<string> sorted = new List<string>(recipes);
                    sorted.Sort();
                    Console.WriteLine($"First recipe A to Z: {sorted[0]}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a set different from a list?",
                null,
                ["It holds each value at most once, and has no positions or promised order", "It keeps its values sorted A to Z", "It can hold values of different types", "It can't grow once it's made"],
                0,
                "A set only knows what's in it. Adding a value that's already there changes nothing, and there's no index to read by."),
            new QuizQuestion(
                "The set already holds hall. What happens?",
                "bool added = visited.Add(\"hall\");",
                ["added is false, and the set is unchanged", "added is true, and the set holds hall twice", "It stops with an ArgumentException", "added is false, and hall is taken out"],
                0,
                "Add only adds a value that isn't there, and its answer says whether it did. A repeat is never an error."),
            new QuizQuestion(
                "Why is a HashSet's Contains quicker than a list's for a big collection?",
                null,
                ["It uses the value's hash code to go straight to where it would be, instead of checking items one by one", "It keeps its values sorted and starts from the middle", "It stops searching after the first ten values", "It isn't: both check every value"],
                0,
                "A list's Contains is a linear search. A set finds a value the way a dictionary finds a key, so the time stays about the same however big it gets."),
            new QuizQuestion(
                "How do you print a set's values A to Z?",
                null,
                ["Copy them into a list with new List<string>(set), sort the list and print it", "Call set.Sort(), then print the set", "foreach over the set, which keeps them A to Z", "Print set[0], set[1] and so on"],
                0,
                "A set has no order, no Sort and no index. A list copied from it has all three."),
            new QuizQuestion(
                "What does this print?",
                "string[] met = [\"wolf\", \"bandit\", \"wolf\", \"wolf\", \"bandit\", \"spider\"];\nConsole.WriteLine(new HashSet<string>(met).Count);",
                ["3", "6", "2", "1"],
                0,
                "Making a set from the array keeps one of each name: wolf, bandit and spider."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.6.c1", "What is a set?", "A collection that holds each value at most once and can tell quickly whether a value is in it. .NET's is HashSet<T>."),
            new RecapCard("3.2.6.c2", "What does Add give back on a HashSet?", "true if the value went in, or false if it was already there, in which case nothing changes."),
            new RecapCard("3.2.6.c3", "How do you print a HashSet in order?", "Copy it into a list with new List<string>(set), Sort the list and print that. A set promises no order."),
            new RecapCard("3.2.6.c4", "When is a set better than a list?", "When the question is \"is it in there?\" and repeats mean nothing, such as rooms visited or recipes known. A list keeps order and repeats."),
        ],
    };

    private static LessonContent SetOperations() => new()
    {
        LessonId = "3.2.7",
        Concept = """
            Two sets can be combined, and compared. Three ways of combining them have names. The **union** of two sets is everything that's in either of them. The **intersection** is only what's in both. The **difference** is what's in one set but not in the other. A HashSet does each one with a single method call, and answers questions such as "does this set hold everything that one does?"

            **Why you'd want it.** Ayla and Bram are planning a climb: which skills do they share, and which do they have between them? Two traders: what do they both sell? A collection of relics: which are still to find? A recipe: does the bag hold every reagent it needs?

            Think of two shopping lists, yours and a friend's. Everything on either list is the union. Only what you both wrote down is the intersection. What's on yours but not on theirs is the difference.

            **The skills both heroes have:**

            ```
            HashSet<string> ayla = ["climb", "swim", "track"];
            HashSet<string> bram = ["smith", "swim", "track"];

            HashSet<string> both = new HashSet<string>(ayla);
            both.IntersectWith(bram);

            List<string> shared = new List<string>(both);
            shared.Sort();
            Console.WriteLine($"Both can: {string.Join(", ", shared)}");
            Console.WriteLine($"Ayla knows {ayla.Count} skills, Bram {bram.Count}.");
            ```

            ```text
            Both can: swim, track
            Ayla knows 3 skills, Bram 3.
            ```

            **Piece by piece:**

            - `new HashSet<string>(ayla)` makes a new set holding a copy of Ayla's skills, the way lesson 3.2.6 made a set from an array.
            - `both.IntersectWith(bram)` keeps only the items that are also in bram, and takes the rest out. It changes the set it's called on, and gives back nothing.
            - That's why the copy comes first. Called on ayla itself, IntersectWith would have taken climb out of Ayla's own skills. The last line shows that both heroes still have their 3.
            - The answer is still a set, with no order, so it's copied into a list and sorted before it's printed.

            **The four ways to combine.** Each one changes the set before the dot:

            - `a.UnionWith(b)` adds everything in b. Items already there aren't added twice.
            - `a.IntersectWith(b)` keeps only what's also in b.
            - `a.ExceptWith(b)` takes out everything that's in b, leaving the difference: what's in a but not in b.
            - `a.SymmetricExceptWith(b)` keeps what's in exactly one of them, a or b, but not both.

            **Questions.** These give back true or false, and change nothing:

            - `a.IsSubsetOf(b)`: is everything in a also in b? A recipe is a subset of the bag when the bag holds every reagent.
            - `a.IsSupersetOf(b)`: does a hold everything in b? The same question, the other way round.
            - `a.Overlaps(b)`: do they share at least one item?
            - `a.SetEquals(b)`: do they hold exactly the same items, in any order?

            The b in each can be another set, a list or an array, so `salve.IsSubsetOf(bag)` works when bag is a List<string>.

            **The rules:**

            1. UnionWith, IntersectWith, ExceptWith and SymmetricExceptWith change the set they're called on, and give back nothing.
            2. To keep the original as it was, copy it first: `new HashSet<string>(original)`.
            3. IsSubsetOf, IsSupersetOf, Overlaps and SetEquals answer true or false, and change nothing.
            4. The other collection can be a set, a list or an array.
            5. The result is a set: to print it in order, sort a copy.

            **Common mistakes:**

            - Forgetting the copy. `ayla.IntersectWith(bram);` answers the question, and leaves Ayla unable to climb.
            - Expecting a new set back: `HashSet<string> all = ayla.UnionWith(bram);` is **CS0029**, which says it can't convert type 'void' to a HashSet. Copy the set, then call UnionWith on the copy.
            - Asking IsSubsetOf the wrong way round. `bag.IsSubsetOf(salve)` asks whether everything in the bag is in the recipe, which is almost never true.
            - Mixing these up with LINQ's Union, Intersect and Except (lesson 3.9.5). Those have no "With" on the end: they leave both collections alone and give back the answer as something new.
            """,
        UnderTheHood = """
            **How long they take.** UnionWith goes through the other collection and Adds each item. ExceptWith goes through it and Removes each one. IntersectWith and the questions check items with Contains. Every Add, Remove and Contains goes straight to where its item is kept, using the hash code, so a set operation takes time in step with the two sizes added together: two sets of 1,000 items take a couple of thousand quick steps.

            **With lists, it multiplies.** Finding what two lists share means, for each item of one, a linear search of the other (lesson 3.1.5). Two lists of 1,000 items can take up to a million comparisons. That's the real reason to turn lists into sets before you compare them.

            **Repeats in the other collection.** An array or a list can hold the same item twice. It makes no difference: UnionWith tries to Add the repeat and finds it's there already, and SetEquals ignores repeats.

            **The empty set.** An empty set is a subset of every set, so a recipe with no reagents can always be brewed. It overlaps nothing.

            **Proper subsets.** IsProperSubsetOf is IsSubsetOf with one more condition: the other set must hold something extra. IsProperSupersetOf is the same the other way round.

            **Not just HashSet.** The SortedSet of lesson 3.2.8 has every one of these methods too.
            """,
        Examples =
        [
            new WorkedExample(
                "Skills the party shares",
                """
                HashSet<string> ayla = ["climb", "swim", "track"];
                HashSet<string> bram = ["smith", "swim", "track"];

                HashSet<string> both = new HashSet<string>(ayla);
                both.IntersectWith(bram);

                HashSet<string> either = new HashSet<string>(ayla);
                either.UnionWith(bram);

                Console.WriteLine($"Both: {Sorted(both)}");
                Console.WriteLine($"Either: {Sorted(either)}");
                Console.WriteLine($"{either.Count} skills between them");

                string Sorted(HashSet<string> set)
                {
                    List<string> items = new List<string>(set);
                    items.Sort();
                    return string.Join(", ", items);
                }
                """,
                """
                This prints:

                ```text
                Both: swim, track
                Either: climb, smith, swim, track
                4 skills between them
                ```

                Each answer starts as its own copy of Ayla's skills, so ayla and bram never change. IntersectWith cuts one copy down to the shared skills; UnionWith adds Bram's to the other. Swim and track are in both heroes' sets, but the union holds them once: it's a set.

                Every answer is printed the same way, so that job is one method, Sorted, which copies a set into a list, sorts it and joins it.

                **Try this:** add `either.ExceptWith(both);` before the prints. Either now holds the skills only one hero has: climb and smith.
                """),
            new WorkedExample(
                "What's still missing",
                """
                string[] relics = ["crown", "horn", "lamp", "mask", "ring"];
                HashSet<string> found = ["lamp", "crown"];

                HashSet<string> missing = new HashSet<string>(relics);
                missing.ExceptWith(found);

                List<string> toFind = new List<string>(missing);
                toFind.Sort();
                Console.WriteLine($"Found {found.Count} of {relics.Length}.");
                Console.WriteLine($"Still to find: {string.Join(", ", toFind)}");
                """,
                """
                This prints `Found 2 of 5.` and then `Still to find: horn, mask, ring`.

                The whole collection goes into a new set, and ExceptWith takes out everything already found. What's left is the difference: relics in the collection but not yet found. A set can be made straight from the array, so the array itself is never changed.

                **Try this:** add `"ring"` to found. The count says 3 of 5, and the ring drops off the list still to find.
                """),
            new WorkedExample(
                "Can you brew it?",
                """
                List<string> bag = ["moss", "ember salt", "river water", "moss"];
                HashSet<string> salve = ["moss", "river water"];
                HashSet<string> draught = ["ember salt", "troll fat"];

                Console.WriteLine($"Healing salve: {salve.IsSubsetOf(bag)}");
                Console.WriteLine($"Fire draught: {draught.IsSubsetOf(bag)}");
                Console.WriteLine($"Any fire draught reagents: {draught.Overlaps(bag)}");
                """,
                """
                This prints:

                ```text
                Healing salve: True
                Fire draught: False
                Any fire draught reagents: True
                ```

                The bag is a plain list, with moss in it twice. The set methods take any collection, and the repeat makes no difference. Everything the salve needs is in the bag, so it's a subset. The draught needs troll fat, which the bag hasn't got, so it isn't; but the two share the ember salt, so they overlap.

                **Try this:** add `"troll fat"` to the bag. The fire draught becomes True as well.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                HashSet<string> north = ["ale", "bread", "rope"];
                HashSet<string> south = ["bread", "rope", "salt"];
                north.UnionWith(south);
                Console.WriteLine($"{north.Count} {south.Count}");
                """,
                "What does this print?",
                ["4 3", "6 3", "2 3", "4 4"],
                0,
                "UnionWith adds salt to north; bread and rope are there already, and a set holds each item once. It changes only north, so south still has 3."),
            new PredictQuestion(
                """
                HashSet<int> rooms = [1, 2, 3, 4, 5];
                HashSet<int> cleared = [2, 4];
                rooms.ExceptWith(cleared);
                Console.WriteLine(rooms.Count);
                Console.WriteLine(rooms.Contains(2));
                """,
                "What does this print?",
                ["3, then False", "5, then True", "2, then True", "3, then True"],
                0,
                "ExceptWith takes everything in cleared out of rooms, so 1, 3 and 5 are left, and 2 is gone."),
            new PredictQuestion(
                """
                HashSet<string> recipe = ["moss", "water"];
                string[] bag = ["water", "moss", "rope"];
                Console.WriteLine(recipe.IsSubsetOf(bag));
                Console.WriteLine(recipe.IsSupersetOf(bag));
                """,
                "What does this print?",
                ["True, then False", "False, then True", "True, then True", "Error: bag is an array, not a set"],
                0,
                "Everything in the recipe is in the bag, so it's a subset. The recipe doesn't hold the rope, so it isn't a superset of the bag. The other collection can be an array."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.7.e1",
                Tier = ExerciseTier.Core,
                Title = "What both traders sell",
                Prompt = """
                    Write a program that makes a set of what the Ashford trader sells, `arrows`, `bread`, `lantern` and `rope`, and a set of what the Millbrook trader sells, `bread`, `nails`, `rope` and `salt`. Use IntersectWith on a copy to find what they both sell, and print it A to Z:

                    ```text
                    Both sell: bread, rope
                    ```
                    """,
                ExpectedOutput = "Both sell: bread, rope",
                MustContain = ["HashSet<string>", "IntersectWith("],
                MustNotContain = ["bread, rope"],
                Hint = "Copy one trader's set with new HashSet<string>(ashford) and call IntersectWith(millbrook) on the copy. Then copy the answer into a list and Sort it before string.Join.",
                Solution = """
                    HashSet<string> ashford = ["arrows", "bread", "lantern", "rope"];
                    HashSet<string> millbrook = ["bread", "nails", "rope", "salt"];

                    HashSet<string> both = new HashSet<string>(ashford);
                    both.IntersectWith(millbrook);

                    List<string> goods = new List<string>(both);
                    goods.Sort();
                    Console.WriteLine($"Both sell: {string.Join(", ", goods)}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Every skill in the party",
                Prompt = """
                    Ayla can `climb`, `swim` and `track`. Bram can `smith` and `swim`. Cole can `climb` and `heal`. Write a program that keeps each hero's skills in a set, and uses UnionWith to gather every skill in the party into a new set. Print how many there are, then the skills A to Z:

                    ```text
                    The party has 5 skills.
                    climb, heal, smith, swim, track
                    ```
                    """,
                ExpectedOutput = "The party has 5 skills.\nclimb, heal, smith, swim, track",
                MustContain = ["UnionWith("],
                MustNotContain = ["5 skills", "climb, heal"],
                Hint = "Start the party's set as a copy of Ayla's, then call UnionWith twice, once with Bram's set and once with Cole's. Count gives the number; a sorted list prints them.",
                Solution = """
                    HashSet<string> ayla = ["climb", "swim", "track"];
                    HashSet<string> bram = ["smith", "swim"];
                    HashSet<string> cole = ["climb", "heal"];

                    HashSet<string> party = new HashSet<string>(ayla);
                    party.UnionWith(bram);
                    party.UnionWith(cole);

                    List<string> skills = new List<string>(party);
                    skills.Sort();
                    Console.WriteLine($"The party has {party.Count} skills.");
                    Console.WriteLine(string.Join(", ", skills));
                    """,
            },
            new Exercise
            {
                Id = "3.2.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Don't change Ayla",
                Prompt = """
                    This program should count the skills Ayla and Bram share, without changing Ayla's own. But it prints `Ayla's skills: 2`: IntersectWith took one of her skills away. Fix it so it works on a copy, and prints:

                    ```text
                    Shared skills: 2
                    Ayla's skills: 3
                    ```
                    """,
                StarterCode = """
                    HashSet<string> ayla = ["climb", "swim", "track"];
                    HashSet<string> bram = ["smith", "swim", "track"];

                    ayla.IntersectWith(bram);
                    Console.WriteLine($"Shared skills: {ayla.Count}");
                    Console.WriteLine($"Ayla's skills: {ayla.Count}");
                    """,
                ExpectedOutput = "Shared skills: 2\nAyla's skills: 3",
                MustContain = ["new HashSet<string>(ayla)", "IntersectWith("],
                Hint = "IntersectWith changes the set it's called on. Make a new set from ayla first, call IntersectWith on that, and count it for the shared skills.",
                Solution = """
                    HashSet<string> ayla = ["climb", "swim", "track"];
                    HashSet<string> bram = ["smith", "swim", "track"];

                    HashSet<string> shared = new HashSet<string>(ayla);
                    shared.IntersectWith(bram);
                    Console.WriteLine($"Shared skills: {shared.Count}");
                    Console.WriteLine($"Ayla's skills: {ayla.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Can you brew it?",
                Prompt = """
                    The bag is an array holding `moss`, `river water`, `ember salt` and `rope`. A healing salve needs moss and river water; a fire draught needs ember salt and troll fat. Write a program that keeps each recipe's reagents in a set, and uses IsSubsetOf with the bag to print:

                    ```text
                    Healing salve: you can brew it.
                    Fire draught: you're missing something.
                    ```
                    """,
                ExpectedOutput = "Healing salve: you can brew it.\nFire draught: you're missing something.",
                MustContain = ["IsSubsetOf("],
                MustNotContain = ["salve: you can"],
                Hint = "recipe.IsSubsetOf(bag) is true when every reagent is in the bag. Both recipes are checked the same way, so a method that takes the name and the set saves writing it twice.",
                Solution = """
                    string[] bag = ["moss", "river water", "ember salt", "rope"];
                    HashSet<string> salve = ["moss", "river water"];
                    HashSet<string> draught = ["ember salt", "troll fat"];

                    Report("Healing salve", salve);
                    Report("Fire draught", draught);

                    void Report(string name, HashSet<string> reagents)
                    {
                        if (reagents.IsSubsetOf(bag))
                        {
                            Console.WriteLine($"{name}: you can brew it.");
                        }
                        else
                        {
                            Console.WriteLine($"{name}: you're missing something.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the relic hunt",
                Prompt = """
                    Without looking back, write a program for a collection of relics. The whole collection is seven relics, kept in an array: `crown`, `horn`, `lamp`, `mask`, `ring`, `shield` and `sword`. On the way, you picked up a lamp, a crown, another lamp and a sword, also kept in an array. Use sets to work out how many different relics you've found and which are still to find, and print:

                    ```text
                    Found 3 of 7.
                    Still to find: horn, mask, ring, shield
                    ```
                    """,
                ExpectedOutput = "Found 3 of 7.\nStill to find: horn, mask, ring, shield",
                MustContain = ["HashSet<string>", "ExceptWith("],
                MustNotContain = ["horn, mask", "Found 3"],
                Hint = "A set made from what you picked up holds the lamp once, so its Count is the number of different relics. For the rest, make a set of the whole collection and take the found ones out with ExceptWith.",
                Solution = """
                    string[] relics = ["crown", "horn", "lamp", "mask", "ring", "shield", "sword"];
                    string[] pickedUp = ["lamp", "crown", "lamp", "sword"];

                    HashSet<string> found = new HashSet<string>(pickedUp);
                    HashSet<string> missing = new HashSet<string>(relics);
                    missing.ExceptWith(found);

                    List<string> toFind = new List<string>(missing);
                    toFind.Sort();
                    Console.WriteLine($"Found {found.Count} of {relics.Length}.");
                    Console.WriteLine($"Still to find: {string.Join(", ", toFind)}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Resisted, and the same keys",
                Prompt = """
                    A frost wolf resists `frost` and `pierce` damage. Ayla deals `fire` and `pierce` damage; Bram deals `fire` and `smash`. Write a program that keeps the wolf's resistances in a set, and uses Overlaps to say whether each hero's damage types (an array each) are resisted at all.

                    Then compare two keyrings with SetEquals. Ayla's set holds the `cellar`, `gate` and `tower` keys. Bram's array holds `tower`, `cellar`, `gate` and a spare `cellar`. It should print:

                    ```text
                    Ayla is resisted: True
                    Bram is resisted: False
                    Same keys: True
                    ```
                    """,
                ExpectedOutput = "Ayla is resisted: True\nBram is resisted: False\nSame keys: True",
                MustContain = ["Overlaps(", "SetEquals("],
                MustNotContain = ["resisted: True", "keys: True"],
                Hint = "resists.Overlaps(ayla) is true when they share even one damage type. SetEquals ignores order and repeats, so the spare cellar key makes no difference.",
                Solution = """
                    HashSet<string> resists = ["frost", "pierce"];
                    string[] ayla = ["fire", "pierce"];
                    string[] bram = ["fire", "smash"];

                    Console.WriteLine($"Ayla is resisted: {resists.Overlaps(ayla)}");
                    Console.WriteLine($"Bram is resisted: {resists.Overlaps(bram)}");

                    HashSet<string> aylaKeys = ["cellar", "gate", "tower"];
                    string[] bramKeys = ["tower", "cellar", "gate", "cellar"];
                    Console.WriteLine($"Same keys: {aylaKeys.SetEquals(bramKeys)}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Rumours at the inn",
                Prompt = """
                    The innkeeper told you rumours of `bandits`, a `dragon`, a `flood` and a `ghost`. The smith told you of a `dragon`, a `ghost` and a `witch`. Write a program that keeps each person's rumours in a set, then prints which rumours both of them told you (IntersectWith) and which only one of them told you (SymmetricExceptWith), each A to Z. Work on copies, and write one method that turns a set into sorted text:

                    ```text
                    Both told you: dragon, ghost
                    Only one told you: bandits, flood, witch
                    ```
                    """,
                ExpectedOutput = "Both told you: dragon, ghost\nOnly one told you: bandits, flood, witch",
                MustContain = ["IntersectWith(", "SymmetricExceptWith("],
                MustNotContain = ["dragon, ghost", "flood, witch"],
                Hint = "Make two copies of the innkeeper's set: call IntersectWith(smith) on one and SymmetricExceptWith(smith) on the other. The method copies a set into a list, sorts it and gives back string.Join(\", \", items).",
                Solution = """
                    HashSet<string> innkeeper = ["bandits", "dragon", "flood", "ghost"];
                    HashSet<string> smith = ["dragon", "ghost", "witch"];

                    HashSet<string> both = new HashSet<string>(innkeeper);
                    both.IntersectWith(smith);

                    HashSet<string> onlyOne = new HashSet<string>(innkeeper);
                    onlyOne.SymmetricExceptWith(smith);

                    Console.WriteLine($"Both told you: {Sorted(both)}");
                    Console.WriteLine($"Only one told you: {Sorted(onlyOne)}");

                    string Sorted(HashSet<string> set)
                    {
                        List<string> items = new List<string>(set);
                        items.Sort();
                        return string.Join(", ", items);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Which quests are open?",
                Prompt = """
                    Write a program that works out which quests are open. Each quest needs others done first. Keep them in a `Dictionary<string, string[]>`, from each quest to the quests it needs:

                    - Bandit camp needs Old mill and Wolf den
                    - Ember crypt needs Bandit camp and Wolf den
                    - Lost lamb needs nothing
                    - Old mill needs Rat cellar
                    - Rat cellar needs nothing
                    - Wolf den needs Lost lamb

                    You've done the Lost lamb and the Rat cellar, kept in a `HashSet<string>` called done. A quest is open when it isn't done itself, and done holds everything it needs, which `done.IsSupersetOf(...)` answers. Write a method that prints the open quests A to Z on one line. Show them; then finish the Old mill and the Wolf den, by putting an array of the two into done with UnionWith; say so; and show them again:

                    ```text
                    Open quests: Old mill, Wolf den
                    You finish the Old mill and the Wolf den.
                    Open quests: Bandit camp
                    ```
                    """,
                ExpectedOutput = "Open quests: Old mill, Wolf den\nYou finish the Old mill and the Wolf den.\nOpen quests: Bandit camp",
                MustContain = ["Dictionary<string, string[]>", "HashSet<string>", "IsSupersetOf(", "UnionWith("],
                MustNotContain = ["Old mill, Wolf den", "quests: Bandit"],
                Hint = "In the method, copy the dictionary's Keys into a list and Sort it, then go through it, collecting each quest where !done.Contains(quest) && done.IsSupersetOf(needs[quest]) into a list to join. A quest that needs nothing has an empty array, which every set is a superset of.",
                Solution = """
                    Dictionary<string, string[]> needs = new()
                    {
                        ["Bandit camp"] = ["Old mill", "Wolf den"],
                        ["Ember crypt"] = ["Bandit camp", "Wolf den"],
                        ["Lost lamb"] = [],
                        ["Old mill"] = ["Rat cellar"],
                        ["Rat cellar"] = [],
                        ["Wolf den"] = ["Lost lamb"],
                    };
                    HashSet<string> done = ["Lost lamb", "Rat cellar"];

                    ShowOpen();
                    string[] finished = ["Old mill", "Wolf den"];
                    done.UnionWith(finished);
                    Console.WriteLine("You finish the Old mill and the Wolf den.");
                    ShowOpen();

                    void ShowOpen()
                    {
                        List<string> quests = new List<string>(needs.Keys);
                        quests.Sort();

                        List<string> open = [];
                        foreach (string quest in quests)
                        {
                            if (!done.Contains(quest) && done.IsSupersetOf(needs[quest]))
                            {
                                open.Add(quest);
                            }
                        }

                        Console.WriteLine($"Open quests: {string.Join(", ", open)}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.7.d1",
                Prompt = """
                    This program won't run. The compiler reports **CS0029**, which says it can't convert type 'void' to a HashSet: UnionWith changes a set and gives nothing back. Fix it so Ayla's own set is left alone, and it prints:

                    ```text
                    Skills between them: 4
                    Ayla's own: 3
                    ```
                    """,
                BrokenCode = """
                    HashSet<string> ayla = ["climb", "swim", "track"];
                    HashSet<string> bram = ["smith", "swim"];

                    HashSet<string> all = ayla.UnionWith(bram);
                    Console.WriteLine($"Skills between them: {all.Count}");
                    Console.WriteLine($"Ayla's own: {ayla.Count}");
                    """,
                ExpectedOutput = "Skills between them: 4\nAyla's own: 3",
                Hint = "There's no new set to store until you make one. Copy ayla into a new set, then call UnionWith on the copy.",
                Solution = """
                    HashSet<string> ayla = ["climb", "swim", "track"];
                    HashSet<string> bram = ["smith", "swim"];

                    HashSet<string> all = new HashSet<string>(ayla);
                    all.UnionWith(bram);
                    Console.WriteLine($"Skills between them: {all.Count}");
                    Console.WriteLine($"Ayla's own: {ayla.Count}");
                    """,
            },
            new DebugDrill
            {
                Id = "3.2.7.d2",
                Prompt = """
                    The bag holds moss, river water and rope, and the salve needs only moss and river water, but the program says you're missing something. There's no error: the question is asked the wrong way round. Fix it so it prints:

                    ```text
                    You can brew the salve.
                    ```
                    """,
                BrokenCode = """
                    string[] bag = ["moss", "river water", "rope"];
                    HashSet<string> salve = ["moss", "river water"];
                    HashSet<string> carried = new HashSet<string>(bag);

                    if (carried.IsSubsetOf(salve))
                    {
                        Console.WriteLine("You can brew the salve.");
                    }
                    else
                    {
                        Console.WriteLine("You're missing something.");
                    }
                    """,
                ExpectedOutput = "You can brew the salve.",
                Hint = "carried.IsSubsetOf(salve) asks whether everything in the bag is in the recipe. The rope isn't. Which set should be inside which?",
                Solution = """
                    string[] bag = ["moss", "river water", "rope"];
                    HashSet<string> salve = ["moss", "river water"];
                    HashSet<string> carried = new HashSet<string>(bag);

                    if (salve.IsSubsetOf(carried))
                    {
                        Console.WriteLine("You can brew the salve.");
                    }
                    else
                    {
                        Console.WriteLine("You're missing something.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which method leaves a set holding only what's also in another collection?",
                null,
                ["IntersectWith", "UnionWith", "ExceptWith", "SymmetricExceptWith"],
                0,
                "IntersectWith keeps the intersection: only what's in both. UnionWith adds, ExceptWith takes out, and SymmetricExceptWith keeps what's in exactly one."),
            new QuizQuestion(
                "After this code, what does ayla hold?",
                """
                HashSet<string> ayla = ["climb", "swim"];
                HashSet<string> bram = ["swim"];
                ayla.ExceptWith(bram);
                """,
                ["Only climb", "climb and swim", "Only swim", "Nothing new: ExceptWith makes a new set and leaves ayla alone"],
                0,
                "ExceptWith takes everything in bram out of ayla itself. What's left is the difference: climb."),
            new QuizQuestion(
                "Why copy a set with new HashSet<string>(ayla) before calling IntersectWith?",
                null,
                ["IntersectWith changes the set it's called on, so the copy keeps the original as it was", "IntersectWith only works on new sets", "Without a copy, IntersectWith gives back null", "The copy makes IntersectWith quicker"],
                0,
                "The four combining methods all change the set before the dot. To keep the original, give them a copy to change."),
            new QuizQuestion(
                "A recipe needs moss and water. Which line asks whether the bag holds both?",
                null,
                ["recipe.IsSubsetOf(bag)", "bag.IsSubsetOf(recipe)", "recipe.Overlaps(bag)", "recipe.SetEquals(bag)"],
                0,
                "The recipe is a subset of the bag when everything in it is in the bag. Overlaps would be happy with just one reagent, and SetEquals wants the bag to hold nothing else."),
            new QuizQuestion(
                "What does a.Overlaps(b) answer?",
                null,
                ["Whether a and b share at least one item", "Whether a and b hold exactly the same items", "Whether everything in a is in b", "How many items a and b share"],
                0,
                "Overlaps is true as soon as one item is in both. It answers true or false, never a number, and changes neither collection."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.7.c1", "What are the union, intersection and difference of two sets?", "Union: everything in either. Intersection: only what's in both. Difference: what's in one but not in the other."),
            new RecapCard("3.2.7.c2", "Which HashSet methods combine sets?", "UnionWith, IntersectWith, ExceptWith and SymmetricExceptWith. They change the set they're called on and give back nothing."),
            new RecapCard("3.2.7.c3", "How do you combine sets without changing the original?", "Copy it first, with new HashSet<string>(original), and call the method on the copy."),
            new RecapCard("3.2.7.c4", "What do IsSubsetOf, IsSupersetOf, Overlaps and SetEquals answer?", "Is all of a in b; does a hold all of b; do they share at least one item; do they hold exactly the same items. Each gives back true or false."),
        ],
    };

    private static LessonContent SortedDictionaryAndSortedSet() => new()
    {
        LessonId = "3.2.8",
        Concept = """
            A Dictionary and a HashSet keep no order, so every time you print one in order, you copy it into a list and sort it. When the order matters all the time, there's a better tool: a **sorted collection**, a collection that keeps its items in order all the time, so looping over it gives them in order. .NET has two you'll use most. `SortedDictionary<TKey, TValue>` is a dictionary that keeps its entries in order of their keys. `SortedSet<T>` is a set that keeps its items in order.

            **Why you'd want it.** The trader's price list is shown A to Z every time the hero walks in. The arena's scores are shown best first after every fight. The inn hands each new guest the lowest free room. Sorting a copy each time works, but a sorted collection is simply always in order.

            Think of the card index in a library drawer. Each new card is slotted into its place as it arrives, so flicking through from the front always goes A to Z, and nobody ever has to sort the drawer.

            **A dictionary that stays in order:**

            ```
            SortedDictionary<string, int> prices = new()
            {
                ["torch"] = 1,
                ["rope"] = 2,
                ["lantern"] = 8,
            };
            prices["map"] = 5;

            foreach (var (name, price) in prices)
            {
                Console.WriteLine($"{name}: {price} gold");
            }
            ```

            ```text
            lantern: 8 gold
            map: 5 gold
            rope: 2 gold
            torch: 1 gold
            ```

            **Piece by piece:**

            - `SortedDictionary<string, int>` is made and filled exactly like a Dictionary, with `new()` and braces.
            - The entries went in as torch, rope, lantern and then map, but foreach gives them in order of their keys, A to Z. That order is promised, so there's no copy and no Sort.
            - Everything else you know works the same way: `prices["map"]`, Add, ContainsKey, TryGetValue, GetValueOrDefault, Remove, Count, and Keys and Values, which come in key order too.

            **A set that stays in order:**

            ```
            SortedSet<int> rolls = [12, 4, 9, 4, 20];
            Console.WriteLine(string.Join(", ", rolls));
            Console.WriteLine($"Lowest {rolls.Min}, highest {rolls.Max}");
            ```

            ```text
            4, 9, 12, 20
            Lowest 4, highest 20
            ```

            The second 4 isn't kept, just as in a HashSet. Because the order is promised, string.Join can print a sorted set as it is. `Min` and `Max` give the first and last items. Add with its bool, Contains, Remove, Count and the set operations of lesson 3.2.7 all work as they do on a HashSet.

            **Another order.** Numbers go smallest first and strings A to Z, by their own CompareTo; strings follow the culture's order, as Sort() does (lesson 3.1.6). For any other order, hand the constructor a comparer, just as you handed one to Sort:

            ```
            SortedSet<int> scores = new SortedSet<int>(new HighestFirst());

            class HighestFirst : IComparer<int>
            {
                public int Compare(int x, int y) => y.CompareTo(x);
            }
            ```

            `new SortedDictionary<string, int>(StringComparer.Ordinal)` sorts its keys by their characters' numbers, the same on every device.

            **The cost.** Keeping the order isn't free: each Add and each lookup does a little more work than in a Dictionary or a HashSet. Choose a sorted collection when you need the order often. For a report printed once at the end, a Dictionary and one sort is fine.

            **The rules:**

            1. A SortedDictionary works like a Dictionary, but foreach, Keys and Values go in order of the keys.
            2. A SortedSet works like a HashSet, but foreach goes in order, and Min and Max give the first and last items in that order.
            3. The order is the items' own CompareTo, or the comparer you hand the constructor.
            4. A SortedDictionary sorts by its keys, never by its values.
            5. Use a sorted collection when you need the order often; for a rare printout, sort a copy instead.

            **Common mistakes:**

            - Expecting a SortedSet to keep repeats. `[4, 4]` holds one 4: it's still a set.
            - Expecting a SortedDictionary to sort by value. It sorts by key. To show entries by value, sort a list of them with a comparer (lesson 3.2.4).
            - A comparer the wrong way round. `x.CompareTo(y)` in a class called HighestFirst gives lowest first, with no error at all.
            - `prices[0]` on a SortedDictionary<string, int> is **CS1503**, as on a Dictionary. It's in order, but it still has keys, not positions.
            - Choosing one for a list you print once. You pay for keeping the order on every Add, and use the order once.
            """,
        UnderTheHood = """
            **Trees inside.** A Dictionary files its keys by hash code, which is quick but has no order. SortedDictionary and SortedSet keep their items in a tree (lesson 1.14.6) instead: every item has a side for smaller items and a side for bigger ones. To find an item, or the place for a new one, the search starts at the top and goes left or right at each item, leaving about half of what's left behind each time, like BinarySearch in lesson 3.1.5. A million items take about 20 steps. A Dictionary goes straight to the right place, which is why it's quicker when you don't need the order.

            **Kept balanced.** If new items were simply hung on the end of the right branch, numbers added in order would make one long chain. .NET's trees are red-black trees, which rearrange a few links after each Add or Remove so that no path from the top is much longer than any other. Nothing is copied or moved along, as it would be in a list.

            **Where the order comes from.** With no comparer, the tree uses .NET's default comparer for the type, which uses its IComparable<T> (lesson 2.15.5). A key of your own type needs that, or a comparer.

            **SortedList.** .NET has a third one, SortedList<TKey, TValue>, which keeps its keys and values in sorted arrays. It uses less memory and can be read by index, but adding in the middle moves the entries after it along, like List.Insert. It suits a table that's built once and read often.
            """,
        Examples =
        [
            new WorkedExample(
                "A price list that stays in order",
                """
                SortedDictionary<string, int> prices = new()
                {
                    ["torch"] = 1,
                    ["rope"] = 2,
                    ["lantern"] = 8,
                };

                prices["map"] = 5;
                prices.Remove("torch");
                prices["rope"] = 3;

                Console.WriteLine($"{prices.Count} wares:");
                foreach (var (name, price) in prices)
                {
                    Console.WriteLine($"  {name}: {price} gold");
                }
                """,
                """
                This prints:

                ```text
                3 wares:
                  lantern: 8 gold
                  map: 5 gold
                  rope: 3 gold
                ```

                The map is added, the torch sells out and the rope's price goes up, exactly as with a Dictionary. However the entries come and go, foreach gives them A to Z. The deconstruction from lesson 3.2.4 works here too.

                **Try this:** add `prices["arrows"] = 1;`. Arrows come first, without anything being sorted.
                """),
            new WorkedExample(
                "Rolls in order",
                """
                SortedSet<int> rolls = [];
                int[] thrown = [9, 3, 14, 3, 20, 9];

                foreach (int roll in thrown)
                {
                    if (!rolls.Add(roll))
                    {
                        Console.WriteLine($"{roll} again");
                    }
                }

                Console.WriteLine($"Different rolls: {string.Join(", ", rolls)}");
                Console.WriteLine($"Lowest {rolls.Min}, highest {rolls.Max}");
                """,
                """
                This prints:

                ```text
                3 again
                9 again
                Different rolls: 3, 9, 14, 20
                Lowest 3, highest 20
                ```

                Add gives back false for a roll that's already there, just as a HashSet's does, so the second 3 and the second 9 are reported and not kept. The rest are printed lowest first, whatever order they were thrown in.

                **Try this:** change the first roll to 1. The set starts with 1, and Min says 1.
                """),
            new WorkedExample(
                "The next festival",
                """
                SortedDictionary<int, string> calendar = new()
                {
                    [30] = "Harvest fair",
                    [12] = "Market day",
                    [21] = "Lantern night",
                };

                int today = 15;
                foreach (var (day, festival) in calendar)
                {
                    if (day >= today)
                    {
                        Console.WriteLine($"Next: {festival}, on day {day}.");
                        break;
                    }
                }
                """,
                """
                This prints `Next: Lantern night, on day 21.`

                The keys are days, so foreach visits the festivals in date order: 12, then 21, then 30. Day 12 has passed, and day 21 is the first that hasn't, so the loop prints it and stops. The break is only safe because the order is promised: in a plain Dictionary, the first match found might not be the soonest.

                **Try this:** set today to 25. The next festival is the Harvest fair, on day 30.
                """),
            new WorkedExample(
                "Highest first",
                """
                SortedSet<int> scores = new SortedSet<int>(new HighestFirst());
                scores.Add(340);
                scores.Add(610);
                scores.Add(180);

                Console.WriteLine(string.Join(", ", scores));
                Console.WriteLine($"First in order: {scores.Min}");

                class HighestFirst : IComparer<int>
                {
                    public int Compare(int x, int y) => y.CompareTo(x);
                }
                """,
                """
                This prints `610, 340, 180` and then `First in order: 610`.

                HighestFirst compares y with x, the other way round, as in lesson 3.1.6, and the set keeps its items in the comparer's order. Min means the first item in the set's own order, so here it's the highest score. Read it as "first", not "smallest".

                **Try this:** change the comparer to `x.CompareTo(y)`. The scores print lowest first, and Min becomes 180.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                SortedSet<int> rolls = [5, 2, 9, 2];
                Console.WriteLine(string.Join(", ", rolls));
                """,
                "What does this print?",
                ["2, 5, 9", "5, 2, 9, 2", "2, 2, 5, 9", "5, 2, 9"],
                0,
                "A SortedSet keeps one of each, in order, so the second 2 isn't kept and the rest come out lowest first."),
            new PredictQuestion(
                """
                SortedDictionary<string, int> foes = [];
                foes["wolf"] = 40;
                foes["bat"] = 12;
                foes["ogre"] = 90;
                Console.WriteLine(string.Join(", ", foes.Keys));
                """,
                "What does this print?",
                ["bat, ogre, wolf", "wolf, bat, ogre", "12, 40, 90", "wolf, ogre, bat"],
                0,
                "Keys come in key order, A to Z, whatever order the entries went in. The values aren't printed at all."),
            new PredictQuestion(
                """
                SortedSet<int> levels = [7, 3, 12];
                levels.Add(1);
                levels.Add(7);
                Console.WriteLine($"{levels.Min} {levels.Max} {levels.Count}");
                """,
                "What does this print?",
                ["1 12 4", "7 1 5", "1 12 5", "3 12 4"],
                0,
                "The 1 goes in at the front, so it's the Min, and 12 is the Max. The second 7 is already there, so Count is 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.8.e1",
                Tier = ExerciseTier.Core,
                Title = "A price list in order",
                Prompt = """
                    Write a program that keeps the trader's prices in a `SortedDictionary<string, int>`, filled in this order: `wolf pelt` 4, `arrows` 1, `moss salve` 6 and `iron ore` 6. Print every entry with foreach, with no sorting of your own:

                    ```text
                    arrows: 1 gold
                    iron ore: 6 gold
                    moss salve: 6 gold
                    wolf pelt: 4 gold
                    ```
                    """,
                ExpectedOutput = "arrows: 1 gold\niron ore: 6 gold\nmoss salve: 6 gold\nwolf pelt: 4 gold",
                MustContain = ["SortedDictionary<string, int>", "foreach"],
                MustNotContain = [".Sort("],
                Hint = "Make it with new() and braces, the way you'd fill a Dictionary. foreach (var (name, price) in prices) visits the entries A to Z.",
                Solution = """
                    SortedDictionary<string, int> prices = new()
                    {
                        ["wolf pelt"] = 4,
                        ["arrows"] = 1,
                        ["moss salve"] = 6,
                        ["iron ore"] = 6,
                    };

                    foreach (var (name, price) in prices)
                    {
                        Console.WriteLine($"{name}: {price} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.8.e2",
                Tier = ExerciseTier.Core,
                Title = "No more sorting",
                Prompt = """
                    This program keeps the party in a Dictionary, so it copies and sorts the names every time it prints them. Change party to a SortedDictionary and loop over it directly, with no list and no Sort. It should still print:

                    ```text
                    Ayla, level 9
                    Bram, level 7
                    Cole, level 5
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> party = new()
                    {
                        ["Cole"] = 5,
                        ["Ayla"] = 9,
                        ["Bram"] = 7,
                    };

                    List<string> names = new List<string>(party.Keys);
                    names.Sort();
                    foreach (string name in names)
                    {
                        Console.WriteLine($"{name}, level {party[name]}");
                    }
                    """,
                ExpectedOutput = "Ayla, level 9\nBram, level 7\nCole, level 5",
                MustContain = ["SortedDictionary<string, int>"],
                MustNotContain = [".Sort(", "List<"],
                Hint = "Only the type on the first line changes, then the loop: foreach (var (name, level) in party) gives the names A to Z already.",
                Solution = """
                    SortedDictionary<string, int> party = new()
                    {
                        ["Cole"] = 5,
                        ["Ayla"] = 9,
                        ["Bram"] = 7,
                    };

                    foreach (var (name, level) in party)
                    {
                        Console.WriteLine($"{name}, level {level}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Damage rolls",
                Prompt = """
                    Write a program that puts the damage rolls 14, 7, 22, 7 and 9 into a `SortedSet<int>`, then prints them in order with string.Join, the lowest and highest with Min and Max, and how many different rolls there were:

                    ```text
                    Rolls: 7, 9, 14, 22
                    Lowest: 7
                    Highest: 22
                    Different rolls: 4
                    ```
                    """,
                ExpectedOutput = "Rolls: 7, 9, 14, 22\nLowest: 7\nHighest: 22\nDifferent rolls: 4",
                MustContain = ["SortedSet<int>", ".Min", ".Max"],
                MustNotContain = ["7, 9, 14"],
                Hint = "SortedSet<int> rolls = [14, 7, 22, 7, 9]; keeps one 7, in order. Min, Max and Count are properties, with no brackets.",
                Solution = """
                    SortedSet<int> rolls = [14, 7, 22, 7, 9];
                    Console.WriteLine($"Rolls: {string.Join(", ", rolls)}");
                    Console.WriteLine($"Lowest: {rolls.Min}");
                    Console.WriteLine($"Highest: {rolls.Max}");
                    Console.WriteLine($"Different rolls: {rolls.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.8.e4",
                Tier = ExerciseTier.Core,
                Title = "The map fills in",
                Prompt = """
                    The hero discovers places in this order: `Millbrook`, `Ashford`, `Greywater`, and `Ashford` again. Write a program that keeps the places found in a `SortedSet<string>`. After each new place, print the map A to Z; for a place already on it, say so:

                    ```text
                    Map: Millbrook
                    Map: Ashford, Millbrook
                    Map: Ashford, Greywater, Millbrook
                    You know Ashford already.
                    ```
                    """,
                ExpectedOutput = "Map: Millbrook\nMap: Ashford, Millbrook\nMap: Ashford, Greywater, Millbrook\nYou know Ashford already.",
                MustContain = ["SortedSet<string>", ".Add("],
                MustNotContain = ["Ashford, Greywater", "Ashford, Millbrook"],
                Hint = "Loop over an array of the places. Add gives back false when a place is already in the set; when it gives back true, print the whole set with string.Join, which is in order already.",
                Solution = """
                    SortedSet<string> map = [];
                    string[] discovered = ["Millbrook", "Ashford", "Greywater", "Ashford"];

                    foreach (string place in discovered)
                    {
                        if (map.Add(place))
                        {
                            Console.WriteLine($"Map: {string.Join(", ", map)}");
                        }
                        else
                        {
                            Console.WriteLine($"You know {place} already.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: titles by level",
                Prompt = """
                    Without looking back, write a program that keeps the hero's titles in a `SortedDictionary<int, string>` from the level each starts at, filled in this order: 10 `Veteran`, 1 `Novice`, 20 `Champion`, 5 `Journeyman`. Print them in level order. Then work out the title for a hero at level 12: the title of the highest level that isn't above 12. Because the levels come in order, the loop can stop at the first one that's too high:

                    ```text
                    Level 1: Novice
                    Level 5: Journeyman
                    Level 10: Veteran
                    Level 20: Champion
                    At level 12 you are a Veteran.
                    ```
                    """,
                ExpectedOutput = "Level 1: Novice\nLevel 5: Journeyman\nLevel 10: Veteran\nLevel 20: Champion\nAt level 12 you are a Veteran.",
                MustContain = ["SortedDictionary<int, string>"],
                MustNotContain = ["you are a Veteran"],
                Hint = "In a second foreach over the titles, break as soon as a level is above 12; until then, keep each title in a variable, so it ends up holding the last one that fitted.",
                Solution = """
                    SortedDictionary<int, string> titles = new()
                    {
                        [10] = "Veteran",
                        [1] = "Novice",
                        [20] = "Champion",
                        [5] = "Journeyman",
                    };

                    foreach (var (level, title) in titles)
                    {
                        Console.WriteLine($"Level {level}: {title}");
                    }

                    int heroLevel = 12;
                    string current = "";
                    foreach (var (level, title) in titles)
                    {
                        if (level > heroLevel)
                        {
                            break;
                        }

                        current = title;
                    }

                    Console.WriteLine($"At level {heroLevel} you are a {current}.");
                    """,
            },
            new Exercise
            {
                Id = "3.2.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The top three",
                Prompt = """
                    The arena's scores today were 340, 520, 180, 610 and 450. Write a program that adds them to a `SortedSet<int>` made with a comparer of your own, `HighestFirst`, so the best score comes first. Then print the top three, numbered, and stop:

                    ```text
                    1. 610
                    2. 520
                    3. 450
                    ```
                    """,
                ExpectedOutput = "1. 610\n2. 520\n3. 450",
                MustContain = ["SortedSet<int>", "IComparer<int>"],
                MustNotContain = ["1. 610"],
                Hint = "HighestFirst's Compare gives back y.CompareTo(x). Pass new HighestFirst() to the set's constructor, Add each score, then foreach with a place counter, and break once you've printed place 3.",
                Solution = """
                    SortedSet<int> scores = new SortedSet<int>(new HighestFirst());
                    int[] results = [340, 520, 180, 610, 450];
                    foreach (int result in results)
                    {
                        scores.Add(result);
                    }

                    int place = 1;
                    foreach (int score in scores)
                    {
                        Console.WriteLine($"{place}. {score}");
                        if (place == 3)
                        {
                            break;
                        }

                        place++;
                    }

                    class HighestFirst : IComparer<int>
                    {
                        public int Compare(int x, int y) => y.CompareTo(x);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A tally that's always in order",
                Prompt = """
                    The loot from a cave is `pelt`, `fang`, `pelt`, `coin`, `pelt` and `fang`. Write a program that keeps a tally of it in a `SortedDictionary<string, int>`, with the counting pattern of lesson 3.2.5, then prints it with foreach, with no sorting of your own:

                    ```text
                    coin x1
                    fang x2
                    pelt x3
                    ```
                    """,
                ExpectedOutput = "coin x1\nfang x2\npelt x3",
                MustContain = ["SortedDictionary<string, int>", "GetValueOrDefault("],
                MustNotContain = [".Sort(", "pelt x3"],
                Hint = "counts[item] = counts.GetValueOrDefault(item) + 1; works on a SortedDictionary just as on a Dictionary. Then foreach (var (item, count) in counts) comes out A to Z.",
                Solution = """
                    string[] loot = ["pelt", "fang", "pelt", "coin", "pelt", "fang"];
                    SortedDictionary<string, int> counts = [];

                    foreach (string item in loot)
                    {
                        counts[item] = counts.GetValueOrDefault(item) + 1;
                    }

                    foreach (var (item, count) in counts)
                    {
                        Console.WriteLine($"{item} x{count}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rooms at the inn",
                Prompt = """
                    The inn has rooms 1 to 4, and always gives a new guest the lowest free room. Write a program that keeps the free rooms in a `SortedSet<int>` and the guests in a `Dictionary<string, int>` from name to room. It asks `Command?` again and again:

                    - `in NAME`: if the guest already has a room, say which; if no room is free, say the inn is full; otherwise give them the lowest free room (Min) and take it out of the free rooms.
                    - `out NAME`: the guest leaves, and their room is free again. If there's no such guest, say so.
                    - `rooms`: list the free rooms in order, or `none`.
                    - `done` (or no more input): stop, and say how many guests are staying.
                    - Anything else: say what to try.

                    If the player types `in Ayla`, `in Bram`, `in Cole`, `out Ayla`, `out Ayla`, `in Wren`, `in Bram`, `rooms`, `in Dara`, `in Ayla`, `rooms`, `dance` and `done`, it prints:

                    ```text
                    Command?
                    Ayla takes room 1.
                    Command?
                    Bram takes room 2.
                    Command?
                    Cole takes room 3.
                    Command?
                    Ayla leaves room 1.
                    Command?
                    There's no Ayla here.
                    Command?
                    Wren takes room 1.
                    Command?
                    Bram already has room 2.
                    Command?
                    Free rooms: 4
                    Command?
                    Dara takes room 4.
                    Command?
                    The inn is full.
                    Command?
                    Free rooms: none
                    Command?
                    Try in NAME, out NAME, rooms or done.
                    Command?
                    4 guests sleep at the inn tonight.
                    ```
                    """,
                ExpectedOutput = "Command?\nAyla takes room 1.\nCommand?\nBram takes room 2.\nCommand?\nCole takes room 3.\nCommand?\nAyla leaves room 1.\nCommand?\nThere's no Ayla here.\nCommand?\nWren takes room 1.\nCommand?\nBram already has room 2.\nCommand?\nFree rooms: 4\nCommand?\nDara takes room 4.\nCommand?\nThe inn is full.\nCommand?\nFree rooms: none\nCommand?\nTry in NAME, out NAME, rooms or done.\nCommand?\n4 guests sleep at the inn tonight.",
                Input = ["in Ayla", "in Bram", "in Cole", "out Ayla", "out Ayla", "in Wren", "in Bram", "rooms", "in Dara", "in Ayla", "rooms", "dance", "done"],
                MustContain = ["SortedSet<int>", ".Min", "Console.ReadLine()"],
                MustNotContain = ["takes room 1"],
                Hint = "Start with SortedSet<int> free = [1, 2, 3, 4];. Checking in takes free.Min, removes it from free and stores it for the guest; checking out uses guests.Remove(name, out int room) and adds the room back to free. A set in order can go straight into string.Join.",
                Solution = """
                    SortedSet<int> free = [1, 2, 3, 4];
                    Dictionary<string, int> guests = [];

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        if (line.StartsWith("in "))
                        {
                            CheckIn(line.Substring(3));
                        }
                        else if (line.StartsWith("out "))
                        {
                            CheckOut(line.Substring(4));
                        }
                        else if (line == "rooms")
                        {
                            string list = free.Count == 0 ? "none" : string.Join(", ", free);
                            Console.WriteLine($"Free rooms: {list}");
                        }
                        else
                        {
                            Console.WriteLine("Try in NAME, out NAME, rooms or done.");
                        }
                    }

                    Console.WriteLine($"{guests.Count} guests sleep at the inn tonight.");

                    void CheckIn(string name)
                    {
                        if (guests.TryGetValue(name, out int room))
                        {
                            Console.WriteLine($"{name} already has room {room}.");
                        }
                        else if (free.Count == 0)
                        {
                            Console.WriteLine("The inn is full.");
                        }
                        else
                        {
                            int lowest = free.Min;
                            free.Remove(lowest);
                            guests[name] = lowest;
                            Console.WriteLine($"{name} takes room {lowest}.");
                        }
                    }

                    void CheckOut(string name)
                    {
                        if (guests.Remove(name, out int room))
                        {
                            free.Add(room);
                            Console.WriteLine($"{name} leaves room {room}.");
                        }
                        else
                        {
                            Console.WriteLine($"There's no {name} here.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.8.d1",
                Prompt = """
                    The leaderboard should show the highest score first, but it prints the lowest first. There's no error: the comparer gives its answer the wrong way round. Fix it so it prints:

                    ```text
                    Ayla: 610
                    Cole: 450
                    Bram: 340
                    ```
                    """,
                BrokenCode = """
                    SortedDictionary<int, string> board = new SortedDictionary<int, string>(new HighestFirst());
                    board[340] = "Bram";
                    board[610] = "Ayla";
                    board[450] = "Cole";

                    foreach (var (score, name) in board)
                    {
                        Console.WriteLine($"{name}: {score}");
                    }

                    class HighestFirst : IComparer<int>
                    {
                        public int Compare(int x, int y) => x.CompareTo(y);
                    }
                    """,
                ExpectedOutput = "Ayla: 610\nCole: 450\nBram: 340",
                Hint = "x.CompareTo(y) is the usual order, smallest first. For highest first, compare the other way round, as in lesson 3.1.6.",
                Solution = """
                    SortedDictionary<int, string> board = new SortedDictionary<int, string>(new HighestFirst());
                    board[340] = "Bram";
                    board[610] = "Ayla";
                    board[450] = "Cole";

                    foreach (var (score, name) in board)
                    {
                        Console.WriteLine($"{name}: {score}");
                    }

                    class HighestFirst : IComparer<int>
                    {
                        public int Compare(int x, int y) => y.CompareTo(x);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a foreach over a SortedDictionary<string, int> give you?",
                null,
                ["Its entries in order of their keys, A to Z", "Its entries in the order they were added", "Its entries in order of their values", "Its entries in no particular order"],
                0,
                "A sorted collection keeps its items in order all the time, and a SortedDictionary's order is the order of its keys."),
            new QuizQuestion(
                "What does this print?",
                """
                SortedSet<int> rolls = [6, 2, 6, 4];
                Console.WriteLine(rolls.Count);
                """,
                ["3", "4", "2", "6"],
                0,
                "A SortedSet is still a set, so the second 6 isn't kept. It holds 2, 4 and 6."),
            new QuizQuestion(
                "When is a plain Dictionary, sorted when you print it, a better choice than a SortedDictionary?",
                null,
                ["When you only need the order now and then, such as for one report at the end", "Never: a SortedDictionary is always better", "Whenever the keys are strings", "When you need the entries in order every turn"],
                0,
                "Keeping the order costs a little on every Add and lookup. If you rarely need it, sorting a copy once is cheaper."),
            new QuizQuestion(
                "Why is a SortedDictionary<int, string> from score to hero a risky leaderboard?",
                null,
                ["Keys are unique, so a second hero with the same score replaces the first", "It sorts by the heroes' names, not their scores", "It can't hold more than ten entries", "int keys can't be sorted"],
                0,
                "board[450] = \"Wren\" replaces whoever already had 450. Sorted or not, a dictionary's keys appear only once."),
            new QuizQuestion(
                "HighestFirst is an IComparer<int> that puts the highest number first. Which line makes a SortedSet<int> in that order?",
                null,
                ["new SortedSet<int>(new HighestFirst())", "new SortedSet<int>(HighestFirst)", "new HighestFirst(new SortedSet<int>())", "new SortedSet<HighestFirst>()"],
                0,
                "The constructor takes a comparer object, so make one with new, just as Sort took one in lesson 3.1.6."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.8.c1", "What is a sorted collection?", "A collection that keeps its items in order all the time, so looping over it gives them in order, such as SortedDictionary and SortedSet."),
            new RecapCard("3.2.8.c2", "What order does a SortedDictionary keep?", "The order of its keys: their own CompareTo, or the comparer given to its constructor. Never the order of its values."),
            new RecapCard("3.2.8.c3", "What do a SortedSet's Min and Max give?", "The first and last items in the set's order: for numbers in their usual order, the lowest and the highest."),
            new RecapCard("3.2.8.c4", "When should you choose a sorted collection over a Dictionary or HashSet?", "When you need the items in order often. Each Add and lookup costs a little more, so for a rare printout, sort a copy instead."),
        ],
    };

    private static LessonContent YourOwnKeysAndComparers() => new()
    {
        LessonId = "3.2.9",
        Concept = """
            Every key so far has been a string or an int. A key can be any type, and so can an item in a set, as long as the dictionary can tell when two values are the same. It does that with the hash codes and Equals of unit 2.15: the hash code says where to look, and Equals has the final word. Some types already do this the way you'd want. For the rest, you either give the type its own Equals and GetHashCode, or you hand the dictionary an **equality comparer**: an object that says whether two values count as the same and gives their hash codes.

            **Why you'd want it.** Emberfall's map finds a square by its position, a pair of numbers. A trap list finds a trap by its row and column. And when the player types ROPE, the trader should hand over the rope, not say she's never heard of it.

            Think of the clerk at the inn's front desk. Left to herself, she matches guests by exactly how their name is written in the book. Hand her a note saying "Ayla, AYLA and ayla are the same guest", and she matches them that way instead. The book hasn't changed. The note is the comparer.

            **Tuples as keys:**

            ```
            Dictionary<(int X, int Y), string> map = new()
            {
                [(0, 0)] = "the gate",
                [(1, 0)] = "the well",
                [(1, 1)] = "the forge",
            };

            Console.WriteLine(map[(1, 0)]);
            Console.WriteLine(map.ContainsKey((2, 5)));
            ```

            ```text
            the well
            False
            ```

            **Piece by piece:**

            - `(int X, int Y)` is a tuple type (lesson 1.16.5), used as the key type. Each key is one pair of numbers.
            - `map[(1, 0)]` makes a new tuple and looks it up. It isn't the tuple that was stored, but tuples have value equality: two tuples with the same values are equal and have the same hash code. So the well is found.
            - `map.ContainsKey((2, 5))` needs two pairs of brackets: one for the method, and one for the tuple.

            **Records as keys.** Records have value equality too (lesson 2.12.4), so `record Spot(int Row, int Col)` works as a key straight away: `traps[new Spot(2, 3)]` finds the trap stored with another `new Spot(2, 3)`. Strings and numbers work the same way.

            **Classes as keys.** A class starts with reference equality. Look up a new object with the same data, and nothing is found: ContainsKey says False, and the indexer stops with a KeyNotFoundException. Give the class Equals and GetHashCode, as in lesson 2.15.2, or make it a record.

            **Ignoring capitals.** .NET has ready-made equality comparers for strings. Pass one to the constructor, and the braces still follow:

            ```
            Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase)
            {
                ["Rope"] = 2,
                ["Lantern"] = 8,
            };

            Console.WriteLine(prices["ROPE"]);
            ```

            This prints 2: "Rope", "rope" and "ROPE" are now one key. Sets take one the same way: `HashSet<string> party = new(StringComparer.OrdinalIgnoreCase);`, or `new HashSet<string>(names, StringComparer.OrdinalIgnoreCase)` to start from an array.

            **Your own equality comparer.** For any other idea of "the same", write a class that implements `IEqualityComparer<T>`, a generic interface from .NET with two methods:

            ```
            class ItemByName : IEqualityComparer<Item>
            {
                public bool Equals(Item? x, Item? y)
                {
                    if (x is null || y is null)
                    {
                        return x is null && y is null;
                    }

                    return string.Equals(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
                }

                public int GetHashCode(Item obj) => StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Name);
            }
            ```

            Equals deals with null first, as Compare did in lesson 3.1.6, then compares the names, ignoring capitals. GetHashCode must agree with it: names that differ only in capitals must get the same hash code, so it asks StringComparer.OrdinalIgnoreCase for one. Then `HashSet<Item> shelf = new(new ItemByName());` makes a set that holds one item of each name.

            **The rules:**

            1. A key, or a set item, needs Equals and a hash code that agree: equal values, equal hash codes.
            2. Strings, numbers, tuples and records already have them.
            3. A class needs Equals and GetHashCode of its own, or only the very same object matches.
            4. For another idea of "the same", pass an equality comparer to the constructor. It stays for the dictionary's whole life.
            5. Never change a key once it's in. Lesson 3.2.10 shows why.

            **Common mistakes:**

            - A class as a key, with no Equals or GetHashCode. Every lookup with a new object fails.
            - Equals without GetHashCode: warning **CS0659**. Equal objects get unrelated hash codes, so lookups almost always look in the wrong place.
            - A comparer whose GetHashCode uses something its Equals ignores, such as `obj.Name.GetHashCode()` when Equals ignores capitals. "Rope" and "ROPE" almost always get different hash codes, so the set never even compares them.
            - `public bool Equals(Item x, Item y)`, without the question marks: warning **CS8767**, because the parameters don't match the interface's.
            """,
        UnderTheHood = """
            **The comparer you didn't choose.** A dictionary made without an equality comparer uses `EqualityComparer<TKey>.Default`, from lesson 2.13.10. That uses the key type's IEquatable<T> if it has one (lesson 2.15.3), as strings, numbers, records and tuples do, and otherwise the Equals every object has. The `Comparer` property gives back whichever comparer a dictionary or set is using.

            **How records and tuples get their hash codes.** The GetHashCode the compiler writes for a record combines the hash codes of all its data, so two records with the same data always get the same hash code. A tuple does the same with its elements. Element names such as X and Y aren't part of it: `(X: 1, Y: 0)` and `(1, 0)` are equal.

            **One object, two jobs.** StringComparer is both an IComparer<string>, which puts strings in order (lesson 3.1.6), and an IEqualityComparer<string>, which says whether two strings match. So `StringComparer.Ordinal` can sort a list and also be a dictionary's comparer. OrdinalIgnoreCase calls "rope" and "ROPE" equal, and gives them the same hash code too.

            **Getting the proper name back.** A lookup with "ROPE" finds the value, but doesn't tell you the key was written "Rope". When you need the proper name, keep it in the value as well, such as in a record with a Name. The project in lesson 3.2.11 does exactly that.
            """,
        Examples =
        [
            new WorkedExample(
                "A map with (x, y) keys",
                """
                Dictionary<(int X, int Y), string> map = new()
                {
                    [(0, 0)] = "the gate",
                    [(1, 0)] = "the well",
                    [(1, 1)] = "the forge",
                };

                (int X, int Y) hero = (0, 0);
                Console.WriteLine($"You stand at {map[hero]}.");

                hero = (hero.X + 1, hero.Y);
                Console.WriteLine($"East: {map[hero]}.");

                hero = (hero.X, hero.Y + 1);
                Console.WriteLine($"North: {map[hero]}.");

                (int X, int Y) next = (hero.X + 1, hero.Y);
                if (map.TryGetValue(next, out string? place))
                {
                    Console.WriteLine($"Further east: {place}.");
                }
                else
                {
                    Console.WriteLine($"Nothing is mapped at ({next.X}, {next.Y}).");
                }
                """,
                """
                This prints:

                ```text
                You stand at the gate.
                East: the well.
                North: the forge.
                Nothing is mapped at (2, 1).
                ```

                The hero's position is a tuple of the same type as the keys, so it can be used to look up a square directly. Each move makes a new tuple, and each lookup finds the stored one because tuples compare their values. TryGetValue works with a tuple key exactly as it does with a string: (2, 1) isn't in the map, so it says false.

                **Try this:** add `[(2, 1)] = "the mill",` to the map. The last line becomes `Further east: the mill.`
                """),
            new WorkedExample(
                "Names in any capitals",
                """
                Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase)
                {
                    ["Rope"] = 2,
                    ["Lantern"] = 8,
                };

                string[] typed = ["rope", "LANTERN", "Lantern", "saddle"];
                foreach (string name in typed)
                {
                    if (prices.TryGetValue(name, out int price))
                    {
                        Console.WriteLine($"{name}: {price} gold");
                    }
                    else
                    {
                        Console.WriteLine($"{name}: not for sale");
                    }
                }

                HashSet<string> party = new(StringComparer.OrdinalIgnoreCase);
                Console.WriteLine(party.Add("Ayla"));
                Console.WriteLine(party.Add("AYLA"));
                Console.WriteLine(party.Count);
                """,
                """
                This prints:

                ```text
                rope: 2 gold
                LANTERN: 8 gold
                Lantern: 8 gold
                saddle: not for sale
                True
                False
                1
                ```

                The dictionary was made with StringComparer.OrdinalIgnoreCase, so however the player writes rope or lantern, it's the same key. Saddle isn't there in any capitals. The set uses the same comparer, so AYLA counts as Ayla: the second Add gives back false and the set still holds one name.

                **Try this:** take `StringComparer.OrdinalIgnoreCase` out of the dictionary's brackets, leaving `new()`. Now only `Lantern` is found: capitals count again.
                """),
            new WorkedExample(
                "Your own equality comparer",
                """
                HashSet<Item> shelf = new(new ItemByName());
                Console.WriteLine(shelf.Add(new Item("Rope", 2)));
                Console.WriteLine(shelf.Add(new Item("Lantern", 8)));
                Console.WriteLine(shelf.Add(new Item("ROPE", 3)));
                Console.WriteLine($"{shelf.Count} kinds of item");
                Console.WriteLine(shelf.Contains(new Item("lantern", 0)));

                record Item(string Name, int Price);

                class ItemByName : IEqualityComparer<Item>
                {
                    public bool Equals(Item? x, Item? y)
                    {
                        if (x is null || y is null)
                        {
                            return x is null && y is null;
                        }

                        return string.Equals(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
                    }

                    public int GetHashCode(Item obj) => StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Name);
                }
                """,
                """
                This prints:

                ```text
                True
                True
                False
                2 kinds of item
                True
                ```

                The set is made with an ItemByName, so it decides "the same item" by name alone, ignoring capitals and price. The ROPE at 3 gold counts as the Rope already there, so Add gives back false. Looking for a lantern at 0 gold finds the Lantern at 8, because only the names are compared.

                Items are records, which already have value equality: a Rope at 2 gold equals only another Rope at 2 gold. The comparer replaces that rule for this one set.

                **Try this:** make the set with `new()` instead, so it uses the records' own equality. All three Adds give back true, it holds 3 kinds of item, and the lantern at 0 gold isn't found.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Dictionary<Rune, string> spells = [];
                spells[new Rune("Frost")] = "Ice lance";
                Console.WriteLine(spells.ContainsKey(new Rune("Frost")));

                class Rune(string element)
                {
                    public string Element { get; } = element;
                }
                """,
                "What does this print?",
                ["False", "True", "Ice lance", "It stops with a KeyNotFoundException"],
                0,
                "Rune is a class with no Equals or GetHashCode of its own, so two runes are equal only if they're the very same object. The new Frost rune is a different object, so ContainsKey says False. It doesn't stop: only the indexer throws for a missing key."),
            new PredictQuestion(
                """
                Dictionary<Spot, string> traps = [];
                traps[new Spot(2, 3)] = "a pit";
                Console.WriteLine(traps.ContainsKey(new Spot(2, 3)));

                record Spot(int Row, int Col);
                """,
                "What does this print?",
                ["True", "False", "a pit", "Error: a record can't be a dictionary key"],
                0,
                "Records have value equality and a matching hash code, so a new Spot(2, 3) equals the one stored and goes straight to it."),
            new PredictQuestion(
                """
                HashSet<string> names = new(StringComparer.OrdinalIgnoreCase);
                names.Add("Rope");
                names.Add("ROPE");
                names.Add("rope ");
                Console.WriteLine(names.Count);
                """,
                "What does this print?",
                ["2", "1", "3", "0"],
                0,
                "OrdinalIgnoreCase ignores capitals, so ROPE is the Rope already there. But it doesn't ignore anything else: \"rope \" has a space on the end, which makes it a different string."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.9.e1",
                Tier = ExerciseTier.Core,
                Title = "A map with (x, y) keys",
                Prompt = """
                    Write a program with a `Dictionary<(int X, int Y), string>` called `map`: (0, 0) is `the gate`, (0, 1) is `the chapel` and (1, 1) is `the graveyard`. Print the place at (0, 1), the place at (1, 1), and whether anything is mapped at (5, 5), with ContainsKey:

                    ```text
                    (0, 1): the chapel
                    (1, 1): the graveyard
                    Anything at (5, 5)? False
                    ```
                    """,
                ExpectedOutput = "(0, 1): the chapel\n(1, 1): the graveyard\nAnything at (5, 5)? False",
                MustContain = ["Dictionary<(int X, int Y), string>", "map[(0, 1)]", ".ContainsKey("],
                MustNotContain = [": the chapel", ": the graveyard", "? False"],
                Hint = "Each line in the braces is a tuple in square brackets: [(0, 1)] = \"the chapel\",. Look one up with map[(0, 1)], and check with map.ContainsKey((5, 5)), with two pairs of brackets.",
                Solution = """
                    Dictionary<(int X, int Y), string> map = new()
                    {
                        [(0, 0)] = "the gate",
                        [(0, 1)] = "the chapel",
                        [(1, 1)] = "the graveyard",
                    };

                    Console.WriteLine($"(0, 1): {map[(0, 1)]}");
                    Console.WriteLine($"(1, 1): {map[(1, 1)]}");
                    Console.WriteLine($"Anything at (5, 5)? {map.ContainsKey((5, 5))}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Any capitals will do",
                Prompt = """
                    Write a program with a price list that ignores capitals: Rope costs 2, Lantern 8 and Moss salve 6. Ask `What do you want? (done to stop)` again and again until the player types `done`. For a good she sells, print its name as typed with its price; otherwise say she doesn't sell it.

                    If the player types `ROPE`, `moss SALVE`, `saddle` and then `done`, it prints:

                    ```text
                    What do you want? (done to stop)
                    ROPE: 2 gold
                    What do you want? (done to stop)
                    moss SALVE: 6 gold
                    What do you want? (done to stop)
                    She doesn't sell saddle.
                    What do you want? (done to stop)
                    ```
                    """,
                ExpectedOutput = "What do you want? (done to stop)\nROPE: 2 gold\nWhat do you want? (done to stop)\nmoss SALVE: 6 gold\nWhat do you want? (done to stop)\nShe doesn't sell saddle.\nWhat do you want? (done to stop)",
                Input = ["ROPE", "moss SALVE", "saddle", "done"],
                MustContain = ["StringComparer.OrdinalIgnoreCase", "TryGetValue("],
                MustNotContain = ["ToLower", "ToUpper"],
                Hint = "Make the dictionary with new(StringComparer.OrdinalIgnoreCase) and the prices in braces after it. Then the loop is the same as any shop: read with ?? \"done\", break on done, and TryGetValue the rest.",
                Solution = """
                    Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 2,
                        ["Lantern"] = 8,
                        ["Moss salve"] = 6,
                    };

                    while (true)
                    {
                        Console.WriteLine("What do you want? (done to stop)");
                        string name = Console.ReadLine() ?? "done";
                        if (name == "done")
                        {
                            break;
                        }

                        if (prices.TryGetValue(name, out int price))
                        {
                            Console.WriteLine($"{name}: {price} gold");
                        }
                        else
                        {
                            Console.WriteLine($"She doesn't sell {name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.9.e3",
                Tier = ExerciseTier.Core,
                Title = "The key that fits",
                Prompt = """
                    Each door opens to a key of a certain metal with a certain number of teeth. This program should find the door an iron key with 3 teeth opens, but it says `Opens a door: False`, and its last line stops it with a KeyNotFoundException. KeyShape is a class, so a new key with the same metal and teeth isn't equal to the one stored. Make KeyShape a positional record instead, so it prints:

                    ```text
                    Opens a door: True
                    A copper key opens a door: False
                    It opens the cellar door.
                    ```
                    """,
                StarterCode = """
                    Dictionary<KeyShape, string> doors = [];
                    doors[new KeyShape("Iron", 3)] = "the cellar door";
                    doors[new KeyShape("Brass", 5)] = "the tower door";

                    KeyShape found = new KeyShape("Iron", 3);
                    Console.WriteLine($"Opens a door: {doors.ContainsKey(found)}");
                    Console.WriteLine($"A copper key opens a door: {doors.ContainsKey(new KeyShape("Copper", 3))}");
                    Console.WriteLine($"It opens {doors[found]}.");

                    class KeyShape(string metal, int teeth)
                    {
                        public string Metal { get; } = metal;
                        public int Teeth { get; } = teeth;
                    }
                    """,
                ExpectedOutput = "Opens a door: True\nA copper key opens a door: False\nIt opens the cellar door.",
                MustContain = ["record KeyShape("],
                Hint = "Only the type at the bottom changes. A positional record (lesson 2.12.2) gets Metal and Teeth, value equality and a matching GetHashCode in one line.",
                Solution = """
                    Dictionary<KeyShape, string> doors = [];
                    doors[new KeyShape("Iron", 3)] = "the cellar door";
                    doors[new KeyShape("Brass", 5)] = "the tower door";

                    KeyShape found = new KeyShape("Iron", 3);
                    Console.WriteLine($"Opens a door: {doors.ContainsKey(found)}");
                    Console.WriteLine($"A copper key opens a door: {doors.ContainsKey(new KeyShape("Copper", 3))}");
                    Console.WriteLine($"It opens {doors[found]}.");

                    record KeyShape(string Metal, int Teeth);
                    """,
            },
            new Exercise
            {
                Id = "3.2.9.e4",
                Tier = ExerciseTier.Core,
                Title = "One name, any capitals",
                Prompt = """
                    Write a program that keeps the party's names in a `HashSet<string>` that ignores capitals. Try to add `Ayla`, `Bram`, `AYLA`, `cole` and `Cole` in turn, saying whether each joins, then print how many are in the party:

                    ```text
                    Ayla joins.
                    Bram joins.
                    AYLA is already in the party.
                    cole joins.
                    Cole is already in the party.
                    Party of 3
                    ```
                    """,
                ExpectedOutput = "Ayla joins.\nBram joins.\nAYLA is already in the party.\ncole joins.\nCole is already in the party.\nParty of 3",
                MustContain = ["HashSet<string>", "StringComparer.OrdinalIgnoreCase", ".Add("],
                MustNotContain = ["of 3"],
                Hint = "new(StringComparer.OrdinalIgnoreCase) makes the set. Add gives back false when the name is already there in any capitals, so it can be the if's condition.",
                Solution = """
                    HashSet<string> party = new(StringComparer.OrdinalIgnoreCase);
                    string[] names = ["Ayla", "Bram", "AYLA", "cole", "Cole"];

                    foreach (string name in names)
                    {
                        if (party.Add(name))
                        {
                            Console.WriteLine($"{name} joins.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} is already in the party.");
                        }
                    }

                    Console.WriteLine($"Party of {party.Count}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: traps by square",
                Prompt = """
                    Without looking back, write a program with a record `Spot(int Row, int Col)` and a `Dictionary<Spot, string>` of traps: `a pit` at row 1, column 2, and `a snare` at row 3, column 3. The hero walks these squares in turn: (1, 1), (1, 2), (2, 2), (3, 3) and (3, 4), kept in an array of Spot. Print what each square holds, then how many traps were sprung:

                    ```text
                    (1, 1): safe
                    (1, 2): a pit!
                    (2, 2): safe
                    (3, 3): a snare!
                    (3, 4): safe
                    2 traps sprung
                    ```
                    """,
                ExpectedOutput = "(1, 1): safe\n(1, 2): a pit!\n(2, 2): safe\n(3, 3): a snare!\n(3, 4): safe\n2 traps sprung",
                MustContain = ["record Spot(int Row, int Col)", "Dictionary<Spot, string>"],
                MustNotContain = ["2 traps"],
                Hint = "In the braces, a key is [new Spot(1, 2)]. For each step, TryGetValue(step, out string? trap) says whether there's a trap and which. Keep a counter of the traps sprung.",
                Solution = """
                    Dictionary<Spot, string> traps = new()
                    {
                        [new Spot(1, 2)] = "a pit",
                        [new Spot(3, 3)] = "a snare",
                    };

                    Spot[] path = [new Spot(1, 1), new Spot(1, 2), new Spot(2, 2), new Spot(3, 3), new Spot(3, 4)];
                    int sprung = 0;

                    foreach (Spot step in path)
                    {
                        if (traps.TryGetValue(step, out string? trap))
                        {
                            Console.WriteLine($"({step.Row}, {step.Col}): {trap}!");
                            sprung++;
                        }
                        else
                        {
                            Console.WriteLine($"({step.Row}, {step.Col}): safe");
                        }
                    }

                    Console.WriteLine($"{sprung} traps sprung");

                    record Spot(int Row, int Col);
                    """,
            },
            new Exercise
            {
                Id = "3.2.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Equal, but never found",
                Prompt = """
                    Rune overrides Equals, so the carved rune equals the one in the spellbook, yet the spellbook can't find it: the program prints `Known spell: False`, then stops with a KeyNotFoundException. Sharpen also shows warning **CS0659**. Give Rune a GetHashCode made with HashCode.Combine from the values Equals compares, so it prints:

                    ```text
                    Equal runes: True
                    Known spell: True
                    It casts Ice lance.
                    ```
                    """,
                StarterCode = """
                    Dictionary<Rune, string> spells = [];
                    spells[new Rune("Frost", 2)] = "Ice lance";
                    spells[new Rune("Ember", 3)] = "Fire bolt";

                    Rune carved = new Rune("Frost", 2);
                    Console.WriteLine($"Equal runes: {carved.Equals(new Rune("Frost", 2))}");
                    Console.WriteLine($"Known spell: {spells.ContainsKey(carved)}");
                    Console.WriteLine($"It casts {spells[carved]}.");

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj) =>
                            obj is Rune other && Element == other.Element && Power == other.Power;
                    }
                    """,
                ExpectedOutput = "Equal runes: True\nKnown spell: True\nIt casts Ice lance.",
                MustContain = ["override int GetHashCode()", "HashCode.Combine("],
                Hint = "The dictionary looks for the carved rune in the place its hash code points to. Without GetHashCode, two equal runes get unrelated hash codes. Combine the element and the power, the same values Equals compares.",
                Solution = """
                    Dictionary<Rune, string> spells = [];
                    spells[new Rune("Frost", 2)] = "Ice lance";
                    spells[new Rune("Ember", 3)] = "Fire bolt";

                    Rune carved = new Rune("Frost", 2);
                    Console.WriteLine($"Equal runes: {carved.Equals(new Rune("Frost", 2))}");
                    Console.WriteLine($"Known spell: {spells.ContainsKey(carved)}");
                    Console.WriteLine($"It casts {spells[carved]}.");

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj) =>
                            obj is Rune other && Element == other.Element && Power == other.Power;

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One of each name on the shelf",
                Prompt = """
                    Write a program with a record `Item(string Name, int Price)` and a class `ItemByName` that implements `IEqualityComparer<Item>`, counting two items as the same when their names match, ignoring capitals. The trader's shelf is a `HashSet<Item>` made with an ItemByName. Put a Rope (2 gold), a Lantern (8), a ROPE (3) and a lantern (9) on it, printing what Add gives back for each, then how many kinds are on the shelf and whether it has a `rope` and a `moss salve` (any price will do for those two):

                    ```text
                    Rope: True
                    Lantern: True
                    ROPE: False
                    lantern: False
                    2 kinds on the shelf
                    Has rope: True
                    Has moss salve: False
                    ```
                    """,
                ExpectedOutput = "Rope: True\nLantern: True\nROPE: False\nlantern: False\n2 kinds on the shelf\nHas rope: True\nHas moss salve: False",
                MustContain = ["IEqualityComparer<Item>", "new ItemByName()", "GetHashCode("],
                MustNotContain = ["2 kinds"],
                Hint = "Equals(Item? x, Item? y) deals with null first, then compares the names with StringComparison.OrdinalIgnoreCase. GetHashCode(Item obj) must agree, so ask StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Name).",
                Solution = """
                    HashSet<Item> shelf = new(new ItemByName());
                    Item[] items = [new Item("Rope", 2), new Item("Lantern", 8), new Item("ROPE", 3), new Item("lantern", 9)];

                    foreach (Item item in items)
                    {
                        Console.WriteLine($"{item.Name}: {shelf.Add(item)}");
                    }

                    Console.WriteLine($"{shelf.Count} kinds on the shelf");
                    Console.WriteLine($"Has rope: {shelf.Contains(new Item("rope", 0))}");
                    Console.WriteLine($"Has moss salve: {shelf.Contains(new Item("moss salve", 0))}");

                    record Item(string Name, int Price);

                    class ItemByName : IEqualityComparer<Item>
                    {
                        public bool Equals(Item? x, Item? y)
                        {
                            if (x is null || y is null)
                            {
                                return x is null && y is null;
                            }

                            return string.Equals(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
                        }

                        public int GetHashCode(Item obj) => StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Name);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bestiary",
                Prompt = """
                    Write the hero's bestiary. A record `Foe(string Name, int Health, string Family)` holds each foe: a Wolf (40 health, Beast), a Bandit (65, Humanoid) and a Barrow wight (90, Undead), in a dictionary that ignores capitals. A set, also ignoring capitals, remembers which foes the hero has looked up.

                    The program asks `Command?` again and again. `look NAME` prints the foe's proper name, family and health, adding ` New bestiary entry!` the first time that foe is looked up, or says the hero knows nothing of it. `seen` says how many foes have been looked up, out of how many there are. `done` stops, and anything else gets a help line: `Try look NAME, seen or done.`

                    If the player types `look wolf`, `look WOLF`, `look dragon`, `look barrow WIGHT`, `seen` and `done`, it prints:

                    ```text
                    Command?
                    Wolf: Beast, 40 health. New bestiary entry!
                    Command?
                    Wolf: Beast, 40 health.
                    Command?
                    You know nothing of dragon.
                    Command?
                    Barrow wight: Undead, 90 health. New bestiary entry!
                    Command?
                    Seen 2 of 3 foes.
                    Command?
                    You close the bestiary.
                    ```
                    """,
                ExpectedOutput = "Command?\nWolf: Beast, 40 health. New bestiary entry!\nCommand?\nWolf: Beast, 40 health.\nCommand?\nYou know nothing of dragon.\nCommand?\nBarrow wight: Undead, 90 health. New bestiary entry!\nCommand?\nSeen 2 of 3 foes.\nCommand?\nYou close the bestiary.",
                Input = ["look wolf", "look WOLF", "look dragon", "look barrow WIGHT", "seen", "done"],
                MustContain = ["StringComparer.OrdinalIgnoreCase", "HashSet<string>", "TryGetValue("],
                MustNotContain = ["2 of 3"],
                Hint = "line.Substring(5) is the name after look. TryGetValue gives you the Foe, with its proper Name. The set's Add gives back true only the first time, so it can decide whether to add the New bestiary entry! part.",
                Solution = """
                    Dictionary<string, Foe> bestiary = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf"] = new Foe("Wolf", 40, "Beast"),
                        ["Bandit"] = new Foe("Bandit", 65, "Humanoid"),
                        ["Barrow wight"] = new Foe("Barrow wight", 90, "Undead"),
                    };
                    HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        if (line == "seen")
                        {
                            Console.WriteLine($"Seen {seen.Count} of {bestiary.Count} foes.");
                        }
                        else if (line.StartsWith("look "))
                        {
                            string name = line.Substring(5);
                            if (bestiary.TryGetValue(name, out Foe? foe))
                            {
                                string entry = $"{foe.Name}: {foe.Family}, {foe.Health} health.";
                                if (seen.Add(foe.Name))
                                {
                                    entry += " New bestiary entry!";
                                }

                                Console.WriteLine(entry);
                            }
                            else
                            {
                                Console.WriteLine($"You know nothing of {name}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Try look NAME, seen or done.");
                        }
                    }

                    Console.WriteLine("You close the bestiary.");

                    record Foe(string Name, int Health, string Family);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.9.d1",
                Prompt = """
                    The shelf should find the rope however the player writes it, but this program prints `Has ROPE: False` and `Has rope: False`. ItemByName's Equals ignores capitals; something else in it doesn't. Fix it so it prints:

                    ```text
                    Has ROPE: True
                    Has rope: True
                    ```
                    """,
                BrokenCode = """
                    HashSet<Item> shelf = new(new ItemByName());
                    shelf.Add(new Item("Rope", 2));

                    Console.WriteLine($"Has ROPE: {shelf.Contains(new Item("ROPE", 2))}");
                    Console.WriteLine($"Has rope: {shelf.Contains(new Item("rope", 2))}");

                    record Item(string Name, int Price);

                    class ItemByName : IEqualityComparer<Item>
                    {
                        public bool Equals(Item? x, Item? y)
                        {
                            if (x is null || y is null)
                            {
                                return x is null && y is null;
                            }

                            return string.Equals(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
                        }

                        public int GetHashCode(Item obj) => obj.Name.GetHashCode();
                    }
                    """,
                ExpectedOutput = "Has ROPE: True\nHas rope: True",
                Hint = "Equal items must have equal hash codes. \"Rope\" and \"ROPE\" are equal to Equals, but are their own hash codes the same? Ask StringComparer.OrdinalIgnoreCase for the hash code instead.",
                Solution = """
                    HashSet<Item> shelf = new(new ItemByName());
                    shelf.Add(new Item("Rope", 2));

                    Console.WriteLine($"Has ROPE: {shelf.Contains(new Item("ROPE", 2))}");
                    Console.WriteLine($"Has rope: {shelf.Contains(new Item("rope", 2))}");

                    record Item(string Name, int Price);

                    class ItemByName : IEqualityComparer<Item>
                    {
                        public bool Equals(Item? x, Item? y)
                        {
                            if (x is null || y is null)
                            {
                                return x is null && y is null;
                            }

                            return string.Equals(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
                        }

                        public int GetHashCode(Item obj) => StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Name);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does a new Spot(2, 3) find the entry stored under another Spot(2, 3) when Spot is a record, but not when it's a plain class?",
                null,
                ["A record has value equality and a matching hash code; a plain class only equals the very same object", "Records are always quicker to look up", "A class can't be used as a key at all", "ContainsKey only works with records"],
                0,
                "The dictionary needs equal keys to have equal hash codes and to be equal by Equals. A record gives both for its data. A class starts with reference equality, so a new object never matches."),
            new QuizQuestion(
                "What does passing StringComparer.OrdinalIgnoreCase do here?",
                "Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase);",
                ["Keys that differ only in capitals count as the same key", "Every key is stored in lower case", "The keys are kept in A to Z order", "Lookups ignore spaces as well as capitals"],
                0,
                "The comparer decides what \"the same key\" means, for Equals and for hash codes. The keys are stored just as you wrote them, in no particular order, and only capitals are ignored."),
            new QuizQuestion(
                "An equality comparer's Equals ignores capitals. What must its GetHashCode do?",
                null,
                ["Give names that differ only in capitals the same hash code", "Give every name a different hash code", "Use the name's own GetHashCode, capitals and all", "Nothing: a comparer's GetHashCode is never called"],
                0,
                "Equal values must have equal hash codes, or the set looks for them in the wrong place. StringComparer.OrdinalIgnoreCase.GetHashCode gives Rope and ROPE the same one."),
            new QuizQuestion(
                "Which of these works as a dictionary key with no extra code, so that a new, equal value finds the entry?",
                null,
                ["A tuple, such as (2, 3)", "An object of a class with no Equals or GetHashCode", "An array, such as [2, 3]", "A List<int> holding 2 and 3"],
                0,
                "Tuples have value equality and combine their elements' hash codes. Arrays and lists are objects with reference equality, like a class without Equals: only the very same one matches."),
            new QuizQuestion(
                "When does a dictionary use EqualityComparer<TKey>.Default?",
                null,
                ["When you don't give it an equality comparer of your own", "Always, even when you give it one", "Only when the key is a string", "Only when the key is a class"],
                0,
                "With no comparer passed to the constructor, the dictionary uses the key type's own idea of equal: IEquatable<T> if it has one, otherwise Equals."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.9.c1", "What is an equality comparer?", "An object that says whether two values count as the same and gives their hash codes. Pass one to a dictionary's or set's constructor."),
            new RecapCard("3.2.9.c2", "How do you make a dictionary whose keys ignore capitals?", "new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase), or new(StringComparer.OrdinalIgnoreCase) with the type on the left."),
            new RecapCard("3.2.9.c3", "Which types work as keys with no extra code?", "Strings, numbers, tuples and records: they have value equality and matching hash codes. A class needs Equals and GetHashCode of its own."),
            new RecapCard("3.2.9.c4", "What does IEqualityComparer<T> ask you to write?", "bool Equals(T? x, T? y) and int GetHashCode(T obj), and equal values must get equal hash codes."),
        ],
    };

    private static LessonContent HowHashingPerforms() => new()
    {
        LessonId = "3.2.10",
        Concept = """
            Dictionaries and sets find things without searching. Both are **hash tables**: collections that use hash codes to go straight to where a value is kept, instead of searching for it. This lesson shows how they do it, why they're quick, and the three ways to make one slow or wrong.

            **Why you'd want to know.** Emberfall will look up thousands of items, foes and quests by name or ID. A hash table does each lookup in about the same time whether it holds ten entries or a million, but only if its keys behave.

            Remember the quartermaster from lesson 2.15.2, with her hundred numbered bins. The lantern's tag says bin 42, so she looks in bin 42 and nowhere else. A hash table is that store.

            **A hash table by hand:**

            ```
            List<string>[] buckets = new List<string>[4];
            for (int i = 0; i < buckets.Length; i++)
            {
                buckets[i] = [];
            }

            string[] goods = ["rope", "torch", "lantern", "map", "salve"];
            foreach (string good in goods)
            {
                buckets[good.Length % buckets.Length].Add(good);
            }

            for (int i = 0; i < buckets.Length; i++)
            {
                Console.WriteLine($"Bucket {i}: {string.Join(", ", buckets[i])}");
            }
            ```

            ```text
            Bucket 0: rope
            Bucket 1: torch, salve
            Bucket 2:
            Bucket 3: lantern, map
            ```

            **Piece by piece:**

            - `buckets` is an array of four lists. Each list is a **bucket**: one of the small groups a hash table files its entries in, picked from each key's hash code. A new array of lists holds null in every place, so the first loop makes each one an empty list.
            - The hash here is the name's Length. Like a real hash code, it's a number worked out from the data, and the same name always gets the same one.
            - `good.Length % buckets.Length` is the remainder after dividing by 4 (lesson 1.10.1), so it's always 0 to 3: a bucket number. Rope's 4 letters put it in bucket 0, and lantern's 7 in bucket 3.
            - To find the map, work out its bucket the same way, 3, and look only there: lantern, then map. That's two checks instead of up to five.

            **Collisions.** Torch and salve both have 5 letters, so they share a hash and a bucket. Two different values with the same hash code are a **collision**, and the table tells them apart by comparing them with Equals. Lantern and map have different hashes that land in the same bucket, which costs the same: one more comparison. A few of these are normal. Only when most keys pile into a few buckets does it get slow.

            **The real thing.** .NET's Dictionary and HashSet work the same way: GetHashCode, a remainder to pick the bucket, then Equals on what's there. Real hash codes are far better mixed than a length, and a dictionary keeps about as many buckets as it has room for entries, so most buckets hold nothing or one entry. That's why a lookup stays quick, however big the dictionary gets.

            **Three ways to spoil it:**

            1. A bad hash code. A GetHashCode that gives back the same number for every key puts every key in one bucket. The answers are still right, because Equals has the final word, but every lookup checks every entry: a linear search in disguise.
            2. A key that changes. An entry is filed under its key's hash code when it goes in. Change the key's data and its hash code changes, so lookups go to the wrong bucket. ContainsKey says False, though Count still counts the entry. Use keys that can't change: strings, numbers, and records whose properties are set only once.
            3. Growing. When a dictionary fills up, it makes a bigger table and files every entry again, the way a list copies its items when it grows (lesson 3.1.8). If you know how many are coming, say so: `new Dictionary<string, int>(5000)`. `EnsureCapacity(5000)` makes room later, and `TrimExcess()` gives spare room back. HashSet has all three too.

            **The rules:**

            1. A hash table picks a bucket from the key's hash code, then checks only that bucket.
            2. Equal keys must have equal hash codes, and different keys should rarely share one.
            3. Never change a key's data while it's in a dictionary or set.
            4. Give room up front when you know how many entries are coming.

            **Common mistakes:**

            - `public override int GetHashCode() => 1;` to make warning **CS0659** go away. It works, slowly.
            - A hash code made from data that changes, such as a hero's Health.
            - Changing a key after it's in. Remove the entry, then add it again under the new key.
            - In a table of your own, forgetting to fill the array of lists. Add on a bucket that's still null stops the program with a NullReferenceException.
            """,
        UnderTheHood = """
            **Hash codes are checked before Equals.** Each entry in a .NET dictionary keeps its key's hash code beside it. When a bucket holds several entries, the dictionary first compares those stored hash codes, which are plain ints and quick to compare, and calls Equals only when they match. So most of the keys it passes over cost no call to Equals at all. The hash code only narrows the search; Equals decides.

            **Negative hash codes.** Real hash codes can be negative, and in C# the remainder of a negative number is negative too (lesson 1.10.1), which would be no use as an index. So .NET treats the hash code as a uint, a whole number with no sign (lesson 1.10.4), before it takes the remainder. The tables you build in this lesson use lengths and letters, which are never negative.

            **A random ingredient.** String hash codes are worked out afresh, with a random ingredient, each time a program starts, so a name can land in a different bucket from one run to the next. That stops anyone feeding a program a pile of names chosen to collide and slow it to a crawl. It's also why a hash code is only good for the run it was made in: never save one or show one to the player (lesson 2.15.2).

            **Average, not always.** A lookup checks one bucket, and with well-mixed hash codes that's nothing, or an entry or two, whatever the size. One unlucky lookup can check a few more, but across many lookups the time for each stays about the same as the dictionary grows. That's what people mean when they call a dictionary lookup "constant time".
            """,
        Words =
        [
            new GlossaryWord("bucket", "One of the small groups a hash table files its entries in, picked from each key's hash code."),
        ],
        Examples =
        [
            new WorkedExample(
                "A hash table by hand",
                """
                List<string>[] buckets = new List<string>[4];
                for (int i = 0; i < buckets.Length; i++)
                {
                    buckets[i] = [];
                }

                string[] goods = ["rope", "torch", "lantern", "map", "salve", "arrows"];
                foreach (string good in goods)
                {
                    buckets[Bucket(good)].Add(good);
                }

                Find("map");
                Find("salve");
                Find("anvil");

                int Bucket(string name) => name.Length % buckets.Length;

                void Find(string name)
                {
                    int checks = 0;
                    foreach (string item in buckets[Bucket(name)])
                    {
                        checks++;
                        if (item == name)
                        {
                            Console.WriteLine($"Found {name} in bucket {Bucket(name)} after {checks} checks.");
                            return;
                        }
                    }

                    Console.WriteLine($"No {name}: {checks} checks in bucket {Bucket(name)}.");
                }
                """,
                """
                This prints:

                ```text
                Found map in bucket 3 after 2 checks.
                Found salve in bucket 1 after 2 checks.
                No anvil: 2 checks in bucket 1.
                ```

                Bucket works out a name's bucket in one place, so filing and finding can never disagree. Find looks through one bucket only, counting the names it compares. The map is in bucket 3, behind the lantern, so it takes two checks. The anvil has 5 letters, so Find looks in bucket 1, checks the torch and the salve, and knows the anvil isn't there without looking anywhere else.

                A linear search through all six goods would take up to six checks for each, and six every time for something that isn't there.

                **Try this:** make the array 8 buckets long. The same code spreads the goods out more, and the map takes one check.
                """),
            new WorkedExample(
                "A bad hash code",
                """
                Dictionary<Rune, string> spells = [];
                spells[new Rune("Frost", 2)] = "Ice lance";
                spells[new Rune("Ember", 3)] = "Fire bolt";
                spells[new Rune("Storm", 1)] = "Spark";

                Console.WriteLine(spells[new Rune("Ember", 3)]);
                Console.WriteLine(spells.ContainsKey(new Rune("Ember", 1)));

                class Rune(string element, int power)
                {
                    public string Element { get; } = element;
                    public int Power { get; } = power;

                    public override bool Equals(object? obj) =>
                        obj is Rune other && Element == other.Element && Power == other.Power;

                    public override int GetHashCode() => 1;
                }
                """,
                """
                This prints `Fire bolt`, then `False`.

                Every rune's hash code is 1, so every rune lands in the same bucket: they all collide. The answers are still right, because Equals has the final word: the Ember rune of power 3 is found, and there's no Ember rune of power 1. But each lookup has to compare the rune it wants with the runes in that one crowded bucket, one by one. With three runes nobody notices. With fifty thousand, every lookup is a linear search.

                **Try this:** replace the 1 with `HashCode.Combine(Element, Power)`. The output doesn't change at all: only the speed does, and only for big dictionaries.
                """),
            new WorkedExample(
                "The key that got lost",
                """
                Square spot = new Square { Row = 2, Col = 3 };
                Dictionary<Square, string> traps = [];
                traps[spot] = "a pit";
                Console.WriteLine($"Before: {traps.ContainsKey(spot)}");

                spot.Col = 4;
                Console.WriteLine($"After: {traps.ContainsKey(spot)}");
                Console.WriteLine($"Old square: {traps.ContainsKey(new Square { Row = 2, Col = 3 })}");
                Console.WriteLine($"Count: {traps.Count}");

                record Square
                {
                    public int Row { get; set; }
                    public int Col { get; set; }
                }
                """,
                """
                This prints:

                ```text
                Before: True
                After: False
                Old square: False
                Count: 1
                ```

                Square is a record, so its hash code comes from its Row and Col. The pit is filed under the hash code of (2, 3). Then the code changes Col on the very object that is the key. Its hash code changes too, so the dictionary looks in a different place and finds nothing. Looking for a new (2, 3) goes to the right place, but the key there now says (2, 4), so Equals says no. The entry is still inside, and Count counts it, but nothing can reach it.

                **Try this:** make Square a positional record, `record Square(int Row, int Col);`, and make both squares with `new Square(2, 3)`. Now `spot.Col = 4;` is an error, because the properties can only be set when the record is made. To move the pit, remove the old key and add a new one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string>[] buckets = new List<string>[3];
                for (int i = 0; i < buckets.Length; i++)
                {
                    buckets[i] = [];
                }

                string[] heroes = ["Ayla", "Bram", "Cole", "Wren", "Dara"];
                foreach (string hero in heroes)
                {
                    buckets[hero.Length % 3].Add(hero);
                }

                Console.WriteLine(buckets[1].Count);
                """,
                "What does this print?",
                ["5", "1", "0", "2"],
                0,
                "Every name has 4 letters, and 4 % 3 is 1, so all five land in bucket 1. A hash that gives every key the same number piles everything into one bucket."),
            new PredictQuestion(
                """
                HashSet<Rune> runes = [new Rune("Frost"), new Rune("Ember"), new Rune("Storm")];
                Console.WriteLine(runes.Contains(new Rune("Ember")));

                class Rune(string element)
                {
                    public string Element { get; } = element;

                    public override bool Equals(object? obj) => obj is Rune other && Element == other.Element;

                    public override int GetHashCode() => 0;
                }
                """,
                "What does this print?",
                ["True", "False", "It stops with an exception", "Error: GetHashCode can't give back 0"],
                0,
                "Every rune collides in one bucket, but Equals still tells them apart, so the Ember rune is found. A constant hash code is slow, not wrong."),
            new PredictQuestion(
                """
                Square spot = new Square { Row = 1, Col = 1 };
                HashSet<Square> visited = [spot];
                spot.Row = 5;
                Console.WriteLine($"{visited.Contains(spot)} {visited.Count}");

                record Square
                {
                    public int Row { get; set; }
                    public int Col { get; set; }
                }
                """,
                "What does this print?",
                ["False 1", "True 1", "False 0", "True 0"],
                0,
                "The square was filed under the hash code of (1, 1). Changing Row changed its hash code, so Contains looks in the wrong place. The square is still in the set, so Count is 1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Which bucket?",
                Prompt = """
                    A hash table with 3 buckets files each name by its Length: the bucket is the remainder of the Length divided by 3. Write a program that goes through `rope`, `torch`, `lantern` and `map`, and prints which bucket each goes in:

                    ```text
                    rope goes in bucket 1
                    torch goes in bucket 2
                    lantern goes in bucket 1
                    map goes in bucket 0
                    ```
                    """,
                ExpectedOutput = "rope goes in bucket 1\ntorch goes in bucket 2\nlantern goes in bucket 1\nmap goes in bucket 0",
                MustContain = [".Length % 3"],
                MustNotContain = ["bucket 0", "bucket 1", "bucket 2"],
                Hint = "Put the names in an array and foreach over them. good.Length % 3 is the bucket number, which you can put straight into the string.",
                Solution = """
                    string[] goods = ["rope", "torch", "lantern", "map"];
                    foreach (string good in goods)
                    {
                        Console.WriteLine($"{good} goes in bucket {good.Length % 3}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Filing by first letter",
                Prompt = """
                    Write a program that builds a hash table of 4 buckets, an array of `List<string>`, and files these heroes in it, in this order: Ayla, Bram, Cole, Dara, Wren and Finn. The hash is how far a name's first letter is from A, `hero[0] - 'A'` (so A is 0 and W is 22), and the bucket is that hash's remainder after dividing by the number of buckets. Then print every bucket:

                    ```text
                    Bucket 0: Ayla
                    Bucket 1: Bram, Finn
                    Bucket 2: Cole, Wren
                    Bucket 3: Dara
                    ```
                    """,
                ExpectedOutput = "Bucket 0: Ayla\nBucket 1: Bram, Finn\nBucket 2: Cole, Wren\nBucket 3: Dara",
                MustContain = ["List<string>[]", "- 'A'"],
                MustNotContain = ["Bram, Finn", "Cole, Wren"],
                Hint = "Make the array with new List<string>[4], then fill each place with [] in a for loop. For each hero, (hero[0] - 'A') % buckets.Length is the bucket to Add to. string.Join prints a bucket's names.",
                Solution = """
                    List<string>[] buckets = new List<string>[4];
                    for (int i = 0; i < buckets.Length; i++)
                    {
                        buckets[i] = [];
                    }

                    string[] heroes = ["Ayla", "Bram", "Cole", "Dara", "Wren", "Finn"];
                    foreach (string hero in heroes)
                    {
                        int bucket = (hero[0] - 'A') % buckets.Length;
                        buckets[bucket].Add(hero);
                    }

                    for (int i = 0; i < buckets.Length; i++)
                    {
                        Console.WriteLine($"Bucket {i}: {string.Join(", ", buckets[i])}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Counting the checks",
                Prompt = """
                    This program files goods in 4 buckets by their Length, but it won't run yet: Find is missing. Write `string Find(string name)`, which looks through only the name's bucket, counting each name it compares, and gives back what happened:

                    ```text
                    salve: found after 2 checks
                    flint: found after 3 checks
                    map: found after 2 checks
                    anvil: not there, after 3 checks
                    ```
                    """,
                StarterCode = """
                    List<string>[] buckets = new List<string>[4];
                    for (int i = 0; i < buckets.Length; i++)
                    {
                        buckets[i] = [];
                    }

                    string[] goods = ["rope", "torch", "lantern", "map", "salve", "arrows", "flint"];
                    foreach (string good in goods)
                    {
                        buckets[Bucket(good)].Add(good);
                    }

                    Console.WriteLine(Find("salve"));
                    Console.WriteLine(Find("flint"));
                    Console.WriteLine(Find("map"));
                    Console.WriteLine(Find("anvil"));

                    int Bucket(string name) => name.Length % buckets.Length;

                    // Write Find here.
                    """,
                ExpectedOutput = "salve: found after 2 checks\nflint: found after 3 checks\nmap: found after 2 checks\nanvil: not there, after 3 checks",
                MustContain = ["string Find(string name)", "buckets[Bucket(name)]"],
                Hint = "Keep a count that starts at 0. foreach over buckets[Bucket(name)], add one to the count for each name, and give back the found message as soon as one matches. If the loop ends, it isn't there.",
                Solution = """
                    List<string>[] buckets = new List<string>[4];
                    for (int i = 0; i < buckets.Length; i++)
                    {
                        buckets[i] = [];
                    }

                    string[] goods = ["rope", "torch", "lantern", "map", "salve", "arrows", "flint"];
                    foreach (string good in goods)
                    {
                        buckets[Bucket(good)].Add(good);
                    }

                    Console.WriteLine(Find("salve"));
                    Console.WriteLine(Find("flint"));
                    Console.WriteLine(Find("map"));
                    Console.WriteLine(Find("anvil"));

                    int Bucket(string name) => name.Length % buckets.Length;

                    string Find(string name)
                    {
                        int checks = 0;
                        foreach (string item in buckets[Bucket(name)])
                        {
                            checks++;
                            if (item == name)
                            {
                                return $"{name}: found after {checks} checks";
                            }
                        }

                        return $"{name}: not there, after {checks} checks";
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Crowded buckets",
                Prompt = """
                    Write a program that files `rope`, `torch`, `lantern`, `map`, `salve`, `arrows` and `flint`, in that order, in 4 buckets by their Length (the bucket is the remainder of the Length divided by 4). Then print every bucket that holds more than one name, with how many it holds, and how many such crowded buckets there are:

                    ```text
                    Bucket 1 holds 3: torch, salve, flint
                    Bucket 3 holds 2: lantern, map
                    2 crowded buckets
                    ```
                    """,
                ExpectedOutput = "Bucket 1 holds 3: torch, salve, flint\nBucket 3 holds 2: lantern, map\n2 crowded buckets",
                MustContain = ["List<string>[]", ".Length %"],
                MustNotContain = ["torch, salve, flint", "2 crowded"],
                Hint = "Build the table as in the lesson. Then a for loop over the buckets prints only those whose Count is more than 1, and counts them as it goes.",
                Solution = """
                    List<string>[] buckets = new List<string>[4];
                    for (int i = 0; i < buckets.Length; i++)
                    {
                        buckets[i] = [];
                    }

                    string[] goods = ["rope", "torch", "lantern", "map", "salve", "arrows", "flint"];
                    foreach (string good in goods)
                    {
                        buckets[good.Length % buckets.Length].Add(good);
                    }

                    int crowded = 0;
                    for (int i = 0; i < buckets.Length; i++)
                    {
                        if (buckets[i].Count > 1)
                        {
                            Console.WriteLine($"Bucket {i} holds {buckets[i].Count}: {string.Join(", ", buckets[i])}");
                            crowded++;
                        }
                    }

                    Console.WriteLine($"{crowded} crowded buckets");
                    """,
            },
            new Exercise
            {
                Id = "3.2.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a good hash and a bad one",
                Prompt = """
                    Without looking back, write a method `int ChecksToFind(string wanted, bool bad)`. It builds a hash table of 4 buckets holding Ayla, Bram, Cole, Dara, Wren and Finn, in that order. With a good hash, each name's hash is `name[0] - 'A'`; with the bad hash, every name's hash is 0. The bucket is the hash's remainder after dividing by 4. Then it looks through the wanted name's bucket and gives back how many names it compared to find it. Use it to compare the two hashes:

                    ```text
                    Good hash: found Finn after 2 checks
                    Bad hash: found Finn after 6 checks
                    ```
                    """,
                ExpectedOutput = "Good hash: found Finn after 2 checks\nBad hash: found Finn after 6 checks",
                MustContain = ["List<string>[]", "- 'A'"],
                MustNotContain = ["after 2", "after 6"],
                Hint = "A small method int Hash(string name, bool bad) => bad ? 0 : name[0] - 'A'; keeps the two hashes in one place. In ChecksToFind, file every hero, then count the names in the wanted bucket up to and including the one you want.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram", "Cole", "Dara", "Wren", "Finn"];
                    Console.WriteLine($"Good hash: found Finn after {ChecksToFind("Finn", false)} checks");
                    Console.WriteLine($"Bad hash: found Finn after {ChecksToFind("Finn", true)} checks");

                    int Hash(string name, bool bad) => bad ? 0 : name[0] - 'A';

                    int ChecksToFind(string wanted, bool bad)
                    {
                        List<string>[] buckets = new List<string>[4];
                        for (int i = 0; i < buckets.Length; i++)
                        {
                            buckets[i] = [];
                        }

                        foreach (string hero in heroes)
                        {
                            buckets[Hash(hero, bad) % buckets.Length].Add(hero);
                        }

                        int checks = 0;
                        foreach (string hero in buckets[Hash(wanted, bad) % buckets.Length])
                        {
                            checks++;
                            if (hero == wanted)
                            {
                                break;
                            }
                        }

                        return checks;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The pit that moved",
                Prompt = """
                    The pit slides one square east, so this program changes its key while the key is in the dictionary. Now nothing can find it: it prints False for (2, 4) where it should print True. Make Square a positional record, `record Square(int Row, int Col)`, so a key can't change, and move the pit properly: Remove the old key, make the new one with `with`, and add it. It should print:

                    ```text
                    Pit at (2, 4): True
                    Pit at (2, 3): False
                    Traps: 1
                    ```
                    """,
                StarterCode = """
                    Dictionary<Square, string> traps = [];
                    Square pit = new Square { Row = 2, Col = 3 };
                    traps[pit] = "a pit";

                    // The pit slides one square east.
                    pit.Col = 4;

                    Console.WriteLine($"Pit at (2, 4): {traps.ContainsKey(new Square { Row = 2, Col = 4 })}");
                    Console.WriteLine($"Pit at (2, 3): {traps.ContainsKey(new Square { Row = 2, Col = 3 })}");
                    Console.WriteLine($"Traps: {traps.Count}");

                    record Square
                    {
                        public int Row { get; set; }
                        public int Col { get; set; }
                    }
                    """,
                ExpectedOutput = "Pit at (2, 4): True\nPit at (2, 3): False\nTraps: 1",
                MustContain = ["record Square(int Row, int Col)", ".Remove(", "with {"],
                MustNotContain = ["{ get; set; }"],
                Hint = "With a positional record, squares are made as new Square(2, 3). To move the pit: traps.Remove(pit);, then pit = pit with { Col = 4 };, then traps[pit] = \"a pit\";.",
                Solution = """
                    Dictionary<Square, string> traps = [];
                    Square pit = new Square(2, 3);
                    traps[pit] = "a pit";

                    // The pit slides one square east.
                    traps.Remove(pit);
                    pit = pit with { Col = 4 };
                    traps[pit] = "a pit";

                    Console.WriteLine($"Pit at (2, 4): {traps.ContainsKey(new Square(2, 4))}");
                    Console.WriteLine($"Pit at (2, 3): {traps.ContainsKey(new Square(2, 3))}");
                    Console.WriteLine($"Traps: {traps.Count}");

                    record Square(int Row, int Col);
                    """,
            },
            new Exercise
            {
                Id = "3.2.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Room up front",
                Prompt = """
                    The bounty board will hold exactly 1000 bounties, numbered 1 to 1000, and bounty number n pays n × 5 gold. Write a program that makes a `Dictionary<int, int>` with room for 1000 entries up front, fills it in a for loop, then prints how many bounties there are, what bounties 250 and 1000 pay, and whether there's a bounty 1001:

                    ```text
                    1000 bounties posted
                    Bounty 250 pays 1250 gold
                    Bounty 1000 pays 5000 gold
                    Bounty 1001 posted: False
                    ```
                    """,
                ExpectedOutput = "1000 bounties posted\nBounty 250 pays 1250 gold\nBounty 1000 pays 5000 gold\nBounty 1001 posted: False",
                MustContain = ["new Dictionary<int, int>(1000)", "for ("],
                MustNotContain = ["1250", "5000"],
                Hint = "The number in the constructor's brackets is room, not entries: the dictionary starts empty. Fill it with rewards[id] = id * 5; for each id from 1 to 1000.",
                Solution = """
                    Dictionary<int, int> rewards = new Dictionary<int, int>(1000);
                    for (int id = 1; id <= 1000; id++)
                    {
                        rewards[id] = id * 5;
                    }

                    Console.WriteLine($"{rewards.Count} bounties posted");
                    Console.WriteLine($"Bounty 250 pays {rewards[250]} gold");
                    Console.WriteLine($"Bounty 1000 pays {rewards[1000]} gold");
                    Console.WriteLine($"Bounty 1001 posted: {rewards.ContainsKey(1001)}");
                    """,
            },
            new Exercise
            {
                Id = "3.2.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A set of your own",
                Prompt = """
                    Write your own set of names, the way HashSet works inside. A class `NameSet` takes a number of buckets in its constructor and keeps a private array of `List<string>`, every one filled with an empty list. A name's bucket is `(name[0] - 'A')` divided by the number of buckets, keeping the remainder. It has:

                    - `Add(string name)`, which adds the name to its bucket and gives back true, or gives back false if the bucket already holds it;
                    - `Contains(string name)`, which looks in the name's bucket only;
                    - `Count`, how many names it holds.

                    Don't use HashSet. Test it with 4 buckets as the inn's guest book. These guests arrive in turn: Ayla, Bram, Ayla, Cole, Wren, Bram and Dara. Then print the count, and whether Wren and Finn are here:

                    ```text
                    Ayla signs the guest book.
                    Bram signs the guest book.
                    Ayla has already signed.
                    Cole signs the guest book.
                    Wren signs the guest book.
                    Bram has already signed.
                    Dara signs the guest book.
                    5 guests
                    Wren here: True
                    Finn here: False
                    ```
                    """,
                ExpectedOutput = "Ayla signs the guest book.\nBram signs the guest book.\nAyla has already signed.\nCole signs the guest book.\nWren signs the guest book.\nBram has already signed.\nDara signs the guest book.\n5 guests\nWren here: True\nFinn here: False",
                MustContain = ["class NameSet", "List<string>[]"],
                MustNotContain = ["HashSet", "5 guests"],
                Hint = "A private method BucketFor(string name) that gives back the right List<string> keeps the hash in one place, and Add and Contains both use it. A bucket is a List, so its own Contains checks the few names in it. Count can be a property with a private set, going up by one on each successful Add.",
                Solution = """
                    NameSet guests = new NameSet(4);
                    string[] arrivals = ["Ayla", "Bram", "Ayla", "Cole", "Wren", "Bram", "Dara"];

                    foreach (string name in arrivals)
                    {
                        if (guests.Add(name))
                        {
                            Console.WriteLine($"{name} signs the guest book.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} has already signed.");
                        }
                    }

                    Console.WriteLine($"{guests.Count} guests");
                    Console.WriteLine($"Wren here: {guests.Contains("Wren")}");
                    Console.WriteLine($"Finn here: {guests.Contains("Finn")}");

                    class NameSet
                    {
                        private readonly List<string>[] _buckets;

                        public NameSet(int bucketCount)
                        {
                            _buckets = new List<string>[bucketCount];
                            for (int i = 0; i < _buckets.Length; i++)
                            {
                                _buckets[i] = [];
                            }
                        }

                        public int Count { get; private set; }

                        public bool Contains(string name) => BucketFor(name).Contains(name);

                        public bool Add(string name)
                        {
                            List<string> bucket = BucketFor(name);
                            if (bucket.Contains(name))
                            {
                                return false;
                            }

                            bucket.Add(name);
                            Count++;
                            return true;
                        }

                        private List<string> BucketFor(string name) => _buckets[(name[0] - 'A') % _buckets.Length];
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.10.d1",
                Prompt = """
                    Someone changed this table from 3 buckets to 4 and missed a spot. Goods are filed by `% buckets.Length`, but Has still looks in `% 3`, so it prints False three times. Fix it so filing and finding always agree, and it prints:

                    ```text
                    Have rope: True
                    Have lantern: True
                    Have anvil: False
                    ```
                    """,
                BrokenCode = """
                    List<string>[] buckets = new List<string>[4];
                    for (int i = 0; i < buckets.Length; i++)
                    {
                        buckets[i] = [];
                    }

                    string[] goods = ["rope", "torch", "lantern", "map", "salve"];
                    foreach (string good in goods)
                    {
                        buckets[good.Length % buckets.Length].Add(good);
                    }

                    Console.WriteLine($"Have rope: {Has("rope")}");
                    Console.WriteLine($"Have lantern: {Has("lantern")}");
                    Console.WriteLine($"Have anvil: {Has("anvil")}");

                    bool Has(string name) => buckets[name.Length % 3].Contains(name);
                    """,
                ExpectedOutput = "Have rope: True\nHave lantern: True\nHave anvil: False",
                Hint = "A name must be looked for in the bucket it was filed in. Write one method that works out a name's bucket, and use it for both filing and finding.",
                Solution = """
                    List<string>[] buckets = new List<string>[4];
                    for (int i = 0; i < buckets.Length; i++)
                    {
                        buckets[i] = [];
                    }

                    string[] goods = ["rope", "torch", "lantern", "map", "salve"];
                    foreach (string good in goods)
                    {
                        buckets[Bucket(good)].Add(good);
                    }

                    Console.WriteLine($"Have rope: {Has("rope")}");
                    Console.WriteLine($"Have lantern: {Has("lantern")}");
                    Console.WriteLine($"Have anvil: {Has("anvil")}");

                    int Bucket(string name) => name.Length % buckets.Length;

                    bool Has(string name) => buckets[Bucket(name)].Contains(name);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a hash table?",
                null,
                ["A collection that uses hash codes to go straight to where a value is kept", "A table that prints each value's hash code", "A list of hash codes searched from the start", "An array whose indexes are the values themselves"],
                0,
                "Dictionaries and sets are hash tables. The key's hash code picks a bucket, and only that bucket is searched."),
            new QuizQuestion(
                "Buckets are chosen by Length % 4. Why do torch and salve end up in the same bucket?",
                null,
                ["Both have 5 letters, so they get the same hash and the same bucket: a collision", "Because the trader sells both", "Because bucket 1 is where new names go", "They don't: every name gets a bucket of its own"],
                0,
                "Different values can share a hash code. The table keeps both in the bucket and tells them apart with Equals."),
            new QuizQuestion(
                "A class's GetHashCode gives back 1 for every object, and its Equals is correct. What happens when its objects are dictionary keys?",
                null,
                ["Every lookup still gives the right answer, but checks every entry, like a linear search", "Lookups find the wrong entries", "The compiler reports an error", "Only one key can be added"],
                0,
                "Every key collides in one bucket. Equals still has the final word, so the answers are right, but nothing is quick any more."),
            new QuizQuestion(
                "A key's data changes after it has gone into a dictionary. What does ContainsKey(key) say?",
                null,
                ["False: the entry is filed under the old hash code, so the dictionary looks in the wrong place", "True: the dictionary updates itself", "It stops with an exception", "True, but Count drops to 0"],
                0,
                "The dictionary filed the entry when it went in and never sees the change. The entry is still there, and counted, but can't be found."),
            new QuizQuestion(
                "When is it worth writing new Dictionary<string, int>(5000)?",
                null,
                ["When you know about 5,000 entries are coming, so it never has to grow and file them all again", "Always, because it makes every dictionary faster", "To stop the dictionary holding more than 5,000 entries", "To start it with 5,000 empty entries"],
                0,
                "The number is room, not a limit and not entries: the dictionary starts empty, and can still grow past 5,000 if it needs to."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.10.c1", "What is a hash table?", "A collection that uses hash codes to go straight to where a value is kept. Dictionaries and sets are hash tables."),
            new RecapCard("3.2.10.c2", "What is a bucket?", "One of the small groups a hash table files its entries in. The key's hash code picks it, as a remainder after dividing by the number of buckets."),
            new RecapCard("3.2.10.c3", "What is a collision, and is it a bug?", "Two different values with the same hash code. It's normal: Equals tells them apart. Only when most keys collide do lookups get slow."),
            new RecapCard("3.2.10.c4", "Why must a key never change while it's in a dictionary?", "The entry is filed under the key's old hash code. After a change, lookups look in the wrong place and can't find it."),
        ],
    };

    private static LessonContent ProjectTheTradersLedger() => new()
    {
        LessonId = "3.2.11",
        Concept = """
            **What you'll build:** the trader's ledger. The hero reaches a trader's stall with 6 gold and a bag of loot. The player looks at her wares, looks in the bag, asks what she'd buy, buys and sells goods by name in any capitals, and reads a ledger of every coin that changed hands, A to Z, with the net at the bottom. Every idea in this unit has a job: a dictionary that finds goods by name, counts that are added to, taken from and removed at 0, TryGetValue for names the player types, keys sorted for showing, a tally, a set of goods that can't be sold, a set difference, a sorted collection and a comparer that ignores capitals.

            **The rules of trade.** She sells a good at its price and buys at her offer: half the price, rounded down. She pays from her purse, which holds 3 gold at the start of the day and fills up as the hero buys from her. A bound good, such as the hero's Ember blade, can never be sold. When the last of anything changes hands, it leaves the list instead of showing 0.

            **A sample run.** The prompts are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `wares`, `bag`, `offers`, `buy lantern`, `sell wolf pelt`, `sell iron ore`, `sell ember blade`, `sell saddle`, `buy ROPE`, `sell IRON ORE`, `buy lantern`, `buy lantern`, `bag`, `ledger`, `dance` and `done`, it prints:

            ```text
            Command?
            Wares:
              Lantern: 8 gold (1 left)
              Moss salve: 6 gold (2 left)
              Rope: 2 gold (3 left)
            Command?
            Bag (6 gold):
              Ember blade x1
              Iron ore x1
              Wolf pelt x3
            Command?
            She'd buy:
              Iron ore for 3 gold
              Wolf pelt for 2 gold
            Command?
            You can't afford the Lantern.
            Command?
            You sell the Wolf pelt for 2 gold.
            Command?
            She can't afford your Iron ore.
            Command?
            The Ember blade is bound to you.
            Command?
            You have no saddle.
            Command?
            You buy the Rope for 2 gold.
            Command?
            You sell the Iron ore for 3 gold.
            Command?
            You buy the Lantern for 8 gold.
            Command?
            She has no lantern for sale.
            Command?
            Bag (1 gold):
              Ember blade x1
              Lantern x1
              Rope x1
              Wolf pelt x2
            Command?
            Ledger:
              Iron ore: +3
              Lantern: -8
              Rope: -2
              Wolf pelt: +2
            Net: -5 gold
            Command?
            Try wares, bag, offers, buy NAME, sell NAME, ledger or done.
            Command?
            You leave with 1 gold.
            ```

            **The pieces:**

            - `record Good(string Name, int Price)`, with a property `Offer`: what she pays for one.
            - The catalogue, a `Dictionary<string, Good>` that ignores capitals, filled from an array of goods. It turns whatever the player types into the good itself, with its own name.
            - `stock` and `bag`, two `Dictionary<string, int>` counts that ignore capitals, keyed by each good's own name.
            - `bound`, a HashSet of the goods that can't be sold, and two numbers: the hero's `gold` and the trader's `purse`.
            - `class Ledger`, a tally of gold for each good in a SortedDictionary: minus for what the hero bought, plus for what they sold.
            - Local functions: SortedNames, ShowWares, ShowBag, ShowOffers, TakeOne, Buy and Sell.
            - The command loop, which reads what the player types and calls the rest.

            A message about something that isn't there repeats the name as the player typed it, as in `You have no saddle.` Every other message uses the good's own name, so `buy ROPE` still prints `You buy the Rope`.

            **The plan:**

            1. The catalogue: Good, and a dictionary of goods that ignores capitals.
            2. The trader's wares: her stock, shown A to Z.
            3. The hero's bag and gold.
            4. Buying: the purse, TakeOne and Buy.
            5. Selling: bound goods, and Sell.
            6. The ledger.
            7. What she'd buy: a set difference.
            8. The player's commands.

            Steps 1 to 7 test the program with a few lines after the setup, which each step replaces. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the outside in.** Start with the sample run, and for each line ask which job prints it and what that job needs to know. `Rope: 2 gold (3 left)` needs a price and a count, both found by name: dictionaries. `She can't afford your Iron ore.` needs the trader's purse and the good's offer. Each job becomes a local function, and the record and the ledger hold what belongs together.

            **Choose each collection for its job.** Goods are found by name all the time, so they live in dictionaries, which go straight to them. Counts are tallies, added to and taken from by name. "Can this be sold?" is a yes or no about a name: a HashSet. The ledger is only ever read A to Z, so it's kept sorted all the time; the stock and the bag are looked up far more often than they're shown, so they're plain dictionaries, sorted only when they're shown. And one comparer, StringComparer.OrdinalIgnoreCase, goes into the catalogue, the stock and the bag, the collections the player's typing is looked up in, so `ROPE` finds the Rope everywhere. The bound set gets it too, so it agrees with them. The ledger only ever sees a good's own name, so it needs none.

            **One name for each good.** What the player types is only used to find the good. Everything stored or printed after that uses good.Name, so the bag can never end up holding a Rope and a ROPE as two different things.

            **Check first, then change.** Buy and Sell make every check first, each one a guard clause with an early return (lesson 1.12.5). A refused trade leaves every count and every coin as it was.

            **Test the edges.** The tests try what should be refused as well as what should work: a good she hasn't got, one she has sold out of, a price the hero can't pay, a purse holding exactly the offer, a bound blade. And the ledger can check itself: the hero's gold at the end, minus the gold at the start, must equal the ledger's net.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller ledger: the inn's takings",
                """
                SortedDictionary<string, int> takings = [];
                (string What, int Gold)[] sales = [("room", 1), ("stew", 2), ("ale", 1), ("room", 1), ("stew", 2), ("ale", 1), ("ale", 1)];

                foreach (var (what, gold) in sales)
                {
                    takings[what] = takings.GetValueOrDefault(what) + gold;
                }

                int total = 0;
                foreach (var (what, gold) in takings)
                {
                    Console.WriteLine($"{what}: {gold} gold");
                    total += gold;
                }

                Console.WriteLine($"Takings: {total} gold");
                """,
                """
                This prints:

                ```text
                ale: 3 gold
                room: 2 gold
                stew: 4 gold
                Takings: 9 gold
                ```

                The same shape as the ledger, without a player: a tally of gold by name, kept in a SortedDictionary. Each sale adds its gold to the total for what was sold, starting from 0 the first time, thanks to GetValueOrDefault. The second foreach unpacks each entry into what and gold, and gets them A to Z, whatever order the sales came in, because a SortedDictionary keeps its keys in order all the time.

                **Try this:** add a sale of `("bath", 1)` to the end of the array. It's printed second, between ale and room, although it was sold last.
                """),
            new WorkedExample(
                "A smaller command loop: the herb garden",
                """
                HashSet<string> garden = new(StringComparer.OrdinalIgnoreCase);

                while (true)
                {
                    Console.WriteLine("Command?");
                    string line = Console.ReadLine() ?? "done";
                    if (line == "done")
                    {
                        break;
                    }

                    if (line.StartsWith("plant "))
                    {
                        string herb = line.Substring(6);
                        if (garden.Add(herb))
                        {
                            Console.WriteLine($"You plant {herb}.");
                        }
                        else
                        {
                            Console.WriteLine($"There's {herb} here already.");
                        }
                    }
                    else if (line.StartsWith("pick "))
                    {
                        string herb = line.Substring(5);
                        if (garden.Remove(herb))
                        {
                            Console.WriteLine($"You pick the {herb}.");
                        }
                        else
                        {
                            Console.WriteLine($"There's no {herb} to pick.");
                        }
                    }
                    else if (line == "look")
                    {
                        List<string> herbs = new List<string>(garden);
                        herbs.Sort();
                        Console.WriteLine($"Growing: {string.Join(", ", herbs)}");
                    }
                    else
                    {
                        Console.WriteLine("Try plant HERB, pick HERB, look or done.");
                    }
                }
                """,
                """
                The shape of step 8, with a set in place of the dictionaries: ask, read a line, and let each command do one job. The garden ignores capitals, so mint and MINT are one herb. Add's answer says whether the herb was new, and Remove's whether there was one to pick, so neither command needs a check of its own first. look copies the set into a list and sorts it before printing, because a set promises no order.

                Run it and type `plant mint`, `plant sage`, `plant MINT`, `pick sage`, `pick thyme`, `look` and `done`. After each `Command?`, it prints `You plant mint.`, `You plant sage.`, `There's MINT here already.`, `You pick the sage.`, `There's no thyme to pick.` and `Growing: mint`.

                **Try this:** make the garden a plain `HashSet<string> garden = [];`. Now `plant MINT` plants a second mint, because without the comparer, MINT and mint are different strings.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Dictionary<string, int> bag = new() { ["Rope"] = 1, ["Torch"] = 2 };
                TakeOne(bag, "Rope");
                TakeOne(bag, "Torch");
                Console.WriteLine($"{bag.Count} {bag.ContainsKey("Rope")} {bag["Torch"]}");

                void TakeOne(Dictionary<string, int> counts, string name)
                {
                    counts[name]--;
                    if (counts[name] == 0)
                    {
                        counts.Remove(name);
                    }
                }
                """,
                "What does this print?",
                ["1 False 1", "2 True 1", "2 False 1", "1 True 0"],
                0,
                "Taking the only Rope brings its count to 0, so TakeOne removes it: one entry is left, and ContainsKey says False. The Torch goes from 2 to 1 and stays."),
            new PredictQuestion(
                """
                Dictionary<string, int> prices = new(StringComparer.OrdinalIgnoreCase) { ["Lantern"] = 8 };
                prices["LANTERN"] = 9;
                Console.WriteLine($"{prices.Count} {prices["lantern"]}");
                """,
                "What does this print?",
                ["1 9", "2 8", "2 9", "It stops with a KeyNotFoundException"],
                0,
                "The dictionary ignores capitals, so LANTERN is the same key as Lantern, and the indexer replaces its value instead of adding a second entry. lantern finds it too."),
            new PredictQuestion(
                """
                SortedDictionary<string, int> ledger = [];
                ledger["Rope"] = ledger.GetValueOrDefault("Rope") - 2;
                ledger["Iron ore"] = ledger.GetValueOrDefault("Iron ore") + 3;
                ledger["Rope"] = ledger.GetValueOrDefault("Rope") - 2;

                foreach (var (good, amount) in ledger)
                {
                    Console.WriteLine($"{good}: {amount}");
                }
                """,
                "What does this print?",
                ["Iron ore: 3, then Rope: -4", "Rope: -4, then Iron ore: 3", "Rope: -2, then Iron ore: 3, then Rope: -2", "Iron ore: 3, then Rope: -2"],
                0,
                "Each line adds to the good's total, so Rope ends at -4, in one entry. A SortedDictionary gives its entries in key order, so Iron ore comes first, although Rope went in first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.2.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the catalogue",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The trader's ledger` and has:

                    - a record `Good(string Name, int Price)`, with a property `Offer` that gives back half the price, rounded down by integer division (lesson 1.10.1): what the trader pays for one;
                    - an array `goods` holding a Rope (2 gold), a Lantern (8), a Moss salve (6), a Wolf pelt (4), an Iron ore (6) and an Ember blade (40);
                    - a `Dictionary<string, Good>` called `catalogue` that ignores capitals, filled by a foreach that Adds each good under its own name.

                    Test it by looking up the names `ROPE`, `moss SALVE` and `saddle` with TryGetValue. For each one that's found, print the good's own name, its price and her offer; otherwise say there's no such good:

                    ```text
                    Rope: 2 gold, she pays 1
                    Moss salve: 6 gold, she pays 3
                    No such good: saddle
                    ```
                    """,
                ExpectedOutput = "Rope: 2 gold, she pays 1\nMoss salve: 6 gold, she pays 3\nNo such good: saddle",
                MustContain = ["Dictionary<string, Good>", "StringComparer.OrdinalIgnoreCase", "catalogue.Add(", "TryGetValue("],
                MustNotContain = ["pays 1", "pays 3"],
                Hint = "new(StringComparer.OrdinalIgnoreCase) makes a dictionary that ignores capitals (lesson 3.2.9). Offer => Price / 2; goes in the record's body. For the test, loop over an array of the three names: if catalogue.TryGetValue(name, out Good? found), print found's Name, Price and Offer.",
                Solution = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    string[] asked = ["ROPE", "moss SALVE", "saddle"];
                    foreach (string name in asked)
                    {
                        if (catalogue.TryGetValue(name, out Good? found))
                        {
                            Console.WriteLine($"{found.Name}: {found.Price} gold, she pays {found.Offer}");
                        }
                        else
                        {
                            Console.WriteLine($"No such good: {name}");
                        }
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the trader's wares",
                Prompt = """
                    The trader keeps a count of each good she sells. Under the catalogue, add her stock, a `Dictionary<string, int>` that ignores capitals, keyed by each good's own name:

                    ```
                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    ```

                    Then add two local functions after the top-level statements:

                    - `SortedNames(Dictionary<string, int> counts)`, which gives back a new list of a count dictionary's keys, sorted A to Z. A dictionary promises no order, so this is how everything gets shown.
                    - `ShowWares()`, which prints `Wares:`, then a line for each good in stock, in name order, with its price from the catalogue and how many are left.

                    Replace the test lines with these:

                    ```
                    ShowWares();
                    Console.WriteLine($"Ropes left: {stock["ROPE"]}");
                    ```

                    It should print:

                    ```text
                    Wares:
                      Lantern: 8 gold (1 left)
                      Moss salve: 6 gold (2 left)
                      Rope: 2 gold (3 left)
                    Ropes left: 3
                    ```
                    """,
                StarterCode = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    string[] asked = ["ROPE", "moss SALVE", "saddle"];
                    foreach (string name in asked)
                    {
                        if (catalogue.TryGetValue(name, out Good? found))
                        {
                            Console.WriteLine($"{found.Name}: {found.Price} gold, she pays {found.Offer}");
                        }
                        else
                        {
                            Console.WriteLine($"No such good: {name}");
                        }
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
                ExpectedOutput = "Wares:\n  Lantern: 8 gold (1 left)\n  Moss salve: 6 gold (2 left)\n  Rope: 2 gold (3 left)\nRopes left: 3",
                MustContain = ["SortedNames(", "void ShowWares()", ".Sort()"],
                MustNotContain = ["1 left"],
                Hint = "new List<string>(counts.Keys) copies the keys into a list you can Sort and give back. In ShowWares, foreach over SortedNames(stock) and look each name up twice: catalogue[name].Price and stock[name].",
                Solution = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };

                    ShowWares();
                    Console.WriteLine($"Ropes left: {stock["ROPE"]}");

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the hero's bag",
                Prompt = """
                    The hero's bag is a count dictionary too. Under the stock, add the bag and the hero's gold:

                    ```
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    ```

                    Add a local function `ShowBag()` that prints `Bag (6 gold):`, with the hero's gold, then each good in the bag, in name order, as `  Wolf pelt x3`. SortedNames works for any count dictionary, so use it again instead of writing the sorting twice.

                    Replace the test lines with these:

                    ```
                    ShowWares();
                    ShowBag();
                    ```

                    It should print:

                    ```text
                    Wares:
                      Lantern: 8 gold (1 left)
                      Moss salve: 6 gold (2 left)
                      Rope: 2 gold (3 left)
                    Bag (6 gold):
                      Ember blade x1
                      Iron ore x1
                      Wolf pelt x3
                    ```
                    """,
                StarterCode = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };

                    ShowWares();
                    Console.WriteLine($"Ropes left: {stock["ROPE"]}");

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
                ExpectedOutput = "Wares:\n  Lantern: 8 gold (1 left)\n  Moss salve: 6 gold (2 left)\n  Rope: 2 gold (3 left)\nBag (6 gold):\n  Ember blade x1\n  Iron ore x1\n  Wolf pelt x3",
                MustContain = ["void ShowBag()", "SortedNames(bag)"],
                MustNotContain = ["x3"],
                Hint = "ShowBag has the same shape as ShowWares: a heading with the gold in it, then a foreach over SortedNames(bag) printing $\"  {name} x{bag[name]}\".",
                Solution = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;

                    ShowWares();
                    ShowBag();

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.11.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: buying",
                Prompt = """
                    Buying moves a good from the trader's stock to the bag, and gold from the hero to her purse. Under the gold, add `int purse = 3;`, then two local functions:

                    - `TakeOne(Dictionary<string, int> counts, string name)` takes one off a count, and removes the entry when it reaches 0, so a sold-out good leaves the list instead of showing `0 left`.
                    - `Buy(string name)` first checks that the catalogue knows the name and the stock has some. If not, it prints `She has no NAME for sale.`, with the name as the player typed it. Next it checks that the hero's gold covers the price: `You can't afford the Lantern.` Only then does it move the price from the gold to the purse, take one from the stock, add one to the bag with GetValueOrDefault (the tally of lesson 3.2.5), and print `You buy the Rope for 2 gold.` Everything after the first check uses the good's own name.

                    Replace the test lines with these:

                    ```
                    Buy("lantern");
                    Buy("ROPE");
                    Buy("rope");
                    Buy("Rope");
                    Buy("rope");
                    Buy("saddle");
                    ShowWares();
                    ShowBag();
                    Console.WriteLine($"Her purse: {purse} gold");
                    ```

                    It should print:

                    ```text
                    You can't afford the Lantern.
                    You buy the Rope for 2 gold.
                    You buy the Rope for 2 gold.
                    You buy the Rope for 2 gold.
                    She has no rope for sale.
                    She has no saddle for sale.
                    Wares:
                      Lantern: 8 gold (1 left)
                      Moss salve: 6 gold (2 left)
                    Bag (0 gold):
                      Ember blade x1
                      Iron ore x1
                      Rope x3
                      Wolf pelt x3
                    Her purse: 9 gold
                    ```
                    """,
                StarterCode = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;

                    ShowWares();
                    ShowBag();

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
                ExpectedOutput = "You can't afford the Lantern.\nYou buy the Rope for 2 gold.\nYou buy the Rope for 2 gold.\nYou buy the Rope for 2 gold.\nShe has no rope for sale.\nShe has no saddle for sale.\nWares:\n  Lantern: 8 gold (1 left)\n  Moss salve: 6 gold (2 left)\nBag (0 gold):\n  Ember blade x1\n  Iron ore x1\n  Rope x3\n  Wolf pelt x3\nHer purse: 9 gold",
                MustContain = ["void TakeOne(", "void Buy(", ".Remove(", "GetValueOrDefault("],
                MustNotContain = ["Her purse: 9"],
                Hint = "Start Buy with if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name)), printing and returning inside it; after that, good is safe to use. Adding one to the bag is the tally from lesson 3.2.5: bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;",
                Solution = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    int purse = 3;

                    Buy("lantern");
                    Buy("ROPE");
                    Buy("rope");
                    Buy("Rope");
                    Buy("rope");
                    Buy("saddle");
                    ShowWares();
                    ShowBag();
                    Console.WriteLine($"Her purse: {purse} gold");

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }

                    void Buy(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name))
                        {
                            Console.WriteLine($"She has no {name} for sale.");
                            return;
                        }

                        if (gold < good.Price)
                        {
                            Console.WriteLine($"You can't afford the {good.Name}.");
                            return;
                        }

                        gold -= good.Price;
                        purse += good.Price;
                        TakeOne(stock, good.Name);
                        bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;
                        Console.WriteLine($"You buy the {good.Name} for {good.Price} gold.");
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: selling",
                Prompt = """
                    Selling goes the other way, at her offer, and only while her purse can pay. Some goods can never be sold: they're bound to the hero. Under the purse, add a set of them:

                    ```
                    HashSet<string> bound = new(StringComparer.OrdinalIgnoreCase);
                    bound.Add("Ember blade");
                    ```

                    Then add a local function `Sell(string name)`. It makes these checks in order, and stops at the first that fails:

                    1. The catalogue knows the name and the bag has some. If not: `You have no NAME.`, with the name as typed.
                    2. The good isn't bound. If it is: `The Ember blade is bound to you.`
                    3. Her purse holds at least the offer. If not: `She can't afford your Iron ore.`

                    Then it moves the offer from her purse to the hero's gold, takes one from the bag, and prints `You sell the Wolf pelt for 2 gold.`

                    Replace the test lines with these:

                    ```
                    Sell("wolf pelt");
                    Sell("iron ore");
                    Sell("ember blade");
                    Sell("saddle");
                    Sell("moss salve");
                    Buy("ROPE");
                    Sell("IRON ORE");
                    ShowWares();
                    ShowBag();
                    Console.WriteLine($"Her purse: {purse} gold");
                    ```

                    It should print:

                    ```text
                    You sell the Wolf pelt for 2 gold.
                    She can't afford your Iron ore.
                    The Ember blade is bound to you.
                    You have no saddle.
                    You have no moss salve.
                    You buy the Rope for 2 gold.
                    You sell the Iron ore for 3 gold.
                    Wares:
                      Lantern: 8 gold (1 left)
                      Moss salve: 6 gold (2 left)
                      Rope: 2 gold (2 left)
                    Bag (9 gold):
                      Ember blade x1
                      Rope x1
                      Wolf pelt x2
                    Her purse: 0 gold
                    ```
                    """,
                StarterCode = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    int purse = 3;

                    Buy("lantern");
                    Buy("ROPE");
                    Buy("rope");
                    Buy("Rope");
                    Buy("rope");
                    Buy("saddle");
                    ShowWares();
                    ShowBag();
                    Console.WriteLine($"Her purse: {purse} gold");

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }

                    void Buy(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name))
                        {
                            Console.WriteLine($"She has no {name} for sale.");
                            return;
                        }

                        if (gold < good.Price)
                        {
                            Console.WriteLine($"You can't afford the {good.Name}.");
                            return;
                        }

                        gold -= good.Price;
                        purse += good.Price;
                        TakeOne(stock, good.Name);
                        bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;
                        Console.WriteLine($"You buy the {good.Name} for {good.Price} gold.");
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
                ExpectedOutput = "You sell the Wolf pelt for 2 gold.\nShe can't afford your Iron ore.\nThe Ember blade is bound to you.\nYou have no saddle.\nYou have no moss salve.\nYou buy the Rope for 2 gold.\nYou sell the Iron ore for 3 gold.\nWares:\n  Lantern: 8 gold (1 left)\n  Moss salve: 6 gold (2 left)\n  Rope: 2 gold (2 left)\nBag (9 gold):\n  Ember blade x1\n  Rope x1\n  Wolf pelt x2\nHer purse: 0 gold",
                MustContain = ["HashSet<string>", "void Sell(", "bound.Contains("],
                MustNotContain = ["Her purse: 0"],
                Hint = "Sell has the same shape as Buy: guard clauses that print and return, then the changes. bound.Contains(good.Name) is the second check, and TakeOne(bag, good.Name) takes one from the bag.",
                Solution = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    int purse = 3;
                    HashSet<string> bound = new(StringComparer.OrdinalIgnoreCase);
                    bound.Add("Ember blade");

                    Sell("wolf pelt");
                    Sell("iron ore");
                    Sell("ember blade");
                    Sell("saddle");
                    Sell("moss salve");
                    Buy("ROPE");
                    Sell("IRON ORE");
                    ShowWares();
                    ShowBag();
                    Console.WriteLine($"Her purse: {purse} gold");

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }

                    void Buy(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name))
                        {
                            Console.WriteLine($"She has no {name} for sale.");
                            return;
                        }

                        if (gold < good.Price)
                        {
                            Console.WriteLine($"You can't afford the {good.Name}.");
                            return;
                        }

                        gold -= good.Price;
                        purse += good.Price;
                        TakeOne(stock, good.Name);
                        bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;
                        Console.WriteLine($"You buy the {good.Name} for {good.Price} gold.");
                    }

                    void Sell(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !bag.ContainsKey(name))
                        {
                            Console.WriteLine($"You have no {name}.");
                            return;
                        }

                        if (bound.Contains(good.Name))
                        {
                            Console.WriteLine($"The {good.Name} is bound to you.");
                            return;
                        }

                        if (purse < good.Offer)
                        {
                            Console.WriteLine($"She can't afford your {good.Name}.");
                            return;
                        }

                        purse -= good.Offer;
                        gold += good.Offer;
                        TakeOne(bag, good.Name);
                        Console.WriteLine($"You sell the {good.Name} for {good.Offer} gold.");
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the ledger",
                Prompt = """
                    The ledger records every coin that changes hands, good by good: minus the price for what the hero buys, plus the offer for what they sell. It's a tally of gold that's always read A to Z, so keep it in a sorted collection. Write a class `Ledger`, after the record, with:

                    - a private `SortedDictionary<string, int>` of gold for each good;
                    - `Record(string good, int amount)`, which adds amount to that good's total, starting from 0;
                    - a property `Net`, the total of every amount;
                    - `Show()`, which prints `Ledger:`, then each good and its total, with a `+` in front of an amount above 0, then the net, as in the output below.

                    Under the bound set, add `Ledger ledger = new Ledger();`. Then add one line to Buy, `ledger.Record(good.Name, -good.Price);`, and one to Sell, `ledger.Record(good.Name, good.Offer);`, each just before the line it prints.

                    Replace the test lines with these:

                    ```
                    Buy("ROPE");
                    Sell("wolf pelt");
                    Sell("Wolf Pelt");
                    Buy("rope");
                    Sell("iron ore");
                    ShowWares();
                    ShowBag();
                    ledger.Show();
                    ```

                    It should print:

                    ```text
                    You buy the Rope for 2 gold.
                    You sell the Wolf pelt for 2 gold.
                    You sell the Wolf pelt for 2 gold.
                    You buy the Rope for 2 gold.
                    You sell the Iron ore for 3 gold.
                    Wares:
                      Lantern: 8 gold (1 left)
                      Moss salve: 6 gold (2 left)
                      Rope: 2 gold (1 left)
                    Bag (9 gold):
                      Ember blade x1
                      Rope x2
                      Wolf pelt x1
                    Ledger:
                      Iron ore: +3
                      Rope: -4
                      Wolf pelt: +4
                    Net: 3 gold
                    ```
                    """,
                StarterCode = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    int purse = 3;
                    HashSet<string> bound = new(StringComparer.OrdinalIgnoreCase);
                    bound.Add("Ember blade");

                    Sell("wolf pelt");
                    Sell("iron ore");
                    Sell("ember blade");
                    Sell("saddle");
                    Sell("moss salve");
                    Buy("ROPE");
                    Sell("IRON ORE");
                    ShowWares();
                    ShowBag();
                    Console.WriteLine($"Her purse: {purse} gold");

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }

                    void Buy(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name))
                        {
                            Console.WriteLine($"She has no {name} for sale.");
                            return;
                        }

                        if (gold < good.Price)
                        {
                            Console.WriteLine($"You can't afford the {good.Name}.");
                            return;
                        }

                        gold -= good.Price;
                        purse += good.Price;
                        TakeOne(stock, good.Name);
                        bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;
                        Console.WriteLine($"You buy the {good.Name} for {good.Price} gold.");
                    }

                    void Sell(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !bag.ContainsKey(name))
                        {
                            Console.WriteLine($"You have no {name}.");
                            return;
                        }

                        if (bound.Contains(good.Name))
                        {
                            Console.WriteLine($"The {good.Name} is bound to you.");
                            return;
                        }

                        if (purse < good.Offer)
                        {
                            Console.WriteLine($"She can't afford your {good.Name}.");
                            return;
                        }

                        purse -= good.Offer;
                        gold += good.Offer;
                        TakeOne(bag, good.Name);
                        Console.WriteLine($"You sell the {good.Name} for {good.Offer} gold.");
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }
                    """,
                ExpectedOutput = "You buy the Rope for 2 gold.\nYou sell the Wolf pelt for 2 gold.\nYou sell the Wolf pelt for 2 gold.\nYou buy the Rope for 2 gold.\nYou sell the Iron ore for 3 gold.\nWares:\n  Lantern: 8 gold (1 left)\n  Moss salve: 6 gold (2 left)\n  Rope: 2 gold (1 left)\nBag (9 gold):\n  Ember blade x1\n  Rope x2\n  Wolf pelt x1\nLedger:\n  Iron ore: +3\n  Rope: -4\n  Wolf pelt: +4\nNet: 3 gold",
                MustContain = ["SortedDictionary<string, int>", "class Ledger", "ledger.Record("],
                MustNotContain = ["Net: 3"],
                Hint = "Record is the tally again: _gold[good] = _gold.GetValueOrDefault(good) + amount. Net adds up _gold.Values with a foreach. In Show, foreach (var (good, amount) in _gold) gives the entries A to Z, and amount > 0 ? \"+\" : \"\" gives the sign.",
                Solution = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    int purse = 3;
                    HashSet<string> bound = new(StringComparer.OrdinalIgnoreCase);
                    bound.Add("Ember blade");
                    Ledger ledger = new Ledger();

                    Buy("ROPE");
                    Sell("wolf pelt");
                    Sell("Wolf Pelt");
                    Buy("rope");
                    Sell("iron ore");
                    ShowWares();
                    ShowBag();
                    ledger.Show();

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }

                    void Buy(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name))
                        {
                            Console.WriteLine($"She has no {name} for sale.");
                            return;
                        }

                        if (gold < good.Price)
                        {
                            Console.WriteLine($"You can't afford the {good.Name}.");
                            return;
                        }

                        gold -= good.Price;
                        purse += good.Price;
                        TakeOne(stock, good.Name);
                        bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;
                        ledger.Record(good.Name, -good.Price);
                        Console.WriteLine($"You buy the {good.Name} for {good.Price} gold.");
                    }

                    void Sell(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !bag.ContainsKey(name))
                        {
                            Console.WriteLine($"You have no {name}.");
                            return;
                        }

                        if (bound.Contains(good.Name))
                        {
                            Console.WriteLine($"The {good.Name} is bound to you.");
                            return;
                        }

                        if (purse < good.Offer)
                        {
                            Console.WriteLine($"She can't afford your {good.Name}.");
                            return;
                        }

                        purse -= good.Offer;
                        gold += good.Offer;
                        TakeOne(bag, good.Name);
                        ledger.Record(good.Name, good.Offer);
                        Console.WriteLine($"You sell the {good.Name} for {good.Offer} gold.");
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }

                    class Ledger
                    {
                        private readonly SortedDictionary<string, int> _gold = [];

                        public void Record(string good, int amount) => _gold[good] = _gold.GetValueOrDefault(good) + amount;

                        public int Net
                        {
                            get
                            {
                                int net = 0;
                                foreach (int amount in _gold.Values)
                                {
                                    net += amount;
                                }

                                return net;
                            }
                        }

                        public void Show()
                        {
                            Console.WriteLine("Ledger:");
                            foreach (var (good, amount) in _gold)
                            {
                                string sign = amount > 0 ? "+" : "";
                                Console.WriteLine($"  {good}: {sign}{amount}");
                            }

                            Console.WriteLine($"Net: {Net} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: what she'd buy",
                Prompt = """
                    The player wants to know what they could sell her: everything in the bag except the bound goods. That's a set difference. Add a local function `ShowOffers()` that makes a new HashSet of the bag's names, ignoring capitals, takes away the bound set with ExceptWith, copies what's left into a list, sorts it, and prints `She'd buy:` and a line for each, such as `  Iron ore for 3 gold`.

                    Make a new set instead of changing one you already have: ExceptWith changes the set it's called on, and the bag and the bound set must stay as they are.

                    Replace the test lines with these:

                    ```
                    ShowOffers();
                    Sell("iron ore");
                    Buy("ROPE");
                    ShowOffers();
                    ShowWares();
                    ShowBag();
                    ledger.Show();
                    ```

                    It should print:

                    ```text
                    She'd buy:
                      Iron ore for 3 gold
                      Wolf pelt for 2 gold
                    You sell the Iron ore for 3 gold.
                    You buy the Rope for 2 gold.
                    She'd buy:
                      Rope for 1 gold
                      Wolf pelt for 2 gold
                    Wares:
                      Lantern: 8 gold (1 left)
                      Moss salve: 6 gold (2 left)
                      Rope: 2 gold (2 left)
                    Bag (7 gold):
                      Ember blade x1
                      Rope x1
                      Wolf pelt x3
                    Ledger:
                      Iron ore: +3
                      Rope: -2
                    Net: 1 gold
                    ```
                    """,
                StarterCode = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    int purse = 3;
                    HashSet<string> bound = new(StringComparer.OrdinalIgnoreCase);
                    bound.Add("Ember blade");
                    Ledger ledger = new Ledger();

                    Buy("ROPE");
                    Sell("wolf pelt");
                    Sell("Wolf Pelt");
                    Buy("rope");
                    Sell("iron ore");
                    ShowWares();
                    ShowBag();
                    ledger.Show();

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }

                    void Buy(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name))
                        {
                            Console.WriteLine($"She has no {name} for sale.");
                            return;
                        }

                        if (gold < good.Price)
                        {
                            Console.WriteLine($"You can't afford the {good.Name}.");
                            return;
                        }

                        gold -= good.Price;
                        purse += good.Price;
                        TakeOne(stock, good.Name);
                        bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;
                        ledger.Record(good.Name, -good.Price);
                        Console.WriteLine($"You buy the {good.Name} for {good.Price} gold.");
                    }

                    void Sell(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !bag.ContainsKey(name))
                        {
                            Console.WriteLine($"You have no {name}.");
                            return;
                        }

                        if (bound.Contains(good.Name))
                        {
                            Console.WriteLine($"The {good.Name} is bound to you.");
                            return;
                        }

                        if (purse < good.Offer)
                        {
                            Console.WriteLine($"She can't afford your {good.Name}.");
                            return;
                        }

                        purse -= good.Offer;
                        gold += good.Offer;
                        TakeOne(bag, good.Name);
                        ledger.Record(good.Name, good.Offer);
                        Console.WriteLine($"You sell the {good.Name} for {good.Offer} gold.");
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }

                    class Ledger
                    {
                        private readonly SortedDictionary<string, int> _gold = [];

                        public void Record(string good, int amount) => _gold[good] = _gold.GetValueOrDefault(good) + amount;

                        public int Net
                        {
                            get
                            {
                                int net = 0;
                                foreach (int amount in _gold.Values)
                                {
                                    net += amount;
                                }

                                return net;
                            }
                        }

                        public void Show()
                        {
                            Console.WriteLine("Ledger:");
                            foreach (var (good, amount) in _gold)
                            {
                                string sign = amount > 0 ? "+" : "";
                                Console.WriteLine($"  {good}: {sign}{amount}");
                            }

                            Console.WriteLine($"Net: {Net} gold");
                        }
                    }
                    """,
                ExpectedOutput = "She'd buy:\n  Iron ore for 3 gold\n  Wolf pelt for 2 gold\nYou sell the Iron ore for 3 gold.\nYou buy the Rope for 2 gold.\nShe'd buy:\n  Rope for 1 gold\n  Wolf pelt for 2 gold\nWares:\n  Lantern: 8 gold (1 left)\n  Moss salve: 6 gold (2 left)\n  Rope: 2 gold (2 left)\nBag (7 gold):\n  Ember blade x1\n  Rope x1\n  Wolf pelt x3\nLedger:\n  Iron ore: +3\n  Rope: -2\nNet: 1 gold",
                MustContain = ["void ShowOffers()", "ExceptWith("],
                MustNotContain = ["Net: 1"],
                Hint = "new HashSet<string>(bag.Keys, StringComparer.OrdinalIgnoreCase) copies the bag's names into a new set. After sellable.ExceptWith(bound), copy the set into a List<string> and Sort it, as SortedNames does.",
                Solution = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    int purse = 3;
                    HashSet<string> bound = new(StringComparer.OrdinalIgnoreCase);
                    bound.Add("Ember blade");
                    Ledger ledger = new Ledger();

                    ShowOffers();
                    Sell("iron ore");
                    Buy("ROPE");
                    ShowOffers();
                    ShowWares();
                    ShowBag();
                    ledger.Show();

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    void ShowOffers()
                    {
                        HashSet<string> sellable = new HashSet<string>(bag.Keys, StringComparer.OrdinalIgnoreCase);
                        sellable.ExceptWith(bound);
                        List<string> names = new List<string>(sellable);
                        names.Sort();

                        Console.WriteLine("She'd buy:");
                        foreach (string name in names)
                        {
                            Console.WriteLine($"  {name} for {catalogue[name].Offer} gold");
                        }
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }

                    void Buy(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name))
                        {
                            Console.WriteLine($"She has no {name} for sale.");
                            return;
                        }

                        if (gold < good.Price)
                        {
                            Console.WriteLine($"You can't afford the {good.Name}.");
                            return;
                        }

                        gold -= good.Price;
                        purse += good.Price;
                        TakeOne(stock, good.Name);
                        bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;
                        ledger.Record(good.Name, -good.Price);
                        Console.WriteLine($"You buy the {good.Name} for {good.Price} gold.");
                    }

                    void Sell(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !bag.ContainsKey(name))
                        {
                            Console.WriteLine($"You have no {name}.");
                            return;
                        }

                        if (bound.Contains(good.Name))
                        {
                            Console.WriteLine($"The {good.Name} is bound to you.");
                            return;
                        }

                        if (purse < good.Offer)
                        {
                            Console.WriteLine($"She can't afford your {good.Name}.");
                            return;
                        }

                        purse -= good.Offer;
                        gold += good.Offer;
                        TakeOne(bag, good.Name);
                        ledger.Record(good.Name, good.Offer);
                        Console.WriteLine($"You sell the {good.Name} for {good.Offer} gold.");
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }

                    class Ledger
                    {
                        private readonly SortedDictionary<string, int> _gold = [];

                        public void Record(string good, int amount) => _gold[good] = _gold.GetValueOrDefault(good) + amount;

                        public int Net
                        {
                            get
                            {
                                int net = 0;
                                foreach (int amount in _gold.Values)
                                {
                                    net += amount;
                                }

                                return net;
                            }
                        }

                        public void Show()
                        {
                            Console.WriteLine("Ledger:");
                            foreach (var (good, amount) in _gold)
                            {
                                string sign = amount > 0 ? "+" : "";
                                Console.WriteLine($"  {good}: {sign}{amount}");
                            }

                            Console.WriteLine($"Net: {Net} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.2.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player's commands",
                Prompt = """
                    Now the player takes over. Keep the setup, and replace the test lines with a loop that asks `Command?` and reads a line:

                    - `wares`, `bag`, `offers` and `ledger`: show that.
                    - `buy NAME` and `sell NAME`: Buy or Sell, with everything after `buy ` or `sell `.
                    - `done`: stop.
                    - anything else: print `Try wares, bag, offers, buy NAME, sell NAME, ledger or done.`

                    After the loop, print `You leave with G gold.`, with the hero's gold. The sample run in the brief is the test: the same commands must give the same output.
                    """,
                StarterCode = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    int purse = 3;
                    HashSet<string> bound = new(StringComparer.OrdinalIgnoreCase);
                    bound.Add("Ember blade");
                    Ledger ledger = new Ledger();

                    ShowOffers();
                    Sell("iron ore");
                    Buy("ROPE");
                    ShowOffers();
                    ShowWares();
                    ShowBag();
                    ledger.Show();

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    void ShowOffers()
                    {
                        HashSet<string> sellable = new HashSet<string>(bag.Keys, StringComparer.OrdinalIgnoreCase);
                        sellable.ExceptWith(bound);
                        List<string> names = new List<string>(sellable);
                        names.Sort();

                        Console.WriteLine("She'd buy:");
                        foreach (string name in names)
                        {
                            Console.WriteLine($"  {name} for {catalogue[name].Offer} gold");
                        }
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }

                    void Buy(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name))
                        {
                            Console.WriteLine($"She has no {name} for sale.");
                            return;
                        }

                        if (gold < good.Price)
                        {
                            Console.WriteLine($"You can't afford the {good.Name}.");
                            return;
                        }

                        gold -= good.Price;
                        purse += good.Price;
                        TakeOne(stock, good.Name);
                        bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;
                        ledger.Record(good.Name, -good.Price);
                        Console.WriteLine($"You buy the {good.Name} for {good.Price} gold.");
                    }

                    void Sell(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !bag.ContainsKey(name))
                        {
                            Console.WriteLine($"You have no {name}.");
                            return;
                        }

                        if (bound.Contains(good.Name))
                        {
                            Console.WriteLine($"The {good.Name} is bound to you.");
                            return;
                        }

                        if (purse < good.Offer)
                        {
                            Console.WriteLine($"She can't afford your {good.Name}.");
                            return;
                        }

                        purse -= good.Offer;
                        gold += good.Offer;
                        TakeOne(bag, good.Name);
                        ledger.Record(good.Name, good.Offer);
                        Console.WriteLine($"You sell the {good.Name} for {good.Offer} gold.");
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }

                    class Ledger
                    {
                        private readonly SortedDictionary<string, int> _gold = [];

                        public void Record(string good, int amount) => _gold[good] = _gold.GetValueOrDefault(good) + amount;

                        public int Net
                        {
                            get
                            {
                                int net = 0;
                                foreach (int amount in _gold.Values)
                                {
                                    net += amount;
                                }

                                return net;
                            }
                        }

                        public void Show()
                        {
                            Console.WriteLine("Ledger:");
                            foreach (var (good, amount) in _gold)
                            {
                                string sign = amount > 0 ? "+" : "";
                                Console.WriteLine($"  {good}: {sign}{amount}");
                            }

                            Console.WriteLine($"Net: {Net} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Command?\nWares:\n  Lantern: 8 gold (1 left)\n  Moss salve: 6 gold (2 left)\n  Rope: 2 gold (3 left)\nCommand?\nBag (6 gold):\n  Ember blade x1\n  Iron ore x1\n  Wolf pelt x3\nCommand?\nShe'd buy:\n  Iron ore for 3 gold\n  Wolf pelt for 2 gold\nCommand?\nYou can't afford the Lantern.\nCommand?\nYou sell the Wolf pelt for 2 gold.\nCommand?\nShe can't afford your Iron ore.\nCommand?\nThe Ember blade is bound to you.\nCommand?\nYou have no saddle.\nCommand?\nYou buy the Rope for 2 gold.\nCommand?\nYou sell the Iron ore for 3 gold.\nCommand?\nYou buy the Lantern for 8 gold.\nCommand?\nShe has no lantern for sale.\nCommand?\nBag (1 gold):\n  Ember blade x1\n  Lantern x1\n  Rope x1\n  Wolf pelt x2\nCommand?\nLedger:\n  Iron ore: +3\n  Lantern: -8\n  Rope: -2\n  Wolf pelt: +2\nNet: -5 gold\nCommand?\nTry wares, bag, offers, buy NAME, sell NAME, ledger or done.\nCommand?\nYou leave with 1 gold.",
                Input = ["wares", "bag", "offers", "buy lantern", "sell wolf pelt", "sell iron ore", "sell ember blade", "sell saddle", "buy ROPE", "sell IRON ORE", "buy lantern", "buy lantern", "bag", "ledger", "dance", "done"],
                MustContain = ["Console.ReadLine()"],
                MustNotContain = ["You leave with 1"],
                Hint = "A while (true) loop: print Command?, read a line with ?? \"done\" so the loop ends when input runs out, and break on done. Then if and else if: == for the one-word commands, and StartsWith(\"buy \") with Substring(4) for a name to buy, StartsWith(\"sell \") with Substring(5) for one to sell.",
                Solution = """
                    // The trader's ledger
                    Good[] goods =
                    [
                        new Good("Rope", 2),
                        new Good("Lantern", 8),
                        new Good("Moss salve", 6),
                        new Good("Wolf pelt", 4),
                        new Good("Iron ore", 6),
                        new Good("Ember blade", 40)
                    ];
                    Dictionary<string, Good> catalogue = new(StringComparer.OrdinalIgnoreCase);
                    foreach (Good good in goods)
                    {
                        catalogue.Add(good.Name, good);
                    }

                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 3,
                        ["Lantern"] = 1,
                        ["Moss salve"] = 2,
                    };
                    Dictionary<string, int> bag = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Wolf pelt"] = 3,
                        ["Iron ore"] = 1,
                        ["Ember blade"] = 1,
                    };
                    int gold = 6;
                    int purse = 3;
                    HashSet<string> bound = new(StringComparer.OrdinalIgnoreCase);
                    bound.Add("Ember blade");
                    Ledger ledger = new Ledger();

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        if (line == "wares")
                        {
                            ShowWares();
                        }
                        else if (line == "bag")
                        {
                            ShowBag();
                        }
                        else if (line == "offers")
                        {
                            ShowOffers();
                        }
                        else if (line == "ledger")
                        {
                            ledger.Show();
                        }
                        else if (line.StartsWith("buy "))
                        {
                            Buy(line.Substring(4));
                        }
                        else if (line.StartsWith("sell "))
                        {
                            Sell(line.Substring(5));
                        }
                        else
                        {
                            Console.WriteLine("Try wares, bag, offers, buy NAME, sell NAME, ledger or done.");
                        }
                    }

                    Console.WriteLine($"You leave with {gold} gold.");

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void ShowWares()
                    {
                        Console.WriteLine("Wares:");
                        foreach (string name in SortedNames(stock))
                        {
                            Console.WriteLine($"  {name}: {catalogue[name].Price} gold ({stock[name]} left)");
                        }
                    }

                    void ShowBag()
                    {
                        Console.WriteLine($"Bag ({gold} gold):");
                        foreach (string name in SortedNames(bag))
                        {
                            Console.WriteLine($"  {name} x{bag[name]}");
                        }
                    }

                    void ShowOffers()
                    {
                        HashSet<string> sellable = new HashSet<string>(bag.Keys, StringComparer.OrdinalIgnoreCase);
                        sellable.ExceptWith(bound);
                        List<string> names = new List<string>(sellable);
                        names.Sort();

                        Console.WriteLine("She'd buy:");
                        foreach (string name in names)
                        {
                            Console.WriteLine($"  {name} for {catalogue[name].Offer} gold");
                        }
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }

                    void Buy(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !stock.ContainsKey(name))
                        {
                            Console.WriteLine($"She has no {name} for sale.");
                            return;
                        }

                        if (gold < good.Price)
                        {
                            Console.WriteLine($"You can't afford the {good.Name}.");
                            return;
                        }

                        gold -= good.Price;
                        purse += good.Price;
                        TakeOne(stock, good.Name);
                        bag[good.Name] = bag.GetValueOrDefault(good.Name) + 1;
                        ledger.Record(good.Name, -good.Price);
                        Console.WriteLine($"You buy the {good.Name} for {good.Price} gold.");
                    }

                    void Sell(string name)
                    {
                        if (!catalogue.TryGetValue(name, out Good? good) || !bag.ContainsKey(name))
                        {
                            Console.WriteLine($"You have no {name}.");
                            return;
                        }

                        if (bound.Contains(good.Name))
                        {
                            Console.WriteLine($"The {good.Name} is bound to you.");
                            return;
                        }

                        if (purse < good.Offer)
                        {
                            Console.WriteLine($"She can't afford your {good.Name}.");
                            return;
                        }

                        purse -= good.Offer;
                        gold += good.Offer;
                        TakeOne(bag, good.Name);
                        ledger.Record(good.Name, good.Offer);
                        Console.WriteLine($"You sell the {good.Name} for {good.Offer} gold.");
                    }

                    record Good(string Name, int Price)
                    {
                        public int Offer => Price / 2;
                    }

                    class Ledger
                    {
                        private readonly SortedDictionary<string, int> _gold = [];

                        public void Record(string good, int amount) => _gold[good] = _gold.GetValueOrDefault(good) + amount;

                        public int Net
                        {
                            get
                            {
                                int net = 0;
                                foreach (int amount in _gold.Values)
                                {
                                    net += amount;
                                }

                                return net;
                            }
                        }

                        public void Show()
                        {
                            Console.WriteLine("Ledger:");
                            foreach (var (good, amount) in _gold)
                            {
                                string sign = amount > 0 ? "+" : "";
                                Console.WriteLine($"  {good}: {sign}{amount}");
                            }

                            Console.WriteLine($"Net: {Net} gold");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.2.11.d1",
                Prompt = """
                    The trader has sold her only lantern, but the list still shows it with 0 left, and she still seems to have two kinds of goods. TakeOne takes one off the count, but forgets the rest of its job. Fix it so it prints:

                    ```text
                    Kinds of goods: 1
                      Rope (1 left)
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 2,
                        ["Lantern"] = 1,
                    };

                    TakeOne(stock, "lantern");
                    TakeOne(stock, "rope");
                    Console.WriteLine($"Kinds of goods: {stock.Count}");
                    foreach (string name in SortedNames(stock))
                    {
                        Console.WriteLine($"  {name} ({stock[name]} left)");
                    }

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                    }
                    """,
                ExpectedOutput = "Kinds of goods: 1\n  Rope (1 left)",
                Hint = "A count of 0 means there are none left, so the entry should go. After taking one off, check whether the count has reached 0, and Remove the name if it has.",
                Solution = """
                    Dictionary<string, int> stock = new(StringComparer.OrdinalIgnoreCase)
                    {
                        ["Rope"] = 2,
                        ["Lantern"] = 1,
                    };

                    TakeOne(stock, "lantern");
                    TakeOne(stock, "rope");
                    Console.WriteLine($"Kinds of goods: {stock.Count}");
                    foreach (string name in SortedNames(stock))
                    {
                        Console.WriteLine($"  {name} ({stock[name]} left)");
                    }

                    List<string> SortedNames(Dictionary<string, int> counts)
                    {
                        List<string> names = new List<string>(counts.Keys);
                        names.Sort();
                        return names;
                    }

                    void TakeOne(Dictionary<string, int> counts, string name)
                    {
                        counts[name]--;
                        if (counts[name] == 0)
                        {
                            counts.Remove(name);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why are the catalogue, the stock and the bag made with StringComparer.OrdinalIgnoreCase?",
                null,
                ["So rope, ROPE and Rope all find the same good, whatever capitals the player types", "So the names come out in alphabetical order", "So two different goods can share a name", "So lookups are quicker than with the default comparer"],
                0,
                "The comparer decides which keys count as the same. Ignoring capitals means the player's typing never has to match the catalogue exactly."),
            new QuizQuestion(
                "The player types buy ROPE. Why does the program print You buy the Rope for 2 gold, and not You buy the ROPE?",
                null,
                ["Buy prints good.Name, the good's own name from the catalogue, not the text the player typed", "OrdinalIgnoreCase changes the player's text to the stored spelling", "Substring fixes the capitals", "WriteLine starts every name with a capital"],
                0,
                "TryGetValue hands back the Good itself, and its Name is spelt the catalogue's way. The typed text is only used to find it."),
            new QuizQuestion(
                "What does TakeOne do when a count reaches 0?",
                null,
                ["It removes the entry, so the good isn't shown any more and ContainsKey says false", "It leaves the entry at 0, so the good shows as 0 left", "It stops the program with a KeyNotFoundException", "It puts the count back to 1"],
                0,
                "A good with none left shouldn't be on the list at all. Removing the entry also makes Buy and Sell's ContainsKey checks refuse it."),
            new QuizQuestion(
                "Why is the ledger a SortedDictionary, while the stock and the bag are plain dictionaries sorted only when they're shown?",
                null,
                ["The ledger is only ever read A to Z; the stock and the bag are looked up by name far more often than they're shown", "A plain Dictionary can't hold negative numbers", "The stock and the bag never need to be shown in order", "A SortedDictionary can't ignore capitals"],
                0,
                "Each collection is chosen for what's done with it most. A plain Dictionary goes straight to a key, and sorting a copy of its keys now and then is cheap."),
            new QuizQuestion(
                "Why does ShowOffers make a new HashSet of the bag's names, and call ExceptWith on that?",
                null,
                ["ExceptWith changes the set it's called on, so working on a new set leaves the bag and the bound set as they were", "ExceptWith only works on sets of five items or fewer", "A new set keeps the goods in the order they were bought", "bag.Keys sorts the names"],
                0,
                "bound.ExceptWith would take goods out of the bound set, and the bag's Keys has no ExceptWith at all. A new set is a copy that's free to change."),
        ],
        RecapCards =
        [
            new RecapCard("3.2.11.c1", "How does the trader's ledger let the player type a good's name in any capitals?", "The catalogue, the stock and the bag are made with StringComparer.OrdinalIgnoreCase, so a typed name finds its good in any capitals, and messages print the good's own Name, found with TryGetValue."),
            new RecapCard("3.2.11.c2", "How are counts of goods kept, and what happens at 0?", "In a Dictionary<string, int>. Adding one is counts[name] = counts.GetValueOrDefault(name) + 1; TakeOne takes one off, and removes the entry when it reaches 0."),
            new RecapCard("3.2.11.c3", "How does ShowOffers work out what she'd buy?", "A set difference: a new HashSet of the bag's names, ExceptWith the bound set, then copied into a list and sorted for printing."),
            new RecapCard("3.2.11.c4", "How do you plan a program like the trader's ledger?", "From the outside in: for each line of the sample run, ask which job prints it and what it needs. Choose each collection for its job, build and test a step at a time, and add the player's commands last."),
        ],
    };
}
