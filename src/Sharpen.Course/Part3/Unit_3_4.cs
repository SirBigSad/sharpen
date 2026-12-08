namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 3.4, Collection interfaces and iterators: IEnumerable&lt;T&gt; and enumerators, which every sequence foreach can
/// walk implements; ICollection&lt;T&gt; and IList&lt;T&gt;; the read-only interfaces, for sharing a collection without
/// letting it be changed; iterators, with yield return and yield break; lazy sequences; collections of your own that
/// implement IEnumerable&lt;T&gt;; spreads and collection expressions with any sequence, and params collections; and
/// covariance and contravariance, ending with the dungeon, explored room by room. It's for someone who has finished Parts 1
/// and 2 and units 3.1 to 3.3, and uses no delegates, lambdas or LINQ, which come later in Part 3. Every program prints the
/// same thing on every run: sets and dictionaries are sorted, or looked up by key, before anything is printed.
/// </summary>
internal static class Unit_3_4
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        IEnumerableAnythingForeachCanWalk(),
        ICollectionAndIList(),
        ReadOnlyInterfaces(),
        YieldReturnMakingASequence(),
        LazySequences(),
        YourOwnCollectionWithAnIterator(),
        SpreadsWithAnySequence(),
        CovarianceAndContravariance(),
        ProjectTheDungeonRoomByRoom(),
    ];

    private static LessonContent IEnumerableAnythingForeachCanWalk() => new()
    {
        LessonId = "3.4.1",
        Concept = """
            Since unit 1.8, foreach has walked through arrays. In this Part it has walked lists, dictionaries, sets, queues, stacks and linked lists too, always with the same loop. That works because every one of them keeps the same promise, an interface called `IEnumerable<T>`: "you can have my items, of type T, one at a time". Anything that keeps it is a **sequence**: values that come one after another, which foreach can walk through. IEnumerable<T> is C#'s type for a sequence.

            **Why you'd want it.** A method that prints names, adds up gold or finds the strongest foe only needs to go through the items once. If its parameter is a `List<string>`, nobody can hand it an array, a set or a queue. If its parameter is `IEnumerable<string>`, they can hand it any sequence of strings at all, and the method works the same.

            Think of a book. Any book can be read a page at a time from the start, whichever shop it came from, and a reader doesn't care how it was printed. The book is the sequence.

            **One method, any sequence:**

            ```
            string[] party = ["Ayla", "Bram"];
            List<string> bag = ["rope", "torch", "bread"];

            PrintAll(party);
            PrintAll(bag);

            void PrintAll(IEnumerable<string> items)
            {
                foreach (string item in items)
                {
                    Console.WriteLine(item);
                }
            }
            ```

            ```text
            Ayla
            Bram
            rope
            torch
            bread
            ```

            **Piece by piece:**

            - `IEnumerable<string>` is a generic interface from System.Collections.Generic, one of the implicit usings, so it needs no using directive. To enumerate is to go through things one by one, and the I at the front marks an interface, as in IComparable<T> (lesson 2.13.8).
            - An array of strings and a List<string> both implement it, so both can be passed in. Each is upcast to the interface, as any object can be (lesson 2.10.4).
            - Inside, foreach walks the items exactly as before. The method doesn't know which kind of collection it was given, and doesn't need to.

            **Which collections are sequences.** Arrays, List<T>, HashSet<T>, the sorted collections, Queue<T>, Stack<T>, LinkedList<T>, and the immutable and frozen collections. A dictionary is a sequence of KeyValuePair<TKey, TValue> (lesson 3.2.4). A string is a sequence of chars: an `IEnumerable<char>`. PriorityQueue is the odd one out: it isn't a sequence, which is why foreach refused it in lesson 3.3.3.

            **Only walking.** IEnumerable<T> promises one thing: the items, one at a time. It doesn't promise a Count, an index or an Add, so you can't use them through an IEnumerable<T>, even when the object underneath is a list. The next lesson meets the interfaces that do promise them.

            **How foreach walks.** IEnumerable<T> has one method, GetEnumerator, which gives back an **enumerator**: the object that walks through a sequence one item at a time, remembering how far it has got. It's the bookmark in the book. Two members do the walking: `MoveNext()` moves on to the next item and gives back true, or false when there are none left, and `Current` is the item it's on. foreach is shorthand for using them, and you can use them yourself:

            ```
            List<string> bag = ["rope", "torch", "bread"];
            IEnumerable<string> items = bag;

            IEnumerator<string> walker = items.GetEnumerator();
            while (walker.MoveNext())
            {
                Console.WriteLine(walker.Current);
            }
            ```

            ```text
            rope
            torch
            bread
            ```

            - `items.GetEnumerator()` gives back a new enumerator, of type `IEnumerator<string>`. It starts just before the first item.
            - Each MoveNext steps on to the next item and gives back true. After the last item it gives back false, and the loop ends.
            - Current is the item the enumerator is on. It means nothing until MoveNext has given back true.

            You'll rarely write that loop, because foreach writes it for you and reads better. But it explains a lot. Changing a list inside its own foreach stops the program (lesson 3.1.7) because the enumerator checks the list's version each time MoveNext is called. And each enumerator keeps its own place, so two can walk the same list at once, like two readers with their own bookmarks in one book.

            **The rules:**

            1. IEnumerable<T> is the interface every sequence implements: arrays, lists, sets, queues, stacks, dictionaries, strings and more.
            2. A parameter of type IEnumerable<T> takes any sequence of T. Use it when a method only needs to go through the items.
            3. Through an IEnumerable<T> you can only walk the items: no Count, no index, no Add.
            4. GetEnumerator gives back an enumerator. MoveNext steps on and says whether there was another item; Current is that item.
            5. foreach does all of that for you.

            **Common mistakes:**

            - A parameter of type List<string> in a method that only reads. Passing it an array is **CS1503**: it can't convert a string[] to a List<string>.
            - `items[0]` on an IEnumerable<string>: **CS0021**, because indexing with [] can't be used on it. A sequence has no positions.
            - `items.Add("rope")` through an IEnumerable<string>: **CS1061**, because IEnumerable<string> has no Add.
            - Reading Current before the first MoveNext, or after MoveNext has given back false.
            - `IEnumerator<string> walker = names.GetEnumerator();` when names is a string[]. An array's own GetEnumerator gives back the older kind of enumerator, without the <T>, so this is **CS0266**. Call GetEnumerator through an IEnumerable<string> variable or parameter instead.
            """,
        UnderTheHood = """
            **What foreach becomes.** The compiler turns a foreach into the loop you wrote by hand: it calls GetEnumerator once, then MoveNext and Current until MoveNext gives back false. It also tidies the enumerator up when the loop ends, even when it ends early with break or return. IEnumerator<T> has a Dispose method for that, which unit 4.6 explains.

            **No interface needed.** foreach doesn't really insist on the interface: any type with a GetEnumerator method, whose result has MoveNext and Current, can be walked. List<T> uses that to go faster. Its own GetEnumerator gives back a small struct (lesson 2.11.3), so a foreach over a List<T> variable makes no object on the heap. Walk the same list through an IEnumerable<T> variable, and that struct is boxed (lesson 2.11.6) so it can be used as an IEnumerator<T>.

            **Arrays are special.** For a variable whose type is an array, foreach doesn't use an enumerator at all: the compiler writes a for loop over the indexes, which is the quickest way through an array.

            **The old interface.** Before generics, .NET had IEnumerable and IEnumerator without the <T>, in System.Collections, whose Current is an object. IEnumerable<T> is built on top of the old one, so every sequence is both. That's why an array's own GetEnumerator gives back the old kind, and lesson 3.4.6 meets it again.
            """,
        Examples =
        [
            new WorkedExample(
                "One method, four collections",
                """
                string[] party = ["Ayla", "Bram"];
                List<string> bag = ["rope", "torch"];
                Queue<string> line = new();
                line.Enqueue("Cole");
                line.Enqueue("Dara");
                SortedSet<string> fallen = ["Wolf", "Bandit"];

                PrintAll("Party", party);
                PrintAll("Bag", bag);
                PrintAll("Line", line);
                PrintAll("Fallen", fallen);

                void PrintAll(string title, IEnumerable<string> items)
                {
                    Console.WriteLine($"{title}:");
                    foreach (string item in items)
                    {
                        Console.WriteLine($"  {item}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Party:
                  Ayla
                  Bram
                Bag:
                  rope
                  torch
                Line:
                  Cole
                  Dara
                Fallen:
                  Bandit
                  Wolf
                ```

                Four different collections, one method. Each call upcasts its collection to IEnumerable<string>, and PrintAll walks it with foreach. Each collection walks in its own order: the array and the list front to back, the queue front to back, and the sorted set A to Z, which is why Bandit comes before Wolf.

                **Try this:** make a `Stack<string>` of your own, Push two items, and pass it to PrintAll. A stack walks from the top down, so the last item pushed is printed first.
                """),
            new WorkedExample(
                "foreach by hand",
                """
                List<string> quests = ["Wolves at the mill", "Herbs for the healer", "The lost ring"];
                IEnumerable<string> log = quests;

                IEnumerator<string> walker = log.GetEnumerator();
                int number = 1;
                while (walker.MoveNext())
                {
                    Console.WriteLine($"{number}. {walker.Current}");
                    number++;
                }

                Console.WriteLine($"Another quest? {walker.MoveNext()}");
                """,
                """
                This prints:

                ```text
                1. Wolves at the mill
                2. Herbs for the healer
                3. The lost ring
                Another quest? False
                ```

                `log` is the same list, seen as a sequence. GetEnumerator gives back a fresh enumerator, sitting just before the first quest. Each time round, MoveNext steps on and gives back true, and Current is the quest it's on. After the third quest, MoveNext gives back false and the loop ends. Asking again changes nothing: the enumerator has reached the end and stays there.

                **Try this:** add a fourth quest to the list before GetEnumerator is called. The loop prints it too, with no other change.
                """),
            new WorkedExample(
                "Two bookmarks at once",
                """
                string[] riders = ["Ayla", "Bram", "Cole"];
                List<string> horses = ["Ash", "Briar"];

                Pair(riders, horses);

                void Pair(IEnumerable<string> people, IEnumerable<string> mounts)
                {
                    IEnumerator<string> mount = mounts.GetEnumerator();
                    foreach (string person in people)
                    {
                        if (mount.MoveNext())
                        {
                            Console.WriteLine($"{person} rides {mount.Current}.");
                        }
                        else
                        {
                            Console.WriteLine($"{person} walks.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla rides Ash.
                Bram rides Briar.
                Cole walks.
                ```

                foreach can only walk one sequence at a time. Here the people are walked by foreach, and the horses by an enumerator the method holds itself: each rider asks it for one more horse with MoveNext. When there are no horses left, MoveNext gives back false, and the last rider walks. The method takes any two sequences, so an array and a list are no trouble.

                **Try this:** add a third horse, `"Clove"`, to the list. Now Cole rides too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [4, 6];
                List<int> more = [3];
                Console.WriteLine(Total(rolls) + Total(more));

                int Total(IEnumerable<int> numbers)
                {
                    int sum = 0;
                    foreach (int number in numbers)
                    {
                        sum += number;
                    }

                    return sum;
                }
                """,
                "What does this print?",
                ["13", "103", "10", "Error CS1503: a List<int> can't be passed as an IEnumerable<int>"],
                0,
                "Both an int[] and a List<int> are sequences of ints, so both can be passed in. The totals are 10 and 3, and adding two ints gives 13."),
            new PredictQuestion(
                """
                List<string> foes = ["rat", "wolf", "bear"];
                IEnumerable<string> sequence = foes;
                IEnumerator<string> walker = sequence.GetEnumerator();
                walker.MoveNext();
                walker.MoveNext();
                Console.WriteLine(walker.Current);
                """,
                "What does this print?",
                ["wolf", "rat", "bear", "Nothing: Current only works inside foreach"],
                0,
                "The enumerator starts before the first item. The first MoveNext steps onto rat, and the second onto wolf, so Current is wolf."),
            new PredictQuestion(
                """
                List<string> path = ["gate", "hall", "crypt"];
                IEnumerable<string> rooms = path;
                IEnumerator<string> first = rooms.GetEnumerator();
                IEnumerator<string> second = rooms.GetEnumerator();
                first.MoveNext();
                first.MoveNext();
                second.MoveNext();
                Console.WriteLine($"{first.Current} {second.Current}");
                """,
                "What does this print?",
                ["hall gate", "crypt crypt", "hall hall", "gate gate"],
                0,
                "Each call to GetEnumerator gives back a new enumerator with its own place. The first has moved twice, onto hall; the second once, onto gate."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.4.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Print any sequence",
                Prompt = """
                    Write a method `PrintAll` that takes an `IEnumerable<string>` and prints each item on its own line, after `- `. Call it with this array, then with this list:

                    ```
                    string[] party = ["Ayla", "Bram"];
                    List<string> bag = ["rope", "torch", "bread"];
                    ```

                    ```text
                    - Ayla
                    - Bram
                    - rope
                    - torch
                    - bread
                    ```
                    """,
                ExpectedOutput = "- Ayla\n- Bram\n- rope\n- torch\n- bread",
                MustContain = ["IEnumerable<string>", "foreach ("],
                MustNotContain = ["- Ayla", "- rope"],
                Hint = "void PrintAll(IEnumerable<string> items) takes any sequence of strings. Inside, a foreach prints $\"- {item}\". Call it twice, once with each collection.",
                Solution = """
                    string[] party = ["Ayla", "Bram"];
                    List<string> bag = ["rope", "torch", "bread"];

                    PrintAll(party);
                    PrintAll(bag);

                    void PrintAll(IEnumerable<string> items)
                    {
                        foreach (string item in items)
                        {
                            Console.WriteLine($"- {item}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Gold from anywhere",
                Prompt = """
                    Write a method `Total` that takes an `IEnumerable<int>` of coins and gives back their total. Use it on a chest, which is an array, and a purse, which is a list:

                    ```
                    int[] chest = [12, 30, 8];
                    List<int> purse = [5, 5];
                    ```

                    ```text
                    Chest: 50 gold
                    Purse: 10 gold
                    ```
                    """,
                ExpectedOutput = "Chest: 50 gold\nPurse: 10 gold",
                MustContain = ["IEnumerable<int>", "return "],
                MustNotContain = ["50", "Purse: 10"],
                Hint = "Start a running total at 0, add each coin in a foreach, and return it. The interpolation can call the method: $\"Chest: {Total(chest)} gold\".",
                Solution = """
                    int[] chest = [12, 30, 8];
                    List<int> purse = [5, 5];

                    Console.WriteLine($"Chest: {Total(chest)} gold");
                    Console.WriteLine($"Purse: {Total(purse)} gold");

                    int Total(IEnumerable<int> coins)
                    {
                        int sum = 0;
                        foreach (int coin in coins)
                        {
                            sum += coin;
                        }

                        return sum;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Let the array in",
                Prompt = """
                    This program doesn't compile: the call with the array is **CS1503**, because Roll only takes a List<string>. Roll only reads the names, so change just the type of its parameter, so that it takes any sequence of strings. It should print:

                    ```text
                    Party: Ayla, Bram, Cole
                    Reserves: Dara
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    List<string> reserves = ["Dara"];

                    Roll("Party", party);
                    Roll("Reserves", reserves);

                    void Roll(string title, List<string> names)
                    {
                        Console.WriteLine($"{title}: {string.Join(", ", names)}");
                    }
                    """,
                ExpectedOutput = "Party: Ayla, Bram, Cole\nReserves: Dara",
                MustContain = ["IEnumerable<string> names"],
                MustNotContain = ["List<string> names", "new List", "[.. party]"],
                Hint = "string.Join takes any sequence, and so can Roll. Swap List<string> for the interface every sequence of strings implements.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    List<string> reserves = ["Dara"];

                    Roll("Party", party);
                    Roll("Reserves", reserves);

                    void Roll(string title, IEnumerable<string> names)
                    {
                        Console.WriteLine($"{title}: {string.Join(", ", names)}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Walk it yourself",
                Prompt = """
                    Write a program that walks this list of rooms without foreach: get an enumerator through an `IEnumerable<string>` variable, and use MoveNext and Current in a while loop. Number the rooms from 1:

                    ```
                    List<string> rooms = ["gate", "hall", "crypt"];
                    ```

                    ```text
                    Room 1: gate
                    Room 2: hall
                    Room 3: crypt
                    ```
                    """,
                ExpectedOutput = "Room 1: gate\nRoom 2: hall\nRoom 3: crypt",
                MustContain = ["GetEnumerator()", ".MoveNext()", ".Current"],
                MustNotContain = ["foreach", "Room 1"],
                Hint = "IEnumerable<string> path = rooms; then IEnumerator<string> walker = path.GetEnumerator();. while (walker.MoveNext()) runs once for each room, and walker.Current is the room.",
                Solution = """
                    List<string> rooms = ["gate", "hall", "crypt"];
                    IEnumerable<string> path = rooms;

                    IEnumerator<string> walker = path.GetEnumerator();
                    int number = 1;
                    while (walker.MoveNext())
                    {
                        Console.WriteLine($"Room {number}: {walker.Current}");
                        number++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the longest name",
                Prompt = """
                    Without looking back, write a method `Longest` that takes an `IEnumerable<string>` and gives back its longest item; when two are equally long, keep the first. Use it on this array of heroes and this sorted set of foes:

                    ```
                    string[] heroes = ["Ayla", "Bramwell", "Cole"];
                    SortedSet<string> foes = ["Rat", "Grey wolf", "Bandit"];
                    ```

                    ```text
                    Longest hero: Bramwell
                    Longest foe: Grey wolf
                    ```
                    """,
                ExpectedOutput = "Longest hero: Bramwell\nLongest foe: Grey wolf",
                MustContain = ["IEnumerable<string>", "SortedSet<string>"],
                MustNotContain = ["Longest hero: Bramwell", "Longest foe: Grey"],
                Hint = "Keep the longest so far in a variable that starts as \"\". In a foreach, replace it when an item's Length is bigger, not bigger or equal, so the first of two equal ones stays.",
                Solution = """
                    string[] heroes = ["Ayla", "Bramwell", "Cole"];
                    SortedSet<string> foes = ["Rat", "Grey wolf", "Bandit"];

                    Console.WriteLine($"Longest hero: {Longest(heroes)}");
                    Console.WriteLine($"Longest foe: {Longest(foes)}");

                    string Longest(IEnumerable<string> names)
                    {
                        string longest = "";
                        foreach (string name in names)
                        {
                            if (name.Length > longest.Length)
                            {
                                longest = name;
                            }
                        }

                        return longest;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Reading the runes",
                Prompt = """
                    A string is a sequence of chars. Write a method `CountOf` that takes an `IEnumerable<char>` and a char, and gives back how many times the char appears. Count `a` and `b` in the spell, passing the string itself, then `r` in the array of runes:

                    ```
                    string spell = "abracadabra";
                    char[] runes = ['r', 'u', 'n', 'e', 'r'];
                    ```

                    ```text
                    a: 5
                    b: 2
                    r: 2
                    ```
                    """,
                ExpectedOutput = "a: 5\nb: 2\nr: 2",
                MustContain = ["IEnumerable<char>", "CountOf(spell, 'a')", "CountOf(runes, 'r')"],
                MustNotContain = ["ToCharArray", ": 5"],
                Hint = "int CountOf(IEnumerable<char> letters, char wanted): a foreach over the letters adds 1 to a count each time letter == wanted. A string and a char[] can both be passed in.",
                Solution = """
                    string spell = "abracadabra";
                    char[] runes = ['r', 'u', 'n', 'e', 'r'];

                    Console.WriteLine($"a: {CountOf(spell, 'a')}");
                    Console.WriteLine($"b: {CountOf(spell, 'b')}");
                    Console.WriteLine($"r: {CountOf(runes, 'r')}");

                    int CountOf(IEnumerable<char> letters, char wanted)
                    {
                        int count = 0;
                        foreach (char letter in letters)
                        {
                            if (letter == wanted)
                            {
                                count++;
                            }
                        }

                        return count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The trader's shelf and cart",
                Prompt = """
                    A dictionary is a sequence of KeyValuePairs. Write a method `PrintStock` that takes an `IEnumerable<KeyValuePair<string, int>>` and prints each item and how many there are, as `arrows x20`. Use it on the trader's shelf, a sorted dictionary, and then on her cart, a list of KeyValuePairs:

                    ```
                    SortedDictionary<string, int> shelf = new()
                    {
                        ["rope"] = 3,
                        ["arrows"] = 20,
                        ["bread"] = 6,
                    };
                    List<KeyValuePair<string, int>> cart = [new KeyValuePair<string, int>("lantern", 1)];
                    ```

                    ```text
                    arrows x20
                    bread x6
                    rope x3
                    lantern x1
                    ```
                    """,
                ExpectedOutput = "arrows x20\nbread x6\nrope x3\nlantern x1",
                MustContain = ["IEnumerable<KeyValuePair<string, int>>", "PrintStock(shelf)", "PrintStock(cart)"],
                MustNotContain = ["arrows x20", "x6"],
                Hint = "Each item of the sequence is a KeyValuePair<string, int>, with a Key and a Value (lesson 3.2.4). The sorted dictionary walks its keys A to Z.",
                Solution = """
                    SortedDictionary<string, int> shelf = new()
                    {
                        ["rope"] = 3,
                        ["arrows"] = 20,
                        ["bread"] = 6,
                    };
                    List<KeyValuePair<string, int>> cart = [new KeyValuePair<string, int>("lantern", 1)];

                    PrintStock(shelf);
                    PrintStock(cart);

                    void PrintStock(IEnumerable<KeyValuePair<string, int>> stock)
                    {
                        foreach (KeyValuePair<string, int> entry in stock)
                        {
                            Console.WriteLine($"{entry.Key} x{entry.Value}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Two scouts' reports",
                Prompt = """
                    Two scouts each list the camps they found by distance, nearest first. Write a method `Merge` that takes two `IEnumerable<int>` sequences, each already in order, and gives back a `List<int>` of every distance, nearest first. Walk both with an enumerator each: keep taking the smaller of the two Currents until both have run out. Don't sort.

                    ```
                    int[] north = [2, 5, 9];
                    List<int> south = [1, 5, 7, 12];
                    ```

                    ```text
                    Camps, nearest first: 1, 2, 5, 5, 7, 9, 12
                    ```
                    """,
                ExpectedOutput = "Camps, nearest first: 1, 2, 5, 5, 7, 9, 12",
                MustContain = ["IEnumerable<int>", "GetEnumerator()", ".MoveNext()", ".Current"],
                MustNotContain = ["Sort(", "1, 2, 5"],
                Hint = "Keep a bool for each enumerator, set from its first MoveNext: hasFirst = first.MoveNext(). While either is true, take from first when it has an item and either second has none or first.Current <= second.Current; otherwise take from second. After taking, call that enumerator's MoveNext again.",
                Solution = """
                    int[] north = [2, 5, 9];
                    List<int> south = [1, 5, 7, 12];

                    List<int> camps = Merge(north, south);
                    Console.WriteLine($"Camps, nearest first: {string.Join(", ", camps)}");

                    List<int> Merge(IEnumerable<int> one, IEnumerable<int> two)
                    {
                        IEnumerator<int> first = one.GetEnumerator();
                        IEnumerator<int> second = two.GetEnumerator();
                        bool hasFirst = first.MoveNext();
                        bool hasSecond = second.MoveNext();
                        List<int> merged = [];

                        while (hasFirst || hasSecond)
                        {
                            if (hasFirst && (!hasSecond || first.Current <= second.Current))
                            {
                                merged.Add(first.Current);
                                hasFirst = first.MoveNext();
                            }
                            else
                            {
                                merged.Add(second.Current);
                                hasSecond = second.MoveNext();
                            }
                        }

                        return merged;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.4.1.d1",
                Prompt = """
                    This program should print `Chest: 50 gold`, but it doesn't compile: error **CS1503** says it can't convert the int[] to a List<int>. Total only goes through the coins once, so fix the method rather than the array.
                    """,
                BrokenCode = """
                    int[] chest = [12, 30, 8];
                    Console.WriteLine($"Chest: {Total(chest)} gold");

                    int Total(List<int> coins)
                    {
                        int sum = 0;
                        foreach (int coin in coins)
                        {
                            sum += coin;
                        }

                        return sum;
                    }
                    """,
                ExpectedOutput = "Chest: 50 gold",
                Hint = "A method that only walks its items should ask for the interface every sequence implements, not for one kind of collection.",
                Solution = """
                    int[] chest = [12, 30, 8];
                    Console.WriteLine($"Chest: {Total(chest)} gold");

                    int Total(IEnumerable<int> coins)
                    {
                        int sum = 0;
                        foreach (int coin in coins)
                        {
                            sum += coin;
                        }

                        return sum;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a sequence in C#?",
                null,
                ["Values that come one after another, which foreach can walk; IEnumerable<T> is its type", "Any array, but not a list", "A collection that keeps its items sorted", "A collection you can read by index"],
                0,
                "A sequence only promises its items, one at a time. Arrays, lists, sets, queues, dictionaries and strings are all sequences."),
            new QuizQuestion(
                "Why give a method that only prints names an IEnumerable<string> parameter, rather than a List<string>?",
                null,
                ["So that any sequence of strings can be passed in: arrays, lists, sets, queues and more", "Because IEnumerable<string> is quicker to Add to", "Because a List<string> can't be walked with foreach", "So that the method can sort the names"],
                0,
                "Ask for the least the method needs. It only walks the names, and every sequence of strings can be walked."),
            new QuizQuestion(
                "What does an enumerator's MoveNext give back?",
                null,
                ["true when it has moved onto another item, false when there are none left", "The next item", "How many items are left", "Nothing: it only moves"],
                0,
                "MoveNext steps on and says whether it found an item. The item itself is then in Current."),
            new QuizQuestion(
                "What happens here?",
                "List<string> bag = [\"rope\", \"torch\"];\nIEnumerable<string> items = bag;\nConsole.WriteLine(items[0]);",
                ["Error CS0021: an IEnumerable<string> can't be indexed, even with a list underneath", "It prints rope", "It prints torch", "It stops with an exception when it runs"],
                0,
                "What you can do depends on the variable's type. IEnumerable<string> promises only the items, one at a time, so it has no index."),
            new QuizQuestion(
                "Which of these isn't a sequence that foreach can walk?",
                null,
                ["A PriorityQueue<string, int>", "A string", "A Stack<int>", "A Dictionary<string, int>"],
                0,
                "PriorityQueue doesn't implement IEnumerable<T>. A string is a sequence of chars, and a dictionary a sequence of KeyValuePairs."),
        ],
        RecapCards =
        [
            new RecapCard("3.4.1.c1", "What is IEnumerable<T>?", "C#'s type for a sequence: values that foreach can walk, one at a time. Arrays, lists, sets, queues, dictionaries and strings all implement it."),
            new RecapCard("3.4.1.c2", "When should a parameter be an IEnumerable<T>?", "When the method only needs to go through the items. Then any sequence of T can be passed in."),
            new RecapCard("3.4.1.c3", "What do an enumerator's MoveNext and Current do?", "MoveNext steps onto the next item and gives back true, or false when there are none left. Current is the item it's on."),
            new RecapCard("3.4.1.c4", "What can't you do through an IEnumerable<T>?", "Index it, use a Count or Add to it. It only promises the items, one at a time."),
        ],
    };

    private static LessonContent ICollectionAndIList() => new()
    {
        LessonId = "3.4.2",
        Concept = """
            IEnumerable<T> promises only the items, one at a time. Some methods need more: to put items in, to take them out, to know how many there are, or to reach an item by its position. Two more interfaces from System.Collections.Generic promise exactly that. `ICollection<T>` is a sequence you can count and change. `IList<T>` is an ICollection<T> whose items have positions, like a list's.

            **Why you'd want them.** A loot method drops items into the hero's bag. It doesn't care whether the bag is a List, or a HashSet that ignores repeats: it only needs Add. A method that swaps two heroes in the marching order needs positions, so it asks for an IList<T>, which arrays and lists both are. Each method takes every collection that can do its job, and no other.

            Think of the keys to a storeroom. The first key lets you walk along the shelves and look. The second also lets you put things in, take them out and count them. The third also lets you go straight to shelf 4. Each worker is given the smallest key their job needs.

            **One loot method, two kinds of bag:**

            ```
            List<string> bag = ["rope"];
            HashSet<string> trophies = ["wolf pelt"];

            Loot(bag, "torch");
            Loot(trophies, "wolf pelt");
            Loot(trophies, "bear claw");

            Console.WriteLine($"Bag: {bag.Count} items");
            Console.WriteLine($"Trophies: {trophies.Count} items");

            void Loot(ICollection<string> into, string item)
            {
                into.Add(item);
            }
            ```

            ```text
            Bag: 2 items
            Trophies: 2 items
            ```

            **Piece by piece:**

            - `ICollection<string>` is a collection of strings that can be counted and changed. List<T> and HashSet<T> both implement it, so both can be passed in.
            - `into.Add(item)` adds through the interface, and each collection keeps its own rules: the set ignores the second wolf pelt, as a set always does (lesson 3.2.6).
            - Loot can't use an index on `into`. A HashSet has no positions, so ICollection<T> doesn't promise any.

            **What each promises.** Each interface inherits from the one before it (lesson 2.10.8), so it has everything that one has, and more:

            - `IEnumerable<T>`: the items, one at a time.
            - `ICollection<T>`: also `Count`, `Add(item)`, `Remove(item)`, which gives back true if the item was there, `Contains(item)` and `Clear()`.
            - `IList<T>`: also `list[index]`, to read and to set, `IndexOf(item)`, `Insert(index, item)` and `RemoveAt(index)`.

            **Who keeps which promise:**

            - List<T> is an IList<T>, and so an ICollection<T> and an IEnumerable<T> too.
            - An array is an IList<T> as well, but its size is fixed. Reading and setting by index work. Add, Remove, Insert and RemoveAt compile, but stop the program with a NotSupportedException: Collection was of a fixed size.
            - HashSet<T>, the sorted set and LinkedList<T> are ICollection<T>s. They have no positions, so they aren't ILists.
            - Queue<T> and Stack<T> are neither. Letting any code Add or Remove anywhere would break their first-in or last-in rule, so they're only sequences, with a Count of their own.

            **Ask for the least.** Give a parameter the smallest interface that does the job: IEnumerable<T> to walk, ICollection<T> to count and change, IList<T> for positions. The smaller the promise, the more kinds of collection can be passed in, and the clearer it is what the method will do with them.

            **The rules:**

            1. ICollection<T> is a sequence with Count, Add, Remove, Contains and Clear.
            2. IList<T> is an ICollection<T> with positions: an indexer, IndexOf, Insert and RemoveAt.
            3. Lists are both. Sets and linked lists are ICollection<T>s. Queues and stacks are neither.
            4. Arrays are ILists of a fixed size: use their indexes, never Add or Remove.
            5. Choose the smallest interface that does the job.

            **Common mistakes:**

            - Asking for an IList<T> when the method only Adds. Passing a HashSet is then **CS1503**.
            - An index on an ICollection<T>: **CS0021**.
            - Passing a Queue<T> as an ICollection<T>: **CS1503**. A queue doesn't promise Add.
            - Passing an array to a method that Adds through ICollection<T> or IList<T>. It compiles, then stops with a NotSupportedException.
            """,
        UnderTheHood = """
            **The same Add, through a different door.** A HashSet's own Add gives back a bool, true if the item was new, but ICollection<T>'s Add gives back nothing. So HashSet<T> implements the interface's Add explicitly (lesson 2.10.7): through an ICollection<T>, the bool is simply dropped. LinkedList<T> does the same, and its ICollection<T>.Add puts the item at the end, like AddLast.

            **Arrays get their interfaces from the runtime.** No class in .NET's library says that string[] implements IList<string>: the runtime gives every one-dimensional array IList<T>, ICollection<T> and IEnumerable<T> of its element type. A multidimensional array (lesson 1.15.3) doesn't get them. The methods that would change an array's size are there only to keep the interface's promise, so they refuse to work.

            **Calls through an interface.** Calling a method through an interface costs a tiny bit more than calling it on the class, because the runtime has to look up which class's method to run, as it does for a virtual method (lesson 2.8.5). For anything but the busiest loops, it's far too small to notice, and the freedom to pass in any collection is worth much more.
            """,
        Examples =
        [
            new WorkedExample(
                "Swapping places",
                """
                string[] marching = ["Ayla", "Bram", "Cole"];
                List<string> watch = ["Dara", "Wren"];

                Swap(marching, 0, 2);
                Swap(watch, 0, 1);

                Console.WriteLine(string.Join(", ", marching));
                Console.WriteLine(string.Join(", ", watch));

                void Swap(IList<string> order, int first, int second)
                {
                    string held = order[first];
                    order[first] = order[second];
                    order[second] = held;
                }
                """,
                """
                This prints:

                ```text
                Cole, Bram, Ayla
                Wren, Dara
                ```

                Swap needs positions, so it asks for an IList<string>. An array and a list are both ILists, so both can be passed in. It reads and sets items by index, which an array allows: its size doesn't change. `held` keeps the first item safe while its place is filled from the second.

                **Try this:** pass a `HashSet<string>` to Swap. It's **CS1503**: a set has no positions, so it isn't an IList.
                """),
            new WorkedExample(
                "From the bag to the stash",
                """
                List<string> bag = ["rope", "ruby", "torch"];
                SortedSet<string> stash = ["amulet"];

                Move(bag, stash, "ruby");
                Move(bag, stash, "crown");

                Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                Console.WriteLine($"Stash ({stash.Count}): {string.Join(", ", stash)}");

                void Move(ICollection<string> from, ICollection<string> to, string item)
                {
                    if (from.Remove(item))
                    {
                        to.Add(item);
                        Console.WriteLine($"Moved the {item}.");
                    }
                    else
                    {
                        Console.WriteLine($"There's no {item} to move.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Moved the ruby.
                There's no crown to move.
                Bag: rope, torch
                Stash (2): amulet, ruby
                ```

                Move takes two ICollection<string>s, so it works between any collections that can change. Remove gives back true only when the item was there, so Add only happens then: nothing is made out of thin air. The sorted set keeps its items A to Z, as it always does.

                **Try this:** move the ruby back, with the stash first and the bag second. Then try passing a Queue<string> as either one, and read the error.
                """),
            new WorkedExample(
                "Positions: to the front of the line",
                """
                List<string> line = ["Ayla", "Bram", "Cole", "Dara"];

                ToFront(line, "Cole");
                Console.WriteLine(string.Join(", ", line));

                ToFront(line, "Finn");
                Console.WriteLine(string.Join(", ", line));

                void ToFront(IList<string> order, string name)
                {
                    int place = order.IndexOf(name);
                    if (place < 0)
                    {
                        Console.WriteLine($"{name} isn't in the line.");
                        return;
                    }

                    order.RemoveAt(place);
                    order.Insert(0, name);
                }
                """,
                """
                This prints:

                ```text
                Cole, Ayla, Bram, Dara
                Finn isn't in the line.
                Cole, Ayla, Bram, Dara
                ```

                IndexOf, RemoveAt and Insert are all IList<T> promises. IndexOf gives back -1 when the name isn't there (lesson 3.1.5), so the guard clause returns early and nothing changes. Otherwise the name is taken out of its place and put back at position 0.

                **Try this:** pass an array to ToFront. It compiles, because an array is an IList, but RemoveAt would change its size, so it stops with a NotSupportedException.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                HashSet<string> keys = ["iron key"];
                Give(keys, "iron key");
                Give(keys, "bone key");
                Console.WriteLine(keys.Count);

                void Give(ICollection<string> to, string item)
                {
                    to.Add(item);
                }
                """,
                "What does this print?",
                ["2", "3", "1", "Error CS1503: a HashSet isn't an ICollection<string>"],
                0,
                "A HashSet is an ICollection<string>, and through the interface it still keeps its own rule: the second iron key isn't added."),
            new PredictQuestion(
                """
                List<string> order = ["Ayla", "Bram"];
                PutFirst(order, "Wren");
                Console.WriteLine(string.Join(", ", order));

                void PutFirst(IList<string> line, string name)
                {
                    line.Insert(0, name);
                }
                """,
                "What does this print?",
                ["Wren, Ayla, Bram", "Ayla, Bram", "Ayla, Bram, Wren", "Wren"],
                0,
                "The method changes the caller's list through the interface: the list is a reference type, and Insert puts Wren at position 0."),
            new PredictQuestion(
                """
                void Show(ICollection<string> items)
                {
                    Console.WriteLine(items.Count);
                    Console.WriteLine(items.Contains("rope"));
                    Console.WriteLine(items[0]);
                }
                """,
                "Which line won't compile?",
                ["Console.WriteLine(items[0]);", "Console.WriteLine(items.Count);", "Console.WriteLine(items.Contains(\"rope\"));", "None of them: they all compile"],
                0,
                "ICollection<T> promises Count and Contains, but no positions, so there's no index. Indexing is CS0021."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.4.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Loot into anything",
                Prompt = """
                    Write a method `Loot` that takes an `ICollection<string>` and an item, and Adds the item. Use it to put a torch in the bag, then a bear claw and a wolf pelt in the trophies, and print both:

                    ```
                    List<string> bag = ["rope"];
                    SortedSet<string> trophies = ["wolf pelt"];
                    ```

                    ```text
                    Bag (2): rope, torch
                    Trophies (2): bear claw, wolf pelt
                    ```
                    """,
                ExpectedOutput = "Bag (2): rope, torch\nTrophies (2): bear claw, wolf pelt",
                MustContain = ["ICollection<string>", "Loot(bag, \"torch\")"],
                MustNotContain = ["bag.Add", "trophies.Add", "Bag (2)"],
                Hint = "void Loot(ICollection<string> into, string item) { into.Add(item); }. The sorted set already has a wolf pelt, so adding another changes nothing.",
                Solution = """
                    List<string> bag = ["rope"];
                    SortedSet<string> trophies = ["wolf pelt"];

                    Loot(bag, "torch");
                    Loot(trophies, "bear claw");
                    Loot(trophies, "wolf pelt");

                    Console.WriteLine($"Bag ({bag.Count}): {string.Join(", ", bag)}");
                    Console.WriteLine($"Trophies ({trophies.Count}): {string.Join(", ", trophies)}");

                    void Loot(ICollection<string> into, string item)
                    {
                        into.Add(item);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Change places",
                Prompt = """
                    Write a method `Swap` that takes an `IList<string>` and two positions, and swaps the items at them. Swap positions 1 and 3 of the marching order, which is an array, and positions 0 and 1 of the watch, which is a list:

                    ```
                    string[] marching = ["Ayla", "Bram", "Cole", "Dara"];
                    List<string> watch = ["Wren", "Finn"];
                    ```

                    ```text
                    Ayla, Dara, Cole, Bram
                    Finn, Wren
                    ```
                    """,
                ExpectedOutput = "Ayla, Dara, Cole, Bram\nFinn, Wren",
                MustContain = ["IList<string>", "Swap(marching, 1, 3)"],
                MustNotContain = ["Ayla, Dara", "Finn, Wren"],
                Hint = "Keep order[first] in a variable, copy order[second] into order[first], then put the kept item into order[second].",
                Solution = """
                    string[] marching = ["Ayla", "Bram", "Cole", "Dara"];
                    List<string> watch = ["Wren", "Finn"];

                    Swap(marching, 1, 3);
                    Swap(watch, 0, 1);

                    Console.WriteLine(string.Join(", ", marching));
                    Console.WriteLine(string.Join(", ", watch));

                    void Swap(IList<string> order, int first, int second)
                    {
                        string held = order[first];
                        order[first] = order[second];
                        order[second] = held;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Drop it from anywhere",
                Prompt = """
                    This program doesn't compile: `Drop(seen, "ford")` is **CS1503**, because Drop only takes a List<string>. Drop only uses Remove, so change the type of its parameter to the interface that promises Remove, and it will take the set too:

                    ```text
                    Dropped torch.
                    Dropped ford.
                    Bag: 1, seen: 1
                    ```
                    """,
                StarterCode = """
                    List<string> bag = ["rope", "torch"];
                    HashSet<string> seen = ["mill", "ford"];

                    Drop(bag, "torch");
                    Drop(seen, "ford");
                    Console.WriteLine($"Bag: {bag.Count}, seen: {seen.Count}");

                    void Drop(List<string> from, string item)
                    {
                        if (from.Remove(item))
                        {
                            Console.WriteLine($"Dropped {item}.");
                        }
                    }
                    """,
                ExpectedOutput = "Dropped torch.\nDropped ford.\nBag: 1, seen: 1",
                MustContain = ["ICollection<string> from"],
                MustNotContain = ["List<string> from"],
                Hint = "Remove is one of ICollection<T>'s promises, and both List<string> and HashSet<string> keep it.",
                Solution = """
                    List<string> bag = ["rope", "torch"];
                    HashSet<string> seen = ["mill", "ford"];

                    Drop(bag, "torch");
                    Drop(seen, "ford");
                    Console.WriteLine($"Bag: {bag.Count}, seen: {seen.Count}");

                    void Drop(ICollection<string> from, string item)
                    {
                        if (from.Remove(item))
                        {
                            Console.WriteLine($"Dropped {item}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Most urgent first",
                Prompt = """
                    Write a method `ToTop` that takes an `IList<string>` of quests and a quest. If the quest is there, it takes it out of its place with IndexOf and RemoveAt, and puts it back at position 0 with Insert. If it isn't, it prints `QUEST isn't in the log.` and changes nothing. Try it on this list with The lost ring, then Dragon hunt, printing the log after each:

                    ```
                    List<string> quests = ["Herbs for the healer", "Wolves at the mill", "The lost ring"];
                    ```

                    ```text
                    The lost ring, Herbs for the healer, Wolves at the mill
                    Dragon hunt isn't in the log.
                    The lost ring, Herbs for the healer, Wolves at the mill
                    ```
                    """,
                ExpectedOutput = "The lost ring, Herbs for the healer, Wolves at the mill\nDragon hunt isn't in the log.\nThe lost ring, Herbs for the healer, Wolves at the mill",
                MustContain = ["IList<string>", ".IndexOf(", ".RemoveAt(", ".Insert("],
                MustNotContain = ["The lost ring, Herbs"],
                Hint = "IndexOf gives back -1 when the quest isn't there: print the message and return early. Otherwise RemoveAt(place), then Insert(0, quest).",
                Solution = """
                    List<string> quests = ["Herbs for the healer", "Wolves at the mill", "The lost ring"];

                    ToTop(quests, "The lost ring");
                    Console.WriteLine(string.Join(", ", quests));

                    ToTop(quests, "Dragon hunt");
                    Console.WriteLine(string.Join(", ", quests));

                    void ToTop(IList<string> log, string quest)
                    {
                        int place = log.IndexOf(quest);
                        if (place < 0)
                        {
                            Console.WriteLine($"{quest} isn't in the log.");
                            return;
                        }

                        log.RemoveAt(place);
                        log.Insert(0, quest);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: bag to stash",
                Prompt = """
                    Without looking back, write a method `Move` that takes two `ICollection<string>`s, `from` and `to`, and an item. If Remove takes the item out of `from`, Add it to `to` and print `Moved the ITEM.`; otherwise print `There's no ITEM to move.`. Move the ruby, the rope and a crown from the bag to the stash, then print both:

                    ```
                    List<string> bag = ["rope", "torch", "ruby"];
                    SortedSet<string> stash = ["amulet"];
                    ```

                    ```text
                    Moved the ruby.
                    Moved the rope.
                    There's no crown to move.
                    Bag: torch
                    Stash: amulet, rope, ruby
                    ```
                    """,
                ExpectedOutput = "Moved the ruby.\nMoved the rope.\nThere's no crown to move.\nBag: torch\nStash: amulet, rope, ruby",
                MustContain = ["ICollection<string> from", "ICollection<string> to", ".Remove("],
                MustNotContain = ["Moved the ruby", "amulet, rope"],
                Hint = "Remove gives back true only when the item was there, so if (from.Remove(item)) is the test. Inside it, to.Add(item).",
                Solution = """
                    List<string> bag = ["rope", "torch", "ruby"];
                    SortedSet<string> stash = ["amulet"];

                    Move(bag, stash, "ruby");
                    Move(bag, stash, "rope");
                    Move(bag, stash, "crown");

                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");
                    Console.WriteLine($"Stash: {string.Join(", ", stash)}");

                    void Move(ICollection<string> from, ICollection<string> to, string item)
                    {
                        if (from.Remove(item))
                        {
                            to.Add(item);
                            Console.WriteLine($"Moved the {item}.");
                        }
                        else
                        {
                            Console.WriteLine($"There's no {item} to move.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Turn the order round",
                Prompt = """
                    Write a method `Flip` that takes an `IList<int>` and turns it back to front in place, by swapping the first and last items, then the second and second-last, and so on, until the two positions meet. Use it on an array of damage rolls and a list of loot values. Don't use Reverse:

                    ```
                    int[] rolls = [1, 2, 3, 4, 5];
                    List<int> loot = [6, 7];
                    ```

                    ```text
                    5, 4, 3, 2, 1
                    7, 6
                    ```
                    """,
                ExpectedOutput = "5, 4, 3, 2, 1\n7, 6",
                MustContain = ["IList<int>", "Flip(rolls)", "Flip(loot)"],
                MustNotContain = ["Reverse", "5, 4, 3"],
                Hint = "Two positions: front starts at 0 and back at Count - 1. While front < back, swap the items there, then move front up one and back down one.",
                Solution = """
                    int[] rolls = [1, 2, 3, 4, 5];
                    List<int> loot = [6, 7];

                    Flip(rolls);
                    Flip(loot);

                    Console.WriteLine(string.Join(", ", rolls));
                    Console.WriteLine(string.Join(", ", loot));

                    void Flip(IList<int> items)
                    {
                        int front = 0;
                        int back = items.Count - 1;
                        while (front < back)
                        {
                            int held = items[front];
                            items[front] = items[back];
                            items[back] = held;
                            front++;
                            back--;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The smallest promise",
                Prompt = """
                    All three methods in this program ask for a List<string>, so the array and the sorted set can't be passed in, and it doesn't compile. Change each parameter's type to the smallest interface that does that method's job: one that only walks, one that only Adds, and one that needs positions. It should print:

                    ```text
                    Ayla, Bram
                    bone key, iron key
                    Wren, Cole, Dara
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram"];
                    SortedSet<string> keys = ["bone key"];
                    List<string> order = ["Cole", "Dara"];

                    PrintAll(party);
                    AddKey(keys, "iron key");
                    PrintAll(keys);
                    PutFirst(order, "Wren");
                    PrintAll(order);

                    void PrintAll(List<string> items)
                    {
                        Console.WriteLine(string.Join(", ", items));
                    }

                    void AddKey(List<string> ring, string key)
                    {
                        ring.Add(key);
                    }

                    void PutFirst(List<string> line, string name)
                    {
                        line.Insert(0, name);
                    }
                    """,
                ExpectedOutput = "Ayla, Bram\nbone key, iron key\nWren, Cole, Dara",
                MustContain = ["IEnumerable<string> items", "ICollection<string> ring", "IList<string> line"],
                Hint = "Walking needs IEnumerable<T>, adding needs ICollection<T>, and Insert at a position needs IList<T>.",
                Solution = """
                    string[] party = ["Ayla", "Bram"];
                    SortedSet<string> keys = ["bone key"];
                    List<string> order = ["Cole", "Dara"];

                    PrintAll(party);
                    AddKey(keys, "iron key");
                    PrintAll(keys);
                    PutFirst(order, "Wren");
                    PrintAll(order);

                    void PrintAll(IEnumerable<string> items)
                    {
                        Console.WriteLine(string.Join(", ", items));
                    }

                    void AddKey(ICollection<string> ring, string key)
                    {
                        ring.Add(key);
                    }

                    void PutFirst(IList<string> line, string name)
                    {
                        line.Insert(0, name);
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Equip from the bag",
                Prompt = """
                    The hero's slots are an array: weapon, shield and head, with `empty` for nothing. Write a method `Equip` that takes the bag as an `ICollection<string>`, the slots as an `IList<string>`, a slot number and an item. If the item can be removed from the bag, it goes into the slot, and whatever was in the slot, unless it was `empty`, goes back in the bag. If the item isn't in the bag, nothing changes. Equip the short sword in slot 0, the iron helm in slot 2 and a tower shield in slot 1, then print the slots and the bag:

                    ```
                    string[] slots = ["empty", "empty", "leather cap"];
                    SortedSet<string> bag = ["iron helm", "short sword"];
                    ```

                    ```text
                    Equipped the short sword.
                    Equipped the iron helm; the leather cap goes back in the bag.
                    There's no tower shield in the bag.
                    Slots: short sword, empty, iron helm
                    Bag: leather cap
                    ```
                    """,
                ExpectedOutput = "Equipped the short sword.\nEquipped the iron helm; the leather cap goes back in the bag.\nThere's no tower shield in the bag.\nSlots: short sword, empty, iron helm\nBag: leather cap",
                MustContain = ["ICollection<string>", "IList<string>", ".Remove("],
                MustNotContain = ["Slots: short sword", "Bag: leather"],
                Hint = "Start with a guard clause: if (!bag.Remove(item)), print the message and return. Then keep slots[slot] in a variable, put the item in the slot, and if the old one isn't \"empty\", Add it to the bag and say so.",
                Solution = """
                    string[] slots = ["empty", "empty", "leather cap"];
                    SortedSet<string> bag = ["iron helm", "short sword"];

                    Equip(bag, slots, 0, "short sword");
                    Equip(bag, slots, 2, "iron helm");
                    Equip(bag, slots, 1, "tower shield");

                    Console.WriteLine($"Slots: {string.Join(", ", slots)}");
                    Console.WriteLine($"Bag: {string.Join(", ", bag)}");

                    void Equip(ICollection<string> from, IList<string> into, int slot, string item)
                    {
                        if (!from.Remove(item))
                        {
                            Console.WriteLine($"There's no {item} in the bag.");
                            return;
                        }

                        string old = into[slot];
                        into[slot] = item;
                        if (old == "empty")
                        {
                            Console.WriteLine($"Equipped the {item}.");
                        }
                        else
                        {
                            from.Add(old);
                            Console.WriteLine($"Equipped the {item}; the {old} goes back in the bag.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.4.2.d1",
                Prompt = """
                    This program compiles, but stops with a NotSupportedException: Collection was of a fixed size. It should print `rope, torch, bread`. Fix the bag, not the method.
                    """,
                BrokenCode = """
                    string[] bag = ["rope", "torch"];
                    Loot(bag, "bread");
                    Console.WriteLine(string.Join(", ", bag));

                    void Loot(ICollection<string> into, string item)
                    {
                        into.Add(item);
                    }
                    """,
                ExpectedOutput = "rope, torch, bread",
                Hint = "An array is an IList, and so an ICollection, but its size can't change, so its Add refuses to work. A bag that grows should be a collection that can grow.",
                Solution = """
                    List<string> bag = ["rope", "torch"];
                    Loot(bag, "bread");
                    Console.WriteLine(string.Join(", ", bag));

                    void Loot(ICollection<string> into, string item)
                    {
                        into.Add(item);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does ICollection<T> promise, beyond what IEnumerable<T> does?",
                null,
                ["Count, Add, Remove, Contains and Clear", "An index, IndexOf and Insert", "That the items are kept sorted", "Nothing more: they're two names for one interface"],
                0,
                "ICollection<T> is a sequence you can count and change. Positions come with IList<T>."),
            new QuizQuestion(
                "What does IList<T> add to ICollection<T>?",
                null,
                ["Positions: an indexer, IndexOf, Insert and RemoveAt", "Count and Add", "A promise that the items never change", "A way to walk the items with foreach"],
                0,
                "IList<T> has everything ICollection<T> has, plus the members that use an item's position."),
            new QuizQuestion(
                "Which of these can be passed to void Swap(IList<string> order, int a, int b)?",
                null,
                ["A string[] and a List<string>", "A HashSet<string>", "A Queue<string>", "A SortedSet<string>"],
                0,
                "Arrays and lists have positions, so they're ILists. Sets and queues don't."),
            new QuizQuestion(
                "What happens when this runs?",
                "string[] slots = [\"sword\"];\nICollection<string> gear = slots;\ngear.Add(\"shield\");",
                ["It compiles, then stops with a NotSupportedException, because an array's size is fixed", "slots now holds sword and shield", "Error CS1503: an array isn't an ICollection<string>", "Nothing: the Add is ignored"],
                0,
                "An array is an ICollection<T>, so the code compiles. But an array can't grow, so its Add refuses to work."),
            new QuizQuestion(
                "A method only prints the names it's given. Which parameter type is best?",
                null,
                ["IEnumerable<string>", "ICollection<string>", "IList<string>", "List<string>"],
                0,
                "Choose the smallest interface that does the job. Printing only walks the items, and IEnumerable<string> takes every sequence of strings."),
        ],
        RecapCards =
        [
            new RecapCard("3.4.2.c1", "What is ICollection<T>?", "A sequence you can count and change: Count, Add, Remove, Contains and Clear. Lists, sets and linked lists implement it; queues and stacks don't."),
            new RecapCard("3.4.2.c2", "What is IList<T>?", "An ICollection<T> with positions: an indexer, IndexOf, Insert and RemoveAt. Lists and arrays implement it."),
            new RecapCard("3.4.2.c3", "How do you choose a parameter's collection type?", "The smallest interface that does the job: IEnumerable<T> to walk, ICollection<T> to count and change, IList<T> for positions."),
            new RecapCard("3.4.2.c4", "What happens if you Add to an array through ICollection<T>?", "It compiles, but stops with a NotSupportedException: an array's size is fixed. Reading and setting by index work."),
        ],
    };

    private static LessonContent ReadOnlyInterfaces() => new()
    {
        LessonId = "3.4.3",
        Concept = """
            A class that owns a collection often wants other code to see it, but not change it. The quest log keeps its quests in a List. The journal screen should show them, but only the log itself should take or finish a quest. If the log's property hands out the List, any code can Add to it or Clear it behind the log's back. A **read-only view** is a way to share a collection that lets others read it but not change it, such as an `IReadOnlyList<T>`.

            **Why you'd want it.** A class's rules live in its methods (lesson 2.2.2). If finishing a quest should add to a count of finished quests, every quest must be finished through the log's Finish method. A read-only view lets the screen read every quest, while the compiler stops anyone changing the list from outside.

            Think of a shop window. Passers-by can see every item and count them, but can't take one. The shopkeeper, inside, still can, and the window shows the change at once.

            **A quest log that shares, but keeps control:**

            ```
            QuestLog log = new();
            log.Take("Wolves at the mill");
            log.Take("Herbs for the healer");

            Console.WriteLine($"{log.Quests.Count} quests. First: {log.Quests[0]}");
            foreach (string quest in log.Quests)
            {
                Console.WriteLine($"- {quest}");
            }

            class QuestLog
            {
                private readonly List<string> quests = [];

                public IReadOnlyList<string> Quests => quests;

                public void Take(string quest)
                {
                    quests.Add(quest);
                }
            }
            ```

            ```text
            2 quests. First: Wolves at the mill
            - Wolves at the mill
            - Herbs for the healer
            ```

            **Piece by piece:**

            - The List is private, so only QuestLog's own code can reach it, and readonly, so the field always holds this one list.
            - `public IReadOnlyList<string> Quests => quests;` hands out the same list, typed as `IReadOnlyList<string>`: an interface from System.Collections.Generic that promises the items, a Count, and an index you can read but not set.
            - Outside the class, `log.Quests.Add("Rescue the miller")` is **CS1061**: IReadOnlyList<string> has no Add. `log.Quests[0] = "..."` is **CS0200**: the indexer can only be read.
            - Take is the only way in, so the log decides what happens when a quest is taken.

            **The read-only family.** Each one promises what its collection can tell you, and nothing that changes it:

            - `IReadOnlyCollection<T>`: the items, and a Count.
            - `IReadOnlyList<T>`: also an index to read, `list[0]`. Lists and arrays are both.
            - `IReadOnlyDictionary<TKey, TValue>`: the indexer to read, Keys, Values, ContainsKey, TryGetValue and Count. A Dictionary is one.
            - `IReadOnlySet<T>`: Contains, Count, and the set comparisons such as IsSubsetOf (lesson 3.2.7). HashSet and SortedSet are both.

            They're good for parameters too. A method that reads by position, and promises not to change your list, asks for an IReadOnlyList<T>.

            **A view, not a copy.** `Quests` is the log's own list, seen through a narrower door. Take a quest after reading Quests, and the next look shows it: nothing was copied.

            **A view stops mistakes, not cheats.** Code that's determined can cast the view back, `(List<string>)log.Quests`, and change the list. When the view must be proof against that, hand out `quests.AsReadOnly()` instead. It gives back a ReadOnlyCollection<string>: a small wrapper object, from System.Collections.ObjectModel, that refers to the list and has no way to change it. It's still a view, so the log's own changes still show through it.

            **Not the same as immutable.** A read-only view only limits what other code can do: the owner can still change the collection. Immutable and frozen collections (lessons 3.3.5 and 3.3.6) can't be changed by anyone.

            **The rules:**

            1. To share a collection for reading only, hand it out as an IReadOnlyList<T>, IReadOnlyCollection<T>, IReadOnlyDictionary<TKey, TValue> or IReadOnlySet<T>.
            2. Keep the real collection private, and change it only through the class's own methods.
            3. A read-only view isn't a copy: the owner's changes show through it.
            4. A cast can get the real collection back from an interface; AsReadOnly gives a wrapper that can't be cast back.
            5. Read-only isn't immutable: the owner can still change it.

            **Common mistakes:**

            - Adding through a read-only view: **CS1061**, because it has no Add.
            - Setting an item through it: **CS0200**, because the indexer can only be read.
            - A public property of type List<T>, which lets any code change the class's list.
            - Expecting a view to stay as it was when you first read it. It changes when the owner's collection does.
            """,
        UnderTheHood = """
            **A view costs nothing.** `Quests => quests` gives back the same object every time, typed as the interface. Nothing is copied or made. The interface only limits what the code holding it can call: the list underneath still has its Add, which is why a cast can get to it.

            **The wrapper.** AsReadOnly makes one small ReadOnlyCollection<T> that keeps a reference to the list. Reading through it reads the list. It makes no copy, so it's quick to make whatever the list's size, but each call makes a new wrapper. A class that hands it out often can make it once in its constructor and keep it in a field.

            **Why the wrapper still has an Add.** ReadOnlyCollection<T> also implements IList<T>, so it can go wherever old code asks for one. Through IList<T>, Add compiles, then stops the program with a NotSupportedException: Collection is read-only. Through IReadOnlyList<T>, there's no Add to call at all, which is better: the mistake is caught before the program runs.

            **Newer than the rest.** The read-only interfaces came to .NET years after IList<T> and ICollection<T>, so older code you meet may ask for an IList<T> where newer code would ask for an IReadOnlyList<T>. Lesson 3.4.8 shows one more thing the read-only interfaces allow that IList<T> doesn't.
            """,
        Examples =
        [
            new WorkedExample(
                "The quest log",
                """
                QuestLog log = new();
                log.Take("Wolves at the mill");
                log.Take("Herbs for the healer");
                IReadOnlyList<string> board = log.Quests;

                log.Finish("Wolves at the mill");
                log.Take("The lost ring");

                Console.WriteLine($"On the board: {string.Join(", ", board)}");
                Console.WriteLine($"Finished: {log.Finished}");

                class QuestLog
                {
                    private readonly List<string> quests = [];

                    public IReadOnlyList<string> Quests => quests;

                    public int Finished { get; private set; }

                    public void Take(string quest)
                    {
                        quests.Add(quest);
                    }

                    public void Finish(string quest)
                    {
                        if (quests.Remove(quest))
                        {
                            Finished++;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                On the board: Herbs for the healer, The lost ring
                Finished: 1
                ```

                `board` is read once, before any quest is finished, yet it shows the log as it is at the end. It's a view of the log's own list, not a copy, so every change the log makes shows through it. The board can't change the list itself: Finish is the only way to end a quest, so the count of finished quests is always right.

                **Try this:** add `board.Clear();` at the end. It's **CS1061**: a read-only view has no Clear.
                """),
            new WorkedExample(
                "A price list nobody can scribble on",
                """
                Shop shop = new();
                shop.SetPrice("rope", 3);
                shop.SetPrice("lantern", 12);

                string[] wanted = ["lantern", "saddle", "rope"];
                foreach (string item in wanted)
                {
                    if (shop.Prices.TryGetValue(item, out int price))
                    {
                        Console.WriteLine($"{item}: {price} gold");
                    }
                    else
                    {
                        Console.WriteLine($"{item}: not for sale");
                    }
                }

                Console.WriteLine($"{shop.Prices.Count} items for sale");

                class Shop
                {
                    private readonly Dictionary<string, int> prices = [];

                    public IReadOnlyDictionary<string, int> Prices => prices;

                    public void SetPrice(string item, int gold)
                    {
                        prices[item] = gold;
                    }
                }
                """,
                """
                This prints:

                ```text
                lantern: 12 gold
                saddle: not for sale
                rope: 3 gold
                2 items for sale
                ```

                Customers can look prices up with TryGetValue and count them, but `shop.Prices["rope"] = 1` doesn't compile: only the shop sets its prices. The items are looked up in the order of the `wanted` array, so the output is the same on every run, whatever order the dictionary keeps them in.

                **Try this:** give the Shop a method `Discount(string item)` that takes 1 gold off an item's price, and call it before the loop.
                """),
            new WorkedExample(
                "A wrapper that can't be cast back",
                """
                List<string> party = ["Ayla"];
                IReadOnlyList<string> roster = party.AsReadOnly();

                party.Add("Bram");
                party.Add("Cole");

                Console.WriteLine($"Roster ({roster.Count}): {string.Join(", ", roster)}");
                Console.WriteLine($"Last in: {roster[roster.Count - 1]}");
                """,
                """
                This prints:

                ```text
                Roster (3): Ayla, Bram, Cole
                Last in: Cole
                ```

                AsReadOnly wraps the list in a ReadOnlyCollection<string>, kept here in an IReadOnlyList<string> variable. The wrapper refers to the list, so Bram and Cole, added afterwards, show through it. Unlike the list itself, the wrapper can't be cast back to a List<string>: it isn't one.

                **Try this:** add `List<string> sneaky = (List<string>)roster;` at the end. It compiles, but stops with an InvalidCastException when it runs, because the wrapper isn't a List.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<string> bag = ["rope"];
                IReadOnlyList<string> view = bag;
                bag.Add("torch");
                Console.WriteLine(view.Count);
                """,
                "What does this print?",
                ["2", "1", "0", "Error: a List can't be an IReadOnlyList"],
                0,
                "view is the same list, seen through a read-only interface. Adding through bag changes the one list, and the view shows it."),
            new PredictQuestion(
                """
                Party party = new();
                party.Members.Add("Bram");
                Console.WriteLine(party.Members.Count);

                class Party
                {
                    private readonly List<string> members = ["Ayla"];

                    public IReadOnlyList<string> Members => members;
                }
                """,
                "What happens?",
                ["Error CS1061: IReadOnlyList<string> has no Add", "It prints 2", "It prints 1: the Add is ignored", "It stops with an exception when Add runs"],
                0,
                "The compiler only lets you use what the variable's type promises, and a read-only view promises no Add. The mistake is caught before the program runs."),
            new PredictQuestion(
                """
                Party party = new();
                List<string> sneaky = (List<string>)party.Members;
                sneaky.Add("Bram");
                Console.WriteLine(party.Members.Count);

                class Party
                {
                    private readonly List<string> members = ["Ayla"];

                    public IReadOnlyList<string> Members => members;
                }
                """,
                "What does this print?",
                ["2", "1", "Error: an IReadOnlyList can't be cast to a List", "It stops with an exception at the cast"],
                0,
                "The view is the real list underneath, so the cast works and the Add changes it. To stop that, hand out members.AsReadOnly() instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.4.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A bag that shares",
                Prompt = """
                    Write a class `Bag` with a private readonly `List<string>` of items, a method `Put` that adds one, and a property `Items` that hands the list out as an `IReadOnlyList<string>`. Put a rope and a torch in a bag, then print how many items it holds and each item, reading them through Items:

                    ```text
                    2 items:
                    - rope
                    - torch
                    ```
                    """,
                ExpectedOutput = "2 items:\n- rope\n- torch",
                MustContain = ["IReadOnlyList<string> Items", "private readonly List<string>"],
                MustNotContain = ["public List<string>", "- rope"],
                Hint = "public IReadOnlyList<string> Items => items; hands out the private list through the read-only interface. bag.Items.Count and a foreach over bag.Items do the printing.",
                Solution = """
                    Bag bag = new();
                    bag.Put("rope");
                    bag.Put("torch");

                    Console.WriteLine($"{bag.Items.Count} items:");
                    foreach (string item in bag.Items)
                    {
                        Console.WriteLine($"- {item}");
                    }

                    class Bag
                    {
                        private readonly List<string> items = [];

                        public IReadOnlyList<string> Items => items;

                        public void Put(string item)
                        {
                            items.Add(item);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Leader and rear guard",
                Prompt = """
                    Write a method `Describe` that takes an `IReadOnlyList<string>` and gives back its first item, its last item and its Count, as shown. Use it on this array and this list:

                    ```
                    string[] party = ["Ayla", "Bram", "Cole"];
                    List<string> scouts = ["Dara", "Wren"];
                    ```

                    ```text
                    Leader: Ayla, rear: Cole, 3 in all
                    Leader: Dara, rear: Wren, 2 in all
                    ```
                    """,
                ExpectedOutput = "Leader: Ayla, rear: Cole, 3 in all\nLeader: Dara, rear: Wren, 2 in all",
                MustContain = ["IReadOnlyList<string>", "Describe(party)", "Describe(scouts)"],
                MustNotContain = ["Leader: Ayla", "Leader: Dara"],
                Hint = "Through an IReadOnlyList you can read by index and use Count: the last item is at Count - 1.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    List<string> scouts = ["Dara", "Wren"];

                    Console.WriteLine(Describe(party));
                    Console.WriteLine(Describe(scouts));

                    string Describe(IReadOnlyList<string> group)
                    {
                        return $"Leader: {group[0]}, rear: {group[group.Count - 1]}, {group.Count} in all";
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Finish it properly",
                Prompt = """
                    This program finishes a quest by removing it straight from the log's list, so the log's count of finished quests never goes up, and it prints `Quests left: 1, finished: 0`. Make Quests an `IReadOnlyList<string>`, so no code outside the log can change the list. The compiler then refuses the line that removes the quest: replace it with a call to the log's own method. It should print:

                    ```text
                    Quests left: 1, finished: 1
                    ```
                    """,
                StarterCode = """
                    QuestLog log = new();
                    log.Take("Wolves at the mill");
                    log.Take("Herbs for the healer");
                    log.Quests.Remove("Wolves at the mill");
                    Console.WriteLine($"Quests left: {log.Quests.Count}, finished: {log.Finished}");

                    class QuestLog
                    {
                        private readonly List<string> quests = [];

                        public List<string> Quests => quests;

                        public int Finished { get; private set; }

                        public void Take(string quest)
                        {
                            quests.Add(quest);
                        }

                        public void Finish(string quest)
                        {
                            if (quests.Remove(quest))
                            {
                                Finished++;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Quests left: 1, finished: 1",
                MustContain = ["IReadOnlyList<string> Quests", "log.Finish("],
                MustNotContain = ["public List<string>", "Quests.Remove"],
                Hint = "Change the property's type to IReadOnlyList<string>. Then log.Quests.Remove is CS1061, and log.Finish(\"Wolves at the mill\") does the job, counting it too.",
                Solution = """
                    QuestLog log = new();
                    log.Take("Wolves at the mill");
                    log.Take("Herbs for the healer");
                    log.Finish("Wolves at the mill");
                    Console.WriteLine($"Quests left: {log.Quests.Count}, finished: {log.Finished}");

                    class QuestLog
                    {
                        private readonly List<string> quests = [];

                        public IReadOnlyList<string> Quests => quests;

                        public int Finished { get; private set; }

                        public void Take(string quest)
                        {
                            quests.Add(quest);
                        }

                        public void Finish(string quest)
                        {
                            if (quests.Remove(quest))
                            {
                                Finished++;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The roster on the wall",
                Prompt = """
                    Write a program that makes a `List<string>` called party with Ayla in it, and a roster from `party.AsReadOnly()`, kept in an `IReadOnlyList<string>`. Print the roster, then Add Bram and Cole to the party, and print the roster again with its Count:

                    ```text
                    Roster: Ayla
                    Roster: Ayla, Bram, Cole (3)
                    ```
                    """,
                ExpectedOutput = "Roster: Ayla\nRoster: Ayla, Bram, Cole (3)",
                MustContain = [".AsReadOnly()", "IReadOnlyList<string>", "party.Add("],
                MustNotContain = ["Ayla, Bram, Cole"],
                Hint = "Make the roster once, before adding. It's a view, so the second print shows everyone without being made again.",
                Solution = """
                    List<string> party = ["Ayla"];
                    IReadOnlyList<string> roster = party.AsReadOnly();
                    Console.WriteLine($"Roster: {string.Join(", ", roster)}");

                    party.Add("Bram");
                    party.Add("Cole");
                    Console.WriteLine($"Roster: {string.Join(", ", roster)} ({roster.Count})");
                    """,
            },
            new Exercise
            {
                Id = "3.4.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the fletcher's prices",
                Prompt = """
                    Without looking back, write a class `Shop` with a private `Dictionary<string, int>` of prices, a method `SetPrice`, and a property `Prices` that hands the dictionary out as an `IReadOnlyDictionary<string, int>`. Set arrows at 1 gold and a bow at 40, then look up `bow`, `arrows` and `dragon egg` through Prices, in that order:

                    ```text
                    bow: 40 gold
                    arrows: 1 gold
                    dragon egg: not for sale
                    ```
                    """,
                ExpectedOutput = "bow: 40 gold\narrows: 1 gold\ndragon egg: not for sale",
                MustContain = ["IReadOnlyDictionary<string, int>", ".TryGetValue("],
                MustNotContain = ["public Dictionary", "bow: 40"],
                Hint = "Loop over an array of the three names, and use shop.Prices.TryGetValue(item, out int price) for each one.",
                Solution = """
                    Shop shop = new();
                    shop.SetPrice("arrows", 1);
                    shop.SetPrice("bow", 40);

                    string[] wanted = ["bow", "arrows", "dragon egg"];
                    foreach (string item in wanted)
                    {
                        if (shop.Prices.TryGetValue(item, out int price))
                        {
                            Console.WriteLine($"{item}: {price} gold");
                        }
                        else
                        {
                            Console.WriteLine($"{item}: not for sale");
                        }
                    }

                    class Shop
                    {
                        private readonly Dictionary<string, int> prices = [];

                        public IReadOnlyDictionary<string, int> Prices => prices;

                        public void SetPrice(string item, int gold)
                        {
                            prices[item] = gold;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Where have you been?",
                Prompt = """
                    Write a class `Map` with a private `HashSet<string>` of rooms visited, a property `Visited` that hands it out as an `IReadOnlySet<string>`, and a method `Visit` that adds a room and prints `First visit: ROOM`, or `Back in ROOM` if it was already there. Visit the gate, the hall and the gate again, then use Visited to print whether the crypt has been visited, and how many rooms have:

                    ```text
                    First visit: gate
                    First visit: hall
                    Back in gate
                    Been to the crypt: False
                    Rooms seen: 2
                    ```
                    """,
                ExpectedOutput = "First visit: gate\nFirst visit: hall\nBack in gate\nBeen to the crypt: False\nRooms seen: 2",
                MustContain = ["IReadOnlySet<string> Visited", "Visited.Contains(", "Visited.Count"],
                MustNotContain = ["public HashSet", "First visit: gate"],
                Hint = "A HashSet's Add gives back false when the room was already there (lesson 3.2.6), which tells Visit which message to print.",
                Solution = """
                    Map map = new();
                    map.Visit("gate");
                    map.Visit("hall");
                    map.Visit("gate");

                    Console.WriteLine($"Been to the crypt: {map.Visited.Contains("crypt")}");
                    Console.WriteLine($"Rooms seen: {map.Visited.Count}");

                    class Map
                    {
                        private readonly HashSet<string> visited = [];

                        public IReadOnlySet<string> Visited => visited;

                        public void Visit(string room)
                        {
                            if (visited.Add(room))
                            {
                                Console.WriteLine($"First visit: {room}");
                            }
                            else
                            {
                                Console.WriteLine($"Back in {room}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Counting the arrows",
                Prompt = """
                    Write a class `Inventory` with a private `Dictionary<string, int>` that tallies items, a method `Add` that counts one more of an item, and a property `Counts` that hands the tally out as an `IReadOnlyDictionary<string, int>`. Add arrow, arrow, potion and arrow, then print the count of arrow, potion and rope, using GetValueOrDefault on Counts, and how many kinds there are:

                    ```text
                    arrow: 3
                    potion: 1
                    rope: 0
                    Kinds: 2
                    ```
                    """,
                ExpectedOutput = "arrow: 3\npotion: 1\nrope: 0\nKinds: 2",
                MustContain = ["IReadOnlyDictionary<string, int> Counts", "Counts.GetValueOrDefault("],
                MustNotContain = ["public Dictionary", "arrow: 3"],
                Hint = "In Add, counts[item] = counts.GetValueOrDefault(item) + 1; tallies one more (lesson 3.2.5). Look the three names up from an array, so the order is always the same.",
                Solution = """
                    Inventory inventory = new();
                    inventory.Add("arrow");
                    inventory.Add("arrow");
                    inventory.Add("potion");
                    inventory.Add("arrow");

                    string[] check = ["arrow", "potion", "rope"];
                    foreach (string item in check)
                    {
                        Console.WriteLine($"{item}: {inventory.Counts.GetValueOrDefault(item)}");
                    }

                    Console.WriteLine($"Kinds: {inventory.Counts.Count}");

                    class Inventory
                    {
                        private readonly Dictionary<string, int> counts = [];

                        public IReadOnlyDictionary<string, int> Counts => counts;

                        public void Add(string item)
                        {
                            counts[item] = counts.GetValueOrDefault(item) + 1;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The party roster",
                Prompt = """
                    Write a class `Party` with a primary constructor that takes the most members it can have. It keeps its members in a private readonly `List<string>`, and hands them out through a property `Members` of type `IReadOnlyList<string>`, made with AsReadOnly so it can't be cast back. Its method `Join` refuses a name that's already in the party, then refuses anyone once the party is full; `Leave` removes a member. Outside the class, write a method `PrintRoster` that takes an `IReadOnlyList<string>` and numbers the members from 1. Make a party for 3 and run:

                    ```
                    party.Join("Ayla");
                    party.Join("Bram");
                    party.Join("Ayla");
                    party.Join("Cole");
                    party.Join("Dara");
                    party.Leave("Bram");
                    PrintRoster(party.Members);
                    ```

                    ```text
                    Ayla joins.
                    Bram joins.
                    Ayla is already in the party.
                    Cole joins.
                    The party is full.
                    Bram leaves.
                    1. Ayla
                    2. Cole
                    ```
                    """,
                ExpectedOutput = "Ayla joins.\nBram joins.\nAyla is already in the party.\nCole joins.\nThe party is full.\nBram leaves.\n1. Ayla\n2. Cole",
                MustContain = ["IReadOnlyList<string> Members", ".AsReadOnly()", "private readonly List<string>", "PrintRoster(party.Members)"],
                MustNotContain = ["public List<string>", "1. Ayla"],
                Hint = "Join starts with two guard clauses: Contains for the repeat, then Count >= the size for a full party. PrintRoster uses a for loop from 0 to Count - 1 and prints i + 1 before each name.",
                Solution = """
                    Party party = new(3);
                    party.Join("Ayla");
                    party.Join("Bram");
                    party.Join("Ayla");
                    party.Join("Cole");
                    party.Join("Dara");
                    party.Leave("Bram");
                    PrintRoster(party.Members);

                    void PrintRoster(IReadOnlyList<string> roster)
                    {
                        for (int i = 0; i < roster.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {roster[i]}");
                        }
                    }

                    class Party(int size)
                    {
                        private readonly List<string> members = [];

                        public IReadOnlyList<string> Members => members.AsReadOnly();

                        public void Join(string name)
                        {
                            if (members.Contains(name))
                            {
                                Console.WriteLine($"{name} is already in the party.");
                                return;
                            }

                            if (members.Count >= size)
                            {
                                Console.WriteLine("The party is full.");
                                return;
                            }

                            members.Add(name);
                            Console.WriteLine($"{name} joins.");
                        }

                        public void Leave(string name)
                        {
                            if (members.Remove(name))
                            {
                                Console.WriteLine($"{name} leaves.");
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
                Id = "3.4.3.d1",
                Prompt = """
                    The notice board should show every quest in the log, including quests taken after the board was put up. It prints `On the board: 1`, but it should print `On the board: 2`. Fix the log's property, so that it hands out a view instead of a copy.
                    """,
                BrokenCode = """
                    QuestLog log = new();
                    log.Take("Wolves at the mill");
                    IReadOnlyList<string> board = log.Quests;
                    log.Take("Herbs for the healer");
                    Console.WriteLine($"On the board: {board.Count}");

                    class QuestLog
                    {
                        private readonly List<string> quests = [];

                        public IReadOnlyList<string> Quests => quests.ToArray();

                        public void Take(string quest)
                        {
                            quests.Add(quest);
                        }
                    }
                    """,
                ExpectedOutput = "On the board: 2",
                Hint = "ToArray makes a new array each time, a copy of the list as it is at that moment (lesson 3.1.9). A view hands out the list itself.",
                Solution = """
                    QuestLog log = new();
                    log.Take("Wolves at the mill");
                    IReadOnlyList<string> board = log.Quests;
                    log.Take("Herbs for the healer");
                    Console.WriteLine($"On the board: {board.Count}");

                    class QuestLog
                    {
                        private readonly List<string> quests = [];

                        public IReadOnlyList<string> Quests => quests;

                        public void Take(string quest)
                        {
                            quests.Add(quest);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a read-only view?",
                null,
                ["A way to share a collection so others can read it but not change it, such as an IReadOnlyList<T>", "A copy of a collection that can never change", "A collection that nobody, not even its owner, can change", "A list that's kept sorted"],
                0,
                "Other code can read through the view, but the owner can still change the collection, and the view shows the change."),
            new QuizQuestion(
                "A class has a private List<string> quests and public IReadOnlyList<string> Quests => quests;. What happens here, outside the class?",
                "log.Quests[0] = \"Slay the dragon\";",
                ["Error CS0200: the indexer can only be read", "The first quest is replaced", "It stops with an exception when it runs", "Error CS0021: IReadOnlyList<string> has no index"],
                0,
                "IReadOnlyList<T> has an index you can read, but not set."),
            new QuizQuestion(
                "Code keeps log.Quests, an IReadOnlyList<string> over the log's list, in a variable. Then the log takes a new quest. What does the variable show?",
                null,
                ["The new quest too: it's a view of the same list, not a copy", "Only the quests from when it was read", "Nothing: the view is emptied when the list changes", "It stops the program with an exception"],
                0,
                "A view is the owner's own collection, seen through a narrower interface. Nothing was copied."),
            new QuizQuestion(
                "Why hand out list.AsReadOnly() instead of the list itself, typed as IReadOnlyList<T>?",
                null,
                ["A cast can turn the interface back into the List, but the wrapper isn't a List", "AsReadOnly makes a copy, which is quicker to read", "AsReadOnly stops the owner changing the list too", "Only the wrapper works with foreach"],
                0,
                "The wrapper refers to the list and has no way to change it, so even a cast gets nowhere."),
            new QuizQuestion(
                "How is a read-only view different from an immutable collection?",
                null,
                ["The owner can still change the collection behind a view; nobody can change an immutable one", "There's no difference", "A view can be changed by anyone; an immutable one only by its owner", "An immutable collection can be cast back and changed"],
                0,
                "A view only limits what other code can do. Immutable and frozen collections can't change at all."),
        ],
        RecapCards =
        [
            new RecapCard("3.4.3.c1", "What is a read-only view?", "A way to share a collection that lets others read it but not change it, such as an IReadOnlyList<T>. The owner can still change it."),
            new RecapCard("3.4.3.c2", "How should a class share a list it owns?", "Keep a private List<T> field, and hand it out through a property of type IReadOnlyList<T>. Changes go through the class's own methods."),
            new RecapCard("3.4.3.c3", "Is a read-only view a copy?", "No. It's the owner's own collection, so the owner's changes show through it."),
            new RecapCard("3.4.3.c4", "What does list.AsReadOnly() give you?", "A ReadOnlyCollection<T>: a wrapper that refers to the list, shows its changes, and can't be cast back into the list."),
        ],
    };

    private static LessonContent YieldReturnMakingASequence() => new()
    {
        LessonId = "3.4.4",
        Concept = """
            Every sequence so far has been a collection: the items sat in memory, and foreach walked them. A method can make a sequence too, handing items out one at a time, without ever building a collection. Such a method is an **iterator**: a method that gives back a sequence one item at a time with yield return, carrying on from where it stopped each time.

            **Why you'd want it.** A countdown, the rooms along a path, the squares around the hero: each is a sequence your code works out. Without an iterator, the method fills a List and returns it. With one, it says each item as it reaches it, and the code that walks the sequence gets them in turn.

            Think of a storyteller at the inn. She doesn't write every tale down before she starts. She tells one, stops, and waits for someone to ask for another, remembering exactly where she's up to.

            **A countdown:**

            ```
            foreach (int number in CountDown(3))
            {
                Console.WriteLine(number);
            }

            Console.WriteLine("Charge!");

            IEnumerable<int> CountDown(int from)
            {
                for (int i = from; i >= 1; i--)
                {
                    yield return i;
                }
            }
            ```

            ```text
            3
            2
            1
            Charge!
            ```

            **Piece by piece:**

            - The return type, `IEnumerable<int>`, says the method gives back a sequence of ints: anything foreach can walk.
            - `yield return i;` is a **yield return**: it gives back the next item of an iterator's sequence, then pauses the iterator until the next item is asked for.
            - There's no list, and no ordinary return. C# builds the sequence for you from the yield returns.
            - foreach asks for an item, the method runs until it reaches a yield return, and that item comes out. Then foreach asks for the next, and the method carries on from where it paused, with `i` just as it left it.

            **Where it pauses.** A yield return can go anywhere: in a loop, in an if, or one after another. Each time, the method stops right there, and only carries on when the next item is wanted. You can see it happen if the iterator prints too:

            ```
            foreach (string room in Path())
            {
                Console.WriteLine($"You enter the {room}.");
            }

            IEnumerable<string> Path()
            {
                Console.WriteLine("(the path begins)");
                yield return "gate";
                Console.WriteLine("(on to the hall)");
                yield return "hall";
                Console.WriteLine("(the path ends)");
            }
            ```

            ```text
            (the path begins)
            You enter the gate.
            (on to the hall)
            You enter the hall.
            (the path ends)
            ```

            The lines take turns: a piece of Path, then a turn of the loop, then the next piece of Path. When Path reaches its end, the sequence is over, and the foreach ends.

            **Stopping early: yield break.** `yield break;` ends the sequence there and then, the way return ends an ordinary method:

            ```
            IEnumerable<string> RoomsBefore(string[] rooms, string locked)
            {
                foreach (string room in rooms)
                {
                    if (room == locked)
                    {
                        yield break;
                    }

                    yield return room;
                }
            }
            ```

            **The rules:**

            1. An iterator's return type is `IEnumerable<T>`. Each item it yields must be a T.
            2. `yield return item;` gives back the next item and pauses until another is wanted.
            3. `yield break;` ends the sequence. Reaching the end of the method ends it too.
            4. An iterator can't use return. To stop early, it uses yield break.
            5. Use what it gives back like any sequence: foreach, string.Join, `new List<T>(...)`, or a parameter of type IEnumerable<T>.

            **Common mistakes:**

            - `return rooms;` in a method that also has a yield return: **CS1622**, Cannot return a value from an iterator. Use yield return for each item, or yield break to stop.
            - A yield return in a method whose return type is `List<int>` or `int[]`: **CS1624**, which says the body can't be an iterator block because that type isn't an iterator interface type. Make the return type IEnumerable<int>.
            - Expecting the code in an iterator to run as soon as the method is called. It only runs as items are asked for, which the next lesson looks at closely.
            """,
        UnderTheHood = """
            **The compiler writes a class.** For an iterator, the compiler writes a hidden class that implements IEnumerable<T> and IEnumerator<T>, the enumerator of lesson 3.4.1. Your method's local variables and parameters become its fields, so they keep their values between items. A number in another field remembers which yield return it stopped at.

            **MoveNext runs your code.** Each MoveNext runs your method's code from where it last paused to the next yield return, puts that item in Current, and gives back true. When your code reaches a yield break, or the end of the method, MoveNext gives back false. Calling the iterator method itself only makes one of these objects and keeps the arguments: none of your code has run yet.

            **A state machine.** An object like this, which remembers which step it's on and does the next step each time it's asked, is called a state machine. Programmers write them by hand for things like a door that's locked, closed or open. For a sequence, yield return writes it for you.

            **Iterators and Unity.** Unity's coroutines, in unit 5.7, are built on exactly this: a method with yield returns that Unity carries on with a frame, or a second, later. What you learn here is how they work.
            """,
        Examples =
        [
            new WorkedExample(
                "A countdown",
                """
                foreach (int number in CountDown(3))
                {
                    Console.WriteLine(number);
                }

                Console.WriteLine("Charge!");

                IEnumerable<int> CountDown(int from)
                {
                    for (int i = from; i >= 1; i--)
                    {
                        yield return i;
                    }
                }
                """,
                """
                This prints 3, 2 and 1 on lines of their own, then `Charge!`.

                The foreach asks CountDown for an item. CountDown starts its for loop, reaches `yield return i` with i at 3, and hands 3 over. The loop body prints it, and foreach asks again: CountDown carries on from its yield return, takes 1 off i, and hands over 2. After 1, its for loop ends, and so does the method, so the sequence is over and the foreach ends.

                **Try this:** call `CountDown(5)` instead. Nothing else changes, and you get five numbers.
                """),
            new WorkedExample(
                "Taking turns",
                """
                foreach (string room in Path())
                {
                    Console.WriteLine($"You enter the {room}.");
                }

                IEnumerable<string> Path()
                {
                    Console.WriteLine("(the path begins)");
                    yield return "gate";
                    Console.WriteLine("(on to the hall)");
                    yield return "hall";
                    Console.WriteLine("(the path ends)");
                }
                """,
                """
                This prints:

                ```text
                (the path begins)
                You enter the gate.
                (on to the hall)
                You enter the hall.
                (the path ends)
                ```

                Each yield return pauses Path, and each turn of the loop starts it again. So Path's lines and the loop's lines take turns. The last line of Path runs when foreach asks for a third room: Path reaches its end instead of another yield return, and the sequence is over.

                **Try this:** add a third room, the crypt, with a line of its own before it.
                """),
            new WorkedExample(
                "The squares around the hero",
                """
                foreach (var (x, y) in Around(0, 2))
                {
                    Console.WriteLine($"({x}, {y})");
                }

                IEnumerable<(int X, int Y)> Around(int x, int y)
                {
                    if (y > 0)
                    {
                        yield return (x, y - 1);
                    }

                    if (x < 4)
                    {
                        yield return (x + 1, y);
                    }

                    if (y < 4)
                    {
                        yield return (x, y + 1);
                    }

                    if (x > 0)
                    {
                        yield return (x - 1, y);
                    }
                }
                """,
                """
                This prints:

                ```text
                (0, 1)
                (1, 2)
                (0, 3)
                ```

                The map is 5 squares by 5, from 0 to 4 each way, with y going down the screen. Around yields the square to the north, east, south and west of the hero, each in an if, so a square off the edge of the map is never yielded. The hero is on the west edge, at x = 0, so there's no square to the west. Each item is a tuple (lesson 1.16.5), deconstructed by the foreach.

                **Try this:** call `Around(4, 4)`, the bottom-right corner. Only two squares come out.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(string.Join(" ", Chant()));

                IEnumerable<string> Chant()
                {
                    yield return "fire";
                    yield return "and";
                    yield return "ash";
                }
                """,
                "What does this print?",
                ["fire and ash", "fire", "ash", "Error: Chant doesn't return anything"],
                0,
                "Chant is an iterator, so its yield returns make a sequence of three strings. string.Join takes any sequence and joins them with spaces."),
            new PredictQuestion(
                """
                foreach (int n in Numbers())
                {
                    Console.WriteLine($"got {n}");
                }

                IEnumerable<int> Numbers()
                {
                    Console.WriteLine("start");
                    yield return 1;
                    Console.WriteLine("middle");
                    yield return 2;
                }
                """,
                "What is the third line printed?",
                ["middle", "got 1", "got 2", "start"],
                0,
                "The lines take turns: start, then got 1, then the iterator carries on and prints middle, then got 2."),
            new PredictQuestion(
                """
                Console.WriteLine(string.Join(", ", UpTo(10)));

                IEnumerable<int> UpTo(int limit)
                {
                    int n = 1;
                    while (true)
                    {
                        if (n > limit)
                        {
                            yield break;
                        }

                        yield return n;
                        n *= 2;
                    }
                }
                """,
                "What does this print?",
                ["1, 2, 4, 8", "1, 2, 4, 8, 16", "2, 4, 8", "Nothing: while (true) never ends"],
                0,
                "n doubles each time: 1, 2, 4, 8. When it reaches 16, which is more than 10, yield break ends the sequence, so the loop stops too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.4.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Count up",
                Prompt = """
                    Write an iterator `CountUp` that takes a number and yields 1, 2 and so on up to it, using a for loop and yield return. Walk `CountUp(3)` with a foreach:

                    ```text
                    Step 1
                    Step 2
                    Step 3
                    ```
                    """,
                ExpectedOutput = "Step 1\nStep 2\nStep 3",
                MustContain = ["IEnumerable<int>", "yield return", "CountUp(3)"],
                MustNotContain = ["List<int>", "Step 1"],
                Hint = "IEnumerable<int> CountUp(int to) has a for loop from 1 to `to`, with yield return i; inside. The foreach prints $\"Step {step}\".",
                Solution = """
                    foreach (int step in CountUp(3))
                    {
                        Console.WriteLine($"Step {step}");
                    }

                    IEnumerable<int> CountUp(int to)
                    {
                        for (int i = 1; i <= to; i++)
                        {
                            yield return i;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The night watches",
                Prompt = """
                    Write an iterator `Watches` with three yield returns, one after another: `dusk`, `midnight` and `dawn`. Don't use an array or a list. Print them with string.Join:

                    ```text
                    Watches: dusk, midnight, dawn
                    ```
                    """,
                ExpectedOutput = "Watches: dusk, midnight, dawn",
                MustContain = ["IEnumerable<string>", "yield return \"dusk\""],
                MustNotContain = ["string[]", "List<", "dusk, midnight"],
                Hint = "An iterator can be nothing but yield returns, one per line. string.Join(\", \", Watches()) walks it.",
                Solution = """
                    Console.WriteLine($"Watches: {string.Join(", ", Watches())}");

                    IEnumerable<string> Watches()
                    {
                        yield return "dusk";
                        yield return "midnight";
                        yield return "dawn";
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.4.e3",
                Tier = ExerciseTier.Core,
                Title = "No list needed",
                Prompt = """
                    Costs builds a list of prices, each double the one before, and returns it. Turn it into an iterator: give it the return type `IEnumerable<int>`, and yield each price instead of adding it to a list. It should still print:

                    ```text
                    10 gold
                    20 gold
                    40 gold
                    ```
                    """,
                StarterCode = """
                    foreach (int cost in Costs(3))
                    {
                        Console.WriteLine($"{cost} gold");
                    }

                    List<int> Costs(int count)
                    {
                        List<int> costs = [];
                        int price = 10;
                        for (int i = 0; i < count; i++)
                        {
                            costs.Add(price);
                            price *= 2;
                        }

                        return costs;
                    }
                    """,
                ExpectedOutput = "10 gold\n20 gold\n40 gold",
                MustContain = ["IEnumerable<int> Costs", "yield return price"],
                MustNotContain = ["List<int>", "return costs"],
                Hint = "Three changes: the return type, costs.Add(price) becomes yield return price;, and the list and its return go.",
                Solution = """
                    foreach (int cost in Costs(3))
                    {
                        Console.WriteLine($"{cost} gold");
                    }

                    IEnumerable<int> Costs(int count)
                    {
                        int price = 10;
                        for (int i = 0; i < count; i++)
                        {
                            yield return price;
                            price *= 2;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Until the pit",
                Prompt = """
                    Write an iterator `RoomsBefore` that takes an array of rooms and the name of a room that blocks the way. It yields each room, but when it reaches the blocking room it stops with yield break. Walk it over this array, with the pit blocking the way, then print `The way is blocked.`:

                    ```
                    string[] rooms = ["gate", "hall", "pit", "crypt"];
                    ```

                    ```text
                    You pass the gate.
                    You pass the hall.
                    The way is blocked.
                    ```
                    """,
                ExpectedOutput = "You pass the gate.\nYou pass the hall.\nThe way is blocked.",
                MustContain = ["yield break", "yield return"],
                MustNotContain = ["You pass the gate"],
                Hint = "A foreach over the rooms, with if (room == blocked) { yield break; } before yield return room;.",
                Solution = """
                    string[] rooms = ["gate", "hall", "pit", "crypt"];

                    foreach (string room in RoomsBefore(rooms, "pit"))
                    {
                        Console.WriteLine($"You pass the {room}.");
                    }

                    Console.WriteLine("The way is blocked.");

                    IEnumerable<string> RoomsBefore(string[] path, string blocked)
                    {
                        foreach (string room in path)
                        {
                            if (room == blocked)
                            {
                                yield break;
                            }

                            yield return room;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: blow by blow",
                Prompt = """
                    Without looking back, write an iterator `Hits` that takes a hero's health and the damage of each blow. While the health is above 0, it takes one blow off, never going below 0, and yields the health that's left. Print `Hits(20, 7)` with string.Join:

                    ```text
                    Health: 13, 6, 0
                    ```
                    """,
                ExpectedOutput = "Health: 13, 6, 0",
                MustContain = ["IEnumerable<int> Hits", "yield return", "Hits(20, 7)"],
                MustNotContain = ["13, 6, 0", "List<"],
                Hint = "while (health > 0) { health = Math.Max(0, health - damage); yield return health; }. Math.Max keeps it from going below 0.",
                Solution = """
                    Console.WriteLine($"Health: {string.Join(", ", Hits(20, 7))}");

                    IEnumerable<int> Hits(int health, int damage)
                    {
                        while (health > 0)
                        {
                            health = Math.Max(0, health - damage);
                            yield return health;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Heroes, then companions",
                Prompt = """
                    Write an iterator `Everyone` that takes an array of heroes and an array of companions, and yields each hero with ` (hero)` after the name, then each companion with ` (companion)`. Use two foreach loops in the one iterator. Walk it with these arrays:

                    ```
                    string[] heroes = ["Ayla", "Bram"];
                    string[] companions = ["Rook"];
                    ```

                    ```text
                    Ayla (hero)
                    Bram (hero)
                    Rook (companion)
                    ```
                    """,
                ExpectedOutput = "Ayla (hero)\nBram (hero)\nRook (companion)",
                MustContain = ["IEnumerable<string> Everyone", "yield return"],
                MustNotContain = ["Ayla (hero)", "List<"],
                Hint = "The first foreach yields $\"{hero} (hero)\" for each hero. When it finishes, the iterator carries straight on into the second foreach.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram"];
                    string[] companions = ["Rook"];

                    foreach (string member in Everyone(heroes, companions))
                    {
                        Console.WriteLine(member);
                    }

                    IEnumerable<string> Everyone(string[] party, string[] followers)
                    {
                        foreach (string hero in party)
                        {
                            yield return $"{hero} (hero)";
                        }

                        foreach (string companion in followers)
                        {
                            yield return $"{companion} (companion)";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hours of the watch",
                Prompt = """
                    Write an iterator `Hours` that takes the hour the watch starts and how many hours it lasts, and yields each hour as `22:00`, wrapping round after 23 to 00. Use % 24, and the D2 format so single digits get a 0 in front. Print `Hours(22, 4)`:

                    ```text
                    Watch hours: 22:00, 23:00, 00:00, 01:00
                    ```
                    """,
                ExpectedOutput = "Watch hours: 22:00, 23:00, 00:00, 01:00",
                MustContain = ["IEnumerable<string> Hours", "yield return", "% 24", "Hours(22, 4)"],
                MustNotContain = ["00:00, 01:00"],
                Hint = "In a for loop from 0 to count - 1, the hour is (start + i) % 24. Yield it as $\"{hour:D2}:00\".",
                Solution = """
                    Console.WriteLine($"Watch hours: {string.Join(", ", Hours(22, 4))}");

                    IEnumerable<string> Hours(int start, int count)
                    {
                        for (int i = 0; i < count; i++)
                        {
                            int hour = (start + i) % 24;
                            yield return $"{hour:D2}:00";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The guard's patrol",
                Prompt = """
                    A guard walks up and down a corridor of rooms, turning round at each end. Write an iterator `Patrol` that takes the corridor, an array of rooms, and a number of steps, and yields the room the guard is in at each step, starting at the first room. Print two patrols:

                    ```
                    string[] corridor = ["gate", "hall", "stair"];
                    ```

                    ```text
                    Patrol: gate, hall, stair, hall, gate, hall
                    Patrol: well, yard, well, yard, well
                    ```

                    The first is `Patrol(corridor, 6)`; the second is `Patrol(["well", "yard"], 5)`.
                    """,
                ExpectedOutput = "Patrol: gate, hall, stair, hall, gate, hall\nPatrol: well, yard, well, yard, well",
                MustContain = ["IEnumerable<string> Patrol", "yield return", "Patrol(corridor, 6)"],
                MustNotContain = ["gate, hall, stair", "well, yard, well"],
                Hint = "Keep the guard's place and a direction, 1 or -1. At each step, yield the room at the place. Then, if the next place would be off either end, turn round by flipping the direction, and move one place.",
                Solution = """
                    string[] corridor = ["gate", "hall", "stair"];

                    Console.WriteLine($"Patrol: {string.Join(", ", Patrol(corridor, 6))}");
                    Console.WriteLine($"Patrol: {string.Join(", ", Patrol(["well", "yard"], 5))}");

                    IEnumerable<string> Patrol(string[] rooms, int steps)
                    {
                        int place = 0;
                        int direction = 1;
                        for (int step = 0; step < steps; step++)
                        {
                            yield return rooms[place];

                            int next = place + direction;
                            if (next < 0 || next >= rooms.Length)
                            {
                                direction = -direction;
                            }

                            place += direction;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.4.4.d1",
                Prompt = """
                    This program should print each room's exits, with none at all for the cellar:

                    ```text
                    hall: north, east
                    cellar:
                    ```

                    It doesn't compile: error **CS1622** says Cannot return a value from an iterator. Use the yield return statement to return a value, or yield break to end the iteration.
                    """,
                BrokenCode = """
                    Console.WriteLine($"hall: {string.Join(", ", Exits("hall"))}");
                    Console.WriteLine($"cellar: {string.Join(", ", Exits("cellar"))}");

                    IEnumerable<string> Exits(string room)
                    {
                        if (room == "cellar")
                        {
                            return new List<string>();
                        }

                        yield return "north";
                        yield return "east";
                    }
                    """,
                ExpectedOutput = "hall: north, east\ncellar:",
                Hint = "An iterator never returns a collection. To end its sequence early, with no items, it uses yield break.",
                Solution = """
                    Console.WriteLine($"hall: {string.Join(", ", Exits("hall"))}");
                    Console.WriteLine($"cellar: {string.Join(", ", Exits("cellar"))}");

                    IEnumerable<string> Exits(string room)
                    {
                        if (room == "cellar")
                        {
                            yield break;
                        }

                        yield return "north";
                        yield return "east";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an iterator?",
                null,
                ["A method that gives back a sequence one item at a time with yield return, carrying on from where it stopped each time", "A loop that counts from 1 upwards", "A list that can only be read", "Another name for foreach"],
                0,
                "An iterator makes a sequence without building a collection: each yield return hands one item over."),
            new QuizQuestion(
                "What does yield return do?",
                null,
                ["Gives back the next item of the sequence, then pauses the iterator until another item is asked for", "Ends the method and gives back one value", "Adds an item to a hidden list, which is returned at the end", "Ends the sequence"],
                0,
                "The iterator stops at each yield return, with its variables kept, and carries on from there when the next item is wanted."),
            new QuizQuestion(
                "What does yield break do?",
                null,
                ["Ends the sequence there, the way return ends an ordinary method", "Skips one item and carries on", "Leaves the foreach that's walking the iterator, but not the iterator", "Starts the sequence again from the beginning"],
                0,
                "After yield break, the sequence has no more items, so whatever is walking it finishes."),
            new QuizQuestion(
                "What happens when this compiles?",
                "IEnumerable<int> Rolls()\n{\n    yield return 4;\n    return new List<int>();\n}",
                ["Error CS1622: an iterator can't return a value", "It gives back 4 and then an empty list", "It gives back an empty list", "Error CS1624: IEnumerable<int> isn't an iterator type"],
                0,
                "An iterator's items come only from yield return. To end it, use yield break."),
            new QuizQuestion(
                "Which return type can an iterator like this one have?",
                "____ Names()\n{\n    yield return \"Ayla\";\n}",
                ["IEnumerable<string>", "List<string>", "string[]", "string"],
                0,
                "An iterator must give back an iterator interface type. List<string> or string[] would be CS1624."),
        ],
        RecapCards =
        [
            new RecapCard("3.4.4.c1", "What is an iterator?", "A method that gives back a sequence one item at a time with yield return, carrying on from where it stopped each time. Its return type is IEnumerable<T>."),
            new RecapCard("3.4.4.c2", "What does yield return do?", "It gives back the next item of the iterator's sequence, then pauses the iterator until the next item is asked for."),
            new RecapCard("3.4.4.c3", "How do you end an iterator's sequence early?", "With yield break;. Reaching the end of the method ends it too. An iterator can't use return: that's CS1622."),
            new RecapCard("3.4.4.c4", "When does an iterator's code run?", "Bit by bit, as items are asked for: each time, it runs from where it paused to the next yield return."),
        ],
    };

    private static LessonContent LazySequences() => new()
    {
        LessonId = "3.4.5",
        Concept = """
            An iterator does no work until its items are asked for, and then only as much as is asked for. That's **lazy evaluation**: doing work only when its result is needed, instead of all at once up front. A List is the opposite: every item is made and stored before anyone looks at the first.

            **Why you'd want it.** Some sequences are huge, or never end: the XP needed for every level, the turns of a fight that goes on until someone falls, the rooms of a cave that goes on and on. A lazy sequence can describe all of them, and the code that walks it decides how far to go. Work that's never wanted, such as searching more rooms once the treasure is found, is never done.

            Think of a cook who cooks each dish when it's ordered, rather than cooking the whole menu when the inn opens. Nothing goes to waste, and the menu can be as long as she likes. But each dish is cooked when it's ordered, and if two tables order the same dish, it's cooked twice.

            **A sequence with no end:**

            ```
            int level = 2;
            foreach (int xp in XpTable())
            {
                Console.WriteLine($"Level {level}: {xp} XP");
                if (level == 5)
                {
                    break;
                }

                level++;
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

            ```text
            Level 2: 165 XP
            Level 3: 181 XP
            Level 4: 199 XP
            Level 5: 218 XP
            ```

            **Piece by piece:**

            - XpTable's loop is `while (true)`, so it would go on for ever. But it pauses at each yield return, and only carries on when the next item is wanted.
            - Each level needs a tenth more XP than the one before, so `xp += xp / 10` works out the next one. Integer division (lesson 1.10.1) drops any fraction.
            - The foreach asks for four items, then breaks. Once nothing asks for more, the iterator never runs again: it works out four numbers and stops.

            **Calling it runs nothing.** Calling an iterator only makes the sequence. None of its code runs until something walks it:

            ```
            IEnumerable<string> search = Search();
            Console.WriteLine("Nothing searched yet.");
            foreach (string room in search)
            {
                Console.WriteLine($"Found: {room}");
                break;
            }

            IEnumerable<string> Search()
            {
                Console.WriteLine("Searching the cellar...");
                yield return "cellar";
                Console.WriteLine("Searching the crypt...");
                yield return "crypt";
            }
            ```

            ```text
            Nothing searched yet.
            Searching the cellar...
            Found: cellar
            ```

            The crypt is never searched, because nothing asked for a second room.

            **Every walk starts again.** Walk a lazy sequence twice, and the iterator runs twice, from the beginning: all its work is done again. If you need the items more than once, walk it once and keep them: `List<string> found = new List<string>(Search());` runs Search to the end and stores what it gave.

            **It reads its sources late.** An iterator that walks a list reads the list when it's walked, not when it's called, so it sees changes made in between. And changing that list while the iterator is walking it stops the program with an InvalidOperationException, as changing a list inside its own foreach does (lesson 3.1.7).

            **The rules:**

            1. Calling an iterator runs none of its code. Its code runs as items are asked for, a piece at a time.
            2. A lazy sequence can be endless, so the code walking it must stop: with break, a count, or a condition.
            3. Stopping early stops the work: what's never asked for is never done.
            4. Every walk starts again from the beginning and does the work again. Keep items you need twice in a list.
            5. A lazy sequence reads its sources when it's walked, so it sees changes made after it was made.

            **Common mistakes:**

            - Walking an endless sequence to its end, with string.Join, `new List<T>(...)` or a foreach with no break. It never finishes.
            - Expecting a message or a check inside an iterator to happen when it's called.
            - Walking an expensive sequence twice, and doing all its work twice.
            - Changing a list while a lazy sequence made from it is being walked: InvalidOperationException, Collection was modified.
            """,
        UnderTheHood = """
            **Why it's lazy.** The object the compiler writes for an iterator (lesson 3.4.4) only runs your code inside MoveNext. Making it stores the arguments, and that's all. So nothing happens until a foreach, string.Join or anything else starts calling MoveNext, and nothing more happens once they stop.

            **Each walk gets a fresh start.** Every foreach calls GetEnumerator, and for an iterator that gives back an enumerator starting from the top of your method, with the arguments as they were first given. That's why a second walk does all the work again: nothing from the first walk is kept.

            **Little memory, whatever the length.** A lazy sequence keeps only what the iterator needs right now: its local variables and its place. An endless XP table takes no more memory than one with four levels. A List of a million items holds all million at once.

            **Stopping early is tidy.** When a foreach ends early, with break or return, it tidies the enumerator up, as lesson 3.4.1 said. For an iterator, that simply ends it where it paused.

            **Coming up.** LINQ, in unit 3.8, is built from lazy sequences like these. Lesson 3.8.9 shows the same idea from LINQ's side, where it's called deferred execution.
            """,
        Examples =
        [
            new WorkedExample(
                "The XP table that never ends",
                """
                int level = 2;
                foreach (int xp in XpTable())
                {
                    Console.WriteLine($"Level {level}: {xp} XP");
                    if (level == 5)
                    {
                        break;
                    }

                    level++;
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
                """,
                """
                This prints the XP for levels 2 to 5: 165, 181, 199 and 218.

                XpTable describes every level there could ever be, but it only works out the ones that are asked for. The foreach asks for one at a time, prints it, and breaks after level 5. From then on, nothing calls MoveNext, so the while (true) loop never takes another step. The table could be endless because the code walking it isn't.

                **Try this:** change the 5 to 10. The same iterator gives you more levels, with no change to it at all.
                """),
            new WorkedExample(
                "Search until you find it",
                """
                string[] rooms = ["gate", "hall", "vault", "crypt"];

                foreach (string room in Search(rooms))
                {
                    if (room == "vault")
                    {
                        Console.WriteLine($"Treasure in the {room}!");
                        break;
                    }
                }

                IEnumerable<string> Search(string[] places)
                {
                    foreach (string place in places)
                    {
                        Console.WriteLine($"(searching the {place})");
                        yield return place;
                    }
                }
                """,
                """
                This prints:

                ```text
                (searching the gate)
                (searching the hall)
                (searching the vault)
                Treasure in the vault!
                ```

                Search would search every room, but each search only happens when the next room is asked for. Once the treasure is found, the foreach breaks, so the crypt is never searched. If Search filled a List first, all four searches would happen before the loop even started.

                **Try this:** look for the `crypt` instead. Now all four rooms are searched.
                """),
            new WorkedExample(
                "Twice the walking, twice the work",
                """
                IEnumerable<string> found = Search();
                Console.WriteLine(string.Join(", ", found));
                Console.WriteLine(string.Join(", ", found));

                List<string> kept = new List<string>(Search());
                Console.WriteLine(string.Join(", ", kept));
                Console.WriteLine(string.Join(", ", kept));

                IEnumerable<string> Search()
                {
                    Console.WriteLine("(searching)");
                    yield return "cellar";
                    yield return "crypt";
                }
                """,
                """
                This prints:

                ```text
                (searching)
                cellar, crypt
                (searching)
                cellar, crypt
                (searching)
                cellar, crypt
                cellar, crypt
                ```

                `found` is lazy, so each string.Join walks it, and each walk runs Search from the top: it searches twice. `new List<string>(Search())` walks it once, there and then, and keeps the two rooms, so printing the list twice searches only once. string.Join walks a whole sequence before it gives back the joined string, which is why each `(searching)` line comes before its rooms.

                **Try this:** print `found` a third time, and count the searches.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                IEnumerable<int> rolls = Rolls();
                Console.WriteLine("Ready");

                IEnumerable<int> Rolls()
                {
                    Console.WriteLine("Rolling");
                    yield return 4;
                }
                """,
                "What does this print?",
                ["Ready", "Rolling, then Ready", "Ready, then Rolling", "Rolling"],
                0,
                "Calling Rolls only makes the sequence. Nothing ever walks it, so its code never runs, and Rolling is never printed."),
            new PredictQuestion(
                """
                int count = 0;
                foreach (int n in Forever())
                {
                    count++;
                    if (n >= 3)
                    {
                        break;
                    }
                }

                Console.WriteLine(count);

                IEnumerable<int> Forever()
                {
                    int n = 0;
                    while (true)
                    {
                        n++;
                        yield return n;
                    }
                }
                """,
                "What does this print?",
                ["3", "4", "Nothing: the program never ends", "0"],
                0,
                "Forever yields 1, 2, 3 and would go on, but the foreach breaks after 3, so only three items are ever made."),
            new PredictQuestion(
                """
                List<int> gold = [5];
                IEnumerable<int> doubled = Double(gold);
                gold.Add(10);
                Console.WriteLine(string.Join(", ", doubled));

                IEnumerable<int> Double(List<int> amounts)
                {
                    foreach (int amount in amounts)
                    {
                        yield return amount * 2;
                    }
                }
                """,
                "What does this print?",
                ["10, 20", "10", "5, 10", "20"],
                0,
                "Double reads the list when it's walked, by string.Join, and by then 10 has been added. So both amounts are doubled."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.4.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Turns without end",
                Prompt = """
                    Write an iterator `Turns` with a `while (true)` loop that yields 1, 2, 3 and so on for ever. Walk it with a foreach that prints each turn and breaks after turn 4:

                    ```text
                    Turn 1
                    Turn 2
                    Turn 3
                    Turn 4
                    ```
                    """,
                ExpectedOutput = "Turn 1\nTurn 2\nTurn 3\nTurn 4",
                MustContain = ["while (true)", "yield return", "break;"],
                MustNotContain = ["Turn 1", "List<"],
                Hint = "Turns keeps a counter: add 1, then yield it, inside while (true). In the foreach, print the turn, then if (turn == 4) break;.",
                Solution = """
                    foreach (int turn in Turns())
                    {
                        Console.WriteLine($"Turn {turn}");
                        if (turn == 4)
                        {
                            break;
                        }
                    }

                    IEnumerable<int> Turns()
                    {
                        int turn = 0;
                        while (true)
                        {
                            turn++;
                            yield return turn;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Doors that open when you reach them",
                Prompt = """
                    Write an iterator `Doors` that prints `(opening the red door)` then yields `red`, and prints `(opening the blue door)` then yields `blue`. Keep `Doors()` in a variable, print `Doors ready.`, and then walk the variable, printing `Through the COLOUR door.` for each:

                    ```text
                    Doors ready.
                    (opening the red door)
                    Through the red door.
                    (opening the blue door)
                    Through the blue door.
                    ```
                    """,
                ExpectedOutput = "Doors ready.\n(opening the red door)\nThrough the red door.\n(opening the blue door)\nThrough the blue door.",
                MustContain = ["IEnumerable<string> doors = Doors();", "yield return \"red\""],
                MustNotContain = ["Through the red"],
                Hint = "Doors() runs none of its code when it's called, so Doors ready. comes first. Each (opening ...) line is printed only when the foreach asks for that door.",
                Solution = """
                    IEnumerable<string> doors = Doors();
                    Console.WriteLine("Doors ready.");

                    foreach (string door in doors)
                    {
                        Console.WriteLine($"Through the {door} door.");
                    }

                    IEnumerable<string> Doors()
                    {
                        Console.WriteLine("(opening the red door)");
                        yield return "red";
                        Console.WriteLine("(opening the blue door)");
                        yield return "blue";
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Search the chest once",
                Prompt = """
                    This program walks the lazy loot sequence twice, so it searches the chest twice. Keep the loot in a `List<string>` made from `Search()`, so the chest is searched once:

                    ```text
                    Searching the chest...
                    Found: ruby, dagger
                    Taking: ruby, dagger
                    ```
                    """,
                StarterCode = """
                    IEnumerable<string> loot = Search();
                    Console.WriteLine($"Found: {string.Join(", ", loot)}");
                    Console.WriteLine($"Taking: {string.Join(", ", loot)}");

                    IEnumerable<string> Search()
                    {
                        Console.WriteLine("Searching the chest...");
                        yield return "ruby";
                        yield return "dagger";
                    }
                    """,
                ExpectedOutput = "Searching the chest...\nFound: ruby, dagger\nTaking: ruby, dagger",
                MustContain = ["List<string> loot"],
                Hint = "new List<string>(Search()) walks the sequence once, there and then, and keeps the items. After that, printing the list twice searches nothing.",
                Solution = """
                    List<string> loot = new List<string>(Search());
                    Console.WriteLine($"Found: {string.Join(", ", loot)}");
                    Console.WriteLine($"Taking: {string.Join(", ", loot)}");

                    IEnumerable<string> Search()
                    {
                        Console.WriteLine("Searching the chest...");
                        yield return "ruby";
                        yield return "dagger";
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Stop at the treasure",
                Prompt = """
                    Write an iterator `Search` that takes an array of rooms and, for each one, prints `(searching the ROOM)` and then yields it. Walk it over this array, and when the vault comes out, print `Treasure in the vault!` and break, so the crypt is never searched:

                    ```
                    string[] rooms = ["gate", "hall", "vault", "crypt"];
                    ```

                    ```text
                    (searching the gate)
                    (searching the hall)
                    (searching the vault)
                    Treasure in the vault!
                    ```
                    """,
                ExpectedOutput = "(searching the gate)\n(searching the hall)\n(searching the vault)\nTreasure in the vault!",
                MustContain = ["yield return", "break;", "Search(rooms)"],
                MustNotContain = ["(searching the gate)", "List<"],
                Hint = "The searching message goes inside the iterator, just before yield return. Stopping the foreach stops the searching.",
                Solution = """
                    string[] rooms = ["gate", "hall", "vault", "crypt"];

                    foreach (string room in Search(rooms))
                    {
                        if (room == "vault")
                        {
                            Console.WriteLine("Treasure in the vault!");
                            break;
                        }
                    }

                    IEnumerable<string> Search(string[] places)
                    {
                        foreach (string place in places)
                        {
                            Console.WriteLine($"(searching the {place})");
                            yield return place;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the XP table",
                Prompt = """
                    Without looking back, write an endless iterator `XpTable` that starts at 165 XP and adds a tenth each level, with `xp += xp / 10`. Walk it to print the XP for levels 2 to 6, then stop:

                    ```text
                    Level 2: 165 XP
                    Level 3: 181 XP
                    Level 4: 199 XP
                    Level 5: 218 XP
                    Level 6: 239 XP
                    ```
                    """,
                ExpectedOutput = "Level 2: 165 XP\nLevel 3: 181 XP\nLevel 4: 199 XP\nLevel 5: 218 XP\nLevel 6: 239 XP",
                MustContain = ["while (true)", "yield return", "xp / 10"],
                MustNotContain = ["181", "239", "List<"],
                Hint = "Keep a level variable outside the foreach, starting at 2. Print, break when it's 6, and otherwise add 1.",
                Solution = """
                    int level = 2;
                    foreach (int xp in XpTable())
                    {
                        Console.WriteLine($"Level {level}: {xp} XP");
                        if (level == 6)
                        {
                            break;
                        }

                        level++;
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
                    """,
            },
            new Exercise
            {
                Id = "3.4.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Dawn, day, dusk, night",
                Prompt = """
                    Write an iterator `Cycle` that takes an array of the day's phases and yields them in order, over and over for ever: a foreach inside a `while (true)`. Collect the first six phases into a list, breaking once it holds six, and print them:

                    ```
                    string[] phases = ["dawn", "day", "dusk", "night"];
                    ```

                    ```text
                    dawn, day, dusk, night, dawn, day
                    ```
                    """,
                ExpectedOutput = "dawn, day, dusk, night, dawn, day",
                MustContain = ["while (true)", "yield return", "break;", "Cycle(phases)"],
                MustNotContain = ["night, dawn"],
                Hint = "In the walking foreach, Add each phase to a List<string>, then break when its Count is 6. Without the break, the program never ends.",
                Solution = """
                    string[] phases = ["dawn", "day", "dusk", "night"];

                    List<string> firstSix = [];
                    foreach (string phase in Cycle(phases))
                    {
                        firstSix.Add(phase);
                        if (firstSix.Count == 6)
                        {
                            break;
                        }
                    }

                    Console.WriteLine(string.Join(", ", firstSix));

                    IEnumerable<string> Cycle(string[] parts)
                    {
                        while (true)
                        {
                            foreach (string part in parts)
                            {
                                yield return part;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ready when you call",
                Prompt = """
                    Write an iterator `Ready` that takes a `List<string>` of the party and yields `NAME is ready.` for each member. Make `Ready(party)` into a variable while the party is only Ayla and Bram, then Add Cole to the party, then walk the variable. Cole is ready too, because the iterator reads the list when it's walked:

                    ```text
                    Ayla is ready.
                    Bram is ready.
                    Cole is ready.
                    ```
                    """,
                ExpectedOutput = "Ayla is ready.\nBram is ready.\nCole is ready.",
                MustContain = ["IEnumerable<string> call = Ready(party);", "party.Add(\"Cole\")", "yield return"],
                MustNotContain = ["Cole is ready", "[\"Ayla\", \"Bram\", \"Cole\"]"],
                Hint = "Start with List<string> party = [\"Ayla\", \"Bram\"];, then IEnumerable<string> call = Ready(party);, and only then party.Add(\"Cole\");.",
                Solution = """
                    List<string> party = ["Ayla", "Bram"];
                    IEnumerable<string> call = Ready(party);
                    party.Add("Cole");

                    foreach (string line in call)
                    {
                        Console.WriteLine(line);
                    }

                    IEnumerable<string> Ready(List<string> members)
                    {
                        foreach (string member in members)
                        {
                            yield return $"{member} is ready.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A bed for the night",
                Prompt = """
                    The inn has 2 floors of 3 rooms. Write an iterator `Beds` that takes the number of floors and rooms per floor, and yields every room as a tuple `(int Floor, int Room)`, floor by floor, using two nested for loops. Keep the taken rooms in a set:

                    ```
                    HashSet<(int Floor, int Room)> taken = [(1, 1), (1, 2), (1, 3), (2, 1)];
                    ```

                    For each of Ayla, Bram and Cole, walk `Beds(2, 3)` from the start, counting the rooms you check, and book the first free one: `taken.Add` gives back true for a free room, and marks it taken. Stop walking as soon as a room is booked. If none is free, say the inn is full:

                    ```text
                    Ayla: floor 2, room 2 (checked 5)
                    Bram: floor 2, room 3 (checked 6)
                    Cole: the inn is full (checked 6)
                    ```
                    """,
                ExpectedOutput = "Ayla: floor 2, room 2 (checked 5)\nBram: floor 2, room 3 (checked 6)\nCole: the inn is full (checked 6)",
                MustContain = ["IEnumerable<(int Floor, int Room)> Beds", "yield return", "break;", "taken.Add("],
                MustNotContain = ["(checked 5)", "floor 2, room 2"],
                Hint = "For each traveller, start a count at 0 and a bool booked at false. In the foreach over Beds(2, 3), add 1 to the count; if taken.Add((floor, room)) is true, print the booking, set booked and break. After the foreach, if nothing was booked, the inn is full.",
                Solution = """
                    HashSet<(int Floor, int Room)> taken = [(1, 1), (1, 2), (1, 3), (2, 1)];
                    string[] travellers = ["Ayla", "Bram", "Cole"];

                    foreach (string traveller in travellers)
                    {
                        int looked = 0;
                        bool booked = false;
                        foreach (var (floor, room) in Beds(2, 3))
                        {
                            looked++;
                            if (taken.Add((floor, room)))
                            {
                                Console.WriteLine($"{traveller}: floor {floor}, room {room} (checked {looked})");
                                booked = true;
                                break;
                            }
                        }

                        if (!booked)
                        {
                            Console.WriteLine($"{traveller}: the inn is full (checked {looked})");
                        }
                    }

                    IEnumerable<(int Floor, int Room)> Beds(int floors, int roomsPerFloor)
                    {
                        for (int floor = 1; floor <= floors; floor++)
                        {
                            for (int room = 1; room <= roomsPerFloor; room++)
                            {
                                yield return (floor, room);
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
                Id = "3.4.5.d1",
                Prompt = """
                    The rooms should be loaded before the game says it's ready, but `Loading rooms...` comes after `Ready.`, because the loading only happens when the rooms are walked. Make the loading happen up front, by keeping the rooms in a list:

                    ```text
                    Loading rooms...
                    Ready.
                    gate
                    hall
                    ```
                    """,
                BrokenCode = """
                    IEnumerable<string> rooms = LoadRooms();
                    Console.WriteLine("Ready.");
                    foreach (string room in rooms)
                    {
                        Console.WriteLine(room);
                    }

                    IEnumerable<string> LoadRooms()
                    {
                        Console.WriteLine("Loading rooms...");
                        yield return "gate";
                        yield return "hall";
                    }
                    """,
                ExpectedOutput = "Loading rooms...\nReady.\ngate\nhall",
                Hint = "Calling an iterator runs none of its code. Something has to walk it before Ready. is printed, and new List<string>(...) walks it to the end.",
                Solution = """
                    List<string> rooms = new List<string>(LoadRooms());
                    Console.WriteLine("Ready.");
                    foreach (string room in rooms)
                    {
                        Console.WriteLine(room);
                    }

                    IEnumerable<string> LoadRooms()
                    {
                        Console.WriteLine("Loading rooms...");
                        yield return "gate";
                        yield return "hall";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is lazy evaluation?",
                null,
                ["Doing work only when its result is needed, instead of all at once up front", "Doing all the work up front, so it's ready later", "Skipping work that's too slow", "Running a loop more slowly to save memory"],
                0,
                "A lazy sequence works out each item only when it's asked for, and nothing more."),
            new QuizQuestion(
                "When does the code inside an iterator run?",
                null,
                ["A piece at a time, as its items are asked for", "All of it, as soon as the method is called", "When the program ends", "Only the first time it's walked"],
                0,
                "Calling the iterator only makes the sequence. Each item asked for runs it on to the next yield return."),
            new QuizQuestion(
                "XpTable() yields XP for every level, for ever. What happens here?",
                "Console.WriteLine(string.Join(\", \", XpTable()));",
                ["It never finishes: string.Join walks to the end, and there is no end", "It prints the first ten levels", "Error: an endless iterator can't be joined", "It prints nothing, because the sequence is lazy"],
                0,
                "string.Join walks a whole sequence. Endless sequences must be walked by code that stops, such as a foreach with a break."),
            new QuizQuestion(
                "A lazy sequence is walked twice. What happens to the work its iterator does?",
                null,
                ["It's done twice: each walk starts the iterator again from the beginning", "It's done once, and the items are kept for the second walk", "The second walk is empty", "The second walk carries on where the first stopped"],
                0,
                "Nothing from the first walk is kept. To do the work once, keep the items in a list: new List<T>(sequence)."),
            new QuizQuestion(
                "An iterator walks a list. The list gets a new item after the iterator is called, but before it's walked. Is the new item in the sequence?",
                null,
                ["Yes: the iterator reads the list when it's walked", "No: the iterator copied the list when it was called", "Only if the list is a read-only view", "It stops the program with an exception"],
                0,
                "Lazy sequences read their sources late. Only changing the list while it's being walked stops the program."),
        ],
        RecapCards =
        [
            new RecapCard("3.4.5.c1", "What is lazy evaluation?", "Doing work only when its result is needed, instead of all at once up front. Iterators are lazy: each item is worked out when it's asked for."),
            new RecapCard("3.4.5.c2", "How do you use an endless sequence safely?", "Walk it with code that stops, such as a foreach with a break or a count. Never pass it to something that walks to the end, such as string.Join."),
            new RecapCard("3.4.5.c3", "What happens when you walk a lazy sequence twice?", "The iterator runs twice, from the beginning, and does all its work again."),
            new RecapCard("3.4.5.c4", "How do you run a lazy sequence once and keep its items?", "Make a list from it: new List<T>(sequence) walks it to the end and stores the items."),
        ],
    };

    private static LessonContent YourOwnCollectionWithAnIterator() => new()
    {
        LessonId = "3.4.6",
        Concept = """
            All Part, you've used .NET's collections. Sometimes a game needs its own: a Party with its own rules, such as no repeats and no more than four, or a Quiver that always gives back its best arrow first. A class like that keeps its items private, so its methods can keep its rules. Make it implement IEnumerable<T>, and foreach, string.Join and every method that takes a sequence can walk it like any other collection. The work is one method, GetEnumerator, and an iterator writes it in a few lines.

            **Why you'd want it.** Lesson 3.4.3 shared a collection through a read-only view, such as `party.Members`. Implementing IEnumerable<T> goes one step further: the party itself is the sequence, so you write `foreach (string hero in party)`, and pass the party itself to any method that wants an IEnumerable<string>. The class still decides how its items are walked, and nothing outside it can change them.

            Think of a museum guide. The treasures are behind glass, where nobody can move them, but the guide walks you past each one, in the order the museum chooses.

            **A party you can walk:**

            ```
            using System.Collections;

            Party party = new();
            party.Join("Ayla");
            party.Join("Bram");

            foreach (string hero in party)
            {
                Console.WriteLine(hero);
            }

            Console.WriteLine(string.Join(" & ", party));

            class Party : IEnumerable<string>
            {
                private readonly List<string> members = [];

                public void Join(string hero)
                {
                    members.Add(hero);
                }

                public IEnumerator<string> GetEnumerator()
                {
                    foreach (string member in members)
                    {
                        yield return member;
                    }
                }

                IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
            }
            ```

            ```text
            Ayla
            Bram
            Ayla & Bram
            ```

            **Piece by piece:**

            - `: IEnumerable<string>` is Party's promise: you can have my strings, one at a time.
            - `public IEnumerator<string> GetEnumerator()` keeps that promise, by giving back an enumerator (lesson 3.4.1). An iterator can give back an IEnumerator<T> as well as an IEnumerable<T>, so the yield returns write the enumerator for you.
            - IEnumerable<T> is built on the older IEnumerable, without the <T> (lesson 3.4.1), so a class that implements it must keep that one's promise too: a GetEnumerator that gives back the old IEnumerator. The last line does it with an explicit implementation (lesson 2.10.7) that hands the job to the new one. Every collection class has this line, written just like that.
            - `using System.Collections;` is for that last line: the old IEnumerable and IEnumerator live there, outside the implicit usings.

            **Handing over an inner enumerator.** When the class keeps its items in a .NET collection, and walks them in the same order, it can give back that collection's own enumerator instead of writing an iterator: `public IEnumerator<string> GetEnumerator() => members.GetEnumerator();`. An iterator is for when the class walks its items its own way.

            **More than one way through.** GetEnumerator is the walk foreach uses. Other walks are iterator methods or properties that give back IEnumerable<T>. A get accessor can be an iterator too:

            ```
            public IEnumerable<string> Backwards
            {
                get
                {
                    for (int i = members.Count - 1; i >= 0; i--)
                    {
                        yield return members[i];
                    }
                }
            }
            ```

            Then `foreach (string hero in party.Backwards)` walks the party from the last to join to the first.

            **The rules:**

            1. Implement IEnumerable<T>, and your objects work with foreach, string.Join and every IEnumerable<T> parameter.
            2. Write `public IEnumerator<T> GetEnumerator()`, as an iterator with yield return, or by handing over an inner collection's enumerator.
            3. Add `IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();`, with `using System.Collections;` at the top of the file.
            4. Keep the items private, so that the class's methods keep its rules.
            5. Other walks are iterator methods or properties that give back IEnumerable<T>.

            **Common mistakes:**

            - Leaving out the old GetEnumerator: **CS0535**, which says Party does not implement interface member IEnumerable.GetEnumerator().
            - Forgetting `using System.Collections;`. The compiler can't find the old IEnumerable and IEnumerator.
            - A foreach over a class that has no GetEnumerator: **CS1579**, as with the PriorityQueue in lesson 3.3.3.
            - Changing the inner list while walking the class. The iterator walks the list, so it stops with the same InvalidOperationException as a list.
            """,
        UnderTheHood = """
            **An iterator that gives back IEnumerator<T>.** It's the same object the compiler writes for any iterator (lesson 3.4.4), minus the GetEnumerator part: it's the enumerator itself. So each foreach over the party calls Party's GetEnumerator, which starts a fresh walk of the list.

            **Why the old interface is still there.** The first .NET had no generics, so its collections promised the IEnumerable without a <T>, whose Current is an object. Generics came in .NET 2.0, and IEnumerable<T> was built on top of the old interface, so that every new collection would also work with code written for the old one. That old code still exists, which is why every collection keeps both promises.

            **foreach needs less than this.** As lesson 3.4.1 said, foreach only needs a public GetEnumerator method. Implementing the interface is what lets the party go where an IEnumerable<string> is wanted: string.Join, a method parameter, or `new List<string>(party)`.

            **One more thing it unlocks.** A class that implements IEnumerable, has an Add method, and can be made with no arguments can be filled with square brackets, like a list. The next lesson shows the square brackets working with every kind of collection.
            """,
        Examples =
        [
            new WorkedExample(
                "A party you can walk",
                """
                using System.Collections;

                Party party = new();
                party.Join("Ayla");
                party.Join("Bram");
                party.Join("Cole");

                foreach (string hero in party)
                {
                    Console.WriteLine(hero);
                }

                Console.WriteLine($"Way home: {string.Join(", ", party.Backwards)}");

                class Party : IEnumerable<string>
                {
                    private readonly List<string> members = [];

                    public IEnumerable<string> Backwards
                    {
                        get
                        {
                            for (int i = members.Count - 1; i >= 0; i--)
                            {
                                yield return members[i];
                            }
                        }
                    }

                    public void Join(string hero)
                    {
                        members.Add(hero);
                    }

                    public IEnumerator<string> GetEnumerator()
                    {
                        foreach (string member in members)
                        {
                            yield return member;
                        }
                    }

                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }
                """,
                """
                This prints:

                ```text
                Ayla
                Bram
                Cole
                Way home: Cole, Bram, Ayla
                ```

                The foreach walks the party itself, through its GetEnumerator. Backwards is a property whose get is an iterator, a second way through the same list, so the party walks home in the opposite order: whoever joined last leads the way back. Outside the class, the list can't be reached at all, only walked.

                **Try this:** add an iterator method `FirstTwo()` that yields members[0] and members[1], and print `string.Join(", ", party.FirstTwo())`.
                """),
            new WorkedExample(
                "A key ring with rules",
                """
                using System.Collections;

                KeyRing ring = new();
                ring.Add("iron key");
                ring.Add("bone key");
                ring.Add("iron key");
                string[] door = ["bone key", "silver key"];

                Describe("On the ring", ring);
                Describe("On the door", door);

                void Describe(string title, IEnumerable<string> keys)
                {
                    Console.WriteLine($"{title}: {string.Join(", ", keys)}");
                }

                class KeyRing : IEnumerable<string>
                {
                    private readonly SortedSet<string> keys = [];

                    public void Add(string key)
                    {
                        if (!keys.Add(key))
                        {
                            Console.WriteLine($"You already have the {key}.");
                        }
                    }

                    public IEnumerator<string> GetEnumerator() => keys.GetEnumerator();

                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }
                """,
                """
                This prints:

                ```text
                You already have the iron key.
                On the ring: bone key, iron key
                On the door: bone key, silver key
                ```

                KeyRing keeps its keys in a sorted set, so it never holds a key twice and always walks them A to Z. It walks them in the set's own order, so GetEnumerator simply hands over the set's enumerator. Describe takes any sequence of strings, so it takes the ring as happily as an array.

                **Try this:** give KeyRing a property `Count` that gives back keys.Count, and print it.
                """),
            new WorkedExample(
                "Best arrows first",
                """
                using System.Collections;

                Quiver quiver = new();
                quiver.Add("plain", 2);
                quiver.Add("fire", 9);
                quiver.Add("barbed", 5);

                foreach (string arrow in quiver)
                {
                    Console.WriteLine(arrow);
                }

                class Quiver : IEnumerable<string>
                {
                    private readonly List<(string Name, int Damage)> arrows = [];

                    public void Add(string name, int damage)
                    {
                        arrows.Add((name, damage));
                    }

                    public IEnumerator<string> GetEnumerator()
                    {
                        for (int damage = 10; damage >= 0; damage--)
                        {
                            foreach (var (name, hit) in arrows)
                            {
                                if (hit == damage)
                                {
                                    yield return $"{name} arrow ({hit})";
                                }
                            }
                        }
                    }

                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }
                """,
                """
                This prints:

                ```text
                fire arrow (9)
                barbed arrow (5)
                plain arrow (2)
                ```

                Here the class walks its items its own way: strongest first. For each damage from 10 down to 0, it yields every arrow with exactly that damage. That's slower than sorting for a big quiver, but it shows that GetEnumerator can yield whatever it likes, in any order, and even turn each item into text on the way.

                **Try this:** add a `poison` arrow with damage 5. It comes out just after the barbed one, because it was added after it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;

                Bag bag = new();
                bag.Put("rope");
                bag.Put("torch");
                Console.WriteLine(string.Join(", ", bag));

                class Bag : IEnumerable<string>
                {
                    private readonly List<string> items = [];

                    public void Put(string item)
                    {
                        items.Insert(0, item);
                    }

                    public IEnumerator<string> GetEnumerator()
                    {
                        foreach (string item in items)
                        {
                            yield return item;
                        }
                    }

                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }
                """,
                "What does this print?",
                ["torch, rope", "rope, torch", "Bag", "Error: string.Join can't take a Bag"],
                0,
                "Put inserts each item at the front, so the list is torch, rope. The Bag is an IEnumerable<string>, so string.Join walks it in that order."),
            new PredictQuestion(
                """
                using System.Collections;

                Countdown countdown = new(3);
                foreach (int n in countdown)
                {
                    Console.Write(n);
                }

                Console.WriteLine();
                foreach (int n in countdown)
                {
                    Console.Write(n);
                }

                class Countdown(int from) : IEnumerable<int>
                {
                    public IEnumerator<int> GetEnumerator()
                    {
                        for (int i = from; i >= 1; i--)
                        {
                            yield return i;
                        }
                    }

                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }
                """,
                "What does this print?",
                ["321, then 321 on the next line", "321, then an empty line", "123, then 123", "3, then 2"],
                0,
                "Each foreach calls GetEnumerator, which starts a fresh walk from the top of the iterator. The second walk is just like the first."),
            new PredictQuestion(
                """
                using System.Collections;

                Quiver quiver = new();
                Console.WriteLine(string.Join(", ", quiver));

                class Quiver : IEnumerable<string>
                {
                    public IEnumerator<string> GetEnumerator()
                    {
                        yield return "fire";
                        yield return "ice";
                    }
                }
                """,
                "What happens?",
                ["Error CS0535: Quiver doesn't implement IEnumerable.GetEnumerator()", "It prints fire, ice", "It prints Quiver", "It prints nothing"],
                0,
                "IEnumerable<T> is built on the old IEnumerable, so the class must keep both promises. The line IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); is missing."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.4.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A party of your own",
                Prompt = """
                    Write a class `Party` that implements `IEnumerable<string>`. It keeps its members in a private list, has a method `Join`, and its GetEnumerator is an iterator that yields each member. Join Ayla, Bram and Cole, then walk the party itself with foreach:

                    ```text
                    - Ayla
                    - Bram
                    - Cole
                    ```
                    """,
                ExpectedOutput = "- Ayla\n- Bram\n- Cole",
                MustContain = ["using System.Collections;", ": IEnumerable<string>", "IEnumerator IEnumerable.GetEnumerator()", "in party)"],
                MustNotContain = ["- Ayla", "public List<string>"],
                Hint = "Copy the shape: public IEnumerator<string> GetEnumerator() with a foreach and yield return inside, then the line IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();.",
                Solution = """
                    using System.Collections;

                    Party party = new();
                    party.Join("Ayla");
                    party.Join("Bram");
                    party.Join("Cole");

                    foreach (string hero in party)
                    {
                        Console.WriteLine($"- {hero}");
                    }

                    class Party : IEnumerable<string>
                    {
                        private readonly List<string> members = [];

                        public void Join(string hero)
                        {
                            members.Add(hero);
                        }

                        public IEnumerator<string> GetEnumerator()
                        {
                            foreach (string member in members)
                            {
                                yield return member;
                            }
                        }

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A countdown object",
                Prompt = """
                    Write a class `Countdown` with a primary constructor that takes the number to count down from, implementing `IEnumerable<int>`. Its GetEnumerator yields that number, then each one below it, down to 1. Walk a `Countdown` from 3, then print `Go!`:

                    ```text
                    3
                    2
                    1
                    Go!
                    ```
                    """,
                ExpectedOutput = "3\n2\n1\nGo!",
                MustContain = [": IEnumerable<int>", "IEnumerator<int> GetEnumerator()", "new Countdown(3)"],
                MustNotContain = ["Console.WriteLine(3)", "[3, 2, 1]"],
                Hint = "class Countdown(int from) : IEnumerable<int>. Its GetEnumerator has a for loop from `from` down to 1 that yields each number. Don't forget the old GetEnumerator and its using.",
                Solution = """
                    using System.Collections;

                    foreach (int number in new Countdown(3))
                    {
                        Console.WriteLine(number);
                    }

                    Console.WriteLine("Go!");

                    class Countdown(int from) : IEnumerable<int>
                    {
                        public IEnumerator<int> GetEnumerator()
                        {
                            for (int i = from; i >= 1; i--)
                            {
                                yield return i;
                            }
                        }

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Make the shelf walkable",
                Prompt = """
                    The foreach over the shelf doesn't compile: **CS1579**, because Shelf has no GetEnumerator. Make Shelf implement `IEnumerable<string>`, with a GetEnumerator that hands over its list's enumerator, and the old GetEnumerator line, so that it prints:

                    ```text
                    On the shelf: lantern
                    On the shelf: map
                    ```
                    """,
                StarterCode = """
                    Shelf shelf = new();
                    shelf.Stock("lantern");
                    shelf.Stock("map");

                    foreach (string item in shelf)
                    {
                        Console.WriteLine($"On the shelf: {item}");
                    }

                    class Shelf
                    {
                        private readonly List<string> items = [];

                        public void Stock(string item)
                        {
                            items.Add(item);
                        }
                    }
                    """,
                ExpectedOutput = "On the shelf: lantern\nOn the shelf: map",
                MustContain = [": IEnumerable<string>", "items.GetEnumerator()", "IEnumerator IEnumerable.GetEnumerator()"],
                Hint = "public IEnumerator<string> GetEnumerator() => items.GetEnumerator(); hands over the list's own enumerator. Add using System.Collections; at the top for the old one.",
                Solution = """
                    using System.Collections;

                    Shelf shelf = new();
                    shelf.Stock("lantern");
                    shelf.Stock("map");

                    foreach (string item in shelf)
                    {
                        Console.WriteLine($"On the shelf: {item}");
                    }

                    class Shelf : IEnumerable<string>
                    {
                        private readonly List<string> items = [];

                        public void Stock(string item)
                        {
                            items.Add(item);
                        }

                        public IEnumerator<string> GetEnumerator() => items.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Your class is a sequence",
                Prompt = """
                    Write a class `Quiver` that implements `IEnumerable<string>`, with a method `Add` for an arrow. Write a method `PrintAll` that takes a title and any `IEnumerable<string>`, and prints them on one line. Call it with this array, then with a quiver holding a fire arrow and an ice arrow:

                    ```
                    string[] pack = ["rope", "torch"];
                    ```

                    ```text
                    Pack: rope, torch
                    Quiver: fire arrow, ice arrow
                    ```
                    """,
                ExpectedOutput = "Pack: rope, torch\nQuiver: fire arrow, ice arrow",
                MustContain = [": IEnumerable<string>", "IEnumerable<string> items", "PrintAll(\"Quiver\", quiver)"],
                MustNotContain = ["Quiver: fire", "public List<string>"],
                Hint = "PrintAll(string title, IEnumerable<string> items) prints $\"{title}: {string.Join(\", \", items)}\". A Quiver can be passed to it because it implements IEnumerable<string>.",
                Solution = """
                    using System.Collections;

                    string[] pack = ["rope", "torch"];
                    Quiver quiver = new();
                    quiver.Add("fire arrow");
                    quiver.Add("ice arrow");

                    PrintAll("Pack", pack);
                    PrintAll("Quiver", quiver);

                    void PrintAll(string title, IEnumerable<string> items)
                    {
                        Console.WriteLine($"{title}: {string.Join(", ", items)}");
                    }

                    class Quiver : IEnumerable<string>
                    {
                        private readonly List<string> arrows = [];

                        public void Add(string arrow)
                        {
                            arrows.Add(arrow);
                        }

                        public IEnumerator<string> GetEnumerator()
                        {
                            foreach (string arrow in arrows)
                            {
                                yield return arrow;
                            }
                        }

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the key ring",
                Prompt = """
                    Without looking back, write a class `KeyRing` that implements `IEnumerable<string>` and keeps its keys in a private `SortedSet<string>`. Its Add prints `You already have the KEY.` for a key it already holds, and its GetEnumerator hands over the set's enumerator. Add the iron key, the bone key and the iron key again, then print the ring:

                    ```text
                    You already have the iron key.
                    Keys: bone key, iron key
                    ```
                    """,
                ExpectedOutput = "You already have the iron key.\nKeys: bone key, iron key",
                MustContain = [": IEnumerable<string>", "SortedSet<string>", "keys.GetEnumerator()"],
                MustNotContain = ["Keys: bone", "public SortedSet"],
                Hint = "A SortedSet's Add gives back false when the key is already there. string.Join(\", \", ring) walks the ring A to Z.",
                Solution = """
                    using System.Collections;

                    KeyRing ring = new();
                    ring.Add("iron key");
                    ring.Add("bone key");
                    ring.Add("iron key");
                    Console.WriteLine($"Keys: {string.Join(", ", ring)}");

                    class KeyRing : IEnumerable<string>
                    {
                        private readonly SortedSet<string> keys = [];

                        public void Add(string key)
                        {
                            if (!keys.Add(key))
                            {
                                Console.WriteLine($"You already have the {key}.");
                            }
                        }

                        public IEnumerator<string> GetEnumerator() => keys.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The way home",
                Prompt = """
                    Write a class `Trail` that implements `IEnumerable<string>`, with a method `Visit` that adds a room. Walking the trail gives the rooms in the order they were visited. Give it a property `WayHome`, of type `IEnumerable<string>`, whose get is an iterator that yields them the other way round. Visit the gate, the hall and the crypt, then print both:

                    ```text
                    Way in: gate, hall, crypt
                    Way home: crypt, hall, gate
                    ```
                    """,
                ExpectedOutput = "Way in: gate, hall, crypt\nWay home: crypt, hall, gate",
                MustContain = [": IEnumerable<string>", "IEnumerable<string> WayHome", "yield return", "string.Join(\", \", trail)"],
                MustNotContain = ["Reverse", "crypt, hall, gate"],
                Hint = "WayHome's get has a for loop from rooms.Count - 1 down to 0, yielding rooms[i].",
                Solution = """
                    using System.Collections;

                    Trail trail = new();
                    trail.Visit("gate");
                    trail.Visit("hall");
                    trail.Visit("crypt");

                    Console.WriteLine($"Way in: {string.Join(", ", trail)}");
                    Console.WriteLine($"Way home: {string.Join(", ", trail.WayHome)}");

                    class Trail : IEnumerable<string>
                    {
                        private readonly List<string> rooms = [];

                        public IEnumerable<string> WayHome
                        {
                            get
                            {
                                for (int i = rooms.Count - 1; i >= 0; i--)
                                {
                                    yield return rooms[i];
                                }
                            }
                        }

                        public void Visit(string room)
                        {
                            rooms.Add(room);
                        }

                        public IEnumerator<string> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A bag with a limit",
                Prompt = """
                    Write a class `Bag` with a primary constructor that takes how many items it has room for, implementing `IEnumerable<string>`. Its method `TryPut` adds an item and gives back true, or gives back false if the bag is full. Its GetEnumerator yields each item numbered from 1, as `1. rope`. Make a bag with room for 2, try to put a rope, a torch and bread in it, saying what happened each time, then walk the bag:

                    ```text
                    Put the rope.
                    Put the torch.
                    No room for the bread.
                    1. rope
                    2. torch
                    ```
                    """,
                ExpectedOutput = "Put the rope.\nPut the torch.\nNo room for the bread.\n1. rope\n2. torch",
                MustContain = [": IEnumerable<string>", "bool TryPut(", "yield return"],
                MustNotContain = ["1. rope", "public List<string>"],
                Hint = "TryPut checks items.Count against the room first. GetEnumerator uses a for loop, so it knows each item's number: yield return $\"{i + 1}. {items[i]}\";.",
                Solution = """
                    using System.Collections;

                    Bag bag = new(2);
                    string[] finds = ["rope", "torch", "bread"];
                    foreach (string find in finds)
                    {
                        if (bag.TryPut(find))
                        {
                            Console.WriteLine($"Put the {find}.");
                        }
                        else
                        {
                            Console.WriteLine($"No room for the {find}.");
                        }
                    }

                    foreach (string line in bag)
                    {
                        Console.WriteLine(line);
                    }

                    class Bag(int room) : IEnumerable<string>
                    {
                        private readonly List<string> items = [];

                        public bool TryPut(string item)
                        {
                            if (items.Count >= room)
                            {
                                return false;
                            }

                            items.Add(item);
                            return true;
                        }

                        public IEnumerator<string> GetEnumerator()
                        {
                            for (int i = 0; i < items.Count; i++)
                            {
                                yield return $"{i + 1}. {items[i]}";
                            }
                        }

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The ring of turns",
                Prompt = """
                    Write a class `TurnOrder` that implements `IEnumerable<string>`. It keeps the fighters in a private list and remembers whose turn it is, as an index that starts at 0. Its method `Add` adds a fighter; its method `Next` moves the turn on to the next fighter, going back to the first after the last. Walking it gives every fighter once, starting with whoever's turn it is and wrapping round to the start. Add Ayla, Bram and the Wolf, then print the order, call Next and print it, and call Next again and print it:

                    ```text
                    Ayla, Bram, Wolf
                    Bram, Wolf, Ayla
                    Wolf, Ayla, Bram
                    ```
                    """,
                ExpectedOutput = "Ayla, Bram, Wolf\nBram, Wolf, Ayla\nWolf, Ayla, Bram",
                MustContain = [": IEnumerable<string>", "yield return", "% fighters.Count"],
                MustNotContain = ["Bram, Wolf, Ayla", "Insert("],
                Hint = "Next is turn = (turn + 1) % fighters.Count;. GetEnumerator counts i from 0 to Count - 1 and yields fighters[(turn + i) % fighters.Count], so it starts at the turn and wraps round.",
                Solution = """
                    using System.Collections;

                    TurnOrder order = new();
                    order.Add("Ayla");
                    order.Add("Bram");
                    order.Add("Wolf");

                    Console.WriteLine(string.Join(", ", order));
                    order.Next();
                    Console.WriteLine(string.Join(", ", order));
                    order.Next();
                    Console.WriteLine(string.Join(", ", order));

                    class TurnOrder : IEnumerable<string>
                    {
                        private readonly List<string> fighters = [];
                        private int turn;

                        public void Add(string fighter)
                        {
                            fighters.Add(fighter);
                        }

                        public void Next()
                        {
                            turn = (turn + 1) % fighters.Count;
                        }

                        public IEnumerator<string> GetEnumerator()
                        {
                            for (int i = 0; i < fighters.Count; i++)
                            {
                                yield return fighters[(turn + i) % fighters.Count];
                            }
                        }

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.4.6.d1",
                Prompt = """
                    This program should print `Arrows: fire, ice`, but it doesn't compile: error **CS0535** says that Quiver does not implement the interface member IEnumerable.GetEnumerator(). Add what's missing.
                    """,
                BrokenCode = """
                    using System.Collections;

                    Quiver quiver = new();
                    quiver.Add("fire");
                    quiver.Add("ice");
                    Console.WriteLine($"Arrows: {string.Join(", ", quiver)}");

                    class Quiver : IEnumerable<string>
                    {
                        private readonly List<string> arrows = [];

                        public void Add(string arrow)
                        {
                            arrows.Add(arrow);
                        }

                        public IEnumerator<string> GetEnumerator()
                        {
                            foreach (string arrow in arrows)
                            {
                                yield return arrow;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Arrows: fire, ice",
                Hint = "IEnumerable<T> is built on the old IEnumerable, whose GetEnumerator gives back the old IEnumerator. Implement it explicitly, handing the job to the GetEnumerator you've got.",
                Solution = """
                    using System.Collections;

                    Quiver quiver = new();
                    quiver.Add("fire");
                    quiver.Add("ice");
                    Console.WriteLine($"Arrows: {string.Join(", ", quiver)}");

                    class Quiver : IEnumerable<string>
                    {
                        private readonly List<string> arrows = [];

                        public void Add(string arrow)
                        {
                            arrows.Add(arrow);
                        }

                        public IEnumerator<string> GetEnumerator()
                        {
                            foreach (string arrow in arrows)
                            {
                                yield return arrow;
                            }
                        }

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a class need, to implement IEnumerable<T>?",
                null,
                ["A public IEnumerator<T> GetEnumerator(), and the old IEnumerable's GetEnumerator, usually written as one line that hands over to it", "An Add method and a Count property", "A public List<T> property", "Nothing: every class can be walked by foreach"],
                0,
                "IEnumerable<T> promises one GetEnumerator, and the old interface it's built on promises another."),
            new QuizQuestion(
                "What does the last line of this class do?",
                "class Party : IEnumerable<string>\n{\n    private readonly List<string> members = [];\n\n    public IEnumerator<string> GetEnumerator() => members.GetEnumerator();\n\n    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();\n}",
                ["It keeps the old, non-generic IEnumerable's promise by handing the job to the generic GetEnumerator", "It makes the class walk its items twice", "It stops other code from walking the class", "It turns the class into a List"],
                0,
                "It's an explicit implementation of the old interface's method. It needs using System.Collections;."),
            new QuizQuestion(
                "Which return types can an iterator have?",
                null,
                ["IEnumerable<T> or IEnumerator<T>", "Only IEnumerable<T>", "List<T> or T[]", "Any type at all"],
                0,
                "Both are iterator interface types. GetEnumerator gives back IEnumerator<T>, and a yield return iterator can write it."),
            new QuizQuestion(
                "A class keeps its items in a private List<T> and walks them in the same order. What's the shortest GetEnumerator?",
                null,
                ["public IEnumerator<T> GetEnumerator() => items.GetEnumerator();", "public List<T> GetEnumerator() => items;", "public IEnumerator<T> GetEnumerator() => items;", "public IEnumerable<T> GetEnumerator() => items;"],
                0,
                "Handing over the list's own enumerator works whenever the class walks its items in the list's order."),
            new QuizQuestion(
                "What do you get by making your class implement IEnumerable<T>, rather than only giving it a GetEnumerator method?",
                null,
                ["It can be passed wherever an IEnumerable<T> is wanted: string.Join, method parameters, new List<T>(...)", "foreach starts to work on it", "Its items can no longer be changed", "It becomes quicker to walk"],
                0,
                "foreach only needs the method. The interface is the promise that lets the object go where a sequence is expected."),
        ],
        RecapCards =
        [
            new RecapCard("3.4.6.c1", "How do you make your own class walkable by foreach and usable as a sequence?", "Implement IEnumerable<T>: write public IEnumerator<T> GetEnumerator(), and IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); with using System.Collections;."),
            new RecapCard("3.4.6.c2", "How can GetEnumerator be written?", "As an iterator, with yield return, when the class walks its items its own way; or by handing over an inner collection's enumerator, such as items.GetEnumerator()."),
            new RecapCard("3.4.6.c3", "How does a class offer a second way through its items?", "With an iterator method or property that gives back IEnumerable<T>, such as a Backwards property whose get yields the items in reverse."),
            new RecapCard("3.4.6.c4", "What is error CS0535 in a collection class?", "A member the interface promises is missing, usually the old IEnumerable.GetEnumerator()."),
        ],
    };

    private static LessonContent SpreadsWithAnySequence() => new()
    {
        LessonId = "3.4.7",
        Concept = """
            Since lesson 1.15.1, a spread has copied an array's elements into a collection expression, as in `[.. bag, "rope"]`, and lesson 3.1.2 spread arrays into lists. A spread works with any sequence at all: a list, a set, a queue, a dictionary's Keys, your own collection from lesson 3.4.6, or what an iterator gives back. And the square brackets can make more than arrays and lists: sets, and the interfaces of this unit too.

            **Why you'd want it.** Building the whole party from the heroes in an array, the companions in a list and the recruits in a queue used to take a new list and three foreach loops with Add. One line does it, and says what it means: everyone, in this order.

            Think of pouring water into a pot from a jug, a bottle and a bucket. The pot doesn't care what each one is, as long as it pours.

            **Everyone in one list:**

            ```
            string[] heroes = ["Ayla", "Bram"];
            List<string> companions = ["Rook"];
            Queue<string> recruits = new();
            recruits.Enqueue("Cole");

            List<string> everyone = [.. heroes, .. companions, .. recruits, "Wren"];
            Console.WriteLine(string.Join(", ", everyone));
            ```

            ```text
            Ayla, Bram, Rook, Cole, Wren
            ```

            **Piece by piece:**

            - Each `..` walks its sequence, as a foreach would, and puts its items in, in the order the sequence gives them: the queue from front to back.
            - Spreads and single items can be mixed in any order. Wren, a single item, goes at the end because that's where she's written.
            - Nothing is shared: everyone is a new list, and changing it doesn't change the array, the list or the queue.

            **Spreading an iterator.** `[.. Recruits()]` walks the iterator to the end, there and then, and keeps every item it gives. That's the short way to keep a lazy sequence's items so its work is done only once (lesson 3.4.5). It also means an endless iterator must never be spread: the spread never reaches the end.

            **Making any collection.** As in lesson 1.15.1, the square brackets become whatever type they're going into, their target type. Besides arrays and lists, that can be:

            - A HashSet<T> or SortedSet<T>: repeats are dropped, as the set's Add always drops them, and a sorted set keeps them A to Z.
            - `IEnumerable<T>`, `IReadOnlyCollection<T>` or `IReadOnlyList<T>`: C# chooses a collection type for you, made only for reading.
            - `ICollection<T>` or `IList<T>`: C# makes a List<T>, so you can Add to it.
            - Your own collection class, if it implements IEnumerable, has an Add method and can be made with no arguments.

            ```
            IReadOnlyList<string> board = [.. heroes, .. companions];
            SortedSet<string> names = [.. heroes, "Ayla", "Cole"];
            ```

            The board holds Ayla, Bram and Rook, for reading only. The set holds Ayla, Bram and Cole: the second Ayla is dropped.

            **params with other collections.** Until C# 13, a params parameter (lesson 1.13.5) had to be an array. Now it can be another collection type too: a List<T>, or one of this unit's interfaces, such as `params IEnumerable<string>`. Callers can still list the arguments one by one, or hand over any sequence of strings whole:

            ```
            Hail("Ayla", "Bram");
            Hail(companions);

            void Hail(params IEnumerable<string> names)
            {
                Console.WriteLine($"Hail, {string.Join(" and ", names)}!");
            }
            ```

            ```text
            Hail, Ayla and Bram!
            Hail, Rook!
            ```

            **The rules:**

            1. A spread `..` works with any sequence: anything foreach can walk.
            2. Spreads and single items can be mixed; the items arrive in the order they're written, each sequence in its own order.
            3. Spreading an iterator runs it to the end, once, and keeps its items. Never spread an endless one.
            4. The brackets can make arrays, lists, sets, IEnumerable<T>, the read-only interfaces, ICollection<T>, IList<T> and more.
            5. A params parameter can be a collection type other than an array, such as a List<T> or params IEnumerable<T>.

            **Common mistakes:**

            - `var everyone = [.. heroes, .. companions];`: **CS9176**, which says there's no target type for the collection expression. Write the type you want instead of var.
            - Spreading something that isn't a sequence, such as a PriorityQueue: **CS9212**, which says the spread operator can't work on it, because it has no GetEnumerator.
            - Spreading a dictionary where you wanted its keys. Each item of a dictionary is a KeyValuePair; spread `prices.Keys` instead.
            - Spreading a HashSet or a Dictionary's Keys and expecting the items in some order. Only sorted collections promise one.
            - Spreading an endless iterator: the program never finishes.
            """,
        UnderTheHood = """
            **What C# writes.** A collection expression is turned into ordinary code: make the collection, then put each item in, in order. For each spread, it puts in every item the sequence gives, in the order a foreach would walk them. So the result is exactly what your foreach loops with Add made.

            **Interfaces get a copy too.** Even when the target is IEnumerable<T>, the items are all collected there and then into a collection in memory. A collection expression is never lazy: spreading an iterator into an IEnumerable<T> still runs it to the end, once.

            **The read-only ones refuse to change.** For IEnumerable<T>, IReadOnlyCollection<T> and IReadOnlyList<T>, C# picks the collection type itself, and it promises that the collection refuses any change: cast it to IList<T> and call Add, and the program stops with an exception. For ICollection<T> and IList<T>, which promise Add, it's always a List<T>.

            **params with an interface.** When a params parameter is an interface, such as IEnumerable<T>, C# makes a collection to hold the arguments you list. When you hand over a sequence whole, it's passed in as it is, without a copy.
            """,
        Examples =
        [
            new WorkedExample(
                "Everyone in one list",
                """
                string[] heroes = ["Ayla", "Bram"];
                List<string> companions = ["Rook"];
                Queue<string> recruits = new();
                recruits.Enqueue("Cole");
                recruits.Enqueue("Dara");

                List<string> everyone = [.. heroes, .. companions, .. recruits, "Wren"];
                Console.WriteLine($"{everyone.Count} set out: {string.Join(", ", everyone)}");
                Console.WriteLine($"Still waiting in the queue: {recruits.Count}");
                """,
                """
                This prints:

                ```text
                6 set out: Ayla, Bram, Rook, Cole, Dara, Wren
                Still waiting in the queue: 2
                ```

                Three different collections and one single name poured into a new list, in the order they're written. Spreading the queue only walks it, as foreach does, so nothing is Dequeued: both recruits are still waiting in it afterwards.

                **Try this:** make `everyone` a `SortedSet<string>` instead. The names come out A to Z.
                """),
            new WorkedExample(
                "Spreading an iterator, once",
                """
                string[] heroes = ["Ayla", "Bram"];
                List<string> party = [.. heroes, .. Recruits()];

                Console.WriteLine($"{party.Count} in the party: {string.Join(", ", party)}");
                Console.WriteLine($"First recruit: {party[2]}");

                IEnumerable<string> Recruits()
                {
                    Console.WriteLine("(the tavern empties)");
                    yield return "Cole";
                    yield return "Dara";
                }
                """,
                """
                This prints:

                ```text
                (the tavern empties)
                4 in the party: Ayla, Bram, Cole, Dara
                First recruit: Cole
                ```

                The spread walks Recruits to the end while the list is being made, so the tavern empties once, before anything else is printed. After that, party is an ordinary list: it can be indexed and printed as often as you like without running Recruits again.

                **Try this:** print the party a second time. `(the tavern empties)` still appears only once.
                """),
            new WorkedExample(
                "Into a set, then onto the board",
                """
                string[] monday = ["wolf", "rat", "wolf"];
                List<string> tuesday = ["bear", "rat"];

                SortedSet<string> seen = [.. monday, .. tuesday];
                IReadOnlyList<string> board = [.. seen, "dragon?"];

                Console.WriteLine($"Seen: {string.Join(", ", seen)}");
                Console.WriteLine($"Board ({board.Count}): {string.Join(", ", board)}");
                Console.WriteLine($"Top of the board: {board[0]}");
                """,
                """
                This prints:

                ```text
                Seen: bear, rat, wolf
                Board (4): bear, rat, wolf, dragon?
                Top of the board: bear
                ```

                Spreading into a sorted set drops the repeats and puts the rest A to Z. That set is a sequence, so it can be spread again, into a read-only list for the notice board, with one more item on the end. The board can be counted and indexed, but not changed.

                **Try this:** add `board.Add("troll");` at the end. It's **CS1061**: IReadOnlyList<string> has no Add.
                """),
            new WorkedExample(
                "Hail anyone",
                """
                List<string> companions = ["Rook", "Fen"];

                Hail("Ayla", "Bram");
                Hail(companions);
                Hail([.. companions, "Wren"]);

                void Hail(params IEnumerable<string> names)
                {
                    Console.WriteLine($"Hail, {string.Join(" and ", names)}!");
                }
                """,
                """
                This prints:

                ```text
                Hail, Ayla and Bram!
                Hail, Rook and Fen!
                Hail, Rook and Fen and Wren!
                ```

                Hail's params is an IEnumerable<string>, so it takes names listed one by one, which C# collects for it, or any sequence of strings handed over whole, such as the list. The third call makes a new sequence on the spot, with square brackets and a spread.

                **Try this:** call `Hail()` with nothing at all. names is empty, so it prints `Hail, !`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] first = [1, 2];
                Stack<int> pile = new();
                pile.Push(3);
                pile.Push(4);
                List<int> all = [.. first, .. pile, 5];
                Console.WriteLine(string.Join(" ", all));
                """,
                "What does this print?",
                ["1 2 4 3 5", "1 2 3 4 5", "1 2 5 4 3", "Error: a Stack can't be spread"],
                0,
                "A stack is a sequence that walks from the top down, so the spread gives 4, then 3. The array's items come first, and 5 last, where it's written."),
            new PredictQuestion(
                """
                string[] monday = ["wolf", "rat"];
                string[] tuesday = ["rat", "bear"];
                SortedSet<string> seen = [.. monday, .. tuesday];
                Console.WriteLine($"{seen.Count}: {string.Join(", ", seen)}");
                """,
                "What does this print?",
                ["3: bear, rat, wolf", "4: wolf, rat, rat, bear", "3: wolf, rat, bear", "4: bear, rat, rat, wolf"],
                0,
                "Into a set, the second rat is dropped. A sorted set keeps its items A to Z, whatever order they were spread in."),
            new PredictQuestion(
                """
                IList<int> rolls = [3, 5];
                rolls.Add(6);
                Console.WriteLine(string.Join(" ", rolls));
                """,
                "What does this print?",
                ["3 5 6", "3 5", "It stops with a NotSupportedException", "Error: an IList can't be made with square brackets"],
                0,
                "For IList<T> and ICollection<T>, C# makes a List<T>, so Add works. Only the read-only targets refuse changes."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.4.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Gather the party",
                Prompt = """
                    Make a `List<string>` called party, with one collection expression that spreads the heroes, then the companions, then adds Wren on the end. Print how many are in it, and who:

                    ```
                    string[] heroes = ["Ayla", "Bram"];
                    List<string> companions = ["Rook", "Fen"];
                    ```

                    ```text
                    5 in the party: Ayla, Bram, Rook, Fen, Wren
                    ```
                    """,
                ExpectedOutput = "5 in the party: Ayla, Bram, Rook, Fen, Wren",
                MustContain = [".. heroes", ".. companions"],
                MustNotContain = [".Add(", "foreach", "Ayla, Bram, Rook"],
                Hint = "List<string> party = [.. heroes, .. companions, \"Wren\"]; does it all.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram"];
                    List<string> companions = ["Rook", "Fen"];

                    List<string> party = [.. heroes, .. companions, "Wren"];
                    Console.WriteLine($"{party.Count} in the party: {string.Join(", ", party)}");
                    """,
            },
            new Exercise
            {
                Id = "3.4.7.e2",
                Tier = ExerciseTier.Core,
                Title = "What the hunters saw",
                Prompt = """
                    Spread two days of sightings into one `SortedSet<string>`, so each kind of beast appears once, A to Z. Print how many kinds, and which:

                    ```
                    string[] dayOne = ["boar", "crow", "boar"];
                    string[] dayTwo = ["crow", "elk"];
                    ```

                    ```text
                    Seen 3 kinds: boar, crow, elk
                    ```
                    """,
                ExpectedOutput = "Seen 3 kinds: boar, crow, elk",
                MustContain = ["SortedSet<string>", ".. dayOne", ".. dayTwo"],
                MustNotContain = [".Add(", "boar, crow, elk"],
                Hint = "SortedSet<string> seen = [.. dayOne, .. dayTwo]; drops the repeats, and walks A to Z.",
                Solution = """
                    string[] dayOne = ["boar", "crow", "boar"];
                    string[] dayTwo = ["crow", "elk"];

                    SortedSet<string> seen = [.. dayOne, .. dayTwo];
                    Console.WriteLine($"Seen {seen.Count} kinds: {string.Join(", ", seen)}");
                    """,
            },
            new Exercise
            {
                Id = "3.4.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Three loops into one line",
                Prompt = """
                    This program builds the list of rooms with two foreach loops and an Add. Replace all of that with a single collection expression, with two spreads and the great hall between them. It should still print:

                    ```text
                    armoury, chapel, great hall, kitchen, cellar
                    ```
                    """,
                StarterCode = """
                    string[] east = ["armoury", "chapel"];
                    Queue<string> west = new();
                    west.Enqueue("kitchen");
                    west.Enqueue("cellar");

                    List<string> rooms = [];
                    foreach (string room in east)
                    {
                        rooms.Add(room);
                    }

                    rooms.Add("great hall");
                    foreach (string room in west)
                    {
                        rooms.Add(room);
                    }

                    Console.WriteLine(string.Join(", ", rooms));
                    """,
                ExpectedOutput = "armoury, chapel, great hall, kitchen, cellar",
                MustContain = [".. east", ".. west"],
                MustNotContain = [".Add(", "foreach"],
                Hint = "A queue is a sequence, so it can be spread like the array: [.. east, \"great hall\", .. west].",
                Solution = """
                    string[] east = ["armoury", "chapel"];
                    Queue<string> west = new();
                    west.Enqueue("kitchen");
                    west.Enqueue("cellar");

                    List<string> rooms = [.. east, "great hall", .. west];

                    Console.WriteLine(string.Join(", ", rooms));
                    """,
            },
            new Exercise
            {
                Id = "3.4.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Roll once, use twice",
                Prompt = """
                    Write an iterator `Rolls` that prints `(rolling)`, then yields 4, 2 and 6. Keep its items in a `List<int>` made by spreading `Rolls()`, then print the rolls and, with a foreach over the list, their total. The dice are only rolled once:

                    ```text
                    (rolling)
                    Rolls: 4, 2, 6
                    Total: 12
                    ```
                    """,
                ExpectedOutput = "(rolling)\nRolls: 4, 2, 6\nTotal: 12",
                MustContain = ["[.. Rolls()]", "yield return"],
                MustNotContain = ["new List", "Total: 12", "4, 2, 6"],
                Hint = "List<int> rolls = [.. Rolls()]; walks the iterator once and keeps 4, 2 and 6. Everything after that uses the list.",
                Solution = """
                    List<int> rolls = [.. Rolls()];
                    Console.WriteLine($"Rolls: {string.Join(", ", rolls)}");

                    int total = 0;
                    foreach (int roll in rolls)
                    {
                        total += roll;
                    }

                    Console.WriteLine($"Total: {total}");

                    IEnumerable<int> Rolls()
                    {
                        Console.WriteLine("(rolling)");
                        yield return 4;
                        yield return 2;
                        yield return 6;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: every foe",
                Prompt = """
                    Without looking back, write a method `Foes` that takes an array of beasts and a list of bandits, and gives back an `IReadOnlyList<string>` of all of them, made with a collection expression and two spreads. Print how many foes there are, the first and the last:

                    ```
                    string[] beasts = ["wolf", "boar"];
                    List<string> bandits = ["thug", "cutpurse"];
                    ```

                    ```text
                    4 foes. First: wolf, last: cutpurse
                    ```
                    """,
                ExpectedOutput = "4 foes. First: wolf, last: cutpurse",
                MustContain = ["IReadOnlyList<string> Foes", "return [.."],
                MustNotContain = ["new List", ".Add(", "First: wolf"],
                Hint = "A collection expression can go anywhere its type is known, a return included: the method's return type, IReadOnlyList<string>, is its target type. So Foes needs one line: return, then square brackets with a spread of each parameter.",
                Solution = """
                    string[] beasts = ["wolf", "boar"];
                    List<string> bandits = ["thug", "cutpurse"];

                    IReadOnlyList<string> foes = Foes(beasts, bandits);
                    Console.WriteLine($"{foes.Count} foes. First: {foes[0]}, last: {foes[foes.Count - 1]}");

                    IReadOnlyList<string> Foes(string[] wild, List<string> outlaws)
                    {
                        return [.. wild, .. outlaws];
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count it up, however it comes",
                Prompt = """
                    Write a method `Total` with a `params IEnumerable<int>` parameter that gives back the sum of the amounts. Call it with three coins listed one by one, with the purse, and with nothing at all:

                    ```
                    List<int> purse = [7, 8];
                    ```

                    ```text
                    Coins: 18
                    Purse: 15
                    Nothing: 0
                    ```

                    The coins are 5, 10 and 3.
                    """,
                ExpectedOutput = "Coins: 18\nPurse: 15\nNothing: 0",
                MustContain = ["params IEnumerable<int>", "Total(5, 10, 3)", "Total(purse)", "Total()"],
                MustNotContain = ["18", "Purse: 15"],
                Hint = "Inside Total, the parameter is an ordinary IEnumerable<int>: add each amount to a running total in a foreach.",
                Solution = """
                    List<int> purse = [7, 8];

                    Console.WriteLine($"Coins: {Total(5, 10, 3)}");
                    Console.WriteLine($"Purse: {Total(purse)}");
                    Console.WriteLine($"Nothing: {Total()}");

                    int Total(params IEnumerable<int> amounts)
                    {
                        int sum = 0;
                        foreach (int amount in amounts)
                        {
                            sum += amount;
                        }

                        return sum;
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The fletcher's catalogue",
                Prompt = """
                    A dictionary's Keys and Values are sequences too. Spread the shop's Keys into a `List<string>` catalogue with `(ask about the sword)` on the end, and its Values into a `SortedSet<int>` of the different price tags:

                    ```
                    SortedDictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                        ["bow"] = 40,
                        ["arrows"] = 3,
                    };
                    ```

                    ```text
                    For sale: arrows, bow, rope, (ask about the sword)
                    Price tags: 3, 40
                    ```
                    """,
                ExpectedOutput = "For sale: arrows, bow, rope, (ask about the sword)\nPrice tags: 3, 40",
                MustContain = [".. prices.Keys", ".. prices.Values", "SortedSet<int>"],
                MustNotContain = ["arrows, bow", ".Add("],
                Hint = "A SortedDictionary keeps its Keys A to Z, and a SortedSet drops the second 3.",
                Solution = """
                    SortedDictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                        ["bow"] = 40,
                        ["arrows"] = 3,
                    };

                    List<string> catalogue = [.. prices.Keys, "(ask about the sword)"];
                    SortedSet<int> tags = [.. prices.Values];

                    Console.WriteLine($"For sale: {string.Join(", ", catalogue)}");
                    Console.WriteLine($"Price tags: {string.Join(", ", tags)}");
                    """,
            },
            new Exercise
            {
                Id = "3.4.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Still to explore",
                Prompt = """
                    Write an iterator `Floor` that takes a floor number and how many rooms it has, and yields each room's name as `1-1`, `1-2` and so on. Build the keep as one `List<string>`, with a spread of `Floor(1, 3)`, a spread of `Floor(2, 2)`, and the `roof` on the end. Spread two days of exploring into a `SortedSet<string>` of rooms seen. Then write an iterator `Unseen` that takes any `IEnumerable<string>` of rooms and an `IReadOnlySet<string>` of rooms seen, and yields only the rooms not yet seen. Spread it into a list:

                    ```
                    string[] dayOne = ["1-1", "1-2"];
                    string[] dayTwo = ["1-2", "2-1"];
                    ```

                    ```text
                    Keep: 6 rooms
                    Seen: 1-1, 1-2, 2-1
                    Still to explore: 1-3, 2-2, roof
                    ```
                    """,
                ExpectedOutput = "Keep: 6 rooms\nSeen: 1-1, 1-2, 2-1\nStill to explore: 1-3, 2-2, roof",
                MustContain = [".. Floor(1, 3)", ".. Floor(2, 2)", "IReadOnlySet<string>", ".. Unseen("],
                MustNotContain = [".Add(", "1-3, 2-2"],
                Hint = "Floor yields $\"{floor}-{room}\" in a for loop. Unseen walks the rooms and yields each one for which !seen.Contains(room). A SortedSet is an IReadOnlySet, so it can be passed straight in.",
                Solution = """
                    string[] dayOne = ["1-1", "1-2"];
                    string[] dayTwo = ["1-2", "2-1"];

                    List<string> keep = [.. Floor(1, 3), .. Floor(2, 2), "roof"];
                    SortedSet<string> seen = [.. dayOne, .. dayTwo];
                    List<string> toExplore = [.. Unseen(keep, seen)];

                    Console.WriteLine($"Keep: {keep.Count} rooms");
                    Console.WriteLine($"Seen: {string.Join(", ", seen)}");
                    Console.WriteLine($"Still to explore: {string.Join(", ", toExplore)}");

                    IEnumerable<string> Floor(int floor, int rooms)
                    {
                        for (int room = 1; room <= rooms; room++)
                        {
                            yield return $"{floor}-{room}";
                        }
                    }

                    IEnumerable<string> Unseen(IEnumerable<string> rooms, IReadOnlySet<string> visited)
                    {
                        foreach (string room in rooms)
                        {
                            if (!visited.Contains(room))
                            {
                                yield return room;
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
                Id = "3.4.7.d1",
                Prompt = """
                    This program should print `3 in the party`, but it doesn't compile: error **CS9176** says there's no target type for the collection expression. Square brackets can become many types, so tell C# which one you want.
                    """,
                BrokenCode = """
                    string[] heroes = ["Ayla", "Bram"];
                    List<string> companions = ["Rook"];

                    var party = [.. heroes, .. companions];
                    Console.WriteLine($"{party.Count} in the party");
                    """,
                ExpectedOutput = "3 in the party",
                Hint = "var means \"work the type out from the value\", but a collection expression gets its type from where it's going. Write the type instead of var.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram"];
                    List<string> companions = ["Rook"];

                    List<string> party = [.. heroes, .. companions];
                    Console.WriteLine($"{party.Count} in the party");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What can a spread .. spread?",
                null,
                ["Any sequence: anything foreach can walk, such as a list, a set, a queue or an iterator's result", "Only arrays", "Only arrays and lists", "Only collections of the same type as the one being made"],
                0,
                "A spread walks its sequence as foreach would, so any sequence works."),
            new QuizQuestion(
                "When does Recruits() run here?",
                "List<string> party = [.. heroes, .. Recruits()];",
                ["There and then, while the list is made, all the way to its end", "Each time party is printed", "Only when party[2] is read", "Never: spreads are lazy"],
                0,
                "A collection expression collects every item when it's made. After that, the list holds the recruits, and Recruits never runs again."),
            new QuizQuestion(
                "What collection does C# make here?",
                "IList<int> rolls = [1, 2];",
                ["A List<int>", "An int[]", "A read-only collection that refuses Add", "A HashSet<int>"],
                0,
                "IList<T> and ICollection<T> promise Add, so C# makes a List<T>. For the read-only interfaces, it picks a collection that refuses changes."),
            new QuizQuestion(
                "What's wrong with this line?",
                "var all = [.. heroes, .. companions];",
                ["CS9176: square brackets get their type from where they're going, and var gives them nowhere to go", "Nothing: all is a List<string>", "Nothing: all is a string[]", "A list can't be spread after an array"],
                0,
                "A collection expression has no type of its own. Write the type you want: List<string> all = [...];."),
            new QuizQuestion(
                "Hail is declared as void Hail(params IEnumerable<string> names). Which of these calls work?",
                "Hail(\"Ayla\", \"Bram\");\nHail(companions);\nHail();",
                ["All three: names listed one by one, a sequence handed over whole, and none at all", "Only the first", "Only the first and second", "None: params must be an array"],
                0,
                "Since C# 13, params can be other collection types too, such as IEnumerable<string>, and it works as it always has: list the arguments, pass a whole collection, or pass nothing."),
        ],
        RecapCards =
        [
            new RecapCard("3.4.7.c1", "What can you spread with .. in a collection expression?", "Any sequence: arrays, lists, sets, queues, a dictionary's Keys or Values, your own collections, and what an iterator gives back."),
            new RecapCard("3.4.7.c2", "What happens when you spread an iterator?", "It's walked to the end there and then, once, and its items are kept. Never spread an endless one."),
            new RecapCard("3.4.7.c3", "Which types can square brackets make?", "Arrays, lists, sets, your own collections with Add, IEnumerable<T> and the read-only interfaces (made for reading only), and ICollection<T> and IList<T> (made as a List<T>)."),
            new RecapCard("3.4.7.c4", "What can a params parameter be since C# 13?", "Other collection types as well as arrays, such as a List<T> or one of the collection interfaces: params IEnumerable<int>."),
        ],
    };

    private static LessonContent CovarianceAndContravariance() => new()
    {
        LessonId = "3.4.8",
        Concept = """
            Every wolf is a monster, so a method that wants a Monster takes a Wolf (lesson 2.9.2). But lesson 2.13.10 showed that a crate of wolves isn't a crate of monsters: if a Crate<Wolf> could be used as a Crate<Monster>, code could put a goblin in with the wolves. A List<Wolf> isn't a List<Monster>, for the same reason. Some interfaces, though, never take anything in. An IEnumerable<Wolf> only hands wolves out, and every wolf it hands out is a monster, so using it as an IEnumerable<Monster> is safe, and C# allows it. That's **covariance**: using a more specific type where a general one is expected, as when an IEnumerable<Wolf> is used as an IEnumerable<Monster>. It's marked `out`.

            The other way round is **contravariance**: using a more general type where a specific one is expected, as when a comparer for any monster sorts wolves. A comparer only takes monsters in, to compare them, and one that can compare any two monsters can certainly compare two wolves. It's marked `in`.

            Together, covariance and contravariance are called **variance**: whether a generic interface can be used with a more specific or a more general type argument.

            **Why you'd want them.** A Report method written once for monsters takes the pack of wolves, the swarm of bats and the band of goblins, with no list of monsters built for each. One ByLevel comparer sorts every kind of monster list. The code is written for the general type, and works for every specific one.

            Think of a basket of apples. You can hand it to someone who asked for a basket of fruit, as long as all they'll do is take fruit out: if they might put a banana in, it isn't safe. And a judge at the fair who can judge any fruit can be asked to judge the apples.

            **A pack of wolves, reported as monsters:**

            ```
            List<Wolf> pack = [new Wolf("Grey", 3), new Wolf("Ash", 5)];
            Report(pack);

            void Report(IEnumerable<Monster> monsters)
            {
                foreach (Monster monster in monsters)
                {
                    Console.WriteLine($"{monster.Name}, level {monster.Level}");
                }
            }

            class Monster(string name, int level)
            {
                public string Name { get; } = name;
                public int Level { get; } = level;
            }

            class Wolf(string name, int level) : Monster(name, level)
            {
            }
            ```

            ```text
            Grey, level 3
            Ash, level 5
            ```

            **Piece by piece:**

            - Report asks for an `IEnumerable<Monster>`, and is given a `List<Wolf>`. A List<Wolf> is an IEnumerable<Wolf>, and covariance lets that be used as an IEnumerable<Monster>.
            - Inside, each item comes out as a Monster, and is one. Report can't put anything into the list, so nothing can go wrong.
            - Nothing is copied: Report walks the very same list of wolves.

            **Where out comes from.** .NET declares the interface as `IEnumerable<out T>`. The out promises that T only ever comes out of it, as what its members give back, and never goes in as a parameter. That promise is what makes the conversion safe, and the compiler checks every member against it.

            **A comparer for any monster sorts wolves.** IComparer<T> is declared `IComparer<in T>`: T only goes in, to Compare. So a comparer written for monsters sorts a list of wolves:

            ```
            pack.Sort(new ByLevel());

            class ByLevel : IComparer<Monster>
            {
                public int Compare(Monster? x, Monster? y)
                {
                    if (x is null)
                    {
                        return y is null ? 0 : -1;
                    }

                    if (y is null)
                    {
                        return 1;
                    }

                    return x.Level.CompareTo(y.Level);
                }
            }
            ```

            The pack's Sort wants an IComparer<Wolf>. ByLevel is an IComparer<Monster>, and contravariance lets it be used as one: every wolf Sort hands it is a monster it can compare.

            **Which way .NET's interfaces go:**

            - out: IEnumerable<T>, IEnumerator<T>, IReadOnlyCollection<T> and IReadOnlyList<T>. They only hand items out.
            - in: IComparer<T>, IComparable<T> and IEqualityComparer<T>. They only take items in.
            - Neither: ICollection<T>, IList<T>, List<T> and every other class. Items go in, with Add, and come out, with the indexer, so a List<Wolf> is never a List<Monster>.

            **Your own.** Put out or in before a type parameter of your own interface, when T only goes one way. IHolder<T> from lesson 2.13.7 only hands its T out, so it can be covariant; a judge only takes its T in:

            ```
            interface IHolder<out T>
            {
                T Held { get; }
            }

            interface IJudge<in T>
            {
                bool Approves(T item);
            }
            ```

            **The rules:**

            1. Covariance, out: an interface of Wolf can be used as the same interface of Monster. T may only come out: return types and get-only properties.
            2. Contravariance, in: an interface of Monster can be used as the same interface of Wolf. T may only go in: parameters.
            3. Only interfaces, and the delegates of unit 3.5, can have out or in. Classes never can, so List<T> is neither.
            4. Only reference types: an IEnumerable<int> isn't an IEnumerable<object>.
            5. A method that only reads should ask for IEnumerable<T> or IReadOnlyList<T>, so lists of derived types can be passed in.

            **Common mistakes:**

            - Passing a List<Wolf> to a method that takes a List<Monster> or an IList<Monster>: **CS1503**. If the method only reads, ask for an IEnumerable<Monster> or an IReadOnlyList<Monster> instead.
            - An out type parameter used for a method's parameter: **CS1961**, Invalid variance, which says T must be contravariantly valid there, because it's covariant. In the same way, an in type parameter can't be a return type.
            - out or in on a class's type parameter: **CS1960**, Invalid variance modifier. Only interface and delegate type parameters can be specified as variant.
            - Expecting it to work with value types. Passing a List<int> where an IEnumerable<object> is wanted is **CS1503**.
            """,
        UnderTheHood = """
            **Neither way.** An interface whose type parameter has neither out nor in can't be converted either way: an IList<Wolf> is never an IList<Monster>, and an IList<Monster> is never an IList<Wolf>.

            **Why it costs nothing.** A List<Wolf> used as an IEnumerable<Monster> is the same object, holding the same references. A reference to a wolf is already a reference to a monster: the computer stores them in exactly the same way. So nothing is copied and nothing is checked while the program runs. The compiler did all the checking, member by member, when it accepted the out.

            **Why value types are left out.** An int is stored as the number itself, not as a reference to an object. Using a sequence of ints as a sequence of objects would mean boxing every item (lesson 2.11.6) as it came out, which a simple conversion can't do. So variance only works when the type arguments are reference types. When you need it for ints, a generic method, `void Show<T>(IEnumerable<T> items)`, takes a sequence of anything.

            **Arrays did it first, unsafely.** Arrays are covariant too: a Wolf[] can be used as a Monster[]. But arrays let items in as well as out, so storing a goblin into that array stops the program with an ArrayTypeMismatchException (lesson 2.13.10). Interfaces with out are safe because the compiler makes sure nothing can go in.

            **Coming up.** Delegates, in unit 3.5, can be variant too: the Func and Action types of lesson 3.5.4 are declared with out and in, for the same reasons.
            """,
        Words =
        [
            new GlossaryWord("variance", "Whether a generic interface or delegate can be used with a more specific or more general type argument: covariance, contravariance, or neither."),
        ],
        Examples =
        [
            new WorkedExample(
                "One report for every pack",
                """
                List<Wolf> pack = [new Wolf("Grey", 3), new Wolf("Ash", 5)];
                Bat[] swarm = [new Bat("Flit", 2), new Bat("Gloom", 4)];

                Report("The pack", pack);
                Report("The swarm", swarm);

                void Report(string title, IEnumerable<Monster> monsters)
                {
                    Console.WriteLine($"{title}:");
                    foreach (Monster monster in monsters)
                    {
                        Console.WriteLine($"  {monster.Name}, level {monster.Level}");
                    }
                }

                class Monster(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;
                }

                class Wolf(string name, int level) : Monster(name, level)
                {
                }

                class Bat(string name, int level) : Monster(name, level)
                {
                }
                """,
                """
                This prints:

                ```text
                The pack:
                  Grey, level 3
                  Ash, level 5
                The swarm:
                  Flit, level 2
                  Gloom, level 4
                ```

                Report is written once, for any sequence of monsters. A List<Wolf> and a Bat[] are both sequences of something derived from Monster, and IEnumerable<T> is covariant, so both can be passed in. Neither collection is copied: Report walks the originals.

                **Try this:** change Report's parameter to `List<Monster> monsters`. Both calls become **CS1503**: a list lets items in, so it can't be covariant.
                """),
            new WorkedExample(
                "One comparer for every kind",
                """
                List<Wolf> pack = [new Wolf("Grey", 5), new Wolf("Ash", 3), new Wolf("Tor", 4)];
                List<Bat> swarm = [new Bat("Gloom", 4), new Bat("Flit", 2)];

                ByLevel byLevel = new();
                pack.Sort(byLevel);
                swarm.Sort(byLevel);

                foreach (Wolf wolf in pack)
                {
                    Console.WriteLine($"{wolf.Name} ({wolf.Level})");
                }

                Console.WriteLine($"Weakest bat: {swarm[0].Name}");

                class Monster(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;
                }

                class Wolf(string name, int level) : Monster(name, level)
                {
                }

                class Bat(string name, int level) : Monster(name, level)
                {
                }

                class ByLevel : IComparer<Monster>
                {
                    public int Compare(Monster? x, Monster? y)
                    {
                        if (x is null)
                        {
                            return y is null ? 0 : -1;
                        }

                        if (y is null)
                        {
                            return 1;
                        }

                        return x.Level.CompareTo(y.Level);
                    }
                }
                """,
                """
                This prints:

                ```text
                Ash (3)
                Tor (4)
                Grey (5)
                Weakest bat: Flit
                ```

                The pack's Sort wants an IComparer<Wolf>, and the swarm's an IComparer<Bat>. One ByLevel, an IComparer<Monster>, serves both, because IComparer<T> is contravariant: whatever wolves or bats Sort hands it, it compares them as monsters. No two levels are equal, so the order is the same on every run.

                **Try this:** add a Goblin class derived from Monster, and sort a List<Goblin> with the same comparer.
                """),
            new WorkedExample(
                "A cage of your own",
                """
                Cage<Wolf> wolfCage = new(new Wolf("Grey", 3));
                Cage<Bat> batCage = new(new Bat("Flit", 2));

                IHolder<Monster>[] cages = [wolfCage, batCage];
                foreach (IHolder<Monster> cage in cages)
                {
                    Console.WriteLine($"The cage holds {cage.Held.Name}.");
                }

                interface IHolder<out T>
                {
                    T Held { get; }
                }

                class Cage<T>(T inside) : IHolder<T>
                {
                    public T Held { get; } = inside;
                }

                class Monster(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;
                }

                class Wolf(string name, int level) : Monster(name, level)
                {
                }

                class Bat(string name, int level) : Monster(name, level)
                {
                }
                """,
                """
                This prints:

                ```text
                The cage holds Grey.
                The cage holds Flit.
                ```

                IHolder only hands its T out, through the get-only property Held, so it can be marked out. Then a Cage<Wolf>, which is an IHolder<Wolf>, can go into an array of IHolder<Monster>, and so can a Cage<Bat>. The cages themselves are classes, so a Cage<Wolf> is never a Cage<Monster>: only the interface is covariant.

                **Try this:** take the out away. Both cages in the array become errors, because IHolder<Wolf> and IHolder<Monster> are now unrelated.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                List<Wolf> pack = [new Wolf("Grey", 3)];
                IEnumerable<Monster> first = pack;
                IReadOnlyList<Monster> second = pack;
                List<Monster> third = pack;
                """,
                "Wolf is derived from Monster. Which line won't compile?",
                ["List<Monster> third = pack;", "IEnumerable<Monster> first = pack;", "IReadOnlyList<Monster> second = pack;", "None of them: a wolf is a monster"],
                0,
                "IEnumerable<T> and IReadOnlyList<T> are covariant, because they only hand items out. List<T> is a class, and lets items in, so it's never covariant."),
            new PredictQuestion(
                """
                List<Wolf> pack = [new Wolf("Grey", 5), new Wolf("Ash", 3), new Wolf("Tor", 4)];
                pack.Sort(new ByLevel());
                Console.WriteLine(pack[0].Name);
                """,
                "ByLevel is an IComparer<Monster> that puts the lowest level first. What does this print?",
                ["Ash", "Grey", "Tor", "Error CS1503: an IComparer<Monster> can't sort wolves"],
                0,
                "IComparer<T> is contravariant, so a comparer for any monster can sort wolves. The lowest level, Ash at 3, comes first."),
            new PredictQuestion(
                """
                List<int> rolls = [4, 6];
                Show(rolls);

                void Show(IEnumerable<object> items)
                {
                    Console.WriteLine(string.Join(" ", items));
                }
                """,
                "What happens?",
                ["Error CS1503: an IEnumerable<int> isn't an IEnumerable<object>", "It prints 4 6", "It prints System.Int32 System.Int32", "It stops with an exception when it runs"],
                0,
                "Variance only works for reference types. An int would have to be boxed to be an object, so the conversion isn't allowed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.4.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Call the roll",
                Prompt = """
                    Write a class `Monster` with a primary constructor and two properties, Name and Level, and two classes derived from it, `Wolf` and `Goblin`. Write a method `Roll` that takes an `IEnumerable<Monster>` and prints each one. Call it with a `List<Wolf>` holding Grey (level 3) and Ash (level 5), then with a `Goblin[]` holding Snag (level 2):

                    ```text
                    Grey (level 3)
                    Ash (level 5)
                    Snag (level 2)
                    ```
                    """,
                ExpectedOutput = "Grey (level 3)\nAsh (level 5)\nSnag (level 2)",
                MustContain = ["IEnumerable<Monster>", "List<Wolf>", "Goblin[]", ": Monster("],
                MustNotContain = ["List<Monster>", "Grey (level"],
                Hint = "class Wolf(string name, int level) : Monster(name, level) { }. A List<Wolf> and a Goblin[] are both sequences of monsters, so both can be passed to Roll.",
                Solution = """
                    List<Wolf> pack = [new Wolf("Grey", 3), new Wolf("Ash", 5)];
                    Goblin[] band = [new Goblin("Snag", 2)];

                    Roll(pack);
                    Roll(band);

                    void Roll(IEnumerable<Monster> monsters)
                    {
                        foreach (Monster monster in monsters)
                        {
                            Console.WriteLine($"{monster.Name} (level {monster.Level})");
                        }
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }

                    class Goblin(string name, int level) : Monster(name, level)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Levels by position",
                Prompt = """
                    With Monster and Wolf as in the lesson, write a method `TotalLevel` that takes an `IReadOnlyList<Monster>` and adds up the levels, with a for loop over the indexes. Call it with a `List<Wolf>` of Grey (level 3) and Ash (level 5):

                    ```text
                    Pack: 8 levels
                    ```
                    """,
                ExpectedOutput = "Pack: 8 levels",
                MustContain = ["IReadOnlyList<Monster>", "List<Wolf>", "for ("],
                MustNotContain = ["(List<Monster>", "new List<Monster>", "8 levels"],
                Hint = "IReadOnlyList<T> is covariant, so a List<Wolf> can be passed as an IReadOnlyList<Monster>. Inside, monsters[i].Level and monsters.Count work as for any list.",
                Solution = """
                    List<Wolf> pack = [new Wolf("Grey", 3), new Wolf("Ash", 5)];
                    Console.WriteLine($"Pack: {TotalLevel(pack)} levels");

                    int TotalLevel(IReadOnlyList<Monster> monsters)
                    {
                        int total = 0;
                        for (int i = 0; i < monsters.Count; i++)
                        {
                            total += monsters[i].Level;
                        }

                        return total;
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Let the wolves in",
                Prompt = """
                    `Warn(pack)` doesn't compile: **CS1503**, because Warn asks for a List<Monster>, and a List<Wolf> isn't one. Warn only reads the monsters, so change its parameter to `IEnumerable<Monster>`. It should print:

                    ```text
                    Beware Grey!
                    Beware Ash!
                    ```
                    """,
                StarterCode = """
                    List<Wolf> pack = [new Wolf("Grey", 3), new Wolf("Ash", 5)];
                    Warn(pack);

                    void Warn(List<Monster> monsters)
                    {
                        foreach (Monster monster in monsters)
                        {
                            Console.WriteLine($"Beware {monster.Name}!");
                        }
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }
                    """,
                ExpectedOutput = "Beware Grey!\nBeware Ash!",
                MustContain = ["IEnumerable<Monster> monsters"],
                MustNotContain = ["(List<Monster>", "List<Monster> pack"],
                Hint = "IEnumerable<T> is covariant, marked out: an IEnumerable<Wolf> can be used as an IEnumerable<Monster>.",
                Solution = """
                    List<Wolf> pack = [new Wolf("Grey", 3), new Wolf("Ash", 5)];
                    Warn(pack);

                    void Warn(IEnumerable<Monster> monsters)
                    {
                        foreach (Monster monster in monsters)
                        {
                            Console.WriteLine($"Beware {monster.Name}!");
                        }
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.8.e4",
                Tier = ExerciseTier.Core,
                Title = "One comparer for both",
                Prompt = """
                    With Monster, Wolf and Bat as in the lesson, write a comparer `ByLevel` that implements `IComparer<Monster>`, lowest level first, dealing with null as lesson 3.1.6 does. Sort a list of wolves and a list of bats with it, then print each list in order:

                    ```
                    List<Wolf> pack = [new Wolf("Grey", 5), new Wolf("Ash", 3)];
                    List<Bat> swarm = [new Bat("Gloom", 4), new Bat("Flit", 2), new Bat("Moth", 6)];
                    ```

                    ```text
                    Wolves: Ash, Grey
                    Bats: Flit, Gloom, Moth
                    ```
                    """,
                ExpectedOutput = "Wolves: Ash, Grey\nBats: Flit, Gloom, Moth",
                MustContain = ["IComparer<Monster>", "pack.Sort(new ByLevel())", "swarm.Sort(new ByLevel())"],
                MustNotContain = ["IComparer<Wolf>", "IComparer<Bat>", "Ash, Grey"],
                Hint = "A method Names(IEnumerable<Monster> monsters) that collects the names in a List<string> and joins them saves writing the printing twice, and is covariant too.",
                Solution = """
                    List<Wolf> pack = [new Wolf("Grey", 5), new Wolf("Ash", 3)];
                    List<Bat> swarm = [new Bat("Gloom", 4), new Bat("Flit", 2), new Bat("Moth", 6)];

                    pack.Sort(new ByLevel());
                    swarm.Sort(new ByLevel());

                    Console.WriteLine($"Wolves: {Names(pack)}");
                    Console.WriteLine($"Bats: {Names(swarm)}");

                    string Names(IEnumerable<Monster> monsters)
                    {
                        List<string> names = [];
                        foreach (Monster monster in monsters)
                        {
                            names.Add(monster.Name);
                        }

                        return string.Join(", ", names);
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }

                    class Bat(string name, int level) : Monster(name, level)
                    {
                    }

                    class ByLevel : IComparer<Monster>
                    {
                        public int Compare(Monster? x, Monster? y)
                        {
                            if (x is null)
                            {
                                return y is null ? 0 : -1;
                            }

                            if (y is null)
                            {
                                return 1;
                            }

                            return x.Level.CompareTo(y.Level);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the cage",
                Prompt = """
                    Without looking back, declare a covariant interface `IHolder<out T>` with a get-only property `Held` of type T, and a generic class `Cage<T>` that implements it, holding whatever its primary constructor is given. With Monster and Wolf as in the lesson, keep a `Cage<Wolf>` holding Grey (level 3) in a variable of type `IHolder<Monster>`, and print:

                    ```text
                    The cage holds Grey, level 3.
                    ```
                    """,
                ExpectedOutput = "The cage holds Grey, level 3.",
                MustContain = ["interface IHolder<out T>", "IHolder<Monster>", "new Cage<Wolf>("],
                MustNotContain = ["Cage<Monster>", "holds Grey"],
                Hint = "IHolder<Monster> cage = new Cage<Wolf>(new Wolf(\"Grey\", 3)); compiles only because of the out. cage.Held is a Monster, so it has Name and Level.",
                Solution = """
                    IHolder<Monster> cage = new Cage<Wolf>(new Wolf("Grey", 3));
                    Console.WriteLine($"The cage holds {cage.Held.Name}, level {cage.Held.Level}.");

                    interface IHolder<out T>
                    {
                        T Held { get; }
                    }

                    class Cage<T>(T inside) : IHolder<T>
                    {
                        public T Held { get; } = inside;
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The judge of the hunt",
                Prompt = """
                    Declare a contravariant interface `IJudge<in T>` with one method, `bool Approves(T item)`, and a class `LevelJudge` with a primary constructor taking a minimum level, which implements `IJudge<Monster>` and approves monsters at or above it. Write a method `Pick` that takes an `IEnumerable<Wolf>` and an `IJudge<Wolf>`, and prints each wolf the judge approves. Call it with this pack and a LevelJudge for level 4:

                    ```
                    List<Wolf> pack = [new Wolf("Grey", 3), new Wolf("Ash", 5), new Wolf("Tor", 4)];
                    ```

                    ```text
                    Ash is picked.
                    Tor is picked.
                    ```
                    """,
                ExpectedOutput = "Ash is picked.\nTor is picked.",
                MustContain = ["interface IJudge<in T>", "IJudge<Wolf>", ": IJudge<Monster>", "new LevelJudge(4)"],
                MustNotContain = ["Ash is picked", "IJudge<Wolf> judge = new"],
                Hint = "Pick(pack, new LevelJudge(4)) compiles only because of the in: an IJudge<Monster> can judge wolves. Inside Pick, if (judge.Approves(wolf)) decides.",
                Solution = """
                    List<Wolf> pack = [new Wolf("Grey", 3), new Wolf("Ash", 5), new Wolf("Tor", 4)];
                    Pick(pack, new LevelJudge(4));

                    void Pick(IEnumerable<Wolf> wolves, IJudge<Wolf> judge)
                    {
                        foreach (Wolf wolf in wolves)
                        {
                            if (judge.Approves(wolf))
                            {
                                Console.WriteLine($"{wolf.Name} is picked.");
                            }
                        }
                    }

                    interface IJudge<in T>
                    {
                        bool Approves(T item);
                    }

                    class LevelJudge(int minimum) : IJudge<Monster>
                    {
                        public bool Approves(Monster item)
                        {
                            return item.Level >= minimum;
                        }
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Out means out",
                Prompt = """
                    This program doesn't compile: **CS1961**, Invalid variance, because IShelf's T is marked out but Put takes a T in. The shelf of wolves needs to be used as an `IShelf<Monster>`, so keep the out, and move Put out of the interface: the Shelf class can keep it as its own public method. It should print:

                    ```text
                    Ash
                    ```
                    """,
                StarterCode = """
                    Shelf<Wolf> wolves = new();
                    wolves.Put(new Wolf("Grey", 3));
                    wolves.Put(new Wolf("Ash", 5));
                    IShelf<Monster> shelf = wolves;
                    Console.WriteLine(shelf.Peek().Name);

                    interface IShelf<out T>
                    {
                        T Peek();
                        void Put(T item);
                    }

                    class Shelf<T> : IShelf<T>
                    {
                        private readonly List<T> items = [];

                        public T Peek() => items[^1];

                        public void Put(T item)
                        {
                            items.Add(item);
                        }
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }
                    """,
                ExpectedOutput = "Ash",
                MustContain = ["interface IShelf<out T>", "IShelf<Monster> shelf = wolves;"],
                Hint = "An out T may only come out: Peek gives a T back, which is fine, but Put takes one in. Delete Put from the interface; the class's public Put still works through the wolves variable.",
                Solution = """
                    Shelf<Wolf> wolves = new();
                    wolves.Put(new Wolf("Grey", 3));
                    wolves.Put(new Wolf("Ash", 5));
                    IShelf<Monster> shelf = wolves;
                    Console.WriteLine(shelf.Peek().Name);

                    interface IShelf<out T>
                    {
                        T Peek();
                    }

                    class Shelf<T> : IShelf<T>
                    {
                        private readonly List<T> items = [];

                        public T Peek() => items[^1];

                        public void Put(T item)
                        {
                            items.Add(item);
                        }
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bestiary",
                Prompt = """
                    With Monster, Wolf and Bat as in the lesson, write:

                    - a comparer `ByLevelThenName`, an `IComparer<Monster>` that puts the lowest level first and, when levels are equal, compares names with string.Compare and StringComparison.Ordinal;
                    - a method `Show` that takes a title and an `IEnumerable<Monster>`, and prints them on one line as `Ash (3)`.

                    Sort the wolves and the bats, each with the same comparer, and show them. Then spread both into one `List<Monster>`, sort that, show it, and print the name of its last monster as the strongest:

                    ```
                    List<Wolf> wolves = [new Wolf("Grey", 5), new Wolf("Ash", 3), new Wolf("Tor", 5)];
                    List<Bat> bats = [new Bat("Gloom", 5), new Bat("Flit", 2)];
                    ```

                    ```text
                    Wolves: Ash (3), Grey (5), Tor (5)
                    Bats: Flit (2), Gloom (5)
                    All: Flit (2), Ash (3), Gloom (5), Grey (5), Tor (5)
                    Strongest: Tor
                    ```
                    """,
                ExpectedOutput = "Wolves: Ash (3), Grey (5), Tor (5)\nBats: Flit (2), Gloom (5)\nAll: Flit (2), Ash (3), Gloom (5), Grey (5), Tor (5)\nStrongest: Tor",
                MustContain = ["IComparer<Monster>", "IEnumerable<Monster>", "List<Monster> all = [.. wolves, .. bats]", "StringComparison.Ordinal"],
                MustNotContain = ["IComparer<Wolf>", "IComparer<Bat>", "Strongest: Tor"],
                Hint = "In Compare, after the null checks: if the levels differ, return x.Level.CompareTo(y.Level); otherwise return string.Compare(x.Name, y.Name, StringComparison.Ordinal). Show builds a List<string> of $\"{monster.Name} ({monster.Level})\" and joins it.",
                Solution = """
                    List<Wolf> wolves = [new Wolf("Grey", 5), new Wolf("Ash", 3), new Wolf("Tor", 5)];
                    List<Bat> bats = [new Bat("Gloom", 5), new Bat("Flit", 2)];
                    ByLevelThenName order = new();

                    wolves.Sort(order);
                    bats.Sort(order);
                    Show("Wolves", wolves);
                    Show("Bats", bats);

                    List<Monster> all = [.. wolves, .. bats];
                    all.Sort(order);
                    Show("All", all);
                    Console.WriteLine($"Strongest: {all[^1].Name}");

                    void Show(string title, IEnumerable<Monster> monsters)
                    {
                        List<string> entries = [];
                        foreach (Monster monster in monsters)
                        {
                            entries.Add($"{monster.Name} ({monster.Level})");
                        }

                        Console.WriteLine($"{title}: {string.Join(", ", entries)}");
                    }

                    class Monster(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }

                    class Wolf(string name, int level) : Monster(name, level)
                    {
                    }

                    class Bat(string name, int level) : Monster(name, level)
                    {
                    }

                    class ByLevelThenName : IComparer<Monster>
                    {
                        public int Compare(Monster? x, Monster? y)
                        {
                            if (x is null)
                            {
                                return y is null ? 0 : -1;
                            }

                            if (y is null)
                            {
                                return 1;
                            }

                            if (x.Level != y.Level)
                            {
                                return x.Level.CompareTo(y.Level);
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.4.8.d1",
                Prompt = """
                    This program should print the rolls and the names. The names work, but `Show("Rolls", rolls)` doesn't compile: error **CS1503** says it can't convert a List<int> to an IEnumerable<object>. Variance only works for reference types. Make Show a generic method, so that it takes a sequence of any type:

                    ```text
                    Rolls: 4 6 1
                    Names: Ayla Bram
                    ```
                    """,
                BrokenCode = """
                    List<int> rolls = [4, 6, 1];
                    string[] names = ["Ayla", "Bram"];

                    Show("Rolls", rolls);
                    Show("Names", names);

                    void Show(string title, IEnumerable<object> items)
                    {
                        Console.WriteLine($"{title}: {string.Join(" ", items)}");
                    }
                    """,
                ExpectedOutput = "Rolls: 4 6 1\nNames: Ayla Bram",
                Hint = "A string is a reference type, so an IEnumerable<string> can be an IEnumerable<object>. An int isn't. Give Show its own type parameter, as in lesson 2.13.2, and take an IEnumerable<T>.",
                Solution = """
                    List<int> rolls = [4, 6, 1];
                    string[] names = ["Ayla", "Bram"];

                    Show("Rolls", rolls);
                    Show("Names", names);

                    void Show<T>(string title, IEnumerable<T> items)
                    {
                        Console.WriteLine($"{title}: {string.Join(" ", items)}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is covariance?",
                null,
                ["Using a more specific type where a general one is expected, as when an IEnumerable<Wolf> is used as an IEnumerable<Monster>", "Using a more general type where a specific one is expected", "Copying a list of wolves into a new list of monsters", "Turning a value type into an object"],
                0,
                "It's marked out, and it's safe because the interface only hands items out."),
            new QuizQuestion(
                "Why can an IComparer<Monster> sort a List<Wolf>?",
                null,
                ["IComparer<T> is contravariant: a comparer that compares any monsters can compare wolves", "Because List<Wolf> is a List<Monster>", "Because Sort ignores the comparer's type", "It can't: it's CS1503"],
                0,
                "IComparer<in T> only takes T in. Every wolf it's handed is a monster, so it's safe to use it where an IComparer<Wolf> is wanted."),
            new QuizQuestion(
                "Why isn't a List<Wolf> a List<Monster>?",
                null,
                ["A list lets items in, so through a List<Monster> code could Add a goblin to the wolves", "Because List<T> isn't generic", "Because wolves and monsters are different sizes", "It is, since C# 13"],
                0,
                "Covariance is only safe when nothing can go in. List<T> is a class, and classes can never be variant."),
            new QuizQuestion(
                "What's wrong with this interface?",
                "interface IShelf<out T>\n{\n    void Put(T item);\n}",
                ["CS1961: an out type parameter can't be used for a method's parameter", "Nothing: out means Put can take items out", "An interface can't be generic", "CS1960: only classes can use out"],
                0,
                "out promises T only comes out. Put takes a T in, which breaks the promise. A T taken in needs in, not out."),
            new QuizQuestion(
                "Why can't an IEnumerable<int> be used as an IEnumerable<object>?",
                null,
                ["Variance only works for reference types, and each int would have to be boxed", "Because int and object have different names", "Because IEnumerable<T> isn't covariant", "It can, with a warning"],
                0,
                "A reference to a wolf is already a reference to a monster, so nothing changes. An int isn't a reference at all."),
        ],
        RecapCards =
        [
            new RecapCard("3.4.8.c1", "What is covariance?", "Using a more specific type where a general one is expected, such as an IEnumerable<Wolf> as an IEnumerable<Monster>. It's marked out, and T may only come out."),
            new RecapCard("3.4.8.c2", "What is contravariance?", "Using a more general type where a specific one is expected, such as an IComparer<Monster> to sort wolves. It's marked in, and T may only go in."),
            new RecapCard("3.4.8.c3", "Which of .NET's collection interfaces are covariant?", "IEnumerable<T>, IEnumerator<T>, IReadOnlyCollection<T> and IReadOnlyList<T>. ICollection<T>, IList<T> and List<T> aren't."),
            new RecapCard("3.4.8.c4", "When does variance not work?", "On classes, such as List<T>, and with value types: an IEnumerable<int> isn't an IEnumerable<object>."),
        ],
    };

    private static LessonContent ProjectTheDungeonRoomByRoom() => new()
    {
        LessonId = "3.4.9",
        Concept = """
            **What you'll build:** a dungeon the hero explores room by room. The player moves on a room at a time, looks at the rooms ahead, asks which of them are dangerous and how far their health will carry them, looks back along the way out, and reads the journal of rooms seen. Every idea in this unit has a job: iterators make each part of the dungeon, a spread joins the parts, the dungeon is a sequence of its own, a read-only view shares what the hero has seen, and lazy iterators walk only as far as they need to.

            **The dungeon.** Six rooms, in order: the Gate (danger 0), the Guard room (2), the Stairwell (1), the Bone hall (3), the Crypt (2) and the Dragon's lair (5). The first three are the upper floor, the next two are the crypt, and the lair stands alone. The hero enters them one at a time, in order, and is always in the last room entered. A room's danger is the health it costs to get through: a hero with 6 health can get through rooms costing 1 and 3, but not a further 2, because that would leave them with nothing.

            **A sample run.** The prompts are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `map`, `next`, `next`, `ahead`, `danger`, `reach 6`, `back`, `journal`, `next` four times, `next` once more, `ahead`, `back`, `dance` and `done`, it prints:

            ```text
            Command?
            Rooms: Gate, Guard room, Stairwell, Bone hall, Crypt, Dragon's lair
            Command?
            You enter the Gate. Danger 0.
            Command?
            You enter the Guard room. Danger 2.
            Command?
            Ahead: Stairwell, Bone hall, Crypt, Dragon's lair
            Command?
            Dangerous rooms ahead: Bone hall, Dragon's lair
            Command?
            With 6 health you can reach: Stairwell, Bone hall
            Command?
            Behind you: Gate
            Command?
            1. Gate
            2. Guard room
            Command?
            You enter the Stairwell. Danger 1.
            Command?
            You enter the Bone hall. Danger 3.
            Command?
            You enter the Crypt. Danger 2.
            Command?
            You enter the Dragon's lair. Danger 5.
            Command?
            The way ends here.
            Command?
            Ahead: nothing
            Command?
            Behind you: Crypt, Bone hall, Stairwell, Guard room, Gate
            Command?
            Try map, next, ahead, danger, back, journal, reach N or done.
            Command?
            You leave after 6 rooms.
            ```

            **The pieces:**

            - `record Room(string Name, int Danger)`.
            - `Upper` and `Crypt`: iterators that yield the rooms of each part of the dungeon. The lair is a Room on its own.
            - `class Dungeon`, a sequence of rooms, made from any sequence of rooms. It keeps a private list of every room, and a private list of the rooms seen, shared through a read-only property, Seen. The rooms seen also say where the hero is: in the last of them.
            - Dungeon's method Enter, and three iterator methods: Ahead, WayOut and Reachable.
            - Local functions: Names, which turns any sequence of rooms into a line of text; Dangerous, an iterator that keeps only the rooms at or above a danger; and ShowJournal, which numbers the rooms seen.
            - The command loop, which reads what the player types and calls the rest.

            **The plan:**

            1. The rooms: Room, the two parts as iterators, and Names.
            2. The dungeon: a class that is a sequence of rooms.
            3. Entering: the rooms seen, and Enter.
            4. Ahead and behind: two iterators.
            5. Danger: an iterator that works on any sequence of rooms.
            6. How far you can go: a lazy walk that stops when the health runs out.
            7. The journal: a method that reads the rooms seen by position.
            8. The player's commands.

            Steps 1 to 7 test the program with a few lines after the setup, which each step replaces. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Plan from the outside in.** Start from the sample run, and for each line ask what it needs. `Ahead: Stairwell, Bone hall, Crypt, Dragon's lair` needs the rooms after the one the hero is in. `Behind you: Gate` needs the rooms entered, backwards, without the room the hero is in. `With 6 health you can reach: Stairwell, Bone hall` needs the rooms ahead, walked until the health runs out. Each of those is a walk through rooms, so each is an iterator, and one method, Names, turns any of them into a line of text.

            **One source of truth.** The rooms seen already say where the hero is: in the last of them, and seen.Count is the index of the next room. A separate number for the hero's place would be a second thing to keep in step with the list, and one day the two would disagree.

            **Choose each type for its job.** The dungeon is a sequence, so anything that walks rooms can walk it, including a spread. Seen is an IReadOnlyList<Room>, because the journal needs a Count and positions, and nothing outside the dungeon should change it: only Enter adds to it. Names and Dangerous ask for IEnumerable<Room>, the smallest promise, so they work on the dungeon, on the rooms seen, and on every iterator.

            **Let laziness do the work.** Reachable stops at the first room that would finish the hero, and never looks at the rooms after it. The `danger` command runs Dangerous over Ahead, so no list of the rooms ahead is ever built: each room is checked as it's reached.

            **Test the edges.** Each step's tests try more than the easy path: an empty sequence, which Names shows as nothing; the end of the dungeon, where Enter gives back null; health that runs out exactly, as 6 does at the Bone hall; the start, when nothing is behind you and the journal is empty; and a command the program doesn't know.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller sequence: the tower",
                """
                using System.Collections;

                Tower tower = new(["cellar", "hall", "library", "roof"]);
                Console.WriteLine($"Floors: {string.Join(", ", tower)}");
                Console.WriteLine($"Above the hall: {string.Join(", ", tower.Above("hall"))}");

                class Tower(IEnumerable<string> floors) : IEnumerable<string>
                {
                    private readonly List<string> levels = [.. floors];

                    public IEnumerable<string> Above(string floor)
                    {
                        for (int i = levels.IndexOf(floor) + 1; i < levels.Count; i++)
                        {
                            yield return levels[i];
                        }
                    }

                    public IEnumerator<string> GetEnumerator() => levels.GetEnumerator();

                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }
                """,
                """
                This prints:

                ```text
                Floors: cellar, hall, library, roof
                Above the hall: library, roof
                ```

                The same shape as the dungeon, smaller. The tower is made from any sequence of floors, keeps its own copy in a private list, and is a sequence itself, so string.Join walks it. Above is an iterator over part of the list: it starts just after the floor it's given, as Ahead starts just after the rooms seen.

                **Try this:** add an iterator method `Below(string floor)` that yields the floors under the one given, nearest first, as WayOut does.
                """),
            new WorkedExample(
                "A smaller command loop: the corridor",
                """
                string[] corridor = ["gate", "hall", "crypt"];
                IEnumerable<string> path = corridor;
                IEnumerator<string> walker = path.GetEnumerator();
                string here = "doorway";

                while (true)
                {
                    Console.WriteLine("Command?");
                    string command = Console.ReadLine() ?? "done";
                    if (command == "done")
                    {
                        break;
                    }

                    if (command == "next")
                    {
                        if (walker.MoveNext())
                        {
                            here = walker.Current;
                            Console.WriteLine($"You walk into the {here}.");
                        }
                        else
                        {
                            Console.WriteLine("The corridor ends.");
                        }
                    }
                    else if (command == "where")
                    {
                        Console.WriteLine($"You are in the {here}.");
                    }
                    else
                    {
                        Console.WriteLine("Try next, where or done.");
                    }
                }
                """,
                """
                The shape of step 8, with one sequence. Here the program walks the corridor with an enumerator of its own (lesson 3.4.1), one MoveNext for each `next`, so it needs no number for where the hero is: the enumerator remembers.

                Run it and type `next`, `where`, `next`, `next`, `next`, `dance` and `done`. After each `Command?`, it prints `You walk into the gate.`, `You are in the gate.`, `You walk into the hall.`, `You walk into the crypt.`, `The corridor ends.` and `Try next, where or done.`

                **Try this:** add a command `look` that prints the rooms still ahead. An enumerator can't look ahead without moving, which is one reason the dungeon keeps a list instead.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] dangers = [2, 1, 3];
                Console.WriteLine(string.Join(", ", Reachable(dangers, 3)));

                IEnumerable<int> Reachable(int[] rooms, int health)
                {
                    foreach (int danger in rooms)
                    {
                        health -= danger;
                        if (health <= 0)
                        {
                            yield break;
                        }

                        yield return danger;
                    }
                }
                """,
                "What does this print?",
                ["2", "2, 1", "2, 1, 3", "Nothing"],
                0,
                "3 health less 2 leaves 1, so the first room is reached. The next costs 1, which would leave 0, so the walk stops there."),
            new PredictQuestion(
                """
                List<string> seen = ["Gate", "Guard room", "Stairwell"];
                List<string> behind = [];
                for (int i = seen.Count - 2; i >= 0; i--)
                {
                    behind.Add(seen[i]);
                }

                Console.WriteLine(string.Join(", ", behind));
                """,
                "What does this print?",
                ["Guard room, Gate", "Stairwell, Guard room, Gate", "Gate, Guard room", "Gate"],
                0,
                "The hero is in the last room seen, the Stairwell, so the walk back starts one before it and counts down to the Gate."),
            new PredictQuestion(
                """
                List<string> rooms = ["Gate", "Hall"];
                List<string> seen = [];
                for (int i = 0; i < 3; i++)
                {
                    if (seen.Count < rooms.Count)
                    {
                        seen.Add(rooms[seen.Count]);
                    }
                }

                Console.WriteLine($"{seen.Count}: {string.Join(", ", seen)}");
                """,
                "What does this print?",
                ["2: Gate, Hall", "3: Gate, Hall, Hall", "1: Gate", "It stops with an ArgumentOutOfRangeException"],
                0,
                "seen.Count is the index of the next room. On the third time round every room has been seen, so the guard stops anything being added."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "3.4.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the rooms",
                Prompt = """
                    Write a program that starts with the comment `// The dungeon, room by room` and has:

                    - a record `Room(string Name, int Danger)`;
                    - two iterators that yield the rooms of each part of the dungeon: `Upper`, with the Gate (danger 0), the Guard room (2) and the Stairwell (1), and `Crypt`, with the Bone hall (3) and the Crypt (2);
                    - `lair`, a Room for the Dragon's lair (danger 5);
                    - `layout`, a `List<Room>` made with one collection expression: the rooms of Upper, then the rooms of Crypt, then the lair;
                    - a method `Names` that takes any `IEnumerable<Room>` and gives back the rooms' names joined with commas, or `nothing` when there are none.

                    Test it with these lines:

                    ```
                    Console.WriteLine($"Rooms: {Names(layout)}");
                    Console.WriteLine($"Upper floor: {Names(Upper())}");
                    Console.WriteLine($"Nowhere: {Names([])}");
                    ```

                    ```text
                    Rooms: Gate, Guard room, Stairwell, Bone hall, Crypt, Dragon's lair
                    Upper floor: Gate, Guard room, Stairwell
                    Nowhere: nothing
                    ```
                    """,
                ExpectedOutput = "Rooms: Gate, Guard room, Stairwell, Bone hall, Crypt, Dragon's lair\nUpper floor: Gate, Guard room, Stairwell\nNowhere: nothing",
                MustContain = ["// The dungeon, room by room", "record Room(string Name, int Danger)", "IEnumerable<Room> Upper()", "IEnumerable<Room> Crypt()", "[.. Upper(), .. Crypt(), lair]", "string Names(IEnumerable<Room>"],
                MustNotContain = ["Rooms: Gate", "Upper floor: Gate", "List<Room> layout = [new"],
                Hint = "Each iterator is three or two yield returns, one per room, such as yield return new Room(\"Gate\", 0);. Names collects the names in a List<string>; if its Count is 0, give back \"nothing\", and otherwise string.Join them.",
                Solution = """
                    // The dungeon, room by room

                    Room lair = new("Dragon's lair", 5);
                    List<Room> layout = [.. Upper(), .. Crypt(), lair];

                    Console.WriteLine($"Rooms: {Names(layout)}");
                    Console.WriteLine($"Upper floor: {Names(Upper())}");
                    Console.WriteLine($"Nowhere: {Names([])}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);
                    """,
            },
            new Exercise
            {
                Id = "3.4.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the dungeon",
                Prompt = """
                    The dungeon is a sequence of rooms, so it gets a class of its own. Add `using System.Collections;` under the comment, and after the record:

                    ```
                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    ```

                    It keeps its own copy of the rooms, in a private readonly `List<Room>` called `rooms`, made by spreading layout. Its GetEnumerator hands over that list's enumerator. Then replace `layout` with a Dungeon made from the same collection expression:

                    ```
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);
                    ```

                    and replace the test lines with these:

                    ```
                    List<Room> copy = [.. dungeon];
                    Console.WriteLine($"Rooms: {Names(dungeon)}");
                    Console.WriteLine($"{copy.Count} rooms, the last is the {copy[^1].Name}");
                    ```

                    It should print:

                    ```text
                    Rooms: Gate, Guard room, Stairwell, Bone hall, Crypt, Dragon's lair
                    6 rooms, the last is the Dragon's lair
                    ```
                    """,
                StarterCode = """
                    // The dungeon, room by room

                    Room lair = new("Dragon's lair", 5);
                    List<Room> layout = [.. Upper(), .. Crypt(), lair];

                    Console.WriteLine($"Rooms: {Names(layout)}");
                    Console.WriteLine($"Upper floor: {Names(Upper())}");
                    Console.WriteLine($"Nowhere: {Names([])}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);
                    """,
                ExpectedOutput = "Rooms: Gate, Guard room, Stairwell, Bone hall, Crypt, Dragon's lair\n6 rooms, the last is the Dragon's lair",
                MustContain = ["using System.Collections;", "class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>", "private readonly List<Room> rooms = [.. layout];", "IEnumerator IEnumerable.GetEnumerator()"],
                MustNotContain = ["6 rooms,", "public List<Room>"],
                Hint = "public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator(); and the old one, IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); (lesson 3.4.6). The dungeon is now a sequence, so Names and a spread both take it.",
                Solution = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    List<Room> copy = [.. dungeon];
                    Console.WriteLine($"Rooms: {Names(dungeon)}");
                    Console.WriteLine($"{copy.Count} rooms, the last is the {copy[^1].Name}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: entering",
                Prompt = """
                    The hero enters the rooms one at a time, in order. Give Dungeon a second private readonly `List<Room>`, `seen`, for the rooms entered so far, and share it through a property `Seen` of type `IReadOnlyList<Room>`. The hero is always in the last room seen, so `seen.Count` is the index of the next room. Add a method `public Room? Enter()` that gives back null when every room has been seen, and otherwise adds the next room to seen and gives it back.

                    Replace the test lines with these:

                    ```
                    Room? first = dungeon.Enter();
                    Room? second = dungeon.Enter();
                    Console.WriteLine($"Entered the {first?.Name} and the {second?.Name}.");
                    Console.WriteLine($"Seen {dungeon.Seen.Count}: {Names(dungeon.Seen)}");

                    int more = 0;
                    while (dungeon.Enter() is not null)
                    {
                        more++;
                    }

                    Console.WriteLine($"Then {more} more, and the way ends: seen {dungeon.Seen.Count}.");
                    ```

                    It should print:

                    ```text
                    Entered the Gate and the Guard room.
                    Seen 2: Gate, Guard room
                    Then 4 more, and the way ends: seen 6.
                    ```
                    """,
                StarterCode = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    List<Room> copy = [.. dungeon];
                    Console.WriteLine($"Rooms: {Names(dungeon)}");
                    Console.WriteLine($"{copy.Count} rooms, the last is the {copy[^1].Name}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
                ExpectedOutput = "Entered the Gate and the Guard room.\nSeen 2: Gate, Guard room\nThen 4 more, and the way ends: seen 6.",
                MustContain = ["private readonly List<Room> seen = [];", "public IReadOnlyList<Room> Seen => seen;", "public Room? Enter()"],
                MustNotContain = ["public List<Room>", "Seen 2:", "private int"],
                Hint = "Enter starts with a guard clause: if (seen.Count >= rooms.Count), return null. Otherwise the next room is rooms[seen.Count]: add it to seen and return it. There's no separate number for where the hero is.",
                Solution = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    Room? first = dungeon.Enter();
                    Room? second = dungeon.Enter();
                    Console.WriteLine($"Entered the {first?.Name} and the {second?.Name}.");
                    Console.WriteLine($"Seen {dungeon.Seen.Count}: {Names(dungeon.Seen)}");

                    int more = 0;
                    while (dungeon.Enter() is not null)
                    {
                        more++;
                    }

                    Console.WriteLine($"Then {more} more, and the way ends: seen {dungeon.Seen.Count}.");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: ahead and behind",
                Prompt = """
                    Add two iterator methods to Dungeon. `Ahead()` yields the rooms not entered yet, in order: from index seen.Count to the end of rooms. `WayOut()` yields the rooms behind the hero, nearest first: the rooms seen, from the second-last back to the first. The last one is the room the hero is in, so it isn't behind them.

                    Replace the test lines with these:

                    ```
                    for (int i = 0; i < 3; i++)
                    {
                        dungeon.Enter();
                    }

                    Console.WriteLine($"Ahead: {Names(dungeon.Ahead())}");
                    Console.WriteLine($"Behind you: {Names(dungeon.WayOut())}");
                    ```

                    It should print:

                    ```text
                    Ahead: Bone hall, Crypt, Dragon's lair
                    Behind you: Guard room, Gate
                    ```
                    """,
                StarterCode = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    Room? first = dungeon.Enter();
                    Room? second = dungeon.Enter();
                    Console.WriteLine($"Entered the {first?.Name} and the {second?.Name}.");
                    Console.WriteLine($"Seen {dungeon.Seen.Count}: {Names(dungeon.Seen)}");

                    int more = 0;
                    while (dungeon.Enter() is not null)
                    {
                        more++;
                    }

                    Console.WriteLine($"Then {more} more, and the way ends: seen {dungeon.Seen.Count}.");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
                ExpectedOutput = "Ahead: Bone hall, Crypt, Dragon's lair\nBehind you: Guard room, Gate",
                MustContain = ["public IEnumerable<Room> Ahead()", "public IEnumerable<Room> WayOut()", "yield return"],
                MustNotContain = ["Ahead: Bone", "Behind you: Guard", "Reverse"],
                Hint = "Both are for loops with a yield return inside. Ahead counts up from seen.Count; WayOut counts down from seen.Count - 2 to 0. When nothing has been entered, seen.Count - 2 is below 0, so WayOut yields nothing, which is right.",
                Solution = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    for (int i = 0; i < 3; i++)
                    {
                        dungeon.Enter();
                    }

                    Console.WriteLine($"Ahead: {Names(dungeon.Ahead())}");
                    Console.WriteLine($"Behind you: {Names(dungeon.WayOut())}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerable<Room> Ahead()
                        {
                            for (int i = seen.Count; i < rooms.Count; i++)
                            {
                                yield return rooms[i];
                            }
                        }

                        public IEnumerable<Room> WayOut()
                        {
                            for (int i = seen.Count - 2; i >= 0; i--)
                            {
                                yield return seen[i];
                            }
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: danger",
                Prompt = """
                    Add a local function after Crypt, an iterator:

                    ```
                    IEnumerable<Room> Dangerous(IEnumerable<Room> rooms, int least)
                    ```

                    It yields only the rooms whose Danger is `least` or more. It takes any sequence of rooms, so it works on the whole dungeon and on what Ahead gives back. Replace the test lines with these:

                    ```
                    Console.WriteLine($"Dangerous rooms: {Names(Dangerous(dungeon, 3))}");
                    for (int i = 0; i < 4; i++)
                    {
                        dungeon.Enter();
                    }

                    Console.WriteLine($"Dangerous rooms ahead: {Names(Dangerous(dungeon.Ahead(), 3))}");
                    Console.WriteLine($"Deadly rooms ahead: {Names(Dangerous(dungeon.Ahead(), 9))}");
                    ```

                    It should print:

                    ```text
                    Dangerous rooms: Bone hall, Dragon's lair
                    Dangerous rooms ahead: Dragon's lair
                    Deadly rooms ahead: nothing
                    ```
                    """,
                StarterCode = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    for (int i = 0; i < 3; i++)
                    {
                        dungeon.Enter();
                    }

                    Console.WriteLine($"Ahead: {Names(dungeon.Ahead())}");
                    Console.WriteLine($"Behind you: {Names(dungeon.WayOut())}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerable<Room> Ahead()
                        {
                            for (int i = seen.Count; i < rooms.Count; i++)
                            {
                                yield return rooms[i];
                            }
                        }

                        public IEnumerable<Room> WayOut()
                        {
                            for (int i = seen.Count - 2; i >= 0; i--)
                            {
                                yield return seen[i];
                            }
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
                ExpectedOutput = "Dangerous rooms: Bone hall, Dragon's lair\nDangerous rooms ahead: Dragon's lair\nDeadly rooms ahead: nothing",
                MustContain = ["IEnumerable<Room> Dangerous(IEnumerable<Room> rooms, int least)", "Dangerous(dungeon, 3)", "Dangerous(dungeon.Ahead(), 3)"],
                MustNotContain = ["Dangerous rooms: Bone", "Deadly rooms ahead: nothing"],
                Hint = "A foreach over the rooms, with yield return room; inside if (room.Danger >= least). It never builds a list: each room it keeps is handed straight on to Names.",
                Solution = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    Console.WriteLine($"Dangerous rooms: {Names(Dangerous(dungeon, 3))}");
                    for (int i = 0; i < 4; i++)
                    {
                        dungeon.Enter();
                    }

                    Console.WriteLine($"Dangerous rooms ahead: {Names(Dangerous(dungeon.Ahead(), 3))}");
                    Console.WriteLine($"Deadly rooms ahead: {Names(Dangerous(dungeon.Ahead(), 9))}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    IEnumerable<Room> Dangerous(IEnumerable<Room> rooms, int least)
                    {
                        foreach (Room room in rooms)
                        {
                            if (room.Danger >= least)
                            {
                                yield return room;
                            }
                        }
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerable<Room> Ahead()
                        {
                            for (int i = seen.Count; i < rooms.Count; i++)
                            {
                                yield return rooms[i];
                            }
                        }

                        public IEnumerable<Room> WayOut()
                        {
                            for (int i = seen.Count - 2; i >= 0; i--)
                            {
                                yield return seen[i];
                            }
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: how far you can go",
                Prompt = """
                    Add an iterator method `public IEnumerable<Room> Reachable(int health)` to Dungeon. It walks Ahead(), taking each room's Danger off the health. A room that would leave the hero with 0 health or less can't be reached, so there it stops with yield break; otherwise it yields the room. Because it's lazy, it never looks past the room that stops it.

                    Replace the test lines with these:

                    ```
                    dungeon.Enter();
                    Console.WriteLine($"With 6 health: {Names(dungeon.Reachable(6))}");
                    Console.WriteLine($"With 20 health: {Names(dungeon.Reachable(20))}");
                    Console.WriteLine($"With 2 health: {Names(dungeon.Reachable(2))}");
                    ```

                    It should print:

                    ```text
                    With 6 health: Guard room, Stairwell
                    With 20 health: Guard room, Stairwell, Bone hall, Crypt, Dragon's lair
                    With 2 health: nothing
                    ```
                    """,
                StarterCode = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    Console.WriteLine($"Dangerous rooms: {Names(Dangerous(dungeon, 3))}");
                    for (int i = 0; i < 4; i++)
                    {
                        dungeon.Enter();
                    }

                    Console.WriteLine($"Dangerous rooms ahead: {Names(Dangerous(dungeon.Ahead(), 3))}");
                    Console.WriteLine($"Deadly rooms ahead: {Names(Dangerous(dungeon.Ahead(), 9))}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    IEnumerable<Room> Dangerous(IEnumerable<Room> rooms, int least)
                    {
                        foreach (Room room in rooms)
                        {
                            if (room.Danger >= least)
                            {
                                yield return room;
                            }
                        }
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerable<Room> Ahead()
                        {
                            for (int i = seen.Count; i < rooms.Count; i++)
                            {
                                yield return rooms[i];
                            }
                        }

                        public IEnumerable<Room> WayOut()
                        {
                            for (int i = seen.Count - 2; i >= 0; i--)
                            {
                                yield return seen[i];
                            }
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
                ExpectedOutput = "With 6 health: Guard room, Stairwell\nWith 20 health: Guard room, Stairwell, Bone hall, Crypt, Dragon's lair\nWith 2 health: nothing",
                MustContain = ["public IEnumerable<Room> Reachable(int health)", "yield break", "Ahead()"],
                MustNotContain = ["With 6 health: Guard", "List<Room> reachable"],
                Hint = "foreach (Room room in Ahead()) { health -= room.Danger; if (health <= 0) { yield break; } yield return room; }. With 6 health the Bone hall leaves exactly 0, so the walk stops there.",
                Solution = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    dungeon.Enter();
                    Console.WriteLine($"With 6 health: {Names(dungeon.Reachable(6))}");
                    Console.WriteLine($"With 20 health: {Names(dungeon.Reachable(20))}");
                    Console.WriteLine($"With 2 health: {Names(dungeon.Reachable(2))}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    IEnumerable<Room> Dangerous(IEnumerable<Room> rooms, int least)
                    {
                        foreach (Room room in rooms)
                        {
                            if (room.Danger >= least)
                            {
                                yield return room;
                            }
                        }
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerable<Room> Ahead()
                        {
                            for (int i = seen.Count; i < rooms.Count; i++)
                            {
                                yield return rooms[i];
                            }
                        }

                        public IEnumerable<Room> WayOut()
                        {
                            for (int i = seen.Count - 2; i >= 0; i--)
                            {
                                yield return seen[i];
                            }
                        }

                        public IEnumerable<Room> Reachable(int health)
                        {
                            foreach (Room room in Ahead())
                            {
                                health -= room.Danger;
                                if (health <= 0)
                                {
                                    yield break;
                                }

                                yield return room;
                            }
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the journal",
                Prompt = """
                    Add a local function after Names:

                    ```
                    void ShowJournal(IReadOnlyList<Room> seen)
                    ```

                    It prints `The journal is empty.` when there's nothing in it, and otherwise each room's name, numbered from 1, using Count and the index. Replace the test lines with these:

                    ```
                    ShowJournal(dungeon.Seen);
                    dungeon.Enter();
                    dungeon.Enter();
                    ShowJournal(dungeon.Seen);
                    ```

                    It should print:

                    ```text
                    The journal is empty.
                    1. Gate
                    2. Guard room
                    ```
                    """,
                StarterCode = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    dungeon.Enter();
                    Console.WriteLine($"With 6 health: {Names(dungeon.Reachable(6))}");
                    Console.WriteLine($"With 20 health: {Names(dungeon.Reachable(20))}");
                    Console.WriteLine($"With 2 health: {Names(dungeon.Reachable(2))}");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    IEnumerable<Room> Dangerous(IEnumerable<Room> rooms, int least)
                    {
                        foreach (Room room in rooms)
                        {
                            if (room.Danger >= least)
                            {
                                yield return room;
                            }
                        }
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerable<Room> Ahead()
                        {
                            for (int i = seen.Count; i < rooms.Count; i++)
                            {
                                yield return rooms[i];
                            }
                        }

                        public IEnumerable<Room> WayOut()
                        {
                            for (int i = seen.Count - 2; i >= 0; i--)
                            {
                                yield return seen[i];
                            }
                        }

                        public IEnumerable<Room> Reachable(int health)
                        {
                            foreach (Room room in Ahead())
                            {
                                health -= room.Danger;
                                if (health <= 0)
                                {
                                    yield break;
                                }

                                yield return room;
                            }
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
                ExpectedOutput = "The journal is empty.\n1. Gate\n2. Guard room",
                MustContain = ["void ShowJournal(IReadOnlyList<Room> seen)", "seen.Count"],
                MustNotContain = ["1. Gate", "foreach (Room room in seen)"],
                Hint = "A guard clause for Count == 0, then a for loop from 0 to Count - 1 that prints $\"{i + 1}. {seen[i].Name}\". dungeon.Seen is an IReadOnlyList<Room>, so it can be passed straight in.",
                Solution = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    ShowJournal(dungeon.Seen);
                    dungeon.Enter();
                    dungeon.Enter();
                    ShowJournal(dungeon.Seen);

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    IEnumerable<Room> Dangerous(IEnumerable<Room> rooms, int least)
                    {
                        foreach (Room room in rooms)
                        {
                            if (room.Danger >= least)
                            {
                                yield return room;
                            }
                        }
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(IReadOnlyList<Room> seen)
                    {
                        if (seen.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        for (int i = 0; i < seen.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {seen[i].Name}");
                        }
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerable<Room> Ahead()
                        {
                            for (int i = seen.Count; i < rooms.Count; i++)
                            {
                                yield return rooms[i];
                            }
                        }

                        public IEnumerable<Room> WayOut()
                        {
                            for (int i = seen.Count - 2; i >= 0; i--)
                            {
                                yield return seen[i];
                            }
                        }

                        public IEnumerable<Room> Reachable(int health)
                        {
                            foreach (Room room in Ahead())
                            {
                                health -= room.Danger;
                                if (health <= 0)
                                {
                                    yield break;
                                }

                                yield return room;
                            }
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
            new Exercise
            {
                Id = "3.4.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the player's commands",
                Prompt = """
                    Replace the test lines with the player's commands. In a loop, print `Command?` and read a line, `done` if there's none. Then:

                    - `done` leaves the loop;
                    - `map` prints `Rooms: ` and the names of every room in the dungeon;
                    - `next` enters the next room and prints `You enter the NAME. Danger N.`, or `The way ends here.`;
                    - `ahead` prints `Ahead: ` and the rooms ahead;
                    - `danger` prints `Dangerous rooms ahead: ` and the rooms ahead with danger 3 or more;
                    - `back` prints `Behind you: ` and the rooms on the way out;
                    - `journal` shows the journal;
                    - `reach N`, where N is a number, prints `With N health you can reach: ` and the rooms;
                    - anything else prints `Try map, next, ahead, danger, back, journal, reach N or done.`

                    After the loop, print `You leave after N rooms.`, with how many rooms have been seen. With the player typing `map`, `next`, `next`, `ahead`, `danger`, `reach 6`, `back`, `journal`, `next`, `next`, `next`, `next`, `next`, `ahead`, `back`, `dance`, `done`, it prints:

                    ```text
                    Command?
                    Rooms: Gate, Guard room, Stairwell, Bone hall, Crypt, Dragon's lair
                    Command?
                    You enter the Gate. Danger 0.
                    Command?
                    You enter the Guard room. Danger 2.
                    Command?
                    Ahead: Stairwell, Bone hall, Crypt, Dragon's lair
                    Command?
                    Dangerous rooms ahead: Bone hall, Dragon's lair
                    Command?
                    With 6 health you can reach: Stairwell, Bone hall
                    Command?
                    Behind you: Gate
                    Command?
                    1. Gate
                    2. Guard room
                    Command?
                    You enter the Stairwell. Danger 1.
                    Command?
                    You enter the Bone hall. Danger 3.
                    Command?
                    You enter the Crypt. Danger 2.
                    Command?
                    You enter the Dragon's lair. Danger 5.
                    Command?
                    The way ends here.
                    Command?
                    Ahead: nothing
                    Command?
                    Behind you: Crypt, Bone hall, Stairwell, Guard room, Gate
                    Command?
                    Try map, next, ahead, danger, back, journal, reach N or done.
                    Command?
                    You leave after 6 rooms.
                    ```
                    """,
                StarterCode = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    ShowJournal(dungeon.Seen);
                    dungeon.Enter();
                    dungeon.Enter();
                    ShowJournal(dungeon.Seen);

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    IEnumerable<Room> Dangerous(IEnumerable<Room> rooms, int least)
                    {
                        foreach (Room room in rooms)
                        {
                            if (room.Danger >= least)
                            {
                                yield return room;
                            }
                        }
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(IReadOnlyList<Room> seen)
                    {
                        if (seen.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        for (int i = 0; i < seen.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {seen[i].Name}");
                        }
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerable<Room> Ahead()
                        {
                            for (int i = seen.Count; i < rooms.Count; i++)
                            {
                                yield return rooms[i];
                            }
                        }

                        public IEnumerable<Room> WayOut()
                        {
                            for (int i = seen.Count - 2; i >= 0; i--)
                            {
                                yield return seen[i];
                            }
                        }

                        public IEnumerable<Room> Reachable(int health)
                        {
                            foreach (Room room in Ahead())
                            {
                                health -= room.Danger;
                                if (health <= 0)
                                {
                                    yield break;
                                }

                                yield return room;
                            }
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
                ExpectedOutput = "Command?\nRooms: Gate, Guard room, Stairwell, Bone hall, Crypt, Dragon's lair\nCommand?\nYou enter the Gate. Danger 0.\nCommand?\nYou enter the Guard room. Danger 2.\nCommand?\nAhead: Stairwell, Bone hall, Crypt, Dragon's lair\nCommand?\nDangerous rooms ahead: Bone hall, Dragon's lair\nCommand?\nWith 6 health you can reach: Stairwell, Bone hall\nCommand?\nBehind you: Gate\nCommand?\n1. Gate\n2. Guard room\nCommand?\nYou enter the Stairwell. Danger 1.\nCommand?\nYou enter the Bone hall. Danger 3.\nCommand?\nYou enter the Crypt. Danger 2.\nCommand?\nYou enter the Dragon's lair. Danger 5.\nCommand?\nThe way ends here.\nCommand?\nAhead: nothing\nCommand?\nBehind you: Crypt, Bone hall, Stairwell, Guard room, Gate\nCommand?\nTry map, next, ahead, danger, back, journal, reach N or done.\nCommand?\nYou leave after 6 rooms.",
                Input = ["map", "next", "next", "ahead", "danger", "reach 6", "back", "journal", "next", "next", "next", "next", "next", "ahead", "back", "dance", "done"],
                MustContain = ["while (true)", "Console.ReadLine()", "dungeon.Reachable(health)", "ShowJournal(dungeon.Seen)", "Dangerous(dungeon.Ahead(), 3)"],
                MustNotContain = ["Rooms: Gate", "Behind you: Crypt"],
                Hint = "Each command is one branch of an if and else if chain, calling what steps 1 to 7 built. For reach, check command.StartsWith(\"reach \") && int.TryParse(command.Substring(6), out int health) in one condition, so `reach` with no number falls through to the last branch.",
                Solution = """
                    // The dungeon, room by room
                    using System.Collections;

                    Room lair = new("Dragon's lair", 5);
                    Dungeon dungeon = new([.. Upper(), .. Crypt(), lair]);

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "done";
                        if (command == "done")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Console.WriteLine($"Rooms: {Names(dungeon)}");
                        }
                        else if (command == "next")
                        {
                            Room? room = dungeon.Enter();
                            if (room is null)
                            {
                                Console.WriteLine("The way ends here.");
                            }
                            else
                            {
                                Console.WriteLine($"You enter the {room.Name}. Danger {room.Danger}.");
                            }
                        }
                        else if (command == "ahead")
                        {
                            Console.WriteLine($"Ahead: {Names(dungeon.Ahead())}");
                        }
                        else if (command == "danger")
                        {
                            Console.WriteLine($"Dangerous rooms ahead: {Names(Dangerous(dungeon.Ahead(), 3))}");
                        }
                        else if (command == "back")
                        {
                            Console.WriteLine($"Behind you: {Names(dungeon.WayOut())}");
                        }
                        else if (command == "journal")
                        {
                            ShowJournal(dungeon.Seen);
                        }
                        else if (command.StartsWith("reach ") && int.TryParse(command.Substring(6), out int health))
                        {
                            Console.WriteLine($"With {health} health you can reach: {Names(dungeon.Reachable(health))}");
                        }
                        else
                        {
                            Console.WriteLine("Try map, next, ahead, danger, back, journal, reach N or done.");
                        }
                    }

                    Console.WriteLine($"You leave after {dungeon.Seen.Count} rooms.");

                    IEnumerable<Room> Upper()
                    {
                        yield return new Room("Gate", 0);
                        yield return new Room("Guard room", 2);
                        yield return new Room("Stairwell", 1);
                    }

                    IEnumerable<Room> Crypt()
                    {
                        yield return new Room("Bone hall", 3);
                        yield return new Room("Crypt", 2);
                    }

                    IEnumerable<Room> Dangerous(IEnumerable<Room> rooms, int least)
                    {
                        foreach (Room room in rooms)
                        {
                            if (room.Danger >= least)
                            {
                                yield return room;
                            }
                        }
                    }

                    string Names(IEnumerable<Room> rooms)
                    {
                        List<string> names = [];
                        foreach (Room room in rooms)
                        {
                            names.Add(room.Name);
                        }

                        return names.Count == 0 ? "nothing" : string.Join(", ", names);
                    }

                    void ShowJournal(IReadOnlyList<Room> seen)
                    {
                        if (seen.Count == 0)
                        {
                            Console.WriteLine("The journal is empty.");
                            return;
                        }

                        for (int i = 0; i < seen.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {seen[i].Name}");
                        }
                    }

                    record Room(string Name, int Danger);

                    class Dungeon(IEnumerable<Room> layout) : IEnumerable<Room>
                    {
                        private readonly List<Room> rooms = [.. layout];
                        private readonly List<Room> seen = [];

                        public IReadOnlyList<Room> Seen => seen;

                        public Room? Enter()
                        {
                            if (seen.Count >= rooms.Count)
                            {
                                return null;
                            }

                            Room next = rooms[seen.Count];
                            seen.Add(next);
                            return next;
                        }

                        public IEnumerable<Room> Ahead()
                        {
                            for (int i = seen.Count; i < rooms.Count; i++)
                            {
                                yield return rooms[i];
                            }
                        }

                        public IEnumerable<Room> WayOut()
                        {
                            for (int i = seen.Count - 2; i >= 0; i--)
                            {
                                yield return seen[i];
                            }
                        }

                        public IEnumerable<Room> Reachable(int health)
                        {
                            foreach (Room room in Ahead())
                            {
                                health -= room.Danger;
                                if (health <= 0)
                                {
                                    yield break;
                                }

                                yield return room;
                            }
                        }

                        public IEnumerator<Room> GetEnumerator() => rooms.GetEnumerator();

                        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "3.4.9.d1",
                Prompt = """
                    A room that leaves the hero with 0 health can't be reached: they'd fall in it. With 6 health, the Bone hall costs exactly the last 3, so this should print `With 6 health: Guard room, Stairwell`, but it prints the Bone hall too. Fix the test that stops the walk.
                    """,
                BrokenCode = """
                    Room[] ahead = [new Room("Guard room", 2), new Room("Stairwell", 1), new Room("Bone hall", 3)];
                    Console.WriteLine($"With 6 health: {string.Join(", ", Reachable(ahead, 6))}");

                    IEnumerable<string> Reachable(IEnumerable<Room> rooms, int health)
                    {
                        foreach (Room room in rooms)
                        {
                            health -= room.Danger;
                            if (health < 0)
                            {
                                yield break;
                            }

                            yield return room.Name;
                        }
                    }

                    record Room(string Name, int Danger);
                    """,
                ExpectedOutput = "With 6 health: Guard room, Stairwell",
                Hint = "Trace the health: 6, then 4, then 3, then 0. At 0 the hero has fallen, so the walk must stop when the health is 0 or less, not only below 0.",
                Solution = """
                    Room[] ahead = [new Room("Guard room", 2), new Room("Stairwell", 1), new Room("Bone hall", 3)];
                    Console.WriteLine($"With 6 health: {string.Join(", ", Reachable(ahead, 6))}");

                    IEnumerable<string> Reachable(IEnumerable<Room> rooms, int health)
                    {
                        foreach (Room room in rooms)
                        {
                            health -= room.Danger;
                            if (health <= 0)
                            {
                                yield break;
                            }

                            yield return room.Name;
                        }
                    }

                    record Room(string Name, int Danger);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the dungeon keep a list of the rooms seen, and no separate number for where the hero is?",
                null,
                ["The hero is always in the last room seen, so one list says both, and the two can never disagree", "Because a class can't have an int field", "Because lists are quicker than ints", "So that the journal can be sorted"],
                0,
                "One source of truth: seen.Count is the index of the next room, so nothing else has to be kept in step."),
            new QuizQuestion(
                "Why is Reachable an iterator, rather than a method that builds a list?",
                null,
                ["It stops at the first room that would finish the hero and never looks past it, and builds no list", "Iterators are the only methods that can use foreach", "A list can't hold rooms", "So that it can change the rooms"],
                0,
                "Lazy evaluation: each room is checked only when it's reached, and yield break ends the walk."),
            new QuizQuestion(
                "Why does Dangerous take an IEnumerable<Room>, and not a Dungeon?",
                null,
                ["So it works on any sequence of rooms: the whole dungeon, the rooms ahead or the rooms seen", "Because a Dungeon can't be passed to a method", "Because Dangerous changes the rooms", "Because IEnumerable<Room> is quicker than Dungeon"],
                0,
                "Ask for the smallest promise the method needs. Dangerous only walks its rooms."),
            new QuizQuestion(
                "Why is the dungeon's Seen property an IReadOnlyList<Room>?",
                null,
                ["The journal can count and index the rooms seen, but only Enter can add to them", "So that Seen is a copy, safe to change", "Because a List<Room> can't be a property", "So that the rooms seen are sorted"],
                0,
                "A read-only view shares the list for reading, and leaves the dungeon in charge of changing it."),
        ],
        RecapCards =
        [
            new RecapCard("3.4.9.c1", "How did the dungeon know where the hero was?", "From the rooms seen: the hero is in the last of them, and seen.Count is the index of the next room. One list, so nothing can get out of step."),
            new RecapCard("3.4.9.c2", "When is a walk through a class's items worth its own iterator method?", "When it walks part of them or in its own order, as Ahead and WayOut do, or may stop early, as Reachable does."),
            new RecapCard("3.4.9.c3", "How do you test a program like the dungeon a step at a time?", "After each step, run a few test lines with known output, including the edges: the start, the end, an empty sequence and exact limits."),
        ],
    };
}
