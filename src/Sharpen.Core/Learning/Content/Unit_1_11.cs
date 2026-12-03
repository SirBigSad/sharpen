namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 1.11, Arrays: fixed rows of values, indexes and bounds, looping, sorting and searching, slices and grids.</summary>
internal static class Unit_1_11
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        CreatingArrays(),
        IndexingAndBounds(),
        LoopingThroughArrays(),
        SortReverseAndIndexOf(),
        IndicesAndRanges(),
        MultidimensionalArrays(),
    ];

    private static LessonContent CreatingArrays() => new()
    {
        LessonId = "1.11.1",
        Concept = """
            An **array** is a fixed-size row of values, all of the same type, each in a numbered slot. You've met two already: the `string[] party` you looped over in lesson 1.8.4, and the `params int[] rolls` of lesson 1.9.12. This unit shows how arrays really work.

            Until now, every variable has held one value. A party of four heroes needed four variables, `hero1` to `hero4`, and no loop could walk through them. An array holds all four under one name, and a loop can visit every slot.

            Think of the weapon rack in a castle armoury. It has a fixed number of numbered pegs, and it's built for swords, so each peg holds one sword or nothing. You can swap the sword on peg 2 for a better one, but you can't add a peg: for more pegs, you build a new rack.

            **Making an array.** An array's type is its element type followed by square brackets: `int[]` means "an array of ints".

            ```
            int[] damage = [12, 7, 15];
            int[] hp = new int[4];
            string[] names = [];
            ```

            1. A **collection expression**, like `[12, 7, 15]`, lists the values, and the array gets exactly as many slots as there are values. This is the modern way, added in C# 12, and lesson 1.11.8 shows more of what it can do. `[]` makes an empty array, with no slots at all.
            2. `new int[4]` makes 4 slots, each holding the type's **default value**: 0 for numbers, `false` for `bool`, the char with code 0 for `char`, and `null` for `string`.

            Each value is an **element**, and its position is its **index**, counting from 0, just as with the letters of a string (lesson 1.3.8). `damage[0]` is 12, and `hp[3] = 30;` puts 30 in the last of `hp`'s four slots. Lesson 1.11.2 looks closely at indexes.

            **The length is fixed.** `damage.Length` is 3, and it stays 3 for the array's whole life. To grow an array, you make a new, bigger one and copy the values across (lesson 1.11.9). A list (unit 3.1) does that for you, which is why lists are used more when the number of items changes.

            **Older ways you'll meet.** Code written before C# 12 uses these forms, and they all make the same array:

            ```
            int[] a = new int[] { 12, 7, 15 };
            int[] b = new[] { 12, 7, 15 };
            int[] c = { 12, 7, 15 };
            ```

            The last one, values in braces with no `new`, is an **array initializer**, and it only works where a variable is declared. `var` works with `new`, as in `var hp = new int[4];`, but not with a collection expression on its own: in `var hp = [1, 2];` the compiler can't tell what kind of collection you want, so it's an error. Write the type.

            **Printing an array.** `Console.WriteLine(damage)` prints `System.Int32[]`, the array's type, not its values. To see the values, join them into one string: `string.Join(", ", damage)` gives `12, 7, 15`. Lesson 1.12.4 covers `string.Join` properly.

            **Empty string slots.** `new string[3]` holds three `null`s, even though the type says `string`, and the compiler doesn't warn you, because it can't keep track of every slot. If slots are meant to start empty, say so in the type: `string?[] party = new string?[3];` (lesson 1.6.2 introduced `string?`).

            **Common errors:**

            - **CS0270**: array size cannot be specified in a variable declaration. `int[4] hp;` puts the size in the type. It belongs in `new int[4]`.
            - **CS0650**: bad array declarator. `int hp[4];` is how C and C++ write it; C# puts the brackets straight after the element type.
            - **CS0847**: an array initializer of length '4' is expected. `new int[4] { 30, 45 }` gives a size and a different number of values. Leave the size out, or use a collection expression.
            - **CS0820**: cannot initialize an implicitly-typed variable with an array initializer, from `var hp = { 30, 45 };`.
            - A **NullReferenceException** from using a `null` element, as in `names[0].Length` on a `new string[3]`.
            """,
        UnderTheHood = """
            **Where an array lives.** An array variable doesn't hold the values itself. It holds a **reference**: the address of the array, which lives in a part of memory called the **heap**. Lesson 1.11.9 shows why that matters when you copy an array variable, and unit 2.1 explains references fully.

            **What it looks like in memory.** An array is one block: a small header, which records its type and its length, followed by the elements side by side. Element `i` is at the start of the elements plus `i` times the size of one element, 4 bytes for an `int` and 8 for a `long` or a `double`. So reading the millionth element is as quick as reading the first: one multiplication and one addition find it.

            **Why the defaults are 0, false and null.** `new int[4]` asks the runtime for memory that has already been filled with zeros. All-zero bits mean 0 for numbers, `false` for a `bool`, the char with code 0, and `null` for a reference. So there's no extra step to "clear" a new array: it's born clear.

            **What the compiler makes of it.** In the IL, `new int[4]` is a single instruction, `newarr`. For a collection expression of constants, like `[12, 7, 15]`, the compiler can store the values in the program file and copy them into the new array in one go. An empty `[]` for an array gives `Array.Empty<int>()`, a single shared empty array, as you saw with params in lesson 1.9.12.

            **System.Array.** Every array type, `int[]`, `string[]` and the rest, comes from the class `System.Array`. That's where `Length` comes from, and where helpers like `Array.Sort` and `Array.IndexOf` live (lesson 1.11.4).

            **How big can one be?** An index is an `int`, so an array can't have more than about 2.1 billion elements: `Array.MaxLength` is 2,147,483,591. Long before that, a phone would run out of memory: a billion `int`s is 4 GB.
            """,
        Examples =
        [
            new WorkedExample(
                "A rack of numbered slots",
                """
                int[] damage = [12, 7, 15, 9];

                Console.WriteLine($"Hits: {damage.Length}");
                Console.WriteLine($"First hit: {damage[0]}");
                Console.WriteLine($"All hits: {string.Join(", ", damage)}");

                int total = 0;
                foreach (int hit in damage)
                {
                    total += hit;
                }
                Console.WriteLine($"Total: {total}");
                """,
                """
                `damage` is an array of four ints, made with a collection expression.

                - `damage.Length` is 4, the number of slots.
                - `damage[0]` reads the element at index 0, the first one: 12.
                - `string.Join(", ", damage)` turns every element into text and puts `, ` between them: `12, 7, 15, 9`.
                - The `foreach` visits each element in order, so `total` ends at 43.

                Add a fifth hit inside the square brackets. Everything else adapts, because nothing assumed there were four.
                """),
            new WorkedExample(
                "Empty slots have default values",
                """
                int[] hp = new int[3];
                bool[] cleared = new bool[2];
                string?[] names = new string?[2];

                Console.WriteLine(string.Join(", ", hp));
                Console.WriteLine(string.Join(", ", cleared));
                Console.WriteLine($"names[0] is null: {names[0] is null}");

                hp[0] = 30;
                hp[2] = 45;
                names[1] = "Bram";
                Console.WriteLine(string.Join(", ", hp));
                Console.WriteLine($"Second name: {names[1]}");
                """,
                """
                `new` with a size makes slots holding default values:

                - `hp` starts as `0, 0, 0`.
                - `cleared` starts as `False, False`.
                - `names` starts with two nulls. Its type is `string?[]`, an array of strings that might be missing, so the compiler knows to expect them.

                Then three slots are filled by assigning to an index. `hp` becomes `30, 0, 45`: the slot nobody filled keeps its 0. Try printing `names[0]` inside an interpolated string: a null prints as nothing at all.
                """),
            new WorkedExample(
                "Four ways to the same array, and how not to print one",
                """
                int[] modern = [3, 6, 9];
                int[] older = new int[] { 3, 6, 9 };
                int[] inferred = new[] { 3, 6, 9 };
                int[] initializer = { 3, 6, 9 };

                Console.WriteLine(modern);
                Console.WriteLine(string.Join(" ", modern));
                Console.WriteLine(string.Join(" ", older));
                Console.WriteLine(string.Join(" ", inferred));
                Console.WriteLine(string.Join(" ", initializer));
                """,
                """
                All four arrays hold 3, 6 and 9. The first uses a collection expression; the others are the older forms you'll see in existing code.

                - `new int[] { ... }` names the type and lists the values.
                - `new[] { ... }` lets the compiler work out the type from the values: they're all ints, so it's an `int[]`.
                - `{ ... }` on its own is an array initializer, allowed only in a declaration like this one.

                The first `WriteLine` prints `System.Int32[]`: `Int32` is .NET's name for `int`, and the brackets say it's an array. The joined lines print `3 6 9` four times. When you want to see an array, join it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] gold = new int[4];
                Console.WriteLine(gold.Length);
                Console.WriteLine(gold[2]);
                """,
                "What does this print?",
                ["4, then 0", "3, then 0", "4, then nothing, because the slot is empty", "Nothing: it's an error to read a slot that was never set"],
                0,
                "new int[4] makes four slots, and every one starts at 0, the default for an int."),
            new PredictQuestion(
                """
                int[] rolls = [3, 6, 2];
                Console.WriteLine(rolls);
                """,
                "What does this print?",
                ["System.Int32[]", "3, 6, 2", "[3, 6, 2]", "3"],
                0,
                "WriteLine on an array prints its type. string.Join(\", \", rolls) would print the values."),
            new PredictQuestion(
                """
                string[] bag = ["Rope", "Torch", "Bread"];
                bag[1] = "Lantern";
                Console.WriteLine($"{bag.Length} {bag[1]}");
                """,
                "What does this print?",
                ["3 Lantern", "4 Lantern", "3 Torch", "2 Lantern"],
                0,
                "Assigning to bag[1] replaces the Torch in the second slot. The array still has three slots."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Pack the bag",
                Prompt = "Make a `string[]` called `bag` holding `Rope`, `Torch` and `Bread`, in that order, with a collection expression. Then print `Items: 3` using `bag.Length`, and `First: Rope` using `bag[0]`.",
                StarterCode = """
                    // Make the bag here.

                    Console.WriteLine("Items: ?");
                    Console.WriteLine("First: ?");
                    """,
                ExpectedOutput = "Items: 3\nFirst: Rope",
                MustContain = ["string[] bag", "bag.Length", "bag[0]"],
                Hint = "string[] bag = [\"Rope\", \"Torch\", \"Bread\"]; then put bag.Length and bag[0] in interpolated strings.",
                Solution = """
                    string[] bag = ["Rope", "Torch", "Bread"];

                    Console.WriteLine($"Items: {bag.Length}");
                    Console.WriteLine($"First: {bag[0]}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The potion belt",
                Prompt = "A potion belt has 5 slots, all empty to start, where each slot holds a potion's healing and 0 means empty. Make it with `new int[5]` and call it `belt`. Print `Belt: 5 slots` using `belt.Length`. Then put a 25 potion in the first slot and a 40 potion in the last, and print every slot with `string.Join(\", \", belt)`: `25, 0, 0, 0, 40`.",
                StarterCode = """
                    // Make the belt here.

                    Console.WriteLine("Belt: ? slots");
                    """,
                ExpectedOutput = "Belt: 5 slots\n25, 0, 0, 0, 40",
                MustContain = ["new int[5]", "belt.Length", "string.Join("],
                MustNotContain = ["0, 0, 0"],
                Hint = "The first slot is index 0 and the last of five is index 4. The three slots you don't touch keep their default, 0.",
                Solution = """
                    int[] belt = new int[5];
                    Console.WriteLine($"Belt: {belt.Length} slots");

                    belt[0] = 25;
                    belt[4] = 40;
                    Console.WriteLine(string.Join(", ", belt));
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Modernise it",
                Prompt = "This code makes its arrays the old way. Rewrite both with collection expressions, in square brackets. The output stays `Ayla, Bram, Cole` and `30, 45, 12`.",
                StarterCode = """
                    int[] hp = new int[] { 30, 45, 12 };
                    string[] names = new string[] { "Ayla", "Bram", "Cole" };

                    Console.WriteLine(string.Join(", ", names));
                    Console.WriteLine(string.Join(", ", hp));
                    """,
                ExpectedOutput = "Ayla, Bram, Cole\n30, 45, 12",
                MustContain = ["= ["],
                MustNotContain = ["new int[]", "new string[]", "{"],
                Hint = "Keep each type on the left, and replace everything after the = with the values in square brackets.",
                Solution = """
                    int[] hp = [30, 45, 12];
                    string[] names = ["Ayla", "Bram", "Cole"];

                    Console.WriteLine(string.Join(", ", names));
                    Console.WriteLine(string.Join(", ", hp));
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Total the loot",
                Prompt = "Add up the gold in `loot` with a `foreach` loop, so the program prints `Total: 80 gold`.",
                StarterCode = """
                    int[] loot = [25, 40, 10, 5];
                    int total = 0;

                    // Add each pile of loot to total.

                    Console.WriteLine($"Total: {total} gold");
                    """,
                ExpectedOutput = "Total: 80 gold",
                MustContain = ["foreach ("],
                MustNotContain = ["80"],
                Hint = "foreach (int pile in loot) visits each element in turn. Add each one to total.",
                Solution = """
                    int[] loot = [25, 40, 10, 5];
                    int total = 0;

                    foreach (int pile in loot)
                    {
                        total += pile;
                    }

                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Empty places in the party",
                Prompt = "The party has room for 5 heroes, but only two have joined, so three slots are still `null`. Loop over `party` with `foreach (string? hero in party)`, count the slots that are `null` using `is null`, and print `3 of 5 places are empty`, using `party.Length` for the 5.",
                StarterCode = """
                    string?[] party = new string?[5];
                    party[0] = "Ayla";
                    party[3] = "Bram";

                    // Count the empty places here.
                    """,
                ExpectedOutput = "3 of 5 places are empty",
                MustContain = ["is null", "party.Length"],
                MustNotContain = ["3 of"],
                Hint = "Start a count at 0, and add 1 inside an if (hero is null). Print the count and party.Length in one interpolated string.",
                Solution = """
                    string?[] party = new string?[5];
                    party[0] = "Ayla";
                    party[3] = "Bram";

                    int empty = 0;
                    foreach (string? hero in party)
                    {
                        if (hero is null)
                        {
                            empty++;
                        }
                    }
                    Console.WriteLine($"{empty} of {party.Length} places are empty");
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The best roll",
                Prompt = "Find the highest roll with a `foreach` loop and `Math.Max`, and print `Best roll: 17`. Start `best` at the first roll, `rolls[0]`, so it's always a real roll.",
                StarterCode = """
                    int[] rolls = [4, 17, 9, 12, 3];
                    int best = 0;

                    // Find the best roll.

                    Console.WriteLine($"Best roll: {best}");
                    """,
                ExpectedOutput = "Best roll: 17",
                MustContain = ["foreach (", "Math.Max(", "rolls[0]"],
                MustNotContain = ["Best roll: 17"],
                Hint = "int best = rolls[0];, then for each roll, best = Math.Max(best, roll);",
                Solution = """
                    int[] rolls = [4, 17, 9, 12, 3];
                    int best = rolls[0];

                    foreach (int roll in rolls)
                    {
                        best = Math.Max(best, roll);
                    }

                    Console.WriteLine($"Best roll: {best}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A belt of any size",
                Prompt = "Read how many slots the potion belt has, and make an `int[]` that size with `new`. Fill every slot with a 25 potion, using a `for` loop over the indexes from 0 to `Length - 1`. Then add up the healing with a `foreach`, and print `Belt with 3 slots: 75 healing` (for an input of 3).",
                StarterCode = """
                    Console.WriteLine("How many slots?");
                    int size = int.Parse(Console.ReadLine() ?? "0");

                    // Make the belt, fill it, then add up the healing.
                    """,
                Input = ["3"],
                ExpectedOutput = "How many slots?\nBelt with 3 slots: 75 healing",
                MustContain = ["new int[size]", "for (", "foreach ("],
                MustNotContain = ["75"],
                Hint = "An array's size can come from a variable: new int[size]. In the for loop, belt[i] = 25; fills slot i.",
                Solution = """
                    Console.WriteLine("How many slots?");
                    int size = int.Parse(Console.ReadLine() ?? "0");

                    int[] belt = new int[size];
                    for (int i = 0; i < belt.Length; i++)
                    {
                        belt[i] = 25;
                    }

                    int healing = 0;
                    foreach (int potion in belt)
                    {
                        healing += potion;
                    }
                    Console.WriteLine($"Belt with {belt.Length} slots: {healing} healing");
                    """,
            },
            new Exercise
            {
                Id = "1.11.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Gather the party",
                Prompt = """
                    Ask how many heroes are joining, then ask for each one's name and store it in a `string[]` of that size. Finally, print the whole party with `string.Join` and the first hero as leader. For the input 3, Ayla, Bram and Cole, the program should print:

                    ```
                    How many heroes?
                    Name of hero 1?
                    Name of hero 2?
                    Name of hero 3?
                    Party of 3: Ayla, Bram, Cole
                    Leader: Ayla
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine("How many heroes?");

                    // Read the count, make the array, fill it, then print the party.
                    """,
                Input = ["3", "Ayla", "Bram", "Cole"],
                ExpectedOutput = "How many heroes?\nName of hero 1?\nName of hero 2?\nName of hero 3?\nParty of 3: Ayla, Bram, Cole\nLeader: Ayla",
                MustContain = ["new string[", "string.Join("],
                MustNotContain = ["Ayla", "Cole"],
                Hint = "A for loop from 0 to Length - 1 asks for each name: hero i + 1 is stored at index i. Console.ReadLine() ?? \"\" turns a missing line into an empty string.",
                Solution = """
                    Console.WriteLine("How many heroes?");
                    int count = int.Parse(Console.ReadLine() ?? "0");

                    string[] party = new string[count];
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"Name of hero {i + 1}?");
                        party[i] = Console.ReadLine() ?? "";
                    }

                    Console.WriteLine($"Party of {party.Length}: {string.Join(", ", party)}");
                    Console.WriteLine($"Leader: {party[0]}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.1.d1",
                Prompt = "Should print `2 piles: 30 gold`. The compiler says **CS0847**: An array initializer of length '3' is expected.",
                BrokenCode = """
                    int[] gold = new int[3] { 10, 20 };

                    int total = 0;
                    foreach (int pile in gold)
                    {
                        total += pile;
                    }
                    Console.WriteLine($"{gold.Length} piles: {total} gold");
                    """,
                ExpectedOutput = "2 piles: 30 gold",
                Hint = "The size says 3, but only two values are listed. Let the values decide the size: a collection expression has no size to get wrong.",
                Solution = """
                    int[] gold = [10, 20];

                    int total = 0;
                    foreach (int pile in gold)
                    {
                        total += pile;
                    }
                    Console.WriteLine($"{gold.Length} piles: {total} gold");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.1.d2",
                Prompt = "Should print `AYLA`, `BRAM` and `COLE`. It prints the first two, then crashes with **NullReferenceException: Object reference not set to an instance of an object.**",
                BrokenCode = """
                    string[] names = new string[3];
                    names[0] = "Ayla";
                    names[1] = "Bram";

                    foreach (string name in names)
                    {
                        Console.WriteLine(name.ToUpper());
                    }
                    """,
                ExpectedOutput = "AYLA\nBRAM\nCOLE",
                Hint = "new string[3] starts with three nulls. Which slot was never filled? Making the array with its values in a collection expression leaves no slot empty.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];

                    foreach (string name in names)
                    {
                        Console.WriteLine(name.ToUpper());
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an array?",
                null,
                ["A fixed number of values of one type, in numbered slots starting at 0", "A list that grows as you add items", "One value with several names", "A variable that can hold any mix of types"],
                0,
                "Its Length is set when it's made, and every element has the same type."),
            new QuizQuestion(
                "What does `new int[4]` hold?",
                null,
                ["Four zeros", "Nothing until you add values", "Four nulls", "The numbers 1, 2, 3 and 4"],
                0,
                "Every slot starts at the type's default value, which is 0 for an int."),
            new QuizQuestion(
                "How do you make an array hold more elements?",
                null,
                ["You can't: make a new, bigger array and copy the values across, or use a list", "Assign a bigger number to Length", "Call Add on it", "Assign to an index past the end"],
                0,
                "An array's length is fixed for its whole life. Lists (unit 3.1) grow for you."),
            new QuizQuestion(
                "What does `Console.WriteLine(damage)` print when `damage` is an `int[]`?",
                null,
                ["System.Int32[], the array's type", "Its values, separated by commas", "Its first value", "Its Length"],
                0,
                "Use string.Join(\", \", damage) to print the values."),
            new QuizQuestion(
                "Which line makes an array of three known values the modern way?",
                null,
                ["int[] hp = [30, 45, 12];", "int hp[] = {30, 45, 12};", "int[3] hp = [30, 45, 12];", "var hp = [30, 45, 12];"],
                0,
                "The second is C's style (CS0650), the third puts the size in the type (CS0270), and the last has no type for the collection expression."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.1.c1", "What is an array?", "A fixed-size row of values of one type. Each element has an index, starting at 0, and Length says how many there are."),
            new RecapCard("1.11.1.c2", "What do new int[3], new bool[3] and new string[3] hold?", "Default values: three 0s, three falses and three nulls. A new array's memory starts zeroed."),
            new RecapCard("1.11.1.c3", "How do you make an array from known values?", "With a collection expression: int[] hp = [30, 45, 12];. Older code uses new int[] { ... } or just { ... }."),
            new RecapCard("1.11.1.c4", "How do you print an array's values?", "string.Join(\", \", array). WriteLine on the array itself prints its type, like System.Int32[]."),
        ],
    };

    private static LessonContent IndexingAndBounds() => new()
    {
        LessonId = "1.11.2",
        Concept = """
            Every element of an array has an **index**, its position, counting from 0. `hp[i]` with square brackets reads the element at index `i`, and assigning to it changes it. An element behaves just like a variable: `hp[1] -= 12;`, `hp[0]++` and `hp[2] = hp[0] + 5;` all work.

            Counting from 0 can feel odd at first. Think of an index as the distance from the start: the first element is 0 steps along, the second 1 step. That's why an array of 4 elements has indexes 0, 1, 2 and 3, and why the last element is always at `Length - 1`.

            Picture the rooms of an inn along one corridor, numbered by how many doors you pass to reach them. The room by the stairs is room 0. In an inn with 4 rooms, the end room is room 3, and there is no room 4: knock on that door and you're knocking on the outside wall.

            **Any whole-number expression can be an index:** a number, a variable, or a calculation like `i + 1` or `roll - 1`. That makes an array a handy **lookup table**: put values in order, and use a number to find one straight away. Emberfall's XP to reach each level fits in an array:

            ```
            int[] xpToReach = [165, 180, 196, 214, 233];
            int needed = xpToReach[level - 2];
            ```

            The table starts at level 2, so a level's value is at index `level - 2`.

            **Bounds.** Every read and write is checked. An index below 0, or at `Length` or above, crashes the program with **IndexOutOfRangeException: Index was outside the bounds of the array.** The compiler doesn't catch it, even for `bag[10]` on an array that plainly has 3 elements: the check happens while the program runs.

            **Guarding an index.** When an index comes from somewhere you don't control, such as a player's choice or a calculation, check it before you use it:

            ```
            if (slot >= 0 && slot < bag.Length)
            {
                Console.WriteLine(bag[slot]);
            }
            ```

            **Wrapping round.** For a number that keeps growing, like a turn counter, `turn % party.Length` is always a valid index (for a turn of 0 or more), so it cycles through the party: 0, 1, 2, 0, 1, 2 and on.

            **Swapping two elements.** Use a temporary variable, or the first value is lost before you can move it:

            ```
            string temp = party[0];
            party[0] = party[2];
            party[2] = temp;
            ```

            Lesson 1.14.6 shows a shorter way, with tuples.

            **Common errors:**

            - **IndexOutOfRangeException**, usually off by one: `bag[bag.Length]` instead of `bag[bag.Length - 1]`, or a loop that runs while `i <= bag.Length`.
            - **CS0021**: cannot apply indexing with [] to an expression of type 'int'. Square brackets only work on things that have elements, like arrays and strings.
            - **CS0029**: cannot implicitly convert type 'string' to 'int', from putting the wrong type into an element: `hp[0] = "full";`.
            """,
        UnderTheHood = """
            **Finding an element is arithmetic.** Element `i` lives at the address of element 0, plus `i` times the size of one element. For an `int[]`, `hp[3]` is 12 bytes past `hp[0]`. That's why indexes start at 0: the index is the distance from the start. It's also why `hp[999999]` takes no longer to reach than `hp[0]`. The machine doesn't walk along the array; it calculates where to look.

            **One comparison checks both ends.** Before each access, the JIT compiler adds a check against `Length`. It uses a trick: it compares the index as if it were an unsigned number. A negative `int`, read as unsigned, is a huge number, so a single "is it below `Length`?" test catches indexes that are too small and too big.

            **Why check at all?** C and C++ don't. There, writing past the end of an array quietly overwrites whatever is next in memory, perhaps another variable, perhaps the address a method will return to. These **buffer overflows** have caused countless crashes and security holes. In .NET, ordinary code simply can't do it: the worst a bad index can do is throw an exception.

            **When the check disappears.** Checks cost a little time, so the JIT removes them when it can prove they'll pass. The classic case is `for (int i = 0; i < hp.Length; i++)` reading `hp[i]`: the loop's own condition guarantees every index is in range (lesson 1.8.3). Writing loops in that standard shape gives your code the best chance.

            **In the IL**, reading an element is an `ldelem` instruction and writing one is `stelem`, and the bounds check is part of what they mean, so no program can skip it.
            """,
        Examples =
        [
            new WorkedExample(
                "Reading and changing elements",
                """
                string[] names = ["Ayla", "Bram", "Cole"];
                int[] hp = [50, 40, 30];

                hp[1] -= 12;
                hp[2] += 15;
                hp[0]++;

                for (int i = 0; i < names.Length; i++)
                {
                    Console.WriteLine($"{names[i]}: {hp[i]} HP");
                }
                Console.WriteLine($"Last in line: {names[names.Length - 1]}");
                """,
                """
                Each element works like a variable of its own.

                - `hp[1] -= 12;` takes 12 from Bram's 40, leaving 28.
                - `hp[2] += 15;` gives Cole 15, making 45.
                - `hp[0]++` adds 1 to Ayla's 50.

                The loop uses the same index for both arrays, so `names[i]` and `hp[i]` always describe the same hero. It prints `Ayla: 51 HP`, `Bram: 28 HP` and `Cole: 45 HP`. Then `names.Length - 1` is 2, the last index, so the last line is `Last in line: Cole`. Add a fourth hero to both arrays: the last line still finds the end.
                """),
            new WorkedExample(
                "A lookup table",
                """
                int[] xpToReach = [165, 180, 196, 214, 233];

                ShowLevel(2);
                ShowLevel(5);
                ShowLevel(6);

                void ShowLevel(int level)
                {
                    Console.WriteLine($"Level {level} needs {xpToReach[level - 2]} XP");
                }
                """,
                """
                The XP needed to reach levels 2 to 6 sits in order, each about 9% more than the last. Level 2's number is at index 0, so level `level` is at index `level - 2`.

                - `ShowLevel(2)` reads index 0: 165.
                - `ShowLevel(5)` reads index 3: 214.
                - `ShowLevel(6)` reads index 4: 233.

                No `if`, no `switch`: the level is turned straight into a position. Try `ShowLevel(7)`: index 5 doesn't exist, and the program crashes with an IndexOutOfRangeException.
                """),
            new WorkedExample(
                "Guarding an index",
                """
                string[] bag = ["Rope", "Torch", "Bread"];

                Check(1);
                Check(3);
                Check(-1);

                void Check(int slot)
                {
                    if (slot >= 0 && slot < bag.Length)
                    {
                        Console.WriteLine($"Slot {slot}: {bag[slot]}");
                    }
                    else
                    {
                        Console.WriteLine($"Slot {slot}: there's no such slot");
                    }
                }
                """,
                """
                `Check` only reads `bag[slot]` when `slot` is a real index: 0 or more, and less than `Length`.

                - `Check(1)` passes both tests and prints `Slot 1: Torch`.
                - `Check(3)` fails the second: 3 isn't less than 3.
                - `Check(-1)` fails the first.

                Without the `if`, the second call would crash the program. With it, a bad slot gets a friendly message. Use the same guard whenever an index comes from a player.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [5, 10, 15];
                Console.WriteLine(rolls[rolls.Length - 1]);
                """,
                "What does this print?",
                ["15", "10", "3", "It crashes"],
                0,
                "Length is 3, so Length - 1 is 2, the last index."),
            new PredictQuestion(
                """
                int[] rolls = [5, 10, 15];
                Console.WriteLine(rolls[3]);
                """,
                "What happens?",
                ["It crashes with an IndexOutOfRangeException", "It prints 15", "It prints 0", "The compiler reports an error, because index 3 is too big"],
                0,
                "The indexes are 0, 1 and 2. The check happens as the program runs, so it compiles and then crashes."),
            new PredictQuestion(
                """
                int[] hp = [10, 20];
                hp[0] = hp[1];
                hp[1] = 5;
                Console.WriteLine($"{hp[0]} {hp[1]}");
                """,
                "What does this print?",
                ["20 5", "5 5", "10 20", "20 20"],
                0,
                "hp[0] gets a copy of the 20. Changing hp[1] afterwards doesn't change hp[0]."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.2.e1",
                Tier = ExerciseTier.Core,
                Title = "From start to end",
                Prompt = "Print `Start: Ashford` and `End: Hollowmere`. Use index 0 for the start, and `route.Length - 1` for the end, so it would still work if more stops were added.",
                StarterCode = """
                    string[] route = ["Ashford", "Mill Road", "Grey Ford", "Hollowmere"];

                    // Print the start and the end of the route.
                    """,
                ExpectedOutput = "Start: Ashford\nEnd: Hollowmere",
                MustContain = ["route[0]", "route.Length - 1"],
                MustNotContain = ["route[3]"],
                Hint = "route[route.Length - 1] reads the last element, whatever the length.",
                Solution = """
                    string[] route = ["Ashford", "Mill Road", "Grey Ford", "Hollowmere"];

                    Console.WriteLine($"Start: {route[0]}");
                    Console.WriteLine($"End: {route[route.Length - 1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e2",
                Tier = ExerciseTier.Core,
                Title = "After the ambush",
                Prompt = "Bram, at index 1, takes 12 damage, and Cole, at index 2, drinks a potion that heals 25. Change their elements with `-=` and `+=` before the loop, so it prints `Ayla: 50 HP`, `Bram: 28 HP` and `Cole: 55 HP`.",
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] hp = [50, 40, 30];

                    // Bram takes 12 damage, and Cole drinks a 25 potion.

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]}: {hp[i]} HP");
                    }
                    """,
                ExpectedOutput = "Ayla: 50 HP\nBram: 28 HP\nCole: 55 HP",
                MustContain = ["hp[1] -= 12", "hp[2] += 25"],
                Hint = "An element works like a variable, so compound assignment works on it.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] hp = [50, 40, 30];

                    hp[1] -= 12;
                    hp[2] += 25;

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{names[i]}: {hp[i]} HP");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The XP table",
                Prompt = "`xpToReach` holds the XP needed to reach levels 2 to 6, in order, so level 2's number is at index 0. Write `int XpFor(int level)`, which looks up a level's XP by working out its index from `level`. The program should print `Level 2 needs 165 XP`, `Level 4 needs 196 XP` and `Level 6 needs 233 XP`.",
                StarterCode = """
                    int[] xpToReach = [165, 180, 196, 214, 233];

                    Console.WriteLine($"Level 2 needs {XpFor(2)} XP");
                    Console.WriteLine($"Level 4 needs {XpFor(4)} XP");
                    Console.WriteLine($"Level 6 needs {XpFor(6)} XP");

                    // Write XpFor here.
                    """,
                ExpectedOutput = "Level 2 needs 165 XP\nLevel 4 needs 196 XP\nLevel 6 needs 233 XP",
                MustContain = ["xpToReach[level - 2]"],
                Hint = "Level 2 is at index 0, level 3 at index 1. What do you take from the level to get its index?",
                Solution = """
                    int[] xpToReach = [165, 180, 196, 214, 233];

                    Console.WriteLine($"Level 2 needs {XpFor(2)} XP");
                    Console.WriteLine($"Level 4 needs {XpFor(4)} XP");
                    Console.WriteLine($"Level 6 needs {XpFor(6)} XP");

                    int XpFor(int level) => xpToReach[level - 2];
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A safe slot",
                Prompt = "Write `string ItemIn(int slot)`. When `slot` is a real index, from 0 up to but not including `bag.Length`, return the item there. Otherwise return `nothing`, instead of crashing. The program should print `Rope`, `Bread`, `nothing` and `nothing`.",
                StarterCode = """
                    string[] bag = ["Rope", "Torch", "Bread"];

                    Console.WriteLine(ItemIn(0));
                    Console.WriteLine(ItemIn(2));
                    Console.WriteLine(ItemIn(3));
                    Console.WriteLine(ItemIn(-1));

                    // Write ItemIn here.
                    """,
                ExpectedOutput = "Rope\nBread\nnothing\nnothing",
                MustContain = ["bag.Length"],
                Hint = "Check slot >= 0 && slot < bag.Length before reading bag[slot]. The conditional operator fits it on one line.",
                Solution = """
                    string[] bag = ["Rope", "Torch", "Bread"];

                    Console.WriteLine(ItemIn(0));
                    Console.WriteLine(ItemIn(2));
                    Console.WriteLine(ItemIn(3));
                    Console.WriteLine(ItemIn(-1));

                    string ItemIn(int slot) => slot >= 0 && slot < bag.Length ? bag[slot] : "nothing";
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Swap the front line",
                Prompt = "Swap the first and last heroes, using a variable called `temp` to hold one of them while you move the other. Use `party.Length - 1` for the last index. The program should print `Cole, Bram, Ayla`.",
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];

                    // Swap the first and last heroes.

                    Console.WriteLine(string.Join(", ", party));
                    """,
                ExpectedOutput = "Cole, Bram, Ayla",
                MustContain = ["temp", "party.Length - 1"],
                MustNotContain = ["\"Cole\";"],
                Hint = "Three assignments: copy the first into temp, copy the last into the first, then copy temp into the last.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];

                    string temp = party[0];
                    party[0] = party[party.Length - 1];
                    party[party.Length - 1] = temp;

                    Console.WriteLine(string.Join(", ", party));
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What the die says",
                Prompt = "A six-sided die's faces are stored in order, so face 1 is at index 0. Write `void Show(int roll)`, which prints the roll and what it means: `3: hit`, `6: critical!` and `1: miss`.",
                StarterCode = """
                    string[] faces = ["miss", "graze", "hit", "hit", "strong hit", "critical!"];

                    Show(3);
                    Show(6);
                    Show(1);

                    // Write Show here.
                    """,
                ExpectedOutput = "3: hit\n6: critical!\n1: miss",
                MustContain = ["roll - 1"],
                Hint = "Rolls run from 1 to 6, but indexes run from 0 to 5.",
                Solution = """
                    string[] faces = ["miss", "graze", "hit", "hit", "strong hit", "critical!"];

                    Show(3);
                    Show(6);
                    Show(1);

                    void Show(int roll) => Console.WriteLine($"{roll}: {faces[roll - 1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Whose turn?",
                Prompt = "The party takes turns in order, and after the last hero it's the first hero's turn again. Inside the loop, print `Turn 1: Ayla` and so on, numbering turns from 1, for all 7 turns. Pick the hero with `%` and `party.Length`, so the index wraps round.",
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];

                    for (int turn = 0; turn < 7; turn++)
                    {
                        // Print whose turn it is.
                    }
                    """,
                ExpectedOutput = "Turn 1: Ayla\nTurn 2: Bram\nTurn 3: Cole\nTurn 4: Ayla\nTurn 5: Bram\nTurn 6: Cole\nTurn 7: Ayla",
                MustContain = ["% party.Length"],
                Hint = "turn % 3 goes 0, 1, 2, 0, 1, 2, 0: always a valid index. The turn's number for printing is turn + 1.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];

                    for (int turn = 0; turn < 7; turn++)
                    {
                        Console.WriteLine($"Turn {turn + 1}: {party[turn % party.Length]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Look around",
                Prompt = """
                    The corridor's rooms run from west to east. Write `void Look(int room)`, which prints the room's name, then what lies west and east: the neighbouring room, or `a wall` at either end. Check each neighbour's index is in bounds before reading it. The program should print:

                    ```
                    Gate: west is a wall, east is Hall
                    Armoury: west is Hall, east is Crypt
                    Crypt: west is Armoury, east is a wall
                    ```
                    """,
                StarterCode = """
                    string[] corridor = ["Gate", "Hall", "Armoury", "Crypt"];

                    Look(0);
                    Look(2);
                    Look(3);

                    // Write Look here.
                    """,
                ExpectedOutput = "Gate: west is a wall, east is Hall\nArmoury: west is Hall, east is Crypt\nCrypt: west is Armoury, east is a wall",
                MustContain = ["corridor.Length"],
                Hint = "The room to the west is at room - 1, which only exists when room > 0. The room to the east is at room + 1, which only exists when room + 1 < corridor.Length. Work out each into a string variable first.",
                Solution = """
                    string[] corridor = ["Gate", "Hall", "Armoury", "Crypt"];

                    Look(0);
                    Look(2);
                    Look(3);

                    void Look(int room)
                    {
                        string west = room > 0 ? corridor[room - 1] : "a wall";
                        string east = room + 1 < corridor.Length ? corridor[room + 1] : "a wall";
                        Console.WriteLine($"{corridor[room]}: west is {west}, east is {east}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.2.d1",
                Prompt = "Should print `50`, `40` and `30`. It prints them, then crashes with **IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    int[] hp = [50, 40, 30];

                    for (int i = 0; i <= hp.Length; i++)
                    {
                        Console.WriteLine(hp[i]);
                    }
                    """,
                ExpectedOutput = "50\n40\n30",
                Hint = "The indexes are 0, 1 and 2. What is i on the pass that crashes?",
                Solution = """
                    int[] hp = [50, 40, 30];

                    for (int i = 0; i < hp.Length; i++)
                    {
                        Console.WriteLine(hp[i]);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.2.d2",
                Prompt = "Should print `Journey's end: Hollowmere`. It crashes with **IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    string[] route = ["Ashford", "Mill Road", "Hollowmere"];

                    Console.WriteLine($"Journey's end: {route[route.Length]}");
                    """,
                ExpectedOutput = "Journey's end: Hollowmere",
                Hint = "Length is 3, but there's no index 3. Where is the last element?",
                Solution = """
                    string[] route = ["Ashford", "Mill Road", "Hollowmere"];

                    Console.WriteLine($"Journey's end: {route[route.Length - 1]}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "An array has 5 elements. What are its first and last indexes?",
                null,
                ["0 and 4", "1 and 5", "0 and 5", "1 and 4"],
                0,
                "Indexes count from 0, so the last is always Length - 1."),
            new QuizQuestion(
                "What happens when the program reads `bag[bag.Length]`?",
                null,
                ["It crashes with an IndexOutOfRangeException", "It reads the last item", "The compiler reports an error", "It gives null"],
                0,
                "Length is one past the last index. The check happens as the program runs."),
            new QuizQuestion(
                "Why does reading `hp[999999]` take no longer than reading `hp[0]`?",
                null,
                ["The element's address is calculated from its index in one step", "The runtime searches from the nearer end", "Big arrays are sorted first", "It does take longer: the runtime walks along the array"],
                0,
                "Start of the elements, plus the index times the size of one element."),
            new QuizQuestion(
                "Which check makes `bag[slot]` safe to read?",
                null,
                ["slot >= 0 && slot < bag.Length", "slot <= bag.Length", "slot > 0 && slot < bag.Length", "slot != bag.Length"],
                0,
                "Both ends need checking. slot > 0 would wrongly reject index 0."),
            new QuizQuestion(
                "What does `party[turn % party.Length]` do as `turn` counts up from 0?",
                null,
                ["Picks each hero in order, wrapping back to the first after the last", "Picks a random hero", "Crashes once turn reaches party.Length", "Always picks the first hero"],
                0,
                "The remainder after dividing by Length is always 0 to Length - 1."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.2.c1", "What are an array's valid indexes?", "0 up to Length - 1. The last element is always at Length - 1."),
            new RecapCard("1.11.2.c2", "What happens with an index out of range?", "The program crashes with an IndexOutOfRangeException. It's checked as the program runs, not by the compiler."),
            new RecapCard("1.11.2.c3", "How do you guard an index?", "Check index >= 0 && index < array.Length before using it."),
            new RecapCard("1.11.2.c4", "What is a lookup table?", "An array whose index means something, like a level or a dice roll, so a number finds its value straight away."),
        ],
    };

    private static LessonContent LoopingThroughArrays() => new()
    {
        LessonId = "1.11.3",
        Concept = """
            Arrays and loops belong together: an array holds many values, and a loop visits each one. There are two ways to do it, and choosing well makes the code shorter and safer.

            **foreach** when you only need each value:

            ```
            int total = 0;
            foreach (int roll in rolls)
            {
                total += roll;
            }
            ```

            **for** when you need the index as well: to number the lines, to change elements, to walk two arrays in step, to go backwards, or to look at an element's neighbours:

            ```
            for (int i = 0; i < rolls.Length; i++)
            {
                rolls[i] *= 2;
            }
            ```

            Think of a row of traps along a corridor. If you only need to know what each trap is, you walk along and look at each in turn: that's `foreach`. If you need to say "the third trap is armed", or reset trap 3 yourself, you have to count as you go: that's `for`.

            **The foreach variable is read-only.** It holds a copy of the current element, and the compiler won't let you assign to it at all: that's **CS1656**. To change elements, use `for` and assign to `rolls[i]`.

            **The loop patterns of lesson 1.8.9 all work on arrays:**

            - **Count:** how many elements match a test.
            - **Sum and average:** add every element, then divide by `Length`. Cast to `double` first, or integer division (lesson 1.4.2) drops the fraction: `(double)total / rolls.Length`.
            - **Maximum and minimum:** start with the first element, `rolls[0]`, then compare each element with it. Starting at 0 goes wrong when every value is negative.
            - **Search:** find the index of the first element that matches, or -1 if none does.

            **Two arrays in step.** When `names[i]` and `hp[i]` describe the same hero, the arrays are **parallel arrays**, and a `for` loop with one index walks both. They work, but nothing keeps them in step: sort one, or add to one, and the other no longer matches. Unit 2.1 shows how to keep each hero's name and health together in one object instead.

            **Backwards:** start at the last index and count down while the index is 0 or more:

            ```
            for (int i = rooms.Length - 1; i >= 0; i--)
            ```

            **Common errors:**

            - **CS1656**: cannot assign to 'roll' because it is a 'foreach iteration variable'.
            - `i <= rolls.Length` instead of `i < rolls.Length`: an IndexOutOfRangeException on the last pass.
            - A maximum that starts at 0, so an array of negative numbers reports 0, a value it doesn't even contain.
            - An average that loses its fraction, because both sides of the `/` were ints.
            """,
        UnderTheHood = """
            **What foreach becomes.** For an array, the compiler turns `foreach` into an ordinary index loop (lesson 1.8.4). `foreach (int roll in rolls) { ... }` becomes, roughly:

            ```
            for (int i = 0; i < rolls.Length; i++)
            {
                int roll = rolls[i];
                ...
            }
            ```

            So `roll` is a fresh local holding a copy of the element. Assigning to it would only change the copy, leaving the array untouched, which is almost never what anyone means. C# makes it an error rather than let that bug happen quietly.

            **Changing elements during a foreach.** Writing `rolls[i] = ...` to the same array inside a `foreach` over it is allowed: an array's length can't change, so the loop can't lose its place. Lists have stricter rules (lesson 3.1.6).

            **Length costs nothing to read.** It's stored in the array's header, so there's no need to copy it into a variable before the loop. The JIT recognises the standard `i < rolls.Length` shape and removes the bounds checks inside (lesson 1.11.2).

            **Order and speed.** An array's elements sit side by side in memory, and processors are built to read memory in order: they fetch the next chunk before you ask for it. Walking an array from start to end, or end to start, is as fast as it gets. Jumping around at random in a huge array is much slower, for the same work. For arrays of a few hundred elements you'll never notice, but it's why the simple loop is also the fast one.
            """,
        Examples =
        [
            new WorkedExample(
                "foreach for values, for for positions",
                """
                string[] bag = ["Rope", "Torch", "Bread"];
                int[] weights = [3, 1, 2];

                int load = 0;
                foreach (int weight in weights)
                {
                    load += weight;
                }
                Console.WriteLine($"Load: {load} kg");

                for (int i = 0; i < bag.Length; i++)
                {
                    Console.WriteLine($"Slot {i + 1}: {bag[i]} ({weights[i]} kg)");
                }
                """,
                """
                The two loops do different jobs.

                - The total weight only needs the values, so `foreach` is the clearest choice: `Load: 6 kg`.
                - Listing the slots needs a slot number, and the weight from the other array at the same position, so it needs an index. `for` gives `i`, and `i + 1` turns it into a number for people, who count from 1.

                It prints `Slot 1: Rope (3 kg)`, `Slot 2: Torch (1 kg)` and `Slot 3: Bread (2 kg)`. Try rewriting the first loop with `for`: it works, but it's longer, with more to get wrong.
                """),
            new WorkedExample(
                "Changing every element",
                """
                int[] stats = [12, 15, 9, 20];

                for (int i = 0; i < stats.Length; i++)
                {
                    stats[i] = stats[i] * 11 / 10;
                }

                Console.WriteLine(string.Join(", ", stats));
                """,
                """
                A level-up raises every stat by 10%, rounded down. The loop reads each element, works out the new value and writes it back to the same index.

                - 12 × 11 is 132, and 132 / 10 is 13 in integer division.
                - 15 becomes 16, 9 stays 9 (99 / 10 is 9), and 20 becomes 22.

                It prints `13, 16, 9, 22`. Multiplying before dividing keeps it in whole numbers without losing as much. With `foreach`, this would be CS1656, because a foreach variable can't be assigned.
                """),
            new WorkedExample(
                "Who needs healing?",
                """
                string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                int[] hp = [42, 17, 30, 25];

                int weakest = 0;
                for (int i = 1; i < hp.Length; i++)
                {
                    if (hp[i] < hp[weakest])
                    {
                        weakest = i;
                    }
                }
                Console.WriteLine($"Heal {names[weakest]} first ({hp[weakest]} HP)");

                int total = 0;
                foreach (int health in hp)
                {
                    total += health;
                }
                Console.WriteLine($"Average: {(double)total / hp.Length} HP");
                """,
                """
                The first loop finds the minimum, but remembers **where** it is rather than what it is, so the name at the same index can be printed too.

                1. `weakest` starts at index 0, so the first hero is the weakest so far, and the loop starts comparing from index 1.
                2. Bram's 17 is less than 42, so `weakest` becomes 1. Neither 30 nor 25 is less than 17.
                3. It prints `Heal Bram first (17 HP)`.

                The second loop adds the health up to 114. Casting to `double` before dividing keeps the fraction: `Average: 28.5 HP`. Without the cast, it would print 28.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] steps = [1, 2, 3];
                for (int i = steps.Length - 1; i >= 0; i--)
                {
                    Console.Write(steps[i]);
                }
                """,
                "What does this print?",
                ["321", "123", "32", "It crashes"],
                0,
                "i goes 2, 1, 0, so the elements come out from last to first."),
            new PredictQuestion(
                """
                int[] hp = [10, 20];
                foreach (int h in hp)
                {
                    h += 5;
                }
                Console.WriteLine(hp[0]);
                """,
                "What happens?",
                ["A compiler error, CS1656: h can't be assigned", "It prints 15", "It prints 10", "It prints 20"],
                0,
                "A foreach variable is read-only. To change the elements, use for and assign to hp[i]."),
            new PredictQuestion(
                """
                int[] nights = [-5, -2, -9];
                int warmest = 0;
                foreach (int t in nights)
                {
                    warmest = Math.Max(warmest, t);
                }
                Console.WriteLine(warmest);
                """,
                "What does this print?",
                ["0", "-2", "-9", "-5"],
                0,
                "Every night is colder than 0, so 0 always wins. Starting at nights[0] would give -2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Roll call",
                Prompt = "Print each hero with a number, starting from 1: `1. Ayla`, `2. Bram`, `3. Cole` and `4. Dara`. Use a `for` loop with an index `i`, and `i + 1` for the number.",
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];

                    // Print the roll call.
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Cole\n4. Dara",
                MustContain = ["for (", "i + 1", "party.Length"],
                Hint = "Loop i from 0 while i < party.Length, and print $\"{i + 1}. {party[i]}\".",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];

                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {party[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Count the crits",
                Prompt = "A roll of 20 is a critical hit. Count them with a `foreach` loop, so the program prints `Critical hits: 3`.",
                StarterCode = """
                    int[] rolls = [20, 7, 13, 20, 1, 18, 20];
                    int crits = 0;

                    // Count the rolls of 20.

                    Console.WriteLine($"Critical hits: {crits}");
                    """,
                ExpectedOutput = "Critical hits: 3",
                MustContain = ["foreach ("],
                MustNotContain = ["crits = 3", "crits += 3"],
                Hint = "Inside the loop, an if checks whether the roll is 20, and adds one to crits when it is.",
                Solution = """
                    int[] rolls = [20, 7, 13, 20, 1, 18, 20];
                    int crits = 0;

                    foreach (int roll in rolls)
                    {
                        if (roll == 20)
                        {
                            crits++;
                        }
                    }

                    Console.WriteLine($"Critical hits: {crits}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Heal the party",
                Prompt = "A healing spell gives every hero 10 health, but nobody can go above `MaxHp`. Change each element with a `for` loop and `Math.Min`, so the program prints `45, 50, 22, 50`.",
                StarterCode = """
                    const int MaxHp = 50;
                    int[] hp = [35, 48, 12, 50];

                    // Heal every hero by 10, but never above MaxHp.

                    Console.WriteLine(string.Join(", ", hp));
                    """,
                ExpectedOutput = "45, 50, 22, 50",
                MustContain = ["for (", "Math.Min("],
                Hint = "hp[i] = Math.Min(hp[i] + 10, MaxHp); keeps whichever is smaller: the healed health or the cap.",
                Solution = """
                    const int MaxHp = 50;
                    int[] hp = [35, 48, 12, 50];

                    for (int i = 0; i < hp.Length; i++)
                    {
                        hp[i] = Math.Min(hp[i] + 10, MaxHp);
                    }

                    Console.WriteLine(string.Join(", ", hp));
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Average damage",
                Prompt = "Add up the hits with a `foreach` loop and print `Total: 50`. Then work out the average as a `double`, by casting the total before dividing by `hits.Length`, and print `Average: 12.5`.",
                StarterCode = """
                    int[] hits = [12, 9, 15, 14];
                    int total = 0;

                    // Add up the hits, then work out the average.

                    Console.WriteLine($"Total: {total}");
                    """,
                ExpectedOutput = "Total: 50\nAverage: 12.5",
                MustContain = ["foreach (", "(double)", "hits.Length"],
                MustNotContain = ["12.5"],
                Hint = "(double)total / hits.Length makes the division happen with doubles. total / hits.Length would give 12.",
                Solution = """
                    int[] hits = [12, 9, 15, 14];
                    int total = 0;

                    foreach (int hit in hits)
                    {
                        total += hit;
                    }

                    Console.WriteLine($"Total: {total}");
                    Console.WriteLine($"Average: {(double)total / hits.Length}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The way back",
                Prompt = "Print the rooms from last to first on one line: `The way back: Crypt, Armoury, Hall, Gate`. Loop backwards with a `for` loop, writing a comma and a space after every room except the last one written.",
                StarterCode = """
                    string[] rooms = ["Gate", "Hall", "Armoury", "Crypt"];

                    // Print the rooms in reverse order.
                    """,
                ExpectedOutput = "The way back: Crypt, Armoury, Hall, Gate",
                MustContain = ["i--", "rooms.Length - 1"],
                MustNotContain = ["Array.Reverse", "\"Crypt, "],
                Hint = "Write the label first with Console.Write. In the loop, write rooms[i], then write \", \" only if i > 0. Finish with Console.WriteLine().",
                Solution = """
                    string[] rooms = ["Gate", "Hall", "Armoury", "Crypt"];

                    Console.Write("The way back: ");
                    for (int i = rooms.Length - 1; i >= 0; i--)
                    {
                        Console.Write(rooms[i]);
                        if (i > 0)
                        {
                            Console.Write(", ");
                        }
                    }
                    Console.WriteLine();
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The strongest blow",
                Prompt = "Find who dealt the most damage. Loop over the indexes, remembering the index of the biggest so far in `best`, which starts at 0. Then print `Strongest blow: Bram, 41 damage` using `attackers[best]` and `damage[best]`.",
                StarterCode = """
                    string[] attackers = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] damage = [34, 41, 28, 39];

                    // Find the index of the biggest hit.
                    """,
                ExpectedOutput = "Strongest blow: Bram, 41 damage",
                MustContain = ["attackers[best]", "damage[best]"],
                MustNotContain = ["blow: Bram"],
                Hint = "Start the loop at index 1, and when damage[i] is bigger than damage[best], set best to i.",
                Solution = """
                    string[] attackers = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] damage = [34, 41, 28, 39];

                    int best = 0;
                    for (int i = 1; i < damage.Length; i++)
                    {
                        if (damage[i] > damage[best])
                        {
                            best = i;
                        }
                    }
                    Console.WriteLine($"Strongest blow: {attackers[best]}, {damage[best]} damage");
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Running total",
                Prompt = """
                    Print the XP from each quest with the running total so far:

                    ```
                    Quest 1: +120 (120 total)
                    Quest 2: +85 (205 total)
                    Quest 3: +200 (405 total)
                    Quest 4: +95 (500 total)
                    ```
                    """,
                StarterCode = """
                    int[] xp = [120, 85, 200, 95];

                    // Print each quest's XP and the running total.
                    """,
                ExpectedOutput = "Quest 1: +120 (120 total)\nQuest 2: +85 (205 total)\nQuest 3: +200 (405 total)\nQuest 4: +95 (500 total)",
                MustContain = ["for ("],
                MustNotContain = ["405", "500"],
                Hint = "Keep a total outside the loop. Each pass adds xp[i] to it, then prints the quest number, xp[i] and the total.",
                Solution = """
                    int[] xp = [120, 85, 200, 95];

                    int total = 0;
                    for (int i = 0; i < xp.Length; i++)
                    {
                        total += xp[i];
                        Console.WriteLine($"Quest {i + 1}: +{xp[i]} ({total} total)");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The longest streak",
                Prompt = "`hits` records whether each attack in a fight landed. Find the longest run of hits in a row, and print `Longest streak: 3 hits`. Keep two counts: the current streak, which grows on a hit and goes back to 0 on a miss, and the longest streak seen so far.",
                StarterCode = """
                    bool[] hits = [true, true, false, true, true, true, false, true];

                    // Find the longest run of true values in a row.
                    """,
                ExpectedOutput = "Longest streak: 3 hits",
                MustNotContain = ["streak: 3"],
                Hint = "On a hit, add one to the current streak and keep the bigger of it and the longest with Math.Max. On a miss, set the current streak to 0.",
                Solution = """
                    bool[] hits = [true, true, false, true, true, true, false, true];

                    int current = 0;
                    int longest = 0;
                    foreach (bool hit in hits)
                    {
                        if (hit)
                        {
                            current++;
                            longest = Math.Max(longest, current);
                        }
                        else
                        {
                            current = 0;
                        }
                    }
                    Console.WriteLine($"Longest streak: {longest} hits");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.3.d1",
                Prompt = "Should heal every hero by 10 and print `40, 55, 22`. The compiler says **CS1656**: Cannot assign to 'h' because it is a 'foreach iteration variable'.",
                BrokenCode = """
                    int[] hp = [30, 45, 12];

                    foreach (int h in hp)
                    {
                        h += 10;
                    }

                    Console.WriteLine(string.Join(", ", hp));
                    """,
                ExpectedOutput = "40, 55, 22",
                Hint = "A foreach variable is a read-only copy. To change the array itself, loop over its indexes and assign to each element.",
                Solution = """
                    int[] hp = [30, 45, 12];

                    for (int i = 0; i < hp.Length; i++)
                    {
                        hp[i] += 10;
                    }

                    Console.WriteLine(string.Join(", ", hp));
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.3.d2",
                Prompt = "Should print `Warmest night: -2 degrees`. It prints `Warmest night: 0 degrees`.",
                BrokenCode = """
                    int[] nights = [-5, -2, -9, -4];

                    int warmest = 0;
                    foreach (int temperature in nights)
                    {
                        warmest = Math.Max(warmest, temperature);
                    }

                    Console.WriteLine($"Warmest night: {warmest} degrees");
                    """,
                ExpectedOutput = "Warmest night: -2 degrees",
                Hint = "0 isn't one of the nights, but it beats every one of them. Start with a value that really is in the array.",
                Solution = """
                    int[] nights = [-5, -2, -9, -4];

                    int warmest = nights[0];
                    foreach (int temperature in nights)
                    {
                        warmest = Math.Max(warmest, temperature);
                    }

                    Console.WriteLine($"Warmest night: {warmest} degrees");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When should you loop over an array with for instead of foreach?",
                null,
                ["When you need the index: to change elements, number them, or match two arrays", "Always: foreach is slower on arrays", "When the array holds strings", "When you only need each value"],
                0,
                "foreach gives you each value. for gives you the position too."),
            new QuizQuestion(
                "Why can't you assign to a foreach variable?",
                null,
                ["It's a copy of the element, so C# makes it read-only rather than let you think you changed the array", "Arrays can never be changed", "foreach variables are constants", "You can: it changes the element"],
                0,
                "Assigning to it is CS1656. Use for and assign to array[i]."),
            new QuizQuestion(
                "What's wrong with starting a maximum at 0?",
                null,
                ["If every value is negative, the answer is 0, which isn't in the array", "Nothing: 0 is always safe", "Math.Max doesn't accept 0", "It makes the loop skip the first element"],
                0,
                "Start with the first element instead, so the answer is always a real value."),
            new QuizQuestion(
                "`total` is the int 50 and `hits.Length` is 4. What is `total / hits.Length`?",
                null,
                ["12, because integer division drops the fraction", "12.5", "13, because it rounds", "An error: you can't divide by Length"],
                0,
                "(double)total / hits.Length gives 12.5."),
            new QuizQuestion(
                "What are parallel arrays?",
                null,
                ["Arrays kept in step, where the same index describes the same thing in each", "Arrays that are looped over at the same time on two threads", "Two arrays with the same values", "A two-dimensional array"],
                0,
                "names[i] and hp[i] are the same hero. Nothing stops them drifting out of step, which is why objects (unit 2.1) are usually better."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.3.c1", "foreach or for over an array?", "foreach when you only need each value. for when you need the index: to change elements, number them, go backwards or match two arrays."),
            new RecapCard("1.11.3.c2", "Can a foreach loop change the array's elements?", "Not through its variable: assigning to it is CS1656. Use a for loop and assign to array[i]."),
            new RecapCard("1.11.3.c3", "How do you find a maximum safely?", "Start with the first element, then compare every element with it, using Math.Max or >."),
            new RecapCard("1.11.3.c4", "How do you loop backwards over an array?", "for (int i = array.Length - 1; i >= 0; i--)"),
        ],
    };

    private static LessonContent SortReverseAndIndexOf() => new()
    {
        LessonId = "1.11.4",
        Concept = """
            Some jobs come up with arrays again and again: putting them in order, turning them round, finding where something is. You could write a loop for each, but .NET already has, in the `Array` class. You call these methods on `Array` itself and pass your array in, as in `Array.Sort(prices)`. They're **static** methods, which unit 2.5 explains.

            Think of the quartermaster of an armoury. You can ask her to sort a shelf by price, to turn a row round, or to tell you which hook the lantern hangs on. You could do each job yourself, item by item, but she's quicker, and she never miscounts.

            **The methods:**

            - `Array.Sort(prices)` puts the elements in **ascending** order: numbers from smallest to biggest, strings in alphabetical order. It sorts **in place**, changing the array you pass in, and returns nothing.
            - `Array.Reverse(prices)` turns the order round, also in place. Sort and then reverse, and you have **descending** order, biggest first.
            - `Array.IndexOf(bag, "Torch")` returns the index of the first element equal to `"Torch"`, or **-1** if there isn't one. `Array.LastIndexOf` searches from the end instead. A third argument says where to start: `Array.IndexOf(bag, "Potion", 3)` searches from index 3 onwards.
            - `Array.Sort(hp, names)` sorts **two arrays in step**: it sorts `hp`, and moves each element of `names` to wherever its partner in `hp` went. That's how to sort parallel arrays (lesson 1.11.3) without breaking them apart.
            - `Array.BinarySearch(prices, 40)` finds a value in a **sorted** array, far faster than `IndexOf` on a big array. On an unsorted array its answers are meaningless.
            - `Array.Fill(belt, 25)` sets every element to the same value.

            **Always check IndexOf's answer.** -1 isn't a valid index, so using the answer straight away crashes with an IndexOutOfRangeException when the item isn't there:

            ```
            int slot = Array.IndexOf(bag, "Lantern");
            if (slot == -1)
            {
                Console.WriteLine("No lantern.");
            }
            ```

            **Equal means exactly equal.** `IndexOf` compares strings exactly, so `"torch"` doesn't find `"Torch"`. `Sort` puts strings in alphabetical order using the rules of the current culture, which lessons 1.12.6 and 1.12.7 explore. For names that all start with a capital letter, it's plain A to Z.

            **Sorting changes the original.** Once sorted, the old order is gone. If you still need it, copy the array before sorting (lesson 1.11.9).

            **Common errors:**

            - **CS0029**: cannot implicitly convert type 'void' to 'int[]'. `int[] sorted = Array.Sort(prices);` expects an answer from a method that doesn't return one. Sort the array, then use the array.
            - Using `IndexOf`'s -1 as an index: an IndexOutOfRangeException.
            - Sorting one of two parallel arrays on its own, so names no longer match their health.
            - Reversing before sorting, which undoes nothing: the sort decides the final order.
            """,
        UnderTheHood = """
            **How Array.Sort sorts.** It uses an algorithm called **introsort**, short for introspective sort, which combines three others:

            1. Mostly it's **quicksort**: pick one element as a pivot, move everything smaller to its left and everything bigger to its right, then sort each side the same way. That's recursion, from unit 1.10.
            2. If the recursion goes too deep, more than about twice log₂ of the length, it switches that part to **heapsort**, which can never go badly. It's a depth limit, like lesson 1.10.4's safety net.
            3. Pieces of 16 elements or fewer are finished with **insertion sort**, which is the quickest way to sort a handful of things.

            **Not stable.** Introsort is **unstable**: elements that compare as equal can come out in a different order from the one they went in. If two heroes have the same health, `Array.Sort(hp, names)` doesn't promise which name comes first.

            **How fast?** Sorting `n` elements takes roughly `n` × log₂ `n` comparisons: about 10,000 for 1,000 elements, where simpler methods can take hundreds of thousands. Lessons 14.3.2 to 14.3.4 build sorting algorithms of your own.

            **Searching: one by one, or by halves.** `IndexOf` checks the elements one at a time from the start, a **linear search**: up to a million checks for a million elements. `BinarySearch` compares with the middle element and throws away the half that can't hold the value, again and again, so a million sorted elements need only about 20 checks. That's why it needs a sorted array: the halving only works if everything smaller is on the left. Lesson 14.3.1 compares the two.

            **What counts as equal.** `IndexOf` uses the element type's own idea of equality: the same number for numbers, and the same characters in the same case for strings. Unit 2.10 shows how your own types decide what equal means.
            """,
        Examples =
        [
            new WorkedExample(
                "Sorting the loot",
                """
                int[] prices = [40, 5, 120, 15, 60];

                Array.Sort(prices);
                Console.WriteLine($"Cheapest first: {string.Join(", ", prices)}");

                Array.Reverse(prices);
                Console.WriteLine($"Dearest first: {string.Join(", ", prices)}");
                Console.WriteLine($"Dearest item: {prices[0]} gold");
                """,
                """
                `Array.Sort(prices)` rearranges `prices` itself. There's no new array, and nothing to store: the next line prints the same array, now in order, `5, 15, 40, 60, 120`.

                `Array.Reverse(prices)` turns that round to `120, 60, 40, 15, 5`, so after sorting and reversing, `prices[0]` is the dearest item: `Dearest item: 120 gold`.

                Try swapping the order of the `Sort` and `Reverse` calls: the reverse happens first, and then the sort puts everything back in ascending order.
                """),
            new WorkedExample(
                "Finding an item",
                """
                string[] bag = ["Rope", "Torch", "Potion", "Map", "Potion"];

                Find("Potion");
                Find("Lantern");
                Console.WriteLine($"Last potion: slot {Array.LastIndexOf(bag, "Potion")}");

                void Find(string item)
                {
                    int slot = Array.IndexOf(bag, item);
                    if (slot == -1)
                    {
                        Console.WriteLine($"No {item} in the bag");
                    }
                    else
                    {
                        Console.WriteLine($"{item} is in slot {slot}");
                    }
                }
                """,
                """
                `Array.IndexOf` walks the bag from index 0 and stops at the first match.

                - `Find("Potion")` finds one at index 2, and stops looking: `Potion is in slot 2`.
                - `Find("Lantern")` checks all five and finds nothing, so it gets -1, and the `if` turns that into `No Lantern in the bag`.
                - `Array.LastIndexOf` searches from the end, so it finds the other potion: `Last potion: slot 4`.

                Try `Find("potion")`, all in lower case: it isn't found, because the comparison is exact.
                """),
            new WorkedExample(
                "Sorting two arrays in step",
                """
                string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                int[] hp = [42, 17, 30, 25];

                Array.Sort(hp, names);

                for (int i = 0; i < names.Length; i++)
                {
                    Console.WriteLine($"{names[i]}: {hp[i]} HP");
                }
                """,
                """
                `Array.Sort(hp, names)` sorts by the first array, the **keys**, and carries the second along with it. When 17 moves to the front, `Bram` moves to the front of `names` too.

                It prints `Bram: 17 HP`, `Dara: 25 HP`, `Cole: 30 HP` and `Ayla: 42 HP`: weakest first, with every name still beside its own health. Sorting `hp` on its own would have left the names in their old order, matched to the wrong numbers.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] steps = [3, 1, 2];
                Array.Sort(steps);
                Array.Reverse(steps);
                Console.WriteLine(string.Join(" ", steps));
                """,
                "What does this print?",
                ["3 2 1", "1 2 3", "2 1 3", "3 1 2"],
                0,
                "Sort gives 1 2 3, and Reverse turns it round."),
            new PredictQuestion(
                """
                string[] bag = ["Rope", "Torch"];
                Console.WriteLine(Array.IndexOf(bag, "torch"));
                """,
                "What does this print?",
                ["-1", "1", "0", "2"],
                0,
                "IndexOf compares exactly, and \"torch\" isn't \"Torch\", so it isn't found."),
            new PredictQuestion(
                """
                int[] rolls = [4, 7, 4, 9];
                Console.WriteLine(Array.IndexOf(rolls, 4));
                Console.WriteLine(Array.LastIndexOf(rolls, 4));
                """,
                "What does this print?",
                ["0, then 2", "0, then 0", "1, then 3", "2, then 0"],
                0,
                "IndexOf finds the first 4 at index 0. LastIndexOf searches from the end and finds the one at index 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Sort the rolls",
                Prompt = "Sort `rolls` with `Array.Sort` before it's printed, so the program prints `2, 5, 9, 14`.",
                StarterCode = """
                    int[] rolls = [14, 2, 9, 5];

                    // Sort the rolls here.

                    Console.WriteLine(string.Join(", ", rolls));
                    """,
                ExpectedOutput = "2, 5, 9, 14",
                MustContain = ["Array.Sort(rolls)"],
                Hint = "One line: Array.Sort(rolls);. It changes rolls itself, so the existing WriteLine prints the sorted array.",
                Solution = """
                    int[] rolls = [14, 2, 9, 5];

                    Array.Sort(rolls);

                    Console.WriteLine(string.Join(", ", rolls));
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Richest first",
                Prompt = "Put the dragons' hoards in descending order, biggest first, with `Array.Sort` and `Array.Reverse`. The program should print `1200, 640, 300, 75`.",
                StarterCode = """
                    int[] hoards = [300, 1200, 75, 640];

                    // Put the hoards in descending order.

                    Console.WriteLine(string.Join(", ", hoards));
                    """,
                ExpectedOutput = "1200, 640, 300, 75",
                MustContain = ["Array.Sort(hoards)", "Array.Reverse(hoards)"],
                Hint = "Sort first, smallest to biggest. Then reverse.",
                Solution = """
                    int[] hoards = [300, 1200, 75, 640];

                    Array.Sort(hoards);
                    Array.Reverse(hoards);

                    Console.WriteLine(string.Join(", ", hoards));
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Where's the key?",
                Prompt = "Write `void Search(string item)`, which uses `Array.IndexOf` to find `item` in the chest. Print `Key: slot 1` when it's found, with the real slot, or `Dagger: not here` when `IndexOf` gives -1.",
                StarterCode = """
                    string[] chest = ["Coins", "Key", "Ring", "Scroll"];

                    Search("Key");
                    Search("Scroll");
                    Search("Dagger");

                    // Write Search here.
                    """,
                ExpectedOutput = "Key: slot 1\nScroll: slot 3\nDagger: not here",
                MustContain = ["Array.IndexOf(chest, item)", "-1"],
                Hint = "Store the answer of Array.IndexOf(chest, item) in a variable, then use an if to check for -1 before printing.",
                Solution = """
                    string[] chest = ["Coins", "Key", "Ring", "Scroll"];

                    Search("Key");
                    Search("Scroll");
                    Search("Dagger");

                    void Search(string item)
                    {
                        int slot = Array.IndexOf(chest, item);
                        if (slot == -1)
                        {
                            Console.WriteLine($"{item}: not here");
                        }
                        else
                        {
                            Console.WriteLine($"{item}: slot {slot}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Alphabetical roster",
                Prompt = "Sort the party into alphabetical order, then print each name on its own line with a `foreach`: `Ayla`, `Bram`, `Cole`, `Dara`.",
                StarterCode = """
                    string[] party = ["Cole", "Ayla", "Dara", "Bram"];

                    // Sort the party, then print each name.
                    """,
                ExpectedOutput = "Ayla\nBram\nCole\nDara",
                MustContain = ["Array.Sort(party)", "foreach ("],
                Hint = "Array.Sort works on strings too, putting them in alphabetical order.",
                Solution = """
                    string[] party = ["Cole", "Ayla", "Dara", "Bram"];

                    Array.Sort(party);
                    foreach (string hero in party)
                    {
                        Console.WriteLine(hero);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The leaderboard",
                Prompt = "Rank the heroes by score, highest first. Sort `scores` and `names` together with `Array.Sort(scores, names)`, then reverse **both** arrays, then print `1. Bram (920)`, `2. Ayla (740)` and `3. Cole (610)`.",
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] scores = [740, 920, 610];

                    // Sort, reverse, then print the leaderboard.
                    """,
                ExpectedOutput = "1. Bram (920)\n2. Ayla (740)\n3. Cole (610)",
                MustContain = ["Array.Sort(scores, names)", "Array.Reverse(scores)", "Array.Reverse(names)"],
                Hint = "Reversing only one array would pull them out of step again. Then a for loop prints i + 1, names[i] and scores[i].",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] scores = [740, 920, 610];

                    Array.Sort(scores, names);
                    Array.Reverse(scores);
                    Array.Reverse(names);

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {names[i]} ({scores[i]})");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The middle roll",
                Prompt = "Sort the rolls, then print the lowest, the highest and the **median**, the middle value of the sorted rolls: `Lowest: 3`, `Highest: 17` and `Median: 11`. For an odd number of rolls, the middle index is `rolls.Length / 2`.",
                StarterCode = """
                    int[] rolls = [11, 3, 17, 8, 14];

                    // Sort, then print the lowest, highest and median.
                    """,
                ExpectedOutput = "Lowest: 3\nHighest: 17\nMedian: 11",
                MustContain = ["Array.Sort(rolls)", "rolls.Length / 2", "rolls.Length - 1"],
                Hint = "After sorting, the lowest is at index 0 and the highest at the last index. Five rolls have their middle at index 5 / 2, which is 2.",
                Solution = """
                    int[] rolls = [11, 3, 17, 8, 14];

                    Array.Sort(rolls);
                    Console.WriteLine($"Lowest: {rolls[0]}");
                    Console.WriteLine($"Highest: {rolls[rolls.Length - 1]}");
                    Console.WriteLine($"Median: {rolls[rolls.Length / 2]}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every potion",
                Prompt = "Find every potion with `Array.IndexOf`, without a `for` or `foreach` loop. Find the first, then keep searching from one past the last one found, using the start-index argument, until `IndexOf` gives -1. Print `Potion in slot 0` for each one found, then `3 potions in all`.",
                StarterCode = """
                    string[] bag = ["Potion", "Rope", "Potion", "Map", "Potion", "Torch"];

                    // Find every potion.
                    """,
                ExpectedOutput = "Potion in slot 0\nPotion in slot 2\nPotion in slot 4\n3 potions in all",
                MustContain = ["Array.IndexOf(bag, \"Potion\", ", "while ("],
                MustNotContain = ["for (", "foreach ("],
                Hint = "int slot = Array.IndexOf(bag, \"Potion\"); then while (slot != -1): print, count, and search again from slot + 1.",
                Solution = """
                    string[] bag = ["Potion", "Rope", "Potion", "Map", "Potion", "Torch"];

                    int count = 0;
                    int slot = Array.IndexOf(bag, "Potion");
                    while (slot != -1)
                    {
                        Console.WriteLine($"Potion in slot {slot}");
                        count++;
                        slot = Array.IndexOf(bag, "Potion", slot + 1);
                    }
                    Console.WriteLine($"{count} potions in all");
                    """,
            },
            new Exercise
            {
                Id = "1.11.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Binary search by hand",
                Prompt = """
                    Write your own binary search, with recursion and no loops: `int Find(int[] sorted, int value, int low, int high)`, which searches `sorted` from index `low` to index `high`, both included.

                    1. If `low > high`, nothing is left to search: return -1.
                    2. Otherwise, look at the middle index, `int mid = (low + high) / 2;`. If `sorted[mid]` is the value, return `mid`.
                    3. If `sorted[mid]` is bigger than the value, search the left half: `low` to `mid - 1`. Otherwise search the right half: `mid + 1` to `high`.

                    The last line checks your answer against `Array.BinarySearch`. The program should print `4`, `0`, `7`, `-1` and `4`.
                    """,
                StarterCode = """
                    int[] prices = [5, 12, 18, 25, 40, 60, 75, 120];

                    Console.WriteLine(Find(prices, 40, 0, prices.Length - 1));
                    Console.WriteLine(Find(prices, 5, 0, prices.Length - 1));
                    Console.WriteLine(Find(prices, 120, 0, prices.Length - 1));
                    Console.WriteLine(Find(prices, 50, 0, prices.Length - 1));
                    Console.WriteLine(Array.BinarySearch(prices, 40));

                    // Write Find here.
                    """,
                ExpectedOutput = "4\n0\n7\n-1\n4",
                MustContain = ["Find(sorted, value, low, mid - 1)", "Find(sorted, value, mid + 1, high)"],
                MustNotContain = ["for (", "while (", "IndexOf"],
                Hint = "Two base cases (nothing left, and found it), then a recursive call on whichever half could still hold the value. Each call halves the range, so 8 prices need at most 4 looks at a middle element.",
                Solution = """
                    int[] prices = [5, 12, 18, 25, 40, 60, 75, 120];

                    Console.WriteLine(Find(prices, 40, 0, prices.Length - 1));
                    Console.WriteLine(Find(prices, 5, 0, prices.Length - 1));
                    Console.WriteLine(Find(prices, 120, 0, prices.Length - 1));
                    Console.WriteLine(Find(prices, 50, 0, prices.Length - 1));
                    Console.WriteLine(Array.BinarySearch(prices, 40));

                    int Find(int[] sorted, int value, int low, int high)
                    {
                        if (low > high)
                        {
                            return -1;
                        }
                        int mid = (low + high) / 2;
                        if (sorted[mid] == value)
                        {
                            return mid;
                        }
                        return sorted[mid] > value
                            ? Find(sorted, value, low, mid - 1)
                            : Find(sorted, value, mid + 1, high);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.4.d1",
                Prompt = "There's no lantern in the bag, so this should print `No lantern in the bag`. It crashes with **IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    string[] bag = ["Rope", "Torch", "Map"];

                    int slot = Array.IndexOf(bag, "Lantern");
                    Console.WriteLine($"Found: {bag[slot]}");
                    """,
                ExpectedOutput = "No lantern in the bag",
                Hint = "What does IndexOf give back when the item isn't there? Check for it before using slot as an index.",
                Solution = """
                    string[] bag = ["Rope", "Torch", "Map"];

                    int slot = Array.IndexOf(bag, "Lantern");
                    if (slot == -1)
                    {
                        Console.WriteLine("No lantern in the bag");
                    }
                    else
                    {
                        Console.WriteLine($"Found: {bag[slot]}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.4.d2",
                Prompt = "Should list the prices dearest first: `120, 40, 15, 5`. It prints `5, 15, 40, 120`.",
                BrokenCode = """
                    int[] prices = [40, 5, 120, 15];

                    Array.Reverse(prices);
                    Array.Sort(prices);

                    Console.WriteLine(string.Join(", ", prices));
                    """,
                ExpectedOutput = "120, 40, 15, 5",
                Hint = "Whatever order the array is in, Sort leaves it smallest first. Which call should come last?",
                Solution = """
                    int[] prices = [40, 5, 120, 15];

                    Array.Sort(prices);
                    Array.Reverse(prices);

                    Console.WriteLine(string.Join(", ", prices));
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.4.d3",
                Prompt = "Should print `5, 15, 40, 120`. The compiler says **CS0029**: Cannot implicitly convert type 'void' to 'int[]'.",
                BrokenCode = """
                    int[] prices = [40, 5, 120, 15];

                    int[] sorted = Array.Sort(prices);

                    Console.WriteLine(string.Join(", ", sorted));
                    """,
                ExpectedOutput = "5, 15, 40, 120",
                Hint = "Array.Sort doesn't hand back a new array: it sorts the one you give it. Call it on its own line, then print prices.",
                Solution = """
                    int[] prices = [40, 5, 120, 15];

                    Array.Sort(prices);

                    Console.WriteLine(string.Join(", ", prices));
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `Array.Sort(prices)` give back?",
                null,
                ["Nothing: it sorts prices itself, in place", "A new, sorted array", "The smallest price", "true if anything moved"],
                0,
                "Sort returns void. Storing its answer is CS0029."),
            new QuizQuestion(
                "What does `Array.IndexOf` give back when the value isn't in the array?",
                null,
                ["-1", "0", "null", "It throws an exception"],
                0,
                "-1 can never be a real index, so it means \"not found\". Check for it before using the answer."),
            new QuizQuestion(
                "How do you sort an array biggest first?",
                null,
                ["Array.Sort, then Array.Reverse", "Array.Reverse on its own", "Array.Reverse, then Array.Sort", "Array.Sort with a second argument of -1"],
                0,
                "Sort makes it smallest first, and Reverse turns that round."),
            new QuizQuestion(
                "What does `Array.Sort(hp, names)` do?",
                null,
                ["Sorts hp, and moves each of names' elements to match", "Sorts both arrays separately", "Sorts names alphabetically, then hp", "Copies hp into names"],
                0,
                "The first array is the keys, and the second is carried along, so parallel arrays stay in step."),
            new QuizQuestion(
                "Why must an array be sorted before `Array.BinarySearch`?",
                null,
                ["It compares with the middle and discards half, which only works if smaller values are on the left", "It sorts the array first anyway", "It only reads the first half", "It's slower on sorted arrays"],
                0,
                "On an unsorted array, the half it throws away might hold the value."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.4.c1", "What do Array.Sort and Array.Reverse return?", "Nothing. Both change the array in place. Sort then Reverse gives biggest first."),
            new RecapCard("1.11.4.c2", "What does Array.IndexOf return?", "The index of the first matching element, or -1 if there isn't one. Check for -1 before using it."),
            new RecapCard("1.11.4.c3", "How do you sort parallel arrays together?", "Array.Sort(keys, items) sorts keys and moves items' elements to match."),
            new RecapCard("1.11.4.c4", "How does Array.Sort work?", "Introsort: quicksort, with a depth limit that switches to heapsort, and insertion sort for small pieces. It isn't stable."),
        ],
    };

    private static LessonContent IndicesAndRanges() => new()
    {
        LessonId = "1.11.5",
        Concept = """
            `route[route.Length - 1]` reads the last element, but it's long, it repeats the array's name, and it's easy to get wrong. C# has a shorter way to count from the end, and a way to take a whole slice of an array at once.

            **Counting from the end with ^.** `^1` means "1 from the end": `route[^1]` is the last element, and `route[^2]` the one before it. In general, `^n` means the same as `Length - n`. So `^0` is the end itself, one place past the last element, and `route[^0]` crashes, just like `route[route.Length]`.

            A position like `^1` is a value of the type **Index**, so you can store one in a variable and use it on any array: `Index last = ^1;`.

            **Ranges with ..** Two positions with `..` between them make a **range**: `rolls[1..4]` gives the elements from index 1 up to, **but not including**, index 4. That's indexes 1, 2 and 3: always `end - start` elements. Either side can be left out:

            - `rolls[..3]` is the first three.
            - `rolls[2..]` is everything from index 2 to the end.
            - `rolls[^3..]` is the last three.
            - `rolls[1..^1]` is everything except the first and the last.
            - `rolls[..]` is all of them.

            A range is a value of the type **Range**: `Range firstThree = ..3;`.

            Think of a shelf of books with the gaps between them numbered, starting with gap 0 at the left end. `1..4` means "from gap 1 to gap 4", and you take the books between them: three books. `^1` is the gap one book in from the right end. Counting gaps rather than books is why the end of a range isn't included, and why `^0` is past the last book.

            **A slice is a new array.** `rolls[..3]` makes a new array and copies three elements into it. Changing the slice doesn't change `rolls`, and changing `rolls` afterwards doesn't change the slice. (Spans, in unit 13.3, can look at part of an array without copying.)

            **Strings slice too.** `"Emberfall"[..5]` is `"Ember"`, `name[^1]` is the last char, and `name[1..]` is everything after the first letter. A string slice is a new string.

            **Out of range.** A range that runs past either end, or that ends before it starts, throws an **ArgumentOutOfRangeException** as the program runs. `^1` on an empty array is an IndexOutOfRangeException, like any index that isn't there.

            **Not the other ^.** Inside square brackets, `^` means "from the end". Between two numbers, as in `5 ^ 3`, it's the bitwise exclusive-or of lesson 1.4.8. The compiler tells them apart by where they are. And `..` has a second job inside a collection expression, which lesson 1.11.8 shows.

            **Common errors:**

            - Expecting the end of a range to be included: `rolls[0..2]` has two elements, not three.
            - `rolls[^0]`, which is one past the end: an IndexOutOfRangeException.
            - A slice that runs past the end, like `rolls[3..10]` on an array of 5: an ArgumentOutOfRangeException.
            - **CS0029**: cannot implicitly convert type 'int[]' to 'int', from `int last = rolls[^1..];`. A range always gives an array, even of one element. `rolls[^1]` gives the element itself.
            """,
        UnderTheHood = """
            **Index and Range are small structs.** `^1` is shorthand for `new Index(1, fromEnd: true)`, and `1..4` for `new Range(1, 4)`. Both types live in the `System` namespace, and both arrived with C# 8.

            **On an array, ^ costs nothing.** The compiler turns an `Index` into an ordinary position before reading: `route[^1]` does exactly the same work as `route[route.Length - 1]`.

            **A range on an array is a copy.** `rolls[1..4]` compiles to a call to `RuntimeHelpers.GetSubArray`, which works out the start and length, makes a new array of that length and copies the elements in. On a string, a range becomes a call to `Substring`, which makes a new string. That's convenient, but each slice is a new object for the garbage collector to clean up later. In code that runs millions of times, index arithmetic or spans (unit 13.3) avoid the copying.

            **Your own types can join in.** The compiler gives `^` to any type that has a `Length` or `Count` and an `int` indexer, and gives ranges to any type that also has a `Slice(int start, int length)` method. That's how `List<T>` (unit 3.1) and spans support `^1`, and unit 2.11 shows how to write indexers of your own.
            """,
        Examples =
        [
            new WorkedExample(
                "Counting from the end",
                """
                string[] route = ["Ashford", "Mill Road", "Grey Ford", "Hollowmere"];
                Console.WriteLine($"Destination: {route[^1]}");
                Console.WriteLine($"Last stop before it: {route[^2]}");

                Index last = ^1;
                int[] hp = [50, 40, 30];
                Console.WriteLine($"Last hero's HP: {hp[last]}");
                """,
                """
                `^1` is the last element and `^2` the one before, so the route prints `Destination: Hollowmere` and `Last stop before it: Grey Ford`.

                `last` stores the position "1 from the end" in a variable of type `Index`. It isn't tied to `route`: used on `hp`, which has only three elements, it finds 30.

                Add a stop to the end of the route, and both lines follow it, with no `Length` arithmetic to update.
                """),
            new WorkedExample(
                "Slices",
                """
                int[] rolls = [4, 15, 8, 20, 11, 6];

                Console.WriteLine($"First three: {string.Join(", ", rolls[..3])}");
                Console.WriteLine($"Last two: {string.Join(", ", rolls[^2..])}");
                Console.WriteLine($"Middle: {string.Join(", ", rolls[1..^1])}");
                Console.WriteLine($"Indexes 2 to 4: {string.Join(", ", rolls[2..5])}");
                """,
                """
                Each range picks out a new array, which `string.Join` turns into text.

                - `..3` starts at the beginning and stops before index 3: `4, 15, 8`.
                - `^2..` starts 2 from the end and runs to the end: `11, 6`.
                - `1..^1` drops one element from each end: `15, 8, 20, 11`.
                - `2..5` takes indexes 2, 3 and 4, because the end isn't included: `8, 20, 11`.

                Try `rolls[2..2]`: start and end are the same, so it's an empty array, and the line prints nothing after the colon.
                """),
            new WorkedExample(
                "A slice is a copy, and strings slice too",
                """
                int[] hp = [50, 40, 30];
                int[] front = hp[..2];
                front[0] = 1;
                Console.WriteLine($"front: {string.Join(", ", front)}");
                Console.WriteLine($"hp: {string.Join(", ", hp)}");

                string title = "Emberfall";
                Console.WriteLine(title[..5]);
                Console.WriteLine(title[^4..]);
                Console.WriteLine(title[^1]);
                """,
                """
                `hp[..2]` copies the first two elements into a new array, `front`. Changing `front[0]` changes only the copy: `front` is `1, 40`, and `hp` is still `50, 40, 30`.

                Strings take ranges and `^` too:

                - `title[..5]` is the first five chars: `Ember`.
                - `title[^4..]` is the last four: `fall`.
                - `title[^1]` is a single char, the last one: `l`.

                Notice the difference: a range gives a string, while an index gives one char.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] gold = [10, 20, 30, 40, 50];
                Console.WriteLine(string.Join(",", gold[1..3]));
                """,
                "What does this print?",
                ["20,30", "20,30,40", "10,20,30", "30,40"],
                0,
                "1..3 starts at index 1 and stops before index 3, so it's indexes 1 and 2."),
            new PredictQuestion(
                """
                int[] gold = [10, 20, 30, 40, 50];
                Console.WriteLine(gold[^2]);
                """,
                "What does this print?",
                ["40", "30", "20", "It crashes"],
                0,
                "^2 is the same as Length - 2, which is index 3."),
            new PredictQuestion(
                """
                int[] hp = [10, 20, 30];
                int[] firstTwo = hp[..2];
                firstTwo[0] = 99;
                Console.WriteLine(hp[0]);
                """,
                "What does this print?",
                ["10", "99", "20", "Error CS0029"],
                0,
                "A range makes a new array. Changing it leaves hp alone."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Journey's end",
                Prompt = "Print `Setting out from Ashford` and `Arriving at Hollowmere`. Read the last stop with `^1`, not with `Length`.",
                StarterCode = """
                    string[] route = ["Ashford", "Mill Road", "Grey Ford", "Hollowmere"];

                    // Print where the journey starts and ends.
                    """,
                ExpectedOutput = "Setting out from Ashford\nArriving at Hollowmere",
                MustContain = ["route[^1]"],
                MustNotContain = ["Length", "route[3]"],
                Hint = "route[0] is the first stop, and route[^1] is the last, however many stops there are.",
                Solution = """
                    string[] route = ["Ashford", "Mill Road", "Grey Ford", "Hollowmere"];

                    Console.WriteLine($"Setting out from {route[0]}");
                    Console.WriteLine($"Arriving at {route[^1]}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The top three",
                Prompt = "The scores are already sorted, highest first. Use ranges to print `Top three: 920, 870, 790` and `The rest: 640, 610`, joining each slice with `string.Join`.",
                StarterCode = """
                    int[] scores = [920, 870, 790, 640, 610];

                    // Print the top three, then the rest.
                    """,
                ExpectedOutput = "Top three: 920, 870, 790\nThe rest: 640, 610",
                MustContain = ["scores[..3]", "scores[3..]"],
                Hint = "..3 is the first three, and 3.. is everything from index 3 to the end.",
                Solution = """
                    int[] scores = [920, 870, 790, 640, 610];

                    Console.WriteLine($"Top three: {string.Join(", ", scores[..3])}");
                    Console.WriteLine($"The rest: {string.Join(", ", scores[3..])}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Words within words",
                Prompt = "Use ranges on the two strings to print `Ember` and `fall` from `title`, then `Hollow` and `mere` from `town`, each on its own line. Take `fall` and `mere` with `^`, counting from the end.",
                StarterCode = """
                    string title = "Emberfall";
                    string town = "Hollowmere";

                    // Print the four words.
                    """,
                ExpectedOutput = "Ember\nfall\nHollow\nmere",
                MustContain = ["title[..5]", "title[^4..]", "town[..6]", "town[^4..]"],
                Hint = "Ember is the first five chars of Emberfall. fall is the last four. Hollow is the first six chars of Hollowmere.",
                Solution = """
                    string title = "Emberfall";
                    string town = "Hollowmere";

                    Console.WriteLine(title[..5]);
                    Console.WriteLine(title[^4..]);
                    Console.WriteLine(town[..6]);
                    Console.WriteLine(town[^4..]);
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The middle of the march",
                Prompt = "A scout leads the column and a rearguard follows it. Print just the heroes in between, `Heroes in the middle: Ayla, Bram, Cole`, with one range that drops the first and last.",
                StarterCode = """
                    string[] column = ["Scout", "Ayla", "Bram", "Cole", "Rearguard"];

                    // Print the heroes between the scout and the rearguard.
                    """,
                ExpectedOutput = "Heroes in the middle: Ayla, Bram, Cole",
                MustContain = ["column[1..^1]"],
                Hint = "Start at index 1, and stop 1 from the end.",
                Solution = """
                    string[] column = ["Scout", "Ayla", "Bram", "Cole", "Rearguard"];

                    Console.WriteLine($"Heroes in the middle: {string.Join(", ", column[1..^1])}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The latest news",
                Prompt = "The combat log keeps every line, but the screen only shows the latest three. Print `Last 3 entries:`, then loop with `foreach` over a range holding the last three entries, printing each.",
                StarterCode = """
                    string[] log =
                    [
                        "You enter the crypt.",
                        "A rat squeaks.",
                        "Bram lights a torch.",
                        "Ayla hits the ghoul for 14.",
                        "The ghoul staggers.",
                        "Cole heals Bram for 20.",
                    ];

                    // Print the last three entries.
                    """,
                ExpectedOutput = "Last 3 entries:\nAyla hits the ghoul for 14.\nThe ghoul staggers.\nCole heals Bram for 20.",
                MustContain = ["log[^3..]", "foreach ("],
                Hint = "^3.. starts three from the end and runs to the end. foreach works on the slice like any other array.",
                Solution = """
                    string[] log =
                    [
                        "You enter the crypt.",
                        "A rat squeaks.",
                        "Bram lights a torch.",
                        "Ayla hits the ghoul for 14.",
                        "The ghoul staggers.",
                        "Cole heals Bram for 20.",
                    ];

                    Console.WriteLine("Last 3 entries:");
                    foreach (string entry in log[^3..])
                    {
                        Console.WriteLine(entry);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Split the loot",
                Prompt = "Ayla takes the first half of the loot and Bram the second. Work out `int half = loot.Length / 2;`, then use ranges with `half` to slice the loot, and `Total` to add up each share. The program should print `Ayla takes 40, 15, 25 (80 gold)` and `Bram takes 60, 10, 30 (100 gold)`.",
                StarterCode = """
                    int[] loot = [40, 15, 25, 60, 10, 30];

                    // Split the loot in half and print each share.

                    int Total(int[] items)
                    {
                        int sum = 0;
                        foreach (int item in items)
                        {
                            sum += item;
                        }
                        return sum;
                    }
                    """,
                ExpectedOutput = "Ayla takes 40, 15, 25 (80 gold)\nBram takes 60, 10, 30 (100 gold)",
                MustContain = ["loot[..half]", "loot[half..]"],
                MustNotContain = ["[..3]", "[3..]"],
                Hint = "..half is the first half and half.. the rest. Store each slice in an int[] variable, so you can both join it and total it.",
                Solution = """
                    int[] loot = [40, 15, 25, 60, 10, 30];

                    int half = loot.Length / 2;
                    int[] ayla = loot[..half];
                    int[] bram = loot[half..];
                    Console.WriteLine($"Ayla takes {string.Join(", ", ayla)} ({Total(ayla)} gold)");
                    Console.WriteLine($"Bram takes {string.Join(", ", bram)} ({Total(bram)} gold)");

                    int Total(int[] items)
                    {
                        int sum = 0;
                        foreach (int item in items)
                        {
                            sum += item;
                        }
                        return sum;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Pages of the atlas",
                Prompt = """
                    The atlas lists places three to a page. Loop with `for (int start = 0; start < atlas.Length; start += PageSize)`, and print each page as a range from `start` to `end`. The last page may be short, so work out `end` with `Math.Min`, so it never runs past `atlas.Length`. The program should print:

                    ```
                    Page 1: Ashford, Grey Ford, Hollowmere
                    Page 2: Mill Road, Old Keep, Thornwood
                    Page 3: Wyrm Fen
                    ```
                    """,
                StarterCode = """
                    const int PageSize = 3;
                    string[] atlas = ["Ashford", "Grey Ford", "Hollowmere", "Mill Road", "Old Keep", "Thornwood", "Wyrm Fen"];

                    // Print the atlas a page at a time.
                    """,
                ExpectedOutput = "Page 1: Ashford, Grey Ford, Hollowmere\nPage 2: Mill Road, Old Keep, Thornwood\nPage 3: Wyrm Fen",
                MustContain = ["atlas[start..end]", "Math.Min("],
                Hint = "end is start + PageSize, unless that's past the end of the array. The page number is start / PageSize + 1.",
                Solution = """
                    const int PageSize = 3;
                    string[] atlas = ["Ashford", "Grey Ford", "Hollowmere", "Mill Road", "Old Keep", "Thornwood", "Wyrm Fen"];

                    for (int start = 0; start < atlas.Length; start += PageSize)
                    {
                        int end = Math.Min(start + PageSize, atlas.Length);
                        Console.WriteLine($"Page {start / PageSize + 1}: {string.Join(", ", atlas[start..end])}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Mirror words",
                Prompt = "A word is mirrored if it reads the same backwards. Write `bool IsMirrored(string word)` recursively, with no loops. A word of 1 letter or fewer is mirrored. Any other word is mirrored if its first letter, `word[0]`, matches its last, `word[^1]`, and the word without them, `word[1..^1]`, is mirrored too. The program should print `level: True`, `rotor: True`, `ember: False`, `abba: True` and `a: True`.",
                StarterCode = """
                    Check("level");
                    Check("rotor");
                    Check("ember");
                    Check("abba");
                    Check("a");

                    void Check(string word) => Console.WriteLine($"{word}: {IsMirrored(word)}");

                    // Write IsMirrored here.
                    """,
                ExpectedOutput = "level: True\nrotor: True\nember: False\nabba: True\na: True",
                MustContain = ["word[^1]", "IsMirrored(word[1..^1])"],
                MustNotContain = ["for (", "while ("],
                Hint = "The base case gives true. Otherwise, combine the comparison of the two ends and the recursive call with &&: short-circuiting skips the recursive call as soon as a pair doesn't match.",
                Solution = """
                    Check("level");
                    Check("rotor");
                    Check("ember");
                    Check("abba");
                    Check("a");

                    void Check(string word) => Console.WriteLine($"{word}: {IsMirrored(word)}");

                    bool IsMirrored(string word) => word.Length <= 1 || (word[0] == word[^1] && IsMirrored(word[1..^1]));
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.5.d1",
                Prompt = "Should print the newest entry, `Latest: Dawn breaks.` It crashes with **IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    string[] log = ["You wake.", "A wolf howls.", "Dawn breaks."];

                    Console.WriteLine($"Latest: {log[^0]}");
                    """,
                ExpectedOutput = "Latest: Dawn breaks.",
                Hint = "^n is Length - n. Which n gives the last index?",
                Solution = """
                    string[] log = ["You wake.", "A wolf howls.", "Dawn breaks."];

                    Console.WriteLine($"Latest: {log[^1]}");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.5.d2",
                Prompt = "Should print `First three: 6, 3, 5`. It prints `First three: 6, 3`.",
                BrokenCode = """
                    int[] rolls = [6, 3, 5, 2, 4];

                    int[] firstThree = rolls[0..2];
                    Console.WriteLine($"First three: {string.Join(", ", firstThree)}");
                    """,
                ExpectedOutput = "First three: 6, 3, 5",
                Hint = "A range stops before its end, so it holds end - start elements. How many does 0..2 hold?",
                Solution = """
                    int[] rolls = [6, 3, 5, 2, 4];

                    int[] firstThree = rolls[..3];
                    Console.WriteLine($"First three: {string.Join(", ", firstThree)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `route[^1]`?",
                null,
                ["The last element", "The first element", "The element at index 1", "One place past the end"],
                0,
                "^1 is Length - 1. ^0 would be one past the end."),
            new QuizQuestion(
                "How many elements are in `rolls[2..5]`?",
                null,
                ["3: indexes 2, 3 and 4", "4: indexes 2 to 5", "5", "2"],
                0,
                "The end of a range isn't included, so it's always end - start elements."),
            new QuizQuestion(
                "You change an element of `hp[..2]`. What happens to `hp`?",
                null,
                ["Nothing: the slice is a new array", "The same element of hp changes", "It's a compiler error: slices are read-only", "hp loses its first two elements"],
                0,
                "A range on an array copies the elements into a new array."),
            new QuizQuestion(
                "What does `rolls[1..^1]` give?",
                null,
                ["Every element except the first and the last", "Just the first and the last", "Every element", "The element at index 1"],
                0,
                "It starts at index 1 and stops 1 from the end."),
            new QuizQuestion(
                "What happens with `rolls[3..10]` when `rolls` has 5 elements?",
                null,
                ["An ArgumentOutOfRangeException as the program runs", "It gives the 2 elements that exist", "A compiler error", "An empty array"],
                0,
                "A range must fit inside the array. Math.Min can keep its end in bounds."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.5.c1", "What does ^n mean as an index?", "n from the end: ^1 is the last element, the same as Length - 1. ^0 is one past the end."),
            new RecapCard("1.11.5.c2", "What does start..end give?", "The elements from start up to but not including end: end - start of them. Leave out a side to run to that end."),
            new RecapCard("1.11.5.c3", "Is an array slice a copy?", "Yes. rolls[1..3] makes a new array, so changing it leaves the original alone."),
            new RecapCard("1.11.5.c4", "Do ^ and .. work on strings?", "Yes. \"Emberfall\"[..5] is \"Ember\", and name[^1] is the last char."),
        ],
    };

    private static LessonContent MultidimensionalArrays() => new()
    {
        LessonId = "1.11.6",
        Concept = """
            Some data comes in a grid: a dungeon map, a game board, a table with rows and columns. A **multidimensional array** holds a grid directly. `int[,] grid = new int[3, 4];` makes 3 rows of 4 columns, 12 elements in all, each starting at 0. `grid[1, 2]` is the element in row 1, column 2.

            The comma inside the brackets is what gives it two dimensions. `int[,]` is a two-dimensional array of ints, also called a **rectangular array**, because every row has the same length. Its number of dimensions is its **rank**: 2. Add another comma, `int[,,]`, and you have rank 3, which could hold every floor of a tower, each one a grid.

            Think of the windows on the front of a tall inn. To point at one, you say which floor and which window along: two numbers. A one-dimensional array is a single row of windows; a two-dimensional array is the whole front of the building.

            **Sizes:**

            - `grid.GetLength(0)` is the size of dimension 0: the number of rows, 3.
            - `grid.GetLength(1)` is the size of dimension 1: the number of columns, 4.
            - `grid.Length` is the total number of elements: 3 × 4 = 12.
            - `grid.Rank` is the number of dimensions: 2.

            **Giving it values.** Collection expressions only make one-dimensional arrays, so a grid uses an initializer, with a pair of braces for each row:

            ```
            int[,] gold =
            {
                { 10, 0, 25 },
                { 0, 40, 5 },
            };
            ```

            That's 2 rows of 3 columns. `new int[,] { ... }` works too, and every row must have the same number of values.

            **Rows and columns, y and x.** By convention, the first index is the row and the second is the column. On a map, the row says how far down (y), and the column how far across (x). So the position (x, y) is `map[y, x]`, with y first. Mixing the two up is the most common bug with grids.

            **Looping over a grid** takes nested loops, rows outside and columns inside (lesson 1.8.6):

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

            A `foreach` over a grid visits every element, row by row, but doesn't tell you where each one is.

            **Neighbours.** The cells next to `[row, col]` are `[row - 1, col]` to the north, `[row + 1, col]` to the south, `[row, col - 1]` to the west and `[row, col + 1]` to the east. On the edge of the grid, some of them don't exist, so check each one is in bounds before reading it.

            **Common errors:**

            - **CS0022**: wrong number of indices inside []; expected 2. A grid needs both indexes: `gold[1, 2]`, not `gold[1]` or `gold[1][2]`.
            - `map[x, y]` instead of `map[y, x]`: the wrong cell, or an IndexOutOfRangeException when the grid isn't square.
            - `GetLength(0)` for both loops: fine on a square grid, wrong on any other.
            - Using `Length` as the number of rows. It's the number of elements.
            - A collection expression for a grid, like `[[1, 2], [3, 4]]`: it doesn't compile, because collection expressions can't make multidimensional arrays.
            """,
        UnderTheHood = """
            **One block, row after row.** A two-dimensional array is stored as a single block of memory, with row 0's elements first, then row 1's, and so on. This is called **row-major order**. Element `[r, c]` sits at position `r × columns + c` in the block: the same formula lesson 1.8.7 used to keep a map in a single string. It's why loops with the rows outside and the columns inside read memory in order, which processors handle fastest.

            **A different kind of array.** To the runtime, `int[]` is a special, streamlined type: a one-dimensional array that always starts at index 0. `int[,]` is a more general kind. Every access checks the bounds of each dimension and combines the indexes into a position. The JIT optimises this well, but reading a rectangular array is usually a little slower than reading a one-dimensional one. For most grids in a game, the difference doesn't matter. Jagged arrays, in lesson 1.11.7, are another way to build a grid, with different trade-offs.

            **foreach on a grid.** The compiler turns a `foreach` over a multidimensional array into nested loops, one for each dimension, with the last dimension changing fastest. That's why it visits elements in the same row-major order they're stored in.

            **GetLength and Rank** come from `System.Array`, like `Length`. They work on every array, including one-dimensional ones, where `GetLength(0)` is the same as `Length` and `Rank` is 1.
            """,
        Examples =
        [
            new WorkedExample(
                "A dungeon map",
                """
                char[,] map =
                {
                    { '#', '#', '#', '#', '#' },
                    { '#', '.', '.', '$', '#' },
                    { '#', '.', '#', '.', '#' },
                    { '#', '#', '#', '#', '#' },
                };

                Console.WriteLine($"{map.GetLength(0)} rows, {map.GetLength(1)} columns, {map.Length} cells");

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
                `map` is a `char[,]`: 4 rows of 5 characters. `#` is wall, `.` is floor and `$` is treasure.

                - The first line prints `4 rows, 5 columns, 20 cells`. `Length` counts every cell.
                - The outer loop picks a row. The inner loop writes each character in that row, then `WriteLine` ends the line.

                The map comes out as it looks in the code:

                ```
                #####
                #..$#
                #.#.#
                #####
                ```

                Add a sixth column to every row: the loops adapt, because they ask the array for its sizes.
                """),
            new WorkedExample(
                "Reading cells by x and y",
                """
                string[] rows = ["#####", "#.$.#", "#.#.#", "#####"];

                char[,] map = new char[rows.Length, rows[0].Length];
                for (int y = 0; y < map.GetLength(0); y++)
                {
                    for (int x = 0; x < map.GetLength(1); x++)
                    {
                        map[y, x] = rows[y][x];
                    }
                }

                Describe(2, 1);
                Describe(2, 2);
                Describe(1, 2);

                void Describe(int x, int y)
                {
                    string what = map[y, x] switch
                    {
                        '#' => "a wall",
                        '$' => "treasure",
                        _ => "empty floor",
                    };
                    Console.WriteLine($"({x}, {y}) is {what}");
                }
                """,
                """
                Typing every character in braces gets tiring, so this map starts as an array of strings, one per row. `new char[rows.Length, rows[0].Length]` makes a grid the right size, 4 by 5, and the nested loops copy each character in: `rows[y]` is a row's string, and `rows[y][x]` is one char of it.

                `Describe` takes a position the way people say it, x across and then y down, and reads `map[y, x]`, row first:

                - (2, 1) is row 1, column 2: `treasure`.
                - (2, 2) is row 2, column 2: `a wall`.
                - (1, 2) is row 2, column 1: `empty floor`.

                Swap the indexes to `map[x, y]` and run it: the answers change, because it reads different cells.
                """),
            new WorkedExample(
                "A damage table",
                """
                string[] elements = ["Fire", "Frost", "Storm"];
                string[] families = ["Beast", "Undead", "Construct"];
                int[,] percent =
                {
                    { 125, 150, 75 },
                    { 100, 50, 125 },
                    { 100, 100, 150 },
                };

                Hit(0, 1, 40);
                Hit(1, 1, 40);
                Hit(2, 2, 40);

                void Hit(int element, int family, int damage)
                {
                    int dealt = damage * percent[element, family] / 100;
                    Console.WriteLine($"{elements[element]} against {families[family]}: {dealt} damage");
                }
                """,
                """
                A grid doesn't have to be a map. Here each row is a spell's element, each column an enemy family, and each value how much of a hit lands, as a percentage. Undead burn easily but shrug off frost, and constructs resist fire a little.

                - Fire against Undead reads row 0, column 1: 150%, so a 40 hit deals 60.
                - Frost against Undead reads row 1, column 1: 50%, so it deals 20.
                - Storm against Construct reads row 2, column 2: 150%, so it deals 60.

                Balancing the game later means changing one number in the table, not hunting through `if` statements.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[,] grid = new int[2, 3];
                Console.WriteLine(grid.Length);
                Console.WriteLine(grid.GetLength(0));
                """,
                "What does this print?",
                ["6, then 2", "2, then 3", "6, then 3", "5, then 2"],
                0,
                "Length is every element, 2 × 3. GetLength(0) is the number of rows."),
            new PredictQuestion(
                """
                int[,] grid = { { 1, 2 }, { 3, 4 } };
                Console.WriteLine(grid[1, 0]);
                """,
                "What does this print?",
                ["3", "2", "1", "4"],
                0,
                "Row 1 is { 3, 4 }, and column 0 of it is 3."),
            new PredictQuestion(
                """
                int[,] grid = { { 1, 2, 3 }, { 4, 5, 6 } };
                foreach (int value in grid)
                {
                    Console.Write(value);
                }
                """,
                "What does this print?",
                ["123456", "142536", "123", "Nothing: it's a compiler error, because foreach needs a one-dimensional array"],
                0,
                "foreach visits a grid row by row, in the order it's stored."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.11.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Draw the map",
                Prompt = "Print the map, one row per line, with nested `for` loops that get the sizes from `GetLength(0)` and `GetLength(1)`. Write each character with `Console.Write`, and end each row with `Console.WriteLine()`.",
                StarterCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '.', '$', '#' },
                        { '#', '#', '#', '#', '#', '#' },
                    };

                    // Print the map.
                    """,
                ExpectedOutput = "######\n#...$#\n######",
                MustContain = ["GetLength(0)", "GetLength(1)"],
                Hint = "Rows outside, columns inside. After the inner loop finishes a row, end the line.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '.', '$', '#' },
                        { '#', '#', '#', '#', '#', '#' },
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
                Id = "1.11.6.e2",
                Tier = ExerciseTier.Core,
                Title = "What's there?",
                Prompt = "Write `void Show(int x, int y)`, which prints a position and the character there, such as `(2, 1): $`. `x` is the column and `y` is the row, so the cell is `map[y, x]`. The program should print `(2, 1): $`, `(1, 2): .` and `(3, 0): #`.",
                StarterCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '.', '$', '#' },
                        { '#', '.', '.', '#' },
                        { '#', '#', '#', '#' },
                    };

                    Show(2, 1);
                    Show(1, 2);
                    Show(3, 0);

                    // Write Show here.
                    """,
                ExpectedOutput = "(2, 1): $\n(1, 2): .\n(3, 0): #",
                MustContain = ["map[y, x]"],
                Hint = "The row index comes first in the brackets, and the row is y.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#' },
                        { '#', '.', '$', '#' },
                        { '#', '.', '.', '#' },
                        { '#', '#', '#', '#' },
                    };

                    Show(2, 1);
                    Show(1, 2);
                    Show(3, 0);

                    void Show(int x, int y) => Console.WriteLine($"({x}, {y}): {map[y, x]}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Count the treasure",
                Prompt = "Count the `$` cells on the map with a single `foreach` loop over the whole grid, and print `Treasure on this floor: 3`.",
                StarterCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '$', '.', '$', '#' },
                        { '#', '.', '$', '.', '#' },
                        { '#', '#', '#', '#', '#' },
                    };

                    // Count the treasure.
                    """,
                ExpectedOutput = "Treasure on this floor: 3",
                MustContain = ["foreach ("],
                MustNotContain = ["floor: 3"],
                Hint = "foreach (char cell in map) visits all 20 cells. You don't need positions to count.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '$', '.', '$', '#' },
                        { '#', '.', '$', '.', '#' },
                        { '#', '#', '#', '#', '#' },
                    };

                    int treasure = 0;
                    foreach (char cell in map)
                    {
                        if (cell == '$')
                        {
                            treasure++;
                        }
                    }
                    Console.WriteLine($"Treasure on this floor: {treasure}");
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A times table",
                Prompt = """
                    Make a grid with `new int[3, 4]`, and fill it with nested loops so that `table[row, col] = (row + 1) * (col + 1);`. Then print it, one row per line, with a space after each number:

                    ```
                    1 2 3 4
                    2 4 6 8
                    3 6 9 12
                    ```
                    """,
                StarterCode = """
                    // Make the table, fill it, then print it.
                    Console.WriteLine("No table yet.");
                    """,
                ExpectedOutput = "1 2 3 4\n2 4 6 8\n3 6 9 12",
                MustContain = ["new int[3, 4]", "table[row, col] = (row + 1) * (col + 1);"],
                MustNotContain = ["\"1 2"],
                Hint = "Two sets of nested loops: one to fill the grid, and one to print it. In the printing loop, write $\"{table[row, col]} \", then end each row with Console.WriteLine().",
                Solution = """
                    int[,] table = new int[3, 4];
                    for (int row = 0; row < table.GetLength(0); row++)
                    {
                        for (int col = 0; col < table.GetLength(1); col++)
                        {
                            table[row, col] = (row + 1) * (col + 1);
                        }
                    }

                    for (int row = 0; row < table.GetLength(0); row++)
                    {
                        for (int col = 0; col < table.GetLength(1); col++)
                        {
                            Console.Write($"{table[row, col]} ");
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Gold on every floor",
                Prompt = "Each row of `gold` is a floor of the tower, and each column a room. Add up each floor's gold and print `Floor 1: 40 gold`, `Floor 2: 40 gold` and `Floor 3: 60 gold`, numbering floors from 1, then the total, `Whole tower: 140 gold`.",
                StarterCode = """
                    int[,] gold =
                    {
                        { 10, 0, 25, 5 },
                        { 0, 40, 0, 0 },
                        { 15, 15, 15, 15 },
                    };

                    // Total each floor, then the whole tower.
                    """,
                ExpectedOutput = "Floor 1: 40 gold\nFloor 2: 40 gold\nFloor 3: 60 gold\nWhole tower: 140 gold",
                MustContain = ["GetLength(0)", "GetLength(1)"],
                MustNotContain = ["140", "60 gold"],
                Hint = "Start a floor total at 0 inside the outer loop, before the inner loop. After the inner loop, print it and add it to the tower's total.",
                Solution = """
                    int[,] gold =
                    {
                        { 10, 0, 25, 5 },
                        { 0, 40, 0, 0 },
                        { 15, 15, 15, 15 },
                    };

                    int tower = 0;
                    for (int floor = 0; floor < gold.GetLength(0); floor++)
                    {
                        int floorGold = 0;
                        for (int room = 0; room < gold.GetLength(1); room++)
                        {
                            floorGold += gold[floor, room];
                        }
                        Console.WriteLine($"Floor {floor + 1}: {floorGold} gold");
                        tower += floorGold;
                    }
                    Console.WriteLine($"Whole tower: {tower} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Where the hero stands",
                Prompt = "The drawing loop prints the map, but not the hero. Change the `Console.Write` so it writes `@` at the hero's position and the map's own character everywhere else, without changing the map itself. The hero is at x `heroX`, y `heroY`, and `row` is y and `col` is x.",
                StarterCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '.', '#' },
                        { '#', '.', '#', '.', '#' },
                        { '#', '#', '#', '#', '#' },
                    };
                    int heroX = 3;
                    int heroY = 1;

                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(1); col++)
                        {
                            Console.Write(map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "#####\n#..@#\n#.#.#\n#####",
                MustContain = ["row == heroY", "col == heroX"],
                MustNotContain = ["= '@'"],
                Hint = "The conditional operator chooses what to write: row == heroY && col == heroX ? '@' : map[row, col].",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '.', '#' },
                        { '#', '.', '#', '.', '#' },
                        { '#', '#', '#', '#', '#' },
                    };
                    int heroX = 3;
                    int heroY = 1;

                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(1); col++)
                        {
                            Console.Write(row == heroY && col == heroX ? '@' : map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Walls around you",
                Prompt = """
                    This map has no wall round its edge, so some neighbours are off the grid. Write `bool IsWall(int x, int y)`, which is true only when (x, y) is inside the grid **and** that cell is `#`. Then write `int Walls(int x, int y)`, which counts the walls among the four neighbours: north (y - 1), south (y + 1), west (x - 1) and east (x + 1). The program should print:

                    ```
                    Walls around (0, 0): 2
                    Walls around (1, 1): 3
                    Walls around (3, 2): 0
                    ```
                    """,
                StarterCode = """
                    char[,] map =
                    {
                        { '.', '#', '.', '.' },
                        { '#', '.', '#', '.' },
                        { '.', '.', '.', '#' },
                    };

                    Report(0, 0);
                    Report(1, 1);
                    Report(3, 2);

                    void Report(int x, int y) => Console.WriteLine($"Walls around ({x}, {y}): {Walls(x, y)}");

                    // Write IsWall and Walls here.
                    """,
                ExpectedOutput = "Walls around (0, 0): 2\nWalls around (1, 1): 3\nWalls around (3, 2): 0",
                MustContain = ["GetLength(0)", "GetLength(1)", "IsWall(x, y - 1)"],
                Hint = "In IsWall, check x >= 0, y >= 0, y < map.GetLength(0) and x < map.GetLength(1) before map[y, x] == '#'. Because && short-circuits, the cell is never read when the position is off the grid.",
                Solution = """
                    char[,] map =
                    {
                        { '.', '#', '.', '.' },
                        { '#', '.', '#', '.' },
                        { '.', '.', '.', '#' },
                    };

                    Report(0, 0);
                    Report(1, 1);
                    Report(3, 2);

                    void Report(int x, int y) => Console.WriteLine($"Walls around ({x}, {y}): {Walls(x, y)}");

                    bool IsWall(int x, int y) =>
                        x >= 0 && y >= 0 && y < map.GetLength(0) && x < map.GetLength(1) && map[y, x] == '#';

                    int Walls(int x, int y)
                    {
                        int walls = 0;
                        if (IsWall(x, y - 1))
                        {
                            walls++;
                        }
                        if (IsWall(x, y + 1))
                        {
                            walls++;
                        }
                        if (IsWall(x - 1, y))
                        {
                            walls++;
                        }
                        if (IsWall(x + 1, y))
                        {
                            walls++;
                        }
                        return walls;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.11.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Explore the cellar",
                Prompt = """
                    The hero starts at x 1, y 1. Read moves until the input runs out: `n` is up (y - 1), `s` is down (y + 1), `w` is left (x - 1) and `e` is right (x + 1). For each move:

                    - If the new cell is `#`, print `Bump! A wall.` and stay put.
                    - Otherwise, move there and print `You walk to (2, 1).` with the new position. If the cell is `$`, also print `You find the treasure!`

                    When the moves run out, print `Final position: (4, 1)` with the real position. The map is walled all round, so a move can never leave the grid. For the moves e, e, w, s, s, e, e, n, e and n, the program should print:

                    ```
                    You walk to (2, 1).
                    Bump! A wall.
                    You walk to (1, 1).
                    You walk to (1, 2).
                    You walk to (1, 3).
                    You walk to (2, 3).
                    You walk to (3, 3).
                    You walk to (3, 2).
                    You walk to (4, 2).
                    You walk to (4, 1).
                    You find the treasure!
                    Final position: (4, 1)
                    ```
                    """,
                StarterCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '#', '$', '#' },
                        { '#', '.', '#', '.', '.', '#' },
                        { '#', '.', '.', '.', '#', '#' },
                        { '#', '#', '#', '#', '#', '#' },
                    };
                    int x = 1;
                    int y = 1;

                    // Read moves until there are none left, then print the final position.
                    """,
                Input = ["e", "e", "w", "s", "s", "e", "e", "n", "e", "n"],
                ExpectedOutput = "You walk to (2, 1).\nBump! A wall.\nYou walk to (1, 1).\nYou walk to (1, 2).\nYou walk to (1, 3).\nYou walk to (2, 3).\nYou walk to (3, 3).\nYou walk to (3, 2).\nYou walk to (4, 2).\nYou walk to (4, 1).\nYou find the treasure!\nFinal position: (4, 1)",
                MustContain = ["Console.ReadLine()", "== '#'", "== '$'"],
                MustNotContain = ["(4, 1)\""],
                Hint = "Loop while (true), read a move, and break when it's null. Work out newX and newY from x and y with a switch on the move, then check map[newY, newX] before moving.",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '#', '$', '#' },
                        { '#', '.', '#', '.', '.', '#' },
                        { '#', '.', '.', '.', '#', '#' },
                        { '#', '#', '#', '#', '#', '#' },
                    };
                    int x = 1;
                    int y = 1;

                    while (true)
                    {
                        string? move = Console.ReadLine();
                        if (move is null)
                        {
                            break;
                        }

                        int newX = x;
                        int newY = y;
                        switch (move)
                        {
                            case "n":
                                newY--;
                                break;
                            case "s":
                                newY++;
                                break;
                            case "w":
                                newX--;
                                break;
                            case "e":
                                newX++;
                                break;
                        }

                        if (map[newY, newX] == '#')
                        {
                            Console.WriteLine("Bump! A wall.");
                            continue;
                        }

                        x = newX;
                        y = newY;
                        Console.WriteLine($"You walk to ({x}, {y}).");
                        if (map[y, x] == '$')
                        {
                            Console.WriteLine("You find the treasure!");
                        }
                    }

                    Console.WriteLine($"Final position: ({x}, {y})");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.11.6.d1",
                Prompt = "Should draw the whole map, 2 rows of 5. It only draws the first two characters of each row: `##` and `#.`.",
                BrokenCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '$', '#' },
                    };

                    for (int row = 0; row < map.GetLength(0); row++)
                    {
                        for (int col = 0; col < map.GetLength(0); col++)
                        {
                            Console.Write(map[row, col]);
                        }
                        Console.WriteLine();
                    }
                    """,
                ExpectedOutput = "#####\n#..$#",
                Hint = "Dimension 0 is the rows and dimension 1 the columns. Which size should the inner loop count up to?",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '$', '#' },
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
            new DebugDrill
            {
                Id = "1.11.6.d2",
                Prompt = "Should print `Row 1, column 1 holds 40 gold`. The compiler says **CS0022**: Wrong number of indices inside []; expected 2.",
                BrokenCode = """
                    int[,] gold =
                    {
                        { 10, 0, 25 },
                        { 0, 40, 5 },
                    };

                    Console.WriteLine($"Row 1, column 1 holds {gold[1][1]} gold");
                    """,
                ExpectedOutput = "Row 1, column 1 holds 40 gold",
                Hint = "A two-dimensional array takes both indexes inside one pair of brackets, separated by a comma.",
                Solution = """
                    int[,] gold =
                    {
                        { 10, 0, 25 },
                        { 0, 40, 5 },
                    };

                    Console.WriteLine($"Row 1, column 1 holds {gold[1, 1]} gold");
                    """,
            },
            new DebugDrill
            {
                Id = "1.11.6.d3",
                Prompt = "Should print `At (3, 1) you see $`. It crashes with **IndexOutOfRangeException: Index was outside the bounds of the array.**",
                BrokenCode = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '$', '#' },
                    };
                    int x = 3;
                    int y = 1;

                    Console.WriteLine($"At ({x}, {y}) you see {map[x, y]}");
                    """,
                ExpectedOutput = "At (3, 1) you see $",
                Hint = "The map has only 2 rows. Which index is the row: x or y?",
                Solution = """
                    char[,] map =
                    {
                        { '#', '#', '#', '#', '#' },
                        { '#', '.', '.', '$', '#' },
                    };
                    int x = 3;
                    int y = 1;

                    Console.WriteLine($"At ({x}, {y}) you see {map[y, x]}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `new int[3, 4]` make?",
                null,
                ["A grid of 3 rows and 4 columns: 12 ints, all 0", "Two arrays, one of 3 and one of 4", "An array of 7 ints", "An array holding the numbers 3 and 4"],
                0,
                "The comma separates the sizes of the two dimensions."),
            new QuizQuestion(
                "For a grid of 3 rows and 4 columns, what is `grid.Length`?",
                null,
                ["12", "3", "4", "2"],
                0,
                "Length counts every element. GetLength(0) gives 3, GetLength(1) gives 4, and Rank is 2."),
            new QuizQuestion(
                "On a map where x is the column and y the row, how do you read the cell at (x, y)?",
                null,
                ["map[y, x]", "map[x, y]", "map[x][y]", "map[x + y]"],
                0,
                "The row index comes first, and the row is y."),
            new QuizQuestion(
                "Which of these gives an `int[,]` its values?",
                null,
                ["int[,] grid = { { 1, 2 }, { 3, 4 } };", "int[,] grid = [[1, 2], [3, 4]];", "int[,] grid = [1, 2, 3, 4];", "int[,] grid = new int[2, 2] [1, 2, 3, 4];"],
                0,
                "Collection expressions only make one-dimensional arrays, so grids use an initializer with braces for each row."),
            new QuizQuestion(
                "In what order does foreach visit a two-dimensional array?",
                null,
                ["Row by row: every column of row 0, then every column of row 1, and so on", "Column by column", "Only the first row", "It can't: foreach only works on one-dimensional arrays"],
                0,
                "It follows the order the elements are stored in, which is row-major."),
        ],
        RecapCards =
        [
            new RecapCard("1.11.6.c1", "What is an int[,]?", "A two-dimensional, rectangular array: rows and columns, every row the same length. grid[row, col] reads one element."),
            new RecapCard("1.11.6.c2", "How do you get a grid's sizes?", "GetLength(0) for the rows and GetLength(1) for the columns. Length is the total, rows × columns."),
            new RecapCard("1.11.6.c3", "How do you read position (x, y) on a map?", "map[y, x]: the row, y, comes first, then the column, x."),
            new RecapCard("1.11.6.c4", "How is a two-dimensional array stored?", "In one block, row after row (row-major order), so loops with rows outside and columns inside read memory in order."),
        ],
    };
}
