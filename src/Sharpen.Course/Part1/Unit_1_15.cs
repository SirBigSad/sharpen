namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.15, Arrays in depth: building arrays from other arrays with spreads, counting from the end and taking slices
/// with ^ and .., grids made with multidimensional arrays, arrays of arrays, and what really happens when an array is
/// copied, ending with the dungeon map project. Each lesson adds one thing to what unit 1.8 taught, and the practice
/// keeps the earlier ones in use.
/// </summary>
internal static class Unit_1_15
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        CollectionExpressionsAndSpreads(),
        IndicesAndRanges(),
        Grids(),
        JaggedArrays(),
        CopyingArraysAndReferences(),
        DungeonMapProject(),
    ];

    private static LessonContent CollectionExpressionsAndSpreads() => new()
    {
        LessonId = "1.15.1",
        Concept = """
            You've made arrays with a **collection expression** since lesson 1.8.1: values in square brackets, such as `["rope", "torch"]`. Collection expressions can do more than list values. They can build a new array out of arrays you already have, with a **spread**: two dots, `..`, in front of an array, which pour all of its elements in.

            Why you'd want it: the hero finds a map and puts it in the bag. Two hirelings join the party. The loot from two chests goes on one pile. An array's size is fixed, so you can't add an element to it. What you can do is make a new array that holds everything from the old one plus the new item, and keep that instead.

            Think of a quartermaster packing a crate from a list. "Rope, torch" means put in those two things. "Everything from that sack" means tip the whole sack in. That's a spread.

            **Adding to the bag:**

            ```
            string[] bag = ["rope", "torch"];
            bag = [.. bag, "map"];
            Console.WriteLine(string.Join(", ", bag));
            ```

            ```text
            rope, torch, map
            ```

            **Piece by piece:**

            - `..` followed by an array is a spread. It puts every element of that array in at that spot, in order. The space after the dots just makes it easier to read: `[..bag, "map"]` means the same.
            - `[.. bag, "map"]` is a collection expression with two parts: the spread, which gives rope and torch, then `"map"`. It makes a new array of three elements.
            - `bag = ...` keeps the new array in the variable. The old array of two isn't used any more.

            **Spreads go anywhere.** Use as many as you like, at any point in the brackets, mixed with single values:

            ```
            string[] heroes = ["Ayla", "Bram"];
            string[] hirelings = ["Wren", "Tam"];
            string[] party = [.. heroes, .. hirelings];
            string[] marching = ["Guide", .. party, "Mule"];
            ```

            `party` holds Ayla, Bram, Wren and Tam. `marching` holds six names: the guide, the whole party, then the mule. `heroes` and `hirelings` don't change: a spread copies their elements and leaves them as they were.

            **Where it's going decides what it makes.** A collection expression has no type of its own. It becomes the type of wherever it's going, which is called its **target type**: the type of the variable it's put in, of the parameter it's passed to, or that a method gives back. A method with a `string[]` parameter can be called as `Show(["sword", .. bag]);`, and a method that gives back a `string[]` can `return [.. bag, "bread"];`.

            **The rules:**

            1. `..` before an array, inside a collection expression, puts in all of its elements, in order.
            2. Single values and spreads can be mixed, in any order and any number.
            3. The result is a new array. The arrays you spread from don't change: their elements are copied in.
            4. A collection expression needs a target type, so the compiler knows what to make.

            **Common mistakes:**

            - Leaving out the dots. `[bag, "map"]` tries to put the whole array in as one element, and a string array isn't a string: **CS0029**, Cannot implicitly convert type 'string[]' to 'string'.
            - No target type. `var loot = [1, 2];` is **CS9176**, There is no target type for the collection expression. `var`, from lesson 1.11.2, takes its type from the value, but here the value takes its type from the variable, so neither can decide. Write the type: `int[] loot = [1, 2];`.
            - Not keeping the new array. A spread makes a new array, and `bag` only changes when you assign that array to it.
            """,
        UnderTheHood = """
            A collection expression isn't a special kind of object. The compiler turns it into ordinary code that makes an array and fills it: the same work you'd do by hand, written for you.

            **Counting first.** An array's size is fixed when it's made, so that code has to know the size first. Every array knows its Length, so for `[.. heroes, .. hirelings, "Mule"]` it adds 2, 2 and 1, makes one new array of 5, and copies each part in, from left to right.

            **A new array every time.** `bag = [.. bag, "map"]` copies every element of the old bag into a new array one longer. For a bag of ten things, that's nothing. But adding a thousand items one at a time copies the bag a thousand times, a little bigger each time. Collections that grow all the time are what the lists of unit 3.1 are for: they keep spare room, so they rarely need to copy.

            **Before spreads.** Collection expressions and spreads arrived in C# 12, in 2023. Older code makes a bigger array with `new`, then copies the elements across with a loop. It does the same job in more lines, so when you meet it, you'll know what it's for.
            """,
        Words =
        [
            new GlossaryWord("target type", "The type a collection expression becomes, taken from where it's going, such as the variable it's put in."),
        ],
        Examples =
        [
            new WorkedExample(
                "Adding to the bag",
                """
                string[] bag = ["rope", "torch"];
                Console.WriteLine($"Packed: {bag.Length}");

                bag = [.. bag, "map"];
                bag = ["bread", .. bag];
                Console.WriteLine($"Packed: {bag.Length}");
                Console.WriteLine(string.Join(", ", bag));
                """,
                """
                This prints:

                ```text
                Packed: 2
                Packed: 4
                bread, rope, torch, map
                ```

                Line 1 makes the bag with two items, and line 2 shows its Length.

                Line 4 spreads the bag into a new array with `"map"` after it, and keeps the new array in `bag`. Line 5 does the same with `"bread"` in front, so bread comes first. The bag has grown from two to four, but no array ever changed size: each line made a new, bigger one.

                **Try this:** add two items in one go, with `bag = [.. bag, "lantern", "chalk"];`, and check the count goes up by 2.
                """),
            new WorkedExample(
                "Two groups, one party",
                """
                string[] heroes = ["Ayla", "Bram"];
                string[] hirelings = ["Wren", "Tam"];

                string[] party = [.. heroes, .. hirelings];
                string[] marching = ["Guide", .. party, "Mule"];

                Console.WriteLine("Party: " + string.Join(", ", party));
                Console.WriteLine("Marching order: " + string.Join(" > ", marching));
                Console.WriteLine($"Heroes still: {heroes.Length}");
                """,
                """
                This prints:

                ```text
                Party: Ayla, Bram, Wren, Tam
                Marching order: Guide > Ayla > Bram > Wren > Tam > Mule
                Heroes still: 2
                ```

                `party` is made from two spreads, so it holds the heroes, then the hirelings. `marching` spreads `party` between two single values, so the guide leads and the mule follows.

                The last line shows that spreading `heroes` didn't change it. It still has its two elements: the spreads only copied them.

                **Try this:** swap the two spreads in `party`, so the hirelings come first, and watch the marching order change.
                """),
            new WorkedExample(
                "Spreads and methods",
                """
                int[] morning = [12, 7];
                int[] evening = [15, 9, 4];

                int total = Total([.. morning, .. evening]);
                Console.WriteLine($"Damage today: {total}");

                string[] kit = StartingKit(["sword", "shield"]);
                Console.WriteLine(string.Join(", ", kit));

                int Total(int[] values)
                {
                    int sum = 0;
                    foreach (int value in values)
                    {
                        sum += value;
                    }
                    return sum;
                }

                string[] StartingKit(string[] weapons)
                {
                    return [.. weapons, "bread", "water"];
                }
                """,
                """
                This prints `Damage today: 47`, then `sword, shield, bread, water`.

                `Total([.. morning, .. evening])` passes one collection expression holding both arrays. Its target type is `int[]`, because that's the type of Total's parameter. 12 + 7 + 15 + 9 + 4 is 47.

                `StartingKit` gives back a `string[]`, so the collection expression after `return` makes one: the weapons it was handed, then bread and water.

                **Try this:** call `Total([.. morning, 100])` and check you get 119.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] a = [1, 2];
                int[] b = [0, .. a, 3];
                Console.WriteLine(b.Length);
                """,
                "What does this print?",
                ["4", "3", "2", "5"],
                0,
                "b holds 0, then both elements of a, then 3: four elements in all. The spread puts in every element of a, not a itself as one element."),
            new PredictQuestion(
                """
                string[] bag = ["rope"];
                bag = ["map", .. bag, .. bag];
                Console.WriteLine(string.Join(",", bag));
                """,
                "What does this print?",
                ["map,rope,rope", "map,rope", "rope,map,rope", "Nothing: it doesn't compile, because an array can only be spread once"],
                0,
                "You can spread the same array as often as you like. Each spread puts in its elements again, so rope appears twice, after map."),
            new PredictQuestion(
                """
                int[] gold = [10, 20];
                int[] more = [.. gold, 30];
                gold[0] = 99;
                Console.WriteLine(more[0]);
                """,
                "What does this print?",
                ["10", "99", "30", "20"],
                0,
                "more is a new array. The spread copied 10 and 20 into it, so changing gold afterwards leaves more alone."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.1.e1",
                Tier = ExerciseTier.Core,
                Title = "One more item",
                Prompt = "This program prints the bag. Add one line before the WriteLine that puts `\"map\"` on the end of the bag with a spread, so it prints `rope, torch, map`.",
                StarterCode = """
                    string[] bag = ["rope", "torch"];

                    Console.WriteLine(string.Join(", ", bag));
                    """,
                ExpectedOutput = "rope, torch, map",
                MustContain = [".."],
                MustNotContain = ["\"torch\", \"map\""],
                Hint = "Make a new array from the old bag and the map, and put it back in bag: bag = [.. bag, ...];",
                Solution = """
                    string[] bag = ["rope", "torch"];
                    bag = [.. bag, "map"];
                    Console.WriteLine(string.Join(", ", bag));
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Join the party",
                Prompt = """
                    Write a program with `string[] heroes = ["Ayla", "Bram"];` and `string[] hirelings = ["Wren"];`. Make a third array, `party`, from both of them with two spreads. Print it with string.Join, then print its Length:

                    ```text
                    Ayla, Bram, Wren
                    Party size: 3
                    ```
                    """,
                ExpectedOutput = "Ayla, Bram, Wren\nParty size: 3",
                MustContain = ["..", "string.Join("],
                MustNotContain = ["\"Bram\", \"Wren\"", "size: 3"],
                Hint = "string[] party = [.. heroes, .. hirelings]; The size is party.Length.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram"];
                    string[] hirelings = ["Wren"];
                    string[] party = [.. heroes, .. hirelings];
                    Console.WriteLine(string.Join(", ", party));
                    Console.WriteLine($"Party size: {party.Length}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Front of the queue",
                Prompt = """
                    Ayla pushes to the front of the queue at the inn. Write a program with `string[] queue = ["Bram", "Cole"];`, then put `"Ayla"` at the front with a spread, and print the queue, numbered from 1, with a for loop:

                    ```text
                    1. Ayla
                    2. Bram
                    3. Cole
                    ```
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Cole",
                MustContain = ["..", "for ("],
                MustNotContain = ["\"Ayla\", \"Bram\""],
                Hint = "A single value can come before the spread: queue = [\"Ayla\", .. queue]; Then loop from 0 and show i + 1.",
                Solution = """
                    string[] queue = ["Bram", "Cole"];
                    queue = ["Ayla", .. queue];
                    for (int i = 0; i < queue.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {queue[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Two chests",
                Prompt = """
                    Write a program with `int[] chest = [40, 25];` and `int[] pouch = [5, 10, 15];`. Make `coins` from both with spreads, then add up its elements with a foreach loop and print how many piles there are and the total:

                    ```text
                    Piles: 5
                    Gold: 95
                    ```
                    """,
                ExpectedOutput = "Piles: 5\nGold: 95",
                MustContain = ["..", "foreach ("],
                MustNotContain = ["95", "Piles: 5"],
                Hint = "int[] coins = [.. chest, .. pouch]; Then a running total from 0, adding each coin.",
                Solution = """
                    int[] chest = [40, 25];
                    int[] pouch = [5, 10, 15];
                    int[] coins = [.. chest, .. pouch];

                    int gold = 0;
                    foreach (int coin in coins)
                    {
                        gold += coin;
                    }
                    Console.WriteLine($"Piles: {coins.Length}");
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: AddItem",
                Prompt = """
                    Without looking back, write a method `string[] AddItem(string[] items, string item)` that gives back a new array: everything in `items`, then `item`. Start with an empty bag, `string[] bag = [];`, add `"rope"` and then `"lantern"` with AddItem, and print:

                    ```text
                    Bag: rope, lantern
                    Items: 2
                    ```
                    """,
                ExpectedOutput = "Bag: rope, lantern\nItems: 2",
                MustContain = ["string[] AddItem(string[] ", ".."],
                MustNotContain = ["Items: 2"],
                Hint = "The method's body can be one line: return [.. items, item]; Each call's answer goes back into bag.",
                Solution = """
                    string[] bag = [];
                    bag = AddItem(bag, "rope");
                    bag = AddItem(bag, "lantern");

                    string list = string.Join(", ", bag);
                    Console.WriteLine($"Bag: {list}");
                    Console.WriteLine($"Items: {bag.Length}");

                    string[] AddItem(string[] items, string item)
                    {
                        return [.. items, item];
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Collect the high rolls",
                Prompt = """
                    Write a program with `int[] rolls = [3, 18, 7, 20, 12];` and an empty array, `int[] high = [];`. Go through the rolls with foreach, and add each roll of 12 or more to `high` with a spread. Then print:

                    ```text
                    High rolls: 18, 20, 12
                    Count: 3
                    ```
                    """,
                ExpectedOutput = "High rolls: 18, 20, 12\nCount: 3",
                MustContain = ["..", "foreach ("],
                MustNotContain = ["18, 20", "Count: 3"],
                Hint = "Inside the loop: if (roll >= 12), then high = [.. high, roll]; string.Join works on an int array too.",
                Solution = """
                    int[] rolls = [3, 18, 7, 20, 12];
                    int[] high = [];
                    foreach (int roll in rolls)
                    {
                        if (roll >= 12)
                        {
                            high = [.. high, roll];
                        }
                    }

                    string list = string.Join(", ", high);
                    Console.WriteLine($"High rolls: {list}");
                    Console.WriteLine($"Count: {high.Length}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Spread into a method",
                Prompt = "This program only counts the morning's damage. Change the call so that Total gets one collection expression holding both arrays, made with two spreads, and the program prints `Damage today: 47`.",
                StarterCode = """
                    int[] morning = [12, 7];
                    int[] evening = [15, 9, 4];

                    int total = Total(morning);
                    Console.WriteLine($"Damage today: {total}");

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }
                    """,
                ExpectedOutput = "Damage today: 47",
                MustContain = ["Total([", ".."],
                MustNotContain = ["47"],
                Hint = "The argument can be a collection expression. Its target type is int[], the type of Total's parameter.",
                Solution = """
                    int[] morning = [12, 7];
                    int[] evening = [15, 9, 4];

                    int total = Total([.. morning, .. evening]);
                    Console.WriteLine($"Damage today: {total}");

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Loot from three enemies",
                Prompt = """
                    After a fight, the party gathers what three enemies dropped. Write a program with these arrays:

                    ```
                    string[] wolf = ["pelt", "fang"];
                    string[] boar = ["tusk"];
                    string[] bandit = ["dagger", "coin pouch"];
                    ```

                    Make `loot` from all three with spreads, in that order, and print:

                    ```text
                    You collect 5 things:
                    - pelt
                    - fang
                    - tusk
                    - dagger
                    - coin pouch
                    ```
                    """,
                ExpectedOutput = "You collect 5 things:\n- pelt\n- fang\n- tusk\n- dagger\n- coin pouch",
                MustContain = ["..", "foreach ("],
                MustNotContain = ["collect 5"],
                Hint = "Three spreads in one collection expression. The count is loot.Length, and a foreach prints each thing after a dash.",
                Solution = """
                    string[] wolf = ["pelt", "fang"];
                    string[] boar = ["tusk"];
                    string[] bandit = ["dagger", "coin pouch"];

                    string[] loot = [.. wolf, .. boar, .. bandit];
                    Console.WriteLine($"You collect {loot.Length} things:");
                    foreach (string thing in loot)
                    {
                        Console.WriteLine($"- {thing}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.1.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Pack for the road",
                Prompt = """
                    Write a program that packs a bag before a journey. Start with an empty `string[] bag`. Ask `Item? (done to finish)` and read an item, again and again, until the player types `done`. Add each new item to the bag with a spread, but if it's already in the bag, print `You already have the rope.` (with that item's name) instead. At the end, print how many items were packed and what they are.

                    The check types `rope`, `torch`, `rope`, `bread` and `done`, so the output should be:

                    ```text
                    Item? (done to finish)
                    Item? (done to finish)
                    Item? (done to finish)
                    You already have the rope.
                    Item? (done to finish)
                    Item? (done to finish)
                    Packed 3 items: rope, torch, bread
                    ```
                    """,
                ExpectedOutput = "Item? (done to finish)\nItem? (done to finish)\nItem? (done to finish)\nYou already have the rope.\nItem? (done to finish)\nItem? (done to finish)\nPacked 3 items: rope, torch, bread",
                Input = ["rope", "torch", "rope", "bread", "done"],
                MustContain = ["..", "Console.ReadLine()"],
                Hint = "Array.IndexOf from lesson 1.8.8 gives -1 when the item isn't in the bag yet. Read with ?? \"done\" so the loop also stops if the input runs out.",
                Solution = """
                    string[] bag = [];
                    while (true)
                    {
                        Console.WriteLine("Item? (done to finish)");
                        string item = Console.ReadLine() ?? "done";
                        if (item == "done")
                        {
                            break;
                        }

                        if (Array.IndexOf(bag, item) != -1)
                        {
                            Console.WriteLine($"You already have the {item}.");
                        }
                        else
                        {
                            bag = [.. bag, item];
                        }
                    }

                    string list = string.Join(", ", bag);
                    Console.WriteLine($"Packed {bag.Length} items: {list}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.1.d1",
                Prompt = """
                    This program should add a lantern to the bag, but the compiler stops with **CS0029**: `Cannot implicitly convert type 'string[]' to 'string'`. Fix it so it prints:

                    ```text
                    rope, torch, lantern
                    ```
                    """,
                BrokenCode = """
                    string[] bag = ["rope", "torch"];
                    bag = [bag, "lantern"];
                    Console.WriteLine(string.Join(", ", bag));
                    """,
                ExpectedOutput = "rope, torch, lantern",
                Hint = "Without the dots, the whole bag is one element of the new array, and an element of a string array must be a string.",
                Solution = """
                    string[] bag = ["rope", "torch"];
                    bag = [.. bag, "lantern"];
                    Console.WriteLine(string.Join(", ", bag));
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.1.d2",
                Prompt = "Wren joins the party, so this program should print `Party size: 3`, but it prints `Party size: 2`. Fix it so Wren really is in the party.",
                BrokenCode = """
                    string[] party = ["Ayla", "Bram"];
                    string[] withWren = [.. party, "Wren"];
                    Console.WriteLine($"Party size: {party.Length}");
                    """,
                ExpectedOutput = "Party size: 3",
                Hint = "The spread made a new array with Wren in it, but party still holds the old one. Keep the new array in party itself.",
                Solution = """
                    string[] party = ["Ayla", "Bram"];
                    party = [.. party, "Wren"];
                    Console.WriteLine($"Party size: {party.Length}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a spread do inside a collection expression?",
                null,
                ["Puts in every element of an array, at that spot, in order", "Adds up the array's elements", "Puts the whole array in as one element", "Takes the array's elements out"],
                0,
                "A spread pours all of an array's elements into the new array, in order, wherever it's written."),
            new QuizQuestion(
                "How many elements does b have?",
                "string[] a = [\"x\"];\nstring[] b = [.. a, .. a, \"y\"];",
                ["3", "2", "4", "1"],
                0,
                "Each spread of a puts in its one element, x, and then comes y: x, x, y."),
            new QuizQuestion(
                "Why doesn't `var loot = [1, 2];` compile?",
                null,
                ["A collection expression needs a target type, and var doesn't give it one", "var can't hold numbers", "Collection expressions can't hold ints", "The values need braces, not square brackets"],
                0,
                "var takes its type from the value, and a collection expression takes its type from where it's going. With var, neither can decide: CS9176."),
            new QuizQuestion(
                "After `bag = [.. bag, \"map\"];`, what has happened?",
                null,
                ["A new, longer array was made, and bag now holds it", "The old array grew by one element", "map replaced the first element", "Nothing: an array can't change size"],
                0,
                "Arrays never change size. The spread made a new array with one more element, and the assignment put it in bag."),
            new QuizQuestion(
                "Which line puts \"bread\" at the front of bag?",
                null,
                ["bag = [\"bread\", .. bag];", "bag = [.. bag, \"bread\"];", "bag = [\"bread\", bag];", "bag[0] = \"bread\";"],
                0,
                "Single values and spreads keep the order you write them, so bread comes first. The last line replaces the first item instead of adding one."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.1.c1", "What is a spread?", ".. in front of an array, inside a collection expression. It puts all of that array's elements in at that spot, in order."),
            new RecapCard("1.15.1.c2", "How do you add an item to the end of an array called bag?", "Make a new array and keep it: bag = [.. bag, item];"),
            new RecapCard("1.15.1.c3", "What is a collection expression's target type?", "The type it becomes, taken from where it's going: a typed variable, a parameter or a method's return type."),
            new RecapCard("1.15.1.c4", "Does a spread change the array it spreads from?", "No. It copies the elements into a new array, and the original stays as it was."),
        ],
    };

    private static LessonContent IndicesAndRanges() => new()
    {
        LessonId = "1.15.2",
        Concept = """
            `party[party.Length - 1]` reads the last element of an array, as lesson 1.8.3 showed. It works, but it's long, and it says the array's name twice. C# has a shorter way to count from the end, and a way to take a whole slice of an array in one go.

            Why you'd want them: the newest line in the journal, the last three dice rolls, every stop on a road except where it starts and ends.

            **Counting from the end.** `^1` means "1 from the end", so `party[^1]` is the last element and `party[^2]` the one before it. A position written like this is an **index from the end**. `^n` always means the same as `Length - n`.

            **Slices.** Two positions with `..` between them make a **range expression**. `rolls[1..4]` gives the elements from index 1 up to, but not including, index 4: the ones at 1, 2 and 3. A range always holds the end minus the start, here 3 elements.

            Think of a bookshelf with the gaps between the books numbered, starting with gap 0 at the left end. `1..4` means from gap 1 to gap 4, so you take the three books between them. `^1` is the gap one book in from the right end, and the book after it is the last one.

            **Both at work:**

            ```
            int[] rolls = [4, 17, 9, 12, 20];
            int[] middle = rolls[1..4];
            Console.WriteLine(rolls[^1]);
            Console.WriteLine(string.Join(", ", middle));
            ```

            ```text
            20
            17, 9, 12
            ```

            **Piece by piece:**

            - `rolls[^1]` is the element 1 from the end: 20. It's an int, just like `rolls[4]`.
            - `rolls[1..4]` is a new array holding the elements at indexes 1, 2 and 3: 17, 9 and 12. It's an `int[]`, so it goes in an array variable.

            **Leaving out a side.** With no start, a range begins at 0. With no end, it goes to the end:

            - `rolls[..2]` is the first two.
            - `rolls[2..]` is everything from index 2 on.
            - `rolls[^2..]` is the last two.
            - `rolls[1..^1]` is everything but the first and the last.
            - `rolls[..]` is all of them.

            **A slice is a new array.** A range copies its elements into a new array, so changing the slice doesn't change `rolls`.

            **Strings slice too.** `"Emberfall"[..5]` is `"Ember"`, a shorter way to write `Substring(0, 5)` from lesson 1.9.4, and `name[^1]` is a string's last character.

            **Ranges and spreads together.** A slice can be spread, which lets you put an item into the middle of an array, or take one out:

            ```
            string[] bag = ["rope", "torch", "map"];
            bag = [.. bag[..1], "lantern", .. bag[1..]];
            ```

            The bag is now rope, lantern, torch, map. To take out the element at index `i`, spread what comes before it and what comes after it: `bag = [.. bag[..i], .. bag[(i + 1)..]];`.

            **The rules:**

            1. `^n` counts n from the end: `^1` is the last element.
            2. `start..end` takes from start up to, but not including, end.
            3. Leave out the start to begin at 0, or the end to go to the end.
            4. A range gives a new array, even when it holds one element. On a string, it gives a string.

            **Common mistakes:**

            - Expecting the end to be included. `rolls[0..2]` has two elements, not three.
            - `rolls[^0]`. `^0` is the end itself, one place past the last element, so it stops the program with an IndexOutOfRangeException, just like `rolls[rolls.Length]`.
            - A slice that runs past the end, such as `rolls[3..10]` when there are five rolls, or that ends before it starts. The compiler can't see it, so the program stops with an ArgumentOutOfRangeException.
            - `int last = rolls[^1..];` is **CS0029**, Cannot implicitly convert type 'int[]' to 'int'. A range always gives an array. `rolls[^1]` gives the element.
            - A sum in a range without brackets. C# works out `..` before `+`, so `bag[i + 1..]` doesn't compile. Write `bag[(i + 1)..]`.
            - Mixing up the two `^`s. Between two numbers, as in `5 ^ 3`, it's the bitwise operator from lesson 1.10.10. Inside square brackets, in front of a number, it means "from the end".
            """,
        UnderTheHood = """
            `^1` and `1..4` are values like any other. Their types are called Index and Range, and you can keep them in variables:

            ```
            Index last = ^1;
            Range firstTwo = ..2;
            string[] route = ["Emberfall", "Old Mill", "Fox Inn"];
            Console.WriteLine(route[last]);
            Console.WriteLine(string.Join(", ", route[firstTwo]));
            ```

            That prints `Fox Inn`, then `Emberfall, Old Mill`.

            **On an array, ^ costs nothing.** The compiler turns `rolls[^1]` into `rolls[rolls.Length - 1]` for you, so it does exactly the same work.

            **A range on an array is a copy.** For `rolls[1..4]`, the program works out where the slice starts and how long it is, checks that it fits, makes a new array of that length and copies the elements in. On a string, a range becomes a call to Substring, from lesson 1.9.4. Copies are safe, because a slice can't change the original by accident. In code that runs millions of times, though, plain indexes avoid all that copying.

            **Old and new.** Index, Range, `^` and `..` arrived in C# 8, in 2019. You'll meet plenty of code from before then that uses `Length - 1` and Substring instead. Both ways are correct; the new one is shorter and harder to get wrong.
            """,
        Examples =
        [
            new WorkedExample(
                "The last in line",
                """
                string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                Console.WriteLine($"Leading: {party[0]}");
                Console.WriteLine($"At the back: {party[^1]}");
                Console.WriteLine($"Just ahead of them: {party[^2]}");
                Console.WriteLine($"The long way: {party[party.Length - 1]}");
                """,
                """
                This prints:

                ```text
                Leading: Ayla
                At the back: Dara
                Just ahead of them: Cole
                The long way: Dara
                ```

                `party[0]` counts from the start, as always. `party[^1]` counts 1 from the end, so it's Dara, and `party[^2]` counts 2 from the end, so it's Cole.

                The last line reads the last element the old way. It gets the same answer as `party[^1]`, with more to type and more to get wrong.

                **Try this:** add `"Eli"` to the end of the party. Lines 3 and 5 both follow along, because neither has the size written in.
                """),
            new WorkedExample(
                "Slices of a journey",
                """
                string[] route = ["Emberfall", "Old Mill", "Fox Inn", "Grey Ford", "Watchtower"];

                string[] firstLeg = route[..2];
                string[] lastLeg = route[^2..];
                string[] stops = route[1..^1];

                Console.WriteLine(string.Join(" > ", firstLeg));
                Console.WriteLine(string.Join(" > ", lastLeg));
                Console.WriteLine($"Stops on the way: {stops.Length}");
                """,
                """
                This prints:

                ```text
                Emberfall > Old Mill
                Grey Ford > Watchtower
                Stops on the way: 3
                ```

                `route[..2]` has no start, so it begins at 0, and stops before index 2: the first two places. `route[^2..]` starts 2 from the end and has no end, so it's the last two.

                `route[1..^1]` starts at index 1 and stops before the last element, which leaves Old Mill, Fox Inn and Grey Ford: the stops between the start and the end of the journey.

                **Try this:** print `string.Join(" > ", route[1..3])` and check you get the two places at indexes 1 and 2.
                """),
            new WorkedExample(
                "Strings, and spreading a slice",
                """
                string place = "Emberfall";
                Console.WriteLine(place[..5]);
                Console.WriteLine(place[^4..]);
                Console.WriteLine(place[^1]);

                string[] bag = ["rope", "torch", "map"];
                bag = [.. bag[..1], "lantern", .. bag[1..]];
                Console.WriteLine(string.Join(", ", bag));
                bag = [.. bag[..2], .. bag[3..]];
                Console.WriteLine(string.Join(", ", bag));
                """,
                """
                This prints:

                ```text
                Ember
                fall
                l
                rope, lantern, torch, map
                rope, lantern, map
                ```

                On a string, a range gives a string: `place[..5]` is the first five characters, and `place[^4..]` the last four. `place[^1]` is one character, a char.

                Line 7 puts the lantern in at index 1: everything before index 1, then the lantern, then everything from index 1 on. Line 9 takes out the torch, at index 2: everything before it and everything after it, spread into one new array.

                **Try this:** change line 9 to take out the rope instead, at index 0.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] hp = [30, 45, 12, 60];
                Console.WriteLine(hp[^2]);
                """,
                "What does this print?",
                ["12", "45", "60", "Nothing: it stops, because ^2 is out of bounds"],
                0,
                "^2 means 2 from the end, the same as Length - 2, which is index 2. That's 12."),
            new PredictQuestion(
                """
                string[] items = ["a", "b", "c", "d", "e"];
                string[] some = items[1..3];
                Console.WriteLine(string.Join("", some));
                """,
                "What does this print?",
                ["bc", "bcd", "abc", "b"],
                0,
                "1..3 starts at index 1 and stops before index 3, so it takes the elements at 1 and 2: b and c."),
            new PredictQuestion(
                """
                string name = "Bramwell";
                Console.WriteLine(name[^4..]);
                """,
                "What does this print?",
                ["well", "wel", "Bram", "l"],
                0,
                "^4.. starts 4 characters from the end and goes to the end: the last four characters, well."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.2.e1",
                Tier = ExerciseTier.Core,
                Title = "The last hero",
                Prompt = "This program reads the last hero the long way. Change it to use `^1` instead, so it still prints `At the back: Dara`.",
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                    Console.WriteLine($"At the back: {party[party.Length - 1]}");
                    """,
                ExpectedOutput = "At the back: Dara",
                MustContain = ["^1"],
                MustNotContain = ["Length - 1"],
                Hint = "^1 means 1 from the end, so party[^1] is the last element.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                    Console.WriteLine($"At the back: {party[^1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The newest lines",
                Prompt = """
                    Write a program with this journal:

                    ```
                    string[] log = ["You enter the cave.", "A bat flutters past.", "You light a torch.", "Something growls."];
                    ```

                    Print its last line, then the line before that, counting from the end with `^`:

                    ```text
                    Last: Something growls.
                    Before that: You light a torch.
                    ```
                    """,
                ExpectedOutput = "Last: Something growls.\nBefore that: You light a torch.",
                MustContain = ["^1]", "^2]"],
                MustNotContain = ["[3]", "[2]"],
                Hint = "log[^1] is the last line and log[^2] the one before it.",
                Solution = """
                    string[] log = ["You enter the cave.", "A bat flutters past.", "You light a torch.", "Something growls."];
                    Console.WriteLine($"Last: {log[^1]}");
                    Console.WriteLine($"Before that: {log[^2]}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e3",
                Tier = ExerciseTier.Core,
                Title = "First three, last two",
                Prompt = """
                    Write a program with `int[] rolls = [4, 17, 9, 12, 20];`. Take the first three rolls with a range, and the last two with a range that starts at `^2`, and print:

                    ```text
                    4 + 17 + 9
                    Last two: 12, 20
                    ```
                    """,
                ExpectedOutput = "4 + 17 + 9\nLast two: 12, 20",
                MustContain = ["..3]", "^2..]"],
                MustNotContain = ["4 + 17", "two: 12"],
                Hint = "rolls[..3] is the first three, and rolls[^2..] the last two. string.Join(\" + \", ...) puts the plus signs between them.",
                Solution = """
                    int[] rolls = [4, 17, 9, 12, 20];
                    int[] firstThree = rolls[..3];
                    int[] lastTwo = rolls[^2..];

                    string twoList = string.Join(", ", lastTwo);
                    Console.WriteLine(string.Join(" + ", firstThree));
                    Console.WriteLine($"Last two: {twoList}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Ember and fall",
                Prompt = """
                    Write a program with `string word = "Emberfall";` that prints its first five characters and the rest with two ranges, then its last character with `^1`:

                    ```text
                    Ember
                    fall
                    Last letter: l
                    ```
                    """,
                ExpectedOutput = "Ember\nfall\nLast letter: l",
                MustContain = ["..5]", "^1]"],
                MustNotContain = ["Substring", "\"Ember\"", "\"fall\""],
                Hint = "word[..5] is the first five characters and word[5..] everything from index 5 on. word[^1] is the last character.",
                Solution = """
                    string word = "Emberfall";
                    Console.WriteLine(word[..5]);
                    Console.WriteLine(word[5..]);
                    Console.WriteLine($"Last letter: {word[^1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the road between",
                Prompt = """
                    Without looking back, write a program with this route:

                    ```
                    string[] route = ["Emberfall", "Old Mill", "Fox Inn", "Grey Ford", "Watchtower"];
                    ```

                    Print where it starts and ends, using `^1` for the end, then every stop between them, taken with one range:

                    ```text
                    From Emberfall to Watchtower
                    Passing: Old Mill, Fox Inn, Grey Ford
                    ```
                    """,
                ExpectedOutput = "From Emberfall to Watchtower\nPassing: Old Mill, Fox Inn, Grey Ford",
                MustContain = ["[1..^1]", "[^1]"],
                MustNotContain = ["Old Mill, Fox Inn"],
                Hint = "route[1..^1] starts at index 1 and stops before the last element.",
                Solution = """
                    string[] route = ["Emberfall", "Old Mill", "Fox Inn", "Grey Ford", "Watchtower"];
                    string[] stops = route[1..^1];
                    string passing = string.Join(", ", stops);
                    Console.WriteLine($"From {route[0]} to {route[^1]}");
                    Console.WriteLine($"Passing: {passing}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Squeeze in a lantern",
                Prompt = """
                    Write a program with `string[] bag = ["rope", "torch", "map"];`. Put `"lantern"` in at index 2, between the torch and the map, with two ranges and two spreads, and print:

                    ```text
                    rope, torch, lantern, map
                    ```
                    """,
                ExpectedOutput = "rope, torch, lantern, map",
                MustContain = ["..2]", "2..]"],
                MustNotContain = ["\"torch\", \"lantern\""],
                Hint = "Spread everything before index 2, then the lantern, then everything from index 2 on: [.. bag[..2], \"lantern\", .. bag[2..]].",
                Solution = """
                    string[] bag = ["rope", "torch", "map"];
                    bag = [.. bag[..2], "lantern", .. bag[2..]];
                    Console.WriteLine(string.Join(", ", bag));
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Drop an item",
                Prompt = "Finish the `Remove` method so it gives back a new array without the element at `index`, using ranges and spreads. The program should print `rope, torch, map`.",
                StarterCode = """
                    string[] bag = ["rope", "torch", "bread", "map"];
                    bag = Remove(bag, 2);
                    Console.WriteLine(string.Join(", ", bag));

                    string[] Remove(string[] items, int index)
                    {
                        // Give back a new array without the element at index.
                        return items;
                    }
                    """,
                ExpectedOutput = "rope, torch, map",
                MustContain = ["..index]"],
                Hint = "Spread what's before index, then what's after it. Put brackets round the sum: items[(index + 1)..].",
                Solution = """
                    string[] bag = ["rope", "torch", "bread", "map"];
                    bag = Remove(bag, 2);
                    Console.WriteLine(string.Join(", ", bag));

                    string[] Remove(string[] items, int index)
                    {
                        return [.. items[..index], .. items[(index + 1)..]];
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e8",
                Tier = ExerciseTier.Stretch,
                Title = "The last three moves",
                Prompt = """
                    Write a program with the moves a hero has made, `string[] moves = ["n", "n", "e", "s", "e", "e"];`. Take the last three with one range and the earlier ones with another, both counting from the end with `^3`, and print:

                    ```text
                    Last 3 moves: s, e, e
                    Moves before that: 3
                    ```
                    """,
                ExpectedOutput = "Last 3 moves: s, e, e\nMoves before that: 3",
                MustContain = ["^3..]", "..^3]"],
                MustNotContain = ["s, e, e", "that: 3"],
                Hint = "moves[^3..] starts 3 from the end; moves[..^3] stops 3 from the end. The second line is that array's Length.",
                Solution = """
                    string[] moves = ["n", "n", "e", "s", "e", "e"];
                    string[] lastThree = moves[^3..];
                    string[] earlier = moves[..^3];

                    string recent = string.Join(", ", lastThree);
                    Console.WriteLine($"Last 3 moves: {recent}");
                    Console.WriteLine($"Moves before that: {earlier.Length}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.2.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The arena leaderboard",
                Prompt = """
                    Write a program for the arena's leaderboard, with `int[] scores = [340, 120, 515, 290, 460, 80];`. Sort the scores with Array.Sort. Then print the champion, counting from the end with `^1`; the top three, best first, taken with a range and reversed; and the rest, lowest first, taken with another range:

                    ```text
                    Champion: 515
                    Top three: 515, 460, 340
                    The rest: 80, 120, 290
                    ```
                    """,
                ExpectedOutput = "Champion: 515\nTop three: 515, 460, 340\nThe rest: 80, 120, 290",
                MustContain = ["Array.Sort(", "^3..]", "..^3]", "^1]"],
                MustNotContain = ["515, 460", "80, 120"],
                Hint = "After sorting, the top three are scores[^3..], lowest of the three first. The slice is a new array, so Array.Reverse on it leaves scores alone.",
                Solution = """
                    int[] scores = [340, 120, 515, 290, 460, 80];
                    Array.Sort(scores);

                    int[] top = scores[^3..];
                    Array.Reverse(top);
                    int[] rest = scores[..^3];

                    string topList = string.Join(", ", top);
                    string restList = string.Join(", ", rest);
                    Console.WriteLine($"Champion: {scores[^1]}");
                    Console.WriteLine($"Top three: {topList}");
                    Console.WriteLine($"The rest: {restList}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.2.d1",
                Prompt = "This program should print the newest line of the log, `You walk.`, but it stops with an IndexOutOfRangeException: `Index was outside the bounds of the array.` Fix it.",
                BrokenCode = """
                    string[] log = ["You wake.", "You stand.", "You walk."];
                    Console.WriteLine(log[^0]);
                    """,
                ExpectedOutput = "You walk.",
                Hint = "^0 is the end itself, one place past the last element. Which number counts back to the last one?",
                Solution = """
                    string[] log = ["You wake.", "You stand.", "You walk."];
                    Console.WriteLine(log[^1]);
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.2.d2",
                Prompt = """
                    This program should print the first three rolls, but it only prints two. Fix the range so it prints:

                    ```text
                    4, 17, 9
                    ```
                    """,
                BrokenCode = """
                    int[] rolls = [4, 17, 9, 12, 20];
                    int[] firstThree = rolls[0..2];
                    Console.WriteLine(string.Join(", ", firstThree));
                    """,
                ExpectedOutput = "4, 17, 9",
                Hint = "A range stops before its end. To take the elements at 0, 1 and 2, where must it stop?",
                Solution = """
                    int[] rolls = [4, 17, 9, 12, 20];
                    int[] firstThree = rolls[..3];
                    Console.WriteLine(string.Join(", ", firstThree));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is party[^1]?",
                null,
                ["The last element", "The first element", "The element at index 1", "One place past the last element"],
                0,
                "^1 means 1 from the end: the last element, the same as party[party.Length - 1]."),
            new QuizQuestion(
                "What does b hold?",
                "int[] a = [10, 20, 30, 40, 50];\nint[] b = a[1..3];",
                ["20 and 30", "20, 30 and 40", "10, 20 and 30", "30 and 40"],
                0,
                "1..3 starts at index 1 and stops before index 3, so it takes the elements at 1 and 2."),
            new QuizQuestion(
                "Why does rolls[^0] stop the program?",
                null,
                ["^0 is the end itself, one place past the last element", "^0 is the first element, which is always empty", "^ only works with numbers above 1", "It doesn't: ^0 is the last element"],
                0,
                "^n means Length - n, so ^0 is Length: one past the last index. It's out of bounds, just like rolls[rolls.Length]."),
            new QuizQuestion(
                "When name is \"Wren\", what is name[..3]?",
                null,
                ["Wre", "Wren", "ren", "W"],
                0,
                "..3 starts at 0 and stops before index 3: the characters at 0, 1 and 2."),
            new QuizQuestion(
                "Which takes every element except the first and the last?",
                null,
                ["items[1..^1]", "items[1..^0]", "items[0..^1]", "items[..]"],
                0,
                "Start at index 1 to skip the first, and stop at ^1, before the last. items[..] is every element."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.2.c1", "What does ^1 mean inside square brackets?", "1 from the end: party[^1] is the last element, the same as party[party.Length - 1]."),
            new RecapCard("1.15.2.c2", "What does rolls[1..4] give?", "A new array with the elements at indexes 1, 2 and 3. A range stops before its end."),
            new RecapCard("1.15.2.c3", "How do you take the last two elements of an array?", "With a range from ^2 to the end: rolls[^2..]."),
            new RecapCard("1.15.2.c4", "Does a range give you the same array or a new one?", "A new one. Changing the slice leaves the original alone."),
        ],
    };

    private static LessonContent Grids() => new()
    {
        LessonId = "1.15.3",
        Concept = """
            Some things in a game come in a grid: a dungeon map, a board, the slots of a bag laid out in rows. A **multidimensional array** keeps a whole grid under one name, as rows and columns, with every row the same length.

            Why you'd want one: a dungeon map is rows of squares, and each square is a wall, a floor or the hero. To say where the hero is, you need two numbers, how far down and how far across, and a grid lets you use both of them as indexes.

            Think of the windows on the front of a tall inn. To point at one, you say which floor and which window along: two numbers. An ordinary array is a single row of windows; a grid is the whole front of the building.

            **A grid of gold:**

            ```
            int[,] gold = new int[2, 3];
            gold[1, 2] = 50;
            Console.WriteLine(gold[1, 2]);
            Console.WriteLine(gold[0, 0]);
            ```

            ```text
            50
            0
            ```

            **Piece by piece:**

            - `int[,]` is the type: a grid of ints. The comma inside the brackets says it has two **dimensions**, rows and columns.
            - `new int[2, 3]` makes 2 rows of 3 columns: 6 elements, all starting at 0, just like `new int[3]` in lesson 1.8.2.
            - `gold[1, 2]` is the element in row 1, column 2. Both indexes go inside one pair of brackets, row first, and both count from 0.

            **Filling it in.** Collection expressions can't make a grid. Instead, use the older way from lesson 1.8.2, with the values in braces, and give each row its own inner pair of braces. When the type is written on the left, as it is here, you can leave out the `new char[,]` in front of the braces, and most people do:

            ```
            char[,] map =
            {
                { '#', '#', '#', '#' },
                { '#', '.', '@', '#' },
                { '#', '#', '#', '#' },
            };
            ```

            That's 3 rows of 4 columns. Every row must have the same number of values.

            **Its size:**

            - `map.GetLength(0)` is the size of the first dimension, the rows: 3.
            - `map.GetLength(1)` is the size of the second, the columns: 4.
            - `map.Length` is the number of elements in all: 12.

            **Down, then across.** The first index is the row, which says how far down; the second is the column, which says how far across. On a map, how far across is often called x and how far down y, so the square at (x, y) is `map[y, x]`, with y first. Mixing them up is the most common bug with grids.

            **Going through it.** Nested loops, from lesson 1.5.8, visit every square, with the rows in the outer loop and the columns in the inner one:

            ```
            for (int row = 0; row < map.GetLength(0); row++)
            {
                for (int col = 0; col < map.GetLength(1); col++)
                {
                    Console.Write(map[row, col]);
                }
                Console.WriteLine();
            }
            ```

            ```text
            ####
            #.@#
            ####
            ```

            The inner loop writes one row, square by square, and the WriteLine after it ends the line. A foreach loop visits every element of a grid too, row by row, but it doesn't tell you which row and column each one is in.

            **The rules:**

            1. `type[,]` is a grid, and `new type[rows, columns]` makes one.
            2. `grid[row, col]` reads or changes an element. Both indexes count from 0.
            3. `GetLength(0)` is the number of rows, `GetLength(1)` the number of columns, and `Length` the number of elements.
            4. Every row has the same number of columns.

            **Common mistakes:**

            - One index for a grid, as in `map[1]`: **CS0022**, the wrong number of indexes inside the brackets. A grid needs two: `map[1, 2]`.
            - A collection expression for a grid, such as `[[1, 2], [3, 4]]`. It doesn't compile: grids use braces.
            - Swapping the row and the column. `map[col, row]` reads the wrong square, or stops the program with an IndexOutOfRangeException when the grid isn't square.
            - Using `GetLength(0)` for both loops. It only works when the grid is square.
            - Using `Length` as the number of rows. It's the number of every element.
            """,
        UnderTheHood = """
            **One block, row after row.** A grid is stored as one block of memory, with row 0's elements first, then row 1's, and so on. To find `map[r, c]`, the computer works out r × the number of columns + c, and steps that far into the block. That's why a foreach visits the elements row by row: it's the order they're stored in. It's also why loops with the rows outside and the columns inside are the quickest way through, because they read the memory in order.

            **More dimensions.** Each comma adds one. `int[,,]` has three dimensions, like a tower where every floor is a grid, and it takes three indexes. Its third size is `GetLength(2)`. The number of dimensions an array has is called its rank, and `Rank` gives it: 2 for a grid.

            **Ordinary arrays too.** GetLength works on the arrays of unit 1.8 as well. They have one dimension, so `GetLength(0)` is the same as `Length`.

            **Another name.** You'll also hear grids like these called rectangular arrays, because every row is the same length. The next lesson shows arrays whose rows can each be a different length.
            """,
        Words =
        [
            new GlossaryWord("dimension", "One direction an array's elements are laid out in. An ordinary array has one; a grid has two, rows and columns."),
        ],
        Examples =
        [
            new WorkedExample(
                "Gold in the vault",
                """
                int[,] gold = new int[2, 3];
                gold[0, 1] = 25;
                gold[1, 2] = 50;
                gold[1, 0] = 10;

                Console.WriteLine($"Rows: {gold.GetLength(0)}");
                Console.WriteLine($"Columns: {gold.GetLength(1)}");
                Console.WriteLine($"Squares: {gold.Length}");
                Console.WriteLine($"Row 1, column 2 holds {gold[1, 2]} gold.");
                """,
                """
                This prints:

                ```text
                Rows: 2
                Columns: 3
                Squares: 6
                Row 1, column 2 holds 50 gold.
                ```

                Line 1 makes a grid of 2 rows and 3 columns, all 0. Lines 2 to 4 put gold in three of its squares, each named by a row and a column.

                GetLength(0) is the number of rows, GetLength(1) the number of columns, and Length counts every square: 2 × 3 = 6.

                **Try this:** print `gold[0, 0]`. Nothing was put there, so it's still 0.
                """),
            new WorkedExample(
                "Drawing a map",
                """
                char[,] map =
                {
                    { '#', '#', '#', '#', '#' },
                    { '#', '@', '.', '$', '#' },
                    { '#', '.', '#', '.', '#' },
                    { '#', '#', '#', '#', '#' },
                };

                for (int row = 0; row < map.GetLength(0); row++)
                {
                    for (int col = 0; col < map.GetLength(1); col++)
                    {
                        Console.Write(map[row, col]);
                    }
                    Console.WriteLine();
                }
                """,
                """
                This prints the map:

                ```text
                #####
                #@.$#
                #.#.#
                #####
                ```

                The braces give the grid its values: one inner pair of braces for each row, 4 rows of 5 characters. Walls are `#`, floor is `.`, the hero is `@` and gold is `$`.

                The outer loop goes down the rows. For each row, the inner loop goes across the columns, writing one character at a time with Write. When a row is finished, the WriteLine ends its line.

                **Try this:** put a `$` on the floor at row 2, column 3, with `map[2, 3] = '$';` before the loops.
                """),
            new WorkedExample(
                "Counting and looking around",
                """
                char[,] map =
                {
                    { '#', '#', '#', '#', '#' },
                    { '#', '$', '.', '$', '#' },
                    { '#', '.', '@', '.', '#' },
                    { '#', '#', '#', '#', '#' },
                };

                int coins = 0;
                foreach (char tile in map)
                {
                    if (tile == '$')
                    {
                        coins++;
                    }
                }
                Console.WriteLine($"Coins on this floor: {coins}");

                int row = 2;
                int col = 2;
                Console.WriteLine($"North: {map[row - 1, col]}");
                Console.WriteLine($"East: {map[row, col + 1]}");
                Console.WriteLine($"South: {map[row + 1, col]}");
                Console.WriteLine($"West: {map[row, col - 1]}");
                """,
                """
                This prints:

                ```text
                Coins on this floor: 2
                North: .
                East: .
                South: #
                West: .
                ```

                The foreach visits all 20 squares, row by row, and counts the ones holding `$`. Counting doesn't need to know where each square is, so foreach is the simplest loop for it.

                The hero is at row 2, column 2. The square to the north is one row up, `row - 1`; south is one row down, `row + 1`. East and west change the column instead.

                **Try this:** move the hero to row 1, column 2, and see what's in each direction now.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[,] grid = new int[3, 5];
                Console.WriteLine(grid.Length);
                """,
                "What does this print?",
                ["15", "3", "5", "8"],
                0,
                "Length counts every element of the grid: 3 rows of 5 columns is 15."),
            new PredictQuestion(
                """
                char[,] letters =
                {
                    { 'a', 'b', 'c' },
                    { 'd', 'e', 'f' },
                };
                Console.WriteLine(letters[1, 2]);
                """,
                "What does this print?",
                ["f", "c", "e", "b"],
                0,
                "The row comes first: row 1 is d, e, f. Column 2 of that row is f."),
            new PredictQuestion(
                """
                int[,] slots = new int[2, 4];
                Console.WriteLine(slots.GetLength(1));
                """,
                "What does this print?",
                ["4", "2", "8", "1"],
                0,
                "GetLength(1) is the size of the second dimension, the columns: 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Mark the treasure",
                Prompt = """
                    This program draws a small room. Before the loops, add one line that puts a `$` in row 1, column 2, so it prints:

                    ```text
                    ####
                    #.$#
                    ####
                    ```
                    """,
                StarterCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '.', '.', '#' },
                        { '#', '#', '#', '#' },
                    };

                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(1); col++)
                        {
                            Console.Write(map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "####\n#.$#\n####",
                MustContain = ["= '$'"],
                MustNotContain = ["'.', '$'"],
                Hint = "Change an element of a grid the way you change any element: map[row, col] = value; with the row first.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '.', '.', '#' },
                        { '#', '#', '#', '#' },
                    };
                    map[1, 2] = '$';

                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(1); col++)
                        {
                            Console.Write(map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Measure the bag",
                Prompt = """
                    A bag has its slots in 2 rows of 3. Write a program that makes it as `int[,] slots = new int[2, 3];` and prints its sizes with GetLength and Length:

                    ```text
                    Rows: 2
                    Columns: 3
                    Slots: 6
                    ```
                    """,
                ExpectedOutput = "Rows: 2\nColumns: 3\nSlots: 6",
                MustContain = ["GetLength(0)", "GetLength(1)", ".Length"],
                MustNotContain = ["Rows: 2", "Columns: 3", "Slots: 6"],
                Hint = "GetLength(0) gives the rows, GetLength(1) the columns, and Length every element.",
                Solution = """
                    int[,] slots = new int[2, 3];
                    Console.WriteLine($"Rows: {slots.GetLength(0)}");
                    Console.WriteLine($"Columns: {slots.GetLength(1)}");
                    Console.WriteLine($"Slots: {slots.Length}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Draw the room",
                Prompt = """
                    Write a program that makes this room as a `char[,]`, filled in with braces, one inner pair for each row. Then print it with two loops, the rows outside and the columns inside:

                    ```text
                    #####
                    #@..#
                    #..$#
                    #####
                    ```
                    """,
                ExpectedOutput = "#####\n#@..#\n#..$#\n#####",
                MustContain = ["char[,]", "GetLength(0)", "GetLength(1)"],
                MustNotContain = ["\"#####\""],
                Hint = "Each row is a pair of braces holding 5 chars in single quotes. In the loops, Write each square, and WriteLine after each row.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '@', '.', '.', '#' },
                        { '#', '.', '.', '$', '#' },
                        { '#', '#', '#', '#', '#' },
                    };

                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(1); col++)
                        {
                            Console.Write(map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Count the walls",
                Prompt = """
                    Write a program with this map, and count its walls and its coins with one foreach loop:

                    ```
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '.', '$', '#' },
                        { '#', '$', '.', '#' },
                        { '#', '#', '#', '#' },
                    };
                    ```

                    It should print:

                    ```text
                    Walls: 12
                    Coins: 2
                    ```
                    """,
                ExpectedOutput = "Walls: 12\nCoins: 2",
                MustContain = ["foreach ("],
                MustNotContain = ["Walls: 12", "Coins: 2"],
                Hint = "foreach (char tile in map) visits every square. Keep two counts, and add 1 to one of them when the tile is # or $.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '.', '$', '#' },
                        { '#', '$', '.', '#' },
                        { '#', '#', '#', '#' },
                    };

                    int walls = 0;
                    int coins = 0;
                    foreach (char tile in map)
                    {
                        if (tile == '#')
                        {
                            walls++;
                        }
                        else if (tile == '$')
                        {
                            coins++;
                        }
                    }
                    Console.WriteLine($"Walls: {walls}");
                    Console.WriteLine($"Coins: {coins}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the centre square",
                Prompt = """
                    Without looking back, write a program that makes a 3 by 3 grid of ints, all 0, puts 9 in the centre square, and prints the grid with a space after each number:

                    ```text
                    0 0 0
                    0 9 0
                    0 0 0
                    ```

                    A space at the end of a line doesn't matter to the check.
                    """,
                ExpectedOutput = "0 0 0\n0 9 0\n0 0 0",
                MustContain = ["int[,]", "GetLength("],
                MustNotContain = ["0 9 0"],
                Hint = "new int[3, 3] makes the grid. The centre is row 1, column 1. Print with Write($\"{...} \") in the inner loop.",
                Solution = """
                    int[,] grid = new int[3, 3];
                    grid[1, 1] = 9;

                    for (int row = 0; row < grid.GetLength(0); row++)
                    {
                        for (int col = 0; col < grid.GetLength(1); col++)
                        {
                            Console.Write($"{grid[row, col]} ");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Gold on each floor",
                Prompt = """
                    Each row of this grid is a floor of a tower, and each column a room. Write a program with the grid, and use two loops to print each floor's gold and then the tower's total:

                    ```
                    int[,] gold =
                    {
                        { 10, 0, 25 },
                        { 0, 40, 5 },
                        { 15, 15, 15 },
                    };
                    ```

                    It should print:

                    ```text
                    Floor 1: 35 gold
                    Floor 2: 45 gold
                    Floor 3: 45 gold
                    Vault total: 125 gold
                    ```
                    """,
                ExpectedOutput = "Floor 1: 35 gold\nFloor 2: 45 gold\nFloor 3: 45 gold\nVault total: 125 gold",
                MustContain = ["GetLength(0)", "GetLength(1)"],
                MustNotContain = ["35 gold", "125"],
                Hint = "Start a floor total at 0 inside the outer loop, before the inner loop. After the inner loop, print it and add it to the tower's total.",
                Solution = """
                    int[,] gold =
                    {
                        { 10, 0, 25 },
                        { 0, 40, 5 },
                        { 15, 15, 15 },
                    };

                    int vault = 0;
                    for (int row = 0; row < gold.GetLength(0); row++)
                    {
                        int floor = 0;
                        for (int col = 0; col < gold.GetLength(1); col++)
                        {
                            floor += gold[row, col];
                        }
                        Console.WriteLine($"Floor {row + 1}: {floor} gold");
                        vault += floor;
                    }
                    Console.WriteLine($"Vault total: {vault} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Look around",
                Prompt = """
                    The hero is at `row` and `col`, and the program shows what's to the north. Add three lines for east, south and west, worked out from `row` and `col`, so it prints:

                    ```text
                    North: #
                    East: $
                    South: .
                    West: #
                    ```
                    """,
                StarterCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '@', '$', '#' },
                        { '#', '.', '#', '#' },
                        { '#', '#', '#', '#' },
                    };
                    int row = 1;
                    int col = 1;

                    Console.WriteLine($"North: {map[row - 1, col]}");
                    """,
                ExpectedOutput = "North: #\nEast: $\nSouth: .\nWest: #",
                MustNotContain = ["[1, 2]", "[2, 1]", "[1, 0]", "[0, 1]"],
                Hint = "North takes 1 from the row. South adds 1 to the row; east and west change the column instead.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '@', '$', '#' },
                        { '#', '.', '#', '#' },
                        { '#', '#', '#', '#' },
                    };
                    int row = 1;
                    int col = 1;

                    Console.WriteLine($"North: {map[row - 1, col]}");
                    Console.WriteLine($"East: {map[row, col + 1]}");
                    Console.WriteLine($"South: {map[row + 1, col]}");
                    Console.WriteLine($"West: {map[row, col - 1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e8",
                Tier = ExerciseTier.Stretch,
                Title = "A chequerboard",
                Prompt = """
                    Write a program that makes an empty 4 by 4 `char[,]` board, then fills it with two loops: `#` where the row plus the column is even, and `.` where it's odd. Then print it with two more loops:

                    ```text
                    #.#.
                    .#.#
                    #.#.
                    .#.#
                    ```
                    """,
                ExpectedOutput = "#.#.\n.#.#\n#.#.\n.#.#",
                MustContain = ["char[,]", "%"],
                MustNotContain = ["\"#.#.\""],
                Hint = "(row + col) % 2 is 0 when the sum is even. The conditional operator from lesson 1.12.1 can pick the character.",
                Solution = """
                    char[,] board = new char[4, 4];
                    for (int row = 0; row < board.GetLength(0); row++)
                    {
                        for (int col = 0; col < board.GetLength(1); col++)
                        {
                            board[row, col] = (row + col) % 2 == 0 ? '#' : '.';
                        }
                    }

                    for (int row = 0; row < board.GetLength(0); row++)
                    {
                        for (int col = 0; col < board.GetLength(1); col++)
                        {
                            Console.Write(board[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.3.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Find the hero",
                Prompt = """
                    Write a program with this map. Search it with two loops to find the `@`, then print where the hero is, counting rows and columns from 0. Then count the open ways: how many of the four squares next to the hero, north, east, south and west, are floor, `.`. Walls go all the way round, so the hero is never on the edge.

                    ```
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '.', '#' },
                        { '#', '.', '#', '@', '#' },
                        { '#', '#', '#', '#', '#' },
                    };
                    ```

                    It should print:

                    ```text
                    The hero is at row 2, column 3.
                    Open ways: 1
                    ```
                    """,
                ExpectedOutput = "The hero is at row 2, column 3.\nOpen ways: 1",
                MustContain = ["GetLength(0)", "GetLength(1)"],
                MustNotContain = ["row 2, column 3", "Open ways: 1"],
                Hint = "Start heroRow and heroCol at -1, and set them when map[row, col] == '@'. Then check the square one step away in each direction, and add 1 for each '.'.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '.', '#' },
                        { '#', '.', '#', '@', '#' },
                        { '#', '#', '#', '#', '#' },
                    };

                    int heroRow = -1;
                    int heroCol = -1;
                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(1); col++)
                        {
                            if (map[row, col] == '@')
                            {
                                heroRow = row;
                                heroCol = col;
                            }
                        }
                    }
                    Console.WriteLine($"The hero is at row {heroRow}, column {heroCol}.");

                    int open = 0;
                    if (map[heroRow - 1, heroCol] == '.')
                    {
                        open++;
                    }
                    if (map[heroRow, heroCol + 1] == '.')
                    {
                        open++;
                    }
                    if (map[heroRow + 1, heroCol] == '.')
                    {
                        open++;
                    }
                    if (map[heroRow, heroCol - 1] == '.')
                    {
                        open++;
                    }
                    Console.WriteLine($"Open ways: {open}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.3.d1",
                Prompt = "This program should print the 40 in row 1, column 1, but the compiler stops with **CS0022**: the wrong number of indexes inside the brackets. Fix it so it prints `40`.",
                BrokenCode = """
                    int[,] gold =
                    {
                        { 10, 0, 25 },
                        { 0, 40, 5 },
                    };
                    Console.WriteLine(gold[1]);
                    """,
                ExpectedOutput = "40",
                Hint = "A grid has two dimensions, so it needs two indexes in one pair of brackets: the row, then the column.",
                Solution = """
                    int[,] gold =
                    {
                        { 10, 0, 25 },
                        { 0, 40, 5 },
                    };
                    Console.WriteLine(gold[1, 1]);
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.3.d2",
                Prompt = """
                    This program should draw a map of two rows of four, but it stops partway with an IndexOutOfRangeException. Fix it so it prints:

                    ```text
                    #..#
                    #.$#
                    ```
                    """,
                BrokenCode = """
                    char[,] map =
                    {
                        { '#', '.', '.', '#' },
                        { '#', '.', '$', '#' },
                    };

                    for (int row = 0; row < map.GetLength(1); row++)
                    {
                        for (int col = 0; col < map.GetLength(0); col++)
                        {
                            Console.Write(map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "#..#\n#.$#",
                Hint = "Which GetLength is the number of rows, and which the number of columns? Check each loop against the index it counts.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '.', '.', '#' },
                        { '#', '.', '$', '#' },
                    };

                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(1); col++)
                        {
                            Console.Write(map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does this make?",
                "int[,] grid = new int[3, 4];",
                ["A grid of 3 rows and 4 columns, all 0", "Two arrays, of 3 and 4 elements", "A grid of 4 rows and 3 columns", "An array holding the numbers 3 and 4"],
                0,
                "new int[3, 4] makes a two-dimensional array: 3 rows, each of 4 columns, with all 12 elements starting at 0."),
            new QuizQuestion(
                "What is map.GetLength(1)?",
                null,
                ["The number of columns", "The number of rows", "The number of elements in all", "The element at index 1"],
                0,
                "GetLength(0) is the size of the first dimension, the rows, and GetLength(1) the size of the second, the columns."),
            new QuizQuestion(
                "What does this print?",
                "int[,] g = new int[2, 5];\nConsole.WriteLine(g.Length);",
                ["10", "2", "5", "7"],
                0,
                "On a grid, Length counts every element: 2 × 5 = 10."),
            new QuizQuestion(
                "Which line puts a $ in row 2, column 3?",
                null,
                ["map[2, 3] = '$';", "map[3, 2] = '$';", "map[2][3] = '$';", "map[2] = '$';"],
                0,
                "Both indexes go in one pair of brackets, the row first. map[2] has too few indexes: CS0022."),
            new QuizQuestion(
                "Why doesn't int[,] g = [[1, 2], [3, 4]]; compile?",
                null,
                ["Collection expressions can't make a multidimensional array; grids are filled with braces", "The numbers would have to be chars", "A grid needs at least three rows", "int[,] shouldn't have a comma in it"],
                0,
                "Collection expressions make one-dimensional arrays. A grid is filled with braces: { { 1, 2 }, { 3, 4 } }."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.3.c1", "How do you make a grid of ints with 3 rows and 4 columns?", "int[,] grid = new int[3, 4]; All 12 elements start at 0."),
            new RecapCard("1.15.3.c2", "How do you read row 1, column 2 of a grid?", "grid[1, 2]: both indexes in one pair of brackets, the row first."),
            new RecapCard("1.15.3.c3", "What do GetLength(0) and GetLength(1) give for a grid?", "The number of rows and the number of columns. Length is the number of elements in all."),
            new RecapCard("1.15.3.c4", "How do you visit every square of a grid and know where each one is?", "Nested for loops: rows outside, up to GetLength(0), and columns inside, up to GetLength(1)."),
        ],
    };

    private static LessonContent JaggedArrays() => new()
    {
        LessonId = "1.15.4",
        Concept = """
            A **jagged array** is an array of arrays: each of its elements is an array of its own, and each one can be a different length. `int[][]` reads as "an array of `int[]`".

            Why you'd want one: the grids of lesson 1.15.3 have rows that are all the same length, but real things often don't. One hero knows three spells and another knows one. A tower's ground floor has six rooms and its attic has one. A wolf drops two things and a dragon drops nine. A jagged array gives each row exactly the elements it needs.

            Think of a caravan of wagons. Each wagon is its own rack of crates, and a long wagon can follow a short one. To find a crate, you name the wagon first, then the crate in it.

            **A spellbook for each hero:**

            ```
            string[][] spells =
            [
                ["Spark", "Frost", "Shield"],
                ["Heal"],
                [],
            ];
            Console.WriteLine(spells[0][1]);
            Console.WriteLine(spells[1].Length);
            ```

            ```text
            Frost
            1
            ```

            **Piece by piece:**

            - `string[][]` is the type: an array whose elements are `string[]`. Each one is a hero's list of spells.
            - Collection expressions nest, so each inner pair of square brackets makes one inner array. The third hero knows no spells yet, so theirs is empty.
            - `spells[0][1]` takes two steps. `spells[0]` is the first inner array, and `[1]` picks element 1 of it: Frost.
            - `spells.Length` is the number of inner arrays, 3. `spells[1].Length` is the length of one of them, 1.

            **Making one with new.** `int[][] floors = new int[3][];` makes the outer array, with room for three inner arrays, but doesn't make them. Each slot starts as null, just as each element of a `new string[3]` does in lesson 1.8.2. Put an array in each slot before you use it:

            ```
            int[][] floors = new int[3][];
            floors[0] = [10, 0, 25];
            floors[1] = [40, 15];
            floors[2] = new int[4];
            ```

            Only the outer size goes in the brackets. Each inner array gets its own size when you make it.

            **Going through it.** The outer loop counts the inner arrays, and the inner loop asks each one for its own length:

            ```
            for (int f = 0; f < floors.Length; f++)
            {
                for (int r = 0; r < floors[f].Length; r++)
                {
                    Console.Write($"{floors[f][r]} ");
                }
                Console.WriteLine();
            }
            ```

            With foreach, each element of the outer array is an `int[]`, so the loop starts `foreach (int[] floor in floors)`.

            **Each inner array is an ordinary array.** You can hand `floors[0]` to a method that takes an `int[]`, sort it with Array.Sort, join it with string.Join, or swap it for a longer one with a spread: `floors[1] = [.. floors[1], 60];`.

            **Jagged or grid?** Use a grid, `[,]`, when every row is the same length and you think in rows and columns, like a map. Use a jagged array, `[][]`, when the rows differ, or when you want to work with each row as an array of its own.

            **The rules:**

            1. `type[][]` is an array of arrays.
            2. `a[i][j]` is element j of inner array i.
            3. `a.Length` is the number of inner arrays; `a[i].Length` is the length of one of them.
            4. `new int[3][]` makes only the outer array. Each slot is null until you put an inner array there.

            **Common mistakes:**

            - Giving the inner size too, as in `new int[3][4]`: **CS0178**, Invalid rank specifier. Only the outer size goes in: `new int[3][]`.
            - Grid indexes on a jagged array, as in `floors[1, 2]`: **CS0022**. A jagged array takes two pairs of brackets: `floors[1][2]`.
            - Using an inner array that was never made, after `new int[3][]`. It's null, so the program stops with a NullReferenceException.
            - Using one inner array's length for all of them, as in `r < floors[0].Length`. Shorter rows stop the program with an IndexOutOfRangeException, and longer ones are cut short.
            """,
        UnderTheHood = """
            **The outer array holds where the inner ones are.** A jagged array isn't one block of memory. For each slot, its outer array holds where an inner array is in memory, just as an array variable does in lesson 1.8.1. Each inner array lives somewhere else, with its own Length. That's why `new int[3][]` starts with three nulls: it makes the outer array only, and there are no inner arrays yet for it to point to.

            **Two steps to an element.** Reading `floors[2][3]` first reads slot 2 of the outer array, checking 2 against the outer Length, to find the inner array. Then it reads element 3 of that, checking 3 against the inner array's own Length. A grid works out one position in one block instead.

            **Quick rows.** Each inner array is an ordinary array, the kind the computer handles fastest, so a loop over one row is as quick as a loop over any array. That's why jagged arrays are often a little quicker than grids. The cost is more arrays: a jagged array with 100 rows is 101 arrays.

            **You've met something like it already.** An array of strings works a lot like a jagged array of chars. `rows[2]` is a string, and `rows[2][4]` is one character of it, as lesson 1.9.1 showed. The project at the end of this unit builds a map from rows of text that way.
            """,
        Examples =
        [
            new WorkedExample(
                "Spellbooks",
                """
                string[] heroes = ["Ayla", "Bram", "Cole"];
                string[][] spells =
                [
                    ["Spark", "Frost", "Shield"],
                    ["Heal"],
                    [],
                ];

                for (int h = 0; h < heroes.Length; h++)
                {
                    Console.WriteLine($"Spells known by {heroes[h]}: {spells[h].Length}");
                }
                Console.WriteLine($"Ayla's second spell: {spells[0][1]}");
                """,
                """
                This prints:

                ```text
                Spells known by Ayla: 3
                Spells known by Bram: 1
                Spells known by Cole: 0
                Ayla's second spell: Frost
                ```

                `heroes` and `spells` line up, the way lesson 1.8.9's names and levels did: `spells[h]` is the spellbook of `heroes[h]`. Each spellbook is a whole array, so `spells[h].Length` is how many spells that hero knows. Cole's is empty, so its Length is 0.

                `spells[0][1]` picks Ayla's spellbook first, then element 1 in it.

                **Try this:** give Cole a spell by changing the empty brackets to `["Smite"]`.
                """),
            new WorkedExample(
                "Floors of a tower",
                """
                int[][] floors = new int[3][];
                floors[0] = [10, 0, 25];
                floors[1] = [40, 15];
                floors[2] = [5, 5, 5, 60];

                int total = 0;
                for (int f = 0; f < floors.Length; f++)
                {
                    Console.Write($"Floor {f + 1}:");
                    for (int r = 0; r < floors[f].Length; r++)
                    {
                        Console.Write($" {floors[f][r]}");
                        total += floors[f][r];
                    }
                    Console.WriteLine();
                }
                Console.WriteLine($"Gold in the tower: {total}");
                """,
                """
                This prints:

                ```text
                Floor 1: 10 0 25
                Floor 2: 40 15
                Floor 3: 5 5 5 60
                Gold in the tower: 165
                ```

                Line 1 makes the outer array with three empty slots, and lines 2 to 4 put a floor in each, every one a different length.

                The inner loop runs up to `floors[f].Length`, the length of this floor, so it does 3 rooms, then 2, then 4. Every room's gold is added to one running total.

                **Try this:** comment out line 4 and run it. Slot 2 is still null, so the program stops with a NullReferenceException when the loop reaches it.
                """),
            new WorkedExample(
                "Each row is an array",
                """
                int[][] loot =
                [
                    [30, 5, 12],
                    [8, 50],
                ];

                foreach (int[] drops in loot)
                {
                    Array.Sort(drops);
                    Console.WriteLine(string.Join(", ", drops));
                }

                loot[1] = [.. loot[1], 99];
                Console.WriteLine($"The second enemy now drops {loot[1].Length} things.");
                """,
                """
                This prints:

                ```text
                5, 12, 30
                8, 50
                The second enemy now drops 3 things.
                ```

                The foreach hands over one inner array at a time, as an `int[]`. Array.Sort and string.Join work on it like any other array, so each enemy's drops are sorted, then joined.

                The second-last line swaps the second inner array for a new one, one element longer, made with a spread. The first inner array isn't touched.

                **Try this:** add a third enemy, `[1, 2, 3, 4]`, inside the outer brackets.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[][] rows =
                [
                    [1, 2, 3],
                    [4],
                    [5, 6],
                ];
                Console.WriteLine(rows[2][1]);
                """,
                "What does this print?",
                ["6", "5", "2", "Nothing: it stops, because row 2 has no index 1"],
                0,
                "rows[2] is the third inner array, [5, 6], and element 1 of that is 6."),
            new PredictQuestion(
                """
                int[][] rows =
                [
                    [1, 2, 3, 4],
                    [5],
                ];
                Console.WriteLine(rows.Length + rows[0].Length);
                """,
                "What does this print?",
                ["6", "5", "4", "2"],
                0,
                "rows.Length counts the inner arrays: 2. rows[0].Length is the length of the first one: 4. 2 + 4 is 6."),
            new PredictQuestion(
                """
                int[][] floors = new int[2][];
                floors[0] = [7, 8];
                Console.WriteLine(floors[1].Length);
                """,
                "What happens?",
                ["It stops with a NullReferenceException", "It prints 0", "It prints 2", "It doesn't compile"],
                0,
                "new int[2][] makes the outer array only. Nothing was put in floors[1], so it's null, and asking null for its Length stops the program."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A new spell",
                Prompt = "Bram learns a second spell. Add one line before the WriteLine that swaps Bram's spellbook, `spells[1]`, for a new array made with a spread: his spells, then `\"Ward\"`. It should print `Heal, Ward`.",
                StarterCode = """
                    string[][] spells =
                    [
                        ["Spark", "Frost"],
                        ["Heal"],
                    ];

                    Console.WriteLine(string.Join(", ", spells[1]));
                    """,
                ExpectedOutput = "Heal, Ward",
                MustContain = [".."],
                MustNotContain = ["\"Heal\", \"Ward\""],
                Hint = "spells[1] is an ordinary string array, so it grows the same way a bag does: spells[1] = [.. spells[1], ...];",
                Solution = """
                    string[][] spells =
                    [
                        ["Spark", "Frost"],
                        ["Heal"],
                    ];
                    spells[1] = [.. spells[1], "Ward"];

                    Console.WriteLine(string.Join(", ", spells[1]));
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Read the tower",
                Prompt = """
                    Write a program with this tower: `int[][] floors = [[10, 0, 25], [40, 15], [5, 5, 5, 60]];`. Print the last room of the top floor, the number of rooms on floor 2, and the number of floors:

                    ```text
                    Top floor, last room: 60
                    Rooms on floor 2: 2
                    Floors: 3
                    ```
                    """,
                ExpectedOutput = "Top floor, last room: 60\nRooms on floor 2: 2\nFloors: 3",
                MustContain = ["int[][]", "]["],
                MustNotContain = ["room: 60", "floor 2: 2", "Floors: 3"],
                Hint = "Floor 2 is floors[1], because indexes count from 0. Two pairs of brackets pick a room: the floor, then the room.",
                Solution = """
                    int[][] floors = [[10, 0, 25], [40, 15], [5, 5, 5, 60]];
                    Console.WriteLine($"Top floor, last room: {floors[2][3]}");
                    Console.WriteLine($"Rooms on floor 2: {floors[1].Length}");
                    Console.WriteLine($"Floors: {floors.Length}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Count every spell",
                Prompt = """
                    Write a program with this jagged array, and add up the Length of each inner array with a foreach loop:

                    ```
                    string[][] spells =
                    [
                        ["Spark", "Frost", "Shield"],
                        ["Heal", "Ward"],
                        ["Smite"],
                    ];
                    ```

                    It should print:

                    ```text
                    Spells in the party: 6
                    ```
                    """,
                ExpectedOutput = "Spells in the party: 6",
                MustContain = ["string[][]", "foreach ("],
                MustNotContain = ["party: 6"],
                Hint = "foreach (string[] known in spells) hands you one hero's spells at a time. Add known.Length to a running total.",
                Solution = """
                    string[][] spells =
                    [
                        ["Spark", "Frost", "Shield"],
                        ["Heal", "Ward"],
                        ["Smite"],
                    ];

                    int count = 0;
                    foreach (string[] known in spells)
                    {
                        count += known.Length;
                    }
                    Console.WriteLine($"Spells in the party: {count}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Print the tower",
                Prompt = """
                    Write a program with `int[][] floors = [[3, 7], [1, 2, 4], [9]];`, and print each floor on its own line with two loops. The inner loop must run to that floor's own Length:

                    ```text
                    Floor 1: 3 7
                    Floor 2: 1 2 4
                    Floor 3: 9
                    ```
                    """,
                ExpectedOutput = "Floor 1: 3 7\nFloor 2: 1 2 4\nFloor 3: 9",
                MustContain = ["int[][]", "].Length"],
                MustNotContain = ["3 7", "1 2 4"],
                Hint = "Write \"Floor\" and the number first, then a space and each number with Write, then end the line with WriteLine.",
                Solution = """
                    int[][] floors = [[3, 7], [1, 2, 4], [9]];
                    for (int f = 0; f < floors.Length; f++)
                    {
                        Console.Write($"Floor {f + 1}:");
                        for (int r = 0; r < floors[f].Length; r++)
                        {
                            Console.Write($" {floors[f][r]}");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: slots first",
                Prompt = """
                    Without looking back, write a program that makes `int[][] drops = new int[3][];`, then puts `[5, 10]` in slot 0, `[20]` in slot 1 and an empty array in slot 2. Print how many drops each enemy has with a for loop:

                    ```text
                    Enemy 1 drop count: 2
                    Enemy 2 drop count: 1
                    Enemy 3 drop count: 0
                    ```
                    """,
                ExpectedOutput = "Enemy 1 drop count: 2\nEnemy 2 drop count: 1\nEnemy 3 drop count: 0",
                MustContain = ["new int[3][]"],
                MustNotContain = ["count: 2"],
                Hint = "Each slot is null until you assign an array to it, such as drops[2] = []; Then drops[i].Length is each one's count.",
                Solution = """
                    int[][] drops = new int[3][];
                    drops[0] = [5, 10];
                    drops[1] = [20];
                    drops[2] = [];

                    for (int i = 0; i < drops.Length; i++)
                    {
                        Console.WriteLine($"Enemy {i + 1} drop count: {drops[i].Length}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The best room on each floor",
                Prompt = """
                    Write a method `int Best(int[] values)` that gives back the biggest element of an array. Then call it on each floor of this tower:

                    ```
                    int[][] floors =
                    [
                        [10, 0, 25],
                        [40, 15],
                        [5, 5, 5, 60],
                    ];
                    ```

                    It should print:

                    ```text
                    Best room on floor 1: 25
                    Best room on floor 2: 40
                    Best room on floor 3: 60
                    ```
                    """,
                ExpectedOutput = "Best room on floor 1: 25\nBest room on floor 2: 40\nBest room on floor 3: 60",
                MustContain = ["int Best(int[] "],
                MustNotContain = ["floor 1: 25"],
                Hint = "floors[f] is an ordinary int[], so it can be the argument: Best(floors[f]). Inside Best, keep the biggest so far, as in lesson 1.8.6.",
                Solution = """
                    int[][] floors =
                    [
                        [10, 0, 25],
                        [40, 15],
                        [5, 5, 5, 60],
                    ];

                    for (int f = 0; f < floors.Length; f++)
                    {
                        Console.WriteLine($"Best room on floor {f + 1}: {Best(floors[f])}");
                    }

                    int Best(int[] values)
                    {
                        int best = values[0];
                        foreach (int value in values)
                        {
                            if (value > best)
                            {
                                best = value;
                            }
                        }
                        return best;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Build another floor",
                Prompt = """
                    Add one line, after the tower is made, that builds a new top floor holding 70 and 30. Make a new outer array with a spread of `floors`, then the new floor written as a collection expression of its own. It should print:

                    ```text
                    Floors: 3
                    Top floor: 70, 30
                    ```
                    """,
                StarterCode = """
                    int[][] floors =
                    [
                        [10, 0, 25],
                        [40, 15],
                    ];

                    string top = string.Join(", ", floors[^1]);
                    Console.WriteLine($"Floors: {floors.Length}");
                    Console.WriteLine($"Top floor: {top}");
                    """,
                ExpectedOutput = "Floors: 3\nTop floor: 70, 30",
                MustContain = [".."],
                MustNotContain = ["[70, 30],"],
                Hint = "The elements of floors are int arrays, so the new element is one too: floors = [.. floors, [70, 30]];",
                Solution = """
                    int[][] floors =
                    [
                        [10, 0, 25],
                        [40, 15],
                    ];
                    floors = [.. floors, [70, 30]];

                    string top = string.Join(", ", floors[^1]);
                    Console.WriteLine($"Floors: {floors.Length}");
                    Console.WriteLine($"Top floor: {top}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Find a seat",
                Prompt = """
                    The inn's tables each seat a different number of guests. Write a method `void FindGuest(string[][] seating, string name)` that searches each table with Array.IndexOf and prints where the guest sits, counting tables and seats from 1, or that they aren't there. Call it for Wren, Tam and Ayla with these tables:

                    ```
                    string[][] tables =
                    [
                        ["Bram", "Cole"],
                        ["Dara", "Wren", "Eli"],
                        ["Tam"],
                    ];
                    ```

                    ```text
                    Wren sits at table 2, seat 2.
                    Tam sits at table 3, seat 1.
                    Ayla isn't here.
                    ```
                    """,
                ExpectedOutput = "Wren sits at table 2, seat 2.\nTam sits at table 3, seat 1.\nAyla isn't here.",
                MustContain = ["string[][] ", "Array.IndexOf("],
                MustNotContain = ["table 2, seat 2"],
                Hint = "Loop over the tables. Array.IndexOf(seating[t], name) gives the seat, or -1. Once the guest is found, print and return; after the loop, they weren't found.",
                Solution = """
                    string[][] tables =
                    [
                        ["Bram", "Cole"],
                        ["Dara", "Wren", "Eli"],
                        ["Tam"],
                    ];

                    FindGuest(tables, "Wren");
                    FindGuest(tables, "Tam");
                    FindGuest(tables, "Ayla");

                    void FindGuest(string[][] seating, string name)
                    {
                        for (int t = 0; t < seating.Length; t++)
                        {
                            int seat = Array.IndexOf(seating[t], name);
                            if (seat != -1)
                            {
                                Console.WriteLine($"{name} sits at table {t + 1}, seat {seat + 1}.");
                                return;
                            }
                        }
                        Console.WriteLine($"{name} isn't here.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.4.e9",
                Tier = ExerciseTier.Challenge,
                Title = "The loot table",
                Prompt = """
                    Write a program with these enemies and what each one drops. Print each enemy's drops on one line, or `nothing` when its array is empty. Then find the enemy with the most drops and print it, with the count in brackets:

                    ```
                    string[] enemies = ["Wolf", "Bandit", "Slime", "Troll"];
                    string[][] loot =
                    [
                        ["pelt", "fang"],
                        ["dagger", "coin pouch", "map scrap"],
                        [],
                        ["club", "hide", "tooth", "gold tooth"],
                    ];
                    ```

                    ```text
                    Wolf: pelt, fang
                    Bandit: dagger, coin pouch, map scrap
                    Slime: nothing
                    Troll: club, hide, tooth, gold tooth
                    Most drops: Troll (4)
                    ```
                    """,
                ExpectedOutput = "Wolf: pelt, fang\nBandit: dagger, coin pouch, map scrap\nSlime: nothing\nTroll: club, hide, tooth, gold tooth\nMost drops: Troll (4)",
                MustContain = ["string[][]"],
                MustNotContain = ["Troll (4)", "Slime: nothing"],
                Hint = "loot[i] lines up with enemies[i]. For the most, keep the index of the longest inner array so far, comparing loot[i].Length with loot[most].Length.",
                Solution = """
                    string[] enemies = ["Wolf", "Bandit", "Slime", "Troll"];
                    string[][] loot =
                    [
                        ["pelt", "fang"],
                        ["dagger", "coin pouch", "map scrap"],
                        [],
                        ["club", "hide", "tooth", "gold tooth"],
                    ];

                    for (int i = 0; i < enemies.Length; i++)
                    {
                        if (loot[i].Length == 0)
                        {
                            Console.WriteLine($"{enemies[i]}: nothing");
                        }
                        else
                        {
                            string drops = string.Join(", ", loot[i]);
                            Console.WriteLine($"{enemies[i]}: {drops}");
                        }
                    }

                    int most = 0;
                    for (int i = 1; i < loot.Length; i++)
                    {
                        if (loot[i].Length > loot[most].Length)
                        {
                            most = i;
                        }
                    }
                    Console.WriteLine($"Most drops: {enemies[most]} ({loot[most].Length})");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.4.d1",
                Prompt = "This program should print `6`, but the compiler stops with **CS0178**: `Invalid rank specifier: expected ',' or ']'`. Fix it.",
                BrokenCode = """
                    int[][] floors = new int[2][3];
                    floors[0] = [1, 2, 3];
                    floors[1] = [4, 5, 6];
                    Console.WriteLine(floors[1][2]);
                    """,
                ExpectedOutput = "6",
                Hint = "When you make a jagged array with new, only the outer size goes in the brackets. Each inner array gets its size when it's made.",
                Solution = """
                    int[][] floors = new int[2][];
                    floors[0] = [1, 2, 3];
                    floors[1] = [4, 5, 6];
                    Console.WriteLine(floors[1][2]);
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.4.d2",
                Prompt = "This program should add up all the gold in the tower and print `Gold: 90`, but it stops with an IndexOutOfRangeException. Fix it.",
                BrokenCode = """
                    int[][] floors =
                    [
                        [10, 0, 25],
                        [40, 15],
                    ];

                    int total = 0;
                    for (int f = 0; f < floors.Length; f++)
                    {
                        for (int r = 0; r < floors[0].Length; r++)
                        {
                            total += floors[f][r];
                        }
                    }
                    Console.WriteLine($"Gold: {total}");
                    """,
                ExpectedOutput = "Gold: 90",
                Hint = "The inner loop runs to the length of the first floor every time. The second floor is shorter.",
                Solution = """
                    int[][] floors =
                    [
                        [10, 0, 25],
                        [40, 15],
                    ];

                    int total = 0;
                    for (int f = 0; f < floors.Length; f++)
                    {
                        for (int r = 0; r < floors[f].Length; r++)
                        {
                            total += floors[f][r];
                        }
                    }
                    Console.WriteLine($"Gold: {total}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a jagged array?",
                null,
                ["An array whose elements are arrays, which can each be a different length", "A grid where every row is the same length", "An array with a gap in the middle", "An array that has been sorted"],
                0,
                "Jagged arrays hold arrays. Their rows can be different lengths, which gives them their ragged, jagged edge."),
            new QuizQuestion(
                "What is a[1][2]?",
                "int[][] a = [[1, 2], [3, 4, 5]];",
                ["5", "4", "2", "Nothing: it stops the program"],
                0,
                "a[1] is the second inner array, [3, 4, 5], and element 2 of that is 5."),
            new QuizQuestion(
                "After int[][] rows = new int[4][];, what is in rows[0]?",
                null,
                ["null, because no inner array has been made yet", "An empty array", "0", "An array of 4 zeros"],
                0,
                "new int[4][] makes the outer array only. Each slot is null until you put an inner array in it."),
            new QuizQuestion(
                "Which reads element 2 of inner array 1?",
                null,
                ["rows[1][2]", "rows[1, 2]", "rows[2][1]", "rows[1.2]"],
                0,
                "The first brackets pick the inner array and the second pick the element in it. rows[1, 2] is how a grid is read: CS0022 on a jagged array."),
            new QuizQuestion(
                "When is a jagged array a better fit than a grid?",
                null,
                ["When the rows have different lengths", "When every row is the same length", "When there are exactly two rows", "Never: a grid is always better"],
                0,
                "A grid's rows must all be the same length. A jagged array lets each row be exactly as long as it needs to be."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.4.c1", "What is an int[][]?", "A jagged array: an array whose elements are int arrays, which can each be a different length."),
            new RecapCard("1.15.4.c2", "How do you read element j of inner array i?", "a[i][j]. The first brackets pick the inner array, and the second pick the element."),
            new RecapCard("1.15.4.c3", "What does new int[3][] make?", "The outer array only, with 3 slots. Each slot is null until you put an inner array in it."),
            new RecapCard("1.15.4.c4", "In a loop over a jagged array, how far does the inner loop go?", "To the length of that inner array, a[i].Length, not the first one's length."),
        ],
    };

    private static LessonContent CopyingArraysAndReferences() => new()
    {
        LessonId = "1.15.5",
        Concept = """
            An array variable doesn't hold the elements themselves. It holds a **reference**: where the array is in memory. Lesson 1.8.1 compared it to a cloakroom ticket, and lesson 1.8.7 showed that a method gets the same array, not a copy. This lesson shows what that means whenever you copy an array.

            Why it matters: a game keeps a copy of the party's health before a risky fight, to show what the fight cost, or a copy of a map so a level can start again. Copy it the wrong way, and the "copy" changes along with the original.

            **Copying the variable copies the reference:**

            ```
            int[] hp = [30, 45, 12];
            int[] backup = hp;
            hp[0] = 0;
            Console.WriteLine(backup[0]);
            ```

            ```text
            0
            ```

            `int[] backup = hp;` doesn't make a second array. It makes a second variable holding the same reference: one array with two names. Changing an element through either name changes that one array, so `backup[0]` is 0 too. An int is different: after `int b = a;`, `b` has its own copy of the number, and changing `a` leaves `b` alone.

            Think of a chest in the inn's storeroom, with your variable as a key to it. `backup = hp` cuts a second key to the same chest; it doesn't build a second chest. Take a potion out with one key, and the chest is one potion lighter, whichever key opens it next. To have two chests, you have to build a new one and copy the contents across.

            **Making a real copy.** Make a new array that holds the same elements:

            ```
            int[] backup = [.. hp];
            ```

            The spread from lesson 1.15.1 makes a new array and copies each element in, so now `hp[0] = 0;` leaves `backup` alone. A range of everything, `hp[..]`, makes a copy too. You'll also meet `hp.Clone()`. Clone gives the copy back as an `object`, so it needs a cast, from lesson 1.11.4: `(int[])hp.Clone()`. Clone is how you copy a grid, too, where spreads and ranges don't work: `(char[,])map.Clone()`.

            **Methods and references.** A method is handed a copy of the reference, so it can change your array's elements. But if it puts a whole new array into its parameter, only its own copy of the reference changes, and your variable still holds the old array. To let a method swap your array for a new one, pass it with `ref`, from lesson 1.13.3:

            ```
            void AddItem(ref string[] bag, string item)
            {
                bag = [.. bag, item];
            }
            ```

            **== compares references.** For two arrays, `a == b` is true only when they're the same array. Two separate arrays holding the same values aren't `==`. To compare what's inside, check the lengths, then each pair of elements, with a loop. Strings are different: `==` compares their text, as it has since unit 1.4.

            **Shallow and deep.** A copy made with a spread, a range or Clone copies the elements just as they are. That's a **shallow copy**. For an int array the elements are numbers, so the copy is completely separate. But the elements of a jagged array are references to its inner arrays, so a shallow copy shares the inner arrays with the original: change `copy[0][0]`, and `original[0][0]` changes too. A **deep copy** copies each inner array as well:

            ```
            int[][] deep = new int[floors.Length][];
            for (int i = 0; i < floors.Length; i++)
            {
                deep[i] = [.. floors[i]];
            }
            ```

            **The rules:**

            1. `b = a` copies the reference: one array, two names.
            2. `[.. a]`, `a[..]` and Clone make a new array with the same elements.
            3. `==` on two arrays asks "the same array?", not "the same values?".
            4. A shallow copy of a jagged array shares its inner arrays; a deep copy copies them too.

            **Common mistakes:**

            - A backup made with `=`, which changes along with the original.
            - `int[] copy = hp.Clone();` is **CS0266**, Cannot implicitly convert type 'object' to 'int[]'. An explicit conversion exists (are you missing a cast?). Add the cast: `(int[])hp.Clone()`.
            - Expecting `==` to compare the elements of two arrays.
            - Expecting a method to swap your array for a new one without `ref`.
            """,
        UnderTheHood = """
            **Small variables, big arrays.** However long an array is, its variable only holds a reference: a small, fixed-size note of where the array lives. That's why `backup = hp`, and passing an array to a method, cost almost nothing, whether the array holds three elements or three million. Only the reference is copied.

            **Where old arrays go.** When nothing refers to an array any more, such as the old bag after `bag = [.. bag, "map"]`, nothing can ever reach it again. From time to time, a part of the system called the garbage collector finds arrays like that and reuses their memory. In everyday C#, you never free memory yourself.

            **Value types and reference types.** Types such as int, double, bool and char, whose variables hold the value itself, are called value types. Arrays are reference types, and so are strings and the classes you'll write in Part 2. Unit 2.11 looks at the difference in depth.

            **Why strings never surprise you.** A string variable holds a reference too, but strings are immutable (lesson 1.9.6): nothing can change a string once it's made. So two variables sharing one string can never see it change, and a shallow copy of a string array is as safe as a deep one.

            **Why == checks references.** Asking "is this the same array?" is one quick comparison, however long the arrays are. Comparing contents means visiting every element, so C# makes you ask for that yourself. Unit 2.15 shows how a type chooses what == means, which is how strings get to compare their text.
            """,
        Words =
        [
            new GlossaryWord("deep copy", "A copy that also copies everything inside, such as each inner array of a jagged array, so it shares nothing with the original."),
        ],
        Examples =
        [
            new WorkedExample(
                "Two keys, one chest",
                """
                int[] potions = [3, 1, 2];
                int[] sameChest = potions;
                int[] newChest = [.. potions];

                potions[0] = 0;

                Console.WriteLine($"potions[0]: {potions[0]}");
                Console.WriteLine($"sameChest[0]: {sameChest[0]}");
                Console.WriteLine($"newChest[0]: {newChest[0]}");
                Console.WriteLine(potions == sameChest);
                Console.WriteLine(potions == newChest);
                """,
                """
                This prints:

                ```text
                potions[0]: 0
                sameChest[0]: 0
                newChest[0]: 3
                True
                False
                ```

                `sameChest` is a second name for the same array, so the change made through `potions` shows up through it too. `newChest` is a new array, made with a spread before the change, so it still has 3.

                The last two lines ask whether two variables refer to the same array. `potions` and `sameChest` do. `potions` and `newChest` don't, even though they started with the same values.

                **Try this:** add `sameChest[1] = 9;` after line 5, and print `potions[1]`. It works in both directions.
                """),
            new WorkedExample(
                "Swapping the bag",
                """
                string[] bag = ["rope"];

                TryToAdd(bag, "map");
                Console.WriteLine($"After TryToAdd: {bag.Length}");

                Add(ref bag, "map");
                Console.WriteLine($"After Add: {bag.Length}");

                void TryToAdd(string[] items, string item)
                {
                    items = [.. items, item];
                }

                void Add(ref string[] items, string item)
                {
                    items = [.. items, item];
                }
                """,
                """
                This prints `After TryToAdd: 1`, then `After Add: 2`.

                TryToAdd is handed a copy of the reference. It makes a new, longer array and puts it in `items`, its own copy, so `bag` still holds the old array of one.

                Add takes its parameter with `ref`, so `items` is the caller's variable itself. Putting the new array in `items` puts it in `bag`.

                **Try this:** change TryToAdd so it sets `items[0] = "chalk";` instead, and print `bag[0]`. Changing an element does reach the caller's array, with or without ref.
                """),
            new WorkedExample(
                "Shallow and deep",
                """
                int[][] floors =
                [
                    [10, 20],
                    [30],
                ];

                int[][] shallow = [.. floors];
                int[][] deep = new int[floors.Length][];
                for (int i = 0; i < floors.Length; i++)
                {
                    deep[i] = [.. floors[i]];
                }

                floors[0][0] = 99;

                Console.WriteLine($"shallow[0][0]: {shallow[0][0]}");
                Console.WriteLine($"deep[0][0]: {deep[0][0]}");
                """,
                """
                This prints `shallow[0][0]: 99`, then `deep[0][0]: 10`.

                `shallow` is a new outer array, but its elements are the same references as in `floors`: both outer arrays point to the same two inner arrays. Changing `floors[0][0]` changes an inner array they share.

                `deep` copies each inner array with its own spread, so it shares nothing, and keeps the 10.

                **Try this:** after the change, set `shallow[1] = [5];` and print `floors[1][0]`. Swapping a whole slot in the shallow copy doesn't touch `floors`: only the inner arrays are shared.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] a = [1, 2, 3];
                int[] b = a;
                b[1] = 50;
                Console.WriteLine(a[1]);
                """,
                "What does this print?",
                ["50", "2", "1", "Nothing: it doesn't compile"],
                0,
                "b = a copies the reference, so a and b are two names for one array. Changing b[1] changes a[1]."),
            new PredictQuestion(
                """
                int[] a = [1, 2, 3];
                int[] b = [.. a];
                b[1] = 50;
                Console.WriteLine(a[1]);
                """,
                "What does this print?",
                ["2", "50", "1", "3"],
                0,
                "The spread makes a new array with copies of the elements, so changing b leaves a alone."),
            new PredictQuestion(
                """
                int[] a = [5, 5];
                int[] b = [5, 5];
                Console.WriteLine(a == b);
                """,
                "What does this print?",
                ["False", "True", "Nothing: it doesn't compile", "5"],
                0,
                "== on two arrays asks whether they're the same array. These are two separate arrays that happen to hold the same values."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A real backup",
                Prompt = """
                    The backup in this program changes along with the health it's meant to save. Change the second line so `backup` is a real copy, and it prints:

                    ```text
                    Now: 0, 0, 12
                    Backup: 30, 45, 12
                    ```
                    """,
                StarterCode = """
                    int[] hp = [30, 45, 12];
                    int[] backup = hp;

                    hp[0] = 0;
                    hp[1] = 0;

                    Console.WriteLine($"Now: {hp[0]}, {hp[1]}, {hp[2]}");
                    Console.WriteLine($"Backup: {backup[0]}, {backup[1]}, {backup[2]}");
                    """,
                ExpectedOutput = "Now: 0, 0, 12\nBackup: 30, 45, 12",
                MustNotContain = ["backup = [30"],
                Hint = "backup = hp copies the reference. A spread makes a new array with the same elements: [.. hp].",
                Solution = """
                    int[] hp = [30, 45, 12];
                    int[] backup = [.. hp];

                    hp[0] = 0;
                    hp[1] = 0;

                    Console.WriteLine($"Now: {hp[0]}, {hp[1]}, {hp[2]}");
                    Console.WriteLine($"Backup: {backup[0]}, {backup[1]}, {backup[2]}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Two names, one party",
                Prompt = """
                    Write a program with `string[] party = ["Ayla", "Bram"];`. Make `alias` with `string[] alias = party;` and `copy` with a spread. Then change `party[0]` to `"Wren"` and print the first element of `alias` and of `copy`:

                    ```text
                    alias: Wren
                    copy: Ayla
                    ```
                    """,
                ExpectedOutput = "alias: Wren\ncopy: Ayla",
                MustContain = ["= party;", ".."],
                MustNotContain = ["alias: Wren", "copy: Ayla"],
                Hint = "alias shares party's array, so it sees the change. copy is a new array made before the change, so it doesn't.",
                Solution = """
                    string[] party = ["Ayla", "Bram"];
                    string[] alias = party;
                    string[] copy = [.. party];

                    party[0] = "Wren";

                    Console.WriteLine($"alias: {alias[0]}");
                    Console.WriteLine($"copy: {copy[0]}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The same array?",
                Prompt = """
                    Write a program with `int[] a = [1, 2];`, `int[] b = a;` and `int[] c = [1, 2];`. Print `a == b`, then `a == c`, and see which pair is the same array:

                    ```text
                    True
                    False
                    ```
                    """,
                ExpectedOutput = "True\nFalse",
                MustContain = ["=="],
                MustNotContain = ["True", "False"],
                Hint = "Console.WriteLine(a == b); prints the bool that == gives back.",
                Solution = """
                    int[] a = [1, 2];
                    int[] b = a;
                    int[] c = [1, 2];
                    Console.WriteLine(a == b);
                    Console.WriteLine(a == c);
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Save it with a range",
                Prompt = """
                    Write a program with `int[] gold = [10, 20, 30];`. Save a copy in `saved` with a range of everything, `gold[..]`, then set `gold[2]` to 0, and print both:

                    ```text
                    gold: 10, 20, 0
                    saved: 10, 20, 30
                    ```
                    """,
                ExpectedOutput = "gold: 10, 20, 0\nsaved: 10, 20, 30",
                MustContain = ["[..]"],
                MustNotContain = ["saved: 10"],
                Hint = "A range always makes a new array, even a range of everything. Print each with string.Join.",
                Solution = """
                    int[] gold = [10, 20, 30];
                    int[] saved = gold[..];

                    gold[2] = 0;

                    Console.WriteLine("gold: " + string.Join(", ", gold));
                    Console.WriteLine("saved: " + string.Join(", ", saved));
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Compare the contents",
                Prompt = """
                    == can't tell you whether two arrays hold the same values, so write a method that can: `bool SameValues(int[] a, int[] b)`. It gives back false if the lengths differ, or if any pair of elements differs, and true otherwise. Test it with these arrays:

                    ```
                    int[] mine = [3, 1, 2];
                    int[] yours = [3, 1, 2];
                    int[] theirs = [3, 2, 1];
                    ```

                    ```text
                    mine == yours: False
                    Same values: True
                    Same values: False
                    ```

                    The first line prints `mine == yours`, and the next two call SameValues for mine and yours, then mine and theirs.
                    """,
                ExpectedOutput = "mine == yours: False\nSame values: True\nSame values: False",
                MustContain = ["bool SameValues(int[] "],
                MustNotContain = ["Same values: True", "yours: False"],
                Hint = "Return false as soon as something differs: first the lengths, then each a[i] against b[i] in a loop. If the loop finishes, return true.",
                Solution = """
                    int[] mine = [3, 1, 2];
                    int[] yours = [3, 1, 2];
                    int[] theirs = [3, 2, 1];

                    Console.WriteLine($"mine == yours: {mine == yours}");
                    Console.WriteLine($"Same values: {SameValues(mine, yours)}");
                    Console.WriteLine($"Same values: {SameValues(mine, theirs)}");

                    bool SameValues(int[] a, int[] b)
                    {
                        if (a.Length != b.Length)
                        {
                            return false;
                        }

                        for (int i = 0; i < a.Length; i++)
                        {
                            if (a[i] != b[i])
                            {
                                return false;
                            }
                        }
                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Add with ref",
                Prompt = "AddItem makes a longer array, but the bag never gets it, so this prints `rope`. Change AddItem and both calls to use `ref`, so it prints `rope, map, torch`.",
                StarterCode = """
                    string[] bag = ["rope"];
                    AddItem(bag, "map");
                    AddItem(bag, "torch");
                    Console.WriteLine(string.Join(", ", bag));

                    void AddItem(string[] items, string item)
                    {
                        items = [.. items, item];
                    }
                    """,
                ExpectedOutput = "rope, map, torch",
                MustContain = ["ref string[] "],
                Hint = "ref goes before the parameter's type, ref string[] items, and before the argument in each call, ref bag.",
                Solution = """
                    string[] bag = ["rope"];
                    AddItem(ref bag, "map");
                    AddItem(ref bag, "torch");
                    Console.WriteLine(string.Join(", ", bag));

                    void AddItem(ref string[] items, string item)
                    {
                        items = [.. items, item];
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a deep copy",
                Prompt = """
                    Without looking back, write a program with `int[][] floors = [[10, 20], [30, 40]];` that makes a deep copy of it, called `copy`, with a for loop. Then set `floors[1][0]` to 0, and print:

                    ```text
                    Original: 0
                    Copy: 30
                    ```
                    """,
                ExpectedOutput = "Original: 0\nCopy: 30",
                MustContain = ["for (", ".."],
                MustNotContain = ["Copy: 30", "Original: 0"],
                Hint = "Make the outer array with new int[floors.Length][], then fill each slot with a spread of that inner array. A spread of floors itself would share the inner arrays.",
                Solution = """
                    int[][] floors = [[10, 20], [30, 40]];
                    int[][] copy = new int[floors.Length][];
                    for (int i = 0; i < floors.Length; i++)
                    {
                        copy[i] = [.. floors[i]];
                    }

                    floors[1][0] = 0;

                    Console.WriteLine($"Original: {floors[1][0]}");
                    Console.WriteLine($"Copy: {copy[1][0]}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e8",
                Tier = ExerciseTier.Stretch,
                Title = "Copy a grid",
                Prompt = """
                    Write a program with this map. Keep a copy of it called `start`, made with Clone and a cast. Then move the hero one square east, by setting row 1, column 1 to `.` and row 1, column 2 to `@`, and print row 1 of each:

                    ```
                    char[,] map =
                    {
                        { '#', '#', '#' },
                        { '#', '@', '.' },
                    };
                    ```

                    ```text
                    At the start: #@.
                    Now: #.@
                    ```
                    """,
                ExpectedOutput = "At the start: #@.\nNow: #.@",
                MustContain = [".Clone()", "(char[,])"],
                MustNotContain = ["#@.", "#.@"],
                Hint = "char[,] start = (char[,])map.Clone(); Print a row by putting its three squares one after another in $\"...\".",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#' },
                        { '#', '@', '.' },
                    };
                    char[,] start = (char[,])map.Clone();

                    map[1, 1] = '.';
                    map[1, 2] = '@';

                    Console.WriteLine($"At the start: {start[1, 0]}{start[1, 1]}{start[1, 2]}");
                    Console.WriteLine($"Now: {map[1, 0]}{map[1, 1]}{map[1, 2]}");
                    """,
            },
            new Exercise
            {
                Id = "1.15.5.e9",
                Tier = ExerciseTier.Challenge,
                Title = "Undo the fight",
                Prompt = """
                    Write a program that saves the party's health before a fight, then undoes it. Start with:

                    ```
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] health = [120, 95, 80];
                    int[] hits = [30, 0, 45];
                    ```

                    Copy `health` into `before`. Write `void TakeHits(int[] party, int[] damage)`, which takes each hit from the matching hero's health, and call it with `health` and `hits`. Print each hero's health before and after, then undo the fight by putting a copy of `before` back into `health`, and print the party's total:

                    ```text
                    Ayla: 120 -> 90
                    Bram: 95 -> 95
                    Cole: 80 -> 35
                    Undo!
                    Party health: 295
                    ```
                    """,
                ExpectedOutput = "Ayla: 120 -> 90\nBram: 95 -> 95\nCole: 80 -> 35\nUndo!\nParty health: 295",
                MustContain = ["void TakeHits(int[] "],
                MustNotContain = ["295"],
                Hint = "TakeHits changes the caller's array, so before must be a real copy, made with a spread before the fight. If you copy it with =, it changes too.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] health = [120, 95, 80];
                    int[] hits = [30, 0, 45];

                    int[] before = [.. health];
                    TakeHits(health, hits);

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]}: {before[i]} -> {health[i]}");
                    }

                    Console.WriteLine("Undo!");
                    health = [.. before];
                    int total = 0;
                    foreach (int hp in health)
                    {
                        total += hp;
                    }
                    Console.WriteLine($"Party health: {total}");

                    void TakeHits(int[] party, int[] damage)
                    {
                        for (int i = 0; i < party.Length; i++)
                        {
                            party[i] -= damage[i];
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.15.5.d1",
                Prompt = "This program should print how much gold was spent, `Spent: 30`, but it prints `Spent: 0`. The saved amount changes along with the gold. Fix it.",
                BrokenCode = """
                    int[] gold = [50, 20];
                    int[] savedGold = gold;
                    gold[0] -= 30;
                    Console.WriteLine($"Spent: {savedGold[0] - gold[0]}");
                    """,
                ExpectedOutput = "Spent: 30",
                Hint = "savedGold = gold copies the reference, so they're one array. Make savedGold a new array with the same elements.",
                Solution = """
                    int[] gold = [50, 20];
                    int[] savedGold = [.. gold];
                    gold[0] -= 30;
                    Console.WriteLine($"Spent: {savedGold[0] - gold[0]}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.5.d2",
                Prompt = "This program should print `14`, the strength saved before it changed, but the compiler stops with **CS0266**: `Cannot implicitly convert type 'object' to 'int[]'. An explicit conversion exists (are you missing a cast?)`. Fix it.",
                BrokenCode = """
                    int[] stats = [14, 12, 9];
                    int[] saved = stats.Clone();
                    stats[0] = 1;
                    Console.WriteLine(saved[0]);
                    """,
                ExpectedOutput = "14",
                Hint = "Clone gives the copy back as an object. A cast, with the type in brackets in front, says it's really an int[].",
                Solution = """
                    int[] stats = [14, 12, 9];
                    int[] saved = (int[])stats.Clone();
                    stats[0] = 1;
                    Console.WriteLine(saved[0]);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "After int[] b = a;, how many arrays are there?",
                null,
                ["One, with two names", "Two, holding the same values", "None, until one of them is changed", "Two, but b is empty"],
                0,
                "= copies the reference, not the array, so a and b refer to the same one array."),
            new QuizQuestion(
                "Which line makes a separate copy of the array hp?",
                null,
                ["int[] copy = [.. hp];", "int[] copy = hp;", "int copy = hp[0];", "int[] copy = [hp];"],
                0,
                "A spread makes a new array with the same elements. = only copies the reference, and [hp] doesn't compile, because hp isn't an int."),
            new QuizQuestion(
                "What does this print?",
                "int[] a = [1];\nint[] b = [1];\nConsole.WriteLine(a == b);",
                ["False", "True", "1", "Nothing: it doesn't compile"],
                0,
                "== on arrays asks whether they're the same array. a and b are two separate arrays, so it's False."),
            new QuizQuestion(
                "What is a shallow copy of a jagged array?",
                null,
                ["A new outer array that shares its inner arrays with the original", "A copy of only the first inner array", "A copy where every inner array is copied too", "The same array under a new name"],
                0,
                "A shallow copy copies the elements as they are, and a jagged array's elements are references to inner arrays. A deep copy copies the inner arrays too."),
            new QuizQuestion(
                "A method sets its parameter to a new array: items = [.. items, x];. Why doesn't the caller's variable change?",
                null,
                ["The method only changed its own copy of the reference; ref would change the caller's variable", "Spreads don't work inside methods", "Arrays can't be passed to methods", "It does change straight away"],
                0,
                "The parameter holds a copy of the caller's reference. Pointing it at a new array leaves the caller's variable alone, unless the parameter is ref."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.5.c1", "What does int[] b = a; copy?", "The reference: a and b become two names for one array."),
            new RecapCard("1.15.5.c2", "How do you copy an array's elements into a new array?", "int[] copy = [.. original]; or original[..]. For a grid, use (type[,])grid.Clone()."),
            new RecapCard("1.15.5.c3", "What does == mean for two arrays?", "\"Are these the same array?\" Two arrays holding equal values are not ==."),
            new RecapCard("1.15.5.c4", "What's the difference between a shallow and a deep copy of a jagged array?", "A shallow copy shares the inner arrays with the original; a deep copy copies each inner array too."),
        ],
    };

    private static LessonContent DungeonMapProject() => new()
    {
        LessonId = "1.15.6",
        Concept = """
            Time to put the whole unit to work. In this project you'll build the Sunken Vault: a small dungeon, drawn from rows of text, that the player explores one square at a time, with walls to bump into, gold to find and stairs down to the next level.

            **What you'll build.** The vault is a grid of characters: `#` for a wall, `.` for floor, `@` for the hero, `$` for gold and `>` for the stairs. The program draws the map, says how much gold there is to find, then reads commands until the player quits or finds the stairs:

            - `n`, `e`, `s` and `w` move the hero one square north, east, south or west. A wall blocks the way, and gold is picked up.
            - `map` draws the map again, with the hero where they are now.
            - `reset` puts the vault back the way it was at the start.
            - Anything else gets `You can't do that here.`

            At the end, the program reports the steps taken, the gold found, the path and the last step.

            **A sample run.** If you type `w`, `s`, `e`, `reset`, `s`, `e`, `e`, `e`, `e`, `map`, `jump` and then `n`, the program prints:

            ```text
            THE SUNKEN VAULT
            #######
            #@.#.>#
            #$...$#
            #######
            Gold to find: 2
            Command?
            A wall blocks the way.
            Command?
            You pick up a gold coin.
            Command?
            Command?
            The vault is as you found it.
            Command?
            You pick up a gold coin.
            Command?
            Command?
            Command?
            Command?
            You pick up a gold coin.
            Command?
            #######
            #..#.>#
            #....@#
            #######
            Command?
            You can't do that here.
            Command?
            You find the stairs down!
            Steps taken: 6
            Gold: 2 of 2
            Your path: s, e, e, e, e, n
            Last step: n
            ```

            **The plan.** You'll build it in eight steps, running it after each one:

            1. Turn the rows of text into a `char[,]` grid, and draw it with nested loops.
            2. Move the work into methods: MakeMap, Draw, and Count for the gold.
            3. Add the command loop, with `map`, `quit` and a reply for anything else.
            4. Find the hero with a method that has out parameters, and move them with `n`, `e`, `s` and `w`.
            5. Stop at walls, and pick up gold.
            6. Keep the path with a spread, and report it at the end, with the last step from `^1`.
            7. End the run at the stairs.
            8. Add `reset`, with a copy of the starting map made by Clone.

            Every step uses something from this unit or earlier, and nothing new. If a step goes wrong, the lesson it comes from is the place to look.
            """,
        UnderTheHood = """
            This project is built the way programmers build real programs: the smallest piece that runs, then one change at a time, running it after every change.

            **Data first, then a way to see it.** The map comes before anything else, because every other part reads it, and the drawing comes straight after, so you can see that the data is right. From then on, `map` is your window into the program: whenever a move seems wrong, draw the map and look.

            **Text in, grid out.** A map written as rows of text is far easier to read and change than braces full of characters in single quotes. MakeMap turns the rows into a grid once, at the start, and from then on the program only uses the grid, where any square can change.

            **A border of walls.** Every edge of the vault is a wall, so a move from any floor square lands on a real square of the grid, and no move can ever step outside it. That's why the moves need no bounds checks. A map without a full border would need one before every step.

            **Test the bad answers too.** The checks walk into a wall, type a command that doesn't exist, and quit before reaching the stairs, as well as playing well. A program that only works when the player does everything right isn't finished.

            **Why reset needs a copy.** If `map` and `start` were the same grid, every move would change the start too, and reset would bring back the vault as it is now, not as it was. So `map` starts as a copy, and every reset makes a new copy: the second reset needs a start that the first one's moves never touched.
            """,
        Examples =
        [
            new WorkedExample(
                "The corridor",
                """
                char[] corridor = ['#', '@', '.', '$', '.', '#'];
                int at = 1;
                int coins = 0;
                string[] moves = ["w", "e", "e", "e", "e"];

                foreach (string move in moves)
                {
                    int step = move == "e" ? 1 : -1;
                    char next = corridor[at + step];
                    if (next == '#')
                    {
                        Console.WriteLine("Bump!");
                        continue;
                    }

                    if (next == '$')
                    {
                        coins++;
                    }
                    corridor[at] = '.';
                    at += step;
                    corridor[at] = '@';
                }

                foreach (char square in corridor)
                {
                    Console.Write(square);
                }
                Console.WriteLine();
                Console.WriteLine($"Coins: {coins}");
                """,
                """
                A smaller program with the project's shape: a map, a hero who moves, walls that block and gold to pick up. Here the map is one row, so one index says where the hero is.

                This prints:

                ```text
                Bump!
                Bump!
                #...@#
                Coins: 1
                ```

                The moves come from an array instead of the player, so the run is the same every time. The first move, west, looks at the square before the hero, finds a wall, and goes no further. Each move that works puts `.` where the hero was and `@` where they are now. The last move east finds the other wall.

                **Try this:** change the `.` at index 2 to `$`, and check the coins go up to 2.
                """),
            new WorkedExample(
                "Rest and restore",
                """
                int[] health = [120, 95, 80];
                int[] snapshot = [.. health];

                health[0] -= 40;
                health[2] -= 25;
                Console.WriteLine("After the fight: " + string.Join(", ", health));

                health = [.. snapshot];
                Console.WriteLine("After a rest: " + string.Join(", ", health));

                health[1] -= 10;
                Console.WriteLine("Snapshot still: " + string.Join(", ", snapshot));
                """,
                """
                The idea behind the project's reset, with a party's health instead of a map.

                This prints:

                ```text
                After the fight: 80, 95, 55
                After a rest: 120, 95, 80
                Snapshot still: 120, 95, 80
                ```

                The snapshot is a copy made before the fight, so the fight doesn't change it. The rest puts back a copy of the snapshot, not the snapshot itself, so when the second hero takes another hit, the snapshot is still as it was, ready for the next rest.

                **Try this:** change line 8 to `health = snapshot;` and run it again. Now the hit after the rest changes the snapshot too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] rows = ["#.#", "@.."];
                char[,] map = new char[rows.Length, rows[0].Length];
                Console.WriteLine(map.Length);
                """,
                "What does this print?",
                ["6", "2", "3", "5"],
                0,
                "The grid has a row for each string, 2, and a column for each character of the first string, 3. Its Length counts every square: 6."),
            new PredictQuestion(
                """
                string command = "w";
                int colStep = command switch
                {
                    "w" => -1,
                    "e" => 1,
                    _ => 0,
                };
                Console.WriteLine(4 + colStep);
                """,
                "What does this print?",
                ["3", "5", "4", "-1"],
                0,
                "w matches the first arm, so colStep is -1. One step west of column 4 is column 3."),
            new PredictQuestion(
                """
                char[,] start = { { '@', '.' } };
                char[,] map = start;
                map[0, 0] = '.';
                map[0, 1] = '@';
                Console.WriteLine(start[0, 0]);
                """,
                "What does this print?",
                [".", "@", "Nothing: it doesn't compile", "#"],
                0,
                "map = start copies the reference, so moving the hero on map moves it on start too. That's why the project's reset uses Clone."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.15.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the grid",
                Prompt = """
                    Without looking back, start the vault. Make `string[] rows` holding the four rows of the map:

                    ```
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];
                    ```

                    Make a `char[,] map` with as many rows as `rows` has strings, and as many columns as the first string has characters. Copy each character in with two loops, where `rows[row][col]` is a character of a string. Then print the title and draw the map with two more loops, writing each square with `Console.Write(map[row, col])`:

                    ```text
                    THE SUNKEN VAULT
                    #######
                    #@.#.>#
                    #$...$#
                    #######
                    ```
                    """,
                ExpectedOutput = "THE SUNKEN VAULT\n#######\n#@.#.>#\n#$...$#\n#######",
                MustContain = ["char[,] map", "Console.Write(map["],
                MustNotContain = ["WriteLine(rows", "\"#@.#.>#\");"],
                Hint = "new char[rows.Length, rows[0].Length] makes the grid. In the copying loops, map[row, col] = rows[row][col]; In the drawing loops, Write each square and WriteLine after each row.",
                Solution = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = new char[rows.Length, rows[0].Length];
                    for (int row = 0; row < rows.Length; row++)
                    {
                        for (int col = 0; col < rows[row].Length; col++)
                        {
                            map[row, col] = rows[row][col];
                        }
                    }

                    Console.WriteLine("THE SUNKEN VAULT");
                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(1); col++)
                        {
                            Console.Write(map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: methods for the map",
                Prompt = """
                    Move the work into three methods, at the bottom of the file: `char[,] MakeMap(string[] lines)`, which makes and fills the grid and gives it back; `void Draw(char[,] grid)`, which draws it; and `int Count(char[,] grid, char wanted)`, which counts the squares holding `wanted` with foreach. Use them to make and draw the map, and print the gold to find after it:

                    ```text
                    THE SUNKEN VAULT
                    #######
                    #@.#.>#
                    #$...$#
                    #######
                    Gold to find: 2
                    ```
                    """,
                StarterCode = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = new char[rows.Length, rows[0].Length];
                    for (int row = 0; row < rows.Length; row++)
                    {
                        for (int col = 0; col < rows[row].Length; col++)
                        {
                            map[row, col] = rows[row][col];
                        }
                    }

                    Console.WriteLine("THE SUNKEN VAULT");
                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(1); col++)
                        {
                            Console.Write(map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "THE SUNKEN VAULT\n#######\n#@.#.>#\n#$...$#\n#######\nGold to find: 2",
                MustContain = ["char[,] MakeMap(string[] ", "void Draw(char[,] ", "int Count(char[,] "],
                MustNotContain = ["find: 2"],
                Hint = "MakeMap is step 1's copying code, using lines instead of rows, with return grid; at the end. Draw is the drawing loops with grid in place of map. Count is a foreach over the grid with a count.",
                Solution = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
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
                Id = "1.15.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the command loop",
                Prompt = """
                    Add the command loop after the map. Again and again, print `Command?` and read a command, with `?? "quit"` so the loop ends if the input runs out. `quit` leaves the loop; `map` draws the map again; anything else prints `You can't do that here.`

                    The check types `map`, `jump` and `quit`, so the output should be:

                    ```text
                    THE SUNKEN VAULT
                    #######
                    #@.#.>#
                    #$...$#
                    #######
                    Gold to find: 2
                    Command?
                    #######
                    #@.#.>#
                    #$...$#
                    #######
                    Command?
                    You can't do that here.
                    Command?
                    ```
                    """,
                StarterCode = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }
                    """,
                ExpectedOutput = "THE SUNKEN VAULT\n#######\n#@.#.>#\n#$...$#\n#######\nGold to find: 2\nCommand?\n#######\n#@.#.>#\n#$...$#\n#######\nCommand?\nYou can't do that here.\nCommand?",
                Input = ["map", "jump", "quit"],
                MustContain = ["Console.ReadLine()", "while ("],
                Hint = "while (true), with break for quit and continue after drawing the map. Whatever reaches the end of the loop's body is a command the program doesn't know.",
                Solution = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        Console.WriteLine("You can't do that here.");
                    }

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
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
                Id = "1.15.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: moving the hero",
                Prompt = """
                    Write `void Find(char[,] grid, char wanted, out int row, out int col)`, which searches the grid and fills in where `wanted` is. Call it after counting the gold, with `out int heroRow, out int heroCol`.

                    In the loop, after `map`, work out the move with two switch expressions: `rowStep` is -1 for `n`, 1 for `s` and 0 otherwise; `colStep` is -1 for `w`, 1 for `e` and 0 otherwise. If both are 0, print `You can't do that here.` and go round again. Otherwise, put `.` where the hero is, `@` on the new square, and keep the new position. Don't check for walls yet.

                    The check types `e`, `s`, `map` and `quit`, so the output should be:

                    ```text
                    THE SUNKEN VAULT
                    #######
                    #@.#.>#
                    #$...$#
                    #######
                    Gold to find: 2
                    Command?
                    Command?
                    Command?
                    #######
                    #..#.>#
                    #$@..$#
                    #######
                    Command?
                    ```
                    """,
                StarterCode = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        Console.WriteLine("You can't do that here.");
                    }

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }
                    """,
                ExpectedOutput = "THE SUNKEN VAULT\n#######\n#@.#.>#\n#$...$#\n#######\nGold to find: 2\nCommand?\nCommand?\nCommand?\n#######\n#..#.>#\n#$@..$#\n#######\nCommand?",
                Input = ["e", "s", "map", "quit"],
                MustContain = ["void Find(char[,] ", "out int ", " switch"],
                Hint = "Find sets row and col to -1 first, then searches with two loops. In the loop, the new square is heroRow + rowStep, heroCol + colStep.",
                Solution = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');
                    Find(map, '@', out int heroRow, out int heroCol);

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        int rowStep = command switch
                        {
                            "n" => -1,
                            "s" => 1,
                            _ => 0,
                        };
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (rowStep == 0 && colStep == 0)
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int newRow = heroRow + rowStep;
                        int newCol = heroCol + colStep;
                        map[heroRow, heroCol] = '.';
                        map[newRow, newCol] = '@';
                        heroRow = newRow;
                        heroCol = newCol;
                    }

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    void Find(char[,] grid, char wanted, out int row, out int col)
                    {
                        row = -1;
                        col = -1;
                        for (int r = 0; r < grid.GetLength(0); r++)
                        {
                            for (int c = 0; c < grid.GetLength(1); c++)
                            {
                                if (grid[r, c] == wanted)
                                {
                                    row = r;
                                    col = c;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: walls and gold",
                Prompt = """
                    Before moving, read the square the hero is moving onto into `char tile`. If it's a wall, print `A wall blocks the way.` and go round again without moving. If it's gold, add 1 to `int gold`, which starts at 0, and print `You pick up a gold coin.` before moving. After the loop, print how much gold was found.

                    The check types `w`, `s`, `e` and `quit`, so the output should be:

                    ```text
                    THE SUNKEN VAULT
                    #######
                    #@.#.>#
                    #$...$#
                    #######
                    Gold to find: 2
                    Command?
                    A wall blocks the way.
                    Command?
                    You pick up a gold coin.
                    Command?
                    Command?
                    Gold: 1 of 2
                    ```
                    """,
                StarterCode = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');
                    Find(map, '@', out int heroRow, out int heroCol);

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        int rowStep = command switch
                        {
                            "n" => -1,
                            "s" => 1,
                            _ => 0,
                        };
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (rowStep == 0 && colStep == 0)
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int newRow = heroRow + rowStep;
                        int newCol = heroCol + colStep;
                        map[heroRow, heroCol] = '.';
                        map[newRow, newCol] = '@';
                        heroRow = newRow;
                        heroCol = newCol;
                    }

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    void Find(char[,] grid, char wanted, out int row, out int col)
                    {
                        row = -1;
                        col = -1;
                        for (int r = 0; r < grid.GetLength(0); r++)
                        {
                            for (int c = 0; c < grid.GetLength(1); c++)
                            {
                                if (grid[r, c] == wanted)
                                {
                                    row = r;
                                    col = c;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "THE SUNKEN VAULT\n#######\n#@.#.>#\n#$...$#\n#######\nGold to find: 2\nCommand?\nA wall blocks the way.\nCommand?\nYou pick up a gold coin.\nCommand?\nCommand?\nGold: 1 of 2",
                Input = ["w", "s", "e", "quit"],
                MustContain = ["== '#'", "== '$'"],
                MustNotContain = ["1 of 2"],
                Hint = "char tile = map[newRow, newCol]; comes before the move. continue skips the move for a wall. The gold line goes after the loop.",
                Solution = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');
                    Find(map, '@', out int heroRow, out int heroCol);
                    int gold = 0;

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        int rowStep = command switch
                        {
                            "n" => -1,
                            "s" => 1,
                            _ => 0,
                        };
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (rowStep == 0 && colStep == 0)
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int newRow = heroRow + rowStep;
                        int newCol = heroCol + colStep;
                        char tile = map[newRow, newCol];
                        if (tile == '#')
                        {
                            Console.WriteLine("A wall blocks the way.");
                            continue;
                        }

                        if (tile == '$')
                        {
                            gold++;
                            Console.WriteLine("You pick up a gold coin.");
                        }

                        map[heroRow, heroCol] = '.';
                        map[newRow, newCol] = '@';
                        heroRow = newRow;
                        heroCol = newCol;
                    }

                    Console.WriteLine($"Gold: {gold} of {goldInVault}");

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    void Find(char[,] grid, char wanted, out int row, out int col)
                    {
                        row = -1;
                        col = -1;
                        for (int r = 0; r < grid.GetLength(0); r++)
                        {
                            for (int c = 0; c < grid.GetLength(1); c++)
                            {
                                if (grid[r, c] == wanted)
                                {
                                    row = r;
                                    col = c;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the path",
                Prompt = """
                    Keep the path. Start with an empty `string[] path`, and after each move, add the command to it with a spread. Walls stop a move, so they never reach the path. After the loop, print the steps taken (the path's Length) before the gold, then the path joined with commas, then the last step with `^1`, but only when the path isn't empty, because `^1` on an empty array stops the program.

                    The check types `s`, `e`, `e`, `n` and `quit`, so the output should be:

                    ```text
                    THE SUNKEN VAULT
                    #######
                    #@.#.>#
                    #$...$#
                    #######
                    Gold to find: 2
                    Command?
                    You pick up a gold coin.
                    Command?
                    Command?
                    Command?
                    A wall blocks the way.
                    Command?
                    Steps taken: 3
                    Gold: 1 of 2
                    Your path: s, e, e
                    Last step: e
                    ```
                    """,
                StarterCode = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');
                    Find(map, '@', out int heroRow, out int heroCol);
                    int gold = 0;

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        int rowStep = command switch
                        {
                            "n" => -1,
                            "s" => 1,
                            _ => 0,
                        };
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (rowStep == 0 && colStep == 0)
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int newRow = heroRow + rowStep;
                        int newCol = heroCol + colStep;
                        char tile = map[newRow, newCol];
                        if (tile == '#')
                        {
                            Console.WriteLine("A wall blocks the way.");
                            continue;
                        }

                        if (tile == '$')
                        {
                            gold++;
                            Console.WriteLine("You pick up a gold coin.");
                        }

                        map[heroRow, heroCol] = '.';
                        map[newRow, newCol] = '@';
                        heroRow = newRow;
                        heroCol = newCol;
                    }

                    Console.WriteLine($"Gold: {gold} of {goldInVault}");

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    void Find(char[,] grid, char wanted, out int row, out int col)
                    {
                        row = -1;
                        col = -1;
                        for (int r = 0; r < grid.GetLength(0); r++)
                        {
                            for (int c = 0; c < grid.GetLength(1); c++)
                            {
                                if (grid[r, c] == wanted)
                                {
                                    row = r;
                                    col = c;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "THE SUNKEN VAULT\n#######\n#@.#.>#\n#$...$#\n#######\nGold to find: 2\nCommand?\nYou pick up a gold coin.\nCommand?\nCommand?\nCommand?\nA wall blocks the way.\nCommand?\nSteps taken: 3\nGold: 1 of 2\nYour path: s, e, e\nLast step: e",
                Input = ["s", "e", "e", "n", "quit"],
                MustContain = ["..", "^1]"],
                MustNotContain = ["Steps taken: 3"],
                Hint = "path = [.. path, command]; goes after the move, at the end of the loop's body. path[^1] is the last step.",
                Solution = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');
                    Find(map, '@', out int heroRow, out int heroCol);
                    int gold = 0;
                    string[] path = [];

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        int rowStep = command switch
                        {
                            "n" => -1,
                            "s" => 1,
                            _ => 0,
                        };
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (rowStep == 0 && colStep == 0)
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int newRow = heroRow + rowStep;
                        int newCol = heroCol + colStep;
                        char tile = map[newRow, newCol];
                        if (tile == '#')
                        {
                            Console.WriteLine("A wall blocks the way.");
                            continue;
                        }

                        if (tile == '$')
                        {
                            gold++;
                            Console.WriteLine("You pick up a gold coin.");
                        }

                        map[heroRow, heroCol] = '.';
                        map[newRow, newCol] = '@';
                        heroRow = newRow;
                        heroCol = newCol;
                        path = [.. path, command];
                    }

                    Console.WriteLine($"Steps taken: {path.Length}");
                    Console.WriteLine($"Gold: {gold} of {goldInVault}");
                    string route = string.Join(", ", path);
                    Console.WriteLine($"Your path: {route}");
                    if (path.Length > 0)
                    {
                        Console.WriteLine($"Last step: {path[^1]}");
                    }

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    void Find(char[,] grid, char wanted, out int row, out int col)
                    {
                        row = -1;
                        col = -1;
                        for (int r = 0; r < grid.GetLength(0); r++)
                        {
                            for (int c = 0; c < grid.GetLength(1); c++)
                            {
                                if (grid[r, c] == wanted)
                                {
                                    row = r;
                                    col = c;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Step 7: the stairs",
                Prompt = """
                    The stairs end the run. At the end of the loop's body, after the move, if the square the hero moved onto was `>`, print `You find the stairs down!` and leave the loop. The report after the loop still runs.

                    The check types `s`, `e`, `e`, `e`, `e` and `n`, so the output should be:

                    ```text
                    THE SUNKEN VAULT
                    #######
                    #@.#.>#
                    #$...$#
                    #######
                    Gold to find: 2
                    Command?
                    You pick up a gold coin.
                    Command?
                    Command?
                    Command?
                    Command?
                    You pick up a gold coin.
                    Command?
                    You find the stairs down!
                    Steps taken: 6
                    Gold: 2 of 2
                    Your path: s, e, e, e, e, n
                    Last step: n
                    ```
                    """,
                StarterCode = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');
                    Find(map, '@', out int heroRow, out int heroCol);
                    int gold = 0;
                    string[] path = [];

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        int rowStep = command switch
                        {
                            "n" => -1,
                            "s" => 1,
                            _ => 0,
                        };
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (rowStep == 0 && colStep == 0)
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int newRow = heroRow + rowStep;
                        int newCol = heroCol + colStep;
                        char tile = map[newRow, newCol];
                        if (tile == '#')
                        {
                            Console.WriteLine("A wall blocks the way.");
                            continue;
                        }

                        if (tile == '$')
                        {
                            gold++;
                            Console.WriteLine("You pick up a gold coin.");
                        }

                        map[heroRow, heroCol] = '.';
                        map[newRow, newCol] = '@';
                        heroRow = newRow;
                        heroCol = newCol;
                        path = [.. path, command];
                    }

                    Console.WriteLine($"Steps taken: {path.Length}");
                    Console.WriteLine($"Gold: {gold} of {goldInVault}");
                    string route = string.Join(", ", path);
                    Console.WriteLine($"Your path: {route}");
                    if (path.Length > 0)
                    {
                        Console.WriteLine($"Last step: {path[^1]}");
                    }

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    void Find(char[,] grid, char wanted, out int row, out int col)
                    {
                        row = -1;
                        col = -1;
                        for (int r = 0; r < grid.GetLength(0); r++)
                        {
                            for (int c = 0; c < grid.GetLength(1); c++)
                            {
                                if (grid[r, c] == wanted)
                                {
                                    row = r;
                                    col = c;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "THE SUNKEN VAULT\n#######\n#@.#.>#\n#$...$#\n#######\nGold to find: 2\nCommand?\nYou pick up a gold coin.\nCommand?\nCommand?\nCommand?\nCommand?\nYou pick up a gold coin.\nCommand?\nYou find the stairs down!\nSteps taken: 6\nGold: 2 of 2\nYour path: s, e, e, e, e, n\nLast step: n",
                Input = ["s", "e", "e", "e", "e", "n"],
                MustContain = ["== '>'"],
                MustNotContain = ["2 of 2"],
                Hint = "Check tile, which still holds what was on the new square, after the move and the path: if (tile == '>'), print the line and break.",
                Solution = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');
                    Find(map, '@', out int heroRow, out int heroCol);
                    int gold = 0;
                    string[] path = [];

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        int rowStep = command switch
                        {
                            "n" => -1,
                            "s" => 1,
                            _ => 0,
                        };
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (rowStep == 0 && colStep == 0)
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int newRow = heroRow + rowStep;
                        int newCol = heroCol + colStep;
                        char tile = map[newRow, newCol];
                        if (tile == '#')
                        {
                            Console.WriteLine("A wall blocks the way.");
                            continue;
                        }

                        if (tile == '$')
                        {
                            gold++;
                            Console.WriteLine("You pick up a gold coin.");
                        }

                        map[heroRow, heroCol] = '.';
                        map[newRow, newCol] = '@';
                        heroRow = newRow;
                        heroCol = newCol;
                        path = [.. path, command];

                        if (tile == '>')
                        {
                            Console.WriteLine("You find the stairs down!");
                            break;
                        }
                    }

                    Console.WriteLine($"Steps taken: {path.Length}");
                    Console.WriteLine($"Gold: {gold} of {goldInVault}");
                    string route = string.Join(", ", path);
                    Console.WriteLine($"Your path: {route}");
                    if (path.Length > 0)
                    {
                        Console.WriteLine($"Last step: {path[^1]}");
                    }

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    void Find(char[,] grid, char wanted, out int row, out int col)
                    {
                        row = -1;
                        col = -1;
                        for (int r = 0; r < grid.GetLength(0); r++)
                        {
                            for (int c = 0; c < grid.GetLength(1); c++)
                            {
                                if (grid[r, c] == wanted)
                                {
                                    row = r;
                                    col = c;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.15.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: starting again",
                Prompt = """
                    Add `reset`. Make the map from the rows into `char[,] start`, count the gold in `start`, and make `map` a copy of it with Clone and a cast. When the player types `reset`, make `map` a fresh copy of `start`, find the hero again with `out heroRow, out heroCol`, set the gold back to 0 and the path back to empty, print `The vault is as you found it.` and go round again. Because `map` is a copy, moving never changes `start`.

                    The check types `w`, `s`, `e`, `reset`, `s`, `e`, `e`, `e`, `e`, `map`, `jump` and `n`, so the output should be the sample run:

                    ```text
                    THE SUNKEN VAULT
                    #######
                    #@.#.>#
                    #$...$#
                    #######
                    Gold to find: 2
                    Command?
                    A wall blocks the way.
                    Command?
                    You pick up a gold coin.
                    Command?
                    Command?
                    The vault is as you found it.
                    Command?
                    You pick up a gold coin.
                    Command?
                    Command?
                    Command?
                    Command?
                    You pick up a gold coin.
                    Command?
                    #######
                    #..#.>#
                    #....@#
                    #######
                    Command?
                    You can't do that here.
                    Command?
                    You find the stairs down!
                    Steps taken: 6
                    Gold: 2 of 2
                    Your path: s, e, e, e, e, n
                    Last step: n
                    ```
                    """,
                StarterCode = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] map = MakeMap(rows);
                    int goldInVault = Count(map, '$');
                    Find(map, '@', out int heroRow, out int heroCol);
                    int gold = 0;
                    string[] path = [];

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        int rowStep = command switch
                        {
                            "n" => -1,
                            "s" => 1,
                            _ => 0,
                        };
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (rowStep == 0 && colStep == 0)
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int newRow = heroRow + rowStep;
                        int newCol = heroCol + colStep;
                        char tile = map[newRow, newCol];
                        if (tile == '#')
                        {
                            Console.WriteLine("A wall blocks the way.");
                            continue;
                        }

                        if (tile == '$')
                        {
                            gold++;
                            Console.WriteLine("You pick up a gold coin.");
                        }

                        map[heroRow, heroCol] = '.';
                        map[newRow, newCol] = '@';
                        heroRow = newRow;
                        heroCol = newCol;
                        path = [.. path, command];

                        if (tile == '>')
                        {
                            Console.WriteLine("You find the stairs down!");
                            break;
                        }
                    }

                    Console.WriteLine($"Steps taken: {path.Length}");
                    Console.WriteLine($"Gold: {gold} of {goldInVault}");
                    string route = string.Join(", ", path);
                    Console.WriteLine($"Your path: {route}");
                    if (path.Length > 0)
                    {
                        Console.WriteLine($"Last step: {path[^1]}");
                    }

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    void Find(char[,] grid, char wanted, out int row, out int col)
                    {
                        row = -1;
                        col = -1;
                        for (int r = 0; r < grid.GetLength(0); r++)
                        {
                            for (int c = 0; c < grid.GetLength(1); c++)
                            {
                                if (grid[r, c] == wanted)
                                {
                                    row = r;
                                    col = c;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "THE SUNKEN VAULT\n#######\n#@.#.>#\n#$...$#\n#######\nGold to find: 2\nCommand?\nA wall blocks the way.\nCommand?\nYou pick up a gold coin.\nCommand?\nCommand?\nThe vault is as you found it.\nCommand?\nYou pick up a gold coin.\nCommand?\nCommand?\nCommand?\nCommand?\nYou pick up a gold coin.\nCommand?\n#######\n#..#.>#\n#....@#\n#######\nCommand?\nYou can't do that here.\nCommand?\nYou find the stairs down!\nSteps taken: 6\nGold: 2 of 2\nYour path: s, e, e, e, e, n\nLast step: n",
                Input = ["w", "s", "e", "reset", "s", "e", "e", "e", "e", "map", "jump", "n"],
                MustContain = [".Clone()", "(char[,])"],
                Hint = "char[,] map = (char[,])start.Clone(); The reset branch goes after the map branch, and makes a new copy each time, so start is never changed.",
                Solution = """
                    string[] rows =
                    [
                        "#######",
                        "#@.#.>#",
                        "#$...$#",
                        "#######",
                    ];

                    char[,] start = MakeMap(rows);
                    char[,] map = (char[,])start.Clone();
                    int goldInVault = Count(start, '$');
                    Find(map, '@', out int heroRow, out int heroCol);
                    int gold = 0;
                    string[] path = [];

                    Console.WriteLine("THE SUNKEN VAULT");
                    Draw(map);
                    Console.WriteLine($"Gold to find: {goldInVault}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string command = Console.ReadLine() ?? "quit";
                        if (command == "quit")
                        {
                            break;
                        }

                        if (command == "map")
                        {
                            Draw(map);
                            continue;
                        }

                        if (command == "reset")
                        {
                            map = (char[,])start.Clone();
                            Find(map, '@', out heroRow, out heroCol);
                            gold = 0;
                            path = [];
                            Console.WriteLine("The vault is as you found it.");
                            continue;
                        }

                        int rowStep = command switch
                        {
                            "n" => -1,
                            "s" => 1,
                            _ => 0,
                        };
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (rowStep == 0 && colStep == 0)
                        {
                            Console.WriteLine("You can't do that here.");
                            continue;
                        }

                        int newRow = heroRow + rowStep;
                        int newCol = heroCol + colStep;
                        char tile = map[newRow, newCol];
                        if (tile == '#')
                        {
                            Console.WriteLine("A wall blocks the way.");
                            continue;
                        }

                        if (tile == '$')
                        {
                            gold++;
                            Console.WriteLine("You pick up a gold coin.");
                        }

                        map[heroRow, heroCol] = '.';
                        map[newRow, newCol] = '@';
                        heroRow = newRow;
                        heroCol = newCol;
                        path = [.. path, command];

                        if (tile == '>')
                        {
                            Console.WriteLine("You find the stairs down!");
                            break;
                        }
                    }

                    Console.WriteLine($"Steps taken: {path.Length}");
                    Console.WriteLine($"Gold: {gold} of {goldInVault}");
                    string route = string.Join(", ", path);
                    Console.WriteLine($"Your path: {route}");
                    if (path.Length > 0)
                    {
                        Console.WriteLine($"Last step: {path[^1]}");
                    }

                    char[,] MakeMap(string[] lines)
                    {
                        char[,] grid = new char[lines.Length, lines[0].Length];
                        for (int row = 0; row < lines.Length; row++)
                        {
                            for (int col = 0; col < lines[row].Length; col++)
                            {
                                grid[row, col] = lines[row][col];
                            }
                        }
                        return grid;
                    }

                    void Draw(char[,] grid)
                    {
                        for (int row = 0; row < grid.GetLength(0); row++)
                        {
                            for (int col = 0; col < grid.GetLength(1); col++)
                            {
                                Console.Write(grid[row, col]);
                            }
                            Console.WriteLine();
                        }
                    }

                    int Count(char[,] grid, char wanted)
                    {
                        int count = 0;
                        foreach (char cell in grid)
                        {
                            if (cell == wanted)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    void Find(char[,] grid, char wanted, out int row, out int col)
                    {
                        row = -1;
                        col = -1;
                        for (int r = 0; r < grid.GetLength(0); r++)
                        {
                            for (int c = 0; c < grid.GetLength(1); c++)
                            {
                                if (grid[r, c] == wanted)
                                {
                                    row = r;
                                    col = c;
                                }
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
                Id = "1.15.6.d1",
                Prompt = """
                    The hero walks east, bumps into a wall, then walks back west: that's two real steps. But this program counts the bump as a step too. Fix it so it prints:

                    ```text
                    A wall blocks the way.
                    Steps taken: 2
                    ```
                    """,
                BrokenCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '@', '.', '#' },
                        { '#', '#', '#', '#' },
                    };
                    int row = 1;
                    int col = 1;
                    string[] path = [];
                    string[] commands = ["e", "e", "w"];

                    foreach (string command in commands)
                    {
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        path = [.. path, command];
                        if (map[row, col + colStep] == '#')
                        {
                            Console.WriteLine("A wall blocks the way.");
                            continue;
                        }

                        map[row, col] = '.';
                        col += colStep;
                        map[row, col] = '@';
                    }
                    Console.WriteLine($"Steps taken: {path.Length}");
                    """,
                ExpectedOutput = "A wall blocks the way.\nSteps taken: 2",
                Hint = "A command should only reach the path once the hero has really moved. Where does the path get added to, compared with the wall check?",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '@', '.', '#' },
                        { '#', '#', '#', '#' },
                    };
                    int row = 1;
                    int col = 1;
                    string[] path = [];
                    string[] commands = ["e", "e", "w"];

                    foreach (string command in commands)
                    {
                        int colStep = command switch
                        {
                            "w" => -1,
                            "e" => 1,
                            _ => 0,
                        };
                        if (map[row, col + colStep] == '#')
                        {
                            Console.WriteLine("A wall blocks the way.");
                            continue;
                        }

                        map[row, col] = '.';
                        col += colStep;
                        map[row, col] = '@';
                        path = [.. path, command];
                    }
                    Console.WriteLine($"Steps taken: {path.Length}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.15.6.d2",
                Prompt = "After the hero moves, a reset should put the row back the way it started and print `After reset: @.$`. Instead it prints `After reset: .@$`. Fix it.",
                BrokenCode = """
                    char[,] start =
                    {
                        { '@', '.', '$' },
                    };
                    char[,] map = start;
                    map[0, 0] = '.';
                    map[0, 1] = '@';

                    map = (char[,])start.Clone();
                    Console.WriteLine($"After reset: {map[0, 0]}{map[0, 1]}{map[0, 2]}");
                    """,
                ExpectedOutput = "After reset: @.$",
                Hint = "The reset makes a proper copy, but by then start has already changed. Is map a copy of start when the hero moves?",
                Solution = """
                    char[,] start =
                    {
                        { '@', '.', '$' },
                    };
                    char[,] map = (char[,])start.Clone();
                    map[0, 0] = '.';
                    map[0, 1] = '@';

                    map = (char[,])start.Clone();
                    Console.WriteLine($"After reset: {map[0, 0]}{map[0, 1]}{map[0, 2]}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the vault have walls all the way round its edge?",
                null,
                ["So that every move from a floor square lands on a real square, and no move can leave the grid", "Because a grid must start and end with #", "So that GetLength gives the right sizes", "Only to make the map look tidy"],
                0,
                "With a full border, the square next to any floor square is always inside the grid, so the moves need no bounds checks."),
            new QuizQuestion(
                "Why does reset use (char[,])start.Clone() rather than map = start?",
                null,
                ["map = start would make both names share one grid, so moves would change the start too", "Clone is shorter to type", "= can't be used with grids", "map = start would delete the start"],
                0,
                "= copies the reference. With a copy, the moves change map and leave start as it was, ready for the next reset."),
            new QuizQuestion(
                "Why is the hero's position two variables, heroRow and heroCol?",
                null,
                ["A square of a grid is picked with two indexes: a row and a column", "One holds the old position and one the new", "An int can only hold numbers up to 9", "Find can only fill in two variables"],
                0,
                "A grid has two dimensions, so a place in it takes two numbers: map[heroRow, heroCol]."),
            new QuizQuestion(
                "Why does the program check path.Length > 0 before printing path[^1]?",
                null,
                ["On an empty array, ^1 is out of bounds and stops the program", "^1 only works on arrays of one element", "It makes the program run faster", "path starts with one element in it"],
                0,
                "If the player quits before moving, the path is empty, and an empty array has no last element to read."),
        ],
        RecapCards =
        [
            new RecapCard("1.15.6.c1", "How do you turn rows of text into a char grid?", "Make new char[rows.Length, rows[0].Length], then copy rows[row][col] into grid[row, col] with nested loops."),
            new RecapCard("1.15.6.c2", "How does the vault keep a fresh map for reset?", "start holds the map as it began. map is a copy, (char[,])start.Clone(), and every reset makes a new copy."),
            new RecapCard("1.15.6.c3", "How does the vault work out a move from n, e, s or w?", "Two switch expressions give a row step and a column step, which are added to the hero's row and column."),
            new RecapCard("1.15.6.c4", "Why build a program a step at a time, running it after each one?", "Each step adds one part, so when something goes wrong, the mistake is almost always in the code you just added."),
        ],
    };
}
