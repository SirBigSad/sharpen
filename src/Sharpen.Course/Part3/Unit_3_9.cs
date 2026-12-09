namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.9, LINQ in depth: the rest of LINQ's everyday methods, one idea a lesson. SelectMany to flatten a sequence
/// of sequences; GroupBy and its groups; Join to match two tables by a key; GroupJoin, .NET 10's LeftJoin and RightJoin,
/// and the older DefaultIfEmpty way, for items with no match; Distinct and the set operators with their By forms; Zip
/// and Chunk; Aggregate and its accumulator; ToDictionary and ToLookup; .NET 9's Index, CountBy and AggregateBy; LINQ
/// methods of your own, written as generic extension methods; and the traps that make LINQ do work twice, ending with
/// a loot report built from Emberfall's master tables. It's for someone who has finished Parts 1 and 2 and units 3.1 to
/// 3.8. Strings are sorted with StringComparer.Ordinal, and nothing is printed in the order a dictionary, a lookup,
/// CountBy, AggregateBy, Distinct or Except happens to give, so every program prints the same thing on every run.
/// </summary>
internal static class Unit_3_9
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        SelectManyFlattening(),
        GroupByMakingGroups(),
        JoinMatchingByKey(),
        GroupJoinAndLeftJoins(),
        DistinctAndSetOperators(),
        ZipAndChunk(),
        AggregateFoldingASequence(),
        ToDictionaryAndToLookup(),
        IndexCountByAndAggregateBy(),
        WritingYourOwnLinqMethods(),
        LinqPerformanceTraps(),
        ProjectTheLootReport(),
    ];

    private static LessonContent SelectManyFlattening() => new()
    {
        LessonId = "3.9.1",
        Concept = """
            Some sequences hold sequences. Each hero in the party carries a bag of items; each chest holds its loot; each zone has its rooms. Ask the party for its bags with Select (lesson 3.8.3), and you get one bag for each hero: a sequence of lists. But the camp screen wants every item, in one list. To **flatten** is to turn a sequence of sequences into one sequence of all their items. SelectMany does it.

            **Why you'd want it.** The shared inventory wants every item the party carries. The map wants every room of every zone. The loot report wants every drop from every fight, and each fight dropped a few. Each time, the data comes in pieces, one piece for each hero, zone or fight, and the question is about all of it.

            Think of the heroes coming back to the inn and tipping their bags out onto one table. Before, there were three bags; after, there's one heap: Ayla's things, then Bram's, then Cole's. Nothing is lost, and the bags themselves are gone from the table.

            **The smallest program:**

            ```
            List<Hero> party =
            [
                new Hero("Ayla", ["rope", "torch"]),
                new Hero("Bram", ["shield"]),
                new Hero("Cole", ["herbs", "lantern", "map"])
            ];

            IEnumerable<string> allItems = party.SelectMany(hero => hero.Bag);
            Console.WriteLine(string.Join(", ", allItems));

            record Hero(string Name, List<string> Bag);
            ```

            ```text
            rope, torch, shield, herbs, lantern, map
            ```

            **Piece by piece:**

            - Each hero's Bag is a List<string>, written as a collection expression straight into the record.
            - `hero => hero.Bag` gives back a sequence for each hero: her bag. SelectMany wants a lambda that gives back a sequence, and a List<string> is a sequence of strings.
            - SelectMany walks the party. For each hero it walks her bag, and hands out each item in turn: all of Ayla's, then Bram's, then Cole's.
            - The result is an `IEnumerable<string>`: one sequence of strings, not a sequence of lists.
            - Like Select, it's lazy (lesson 3.8.9): nothing is walked until string.Join asks. And the party isn't touched.

            **Select or SelectMany?** Select gives one item out for each item in. `party.Select(hero => hero.Bag)` gives three items, and each of them is a whole list: an `IEnumerable<List<string>>`. Print that with string.Join and you get the name of a .NET type three times. SelectMany gives every item of every inner sequence, so the count can be anything: Cole alone adds three, and a hero with an empty bag adds none.

            **The loop way.** Without SelectMany, flattening is a nested loop (lesson 1.5.8):

            ```
            List<string> allItems = [];
            foreach (Hero hero in party)
            {
                foreach (string item in hero.Bag)
                {
                    allItems.Add(item);
                }
            }
            ```

            **Keeping the outer item.** Flattening loses track of whose item is whose. SelectMany has a second form, with a second lambda that's handed both: `party.SelectMany(hero => hero.Bag, (hero, item) => $"{hero.Name}: {item}")` gives `Ayla: rope`, `Ayla: torch`, `Bram: shield` and so on. The first lambda picks each hero's sequence; the second is called once for each item, with its hero, and says what comes out.

            **In query syntax.** A second from clause does the same job:

            ```
            var lines =
                from hero in party
                from item in hero.Bag
                select $"{hero.Name} carries the {item}";
            ```

            The second from walks each hero's bag, and both range variables can be used after it, in a where or the select.

            **The rules:**

            1. `SelectMany(item => sequence)` gives one sequence holding the items of every inner sequence, in order.
            2. Its lambda must give back a sequence: a list, an array, a string, or a query.
            3. An empty inner sequence adds nothing; the rest carry on.
            4. `SelectMany(item => sequence, (item, inner) => result)` keeps the outer item, so each result can use both.
            5. In query syntax, a second from clause flattens.
            6. It's lazy, like Select, and never changes its source.

            **Common mistakes:**

            - Select when you meant SelectMany: `IEnumerable<string> allItems = party.Select(hero => hero.Bag);` is **CS0266**, Cannot implicitly convert type 'System.Collections.Generic.IEnumerable<System.Collections.Generic.List<string>>' to 'System.Collections.Generic.IEnumerable<string>'. Select made a sequence of lists.
            - Flattening a string by accident. A string is a sequence of chars, so `party.SelectMany(hero => hero.Name)` compiles, and gives `A, y, l, a, B, r, a, m...`: the letters of every name. For one name per hero, use Select.
            - A lambda that doesn't give back a sequence, such as `party.SelectMany(hero => hero.Bag.Count)`: **CS0411**, the type arguments can't be inferred from the usage, because an int isn't a sequence.
            """,
        UnderTheHood = """
            **An iterator with two loops.** SelectMany works like an iterator (lesson 3.4.4) with one foreach inside another and a yield return in the middle. Written by hand for the party, it would be:

            ```
            IEnumerable<string> AllItems(List<Hero> heroes)
            {
                foreach (Hero hero in heroes)
                {
                    foreach (string item in hero.Bag)
                    {
                        yield return item;
                    }
                }
            }
            ```

            That's why it's lazy, and why it stops early when nothing asks for more: `party.SelectMany(hero => hero.Bag).Take(2)` hands out rope and torch, and never opens Bram's bag. LINQ's SelectMany is written once, as a generic method, so it does this for any sequence of sequences.

            **Why "Many".** Select is one in, one out. SelectMany is one in, many out: each hero can add none, one or several items. That's also why its lambda must give back a sequence, not a single value.

            **What query syntax becomes.** C# turns two from clauses into SelectMany's second form. `from hero in party from item in hero.Bag select $"{hero.Name}: {item}"` becomes `party.SelectMany(hero => hero.Bag, (hero, item) => $"{hero.Name}: {item}")`. A where between them becomes a Where on the pairs, so it can test the hero and the item together.
            """,
        Examples =
        [
            new WorkedExample(
                "Everything the party carries",
                """
                List<Hero> party =
                [
                    new Hero("Ayla", ["rope", "torch"]),
                    new Hero("Bram", ["shield"]),
                    new Hero("Cole", ["herbs", "lantern", "map"])
                ];

                IEnumerable<string> allItems = party.SelectMany(hero => hero.Bag);

                Console.WriteLine($"{party.Count} heroes");
                Console.WriteLine($"Items: {string.Join(", ", allItems)}");

                record Hero(string Name, List<string> Bag);
                """,
                """
                This prints:

                ```text
                3 heroes
                Items: rope, torch, shield, herbs, lantern, map
                ```

                The party is three heroes, each with a bag. SelectMany asks each hero for her bag with `hero => hero.Bag`, then hands out the items of the bags one after another: Ayla's two, Bram's one, Cole's three. That's six items from three heroes.

                The party list itself never changes: it still holds three heroes, as the first line shows.

                **Try this:** give Bram an empty bag, `new Hero("Bram", [])`, and work out the second line before you run it.
                """),
            new WorkedExample(
                "One for each chest, or one for each item",
                """
                List<Chest> chests =
                [
                    new Chest("Mossy chest", ["copper ring", "candle"]),
                    new Chest("Iron chest", []),
                    new Chest("Gilded chest", ["silver cup", "ruby", "scroll"])
                ];

                var counts = chests.Select(chest => chest.Loot.Length);
                var loot = chests.SelectMany(chest => chest.Loot);

                Console.WriteLine($"Items per chest: {string.Join(", ", counts)}");
                Console.WriteLine($"All the loot: {string.Join(", ", loot)}");

                record Chest(string Name, string[] Loot);
                """,
                """
                This prints:

                ```text
                Items per chest: 2, 0, 3
                All the loot: copper ring, candle, silver cup, ruby, scroll
                ```

                Select gives one value for each chest: three chests, three counts, including the 0 for the empty iron chest. SelectMany gives one value for each item inside the chests: five in all. The iron chest adds nothing to it, and the gilded chest's items carry straight on after the mossy chest's.

                This time each chest's loot is an array, string[]. SelectMany doesn't mind which kind of sequence the lambda gives back: an array, a list, anything foreach could walk.

                **Try this:** add a fourth chest with one item, and see both lines change.
                """),
            new WorkedExample(
                "Whose item is it?",
                """
                List<Hero> party =
                [
                    new Hero("Ayla", ["rope", "torch"]),
                    new Hero("Bram", ["shield"]),
                    new Hero("Cole", ["herbs", "lantern", "map"])
                ];

                var byMethod = party.SelectMany(hero => hero.Bag, (hero, item) => $"{hero.Name}: {item}");

                var byQuery =
                    from hero in party
                    from item in hero.Bag
                    where item != "torch"
                    select $"{item} ({hero.Name})";

                Console.WriteLine(string.Join(", ", byMethod));
                Console.WriteLine(string.Join(", ", byQuery));

                record Hero(string Name, List<string> Bag);
                """,
                """
                This prints:

                ```text
                Ayla: rope, Ayla: torch, Bram: shield, Cole: herbs, Cole: lantern, Cole: map
                rope (Ayla), shield (Bram), herbs (Cole), lantern (Cole), map (Cole)
                ```

                The first query uses SelectMany's second form. `hero => hero.Bag` picks each hero's bag, as before. Then `(hero, item) => ...` is called once for every item, and it's handed the hero the item came from, so each line can say whose it is.

                The second query says the same in query syntax. The first from walks the party, the second walks each hero's bag, and after that both hero and item can be used: the where leaves out the torch, and the select puts the name after the item.

                **Try this:** change the where to `where hero.Name != "Cole"`, and work out the second line first.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[][] floors = [["hall", "kitchen"], ["crypt"], ["tower", "roof"]];
                var rooms = floors.SelectMany(floor => floor);
                Console.WriteLine(string.Join(" ", rooms));
                """,
                "What does this print?",
                ["hall kitchen crypt tower roof", "hall crypt tower", "The name of a .NET type, three times", "It doesn't compile: floor isn't a room"],
                0,
                "Each floor is an array of rooms, and floor => floor gives that array back as the inner sequence. SelectMany hands out every room of every floor, in order. Select would have given the three arrays, which print as a type's name."),
            new PredictQuestion(
                """
                List<Hero> party = [new Hero("Ayla", ["rope", "torch", "flint"]), new Hero("Bram", []), new Hero("Cole", ["map"])];
                var bags = party.Select(hero => hero.Bag);
                var items = party.SelectMany(hero => hero.Bag);
                Console.WriteLine($"{bags.Count()} and {items.Count()}");

                record Hero(string Name, List<string> Bag);
                """,
                "What does this print?",
                ["3 and 4", "2 and 4", "4 and 4", "3 and 3"],
                0,
                "Select gives one bag for each hero, Bram's empty one included: 3. SelectMany gives every item in the bags: Ayla's 3, Bram's none and Cole's 1, which is 4."),
            new PredictQuestion(
                """
                List<Hero> party = [new Hero("Ayla", ["rope"]), new Hero("Bram", ["shield"])];
                Console.WriteLine(party.SelectMany(hero => hero.Name).Count());

                record Hero(string Name, List<string> Bag);
                """,
                "What does this print?",
                ["8", "2", "1", "It doesn't compile: a name isn't a sequence"],
                0,
                "A string is a sequence of chars, so hero => hero.Name gives SelectMany a sequence of letters for each hero: 4 for Ayla and 4 for Bram. It counts 8 letters. That's a common slip when Select was meant."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Every item in the party",
                Prompt = """
                    Write a program with a record `Hero(string Name, List<string> Bag)` and this party:

                    ```
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["bow", "arrows"]),
                        new Hero("Bram", ["axe"]),
                        new Hero("Cole", ["staff", "candles"])
                    ];
                    ```

                    Flatten the bags into one sequence with SelectMany, and print it with string.Join:

                    ```text
                    Party items: bow, arrows, axe, staff, candles
                    ```
                    """,
                ExpectedOutput = "Party items: bow, arrows, axe, staff, candles",
                MustContain = [".SelectMany(", "record Hero"],
                MustNotContain = ["arrows, axe", "foreach ("],
                Hint = "Copy the shape of the first example: party.SelectMany(hero => hero.Bag) gives an IEnumerable<string> of every item, and string.Join(\", \", ...) puts commas between them.",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["bow", "arrows"]),
                        new Hero("Bram", ["axe"]),
                        new Hero("Cole", ["staff", "candles"])
                    ];

                    IEnumerable<string> items = party.SelectMany(hero => hero.Bag);
                    Console.WriteLine($"Party items: {string.Join(", ", items)}");

                    record Hero(string Name, List<string> Bag);
                    """,
            },
            new Exercise
            {
                Id = "3.9.1.e2",
                Tier = ExerciseTier.Core,
                Title = "From nested loops to SelectMany",
                Prompt = """
                    This program gathers every room of every zone with two loops. Replace the list, both loops and the Add with one SelectMany. It should still print:

                    ```text
                    Rooms to map: Market, Mill, Chapel, Clearing, Hollow, Jetty
                    ```
                    """,
                StarterCode = """
                    List<Zone> zones =
                    [
                        new Zone("Ashford", ["Market", "Mill", "Chapel"]),
                        new Zone("Greywood", ["Clearing", "Hollow"]),
                        new Zone("Saltmarsh", ["Jetty"])
                    ];

                    List<string> rooms = [];
                    foreach (Zone zone in zones)
                    {
                        foreach (string room in zone.Rooms)
                        {
                            rooms.Add(room);
                        }
                    }

                    Console.WriteLine($"Rooms to map: {string.Join(", ", rooms)}");

                    record Zone(string Name, List<string> Rooms);
                    """,
                ExpectedOutput = "Rooms to map: Market, Mill, Chapel, Clearing, Hollow, Jetty",
                MustContain = [".SelectMany("],
                MustNotContain = ["rooms.Add(", "foreach ("],
                Hint = "The inner loop walks zone.Rooms, so that's the sequence each zone gives: zones.SelectMany(zone => zone.Rooms). Its result is an IEnumerable<string>, which string.Join prints the same way.",
                Solution = """
                    List<Zone> zones =
                    [
                        new Zone("Ashford", ["Market", "Mill", "Chapel"]),
                        new Zone("Greywood", ["Clearing", "Hollow"]),
                        new Zone("Saltmarsh", ["Jetty"])
                    ];

                    IEnumerable<string> rooms = zones.SelectMany(zone => zone.Rooms);

                    Console.WriteLine($"Rooms to map: {string.Join(", ", rooms)}");

                    record Zone(string Name, List<string> Rooms);
                    """,
            },
            new Exercise
            {
                Id = "3.9.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Gold from every chest",
                Prompt = """
                    Each chest holds a few piles of coins. Write a program with this jagged array (lesson 1.15.4):

                    ```
                    int[][] chests = [[5, 12], [], [30, 2, 8]];
                    ```

                    Flatten it into one list of piles with SelectMany and ToList, since you'll use it twice. Print the piles, then their total with Sum:

                    ```text
                    Piles: 5, 12, 30, 2, 8
                    Total gold: 57
                    ```
                    """,
                ExpectedOutput = "Piles: 5, 12, 30, 2, 8\nTotal gold: 57",
                MustContain = [".SelectMany(", ".Sum()", ".ToList()"],
                MustNotContain = ["57", "5, 12, 30"],
                Hint = "Each chest is already an int[], so the lambda can give it straight back: chests.SelectMany(chest => chest).ToList(). The empty chest adds nothing.",
                Solution = """
                    int[][] chests = [[5, 12], [], [30, 2, 8]];

                    List<int> piles = chests.SelectMany(chest => chest).ToList();

                    Console.WriteLine($"Piles: {string.Join(", ", piles)}");
                    Console.WriteLine($"Total gold: {piles.Sum()}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The words on the old sign",
                Prompt = """
                    An old sign at the crossroads has two lines of words. Write a program with:

                    ```
                    string[] sign = ["the gate is shut", "the key is lost"];
                    ```

                    Split each line into words with `Split(' ')` (lesson 1.9.5), inside a SelectMany, so you get one sequence of all the words. Keep it with ToList, and print how many words there are and the words themselves:

                    ```text
                    8 words: the, gate, is, shut, the, key, is, lost
                    ```
                    """,
                ExpectedOutput = "8 words: the, gate, is, shut, the, key, is, lost",
                MustContain = [".SelectMany(", ".Split(' ')", ".ToList()"],
                MustNotContain = ["8 words", "gate, is"],
                Hint = "Split gives back a string[] for each line, and an array is a sequence, so it fits SelectMany: sign.SelectMany(line => line.Split(' ')). A list's size is its Count.",
                Solution = """
                    string[] sign = ["the gate is shut", "the key is lost"];

                    List<string> words = sign.SelectMany(line => line.Split(' ')).ToList();

                    Console.WriteLine($"{words.Count} words: {string.Join(", ", words)}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: who carries what",
                Prompt = """
                    Without looking back, write a program with a record `Hero(string Name, List<string> Bag)` and this party:

                    ```
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["rope", "torch"]),
                        new Hero("Bram", ["shield"]),
                        new Hero("Cole", ["map"])
                    ];
                    ```

                    Use SelectMany's second form, the one with two lambdas, to make a line for every item that says whose it is. Print each with foreach:

                    ```text
                    Ayla carries the rope
                    Ayla carries the torch
                    Bram carries the shield
                    Cole carries the map
                    ```
                    """,
                ExpectedOutput = "Ayla carries the rope\nAyla carries the torch\nBram carries the shield\nCole carries the map",
                MustContain = [".SelectMany(", "foreach ("],
                MustNotContain = ["carries the rope", "Ayla carries"],
                Hint = "The first lambda picks the bag: hero => hero.Bag. The second is handed the hero and one item: (hero, item) => $\"{hero.Name} carries the {item}\".",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["rope", "torch"]),
                        new Hero("Bram", ["shield"]),
                        new Hero("Cole", ["map"])
                    ];

                    var lines = party.SelectMany(hero => hero.Bag, (hero, item) => $"{hero.Name} carries the {item}");

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    record Hero(string Name, List<string> Bag);
                    """,
            },
            new Exercise
            {
                Id = "3.9.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two from clauses",
                Prompt = """
                    Finish this program with a query in query syntax. It starts `from hero in party`, has a second from clause over `hero.Bag`, keeps only the items that start with `h`, and selects a line with the hero's name and the item. Print each line:

                    ```text
                    Ayla: healing draught
                    Bram: hammer
                    Bram: honey cake
                    ```
                    """,
                StarterCode = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["rope", "healing draught"]),
                        new Hero("Bram", ["hammer", "honey cake"]),
                        new Hero("Cole", ["map"])
                    ];

                    // Write the query here, in query syntax, and print each line it gives.

                    record Hero(string Name, List<string> Bag);
                    """,
                ExpectedOutput = "Ayla: healing draught\nBram: hammer\nBram: honey cake",
                MustContain = ["from hero in party", "from item in hero.Bag", "where ", "select "],
                MustNotContain = [".SelectMany(", "Ayla: healing"],
                Hint = "After from hero in party comes from item in hero.Bag. Then both names can be used: where item.StartsWith(\"h\"), and select $\"{hero.Name}: {item}\".",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["rope", "healing draught"]),
                        new Hero("Bram", ["hammer", "honey cake"]),
                        new Hero("Cole", ["map"])
                    ];

                    var lines =
                        from hero in party
                        from item in hero.Bag
                        where item.StartsWith("h")
                        select $"{hero.Name}: {item}";

                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }

                    record Hero(string Name, List<string> Bag);
                    """,
            },
            new Exercise
            {
                Id = "3.9.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The best rewards on the board",
                Prompt = """
                    Each quest on the board offers a few rewards. Write a program with records `Quest(string Title, List<Item> Rewards)` and `Item(string Name, int Price)`, and this board:

                    ```
                    List<Quest> board =
                    [
                        new Quest("Wolves at the mill", [new Item("Wolf pelt", 4), new Item("Iron dagger", 12)]),
                        new Quest("The drowned bell", [new Item("Silver ring", 30)]),
                        new Quest("Herbs for the healer", [new Item("Healing draught", 8), new Item("Oak shield", 18)])
                    ];
                    ```

                    In one chain, flatten every quest's rewards, keep those worth at least 10 gold, and sort them dearest first. Print each:

                    ```text
                    Silver ring: 30 gold
                    Oak shield: 18 gold
                    Iron dagger: 12 gold
                    ```
                    """,
                ExpectedOutput = "Silver ring: 30 gold\nOak shield: 18 gold\nIron dagger: 12 gold",
                MustContain = [".SelectMany(", ".Where(", ".OrderByDescending("],
                MustNotContain = ["Silver ring: 30", "30 gold"],
                Hint = "After board.SelectMany(quest => quest.Rewards), each item in the chain is an Item, so the next steps are .Where(item => item.Price >= 10) and .OrderByDescending(item => item.Price).",
                Solution = """
                    List<Quest> board =
                    [
                        new Quest("Wolves at the mill", [new Item("Wolf pelt", 4), new Item("Iron dagger", 12)]),
                        new Quest("The drowned bell", [new Item("Silver ring", 30)]),
                        new Quest("Herbs for the healer", [new Item("Healing draught", 8), new Item("Oak shield", 18)])
                    ];

                    var best = board
                        .SelectMany(quest => quest.Rewards)
                        .Where(item => item.Price >= 10)
                        .OrderByDescending(item => item.Price);

                    foreach (Item item in best)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                    }

                    record Quest(string Title, List<Item> Rewards);
                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.9.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Fair fights in the training yard",
                Prompt = """
                    In the training yard, every hero may spar with every beast in the pens, but only when the beast's level is no higher than the hero's. Write a program with records `Hero(string Name, int Level)` and `Monster(string Name, int Level)`, and:

                    ```
                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3), new Hero("Cole", 1)];
                    List<Monster> foes = [new Monster("Rat swarm", 1), new Monster("Wolf", 2), new Monster("Bandit", 4)];
                    ```

                    Write the pairings as one query in query syntax, starting `from hero in party`, with a second from clause `from foe in foes`, a where for the fair fights, and a select that makes a line such as `Ayla vs Wolf`. Materialise it with ToList, print each fight, then how many fights are fair out of every possible pairing, worked out from the two lists' Counts:

                    ```text
                    Ayla vs Rat swarm
                    Ayla vs Wolf
                    Ayla vs Bandit
                    Bram vs Rat swarm
                    Bram vs Wolf
                    Cole vs Rat swarm
                    6 fair fights out of 9.
                    ```
                    """,
                ExpectedOutput = "Ayla vs Rat swarm\nAyla vs Wolf\nAyla vs Bandit\nBram vs Rat swarm\nBram vs Wolf\nCole vs Rat swarm\n6 fair fights out of 9.",
                MustContain = ["from hero in party", "from foe in foes", "where ", ".ToList()", "party.Count", "foes.Count"],
                MustNotContain = ["Ayla vs", "6 fair", "out of 9"],
                Hint = "A query in brackets can have a method called on it: (from hero in party from foe in foes where foe.Level <= hero.Level select $\"{hero.Name} vs {foe.Name}\").ToList(). Every possible pairing is party.Count * foes.Count.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", 5), new Hero("Bram", 3), new Hero("Cole", 1)];
                    List<Monster> foes = [new Monster("Rat swarm", 1), new Monster("Wolf", 2), new Monster("Bandit", 4)];

                    List<string> fights =
                        (from hero in party
                         from foe in foes
                         where foe.Level <= hero.Level
                         select $"{hero.Name} vs {foe.Name}").ToList();

                    foreach (string fight in fights)
                    {
                        Console.WriteLine(fight);
                    }

                    Console.WriteLine($"{fights.Count} fair fights out of {party.Count * foes.Count}.");

                    record Hero(string Name, int Level);
                    record Monster(string Name, int Level);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.1.d1",
                Prompt = """
                    This program should print `rope, torch, shield`, but it doesn't compile: error **CS0266**, Cannot implicitly convert type 'System.Collections.Generic.IEnumerable<System.Collections.Generic.List<string>>' to 'System.Collections.Generic.IEnumerable<string>'. Fix the query, and keep allItems an IEnumerable<string>.
                    """,
                BrokenCode = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["rope", "torch"]),
                        new Hero("Bram", ["shield"])
                    ];

                    IEnumerable<string> allItems = party.Select(hero => hero.Bag);
                    Console.WriteLine(string.Join(", ", allItems));

                    record Hero(string Name, List<string> Bag);
                    """,
                ExpectedOutput = "rope, torch, shield",
                Hint = "Select gives one item out for each hero, and here each of those is a whole List<string>. Which method gives every item of every bag instead?",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["rope", "torch"]),
                        new Hero("Bram", ["shield"])
                    ];

                    IEnumerable<string> allItems = party.SelectMany(hero => hero.Bag);
                    Console.WriteLine(string.Join(", ", allItems));

                    record Hero(string Name, List<string> Bag);
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.1.d2",
                Prompt = """
                    This program should print the party's items:

                    ```text
                    rope, torch, shield
                    ```

                    It compiles, but it prints `A, y, l, a, B, r, a, m` instead. Fix it.
                    """,
                BrokenCode = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["rope", "torch"]),
                        new Hero("Bram", ["shield"])
                    ];

                    var allItems = party.SelectMany(hero => hero.Name);
                    Console.WriteLine(string.Join(", ", allItems));

                    record Hero(string Name, List<string> Bag);
                    """,
                ExpectedOutput = "rope, torch, shield",
                Hint = "A string is a sequence of chars, so SelectMany happily flattens each name into its letters. Which property holds the sequence you want flattened?",
                Solution = """
                    List<Hero> party =
                    [
                        new Hero("Ayla", ["rope", "torch"]),
                        new Hero("Bram", ["shield"])
                    ];

                    var allItems = party.SelectMany(hero => hero.Bag);
                    Console.WriteLine(string.Join(", ", allItems));

                    record Hero(string Name, List<string> Bag);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does SelectMany do?",
                null,
                ["Turns a sequence of sequences into one sequence of all their items", "Picks several items out of a sequence at once", "Runs Select several times in a row", "Makes many copies of each item"],
                0,
                "SelectMany flattens: its lambda gives a sequence for each item, and it hands out the items of all those sequences, one after another."),
            new QuizQuestion(
                "What type is allRolls?",
                "int[][] rolls = [[1, 2], [3]];\nvar allRolls = rolls.SelectMany(fight => fight);",
                ["IEnumerable<int>", "IEnumerable<int[]>", "int[][]", "int"],
                0,
                "Each fight is an int[], a sequence of ints, and SelectMany hands out the ints of all of them, so the result is an IEnumerable<int>. Select would have given an IEnumerable<int[]>."),
            new QuizQuestion(
                "A party of 3 heroes carries 2 items each. How many items do party.Select(hero => hero.Bag) and party.SelectMany(hero => hero.Bag) give?",
                null,
                ["3 bags from Select, 6 items from SelectMany", "6 from both", "3 from both", "6 bags from Select, 3 items from SelectMany"],
                0,
                "Select is one out for each one in, so it gives the 3 bags. SelectMany gives every item inside them: 3 times 2 is 6."),
            new QuizQuestion(
                "What does C# turn the second from clause of this query into?",
                "from hero in party\nfrom item in hero.Bag\nselect item",
                ["A SelectMany call", "A second Select call", "A nested Where call", "A new list"],
                0,
                "Two from clauses flatten: C# writes a SelectMany, using its second form so that both hero and item can be used after it."),
            new QuizQuestion(
                "One hero in the party has an empty bag. What does SelectMany do with her?",
                null,
                ["Nothing: her empty bag adds no items, and the others' items still come out", "It stops with an InvalidOperationException", "It adds a null for her", "It stops at her and ignores the heroes after her"],
                0,
                "An empty inner sequence simply has nothing to hand out. SelectMany moves on to the next hero's bag."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.1.c1", "What does it mean to flatten a sequence?", "To turn a sequence of sequences, such as each hero's bag, into one sequence of all their items."),
            new RecapCard("3.9.1.c2", "What's the difference between Select and SelectMany?", "Select gives one item out for each item in. SelectMany's lambda gives a sequence for each item, and it hands out every item of those sequences."),
            new RecapCard("3.9.1.c3", "How do you keep track of whose item is whose when flattening?", "Use SelectMany's second form: party.SelectMany(hero => hero.Bag, (hero, item) => ...), whose second lambda is handed both."),
            new RecapCard("3.9.1.c4", "How do you flatten in query syntax?", "With a second from clause: from hero in party from item in hero.Bag select item."),
        ],
    };

    private static LessonContent GroupByMakingGroups() => new()
    {
        LessonId = "3.9.2",
        Concept = """
            Where splits a sequence in two: the items that pass, and the rest. Often you want it split into many piles at once: the bestiary by family, the loot by rarity, the quests by zone. GroupBy does that. A **group** is items that share a key, gathered together. GroupBy makes one group for each key.

            **Why you'd want it.** The hunter's journal lists the bestiary under a heading for each family. The loot report shows how much of each rarity you found. The quest log counts the quests in each zone. Each of those is "for each kind of thing, these things", and the kinds come from the data itself: you don't have to list them first.

            Think of the post at the inn. The innkeeper sorts each letter into a pigeonhole by the name on the front. Each pigeonhole has a name on it and holds every letter for that person, in the order they arrived. Nobody had to make a list of names first: a new name simply gets a new hole.

            **The smallest program:**

            ```
            List<Monster> bestiary =
            [
                new Monster("Wolf", "Beast", 2, 40),
                new Monster("Ghoul", "Undead", 5, 75),
                new Monster("Rat swarm", "Beast", 1, 25),
                new Monster("Ash wraith", "Spirit", 7, 90),
                new Monster("Grave knight", "Undead", 9, 180)
            ];

            var families = bestiary.GroupBy(m => m.Family);

            foreach (var family in families)
            {
                Console.WriteLine($"{family.Key}: {string.Join(", ", family.Select(m => m.Name))}");
            }

            record Monster(string Name, string Family, int Level, int Health);
            ```

            ```text
            Beast: Wolf, Rat swarm
            Undead: Ghoul, Grave knight
            Spirit: Ash wraith
            ```

            **Piece by piece:**

            - `m => m.Family` picks each monster's key: the pile it goes in. It's the same shape of lambda as OrderBy's sort key.
            - GroupBy gives back a sequence of groups. Its full type is `IEnumerable<IGrouping<string, Monster>>`, so var keeps it short (lesson 3.8.3).
            - Each group is an `IGrouping<string, Monster>`. That's a sequence of monsters, so foreach, Select and Count work on it, with one extra: a Key property, the family they all share.
            - `family.Key` is "Beast" in the first group, and `family.Select(m => m.Name)` turns that group's monsters into names.

            **The order.** Groups come out in the order their first item appears: Wolf comes first, so Beast is the first group; Ghoul comes next, so Undead is second. Inside each group, the items keep the order they had. Nothing is sorted. For groups in order of their keys, sort them: `.OrderBy(family => family.Key, StringComparer.Ordinal)`.

            **Summing up each group.** A group is a sequence, so lesson 3.8.7's methods work on it. Select can turn each group into a line: `families.Select(family => $"{family.Key}: {family.Count()} monsters, {family.Sum(m => m.Health)} health")`. Every group has at least one item, so Average, Min and Max never meet an empty one.

            **What goes in the groups.** A second lambda picks what each group holds: `bestiary.GroupBy(m => m.Family, m => m.Name)` makes groups of names, IGrouping<string, string>, keyed by family.

            **Keys that are nearly the same.** "Beast" and "beast" are different strings, so they make two groups. Hand GroupBy an equality comparer (lesson 3.2.9), and they share one: `drops.GroupBy(drop => drop, StringComparer.OrdinalIgnoreCase)`. The group's Key is the first spelling met.

            **In query syntax.** Lesson 3.8.10 said a query ends with select or group. `from m in bestiary group m by m.Family` gives the same groups as GroupBy, and `group m.Name by m.Family` groups the names. To carry on after grouping, add into and a name for each group:

            ```
            var summary =
                from m in bestiary
                group m by m.Family into family
                orderby family.Key
                select $"{family.Key}: {family.Count()}";
            ```

            **The rules:**

            1. `GroupBy(item => key)` gives a sequence of groups, one for each different key.
            2. Each group is an IGrouping: its Key, and its items, which you walk like any sequence.
            3. Groups come in the order their first item appeared, and each group's items keep their order. Sort the groups by Key when you want them in order.
            4. Summarise each group with Select and the methods of lesson 3.8.7.
            5. A second lambda picks what goes in each group; a comparer decides which keys count as the same.
            6. In query syntax, `group item by key` ends a query, and `into name` carries it on.

            **Common mistakes:**

            - Printing a group: `Console.WriteLine(family)` prints the name of a .NET type. Print family.Key, and walk the group for its items.
            - `family.Name` is **CS1061**, 'IGrouping<string, Monster>' does not contain a definition for 'Name'. A group isn't a monster: it holds monsters.
            - Expecting the groups in alphabetical order. They come in the order the keys were first met.
            - Two groups for one key because of capitals or spaces. Pass StringComparer.OrdinalIgnoreCase, or tidy the keys first.
            """,
        UnderTheHood = """
            **It reads everything first.** GroupBy can't hand out the first group until it has read every item, because the very last monster might belong in the first group. So the first time something asks for a group, GroupBy walks the whole source once, filing each item under its key, the way a dictionary finds an entry by its key (lesson 3.2.1). Then it hands out the finished groups, in the order their keys were first met. Like every LINQ method that gives back a sequence, it waits until it's walked (lesson 3.8.9), and walk it twice and it does all the grouping twice.

            **What a group is.** IGrouping<TKey, TElement> is an interface from System.Linq. It's an IEnumerable<TElement> with one more member, Key. You never make one yourself: GroupBy does. Because it's a sequence, everything that works on sequences works on a group, including another GroupBy.

            **What query syntax becomes.** `group m by m.Family` becomes `bestiary.GroupBy(m => m.Family)`, and `group m.Name by m.Family` becomes `bestiary.GroupBy(m => m.Family, m => m.Name)`. into starts a new query whose range variable is each group, so the clauses after it, such as orderby and select, work on groups, not monsters.

            **The tally, done for you.** Lesson 3.2.5 kept a count for each kind in a dictionary, by hand. GroupBy does the filing for you, keeps the items themselves, and gives the groups in an order you can rely on. For counts alone, lesson 3.9.9 shows an even shorter way.
            """,
        Examples =
        [
            new WorkedExample(
                "The bestiary by family",
                """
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

                var families = bestiary.GroupBy(m => m.Family);

                foreach (var family in families)
                {
                    Console.WriteLine($"{family.Key}: {string.Join(", ", family.Select(m => m.Name))}");
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Beast: Wolf, Rat swarm, Cave bear
                Undead: Ghoul, Grave knight, Bone archer
                Spirit: Ash wraith, Bog wisp
                Humanoid: Bandit, Marsh hag
                ```

                This is the whole bestiary of lesson 3.8.12. GroupBy files each monster under its family. The Wolf comes first in the list, so Beast is the first group; the Ghoul makes Undead the second, the Ash wraith Spirit the third, and the Bandit Humanoid the fourth.

                Inside each group, the monsters keep the bestiary's order: Wolf, Rat swarm, then Cave bear.

                **Try this:** change the key to `m => m.Level`, and see which levels share a line.
                """),
            new WorkedExample(
                "A line for each family",
                """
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

                var summary = bestiary
                    .GroupBy(m => m.Family)
                    .OrderBy(family => family.Key, StringComparer.Ordinal)
                    .Select(family => $"{family.Key}: {family.Count()} monsters, {family.Sum(m => m.Health)} health, toughest {family.MaxBy(m => m.Health)?.Name}");

                foreach (string line in summary)
                {
                    Console.WriteLine(line);
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Beast: 3 monsters, 175 health, toughest Cave bear
                Humanoid: 2 monsters, 145 health, toughest Marsh hag
                Spirit: 2 monsters, 120 health, toughest Ash wraith
                Undead: 3 monsters, 300 health, toughest Grave knight
                ```

                A pipeline of three steps (lesson 3.8.11). GroupBy makes the four groups. OrderBy sorts the groups by their Key, with StringComparer.Ordinal, so the families come out A to Z. Select turns each group into one line.

                Inside that lambda, family is a group of monsters, so Count, Sum and MaxBy work on it as on any sequence: the Beasts' health is 40 + 25 + 110, which is 175. MaxBy's result can be null for an empty sequence, so the `?.` keeps the compiler happy, though a group is never empty.

                **Try this:** add `, average level {family.Average(m => m.Level):F1}` to the line.
                """),
            new WorkedExample(
                "Loot by rarity, in query syntax",
                """
                List<Item> loot =
                [
                    new Item("Wolf pelt", "Common", 4),
                    new Item("Silver ring", "Rare", 30),
                    new Item("Healing draught", "Common", 8),
                    new Item("Oak shield", "Uncommon", 18),
                    new Item("Iron dagger", "Common", 12),
                    new Item("Ember amulet", "Epic", 120)
                ];

                var byRarity =
                    from item in loot
                    group item.Name by item.Rarity into rarity
                    select $"{rarity.Key} ({rarity.Count()}): {string.Join(", ", rarity)}";

                foreach (string line in byRarity)
                {
                    Console.WriteLine(line);
                }

                record Item(string Name, string Rarity, int Price);
                """,
                """
                This prints:

                ```text
                Common (3): Wolf pelt, Healing draught, Iron dagger
                Rare (1): Silver ring
                Uncommon (1): Oak shield
                Epic (1): Ember amulet
                ```

                `group item.Name by item.Rarity` groups the items' names, not the items, so each group is an IGrouping<string, string>, and string.Join can print it straight away.

                `into rarity` gives each group the name rarity, and the query carries on: the select makes one line for each group, with its key and its count.

                The rarities come in the order they were first met: Common, Rare, Uncommon, Epic. That isn't the order a player expects, but it's the order GroupBy promises.

                **Try this:** group `item.Price` instead of `item.Name`, and print `rarity.Sum()` in each line.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [3, 6, 3, 1, 6, 3];
                foreach (var face in rolls.GroupBy(roll => roll))
                {
                    Console.WriteLine($"{face.Key} x{face.Count()}");
                }
                """,
                "What does this print?",
                ["3 x3, then 6 x2, then 1 x1", "1 x1, then 3 x3, then 6 x2", "3 x6", "3 x1, 6 x1, 3 x1, 1 x1, 6 x1, 3 x1"],
                0,
                "Each roll is its own key, so the three 3s share a group, and so do the two 6s. Groups come in the order their first item appeared: 3, then 6, then 1. GroupBy never sorts."),
            new PredictQuestion(
                """
                string[] drops = ["pelt", "Pelt", "fang", "pelt"];
                Console.WriteLine(drops.GroupBy(drop => drop).Count());
                """,
                "What does this print?",
                ["3", "2", "4", "1"],
                0,
                "The keys are compared exactly, so \"pelt\" and \"Pelt\" are different keys. That makes three groups: pelt (twice), Pelt and fang. With StringComparer.OrdinalIgnoreCase it would be 2."),
            new PredictQuestion(
                """
                List<Monster> bestiary =
                [
                    new Monster("Wolf", "Beast"),
                    new Monster("Ghoul", "Undead"),
                    new Monster("Rat swarm", "Beast"),
                    new Monster("Ash wraith", "Spirit")
                ];

                var families = bestiary.GroupBy(m => m.Family);
                Console.WriteLine($"{families.Count()} families, {families.First().Count()} in the first");

                record Monster(string Name, string Family);
                """,
                "What does this print?",
                ["3 families, 2 in the first", "4 families, 1 in the first", "3 families, 1 in the first", "It doesn't compile: a group has no Count"],
                0,
                "There are three different families, so three groups. The first is Beast, because the Wolf comes first, and it holds the Wolf and the Rat swarm. A group is a sequence, so Count() works on it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Rolls by face",
                Prompt = """
                    Write a program with `int[] rolls = [4, 2, 4, 6, 2, 4];`. Group the rolls by their own value with GroupBy, and print each group's key and how many rolls it holds:

                    ```text
                    4 x3
                    2 x2
                    6 x1
                    ```
                    """,
                ExpectedOutput = "4 x3\n2 x2\n6 x1",
                MustContain = [".GroupBy(", ".Key"],
                MustNotContain = ["4 x3", "x3"],
                Hint = "Each roll is its own key: rolls.GroupBy(roll => roll). Walk the groups with foreach, and print $\"{face.Key} x{face.Count()}\".",
                Solution = """
                    int[] rolls = [4, 2, 4, 6, 2, 4];

                    foreach (var face in rolls.GroupBy(roll => roll))
                    {
                        Console.WriteLine($"{face.Key} x{face.Count()}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The journal's headings",
                Prompt = """
                    Write a program with this bestiary:

                    ```
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Marsh hag", "Humanoid", 6, 85)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    Group the monsters by family, and print each family with the names of its monsters:

                    ```text
                    Beast: Wolf, Cave bear
                    Undead: Ghoul, Grave knight
                    Humanoid: Bandit, Marsh hag
                    ```
                    """,
                ExpectedOutput = "Beast: Wolf, Cave bear\nUndead: Ghoul, Grave knight\nHumanoid: Bandit, Marsh hag",
                MustContain = [".GroupBy(", ".Key"],
                MustNotContain = ["Beast: Wolf", "Wolf, Cave bear"],
                Hint = "bestiary.GroupBy(m => m.Family) gives the groups. For each one, family.Key is the heading, and family.Select(m => m.Name) gives the names to join.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Marsh hag", "Humanoid", 6, 85)
                    ];

                    var families = bestiary.GroupBy(m => m.Family);

                    foreach (var family in families)
                    {
                        Console.WriteLine($"{family.Key}: {string.Join(", ", family.Select(m => m.Name))}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.9.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Quests in each zone",
                Prompt = """
                    A quest's id tells the truth: Z01-Q004 is zone 1, quest 4, and its first three characters name the zone. Write a program with:

                    ```
                    string[] quests = ["Z01-Q001", "Z02-Q003", "Z01-Q004", "Z03-Q001", "Z02-Q005", "Z01-Q007"];
                    ```

                    Group the ids by their zone, `id.Substring(0, 3)` (lesson 1.9.4), and print each zone with how many quests it has:

                    ```text
                    Z01: 3
                    Z02: 2
                    Z03: 1
                    ```
                    """,
                ExpectedOutput = "Z01: 3\nZ02: 2\nZ03: 1",
                MustContain = [".GroupBy(", ".Substring(0, 3)", ".Count()"],
                MustNotContain = ["Z01: 3", "Z02: 2"],
                Hint = "The key is worked out from each id: quests.GroupBy(id => id.Substring(0, 3)). Each group's Key is the zone, and Count() is how many ids share it.",
                Solution = """
                    string[] quests = ["Z01-Q001", "Z02-Q003", "Z01-Q004", "Z03-Q001", "Z02-Q005", "Z01-Q007"];

                    foreach (var zone in quests.GroupBy(id => id.Substring(0, 3)))
                    {
                        Console.WriteLine($"{zone.Key}: {zone.Count()}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Families from A to Z",
                Prompt = """
                    This program counts the monsters in each family, but the families come out in the order they were first met. Sort the groups by their Key, with StringComparer.Ordinal, so it prints:

                    ```text
                    Beast: 3
                    Humanoid: 2
                    Spirit: 2
                    Undead: 3
                    ```
                    """,
                StarterCode = """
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

                    var families = bestiary.GroupBy(m => m.Family);

                    foreach (var family in families)
                    {
                        Console.WriteLine($"{family.Key}: {family.Count()}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Beast: 3\nHumanoid: 2\nSpirit: 2\nUndead: 3",
                MustContain = [".GroupBy(", ".OrderBy(", "StringComparer.Ordinal"],
                MustNotContain = ["Humanoid: 2"],
                Hint = "The groups are a sequence like any other, so OrderBy can follow GroupBy. Each group's sort key is its Key: .OrderBy(family => family.Key, StringComparer.Ordinal).",
                Solution = """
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

                    var families = bestiary
                        .GroupBy(m => m.Family)
                        .OrderBy(family => family.Key, StringComparer.Ordinal);

                    foreach (var family in families)
                    {
                        Console.WriteLine($"{family.Key}: {family.Count()}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.9.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: names by rarity",
                Prompt = """
                    Without looking back, write a program with a record `Item(string Name, string Rarity, int Price)` and this loot:

                    ```
                    List<Item> loot =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Iron dagger", "Common", 12),
                        new Item("Silver ring", "Rare", 30),
                        new Item("Bear claw", "Uncommon", 9)
                    ];
                    ```

                    Group the items' names by rarity, using GroupBy's second lambda so each group holds names, not items. Print each group:

                    ```text
                    Common: Wolf pelt, Iron dagger
                    Uncommon: Oak shield, Bear claw
                    Rare: Silver ring
                    ```
                    """,
                ExpectedOutput = "Common: Wolf pelt, Iron dagger\nUncommon: Oak shield, Bear claw\nRare: Silver ring",
                MustContain = [".GroupBy(", ".Key"],
                MustNotContain = ["Common: Wolf", "Oak shield, Bear claw", ".Select("],
                Hint = "The first lambda picks the key, the second what goes in the group: loot.GroupBy(item => item.Rarity, item => item.Name). Then each group is a sequence of names, ready for string.Join.",
                Solution = """
                    List<Item> loot =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Iron dagger", "Common", 12),
                        new Item("Silver ring", "Rare", 30),
                        new Item("Bear claw", "Uncommon", 9)
                    ];

                    var byRarity = loot.GroupBy(item => item.Rarity, item => item.Name);

                    foreach (var rarity in byRarity)
                    {
                        Console.WriteLine($"{rarity.Key}: {string.Join(", ", rarity)}");
                    }

                    record Item(string Name, string Rarity, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.9.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Capitals don't matter",
                Prompt = """
                    The hunters typed their drops in a hurry, with capitals all over the place. This program groups them, but it makes a group for every spelling. Hand GroupBy StringComparer.OrdinalIgnoreCase, so that spellings which differ only in capitals share a group. Each group's Key is then the first spelling met:

                    ```text
                    Wolf pelt x3
                    Fang x2
                    Bone x1
                    ```
                    """,
                StarterCode = """
                    string[] drops = ["Wolf pelt", "wolf pelt", "Fang", "WOLF PELT", "fang", "Bone"];

                    foreach (var drop in drops.GroupBy(name => name))
                    {
                        Console.WriteLine($"{drop.Key} x{drop.Count()}");
                    }
                    """,
                ExpectedOutput = "Wolf pelt x3\nFang x2\nBone x1",
                MustContain = ["StringComparer.OrdinalIgnoreCase"],
                MustNotContain = ["x3", "ToLower"],
                Hint = "The comparer goes after the key's lambda, as a second argument: drops.GroupBy(name => name, StringComparer.OrdinalIgnoreCase).",
                Solution = """
                    string[] drops = ["Wolf pelt", "wolf pelt", "Fang", "WOLF PELT", "fang", "Bone"];

                    foreach (var drop in drops.GroupBy(name => name, StringComparer.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"{drop.Key} x{drop.Count()}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The guild roll, in query syntax",
                Prompt = """
                    Write a program with a record `Hero(string Name, string Class, int Level)` and this guild:

                    ```
                    List<Hero> guild =
                    [
                        new Hero("Ayla", "Ranger", 5),
                        new Hero("Bram", "Warden", 3),
                        new Hero("Cole", "Cleric", 4),
                        new Hero("Dain", "Ranger", 2),
                        new Hero("Esk", "Warden", 6),
                        new Hero("Fen", "Ranger", 4)
                    ];
                    ```

                    Write one query in query syntax: `from hero in guild`, then `group hero by hero.Class into members`, an orderby on the group's Key, and a select that makes a line with the class, how many members it has, and their average level to one decimal place. Print each line:

                    ```text
                    Cleric: 1 (average level 4.0)
                    Ranger: 3 (average level 3.7)
                    Warden: 2 (average level 4.5)
                    ```
                    """,
                ExpectedOutput = "Cleric: 1 (average level 4.0)\nRanger: 3 (average level 3.7)\nWarden: 2 (average level 4.5)",
                MustContain = ["from hero in guild", "group hero by hero.Class into members", "orderby ", "select "],
                MustNotContain = [".GroupBy(", "3.7", "4.5"],
                Hint = "After into members, the range variable is a group: orderby members.Key, then select $\"{members.Key}: {members.Count()} (average level {members.Average(h => h.Level):F1})\". The classes start with different capitals, so orderby sorts them safely.",
                Solution = """
                    List<Hero> guild =
                    [
                        new Hero("Ayla", "Ranger", 5),
                        new Hero("Bram", "Warden", 3),
                        new Hero("Cole", "Cleric", 4),
                        new Hero("Dain", "Ranger", 2),
                        new Hero("Esk", "Warden", 6),
                        new Hero("Fen", "Ranger", 4)
                    ];

                    var roll =
                        from hero in guild
                        group hero by hero.Class into members
                        orderby members.Key
                        select $"{members.Key}: {members.Count()} (average level {members.Average(h => h.Level):F1})";

                    foreach (string line in roll)
                    {
                        Console.WriteLine(line);
                    }

                    record Hero(string Name, string Class, int Level);
                    """,
            },
            new Exercise
            {
                Id = "3.9.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The loot ledger by zone",
                Prompt = """
                    The quartermaster wants the week's drops by zone, richest zone first. Write a program with a record `Drop(string Zone, string Item, int Value)` and:

                    ```
                    List<Drop> drops =
                    [
                        new Drop("Greywood", "Wolf pelt", 4),
                        new Drop("Ashford", "Iron dagger", 12),
                        new Drop("Greywood", "Bear claw", 9),
                        new Drop("Saltmarsh", "Silver ring", 30),
                        new Drop("Ashford", "Healing draught", 8),
                        new Drop("Greywood", "Wolf pelt", 4)
                    ];
                    ```

                    Group the drops by zone, and sort the groups by the total value of their drops, highest first. For each zone, print its name and total, then each of its items on a line of its own, indented by two spaces, in the order they were found:

                    ```text
                    Saltmarsh: 30 gold
                      Silver ring
                    Ashford: 20 gold
                      Iron dagger
                      Healing draught
                    Greywood: 17 gold
                      Wolf pelt
                      Bear claw
                      Wolf pelt
                    ```
                    """,
                ExpectedOutput = "Saltmarsh: 30 gold\n  Silver ring\nAshford: 20 gold\n  Iron dagger\n  Healing draught\nGreywood: 17 gold\n  Wolf pelt\n  Bear claw\n  Wolf pelt",
                MustContain = [".GroupBy(", ".OrderByDescending(", ".Sum("],
                MustNotContain = ["30 gold", "Saltmarsh: 30", "20 gold"],
                Hint = "A group's sort key can be worked out from the whole group: .OrderByDescending(zone => zone.Sum(drop => drop.Value)). Then a foreach over the groups, with a second foreach inside it over each group's drops.",
                Solution = """
                    List<Drop> drops =
                    [
                        new Drop("Greywood", "Wolf pelt", 4),
                        new Drop("Ashford", "Iron dagger", 12),
                        new Drop("Greywood", "Bear claw", 9),
                        new Drop("Saltmarsh", "Silver ring", 30),
                        new Drop("Ashford", "Healing draught", 8),
                        new Drop("Greywood", "Wolf pelt", 4)
                    ];

                    var zones = drops
                        .GroupBy(drop => drop.Zone)
                        .OrderByDescending(zone => zone.Sum(drop => drop.Value));

                    foreach (var zone in zones)
                    {
                        Console.WriteLine($"{zone.Key}: {zone.Sum(drop => drop.Value)} gold");
                        foreach (Drop drop in zone)
                        {
                            Console.WriteLine($"  {drop.Item}");
                        }
                    }

                    record Drop(string Zone, string Item, int Value);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.2.d1",
                Prompt = """
                    This program should print how many monsters each family has:

                    ```text
                    Beast: 2
                    Undead: 2
                    ```

                    It doesn't compile: error **CS1061**, 'IGrouping<string, Monster>' does not contain a definition for 'Name'. Fix it.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    foreach (var family in bestiary.GroupBy(m => m.Family))
                    {
                        Console.WriteLine($"{family.Name}: {family.Count()}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Beast: 2\nUndead: 2",
                Hint = "family is a group of monsters, not a monster. The value its monsters share, the family, is in the group's Key.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Grave knight", "Undead", 9, 180)
                    ];

                    foreach (var family in bestiary.GroupBy(m => m.Family))
                    {
                        Console.WriteLine($"{family.Key}: {family.Count()}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.2.d2",
                Prompt = """
                    This program should list each family with its monsters:

                    ```text
                    Beast: Wolf, Cave bear
                    Undead: Ghoul
                    ```

                    It compiles, but it prints a line for every monster instead, such as `Wolf: Wolf`. Fix it.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110)
                    ];

                    foreach (var family in bestiary.GroupBy(m => m.Name))
                    {
                        Console.WriteLine($"{family.Key}: {string.Join(", ", family.Select(m => m.Name))}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Beast: Wolf, Cave bear\nUndead: Ghoul",
                Hint = "Every monster has its own name, so grouping by name makes one group for each monster. What do the monsters that belong together share?",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110)
                    ];

                    foreach (var family in bestiary.GroupBy(m => m.Family))
                    {
                        Console.WriteLine($"{family.Key}: {string.Join(", ", family.Select(m => m.Name))}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does GroupBy give back?",
                null,
                ["A sequence of groups, one for each different key, each with a Key and its items", "One list, sorted by the key", "A dictionary from each key to a count", "Only the items whose key is the most common"],
                0,
                "GroupBy files each item under its key and gives back the groups. Each group is an IGrouping: a sequence of its items, with a Key property."),
            new QuizQuestion(
                "In what order does GroupBy give its groups?",
                null,
                ["In the order each key was first met in the source", "Sorted by key, A to Z", "Largest group first", "In no order you can rely on"],
                0,
                "The first group is the one for the first item's key, and so on. Items inside a group keep their order too. To sort the groups, follow GroupBy with an OrderBy on Key."),
            new QuizQuestion(
                "What type is each group here?",
                "string[] names = [\"Ayla\", \"Bram\", \"Esk\"];\nvar byLength = names.GroupBy(name => name.Length);",
                ["IGrouping<int, string>", "IGrouping<string, int>", "List<string>", "IEnumerable<int>"],
                0,
                "The key is the length, an int, and the items are the names, strings. So each group is an IGrouping<int, string>: Ayla and Bram share the key 4, and Esk has 3."),
            new QuizQuestion(
                "Which line makes groups of monster names, keyed by family?",
                null,
                ["bestiary.GroupBy(m => m.Family, m => m.Name)", "bestiary.GroupBy(m => m.Name, m => m.Family)", "bestiary.GroupBy(m => m.Family).Name", "bestiary.Select(m => m.Name).GroupBy(m => m.Family)"],
                0,
                "The first lambda is the key, the second what goes in each group. The last one doesn't compile: after the Select, each item is a name, which has no Family."),
            new QuizQuestion(
                "Why do \"Beast\" and \"beast\" make two groups, and how do you make them one?",
                null,
                ["Keys are compared exactly; pass StringComparer.OrdinalIgnoreCase to GroupBy", "GroupBy only groups numbers; use a dictionary", "One has a capital, so it sorts first; use OrderBy", "GroupBy keeps the last key; use First"],
                0,
                "Different strings are different keys. An equality comparer such as StringComparer.OrdinalIgnoreCase, passed after the key's lambda, makes keys that differ only in capitals share a group."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.2.c1", "What is a group, from GroupBy?", "Items that share a key, gathered together: an IGrouping with a Key property, which you walk like any sequence."),
            new RecapCard("3.9.2.c2", "In what order do GroupBy's groups come?", "In the order their first item appeared, with each group's items in their original order. Sort with OrderBy on Key for A to Z."),
            new RecapCard("3.9.2.c3", "How do you make a line for each group?", "Follow GroupBy with Select, and use Key, Count(), Sum and the like on each group."),
            new RecapCard("3.9.2.c4", "How do you group in query syntax?", "group item by key ends the query; add into name to carry on with orderby or select on each group."),
        ],
    };

    private static LessonContent JoinMatchingByKey() => new()
    {
        LessonId = "3.9.3",
        Concept = """
            Emberfall keeps its content in tables, one row for each thing: a table of people, a table of quests, a table of items. A quest doesn't copy its giver's name. It holds the giver's id, such as Z01-N02, and the people table says who Z01-N02 is. Each fact is written in one place. But a screen wants both at once: the quest's title and the giver's name. A **join** is matching up the items of two sequences by a key they share, such as quests with the people who give them. LINQ's Join does it in one call.

            **Why you'd want it.** Tables that point at each other by id are how a big game stays honest. Rename Old Tobin once, in the people table, and every quest he gives shows the new name, because no quest kept a copy. The quest board matches quests to givers, the trader matches the loot in your bag to her price list, the bounty office matches your kills to its bounties. Each is a join.

            Think of the register at an inn. The room book says room 3 is taken by guest G-14; the guest book says G-14 is Ayla. To say who sleeps where, you match the numbers in one book with the numbers in the other.

            **The smallest join:**

            ```
            List<Person> people =
            [
                new Person("Z01-N01", "Maren the miller"),
                new Person("Z01-N02", "Old Tobin"),
                new Person("Z01-N03", "Sister Hale"),
                new Person("Z01-N04", "Brother Ash")
            ];

            List<Quest> quests =
            [
                new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
            ];

            IEnumerable<string> board = quests.Join(
                people,
                quest => quest.GiverId,
                person => person.Id,
                (quest, person) => $"{quest.Title}, from {person.Name}");

            foreach (string line in board)
            {
                Console.WriteLine(line);
            }

            record Person(string Id, string Name);
            record Quest(string Id, string Title, string GiverId);
            ```

            ```text
            A cart in the ditch, from Old Tobin
            Herbs for the healer, from Sister Hale
            Wolves at the mill, from Maren the miller
            The drowned bell, from Sister Hale
            ```

            **Piece by piece:**

            - `quests` is the outer sequence: the one Join is called on.
            - `people`, the first argument, is the inner sequence: the one each quest is matched against.
            - `quest => quest.GiverId` picks the key from each quest, and `person => person.Id` picks the key from each person. Both keys must be the same type: here, both are strings.
            - `(quest, person) => ...` is called once for each quest and person whose keys are equal, and makes one result from the pair: here, a line of text. So board is an IEnumerable<string>.
            - Like Where and Select, Join is deferred (lesson 3.8.9): the matching happens when foreach walks board.
            - It's not string.Join (lesson 1.9.5), which puts a separator between strings. Same word, different job.

            **Only the pairs that match.** Look at what's missing. The lost ledger's giver, Z01-N09, isn't in the people table, so that quest is left out. Brother Ash gives no quest, so he never appears. And Sister Hale gives two quests, so she appears twice, once with each. That's an **inner join**: a join that keeps only the items that have a match in the other sequence. Lesson 3.9.4 shows how to keep the rest.

            **The order.** Join keeps the order of the outer sequence, and for each outer item, its matches come in the inner sequence's order.

            **In query syntax.** A join clause goes after the from:

            ```
            var board =
                from quest in quests
                join person in people on quest.GiverId equals person.Id
                select $"{quest.Title}, from {person.Name}";
            ```

            `join person in people` brings in the second sequence and names its range variable. After `on` come the two keys, with the word equals between them, never ==. The outer sequence's key goes on the left of equals, the joined sequence's key on the right. After the join, select and where can use both quest and person. A query can have several join clauses, one after another, each matching one more table.

            **Matching on two things.** When one value isn't enough, make the key a tuple (lesson 1.16.5) on both sides: `sale => (sale.Town, sale.Item)` and `price => (price.Town, price.Item)`. Two tuples are equal when each of their values is, so a sale matches the price of that item in that town.

            **The rules:**

            1. `outer.Join(inner, outerKey, innerKey, (outerItem, innerItem) => result)` matches the items whose keys are equal.
            2. The two key lambdas must give the same type.
            3. Only pairs that match come out. An item with no match is left out; an item with two matches comes out twice.
            4. Results follow the outer sequence's order, and each item's matches follow the inner sequence's order.
            5. In query syntax: `join name in source on outerKey equals innerKey`, the outer key on the left.

            **Common mistakes:**

            - The key lambdas the wrong way round: `quests.Join(people, person => person.Id, quest => quest.GiverId, ...)`. The first key lambda is always handed an item of the outer sequence, whatever you call it, so here the second is handed a Person: **CS1061**, 'Person' does not contain a definition for 'GiverId'.
            - Matching on the wrong property: `quest => quest.Id` with `person => person.Id` compiles, because both are strings, but no quest's id is a person's id. Join gives back nothing, the program prints nothing, and no error tells you why.
            - Keys of different types, such as an int on one side and a string on the other. It doesn't compile, because C# can't find one key type for both lambdas.
            - Swapping the two sides of equals: **CS1937**, The name 'person' is not in scope on the left side of 'equals'. Consider swapping the expressions on either side of 'equals'.
            - Writing == in a join clause. It doesn't compile: a join's keys are compared with equals.
            """,
        UnderTheHood = """
            **How Join finds the matches.** When you walk the result, Join first walks the inner sequence once and files every item under its key, using hash codes, the way a dictionary does (lesson 3.2.10). Then it walks the outer sequence, and for each item it goes straight to whatever is filed under that item's key. Each person is read once, however many quests there are.

            **The slow way it replaces.** You could find each giver yourself, with FirstOrDefault inside a Select:

            ```
            var givers = quests.Select(quest => people.FirstOrDefault(person => person.Id == quest.GiverId));
            ```

            That's a linear search through the people (lesson 3.1.5) for every single quest. With five quests nobody could tell the difference. With thousands of rows in each table, it's thousands of searches against one filing. And FirstOrDefault only ever finds one match, and gives null when there's none, so you'd have to handle both yourself. Lesson 3.9.11 comes back to searches inside loops.

            **What query syntax becomes.** C# turns a join clause into a Join call: the two sides of equals become the two key lambdas, and the select becomes the lambda that makes each result. That's why the sides can't swap: the left of equals is the outer key lambda, which can only see the outer item.

            **How keys are compared.** With their type's own equality: strings exactly, capitals and all, and tuples value by value. Join can take a fifth argument, an equality comparer (lesson 3.2.9). With StringComparer.OrdinalIgnoreCase, a GiverId typed as `z01-n02` still finds Old Tobin.

            **The name.** Databases have joined tables like this for decades, and Microsoft's documentation calls Join an inner equijoin: inner because only matches come out, and equi because keys match when they're equal.
            """,
        Words =
        [
            new GlossaryWord("inner join", "A join that keeps only the items that have a match in the other sequence. LINQ's Join is one."),
        ],
        Examples =
        [
            new WorkedExample(
                "Quests and their givers",
                """
                List<Person> people =
                [
                    new Person("Z01-N01", "Maren the miller"),
                    new Person("Z01-N02", "Old Tobin"),
                    new Person("Z01-N03", "Sister Hale"),
                    new Person("Z01-N04", "Brother Ash")
                ];

                List<Quest> quests =
                [
                    new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                    new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                    new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                    new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                    new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                ];

                IEnumerable<string> board = quests.Join(
                    people,
                    quest => quest.GiverId,
                    person => person.Id,
                    (quest, person) => $"{quest.Title}, from {person.Name}");

                foreach (string line in board)
                {
                    Console.WriteLine(line);
                }

                record Person(string Id, string Name);
                record Quest(string Id, string Title, string GiverId);
                """,
                """
                This prints:

                ```text
                A cart in the ditch, from Old Tobin
                Herbs for the healer, from Sister Hale
                Wolves at the mill, from Maren the miller
                The drowned bell, from Sister Hale
                ```

                These are Ashford's two tables, which this lesson and the next use throughout: four people, each with an id, and five quests, each holding its giver's id.

                Join is called on quests, so the lines come in the quests' order. For each quest, its GiverId is looked up among the people's Ids, and the last lambda makes a line from the quest and the person it found. Sister Hale gives two quests, so she's in two lines. The lost ledger points at Z01-N09, who isn't in the table, so it has no line; Brother Ash gives nothing, so he has none either.

                **Try this:** add `new Quest("Z01-Q010", "Rats in the cellar", "Z01-N04")` to the quests, and Brother Ash appears.
                """),
            new WorkedExample(
                "Selling the loot, in query syntax",
                """
                string[] drops = ["Wolf pelt", "Iron dagger", "Wolf pelt", "Strange key"];
                List<Price> prices =
                [
                    new Price("Healing draught", 8),
                    new Price("Iron dagger", 12),
                    new Price("Wolf pelt", 4)
                ];

                List<Price> sold =
                    (from drop in drops
                     join price in prices on drop equals price.Item
                     select price).ToList();

                foreach (Price price in sold)
                {
                    Console.WriteLine($"{price.Item}: {price.Gold} gold");
                }

                Console.WriteLine($"Total: {sold.Sum(price => price.Gold)} gold");

                record Price(string Item, int Gold);
                """,
                """
                This prints:

                ```text
                Wolf pelt: 4 gold
                Iron dagger: 12 gold
                Wolf pelt: 4 gold
                Total: 20 gold
                ```

                The drops are plain strings, so each drop is its own key: `on drop equals price.Item`. The trader's price list is the joined sequence, on the right of equals.

                Each wolf pelt finds the pelt's price, so it's sold twice. The strange key isn't on her list, so the inner join leaves it out: she won't buy what she can't price. The select keeps just the matched Price.

                The results are walked twice, once by the foreach and once by Sum, so the query is put in brackets and materialised with ToList (lesson 3.8.9): the matching is done once.

                **Try this:** add "Healing draught" to the drops, and work out the new total before you run it.
                """),
            new WorkedExample(
                "Matching on two things",
                """
                List<Sale> sales =
                [
                    new Sale("Ashford", "Wolf pelt"),
                    new Sale("Greywatch", "Wolf pelt"),
                    new Sale("Greywatch", "Iron dagger")
                ];

                List<Price> prices =
                [
                    new Price("Ashford", "Wolf pelt", 4),
                    new Price("Greywatch", "Wolf pelt", 6),
                    new Price("Ashford", "Iron dagger", 12),
                    new Price("Greywatch", "Iron dagger", 10)
                ];

                var receipts = sales.Join(
                    prices,
                    sale => (sale.Town, sale.Item),
                    price => (price.Town, price.Item),
                    (sale, price) => $"{sale.Item} in {sale.Town}: {price.Gold} gold");

                foreach (string line in receipts)
                {
                    Console.WriteLine(line);
                }

                record Sale(string Town, string Item);
                record Price(string Town, string Item, int Gold);
                """,
                """
                This prints:

                ```text
                Wolf pelt in Ashford: 4 gold
                Wolf pelt in Greywatch: 6 gold
                Iron dagger in Greywatch: 10 gold
                ```

                Prices differ from town to town: pelts fetch more up in cold Greywatch, and daggers less. So a sale must match on two things, the town and the item. Each key lambda gives a tuple of both, and two tuples are equal only when the towns are equal and the items are equal.

                Both lambdas give a (string, string) tuple, so the keys are the same type, as Join needs.

                **Try this:** change the keys to `sale => sale.Item` and `price => price.Item`. Each sale now matches the price in both towns, and you get six lines instead of three.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<Hero> party = [new Hero("Ayla", "bow"), new Hero("Bram", "axe"), new Hero("Cole", "staff")];
                List<Weapon> rack = [new Weapon("axe", 9), new Weapon("bow", 7), new Weapon("sword", 8)];

                var armed = party.Join(rack, hero => hero.Weapon, weapon => weapon.Name, (hero, weapon) => $"{hero.Name} {weapon.Damage}");
                Console.WriteLine(string.Join(", ", armed));

                record Hero(string Name, string Weapon);
                record Weapon(string Name, int Damage);
                """,
                "What does this print?",
                ["Ayla 7, Bram 9", "Bram 9, Ayla 7", "Ayla 7, Bram 9, Cole 0", "Ayla 7, Bram 9, Cole 0, sword 8"],
                0,
                "Join keeps only matching pairs, in the outer sequence's order: the party's. No staff is on the rack, so Cole is left out, and nobody carries the sword, so it never appears."),
            new PredictQuestion(
                """
                List<Person> people = [new Person("N1", "Maren"), new Person("N2", "Tobin"), new Person("N3", "Hale")];
                List<Quest> quests =
                [
                    new Quest("Q1", "A cart in the ditch", "N2"),
                    new Quest("Q2", "Herbs for the healer", "N3"),
                    new Quest("Q7", "The drowned bell", "N3"),
                    new Quest("Q9", "The lost ledger", "N9")
                ];

                var givers = quests.Join(people, q => q.GiverId, p => p.Id, (q, p) => p.Name);
                Console.WriteLine(string.Join(", ", givers));

                record Person(string Id, string Name);
                record Quest(string Id, string Title, string GiverId);
                """,
                "What does this print?",
                ["Tobin, Hale, Hale", "Tobin, Hale", "Maren, Tobin, Hale", "Tobin, Hale, Hale, N9"],
                0,
                "One result for each matching pair. Hale gives two quests, so her name comes out twice. N9 matches nobody, so the lost ledger is left out, and Maren gives no quest here, so she never appears."),
            new PredictQuestion(
                """
                List<Person> people = [new Person("N1", "Maren"), new Person("N2", "Tobin")];
                List<Quest> quests = [new Quest("Q1", "A cart in the ditch", "N2"), new Quest("Q4", "Wolves at the mill", "N1")];

                var lines = quests.Join(people, q => q.Id, p => p.Id, (q, p) => q.Title);
                Console.WriteLine($"{lines.Count()} lines");

                record Person(string Id, string Name);
                record Quest(string Id, string Title, string GiverId);
                """,
                "What does this print?",
                ["0 lines", "2 lines", "4 lines", "Nothing: it doesn't compile"],
                0,
                "Both keys are strings, so it compiles, but it compares each quest's own Id with each person's Id. Q1 is never N1 or N2, so nothing matches. The outer key should be q.GiverId."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Heroes and their weapons",
                Prompt = """
                    Write a program with these lists:

                    ```
                    List<Hero> party = [new Hero("Ayla", "bow"), new Hero("Bram", "axe"), new Hero("Cole", "staff")];
                    List<Weapon> rack = [new Weapon("axe", 9), new Weapon("bow", 7), new Weapon("staff", 5)];

                    record Hero(string Name, string Weapon);
                    record Weapon(string Name, int Damage);
                    ```

                    Join each hero to the weapon of that name on the rack, and print a line for each pair:

                    ```text
                    Ayla: bow, 7 damage
                    Bram: axe, 9 damage
                    Cole: staff, 5 damage
                    ```
                    """,
                ExpectedOutput = "Ayla: bow, 7 damage\nBram: axe, 9 damage\nCole: staff, 5 damage",
                MustContain = [".Join("],
                MustNotContain = ["7 damage", "Ayla: bow"],
                Hint = "party is the outer sequence and rack the inner. The keys are hero => hero.Weapon and weapon => weapon.Name, and the last lambda takes (hero, weapon) and makes the line.",
                Solution = """
                    List<Hero> party = [new Hero("Ayla", "bow"), new Hero("Bram", "axe"), new Hero("Cole", "staff")];
                    List<Weapon> rack = [new Weapon("axe", 9), new Weapon("bow", 7), new Weapon("staff", 5)];

                    var armed = party.Join(
                        rack,
                        hero => hero.Weapon,
                        weapon => weapon.Name,
                        (hero, weapon) => $"{hero.Name}: {weapon.Name}, {weapon.Damage} damage");

                    foreach (string line in armed)
                    {
                        Console.WriteLine(line);
                    }

                    record Hero(string Name, string Weapon);
                    record Weapon(string Name, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "3.9.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The quest board",
                Prompt = """
                    Write a program with Ashford's two tables:

                    ```
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    ```

                    Join each quest to its giver with Join, and print the quest's id, its title and the giver's name in brackets:

                    ```text
                    Z01-Q001 A cart in the ditch (Old Tobin)
                    Z01-Q002 Herbs for the healer (Sister Hale)
                    Z01-Q004 Wolves at the mill (Maren the miller)
                    Z01-Q007 The drowned bell (Sister Hale)
                    ```
                    """,
                ExpectedOutput = "Z01-Q001 A cart in the ditch (Old Tobin)\nZ01-Q002 Herbs for the healer (Sister Hale)\nZ01-Q004 Wolves at the mill (Maren the miller)\nZ01-Q007 The drowned bell (Sister Hale)",
                MustContain = [".Join("],
                MustNotContain = ["(Old Tobin)", "(Sister Hale)"],
                Hint = "The quest's key is its GiverId and the person's key is their Id. The lost ledger has no giver in the table, so an inner join leaves it out by itself.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var board = quests.Join(
                        people,
                        quest => quest.GiverId,
                        person => person.Id,
                        (quest, person) => $"{quest.Id} {quest.Title} ({person.Name})");

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new Exercise
            {
                Id = "3.9.3.e3",
                Tier = ExerciseTier.Core,
                Title = "From a search to a join",
                Prompt = """
                    This program prices each drop by searching the price list with FirstOrDefault, one drop at a time. Replace the foreach, the search and the if with one Join, and print the results with a foreach. It should still print:

                    ```text
                    Wolf pelt: 4 gold
                    Iron dagger: 12 gold
                    Wolf pelt: 4 gold
                    ```
                    """,
                StarterCode = """
                    string[] drops = ["Wolf pelt", "Iron dagger", "Wolf pelt"];
                    List<Price> prices = [new Price("Healing draught", 8), new Price("Iron dagger", 12), new Price("Wolf pelt", 4)];

                    foreach (string drop in drops)
                    {
                        Price? price = prices.FirstOrDefault(p => p.Item == drop);
                        if (price is not null)
                        {
                            Console.WriteLine($"{drop}: {price.Gold} gold");
                        }
                    }

                    record Price(string Item, int Gold);
                    """,
                ExpectedOutput = "Wolf pelt: 4 gold\nIron dagger: 12 gold\nWolf pelt: 4 gold",
                MustContain = [".Join("],
                MustNotContain = ["FirstOrDefault", "foreach (string drop"],
                Hint = "A drop is a string, so it's its own key: drop => drop. The price's key is price => price.Item, and the last lambda takes (drop, price) and makes the line.",
                Solution = """
                    string[] drops = ["Wolf pelt", "Iron dagger", "Wolf pelt"];
                    List<Price> prices = [new Price("Healing draught", 8), new Price("Iron dagger", 12), new Price("Wolf pelt", 4)];

                    var sold = drops.Join(prices, drop => drop, price => price.Item, (drop, price) => $"{drop}: {price.Gold} gold");

                    foreach (string line in sold)
                    {
                        Console.WriteLine(line);
                    }

                    record Price(string Item, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.9.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The board in query syntax",
                Prompt = """
                    Write a program with Ashford's two tables, as in exercise 2, and join them in query syntax, with a join clause, to print who to ask about each quest:

                    ```text
                    A cart in the ditch: ask Old Tobin
                    Herbs for the healer: ask Sister Hale
                    Wolves at the mill: ask Maren the miller
                    The drowned bell: ask Sister Hale
                    ```
                    """,
                ExpectedOutput = "A cart in the ditch: ask Old Tobin\nHerbs for the healer: ask Sister Hale\nWolves at the mill: ask Maren the miller\nThe drowned bell: ask Sister Hale",
                MustContain = ["join ", " equals ", "from "],
                MustNotContain = [".Join(", "ask Old Tobin"],
                Hint = "from quest in quests, then join person in people on quest.GiverId equals person.Id, then select the line. The outer key goes on the left of equals.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var board =
                        from quest in quests
                        join person in people on quest.GiverId equals person.Id
                        select $"{quest.Title}: ask {person.Name}";

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new Exercise
            {
                Id = "3.9.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: what the scouts saw",
                Prompt = """
                    Without looking back, write a program with the scouts' sightings and a small bestiary:

                    ```
                    string[] sightings = ["Wolf", "Ghoul", "Wolf", "Dragon"];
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

                    Join the sightings to the bestiary by name, keep the Monster from each pair, and materialise the result into a `List<Monster>`, because you'll walk it twice. Print each monster seen with its level, then the health of all of them added up. The dragon isn't in the book, so it's left out:

                    ```text
                    Wolf (level 2)
                    Ghoul (level 5)
                    Wolf (level 2)
                    Health to beat: 155
                    ```
                    """,
                ExpectedOutput = "Wolf (level 2)\nGhoul (level 5)\nWolf (level 2)\nHealth to beat: 155",
                MustContain = [".Join(", ".ToList()"],
                MustNotContain = ["155", "Wolf (level"],
                Hint = "Each sighting is a string, so it's its own key: name => name. The last lambda can give back just the monster: (name, monster) => monster. Then ToList, a foreach, and Sum(monster => monster.Health).",
                Solution = """
                    string[] sightings = ["Wolf", "Ghoul", "Wolf", "Dragon"];
                    List<Monster> bestiary =
                    [
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Bandit", "Humanoid", 4, 60),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Cave bear", "Beast", 6, 110)
                    ];

                    List<Monster> seen = sightings.Join(bestiary, name => name, monster => monster.Name, (name, monster) => monster).ToList();

                    foreach (Monster monster in seen)
                    {
                        Console.WriteLine($"{monster.Name} (level {monster.Level})");
                    }

                    Console.WriteLine($"Health to beat: {seen.Sum(monster => monster.Health)}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.9.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One giver's quests",
                Prompt = """
                    This program joins Ashford's quests to their givers, making a tuple of each quest's title and its giver's name, and asks the player for a giver. Finish it: keep only the pairs whose giver is the name typed, ignoring capitals, with Where and StringComparison.OrdinalIgnoreCase, and print their titles. When the player types `sister hale`, it prints:

                    ```text
                    Which giver?
                    Herbs for the healer
                    The drowned bell
                    ```
                    """,
                StarterCode = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    Console.WriteLine("Which giver?");
                    string name = Console.ReadLine() ?? "";

                    var board = quests.Join(people, quest => quest.GiverId, person => person.Id, (quest, person) => (Title: quest.Title, Giver: person.Name));

                    // Keep only the pairs whose Giver is the name typed, ignoring capitals.
                    foreach (var pair in board)
                    {
                        Console.WriteLine(pair.Title);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
                ExpectedOutput = "Which giver?\nHerbs for the healer\nThe drowned bell",
                Input = ["sister hale"],
                MustContain = [".Where(", "StringComparison.OrdinalIgnoreCase"],
                Hint = "A Where can follow a Join like any other step: board.Where(pair => pair.Giver.Equals(name, StringComparison.OrdinalIgnoreCase)). Walk that with the foreach.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    Console.WriteLine("Which giver?");
                    string name = Console.ReadLine() ?? "";

                    var board = quests.Join(people, quest => quest.GiverId, person => person.Id, (quest, person) => (Title: quest.Title, Giver: person.Name));
                    var theirs = board.Where(pair => pair.Giver.Equals(name, StringComparison.OrdinalIgnoreCase));

                    foreach (var pair in theirs)
                    {
                        Console.WriteLine(pair.Title);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new Exercise
            {
                Id = "3.9.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bounties by zone",
                Prompt = """
                    The bounty office pays for some kills, but only in the zone where the bounty was posted. Write a program with these lists:

                    ```
                    List<Kill> kills =
                    [
                        new Kill("Ashford", "Wolf"),
                        new Kill("Greywatch", "Wolf"),
                        new Kill("Greywatch", "Bandit"),
                        new Kill("Ashford", "Ghoul"),
                        new Kill("Greywatch", "Ghoul")
                    ];

                    List<Bounty> bounties =
                    [
                        new Bounty("Ashford", "Wolf", 5),
                        new Bounty("Greywatch", "Bandit", 12),
                        new Bounty("Greywatch", "Ghoul", 9)
                    ];

                    record Kill(string Zone, string Monster);
                    record Bounty(string Zone, string Monster, int Reward);
                    ```

                    Join the kills to the bounties on a tuple of the zone and the monster, keeping the Bounty from each pair in a list. Print each bounty paid, then the total:

                    ```text
                    Wolf in Ashford: 5 gold
                    Bandit in Greywatch: 12 gold
                    Ghoul in Greywatch: 9 gold
                    Total: 26 gold
                    ```
                    """,
                ExpectedOutput = "Wolf in Ashford: 5 gold\nBandit in Greywatch: 12 gold\nGhoul in Greywatch: 9 gold\nTotal: 26 gold",
                MustContain = [".Join(", ".Zone, "],
                MustNotContain = ["26", "5 gold"],
                Hint = "Each key lambda gives a tuple: kill => (kill.Zone, kill.Monster) and bounty => (bounty.Zone, bounty.Monster). The last lambda can give back the bounty, which has the zone and the monster too. ToList it, since you walk it twice.",
                Solution = """
                    List<Kill> kills =
                    [
                        new Kill("Ashford", "Wolf"),
                        new Kill("Greywatch", "Wolf"),
                        new Kill("Greywatch", "Bandit"),
                        new Kill("Ashford", "Ghoul"),
                        new Kill("Greywatch", "Ghoul")
                    ];

                    List<Bounty> bounties =
                    [
                        new Bounty("Ashford", "Wolf", 5),
                        new Bounty("Greywatch", "Bandit", 12),
                        new Bounty("Greywatch", "Ghoul", 9)
                    ];

                    List<Bounty> paid = kills.Join(
                        bounties,
                        kill => (kill.Zone, kill.Monster),
                        bounty => (bounty.Zone, bounty.Monster),
                        (kill, bounty) => bounty).ToList();

                    foreach (Bounty bounty in paid)
                    {
                        Console.WriteLine($"{bounty.Monster} in {bounty.Zone}: {bounty.Reward} gold");
                    }

                    Console.WriteLine($"Total: {paid.Sum(bounty => bounty.Reward)} gold");

                    record Kill(string Zone, string Monster);
                    record Bounty(string Zone, string Monster, int Reward);
                    """,
            },
            new Exercise
            {
                Id = "3.9.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Three tables, one board",
                Prompt = """
                    The rewards are kept in a third table. Write a program with Ashford's people and quests, as in exercise 2, and this one:

                    ```
                    List<Reward> rewards =
                    [
                        new Reward("Z01-Q001", 5),
                        new Reward("Z01-Q002", 8),
                        new Reward("Z01-Q004", 15),
                        new Reward("Z01-Q007", 25),
                        new Reward("Z01-Q009", 40)
                    ];

                    record Reward(string QuestId, int Gold);
                    ```

                    Write one query in query syntax with two join clauses: the first matches each quest to its giver, the second matches it to its reward. Select a tuple of the line to print and the gold, and materialise it with ToList. Print each line, then how many quests there are and the gold they're worth together:

                    ```text
                    Z01-Q001 A cart in the ditch: Old Tobin, 5 gold
                    Z01-Q002 Herbs for the healer: Sister Hale, 8 gold
                    Z01-Q004 Wolves at the mill: Maren the miller, 15 gold
                    Z01-Q007 The drowned bell: Sister Hale, 25 gold
                    4 quests on the board, worth 53 gold.
                    ```
                    """,
                ExpectedOutput = "Z01-Q001 A cart in the ditch: Old Tobin, 5 gold\nZ01-Q002 Herbs for the healer: Sister Hale, 8 gold\nZ01-Q004 Wolves at the mill: Maren the miller, 15 gold\nZ01-Q007 The drowned bell: Sister Hale, 25 gold\n4 quests on the board, worth 53 gold.",
                MustContain = ["join ", " equals ", ".ToList()"],
                MustNotContain = ["53", "Old Tobin, 5"],
                Hint = "After the first join, the second can use quest on the left of its equals: join reward in rewards on quest.Id equals reward.QuestId. The lost ledger has a reward but no giver, so the first join already leaves it out. Select (Line: ..., reward.Gold), wrap the query in brackets and call ToList.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    List<Reward> rewards =
                    [
                        new Reward("Z01-Q001", 5),
                        new Reward("Z01-Q002", 8),
                        new Reward("Z01-Q004", 15),
                        new Reward("Z01-Q007", 25),
                        new Reward("Z01-Q009", 40)
                    ];

                    var board =
                        (from quest in quests
                         join person in people on quest.GiverId equals person.Id
                         join reward in rewards on quest.Id equals reward.QuestId
                         select (Line: $"{quest.Id} {quest.Title}: {person.Name}, {reward.Gold} gold", reward.Gold)).ToList();

                    foreach (var entry in board)
                    {
                        Console.WriteLine(entry.Line);
                    }

                    Console.WriteLine($"{board.Count} quests on the board, worth {board.Sum(row => row.Gold)} gold.");

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    record Reward(string QuestId, int Gold);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.3.d1",
                Prompt = """
                    This program should print each quest with its giver in brackets:

                    ```text
                    A cart in the ditch (Old Tobin)
                    Herbs for the healer (Sister Hale)
                    Wolves at the mill (Maren the miller)
                    The drowned bell (Sister Hale)
                    ```

                    It doesn't compile: error **CS1937**, The name 'person' is not in scope on the left side of 'equals'. Consider swapping the expressions on either side of 'equals'. Fix the join clause.
                    """,
                BrokenCode = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    var board =
                        from quest in quests
                        join person in people on person.Id equals quest.GiverId
                        select $"{quest.Title} ({person.Name})";

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
                ExpectedOutput = "A cart in the ditch (Old Tobin)\nHerbs for the healer (Sister Hale)\nWolves at the mill (Maren the miller)\nThe drowned bell (Sister Hale)",
                Hint = "The left of equals is the outer key, so it can only use the from's range variable, quest. The joined sequence's key, person.Id, goes on the right.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    var board =
                        from quest in quests
                        join person in people on quest.GiverId equals person.Id
                        select $"{quest.Title} ({person.Name})";

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.3.d2",
                Prompt = """
                    This program should print the four quests that have a giver on file, then how many there are:

                    ```text
                    A cart in the ditch (Old Tobin)
                    Herbs for the healer (Sister Hale)
                    Wolves at the mill (Maren the miller)
                    The drowned bell (Sister Hale)
                    Quests with a giver: 4
                    ```

                    It compiles and runs without an error, but all it prints is `Quests with a giver: 0`. Find the wrong key and fix it.
                    """,
                BrokenCode = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    List<string> board = quests
                        .Join(people, quest => quest.Id, person => person.Id, (quest, person) => $"{quest.Title} ({person.Name})")
                        .ToList();

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Quests with a giver: {board.Count}");

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
                ExpectedOutput = "A cart in the ditch (Old Tobin)\nHerbs for the healer (Sister Hale)\nWolves at the mill (Maren the miller)\nThe drowned bell (Sister Hale)\nQuests with a giver: 4",
                Hint = "Both key lambdas give strings, so the compiler is happy. But which of a quest's properties holds a person's id? A quest's own Id, such as Z01-Q001, is never a person's.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    List<string> board = quests
                        .Join(people, quest => quest.GiverId, person => person.Id, (quest, person) => $"{quest.Title} ({person.Name})")
                        .ToList();

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Quests with a giver: {board.Count}");

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does LINQ's Join do?",
                null,
                ["Matches up the items of two sequences whose keys are equal, and makes a result from each pair", "Puts two sequences end to end", "Puts a separator between strings, like string.Join", "Adds the second list's items to the first list"],
                0,
                "Join pairs each outer item with each inner item whose key is equal to its own, and your last lambda makes one result from each pair. string.Join is a different method that only shares the name."),
            new QuizQuestion(
                "In this call, which lambda picks the key from each person?",
                "quests.Join(people, q => q.GiverId, p => p.Id, (q, p) => q.Title)",
                ["p => p.Id", "q => q.GiverId", "(q, p) => q.Title", "None: Join compares whole people"],
                0,
                "The first lambda picks the outer key, from each quest; the second picks the inner key, from each person; the third makes the result from each matching pair."),
            new QuizQuestion(
                "A quest's GiverId matches nobody in the people table. What does Join do with that quest?",
                null,
                ["Leaves it out", "Pairs it with null", "Stops the program with an exception", "Puts it at the end of the results"],
                0,
                "Join is an inner join: only items with a match come out. Lesson 3.9.4 shows how to keep the items without one."),
            new QuizQuestion(
                "Which join clause is written correctly, in a query that starts from q in quests?",
                null,
                ["join p in people on q.GiverId equals p.Id", "join p in people on p.Id equals q.GiverId", "join p in people on q.GiverId == p.Id", "join people on q.GiverId equals Id"],
                0,
                "The outer key goes on the left of equals and the joined sequence's key on the right. Swapping them is CS1937, and == doesn't compile in a join clause."),
            new QuizQuestion(
                "Why can Join be much quicker than a FirstOrDefault inside a Select, when both tables are big?",
                null,
                ["Join files the inner sequence by key once, then goes straight to each item's matches", "Join runs on several threads at once", "Join sorts both sequences first", "FirstOrDefault can't search a list of records"],
                0,
                "A FirstOrDefault inside a Select searches the whole inner sequence again for every outer item. Join reads the inner sequence once, filing it by key with hash codes, and looks each outer key up."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.3.c1", "What is a join?", "Matching up the items of two sequences by a key they share, such as each quest's GiverId with each person's Id."),
            new RecapCard("3.9.3.c2", "What are Join's four arguments?", "The inner sequence, a lambda for each outer item's key, a lambda for each inner item's key, and a lambda that makes a result from each matching pair."),
            new RecapCard("3.9.3.c3", "In an inner join, what happens to an item with no match, or with two?", "An item with no match is left out. An item with two matches comes out twice, once with each."),
            new RecapCard("3.9.3.c4", "How is a join written in query syntax?", "join p in people on q.GiverId equals p.Id: the outer key on the left of equals, the joined sequence's key on the right, and never ==."),
        ],
    };

    private static LessonContent GroupJoinAndLeftJoins() => new()
    {
        LessonId = "3.9.4",
        Concept = """
            Lesson 3.9.3's Join keeps only the pairs that match. Often that's what you want, but not always. Ashford's notice board should list everyone in town, Brother Ash too, even though he has nothing to ask. And the quest log should show every quest, the lost ledger too, even though its giver, Z01-N09, isn't written into the people table yet. Join quietly drops both. A **left join** is a join that keeps every item of the first sequence, even those with no match in the second. LINQ has two ways to make one: GroupJoin, which gives each item with its list of matches, and LeftJoin, new in .NET 10, which gives a row for each match, and a row with null where there's none.

            **Why you'd want it.** A missing match is news. A quest with no giver on file is a mistake in the tables, waiting to be fixed; a person with nothing to ask is a gap in the zone's story. A screen that silently hides them hides the problem too.

            Think of the innkeeper reading out the register at night: every room, and who's in it. An empty room is still read out: "Room 4: nobody." A join only reads out the guests. A left join reads out every room.

            **Every person, with their quests:**

            ```
            IEnumerable<string> board = people.GroupJoin(
                quests,
                person => person.Id,
                quest => quest.GiverId,
                (person, theirQuests) => $"{person.Name}, quests: {theirQuests.Count()}");

            foreach (string line in board)
            {
                Console.WriteLine(line);
            }
            ```

            With Ashford's tables from lesson 3.9.3, this prints:

            ```text
            Maren the miller, quests: 1
            Old Tobin, quests: 1
            Sister Hale, quests: 2
            Brother Ash, quests: 0
            ```

            **Piece by piece:**

            - The first three arguments are Join's: the inner sequence, the key from each person, and the key from each quest.
            - The difference is the last lambda. GroupJoin calls it once for each person, with all of that person's quests together. So theirQuests is an IEnumerable<Quest>: a sequence you can count, Select from or walk.
            - Brother Ash has no quests, so his theirQuests is empty. But he's still there. Nobody in the first sequence is dropped.
            - The results follow the people's order, and each person's quests follow the quests' order. Like Join, GroupJoin is deferred.

            **In query syntax.** Add `into` and a name after a join's keys, and the join becomes a GroupJoin:

            ```
            var board =
                from person in people
                join quest in quests on person.Id equals quest.GiverId into theirQuests
                select $"{person.Name}, quests: {theirQuests.Count()}";
            ```

            After `into theirQuests`, the query can use person and theirQuests, but no longer quest: each person now comes with a group, not one quest.

            **One row for each match: LeftJoin.** Sometimes you want Join's flat rows, one for each match, but without losing anyone:

            ```
            var log = quests.LeftJoin(
                people,
                quest => quest.GiverId,
                person => person.Id,
                (quest, giver) => $"{quest.Title}: {giver?.Name ?? "giver not on file"}");
            ```

            ```text
            A cart in the ditch: Old Tobin
            Herbs for the healer: Sister Hale
            Wolves at the mill: Maren the miller
            The drowned bell: Sister Hale
            The lost ledger: giver not on file
            ```

            The arguments are Join's again, and the last lambda is called once for each match, as Join's is. But for a quest with no match, it's still called once, with null for the giver. So the lambda's second parameter is a `Person?`, and you read it with `?.` and `??` (unit 2.5). LeftJoin arrived in .NET 10, and query syntax has no keyword for it.

            **The older way.** Before .NET 10, the same rows took a GroupJoin, then a second from (lesson 3.9.1) over each group with DefaultIfEmpty. DefaultIfEmpty gives back a sequence as it is, or, if it's empty, a sequence holding one default value: null for a record or a class. `DefaultIfEmpty("none")` gives your own value instead. You'll meet it in older code:

            ```
            var log =
                from quest in quests
                join person in people on quest.GiverId equals person.Id into givers
                from giver in givers.DefaultIfEmpty()
                select $"{quest.Title}: {giver?.Name ?? "giver not on file"}";
            ```

            **RightJoin.** .NET 10 also added RightJoin, which keeps every item of the second sequence instead, so it's the first lambda parameter that can be null. `people.RightJoin(quests, ...)` keeps every quest, like `quests.LeftJoin(people, ...)`. It usually reads more clearly to put the sequence you must keep first and use LeftJoin.

            **Which to use:**

            - Join: only the pairs that match.
            - GroupJoin: every item of the first sequence once, with the sequence of its matches.
            - LeftJoin: a row for each match, and a row with null for each item that has none.

            **The rules:**

            1. A left join keeps every item of the first sequence.
            2. GroupJoin calls its lambda once per outer item, with an IEnumerable of its matches, which can be empty.
            3. In query syntax, `join ... into name` is a GroupJoin.
            4. LeftJoin calls its lambda once per match, or once with null for the inner item when there's no match. Check it before you use it.
            5. DefaultIfEmpty turns an empty sequence into one holding a single default value.

            **Common mistakes:**

            - Join where everyone must show: Brother Ash vanishes, and nothing tells you.
            - Reading LeftJoin's inner item without a check: `giver.Name` is warning **CS8602**, Dereference of a possibly null reference, and the program stops with a NullReferenceException when it reaches the lost ledger.
            - Treating GroupJoin's group as one item: `theirQuests.Title` is **CS1061**, 'IEnumerable<Quest>' does not contain a definition for 'Title'. It's a sequence: Count it, or Select the titles.
            - Leaving out DefaultIfEmpty in the older way. `from giver in givers` alone gives nothing for an empty group, so the lost ledger vanishes: it's an inner join again.
            - Using the joined item's name after into. After `join quest in quests ... into theirQuests`, there's no quest any more, only the group: use theirQuests, and the from's person as before.
            """,
        UnderTheHood = """
            **GroupJoin files, then hands over groups.** Like Join (lesson 3.9.3), GroupJoin files the inner sequence by key first. Then, for each outer item, it calls your lambda once with everything filed under that item's key, or with an empty sequence when nothing is. Microsoft's documentation says it plainly: when there are no matches, the sequence of matches is empty, but the item still appears in the results.

            **LeftJoin is the older recipe in one call.** It gives the same rows as a GroupJoin followed by SelectMany over each group's DefaultIfEmpty(): a row for each match, and one row with null for an item whose group is empty. The query in this lesson's Concept is that recipe in query syntax: `join ... into givers` is the GroupJoin, and the second from, over `givers.DefaultIfEmpty()`, is the SelectMany.

            **Why the compiler insists on the check.** LeftJoin's last lambda is a `Func<Quest, Person?, string>`. The `?` is in the type itself, so nullable checking (lesson 2.5.6) knows the person can be missing, and warns until you check. Join's lambda gets a plain Person, because Join never calls it without one.

            **Grouped results are hierarchies.** GroupJoin's results have a shape Join's don't: each person, and under each, their quests. Microsoft's docs call these hierarchical results. When you only need the counts or the names under each, GroupJoin is the one to reach for; when you need a flat list of rows, such as lines in a log, use LeftJoin.

            **The names.** Databases call these left outer joins and right outer joins, and Join, by contrast, an inner join. Microsoft's documentation calls LeftJoin an outer left equijoin and RightJoin an outer right equijoin.
            """,
        Examples =
        [
            new WorkedExample(
                "Everyone on the notice board",
                """
                List<Person> people =
                [
                    new Person("Z01-N01", "Maren the miller"),
                    new Person("Z01-N02", "Old Tobin"),
                    new Person("Z01-N03", "Sister Hale"),
                    new Person("Z01-N04", "Brother Ash")
                ];

                List<Quest> quests =
                [
                    new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                    new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                    new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                    new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                    new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                ];

                var board = people.GroupJoin(
                    quests,
                    person => person.Id,
                    quest => quest.GiverId,
                    (person, theirQuests) => theirQuests.Any()
                        ? $"{person.Name}: {string.Join(", ", theirQuests.Select(quest => quest.Title))}"
                        : $"{person.Name}: nothing to ask");

                foreach (string line in board)
                {
                    Console.WriteLine(line);
                }

                record Person(string Id, string Name);
                record Quest(string Id, string Title, string GiverId);
                """,
                """
                This prints:

                ```text
                Maren the miller: Wolves at the mill
                Old Tobin: A cart in the ditch
                Sister Hale: Herbs for the healer, The drowned bell
                Brother Ash: nothing to ask
                ```

                GroupJoin is called on people, so every person gets exactly one line, in the people's order. The last lambda is handed each person with their quests together. Any (lesson 3.8.6) asks whether there are any; if there are, Select picks out their titles and string.Join puts commas between them. Sister Hale's two quests share her line, in the order they're in the quest table.

                Brother Ash's group is empty, so Any is false and he gets the other line. With Join, he wouldn't be there at all.

                The lost ledger isn't on the board: its giver isn't in the people table, so no person's group holds it. GroupJoin keeps every item of the first sequence, not the second.

                **Try this:** call GroupJoin on the quests instead, with the people as the inner sequence, and print each quest with how many givers it has. The lost ledger shows 0.
                """),
            new WorkedExample(
                "Every quest, with or without a giver",
                """
                List<Person> people =
                [
                    new Person("Z01-N01", "Maren the miller"),
                    new Person("Z01-N02", "Old Tobin"),
                    new Person("Z01-N03", "Sister Hale"),
                    new Person("Z01-N04", "Brother Ash")
                ];

                List<Quest> quests =
                [
                    new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                    new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                    new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                    new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                    new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                ];

                var log = quests.LeftJoin(
                    people,
                    quest => quest.GiverId,
                    person => person.Id,
                    (quest, giver) => $"{quest.Id} {quest.Title}: {giver?.Name ?? "giver not on file"}");

                foreach (string line in log)
                {
                    Console.WriteLine(line);
                }

                record Person(string Id, string Name);
                record Quest(string Id, string Title, string GiverId);
                """,
                """
                This prints:

                ```text
                Z01-Q001 A cart in the ditch: Old Tobin
                Z01-Q002 Herbs for the healer: Sister Hale
                Z01-Q004 Wolves at the mill: Maren the miller
                Z01-Q007 The drowned bell: Sister Hale
                Z01-Q009 The lost ledger: giver not on file
                ```

                The quests are the first sequence, so every quest gets a row. The first four find their givers, as they did with Join. The lost ledger finds nobody, and LeftJoin still calls the lambda for it, with null as giver. `giver?.Name` gives null too, instead of stopping the program, and `??` swaps in the words to print.

                Brother Ash isn't in the log: he's in the second sequence, and a left join only promises to keep the first.

                **Try this:** take the `?` out of `giver?.Name`. Look at the warning the editor shows, then run it and see where it stops.
                """),
            new WorkedExample(
                "The older way, in query syntax",
                """
                List<Person> people =
                [
                    new Person("Z01-N01", "Maren the miller"),
                    new Person("Z01-N02", "Old Tobin"),
                    new Person("Z01-N03", "Sister Hale")
                ];

                List<Quest> quests =
                [
                    new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                    new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                    new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                ];

                var log =
                    from quest in quests
                    join person in people on quest.GiverId equals person.Id into givers
                    from giver in givers.DefaultIfEmpty()
                    select $"{quest.Title}: {giver?.Name ?? "giver not on file"}";

                foreach (string line in log)
                {
                    Console.WriteLine(line);
                }

                record Person(string Id, string Name);
                record Quest(string Id, string Title, string GiverId);
                """,
                """
                This prints:

                ```text
                A cart in the ditch: Old Tobin
                Wolves at the mill: Maren the miller
                The lost ledger: giver not on file
                ```

                Read it a clause at a time. The join with `into givers` is a GroupJoin: each quest comes with givers, the sequence of people whose Id matches its GiverId, which is empty for the lost ledger. The second from walks each quest's givers, as a second from always does (lesson 3.9.1), making a row for each one.

                Without DefaultIfEmpty, an empty givers would make no rows at all, and the lost ledger would vanish. `givers.DefaultIfEmpty()` gives back givers as it is when it has someone in it, and a sequence holding one null when it doesn't. So the lost ledger gets one row, with giver null.

                This is exactly what LeftJoin does in one call. You'll see this shape in code written before .NET 10.

                **Try this:** take out `.DefaultIfEmpty()`, leaving `from giver in givers`. The lost ledger's line disappears, as it would with Join.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<Hero> party = [new Hero("Ayla"), new Hero("Bram"), new Hero("Cole")];
                List<Pet> pets = [new Pet("Hawk", "Ayla"), new Pet("Hound", "Cole"), new Pet("Ferret", "Ayla")];

                var counts = party.GroupJoin(pets, hero => hero.Name, pet => pet.Owner, (hero, theirPets) => $"{hero.Name} {theirPets.Count()}");
                Console.WriteLine(string.Join(", ", counts));

                record Hero(string Name);
                record Pet(string Name, string Owner);
                """,
                "What does this print?",
                ["Ayla 2, Bram 0, Cole 1", "Ayla 2, Cole 1", "Ayla 1, Cole 1, Ayla 1", "Ayla 2, Bram 1, Cole 1"],
                0,
                "GroupJoin calls the lambda once per hero, with all of that hero's pets. Ayla has two, Cole one, and Bram's group is empty, but he still gets a result: 0."),
            new PredictQuestion(
                """
                List<Hero> party = [new Hero("Ayla"), new Hero("Bram"), new Hero("Cole")];
                List<Pet> pets = [new Pet("Hawk", "Ayla"), new Pet("Hound", "Cole"), new Pet("Ferret", "Ayla")];

                var rows = party.LeftJoin(pets, hero => hero.Name, pet => pet.Owner, (hero, pet) => $"{hero.Name}: {pet?.Name ?? "-"}");
                Console.WriteLine(string.Join(", ", rows));

                record Hero(string Name);
                record Pet(string Name, string Owner);
                """,
                "What does this print?",
                ["Ayla: Hawk, Ayla: Ferret, Bram: -, Cole: Hound", "Ayla: Hawk, Ferret, Bram: -, Cole: Hound", "Ayla: Hawk, Ayla: Ferret, Cole: Hound", "Ayla: Hawk, Bram: -, Cole: Hound"],
                0,
                "LeftJoin makes one row per match, so Ayla gets two rows. Bram has no pet, so he gets one row with null for the pet, and ?? prints a dash."),
            new PredictQuestion(
                """
                string[] loot = [];
                string[] more = ["rope", "torch"];

                Console.WriteLine(string.Join(", ", loot.DefaultIfEmpty("nothing")));
                Console.WriteLine(string.Join(", ", more.DefaultIfEmpty("nothing")));
                """,
                "What does this print?",
                ["nothing, then rope, torch", "An empty line, then rope, torch", "nothing, then nothing", "nothing, then rope, torch, nothing"],
                0,
                "DefaultIfEmpty only steps in when the sequence is empty: then it gives one item, the value you handed it. A sequence with items in it comes back as it was."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Every hero's kills",
                Prompt = """
                    Write a program with this party and the kills from today's fights:

                    ```
                    string[] party = ["Ayla", "Bram", "Cole", "Dain"];
                    List<Kill> kills =
                    [
                        new Kill("Ayla", "Wolf"),
                        new Kill("Cole", "Ghoul"),
                        new Kill("Ayla", "Bandit"),
                        new Kill("Cole", "Wolf"),
                        new Kill("Ayla", "Rat swarm")
                    ];

                    record Kill(string Hero, string Monster);
                    ```

                    Use GroupJoin to print every hero, with how many kills they made, even if it's none:

                    ```text
                    Ayla: 3 kills
                    Bram: 0 kills
                    Cole: 2 kills
                    Dain: 0 kills
                    ```
                    """,
                ExpectedOutput = "Ayla: 3 kills\nBram: 0 kills\nCole: 2 kills\nDain: 0 kills",
                MustContain = [".GroupJoin("],
                MustNotContain = ["3 kills", "Bram: 0"],
                Hint = "Each hero is a string, so it's its own key: hero => hero. The kill's key is kill => kill.Hero, and the last lambda takes (hero, theirKills) and counts theirKills.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dain"];
                    List<Kill> kills =
                    [
                        new Kill("Ayla", "Wolf"),
                        new Kill("Cole", "Ghoul"),
                        new Kill("Ayla", "Bandit"),
                        new Kill("Cole", "Wolf"),
                        new Kill("Ayla", "Rat swarm")
                    ];

                    var tally = party.GroupJoin(
                        kills,
                        hero => hero,
                        kill => kill.Hero,
                        (hero, theirKills) => $"{hero}: {theirKills.Count()} kills");

                    foreach (string line in tally)
                    {
                        Console.WriteLine(line);
                    }

                    record Kill(string Hero, string Monster);
                    """,
            },
            new Exercise
            {
                Id = "3.9.4.e2",
                Tier = ExerciseTier.Core,
                Title = "What the trader will pay",
                Prompt = """
                    Write a program with this bag and the trader's price list:

                    ```
                    string[] bag = ["Wolf pelt", "Strange key", "Iron dagger"];
                    List<Price> prices = [new Price("Healing draught", 8), new Price("Iron dagger", 12), new Price("Wolf pelt", 4)];

                    record Price(string Item, int Gold);
                    ```

                    Use LeftJoin so that every item in the bag gets a line, with `no price` for an item the trader doesn't list:

                    ```text
                    Wolf pelt: 4 gold
                    Strange key: no price
                    Iron dagger: 12 gold
                    ```
                    """,
                ExpectedOutput = "Wolf pelt: 4 gold\nStrange key: no price\nIron dagger: 12 gold",
                MustContain = [".LeftJoin("],
                MustNotContain = ["4 gold", "Strange key: no"],
                Hint = "The item is its own key: item => item. In the last lambda, price is a Price?, so check it: price is null ? ... : ....",
                Solution = """
                    string[] bag = ["Wolf pelt", "Strange key", "Iron dagger"];
                    List<Price> prices = [new Price("Healing draught", 8), new Price("Iron dagger", 12), new Price("Wolf pelt", 4)];

                    var offers = bag.LeftJoin(
                        prices,
                        item => item,
                        price => price.Item,
                        (item, price) => price is null ? $"{item}: no price" : $"{item}: {price.Gold} gold");

                    foreach (string line in offers)
                    {
                        Console.WriteLine(line);
                    }

                    record Price(string Item, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.9.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Nobody left off the board",
                Prompt = """
                    This program uses Join, so Brother Ash is missing and Sister Hale has two lines. Change it to use GroupJoin, so each person has exactly one line: their quest titles with ` and ` between them, or `nothing to give` when they have none. It should print:

                    ```text
                    Maren the miller: Wolves at the mill
                    Old Tobin: A cart in the ditch
                    Sister Hale: Herbs for the healer and The drowned bell
                    Brother Ash: nothing to give
                    ```
                    """,
                StarterCode = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var board = people.Join(quests, person => person.Id, quest => quest.GiverId, (person, quest) => $"{person.Name}: {quest.Title}");

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
                ExpectedOutput = "Maren the miller: Wolves at the mill\nOld Tobin: A cart in the ditch\nSister Hale: Herbs for the healer and The drowned bell\nBrother Ash: nothing to give",
                MustContain = [".GroupJoin(", ".Any()"],
                MustNotContain = ["Brother Ash: nothing"],
                Hint = "The keys stay the same. The last lambda now gets (person, theirQuests): ask theirQuests.Any(), and if there are some, string.Join(\" and \", theirQuests.Select(quest => quest.Title)).",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var board = people.GroupJoin(
                        quests,
                        person => person.Id,
                        quest => quest.GiverId,
                        (person, theirQuests) => theirQuests.Any()
                            ? $"{person.Name}: {string.Join(" and ", theirQuests.Select(quest => quest.Title))}"
                            : $"{person.Name}: nothing to give");

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new Exercise
            {
                Id = "3.9.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Who's on watch",
                Prompt = """
                    Write a program with Ashford's watch posts and its guards:

                    ```
                    string[] posts = ["North gate", "Mill bridge", "Old tower"];
                    List<Guard> guards = [new Guard("Rook", "North gate"), new Guard("Vessa", "Old tower"), new Guard("Dunn", "North gate")];

                    record Guard(string Name, string Post);
                    ```

                    In query syntax, with `join ... into`, print every post with the names of its guards, or `unguarded` when it has none:

                    ```text
                    North gate: Rook, Dunn
                    Mill bridge: unguarded
                    Old tower: Vessa
                    ```
                    """,
                ExpectedOutput = "North gate: Rook, Dunn\nMill bridge: unguarded\nOld tower: Vessa",
                MustContain = ["join ", " into ", " equals "],
                MustNotContain = [".GroupJoin(", "Mill bridge: unguarded", "Rook, Dunn"],
                Hint = "from post in posts, then join guard in guards on post equals guard.Post into onDuty. The select can use post and onDuty: onDuty.Any() ? ... : .... Give the lambda inside a name of its own, such as sentry.",
                Solution = """
                    string[] posts = ["North gate", "Mill bridge", "Old tower"];
                    List<Guard> guards = [new Guard("Rook", "North gate"), new Guard("Vessa", "Old tower"), new Guard("Dunn", "North gate")];

                    var watch =
                        from post in posts
                        join guard in guards on post equals guard.Post into onDuty
                        select onDuty.Any()
                            ? $"{post}: {string.Join(", ", onDuty.Select(sentry => sentry.Name))}"
                            : $"{post}: unguarded";

                    foreach (string line in watch)
                    {
                        Console.WriteLine(line);
                    }

                    record Guard(string Name, string Post);
                    """,
            },
            new Exercise
            {
                Id = "3.9.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quests to check",
                Prompt = """
                    Without looking back, write a program with Ashford's people and quests from lesson 3.9.3:

                    ```
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    ```

                    Use LeftJoin to make, for every quest, a tuple of its Id and its giver's name, which is null when there's no giver. Materialise it with ToList. Print each quest's id with its giver, or `no giver on file`, then how many quests have no giver:

                    ```text
                    Z01-Q001: Old Tobin
                    Z01-Q002: Sister Hale
                    Z01-Q004: Maren the miller
                    Z01-Q007: Sister Hale
                    Z01-Q009: no giver on file
                    Quests to check: 1
                    ```
                    """,
                ExpectedOutput = "Z01-Q001: Old Tobin\nZ01-Q002: Sister Hale\nZ01-Q004: Maren the miller\nZ01-Q007: Sister Hale\nZ01-Q009: no giver on file\nQuests to check: 1",
                MustContain = [".LeftJoin(", ".ToList()"],
                MustNotContain = ["Quests to check: 1", "Z01-Q009: no"],
                Hint = "The last lambda can make the tuple (quest.Id, Giver: giver?.Name). Print row.Giver ?? \"no giver on file\", and count the rows whose Giver is null with Count(row => row.Giver is null).",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var log = quests.LeftJoin(
                        people,
                        quest => quest.GiverId,
                        person => person.Id,
                        (quest, giver) => (quest.Id, Giver: giver?.Name)).ToList();

                    foreach (var entry in log)
                    {
                        Console.WriteLine($"{entry.Id}: {entry.Giver ?? "no giver on file"}");
                    }

                    Console.WriteLine($"Quests to check: {log.Count(row => row.Giver is null)}");

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new Exercise
            {
                Id = "3.9.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The older way, made new",
                Prompt = """
                    This program makes a left join the way code did before .NET 10, with `join ... into` and DefaultIfEmpty. Rewrite the query as one LeftJoin call. It should print exactly what it prints now:

                    ```text
                    A cart in the ditch, for Old Tobin
                    Herbs for the healer, for Sister Hale
                    Wolves at the mill, for Maren the miller
                    The drowned bell, for Sister Hale
                    The lost ledger, for nobody on file
                    ```
                    """,
                StarterCode = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var log =
                        from quest in quests
                        join person in people on quest.GiverId equals person.Id into givers
                        from giver in givers.DefaultIfEmpty()
                        select $"{quest.Title}, for {giver?.Name ?? "nobody on file"}";

                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
                ExpectedOutput = "A cart in the ditch, for Old Tobin\nHerbs for the healer, for Sister Hale\nWolves at the mill, for Maren the miller\nThe drowned bell, for Sister Hale\nThe lost ledger, for nobody on file",
                MustContain = [".LeftJoin("],
                MustNotContain = ["DefaultIfEmpty", " into "],
                Hint = "The two sides of equals become the two key lambdas, quest => quest.GiverId and person => person.Id, and the select becomes the last lambda, (quest, giver) => ....",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var log = quests.LeftJoin(
                        people,
                        quest => quest.GiverId,
                        person => person.Id,
                        (quest, giver) => $"{quest.Title}, for {giver?.Name ?? "nobody on file"}");

                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new Exercise
            {
                Id = "3.9.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The hunter's ledger",
                Prompt = """
                    Write a program with three zones and the foes the hunters found in them:

                    ```
                    string[] zones = ["Ashford Woods", "Mirefen", "Greywatch"];
                    List<Foe> foes =
                    [
                        new Foe("Wolf", "Ashford Woods", 40),
                        new Foe("Bog wisp", "Mirefen", 30),
                        new Foe("Rat swarm", "Ashford Woods", 25),
                        new Foe("Marsh hag", "Mirefen", 85)
                    ];

                    record Foe(string Name, string Zone, int Health);
                    ```

                    Use GroupJoin to give every zone one line. Its lambda finds the toughest foe with MaxBy, which gives null for an empty group, so it can tell a zone with no foes. Otherwise the line says how many foes there are, their health added up, and the toughest one's name:

                    ```text
                    Ashford Woods: 2 foes, 65 health, toughest Wolf
                    Mirefen: 2 foes, 115 health, toughest Marsh hag
                    Greywatch: no foes
                    ```
                    """,
                ExpectedOutput = "Ashford Woods: 2 foes, 65 health, toughest Wolf\nMirefen: 2 foes, 115 health, toughest Marsh hag\nGreywatch: no foes",
                MustContain = [".GroupJoin(", ".MaxBy(", ".Sum("],
                MustNotContain = ["65 health", "toughest Wolf"],
                Hint = "Write the last lambda as a statement lambda (lesson 3.6.3): (zone, found) => { ... }. Inside, Foe? toughest = found.MaxBy(foe => foe.Health); if it's null, return the no foes line; otherwise use found.Count() and found.Sum(foe => foe.Health).",
                Solution = """
                    string[] zones = ["Ashford Woods", "Mirefen", "Greywatch"];
                    List<Foe> foes =
                    [
                        new Foe("Wolf", "Ashford Woods", 40),
                        new Foe("Bog wisp", "Mirefen", 30),
                        new Foe("Rat swarm", "Ashford Woods", 25),
                        new Foe("Marsh hag", "Mirefen", 85)
                    ];

                    var ledger = zones.GroupJoin(
                        foes,
                        zone => zone,
                        foe => foe.Zone,
                        (zone, found) =>
                        {
                            Foe? toughest = found.MaxBy(foe => foe.Health);
                            if (toughest is null)
                            {
                                return $"{zone}: no foes";
                            }

                            return $"{zone}: {found.Count()} foes, {found.Sum(foe => foe.Health)} health, toughest {toughest.Name}";
                        });

                    foreach (string line in ledger)
                    {
                        Console.WriteLine(line);
                    }

                    record Foe(string Name, string Zone, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.9.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest log and the quiet folk",
                Prompt = """
                    Write a program with Ashford's quests from lesson 3.9.3 and its people, now with one more:

                    ```
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash"),
                        new Person("Z01-N05", "Widow Pell")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    ```

                    The writer of the zone wants two checks. First, the quest log: every quest, with its giver, or `someone not on file`, made with LeftJoin. Second, the people who give no quests, made with GroupJoin: give each person a tuple of their name and whether they give anything, keep those who don't with Where, and print their names with string.Join:

                    ```text
                    Quest log:
                    - Z01-Q001 A cart in the ditch, from Old Tobin
                    - Z01-Q002 Herbs for the healer, from Sister Hale
                    - Z01-Q004 Wolves at the mill, from Maren the miller
                    - Z01-Q007 The drowned bell, from Sister Hale
                    - Z01-Q009 The lost ledger, from someone not on file
                    Nothing to give: Brother Ash, Widow Pell
                    ```
                    """,
                ExpectedOutput = "Quest log:\n- Z01-Q001 A cart in the ditch, from Old Tobin\n- Z01-Q002 Herbs for the healer, from Sister Hale\n- Z01-Q004 Wolves at the mill, from Maren the miller\n- Z01-Q007 The drowned bell, from Sister Hale\n- Z01-Q009 The lost ledger, from someone not on file\nNothing to give: Brother Ash, Widow Pell",
                MustContain = [".LeftJoin(", ".GroupJoin(", ".Where("],
                MustNotContain = ["Nothing to give: Brother", "- Z01-Q001"],
                Hint = "For the second check, GroupJoin's last lambda can make (person.Name, Gives: theirQuests.Any()). Then .Where(entry => !entry.Gives).Select(entry => entry.Name) leaves just the names.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash"),
                        new Person("Z01-N05", "Widow Pell")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var log = quests.LeftJoin(
                        people,
                        quest => quest.GiverId,
                        person => person.Id,
                        (quest, giver) => $"- {quest.Id} {quest.Title}, from {giver?.Name ?? "someone not on file"}");

                    Console.WriteLine("Quest log:");
                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    var quiet = people
                        .GroupJoin(quests, person => person.Id, quest => quest.GiverId, (person, theirQuests) => (person.Name, Gives: theirQuests.Any()))
                        .Where(entry => !entry.Gives)
                        .Select(entry => entry.Name);

                    Console.WriteLine($"Nothing to give: {string.Join(", ", quiet)}");

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.4.d1",
                Prompt = """
                    This program should print each person with the titles of their quests, separated by commas. Brother Ash has none, so nothing follows his colon:

                    ```text
                    Maren the miller: Wolves at the mill
                    Old Tobin: A cart in the ditch
                    Sister Hale: Herbs for the healer, The drowned bell
                    Brother Ash:
                    ```

                    It doesn't compile: error **CS1061**, 'IEnumerable<Quest>' does not contain a definition for 'Title'. Fix the last lambda.
                    """,
                BrokenCode = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    var board = people.GroupJoin(
                        quests,
                        person => person.Id,
                        quest => quest.GiverId,
                        (person, theirQuests) => $"{person.Name}: {theirQuests.Title}");

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
                ExpectedOutput = "Maren the miller: Wolves at the mill\nOld Tobin: A cart in the ditch\nSister Hale: Herbs for the healer, The drowned bell\nBrother Ash:",
                Hint = "theirQuests isn't one quest: it's all of a person's quests, a sequence. Select the titles from it, and put commas between them with string.Join.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    var board = people.GroupJoin(
                        quests,
                        person => person.Id,
                        quest => quest.GiverId,
                        (person, theirQuests) => $"{person.Name}: {string.Join(", ", theirQuests.Select(quest => quest.Title))}");

                    foreach (string line in board)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.4.d2",
                Prompt = """
                    This program should print every quest with its giver, and `giver not on file` for the lost ledger:

                    ```text
                    A cart in the ditch: Old Tobin
                    Wolves at the mill: Maren the miller
                    The lost ledger: giver not on file
                    ```

                    It compiles with warning **CS8602**, Dereference of a possibly null reference. Then it prints two lines and stops with a NullReferenceException. Fix the last lambda.
                    """,
                BrokenCode = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var log = quests.LeftJoin(
                        people,
                        quest => quest.GiverId,
                        person => person.Id,
                        (quest, giver) => $"{quest.Title}: {giver.Name}");

                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
                ExpectedOutput = "A cart in the ditch: Old Tobin\nWolves at the mill: Maren the miller\nThe lost ledger: giver not on file",
                Hint = "LeftJoin hands the lambda null as giver when a quest has no match. Read it with ?. and give ?? the words to print instead.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    var log = quests.LeftJoin(
                        people,
                        quest => quest.GiverId,
                        person => person.Id,
                        (quest, giver) => $"{quest.Title}: {giver?.Name ?? "giver not on file"}");

                    foreach (string line in log)
                    {
                        Console.WriteLine(line);
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a left join?",
                null,
                ["A join that keeps every item of the first sequence, even those with no match in the second", "A join that keeps only the items that have a match", "A join that keeps every item of the second sequence", "A join that puts the second sequence before the first"],
                0,
                "Join keeps only matches. A left join keeps every item of the first sequence: GroupJoin gives each with its matches, and LeftJoin gives a row with null for each item that has none."),
            new QuizQuestion(
                "GroupJoin reaches a person who gives no quests. What does its last lambda get?",
                null,
                ["The person and an empty sequence of quests", "Nothing: the person is left out", "The person and null", "The person and every quest in the table"],
                0,
                "GroupJoin calls the lambda once for every outer item. When nothing matches, the sequence of matches is empty, but the person is still there."),
            new QuizQuestion(
                "In this call, what is p for a quest whose GiverId matches nobody?",
                "quests.LeftJoin(people, q => q.GiverId, p => p.Id, (q, p) => $\"{q.Title}: {p?.Name}\")",
                ["null", "An empty sequence", "The first person in the table", "The lambda isn't called for that quest"],
                0,
                "LeftJoin still calls the lambda once for a quest with no match, with null as the inner item. That's why the parameter is a Person?, and why p?.Name uses the ?. operator."),
            new QuizQuestion(
                "In query syntax, what turns a join clause into a GroupJoin?",
                null,
                ["into and a name after the join's keys", "group ... by after the join", "A second from clause", "orderby after the join"],
                0,
                "join q in quests on p.Id equals q.GiverId into theirQuests gives each p the sequence of its matches, named theirQuests. A second from is SelectMany, and group by is GroupBy."),
            new QuizQuestion(
                "What does DefaultIfEmpty() give back for an empty sequence of quests?",
                null,
                ["A sequence holding one null", "An empty sequence", "null instead of a sequence", "Nothing: it stops the program"],
                0,
                "For an empty sequence it gives a sequence with one default value in it, and the default for a record is null. That's how the older left join gave a quest with no giver one row."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.4.c1", "What is a left join?", "A join that keeps every item of the first sequence, even those with no match in the second."),
            new RecapCard("3.9.4.c2", "What does GroupJoin's last lambda get?", "One outer item and an IEnumerable of all its matches, which is empty when there are none. It's called once for every outer item."),
            new RecapCard("3.9.4.c3", "What does LeftJoin pass for a missing match?", "null for the inner item, so its lambda's second parameter is nullable. Read it with ?. and ??."),
            new RecapCard("3.9.4.c4", "How was a flat left join written before .NET 10?", "A GroupJoin (join ... into), then a second from over each group's DefaultIfEmpty(), which gives one null when the group is empty."),
        ],
    };

    private static LessonContent DistinctAndSetOperators() => new()
    {
        LessonId = "3.9.5",
        Concept = """
            Lesson 3.2.7 combined sets with UnionWith, IntersectWith and ExceptWith. Those belong to HashSet, and they change the set they're called on. LINQ asks the same questions of any sequence, and changes nothing: each method gives back a new sequence. Distinct takes the repeats out of one sequence. Union, Intersect and Except compare two sequences, and give their **union** (everything in either), their **intersection** (only what's in both) and their **difference** (what's in the first but not in the second).

            **Why you'd want it.** A loot log is full of repeats: three wolf pelts, two daggers. Which kinds of loot did the hunt turn up? Which monsters roam both the marsh and the crypt? Which items has the codex never seen? Each is a question about sets, but the data sits in ordinary lists and arrays. These methods ask it right there, in one line, without copying anything into a HashSet first.

            Think of two adventurers tipping out their packs on one blanket to compare. Every kind of thing either of them carries, each counted once, is the union. What they both carry is the intersection. What only you carry is the difference. When they've finished, each packs up exactly what they came with.

            **The kinds of loot in a log:**

            ```
            string[] loot = ["Wolf pelt", "Iron dagger", "Wolf pelt", "Healing draught", "Iron dagger", "Wolf pelt"];
            List<string> kinds = loot.Distinct().Order(StringComparer.Ordinal).ToList();

            Console.WriteLine($"{loot.Length} finds, {kinds.Count} kinds:");
            Console.WriteLine(string.Join(", ", kinds));
            ```

            ```text
            6 finds, 3 kinds:
            Healing draught, Iron dagger, Wolf pelt
            ```

            **Piece by piece:**

            - `loot.Distinct()` gives back each value once. The second and third Wolf pelt and the second Iron dagger are left out.
            - What counts as a repeat is the type's own equality. Two strings are equal when every character matches, capitals included. Two records are equal when all their values match (lesson 2.12.4). An object of a class of your own only matches itself, unless the class has its own Equals (lesson 2.15.2).
            - Distinct is deferred, like Where, and the array isn't touched: it still holds six finds.
            - Microsoft's documentation calls Distinct's result unordered: it doesn't promise which order the values come out in. So sort it before you print it, here with `Order(StringComparer.Ordinal)` (lesson 3.8.4).
            - ToList keeps the answer, so Count and string.Join don't run the query twice (lesson 3.8.9).

            **What counts as the same.** Distinct can take an equality comparer (lesson 3.2.9): `loot.Distinct(StringComparer.OrdinalIgnoreCase)` counts "Wolf pelt" and "wolf pelt" as one kind.

            **One of each, by a key.** DistinctBy keeps one item for each key: `kills.DistinctBy(kill => kill.Foe)` keeps one kill of each kind of foe. Microsoft's guide to set operations shows it keeping the first item it meets with each key. Its result is unordered too.

            **Two sequences:**

            ```
            string[] marsh = ["Wolf", "Bog wisp", "Marsh hag", "Rat swarm"];
            string[] crypt = ["Ghoul", "Rat swarm", "Bone archer", "Wolf"];

            Console.WriteLine(string.Join(", ", marsh.Union(crypt)));
            Console.WriteLine(string.Join(", ", marsh.Intersect(crypt)));
            Console.WriteLine(string.Join(", ", marsh.Except(crypt).Order(StringComparer.Ordinal)));
            ```

            ```text
            Wolf, Bog wisp, Marsh hag, Rat swarm, Ghoul, Bone archer
            Wolf, Rat swarm
            Bog wisp, Marsh hag
            ```

            - Union gives everything in either sequence, each once: the first sequence's items in order, then the second's that weren't given already.
            - Intersect gives what's in both, each once, in the order of the first.
            - Except gives what's in the first but not in the second, each once. Its order isn't promised, so it's sorted. Which sequence comes first matters: `crypt.Except(marsh)` is Ghoul and Bone archer.
            - Concat joins two sequences end to end and keeps every item, repeats too: `marsh.Concat(crypt)` holds eight names, with Wolf and Rat swarm twice. Concat counts every sighting; Union counts kinds.

            **The By forms.** UnionBy, IntersectBy and ExceptBy compare by a key you pick, as DistinctBy does. IntersectBy and ExceptBy take a sequence of keys, not of items: `shop.ExceptBy(owned, item => item.Name)` gives the shop's items whose names aren't in owned, an array of names.

            **LINQ or HashSet.** HashSet's methods change the set, and only work on sets. LINQ's change nothing, and work on any sequence. If you'll ask "is this in it?" again and again, keep a HashSet. For one question about two lists, LINQ says it in a line.

            **The rules:**

            1. Distinct gives back each value once. Pass an equality comparer to choose what counts as the same.
            2. Union: in either. Intersect: in both. Except: in the first but not in the second. Each item comes out at most once.
            3. Concat keeps every item, repeats too.
            4. DistinctBy, UnionBy, IntersectBy and ExceptBy compare by a key. IntersectBy and ExceptBy take a sequence of keys.
            5. None of them changes its sources, and all are deferred.
            6. Union keeps the first sequence's order, then the second's; Intersect keeps the first's. Sort what Distinct, Except and the By forms give before you print them.

            **Common mistakes:**

            - Union when you wanted every item: two healing draughts on two trips count as one. Use Concat.
            - `loot.Distinct();` on a line of its own. It changes nothing, and the answer is thrown away, as with OrderBy in lesson 3.8.4.
            - Records that differ in one value aren't repeats, so Distinct keeps both. Use DistinctBy with the property that matters.
            - Items where ExceptBy wants keys: `shop.ExceptBy(bag, item => item.Name)`, with bag a List<Item>, doesn't compile: **CS0411**, the type arguments for ExceptBy cannot be inferred from the usage. Hand it the names: `bag.Select(item => item.Name)`.
            - Trusting whatever order Distinct or Except happens to give.
            """,
        UnderTheHood = """
            **How Distinct remembers.** In .NET, Distinct walks its source once and keeps a HashSet of the values it has already given back. It works much like this iterator (lesson 3.4.4), built on HashSet's Add, which gives back true only for a value that's new (lesson 3.2.6):

            ```
            IEnumerable<string> OnceEach(IEnumerable<string> items)
            {
                HashSet<string> seen = [];
                foreach (string item in items)
                {
                    if (seen.Add(item))
                    {
                        yield return item;
                    }
                }
            }
            ```

            **Two sequences.** Except and Intersect put the whole second sequence into a set when they're first walked, then walk the first sequence and check each item against that set. Each check is quick, however long the second sequence is. Union walks the first sequence and then the second, giving back each item its set hasn't seen yet.

            **Hash codes again.** Because there's a set underneath, these methods find repeats the way a dictionary finds keys (lesson 3.2.10): by hash code first, then Equals. Records have both for their values. A class needs its own Equals and GetHashCode (lesson 2.15.2), or you pass an equality comparer that has them (lesson 3.2.9).

            **Lazy, like Where.** Nothing is compared until something walks the result, and walking it twice does all the comparing twice.
            """,
        Examples =
        [
            new WorkedExample(
                "Faces seen on the dice",
                """
                int[] rolls = [6, 2, 6, 3, 2, 6];
                List<int> faces = rolls.Distinct().Order().ToList();

                Console.WriteLine($"Rolled: {string.Join(", ", rolls)}");
                Console.WriteLine($"Faces seen: {string.Join(", ", faces)}");
                Console.WriteLine($"{faces.Count} different faces");
                """,
                """
                This prints:

                ```text
                Rolled: 6, 2, 6, 3, 2, 6
                Faces seen: 2, 3, 6
                3 different faces
                ```

                Distinct gives back each roll once: 6, 2 and 3. Its order isn't promised, so Order sorts the faces, smallest first, and ToList keeps them, ready for both string.Join and Count.

                The first line shows that the array still holds all six rolls. Distinct made a new sequence and left the array alone.

                **Try this:** add a roll of 5 to the array, and predict both lines before you run it.
                """),
            new WorkedExample(
                "Two hunting grounds",
                """
                string[] woods = ["Wolf", "Rat swarm", "Bandit", "Wolf"];
                string[] mines = ["Rat swarm", "Cave bear", "Bandit"];

                Console.WriteLine($"Either: {string.Join(", ", woods.Union(mines))}");
                Console.WriteLine($"Both: {string.Join(", ", woods.Intersect(mines))}");
                Console.WriteLine($"Woods only: {string.Join(", ", woods.Except(mines))}");
                Console.WriteLine($"Mines only: {string.Join(", ", mines.Except(woods))}");
                Console.WriteLine($"Sightings: {woods.Concat(mines).Count()}");
                """,
                """
                This prints:

                ```text
                Either: Wolf, Rat swarm, Bandit, Cave bear
                Both: Rat swarm, Bandit
                Woods only: Wolf
                Mines only: Cave bear
                Sightings: 7
                ```

                The woods saw a Wolf twice, but Union gives it once: first the woods' monsters in order, skipping the second Wolf, then the one monster of the mines that's new, the Cave bear.

                Intersect walks the woods in order and keeps what the mines have too: Rat swarm and Bandit. Except is a difference, so which sequence comes first matters: the woods without the mines is the Wolf, and the mines without the woods is the Cave bear. Each gives one name here, so there's no order to worry about.

                Concat keeps everything: four sightings in the woods and three in the mines make seven.

                **Try this:** add a Cave bear to the woods. Work out which lines change, and which stay the same, before you run it.
                """),
            new WorkedExample(
                "By a key: the shop and the bag",
                """
                List<Item> shop =
                [
                    new Item("Iron dagger", "Common", 12),
                    new Item("Oak shield", "Uncommon", 18),
                    new Item("Silver ring", "Rare", 30),
                    new Item("Healing draught", "Common", 8)
                ];
                string[] bag = ["Oak shield", "rope", "Healing draught"];

                var toBuy = shop.ExceptBy(bag, item => item.Name).OrderBy(item => item.Price);
                var owned = shop.IntersectBy(bag, item => item.Name).OrderBy(item => item.Price);
                var firstOfEach = shop.DistinctBy(item => item.Rarity).OrderBy(item => item.Price);

                Console.WriteLine($"Worth buying: {string.Join(", ", toBuy.Select(item => item.Name))}");
                Console.WriteLine($"Already in the bag: {string.Join(", ", owned.Select(item => item.Name))}");
                Console.WriteLine($"First of each rarity: {string.Join(", ", firstOfEach.Select(item => item.Name))}");

                record Item(string Name, string Rarity, int Price);
                """,
                """
                This prints:

                ```text
                Worth buying: Iron dagger, Silver ring
                Already in the bag: Healing draught, Oak shield
                First of each rarity: Iron dagger, Oak shield, Silver ring
                ```

                The bag holds names, not Items, so the By forms are what fit. ExceptBy takes the names to leave out, and a lambda that gives each shop item's name. The dagger and the ring aren't in the bag, and OrderBy puts them cheapest first. IntersectBy keeps the shop items whose names are in the bag, and they're sorted by price too, because the By forms don't promise an order. The rope in the bag matches nothing in the shop, so it changes nothing.

                DistinctBy keeps one item for each rarity: the first Common it meets is the Iron dagger, so the Healing draught, Common too, is left out. The three are then sorted by price.

                **Try this:** put "Silver ring" in the bag, and work out all three lines before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<Item> found = [new Item("Wolf pelt", 4), new Item("Wolf pelt", 4), new Item("Wolf pelt", 5)];
                Console.WriteLine(found.Distinct().Count());

                record Item(string Name, int Price);
                """,
                "What does this print?",
                ["2", "1", "3", "0"],
                0,
                "Records are equal when all their values match. The first two pelts match, so they're one; the third has a different price, so it's another. To count kinds by name alone, use DistinctBy(item => item.Name)."),
            new PredictQuestion(
                """
                string[] ayla = ["rope", "torch"];
                string[] bram = ["torch", "shield"];
                Console.WriteLine(string.Join(", ", ayla.Union(bram)));
                Console.WriteLine(ayla.Concat(bram).Count());
                """,
                "What does this print?",
                ["rope, torch, shield, then 4", "rope, torch, torch, shield, then 4", "rope, torch, shield, then 3", "torch, then 4"],
                0,
                "Union gives each item once: Ayla's in order, then Bram's new shield. Concat keeps every item, so it holds four, torch twice."),
            new PredictQuestion(
                """
                string[] carried = ["rope", "Torch", "map"];
                string[] needed = ["torch", "map", "rope"];
                Console.WriteLine(string.Join(", ", carried.Intersect(needed)));
                """,
                "What does this print?",
                ["rope, map", "rope, Torch, map", "torch, map, rope", "map, rope"],
                0,
                "Intersect keeps the items of the first sequence that the second has too, in the first's order. Strings are compared capitals and all, so Torch doesn't match torch. StringComparer.OrdinalIgnoreCase as a last argument would make it match."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The kinds of loot",
                Prompt = """
                    Write a program with this loot log:

                    ```
                    string[] loot = ["Wolf pelt", "Healing draught", "Wolf pelt", "Iron dagger", "Healing draught", "Wolf pelt"];
                    ```

                    With Distinct, make a list of the kinds of loot, sorted with `Order(StringComparer.Ordinal)`. Print them, then how many kinds came from how many finds:

                    ```text
                    Kinds: Healing draught, Iron dagger, Wolf pelt
                    3 kinds from 6 finds
                    ```
                    """,
                ExpectedOutput = "Kinds: Healing draught, Iron dagger, Wolf pelt\n3 kinds from 6 finds",
                MustContain = [".Distinct()", "StringComparer.Ordinal"],
                MustNotContain = ["Healing draught, Iron", "3 kinds"],
                Hint = "Copy the shape of the first program in the lesson: loot.Distinct().Order(StringComparer.Ordinal).ToList(). The list's Count is the number of kinds, and the array's Length the number of finds.",
                Solution = """
                    string[] loot = ["Wolf pelt", "Healing draught", "Wolf pelt", "Iron dagger", "Healing draught", "Wolf pelt"];
                    List<string> kinds = loot.Distinct().Order(StringComparer.Ordinal).ToList();

                    Console.WriteLine($"Kinds: {string.Join(", ", kinds)}");
                    Console.WriteLine($"{kinds.Count} kinds from {loot.Length} finds");
                    """,
            },
            new Exercise
            {
                Id = "3.9.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Either zone, or both",
                Prompt = """
                    Write a program with the monsters seen in two zones:

                    ```
                    string[] ashford = ["Rat swarm", "Wolf", "Bandit"];
                    string[] greywatch = ["Bandit", "Ghoul", "Rat swarm", "Grave knight"];
                    ```

                    Print the monsters seen in either zone, with Union, and those seen in both, with Intersect:

                    ```text
                    Seen anywhere: Rat swarm, Wolf, Bandit, Ghoul, Grave knight
                    Seen in both: Rat swarm, Bandit
                    ```
                    """,
                ExpectedOutput = "Seen anywhere: Rat swarm, Wolf, Bandit, Ghoul, Grave knight\nSeen in both: Rat swarm, Bandit",
                MustContain = [".Union(", ".Intersect("],
                MustNotContain = ["Rat swarm, Wolf", "Rat swarm, Bandit"],
                Hint = "ashford.Union(greywatch) gives Ashford's monsters, then Greywatch's new ones. ashford.Intersect(greywatch) keeps Ashford's monsters that Greywatch has too, in Ashford's order. Both orders are promised, so no sorting is needed.",
                Solution = """
                    string[] ashford = ["Rat swarm", "Wolf", "Bandit"];
                    string[] greywatch = ["Bandit", "Ghoul", "Rat swarm", "Grave knight"];

                    Console.WriteLine($"Seen anywhere: {string.Join(", ", ashford.Union(greywatch))}");
                    Console.WriteLine($"Seen in both: {string.Join(", ", ashford.Intersect(greywatch))}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.5.e3",
                Tier = ExerciseTier.Core,
                Title = "New for the codex",
                Prompt = """
                    This program finds the items that aren't in the codex yet with a loop. Replace the list, the foreach and the if with one query made with Except, sorted with `Order(StringComparer.Ordinal)`, because Except doesn't promise an order. It should print:

                    ```text
                    New for the codex: Ember amulet, Silver ring
                    ```
                    """,
                StarterCode = """
                    string[] found = ["Wolf pelt", "Silver ring", "Iron dagger", "Ember amulet"];
                    string[] codex = ["Wolf pelt", "Iron dagger", "Oak shield"];

                    List<string> newFinds = [];
                    foreach (string item in found)
                    {
                        if (!codex.Contains(item))
                        {
                            newFinds.Add(item);
                        }
                    }

                    Console.WriteLine($"New for the codex: {string.Join(", ", newFinds)}");
                    """,
                ExpectedOutput = "New for the codex: Ember amulet, Silver ring",
                MustContain = [".Except(codex)", "StringComparer.Ordinal"],
                MustNotContain = ["newFinds.Add(", "if ("],
                Hint = "The items found that aren't in the codex are the difference found.Except(codex). Add .Order(StringComparer.Ordinal) after it, and keep the result in an IEnumerable<string>.",
                Solution = """
                    string[] found = ["Wolf pelt", "Silver ring", "Iron dagger", "Ember amulet"];
                    string[] codex = ["Wolf pelt", "Iron dagger", "Oak shield"];

                    IEnumerable<string> newFinds = found.Except(codex).Order(StringComparer.Ordinal);

                    Console.WriteLine($"New for the codex: {string.Join(", ", newFinds)}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A shopping list in three hands",
                Prompt = """
                    Three people wrote the party's shopping list, each in their own way:

                    ```
                    string[] list = ["rope", "Torch", "ROPE", "lantern", "torch", "rope"];
                    ```

                    Write a program that prints how many lines the list has, how many different spellings there are with Distinct, and how many different things there are with Distinct and StringComparer.OrdinalIgnoreCase:

                    ```text
                    Lines on the list: 6
                    Different spellings: 5
                    Different things: 3
                    ```
                    """,
                ExpectedOutput = "Lines on the list: 6\nDifferent spellings: 5\nDifferent things: 3",
                MustContain = [".Distinct()", ".Distinct(StringComparer.OrdinalIgnoreCase)"],
                MustNotContain = ["spellings: 5", "things: 3"],
                Hint = "list.Distinct().Count() compares capitals and all. list.Distinct(StringComparer.OrdinalIgnoreCase).Count() counts rope and ROPE as one thing.",
                Solution = """
                    string[] list = ["rope", "Torch", "ROPE", "lantern", "torch", "rope"];

                    Console.WriteLine($"Lines on the list: {list.Length}");
                    Console.WriteLine($"Different spellings: {list.Distinct().Count()}");
                    Console.WriteLine($"Different things: {list.Distinct(StringComparer.OrdinalIgnoreCase).Count()}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two packs",
                Prompt = """
                    Without looking back, write a program with these two packs:

                    ```
                    string[] ayla = ["rope", "torch", "herbs", "map"];
                    string[] bram = ["shield", "torch", "rope", "whetstone"];
                    ```

                    Print what both of them carry, with Intersect; what only Ayla carries, with Except, sorted with `Order(StringComparer.Ordinal)`; and everything between them, with Union:

                    ```text
                    Both carry: rope, torch
                    Only Ayla: herbs, map
                    Between them: rope, torch, herbs, map, shield, whetstone
                    ```
                    """,
                ExpectedOutput = "Both carry: rope, torch\nOnly Ayla: herbs, map\nBetween them: rope, torch, herbs, map, shield, whetstone",
                MustContain = [".Intersect(", ".Except(", ".Union("],
                MustNotContain = ["rope, torch", "herbs, map"],
                Hint = "Each line is string.Join over one call: ayla.Intersect(bram), ayla.Except(bram) with a sort after it, and ayla.Union(bram). Ayla's pack comes first each time.",
                Solution = """
                    string[] ayla = ["rope", "torch", "herbs", "map"];
                    string[] bram = ["shield", "torch", "rope", "whetstone"];

                    Console.WriteLine($"Both carry: {string.Join(", ", ayla.Intersect(bram))}");
                    Console.WriteLine($"Only Ayla: {string.Join(", ", ayla.Except(bram).Order(StringComparer.Ordinal))}");
                    Console.WriteLine($"Between them: {string.Join(", ", ayla.Union(bram))}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What you don't own yet",
                Prompt = """
                    Write a program with this shop and the names of what the hero already owns:

                    ```
                    List<Item> shop =
                    [
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Healing draught", "Common", 8),
                        new Item("Ember amulet", "Epic", 120),
                        new Item("Silver ring", "Rare", 30),
                        new Item("Iron dagger", "Common", 12)
                    ];
                    string[] owned = ["Iron dagger", "Oak shield"];

                    record Item(string Name, string Rarity, int Price);
                    ```

                    With ExceptBy, keep the shop's items whose names aren't in owned, sort them cheapest first, and print each one:

                    ```text
                    Healing draught: 8 gold
                    Silver ring: 30 gold
                    Ember amulet: 120 gold
                    ```
                    """,
                ExpectedOutput = "Healing draught: 8 gold\nSilver ring: 30 gold\nEmber amulet: 120 gold",
                MustContain = [".ExceptBy(owned, ", ".OrderBy("],
                MustNotContain = ["8 gold", "120 gold"],
                Hint = "owned is a sequence of keys, so it goes first: shop.ExceptBy(owned, item => item.Name). Then .OrderBy(item => item.Price), and a foreach to print each Item.",
                Solution = """
                    List<Item> shop =
                    [
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Healing draught", "Common", 8),
                        new Item("Ember amulet", "Epic", 120),
                        new Item("Silver ring", "Rare", 30),
                        new Item("Iron dagger", "Common", 12)
                    ];
                    string[] owned = ["Iron dagger", "Oak shield"];

                    var notOwned = shop.ExceptBy(owned, item => item.Name).OrderBy(item => item.Price);

                    foreach (Item item in notOwned)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                    }

                    record Item(string Name, string Rarity, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.9.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The first kill of each foe",
                Prompt = """
                    In Emberfall, the first kill of each kind of foe rolls for loot twice. This program should list those first kills, but Distinct keeps all six: no two Kill records are equal, because their rounds differ. Use DistinctBy to keep one kill for each foe, then sort them by round, since DistinctBy doesn't promise an order. It should print:

                    ```text
                    Round 1: first Wolf, roll twice
                    Round 3: first Bandit, roll twice
                    Round 5: first Ghoul, roll twice
                    ```
                    """,
                StarterCode = """
                    List<Kill> kills =
                    [
                        new Kill(1, "Wolf"),
                        new Kill(2, "Wolf"),
                        new Kill(3, "Bandit"),
                        new Kill(4, "Wolf"),
                        new Kill(5, "Ghoul"),
                        new Kill(6, "Bandit")
                    ];

                    foreach (Kill kill in kills.Distinct())
                    {
                        Console.WriteLine($"Round {kill.Round}: first {kill.Foe}, roll twice");
                    }

                    record Kill(int Round, string Foe);
                    """,
                ExpectedOutput = "Round 1: first Wolf, roll twice\nRound 3: first Bandit, roll twice\nRound 5: first Ghoul, roll twice",
                MustContain = [".DistinctBy(", ".OrderBy("],
                MustNotContain = [".Distinct()"],
                Hint = "The key is the foe: kills.DistinctBy(kill => kill.Foe) keeps the first kill it meets of each. Then .OrderBy(kill => kill.Round) puts them back in the order they happened.",
                Solution = """
                    List<Kill> kills =
                    [
                        new Kill(1, "Wolf"),
                        new Kill(2, "Wolf"),
                        new Kill(3, "Bandit"),
                        new Kill(4, "Wolf"),
                        new Kill(5, "Ghoul"),
                        new Kill(6, "Bandit")
                    ];

                    var firstKills = kills.DistinctBy(kill => kill.Foe).OrderBy(kill => kill.Round);

                    foreach (Kill kill in firstKills)
                    {
                        Console.WriteLine($"Round {kill.Round}: first {kill.Foe}, roll twice");
                    }

                    record Kill(int Round, string Foe);
                    """,
            },
            new Exercise
            {
                Id = "3.9.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The collector's report",
                Prompt = """
                    The codex lists every item a collector can find. Write a program with it and the finds of three trips:

                    ```
                    string[] codex = ["Wolf pelt", "Healing draught", "Iron dagger", "Oak shield", "Silver ring", "Ember amulet"];
                    string[] firstTrip = ["Wolf pelt", "Iron dagger", "Wolf pelt"];
                    string[] secondTrip = ["Healing draught", "Wolf pelt", "Oak shield"];
                    string[] thirdTrip = ["Iron dagger", "Wolf pelt", "Healing draught", "Wolf pelt"];
                    ```

                    Work out, with one method each time:

                    - how many finds there were in all, repeats included, with Concat and Count;
                    - the kinds found, with Union, kept in a list in the order Union gives them;
                    - what was found on every trip, with Intersect;
                    - what's still missing from the codex, with Except, sorted with `Order(StringComparer.Ordinal)`.

                    Then print:

                    ```text
                    10 finds, 4 kinds: Wolf pelt, Iron dagger, Healing draught, Oak shield
                    Found on every trip: Wolf pelt
                    Still missing: Ember amulet, Silver ring
                    ```
                    """,
                ExpectedOutput = "10 finds, 4 kinds: Wolf pelt, Iron dagger, Healing draught, Oak shield\nFound on every trip: Wolf pelt\nStill missing: Ember amulet, Silver ring",
                MustContain = [".Concat(", ".Union(", ".Intersect(", ".Except("],
                MustNotContain = ["10 finds", "Ember amulet, Silver", "Wolf pelt, Iron dagger, Healing"],
                Hint = "Calls chain: firstTrip.Concat(secondTrip).Concat(thirdTrip), and the same shape with Union and with Intersect. What's missing is the codex without the kinds found: codex.Except(kinds).",
                Solution = """
                    string[] codex = ["Wolf pelt", "Healing draught", "Iron dagger", "Oak shield", "Silver ring", "Ember amulet"];
                    string[] firstTrip = ["Wolf pelt", "Iron dagger", "Wolf pelt"];
                    string[] secondTrip = ["Healing draught", "Wolf pelt", "Oak shield"];
                    string[] thirdTrip = ["Iron dagger", "Wolf pelt", "Healing draught", "Wolf pelt"];

                    int finds = firstTrip.Concat(secondTrip).Concat(thirdTrip).Count();
                    List<string> kinds = firstTrip.Union(secondTrip).Union(thirdTrip).ToList();
                    IEnumerable<string> everyTrip = firstTrip.Intersect(secondTrip).Intersect(thirdTrip);
                    IEnumerable<string> missing = codex.Except(kinds).Order(StringComparer.Ordinal);

                    Console.WriteLine($"{finds} finds, {kinds.Count} kinds: {string.Join(", ", kinds)}");
                    Console.WriteLine($"Found on every trip: {string.Join(", ", everyTrip)}");
                    Console.WriteLine($"Still missing: {string.Join(", ", missing)}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.5.d1",
                Prompt = """
                    This program should print `Worth buying: Iron dagger, Silver ring`, but it doesn't compile: error **CS0411**, which says the type arguments for ExceptBy cannot be inferred from the usage. Fix the line that makes toBuy.
                    """,
                BrokenCode = """
                    List<Item> shop =
                    [
                        new Item("Iron dagger", 12),
                        new Item("Oak shield", 18),
                        new Item("Silver ring", 30)
                    ];
                    List<Item> bag = [new Item("Oak shield", 18)];

                    var toBuy = shop.ExceptBy(bag, item => item.Name).OrderBy(item => item.Price);
                    Console.WriteLine($"Worth buying: {string.Join(", ", toBuy.Select(item => item.Name))}");

                    record Item(string Name, int Price);
                    """,
                ExpectedOutput = "Worth buying: Iron dagger, Silver ring",
                Hint = "ExceptBy's first argument is a sequence of keys, not of items. The lambda says the key is a name, a string, but bag is a list of Items. Hand it the bag's names, with a Select.",
                Solution = """
                    List<Item> shop =
                    [
                        new Item("Iron dagger", 12),
                        new Item("Oak shield", 18),
                        new Item("Silver ring", 30)
                    ];
                    List<Item> bag = [new Item("Oak shield", 18)];

                    var toBuy = shop.ExceptBy(bag.Select(item => item.Name), item => item.Name).OrderBy(item => item.Price);
                    Console.WriteLine($"Worth buying: {string.Join(", ", toBuy.Select(item => item.Name))}");

                    record Item(string Name, int Price);
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.5.d2",
                Prompt = """
                    The healer pays for every healing draught the party brings back. This program should print `Healing draughts found: 3`, but it prints `Healing draughts found: 1`. Fix it.
                    """,
                BrokenCode = """
                    string[] firstTrip = ["Healing draught", "Wolf pelt", "Healing draught"];
                    string[] secondTrip = ["Iron dagger", "Healing draught"];

                    int draughts = firstTrip.Union(secondTrip).Count(item => item == "Healing draught");
                    Console.WriteLine($"Healing draughts found: {draughts}");
                    """,
                ExpectedOutput = "Healing draughts found: 3",
                Hint = "Union gives each item once, so three draughts become one. Which method joins two sequences end to end and keeps every item?",
                Solution = """
                    string[] firstTrip = ["Healing draught", "Wolf pelt", "Healing draught"];
                    string[] secondTrip = ["Iron dagger", "Healing draught"];

                    int draughts = firstTrip.Concat(secondTrip).Count(item => item == "Healing draught");
                    Console.WriteLine($"Healing draughts found: {draughts}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does loot.Distinct() give back?",
                null,
                ["A new sequence with each value once; loot doesn't change", "loot itself, with its repeats taken out", "Only the values that appear exactly once", "The number of different values"],
                0,
                "Distinct is a query like Where: it gives back a new sequence and leaves its source alone. Repeats are left out, but one of each value stays. Count() would give the number."),
            new QuizQuestion(
                "Which counts every potion found on two trips, repeats included?",
                null,
                ["firstTrip.Concat(secondTrip).Count(item => item == \"potion\")", "firstTrip.Union(secondTrip).Count(item => item == \"potion\")", "firstTrip.Intersect(secondTrip).Count(item => item == \"potion\")", "firstTrip.Distinct().Count(item => item == \"potion\")"],
                0,
                "Concat joins the trips end to end and keeps every item. Union, Intersect and Distinct all give each value at most once, so they'd count the potion once."),
            new QuizQuestion(
                "What does this print?",
                "string[] marsh = [\"Wolf\", \"Bog wisp\", \"Rat swarm\"];\nstring[] crypt = [\"Ghoul\", \"Wolf\"];\nConsole.WriteLine(string.Join(\", \", crypt.Except(marsh)));",
                ["Ghoul", "Bog wisp, Rat swarm", "Wolf", "Ghoul, Bog wisp, Rat swarm"],
                0,
                "Except keeps what's in the first sequence, the crypt, but not in the second. The Wolf is in both, so only the Ghoul is left. marsh.Except(crypt) would give Bog wisp and Rat swarm."),
            new QuizQuestion(
                "Why does this lesson sort the results of Distinct and Except before printing them?",
                null,
                ["Microsoft's documentation doesn't promise their order, so sorting makes the output certain", "They always give their results in reverse order", "string.Join can't print a sequence that isn't sorted", "Distinct only works on sorted sequences"],
                0,
                "Their documentation calls the result unordered. A program that prints them as they come relies on something nobody promised. Union's and Intersect's orders are documented, so they can be printed as they are."),
            new QuizQuestion(
                "In shop.ExceptBy(owned, item => item.Name), what must owned be?",
                null,
                ["A sequence of names: the keys of the items to leave out", "A sequence of Items", "A HashSet<Item>", "One name, as a string"],
                0,
                "ExceptBy and IntersectBy take a sequence of keys. The lambda says what an item's key is, here its name, so owned holds names."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.5.c1", "What does Distinct do?", "Gives back each value of a sequence once, as a new sequence, and leaves the source alone. An equality comparer, such as StringComparer.OrdinalIgnoreCase, decides what counts as the same."),
            new RecapCard("3.9.5.c2", "What do Union, Intersect and Except give?", "Union: everything in either sequence. Intersect: what's in both. Except: what's in the first but not the second. Each item at most once."),
            new RecapCard("3.9.5.c3", "Union or Concat?", "Union drops repeats. Concat joins two sequences end to end and keeps every item."),
            new RecapCard("3.9.5.c4", "How are ExceptBy and IntersectBy different from Except and Intersect?", "They compare items by a key you pick, and their first argument is a sequence of keys, such as names, not of items."),
        ],
    };

    private static LessonContent ZipAndChunk() => new()
    {
        LessonId = "3.9.6",
        Concept = """
            Some sequences belong together by position. The party's names sit in one array and their rolls for who goes first sit in another: the first name goes with the first roll, the second with the second. Zip walks two sequences side by side and pairs their items up, first with first, second with second. Chunk does a different job with one sequence: it cuts it into pieces of a set size. A **chunk** is one of the pieces of a set size that Chunk cuts a sequence into. The last piece can be smaller.

            **Why you'd want them.** Data often comes in matching lists: names and rolls, hits and the armour that turned them, a foe's health at the end of each round. Zip puts each pair together without a counter or an index. And long lists need cutting up: a bag shown a few items to a page, recruits sent out in squads of three, bouts of two in the arena. Chunk does the cutting.

            Think of the zip on a coat. A tooth from the left side meets a tooth from the right, one pair at a time, and where one side runs out, the zip stops. Chunk is a baker slicing a long loaf into slices of the same width: the end slice is whatever's left.

            **Pairing by position:**

            ```
            string[] heroes = ["Ayla", "Bram", "Cole"];
            int[] rolls = [14, 7, 19];

            foreach (var (hero, roll) in heroes.Zip(rolls))
            {
                Console.WriteLine($"{hero} rolled {roll}");
            }
            ```

            ```text
            Ayla rolled 14
            Bram rolled 7
            Cole rolled 19
            ```

            **Piece by piece:**

            - `heroes.Zip(rolls)` walks both arrays at once, and makes a tuple (lesson 1.16.5) from each pair: Ayla with 14, then Bram with 7, then Cole with 19.
            - The tuple's elements are called First, from the sequence before the dot, and Second, from the one in the brackets. Each pair's type is `(string First, int Second)`.
            - `var (hero, roll)` unpacks each pair into two variables (lesson 1.16.6). Without it, write `pair.First` and `pair.Second`.
            - Neither array changes, and Zip is deferred, like Select.

            **Making something from each pair.** Hand Zip a lambda as its second argument, and it calls it with each pair's two items and gives back what it makes: `heroes.Zip(rolls, (hero, roll) => $"{hero}: {roll}")` is a sequence of strings. The lambda's first parameter gets the items of the sequence before the dot.

            **Different lengths.** Zip stops at the end of the shorter sequence. Four heroes and three rolls make three pairs, and the fourth hero is left out without a word.

            **Three at once.** `names.Zip(roles, levels)` pairs three sequences, into tuples with First, Second and Third.

            **Each item with the next.** Zip a sequence with itself one step on, and each item is paired with the one after it: `health.Zip(health.Skip(1), (before, after) => before - after)` turns a foe's health at the end of each round into the damage done in each round.

            **Cutting into chunks:**

            ```
            string[] bag = ["rope", "torch", "map", "herbs", "lantern", "chalk", "flint"];

            foreach (string[] page in bag.Chunk(3))
            {
                Console.WriteLine(string.Join(", ", page));
            }
            ```

            ```text
            rope, torch, map
            herbs, lantern, chalk
            flint
            ```

            - `bag.Chunk(3)` gives back a sequence of arrays, an `IEnumerable<string[]>`. Each array is one chunk.
            - Every chunk holds 3 items except the last, which holds what's left: here, just the flint.
            - Each chunk is an ordinary array, with Length and [ ], and LINQ works on it like any other.

            **Chunk, or Skip and Take.** Lesson 3.8.8 picked out one page with Skip and Take. Chunk gives you every page, in order. Walk the chunks to show them all; use Skip and Take to jump to one.

            **The rules:**

            1. Zip pairs items by position, first with first. With no lambda, each pair is a tuple with First and Second.
            2. Zip stops at the end of the shorter sequence.
            3. Chunk(size) cuts a sequence into arrays of size items each; the last can be smaller.
            4. The size must be 1 or more.
            5. Both are deferred, and neither changes its source.

            **Common mistakes:**

            - Zipping lists that don't line up. Sort the names but not the rolls, and every pair is wrong, with nothing to warn you. To match items by a key, such as an id, use Join (lesson 3.9.3).
            - Missing a dropped item. Zip four heroes with three rolls and the fourth is gone. When every item matters, check the counts match first.
            - Reaching for names Zip didn't give: `pair.Name` is **CS1061**, '(string First, int Second)' does not contain a definition for 'Name'. The elements are First and Second.
            - Chunk(0), or a size worked out as 0: the program stops with an ArgumentOutOfRangeException.
            - Printing a chunk with `Console.WriteLine(page)`. That prints the name of a .NET type, as printing a query did (lesson 3.8.1). Use string.Join.
            """,
        UnderTheHood = """
            **Two enumerators at once.** Zip asks each sequence for an enumerator (lesson 3.4.1) and moves them on together. At each step it calls MoveNext on the first and then on the second, and it stops as soon as either has nothing more. That's why the shorter sequence decides the length. It's also why Zip is happy with an endless iterator, such as XpTable from lesson 3.4.5: `names.Zip(XpTable())` stops when the names run out, so XpTable is asked for no more numbers than there are names.

            **New arrays, one at a time.** Chunk walks its source once. It fills a new array with items, and hands the array out when it holds size items or when the source runs out. The arrays are copies: putting something else into a chunk doesn't change the source. And because Chunk is lazy, it works on an endless sequence too, one chunk at a time.

            **No index to get wrong.** A for loop that pairs two arrays with `[i]` works until the day one array is shorter than the other. Then `rolls[i]` reaches past the end, and the program stops with an IndexOutOfRangeException. Zip just stops at the shorter one. Counting your own pages has the same trap: an off-by-one error (lesson 1.19.5) loses the last item or repeats one. Chunk does the counting for you.
            """,
        Examples =
        [
            new WorkedExample(
                "Rolls for the party",
                """
                string[] heroes = ["Ayla", "Bram", "Cole", "Dain"];
                int[] rolls = [14, 7, 19];

                foreach (var pair in heroes.Zip(rolls))
                {
                    Console.WriteLine($"{pair.First} rolled {pair.Second}");
                }

                Console.WriteLine($"{heroes.Length} heroes, {heroes.Zip(rolls).Count()} pairs");
                """,
                """
                This prints:

                ```text
                Ayla rolled 14
                Bram rolled 7
                Cole rolled 19
                4 heroes, 3 pairs
                ```

                Each pair is a tuple. Its First comes from heroes, the array before the dot, and its Second from rolls, the one in the brackets. The pair isn't unpacked here, so the loop reads pair.First and pair.Second.

                There are four heroes but only three rolls, so Zip stops after three pairs. Dain gets no line at all, and nothing complains: the last line shows the counts don't match.

                **Try this:** add a roll of 11 for Dain, and run it again. Then swap the arrays round, `rolls.Zip(heroes)`, and fix the WriteLine to match.
                """),
            new WorkedExample(
                "Health, round by round",
                """
                int[] health = [180, 152, 131, 97, 70];
                List<int> hits = health.Zip(health.Skip(1), (before, after) => before - after).ToList();

                Console.WriteLine($"Damage each round: {string.Join(", ", hits)}");
                Console.WriteLine($"Biggest hit: {hits.Max()}");
                """,
                """
                This prints:

                ```text
                Damage each round: 28, 21, 34, 27
                Biggest hit: 34
                ```

                The array is the Grave knight's health at the start and at the end of each round. `health.Skip(1)` is the same numbers one step on, starting at 152. Zip pairs 180 with 152, 152 with 131, and so on, and the lambda turns each pair into the damage done: before minus after.

                Five readings make four pairs, because the shorter sequence, the one that skipped a number, runs out first. That's exactly right: five readings have four rounds between them.

                ToList keeps the hits, because they're used twice: by string.Join and by Max.

                **Try this:** print the round number with each hit, using Select with an index (lesson 3.8.3).
                """),
            new WorkedExample(
                "The bag, a page at a time",
                """
                const int PageSize = 3;
                string[] bag = ["Wolf pelt", "Iron dagger", "Healing draught", "Oak shield", "Silver ring", "Rope", "Torch"];

                var pages = bag.Chunk(PageSize).Select((items, index) => $"Page {index + 1}: {string.Join(", ", items)}");
                foreach (string page in pages)
                {
                    Console.WriteLine(page);
                }

                Console.WriteLine($"{bag.Chunk(PageSize).Count()} pages, {PageSize} to a page");
                """,
                """
                This prints:

                ```text
                Page 1: Wolf pelt, Iron dagger, Healing draught
                Page 2: Oak shield, Silver ring, Rope
                Page 3: Torch
                3 pages, 3 to a page
                ```

                Chunk cuts the seven items into arrays of three. Select with an index (lesson 3.8.3) turns each chunk into a line with its page number, counting from 0, so the line adds 1. Each chunk is a string[], so string.Join prints its items.

                The last page holds only the Torch: what was left after two full pages. Counting the chunks gives the number of pages, without any sums of your own.

                **Try this:** change PageSize to 2. How many pages are there now, and what's on the last one?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] heroes = ["Ayla", "Bram", "Cole"];
                int[] rolls = [5, 9];
                Console.WriteLine(heroes.Zip(rolls).Count());
                """,
                "What does this print?",
                ["2", "3", "5", "Nothing: the program stops because the lengths differ"],
                0,
                "Zip stops at the end of the shorter sequence. There are only two rolls, so there are two pairs, and Cole is left out without a word."),
            new PredictQuestion(
                """
                int[] coins = [5, 3, 8, 2, 6, 4, 1];
                foreach (int[] pile in coins.Chunk(3))
                {
                    Console.Write($"{pile.Sum()} ");
                }
                """,
                "What does this print?",
                ["16 12 1", "16 12", "5 2 1", "29"],
                0,
                "Chunk(3) makes [5, 3, 8], [2, 6, 4] and [1]: the last chunk holds what's left. Their sums are 16, 12 and 1. Nothing is dropped."),
            new PredictQuestion(
                """
                string[] foes = ["Wolf", "Ghoul"];
                int[] health = [40, 75];
                var lines = health.Zip(foes, (hp, name) => $"{name}: {hp}");
                Console.WriteLine(string.Join(" | ", lines));
                """,
                "What does this print?",
                ["Wolf: 40 | Ghoul: 75", "40: Wolf | 75: Ghoul", "Wolf: 75 | Ghoul: 40", "It doesn't compile: the lambda's parameters are in the wrong order"],
                0,
                "The lambda's first parameter gets the items of the sequence before the dot, health, and its second gets the foes. The names hp and name match that, and the string puts the name first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Names and levels",
                Prompt = """
                    Write a program with these two arrays, where the levels are in the same order as the names:

                    ```
                    string[] names = ["Wolf", "Ghoul", "Bandit"];
                    int[] levels = [2, 5, 4];
                    ```

                    Pair them with Zip, and print each pair:

                    ```text
                    Wolf is level 2
                    Ghoul is level 5
                    Bandit is level 4
                    ```
                    """,
                ExpectedOutput = "Wolf is level 2\nGhoul is level 5\nBandit is level 4",
                MustContain = [".Zip(levels)"],
                MustNotContain = ["Wolf is level", "is level 2"],
                Hint = "Copy the shape of the first program in the lesson: foreach (var (name, level) in names.Zip(levels)), and print $\"{name} is level {level}\".",
                Solution = """
                    string[] names = ["Wolf", "Ghoul", "Bandit"];
                    int[] levels = [2, 5, 4];

                    foreach (var (name, level) in names.Zip(levels))
                    {
                        Console.WriteLine($"{name} is level {level}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Two to a page",
                Prompt = """
                    Write a program with this bag:

                    ```
                    string[] bag = ["Wolf pelt", "Iron dagger", "Healing draught", "Oak shield", "Silver ring"];
                    ```

                    Cut it into pages of 2 with Chunk, and print each page with its number, counting pages in a variable as you go:

                    ```text
                    Page 1: Wolf pelt, Iron dagger
                    Page 2: Healing draught, Oak shield
                    Page 3: Silver ring
                    ```
                    """,
                ExpectedOutput = "Page 1: Wolf pelt, Iron dagger\nPage 2: Healing draught, Oak shield\nPage 3: Silver ring",
                MustContain = [".Chunk(2)", "string.Join("],
                MustNotContain = ["Page 1:", "Page 3", "Wolf pelt, Iron dagger"],
                Hint = "Start int page = 1; before a foreach (string[] items in bag.Chunk(2)). Print the page with string.Join(\", \", items), then add 1 to page.",
                Solution = """
                    string[] bag = ["Wolf pelt", "Iron dagger", "Healing draught", "Oak shield", "Silver ring"];

                    int page = 1;
                    foreach (string[] items in bag.Chunk(2))
                    {
                        Console.WriteLine($"Page {page}: {string.Join(", ", items)}");
                        page++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.6.e3",
                Tier = ExerciseTier.Core,
                Title = "From index to Zip",
                Prompt = """
                    This program pairs each hero with their damage using an index. Replace the for loop: make the lines with Zip and a lambda, keep them in an `IEnumerable<string> lines`, and print them with a foreach. It should print the same as now:

                    ```text
                    Ayla deals 12
                    Bram deals 7
                    Cole deals 15
                    ```
                    """,
                StarterCode = """
                    string[] heroes = ["Ayla", "Bram", "Cole"];
                    int[] damage = [12, 7, 15];

                    for (int i = 0; i < heroes.Length; i++)
                    {
                        Console.WriteLine($"{heroes[i]} deals {damage[i]}");
                    }
                    """,
                ExpectedOutput = "Ayla deals 12\nBram deals 7\nCole deals 15",
                MustContain = [".Zip(damage, (", "IEnumerable<string> lines"],
                MustNotContain = ["[i]", "for ("],
                Hint = "heroes.Zip(damage, (hero, hit) => ...) calls the lambda with a hero and that hero's damage. Make the same string the WriteLine makes now.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram", "Cole"];
                    int[] damage = [12, 7, 15];

                    IEnumerable<string> lines = heroes.Zip(damage, (hero, hit) => $"{hero} deals {hit}");
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Not enough torches",
                Prompt = """
                    Four heroes go into the mine, with three lights between them. Write a program with:

                    ```
                    string[] party = ["Ayla", "Bram", "Cole", "Dain"];
                    string[] lights = ["pine torch", "oil lamp", "lantern"];
                    ```

                    Zip them to hand out the lights. Then, with Skip, print who's left without one:

                    ```text
                    Ayla carries the pine torch
                    Bram carries the oil lamp
                    Cole carries the lantern
                    In the dark: Dain
                    ```
                    """,
                ExpectedOutput = "Ayla carries the pine torch\nBram carries the oil lamp\nCole carries the lantern\nIn the dark: Dain",
                MustContain = [".Zip(lights)", ".Skip("],
                MustNotContain = ["In the dark: Dain", "Ayla carries"],
                Hint = "Zip stops when the lights run out. The heroes it left out are the party after the first lights.Length of them: party.Skip(lights.Length).",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dain"];
                    string[] lights = ["pine torch", "oil lamp", "lantern"];

                    foreach (var (hero, light) in party.Zip(lights))
                    {
                        Console.WriteLine($"{hero} carries the {light}");
                    }

                    Console.WriteLine($"In the dark: {string.Join(", ", party.Skip(lights.Length))}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three in a row",
                Prompt = """
                    Without looking back, write a program with these three arrays:

                    ```
                    string[] names = ["Ayla", "Bram", "Cole"];
                    string[] roles = ["ranger", "guardian", "cleric"];
                    int[] levels = [3, 4, 2];
                    ```

                    Zip all three in one call, unpack each tuple in the foreach, and print:

                    ```text
                    Ayla the ranger, level 3
                    Bram the guardian, level 4
                    Cole the cleric, level 2
                    ```
                    """,
                ExpectedOutput = "Ayla the ranger, level 3\nBram the guardian, level 4\nCole the cleric, level 2",
                MustContain = [".Zip(roles, levels)"],
                MustNotContain = ["Ayla the ranger", "level 3"],
                Hint = "Zip takes two other sequences at once and makes tuples with First, Second and Third. var (name, role, level) unpacks all three.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    string[] roles = ["ranger", "guardian", "cleric"];
                    int[] levels = [3, 4, 2];

                    foreach (var (name, role, level) in names.Zip(roles, levels))
                    {
                        Console.WriteLine($"{name} the {role}, level {level}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Damage from the health readings",
                Prompt = """
                    The cave bear's health was read at the start of the fight and at the end of each round:

                    ```
                    int[] health = [110, 96, 81, 70, 52];
                    ```

                    Write a program that zips health with itself one step on, turning each pair into the damage of that round, and keeps the hits in a list. Print each round's damage, with its number from Select with an index, and then the total:

                    ```text
                    Round 1: 14 damage
                    Round 2: 15 damage
                    Round 3: 11 damage
                    Round 4: 18 damage
                    Total: 58
                    ```
                    """,
                ExpectedOutput = "Round 1: 14 damage\nRound 2: 15 damage\nRound 3: 11 damage\nRound 4: 18 damage\nTotal: 58",
                MustContain = [".Zip(health.Skip(1)", ".Sum()"],
                MustNotContain = ["14 damage", "Total: 58"],
                Hint = "health.Zip(health.Skip(1), (before, after) => before - after) gives each round's damage. Keep it with ToList, print hits.Select((hit, index) => ...) with index + 1 as the round, then hits.Sum().",
                Solution = """
                    int[] health = [110, 96, 81, 70, 52];
                    List<int> hits = health.Zip(health.Skip(1), (before, after) => before - after).ToList();

                    foreach (string line in hits.Select((hit, index) => $"Round {index + 1}: {hit} damage"))
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"Total: {hits.Sum()}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Squads of three",
                Prompt = """
                    This program sends the recruits out in squads of three, cutting the array up with Skip and Take in a loop. Replace the while loop with a foreach over Chunk(3), so there's no start to keep track of, and print how many recruits each group has too. It should print:

                    ```text
                    Group 1 (3): Ayla, Bram, Cole
                    Group 2 (3): Dain, Esk, Fenn
                    Group 3 (2): Gale, Hux
                    ```
                    """,
                StarterCode = """
                    string[] recruits = ["Ayla", "Bram", "Cole", "Dain", "Esk", "Fenn", "Gale", "Hux"];

                    int group = 1;
                    int start = 0;
                    while (start < recruits.Length)
                    {
                        string[] members = recruits.Skip(start).Take(3).ToArray();
                        Console.WriteLine($"Group {group}: {string.Join(", ", members)}");
                        group++;
                        start += 3;
                    }
                    """,
                ExpectedOutput = "Group 1 (3): Ayla, Bram, Cole\nGroup 2 (3): Dain, Esk, Fenn\nGroup 3 (2): Gale, Hux",
                MustContain = [".Chunk(3)", ".Length}"],
                MustNotContain = [".Skip(", ".Take(", "start"],
                Hint = "foreach (string[] members in recruits.Chunk(3)) hands you each squad as an array, so members.Length is its size. Keep the group counter; the start variable can go.",
                Solution = """
                    string[] recruits = ["Ayla", "Bram", "Cole", "Dain", "Esk", "Fenn", "Gale", "Hux"];

                    int group = 1;
                    foreach (string[] members in recruits.Chunk(3))
                    {
                        Console.WriteLine($"Group {group} ({members.Length}): {string.Join(", ", members)}");
                        group++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The arena bracket",
                Prompt = """
                    The arena pairs its fighters in the order they signed up. Write a program with a record `Fighter(string Name, int Power)` and these arrays:

                    ```
                    string[] fighters = ["Ayla", "Bram", "Cole", "Dain", "Esk"];
                    int[] power = [14, 11, 9, 16, 12];
                    ```

                    1. Zip the arrays with a lambda that makes a Fighter from each name and power.
                    2. Cut the fighters into bouts of two with Chunk.
                    3. In each bout, sort the fighters by power, highest first. The first one goes through. A bout with one fighter is a bye, and that fighter goes through too.
                    4. Print each bout as below, counting bouts as you go, and then everyone who went through.

                    ```text
                    Bout 1: Ayla (14) beats Bram (11)
                    Bout 2: Dain (16) beats Cole (9)
                    Bout 3: Esk gets a bye
                    Through: Ayla, Dain, Esk
                    ```
                    """,
                ExpectedOutput = "Bout 1: Ayla (14) beats Bram (11)\nBout 2: Dain (16) beats Cole (9)\nBout 3: Esk gets a bye\nThrough: Ayla, Dain, Esk",
                MustContain = ["record Fighter(string Name, int Power)", ".Zip(", ".Chunk(2)", ".OrderByDescending("],
                MustNotContain = ["Ayla (14)", "Through: Ayla"],
                Hint = "fighters.Zip(power, (name, strength) => new Fighter(name, strength)).Chunk(2) gives each bout as a Fighter[]. Spread the sorted bout into an array, [.. bout.OrderByDescending(...)], so you can read [0], [1] and Length.",
                Solution = """
                    string[] fighters = ["Ayla", "Bram", "Cole", "Dain", "Esk"];
                    int[] power = [14, 11, 9, 16, 12];

                    List<string> through = [];
                    int number = 1;
                    foreach (Fighter[] bout in fighters.Zip(power, (name, strength) => new Fighter(name, strength)).Chunk(2))
                    {
                        Fighter[] ranked = [.. bout.OrderByDescending(fighter => fighter.Power)];
                        if (ranked.Length == 1)
                        {
                            Console.WriteLine($"Bout {number}: {ranked[0].Name} gets a bye");
                        }
                        else
                        {
                            Console.WriteLine($"Bout {number}: {ranked[0].Name} ({ranked[0].Power}) beats {ranked[1].Name} ({ranked[1].Power})");
                        }

                        through.Add(ranked[0].Name);
                        number++;
                    }

                    Console.WriteLine($"Through: {string.Join(", ", through)}");

                    record Fighter(string Name, int Power);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.6.d1",
                Prompt = """
                    This program should print each monster's level:

                    ```text
                    Wolf: level 2
                    Ghoul: level 5
                    Bandit: level 4
                    ```

                    It doesn't compile: error **CS1061**, '(string First, int Second)' does not contain a definition for 'Name'. Fix it.
                    """,
                BrokenCode = """
                    string[] names = ["Wolf", "Ghoul", "Bandit"];
                    int[] levels = [2, 5, 4];

                    foreach (var pair in names.Zip(levels))
                    {
                        Console.WriteLine($"{pair.Name}: level {pair.Level}");
                    }
                    """,
                ExpectedOutput = "Wolf: level 2\nGhoul: level 5\nBandit: level 4",
                Hint = "Zip names its tuple's elements itself: First for the item from the sequence before the dot, Second for the one in the brackets. Or unpack each pair into names of your own with var (name, level).",
                Solution = """
                    string[] names = ["Wolf", "Ghoul", "Bandit"];
                    int[] levels = [2, 5, 4];

                    foreach (var pair in names.Zip(levels))
                    {
                        Console.WriteLine($"{pair.First}: level {pair.Second}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.6.d2",
                Prompt = """
                    Each hit is reduced by what the armour blocked. This program should print `Damage: 9, 6, 10`, but it prints `Damage: -9, -6, -10`. Fix it.
                    """,
                BrokenCode = """
                    int[] hits = [15, 10, 18];
                    int[] blocked = [6, 4, 8];

                    IEnumerable<int> damage = hits.Zip(blocked, (block, hit) => hit - block);
                    Console.WriteLine($"Damage: {string.Join(", ", damage)}");
                    """,
                ExpectedOutput = "Damage: 9, 6, 10",
                Hint = "The lambda's first parameter gets the items of the sequence before the dot, hits, whatever you name it. Here it's called block, so the sum is back to front.",
                Solution = """
                    int[] hits = [15, 10, 18];
                    int[] blocked = [6, 4, 8];

                    IEnumerable<int> damage = hits.Zip(blocked, (hit, block) => hit - block);
                    Console.WriteLine($"Damage: {string.Join(", ", damage)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "names has 4 items and levels has 3. What does names.Zip(levels) give back?",
                null,
                ["3 tuples: the first three names, each with its level", "4 tuples, the last with a level of 0", "Nothing: the program stops because the lengths differ", "7 items: the names and then the levels"],
                0,
                "Zip pairs by position and stops at the end of the shorter sequence. The fourth name has no level to go with, so it's left out without a word."),
            new QuizQuestion(
                "What are the elements of the tuples that a.Zip(b) makes called?",
                null,
                ["First and Second", "Item and Index", "Key and Value", "Left and Right"],
                0,
                "First comes from the sequence before the dot, Second from the one in the brackets. Unpack them into names of your own with var (x, y), or pass a lambda to make something else."),
            new QuizQuestion(
                "What does this print?",
                "int[] coins = [5, 3, 8, 2, 6, 4, 1];\nConsole.WriteLine(coins.Chunk(3).Count());",
                ["3", "2", "7", "Nothing: the program stops, because 7 doesn't divide by 3"],
                0,
                "Chunk(3) makes two chunks of three and a last chunk with the one coin left over. The last chunk can be smaller; nothing is dropped."),
            new QuizQuestion(
                "bag is a List<string>. What type is each item that bag.Chunk(4) gives?",
                null,
                ["string[]: each chunk is an array", "List<string>", "string", "int, the size of the chunk"],
                0,
                "Chunk gives back an IEnumerable<string[]>. Each chunk is an ordinary array, so it has Length and [ ], and LINQ works on it."),
            new QuizQuestion(
                "A list of quests and a list of the people who give them are in different orders. How should you pair each quest with its giver?",
                null,
                ["With Join, which matches them by the giver's id", "With Zip, which pairs them by position", "With Chunk(2)", "With Concat"],
                0,
                "Zip only pairs items that sit in the same position. When two lists are linked by a key, such as an id, Join matches them however they're ordered."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.6.c1", "What does Zip do?", "Pairs two sequences item by item, by position, first with first, and stops at the end of the shorter one."),
            new RecapCard("3.9.6.c2", "What does a.Zip(b) give back with no lambda?", "A sequence of tuples whose elements are called First, from a, and Second, from b."),
            new RecapCard("3.9.6.c3", "What does Chunk(3) give back?", "A sequence of arrays of 3 items each, except the last, which holds whatever is left."),
            new RecapCard("3.9.6.c4", "How do you pair each item with the next one?", "Zip the sequence with itself one step on: items.Zip(items.Skip(1), (before, after) => ...)."),
        ],
    };

    private static LessonContent AggregateFoldingASequence() => new()
    {
        LessonId = "3.9.7",
        Concept = """
            Lesson 3.8.7's methods each answer one fixed question: Sum adds, Max keeps the biggest, Count counts. Each one walks the sequence carrying a single value along, a **running total** (lesson 1.5.5) of its own kind. Aggregate is the general version: you say how to combine the result so far with the next item, and it does the walking. That value is the **accumulator**: the result so far that Aggregate carries from one item to the next, like a running total. Where it starts is the **seed**: the value an accumulator starts from, such as the 0 a running total begins at.

            **Why you'd want it.** Not every total is a sum. A blow passes through a helmet, then mail, then a shield, and each piece stops a share of what's left of it. A purse pays toll after toll on the road. A path is built up room by room into one line of text. Each of those walks the items in order and changes one value as it goes, and no ready-made method does exactly that.

            Think of a snowball rolling down a hill. It starts as a handful of snow, the seed. At every step it picks up what's lying there and rolls on, a little bigger. At the bottom, what you have is the last snowball, not the steps.

            **The smallest program:**

            ```
            int[] tolls = [3, 5, 2, 4];

            int purse = tolls.Aggregate(20, (gold, toll) => gold - toll);

            Console.WriteLine($"Set out with 20 gold, arrive with {purse}.");
            ```

            ```text
            Set out with 20 gold, arrive with 6.
            ```

            **Piece by piece:**

            - `tolls.Aggregate(20, ...)` takes two arguments: the seed, 20, and a lambda.
            - The lambda `(gold, toll) => gold - toll` has two parameters. The first is always the accumulator: the gold so far. The second is the next item: one toll. It gives back the new accumulator.
            - Aggregate calls the lambda once for each toll, in order, and each answer becomes the accumulator for the next call: 20 − 3 is 17, 17 − 5 is 12, 12 − 2 is 10, and 10 − 4 is 6.
            - What the last call gave back, 6, is what Aggregate gives back. Like Sum, it gives one value, and it runs straight away.

            **The seed sets the type.** The accumulator has the seed's type, which needn't be the items' type. The items can be ints and the accumulator a double: `armour.Aggregate(80.0, (left, percent) => left * (100 - percent) / 100)` lets each piece of armour stop a share of what's left of an 80-point blow. The seed can be a string that each item adds to: with the rooms gate, hall and crypt, `rooms.Aggregate("Camp", (path, room) => $"{path} > {room}")` gives `Camp > gate > hall > crypt`. It can even be a tuple, carrying two values at once, such as `(Count: 0, Total: 0)`.

            **Without a seed.** With only a lambda, Aggregate takes the first item as the accumulator's starting value, and calls the lambda for each item after it. The accumulator then has the items' own type. It suits picking one item by a rule of your own:

            ```
            string[] party = ["Ayla", "Bramwell", "Cole"];
            string longest = party.Aggregate((best, name) => name.Length > best.Length ? name : best);
            ```

            longest is Bramwell. With no first item there's nothing to start from, so on an empty sequence this form stops the program with an InvalidOperationException, Sequence contains no elements, as Max does (lesson 3.8.7). With a seed, an empty sequence just gives back the seed.

            **Finishing off.** A third argument, another lambda, turns the last accumulator into the answer. It suits a tuple: carry `(Count, Total)` through every item, then make the line to print from it at the end. The examples show one.

            **Ready-made first.** Sum, Count, Max, MinBy and string.Join say what they do in one word. Use them when they fit, and Aggregate when no method does what your loop does.

            **The rules:**

            1. `Aggregate(seed, (accumulator, item) => ...)` starts the accumulator at the seed, calls the lambda once for each item in order, and gives back the last accumulator.
            2. The lambda's first parameter is the accumulator and its second is the item, whatever you call them. It must give back the new accumulator.
            3. The accumulator has the seed's type, which can differ from the items' type.
            4. Without a seed, the first item starts the accumulator, and an empty sequence stops the program with an InvalidOperationException.
            5. A third argument, a lambda, turns the last accumulator into the answer.
            6. Aggregate runs at once and gives back one value.

            **Common mistakes:**

            - The parameters the wrong way round. The first is always the accumulator. `(toll, gold) => gold - toll` takes the gold so far away from each toll, and gives back nonsense with no error.
            - A seed of the wrong type: `armour.Aggregate(80, (left, percent) => left * (100 - percent) / 100.0)` doesn't compile: **CS0266**, Cannot implicitly convert type 'double' to 'int'. The seed 80 made the accumulator an int. Write 80.0.
            - The wrong seed: a product that starts at 0 stays 0, whatever the items are. Start multiplying from 1.
            - No seed, on a sequence that can be empty: InvalidOperationException.
            - Aggregate where Sum, Max or string.Join would say it plainly.
            """,
        UnderTheHood = """
            **It's a loop you already know.** Here is the toll road as you've written loops like it since unit 1.8:

            ```
            int[] tolls = [3, 5, 2, 4];
            int gold = 20;
            foreach (int toll in tolls)
            {
                gold = gold - toll;
            }
            ```

            Aggregate is that loop with its middle line handed over as a lambda. The variable set before the loop is the seed, the line inside the loop is your lambda, and the variable after the loop is the answer. The form without a seed is the same loop, started from the first item and run over the rest.

            **It runs at once.** Aggregate gives back one value, not a sequence, so like Sum and Count (lesson 3.8.9) it walks the whole sequence the moment it's called. On a sequence that never ends, it never finishes.

            **Other names.** Many languages call this fold or reduce: the sequence is folded up, one item at a time, into one value. Sum, Count, Min and Max could all be written with Aggregate. They have methods of their own because their names say what they mean. Unit 3.10, on functional programming, meets more ideas from the same family.

            **Building text.** Strings are immutable (lesson 1.9.6), so joining strings with + inside Aggregate makes a new string at every step. For a few words that's fine. For a long list, string.Join, or a StringBuilder (lesson 1.9.12) as the seed, builds the text once.
            """,
        Words =
        [
            new GlossaryWord("seed", "The value an accumulator starts from, such as the 0 a running total begins at."),
        ],
        Examples =
        [
            new WorkedExample(
                "The toll road",
                """
                int[] tolls = [3, 5, 2, 4];

                int purse = tolls.Aggregate(20, (gold, toll) => gold - toll);

                Console.WriteLine($"Set out with 20 gold, arrive with {purse}.");
                """,
                """
                This prints:

                ```text
                Set out with 20 gold, arrive with 6.
                ```

                Aggregate starts the accumulator, gold, at the seed, 20, and calls the lambda once for each toll:

                - 20 and 3 give 17.
                - 17 and 5 give 12.
                - 12 and 2 give 10.
                - 10 and 4 give 6.

                Each call's answer is the next call's gold. The last answer, 6, is what Aggregate gives back, and purse keeps it.

                **Try this:** add a toll of 7 to the end of the array, and work out what it prints before you run it.
                """),
            new WorkedExample(
                "Armour, piece by piece",
                """
                int[] armour = [20, 10, 25];

                double damage = armour.Aggregate(80.0, (left, percent) => left * (100 - percent) / 100);

                Console.WriteLine($"An 80-point blow: {damage:F1} damage gets through.");
                """,
                """
                This prints:

                ```text
                An 80-point blow: 43.2 damage gets through.
                ```

                Each number is how much of a blow one piece of armour stops, as a percentage: a helmet 20, mail 10, a shield 25. Each piece works on what the piece before let through, so adding the percentages up won't do: 20 + 10 + 25 is 55, but the blow loses less than 55% of itself. The helmet turns 80 into 64, the mail turns 64 into 57.6, and the shield turns 57.6 into 43.2.

                The seed is 80.0, a double, so the accumulator left is a double, while the items are ints. That's why the answer can have a fraction. `{damage:F1}` prints it with one decimal place.

                **Try this:** change the shield's 25 to 50, and work out what gets through before you run it.
                """),
            new WorkedExample(
                "Two totals at once",
                """
                int[] hits = [14, 9, 22, 17];

                string report = hits.Aggregate(
                    (Count: 0, Total: 0),
                    (so, hit) => (so.Count + 1, so.Total + hit),
                    so => $"{so.Count} hits, {so.Total} damage, {(double)so.Total / so.Count:F1} a hit");

                Console.WriteLine(report);
                """,
                """
                This prints:

                ```text
                4 hits, 62 damage, 15.5 a hit
                ```

                The seed is a tuple (lesson 1.16.5) with two named numbers, so the accumulator carries a count and a total together. Each call gives back a new tuple: one more hit, and the hit's damage added on. The accumulator has the seed's type, so its parts keep the names Count and Total all the way through.

                After the last hit, the accumulator is (4, 62). The third lambda turns it into the line to print. The cast to double (lesson 1.11.4) stops the division being integer division, which would drop the half.

                Count() and then Sum() would each walk the hits. Aggregate walks them once, which matters for a lazy query that does real work each time it's walked (lesson 3.8.9).

                **Try this:** add a fifth hit of 30 to the array, and check the average by hand.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] gains = [5, 10, 20];
                int result = gains.Aggregate(1, (total, gain) => total + gain);
                Console.WriteLine(result);
                """,
                "What does this print?",
                ["36", "35", "1000", "1"],
                0,
                "The accumulator starts at the seed, 1, and each gain is added on: 1 + 5 + 10 + 20 is 36. The seed isn't left out, so the answer isn't the plain sum, 35."),
            new PredictQuestion(
                """
                string[] names = ["Bram", "Ayla", "Esk"];
                string joined = names.Aggregate((so, name) => so + "-" + name);
                Console.WriteLine(joined);
                """,
                "What does this print?",
                ["Bram-Ayla-Esk", "-Bram-Ayla-Esk", "Bram-Ayla-Esk-", "Esk-Ayla-Bram"],
                0,
                "With no seed, the first name, Bram, starts the accumulator, and the lambda runs for each name after it, adding a dash and the name. Nothing comes before Bram, and nothing is added after Esk."),
            new PredictQuestion(
                """
                int[] multipliers = [2, 3, 4];
                int power = multipliers.Aggregate(0, (total, factor) => total * factor);
                Console.WriteLine(power);
                """,
                "What does this print?",
                ["0", "24", "9", "It doesn't compile"],
                0,
                "The seed is 0, and 0 times anything is 0, so every step gives 0. A product needs the seed 1, which would give 24."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.7.e1",
                Tier = ExerciseTier.Core,
                Title = "The market's prices",
                Prompt = """
                    Write a program with the array `int[] prices = [12, 7, 30, 5];`. Start with 100 gold, and use Aggregate to take each price away from the purse in turn. Print what's left:

                    ```text
                    Gold left: 46
                    ```
                    """,
                ExpectedOutput = "Gold left: 46",
                MustContain = [".Aggregate(", "100"],
                MustNotContain = ["46", ".Sum(", "foreach"],
                Hint = "Copy the shape of the toll road: prices.Aggregate(100, (gold, price) => gold - price). The seed comes first, then the lambda.",
                Solution = """
                    int[] prices = [12, 7, 30, 5];
                    int left = prices.Aggregate(100, (gold, price) => gold - price);

                    Console.WriteLine($"Gold left: {left}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.7.e2",
                Tier = ExerciseTier.Core,
                Title = "From loop to Aggregate",
                Prompt = """
                    A chest has three locks, and each has a chance of opening for the hero's lockpick. This program multiplies the chances together with a loop. Replace the loop with one call to Aggregate. It should still print:

                    ```text
                    Chance every lock opens: 36%
                    ```
                    """,
                StarterCode = """
                    double[] chances = [0.9, 0.8, 0.5];
                    double all = 1;
                    foreach (double chance in chances)
                    {
                        all *= chance;
                    }

                    Console.WriteLine($"Chance every lock opens: {all * 100:F0}%");
                    """,
                ExpectedOutput = "Chance every lock opens: 36%",
                MustContain = [".Aggregate("],
                MustNotContain = ["foreach", "all *="],
                Hint = "The variable before the loop is the seed, and the line inside it is the lambda: chances.Aggregate(1.0, (so, chance) => so * chance). Write the seed as 1.0, so the accumulator is a double.",
                Solution = """
                    double[] chances = [0.9, 0.8, 0.5];
                    double all = chances.Aggregate(1.0, (so, chance) => so * chance);

                    Console.WriteLine($"Chance every lock opens: {all * 100:F0}%");
                    """,
            },
            new Exercise
            {
                Id = "3.9.7.e3",
                Tier = ExerciseTier.Core,
                Title = "The longest name",
                Prompt = """
                    Write a program with the array `string[] party = ["Ayla", "Bramwell", "Cole", "Esk"];`. Use Aggregate without a seed to find the longest name: if the next name is longer than the best so far, it becomes the best. Print it:

                    ```text
                    Longest name: Bramwell
                    ```
                    """,
                ExpectedOutput = "Longest name: Bramwell",
                MustContain = [".Aggregate(("],
                MustNotContain = ["MaxBy", "OrderBy", "Longest name: Bramwell"],
                Hint = "With only a lambda, the first name starts the accumulator: party.Aggregate((best, name) => ...). The lambda gives back name when name.Length > best.Length, and best otherwise. The ?: operator says that in one line.",
                Solution = """
                    string[] party = ["Ayla", "Bramwell", "Cole", "Esk"];
                    string longest = party.Aggregate((best, name) => name.Length > best.Length ? name : best);

                    Console.WriteLine($"Longest name: {longest}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.7.e4",
                Tier = ExerciseTier.Core,
                Title = "The trail",
                Prompt = """
                    Write a program with the array `string[] rooms = ["gate", "hall", "crypt"];`. Use Aggregate with the seed `"Camp"` to build the trail: each room is added after the trail so far, with ` > ` between them. Print it:

                    ```text
                    Trail: Camp > gate > hall > crypt
                    ```
                    """,
                ExpectedOutput = "Trail: Camp > gate > hall > crypt",
                MustContain = [".Aggregate(", "\"Camp\""],
                MustNotContain = ["string.Join", "> gate"],
                Hint = "This time the seed is a string, so the accumulator is a string: rooms.Aggregate(\"Camp\", (path, room) => $\"{path} > {room}\").",
                Solution = """
                    string[] rooms = ["gate", "hall", "crypt"];
                    string trail = rooms.Aggregate("Camp", (path, room) => $"{path} > {room}");

                    Console.WriteLine($"Trail: {trail}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the day's ledger",
                Prompt = """
                    Without looking back, write a program with the array `int[] ledger = [-15, 40, -12, -50, 9];`: what the trader earned and spent in one day, in order. She starts with 10 gold. Use Aggregate to apply each entry to her purse, with one rule: she never spends more than she has, so an entry that would take the purse below 0 is skipped and the purse stays as it was. Print:

                    ```text
                    Gold at day's end: 47
                    ```
                    """,
                ExpectedOutput = "Gold at day's end: 47",
                MustContain = [".Aggregate("],
                MustNotContain = ["47", "foreach", ".Sum("],
                Hint = "The seed is 10. The lambda gives back gold + change, unless that's below 0, and then gold: (gold, change) => gold + change < 0 ? gold : gold + change.",
                Solution = """
                    int[] ledger = [-15, 40, -12, -50, 9];
                    int purse = ledger.Aggregate(10, (gold, change) => gold + change < 0 ? gold : gold + change);

                    Console.WriteLine($"Gold at day's end: {purse}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Kills and XP in one walk",
                Prompt = """
                    This program should print a line about the XP each kill gave the hero, worked out in one walk of the array. Finish it: use Aggregate with the seed `(Kills: 0, Xp: 0)`, a lambda that adds one kill and the kill's XP, and a third lambda that makes the line. The average has one decimal place:

                    ```text
                    4 kills, 230 XP, 57.5 XP a kill
                    ```
                    """,
                StarterCode = """
                    int[] xp = [40, 75, 60, 55];

                    // Walk xp once with Aggregate, starting from (Kills: 0, Xp: 0),
                    // and finish with a third lambda that makes the line to print.
                    string summary = "";

                    Console.WriteLine(summary);
                    """,
                ExpectedOutput = "4 kills, 230 XP, 57.5 XP a kill",
                MustContain = [".Aggregate(", "(Kills: 0, Xp: 0)"],
                MustNotContain = ["230", ".Sum(", ".Average(", ".Count("],
                Hint = "The middle lambda gives back a new tuple: (so, gain) => (so.Kills + 1, so.Xp + gain). The last one makes the text, and needs (double)so.Xp / so.Kills for the average.",
                Solution = """
                    int[] xp = [40, 75, 60, 55];

                    string summary = xp.Aggregate(
                        (Kills: 0, Xp: 0),
                        (so, gain) => (so.Kills + 1, so.Xp + gain),
                        so => $"{so.Kills} kills, {so.Xp} XP, {(double)so.Xp / so.Kills:F1} XP a kill");

                    Console.WriteLine(summary);
                    """,
            },
            new Exercise
            {
                Id = "3.9.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Breaking a tie",
                Prompt = """
                    Write a program with this crypt:

                    ```
                    List<Monster> crypt =
                    [
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Barrow king", "Undead", 11, 180)
                    ];

                    record Monster(string Name, string Family, int Level, int Health);
                    ```

                    The toughest monster has the most health, and between two with the same health, the one with the higher level is tougher. Find it with Aggregate without a seed, using that rule, and print it. Then print how many monsters in the crypt have as much health as it has, with Count and a test:

                    ```text
                    Toughest: Barrow king (level 11, 180 health)
                    Monsters with that much health: 2
                    ```
                    """,
                ExpectedOutput = "Toughest: Barrow king (level 11, 180 health)\nMonsters with that much health: 2",
                MustContain = [".Aggregate((", ".Count("],
                MustNotContain = ["Barrow king (", "health: 2", "OrderBy", "MaxBy"],
                Hint = "The lambda gives back m when m.Health > best.Health, or when the healths are equal and m.Level > best.Level; otherwise best. Then crypt.Count(m => m.Health == toughest.Health) counts the tie.",
                Solution = """
                    List<Monster> crypt =
                    [
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45),
                        new Monster("Barrow king", "Undead", 11, 180)
                    ];

                    Monster toughest = crypt.Aggregate((best, m) =>
                        m.Health > best.Health || (m.Health == best.Health && m.Level > best.Level) ? m : best);

                    Console.WriteLine($"Toughest: {toughest.Name} (level {toughest.Level}, {toughest.Health} health)");
                    Console.WriteLine($"Monsters with that much health: {crypt.Count(m => m.Health == toughest.Health)}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.9.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Who finished the ghoul?",
                Prompt = """
                    A ghoul with 75 health is fought by the party, blow by blow. Write a record `Blow(string Attacker, int Damage)` and a method `string Outcome(List<Blow> blows)` that works out how a fight ends with one call to Aggregate:

                    - The seed is `(Health: 75, Finisher: "nobody")`.
                    - Each blow takes its damage off the health, never going below 0. The blow that brings the health to 0 makes its attacker the finisher. Once the ghoul is down, later blows change nothing.
                    - A third lambda makes the answer: `NAME finished the ghoul.` if the health is 0, or `The ghoul still stands, with N health.` if not.

                    Call it for these two fights:

                    ```
                    List<Blow> first = [new Blow("Ayla", 18), new Blow("Bram", 25), new Blow("Cole", 12), new Blow("Ayla", 30), new Blow("Bram", 22)];
                    List<Blow> second = [new Blow("Cole", 20), new Blow("Bram", 35)];
                    ```

                    It should print:

                    ```text
                    Fight 1: Ayla finished the ghoul.
                    Fight 2: The ghoul still stands, with 20 health.
                    ```
                    """,
                ExpectedOutput = "Fight 1: Ayla finished the ghoul.\nFight 2: The ghoul still stands, with 20 health.",
                MustContain = [".Aggregate(", "Health: 75", "string Outcome(List<Blow> blows)", "record Blow"],
                MustNotContain = ["Ayla finished", "with 20 health", "foreach"],
                Hint = "A statement lambda (lesson 3.6.3) makes the middle step easy to read: if the health is already 0, return the state as it is; otherwise work out the new health with Math.Max(0, ...), and return it with the finisher, which is the attacker only when the new health is 0.",
                Solution = """
                    List<Blow> first = [new Blow("Ayla", 18), new Blow("Bram", 25), new Blow("Cole", 12), new Blow("Ayla", 30), new Blow("Bram", 22)];
                    List<Blow> second = [new Blow("Cole", 20), new Blow("Bram", 35)];

                    Console.WriteLine($"Fight 1: {Outcome(first)}");
                    Console.WriteLine($"Fight 2: {Outcome(second)}");

                    string Outcome(List<Blow> blows) => blows.Aggregate(
                        (Health: 75, Finisher: "nobody"),
                        (state, blow) =>
                        {
                            if (state.Health == 0)
                            {
                                return state;
                            }

                            int health = Math.Max(0, state.Health - blow.Damage);
                            return (health, health == 0 ? blow.Attacker : state.Finisher);
                        },
                        state => state.Health == 0
                            ? $"{state.Finisher} finished the ghoul."
                            : $"The ghoul still stands, with {state.Health} health.");

                    record Blow(string Attacker, int Damage);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.7.d1",
                Prompt = """
                    This program should print `An 80-point blow: 43.2 damage gets through.`, but it doesn't compile: error **CS0266**, Cannot implicitly convert type 'double' to 'int'. The lambda's answer is a double. Fix the seed, so the accumulator is one too.
                    """,
                BrokenCode = """
                    int[] armour = [20, 10, 25];

                    double damage = armour.Aggregate(80, (left, percent) => left * (100 - percent) / 100.0);

                    Console.WriteLine($"An 80-point blow: {damage:F1} damage gets through.");
                    """,
                ExpectedOutput = "An 80-point blow: 43.2 damage gets through.",
                Hint = "The accumulator has the seed's type. 80 is an int; 80.0 is a double.",
                Solution = """
                    int[] armour = [20, 10, 25];

                    double damage = armour.Aggregate(80.0, (left, percent) => left * (100 - percent) / 100.0);

                    Console.WriteLine($"An 80-point blow: {damage:F1} damage gets through.");
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.7.d2",
                Prompt = """
                    This program should print `Arrive with 6 gold.`: 20 gold, less tolls of 3, 5, 2 and 4. It compiles, but it prints `Arrive with 24 gold.` instead. Fix it.
                    """,
                BrokenCode = """
                    int[] tolls = [3, 5, 2, 4];

                    int purse = tolls.Aggregate(20, (toll, gold) => gold - toll);

                    Console.WriteLine($"Arrive with {purse} gold.");
                    """,
                ExpectedOutput = "Arrive with 6 gold.",
                Hint = "The lambda's first parameter is always the accumulator, whatever its name. Here the one called toll is really the gold so far.",
                Solution = """
                    int[] tolls = [3, 5, 2, 4];

                    int purse = tolls.Aggregate(20, (gold, toll) => gold - toll);

                    Console.WriteLine($"Arrive with {purse} gold.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In this call, what is gold each time the lambda runs?",
                "int purse = tolls.Aggregate(20, (gold, toll) => gold - toll);",
                ["The accumulator: 20 the first time, then whatever the call before gave back", "The next toll in the array", "Always 20, the seed", "The total of every toll"],
                0,
                "The lambda's first parameter is the accumulator. It starts as the seed, and each call's answer becomes the next call's accumulator."),
            new QuizQuestion(
                "What does this print?",
                "int[] numbers = [2, 3];\nConsole.WriteLine(numbers.Aggregate(10, (so, n) => so * n));",
                ["60", "15", "6", "16"],
                0,
                "The accumulator starts at 10, becomes 10 × 2, which is 20, and then 20 × 3, which is 60."),
            new QuizQuestion(
                "What does Aggregate without a seed do with an empty sequence?",
                null,
                ["It stops the program with an InvalidOperationException", "It gives back 0", "It gives back null", "It gives back an empty sequence"],
                0,
                "Without a seed, the first item starts the accumulator. An empty sequence has no first item, so there's nothing to start from: Sequence contains no elements."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "double total = rolls.Aggregate(0, (so, roll) => so * 1.5 + roll);",
                ["The seed 0 makes the accumulator an int, but the lambda gives back a double", "Aggregate only works on lists", "The lambda needs three parameters", "The seed must come after the lambda"],
                0,
                "The accumulator has the seed's type. Write the seed as 0.0, and the accumulator is a double, which the lambda's answer fits."),
            new QuizQuestion(
                "When is Aggregate the right choice?",
                null,
                ["When no ready-made method, such as Sum, Max or string.Join, does what your loop does", "Whenever you add numbers up", "Only for joining strings", "Only when the sequence might be empty"],
                0,
                "Ready-made methods say what they do in one word. Aggregate is for the running totals they don't cover, such as armour that each stops a share of what's left."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.7.c1", "What does Aggregate(seed, (acc, item) => ...) do?", "Starts the accumulator at the seed, calls the lambda for each item in order with the accumulator so far and the item, and gives back the last accumulator."),
            new RecapCard("3.9.7.c2", "What is an accumulator?", "The result so far that Aggregate carries from one item to the next, like a running total."),
            new RecapCard("3.9.7.c3", "What does Aggregate do without a seed?", "It starts from the first item and runs the lambda for each later one. On an empty sequence it stops with an InvalidOperationException."),
            new RecapCard("3.9.7.c4", "What decides the type of Aggregate's accumulator?", "The seed: 0 makes it an int, 0.0 a double, and (Count: 0, Total: 0) a tuple."),
        ],
    };

    private static LessonContent ToDictionaryAndToLookup() => new()
    {
        LessonId = "3.9.8",
        Concept = """
            Unit 3.2 filled dictionaries a key at a time, with Add, usually in a loop over a list. Emberfall's master tables need that all the time: every item by its id, every person by theirs. ToDictionary makes the whole dictionary from a sequence in one call. Some keys have many values, though: one person gives several quests, one family has many monsters. For those there's the **lookup**: a collection like a dictionary, except that each key has a group of values. ToLookup makes one.

            **Why you'd want it.** A loot drop names an item by its id, I04, and the screen needs the item's name and price. A quest names its giver by id, and the quest log wants the giver's name. Searching the whole list for each one works, but it searches again every time, while a dictionary goes straight to the entry (lesson 3.2.10). And the hunter's journal asks "which undead?", then "which beasts?", all evening long: a lookup has every family's monsters ready.

            Think of two boards at the inn. The room board has one name for each room: ask for room 3, and you get one guest. The message board has a peg for each name, and each peg holds every letter for that person. Ask for a peg with nothing on it, and you get no letters, not an argument.

            **The smallest program:**

            ```
            List<Item> items =
            [
                new Item("I01", "Wolf pelt", 4),
                new Item("I02", "Healing draught", 8),
                new Item("I03", "Silver ring", 30)
            ];

            Dictionary<string, Item> byId = items.ToDictionary(item => item.Id);

            Console.WriteLine(byId["I02"].Name);
            Console.WriteLine(byId.ContainsKey("I09"));

            record Item(string Id, string Name, int Price);
            ```

            ```text
            Healing draught
            False
            ```

            **Piece by piece:**

            - `items.ToDictionary(item => item.Id)` walks the list straight away, and puts each item in a new Dictionary<string, Item>, under the key the lambda picks.
            - The lambda is a Func<Item, string>: one item in, its key out. The key's type and the item's type give the dictionary its types.
            - What comes back is an ordinary dictionary. `byId["I02"]`, TryGetValue, ContainsKey and Count all work as they did in unit 3.2.
            - Like ToList (lesson 3.8.9), it runs at once and makes a snapshot: an item added to the list later isn't in the dictionary.

            **Choosing the value too.** A second lambda picks what's stored: `items.ToDictionary(item => item.Name, item => item.Price)` makes a Dictionary<string, int>, a price list. A comparer for the keys goes last: with StringComparer.OrdinalIgnoreCase (lesson 3.2.9), `"wolf pelt"` finds Wolf pelt.

            **From pairs.** A sequence of tuples or KeyValuePairs is already keys and values, so ToDictionary needs no lambdas at all: `bestiary.Select(m => (m.Name, m.Health)).ToDictionary()`.

            **One key, one value.** Each key can be there only once. If two items give the same key, ToDictionary stops the program with an ArgumentException: An item with the same key has already been added. Key: Beast.

            **Many values: ToLookup.**

            ```
            List<Monster> bestiary =
            [
                new Monster("Wolf", "Beast", 2, 40),
                new Monster("Ghoul", "Undead", 5, 75),
                new Monster("Rat swarm", "Beast", 1, 25),
                new Monster("Grave knight", "Undead", 9, 180),
                new Monster("Cave bear", "Beast", 6, 110)
            ];

            ILookup<string, Monster> byFamily = bestiary.ToLookup(m => m.Family);

            Console.WriteLine(string.Join(", ", byFamily["Beast"].Select(m => m.Name)));
            Console.WriteLine(byFamily["Dragon"].Count());
            Console.WriteLine(byFamily.Count);

            record Monster(string Name, string Family, int Level, int Health);
            ```

            ```text
            Wolf, Rat swarm, Cave bear
            0
            2
            ```

            - `ILookup<string, Monster>` has string keys, each with a sequence of Monsters.
            - `byFamily["Beast"]` gives the beasts, in the order they were in the bestiary.
            - A key that isn't there gives an empty sequence, not a KeyNotFoundException: there are 0 dragons.
            - `byFamily.Count` is how many keys there are: Beast and Undead. `byFamily.Contains("Undead")` says whether a key is there.
            - A second lambda picks what's kept: `bestiary.ToLookup(m => m.Family, m => m.Name)` keeps just the names.

            **GroupBy or ToLookup?** They make the same groups (lesson 3.9.2), and foreach over a lookup gives IGrouping groups, each with its Key. But GroupBy waits, and groups again each time it's walked. ToLookup groups once, straight away, and then finds a group by its key. Use GroupBy to walk the groups once; make a lookup to ask about keys again and again.

            **The rules:**

            1. `ToDictionary(key)` makes a dictionary of the items by that key; `ToDictionary(key, value)` picks what's stored too.
            2. Every key must be different, or it stops with an ArgumentException.
            3. `ToLookup(key)` makes a lookup: each key with all of its items, in their order. `ToLookup(key, value)` keeps just the values.
            4. A lookup gives an empty sequence for a key it doesn't have.
            5. Both run at once, and both take a comparer for the keys as their last argument.
            6. Never print a dictionary or a lookup in the order foreach gives you. Look keys up in an order you choose, or sort them first.

            **Common mistakes:**

            - ToDictionary on a key that repeats, such as a family: ArgumentException. Use ToLookup, or a key that's different for every item, such as an id.
            - `byId["I09"]` for a key that isn't there: KeyNotFoundException, The given key 'I09' was not present in the dictionary. Use TryGetValue or GetValueOrDefault (lesson 3.2.3).
            - `int undead = byFamily["Undead"].Count;` without brackets: **CS0428**, Cannot convert method group 'Count' to non-delegate type 'int'. A group is a sequence, not a list, so Count is a method: `Count()`.
            - Making a lookup to ask a single question. For one search, Where or FirstOrDefault is enough.
            """,
        UnderTheHood = """
            **ToDictionary is the loop from unit 3.2.** It does what you'd write yourself:

            ```
            Dictionary<string, Item> byId = new();
            foreach (Item item in items)
            {
                byId.Add(item.Id, item);
            }
            ```

            Because it uses Add, a repeated key stops it, just as Add does (lesson 3.2.2).

            **ToLookup is a dictionary of lists, done for you.** It's the shape of lesson 3.2.5's tally, but each key keeps its items instead of a count. One walk of the source fills every key's list, and each list keeps the items in the order they came. A lookup can't be changed once it's made: it has no Add or Remove. To change it, make a new one from the changed source.

            **Once, then quick.** Both walk their source once, the moment they're called. After that, a key is found by its hash code (lesson 3.2.10), not by searching. That's worth it when you'll look up many keys, as a quest log does for every quest's giver. For one question, the walk costs more than it saves. Lesson 3.9.11 counts the work each way.

            **Why a lookup forgives a missing key.** A dictionary's indexer must give back a value, so a missing key has nothing to give, and it stops the program. A lookup's indexer gives back a sequence, and a sequence can be empty. So "no quests from Brother Ash" is an ordinary answer, and `Any()` or `Count()` on it tells you so.
            """,
        Examples =
        [
            new WorkedExample(
                "The item table, by id",
                """
                List<Item> items =
                [
                    new Item("I01", "Wolf pelt", 4),
                    new Item("I02", "Healing draught", 8),
                    new Item("I03", "Iron dagger", 12),
                    new Item("I04", "Silver ring", 30)
                ];

                Dictionary<string, Item> byId = items.ToDictionary(item => item.Id);

                string[] dropped = ["I04", "I01", "I01"];
                foreach (string id in dropped)
                {
                    Item item = byId[id];
                    Console.WriteLine($"{id}: {item.Name} ({item.Price} gold)");
                }

                Console.WriteLine($"Is there an I09? {byId.ContainsKey("I09")}");

                record Item(string Id, string Name, int Price);
                """,
                """
                This prints:

                ```text
                I04: Silver ring (30 gold)
                I01: Wolf pelt (4 gold)
                I01: Wolf pelt (4 gold)
                Is there an I09? False
                ```

                This is the shape of every master table: the item table is made once, and after that each drop's id goes straight to its item. ToDictionary walked the list when it was called, so byId is an ordinary Dictionary<string, Item> from then on.

                The drops are printed in the order of the dropped array, which the program chose, never in the dictionary's own order. The last line asks about an id that isn't in the table, and ContainsKey says so without stopping the program.

                **Try this:** add "I09" to the dropped array and run it. Read the exception, then use TryGetValue to print `I09: unknown item` instead.
                """),
            new WorkedExample(
                "Prices, whatever the capitals",
                """
                List<Ware> shelf = [new Ware("Rope", 2), new Ware("Lantern", 8), new Ware("Torch", 1)];

                Dictionary<string, int> prices = shelf.ToDictionary(ware => ware.Name, ware => ware.Price, StringComparer.OrdinalIgnoreCase);

                Console.WriteLine(prices["LANTERN"]);
                Console.WriteLine(prices.GetValueOrDefault("torch"));
                Console.WriteLine(prices.GetValueOrDefault("dragon egg", -1));
                Console.WriteLine(prices.Count);

                record Ware(string Name, int Price);
                """,
                """
                This prints:

                ```text
                8
                1
                -1
                3
                ```

                Three arguments: the first lambda picks the key, the name; the second picks the value, the price; and the comparer says how keys are matched. So the dictionary is a Dictionary<string, int>, and OrdinalIgnoreCase lets `"LANTERN"` and `"torch"` find Lantern and Torch.

                GetValueOrDefault (lesson 3.2.3) gives the price when the name is there, and the fallback you hand it when it isn't: -1 for the dragon egg, which nobody sells.

                **Try this:** add a second ware called `"ROPE"` to the shelf, and run it. With OrdinalIgnoreCase, Rope and ROPE are the same key, so ToDictionary stops with an ArgumentException.
                """),
            new WorkedExample(
                "Quests by giver",
                """
                List<Person> people =
                [
                    new Person("Z01-N01", "Maren the miller"),
                    new Person("Z01-N02", "Old Tobin"),
                    new Person("Z01-N03", "Sister Hale"),
                    new Person("Z01-N04", "Brother Ash")
                ];

                List<Quest> quests =
                [
                    new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                    new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                    new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                    new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                    new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                ];

                ILookup<string, string> titlesByGiver = quests.ToLookup(q => q.GiverId, q => q.Title);

                foreach (Person person in people)
                {
                    IEnumerable<string> titles = titlesByGiver[person.Id];
                    string offers = titles.Any() ? string.Join(", ", titles) : "nothing today";
                    Console.WriteLine($"{person.Name}: {offers}");
                }

                Console.WriteLine($"Givers with quests: {titlesByGiver.Count}");
                Console.WriteLine($"Any for Z01-N09? {titlesByGiver.Contains("Z01-N09")}");

                record Person(string Id, string Name);
                record Quest(string Id, string Title, string GiverId);
                """,
                """
                This prints:

                ```text
                Maren the miller: Wolves at the mill
                Old Tobin: A cart in the ditch
                Sister Hale: Herbs for the healer, The drowned bell
                Brother Ash: nothing today
                Givers with quests: 4
                Any for Z01-N09? True
                ```

                The lookup is made once, keeping just each quest's title, under its giver's id. Then each person's quests are found by key, in the order of the people list. Sister Hale's two titles keep the order they had in the quest list. Brother Ash gives nothing, so his key gives an empty sequence, and Any() says so.

                The lookup has 4 keys, because the lost ledger's giver, Z01-N09, is a key too, although nobody in the people list has that id. Lesson 3.9.4's GroupJoin gives the same lines in one query; a lookup is the better choice when you'll keep asking it about givers.

                **Try this:** print how many quests Sister Hale gives, with Count() on her titles.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] names = ["Wolf", "Ghoul", "Imp"];
                Dictionary<string, int> lengths = names.ToDictionary(name => name, name => name.Length);
                Console.WriteLine(lengths["Ghoul"]);
                """,
                "What does this print?",
                ["5", "Ghoul", "1", "It doesn't compile"],
                0,
                "The first lambda makes each name its own key, and the second stores its length as the value. The value under Ghoul is 5."),
            new PredictQuestion(
                """
                List<Monster> bestiary = [new Monster("Wolf", "Beast"), new Monster("Ghoul", "Undead"), new Monster("Bear", "Beast")];
                ILookup<string, Monster> byFamily = bestiary.ToLookup(m => m.Family);
                Console.WriteLine($"{byFamily["Beast"].Count()} {byFamily["Dragon"].Count()} {byFamily.Count}");

                record Monster(string Name, string Family);
                """,
                "What does this print?",
                ["2 0 2", "It stops with a KeyNotFoundException", "2 0 3", "1 0 2"],
                0,
                "Two monsters are beasts. A lookup gives an empty sequence for a key it hasn't got, so the dragons count 0. The lookup's own Count is the number of keys: Beast and Undead."),
            new PredictQuestion(
                """
                string[] drops = ["pelt", "fang", "pelt"];
                var counts = drops.ToDictionary(drop => drop, drop => 1);
                Console.WriteLine(counts.Count);
                """,
                "What happens?",
                ["It stops with an ArgumentException, because pelt is a key twice", "It prints 2", "It prints 3", "It prints 1"],
                0,
                "ToDictionary adds each item with its key, and a dictionary can't hold a key twice. To count drops, count them per key instead, as lesson 3.2.5 did."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.8.e1",
                Tier = ExerciseTier.Core,
                Title = "The item table",
                Prompt = """
                    Write a program with this item table:

                    ```
                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", 4),
                        new Item("I02", "Healing draught", 8),
                        new Item("I03", "Iron dagger", 12),
                        new Item("I04", "Silver ring", 30)
                    ];

                    record Item(string Id, string Name, int Price);
                    ```

                    Make a dictionary of the items by their Id with ToDictionary, called `byId`, and use it to print items I03 and I01:

                    ```text
                    I03 is the Iron dagger, worth 12 gold.
                    I01 is the Wolf pelt, worth 4 gold.
                    ```
                    """,
                ExpectedOutput = "I03 is the Iron dagger, worth 12 gold.\nI01 is the Wolf pelt, worth 4 gold.",
                MustContain = [".ToDictionary(", "byId["],
                MustNotContain = ["Iron dagger, worth", "Wolf pelt, worth", "FirstOrDefault", "foreach"],
                Hint = "Dictionary<string, Item> byId = items.ToDictionary(item => item.Id); then byId[\"I03\"] is the Iron dagger, with its Name and Price.",
                Solution = """
                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", 4),
                        new Item("I02", "Healing draught", 8),
                        new Item("I03", "Iron dagger", 12),
                        new Item("I04", "Silver ring", 30)
                    ];

                    Dictionary<string, Item> byId = items.ToDictionary(item => item.Id);

                    Console.WriteLine($"I03 is the {byId["I03"].Name}, worth {byId["I03"].Price} gold.");
                    Console.WriteLine($"I01 is the {byId["I01"].Name}, worth {byId["I01"].Price} gold.");

                    record Item(string Id, string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.9.8.e2",
                Tier = ExerciseTier.Core,
                Title = "From loop to ToDictionary",
                Prompt = """
                    This program fills a dictionary of each monster's health by its name, with a loop and Add. Replace the dictionary's `new()`, the loop and the Add with one call to ToDictionary, with a lambda for the key and one for the value. It should still print:

                    ```text
                    Ghoul: 75 health
                    Cave bear: 110 health
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    Dictionary<string, int> healthByName = new();
                    foreach (Monster m in bestiary)
                    {
                        healthByName.Add(m.Name, m.Health);
                    }

                    Console.WriteLine($"Ghoul: {healthByName["Ghoul"]} health");
                    Console.WriteLine($"Cave bear: {healthByName["Cave bear"]} health");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Ghoul: 75 health\nCave bear: 110 health",
                MustContain = [".ToDictionary("],
                MustNotContain = [".Add(", "foreach"],
                Hint = "The Add's two arguments become the two lambdas: bestiary.ToDictionary(m => m.Name, m => m.Health).",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Cave bear", "Beast", 6, 110),
                        new Monster("Bog wisp", "Spirit", 2, 30)
                    ];

                    Dictionary<string, int> healthByName = bestiary.ToDictionary(m => m.Name, m => m.Health);

                    Console.WriteLine($"Ghoul: {healthByName["Ghoul"]} health");
                    Console.WriteLine($"Cave bear: {healthByName["Cave bear"]} health");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.9.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Any capitals will do",
                Prompt = """
                    Write a program with a record `Ware(string Name, int Price)` and a shelf of three wares: Rope for 2 gold, Lantern for 8 and Torch for 1. Make a `Dictionary<string, int>` of prices by name with ToDictionary, matching names whatever their capitals with StringComparer.OrdinalIgnoreCase. Then, for each name in `string[] asked = ["ROPE", "lantern", "dragon egg"];`, print its price with TryGetValue, or say it's not sold here:

                    ```text
                    ROPE: 2 gold
                    lantern: 8 gold
                    dragon egg: not sold here
                    ```
                    """,
                ExpectedOutput = "ROPE: 2 gold\nlantern: 8 gold\ndragon egg: not sold here",
                MustContain = [".ToDictionary(", "StringComparer.OrdinalIgnoreCase", "TryGetValue("],
                MustNotContain = ["ROPE: 2", "lantern: 8"],
                Hint = "ToDictionary takes the key lambda, the value lambda and then the comparer: shelf.ToDictionary(ware => ware.Name, ware => ware.Price, StringComparer.OrdinalIgnoreCase).",
                Solution = """
                    List<Ware> shelf = [new Ware("Rope", 2), new Ware("Lantern", 8), new Ware("Torch", 1)];
                    Dictionary<string, int> prices = shelf.ToDictionary(ware => ware.Name, ware => ware.Price, StringComparer.OrdinalIgnoreCase);

                    string[] asked = ["ROPE", "lantern", "dragon egg"];
                    foreach (string name in asked)
                    {
                        if (prices.TryGetValue(name, out int price))
                        {
                            Console.WriteLine($"{name}: {price} gold");
                        }
                        else
                        {
                            Console.WriteLine($"{name}: not sold here");
                        }
                    }

                    record Ware(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.9.8.e4",
                Tier = ExerciseTier.Core,
                Title = "The bestiary by family",
                Prompt = """
                    Write a program with the bestiary:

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

                    Make an `ILookup<string, Monster>` of the monsters by Family with ToLookup, called `byFamily`. Use it to print the names of the undead, then how many beasts and how many dragons there are:

                    ```text
                    Undead: Ghoul, Grave knight, Bone archer
                    Beasts: 3
                    Dragons: 0
                    ```
                    """,
                ExpectedOutput = "Undead: Ghoul, Grave knight, Bone archer\nBeasts: 3\nDragons: 0",
                MustContain = [".ToLookup(", "byFamily[\"Undead\"]", "byFamily[\"Dragon\"]"],
                MustNotContain = ["Ghoul, Grave knight", ".Where(", ".GroupBy("],
                Hint = "ILookup<string, Monster> byFamily = bestiary.ToLookup(m => m.Family);. byFamily[\"Undead\"] is a sequence of monsters: Select their names for string.Join, and Count() it for the numbers.",
                Solution = """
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

                    ILookup<string, Monster> byFamily = bestiary.ToLookup(m => m.Family);

                    Console.WriteLine($"Undead: {string.Join(", ", byFamily["Undead"].Select(m => m.Name))}");
                    Console.WriteLine($"Beasts: {byFamily["Beast"].Count()}");
                    Console.WriteLine($"Dragons: {byFamily["Dragon"].Count()}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.9.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: titles by giver",
                Prompt = """
                    Without looking back, write a program with these quests:

                    ```
                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    record Quest(string Id, string Title, string GiverId);
                    ```

                    Make an `ILookup<string, string>` of quest titles by giver id with ToLookup, keeping just the titles. Then, for the givers Z01-N03, Z01-N02 and Z01-N04, in that order, print their titles, or `none` when the lookup has no key for them, which its Contains method tells you:

                    ```text
                    Z01-N03: Herbs for the healer, The drowned bell
                    Z01-N02: A cart in the ditch
                    Z01-N04: none
                    ```
                    """,
                ExpectedOutput = "Z01-N03: Herbs for the healer, The drowned bell\nZ01-N02: A cart in the ditch\nZ01-N04: none",
                MustContain = [".ToLookup(", "ILookup<string, string>", ".Contains("],
                MustNotContain = ["Herbs for the healer, The", ".Where(", ".GroupBy("],
                Hint = "ToLookup's second lambda picks what's kept: quests.ToLookup(q => q.GiverId, q => q.Title). Contains(id) says whether a giver has a key; string.Join puts the titles together.",
                Solution = """
                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    ILookup<string, string> titles = quests.ToLookup(q => q.GiverId, q => q.Title);

                    string[] givers = ["Z01-N03", "Z01-N02", "Z01-N04"];
                    foreach (string giver in givers)
                    {
                        string offers = titles.Contains(giver) ? string.Join(", ", titles[giver]) : "none";
                        Console.WriteLine($"{giver}: {offers}");
                    }

                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new Exercise
            {
                Id = "3.9.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Find the group by its key",
                Prompt = """
                    This program counts the loot of each rarity, and adds up what it's worth. It groups the loot with GroupBy, and then searches the groups for each rarity it wants. Replace the GroupBy and the search with a lookup made by ToLookup, called `byRarity`, and find each rarity's items with `byRarity[rarity]`. It should still print:

                    ```text
                    Rare: 1 (30 gold)
                    Common: 3 (24 gold)
                    Epic: 0 (0 gold)
                    ```
                    """,
                StarterCode = """
                    List<Item> loot =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Healing draught", "Common", 8),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Iron dagger", "Common", 12),
                        new Item("Silver ring", "Rare", 30)
                    ];

                    var byRarity = loot.GroupBy(item => item.Rarity);

                    string[] asked = ["Rare", "Common", "Epic"];
                    foreach (string rarity in asked)
                    {
                        var found = byRarity.FirstOrDefault(g => g.Key == rarity);
                        int count = found is null ? 0 : found.Count();
                        int gold = found is null ? 0 : found.Sum(item => item.Price);
                        Console.WriteLine($"{rarity}: {count} ({gold} gold)");
                    }

                    record Item(string Name, string Rarity, int Price);
                    """,
                ExpectedOutput = "Rare: 1 (30 gold)\nCommon: 3 (24 gold)\nEpic: 0 (0 gold)",
                MustContain = [".ToLookup(", "byRarity[rarity]"],
                MustNotContain = ["GroupBy", "FirstOrDefault", "is null"],
                Hint = "ILookup<string, Item> byRarity = loot.ToLookup(item => item.Rarity);. A missing rarity gives an empty sequence, and Count() and Sum of an empty sequence are both 0, so the null checks can go.",
                Solution = """
                    List<Item> loot =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Healing draught", "Common", 8),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Iron dagger", "Common", 12),
                        new Item("Silver ring", "Rare", 30)
                    ];

                    ILookup<string, Item> byRarity = loot.ToLookup(item => item.Rarity);

                    string[] asked = ["Rare", "Common", "Epic"];
                    foreach (string rarity in asked)
                    {
                        IEnumerable<Item> items = byRarity[rarity];
                        Console.WriteLine($"{rarity}: {items.Count()} ({items.Sum(item => item.Price)} gold)");
                    }

                    record Item(string Name, string Rarity, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.9.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The quest log, with names",
                Prompt = """
                    Write a program with the people and quests of Ashford:

                    ```
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    ```

                    Make a `Dictionary<string, string>` of each person's name by their id with ToDictionary. Then print every quest with its giver's name, using GetValueOrDefault with the fallback `someone not yet in the book` for a giver the dictionary hasn't got:

                    ```text
                    Z01-Q001 A cart in the ditch, from Old Tobin
                    Z01-Q002 Herbs for the healer, from Sister Hale
                    Z01-Q004 Wolves at the mill, from Maren the miller
                    Z01-Q007 The drowned bell, from Sister Hale
                    Z01-Q009 The lost ledger, from someone not yet in the book
                    ```
                    """,
                ExpectedOutput = "Z01-Q001 A cart in the ditch, from Old Tobin\nZ01-Q002 Herbs for the healer, from Sister Hale\nZ01-Q004 Wolves at the mill, from Maren the miller\nZ01-Q007 The drowned bell, from Sister Hale\nZ01-Q009 The lost ledger, from someone not yet in the book",
                MustContain = [".ToDictionary(", "GetValueOrDefault("],
                MustNotContain = [", from Old Tobin", ".First", ".Join("],
                Hint = "people.ToDictionary(person => person.Id, person => person.Name) gives a name for each id. Then a foreach over the quests asks it for quest.GiverId, with the fallback as GetValueOrDefault's second argument.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03"),
                        new Quest("Z01-Q009", "The lost ledger", "Z01-N09")
                    ];

                    Dictionary<string, string> names = people.ToDictionary(person => person.Id, person => person.Name);

                    foreach (Quest quest in quests)
                    {
                        string giver = names.GetValueOrDefault(quest.GiverId, "someone not yet in the book");
                        Console.WriteLine($"{quest.Id} {quest.Title}, from {giver}");
                    }

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new Exercise
            {
                Id = "3.9.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quartermaster's tally",
                Prompt = """
                    After a fight, the quartermaster sorts the loot by rarity. Write a program with this item table and the ids of the items that dropped:

                    ```
                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Silver ring", "Rare", 30),
                        new Item("I06", "Ember amulet", "Epic", 120)
                    ];

                    string[] drops = ["I01", "I04", "I01", "I02", "I05", "I01"];

                    record Item(string Id, string Name, string Rarity, int Price);
                    ```

                    1. Make a dictionary of the items by id with ToDictionary.
                    2. Turn the drops into a `List<Item>` called `haul`, by looking each id up.
                    3. Make a lookup of the haul by rarity with ToLookup.
                    4. Going through the rarities in the order Epic, Rare, Uncommon, Common, print each rarity the haul has, with its items' names in the order they dropped. Skip a rarity the haul hasn't got.
                    5. Print how many items there are and what they're worth.

                    ```text
                    Rare: Silver ring
                    Uncommon: Oak shield
                    Common: Wolf pelt, Wolf pelt, Healing draught, Wolf pelt
                    Haul: 6 items worth 68 gold.
                    ```
                    """,
                ExpectedOutput = "Rare: Silver ring\nUncommon: Oak shield\nCommon: Wolf pelt, Wolf pelt, Healing draught, Wolf pelt\nHaul: 6 items worth 68 gold.",
                MustContain = [".ToDictionary(", ".ToLookup(", ".Contains("],
                MustNotContain = ["68", "Wolf pelt, Wolf pelt", "Rare: Silver"],
                Hint = "drops.Select(id => byId[id]).ToList() turns the ids into items. Keep the rarities in an array in the order you want, and ask the lookup whether it Contains each one before printing it.",
                Solution = """
                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Silver ring", "Rare", 30),
                        new Item("I06", "Ember amulet", "Epic", 120)
                    ];

                    string[] drops = ["I01", "I04", "I01", "I02", "I05", "I01"];
                    string[] rarities = ["Epic", "Rare", "Uncommon", "Common"];

                    Dictionary<string, Item> byId = items.ToDictionary(item => item.Id);
                    List<Item> haul = drops.Select(id => byId[id]).ToList();
                    ILookup<string, Item> byRarity = haul.ToLookup(item => item.Rarity);

                    foreach (string rarity in rarities)
                    {
                        if (byRarity.Contains(rarity))
                        {
                            Console.WriteLine($"{rarity}: {string.Join(", ", byRarity[rarity].Select(item => item.Name))}");
                        }
                    }

                    Console.WriteLine($"Haul: {haul.Count} items worth {haul.Sum(item => item.Price)} gold.");

                    record Item(string Id, string Name, string Rarity, int Price);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.8.d1",
                Prompt = """
                    This program should print `Beasts: Wolf, Rat swarm, Cave bear`, but it stops with an ArgumentException: An item with the same key has already been added. Key: Beast. A family has many monsters, so a dictionary of one monster per family can't hold them. Fix it, so each family keeps all of its monsters.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Cave bear", "Beast", 6, 110)
                    ];

                    Dictionary<string, Monster> byFamily = bestiary.ToDictionary(m => m.Family);
                    Console.WriteLine($"Beasts: {byFamily["Beast"].Name}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "Beasts: Wolf, Rat swarm, Cave bear",
                Hint = "Many values for one key is what a lookup is for. byFamily[\"Beast\"] then gives a sequence of monsters: Select their names and join them.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Cave bear", "Beast", 6, 110)
                    ];

                    ILookup<string, Monster> byFamily = bestiary.ToLookup(m => m.Family);
                    Console.WriteLine($"Beasts: {string.Join(", ", byFamily["Beast"].Select(m => m.Name))}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.8.d2",
                Prompt = """
                    This program should print `Sister Hale gives 2 quests.`, but it doesn't compile: error **CS0428**, Cannot convert method group 'Count' to non-delegate type 'int'. Fix it.
                    """,
                BrokenCode = """
                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    ILookup<string, string> titles = quests.ToLookup(q => q.GiverId, q => q.Title);
                    int count = titles["Z01-N03"].Count;
                    Console.WriteLine($"Sister Hale gives {count} quests.");

                    record Quest(string Id, string Title, string GiverId);
                    """,
                ExpectedOutput = "Sister Hale gives 2 quests.",
                Hint = "A lookup's group is a sequence, not a list, so it has no Count property. Count is a LINQ method, and a method needs brackets.",
                Solution = """
                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    ILookup<string, string> titles = quests.ToLookup(q => q.GiverId, q => q.Title);
                    int count = titles["Z01-N03"].Count();
                    Console.WriteLine($"Sister Hale gives {count} quests.");

                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `items.ToDictionary(item => item.Id)` give back?",
                null,
                ["A dictionary holding each item under its Id, made straight away", "A lazy query of the ids", "A list of the ids", "A lookup with every item under each id"],
                0,
                "ToDictionary walks the items at once and adds each to a new dictionary, under the key its lambda picks. The values are the items themselves."),
            new QuizQuestion(
                "What happens when two items give ToDictionary the same key?",
                null,
                ["It stops with an ArgumentException: An item with the same key has already been added", "The second item replaces the first", "The second item is skipped", "Both are kept, in a list"],
                0,
                "ToDictionary adds each item with Add, and a dictionary can hold each key only once. For many items per key, make a lookup with ToLookup."),
            new QuizQuestion(
                "There are no dragons in the bestiary. What does `byFamily[\"Dragon\"]` give, when byFamily was made by ToLookup?",
                null,
                ["An empty sequence", "null", "It stops with a KeyNotFoundException", "It doesn't compile"],
                0,
                "A lookup's indexer gives a sequence, and for a key it hasn't got that sequence is empty. A dictionary's indexer would stop the program instead."),
            new QuizQuestion(
                "How is ToLookup different from GroupBy?",
                null,
                ["ToLookup groups at once and can find a group by its key; GroupBy waits, and has to be walked", "GroupBy sorts its keys and ToLookup doesn't", "ToLookup keeps only one item per key", "There is no difference"],
                0,
                "Both make the same groups. GroupBy is deferred and groups again each time it's walked; ToLookup does the work once and then answers key after key."),
            new QuizQuestion(
                "How should a program print every family in a lookup, the same way on every run?",
                null,
                ["Sort the keys, such as with Order(StringComparer.Ordinal), and look each one up", "foreach over the lookup, printing each group as it comes", "Turn it into a dictionary first, and foreach over that", "Print the lookup with Console.WriteLine"],
                0,
                "A lookup, like a dictionary, promises no order for foreach. Choose the order yourself: sort the keys, or keep them in an array in the order you want."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.8.c1", "What does ToDictionary do?", "It walks a sequence at once and puts each item in a new dictionary, under the key a lambda picks. A second lambda can pick the value."),
            new RecapCard("3.9.8.c2", "What is a lookup?", "A collection like a dictionary, except that each key has a group of values. ToLookup makes one, at once."),
            new RecapCard("3.9.8.c3", "What does a lookup give for a key it doesn't have?", "An empty sequence. There's no exception, unlike a dictionary's KeyNotFoundException."),
            new RecapCard("3.9.8.c4", "When do you use ToDictionary, and when ToLookup?", "ToDictionary when each key has one value, such as an item by its id; ToLookup when a key can have many, such as monsters by family."),
        ],
    };

    private static LessonContent IndexCountByAndAggregateBy() => new()
    {
        LessonId = "3.9.9",
        Concept = """
            .NET 9 added three small LINQ methods for jobs you've been doing the long way. `Index()` hands you each item together with its position. `CountBy` counts how many items share each key. `AggregateBy` works out one total for each key. None of them does anything you couldn't do before, but each does it in one call that says what it means.

            **Why you'd want it.** A game numbers things all the time: the party's marching order, the rewards to pick from, the lines of the hunting log. It also counts and totals things by kind: the kills of each foe, the drops of each item, the gold earned in each zone, your standing with each faction. Until now, numbering took Select with an index (lesson 3.8.3) or a for loop; counting took the dictionary **tally** of lesson 3.2.5; and a total for each key took GroupBy (lesson 3.9.2) with a Sum for each group.

            Think of the innkeeper's slate. She doesn't keep every mug each guest drank from, to count them at closing time. She makes a mark beside a guest's name each time they order. And for the bill, she keeps one running sum beside each name, and adds to it as she goes.

            **The smallest program:**

            ```
            List<Kill> log =
            [
                new Kill("Wolf", 12),
                new Kill("Bandit", 30),
                new Kill("Wolf", 14),
                new Kill("Ghoul", 40)
            ];

            foreach (var (index, kill) in log.Index())
            {
                Console.WriteLine($"{index + 1}. {kill.Foe} ({kill.Xp} XP)");
            }

            var counts = log
                .CountBy(kill => kill.Foe)
                .OrderBy(pair => pair.Key, StringComparer.Ordinal);
            foreach (var (foe, count) in counts)
            {
                Console.WriteLine($"{foe}: {count} killed");
            }

            var xpByFoe = log
                .AggregateBy(kill => kill.Foe, 0, (total, kill) => total + kill.Xp)
                .OrderBy(pair => pair.Key, StringComparer.Ordinal);
            foreach (var (foe, xp) in xpByFoe)
            {
                Console.WriteLine($"{foe}: {xp} XP");
            }

            record Kill(string Foe, int Xp);
            ```

            ```text
            1. Wolf (12 XP)
            2. Bandit (30 XP)
            3. Wolf (14 XP)
            4. Ghoul (40 XP)
            Bandit: 1 killed
            Ghoul: 1 killed
            Wolf: 2 killed
            Bandit: 30 XP
            Ghoul: 40 XP
            Wolf: 26 XP
            ```

            **Piece by piece:**

            - `log.Index()` gives back a sequence of tuples (lesson 1.16.5). Each holds the item's position, counting from 0, and the item itself, and their names are Index and Item. `foreach (var (index, kill) in ...)` unpacks each tuple into two variables (lesson 1.16.6). The `+ 1` turns 0, 1, 2 and 3 into the 1, 2, 3 and 4 a player expects.
            - `log.CountBy(kill => kill.Foe)` takes a key, like GroupBy, and gives back one **KeyValuePair** for each different key: the key, and how many items had it. Wolf turns up twice, so its pair is Wolf and 2.
            - `log.AggregateBy(kill => kill.Foe, 0, (total, kill) => total + kill.Xp)` takes three things: the key; the starting value for each key, here 0; and a lambda that takes the total so far and the next item, and gives back the new total. That total is an **accumulator** (lesson 3.9.7), and AggregateBy keeps one for each key. The wolves' XP is 0 + 12 + 14, which is 26.
            - `foreach (var (foe, count) in counts)` unpacks each KeyValuePair into its key and its value, as with a dictionary (lesson 3.2.4).

            **Sort before you print.** Microsoft's documentation doesn't say what order CountBy's and AggregateBy's pairs come in. So treat them like a dictionary's entries: sort them before you print them, with OrderBy on the Key (and StringComparer.Ordinal for text, lesson 3.8.4), or OrderByDescending on the Value for "most first". Or keep them in a dictionary and look each key up. ToDictionary (lesson 3.9.8), called with nothing in its brackets, turns a sequence of pairs into a Dictionary: `Dictionary<string, int> kills = log.CountBy(kill => kill.Foe).ToDictionary();`.

            **A start that depends on the key.** Instead of one starting value for every key, AggregateBy can take a lambda that makes each key's starting value from the key. `deeds.AggregateBy(deed => deed.Faction, faction => standing[faction], (total, deed) => total + deed.Points)` starts each faction's total from the hero's standing with it, then adds each deed.

            **Comparers.** Both take an equality comparer as their last argument, as GroupBy does: `CountBy(kill => kill.Foe, StringComparer.OrdinalIgnoreCase)` counts "wolf" and "Wolf" as one foe.

            **Which to reach for:**

            - Each item with its number: Index.
            - How many of each: CountBy.
            - A total, or any other single value, for each key: AggregateBy.
            - The items themselves, kept in their groups: GroupBy.

            **The rules:**

            1. `Index()` gives each item with its position, counting from 0, as a tuple named (Index, Item).
            2. `CountBy(key)` gives a KeyValuePair for each different key: the key, and how many items have it.
            3. `AggregateBy(key, start, (total, item) => newTotal)` gives a KeyValuePair for each key: the key, and its total.
            4. AggregateBy's lambda takes the total so far first, then the item.
            5. CountBy's and AggregateBy's pairs come in no promised order: sort them, or look keys up in a dictionary.

            **Common mistakes:**

            - Printing CountBy's or AggregateBy's pairs in the order they come, and trusting it.
            - Numbering from 0 when the player expects 1. `{index}` prints `0. Wolf`: an **off-by-one error** (lesson 1.19.5). Print `{index + 1}`.
            - Reading the count with `pair.Count`: **CS1061**, 'KeyValuePair<string, int>' does not contain a definition for 'Count'. The count is the pair's Value.
            - The total and the item swapped in AggregateBy's lambda: `(kill, total) => total + kill.Xp`. The first parameter is always the total, whatever you call it, so kill is now an int, and the program doesn't compile, because an int has no Xp.
            - `CountBy(...).Count()`, expecting the number of items. It counts the pairs: how many different keys there are.
            """,
        UnderTheHood = """
            **What CountBy saves.** `log.GroupBy(kill => kill.Foe).Select(group => (group.Key, group.Count()))` gives the same counts. But first it makes a group for every foe, holding every one of its kills, only to count them. CountBy keeps just a number for each key. Microsoft describes AggregateBy the same way: like GroupBy, but each group is turned into a single value instead of a collection being kept for it. For a log of thousands of kills, that's thousands of items it never has to keep.

            **You could write them yourself.** CountBy does the job of lesson 3.2.5's tally loop, written once for every sequence: a dictionary from each key to its count, and `counts[key] = counts.GetValueOrDefault(key) + 1` for each item. AggregateBy is the same loop with your lambda where the `+ 1` was. Lesson 3.9.10 shows how to write LINQ methods of your own.

            **Lazy, like GroupBy.** All three give back sequences, so nothing is numbered or counted until something walks the result, and walking it twice does the counting twice (lesson 3.8.9). If you need the counts more than once, keep them: in a list with ToList, or in a dictionary with ToDictionary.

            **New in .NET 9.** Index, CountBy and AggregateBy arrived with .NET 9, in 2024. Code written before then numbers items with `Select((item, index) => ...)` and counts with GroupBy or a dictionary, so you'll meet those ways too. Now you can read both.
            """,
        Examples =
        [
            new WorkedExample(
                "The marching order",
                """
                List<string> party = ["Ayla", "Bram", "Cole"];

                foreach (var (index, name) in party.Index())
                {
                    Console.WriteLine($"{index + 1}. {name}");
                }
                """,
                """
                This prints:

                ```text
                1. Ayla
                2. Bram
                3. Cole
                ```

                Index walks the list and hands out one tuple for each name: (0, Ayla), then (1, Bram), then (2, Cole). The foreach unpacks each tuple into index and name, and the `+ 1` numbers them the way people count.

                Without Index, this was a for loop with `party[i]`, which only works on something with positions, or a Select with two parameters. Index works on any sequence, even a query, and the foreach says exactly what each item is.

                **Try this:** print `Ayla leads.` for the hero at position 0, and `Bram follows.` and `Cole follows.` for the rest, with an if on index.
                """),
            new WorkedExample(
                "How many of each",
                """
                string[] drops = ["Wolf pelt", "Iron dagger", "Wolf pelt", "Healing draught", "Wolf pelt", "Iron dagger"];

                var tally = drops
                    .CountBy(drop => drop)
                    .OrderByDescending(pair => pair.Value)
                    .ThenBy(pair => pair.Key, StringComparer.Ordinal);

                foreach (var (item, count) in tally)
                {
                    Console.WriteLine($"{count} x {item}");
                }
                """,
                """
                This prints:

                ```text
                3 x Wolf pelt
                2 x Iron dagger
                1 x Healing draught
                ```

                The drops are plain strings, so each is its own key: `drop => drop`. CountBy gives back three pairs, one for each different item, holding the item and how many times it dropped.

                The pairs come in no promised order, so the chain sorts them: most first with OrderByDescending on the Value, then by name with ThenBy on the Key, so two items with the same count always come out the same way round.

                Lesson 3.2.5 needed a dictionary, a foreach and a GetValueOrDefault for the same tally, and the dictionary still had to be sorted before printing.

                **Try this:** count the drops by their first letter instead, with `drop => drop[0]`.
                """),
            new WorkedExample(
                "Standing with each faction",
                """
                Dictionary<string, int> standing = new()
                {
                    ["Millers' guild"] = 10,
                    ["Grey watch"] = 0,
                };

                List<Deed> deeds =
                [
                    new Deed("Grey watch", 5),
                    new Deed("Millers' guild", 15),
                    new Deed("Grey watch", -2),
                    new Deed("Grey watch", 5)
                ];

                var reputation = deeds
                    .AggregateBy(deed => deed.Faction, faction => standing[faction], (total, deed) => total + deed.Points)
                    .OrderBy(pair => pair.Key, StringComparer.Ordinal);

                foreach (var (faction, points) in reputation)
                {
                    Console.WriteLine($"{faction}: {points}");
                }

                record Deed(string Faction, int Points);
                """,
                """
                This prints:

                ```text
                Grey watch: 8
                Millers' guild: 25
                ```

                The hero already has some standing with each faction, kept in a dictionary. Each deed adds to it, or takes away.

                The second argument isn't a value this time: it's a lambda, `faction => standing[faction]`. AggregateBy calls it with a key to get that key's starting value, so the Grey watch starts from 0 and the Millers' guild from 10. Then the third lambda adds each deed to its faction's total: 0 + 5 − 2 + 5 is 8 for the watch, and 10 + 15 is 25 for the millers.

                With a plain 0 as the second argument, every faction would start from nothing, and the millers would end on 15.

                **Try this:** add a deed of `new Deed("Millers' guild", -30)` and work out the new line before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] rooms = ["gate", "hall", "crypt"];
                foreach (var (index, room) in rooms.Index())
                {
                    Console.Write($"{index}:{room} ");
                }
                """,
                "What does this print?",
                ["0:gate 1:hall 2:crypt", "1:gate 2:hall 3:crypt", "gate:0 hall:1 crypt:2", "It doesn't compile: Index needs a lambda"],
                0,
                "Index counts from 0, like an array's positions, and each tuple holds the position first and the item second. Nothing adds 1 here, so gate is 0."),
            new PredictQuestion(
                """
                int[] rolls = [6, 2, 6, 6, 3];
                Console.WriteLine(rolls.CountBy(roll => roll).Count());
                """,
                "What does this print?",
                ["3", "5", "1", "6"],
                0,
                "CountBy gives one pair for each different roll: 6 (three times), 2 and 3. Count() then counts the pairs, not the rolls, so the answer is 3."),
            new PredictQuestion(
                """
                List<Hit> hits = [new Hit("Ayla", 12), new Hit("Bram", 9), new Hit("Ayla", 15)];
                Dictionary<string, int> damage = hits
                    .AggregateBy(hit => hit.Hero, 0, (total, hit) => total + hit.Damage)
                    .ToDictionary();
                Console.WriteLine($"{damage["Ayla"]} {damage["Bram"]}");

                record Hit(string Hero, int Damage);
                """,
                "What does this print?",
                ["27 9", "15 9", "12 9", "2 1"],
                0,
                "Each hero's total starts at 0, and each of their hits is added to it: Ayla's is 12 + 15, which is 27, and Bram's is 9. ToDictionary turns the pairs into a dictionary, so each total is looked up by name."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.9.e1",
                Tier = ExerciseTier.Core,
                Title = "The marching order",
                Prompt = """
                    Write a program with the list `List<string> party = ["Ayla", "Bram", "Cole", "Dain"];` that prints the party's marching order, numbered from 1. Use Index, and a foreach that unpacks each pair into two variables:

                    ```text
                    1. Ayla
                    2. Bram
                    3. Cole
                    4. Dain
                    ```
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Cole\n4. Dain",
                MustContain = [".Index()", "foreach (var ("],
                MustNotContain = ["1. Ayla", "for (int", ".Select("],
                Hint = "Copy the shape of the first example: foreach (var (index, name) in party.Index()). Index counts from 0, so print index + 1.",
                Solution = """
                    List<string> party = ["Ayla", "Bram", "Cole", "Dain"];

                    foreach (var (index, name) in party.Index())
                    {
                        Console.WriteLine($"{index + 1}. {name}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.9.e2",
                Tier = ExerciseTier.Core,
                Title = "From Select to Index",
                Prompt = """
                    This program numbers the quests with the form of Select that hands over each item's position. Rewrite it with Index, and a foreach that unpacks each pair, so it prints the same lines without Select:

                    ```text
                    Quest 1: A cart in the ditch
                    Quest 2: Herbs for the healer
                    Quest 3: Wolves at the mill
                    ```
                    """,
                StarterCode = """
                    string[] quests = ["A cart in the ditch", "Herbs for the healer", "Wolves at the mill"];

                    IEnumerable<string> lines = quests.Select((quest, index) => $"Quest {index + 1}: {quest}");
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }
                    """,
                ExpectedOutput = "Quest 1: A cart in the ditch\nQuest 2: Herbs for the healer\nQuest 3: Wolves at the mill",
                MustContain = [".Index()"],
                MustNotContain = [".Select("],
                Hint = "foreach (var (index, quest) in quests.Index()) gives you both at once, so the line can be printed straight from the loop.",
                Solution = """
                    string[] quests = ["A cart in the ditch", "Herbs for the healer", "Wolves at the mill"];

                    foreach (var (index, quest) in quests.Index())
                    {
                        Console.WriteLine($"Quest {index + 1}: {quest}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Counting the faces",
                Prompt = """
                    Write a program with the array `int[] rolls = [4, 6, 2, 6, 4, 6, 1];`. Count how often each face came up with CountBy, sort the pairs by their Key, smallest face first, and print each one:

                    ```text
                    Face 1: 1
                    Face 2: 1
                    Face 4: 2
                    Face 6: 3
                    ```
                    """,
                ExpectedOutput = "Face 1: 1\nFace 2: 1\nFace 4: 2\nFace 6: 3",
                MustContain = [".CountBy(", ".OrderBy("],
                MustNotContain = ["Face 6: 3", "Dictionary<"],
                Hint = "Each roll is its own key: rolls.CountBy(roll => roll). Then .OrderBy(pair => pair.Key), and foreach (var (face, count) in ...).",
                Solution = """
                    int[] rolls = [4, 6, 2, 6, 4, 6, 1];

                    var counts = rolls
                        .CountBy(roll => roll)
                        .OrderBy(pair => pair.Key);

                    foreach (var (face, count) in counts)
                    {
                        Console.WriteLine($"Face {face}: {count}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Gold by zone",
                Prompt = """
                    The gold ledger records the gold each quest paid, and the zone it was in. Write a program with these rewards:

                    ```
                    List<Reward> rewards =
                    [
                        new Reward("Ashford", 12),
                        new Reward("Greywatch", 30),
                        new Reward("Ashford", 8),
                        new Reward("Saltmere", 15),
                        new Reward("Greywatch", 10)
                    ];

                    record Reward(string Zone, int Gold);
                    ```

                    Use AggregateBy to add up the gold for each zone, starting from 0, then sort by zone with StringComparer.Ordinal and print each total:

                    ```text
                    Ashford: 20 gold
                    Greywatch: 40 gold
                    Saltmere: 15 gold
                    ```
                    """,
                ExpectedOutput = "Ashford: 20 gold\nGreywatch: 40 gold\nSaltmere: 15 gold",
                MustContain = [".AggregateBy(", "StringComparer.Ordinal"],
                MustNotContain = ["40 gold", ".GroupBy("],
                Hint = "rewards.AggregateBy(reward => reward.Zone, 0, (total, reward) => total + reward.Gold) gives a pair for each zone. Sort it with .OrderBy(pair => pair.Key, StringComparer.Ordinal).",
                Solution = """
                    List<Reward> rewards =
                    [
                        new Reward("Ashford", 12),
                        new Reward("Greywatch", 30),
                        new Reward("Ashford", 8),
                        new Reward("Saltmere", 15),
                        new Reward("Greywatch", 10)
                    ];

                    var goldByZone = rewards
                        .AggregateBy(reward => reward.Zone, 0, (total, reward) => total + reward.Gold)
                        .OrderBy(pair => pair.Key, StringComparer.Ordinal);

                    foreach (var (zone, gold) in goldByZone)
                    {
                        Console.WriteLine($"{zone}: {gold} gold");
                    }

                    record Reward(string Zone, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "3.9.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the families",
                Prompt = """
                    Without looking back, write a program with this bestiary:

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

                    Count the monsters in each family with CountBy. Print the families with the most monsters first, and families with the same count by name, with StringComparer.Ordinal:

                    ```text
                    Beast: 3
                    Undead: 3
                    Humanoid: 2
                    Spirit: 2
                    ```
                    """,
                ExpectedOutput = "Beast: 3\nUndead: 3\nHumanoid: 2\nSpirit: 2",
                MustContain = [".CountBy(", ".OrderByDescending(", ".ThenBy("],
                MustNotContain = ["Beast: 3", ".GroupBy("],
                Hint = "The key is m => m.Family. Sort by the count with OrderByDescending(pair => pair.Value), then break ties with ThenBy(pair => pair.Key, StringComparer.Ordinal).",
                Solution = """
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

                    var families = bestiary
                        .CountBy(m => m.Family)
                        .OrderByDescending(pair => pair.Value)
                        .ThenBy(pair => pair.Key, StringComparer.Ordinal);

                    foreach (var (family, count) in families)
                    {
                        Console.WriteLine($"{family}: {count}");
                    }

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.9.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A tally in one line",
                Prompt = """
                    This program counts kills with a dictionary and a loop, as in lesson 3.2.5, then looks three foes up. Replace the loop: fill tally in one line, with CountBy and then ToDictionary() with nothing in its brackets. The lookups stay as they are, and it should still print:

                    ```text
                    Wolves: 3
                    Ghouls: 1
                    Dragons: 0
                    ```
                    """,
                StarterCode = """
                    string[] kills = ["Wolf", "Ghoul", "Wolf", "Bandit", "Wolf"];

                    Dictionary<string, int> tally = new();
                    foreach (string kill in kills)
                    {
                        tally[kill] = tally.GetValueOrDefault(kill) + 1;
                    }

                    Console.WriteLine($"Wolves: {tally.GetValueOrDefault("Wolf")}");
                    Console.WriteLine($"Ghouls: {tally.GetValueOrDefault("Ghoul")}");
                    Console.WriteLine($"Dragons: {tally.GetValueOrDefault("Dragon")}");
                    """,
                ExpectedOutput = "Wolves: 3\nGhouls: 1\nDragons: 0",
                MustContain = [".CountBy(", ".ToDictionary()"],
                MustNotContain = ["foreach (", "+ 1"],
                Hint = "kills.CountBy(kill => kill) gives a pair for each foe, and ToDictionary() turns those pairs into a Dictionary<string, int>. GetValueOrDefault still gives 0 for a foe that was never killed.",
                Solution = """
                    string[] kills = ["Wolf", "Ghoul", "Wolf", "Bandit", "Wolf"];

                    Dictionary<string, int> tally = kills.CountBy(kill => kill).ToDictionary();

                    Console.WriteLine($"Wolves: {tally.GetValueOrDefault("Wolf")}");
                    Console.WriteLine($"Ghouls: {tally.GetValueOrDefault("Ghoul")}");
                    Console.WriteLine($"Dragons: {tally.GetValueOrDefault("Dragon")}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Average damage by hero",
                Prompt = """
                    Write a program with these hits:

                    ```
                    List<Hit> hits =
                    [
                        new Hit("Ayla", 12),
                        new Hit("Bram", 9),
                        new Hit("Ayla", 15),
                        new Hit("Cole", 20),
                        new Hit("Bram", 12),
                        new Hit("Ayla", 9),
                        new Hit("Cole", 14)
                    ];

                    record Hit(string Hero, int Damage);
                    ```

                    An average needs two numbers, so the accumulator can be a tuple. Use AggregateBy with the starting value `(Hits: 0, Total: 0)`, and a lambda that adds 1 to Hits and the hit's damage to Total. Sort the heroes by name with StringComparer.Ordinal, and print each one's hits and average damage with one decimal place:

                    ```text
                    Ayla: 3 hits, 12.0 average
                    Bram: 2 hits, 10.5 average
                    Cole: 2 hits, 17.0 average
                    ```
                    """,
                ExpectedOutput = "Ayla: 3 hits, 12.0 average\nBram: 2 hits, 10.5 average\nCole: 2 hits, 17.0 average",
                MustContain = [".AggregateBy(", ":F1}"],
                MustNotContain = ["10.5", "12.0", ".GroupBy("],
                Hint = "The lambda is (stats, hit) => (Hits: stats.Hits + 1, Total: stats.Total + hit.Damage). For the average, turn the total into a double first, as in (double)stats.Total / stats.Hits, so the division keeps its fraction.",
                Solution = """
                    List<Hit> hits =
                    [
                        new Hit("Ayla", 12),
                        new Hit("Bram", 9),
                        new Hit("Ayla", 15),
                        new Hit("Cole", 20),
                        new Hit("Bram", 12),
                        new Hit("Ayla", 9),
                        new Hit("Cole", 14)
                    ];

                    var statsByHero = hits
                        .AggregateBy(
                            hit => hit.Hero,
                            (Hits: 0, Total: 0),
                            (stats, hit) => (Hits: stats.Hits + 1, Total: stats.Total + hit.Damage))
                        .OrderBy(pair => pair.Key, StringComparer.Ordinal);

                    foreach (var (hero, stats) in statsByHero)
                    {
                        double average = (double)stats.Total / stats.Hits;
                        Console.WriteLine($"{hero}: {stats.Hits} hits, {average:F1} average");
                    }

                    record Hit(string Hero, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "3.9.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The hunting report",
                Prompt = """
                    A hunter's report has three parts. Write a program with this log:

                    ```
                    List<Kill> log =
                    [
                        new Kill("Wolf", "Ashford", 12),
                        new Kill("Bandit", "Greywatch", 30),
                        new Kill("Wolf", "Ashford", 14),
                        new Kill("Ghoul", "Greywatch", 40),
                        new Kill("Wolf", "Greywatch", 12),
                        new Kill("Bandit", "Ashford", 28)
                    ];

                    record Kill(string Foe, string Zone, int Xp);
                    ```

                    1. The log, numbered from 1, with Index.
                    2. The kills of each foe, with CountBy: most first, and foes with the same count by name.
                    3. The XP earned in each zone, with AggregateBy, sorted by zone.

                    Use StringComparer.Ordinal wherever you sort by a name. It should print:

                    ```text
                    Hunting log:
                    1. Wolf in Ashford (12 XP)
                    2. Bandit in Greywatch (30 XP)
                    3. Wolf in Ashford (14 XP)
                    4. Ghoul in Greywatch (40 XP)
                    5. Wolf in Greywatch (12 XP)
                    6. Bandit in Ashford (28 XP)
                    Kills:
                    Wolf x3
                    Bandit x2
                    Ghoul x1
                    XP by zone:
                    Ashford: 54
                    Greywatch: 82
                    ```
                    """,
                ExpectedOutput = "Hunting log:\n1. Wolf in Ashford (12 XP)\n2. Bandit in Greywatch (30 XP)\n3. Wolf in Ashford (14 XP)\n4. Ghoul in Greywatch (40 XP)\n5. Wolf in Greywatch (12 XP)\n6. Bandit in Ashford (28 XP)\nKills:\nWolf x3\nBandit x2\nGhoul x1\nXP by zone:\nAshford: 54\nGreywatch: 82",
                MustContain = [".Index()", ".CountBy(", ".AggregateBy("],
                MustNotContain = ["Wolf x3", "Ashford: 54", "82"],
                Hint = "Three loops, one for each part. The kills are log.CountBy(kill => kill.Foe), sorted with OrderByDescending on the Value and ThenBy on the Key. The XP is log.AggregateBy(kill => kill.Zone, 0, (total, kill) => total + kill.Xp), sorted by Key.",
                Solution = """
                    List<Kill> log =
                    [
                        new Kill("Wolf", "Ashford", 12),
                        new Kill("Bandit", "Greywatch", 30),
                        new Kill("Wolf", "Ashford", 14),
                        new Kill("Ghoul", "Greywatch", 40),
                        new Kill("Wolf", "Greywatch", 12),
                        new Kill("Bandit", "Ashford", 28)
                    ];

                    Console.WriteLine("Hunting log:");
                    foreach (var (index, kill) in log.Index())
                    {
                        Console.WriteLine($"{index + 1}. {kill.Foe} in {kill.Zone} ({kill.Xp} XP)");
                    }

                    Console.WriteLine("Kills:");
                    var killsByFoe = log
                        .CountBy(kill => kill.Foe)
                        .OrderByDescending(pair => pair.Value)
                        .ThenBy(pair => pair.Key, StringComparer.Ordinal);
                    foreach (var (foe, count) in killsByFoe)
                    {
                        Console.WriteLine($"{foe} x{count}");
                    }

                    Console.WriteLine("XP by zone:");
                    var xpByZone = log
                        .AggregateBy(kill => kill.Zone, 0, (total, kill) => total + kill.Xp)
                        .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                    foreach (var (zone, xp) in xpByZone)
                    {
                        Console.WriteLine($"{zone}: {xp}");
                    }

                    record Kill(string Foe, string Zone, int Xp);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.9.d1",
                Prompt = """
                    This program should print how many of each item dropped, but it doesn't compile: error **CS1061**, 'KeyValuePair<string, int>' does not contain a definition for 'Count'. Fix it so it prints:

                    ```text
                    Healing draught: 1
                    Iron dagger: 1
                    Wolf pelt: 3
                    ```
                    """,
                BrokenCode = """
                    string[] drops = ["Wolf pelt", "Iron dagger", "Wolf pelt", "Healing draught", "Wolf pelt"];
                    var counts = drops.CountBy(drop => drop).OrderBy(entry => entry.Key, StringComparer.Ordinal);

                    foreach (KeyValuePair<string, int> pair in counts)
                    {
                        Console.WriteLine($"{pair.Key}: {pair.Count}");
                    }
                    """,
                ExpectedOutput = "Healing draught: 1\nIron dagger: 1\nWolf pelt: 3",
                Hint = "Each of CountBy's results is a KeyValuePair: the item is its Key, and the count is its Value.",
                Solution = """
                    string[] drops = ["Wolf pelt", "Iron dagger", "Wolf pelt", "Healing draught", "Wolf pelt"];
                    var counts = drops.CountBy(drop => drop).OrderBy(entry => entry.Key, StringComparer.Ordinal);

                    foreach (KeyValuePair<string, int> pair in counts)
                    {
                        Console.WriteLine($"{pair.Key}: {pair.Value}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.9.d2",
                Prompt = """
                    This program should offer the player three rewards, numbered from 1:

                    ```text
                    Pick a reward:
                    1. Silver ring
                    2. Oak shield
                    3. Healing draught
                    ```

                    It runs, but the numbers start at 0. Fix it.
                    """,
                BrokenCode = """
                    List<string> rewards = ["Silver ring", "Oak shield", "Healing draught"];

                    Console.WriteLine("Pick a reward:");
                    foreach (var (index, reward) in rewards.Index())
                    {
                        Console.WriteLine($"{index}. {reward}");
                    }
                    """,
                ExpectedOutput = "Pick a reward:\n1. Silver ring\n2. Oak shield\n3. Healing draught",
                Hint = "Index counts positions from 0, as an array does. Players count from 1.",
                Solution = """
                    List<string> rewards = ["Silver ring", "Oak shield", "Healing draught"];

                    Console.WriteLine("Pick a reward:");
                    foreach (var (index, reward) in rewards.Index())
                    {
                        Console.WriteLine($"{index + 1}. {reward}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does each item of list.Index() hold?",
                null,
                ["Its position, counting from 0, and the item itself", "The item, and how many times it appears", "Its position, counting from 1, and the item", "Only the position"],
                0,
                "Index gives a tuple named (Index, Item) for each item, with the position first, counted from 0 as an array's are."),
            new QuizQuestion(
                "What does this give back?",
                "kills.CountBy(kill => kill.Foe)",
                ["One KeyValuePair for each foe: the foe, and how many kills it has", "Every kill, numbered from 0", "The number of kills, as an int", "A dictionary sorted by foe"],
                0,
                "CountBy groups by the key without keeping the groups: for each different foe, you get a pair of the foe and its count."),
            new QuizQuestion(
                "Why sort CountBy's pairs before you print them?",
                null,
                ["Microsoft's documentation doesn't promise any order for them", "They always come out backwards", "Pairs can't be walked with foreach until they're sorted", "Sorting makes the counting faster"],
                0,
                "Like a dictionary's entries, the pairs come in no promised order. Sort them by Key or Value, or put them in a dictionary and look keys up."),
            new QuizQuestion(
                "In this call, what is the 0?",
                "hits.AggregateBy(hit => hit.Hero, 0, (total, hit) => total + hit.Damage)",
                ["The starting total for each hero", "The position of the first hit", "The smallest damage that counts", "How many heroes there are"],
                0,
                "Each key's accumulator starts at the second argument, and the lambda adds each of its items to it."),
            new QuizQuestion(
                "When would you hand AggregateBy a lambda instead of a starting value?",
                null,
                ["When each key's starting value depends on the key", "When the keys are strings", "When you want the result sorted", "Never: AggregateBy only takes a value"],
                0,
                "AggregateBy calls that lambda with a key to get its starting value, such as each faction's standing before the new deeds."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.9.c1", "What does list.Index() give back?", "Each item with its position, counting from 0, as a tuple named (Index, Item): ready for foreach (var (index, item) in list.Index())."),
            new RecapCard("3.9.9.c2", "What does CountBy(item => key) give back?", "A KeyValuePair for each different key: the key, and how many items have it."),
            new RecapCard("3.9.9.c3", "What three things does AggregateBy take?", "The key; a starting value, or a lambda that makes one from the key; and a lambda that takes the total so far and the next item, and gives back the new total."),
            new RecapCard("3.9.9.c4", "How do you print CountBy's or AggregateBy's results safely?", "Sort them first, by Key or by Value, or turn them into a dictionary with ToDictionary() and look each key up. Their order isn't promised."),
        ],
    };

    private static LessonContent WritingYourOwnLinqMethods() => new()
    {
        LessonId = "3.9.10",
        Concept = """
            Every LINQ method you've used is an **extension method** (lesson 2.16.1) on IEnumerable<T>, written in C# in a static class called Enumerable. Lesson 3.8.2 even wrote one of its own, Keep, a home-made Where. So when your game keeps asking a question LINQ has no word for, you can add the word yourself: a method that works on any sequence, is called with a dot, and chains with Where and Select as if it had always been there.

            **Why you'd want it.** Emberfall asks some questions over and over: which foes are still standing, which quests are open, the party's names as a sentence for the story text. Written out each time, each is a lambda or a loop, copied wherever it's needed. Written once as a method, it has a name: `foes.Standing()`, `log.Open()`, `names.ToSentence()`. Fix it once, and every use is fixed.

            Think of a smith's workshop. The rack holds the tools every smith has: hammers, tongs and files. Over the years she forges a few of her own, for jobs she does every day, and hangs them on the same rack. She picks them up and uses them exactly like the others.

            **A LINQ method of your own:**

            ```
            int[] levels = [3, 8, 1, 12, 4];
            Console.WriteLine(string.Join(", ", levels.WhereNot(level => level < 5)));

            static class SequenceExtensions
            {
                public static IEnumerable<T> WhereNot<T>(this IEnumerable<T> source, Func<T, bool> test)
                {
                    foreach (T item in source)
                    {
                        if (!test(item))
                        {
                            yield return item;
                        }
                    }
                }
            }
            ```

            ```text
            8, 12
            ```

            **Piece by piece:**

            - `static class SequenceExtensions` holds it: a static class after the top-level statements, named for what it extends, as in lesson 2.16.1.
            - `public static IEnumerable<T> WhereNot<T>(...)` is a **generic method** (lesson 2.13.2). The `<T>` after its name stands for the type of the items, whatever it is. C# works T out at each call: levels is an int[], so here T is int.
            - `this IEnumerable<T> source` makes it an extension method on every sequence: arrays, lists, sets, strings and queries. The value before the dot arrives as source, the name .NET's own methods use.
            - `Func<T, bool> test` is the caller's lambda, the same shape Where takes (lesson 3.5.4).
            - The body is an **iterator** (lesson 3.4.4): it walks source with foreach, and gives back each item it keeps with **yield return**. So, like Where, it's lazy: nothing runs until something walks the result, and the items come out in the order they went in.
            - `levels.WhereNot(level => level < 5)` reads like LINQ's own: the levels, where not below 5.

            **Two kinds of method.** LINQ's methods come in two kinds, and so will yours:

            - Methods that give back a sequence, like Where, Select and Take. Write them as iterators, with yield return, so they're lazy and chain with the rest.
            - Methods that give back one value, like Count, Sum and First. Write them as ordinary methods that walk the source and return the answer. They run at once, when they're called.

            Here's one of the second kind, which joins names into a sentence:

            ```
            static class TextExtensions
            {
                public static string ToSentence(this IEnumerable<string> words)
                {
                    List<string> all = words.ToList();
                    return all.Count switch
                    {
                        0 => "nobody",
                        1 => all[0],
                        _ => $"{string.Join(", ", all.Take(all.Count - 1))} and {all[^1]}",
                    };
                }
            }
            ```

            It isn't generic, because it only makes sense for text: it extends IEnumerable<string>. `["Ayla", "Bram", "Cole"]` gives `Ayla, Bram and Cole`. ToList walks the words once, so the method can count them.

            **Naming a question.** A method doesn't need a loop of its own. One that only gives a name to a query is a LINQ method too: `public static IEnumerable<Foe> Standing(this IEnumerable<Foe> foes) => foes.Where(foe => foe.Health > 0);`. It extends only sequences of Foe, and it's lazy, because Where is.

            **More parameters.** Parameters after the first go in the brackets as usual. A method `TakeEvery<T>(this IEnumerable<T> source, int step)` is called as `rooms.TakeEvery(3)`.

            **The rules:**

            1. Put the method in a static class that isn't generic and isn't inside another class, and make it public and static.
            2. Write `this IEnumerable<T> source` as the first parameter, so it works on every sequence, and `<T>` after the name, so it works for every type of item.
            3. A method that gives back a sequence is an iterator: foreach over source, and yield return each item you keep. It's lazy.
            4. A method that gives back one value walks the source and returns. It runs at once.
            5. Take the caller's test or change as a Func parameter, as LINQ does.
            6. Name it for what it gives back, so a chain still reads like a sentence.

            **Common mistakes:**

            - Leaving out static on the class: **CS1106**, Extension method must be defined in a non-generic static class.
            - Leaving out this: `levels.WhereNot(...)` is then **CS1061**, 'int[]' does not contain a definition for 'WhereNot'.
            - Using T without writing `<T>` after the method's name: **CS0246**, the type or namespace name 'T' could not be found.
            - Building a List inside a method that gives back a sequence, and returning it. It works, but all the work happens at the call, even when the caller only wants the first item. Use yield return.
            - Expecting a lazy method to do something on a line of its own. `party.Shouted();` makes a sequence and throws it away: nothing walks it, so its code never runs.
            """,
        UnderTheHood = """
            **Still a static method.** The compiler turns `levels.WhereNot(test)` into `SequenceExtensions.WhereNot(levels, test)`, exactly as it turns Where into `Enumerable.Where(levels, test)` (lesson 3.8.1).

            **How .NET writes its own.** Enumerable's methods have this very shape. Where is declared as `public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)`: a generic extension method, with TSource where yours has T. The real ones do two more things. They check that source and the lambda aren't null, and stop the program straight away if one is, with an exception; Part 4 shows how. And they take shortcuts when the source is an array or a list.

            **Generic extension blocks.** The extension blocks of lesson 2.16.2 can be generic too, with `<T>` written after the word extension, and they can hold methods like these. .NET's own LINQ methods are classic extension methods with this, and so is most of the code you'll read, so this course writes them that way.

            **Which are lazy.** Any method with a yield return in it is an iterator, and runs none of its code until it's walked. A method that gives back a lazy query, such as Standing, is lazy too, because Where is. A method that gives back a list, a number or a string runs at once. When you're not sure, look at what it gives back.
            """,
        Examples =
        [
            new WorkedExample(
                "A name for a question",
                """
                List<Foe> foes =
                [
                    new Foe("Wolf", 0),
                    new Foe("Bandit", 14),
                    new Foe("Ghoul", 30),
                    new Foe("Rat swarm", 0)
                ];

                foreach (Foe foe in foes.Standing())
                {
                    Console.WriteLine($"{foe.Name}: {foe.Health} health");
                }

                Console.WriteLine($"Still standing: {foes.Standing().Count()}");

                static class FoeExtensions
                {
                    public static IEnumerable<Foe> Standing(this IEnumerable<Foe> foes) => foes.Where(foe => foe.Health > 0);
                }

                record Foe(string Name, int Health);
                """,
                """
                This prints:

                ```text
                Bandit: 14 health
                Ghoul: 30 health
                Still standing: 2
                ```

                Standing is the smallest LINQ method there is: it gives a name to one Where. It extends IEnumerable<Foe>, so it works on the list, and on any other sequence of foes. The rest of the program never says what "standing" means: it asks, and the method knows.

                It gives back Where's query, so it's lazy too. Each call to Standing makes a new query, and the foreach and Count each walk theirs.

                **Try this:** add a method `Fallen` that gives the foes with no health left, and print their names.
                """),
            new WorkedExample(
                "Each item with the next",
                """
                int[] health = [40, 31, 25, 25, 12];

                foreach (var (before, after) in health.Pairwise())
                {
                    Console.WriteLine($"{before} to {after}: lost {before - after}");
                }

                static class SequenceExtensions
                {
                    public static IEnumerable<(T Before, T After)> Pairwise<T>(this IEnumerable<T> source)
                    {
                        List<T> items = source.ToList();
                        for (int i = 1; i < items.Count; i++)
                        {
                            yield return (items[i - 1], items[i]);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                40 to 31: lost 9
                31 to 25: lost 6
                25 to 25: lost 0
                25 to 12: lost 13
                ```

                Pairwise is generic, and it gives back a sequence of tuples, each named (Before, After). Five health values make four pairs: each item with the one after it.

                Inside, ToList copies the source into a list, so the loop can reach the item before with `items[i - 1]`. That copy happens when walking begins, not when Pairwise is called: it's inside an iterator, and an iterator runs none of its code until something asks for the first item.

                **Try this:** call Pairwise on `["gate", "hall", "crypt"]` and print `gate leads to hall` and `hall leads to crypt`.
                """),
            new WorkedExample(
                "Names as a sentence",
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

                string[] families = ["Beast", "Undead", "Spirit", "Dragon"];
                foreach (string family in families)
                {
                    string names = bestiary.Where(m => m.Family == family).Select(m => m.Name).ToSentence();
                    Console.WriteLine($"{family}: {names}.");
                }

                static class TextExtensions
                {
                    public static string ToSentence(this IEnumerable<string> words)
                    {
                        List<string> all = words.ToList();
                        return all.Count switch
                        {
                            0 => "none",
                            1 => all[0],
                            _ => $"{string.Join(", ", all.Take(all.Count - 1))} and {all[^1]}",
                        };
                    }
                }

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Beast: Rat swarm, Wolf and Cave bear.
                Undead: Ghoul and Grave knight.
                Spirit: Ash wraith.
                Dragon: none.
                ```

                ToSentence sits at the end of a chain of LINQ's own methods, as Count or First would: Where picks a family, Select turns each monster into its name, and ToSentence turns the names into one string. It gives back one value, so it runs at once and walks the query there and then.

                The switch expression (lesson 1.12.2) covers each case. No names gives `none`. One name is itself. Two or more join every name but the last with commas, using Take, and put `and` before the last, `all[^1]` (lesson 1.15.2).

                **Try this:** change the `0 =>` case so it gives back `nothing yet`, and run it again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [6, 2];
                IEnumerable<int> loud = rolls.Loud();
                Console.WriteLine("Ready");
                foreach (int roll in loud)
                {
                    Console.WriteLine(roll);
                }

                static class Rolls
                {
                    public static IEnumerable<int> Loud(this IEnumerable<int> source)
                    {
                        foreach (int roll in source)
                        {
                            Console.WriteLine("rolling");
                            yield return roll;
                        }
                    }
                }
                """,
                "In what order do the lines come out?",
                ["Ready, rolling, 6, rolling, 2", "rolling, rolling, Ready, 6, 2", "Ready, 6, 2", "rolling, 6, rolling, 2, Ready"],
                0,
                "Loud is an iterator, so calling it runs none of its code. Ready comes first; then the foreach asks for each roll in turn, and Loud prints rolling just before it hands each one over."),
            new PredictQuestion(
                """
                string[] party = ["Ayla", "Bram", "Cole", "Brin"];
                Console.WriteLine(string.Join(", ", party.WhereNot(name => name.StartsWith("B"))));

                static class SequenceExtensions
                {
                    public static IEnumerable<T> WhereNot<T>(this IEnumerable<T> source, Func<T, bool> test)
                    {
                        foreach (T item in source)
                        {
                            if (!test(item))
                            {
                                yield return item;
                            }
                        }
                    }
                }
                """,
                "What does this print?",
                ["Ayla, Cole", "Bram, Brin", "Ayla, Bram, Cole, Brin", "Cole, Ayla"],
                0,
                "WhereNot keeps the items whose test gives back false: the names that don't start with B. They come out in the order they went in."),
            new PredictQuestion(
                """
                string[] rooms = ["gate", "hall", "stair", "crypt", "vault", "well", "tower"];
                Console.WriteLine(string.Join(" ", rooms.TakeEvery(3)));

                static class SequenceExtensions
                {
                    public static IEnumerable<T> TakeEvery<T>(this IEnumerable<T> source, int step)
                    {
                        foreach (var (index, item) in source.Index())
                        {
                            if (index % step == 0)
                            {
                                yield return item;
                            }
                        }
                    }
                }
                """,
                "What does this print?",
                ["gate crypt tower", "stair well", "gate hall stair", "stair tower"],
                0,
                "Index counts from 0, and the items at positions 0, 3 and 6 are the ones where index % 3 is 0: gate, crypt and tower. The 3 arrives as step, the parameter after source."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.10.e1",
                Tier = ExerciseTier.Core,
                Title = "The open quests",
                Prompt = """
                    Write a program with this quest log:

                    ```
                    List<Quest> log =
                    [
                        new Quest("A cart in the ditch", true),
                        new Quest("Herbs for the healer", false),
                        new Quest("Wolves at the mill", false),
                        new Quest("The drowned bell", true)
                    ];

                    record Quest(string Title, bool Done);
                    ```

                    In a static class `QuestExtensions`, write an extension method `Open` that extends `IEnumerable<Quest>` and gives back the quests that aren't done, with Where. Use it in a foreach as `log.Open()`:

                    ```text
                    Open quests:
                    - Herbs for the healer
                    - Wolves at the mill
                    ```
                    """,
                ExpectedOutput = "Open quests:\n- Herbs for the healer\n- Wolves at the mill",
                MustContain = ["this IEnumerable<Quest>", "log.Open()"],
                MustNotContain = ["- Herbs", "if ("],
                Hint = "Copy the shape of Standing in the first example: public static IEnumerable<Quest> Open(this IEnumerable<Quest> quests) => quests.Where(quest => !quest.Done);",
                Solution = """
                    List<Quest> log =
                    [
                        new Quest("A cart in the ditch", true),
                        new Quest("Herbs for the healer", false),
                        new Quest("Wolves at the mill", false),
                        new Quest("The drowned bell", true)
                    ];

                    Console.WriteLine("Open quests:");
                    foreach (Quest quest in log.Open())
                    {
                        Console.WriteLine($"- {quest.Title}");
                    }

                    static class QuestExtensions
                    {
                        public static IEnumerable<Quest> Open(this IEnumerable<Quest> quests) => quests.Where(quest => !quest.Done);
                    }

                    record Quest(string Title, bool Done);
                    """,
            },
            new Exercise
            {
                Id = "3.9.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Make it an extension",
                Prompt = """
                    This program calls Shouted the old way, through its class. Turn Shouted into an extension method on `IEnumerable<string>`, rename the class `PartyExtensions`, as the habit is, and call it as `party.Shouted()`. It should still print:

                    ```text
                    AYLA, BRAM, COLE
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine(string.Join(", ", PartyTools.Shouted(party)));

                    static class PartyTools
                    {
                        public static IEnumerable<string> Shouted(IEnumerable<string> names)
                        {
                            foreach (string name in names)
                            {
                                yield return name.ToUpper();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "AYLA, BRAM, COLE",
                MustContain = ["this IEnumerable<string> names", "party.Shouted()"],
                MustNotContain = ["PartyTools"],
                Hint = "Only two things change in the method: the word this in front of its first parameter, and the class's name. Then the call puts party before the dot.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine(string.Join(", ", party.Shouted()));

                    static class PartyExtensions
                    {
                        public static IEnumerable<string> Shouted(this IEnumerable<string> names)
                        {
                            foreach (string name in names)
                            {
                                yield return name.ToUpper();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.10.e3",
                Tier = ExerciseTier.Core,
                Title = "WhereNot",
                Prompt = """
                    Write a program with the array `int[] prices = [12, 45, 3, 80, 20];` and a generic extension method `WhereNot<T>`, in a static class `SequenceExtensions`, that keeps the items whose test gives back false. Write it as an iterator with foreach and yield return. Use it to keep the prices that aren't over 30:

                    ```text
                    Affordable: 12, 3, 20
                    ```
                    """,
                ExpectedOutput = "Affordable: 12, 3, 20",
                MustContain = ["WhereNot<T>(this IEnumerable<T>", "yield return", ".WhereNot("],
                MustNotContain = [".Where(", "12, 3, 20"],
                Hint = "The method takes this IEnumerable<T> source and a Func<T, bool> test. Inside, foreach (T item in source), and yield return the item when !test(item). The call is prices.WhereNot(price => price > 30).",
                Solution = """
                    int[] prices = [12, 45, 3, 80, 20];
                    IEnumerable<int> affordable = prices.WhereNot(price => price > 30);
                    Console.WriteLine($"Affordable: {string.Join(", ", affordable)}");

                    static class SequenceExtensions
                    {
                        public static IEnumerable<T> WhereNot<T>(this IEnumerable<T> source, Func<T, bool> test)
                        {
                            foreach (T item in source)
                            {
                                if (!test(item))
                                {
                                    yield return item;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.10.e4",
                Tier = ExerciseTier.Core,
                Title = "A torch in every other room",
                Prompt = """
                    Write a program with the array `string[] rooms = ["gate", "hall", "stair", "crypt", "vault", "well"];` and a generic extension method `EveryOther<T>` that gives back the items at positions 0, 2, 4 and so on. Write it as an iterator that walks `source.Index()` and keeps the items whose index divides by 2 with nothing left over. Print the rooms that get a torch:

                    ```text
                    Torches in: gate, stair, vault
                    ```
                    """,
                ExpectedOutput = "Torches in: gate, stair, vault",
                MustContain = ["EveryOther<T>(this IEnumerable<T>", "yield return", ".Index()", "% 2"],
                MustNotContain = ["gate, stair", "[i]"],
                Hint = "Inside the method: foreach (var (index, item) in source.Index()), and yield return item when index % 2 == 0.",
                Solution = """
                    string[] rooms = ["gate", "hall", "stair", "crypt", "vault", "well"];
                    Console.WriteLine($"Torches in: {string.Join(", ", rooms.EveryOther())}");

                    static class SequenceExtensions
                    {
                        public static IEnumerable<T> EveryOther<T>(this IEnumerable<T> source)
                        {
                            foreach (var (index, item) in source.Index())
                            {
                                if (index % 2 == 0)
                                {
                                    yield return item;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: ToSentence",
                Prompt = """
                    Without looking back, write an extension method `ToSentence` on `IEnumerable<string>`, in a static class `TextExtensions`. It gives back one string: `nobody` when there are no words, the word itself when there's one, and otherwise every word but the last joined with `, `, then ` and ` and the last word. Try it on these four lists:

                    ```
                    List<string> party = ["Ayla", "Bram", "Cole"];
                    List<string> pair = ["Ayla", "Bram"];
                    List<string> alone = ["Dain"];
                    List<string> empty = [];
                    ```

                    ```text
                    Ayla, Bram and Cole
                    Ayla and Bram
                    Dain
                    nobody
                    ```
                    """,
                ExpectedOutput = "Ayla, Bram and Cole\nAyla and Bram\nDain\nnobody",
                MustContain = ["ToSentence(this IEnumerable<string>", ".ToSentence()"],
                MustNotContain = ["Ayla, Bram and", "Ayla and Bram"],
                Hint = "Copy the words into a list with ToList, so you can count them. A switch expression on the Count covers 0, 1 and the rest. For the rest, string.Join the words you get from Take(all.Count - 1), and add the last word, all[^1].",
                Solution = """
                    List<string> party = ["Ayla", "Bram", "Cole"];
                    List<string> pair = ["Ayla", "Bram"];
                    List<string> alone = ["Dain"];
                    List<string> empty = [];

                    Console.WriteLine(party.ToSentence());
                    Console.WriteLine(pair.ToSentence());
                    Console.WriteLine(alone.ToSentence());
                    Console.WriteLine(empty.ToSentence());

                    static class TextExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> all = words.ToList();
                            return all.Count switch
                            {
                                0 => "nobody",
                                1 => all[0],
                                _ => $"{string.Join(", ", all.Take(all.Count - 1))} and {all[^1]}",
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A running total",
                Prompt = """
                    Write a program with the array `int[] hits = [12, 18, 15, 21];`. Write an extension method `RunningTotal` on `IEnumerable<int>`, in a static class `NumberExtensions`, that gives back the total so far after each number, as an iterator. Print the running total, then, with a Select after it, the cave bear's health after each hit, starting from 110:

                    ```text
                    Damage so far: 12, 30, 45, 66
                    Cave bear's health: 98, 80, 65, 44
                    ```
                    """,
                ExpectedOutput = "Damage so far: 12, 30, 45, 66\nCave bear's health: 98, 80, 65, 44",
                MustContain = ["this IEnumerable<int>", "yield return", ".RunningTotal()", ".Select("],
                MustNotContain = ["12, 30", "98, 80"],
                Hint = "A running total (lesson 1.5.5) starts at 0. Inside the foreach, add the number to it, then yield return it. For the health, hits.RunningTotal().Select(total => 110 - total).",
                Solution = """
                    int[] hits = [12, 18, 15, 21];

                    Console.WriteLine($"Damage so far: {string.Join(", ", hits.RunningTotal())}");
                    Console.WriteLine($"Cave bear's health: {string.Join(", ", hits.RunningTotal().Select(total => 110 - total))}");

                    static class NumberExtensions
                    {
                        public static IEnumerable<int> RunningTotal(this IEnumerable<int> source)
                        {
                            int total = 0;
                            foreach (int number in source)
                            {
                                total += number;
                                yield return total;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Worth selling",
                Prompt = """
                    This program writes the same test twice: an item is worth selling when it isn't Common and costs at least 20 gold. Write an extension method `WorthSelling` on `IEnumerable<Item>`, in a static class `ItemExtensions`, that holds the test once, and use it in both loops, as `bag.WorthSelling()` and `chest.WorthSelling()`. It should still print:

                    ```text
                    Worth selling from the bag:
                    - Silver ring (30 gold)
                    - Ember amulet (120 gold)
                    Worth selling from the chest:
                    - Moon brooch (45 gold)
                    ```
                    """,
                StarterCode = """
                    List<Item> bag =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Silver ring", "Rare", 30),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Ember amulet", "Epic", 120)
                    ];

                    List<Item> chest =
                    [
                        new Item("Iron dagger", "Common", 12),
                        new Item("Moon brooch", "Rare", 45),
                        new Item("Healing draught", "Common", 8)
                    ];

                    Console.WriteLine("Worth selling from the bag:");
                    foreach (Item item in bag.Where(loot => loot.Rarity != "Common" && loot.Price >= 20))
                    {
                        Console.WriteLine($"- {item.Name} ({item.Price} gold)");
                    }

                    Console.WriteLine("Worth selling from the chest:");
                    foreach (Item item in chest.Where(loot => loot.Rarity != "Common" && loot.Price >= 20))
                    {
                        Console.WriteLine($"- {item.Name} ({item.Price} gold)");
                    }

                    record Item(string Name, string Rarity, int Price);
                    """,
                ExpectedOutput = "Worth selling from the bag:\n- Silver ring (30 gold)\n- Ember amulet (120 gold)\nWorth selling from the chest:\n- Moon brooch (45 gold)",
                MustContain = ["this IEnumerable<Item>", "bag.WorthSelling()", "chest.WorthSelling()"],
                MustNotContain = ["bag.Where(", "chest.Where("],
                Hint = "The method gives a name to the Where: public static IEnumerable<Item> WorthSelling(this IEnumerable<Item> items) => items.Where(...). Then each foreach walks bag.WorthSelling() or chest.WorthSelling().",
                Solution = """
                    List<Item> bag =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Silver ring", "Rare", 30),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Ember amulet", "Epic", 120)
                    ];

                    List<Item> chest =
                    [
                        new Item("Iron dagger", "Common", 12),
                        new Item("Moon brooch", "Rare", 45),
                        new Item("Healing draught", "Common", 8)
                    ];

                    Console.WriteLine("Worth selling from the bag:");
                    foreach (Item item in bag.WorthSelling())
                    {
                        Console.WriteLine($"- {item.Name} ({item.Price} gold)");
                    }

                    Console.WriteLine("Worth selling from the chest:");
                    foreach (Item item in chest.WorthSelling())
                    {
                        Console.WriteLine($"- {item.Name} ({item.Price} gold)");
                    }

                    static class ItemExtensions
                    {
                        public static IEnumerable<Item> WorthSelling(this IEnumerable<Item> items) =>
                            items.Where(item => item.Rarity != "Common" && item.Price >= 20);
                    }

                    record Item(string Name, string Rarity, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.9.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The boss fight, round by round",
                Prompt = """
                    The Grave knight's health was written down at the start and after each round: `int[] health = [180, 152, 152, 120, 87, 87, 40];`. When it didn't change, the round was a miss.

                    In a static class `SequenceExtensions`, write two extension methods:

                    - `Pairwise<T>`, which gives back each item with the one after it, as tuples named (Before, After), as in the second example.
                    - `ToSentence`, on `IEnumerable<string>`, which gives back `none` for no words, the word for one, and otherwise the words joined with `, ` and ` and ` before the last.

                    Walk `health.Pairwise().Index()` to print each round, numbered from 1, collecting the numbers of the missed rounds in a `List<string>`. Then print them with ToSentence:

                    ```text
                    Round 1: 180 to 152 (28 damage)
                    Round 2: 152 to 152 (missed)
                    Round 3: 152 to 120 (32 damage)
                    Round 4: 120 to 87 (33 damage)
                    Round 5: 87 to 87 (missed)
                    Round 6: 87 to 40 (47 damage)
                    Missed rounds: 2 and 5.
                    ```
                    """,
                ExpectedOutput = "Round 1: 180 to 152 (28 damage)\nRound 2: 152 to 152 (missed)\nRound 3: 152 to 120 (32 damage)\nRound 4: 120 to 87 (33 damage)\nRound 5: 87 to 87 (missed)\nRound 6: 87 to 40 (47 damage)\nMissed rounds: 2 and 5.",
                MustContain = ["Pairwise<T>(this IEnumerable<T>", "ToSentence(this IEnumerable<string>", ".Index()", "yield return"],
                MustNotContain = ["2 and 5", "Round 1:"],
                Hint = "foreach (var (index, round) in health.Pairwise().Index()) gives you each round's position and its pair, so round.Before and round.After are the health before and after. The round's number is index + 1; add it to the list with missed.Add($\"{number}\").",
                Solution = """
                    int[] health = [180, 152, 152, 120, 87, 87, 40];
                    List<string> missed = [];

                    foreach (var (index, round) in health.Pairwise().Index())
                    {
                        int number = index + 1;
                        if (round.Before == round.After)
                        {
                            Console.WriteLine($"Round {number}: {round.Before} to {round.After} (missed)");
                            missed.Add($"{number}");
                        }
                        else
                        {
                            Console.WriteLine($"Round {number}: {round.Before} to {round.After} ({round.Before - round.After} damage)");
                        }
                    }

                    Console.WriteLine($"Missed rounds: {missed.ToSentence()}.");

                    static class SequenceExtensions
                    {
                        public static IEnumerable<(T Before, T After)> Pairwise<T>(this IEnumerable<T> source)
                        {
                            List<T> items = source.ToList();
                            for (int i = 1; i < items.Count; i++)
                            {
                                yield return (items[i - 1], items[i]);
                            }
                        }

                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> all = words.ToList();
                            return all.Count switch
                            {
                                0 => "none",
                                1 => all[0],
                                _ => $"{string.Join(", ", all.Take(all.Count - 1))} and {all[^1]}",
                            };
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.10.d1",
                Prompt = """
                    This program should print `Ayla, Cole`, but it doesn't compile: error **CS1106**, Extension method must be defined in a non-generic static class. Fix it.
                    """,
                BrokenCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine(string.Join(", ", party.WhereNot(name => name == "Bram")));

                    class SequenceExtensions
                    {
                        public static IEnumerable<T> WhereNot<T>(this IEnumerable<T> source, Func<T, bool> test)
                        {
                            foreach (T item in source)
                            {
                                if (!test(item))
                                {
                                    yield return item;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla, Cole",
                Hint = "The method is fine. Read the error again: it's about the class the method lives in.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine(string.Join(", ", party.WhereNot(name => name == "Bram")));

                    static class SequenceExtensions
                    {
                        public static IEnumerable<T> WhereNot<T>(this IEnumerable<T> source, Func<T, bool> test)
                        {
                            foreach (T item in source)
                            {
                                if (!test(item))
                                {
                                    yield return item;
                                }
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.10.d2",
                Prompt = """
                    This program should print:

                    ```text
                    You found Wolf pelt, Iron dagger and Silver ring.
                    ```

                    It runs, but the last item comes out twice: `You found Wolf pelt, Iron dagger, Silver ring and Silver ring.` Fix ToSentence.
                    """,
                BrokenCode = """
                    List<string> found = ["Wolf pelt", "Iron dagger", "Silver ring"];
                    Console.WriteLine($"You found {found.ToSentence()}.");

                    static class TextExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> all = words.ToList();
                            return all.Count switch
                            {
                                0 => "nothing",
                                1 => all[0],
                                _ => $"{string.Join(", ", all.Take(all.Count))} and {all[^1]}",
                            };
                        }
                    }
                    """,
                ExpectedOutput = "You found Wolf pelt, Iron dagger and Silver ring.",
                Hint = "The words joined with commas should be every word but the last, because the last comes after and. How many is that?",
                Solution = """
                    List<string> found = ["Wolf pelt", "Iron dagger", "Silver ring"];
                    Console.WriteLine($"You found {found.ToSentence()}.");

                    static class TextExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> all = words.ToList();
                            return all.Count switch
                            {
                                0 => "nothing",
                                1 => all[0],
                                _ => $"{string.Join(", ", all.Take(all.Count - 1))} and {all[^1]}",
                            };
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What lets you call WhereNot as party.WhereNot(...) on any sequence?",
                null,
                ["this IEnumerable<T> source as the first parameter of a public static method in a static class", "Naming the method with a capital letter", "Putting the method in a class called Enumerable", "Writing the method inside the top-level statements"],
                0,
                "this before the first parameter makes an extension method, and IEnumerable<T> makes it extend every sequence. Extension methods live in static classes."),
            new QuizQuestion(
                "Why is a method that gives back a sequence usually written with yield return?",
                null,
                ["So it's lazy like LINQ's own: nothing runs until it's walked, and only as far as it's walked", "A method can't give back an IEnumerable<T> any other way", "So that it sorts the items", "yield return is needed for the method to be generic"],
                0,
                "An iterator does its work as items are asked for, so it chains like Where and stops when the caller stops. A method that builds a List does all its work at the call."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "class Extras\n{\n    public static int Doubled(this int value) => value * 2;\n}",
                ["An extension method must be in a static class: CS1106", "An int can't be extended", "Doubled needs a <T> after its name", "this can't be used in a static method"],
                0,
                "Extension methods must be defined in a non-generic static class. Add static to the class, and Doubled works on any int."),
            new QuizQuestion(
                "When does ToSentence, which gives back a string, do its work?",
                null,
                ["At once, when it's called: it walks the words there and then", "Only when the string is printed", "Only when something walks it with foreach", "Never, until ToList is called on its result"],
                0,
                "A method that gives back one value runs at once, like Count and First. Only methods that give back sequences can wait."),
            new QuizQuestion(
                "What does the <T> after WhereNot's name do?",
                null,
                ["It makes WhereNot a generic method, so it works on sequences of any type, with T worked out at each call", "It marks the method as an extension method", "It makes the method lazy", "It limits the method to text"],
                0,
                "T stands for the type of the items. On an int[], T is int; on a List<Monster>, T is Monster. this makes it an extension method, and yield return makes it lazy."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.10.c1", "What's the shape of a LINQ method of your own?", "A public static generic method in a static class, whose first parameter is this IEnumerable<T> source, as in WhereNot<T>(this IEnumerable<T> source, Func<T, bool> test)."),
            new RecapCard("3.9.10.c2", "How do you make your own method that gives back a sequence lazy?", "Write it as an iterator: foreach over the source, and yield return each item you keep."),
            new RecapCard("3.9.10.c3", "What does a method that gives back one value do differently?", "It walks the source and returns its answer straight away, when it's called, like Count or Sum."),
            new RecapCard("3.9.10.c4", "Why does your own method chain with Where and Select?", "It takes an IEnumerable<T> and, if it gives back a sequence, gives back an IEnumerable<T> too, so it's one more step in the chain."),
        ],
    };

    private static LessonContent LinqPerformanceTraps() => new()
    {
        LessonId = "3.9.11",
        Concept = """
            LINQ makes a question one line long. That line can hide a lot of work, and a few habits make a program do the same work twice, or do work that grows far faster than its data. The most common is **multiple enumeration**: walking through the same lazy sequence more than once, which does all its work again each time. You met the idea in lessons 3.4.5 and 3.8.9. This lesson is about spotting it in real code, along with the other traps like it, and the fix for each.

            **Why you'd want it.** With ten monsters, none of this matters: every version is quick. But Emberfall's tables grow. The full game plans for 800 to 1,200 kinds of enemy and between 15,000 and 25,000 items, and a loot report that searches the whole item table once for every drop does that search thousands of times. And when a lambda does something, such as printing a line or adding XP, running it twice isn't just slow. It's a bug.

            Think of the quartermaster's store room. Ask him how many swords there are, and he walks the shelves to count them. Then ask him to hand you the swords, and he walks the shelves again. Ask for the swords first, and count what's in your arms: one walk.

            **Seeing the work:**

            ```
            int[] levels = [3, 8, 1, 12, 4];
            int tests = 0;
            var high = levels.Where(level =>
            {
                tests++;
                return level > 4;
            });

            Console.WriteLine($"{high.Count()} high: {string.Join(", ", high)}");
            Console.WriteLine($"Tests: {tests}");
            ```

            ```text
            2 high: 8, 12
            Tests: 10
            ```

            **Piece by piece:**

            - tests is a captured variable (lesson 3.6.6): the lambda adds 1 to it each time Where calls it. Counting calls is a window on the work, as printing was in lesson 3.8.9. A real test wouldn't count. Counting is better than timing here, because a count is the same on every run and every phone.
            - `high.Count()` walks the query: five tests.
            - string.Join walks it again: five more. The same question, asked of the same five levels, twice.
            - Make the query `List<int> high = levels.Where(...).ToList();` and print `high.Count`, and ToList walks once. The list answers both questions, and Tests is 5.

            **The traps, and their fixes:**

            - Walking a query more than once: Count() and then a foreach, Any() and then string.Join, First and then the whole list. Materialise it once with ToList (lesson 3.8.9), and use the list.
            - Count to ask "is there any?": `bestiary.Count(m => m.Health > 100) > 0` tests every monster. `bestiary.Any(m => m.Health > 100)` stops at the first that passes.
            - A search inside a loop: `people.First(p => p.Id == quest.GiverId)` in a foreach over the quests starts at the top of the people list for every quest. Build a dictionary once with ToDictionary (lesson 3.9.8), and look each giver up: `byId[quest.GiverId]`. When a key can have many items, use ToLookup, or a join (lesson 3.9.3).
            - Contains on a list inside a test: `loot.Where(item => !banned.Contains(item))` searches the banned list from its start for every item, a **linear search** (lesson 3.1.5) each time. Make a HashSet once (lesson 3.2.6), and each Contains goes straight to its answer:

            ```
            HashSet<string> bannedSet = new HashSet<string>(banned);
            var keep = loot.Where(item => !bannedSet.Contains(item));
            ```

            **Small data is fast anyway.** Don't twist clear code into knots for a list of ten. Write the clearest version first. Then fix these traps where the fix is easy (Any is never harder to read than Count() > 0), where a table will grow, and always where a lambda does something besides answer, because then a second walk changes what the program does.

            **The rules:**

            1. A lazy query does all its work every time it's walked. If you'll walk it more than once, materialise it once with ToList or ToArray.
            2. Ask "is there any?" with Any, not with Count() > 0.
            3. Don't search one table inside a loop over another. Build a dictionary or a lookup once, or join the two.
            4. To ask "is it in here?" many times, ask a HashSet, not a list.
            5. Keep the lambdas in a query free of side effects, so a second walk can't change what happens.
            6. Small lists are quick either way: write the clear version, and fix the traps where data grows or work repeats.

            **Common mistakes:**

            - Fixing a double walk by changing only the variable's type: `List<Monster> undead = bestiary.Where(m => m.Family == "Undead");` is **CS0266**, Cannot implicitly convert type 'System.Collections.Generic.IEnumerable<Monster>' to 'System.Collections.Generic.List<Monster>'. The query needs `.ToList()` on the end.
            - A query whose lambda prints, counts or changes something, walked twice: the side effect happens twice.
            - ToList inside the loop: `people.Where(p => p.Id == quest.GiverId).ToList()` in a foreach over the quests still searches the people once per quest, and copies what it finds each time as well.
            - ToList after every step of a chain "to be safe": each one copies everything so far, for nothing (lesson 3.8.9).
            """,
        UnderTheHood = """
            **Counting the steps.** For each quest, `people.First(...)` starts at the top of the people list and walks until it finds the giver. With 100 quests and 100 people, that's up to 10,000 checks; with 1,000 of each, up to a million. Doubling both tables makes the work four times as big. ToDictionary reads each person's key once, and after that each lookup goes straight to its entry through the key's hash code, as a **hash table** does (lesson 3.2.10). That's about one step per person, plus one per quest. ToLookup and Join file a sequence by key in the same way, which is why they're the tools for matching two tables.

            **Count() on a list doesn't walk it.** Microsoft's documentation says that when Count() is called on a collection that keeps its own count, such as a List<T> or an array, it uses that count instead of walking the items. So `party.Count()` on a list is quick, although `party.Count` says it better. Count with a test always walks every item, because it has to test each one. Any, the documentation says, stops walking "as soon as the result can be determined".

            **Why LINQ can't remember for you.** A query can't keep its answer from one walk to the next, because its source may have changed in between (lesson 3.8.9), and so may the captured variables its lambdas read. Only you know when an answer can safely be kept, so keeping it is your job: ToList or ToArray.

            **Measure before you twist.** Real programs find their slow parts by measuring, not by guessing, and they're often not where you'd expect. Most LINQ in a game is quick enough as it's first written. The traps in this lesson are the exceptions worth knowing by sight.
            """,
        Examples =
        [
            new WorkedExample(
                "Two walks, then one",
                """
                int[] levels = [3, 8, 1, 12, 4];
                int tests = 0;

                var high = levels.Where(level =>
                {
                    tests++;
                    return level > 4;
                });
                Console.WriteLine($"Query: {high.Count()} found, {string.Join(", ", high)}");
                Console.WriteLine($"Tests so far: {tests}");

                List<int> kept = high.ToList();
                Console.WriteLine($"List: {kept.Count} found, {string.Join(", ", kept)}");
                Console.WriteLine($"Tests so far: {tests}");
                """,
                """
                This prints:

                ```text
                Query: 2 found, 8, 12
                Tests so far: 10
                List: 2 found, 8, 12
                Tests so far: 15
                ```

                The first WriteLine walks the query twice: Count() tests all five levels, and string.Join tests all five again. That's 10 tests for one line of output.

                ToList walks the query once more, which adds 5, and keeps the two levels it found in a new list. After that, kept.Count and string.Join read the list, and no test runs at all: the counter stays at 15.

                **Try this:** add a third line that prints `high.First()` straight after the first WriteLine, and work out the new count before you run it. First stops at the first level that passes.
                """),
            new WorkedExample(
                "A search in every turn of the loop",
                """
                List<Person> people =
                [
                    new Person("Z01-N01", "Maren the miller"),
                    new Person("Z01-N02", "Old Tobin"),
                    new Person("Z01-N03", "Sister Hale"),
                    new Person("Z01-N04", "Brother Ash")
                ];

                List<Quest> quests =
                [
                    new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                    new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                    new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                    new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                ];

                int checks = 0;
                foreach (Quest quest in quests)
                {
                    Person giver = people.First(p =>
                    {
                        checks++;
                        return p.Id == quest.GiverId;
                    });
                    Console.WriteLine($"{quest.Title}: {giver.Name}");
                }

                Console.WriteLine($"People checked: {checks}");

                int keysRead = 0;
                Dictionary<string, Person> byId = people.ToDictionary(p =>
                {
                    keysRead++;
                    return p.Id;
                });

                foreach (Quest quest in quests)
                {
                    Console.WriteLine($"{quest.Id}: {byId[quest.GiverId].Name}");
                }

                Console.WriteLine($"Keys read: {keysRead}");

                record Person(string Id, string Name);
                record Quest(string Id, string Title, string GiverId);
                """,
                """
                This prints:

                ```text
                A cart in the ditch: Old Tobin
                Herbs for the healer: Sister Hale
                Wolves at the mill: Maren the miller
                The drowned bell: Sister Hale
                People checked: 9
                Z01-Q001: Old Tobin
                Z01-Q002: Sister Hale
                Z01-Q004: Maren the miller
                Z01-Q007: Sister Hale
                Keys read: 4
                ```

                The first loop searches the people list from the top for every quest. Old Tobin is second, so the first quest takes 2 checks; Sister Hale is third, so the second takes 3; Maren is first, 1; and Sister Hale again, 3. That's 9 checks for 4 quests.

                The second half reads each person's id once, 4 in all, to build the dictionary. After that, `byId[quest.GiverId]` goes straight to the giver, with no searching. With 4 quests the difference is small. With 4,000 quests and 1,000 people, the first way could need up to four million checks; the second reads 1,000 keys and then makes 4,000 lookups.

                **Try this:** add a quest whose giver is Brother Ash, Z01-N04, and work out the new number of checks. He's last in the list.
                """),
            new WorkedExample(
                "Stop at the first",
                """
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

                int countTests = 0;
                bool bigByCount = bestiary.Count(m =>
                {
                    countTests++;
                    return m.Health > 100;
                }) > 0;

                int anyTests = 0;
                bool bigByAny = bestiary.Any(m =>
                {
                    anyTests++;
                    return m.Health > 100;
                });

                Console.WriteLine($"Count: {bigByCount} after {countTests} tests");
                Console.WriteLine($"Any: {bigByAny} after {anyTests} tests");

                record Monster(string Name, string Family, int Level, int Health);
                """,
                """
                This prints:

                ```text
                Count: True after 10 tests
                Any: True after 6 tests
                ```

                Both ask the same question: is there a monster with more than 100 health? Both answer True. But Count has to test all ten monsters to know how many pass, and then the `> 0` throws that number away. Any stops at the Grave knight, the sixth monster, because one is enough to answer.

                When nothing passes, Any has to test everything too. It's never slower than Count, and it says what you mean.

                **Try this:** change both tests to `m.Health > 20`, and predict both counts before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [4, 7, 2, 9];
                int calls = 0;
                var odd = rolls.Where(roll =>
                {
                    calls++;
                    return roll % 2 == 1;
                });

                int howMany = odd.Count();
                int first = odd.First();
                Console.WriteLine(calls);
                """,
                "What does this print?",
                ["6", "4", "8", "2"],
                0,
                "Count() walks the whole query: 4 calls. First walks it again from the start and stops at the first roll that passes: 4 fails, 7 passes, so 2 more calls. That's 6."),
            new PredictQuestion(
                """
                int[] rolls = [4, 7, 2, 9];
                int calls = 0;
                List<int> odd = rolls.Where(roll =>
                {
                    calls++;
                    return roll % 2 == 1;
                }).ToList();

                Console.WriteLine($"{odd.Count} odd: {string.Join(", ", odd)}");
                Console.WriteLine(calls);
                """,
                "What does this print?",
                ["2 odd: 7, 9, then 4", "2 odd: 7, 9, then 8", "2 odd: 7, 9, then 12", "2 odd: 7, 9, then 0"],
                0,
                "ToList runs the query once, testing each of the 4 rolls, and keeps 7 and 9 in a list. odd.Count and string.Join read the list, so no test runs again."),
            new PredictQuestion(
                """
                int[] levels = [2, 9, 4, 7];
                int checks = 0;
                bool any = levels.Any(level =>
                {
                    checks++;
                    return level > 5;
                });

                Console.WriteLine($"{any} after {checks} checks");
                """,
                "What does this print?",
                ["True after 2 checks", "True after 4 checks", "True after 3 checks", "False after 4 checks"],
                0,
                "Any stops as soon as it knows the answer. 2 fails, 9 passes, and that's enough: 2 checks. Count with the same test would have checked all 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the tests",
                Prompt = """
                    Write a program with `int[] hits = [12, 18, 9, 21, 15, 7];` and a counter, `int tests = 0;`. Make a query of the hits of 15 or more with Where and a statement lambda that adds 1 to tests before it tests the hit, and materialise it once with ToList. Print how many big hits there are, with the list's Count property, then the hits with string.Join, then the number of tests:

                    ```text
                    Big hits: 3
                    18, 21, 15
                    Tests: 6
                    ```
                    """,
                ExpectedOutput = "Big hits: 3\n18, 21, 15\nTests: 6",
                MustContain = [".Where(", ".ToList()", "tests++"],
                MustNotContain = [".Count()", "18, 21, 15", "Tests: 6"],
                Hint = "Copy the shape of the first example's ToList line: List<int> bigHits = hits.Where(hit => { tests++; return hit >= 15; }).ToList();. The list's Count has no brackets.",
                Solution = """
                    int[] hits = [12, 18, 9, 21, 15, 7];
                    int tests = 0;

                    List<int> bigHits = hits.Where(hit =>
                    {
                        tests++;
                        return hit >= 15;
                    }).ToList();

                    Console.WriteLine($"Big hits: {bigHits.Count}");
                    Console.WriteLine(string.Join(", ", bigHits));
                    Console.WriteLine($"Tests: {tests}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.11.e2",
                Tier = ExerciseTier.Core,
                Title = "One walk for the undead",
                Prompt = """
                    This program walks its query three times: Any, Count() and the foreach, so it runs 12 tests for 5 monsters. Change it so the query runs only once: keep its results in a `List<Monster>` with ToList, and use the list's Count property instead of Any() and Count(). It should print:

                    ```text
                    3 undead:
                    - Ghoul
                    - Grave knight
                    - Bone archer
                    Tests: 5
                    ```
                    """,
                StarterCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45)
                    ];

                    int tests = 0;
                    var undead = bestiary.Where(m =>
                    {
                        tests++;
                        return m.Family == "Undead";
                    });

                    if (undead.Any())
                    {
                        Console.WriteLine($"{undead.Count()} undead:");
                        foreach (Monster monster in undead)
                        {
                            Console.WriteLine($"- {monster.Name}");
                        }
                    }

                    Console.WriteLine($"Tests: {tests}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "3 undead:\n- Ghoul\n- Grave knight\n- Bone archer\nTests: 5",
                MustContain = [".ToList()", "List<Monster> undead"],
                MustNotContain = [".Any()", ".Count()", "Tests: 5"],
                Hint = "Put .ToList() after the Where's closing bracket, and make undead a List<Monster>. Then undead.Count > 0 asks whether there are any, and undead.Count says how many, without running a test.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Rat swarm", "Beast", 1, 25),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45)
                    ];

                    int tests = 0;
                    List<Monster> undead = bestiary.Where(m =>
                    {
                        tests++;
                        return m.Family == "Undead";
                    }).ToList();

                    if (undead.Count > 0)
                    {
                        Console.WriteLine($"{undead.Count} undead:");
                        foreach (Monster monster in undead)
                        {
                            Console.WriteLine($"- {monster.Name}");
                        }
                    }

                    Console.WriteLine($"Tests: {tests}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new Exercise
            {
                Id = "3.9.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Is anyone down?",
                Prompt = """
                    Write a program with the party's health, `int[] health = [34, 0, 51, 0, 18];`. Ask whether anyone is down (has 0 health) twice: once with Count and a test, then `> 0`, and once with Any and the same test. Give each lambda its own counter, `countTests` and `anyTests`, that it adds 1 to each time it runs. Print both answers with their counts:

                    ```text
                    Count says True after 5 tests.
                    Any says True after 2 tests.
                    ```
                    """,
                ExpectedOutput = "Count says True after 5 tests.\nAny says True after 2 tests.",
                MustContain = [".Count(", ".Any(", "countTests++", "anyTests++"],
                MustNotContain = ["True after", "5 tests", "2 tests"],
                Hint = "It's the third example, with health instead of monsters: bool downByCount = health.Count(hp => { countTests++; return hp == 0; }) > 0;, and the same with Any and no > 0.",
                Solution = """
                    int[] health = [34, 0, 51, 0, 18];

                    int countTests = 0;
                    bool downByCount = health.Count(hp =>
                    {
                        countTests++;
                        return hp == 0;
                    }) > 0;

                    int anyTests = 0;
                    bool downByAny = health.Any(hp =>
                    {
                        anyTests++;
                        return hp == 0;
                    });

                    Console.WriteLine($"Count says {downByCount} after {countTests} tests.");
                    Console.WriteLine($"Any says {downByAny} after {anyTests} tests.");
                    """,
            },
            new Exercise
            {
                Id = "3.9.11.e4",
                Tier = ExerciseTier.Core,
                Title = "Prices by name",
                Prompt = """
                    The loot report looks up the price of every drop. Searching the item list with First for each drop starts from the top every time, so build a dictionary once instead. Write a program with this data:

                    ```
                    List<Item> items =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Healing draught", "Common", 8),
                        new Item("Iron dagger", "Common", 12),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Silver ring", "Rare", 30)
                    ];
                    string[] drops = ["Iron dagger", "Wolf pelt", "Wolf pelt", "Silver ring"];

                    record Item(string Name, string Rarity, int Price);
                    ```

                    Make `Dictionary<string, Item> byName` with ToDictionary, keyed by the item's name. Print each drop with its price, looked up in byName, then the total with Sum:

                    ```text
                    Iron dagger: 12 gold
                    Wolf pelt: 4 gold
                    Wolf pelt: 4 gold
                    Silver ring: 30 gold
                    Total: 50 gold
                    ```
                    """,
                ExpectedOutput = "Iron dagger: 12 gold\nWolf pelt: 4 gold\nWolf pelt: 4 gold\nSilver ring: 30 gold\nTotal: 50 gold",
                MustContain = [".ToDictionary(", "byName[", ".Sum("],
                MustNotContain = [".First(", ".FirstOrDefault(", "Total: 50"],
                Hint = "items.ToDictionary(item => item.Name) keys each item by its name. byName[drop].Price is the drop's price, and drops.Sum(drop => byName[drop].Price) adds them all up.",
                Solution = """
                    List<Item> items =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Healing draught", "Common", 8),
                        new Item("Iron dagger", "Common", 12),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Silver ring", "Rare", 30)
                    ];
                    string[] drops = ["Iron dagger", "Wolf pelt", "Wolf pelt", "Silver ring"];

                    Dictionary<string, Item> byName = items.ToDictionary(item => item.Name);

                    foreach (string drop in drops)
                    {
                        Console.WriteLine($"{drop}: {byName[drop].Price} gold");
                    }

                    Console.WriteLine($"Total: {drops.Sum(drop => byName[drop].Price)} gold");

                    record Item(string Name, string Rarity, int Price);
                    """,
            },
            new Exercise
            {
                Id = "3.9.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two walks, then one",
                Prompt = """
                    Without looking back, write a program with `string[] names = ["Ayla", "Bram", "Cole", "Dain", "Esk"];` and a counter, tests. Make a query, with Where and a statement lambda that counts its calls, of the names with exactly four letters. Print how many there are with Count() and the names with string.Join, both on one line, then the number of tests. Then set tests back to 0, materialise the query with ToList, and print the same line from the list, and the tests again:

                    ```text
                    Four-letter names: 4 (Ayla, Bram, Cole, Dain)
                    Walked twice: 10 tests
                    Four-letter names: 4 (Ayla, Bram, Cole, Dain)
                    Kept in a list: 5 tests
                    ```
                    """,
                ExpectedOutput = "Four-letter names: 4 (Ayla, Bram, Cole, Dain)\nWalked twice: 10 tests\nFour-letter names: 4 (Ayla, Bram, Cole, Dain)\nKept in a list: 5 tests",
                MustContain = [".Where(", ".Count()", ".ToList()", "tests = 0;"],
                MustNotContain = ["Ayla, Bram", "10 tests", "5 tests"],
                Hint = "Count() and string.Join each walk the query: 5 tests each. After tests = 0;, ToList walks it once more, and then the list's Count and string.Join don't test anything.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dain", "Esk"];
                    int tests = 0;

                    var fourLetters = names.Where(name =>
                    {
                        tests++;
                        return name.Length == 4;
                    });

                    Console.WriteLine($"Four-letter names: {fourLetters.Count()} ({string.Join(", ", fourLetters)})");
                    Console.WriteLine($"Walked twice: {tests} tests");

                    tests = 0;
                    List<string> kept = fourLetters.ToList();
                    Console.WriteLine($"Four-letter names: {kept.Count} ({string.Join(", ", kept)})");
                    Console.WriteLine($"Kept in a list: {tests} tests");
                    """,
            },
            new Exercise
            {
                Id = "3.9.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The guard's list",
                Prompt = """
                    The town guard hands you the banned goods as a `List<string>`, and this program checks the bag against it twice. It prints the right thing, but it has two traps: `Count(...) > 0` where Any would stop early, and Contains on a list, which searches the list from its start for every item. Keep the `banned` list as it is, and before the checks make `HashSet<string> bannedSet = new HashSet<string>(banned);`. Use bannedSet in both lambdas, and Any for the first check. It should still print:

                    ```text
                    The guard frowns at your bag.
                    Keep: Wolf pelt, Iron dagger, Silver ring
                    ```
                    """,
                StarterCode = """
                    List<string> loot = ["Wolf pelt", "Cursed idol", "Iron dagger", "Rat tail", "Silver ring", "Cursed idol"];
                    List<string> banned = ["Cursed idol", "Rat tail"];

                    if (loot.Count(item => banned.Contains(item)) > 0)
                    {
                        Console.WriteLine("The guard frowns at your bag.");
                    }

                    var keep = loot.Where(item => !banned.Contains(item));
                    Console.WriteLine($"Keep: {string.Join(", ", keep)}");
                    """,
                ExpectedOutput = "The guard frowns at your bag.\nKeep: Wolf pelt, Iron dagger, Silver ring",
                MustContain = ["new HashSet<string>(banned)", "bannedSet.Contains(", ".Any("],
                MustNotContain = ["banned.Contains(", "> 0", "Wolf pelt, Iron"],
                Hint = "new HashSet<string>(banned) copies the list into a set once (lesson 3.2.6). Then loot.Any(item => bannedSet.Contains(item)) asks the first question, and stops at the Cursed idol.",
                Solution = """
                    List<string> loot = ["Wolf pelt", "Cursed idol", "Iron dagger", "Rat tail", "Silver ring", "Cursed idol"];
                    List<string> banned = ["Cursed idol", "Rat tail"];
                    HashSet<string> bannedSet = new HashSet<string>(banned);

                    if (loot.Any(item => bannedSet.Contains(item)))
                    {
                        Console.WriteLine("The guard frowns at your bag.");
                    }

                    var keep = loot.Where(item => !bannedSet.Contains(item));
                    Console.WriteLine($"Keep: {string.Join(", ", keep)}");
                    """,
            },
            new Exercise
            {
                Id = "3.9.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Who gives what",
                Prompt = """
                    For each person in Ashford, the quest board shows the quests they give. A Where over the quests inside a loop over the people would test every quest for every person: 16 tests for 4 people and 4 quests. File the quests by giver once instead. Write a program with this data:

                    ```
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    ```

                    Make `ILookup<string, Quest> byGiver` with ToLookup, keyed by GiverId, with a statement lambda that adds 1 to a counter, keysRead, each time it reads a key. Then, for each person in order, print their name and the titles of their quests from `byGiver[person.Id]`, or `nothing yet` when there are none. Last, print the counter:

                    ```text
                    Maren the miller: Wolves at the mill
                    Old Tobin: A cart in the ditch
                    Sister Hale: Herbs for the healer, The drowned bell
                    Brother Ash: nothing yet
                    Quest keys read: 4
                    ```
                    """,
                ExpectedOutput = "Maren the miller: Wolves at the mill\nOld Tobin: A cart in the ditch\nSister Hale: Herbs for the healer, The drowned bell\nBrother Ash: nothing yet\nQuest keys read: 4",
                MustContain = [".ToLookup(", "keysRead++", "byGiver[person.Id]"],
                MustNotContain = [".Where(", "Sister Hale: Herbs", "read: 4"],
                Hint = "A lookup gives an empty sequence for a key it doesn't have, so Brother Ash needs no special search. Turn his titles into a list with Select and ToList, and check its Count before choosing what to print, so you walk them only once.",
                Solution = """
                    List<Person> people =
                    [
                        new Person("Z01-N01", "Maren the miller"),
                        new Person("Z01-N02", "Old Tobin"),
                        new Person("Z01-N03", "Sister Hale"),
                        new Person("Z01-N04", "Brother Ash")
                    ];

                    List<Quest> quests =
                    [
                        new Quest("Z01-Q001", "A cart in the ditch", "Z01-N02"),
                        new Quest("Z01-Q002", "Herbs for the healer", "Z01-N03"),
                        new Quest("Z01-Q004", "Wolves at the mill", "Z01-N01"),
                        new Quest("Z01-Q007", "The drowned bell", "Z01-N03")
                    ];

                    int keysRead = 0;
                    ILookup<string, Quest> byGiver = quests.ToLookup(quest =>
                    {
                        keysRead++;
                        return quest.GiverId;
                    });

                    foreach (Person person in people)
                    {
                        List<string> titles = byGiver[person.Id].Select(quest => quest.Title).ToList();
                        string given = titles.Count == 0 ? "nothing yet" : string.Join(", ", titles);
                        Console.WriteLine($"{person.Name}: {given}");
                    }

                    Console.WriteLine($"Quest keys read: {keysRead}");

                    record Person(string Id, string Name);
                    record Quest(string Id, string Title, string GiverId);
                    """,
            },
            new Exercise
            {
                Id = "3.9.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A loot sort with no wasted work",
                Prompt = """
                    After a long hunt, the hero sorts the bag: junk is thrown away, and the rest is valued. Write a program with this data:

                    ```
                    List<Item> items =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Rat tail", "Common", 1),
                        new Item("Iron dagger", "Common", 12),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Silver ring", "Rare", 30)
                    ];
                    string[] drops = ["Wolf pelt", "Rat tail", "Silver ring", "Wolf pelt", "Oak shield", "Rat tail"];
                    List<string> junk = ["Rat tail"];

                    record Item(string Name, string Rarity, int Price);
                    ```

                    Avoid every trap in this lesson:

                    1. Build `byName`, a dictionary of the items by name, with ToDictionary, and `junkSet`, a `HashSet<string>` made from junk.
                    2. Make one chain over the drops: a Where that keeps the drops not in junkSet, with a statement lambda that adds 1 to a counter, checks; a Select that turns each drop into its Item from byName; and ToList, into `List<Item> kept`.
                    3. Print the kept names with string.Join, then how many were kept and their total price, then the dearest, found with MaxBy and checked for null, and last the counter.

                    ```text
                    Kept: Wolf pelt, Silver ring, Wolf pelt, Oak shield
                    4 drops worth 56 gold
                    Dearest: Silver ring (30 gold)
                    Drops checked: 6
                    ```
                    """,
                ExpectedOutput = "Kept: Wolf pelt, Silver ring, Wolf pelt, Oak shield\n4 drops worth 56 gold\nDearest: Silver ring (30 gold)\nDrops checked: 6",
                MustContain = [".ToDictionary(", "HashSet<string>", ".ToList()", ".MaxBy(", "checks++"],
                MustNotContain = [".First(", "56", "Silver ring (30"],
                Hint = "Everything after the chain reads the list kept, so the Where's test runs once per drop: 6 times. MaxBy gives back an Item?, so keep it in an Item? and print it inside if (dearest is not null).",
                Solution = """
                    List<Item> items =
                    [
                        new Item("Wolf pelt", "Common", 4),
                        new Item("Rat tail", "Common", 1),
                        new Item("Iron dagger", "Common", 12),
                        new Item("Oak shield", "Uncommon", 18),
                        new Item("Silver ring", "Rare", 30)
                    ];
                    string[] drops = ["Wolf pelt", "Rat tail", "Silver ring", "Wolf pelt", "Oak shield", "Rat tail"];
                    List<string> junk = ["Rat tail"];

                    Dictionary<string, Item> byName = items.ToDictionary(item => item.Name);
                    HashSet<string> junkSet = new HashSet<string>(junk);

                    int checks = 0;
                    List<Item> kept = drops
                        .Where(drop =>
                        {
                            checks++;
                            return !junkSet.Contains(drop);
                        })
                        .Select(drop => byName[drop])
                        .ToList();

                    Console.WriteLine($"Kept: {string.Join(", ", kept.Select(item => item.Name))}");
                    Console.WriteLine($"{kept.Count} drops worth {kept.Sum(item => item.Price)} gold");

                    Item? dearest = kept.MaxBy(item => item.Price);
                    if (dearest is not null)
                    {
                        Console.WriteLine($"Dearest: {dearest.Name} ({dearest.Price} gold)");
                    }

                    Console.WriteLine($"Drops checked: {checks}");

                    record Item(string Name, string Rarity, int Price);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.11.d1",
                Prompt = """
                    To stop its query running twice, this program keeps the undead in a `List<Monster>`. It should print `3 undead: Ghoul, Grave knight, Bone archer`, but it doesn't compile: error **CS0266**, Cannot implicitly convert type 'System.Collections.Generic.IEnumerable<Monster>' to 'System.Collections.Generic.List<Monster>'. Fix the line that makes the list.
                    """,
                BrokenCode = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45)
                    ];

                    List<Monster> undead = bestiary.Where(m => m.Family == "Undead");
                    Console.WriteLine($"{undead.Count} undead: {string.Join(", ", undead.Select(m => m.Name))}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
                ExpectedOutput = "3 undead: Ghoul, Grave knight, Bone archer",
                Hint = "Changing the variable's type doesn't run the query. Where still gives back a lazy IEnumerable<Monster>; something has to walk it into a list.",
                Solution = """
                    List<Monster> bestiary =
                    [
                        new Monster("Wolf", "Beast", 2, 40),
                        new Monster("Ghoul", "Undead", 5, 75),
                        new Monster("Grave knight", "Undead", 9, 180),
                        new Monster("Bone archer", "Undead", 4, 45)
                    ];

                    List<Monster> undead = bestiary.Where(m => m.Family == "Undead").ToList();
                    Console.WriteLine($"{undead.Count} undead: {string.Join(", ", undead.Select(m => m.Name))}");

                    record Monster(string Name, string Family, int Level, int Health);
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.11.d2",
                Prompt = """
                    The guard should check each item once, and then the program should say what may pass:

                    ```text
                    The guard checks the Wolf pelt.
                    The guard checks the Cursed idol.
                    The guard checks the Iron dagger.
                    2 items may pass:
                    - Wolf pelt
                    - Iron dagger
                    ```

                    Instead the guard checks every item twice, and the lines come out mixed up. Fix it so the query runs once.
                    """,
                BrokenCode = """
                    string[] loot = ["Wolf pelt", "Cursed idol", "Iron dagger"];

                    var allowed = loot.Where(item =>
                    {
                        Console.WriteLine($"The guard checks the {item}.");
                        return item != "Cursed idol";
                    });

                    Console.WriteLine($"{allowed.Count()} items may pass:");
                    foreach (string passed in allowed)
                    {
                        Console.WriteLine($"- {passed}");
                    }
                    """,
                ExpectedOutput = "The guard checks the Wolf pelt.\nThe guard checks the Cursed idol.\nThe guard checks the Iron dagger.\n2 items may pass:\n- Wolf pelt\n- Iron dagger",
                Hint = "Count() walks the query and runs the guard's lambda for every item; the foreach walks it again. Materialise it once with ToList, and use the list's Count.",
                Solution = """
                    string[] loot = ["Wolf pelt", "Cursed idol", "Iron dagger"];

                    List<string> allowed = loot.Where(item =>
                    {
                        Console.WriteLine($"The guard checks the {item}.");
                        return item != "Cursed idol";
                    }).ToList();

                    Console.WriteLine($"{allowed.Count} items may pass:");
                    foreach (string passed in allowed)
                    {
                        Console.WriteLine($"- {passed}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is multiple enumeration?",
                null,
                ["Walking the same lazy query more than once, so all its work is done again each time", "Calling several LINQ methods one after another in a chain", "A foreach loop inside another foreach loop", "Counting a sequence's items with Count()"],
                0,
                "A lazy query keeps no results. Each walk, by foreach, string.Join, Count() or anything else, runs all of its lambdas again from the start."),
            new QuizQuestion(
                "hits holds 6 numbers. How many times does Where's test run in all?",
                """
                var big = hits.Where(hit => hit > 10);
                int count = big.Count();
                foreach (int hit in big)
                {
                    Console.WriteLine(hit);
                }
                """,
                ["12: six for Count() and six for the foreach", "6: the query remembers its answers after Count()", "7: six for Count() and one for the foreach", "0: Count() doesn't need to test anything"],
                0,
                "The query is walked twice, and each walk tests all six hits. `List<int> big = hits.Where(hit => hit > 10).ToList();` would test each hit once, and big.Count would read the list."),
            new QuizQuestion(
                "Which line asks whether any foe is still standing, and stops as soon as it knows?",
                null,
                ["foes.Any(f => f.Health > 0)", "foes.Count(f => f.Health > 0) > 0", "foes.Where(f => f.Health > 0).ToList().Count > 0", "foes.Sum(f => f.Health) > 0"],
                0,
                "Any stops at the first foe that passes. The other three walk every foe, and the third copies the standing ones into a list as well."),
            new QuizQuestion(
                "A report finds the giver of each of 2,000 quests with people.First(...) inside a foreach. What's the usual fix?",
                null,
                ["Build a dictionary of the people by id once, with ToDictionary, and look each giver up", "Call ToList on the people list before the loop", "Use FirstOrDefault instead of First", "Sort the people by id with OrderBy before the loop"],
                0,
                "First searches from the top of the list for every quest. A dictionary is built with one walk, and then each lookup goes straight to its entry. ToList, FirstOrDefault and a sort all leave the search inside the loop."),
            new QuizQuestion(
                "Why make a HashSet of the banned items before filtering the loot with them?",
                null,
                ["A HashSet's Contains goes straight to the answer through hash codes, while a list's Contains searches from its start each time", "A list can't be used inside a lambda", "A HashSet keeps the loot in order", "Where only works with a HashSet"],
                0,
                "The filter asks Contains once for every item of loot. On a list, each of those is a linear search; on a HashSet, each is a quick hash lookup (lesson 3.2.10)."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.11.c1", "What is multiple enumeration?", "Walking the same lazy query more than once. Each walk does all its work again, side effects included."),
            new RecapCard("3.9.11.c2", "How do you stop a query being run twice?", "Materialise it once with ToList or ToArray, and use the list or array after that."),
            new RecapCard("3.9.11.c3", "Count(test) > 0 or Any(test)?", "Any(test). It stops at the first item that passes, while Count has to test every item."),
            new RecapCard("3.9.11.c4", "How do you avoid searching one table inside a loop over another?", "Build a dictionary with ToDictionary, or a lookup with ToLookup, once before the loop, or join the two tables, and look each key up."),
        ],
    };

    private static LessonContent ProjectTheLootReport() => new()
    {
        LessonId = "3.9.12",
        Concept = """
            **What you'll build:** a loot report. After a week of hunting round Ashford, the hunter's ledger holds two master tables: the items Emberfall knows, each with an id, and the fights, each with its zone, its foe and the ids of what it dropped. The player types a command, and the report answers it with this unit's queries: how many of each item were found, the loot of one rarity, the gold each zone gave, what's still to find, and the fights a page at a time. SelectMany and Join turn the fights into one list of items, ToDictionary finds an item by its id, CountBy and AggregateBy count and add up, ToLookup and Distinct sort out rarities, Except finds what's missing, Index and Chunk make numbered pages, and an extension method of your own, ToSentence, turns names into a list that reads like English.

            **The tables.** Seven items, and eight fights in the order they happened:

            ```
            List<Item> items =
            [
                new Item("I01", "Wolf pelt", "Common", 4),
                new Item("I02", "Healing draught", "Common", 8),
                new Item("I03", "Iron dagger", "Common", 12),
                new Item("I04", "Oak shield", "Uncommon", 18),
                new Item("I05", "Bone charm", "Uncommon", 15),
                new Item("I06", "Silver ring", "Rare", 30),
                new Item("I07", "Ember amulet", "Epic", 120)
            ];

            List<Fight> fights =
            [
                new Fight("Ashford", "Wolf", ["I01"]),
                new Fight("Ashford", "Bandit", ["I03", "I02"]),
                new Fight("Ashford", "Wolf", ["I01", "I01"]),
                new Fight("Greywatch", "Ghoul", ["I05"]),
                new Fight("Ashford", "Rat swarm", []),
                new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                new Fight("Mirefen", "Bog wisp", []),
                new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
            ];

            record Item(string Id, string Name, string Rarity, int Price);
            record Fight(string Zone, string Foe, string[] Drops);
            ```

            **The commands:**

            - `loot` shows how many of each item were found, most first, and items found as often by name.
            - `rarity NAME` shows the names of the loot of one rarity. Capitals don't matter.
            - `zones` shows the gold each zone's loot is worth, with the zones in order of their names.
            - `missing` shows the items in the table that no fight dropped.
            - `page N` shows the fights, three to a page, each with its number in the ledger.
            - `done` closes the ledger. Anything else gets a line saying what to try.

            **A sample run.** The report starts with one line about the whole ledger. Then, if the player types `loot`, `rarity common`, `RARITY rare`, `rarity epic`, `zones`, `missing`, `page 3`, `page 9`, `dance` and `done`, it prints:

            ```text
            8 fights, 10 drops worth 115 gold.
            Command?
            3 x Bone charm (Uncommon, 15 gold)
            3 x Wolf pelt (Common, 4 gold)
            2 x Healing draught (Common, 8 gold)
            1 x Iron dagger (Common, 12 gold)
            1 x Silver ring (Rare, 30 gold)
            Command?
            Loot of rarity common: Healing draught, Iron dagger and Wolf pelt.
            Command?
            Loot of rarity rare: Silver ring.
            Command?
            Loot of rarity epic: nothing.
            Command?
            Ashford: 32 gold
            Greywatch: 60 gold
            Mirefen: 23 gold
            Command?
            Still to find: Ember amulet and Oak shield.
            Command?
            Page 3 of 3:
            7. Mirefen: Bog wisp dropped nothing.
            8. Mirefen: Marsh hag dropped Healing draught and Bone charm.
            Command?
            Pages run from 1 to 3.
            Command?
            Try loot, rarity NAME, zones, missing, page N or done.
            Command?
            You close the ledger.
            ```

            **The pieces:**

            - The records `Item` and `Fight`, and the two tables.
            - `itemsById`, a dictionary made with ToDictionary; `found`, every drop as an Item, made with SelectMany, Join and ToList; `byRarity`, a lookup made with ToLookup; and `pages`, made with Index, Chunk and ToList. Each is made once, at the start.
            - Describe, which gives back an item's line, and the extension method ToSentence, in a static class of its own.
            - A method for each command: ShowLoot, ShowMissing, ShowRarity, ShowZones and ShowPage, each built round one or two LINQ calls.
            - Run, which reads one command, and the command loop.

            **The plan:**

            1. The master tables.
            2. Every drop, and the summary line.
            3. Counting the loot.
            4. A sentence of names, and what's still to find.
            5. Rarities.
            6. Gold by zone.
            7. Pages.
            8. Reading commands.
            9. The player's commands.

            Steps 1 to 8 test the program with a few lines after the setup, which each step replaces. From step 4, the last of those lines call each method written in the steps before once more, so none of them sits unused. Step 9 swaps the test lines for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the outside in.** Start from the sample run, and for each line ask which query makes it. `3 x Bone charm (Uncommon, 15 gold)` needs a count for each item: CountBy. `Ashford: 32 gold` needs a total for each zone: AggregateBy. `Loot of rarity epic: nothing.` needs a search by a key that can come back empty without stopping the program: a lookup, whose missing keys give an empty sequence. `4. Greywatch: Ghoul dropped Bone charm.` on page 2 needs each fight's number in the whole ledger, so Index comes before Chunk.

            **Make the tables once.** itemsById, found, byRarity and pages are used again and again, so each is made once, at the start: ToDictionary, ToList and ToLookup run there and then, and keep what they found. Without the ToList on found, every command would flatten and join the fights all over again. Each command's own query, such as the Except in ShowMissing, runs once, when it's walked.

            **Sort what has no order.** CountBy and AggregateBy don't promise an order for their pairs, and Distinct and Except don't promise one for their items. So every one of them is sorted before it's printed, with StringComparer.Ordinal for names, and the report prints the same thing on every run. SelectMany, Join, Index and Chunk keep the order of the ledger, so the pages need no sorting.

            **Test the edges.** Each step's tests try more than the easy path: a sentence of no words and of one, a list where everything was found, a rarity in capitals and one that was never found, zones whose fights dropped nothing, page 0 and a page past the end, a command with a word missing, and a command the report doesn't know.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller ledger: the herb satchel",
                """
                List<Herb> herbs =
                [
                    new Herb("H1", "Mint", 2),
                    new Herb("H2", "Moonwort", 9),
                    new Herb("H3", "Sage", 3),
                    new Herb("H4", "Bloodroot", 12)
                ];

                List<Trip> trips =
                [
                    new Trip("Monday", ["H1", "H3", "H1"]),
                    new Trip("Tuesday", []),
                    new Trip("Wednesday", ["H3", "H1"])
                ];

                List<Herb> picked = trips
                    .SelectMany(trip => trip.Picked)
                    .Join(herbs, id => id, herb => herb.Id, (id, herb) => herb)
                    .ToList();

                Console.WriteLine($"{trips.Count} trips, {picked.Count} herbs worth {picked.Sum(herb => herb.Price)} gold.");

                var counts = picked
                    .CountBy(herb => herb.Name)
                    .OrderByDescending(pair => pair.Value)
                    .ThenBy(pair => pair.Key, StringComparer.Ordinal);
                foreach (var (name, count) in counts)
                {
                    Console.WriteLine($"{name}: {count}");
                }

                IEnumerable<string> notYet = herbs.Except(picked).Select(herb => herb.Name).Order(StringComparer.Ordinal);
                Console.WriteLine($"Not picked yet: {string.Join(", ", notYet)}");

                record Herb(string Id, string Name, int Price);
                record Trip(string Day, string[] Picked);
                """,
                """
                This prints:

                ```text
                3 trips, 5 herbs worth 12 gold.
                Mint: 3
                Sage: 2
                Not picked yet: Bloodroot, Moonwort
                ```

                The shape of steps 2, 3 and 4, for a herbalist's satchel. SelectMany flattens the three trips' lists of ids into one sequence of five ids, the empty Tuesday adding nothing, and Join swaps each id for its Herb from the table. ToList keeps the result, because it's walked three times: for the summary, the counts and the Except. CountBy counts each herb's name, and the pairs are sorted, most first and then by name, because CountBy promises no order. Except keeps the herbs of the table that aren't in picked: records compare by value, so a Mint in picked matches the Mint in the table.

                **Try this:** add a fourth trip, `new Trip("Thursday", ["H2"])`, and work out the new summary line and what's left to pick before you run it.
                """),
            new WorkedExample(
                "A smaller report: the trader's week",
                """
                List<Sale> sales =
                [
                    new Sale("Monday", "Rope", 2),
                    new Sale("Tuesday", "Lantern", 8),
                    new Sale("Monday", "Torch", 1),
                    new Sale("Thursday", "Rope", 2),
                    new Sale("Tuesday", "Rope", 2)
                ];

                ILookup<string, Sale> byDay = sales.ToLookup(sale => sale.Day, StringComparer.OrdinalIgnoreCase);
                ShowDay("monday");
                ShowDay("Wednesday");

                var goldByDay = sales
                    .AggregateBy(sale => sale.Day, 0, (sum, sale) => sum + sale.Price)
                    .OrderByDescending(pair => pair.Value)
                    .ThenBy(pair => pair.Key, StringComparer.Ordinal);
                foreach (var (day, gold) in goldByDay)
                {
                    Console.WriteLine($"{day}: {gold} gold");
                }

                void ShowDay(string day)
                {
                    if (!byDay.Contains(day))
                    {
                        Console.WriteLine($"Nothing sold on {day}.");
                        return;
                    }

                    IEnumerable<string> goods = byDay[day].Select(sale => sale.Goods).Distinct().Order(StringComparer.Ordinal);
                    Console.WriteLine($"Sold on {day}: {string.Join(", ", goods)}");
                }

                record Sale(string Day, string Goods, int Price);
                """,
                """
                This prints:

                ```text
                Sold on monday: Rope, Torch
                Nothing sold on Wednesday.
                Tuesday: 10 gold
                Monday: 3 gold
                Thursday: 2 gold
                ```

                The shape of steps 5 and 6, for a trader's week. ToLookup files the sales by day once, at the start, with OrdinalIgnoreCase, so `monday` finds Monday's sales. Contains asks whether a day has any sales at all; without that check, `byDay["Wednesday"]` would simply give an empty sequence, never an exception. Distinct keeps each kind of goods once, and Order sorts what's left, because Distinct promises no order. AggregateBy adds up each day's gold from a seed of 0, and the pairs are sorted, richest day first.

                **Try this:** take out the Contains check and run it again. Wednesday's line now ends straight after the colon, with no goods and no exception. Which reads better to a player?
                """),
            new WorkedExample(
                "A smaller log: the journal pages",
                """
                const int PageSize = 2;

                List<string> journal =
                [
                    "Left Ashford at dawn.",
                    "Crossed the mill bridge.",
                    "Wolves at dusk.",
                    "Slept by the old wall.",
                    "Found the drowned bell."
                ];
                var pages = journal.Index().Chunk(PageSize).ToList();

                string[] script = ["page 3", "PAGE 1", "page 4", "read"];
                foreach (string line in script)
                {
                    Console.WriteLine($"> {line}");
                    Run(line);
                }

                void Run(string command)
                {
                    switch (command.ToLower().Split(' '))
                    {
                        case ["page", string number] when int.TryParse(number, out int page) && page >= 1 && page <= pages.Count:
                            foreach (var (index, entry) in pages[page - 1])
                            {
                                Console.WriteLine($"{index + 1}. {entry}");
                            }

                            break;
                        default:
                            Console.WriteLine($"Try page 1 to page {pages.Count}.");
                            break;
                    }
                }
                """,
                """
                This prints:

                ```text
                > page 3
                5. Found the drowned bell.
                > PAGE 1
                1. Left Ashford at dawn.
                2. Crossed the mill bridge.
                > page 4
                Try page 1 to page 3.
                > read
                Try page 1 to page 3.
                ```

                The shape of steps 7 and 8, for a travel journal. Index pairs each entry with its position, counted from 0, and Chunk cuts those pairs into pages of two, so the last page holds the one entry left. Because Index ran first, each entry keeps its number in the whole journal: page 3 starts at entry 5, not at 1. Run lower-cases the command and splits it into words, and a switch with list patterns (lesson 2.17.6) matches the shape: exactly `page` and one more word, and a when clause (lesson 2.17.7) that checks the word is a page number that exists. Everything else falls through to default.

                **Try this:** change PageSize to 3, and work out what `page 2` prints before you run it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] drops = ["Wolf pelt", "Bone charm", "Wolf pelt", "Silver ring", "Wolf pelt"];
                var counts = drops
                    .CountBy(name => name)
                    .OrderByDescending(pair => pair.Value)
                    .ThenBy(pair => pair.Key, StringComparer.Ordinal);
                foreach (var (name, count) in counts)
                {
                    Console.WriteLine($"{count} x {name}");
                }
                """,
                "What does this print?",
                ["3 x Wolf pelt, then 1 x Bone charm, then 1 x Silver ring", "1 x Bone charm, then 1 x Silver ring, then 3 x Wolf pelt", "3 x Wolf pelt, then 1 x Silver ring, then 1 x Bone charm", "1 x Wolf pelt five times, once for each drop"],
                0,
                "CountBy makes one pair for each name: Wolf pelt 3, Bone charm 1, Silver ring 1. The sort puts the biggest count first, and ThenBy puts the two names counted once in order: Bone charm before Silver ring."),
            new PredictQuestion(
                """
                List<Item> found = [new Item("Wolf pelt", "Common"), new Item("Silver ring", "Rare")];
                ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity);

                Console.WriteLine(byRarity["Epic"].Count());
                Console.WriteLine(byRarity["rare"].Count());

                record Item(string Name, string Rarity);
                """,
                "What does this print?",
                ["0, then 0", "0, then 1", "It stops with a KeyNotFoundException", "It doesn't compile: a lookup has no [ ]"],
                0,
                "A lookup gives an empty sequence for a key it doesn't have, so Epic counts 0. This lookup was made without a comparer, so \"rare\" isn't the same key as \"Rare\", and it counts 0 too. The report passes StringComparer.OrdinalIgnoreCase for that reason."),
            new PredictQuestion(
                """
                string[] foes = ["Wolf", "Bandit", "Ghoul", "Bog wisp", "Marsh hag"];
                var pages = foes.Index().Chunk(2).ToList();

                Console.WriteLine(pages.Count);
                foreach (var (index, foe) in pages[2])
                {
                    Console.WriteLine($"{index + 1}. {foe}");
                }
                """,
                "What does this print?",
                ["3, then 5. Marsh hag", "3, then 1. Marsh hag", "2, then nothing more", "It stops: the last page has only one foe"],
                0,
                "Chunk(2) cuts five foes into pages of 2, 2 and 1, so there are 3 pages, and pages[2] is the last. Index ran before Chunk, so Marsh hag keeps her index of 4, and 4 + 1 is 5."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.9.12.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the master tables",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The loot report` and has:

                    - two records, `Item(string Id, string Name, string Rarity, int Price)` and `Fight(string Zone, string Foe, string[] Drops)`, where Drops holds the ids of the items a fight dropped;
                    - `items` and `fights`, two lists holding these rows, in this order:

                    ```
                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];
                    ```

                    - `itemsById`, a `Dictionary<string, Item>` made from the items with ToDictionary, keyed by each item's Id;
                    - a method `string Describe(Item item)` that gives back an item's line, such as `Wolf pelt (Common, 4 gold)`.

                    Test it with these lines:

                    ```
                    Console.WriteLine(Describe(itemsById["I06"]));
                    Console.WriteLine(Describe(itemsById["I01"]));
                    Console.WriteLine($"{items.Count} items, {fights.Count} fights. The bandit dropped {string.Join(" and ", fights[1].Drops)}.");
                    ```

                    It should print:

                    ```text
                    Silver ring (Rare, 30 gold)
                    Wolf pelt (Common, 4 gold)
                    7 items, 8 fights. The bandit dropped I03 and I02.
                    ```
                    """,
                ExpectedOutput = "Silver ring (Rare, 30 gold)\nWolf pelt (Common, 4 gold)\n7 items, 8 fights. The bandit dropped I03 and I02.",
                MustContain = ["// The loot report", "record Item(string Id, string Name, string Rarity, int Price)", "record Fight(string Zone, string Foe, string[] Drops)", "Dictionary<string, Item> itemsById", ".ToDictionary(", "string Describe(Item item)"],
                MustNotContain = ["Silver ring (Rare", "7 items, 8 fights"],
                Hint = "ToDictionary takes a lambda that picks each item's key: items.ToDictionary(item => item.Id). A fight with no drops is new Fight(\"Ashford\", \"Rat swarm\", []): an empty collection expression makes an empty array.",
                Solution = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);

                    Console.WriteLine(Describe(itemsById["I06"]));
                    Console.WriteLine(Describe(itemsById["I01"]));
                    Console.WriteLine($"{items.Count} items, {fights.Count} fights. The bandit dropped {string.Join(" and ", fights[1].Drops)}.");

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);
                    """,
            },
            new Exercise
            {
                Id = "3.9.12.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: every drop",
                Prompt = """
                    Every fight holds a list of ids. Add `found`, a `List<Item>` of every drop as an Item, in the order they dropped: flatten the fights' Drops with SelectMany, then Join the ids to the items on the item's Id, keeping the item, and end with ToList. Put it straight after itemsById.

                    Then, after a blank line, print the summary line the report always starts with: how many fights, how many drops, and what they're worth, with found's Sum. It belongs to the report, so it stays in every step from now on.

                    Replace the test lines with these:

                    ```
                    Console.WriteLine(string.Join(", ", found.Take(4).Select(item => item.Name)));
                    Console.WriteLine(Describe(found[^1]));
                    ```

                    It should print:

                    ```text
                    8 fights, 10 drops worth 115 gold.
                    Wolf pelt, Iron dagger, Healing draught, Wolf pelt
                    Bone charm (Uncommon, 15 gold)
                    ```
                    """,
                StarterCode = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);

                    Console.WriteLine(Describe(itemsById["I06"]));
                    Console.WriteLine(Describe(itemsById["I01"]));
                    Console.WriteLine($"{items.Count} items, {fights.Count} fights. The bandit dropped {string.Join(" and ", fights[1].Drops)}.");

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);
                    """,
                ExpectedOutput = "8 fights, 10 drops worth 115 gold.\nWolf pelt, Iron dagger, Healing draught, Wolf pelt\nBone charm (Uncommon, 15 gold)",
                MustContain = ["List<Item> found", ".SelectMany(", ".Join(", ".ToList()", "found.Sum("],
                MustNotContain = ["115", "Wolf pelt, Iron dagger"],
                Hint = "One chain: fights.SelectMany(fight => fight.Drops) gives every id; .Join(items, id => id, item => item.Id, (id, item) => item) swaps each for its item. The summary is $\"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.\"",
                Solution = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    Console.WriteLine(string.Join(", ", found.Take(4).Select(item => item.Name)));
                    Console.WriteLine(Describe(found[^1]));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);
                    """,
            },
            new Exercise
            {
                Id = "3.9.12.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: counting the loot",
                Prompt = """
                    Add a method `void ShowLoot(IEnumerable<Item> loot)` that counts each item with CountBy. Records compare by value, so the item itself can be the key: `loot.CountBy(item => item)`. CountBy promises no order, so sort the pairs: most found first with OrderByDescending, and items found as often by name with ThenBy and StringComparer.Ordinal. Print each pair as its count, ` x ` and the item's Describe line.

                    Replace the test lines with these:

                    ```
                    ShowLoot(found);
                    ShowLoot(found.Take(2));
                    ```

                    It should print:

                    ```text
                    8 fights, 10 drops worth 115 gold.
                    3 x Bone charm (Uncommon, 15 gold)
                    3 x Wolf pelt (Common, 4 gold)
                    2 x Healing draught (Common, 8 gold)
                    1 x Iron dagger (Common, 12 gold)
                    1 x Silver ring (Rare, 30 gold)
                    1 x Iron dagger (Common, 12 gold)
                    1 x Wolf pelt (Common, 4 gold)
                    ```
                    """,
                StarterCode = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    Console.WriteLine(string.Join(", ", found.Take(4).Select(item => item.Name)));
                    Console.WriteLine(Describe(found[^1]));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);
                    """,
                ExpectedOutput = "8 fights, 10 drops worth 115 gold.\n3 x Bone charm (Uncommon, 15 gold)\n3 x Wolf pelt (Common, 4 gold)\n2 x Healing draught (Common, 8 gold)\n1 x Iron dagger (Common, 12 gold)\n1 x Silver ring (Rare, 30 gold)\n1 x Iron dagger (Common, 12 gold)\n1 x Wolf pelt (Common, 4 gold)",
                MustContain = ["void ShowLoot(IEnumerable<Item> loot)", ".CountBy(", ".OrderByDescending(", ".ThenBy(", "StringComparer.Ordinal"],
                MustNotContain = ["3 x Bone charm", "2 x Healing"],
                Hint = "Each pair has the item as its Key and the count as its Value, so sort with pair => pair.Value, then pair => pair.Key.Name. foreach (var (item, count) in counts) unpacks each pair.",
                Solution = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    ShowLoot(found);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);
                    """,
            },
            new Exercise
            {
                Id = "3.9.12.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: a sentence of names",
                Prompt = """
                    Lists read better as English: `Wolf pelt, Iron dagger and Healing draught`. Write your own LINQ method for it: a static class `SentenceExtensions`, after the records, with an extension method `public static string ToSentence(this IEnumerable<string> words)`. It materialises the words with ToList, then gives back `nothing` for no words, the word itself for one, and otherwise every word but the last joined with `, `, then ` and ` and the last word. A switch expression on the list's Count fits it well.

                    Then add a method `void ShowMissing(IEnumerable<Item> loot)` that prints `Still to find: ` and the names of the items in the table that aren't in loot, found with Except, sorted with `Order(StringComparer.Ordinal)` because Except promises no order, as a sentence, and a full stop.

                    Replace the test lines with these. The last of them call the methods from earlier steps once each, so every method is still in use.

                    ```
                    string[] none = [];
                    Console.WriteLine(none.ToSentence());
                    Console.WriteLine(fights[0].Drops.Select(id => itemsById[id].Name).ToSentence());
                    Console.WriteLine(found.Take(3).Select(item => item.Name).ToSentence());
                    ShowMissing(found);
                    ShowMissing(items);
                    ShowLoot(found.Take(2));
                    ```

                    It should print:

                    ```text
                    8 fights, 10 drops worth 115 gold.
                    nothing
                    Wolf pelt
                    Wolf pelt, Iron dagger and Healing draught
                    Still to find: Ember amulet and Oak shield.
                    Still to find: nothing.
                    1 x Iron dagger (Common, 12 gold)
                    1 x Wolf pelt (Common, 4 gold)
                    ```
                    """,
                StarterCode = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    ShowLoot(found);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);
                    """,
                ExpectedOutput = "8 fights, 10 drops worth 115 gold.\nnothing\nWolf pelt\nWolf pelt, Iron dagger and Healing draught\nStill to find: Ember amulet and Oak shield.\nStill to find: nothing.\n1 x Iron dagger (Common, 12 gold)\n1 x Wolf pelt (Common, 4 gold)",
                MustContain = ["static class SentenceExtensions", "public static string ToSentence(this IEnumerable<string> words)", "void ShowMissing(IEnumerable<Item> loot)", ".Except(", ".Order(StringComparer.Ordinal)"],
                MustNotContain = ["Ember amulet and Oak shield", "Still to find: nothing"],
                Hint = "In ToSentence, list.Take(list.Count - 1) is every word but the last, and list[^1] is the last. In ShowMissing, items.Except(loot) works because records compare by value; then Select the names, Order them, and call ToSentence.",
                Solution = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    string[] none = [];
                    Console.WriteLine(none.ToSentence());
                    Console.WriteLine(fights[0].Drops.Select(id => itemsById[id].Name).ToSentence());
                    Console.WriteLine(found.Take(3).Select(item => item.Name).ToSentence());
                    ShowMissing(found);
                    ShowMissing(items);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.12.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: rarities",
                Prompt = """
                    Add `byRarity`, an `ILookup<string, Item>` made from found with ToLookup, keyed by Rarity, with StringComparer.OrdinalIgnoreCase so capitals don't matter. Put it straight after found.

                    Then add a method `void ShowRarity(string rarity)` that prints `Loot of rarity `, the rarity as it was typed, `: `, and the names of that rarity's loot as a sentence, with a full stop. The same item can drop many times, so keep each name once with Distinct, and sort with `Order(StringComparer.Ordinal)`. A rarity with no loot needs no check: a lookup gives an empty sequence for a key it doesn't have, and ToSentence turns that into `nothing`.

                    Replace the test lines with these. The last of them call the methods from earlier steps once each, so every method is still in use.

                    ```
                    ShowRarity("common");
                    ShowRarity("RARE");
                    ShowRarity("epic");
                    ShowMissing(found);
                    ShowLoot(found.Take(2));
                    ```

                    It should print:

                    ```text
                    8 fights, 10 drops worth 115 gold.
                    Loot of rarity common: Healing draught, Iron dagger and Wolf pelt.
                    Loot of rarity RARE: Silver ring.
                    Loot of rarity epic: nothing.
                    Still to find: Ember amulet and Oak shield.
                    1 x Iron dagger (Common, 12 gold)
                    1 x Wolf pelt (Common, 4 gold)
                    ```
                    """,
                StarterCode = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    string[] none = [];
                    Console.WriteLine(none.ToSentence());
                    Console.WriteLine(fights[0].Drops.Select(id => itemsById[id].Name).ToSentence());
                    Console.WriteLine(found.Take(3).Select(item => item.Name).ToSentence());
                    ShowMissing(found);
                    ShowMissing(items);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
                ExpectedOutput = "8 fights, 10 drops worth 115 gold.\nLoot of rarity common: Healing draught, Iron dagger and Wolf pelt.\nLoot of rarity RARE: Silver ring.\nLoot of rarity epic: nothing.\nStill to find: Ember amulet and Oak shield.\n1 x Iron dagger (Common, 12 gold)\n1 x Wolf pelt (Common, 4 gold)",
                MustContain = ["ILookup<string, Item> byRarity", ".ToLookup(", "StringComparer.OrdinalIgnoreCase", "void ShowRarity(string rarity)", ".Distinct()"],
                MustNotContain = ["Loot of rarity common:", "Healing draught, Iron dagger and"],
                Hint = "found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase) makes the lookup. byRarity[rarity] gives that rarity's items; then Select the names, Distinct, Order, and ToSentence.",
                Solution = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();
                    ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase);

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    ShowRarity("common");
                    ShowRarity("RARE");
                    ShowRarity("epic");
                    ShowMissing(found);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    void ShowRarity(string rarity)
                    {
                        IEnumerable<string> names = byRarity[rarity].Select(item => item.Name).Distinct().Order(StringComparer.Ordinal);
                        Console.WriteLine($"Loot of rarity {rarity}: {names.ToSentence()}.");
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.12.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: gold by zone",
                Prompt = """
                    Add a method `void ShowZones(IEnumerable<Fight> log)` that works out what each zone's loot is worth with AggregateBy: the key is the fight's Zone, the seed is 0, and each fight adds the prices of its drops, which itemsById can find from the ids. AggregateBy promises no order either, so sort the pairs by zone with `OrderBy(pair => pair.Key, StringComparer.Ordinal)`, and print each as the zone, `: `, its gold and ` gold`.

                    Replace the test lines with these. The last of them call the methods from earlier steps once each, so every method is still in use.

                    ```
                    ShowZones(fights);
                    ShowZones(fights.Where(fight => fight.Drops.Length == 0));
                    ShowRarity("uncommon");
                    ShowMissing(found);
                    ShowLoot(found.Take(2));
                    ```

                    It should print:

                    ```text
                    8 fights, 10 drops worth 115 gold.
                    Ashford: 32 gold
                    Greywatch: 60 gold
                    Mirefen: 23 gold
                    Ashford: 0 gold
                    Mirefen: 0 gold
                    Loot of rarity uncommon: Bone charm.
                    Still to find: Ember amulet and Oak shield.
                    1 x Iron dagger (Common, 12 gold)
                    1 x Wolf pelt (Common, 4 gold)
                    ```
                    """,
                StarterCode = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();
                    ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase);

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    ShowRarity("common");
                    ShowRarity("RARE");
                    ShowRarity("epic");
                    ShowMissing(found);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    void ShowRarity(string rarity)
                    {
                        IEnumerable<string> names = byRarity[rarity].Select(item => item.Name).Distinct().Order(StringComparer.Ordinal);
                        Console.WriteLine($"Loot of rarity {rarity}: {names.ToSentence()}.");
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
                ExpectedOutput = "8 fights, 10 drops worth 115 gold.\nAshford: 32 gold\nGreywatch: 60 gold\nMirefen: 23 gold\nAshford: 0 gold\nMirefen: 0 gold\nLoot of rarity uncommon: Bone charm.\nStill to find: Ember amulet and Oak shield.\n1 x Iron dagger (Common, 12 gold)\n1 x Wolf pelt (Common, 4 gold)",
                MustContain = ["void ShowZones(IEnumerable<Fight> log)", ".AggregateBy(", "OrderBy(pair => pair.Key, StringComparer.Ordinal)"],
                MustNotContain = ["Ashford: 32", "Greywatch: 60"],
                Hint = "The worth of one fight's drops is fight.Drops.Sum(id => itemsById[id].Price), and 0 for a fight that dropped nothing. So the accumulator lambda is (sum, fight) => sum + that.",
                Solution = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();
                    ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase);

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    ShowZones(fights);
                    ShowZones(fights.Where(fight => fight.Drops.Length == 0));
                    ShowRarity("uncommon");
                    ShowMissing(found);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    void ShowRarity(string rarity)
                    {
                        IEnumerable<string> names = byRarity[rarity].Select(item => item.Name).Distinct().Order(StringComparer.Ordinal);
                        Console.WriteLine($"Loot of rarity {rarity}: {names.ToSentence()}.");
                    }

                    void ShowZones(IEnumerable<Fight> log)
                    {
                        var goldByZone = log
                            .AggregateBy(fight => fight.Zone, 0, (sum, fight) => sum + fight.Drops.Sum(id => itemsById[id].Price))
                            .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                        foreach (var (zone, gold) in goldByZone)
                        {
                            Console.WriteLine($"{zone}: {gold} gold");
                        }
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.12.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Step 7: pages",
                Prompt = """
                    Add `const int PageSize = 3;` under the first comment, and `pages` straight after byRarity: the fights with their positions, from Index, cut into pages of PageSize with Chunk, and kept with ToList. Each page is then an array of (Index, Item) tuples.

                    Then add a method `void ShowPage(int page)`. For a page below 1 or past the last, it prints `Pages run from 1 to N.`, with the number of pages. Otherwise it prints `Page P of N:` and, for each fight on the page, its number in the ledger (its index plus 1), its zone, its foe, `dropped`, the names of its drops as a sentence, and a full stop.

                    Replace the test lines with these. The last of them call the methods from earlier steps once each, so every method is still in use.

                    ```
                    ShowPage(1);
                    ShowPage(3);
                    ShowPage(4);
                    ShowPage(0);
                    ShowZones(fights.Take(1));
                    ShowRarity("uncommon");
                    ShowMissing(found);
                    ShowLoot(found.Take(2));
                    ```

                    It should print:

                    ```text
                    8 fights, 10 drops worth 115 gold.
                    Page 1 of 3:
                    1. Ashford: Wolf dropped Wolf pelt.
                    2. Ashford: Bandit dropped Iron dagger and Healing draught.
                    3. Ashford: Wolf dropped Wolf pelt and Wolf pelt.
                    Page 3 of 3:
                    7. Mirefen: Bog wisp dropped nothing.
                    8. Mirefen: Marsh hag dropped Healing draught and Bone charm.
                    Pages run from 1 to 3.
                    Pages run from 1 to 3.
                    Ashford: 4 gold
                    Loot of rarity uncommon: Bone charm.
                    Still to find: Ember amulet and Oak shield.
                    1 x Iron dagger (Common, 12 gold)
                    1 x Wolf pelt (Common, 4 gold)
                    ```
                    """,
                StarterCode = """
                    // The loot report

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();
                    ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase);

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    ShowZones(fights);
                    ShowZones(fights.Where(fight => fight.Drops.Length == 0));
                    ShowRarity("uncommon");
                    ShowMissing(found);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    void ShowRarity(string rarity)
                    {
                        IEnumerable<string> names = byRarity[rarity].Select(item => item.Name).Distinct().Order(StringComparer.Ordinal);
                        Console.WriteLine($"Loot of rarity {rarity}: {names.ToSentence()}.");
                    }

                    void ShowZones(IEnumerable<Fight> log)
                    {
                        var goldByZone = log
                            .AggregateBy(fight => fight.Zone, 0, (sum, fight) => sum + fight.Drops.Sum(id => itemsById[id].Price))
                            .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                        foreach (var (zone, gold) in goldByZone)
                        {
                            Console.WriteLine($"{zone}: {gold} gold");
                        }
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
                ExpectedOutput = "8 fights, 10 drops worth 115 gold.\nPage 1 of 3:\n1. Ashford: Wolf dropped Wolf pelt.\n2. Ashford: Bandit dropped Iron dagger and Healing draught.\n3. Ashford: Wolf dropped Wolf pelt and Wolf pelt.\nPage 3 of 3:\n7. Mirefen: Bog wisp dropped nothing.\n8. Mirefen: Marsh hag dropped Healing draught and Bone charm.\nPages run from 1 to 3.\nPages run from 1 to 3.\nAshford: 4 gold\nLoot of rarity uncommon: Bone charm.\nStill to find: Ember amulet and Oak shield.\n1 x Iron dagger (Common, 12 gold)\n1 x Wolf pelt (Common, 4 gold)",
                MustContain = ["const int PageSize = 3;", ".Index()", ".Chunk(PageSize)", "void ShowPage(int page)"],
                MustNotContain = ["Page 1 of 3", "from 1 to 3"],
                Hint = "var pages = fights.Index().Chunk(PageSize).ToList(); gives a list, so pages.Count is the number of pages and pages[page - 1] is one page. foreach (var (index, fight) in pages[page - 1]) unpacks each tuple, and fight.Drops.Select(id => itemsById[id].Name).ToSentence() names the drops.",
                Solution = """
                    // The loot report

                    const int PageSize = 3;

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();
                    ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase);
                    var pages = fights.Index().Chunk(PageSize).ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    ShowPage(1);
                    ShowPage(3);
                    ShowPage(4);
                    ShowPage(0);
                    ShowZones(fights.Take(1));
                    ShowRarity("uncommon");
                    ShowMissing(found);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    void ShowRarity(string rarity)
                    {
                        IEnumerable<string> names = byRarity[rarity].Select(item => item.Name).Distinct().Order(StringComparer.Ordinal);
                        Console.WriteLine($"Loot of rarity {rarity}: {names.ToSentence()}.");
                    }

                    void ShowZones(IEnumerable<Fight> log)
                    {
                        var goldByZone = log
                            .AggregateBy(fight => fight.Zone, 0, (sum, fight) => sum + fight.Drops.Sum(id => itemsById[id].Price))
                            .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                        foreach (var (zone, gold) in goldByZone)
                        {
                            Console.WriteLine($"{zone}: {gold} gold");
                        }
                    }

                    void ShowPage(int page)
                    {
                        if (page < 1 || page > pages.Count)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages.Count}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages.Count}:");
                        foreach (var (index, fight) in pages[page - 1])
                        {
                            string dropped = fight.Drops.Select(id => itemsById[id].Name).ToSentence();
                            Console.WriteLine($"{index + 1}. {fight.Zone}: {fight.Foe} dropped {dropped}.");
                        }
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.12.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: reading commands",
                Prompt = """
                    Add a method `void Run(string command)`. It lower-cases the command and splits it into words at each space, and a switch statement with list patterns (lesson 2.17.6) matches the words:

                    - `["loot"]` shows the loot of found, `["zones"]` the gold of every fight, and `["missing"]` what found is missing;
                    - `["rarity", string rarity]` shows that rarity;
                    - `["page", string number]`, with a when clause that checks the number with int.TryParse, shows that page;
                    - anything else, the default, prints `Try loot, rarity NAME, zones, missing, page N or done.`

                    Replace the test lines with these:

                    ```
                    string[] script = ["LOOT", "rarity Rare", "rarity", "zones", "missing", "page 2", "page two", "sing"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }
                    ```

                    It should print:

                    ```text
                    8 fights, 10 drops worth 115 gold.
                    > LOOT
                    3 x Bone charm (Uncommon, 15 gold)
                    3 x Wolf pelt (Common, 4 gold)
                    2 x Healing draught (Common, 8 gold)
                    1 x Iron dagger (Common, 12 gold)
                    1 x Silver ring (Rare, 30 gold)
                    > rarity Rare
                    Loot of rarity rare: Silver ring.
                    > rarity
                    Try loot, rarity NAME, zones, missing, page N or done.
                    > zones
                    Ashford: 32 gold
                    Greywatch: 60 gold
                    Mirefen: 23 gold
                    > missing
                    Still to find: Ember amulet and Oak shield.
                    > page 2
                    Page 2 of 3:
                    4. Greywatch: Ghoul dropped Bone charm.
                    5. Ashford: Rat swarm dropped nothing.
                    6. Greywatch: Grave knight dropped Silver ring and Bone charm.
                    > page two
                    Try loot, rarity NAME, zones, missing, page N or done.
                    > sing
                    Try loot, rarity NAME, zones, missing, page N or done.
                    ```
                    """,
                StarterCode = """
                    // The loot report

                    const int PageSize = 3;

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();
                    ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase);
                    var pages = fights.Index().Chunk(PageSize).ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    ShowPage(1);
                    ShowPage(3);
                    ShowPage(4);
                    ShowPage(0);
                    ShowZones(fights.Take(1));
                    ShowRarity("uncommon");
                    ShowMissing(found);
                    ShowLoot(found.Take(2));

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    void ShowRarity(string rarity)
                    {
                        IEnumerable<string> names = byRarity[rarity].Select(item => item.Name).Distinct().Order(StringComparer.Ordinal);
                        Console.WriteLine($"Loot of rarity {rarity}: {names.ToSentence()}.");
                    }

                    void ShowZones(IEnumerable<Fight> log)
                    {
                        var goldByZone = log
                            .AggregateBy(fight => fight.Zone, 0, (sum, fight) => sum + fight.Drops.Sum(id => itemsById[id].Price))
                            .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                        foreach (var (zone, gold) in goldByZone)
                        {
                            Console.WriteLine($"{zone}: {gold} gold");
                        }
                    }

                    void ShowPage(int page)
                    {
                        if (page < 1 || page > pages.Count)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages.Count}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages.Count}:");
                        foreach (var (index, fight) in pages[page - 1])
                        {
                            string dropped = fight.Drops.Select(id => itemsById[id].Name).ToSentence();
                            Console.WriteLine($"{index + 1}. {fight.Zone}: {fight.Foe} dropped {dropped}.");
                        }
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
                ExpectedOutput = "8 fights, 10 drops worth 115 gold.\n> LOOT\n3 x Bone charm (Uncommon, 15 gold)\n3 x Wolf pelt (Common, 4 gold)\n2 x Healing draught (Common, 8 gold)\n1 x Iron dagger (Common, 12 gold)\n1 x Silver ring (Rare, 30 gold)\n> rarity Rare\nLoot of rarity rare: Silver ring.\n> rarity\nTry loot, rarity NAME, zones, missing, page N or done.\n> zones\nAshford: 32 gold\nGreywatch: 60 gold\nMirefen: 23 gold\n> missing\nStill to find: Ember amulet and Oak shield.\n> page 2\nPage 2 of 3:\n4. Greywatch: Ghoul dropped Bone charm.\n5. Ashford: Rat swarm dropped nothing.\n6. Greywatch: Grave knight dropped Silver ring and Bone charm.\n> page two\nTry loot, rarity NAME, zones, missing, page N or done.\n> sing\nTry loot, rarity NAME, zones, missing, page N or done.",
                MustContain = ["void Run(string command)", "switch (command.ToLower().Split(' '))", "case [\"rarity\", string rarity]:", " when int.TryParse(", "string[] script"],
                MustNotContain = ["Page 2 of 3", "Ashford: 32"],
                Hint = "Each case is a list pattern followed by its statements and a break. The page case reads: case [\"page\", string number] when int.TryParse(number, out int page): then ShowPage(page); and break;. A pattern with two elements only matches exactly two words, so a bare `rarity` falls through to default.",
                Solution = """
                    // The loot report

                    const int PageSize = 3;

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();
                    ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase);
                    var pages = fights.Index().Chunk(PageSize).ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    string[] script = ["LOOT", "rarity Rare", "rarity", "zones", "missing", "page 2", "page two", "sing"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    void ShowRarity(string rarity)
                    {
                        IEnumerable<string> names = byRarity[rarity].Select(item => item.Name).Distinct().Order(StringComparer.Ordinal);
                        Console.WriteLine($"Loot of rarity {rarity}: {names.ToSentence()}.");
                    }

                    void ShowZones(IEnumerable<Fight> log)
                    {
                        var goldByZone = log
                            .AggregateBy(fight => fight.Zone, 0, (sum, fight) => sum + fight.Drops.Sum(id => itemsById[id].Price))
                            .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                        foreach (var (zone, gold) in goldByZone)
                        {
                            Console.WriteLine($"{zone}: {gold} gold");
                        }
                    }

                    void ShowPage(int page)
                    {
                        if (page < 1 || page > pages.Count)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages.Count}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages.Count}:");
                        foreach (var (index, fight) in pages[page - 1])
                        {
                            string dropped = fight.Drops.Select(id => itemsById[id].Name).ToSentence();
                            Console.WriteLine($"{index + 1}. {fight.Zone}: {fight.Foe} dropped {dropped}.");
                        }
                    }

                    void Run(string command)
                    {
                        switch (command.ToLower().Split(' '))
                        {
                            case ["loot"]:
                                ShowLoot(found);
                                break;
                            case ["rarity", string rarity]:
                                ShowRarity(rarity);
                                break;
                            case ["zones"]:
                                ShowZones(fights);
                                break;
                            case ["missing"]:
                                ShowMissing(found);
                                break;
                            case ["page", string number] when int.TryParse(number, out int page):
                                ShowPage(page);
                                break;
                            default:
                                Console.WriteLine("Try loot, rarity NAME, zones, missing, page N or done.");
                                break;
                        }
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.9.12.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Step 9: the player's commands",
                Prompt = """
                    Replace the test lines with the player's commands. In a loop, print `Command?` and read a line, `done` if there's none. `done` leaves the loop; anything else goes to Run. After the loop, print `You close the ledger.`. With the player typing `loot`, `rarity common`, `RARITY rare`, `rarity epic`, `zones`, `missing`, `page 3`, `page 9`, `dance` and `done`, it prints:

                    ```text
                    8 fights, 10 drops worth 115 gold.
                    Command?
                    3 x Bone charm (Uncommon, 15 gold)
                    3 x Wolf pelt (Common, 4 gold)
                    2 x Healing draught (Common, 8 gold)
                    1 x Iron dagger (Common, 12 gold)
                    1 x Silver ring (Rare, 30 gold)
                    Command?
                    Loot of rarity common: Healing draught, Iron dagger and Wolf pelt.
                    Command?
                    Loot of rarity rare: Silver ring.
                    Command?
                    Loot of rarity epic: nothing.
                    Command?
                    Ashford: 32 gold
                    Greywatch: 60 gold
                    Mirefen: 23 gold
                    Command?
                    Still to find: Ember amulet and Oak shield.
                    Command?
                    Page 3 of 3:
                    7. Mirefen: Bog wisp dropped nothing.
                    8. Mirefen: Marsh hag dropped Healing draught and Bone charm.
                    Command?
                    Pages run from 1 to 3.
                    Command?
                    Try loot, rarity NAME, zones, missing, page N or done.
                    Command?
                    You close the ledger.
                    ```
                    """,
                StarterCode = """
                    // The loot report

                    const int PageSize = 3;

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();
                    ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase);
                    var pages = fights.Index().Chunk(PageSize).ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

                    string[] script = ["LOOT", "rarity Rare", "rarity", "zones", "missing", "page 2", "page two", "sing"];
                    foreach (string line in script)
                    {
                        Console.WriteLine($"> {line}");
                        Run(line);
                    }

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    void ShowRarity(string rarity)
                    {
                        IEnumerable<string> names = byRarity[rarity].Select(item => item.Name).Distinct().Order(StringComparer.Ordinal);
                        Console.WriteLine($"Loot of rarity {rarity}: {names.ToSentence()}.");
                    }

                    void ShowZones(IEnumerable<Fight> log)
                    {
                        var goldByZone = log
                            .AggregateBy(fight => fight.Zone, 0, (sum, fight) => sum + fight.Drops.Sum(id => itemsById[id].Price))
                            .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                        foreach (var (zone, gold) in goldByZone)
                        {
                            Console.WriteLine($"{zone}: {gold} gold");
                        }
                    }

                    void ShowPage(int page)
                    {
                        if (page < 1 || page > pages.Count)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages.Count}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages.Count}:");
                        foreach (var (index, fight) in pages[page - 1])
                        {
                            string dropped = fight.Drops.Select(id => itemsById[id].Name).ToSentence();
                            Console.WriteLine($"{index + 1}. {fight.Zone}: {fight.Foe} dropped {dropped}.");
                        }
                    }

                    void Run(string command)
                    {
                        switch (command.ToLower().Split(' '))
                        {
                            case ["loot"]:
                                ShowLoot(found);
                                break;
                            case ["rarity", string rarity]:
                                ShowRarity(rarity);
                                break;
                            case ["zones"]:
                                ShowZones(fights);
                                break;
                            case ["missing"]:
                                ShowMissing(found);
                                break;
                            case ["page", string number] when int.TryParse(number, out int page):
                                ShowPage(page);
                                break;
                            default:
                                Console.WriteLine("Try loot, rarity NAME, zones, missing, page N or done.");
                                break;
                        }
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
                ExpectedOutput = "8 fights, 10 drops worth 115 gold.\nCommand?\n3 x Bone charm (Uncommon, 15 gold)\n3 x Wolf pelt (Common, 4 gold)\n2 x Healing draught (Common, 8 gold)\n1 x Iron dagger (Common, 12 gold)\n1 x Silver ring (Rare, 30 gold)\nCommand?\nLoot of rarity common: Healing draught, Iron dagger and Wolf pelt.\nCommand?\nLoot of rarity rare: Silver ring.\nCommand?\nLoot of rarity epic: nothing.\nCommand?\nAshford: 32 gold\nGreywatch: 60 gold\nMirefen: 23 gold\nCommand?\nStill to find: Ember amulet and Oak shield.\nCommand?\nPage 3 of 3:\n7. Mirefen: Bog wisp dropped nothing.\n8. Mirefen: Marsh hag dropped Healing draught and Bone charm.\nCommand?\nPages run from 1 to 3.\nCommand?\nTry loot, rarity NAME, zones, missing, page N or done.\nCommand?\nYou close the ledger.",
                Input = ["loot", "rarity common", "RARITY rare", "rarity epic", "zones", "missing", "page 3", "page 9", "dance", "done"],
                MustContain = ["while (true)", "Console.ReadLine()", "Run(command)"],
                MustNotContain = ["string[] script", "from 1 to 3"],
                Hint = "The loop is the same shape as every command loop so far: print the prompt, read with ?? \"done\", break on done. Run already knows every command, and the summary line still comes first.",
                Solution = """
                    // The loot report

                    const int PageSize = 3;

                    List<Item> items =
                    [
                        new Item("I01", "Wolf pelt", "Common", 4),
                        new Item("I02", "Healing draught", "Common", 8),
                        new Item("I03", "Iron dagger", "Common", 12),
                        new Item("I04", "Oak shield", "Uncommon", 18),
                        new Item("I05", "Bone charm", "Uncommon", 15),
                        new Item("I06", "Silver ring", "Rare", 30),
                        new Item("I07", "Ember amulet", "Epic", 120)
                    ];

                    List<Fight> fights =
                    [
                        new Fight("Ashford", "Wolf", ["I01"]),
                        new Fight("Ashford", "Bandit", ["I03", "I02"]),
                        new Fight("Ashford", "Wolf", ["I01", "I01"]),
                        new Fight("Greywatch", "Ghoul", ["I05"]),
                        new Fight("Ashford", "Rat swarm", []),
                        new Fight("Greywatch", "Grave knight", ["I06", "I05"]),
                        new Fight("Mirefen", "Bog wisp", []),
                        new Fight("Mirefen", "Marsh hag", ["I02", "I05"])
                    ];

                    Dictionary<string, Item> itemsById = items.ToDictionary(item => item.Id);
                    List<Item> found = fights
                        .SelectMany(fight => fight.Drops)
                        .Join(items, id => id, item => item.Id, (id, item) => item)
                        .ToList();
                    ILookup<string, Item> byRarity = found.ToLookup(item => item.Rarity, StringComparer.OrdinalIgnoreCase);
                    var pages = fights.Index().Chunk(PageSize).ToList();

                    Console.WriteLine($"{fights.Count} fights, {found.Count} drops worth {found.Sum(item => item.Price)} gold.");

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

                    Console.WriteLine("You close the ledger.");

                    string Describe(Item item) => $"{item.Name} ({item.Rarity}, {item.Price} gold)";

                    void ShowLoot(IEnumerable<Item> loot)
                    {
                        var counts = loot
                            .CountBy(item => item)
                            .OrderByDescending(pair => pair.Value)
                            .ThenBy(pair => pair.Key.Name, StringComparer.Ordinal);
                        foreach (var (item, count) in counts)
                        {
                            Console.WriteLine($"{count} x {Describe(item)}");
                        }
                    }

                    void ShowMissing(IEnumerable<Item> loot)
                    {
                        IEnumerable<string> missing = items.Except(loot).Select(item => item.Name).Order(StringComparer.Ordinal);
                        Console.WriteLine($"Still to find: {missing.ToSentence()}.");
                    }

                    void ShowRarity(string rarity)
                    {
                        IEnumerable<string> names = byRarity[rarity].Select(item => item.Name).Distinct().Order(StringComparer.Ordinal);
                        Console.WriteLine($"Loot of rarity {rarity}: {names.ToSentence()}.");
                    }

                    void ShowZones(IEnumerable<Fight> log)
                    {
                        var goldByZone = log
                            .AggregateBy(fight => fight.Zone, 0, (sum, fight) => sum + fight.Drops.Sum(id => itemsById[id].Price))
                            .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                        foreach (var (zone, gold) in goldByZone)
                        {
                            Console.WriteLine($"{zone}: {gold} gold");
                        }
                    }

                    void ShowPage(int page)
                    {
                        if (page < 1 || page > pages.Count)
                        {
                            Console.WriteLine($"Pages run from 1 to {pages.Count}.");
                            return;
                        }

                        Console.WriteLine($"Page {page} of {pages.Count}:");
                        foreach (var (index, fight) in pages[page - 1])
                        {
                            string dropped = fight.Drops.Select(id => itemsById[id].Name).ToSentence();
                            Console.WriteLine($"{index + 1}. {fight.Zone}: {fight.Foe} dropped {dropped}.");
                        }
                    }

                    void Run(string command)
                    {
                        switch (command.ToLower().Split(' '))
                        {
                            case ["loot"]:
                                ShowLoot(found);
                                break;
                            case ["rarity", string rarity]:
                                ShowRarity(rarity);
                                break;
                            case ["zones"]:
                                ShowZones(fights);
                                break;
                            case ["missing"]:
                                ShowMissing(found);
                                break;
                            case ["page", string number] when int.TryParse(number, out int page):
                                ShowPage(page);
                                break;
                            default:
                                Console.WriteLine("Try loot, rarity NAME, zones, missing, page N or done.");
                                break;
                        }
                    }

                    record Item(string Id, string Name, string Rarity, int Price);
                    record Fight(string Zone, string Foe, string[] Drops);

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            return list.Count switch
                            {
                                0 => "nothing",
                                1 => list[0],
                                _ => $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}",
                            };
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.9.12.d1",
                Prompt = """
                    This program should print:

                    ```text
                    Wolf pelt and Bone charm
                    Wolf pelt
                    nothing
                    ```

                    It prints the first two lines, then stops with an ArgumentOutOfRangeException. Make ToSentence give back `nothing` when there are no words.
                    """,
                BrokenCode = """
                    string[] none = [];
                    string[] one = ["Wolf pelt"];
                    string[] two = ["Wolf pelt", "Bone charm"];

                    Console.WriteLine(two.ToSentence());
                    Console.WriteLine(one.ToSentence());
                    Console.WriteLine(none.ToSentence());

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            if (list.Count == 1)
                            {
                                return list[0];
                            }

                            return $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}";
                        }
                    }
                    """,
                ExpectedOutput = "Wolf pelt and Bone charm\nWolf pelt\nnothing",
                Hint = "With no words, list.Count - 1 is -1, and list[^1] asks for the item before the first. Check for an empty list before anything else, and give back \"nothing\" straight away.",
                Solution = """
                    string[] none = [];
                    string[] one = ["Wolf pelt"];
                    string[] two = ["Wolf pelt", "Bone charm"];

                    Console.WriteLine(two.ToSentence());
                    Console.WriteLine(one.ToSentence());
                    Console.WriteLine(none.ToSentence());

                    static class SentenceExtensions
                    {
                        public static string ToSentence(this IEnumerable<string> words)
                        {
                            List<string> list = words.ToList();
                            if (list.Count == 0)
                            {
                                return "nothing";
                            }

                            if (list.Count == 1)
                            {
                                return list[0];
                            }

                            return $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}";
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "3.9.12.d2",
                Prompt = """
                    This program should print each zone's gold:

                    ```text
                    Ashford: 32 gold
                    Greywatch: 45 gold
                    ```

                    It doesn't compile: error **CS1061**, 'KeyValuePair<string, int>' does not contain a definition for 'Zone'. Fix the loop.
                    """,
                BrokenCode = """
                    List<Fight> fights = [new Fight("Ashford", 20), new Fight("Greywatch", 45), new Fight("Ashford", 12)];

                    var goldByZone = fights
                        .AggregateBy(fight => fight.Zone, 0, (sum, fight) => sum + fight.Gold)
                        .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                    foreach (var pair in goldByZone)
                    {
                        Console.WriteLine($"{pair.Zone}: {pair.Gold} gold");
                    }

                    record Fight(string Zone, int Gold);
                    """,
                ExpectedOutput = "Ashford: 32 gold\nGreywatch: 45 gold",
                Hint = "AggregateBy gives back KeyValuePairs, not fights: the zone is the pair's Key and its total is the Value. Use those, or unpack each pair with var (zone, gold).",
                Solution = """
                    List<Fight> fights = [new Fight("Ashford", 20), new Fight("Greywatch", 45), new Fight("Ashford", 12)];

                    var goldByZone = fights
                        .AggregateBy(fight => fight.Zone, 0, (sum, fight) => sum + fight.Gold)
                        .OrderBy(pair => pair.Key, StringComparer.Ordinal);
                    foreach (var (zone, gold) in goldByZone)
                    {
                        Console.WriteLine($"{zone}: {gold} gold");
                    }

                    record Fight(string Zone, int Gold);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is found made once, at the start, with ToList?",
                null,
                ["Several commands walk it, so the SelectMany and the Join run once instead of on every walk", "Join can only be walked once", "So the fights list ends up in order", "CountBy only works on a List"],
                0,
                "A query does all its work again each time it's walked. ToList runs the flattening and the join there and then, and keeps the items, so loot, rarity and missing all reuse them."),
            new QuizQuestion(
                "Why does ShowLoot sort what CountBy gives back before printing it?",
                null,
                ["CountBy promises no order for its pairs, and the report must print the same thing every run", "CountBy gives the pairs back smallest count first", "foreach can't walk CountBy's pairs until they're sorted", "Sorting makes CountBy count faster"],
                0,
                "CountBy, like a dictionary, says nothing about the order of what it gives back. Sorting by count, then by name, makes the order part of the program, not luck."),
            new QuizQuestion(
                "When the player types rarity epic, why does the report print nothing instead of stopping?",
                null,
                ["A lookup gives an empty sequence for a key it doesn't have, and ToSentence turns an empty sequence into nothing", "ToLookup makes a key for every rarity in the item table", "byRarity[rarity] gives back null, and ToSentence checks for null", "The switch in Run catches the missing rarity"],
                0,
                "A dictionary stops with a KeyNotFoundException for a missing key. A lookup doesn't: a key with no items gives an empty sequence. No Epic item was found, so that's what epic gets."),
            new QuizQuestion(
                "Why is Index called before Chunk?",
                "var pages = fights.Index().Chunk(PageSize).ToList();",
                ["So each fight keeps its number in the whole ledger, and page 2 starts at fight 4", "Chunk only works on numbered items", "Without Index, Chunk would make one page", "So the pages come out sorted by zone"],
                0,
                "Index numbers the fights from 0 across the whole ledger, and Chunk then cuts those numbered pairs into pages. Index after Chunk would number the pages instead."),
            new QuizQuestion(
                "Why does ShowRarity call Distinct and then Order?",
                null,
                ["The same item can drop many times, and Distinct's result has no promised order, so it's sorted afterwards", "Order only works after Distinct", "Distinct sorts the names, and Order puts capitals first", "Without Distinct, the lookup stops the program"],
                0,
                "Three Bone charms dropped, but the line should name the Bone charm once. Microsoft calls Distinct's result unordered, so Order with StringComparer.Ordinal fixes the order the player sees."),
        ],
        RecapCards =
        [
            new RecapCard("3.9.12.c1", "How did the report turn the fights' lists of ids into one list of items?", "fights.SelectMany(fight => fight.Drops) flattened the ids, Join swapped each id for its item, and ToList kept the result for every command."),
            new RecapCard("3.9.12.c2", "How did loot count each item and put the counts in order?", "CountBy(item => item) counted each item, then OrderByDescending by the count and ThenBy by name, with StringComparer.Ordinal, because CountBy promises no order."),
            new RecapCard("3.9.12.c3", "How did zones work out the gold each zone gave?", "AggregateBy with the zone as key, a seed of 0 and (sum, fight) => sum + the fight's drops' prices, then sorted by the zone's name."),
            new RecapCard("3.9.12.c4", "How did the pages keep each fight's number in the whole ledger?", "fights.Index().Chunk(PageSize).ToList(): Index numbered the fights first, then Chunk cut the numbered fights into pages."),
        ],
    };
}
