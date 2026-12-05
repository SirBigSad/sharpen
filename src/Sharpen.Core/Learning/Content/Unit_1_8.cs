namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 1.8, Arrays: many values, one name: making arrays, reading and changing elements by index, Length and bounds,
/// looping with for and foreach, the search, count, total and best algorithms, arrays and methods, and Array.Sort,
/// Reverse and IndexOf, ending with the party roster project. Each lesson adds one thing you can do with an array, and
/// the practice keeps the earlier ones in use.
/// </summary>
internal static class Unit_1_8
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyArrays(),
        ReadingAndChangingItems(),
        LengthAndStayingInBounds(),
        LoopingWithFor(),
        ForeachLoops(),
        SearchCountTotalAndBest(),
        ArraysAndMethods(),
        SortReverseAndIndexOf(),
        PartyRosterProject(),
    ];

    private static LessonContent WhyArrays() => new()
    {
        LessonId = "1.8.1",
        Concept = """
            An **array** is a row of values of the same type, kept under one name. Each value in the row is an **element** of the array. The size of the row is fixed: it's set when the array is made, and it never changes.

            Why you'd want one: a party of four heroes. With what you know so far, each hero needs a variable of their own:

            ```
            string hero1 = "Ayla";
            string hero2 = "Bram";
            string hero3 = "Cole";
            string hero4 = "Dara";
            ```

            That's four names to keep track of. A fifth hero means a fifth variable, and a change everywhere the party is used. Worse, no loop can go through them: `hero1` and `hero2` are names you typed, not numbers a loop can count. An array keeps the whole party under one name, and from lesson 1.8.4 a loop can visit every hero in it, however many there are.

            Think of an egg box. It's one thing you pick up and carry, with a row of cups, and each cup holds one egg. It's made for eggs, not shoes, and a box made for six has six cups for its whole life.

            **Making an array:**

            ```
            string[] party = ["Ayla", "Bram", "Cole", "Dara"];
            ```

            **Piece by piece:**

            - `string[]` is the type: an array of strings. Square brackets straight after a type mean "an array of" that type. The type in front of them, `string`, is the type of every element.
            - `party` is the variable's name: one name for the whole row.
            - `["Ayla", "Bram", "Cole", "Dara"]` is a **collection expression**: values in square brackets, with a comma between each one and the next. It makes the array and fills it, in the order you wrote. This array has four elements, because four values are listed.

            Arrays of other types work the same way:

            ```
            int[] levels = [3, 5, 4, 2];
            double[] prices = [2.5, 12.0, 0.75];
            bool[] doorsOpen = [true, false];
            string[] bag = [];
            ```

            The last one, `[]`, is an empty array: it has no elements at all. It's still a string array, ready to stand for a bag with nothing in it yet.

            **Printing a whole array.** It doesn't show the elements. `Console.WriteLine(party);` prints `System.String[]`: the array's type, not the heroes. WriteLine has no way to know how you'd like a row of values shown, so it says what the thing is instead. `System.String` is the full name of `string`, so `System.String[]` means a string array. An int array prints as `System.Int32[]`, because Int32 is another name for int. For now, that makes printing an array a handy way to check its type. The next lesson shows how to reach each element.

            **The rules:**

            1. An array's type is its elements' type followed by `[]`: `int[]`, `string[]`, `bool[]`.
            2. Every element must be of that type.
            3. The elements stay in the order you wrote them.
            4. The number of elements is fixed when the array is made.

            **Common mistakes:**

            - A value of the wrong type, as in `int[] levels = [3, "five", 4];`, is **CS0029**: Cannot implicitly convert type 'string' to 'int'. Write the number: `5`.
            - A decimal in an int array, as in `int[] prices = [2.5, 12.0];`, is **CS0266**, just like `int gold = 2.5;`. Make it a `double[]`.
            - Brackets in the wrong place. C# puts `[]` straight after the element type, as in `int[] levels`, never after the variable's name.
            - A missing comma. Every value needs a comma between it and the next one.
            """,
        UnderTheHood = """
            When your program makes an array, the computer sets aside one block of memory for it, with the elements side by side, in order, like the cups in the egg box. Every element of an array takes the same amount of room, which is one reason they must all be the same type. The next lesson shows why that matters: it's how the computer can find any element straight away.

            The array also remembers two things about itself: the type of its elements, and how many elements it holds. That's how WriteLine can print `System.String[]`: it asks the array what it is.

            Collection expressions are fairly new to C#: they arrived in C# 12, in 2023. Code written before then makes arrays with the keyword `new` instead. Lesson 1.8.2 shows that way too, so you'll recognise it when you meet it.

            One more thing, for later. The variable `party` doesn't hold the four strings itself. It holds where the array is in memory, a bit like a cloakroom ticket for the egg box. Most of the time that makes no difference, and lessons 1.8.7 and 1.15.5 show the times when it does.
            """,
        Examples =
        [
            new WorkedExample(
                "One name for the party",
                """
                string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                Console.WriteLine("The party sets out.");
                Console.WriteLine(party);
                """,
                """
                Line 1 makes the array: the type `string[]`, the name `party`, and a collection expression holding four strings. That one line holds the whole party.

                Line 2 prints a message, as you've done since lesson 1.1.1.

                Line 3 prints the array, and you get `System.String[]`: its type, not the heroes. Should four names be on one line, or four lines, or numbered? WriteLine can't guess, so it tells you what the thing is instead.

                **Try this:** add `"Eli"` as a fifth hero, with a comma before it. Nothing else needs to change: the party is still one variable.
                """),
            new WorkedExample(
                "Arrays of every type",
                """
                int[] levels = [3, 5, 4, 2];
                double[] prices = [2.5, 12.0, 0.75];
                bool[] doorsOpen = [true, false];
                string[] bag = [];

                Console.WriteLine(levels);
                Console.WriteLine(prices);
                Console.WriteLine(doorsOpen);
                Console.WriteLine(bag);
                """,
                """
                This prints:

                ```text
                System.Int32[]
                System.Double[]
                System.Boolean[]
                System.String[]
                ```

                Each array's type is its elements' type with `[]` after it. The printed names are the long names of the same types: Int32 is int, Double is double, and Boolean is bool.

                `bag` is empty, with no elements at all, but it's still a string array, so it prints as one.

                **Try this:** put `2.5` into `levels`, between 5 and 4. The compiler stops with CS0266, because 2.5 can't be an element of an int array.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                Console.WriteLine(party);
                """,
                "What does this print?",
                ["System.String[]", "Ayla, Bram, Cole", "Ayla", "AylaBramCole"],
                0,
                "Printing a whole array prints its type, not its elements. System.String[] is the long name of string[]."),
            new PredictQuestion(
                """
                int[] levels = [4, 2, 7, 1];
                """,
                "How many elements does levels have?",
                ["4", "7", "3", "14"],
                0,
                "A collection expression makes one element for each value listed. Four values are listed, so the array has four elements."),
            new PredictQuestion(
                """
                double[] prices = [2.5, "3.0", 4.0];
                Console.WriteLine(prices);
                """,
                "What happens when you run this?",
                ["The compiler reports CS0029, because \"3.0\" is a string", "It prints System.Double[]", "It prints 2.5, 3.0 and 4.0", "It makes an array of two doubles and skips the string"],
                0,
                "The quotes make \"3.0\" a string, and every element of a double array must be a double. The compiler stops with CS0029 before anything runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.1.e1",
                Tier = ExerciseTier.Core,
                Title = "The party, under one name",
                Prompt = """
                    Write a program that makes an array called `party` holding `"Ayla"`, `"Bram"` and `"Cole"`, in that order. Then print `The party sets out.` and, on the next line, the array itself:

                    ```text
                    The party sets out.
                    System.String[]
                    ```
                    """,
                ExpectedOutput = "The party sets out.\nSystem.String[]",
                MustContain = ["string[] party", "\"Ayla\"", "\"Bram\"", "\"Cole\"", "Console.WriteLine(party)"],
                MustNotContain = ["System."],
                Hint = "One line makes the array: the type string[], the name, =, and the three names in square brackets with commas between them. Then two WriteLines: one with the message, one with party.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine("The party sets out.");
                    Console.WriteLine(party);
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Four variables, one array",
                Prompt = """
                    This program keeps a party of four in four variables. Replace the four variables with one array called `party`, holding the same names in the same order, and change the message, so it prints:

                    ```text
                    Four heroes, one array.
                    System.String[]
                    ```
                    """,
                StarterCode = """
                    string hero1 = "Ayla";
                    string hero2 = "Bram";
                    string hero3 = "Cole";
                    string hero4 = "Dara";
                    Console.WriteLine("Four heroes, four variables.");
                    """,
                ExpectedOutput = "Four heroes, one array.\nSystem.String[]",
                MustContain = ["string[] party", "\"Dara\"", "Console.WriteLine(party)"],
                MustNotContain = ["hero1", "System."],
                Hint = "Delete the four string lines and write one array line in their place. Then change the message, and print party underneath it.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                    Console.WriteLine("Four heroes, one array.");
                    Console.WriteLine(party);
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The party's levels",
                Prompt = """
                    Write a program that makes an int array called `levels` holding 3, 5 and 4, and prints it. Int32 is another name for int, so it prints:

                    ```text
                    System.Int32[]
                    ```
                    """,
                ExpectedOutput = "System.Int32[]",
                MustContain = ["int[] levels", "Console.WriteLine(levels)"],
                MustNotContain = ["System."],
                Hint = "It's the same shape as a string array, with int in place of string, and numbers with no quotes.",
                Solution = """
                    int[] levels = [3, 5, 4];
                    Console.WriteLine(levels);
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e4",
                Tier = ExerciseTier.Core,
                Title = "An empty bag",
                Prompt = """
                    The message says the bag starts empty, but the array has two elements in it. Change the collection expression so the array has no elements at all. The output stays the same:

                    ```text
                    You start with an empty bag.
                    System.String[]
                    ```
                    """,
                StarterCode = """
                    string[] bag = ["rope", "torch"];
                    Console.WriteLine("You start with an empty bag.");
                    Console.WriteLine(bag);
                    """,
                ExpectedOutput = "You start with an empty bag.\nSystem.String[]",
                MustContain = ["= [];"],
                MustNotContain = ["\"rope\""],
                Hint = "A collection expression with nothing between its square brackets makes an empty array.",
                Solution = """
                    string[] bag = [];
                    Console.WriteLine("You start with an empty bag.");
                    Console.WriteLine(bag);
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Pick the types",
                Prompt = """
                    Write four arrays about the party, choosing the right type for each one, and then print them in this order:

                    - `names`: Ayla, Bram and Cole
                    - `health`: 30, 45 and 28
                    - `speeds`: 1.5, 0.75 and 1.25
                    - `ready`: true, false and true

                    Boolean is the long name of bool, and Double of double. If every type is right, it prints:

                    ```text
                    System.String[]
                    System.Int32[]
                    System.Double[]
                    System.Boolean[]
                    ```
                    """,
                ExpectedOutput = "System.String[]\nSystem.Int32[]\nSystem.Double[]\nSystem.Boolean[]",
                MustContain = ["Console.WriteLine(names)", "Console.WriteLine(health)", "Console.WriteLine(speeds)", "Console.WriteLine(ready)"],
                MustNotContain = ["System."],
                Hint = "Text goes in a string array, whole numbers in an int array, numbers with a decimal point in a double array, and true or false in a bool array.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] health = [30, 45, 28];
                    double[] speeds = [1.5, 0.75, 1.25];
                    bool[] ready = [true, false, true];

                    Console.WriteLine(names);
                    Console.WriteLine(health);
                    Console.WriteLine(speeds);
                    Console.WriteLine(ready);
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: packing",
                Prompt = """
                    Without looking back, write a program that makes a string array called `bag` holding `"rope"`, `"torch"` and `"bread"`, and prints it inside a sentence with string interpolation:

                    ```text
                    Packed: System.String[]
                    ```
                    """,
                ExpectedOutput = "Packed: System.String[]",
                MustContain = ["string[] bag", "\"bread\"", "{bag}"],
                MustNotContain = ["System."],
                Hint = "The type, the name, = and the values in square brackets make the array. Then $ before the quotes lets you put {bag} inside the text.",
                Solution = """
                    string[] bag = ["rope", "torch", "bread"];
                    Console.WriteLine($"Packed: {bag}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two mistakes",
                Prompt = """
                    This program has two mistakes, and the compiler won't run it. One array is missing a comma, and the other has a value of the wrong type. Fix both, so it prints:

                    ```text
                    System.String[]
                    System.Int32[]
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram" "Cole"];
                    int[] levels = [3, "5", 4];
                    Console.WriteLine(party);
                    Console.WriteLine(levels);
                    """,
                ExpectedOutput = "System.String[]\nSystem.Int32[]",
                MustContain = ["\"Bram\"", "\"Cole\""],
                MustNotContain = ["\"5\""],
                Hint = "Every value needs a comma between it and the next. And in an int array, a number in quotes is a string, not a number.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] levels = [3, 5, 4];
                    Console.WriteLine(party);
                    Console.WriteLine(levels);
                    """,
            },
            new Exercise
            {
                Id = "1.8.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A loot table",
                Prompt = """
                    Every enemy in an RPG drops loot from a table. Write the data for the grey wolf's table:

                    - a string variable `table` holding `Grey wolf`
                    - an array `drops` with the item names `Wolf pelt`, `Sharp fang` and `Raw meat`
                    - an array `values` with each item's price in gold: 4, 6 and 2
                    - an array `chances` with each item's chance to drop, as a percentage: 55.5, 30.0 and 11.5
                    - an array `questItems` saying whether each item is needed for a quest: false, false and true

                    Choose each array's type yourself. Then print the table's name and each array, labelled, using string interpolation. If every type is right, it prints:

                    ```text
                    Loot table: Grey wolf
                    Drops: System.String[]
                    Values: System.Int32[]
                    Chances: System.Double[]
                    Quest items: System.Boolean[]
                    ```

                    Lesson 1.8.2 shows how to read the elements themselves.
                    """,
                ExpectedOutput = "Loot table: Grey wolf\nDrops: System.String[]\nValues: System.Int32[]\nChances: System.Double[]\nQuest items: System.Boolean[]",
                MustContain = ["{table}", "{drops}", "{values}", "{chances}", "{questItems}"],
                MustNotContain = ["System."],
                Hint = "Four arrays, one of each type you've met: names are text, prices are whole numbers, percentages like 55.5 need a decimal point, and quest or not is true or false.",
                Solution = """
                    string table = "Grey wolf";
                    string[] drops = ["Wolf pelt", "Sharp fang", "Raw meat"];
                    int[] values = [4, 6, 2];
                    double[] chances = [55.5, 30.0, 11.5];
                    bool[] questItems = [false, false, true];

                    Console.WriteLine($"Loot table: {table}");
                    Console.WriteLine($"Drops: {drops}");
                    Console.WriteLine($"Values: {values}");
                    Console.WriteLine($"Chances: {chances}");
                    Console.WriteLine($"Quest items: {questItems}");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.1.d1",
                Prompt = """
                    The shop's prices have decimal points, and the compiler stops with `CS0266: Cannot implicitly convert type 'double' to 'int'`. Fix the array's type so it prints:

                    ```text
                    Prices: System.Double[]
                    ```
                    """,
                BrokenCode = """
                    int[] prices = [2.5, 12.0, 0.75];
                    Console.WriteLine($"Prices: {prices}");
                    """,
                ExpectedOutput = "Prices: System.Double[]",
                Hint = "Every element must be of the array's element type. Which type holds numbers with a decimal point?",
                Solution = """
                    double[] prices = [2.5, 12.0, 0.75];
                    Console.WriteLine($"Prices: {prices}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an array?",
                null,
                ["A row of values of the same type, under one name, with a fixed size", "A variable that can hold values of any type", "A list that grows when you add things to it", "A method that prints several values"],
                0,
                "An array keeps several values of one type under one name. Its size is set when it's made and never changes."),
            new QuizQuestion(
                "Which line makes an array of three ints?",
                null,
                ["int[] levels = [3, 5, 4];", "int levels = [3, 5, 4];", "int[] levels = (3, 5, 4);", "int[] levels = [3 5 4];"],
                0,
                "The type is int[], with the brackets after int, and the values go in square brackets with commas between them."),
            new QuizQuestion(
                "What does this print?",
                """
                bool[] doors = [true, false];
                Console.WriteLine(doors);
                """,
                ["System.Boolean[]", "True, False", "True", "truefalse"],
                0,
                "Printing a whole array shows its type. Boolean is the long name of bool."),
            new QuizQuestion(
                "Why won't this run?",
                """
                int[] gold = [10, "25", 40];
                """,
                ["\"25\" is a string, and every element of an int array must be an int", "An array can't hold more than two values", "Arrays need the keyword new", "Numbers in an array need quotes"],
                0,
                "The quotes make \"25\" text. Every element must be of the array's element type, so the compiler reports CS0029."),
            new QuizQuestion(
                "How many elements does this array have?",
                """
                string[] bag = [];
                """,
                ["None: it's an empty array", "One empty string", "It isn't allowed: an array needs at least one element", "As many as you add later"],
                0,
                "[] is a collection expression with no values, so it makes an array with no elements. Its size is fixed, so it stays empty."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.1.c1", "What is an array?", "A row of values of the same type, kept under one name, with a size fixed when it's made. Each value is an element."),
            new RecapCard("1.8.1.c2", "How do you make an array of three names?", "string[] party = [\"Ayla\", \"Bram\", \"Cole\"]; The type is string[], and a collection expression lists the values."),
            new RecapCard("1.8.1.c3", "What does Console.WriteLine print for an array?", "Its type, such as System.String[], not its elements."),
            new RecapCard("1.8.1.c4", "Can an int array hold the string \"25\"?", "No. Every element must be of the array's element type, so the compiler reports CS0029."),
        ],
    };

    private static LessonContent ReadingAndChangingItems() => new()
    {
        LessonId = "1.8.2",
        Concept = """
            Each element of an array has a position, called its **index**. The first element is at index 0, the second at index 1, and so on. To use an element, write the array's name and then its index in square brackets: `party[0]`.

            Why you'd want it: a game deals with one hero at a time. Ayla leads the way, Bram takes the hit, Cole drinks the potion. The index says which one.

            Think of the floors in a lift. The ground floor is 0 and the floor above it is 1: the number says how far up from the ground you are. An index says how far along from the start an element is, and the first element is no distance from the start at all.

            **Reading an element:**

            ```
            string[] party = ["Ayla", "Bram", "Cole"];
            Console.WriteLine($"{party[0]} leads the way.");
            Console.WriteLine($"{party[2]} guards the rear.");
            ```

            ```text
            Ayla leads the way.
            Cole guards the rear.
            ```

            **Piece by piece:**

            - `party` names the array.
            - `[0]` picks the element at index 0, the first one. Square brackets straight after a variable's name mean "the element at".
            - `party[0]` is an expression that works out to `"Ayla"`, so it can go anywhere a string can: in WriteLine, inside `$"..."`, or into a variable, as in `string leader = party[0];`.

            With three elements, the indexes are 0, 1 and 2. The last index is always one less than the number of elements.

            **Changing an element.** Put it on the left of `=`, just like a variable:

            ```
            party[1] = "Dara";
            ```

            Bram's place now holds Dara. The array still has three elements: only the one at index 1 changed. Every way of changing a variable works on an element too, such as `health[1] -= 12;` and `levels[0]++;`.

            **The index can be any int.** A variable or a sum works as well as a number written in the code. With `int turn = 1;`, `party[turn]` is Bram and `party[turn + 1]` is Cole. That's what makes indexes so useful: the program can work out which element it wants.

            **An array of a set size.** Sometimes you know how many elements you need, but not their values yet. The keyword `new` makes an array of the size you choose:

            ```
            int[] scores = new int[3];
            scores[0] = 12;
            ```

            `new int[3]` makes three ints, all starting at 0. A new array's elements start at 0 for int and double, false for bool, and null for string. Then you fill them in one at a time.

            You'll also meet an older way of filling an array, from before collection expressions:

            ```
            string[] heroes = new string[] { "Ayla", "Bram", "Cole" };
            ```

            It makes exactly the same array as `["Ayla", "Bram", "Cole"]`.

            **The rules:**

            1. Indexes start at 0. The last one is one less than the number of elements.
            2. `name[index]` reads an element, and `name[index] = value;` changes it.
            3. A new value must be of the array's element type.
            4. `new int[3]` makes three elements that all start at 0.

            **Common mistakes:**

            - Counting from 1. `party[1]` is the second hero, not the first.
            - An index the array doesn't have, such as `party[3]` here. The compiler allows it, but the program stops when it gets there. Lesson 1.8.3 shows how to stay inside the array.
            - A value of the wrong type: `levels[0] = "five";` is **CS0029**.
            - Using an element of a `new string[3]` before filling it in. It's null, so it prints as nothing at all, and using a method on it, such as ToUpper, stops the program with a NullReferenceException.
            """,
        UnderTheHood = """
            Why start at 0? Because an index isn't a count: it's a distance. The elements sit side by side in memory, each taking the same amount of room, so the computer finds element 2 by starting at the beginning of the array and stepping over 2 elements. The first element needs no steps at all, so its index is 0.

            Finding an element is one multiplication and one addition, whatever the index. Reading the thousandth element is as quick as reading the first: nothing is searched, and nothing is counted.

            `new int[3]` gets memory that has already been wiped clean, to all zeros. Zeros mean 0 for a number, false for a bool and null for a string, which is why those are the starting values. There's no extra step to clear a new array: it starts out clear.

            Most programming languages count from 0, for the same reason. When you show a position to a player, add 1, so the first hero is "hero 1" on the screen and `party[0]` in the code.
            """,
        Examples =
        [
            new WorkedExample(
                "Who goes where",
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                Console.WriteLine($"{party[0]} leads the way.");
                Console.WriteLine($"{party[1]} carries the torch.");
                Console.WriteLine($"{party[2]} guards the rear.");
                """,
                """
                The array holds three names, at indexes 0, 1 and 2.

                Each line reads one element: `party[0]` is Ayla, `party[1]` is Bram and `party[2]` is Cole. Inside `$"..."`, each one goes in braces like any other value.

                **Try this:** swap `party[0]` and `party[2]` in the first and last lines, and see Cole lead the way.
                """),
            new WorkedExample(
                "A blow and a potion",
                """
                int[] health = [30, 45, 28];
                Console.WriteLine($"Bram has {health[1]} health.");
                health[1] -= 12;
                Console.WriteLine($"A goblin hits Bram: {health[1]} health left.");
                health[1] = 45;
                Console.WriteLine($"A potion restores him to {health[1]}.");
                """,
                """
                Bram's health is the element at index 1: 45.

                `health[1] -= 12;` takes 12 away from that element only, leaving 33. Ayla's 30 and Cole's 28 don't change.

                `health[1] = 45;` puts a new value in, just as `=` does for a variable.

                **Try this:** make the goblin hit Ayla instead. Which index is she at?
                """),
            new WorkedExample(
                "Room by room",
                """
                string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                int room = 0;
                Console.WriteLine($"You stand in the {rooms[room]}.");
                room++;
                Console.WriteLine($"You walk into the {rooms[room]}.");
                room += 2;
                Console.WriteLine($"You climb up to the {rooms[room]}.");
                """,
                """
                The index comes from a variable, `room`, so the same `rooms[room]` gives a different room each time.

                It starts at 0, the Courtyard. `room++` makes it 1, the Hall. `room += 2` makes it 3, the Tower. The program works out where you are as it goes.

                **Try this:** change `room += 2` to `room++`. Where do you end up?
                """),
            new WorkedExample(
                "Empty to start with",
                """
                int[] scores = new int[3];
                Console.WriteLine($"Before: {scores[0]}, {scores[1]}, {scores[2]}");
                scores[0] = 12;
                scores[2] = 7;
                Console.WriteLine($"After: {scores[0]}, {scores[1]}, {scores[2]}");
                """,
                """
                This prints:

                ```text
                Before: 0, 0, 0
                After: 12, 0, 7
                ```

                `new int[3]` makes three elements, all 0. The two assignments fill in the first and the last. The middle one was never changed, so it's still 0.

                **Try this:** change `int` to `bool` in both places on line 1, and the assignments to `true`. What do the elements start as?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                Console.WriteLine(party[1]);
                """,
                "What does this print?",
                ["Bram", "Ayla", "Cole", "System.String[]"],
                0,
                "Indexes start at 0, so index 1 is the second element: Bram."),
            new PredictQuestion(
                """
                int[] gold = [5, 10, 15];
                gold[0] = gold[2];
                Console.WriteLine($"{gold[0]} {gold[1]} {gold[2]}");
                """,
                "What does this print?",
                ["15 10 15", "5 10 15", "15 10 5", "10 10 15"],
                0,
                "gold[0] = gold[2] copies the value at index 2, 15, into index 0. Index 2 keeps its 15, so both ends now hold 15."),
            new PredictQuestion(
                """
                bool[] doors = new bool[2];
                doors[0] = true;
                Console.WriteLine($"{doors[0]} {doors[1]}");
                """,
                "What does this print?",
                ["True False", "True True", "true false", "False False"],
                0,
                "A new bool array starts with every element false. Only index 0 was changed, and bools print with a capital letter."),
            new PredictQuestion(
                """
                string[] rooms = ["Gate", "Hall", "Tower"];
                int here = 1;
                Console.WriteLine(rooms[here + 1]);
                """,
                "What does this print?",
                ["Tower", "Hall", "Gate", "2"],
                0,
                "here + 1 works out to 2 first, and rooms[2] is Tower. Any int expression can be an index."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Who leads?",
                Prompt = """
                    Write a program that makes `string[] party = ["Ayla", "Bram", "Cole"];` and prints the first hero in a sentence, using `party[0]`:

                    ```text
                    Ayla leads the way.
                    ```
                    """,
                ExpectedOutput = "Ayla leads the way.",
                MustContain = ["party[0]"],
                MustNotContain = ["Ayla leads"],
                Hint = "Put party[0] in braces inside $\"...\", followed by the rest of the sentence.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine($"{party[0]} leads the way.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e2",
                Tier = ExerciseTier.Core,
                Title = "First and last",
                Prompt = """
                    Write a program with an array called `rooms` holding `"Courtyard"`, `"Hall"`, `"Armoury"` and `"Tower"`. Print the first room and the last room, reading each one by its index:

                    ```text
                    You start in the Courtyard.
                    The Tower waits at the end.
                    ```
                    """,
                ExpectedOutput = "You start in the Courtyard.\nThe Tower waits at the end.",
                MustContain = ["rooms[0]", "rooms[3]"],
                MustNotContain = ["the Courtyard.", "The Tower"],
                Hint = "Four elements have the indexes 0, 1, 2 and 3. The first is at 0 and the last at 3.",
                Solution = """
                    string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                    Console.WriteLine($"You start in the {rooms[0]}.");
                    Console.WriteLine($"The {rooms[3]} waits at the end.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Counting from 0",
                Prompt = """
                    This program was written by someone who counts from 1. It prints the wrong heroes, and then stops with an error on the last line. Fix the indexes so it prints:

                    ```text
                    First: Ayla
                    Second: Bram
                    Third: Cole
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine($"First: {party[1]}");
                    Console.WriteLine($"Second: {party[2]}");
                    Console.WriteLine($"Third: {party[3]}");
                    """,
                ExpectedOutput = "First: Ayla\nSecond: Bram\nThird: Cole",
                MustContain = ["party[0]", "party[1]", "party[2]"],
                MustNotContain = ["party[3]"],
                Hint = "The first element is at index 0. Each index here is one too big.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine($"First: {party[0]}");
                    Console.WriteLine($"Second: {party[1]}");
                    Console.WriteLine($"Third: {party[2]}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The goblin's blow",
                Prompt = """
                    Write a program with `int[] health = [30, 45, 28];`, the health of Ayla, Bram and Cole. A goblin hits Bram for 12: take it off his element with `-=`. Then print his health:

                    ```text
                    Bram has 33 health.
                    ```
                    """,
                ExpectedOutput = "Bram has 33 health.",
                MustContain = ["health[1] -= 12"],
                MustNotContain = ["33"],
                Hint = "Bram is the second hero, so his health is at index 1. An element works with -= just like a variable.",
                Solution = """
                    int[] health = [30, 45, 28];
                    health[1] -= 12;
                    Console.WriteLine($"Bram has {health[1]} health.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three purses",
                Prompt = """
                    Without looking back, write a program that uses `new` to make an int array of 3 elements called `gold`, puts 50 in the middle element, and prints all three, with commas between them:

                    ```text
                    0, 50, 0
                    ```
                    """,
                ExpectedOutput = "0, 50, 0",
                MustContain = ["new int[3]", "gold[1] = 50"],
                MustNotContain = ["0, 50"],
                Hint = "new int[3] makes three elements that start at 0. The middle one of three is at index 1.",
                Solution = """
                    int[] gold = new int[3];
                    gold[1] = 50;
                    Console.WriteLine($"{gold[0]}, {gold[1]}, {gold[2]}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Swap places",
                Prompt = """
                    Ayla and Cole are in each other's places. Without changing the collection expression, swap the first and last elements with code, so it prints:

                    ```text
                    Ayla, Bram, Cole
                    ```

                    To swap two cups of water you need a third cup. Here, a third variable holds one name while you move the other.
                    """,
                StarterCode = """
                    string[] order = ["Cole", "Bram", "Ayla"];
                    Console.WriteLine($"{order[0]}, {order[1]}, {order[2]}");
                    """,
                ExpectedOutput = "Ayla, Bram, Cole",
                MustContain = ["order[0] = order[2]"],
                MustNotContain = ["[\"Ayla\""],
                Hint = "Keep the first name in a string variable. Then copy the last element into the first, and the kept name into the last.",
                Solution = """
                    string[] order = ["Cole", "Bram", "Ayla"];
                    string first = order[0];
                    order[0] = order[2];
                    order[2] = first;
                    Console.WriteLine($"{order[0]}, {order[1]}, {order[2]}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Exploring the keep",
                Prompt = """
                    Write a program with the array `rooms` holding `"Courtyard"`, `"Hall"`, `"Armoury"` and `"Tower"`, and an int variable `room` that starts at 0. Print where you are. Then move on with `room++` and print again. Then jump ahead two rooms with `room += 2` and print a third time. Use the same `rooms[room]` each time:

                    ```text
                    You are in the Courtyard.
                    You are in the Hall.
                    You are in the Tower.
                    ```
                    """,
                ExpectedOutput = "You are in the Courtyard.\nYou are in the Hall.\nYou are in the Tower.",
                MustContain = ["rooms[room]", "room++", "room += 2"],
                MustNotContain = ["in the Courtyard", "in the Hall", "in the Tower"],
                Hint = "The three WriteLines are identical: $\"You are in the {rooms[room]}.\". Only room changes between them.",
                Solution = """
                    string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                    int room = 0;
                    Console.WriteLine($"You are in the {rooms[room]}.");
                    room++;
                    Console.WriteLine($"You are in the {rooms[room]}.");
                    room += 2;
                    Console.WriteLine($"You are in the {rooms[room]}.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Who drinks the potion?",
                Prompt = """
                    Write a program for a healing potion. The party is `["Ayla", "Bram", "Cole"]` and their health is `[30, 33, 28]`, in two arrays. Ask who drinks the potion, as a number from 1 to 3, and read the answer with int.TryParse. If it's a number from 1 to 3, turn it into an index by taking 1 away, add 10 to that hero's health, and say what happened. Otherwise, print `Nobody drinks the potion.`

                    If the player types `2`:

                    ```text
                    Who drinks the potion? (1, 2 or 3)
                    Bram drinks it and has 43 health.
                    ```

                    If the player types `7`:

                    ```text
                    Who drinks the potion? (1, 2 or 3)
                    Nobody drinks the potion.
                    ```
                    """,
                Input = ["2"],
                ExpectedOutput = "Who drinks the potion? (1, 2 or 3)\nBram drinks it and has 43 health.",
                MustContain = ["party[", "health[", "- 1"],
                MustNotContain = ["43", "Bram drinks"],
                Hint = "Players count from 1 and indexes count from 0, so the hero the player calls 2 is at index 1. Work out the index once, store it in a variable, and use it for both arrays.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] health = [30, 33, 28];
                    Console.WriteLine("Who drinks the potion? (1, 2 or 3)");
                    string answer = Console.ReadLine() ?? "";
                    if (int.TryParse(answer, out int choice) && choice >= 1 && choice <= 3)
                    {
                        int index = choice - 1;
                        health[index] += 10;
                        Console.WriteLine($"{party[index]} drinks it and has {health[index]} health.");
                    }
                    else
                    {
                        Console.WriteLine("Nobody drinks the potion.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.2.d1",
                Prompt = """
                    A potion should bring Ayla up to 40 health, but the compiler stops with `CS0029: Cannot implicitly convert type 'string' to 'int'`. Fix it so it prints:

                    ```text
                    Ayla has 40 health.
                    ```
                    """,
                BrokenCode = """
                    int[] health = [30, 45, 28];
                    health[0] = "40";
                    Console.WriteLine($"Ayla has {health[0]} health.");
                    """,
                ExpectedOutput = "Ayla has 40 health.",
                Hint = "An element of an int array can only hold an int. What do the quotes turn 40 into?",
                Solution = """
                    int[] health = [30, 45, 28];
                    health[0] = 40;
                    Console.WriteLine($"Ayla has {health[0]} health.");
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.2.d2",
                Prompt = """
                    Cole is meant to keep watch tonight, but this prints `Bram keeps watch tonight.` Fix it so it prints:

                    ```text
                    Cole keeps watch tonight.
                    ```
                    """,
                BrokenCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine($"{party[1]} keeps watch tonight.");
                    """,
                ExpectedOutput = "Cole keeps watch tonight.",
                Hint = "Cole is the third hero. Counting from 0, which index is that?",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine($"{party[2]} keeps watch tonight.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What index does the first element of an array have?",
                null,
                ["0", "1", "-1", "It depends on the array's type"],
                0,
                "Indexes start at 0 in every C# array. An index says how far an element is from the start, and the first is no distance away."),
            new QuizQuestion(
                "What is the index of \"Dara\"?",
                """
                string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                """,
                ["3", "4", "0", "1"],
                0,
                "Counting from 0: Ayla is 0, Bram 1, Cole 2 and Dara 3. The last index is one less than the number of elements."),
            new QuizQuestion(
                "What does new int[4] make?",
                null,
                ["An array of 4 ints, each starting at 0", "One int holding 4", "An empty array that can grow to 4 elements", "An array holding 0, 1, 2 and 3"],
                0,
                "new int[4] makes four elements. A new array's ints all start at 0, ready for you to fill in."),
            new QuizQuestion(
                "Which line changes the second hero to Eli?",
                null,
                ["party[1] = \"Eli\";", "party[2] = \"Eli\";", "party = \"Eli\";", "party[1] == \"Eli\";"],
                0,
                "The second element is at index 1, and = puts a new value into it. == only compares, and party = \"Eli\" tries to replace the whole array with a string."),
            new QuizQuestion(
                "What does names[0] hold after this line?",
                """
                string[] names = new string[2];
                """,
                ["null", "\"\"", "\"names\"", "0"],
                0,
                "A new string array's elements start as null: no value at all. It isn't the same as empty text."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.2.c1", "What is an index?", "An element's position in an array, counting from 0. The first element is at index 0."),
            new RecapCard("1.8.2.c2", "How do you read and change the element at index 2?", "Read it with name[2], and change it with name[2] = value;."),
            new RecapCard("1.8.2.c3", "What does new int[3] give you?", "An array of three ints, each starting at 0. A new bool array starts false, and a new string array starts null."),
            new RecapCard("1.8.2.c4", "An array has 5 elements. What is its last index?", "4: always one less than the number of elements."),
        ],
    };

    private static LessonContent LengthAndStayingInBounds() => new()
    {
        LessonId = "1.8.3",
        Concept = """
            Every array knows how many elements it holds. Its **Length** gives you that number: `party.Length`.

            Why you'd want it: code that works however big the array is. A party of three today might be a party of four tomorrow, and code that says `party.Length` instead of 3 keeps working. Length also tells you where the array ends, which is how you keep your indexes inside it.

            Think of a row of lockers numbered from 0. With 5 lockers, the numbers go from 0 to 4. There's no locker 5: asking for it means walking past the end of the row.

            **Using Length:**

            ```
            string[] party = ["Ayla", "Bram", "Cole"];
            Console.WriteLine($"The party has {party.Length} heroes.");
            Console.WriteLine($"Last in line: {party[party.Length - 1]}");
            ```

            ```text
            The party has 3 heroes.
            Last in line: Cole
            ```

            **Piece by piece:**

            - `party.Length` is an int: the number of elements, here 3. The dot means "the one belonging to", as it does in `Console.WriteLine`, so this is the party's Length.
            - Length has no brackets after it. It isn't a method that does a job; it's a fact about the array that you read.
            - `party.Length - 1` is 2, the last index. So `party[party.Length - 1]` is always the last element, whatever the array's size.

            **Staying in bounds.** An array's **bounds** are the indexes it really has: from 0 up to `Length - 1`. An index outside them doesn't exist. The compiler doesn't catch it, because an index usually comes from a variable, worked out while the program runs. So the program finds out when it gets to that line, and stops:

            ```text
            IndexOutOfRangeException: Index was outside the bounds of the array.
            ```

            When an index comes from the player or from a calculation, check it before you use it:

            ```
            int slot = 5;
            if (slot >= 0 && slot < party.Length)
            {
                Console.WriteLine(party[slot]);
            }
            ```

            **Strings have a Length too.** `"Ayla".Length` is 4: the number of letters, spaces and other symbols in the text. A name whose Length is 0 is empty, which is what you get when the player presses Enter without typing anything.

            **The rules:**

            1. Length is how many elements an array holds, or how many letters, spaces and symbols a string holds.
            2. The first index is 0 and the last is `Length - 1`.
            3. An index below 0, or at Length or above, stops the program with an IndexOutOfRangeException.
            4. Check an index you didn't write yourself before you use it.

            **Common mistakes:**

            - `party[party.Length]` for the last element. Length is one past the end; the last index is `Length - 1`.
            - `slot <= party.Length` in a check. It lets Length itself through, which is one too far. Use `<`.
            - Brackets after it, as in `party.Length()`. Length isn't a method, so the compiler stops with **CS1955**, saying it can't be used like one.
            """,
        UnderTheHood = """
            An array keeps its Length alongside its elements, written once when the array is made. Reading `party.Length` just looks it up: nothing is counted, so it's as quick for a million elements as for three.

            Every time your program uses an index, the computer quietly checks it against the Length before it touches the element. If the index is out of bounds, the program stops with the exception, instead of reading whatever happens to be in the memory past the end, which could belong to something else entirely. Some older languages skip that check, and reading past the end of an array is a famous cause of strange bugs in them. Ordinary C# always checks.

            The check happens while the program runs, not when it's compiled. Even `party[10]`, which is plainly too big for three heroes, compiles without an error. The compiler leaves bounds to the running program, which is the only place that can be sure.

            Arrays and strings share the name Length because both are rows: an array is a row of elements, and a string is a row of letters and symbols. Unit 1.9 shows that you can read a string's letters by index too.
            """,
        Words =
        [
            new GlossaryWord("bounds", "The indexes an array really has, from 0 up to one less than its Length. Using any other index stops the program."),
        ],
        Examples =
        [
            new WorkedExample(
                "Counting the party",
                """
                string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                Console.WriteLine($"The party has {party.Length} heroes.");
                Console.WriteLine($"First in line: {party[0]}");
                Console.WriteLine($"Last in line: {party[party.Length - 1]}");
                """,
                """
                `party.Length` is 4, because the collection expression lists four names.

                The last index is `party.Length - 1`, which is 3: Dara. The first is always index 0.

                **Try this:** take Dara out of the collection expression. Without any other change, the program says 3 heroes, and Cole is last in line.
                """),
            new WorkedExample(
                "How long is a name?",
                """
                string name = "Ayla";
                string title = "Bram the Bold";
                Console.WriteLine($"{name} has {name.Length} characters.");
                Console.WriteLine($"{title} has {title.Length} characters.");
                """,
                """
                This prints:

                ```text
                Ayla has 4 characters.
                Bram the Bold has 13 characters.
                ```

                A string's Length counts everything in it, spaces too: "Bram the Bold" is 4 letters, a space, 3 letters, a space and 4 more letters.

                **Try this:** set `name` to `""`. Its Length is 0.
                """),
            new WorkedExample(
                "Checking before you look",
                """
                string[] bag = ["rope", "torch", "bread"];
                Console.WriteLine($"Which slot? (1 to {bag.Length})");
                string answer = Console.ReadLine() ?? "";
                if (int.TryParse(answer, out int slot) && slot >= 1 && slot <= bag.Length)
                {
                    Console.WriteLine($"Slot {slot} holds the {bag[slot - 1]}.");
                }
                else
                {
                    Console.WriteLine("That slot isn't in your bag.");
                }
                """,
                """
                The player counts slots from 1, so a good answer is from 1 up to `bag.Length`, and the index is `slot - 1`. Checking `slot <= bag.Length` is right here, because slot counts from 1; the index it leads to, `slot - 1`, is never more than `Length - 1`.

                When you tap Run, nobody types an answer, so TryParse fails and the program prints `That slot isn't in your bag.` instead of stopping.

                **Try this:** in a program of your own, shorten the condition to just `int.TryParse(answer, out int slot)`. Type 9, and see the IndexOutOfRangeException that the bounds check was protecting you from.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] gold = [5, 10, 15, 20];
                Console.WriteLine(gold.Length);
                """,
                "What does this print?",
                ["4", "3", "20", "50"],
                0,
                "Length is the number of elements, not the last element or the total. There are four."),
            new PredictQuestion(
                """
                string[] rooms = ["Hall", "Armoury", "Tower"];
                Console.WriteLine(rooms[rooms.Length - 1]);
                """,
                "What does this print?",
                ["Tower", "Armoury", "It stops with an IndexOutOfRangeException", "2"],
                0,
                "rooms.Length is 3, so rooms.Length - 1 is 2: the last index. rooms[2] is Tower."),
            new PredictQuestion(
                """
                int[] hp = [30, 45];
                Console.WriteLine(hp[2]);
                """,
                "What happens?",
                ["It stops with an IndexOutOfRangeException", "It prints 45", "It prints 0", "The compiler reports an error"],
                0,
                "Two elements have the indexes 0 and 1 only. The compiler doesn't check bounds, so the program stops when it reaches hp[2]."),
            new PredictQuestion(
                """
                string word = "Ember fall";
                Console.WriteLine(word.Length);
                """,
                "What does this print?",
                ["10", "9", "2", "11"],
                0,
                "Length counts every letter and the space: 5 letters, a space and 4 letters make 10."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the party",
                Prompt = """
                    Write a program with an array called `party` holding `"Ayla"`, `"Bram"`, `"Cole"` and `"Dara"`. Use Length to say how many heroes there are:

                    ```text
                    The party has 4 heroes.
                    ```
                    """,
                ExpectedOutput = "The party has 4 heroes.",
                MustContain = ["party.Length"],
                MustNotContain = ["has 4"],
                Hint = "Put party.Length in braces inside $\"...\".",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                    Console.WriteLine($"The party has {party.Length} heroes.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The last room",
                Prompt = """
                    Write a program with an array called `rooms` holding `"Courtyard"`, `"Hall"`, `"Armoury"`, `"Tower"` and `"Vault"`. Print the last room, finding its index with Length rather than writing 4:

                    ```text
                    The Vault is the last room.
                    ```
                    """,
                ExpectedOutput = "The Vault is the last room.",
                MustContain = ["Length - 1"],
                MustNotContain = ["rooms[4]", "The Vault"],
                Hint = "The last index is always one less than the Length: rooms[rooms.Length - 1].",
                Solution = """
                    string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower", "Vault"];
                    Console.WriteLine($"The {rooms[rooms.Length - 1]} is the last room.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e3",
                Tier = ExerciseTier.Core,
                Title = "One past the end",
                Prompt = """
                    This program should print the last pile of gold, but it stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` Fix it so it prints:

                    ```text
                    The last pile has 7 gold.
                    ```
                    """,
                StarterCode = """
                    int[] gold = [12, 30, 7];
                    Console.WriteLine($"The last pile has {gold[gold.Length]} gold.");
                    """,
                ExpectedOutput = "The last pile has 7 gold.",
                MustContain = ["gold.Length - 1"],
                Hint = "gold.Length is 3, but the indexes are 0, 1 and 2. What's the last one?",
                Solution = """
                    int[] gold = [12, 30, 7];
                    Console.WriteLine($"The last pile has {gold[gold.Length - 1]} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e4",
                Tier = ExerciseTier.Core,
                Title = "How long is your name?",
                Prompt = """
                    Write a program that asks `What is your name?`, reads the answer, and says how many characters it has, using the string's Length. If the player types `Cole Ashby`:

                    ```text
                    What is your name?
                    Cole Ashby has 10 characters.
                    ```
                    """,
                Input = ["Cole Ashby"],
                ExpectedOutput = "What is your name?\nCole Ashby has 10 characters.",
                MustContain = [".Length"],
                MustNotContain = ["10"],
                Hint = "Read the name into a string variable with ReadLine and ?? \"\", then print it with {name.Length} after it.",
                Solution = """
                    Console.WriteLine("What is your name?");
                    string name = Console.ReadLine() ?? "";
                    Console.WriteLine($"{name} has {name.Length} characters.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A name that fits the scroll",
                Prompt = """
                    The hall of heroes has room for names of up to 10 characters. Write a program that asks for a name and then:

                    - prints `A hero needs a name.` if its Length is 0,
                    - prints `That name is too long for the scroll.` if it's longer than 10,
                    - and otherwise prints `Welcome, ` and the name, and `!`.

                    If the player types `Bartholomew`:

                    ```text
                    Name your hero (up to 10 characters):
                    That name is too long for the scroll.
                    ```
                    """,
                Input = ["Bartholomew"],
                ExpectedOutput = "Name your hero (up to 10 characters):\nThat name is too long for the scroll.",
                MustContain = [".Length"],
                Hint = "An if, an else if and an else. The first checks name.Length == 0, and the second name.Length > 10.",
                Solution = """
                    Console.WriteLine("Name your hero (up to 10 characters):");
                    string name = Console.ReadLine() ?? "";
                    if (name.Length == 0)
                    {
                        Console.WriteLine("A hero needs a name.");
                    }
                    else if (name.Length > 10)
                    {
                        Console.WriteLine("That name is too long for the scroll.");
                    }
                    else
                    {
                        Console.WriteLine($"Welcome, {name}!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the price list",
                Prompt = """
                    Without looking back, write a program with `int[] prices = [12, 30, 7, 55];` that prints how many prices there are and the last price, using Length for both:

                    ```text
                    4 prices. The last is 55 gold.
                    ```
                    """,
                ExpectedOutput = "4 prices. The last is 55 gold.",
                MustContain = [".Length"],
                MustNotContain = ["4 prices", "55 gold", "prices[3]"],
                Hint = "prices.Length is the count, and prices[prices.Length - 1] is the last element.",
                Solution = """
                    int[] prices = [12, 30, 7, 55];
                    Console.WriteLine($"{prices.Length} prices. The last is {prices[prices.Length - 1]} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Check before you enter",
                Prompt = """
                    When the player types 7, this program stops with an IndexOutOfRangeException. Add a check that uses `rooms.Length`, so a room the array doesn't have gets a message instead. If the player types `7`:

                    ```text
                    Which room? (0 to 3)
                    There's no room 7.
                    ```

                    A room that exists should still work: typing `2` prints `You enter the Armoury.`
                    """,
                StarterCode = """
                    string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                    Console.WriteLine("Which room? (0 to 3)");
                    string answer = Console.ReadLine() ?? "";
                    int room = int.Parse(answer);
                    Console.WriteLine($"You enter the {rooms[room]}.");
                    """,
                Input = ["7"],
                ExpectedOutput = "Which room? (0 to 3)\nThere's no room 7.",
                MustContain = ["rooms.Length"],
                Hint = "Wrap the last WriteLine in an if that checks room >= 0 && room < rooms.Length, with an else for the message.",
                Solution = """
                    string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                    Console.WriteLine("Which room? (0 to 3)");
                    string answer = Console.ReadLine() ?? "";
                    int room = int.Parse(answer);
                    if (room >= 0 && room < rooms.Length)
                    {
                        Console.WriteLine($"You enter the {rooms[room]}.");
                    }
                    else
                    {
                        Console.WriteLine($"There's no room {room}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rummaging in the bag",
                Prompt = """
                    Write a program for a bag with 4 slots: `["rope", "", "torch", "potion"]`. An empty string means an empty slot. Say how many slots there are, using Length, and ask for a slot from 1 to the Length. Then:

                    - if the answer isn't a number from 1 to the Length, print `There's no such slot.`,
                    - if that slot's string has a Length of 0, print `Slot 2 is empty.` (with the slot's number),
                    - otherwise print `Slot 3 holds the torch.` (with the slot's number and item).

                    If the player types `2`:

                    ```text
                    Your bag has 4 slots.
                    Pick a slot from 1 to 4:
                    Slot 2 is empty.
                    ```
                    """,
                Input = ["2"],
                ExpectedOutput = "Your bag has 4 slots.\nPick a slot from 1 to 4:\nSlot 2 is empty.",
                MustContain = ["bag.Length"],
                MustNotContain = ["4 slots", "from 1 to 4", "Slot 2"],
                Hint = "Check the answer with TryParse and bounds, as in the last example. Inside, put bag[slot - 1] in a variable, and check that string's Length with a second if.",
                Solution = """
                    string[] bag = ["rope", "", "torch", "potion"];
                    Console.WriteLine($"Your bag has {bag.Length} slots.");
                    Console.WriteLine($"Pick a slot from 1 to {bag.Length}:");
                    string answer = Console.ReadLine() ?? "";
                    if (int.TryParse(answer, out int slot) && slot >= 1 && slot <= bag.Length)
                    {
                        string item = bag[slot - 1];
                        if (item.Length == 0)
                        {
                            Console.WriteLine($"Slot {slot} is empty.");
                        }
                        else
                        {
                            Console.WriteLine($"Slot {slot} holds the {item}.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("There's no such slot.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.3.d1",
                Prompt = """
                    There are only three piles of gold, so asking for pile 3 should get a message. Instead, the program stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` Fix the check so it prints:

                    ```text
                    There's no pile 3.
                    ```
                    """,
                BrokenCode = """
                    int[] gold = [12, 30, 7];
                    int pile = 3;
                    if (pile >= 0 && pile <= gold.Length)
                    {
                        Console.WriteLine($"Pile {pile} has {gold[pile]} gold.");
                    }
                    else
                    {
                        Console.WriteLine($"There's no pile {pile}.");
                    }
                    """,
                ExpectedOutput = "There's no pile 3.",
                Hint = "The indexes are 0, 1 and 2, and gold.Length is 3. Does the check let 3 through?",
                Solution = """
                    int[] gold = [12, 30, 7];
                    int pile = 3;
                    if (pile >= 0 && pile < gold.Length)
                    {
                        Console.WriteLine($"Pile {pile} has {gold[pile]} gold.");
                    }
                    else
                    {
                        Console.WriteLine($"There's no pile {pile}.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.3.d2",
                Prompt = """
                    This should say how many heroes there are, but the compiler stops with **CS1955**, saying Length can't be used like a method. Fix it so it prints:

                    ```text
                    3 heroes
                    ```
                    """,
                BrokenCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine($"{party.Length()} heroes");
                    """,
                ExpectedOutput = "3 heroes",
                Hint = "Length is a fact you read, not a method you call. Methods have brackets after them; Length doesn't.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    Console.WriteLine($"{party.Length} heroes");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is party.Length here?",
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                """,
                ["3", "2", "4", "Cole"],
                0,
                "Length is the number of elements. There are three, even though the last index is 2."),
            new QuizQuestion(
                "Which index is always the last element of an array called items?",
                null,
                ["items.Length - 1", "items.Length", "items.Length + 1", "1"],
                0,
                "Indexes start at 0, so the last is one less than the number of elements."),
            new QuizQuestion(
                "What happens when code uses an index outside an array's bounds?",
                null,
                ["The program stops with an IndexOutOfRangeException when it reaches that line", "The compiler reports an error before the program runs", "It gives back 0", "It reads the nearest element instead"],
                0,
                "Bounds are checked while the program runs. The compiler doesn't catch it, so the program stops when it gets there."),
            new QuizQuestion(
                "Which check keeps index inside the array bag?",
                null,
                ["index >= 0 && index < bag.Length", "index >= 0 && index <= bag.Length", "index > 0 && index < bag.Length", "index < bag.Length - 1"],
                0,
                "The bounds are 0 to Length - 1. <= lets Length itself through, > 0 shuts out the first element, and < Length - 1 shuts out the last."),
            new QuizQuestion(
                "What is \"Hi there\".Length?",
                null,
                ["8", "7", "2", "9"],
                0,
                "Length counts everything in the string: 2 letters, a space and 5 letters make 8."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.3.c1", "What does Length tell you?", "How many elements an array holds, or how many letters, spaces and symbols a string holds."),
            new RecapCard("1.8.3.c2", "What is the last index of an array called items?", "items.Length - 1."),
            new RecapCard("1.8.3.c3", "What happens with an index outside an array's bounds?", "The program stops with an IndexOutOfRangeException when it reaches that line. The compiler doesn't catch it."),
            new RecapCard("1.8.3.c4", "How do you check an index before using it?", "if (index >= 0 && index < items.Length) { ... }"),
        ],
    };

    private static LessonContent LoopingWithFor() => new()
    {
        LessonId = "1.8.4",
        Concept = """
            A **for loop** and an array fit together perfectly. The loop's counter can run through 0, 1, 2 and on, which are exactly the array's indexes, so one short loop visits every element, whatever the array's size.

            Why you'd want it: show the whole party, heal every hero, pay every guard. Without a loop, you'd write one line for each element, and the code would break the day the party grew.

            Think of calling the register at school: start at the top of the list, call each name in turn, and stop after the last one.

            **Visiting every element:**

            ```
            string[] party = ["Ayla", "Bram", "Cole"];
            for (int i = 0; i < party.Length; i++)
            {
                Console.WriteLine(party[i]);
            }
            ```

            ```text
            Ayla
            Bram
            Cole
            ```

            **Piece by piece:**

            - `int i = 0` starts the counter at the first index. `i` is short for index, and it's the name almost everyone uses for this counter.
            - `i < party.Length` keeps going while i is a real index. With 3 elements, that's 0, 1 and 2. When i reaches 3, the condition is false and the loop ends, before `party[3]` is ever used.
            - `i++` moves on to the next index after each iteration.
            - `party[i]` is the element at this iteration's index: Ayla first, then Bram, then Cole.

            **Numbering for people.** Players count from 1, so print `i + 1` and keep `i` for the index: `$"{i + 1}. {party[i]}"` prints `1. Ayla`, `2. Bram` and `3. Cole`.

            **Changing every element.** The loop can change elements as well as read them:

            ```
            for (int i = 0; i < health.Length; i++)
            {
                health[i] += 10;
            }
            ```

            Every hero gets 10 more health, however many heroes there are.

            **Two arrays, one index.** When two arrays line up, with `levels[0]` belonging to `party[0]` and so on, one loop can read both with the same i: `$"{party[i]} is level {levels[i]}."`

            **Backwards.** Start at the last index, and count down while i is 0 or more: `for (int i = party.Length - 1; i >= 0; i--)`.

            **The rules:**

            1. Start at 0.
            2. Loop while `i < Length`, never `<=`.
            3. Use `i` as the index inside the loop.
            4. Use Length rather than a number, so the loop fits any size.

            **Common mistakes:**

            - `i <= party.Length`. The last iteration uses `party[3]`, one past the end, and the program stops with an IndexOutOfRangeException.
            - Starting at 1. The loop quietly skips the first element, with no error to warn you, so it's easy to miss.
            - Writing the size as a number, as in `i < 3`. It works until the array changes size; then it skips elements or goes past the end.
            """,
        UnderTheHood = """
            The condition `i < party.Length` is checked before every iteration, and it reads Length each time. That's why the same loop works for 3 heroes or 300: nothing in it depends on the size except Length itself.

            Remember from lesson 1.8.3 that every index is checked against the bounds before it's used. In this exact shape of loop, starting at 0 and stopping before Length, i can never leave the bounds. When your program is turned into instructions for the phone's processor, that check is often left out of the loop for you, because it can never fail. The tidy loop is also the fast one.

            The counter is just an int, so anything you can do with an int, you can do with i: add 1 to it for the player, compare it with something, or use it to pick the matching element from a second array.

            There's another way to walk through an array, coming in lesson 1.8.5: foreach, which hands you each element without any index at all.
            """,
        Examples =
        [
            new WorkedExample(
                "Roll call",
                """
                string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                Console.WriteLine("Roll call:");
                for (int i = 0; i < party.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {party[i]}");
                }
                """,
                """
                This prints:

                ```text
                Roll call:
                1. Ayla
                2. Bram
                3. Cole
                4. Dara
                ```

                i goes 0, 1, 2, 3. Each time, `party[i]` reads that element, and `i + 1` turns the index into the number a person would use. When i reaches 4, `4 < 4` is false and the loop ends.

                **Try this:** add a fifth hero to the collection expression. The loop prints five lines without any other change.
                """),
            new WorkedExample(
                "Rest at the inn",
                """
                int[] health = [30, 12, 45];
                for (int i = 0; i < health.Length; i++)
                {
                    health[i] += 10;
                }
                for (int i = 0; i < health.Length; i++)
                {
                    Console.WriteLine($"Hero {i + 1} has {health[i]} health.");
                }
                """,
                """
                The first loop changes every element: 30 becomes 40, 12 becomes 22, and 45 becomes 55.

                The second loop reads them back and prints them. Each loop has its own i, made fresh in its own for line, so using the same name twice is fine.

                **Try this:** change `+= 10` to `-= 5`, as if a trap caught the whole party.
                """),
            new WorkedExample(
                "Two arrays, side by side",
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                int[] levels = [3, 5, 4];
                for (int i = 0; i < party.Length; i++)
                {
                    Console.WriteLine($"{party[i]} is level {levels[i]}.");
                }
                """,
                """
                The arrays line up: Ayla's level is at index 0 in `levels`, just as her name is at index 0 in `party`.

                The same i reads both, so each line pairs a name with its level: `Ayla is level 3.`, `Bram is level 5.` and `Cole is level 4.`

                **Try this:** add a third array of classes, such as ranger, warrior and cook, and print it on the same line.
                """),
            new WorkedExample(
                "Retreat!",
                """
                string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                Console.WriteLine("You run back down:");
                for (int i = rooms.Length - 1; i >= 0; i--)
                {
                    Console.WriteLine(rooms[i]);
                }
                """,
                """
                This loop starts at the last index, `rooms.Length - 1`, which is 3, and counts down with `i--`.

                It runs while `i >= 0`, so index 0, the Courtyard, is the last one printed. Then i becomes -1 and the loop ends.

                **Try this:** change `i >= 0` to `i > 0`. Which room goes missing?
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] gold = [5, 10, 15, 20];
                int total = 0;
                for (int i = 0; i < gold.Length; i++)
                {
                    total += gold[i];
                }
                Console.WriteLine(total);
                """,
                "What does this print?",
                ["50", "4", "20", "30"],
                0,
                "The loop visits all four elements and adds each one: 5 + 10 + 15 + 20 is 50."),
            new PredictQuestion(
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                for (int i = 1; i < party.Length; i++)
                {
                    Console.WriteLine(party[i]);
                }
                """,
                "What does this print?",
                ["Bram, then Cole", "Ayla, Bram and Cole", "Ayla and Bram", "Bram and Cole, then it stops with an IndexOutOfRangeException"],
                0,
                "i starts at 1, so index 0, Ayla, is never visited. The loop still stops before 3, so nothing goes out of bounds."),
            new PredictQuestion(
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                for (int i = 0; i <= party.Length; i++)
                {
                    Console.WriteLine(party[i]);
                }
                """,
                "What happens?",
                ["It prints all three names, then stops with an IndexOutOfRangeException", "It prints all three names", "It prints Ayla and Bram", "The compiler reports an error"],
                0,
                "<= lets i reach 3, and party[3] is one past the end. The three good iterations print first; the fourth stops the program."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Roll call",
                Prompt = """
                    Write a program with an array called `party` holding `"Ayla"`, `"Bram"`, `"Cole"` and `"Dara"`. Print each name on its own line, with a for loop that uses `party.Length`:

                    ```text
                    Ayla
                    Bram
                    Cole
                    Dara
                    ```
                    """,
                ExpectedOutput = "Ayla\nBram\nCole\nDara",
                MustContain = ["for (", "party.Length", "party[i]"],
                MustNotContain = ["party[0]"],
                Hint = "for (int i = 0; i < party.Length; i++), and inside the block, print party[i].",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine(party[i]);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A map of the keep",
                Prompt = """
                    Write a program with an array called `rooms` holding `"Courtyard"`, `"Hall"`, `"Armoury"` and `"Tower"`. Print them numbered from 1, with a for loop:

                    ```text
                    1. Courtyard
                    2. Hall
                    3. Armoury
                    4. Tower
                    ```
                    """,
                ExpectedOutput = "1. Courtyard\n2. Hall\n3. Armoury\n4. Tower",
                MustContain = ["for (", ".Length", "i + 1"],
                MustNotContain = ["1. Courtyard"],
                Hint = "The index starts at 0, but the numbers start at 1: print i + 1, then rooms[i].",
                Solution = """
                    string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                    for (int i = 0; i < rooms.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {rooms[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Counting for people",
                Prompt = """
                    This roll call numbers the heroes from 0, which looks odd to a player. Number them from 1 instead, without changing which hero is printed, so it prints:

                    ```text
                    1. Ayla
                    2. Bram
                    3. Cole
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{i}. {party[i]}");
                    }
                    """,
                ExpectedOutput = "1. Ayla\n2. Bram\n3. Cole",
                MustContain = ["i + 1", "party[i]"],
                Hint = "Keep party[i] as it is: it's the right hero. Only the number shown needs to be one more than i.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {party[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Pay day",
                Prompt = """
                    Write a program with `int[] gold = [10, 25, 5];`, the gold of three heroes. The guild pays each of them 20. In one for loop, add 20 to each element and print it:

                    ```text
                    Hero 1: 30 gold
                    Hero 2: 45 gold
                    Hero 3: 25 gold
                    ```
                    """,
                ExpectedOutput = "Hero 1: 30 gold\nHero 2: 45 gold\nHero 3: 25 gold",
                MustContain = ["for (", "gold[i] += 20"],
                MustNotContain = ["30 gold", "45"],
                Hint = "Inside the loop, gold[i] += 20 changes this hero's element. Print it after, with i + 1 as the hero's number.",
                Solution = """
                    int[] gold = [10, 25, 5];
                    for (int i = 0; i < gold.Length; i++)
                    {
                        gold[i] += 20;
                        Console.WriteLine($"Hero {i + 1}: {gold[i]} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: names and levels",
                Prompt = """
                    Without looking back, write a program with two arrays that line up: `party` holding `"Ayla"`, `"Bram"`, `"Cole"` and `"Dara"`, and `levels` holding 3, 5, 4 and 2. With one for loop, print each hero with their level:

                    ```text
                    Ayla is level 3.
                    Bram is level 5.
                    Cole is level 4.
                    Dara is level 2.
                    ```
                    """,
                ExpectedOutput = "Ayla is level 3.\nBram is level 5.\nCole is level 4.\nDara is level 2.",
                MustContain = ["for (", "party[i]", "levels[i]"],
                MustNotContain = ["level 3"],
                Hint = "One loop, one i, two arrays: party[i] and levels[i] belong to the same hero.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i]} is level {levels[i]}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The missing room",
                Prompt = """
                    This program should list every room, but the Tower never appears. Fix the loop's condition so it prints:

                    ```text
                    Courtyard
                    Hall
                    Armoury
                    Tower
                    ```
                    """,
                StarterCode = """
                    string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                    for (int i = 0; i < rooms.Length - 1; i++)
                    {
                        Console.WriteLine(rooms[i]);
                    }
                    """,
                ExpectedOutput = "Courtyard\nHall\nArmoury\nTower",
                MustContain = ["i < rooms.Length"],
                MustNotContain = ["Length - 1"],
                Hint = "i < rooms.Length already stops before the end. Taking 1 away as well stops one element too soon.",
                Solution = """
                    string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                    for (int i = 0; i < rooms.Length; i++)
                    {
                        Console.WriteLine(rooms[i]);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The way back",
                Prompt = """
                    Write a program with the array `rooms` holding `"Courtyard"`, `"Hall"`, `"Armoury"` and `"Tower"`. You're in the Tower and need to get out: print the rooms from last to first with a for loop that counts down, then a final line:

                    ```text
                    Tower
                    Armoury
                    Hall
                    Courtyard
                    You are back outside.
                    ```
                    """,
                ExpectedOutput = "Tower\nArmoury\nHall\nCourtyard\nYou are back outside.",
                MustContain = ["for (", "Length - 1", "i--"],
                MustNotContain = ["Console.WriteLine(\"Tower"],
                Hint = "Start i at rooms.Length - 1, loop while i >= 0, and use i-- to count down.",
                Solution = """
                    string[] rooms = ["Courtyard", "Hall", "Armoury", "Tower"];
                    for (int i = rooms.Length - 1; i >= 0; i--)
                    {
                        Console.WriteLine(rooms[i]);
                    }
                    Console.WriteLine("You are back outside.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rest by the fire",
                Prompt = """
                    The party rests, and every hero heals 10, but nobody can go above their maximum health. Write a program with three arrays that line up:

                    - `party`: `"Ayla"`, `"Bram"` and `"Cole"`
                    - `health`: 22, 31 and 5
                    - `maxHealth`: 30, 45 and 28

                    Print `The party rests by the fire.` Then, in one for loop, add 10 to each hero's health, bring it back down to their maximum if it went over, and print it as health/maximum:

                    ```text
                    The party rests by the fire.
                    Ayla: 30/30
                    Bram: 41/45
                    Cole: 15/28
                    ```
                    """,
                ExpectedOutput = "The party rests by the fire.\nAyla: 30/30\nBram: 41/45\nCole: 15/28",
                MustContain = ["for (", ".Length", "maxHealth[i]"],
                MustNotContain = ["30/30", "41"],
                Hint = "Inside the loop: health[i] += 10, then an if that checks health[i] > maxHealth[i] and, if so, sets health[i] to maxHealth[i]. Print after the if.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] health = [22, 31, 5];
                    int[] maxHealth = [30, 45, 28];
                    Console.WriteLine("The party rests by the fire.");
                    for (int i = 0; i < party.Length; i++)
                    {
                        health[i] += 10;
                        if (health[i] > maxHealth[i])
                        {
                            health[i] = maxHealth[i];
                        }
                        Console.WriteLine($"{party[i]}: {health[i]}/{maxHealth[i]}");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.4.d1",
                Prompt = """
                    This prints all three piles, and then stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` Fix it so it prints the three lines and nothing goes wrong:

                    ```text
                    Pile 1: 12 gold
                    Pile 2: 30 gold
                    Pile 3: 7 gold
                    ```
                    """,
                BrokenCode = """
                    int[] gold = [12, 30, 7];
                    for (int i = 0; i <= gold.Length; i++)
                    {
                        Console.WriteLine($"Pile {i + 1}: {gold[i]} gold");
                    }
                    """,
                ExpectedOutput = "Pile 1: 12 gold\nPile 2: 30 gold\nPile 3: 7 gold",
                Hint = "Write down the values i takes. Which one is past the last index, 2?",
                Solution = """
                    int[] gold = [12, 30, 7];
                    for (int i = 0; i < gold.Length; i++)
                    {
                        Console.WriteLine($"Pile {i + 1}: {gold[i]} gold");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which loop visits every element of party exactly once?",
                null,
                ["for (int i = 0; i < party.Length; i++)", "for (int i = 1; i < party.Length; i++)", "for (int i = 0; i <= party.Length; i++)", "for (int i = 1; i <= party.Length; i++)"],
                0,
                "Start at 0 and stop before Length. Starting at 1 skips the first element, and <= goes one past the end."),
            new QuizQuestion(
                "Why write i < party.Length rather than i < 3?",
                null,
                ["So the loop still fits when the array's size changes", "Because a number isn't allowed in a for loop", "So the loop runs faster", "Because Length counts from 1"],
                0,
                "Length always matches the array. A number written in the code goes wrong as soon as the party grows or shrinks."),
            new QuizQuestion(
                "What does this print?",
                """
                int[] hp = [5, 8];
                for (int i = 0; i < hp.Length; i++)
                {
                    hp[i] *= 2;
                }
                Console.WriteLine($"{hp[0]} {hp[1]}");
                """,
                ["10 16", "5 8", "10 8", "7 10"],
                0,
                "The loop changes every element: each one is doubled."),
            new QuizQuestion(
                "A roll call prints 0. Ayla. How do you number it from 1 for the player?",
                null,
                ["Print i + 1, and keep party[i] for the name", "Start i at 1", "Print party[i + 1]", "Use i <= party.Length"],
                0,
                "Starting at 1 or reading party[i + 1] would change which heroes are printed. Only the number shown needs the 1 added."),
            new QuizQuestion(
                "Where does a for loop that goes backwards through an array start?",
                null,
                ["At Length - 1, the last index", "At Length", "At 0", "At -1"],
                0,
                "The last index is Length - 1. The loop counts down from there while i >= 0."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.4.c1", "How do you loop through every element of an array called items?", "for (int i = 0; i < items.Length; i++), with items[i] inside the loop."),
            new RecapCard("1.8.4.c2", "Why < and not <= in that loop?", "The last index is Length - 1. With <=, the last iteration uses index Length, and the program stops with an IndexOutOfRangeException."),
            new RecapCard("1.8.4.c3", "How do you show positions to a player?", "Print i + 1, but keep using i as the index."),
            new RecapCard("1.8.4.c4", "How do you loop backwards through an array?", "Start at Length - 1, loop while i >= 0, and count down with i--."),
        ],
    };

    private static LessonContent ForeachLoops() => new()
    {
        LessonId = "1.8.5",
        Concept = """
            A **foreach loop** runs its block once for each element of an array, in order, and hands you the element each time. There's no counter and no index: it just says "for each hero in the party, do this".

            Why you'd want it: most loops over an array only need the elements themselves. Printing every item in the bag, adding up the gold, looking for a torch: none of those care about indexes. A foreach loop says exactly that, and leaves nothing to get wrong.

            Think of handing out bread to a queue. You don't number the people: you go along the queue, one person at a time, until there's nobody left.

            **The roll call, with foreach:**

            ```
            string[] party = ["Ayla", "Bram", "Cole"];
            foreach (string hero in party)
            {
                Console.WriteLine(hero);
            }
            ```

            ```text
            Ayla
            Bram
            Cole
            ```

            **Piece by piece:**

            - `foreach` is the keyword that starts the loop.
            - `string hero` declares a variable for the current element. Its type is the elements' type, and its name is up to you. The usual habit is the singular of the array's name: `hero` in `party`, `item` in `bag`, `price` in `prices`.
            - `in party` says which array to go through.
            - The block runs once per element. On the first iteration `hero` holds "Ayla", on the second "Bram", and so on, until every element has had its turn. Then the program carries on after the loop.

            **What foreach can't do.** It reads elements; it can't change them. The loop variable holds the element, and the compiler won't let you assign to it: `hero = "Eli";` inside the loop is **CS1656**, Cannot assign to 'hero' because it is a 'foreach iteration variable'. It also gives you no index, so on its own it can't number lines or read a second array alongside.

            **Choosing between for and foreach:**

            - Just reading every element, in order? Use foreach.
            - Need the index, to number lines, read a second array or change elements? Use for.

            **The rules:**

            1. `foreach (type name in array)`, then a block.
            2. The variable's type is the elements' type.
            3. The block runs once per element, from first to last.
            4. The variable can be read, but not assigned to.

            **Common mistakes:**

            - Assigning to the loop variable to change the array: CS1656. Use a for loop and `array[i] = ...` instead.
            - Using the loop variable after the loop. It only exists inside the loop, so that's **CS0103**.
            - Writing the array's name where the element is meant. `Console.WriteLine(party)` inside the loop prints `System.String[]` on every iteration.
            """,
        UnderTheHood = """
            For an array, the compiler turns a foreach loop into something very like the for loop from lesson 1.8.4: a hidden counter that starts at 0, a check against Length, and a step on to the next index. On each iteration, it copies the element at that index into your variable. So foreach is just as fast as for: it only hides the counting.

            That copy is why assigning to the variable couldn't change the array, even if it were allowed: you'd only change the copy. The compiler stops you with CS1656, because doing it is almost always a mistake.

            foreach isn't only for arrays. It works on strings, a letter at a time (unit 1.9), on the lists of unit 3.1, and on most other collections you'll meet. Learning it now pays off everywhere.
            """,
        Examples =
        [
            new WorkedExample(
                "Packing the bag",
                """
                string[] bag = ["rope", "torch", "bread"];
                foreach (string item in bag)
                {
                    Console.WriteLine($"You pack the {item}.");
                }
                Console.WriteLine("Ready to go.");
                """,
                """
                This prints:

                ```text
                You pack the rope.
                You pack the torch.
                You pack the bread.
                Ready to go.
                ```

                `item` holds "rope" on the first iteration, "torch" on the second and "bread" on the third. After the last element, the loop ends and the final line runs.

                **Try this:** add `"lantern"` to the bag. One more line is printed, with no other change.
                """),
            new WorkedExample(
                "Gathering the loot",
                """
                int[] coins = [12, 5, 30, 8];
                int total = 0;
                foreach (int pile in coins)
                {
                    total += pile;
                }
                Console.WriteLine($"You gather {total} gold.");
                """,
                """
                A running total, as in lesson 1.5.5, with foreach handing over each pile.

                `total` is declared before the loop, so it keeps its value from one iteration to the next: 12, then 17, then 47, then 55. The loop variable is an int this time, because the elements are ints.

                **Try this:** print `total` inside the loop as well, to watch it grow.
                """),
            new WorkedExample(
                "When you need the index",
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                int[] levels = [3, 5, 4];
                foreach (string hero in party)
                {
                    Console.WriteLine($"{hero} is ready.");
                }
                for (int i = 0; i < party.Length; i++)
                {
                    Console.WriteLine($"{party[i]} is level {levels[i]}.");
                }
                """,
                """
                The first loop only needs each name, so foreach is the simplest choice.

                The second needs each hero's level from a second array, and that takes an index. foreach doesn't have one, so a for loop does that job.

                **Try this:** number the first loop's lines from 1. You'll need a counter variable declared before the loop, or a for loop.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] path = ["Gate", "Hall", "Tower"];
                foreach (string room in path)
                {
                    Console.Write($"{room} ");
                }
                Console.WriteLine();
                """,
                "What does this print?",
                ["Gate Hall Tower", "Tower Hall Gate", "Gate", "System.String[] System.String[] System.String[]"],
                0,
                "foreach goes from the first element to the last, and Write keeps them all on one line."),
            new PredictQuestion(
                """
                int[] hits = [4, 12, 9];
                int big = 0;
                foreach (int hit in hits)
                {
                    if (hit > 5)
                    {
                        big++;
                    }
                }
                Console.WriteLine(big);
                """,
                "What does this print?",
                ["2", "3", "1", "21"],
                0,
                "Only 12 and 9 are more than 5, so big goes up twice."),
            new PredictQuestion(
                """
                int[] hits = [4, 12, 9];
                foreach (int hit in hits)
                {
                    hit += 1;
                }
                """,
                "What happens?",
                ["The compiler reports CS1656: the loop variable can't be assigned to", "Every element goes up by 1", "Nothing changes, but it runs", "It stops with an IndexOutOfRangeException"],
                0,
                "A foreach loop variable is read-only. To change elements, use a for loop and hits[i]."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Pack the bag",
                Prompt = """
                    Write a program with an array called `bag` holding `"rope"`, `"torch"`, `"bread"` and `"lantern"`. With a foreach loop, print a line for each item:

                    ```text
                    You pack the rope.
                    You pack the torch.
                    You pack the bread.
                    You pack the lantern.
                    ```
                    """,
                ExpectedOutput = "You pack the rope.\nYou pack the torch.\nYou pack the bread.\nYou pack the lantern.",
                MustContain = ["foreach ("],
                MustNotContain = ["the rope"],
                Hint = "foreach (string item in bag), and inside the block, print item in the sentence.",
                Solution = """
                    string[] bag = ["rope", "torch", "bread", "lantern"];
                    foreach (string item in bag)
                    {
                        Console.WriteLine($"You pack the {item}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Gather the gold",
                Prompt = """
                    Write a program with `int[] coins = [12, 5, 30, 8];`. Add up all the piles with a foreach loop and a running total, then print it:

                    ```text
                    You gather 55 gold.
                    ```
                    """,
                ExpectedOutput = "You gather 55 gold.",
                MustContain = ["foreach (", "+="],
                MustNotContain = ["55"],
                Hint = "Declare int total = 0; before the loop. Inside, add the loop variable to it. Print after the loop.",
                Solution = """
                    int[] coins = [12, 5, 30, 8];
                    int total = 0;
                    foreach (int pile in coins)
                    {
                        total += pile;
                    }
                    Console.WriteLine($"You gather {total} gold.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e3",
                Tier = ExerciseTier.Core,
                Title = "From for to foreach",
                Prompt = """
                    This loop only needs each name, not its index. Rewrite it as a foreach loop. The output stays the same:

                    ```text
                    Ayla is ready.
                    Bram is ready.
                    Cole is ready.
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i]} is ready.");
                    }
                    """,
                ExpectedOutput = "Ayla is ready.\nBram is ready.\nCole is ready.",
                MustContain = ["foreach ("],
                MustNotContain = ["for (", "[i]"],
                Hint = "foreach (string hero in party), and print hero where party[i] was.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    foreach (string hero in party)
                    {
                        Console.WriteLine($"{hero} is ready.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Battle cries",
                Prompt = """
                    Write a program with an array called `party` holding `"Ayla"`, `"Bram"` and `"Cole"`. With a foreach loop, shout each name in upper case, using ToUpper:

                    ```text
                    AYLA!
                    BRAM!
                    COLE!
                    ```
                    """,
                ExpectedOutput = "AYLA!\nBRAM!\nCOLE!",
                MustContain = ["foreach (", "ToUpper()"],
                MustNotContain = ["AYLA"],
                Hint = "Inside the loop, hero.ToUpper() gives the name in capitals. Put it in $\"...\" with a ! after it.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    foreach (string hero in party)
                    {
                        Console.WriteLine($"{hero.ToUpper()}!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the damage log",
                Prompt = """
                    Without looking back, write a program with `int[] hits = [7, 12, 4, 9];` that uses a foreach loop to print each hit and add it to a total, then prints the total after the loop:

                    ```text
                    Hit for 7
                    Hit for 12
                    Hit for 4
                    Hit for 9
                    Total damage: 32
                    ```
                    """,
                ExpectedOutput = "Hit for 7\nHit for 12\nHit for 4\nHit for 9\nTotal damage: 32",
                MustContain = ["foreach ("],
                MustNotContain = ["32", "Hit for 7"],
                Hint = "A total declared before the loop. Inside the loop, two statements: print the hit, then add it to the total.",
                Solution = """
                    int[] hits = [7, 12, 4, 9];
                    int total = 0;
                    foreach (int hit in hits)
                    {
                        Console.WriteLine($"Hit for {hit}");
                        total += hit;
                    }
                    Console.WriteLine($"Total damage: {total}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Doubling the damage",
                Prompt = """
                    A rage potion doubles every hit. This program tries to double them in a foreach loop, and the compiler stops with `CS1656: Cannot assign to 'hit' because it is a 'foreach iteration variable'`. Change the first loop to a for loop that doubles each element, and keep the second loop, so it prints:

                    ```text
                    14
                    24
                    8
                    ```
                    """,
                StarterCode = """
                    int[] hits = [7, 12, 4];
                    foreach (int hit in hits)
                    {
                        hit *= 2;
                    }
                    foreach (int hit in hits)
                    {
                        Console.WriteLine(hit);
                    }
                    """,
                ExpectedOutput = "14\n24\n8",
                MustContain = ["for (int", "hits[i]"],
                Hint = "Changing an element needs its index: for (int i = 0; i < hits.Length; i++), then hits[i] *= 2.",
                Solution = """
                    int[] hits = [7, 12, 4];
                    for (int i = 0; i < hits.Length; i++)
                    {
                        hits[i] *= 2;
                    }
                    foreach (int hit in hits)
                    {
                        Console.WriteLine(hit);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The doors of the keep",
                Prompt = """
                    Write a program with `bool[] doorsOpen = [true, false, true, false];`. Go through it with a foreach loop, and say whether each door is open or locked. A foreach loop has no index, so keep a counter of your own for the door's number: declare it as 1 before the loop, and add 1 at the end of each iteration.

                    ```text
                    Door 1 is open.
                    Door 2 is locked.
                    Door 3 is open.
                    Door 4 is locked.
                    ```
                    """,
                ExpectedOutput = "Door 1 is open.\nDoor 2 is locked.\nDoor 3 is open.\nDoor 4 is locked.",
                MustContain = ["foreach (", "++"],
                MustNotContain = ["Door 1"],
                Hint = "Inside the loop, an if and an else on the loop variable, each printing a line with the counter in it. Then the counter's ++ after them, still inside the loop.",
                Solution = """
                    bool[] doorsOpen = [true, false, true, false];
                    int door = 1;
                    foreach (bool open in doorsOpen)
                    {
                        if (open)
                        {
                            Console.WriteLine($"Door {door} is open.");
                        }
                        else
                        {
                            Console.WriteLine($"Door {door} is locked.");
                        }
                        door++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A trip to the market",
                Prompt = """
                    You have 30 gold, and four stalls in a row sell one thing each, for 8, 15, 4 and 20 gold. Write a program with `int[] prices = [8, 15, 4, 20];` that visits the stalls in order with a foreach loop. At each one, if you have enough gold, buy the item and say how much is left; if not, say you can't afford it. Then say how much you leave with:

                    ```text
                    You buy an item for 8 gold. Gold left: 22
                    You buy an item for 15 gold. Gold left: 7
                    You buy an item for 4 gold. Gold left: 3
                    You can't afford the item for 20 gold.
                    You leave the market with 3 gold.
                    ```
                    """,
                ExpectedOutput = "You buy an item for 8 gold. Gold left: 22\nYou buy an item for 15 gold. Gold left: 7\nYou buy an item for 4 gold. Gold left: 3\nYou can't afford the item for 20 gold.\nYou leave the market with 3 gold.",
                MustContain = ["foreach (", "if ("],
                MustNotContain = ["22", "Gold left: 7"],
                Hint = "Declare int gold = 30; before the loop. Inside, if (gold >= price), take the price off and print; else print the other line.",
                Solution = """
                    int[] prices = [8, 15, 4, 20];
                    int gold = 30;
                    foreach (int price in prices)
                    {
                        if (gold >= price)
                        {
                            gold -= price;
                            Console.WriteLine($"You buy an item for {price} gold. Gold left: {gold}");
                        }
                        else
                        {
                            Console.WriteLine($"You can't afford the item for {price} gold.");
                        }
                    }
                    Console.WriteLine($"You leave the market with {gold} gold.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.5.d1",
                Prompt = """
                    This should pack each item, but it prints `You pack the System.String[].` twice. Fix it so it prints:

                    ```text
                    You pack the rope.
                    You pack the torch.
                    ```
                    """,
                BrokenCode = """
                    string[] bag = ["rope", "torch"];
                    foreach (string item in bag)
                    {
                        Console.WriteLine($"You pack the {bag}.");
                    }
                    """,
                ExpectedOutput = "You pack the rope.\nYou pack the torch.",
                Hint = "Inside the loop, which name holds the current element: bag or item?",
                Solution = """
                    string[] bag = ["rope", "torch"];
                    foreach (string item in bag)
                    {
                        Console.WriteLine($"You pack the {item}.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.5.d2",
                Prompt = """
                    This should add up the coins, but the compiler stops with `CS0103: The name 'pile' does not exist in the current context`. The last pile doesn't need printing. Fix it so it prints:

                    ```text
                    Total: 15
                    ```
                    """,
                BrokenCode = """
                    int[] coins = [5, 10];
                    int total = 0;
                    foreach (int pile in coins)
                    {
                        total += pile;
                    }
                    Console.WriteLine($"Last pile: {pile}. Total: {total}");
                    """,
                ExpectedOutput = "Total: 15",
                Hint = "pile only exists inside the loop. The last line runs after the loop has finished.",
                Solution = """
                    int[] coins = [5, 10];
                    int total = 0;
                    foreach (int pile in coins)
                    {
                        total += pile;
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a foreach loop do?",
                null,
                ["Runs its block once for each element of an array, handing you each element in turn", "Runs its block while a condition is true", "Runs its block once for each index, handing you the index", "Changes every element of an array"],
                0,
                "foreach goes through the elements from first to last, putting each one in the loop variable."),
            new QuizQuestion(
                "In this loop, what is hit?",
                """
                foreach (int hit in hits)
                {
                    Console.WriteLine(hit);
                }
                """,
                ["Each element of hits, one per iteration", "The index of each element", "The whole hits array", "The number of elements in hits"],
                0,
                "The loop variable holds the current element: the first one on the first iteration, and so on."),
            new QuizQuestion(
                "Which job needs a for loop rather than foreach?",
                null,
                ["Adding 5 to every element of the array", "Printing every element", "Adding up all the elements", "Counting the elements bigger than 10"],
                0,
                "Changing elements needs array[i] = ..., and only a for loop gives you i. The others only read the elements."),
            new QuizQuestion(
                "What does this print?",
                """
                string[] parts = ["Ember", "fall"];
                foreach (string part in parts)
                {
                    Console.Write(part);
                }
                """,
                ["Emberfall", "Ember fall", "fallEmber", "System.String[]"],
                0,
                "The loop writes each element in order, and Write adds no space or line break between them."),
            new QuizQuestion(
                "Why won't hero = \"Eli\"; work inside foreach (string hero in party)?",
                null,
                ["The loop variable can't be assigned to: that's CS1656", "Eli isn't in the party", "Strings can't be changed", "hero only exists after the loop"],
                0,
                "A foreach loop variable is read-only. To change an element, use a for loop and party[i]."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.5.c1", "What is a foreach loop?", "A loop that runs once for each element of an array, handing you each element in turn."),
            new RecapCard("1.8.5.c2", "How do you write a foreach loop over string[] bag?", "foreach (string item in bag) { ... }, where item holds each element in turn."),
            new RecapCard("1.8.5.c3", "Can a foreach loop change an array's elements?", "No: assigning to the loop variable is CS1656. Use a for loop and array[i] instead."),
            new RecapCard("1.8.5.c4", "When do you need for instead of foreach?", "When you need the index: to number lines, read a second array, or change elements."),
        ],
    };

    private static LessonContent SearchCountTotalAndBest() => new()
    {
        LessonId = "1.8.6",
        Concept = """
            An **algorithm** is a step-by-step way of solving a problem. You've written a couple already: adding up with a running total, and keeping the best, in lesson 1.5.5. With arrays, four small algorithms do most of the work, and every programmer knows them by heart: total, count, search and best. Each has the same shape: go through the array, and remember something as you go.

            Why you'd want them: after a fight, the game reports your total damage, how many blows landed and your best hit. A door checks whether there's a key in your bag. A quest board finds the first quest at your level. Those are all these four algorithms.

            Think of tipping a purse of coins onto a table. You might add them all up, count the gold ones, look for one particular coin, or pick out the biggest. Each job is a walk along the coins with one thing kept in your head.

            **Total:** start at 0, and add each element.

            ```
            int total = 0;
            foreach (int hit in hits)
            {
                total += hit;
            }
            ```

            **Count:** start at 0, and add 1 for each element that passes a test.

            ```
            int bigHits = 0;
            foreach (int hit in hits)
            {
                if (hit >= 10)
                {
                    bigHits++;
                }
            }
            ```

            **Search:** start by assuming it isn't there, and stop as soon as you find it.

            ```
            bool hasTorch = false;
            foreach (string item in bag)
            {
                if (item == "torch")
                {
                    hasTorch = true;
                    break;
                }
            }
            ```

            `break` (lesson 1.5.6) leaves the loop early: once the torch is found, there's no need to look any further. To know where it is, search with a for loop and remember the index. Start at -1, which can never be a real index, to mean "not found yet":

            ```
            int torchAt = -1;
            for (int i = 0; i < bag.Length; i++)
            {
                if (bag[i] == "torch")
                {
                    torchAt = i;
                    break;
                }
            }
            ```

            **Best:** start with the first element, and compare each one with the best so far.

            ```
            int best = hits[0];
            foreach (int hit in hits)
            {
                if (hit > best)
                {
                    best = hit;
                }
            }
            ```

            Starting with the first element, rather than 0, makes it work for any values: the lowest health, the cheapest price, even numbers below 0. For the smallest, turn the comparison round: `price < cheapest`. An empty array has no first element, though, so when an array might be empty, check that its Length is more than 0 first.

            **The rules:**

            1. Declare what you're remembering before the loop, with the right start: 0 for a total or a count, false or -1 for a search, and the first element for a best.
            2. Update it inside the loop.
            3. Use it after the loop.

            **Common mistakes:**

            - Declaring the total or count inside the loop. It starts again on every iteration, and it doesn't exist after the loop: **CS0103**.
            - Starting the smallest at 0. If every price is more than 0, nothing is ever smaller, and the answer is 0.
            - Setting `found = false` in an else inside the loop. The next element that doesn't match undoes the find. In a search, the loop only ever sets it to true.
            """,
        UnderTheHood = """
            Each of these algorithms looks at every element at most once, so the time it takes grows with the array: twice the elements, about twice the work. For a party of four that's nothing at all. Even for a million log entries it's quick, because a phone can check many millions of elements a second.

            A search with break can finish early, but when the thing isn't there it has to look at everything. That's why big games keep large collections in an order, or in structures built for finding things fast, such as the dictionaries of unit 3.2, so they don't walk the whole lot every time.

            Why -1 for "not found"? Indexes are never negative, so -1 can't be mistaken for a real position. Many of .NET's own methods use -1 the same way, as lesson 1.8.8 shows.

            Programmers build bigger algorithms out of these four all the time. An average is a total divided by a count. "The hero with the most health" is a best that remembers an index instead of a value, so it can tell you who as well as how much.
            """,
        Examples =
        [
            new WorkedExample(
                "After the fight",
                """
                int[] hits = [7, 12, 4, 15, 9];
                int total = 0;
                int bigHits = 0;
                int best = hits[0];
                foreach (int hit in hits)
                {
                    total += hit;
                    if (hit >= 10)
                    {
                        bigHits++;
                    }
                    if (hit > best)
                    {
                        best = hit;
                    }
                }
                Console.WriteLine($"Total damage: {total}");
                Console.WriteLine($"Big hits: {bigHits}");
                Console.WriteLine($"Best hit: {best}");
                """,
                """
                This prints:

                ```text
                Total damage: 47
                Big hits: 2
                Best hit: 15
                ```

                Three algorithms share one loop. Each has its own variable, declared before the loop with its own start: 0 for the total and the count, and the first hit for the best.

                On every iteration, each one does its own small job: add, maybe count, maybe replace the best.

                **Try this:** add a fourth variable, `smallest`, that keeps the weakest hit.
                """),
            new WorkedExample(
                "Is there a torch?",
                """
                string[] bag = ["rope", "bread", "torch", "flint"];
                bool hasTorch = false;
                foreach (string item in bag)
                {
                    if (item == "torch")
                    {
                        hasTorch = true;
                        break;
                    }
                }
                if (hasTorch)
                {
                    Console.WriteLine("You light the torch and step into the cave.");
                }
                else
                {
                    Console.WriteLine("It's too dark to go in.");
                }
                """,
                """
                `hasTorch` starts false: until the torch is seen, assume it isn't there.

                The loop checks rope, then bread, then torch. There it sets `hasTorch` to true and breaks out, so flint is never even looked at.

                After the loop, the if uses what the search found.

                **Try this:** take the torch out of the bag. The loop checks every item, `hasTorch` stays false, and the other message is printed.
                """),
            new WorkedExample(
                "Who needs healing most?",
                """
                string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                int[] health = [30, 12, 28, 19];
                int weakest = 0;
                for (int i = 1; i < health.Length; i++)
                {
                    if (health[i] < health[weakest])
                    {
                        weakest = i;
                    }
                }
                Console.WriteLine($"{party[weakest]} needs healing most, with {health[weakest]} health.");
                """,
                """
                This is a best that remembers an index instead of a value. `weakest` starts at 0, the first hero, so the loop can start at 1.

                Each health is compared with the weakest so far, `health[weakest]`, and when it's lower, `weakest` moves to this index. At the end, the one index gives both the name and the health: `Bram needs healing most, with 12 health.`

                **Try this:** change it to find the healthiest hero instead. Only the comparison needs to change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] hits = [4, 11, 10, 20];
                int count = 0;
                foreach (int hit in hits)
                {
                    if (hit > 10)
                    {
                        count++;
                    }
                }
                Console.WriteLine(count);
                """,
                "What does this print?",
                ["2", "3", "1", "4"],
                0,
                "Only 11 and 20 are more than 10. 10 itself isn't more than 10, so it isn't counted."),
            new PredictQuestion(
                """
                int[] cold = [-5, -2, -9];
                int warmest = 0;
                foreach (int t in cold)
                {
                    if (t > warmest)
                    {
                        warmest = t;
                    }
                }
                Console.WriteLine(warmest);
                """,
                "What does this print?",
                ["0", "-2", "-9", "-5"],
                0,
                "Every value is below 0, so none of them is more than the starting 0. Starting with cold[0] would give the right answer, -2."),
            new PredictQuestion(
                """
                string[] bag = ["torch", "rope"];
                bool found = false;
                foreach (string item in bag)
                {
                    if (item == "torch")
                    {
                        found = true;
                    }
                    else
                    {
                        found = false;
                    }
                }
                Console.WriteLine(found);
                """,
                "What does this print?",
                ["False", "True", "torch", "It stops with an error"],
                0,
                "The torch sets found to true, but then the rope's else sets it back to false. A search should only ever set it to true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Count the coins",
                Prompt = """
                    Write a program with `int[] coins = [15, 40, 5, 25];` that adds up every pile with a total and prints it:

                    ```text
                    Total: 85 gold
                    ```
                    """,
                ExpectedOutput = "Total: 85 gold",
                MustContain = ["+="],
                MustNotContain = ["85"],
                Hint = "A total starts at 0 before the loop, and each element is added to it inside the loop.",
                Solution = """
                    int[] coins = [15, 40, 5, 25];
                    int total = 0;
                    foreach (int pile in coins)
                    {
                        total += pile;
                    }
                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Who's wounded?",
                Prompt = """
                    Write a program with `int[] health = [30, 8, 25, 4, 12];`. Count how many heroes have less than 10 health, and print it:

                    ```text
                    2 heroes need healing.
                    ```
                    """,
                ExpectedOutput = "2 heroes need healing.",
                MustContain = ["++"],
                MustNotContain = ["2 heroes"],
                Hint = "A count starts at 0. Inside the loop, an if checks the element, and ++ adds 1 when it passes.",
                Solution = """
                    int[] health = [30, 8, 25, 4, 12];
                    int wounded = 0;
                    foreach (int hp in health)
                    {
                        if (hp < 10)
                        {
                            wounded++;
                        }
                    }
                    Console.WriteLine($"{wounded} heroes need healing.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e3",
                Tier = ExerciseTier.Core,
                Title = "The biggest hit",
                Prompt = """
                    Write a program with `int[] hits = [9, 14, 6, 21, 11];`. Find the biggest hit, starting from the first element, and print it:

                    ```text
                    Best hit: 21
                    ```
                    """,
                ExpectedOutput = "Best hit: 21",
                MustContain = ["hits[0]"],
                MustNotContain = ["Best hit: 21"],
                Hint = "int best = hits[0]; before the loop. Inside, replace best whenever an element is bigger.",
                Solution = """
                    int[] hits = [9, 14, 6, 21, 11];
                    int best = hits[0];
                    foreach (int hit in hits)
                    {
                        if (hit > best)
                        {
                            best = hit;
                        }
                    }
                    Console.WriteLine($"Best hit: {best}");
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The cheapest potion",
                Prompt = """
                    This program should find the cheapest potion, but it always says 0. Fix where `cheapest` starts, so it prints:

                    ```text
                    Cheapest: 7 gold
                    ```
                    """,
                StarterCode = """
                    int[] prices = [12, 7, 15, 9];
                    int cheapest = 0;
                    foreach (int price in prices)
                    {
                        if (price < cheapest)
                        {
                            cheapest = price;
                        }
                    }
                    Console.WriteLine($"Cheapest: {cheapest} gold");
                    """,
                ExpectedOutput = "Cheapest: 7 gold",
                MustContain = ["prices[0]"],
                Hint = "No price is less than 0, so cheapest never changes. Start it at the first price instead.",
                Solution = """
                    int[] prices = [12, 7, 15, 9];
                    int cheapest = prices[0];
                    foreach (int price in prices)
                    {
                        if (price < cheapest)
                        {
                            cheapest = price;
                        }
                    }
                    Console.WriteLine($"Cheapest: {cheapest} gold");
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the key",
                Prompt = """
                    Without looking back, write a program with `string[] bag = ["rope", "key", "bread"];` that searches the bag for `"key"` with a bool and break. Then print `You unlock the door.` if it was found, or `The door stays shut.` if it wasn't:

                    ```text
                    You unlock the door.
                    ```
                    """,
                ExpectedOutput = "You unlock the door.",
                MustContain = ["bool ", "break;"],
                Hint = "A bool that starts false, a loop that sets it to true and breaks when it finds the key, and an if after the loop.",
                Solution = """
                    string[] bag = ["rope", "key", "bread"];
                    bool hasKey = false;
                    foreach (string item in bag)
                    {
                        if (item == "key")
                        {
                            hasKey = true;
                            break;
                        }
                    }
                    if (hasKey)
                    {
                        Console.WriteLine("You unlock the door.");
                    }
                    else
                    {
                        Console.WriteLine("The door stays shut.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Where's the map?",
                Prompt = """
                    Write a program with `string[] bag = ["rope", "bread", "map", "torch"];` that finds which slot the map is in. Search with a for loop, keeping the index in a variable that starts at -1. Slots are numbered from 1 for the player:

                    ```text
                    The map is in slot 3.
                    ```

                    If there's no map in the bag, it should print `There's no map.` instead.
                    """,
                ExpectedOutput = "The map is in slot 3.",
                MustContain = ["-1", "for ("],
                MustNotContain = ["slot 3"],
                Hint = "int mapAt = -1; before the loop. When bag[i] is the map, store i and break. After the loop, -1 means not found; otherwise print mapAt + 1.",
                Solution = """
                    string[] bag = ["rope", "bread", "map", "torch"];
                    int mapAt = -1;
                    for (int i = 0; i < bag.Length; i++)
                    {
                        if (bag[i] == "map")
                        {
                            mapAt = i;
                            break;
                        }
                    }
                    if (mapAt == -1)
                    {
                        Console.WriteLine("There's no map.");
                    }
                    else
                    {
                        Console.WriteLine($"The map is in slot {mapAt + 1}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Found, then lost",
                Prompt = """
                    The torch is the first thing in the bag, but this program says there's no torch. Fix the search so it prints:

                    ```text
                    You have a torch.
                    ```
                    """,
                StarterCode = """
                    string[] bag = ["torch", "rope", "bread"];
                    bool hasTorch = false;
                    foreach (string item in bag)
                    {
                        if (item == "torch")
                        {
                            hasTorch = true;
                        }
                        else
                        {
                            hasTorch = false;
                        }
                    }
                    if (hasTorch)
                    {
                        Console.WriteLine("You have a torch.");
                    }
                    else
                    {
                        Console.WriteLine("No torch.");
                    }
                    """,
                ExpectedOutput = "You have a torch.",
                MustContain = ["foreach ("],
                Hint = "Trace it: what is hasTorch after the torch, after the rope and after the bread? In a search, nothing should ever set it back to false.",
                Solution = """
                    string[] bag = ["torch", "rope", "bread"];
                    bool hasTorch = false;
                    foreach (string item in bag)
                    {
                        if (item == "torch")
                        {
                            hasTorch = true;
                            break;
                        }
                    }
                    if (hasTorch)
                    {
                        Console.WriteLine("You have a torch.");
                    }
                    else
                    {
                        Console.WriteLine("No torch.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The battle report",
                Prompt = """
                    After a battle, the game reports on the party. Write a program with two arrays that line up: `party` holding `"Ayla"`, `"Bram"`, `"Cole"` and `"Dara"`, and `damage` holding 34, 18, 0 and 27, the damage each dealt. In one for loop, work out:

                    - the total damage,
                    - how many heroes dealt 20 or more,
                    - the index of the hero who dealt the most,
                    - and the index of the first hero who dealt 0, or -1 if nobody did.

                    Then print the report. If nobody dealt 0, the last line is `Everyone landed a blow.` instead.

                    ```text
                    Total damage: 79
                    Heroes with 20 or more: 2
                    Top damage: Ayla, with 34
                    Cole didn't land a blow.
                    ```
                    """,
                ExpectedOutput = "Total damage: 79\nHeroes with 20 or more: 2\nTop damage: Ayla, with 34\nCole didn't land a blow.",
                MustContain = ["for (", ".Length", "-1"],
                MustNotContain = ["79", "Ayla, with", "Cole didn't"],
                Hint = "Four variables before the loop: total = 0, strong = 0, top = 0 and missed = -1. For the first 0 only, check damage[i] == 0 && missed == -1.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] damage = [34, 18, 0, 27];

                    int total = 0;
                    int strong = 0;
                    int top = 0;
                    int missed = -1;
                    for (int i = 0; i < damage.Length; i++)
                    {
                        total += damage[i];
                        if (damage[i] >= 20)
                        {
                            strong++;
                        }
                        if (damage[i] > damage[top])
                        {
                            top = i;
                        }
                        if (damage[i] == 0 && missed == -1)
                        {
                            missed = i;
                        }
                    }

                    Console.WriteLine($"Total damage: {total}");
                    Console.WriteLine($"Heroes with 20 or more: {strong}");
                    Console.WriteLine($"Top damage: {party[top]}, with {damage[top]}");
                    if (missed == -1)
                    {
                        Console.WriteLine("Everyone landed a blow.");
                    }
                    else
                    {
                        Console.WriteLine($"{party[missed]} didn't land a blow.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.6.d1",
                Prompt = """
                    This should add up the coins, but the compiler stops with `CS0103: The name 'total' does not exist in the current context`. Fix it so it prints:

                    ```text
                    Total: 60
                    ```
                    """,
                BrokenCode = """
                    int[] coins = [10, 20, 30];
                    foreach (int pile in coins)
                    {
                        int total = 0;
                        total += pile;
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
                ExpectedOutput = "Total: 60",
                Hint = "A variable declared inside the loop's block is made fresh every iteration and gone after the loop. Where should a total be declared?",
                Solution = """
                    int[] coins = [10, 20, 30];
                    int total = 0;
                    foreach (int pile in coins)
                    {
                        total += pile;
                    }
                    Console.WriteLine($"Total: {total}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an algorithm?",
                null,
                ["A step-by-step way of solving a problem", "A kind of array", "An error found while the program runs", "A method that comes with C#"],
                0,
                "An algorithm is a recipe for solving a problem, such as finding the biggest number in an array."),
            new QuizQuestion(
                "Why start a best at the first element rather than 0?",
                null,
                ["So it works whatever the values are, even if they're all below 0", "Because 0 isn't allowed as a starting value", "So the loop can skip the last element", "Because the first element is always the biggest"],
                0,
                "Starting at 0 only works if some value beats 0. The first element is a real value from the array, so the answer is always one of the elements."),
            new QuizQuestion(
                "What does a search for an index usually start with?",
                null,
                ["-1, meaning not found yet", "0, the first index", "The array's Length", "The value being searched for"],
                0,
                "-1 can never be a real index, so if it's still -1 after the loop, the value wasn't there."),
            new QuizQuestion(
                "In a search, what does break do once the item is found?",
                null,
                ["Leaves the loop, so no more elements are checked", "Ends the whole program", "Skips just this element", "Starts the loop again from the first element"],
                0,
                "Once the item is found, there's nothing more to look for, so break leaves the loop straight away."),
            new QuizQuestion(
                "What does this print?",
                """
                int[] levels = [3, 7, 5, 7];
                int count = 0;
                foreach (int level in levels)
                {
                    if (level == 7)
                    {
                        count++;
                    }
                }
                Console.WriteLine(count);
                """,
                ["2", "1", "7", "4"],
                0,
                "Two elements are 7, so count goes up twice."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.6.c1", "What is an algorithm?", "A step-by-step way of solving a problem, such as finding the biggest number in an array."),
            new RecapCard("1.8.6.c2", "How do you total an array?", "Start a variable at 0 before the loop, add each element to it inside the loop, and use it after."),
            new RecapCard("1.8.6.c3", "How do you find the biggest element?", "Start best at the first element, then replace it whenever an element is bigger."),
            new RecapCard("1.8.6.c4", "How do you find the index of a value?", "Start at -1, loop with for, and when an element matches, store i and break. -1 afterwards means it wasn't there."),
        ],
    };

    private static LessonContent ArraysAndMethods() => new()
    {
        LessonId = "1.8.7",
        Concept = """
            Methods and arrays work well together. A method can take a whole array as a **parameter**, so it can work on the whole party at once, and it can give an array back as its **return value**.

            Why you'd want it: the algorithms from lesson 1.8.6 are worth writing once and using everywhere. One `Total` method can add up the damage after a fight, the gold in a chest and the experience from a quest, each time with a different array.

            Think of handing a box of letters to the post office. You don't hand them over one at a time: you hand over the box, and they deal with everything inside it.

            **An array as a parameter.** Give the parameter an array type:

            ```
            int[] hits = [12, 7, 15];
            Console.WriteLine($"Total damage: {Total(hits)}");

            int Total(int[] values)
            {
                int sum = 0;
                foreach (int value in values)
                {
                    sum += value;
                }
                return sum;
            }
            ```

            ```text
            Total damage: 34
            ```

            **Piece by piece:**

            - `int Total(int[] values)` is a method that takes an int array and gives back an int.
            - Inside the method, `values` is the array the caller handed over. The method doesn't know or care how big it is: foreach and Length work for any size.
            - `Total(hits)` calls it with the `hits` array. A collection expression works as the argument too: `Total([5, 5, 10])` is 20.

            **An array as a return value.** Put an array type in front of the method's name, and return an array:

            ```
            string[] StartingKit(string role)
            {
                if (role == "ranger")
                {
                    return ["bow", "arrows", "cloak"];
                }
                return ["club", "bread"];
            }
            ```

            The caller keeps the answer in an array variable: `string[] kit = StartingKit("ranger");`.

            **The method gets the same array, not a copy.** When you pass an int to a method, the method gets its own copy of the number, and changing its parameter leaves your variable alone. An array is different: the method is handed the very same array you have. So a method that changes elements changes your array:

            ```
            void HealAll(int[] health, int amount)
            {
                for (int i = 0; i < health.Length; i++)
                {
                    health[i] += amount;
                }
            }
            ```

            After `HealAll(partyHealth, 10);`, every element of `partyHealth` is 10 higher. That's often exactly what you want. When it isn't, write a method that only reads the array and returns what it works out.

            **The rules:**

            1. An array parameter has an array type, such as `int[] values`.
            2. A method that gives back an array has an array type in front of its name, such as `string[] StartingKit(...)`.
            3. A method that changes an array parameter's elements changes the caller's array.

            **Common mistakes:**

            - Passing one element where the whole array is wanted, as in `Total(hits[0])`: **CS1503**, Argument 1: cannot convert from 'int' to 'int[]'.
            - The other way round, passing the whole array where one value is wanted: CS1503 again, from 'int[]' to 'int'.
            - Expecting a method to leave your array alone when it changes its parameter's elements. It changes yours.
            """,
        UnderTheHood = """
            Why does a method get the same array, when it gets its own copy of an int? Remember from lesson 1.8.1 that an array variable doesn't hold the elements: it holds where the array is in memory. Passing it to a method copies that "where", like handing someone a copy of your house key rather than a copy of your house. Both keys open the same door, so a change made through either one is made to the same array.

            That also makes passing an array quick, however big it is: only the "where" is copied, never the elements.

            There's one thing a method can't do to your array through its parameter: swap it for a different one. If the method puts a brand new array into its parameter, as in `health = [1, 2, 3];`, it only changes its own copy of the key, and your variable still holds the old array. Lesson 1.15.5 looks at this properly.
            """,
        Examples =
        [
            new WorkedExample(
                "One Total for everything",
                """
                int[] hits = [12, 7, 15];
                int[] chest = [40, 25, 60, 5];
                Console.WriteLine($"Damage dealt: {Total(hits)}");
                Console.WriteLine($"Gold in the chest: {Total(chest)}");
                Console.WriteLine($"A quick sum: {Total([1, 2, 3])}");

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
                """
                This prints:

                ```text
                Damage dealt: 34
                Gold in the chest: 130
                A quick sum: 6
                ```

                The same method adds up three different arrays, of three different sizes. Each call hands over one array as `values`, and gets its total back.

                The last call hands over a collection expression. C# can tell from the parameter's type that it should make an int array.

                **Try this:** write a `Count` method that gives back how many elements are above 10, and call it on both arrays.
                """),
            new WorkedExample(
                "A kit for every role",
                """
                string[] kit = StartingKit("ranger");
                ShowKit(kit);
                ShowKit(StartingKit("cook"));

                string[] StartingKit(string role)
                {
                    if (role == "ranger")
                    {
                        return ["bow", "arrows", "cloak"];
                    }
                    return ["ladle", "bread"];
                }

                void ShowKit(string[] items)
                {
                    Console.WriteLine($"A kit of {items.Length}:");
                    foreach (string item in items)
                    {
                        Console.WriteLine($"- {item}");
                    }
                }
                """,
                """
                This prints:

                ```text
                A kit of 3:
                - bow
                - arrows
                - cloak
                A kit of 2:
                - ladle
                - bread
                ```

                `StartingKit` gives back an array. The first call's answer is kept in `kit`; the second goes straight into `ShowKit` without a variable at all.

                `ShowKit` takes an array and prints it. It works for a kit of any size.

                **Try this:** add a `"warrior"` kit with a sword and a shield, using an else if.
                """),
            new WorkedExample(
                "The same array, not a copy",
                """
                int[] partyHealth = [30, 12, 45];
                HealAll(partyHealth, 10);
                Console.WriteLine($"{partyHealth[0]}, {partyHealth[1]}, {partyHealth[2]}");

                int bonus = 5;
                AddFive(bonus);
                Console.WriteLine(bonus);

                void HealAll(int[] health, int amount)
                {
                    for (int i = 0; i < health.Length; i++)
                    {
                        health[i] += amount;
                    }
                }

                void AddFive(int number)
                {
                    number += 5;
                }
                """,
                """
                This prints:

                ```text
                40, 22, 55
                5
                ```

                `HealAll` was handed the party's own array, so its changes show up in `partyHealth` afterwards.

                `AddFive` was handed a copy of the number in `bonus`. It changed its copy, `number`, and `bonus` stayed 5.

                **Try this:** make `AddFive` give back `number + 5` instead, and store the answer: `bonus = AddFive(bonus);`.
                """),
            new WorkedExample(
                "A method that answers yes or no",
                """
                string[] bag = ["rope", "torch"];
                Console.WriteLine(Has(bag, "torch"));
                Console.WriteLine(Has(bag, "map"));

                bool Has(string[] items, string wanted)
                {
                    foreach (string item in items)
                    {
                        if (item == wanted)
                        {
                            return true;
                        }
                    }
                    return false;
                }
                """,
                """
                This prints `True`, then `False`.

                It's lesson 1.8.6's search, inside a method. As soon as it finds a match, `return true;` ends the method, and the loop with it, so it doesn't need a break. If the loop finishes without finding one, the method reaches `return false;`.

                **Try this:** use it in an if: `if (Has(bag, "torch"))`, with a message for each answer.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] gold = [10, 20];
                DoubleAll(gold);
                Console.WriteLine($"{gold[0]} {gold[1]}");

                void DoubleAll(int[] purses)
                {
                    for (int i = 0; i < purses.Length; i++)
                    {
                        purses[i] *= 2;
                    }
                }
                """,
                "What does this print?",
                ["20 40", "10 20", "20 20", "10 40"],
                0,
                "The method is handed the same array that gold refers to, so doubling its elements doubles gold's."),
            new PredictQuestion(
                """
                int level = 3;
                LevelUp(level);
                Console.WriteLine(level);

                void LevelUp(int current)
                {
                    current++;
                }
                """,
                "What does this print?",
                ["3", "4", "0", "Nothing: it's an error"],
                0,
                "An int parameter is a copy. current goes up to 4, but level is never changed."),
            new PredictQuestion(
                """
                string[] kit = Kit();
                Console.WriteLine(kit.Length);

                string[] Kit()
                {
                    return ["sword", "shield", "rope"];
                }
                """,
                "What does this print?",
                ["3", "System.String[]", "sword", "1"],
                0,
                "Kit gives back an array of three strings, and kit.Length is 3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A Total method",
                Prompt = """
                    Write a method `int Total(int[] values)` that adds up its array's elements and gives back the total. Call it with `[5, 10, 20]` and print the answer:

                    ```text
                    Total: 35
                    ```
                    """,
                ExpectedOutput = "Total: 35",
                MustContain = ["int Total(int[] ", "return "],
                MustNotContain = ["35"],
                Hint = "Inside the method: a total starting at 0, a foreach adding each element, and return total at the end. Methods go at the bottom of the file.",
                Solution = """
                    int[] hits = [5, 10, 20];
                    Console.WriteLine($"Total: {Total(hits)}");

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
                Id = "1.8.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Show the party",
                Prompt = """
                    Write a method `void ShowParty(string[] heroes)` that prints each name with a dash in front. Call it with an array holding `"Ayla"`, `"Bram"` and `"Cole"`:

                    ```text
                    - Ayla
                    - Bram
                    - Cole
                    ```
                    """,
                ExpectedOutput = "- Ayla\n- Bram\n- Cole",
                MustContain = ["void ShowParty(string[] "],
                MustNotContain = ["- Ayla"],
                Hint = "The method's body is a foreach loop over heroes. Make the array above, call ShowParty with it, and write the method underneath.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    ShowParty(party);

                    void ShowParty(string[] heroes)
                    {
                        foreach (string hero in heroes)
                        {
                            Console.WriteLine($"- {hero}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Hand over the whole array",
                Prompt = """
                    This program should total all the hits, but the compiler stops with `CS1503: Argument 1: cannot convert from 'int' to 'int[]'`. Fix the call so it prints:

                    ```text
                    Total: 22
                    ```
                    """,
                StarterCode = """
                    int[] hits = [8, 3, 11];
                    Console.WriteLine($"Total: {Total(hits[0])}");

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
                ExpectedOutput = "Total: 22",
                MustNotContain = ["hits[0]"],
                Hint = "Total wants an int[], the whole array. hits[0] is one int.",
                Solution = """
                    int[] hits = [8, 3, 11];
                    Console.WriteLine($"Total: {Total(hits)}");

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
                Id = "1.8.7.e4",
                Tier = ExerciseTier.Core,
                Title = "The biggest, as a method",
                Prompt = """
                    Write a method `int Biggest(int[] values)` that gives back the array's biggest element, using lesson 1.8.6's best algorithm. Call it with `[9, 14, 6, 21, 11]`:

                    ```text
                    Best hit: 21
                    ```
                    """,
                ExpectedOutput = "Best hit: 21",
                MustContain = ["int Biggest(int[] ", "values[0]"],
                MustNotContain = ["Best hit: 21"],
                Hint = "Start best at values[0], replace it whenever an element is bigger, and return it after the loop.",
                Solution = """
                    int[] hits = [9, 14, 6, 21, 11];
                    Console.WriteLine($"Best hit: {Biggest(hits)}");

                    int Biggest(int[] values)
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
                Id = "1.8.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: counting above a limit",
                Prompt = """
                    Without looking back, write a method `int CountAbove(int[] values, int limit)` that gives back how many elements are more than `limit`. Call it with `int[] hits = [12, 4, 18, 9, 25];` and a limit of 10:

                    ```text
                    3 hits above 10
                    ```
                    """,
                ExpectedOutput = "3 hits above 10",
                MustContain = ["int CountAbove(int[] ", "int limit"],
                MustNotContain = ["3 hits"],
                Hint = "Two parameters: the array and the limit. Inside, a count that goes up when value > limit, returned at the end.",
                Solution = """
                    int[] hits = [12, 4, 18, 9, 25];
                    Console.WriteLine($"{CountAbove(hits, 10)} hits above 10");

                    int CountAbove(int[] values, int limit)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value > limit)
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
                Id = "1.8.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A kit for each class",
                Prompt = """
                    Write a method `string[] StartingKit(string role)` that gives back a different array for each class:

                    - `"warrior"`: `"sword"` and `"shield"`
                    - `"mage"`: `"staff"`, `"spellbook"` and `"candle"`
                    - anything else: just `"stick"`

                    Call it for `"mage"`, keep the answer in an array variable, and print each item with foreach:

                    ```text
                    staff
                    spellbook
                    candle
                    ```
                    """,
                ExpectedOutput = "staff\nspellbook\ncandle",
                MustContain = ["string[] StartingKit(string ", "foreach ("],
                MustNotContain = ["Console.WriteLine(\"staff"],
                Hint = "An if, an else if, and a last return for everything else. Each one returns a collection expression.",
                Solution = """
                    string[] kit = StartingKit("mage");
                    foreach (string item in kit)
                    {
                        Console.WriteLine(item);
                    }

                    string[] StartingKit(string role)
                    {
                        if (role == "warrior")
                        {
                            return ["sword", "shield"];
                        }
                        else if (role == "mage")
                        {
                            return ["staff", "spellbook", "candle"];
                        }
                        return ["stick"];
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Wages for everyone",
                Prompt = """
                    The method `PayAll` should add `amount` to every element of the array it's given, but its body is empty. Fill it in, so the heroes' gold goes up by 20 each and the program prints:

                    ```text
                    30
                    45
                    25
                    ```
                    """,
                StarterCode = """
                    int[] gold = [10, 25, 5];
                    PayAll(gold, 20);
                    foreach (int coins in gold)
                    {
                        Console.WriteLine(coins);
                    }

                    void PayAll(int[] purses, int amount)
                    {
                        // Add amount to every element of purses.
                    }
                    """,
                ExpectedOutput = "30\n45\n25",
                MustContain = ["+= amount"],
                Hint = "Changing elements needs a for loop and an index: purses[i] += amount. The changes show up in gold, because it's the same array.",
                Solution = """
                    int[] gold = [10, 25, 5];
                    PayAll(gold, 20);
                    foreach (int coins in gold)
                    {
                        Console.WriteLine(coins);
                    }

                    void PayAll(int[] purses, int amount)
                    {
                        for (int i = 0; i < purses.Length; i++)
                        {
                            purses[i] += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The armoury report",
                Prompt = """
                    Write a report on the armoury, with two arrays that line up: `weapons` holding `"Dagger"`, `"Axe"`, `"Spear"` and `"Bow"`, and `damage` holding 6, 14, 10 and 12. Write three methods that each take the damage array:

                    - `int Total(int[] values)`, the sum of the elements,
                    - `int CountAbove(int[] values, int limit)`, how many are more than limit,
                    - `int IndexOfBest(int[] values)`, the index of the biggest element.

                    Use them to print:

                    ```text
                    Weapons: 4
                    Combined damage: 42
                    Over 10 damage: 2
                    Strongest: Axe (14)
                    ```
                    """,
                ExpectedOutput = "Weapons: 4\nCombined damage: 42\nOver 10 damage: 2\nStrongest: Axe (14)",
                MustContain = ["int Total(int[] ", "int CountAbove(int[] ", "int IndexOfBest(int[] "],
                MustNotContain = ["42", "Axe (", "Weapons: 4"],
                Hint = "IndexOfBest is a best that remembers an index: start at 0, loop from 1, and move to i when values[i] beats values[best]. Store its answer, and use it for both the name and the damage.",
                Solution = """
                    string[] weapons = ["Dagger", "Axe", "Spear", "Bow"];
                    int[] damage = [6, 14, 10, 12];
                    int strongest = IndexOfBest(damage);
                    Console.WriteLine($"Weapons: {weapons.Length}");
                    Console.WriteLine($"Combined damage: {Total(damage)}");
                    Console.WriteLine($"Over 10 damage: {CountAbove(damage, 10)}");
                    Console.WriteLine($"Strongest: {weapons[strongest]} ({damage[strongest]})");

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAbove(int[] values, int limit)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value > limit)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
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
                Id = "1.8.7.d1",
                Prompt = """
                    This should say whether Bram is alive, but the compiler stops with `CS1503: Argument 1: cannot convert from 'int[]' to 'int'`. Fix the call so it prints:

                    ```text
                    Bram is alive: True
                    ```
                    """,
                BrokenCode = """
                    string[] party = ["Ayla", "Bram"];
                    int[] health = [0, 18];
                    Console.WriteLine($"{party[1]} is alive: {IsAlive(health)}");

                    bool IsAlive(int hp) => hp > 0;
                    """,
                ExpectedOutput = "Bram is alive: True",
                Hint = "IsAlive takes one int, one hero's health. Which element of health is Bram's?",
                Solution = """
                    string[] party = ["Ayla", "Bram"];
                    int[] health = [0, 18];
                    Console.WriteLine($"{party[1]} is alive: {IsAlive(health[1])}");

                    bool IsAlive(int hp) => hp > 0;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How do you write a parameter that takes an array of ints?",
                null,
                ["int[] values", "int values[]", "int values", "array int values"],
                0,
                "A parameter's type is written like a variable's: the element type, then [], then the name."),
            new QuizQuestion(
                "A method adds 10 to every element of the array you pass it. What happens to your array?",
                null,
                ["Its elements are 10 higher afterwards", "Nothing: the method changed a copy", "The compiler reports an error", "Only the first element changes"],
                0,
                "The method is handed the same array, not a copy, so its changes are changes to your array."),
            new QuizQuestion(
                "What does string[] Kit() mean at the start of a method?",
                null,
                ["Kit takes nothing and gives back an array of strings", "Kit takes an array of strings", "Kit gives back one string", "Kit can only be called with an array"],
                0,
                "The type in front of the name is what the method gives back. Its brackets are empty, so it takes nothing."),
            new QuizQuestion(
                "Total takes an int[]. Why is Total(hits[0]) an error?",
                null,
                ["hits[0] is one int, not an array: CS1503", "hits[0] doesn't exist", "Methods can't take arrays", "Total must be called with a collection expression"],
                0,
                "An element of an int array is an int, and an int isn't an int[]. Pass the whole array: Total(hits)."),
            new QuizQuestion(
                "Can you pass a collection expression straight to a method, as in Total([1, 2, 3])?",
                null,
                ["Yes: C# makes an array of the parameter's type", "No: it must be in a variable first", "Only for string arrays", "Only if the method returns an array"],
                0,
                "C# sees that the parameter is an int[], and makes an int array from the values."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.7.c1", "How does a method take an array?", "With an array-typed parameter, such as int Total(int[] values)."),
            new RecapCard("1.8.7.c2", "How does a method give back an array?", "It has an array type in front of its name, such as string[] StartingKit(string role), and returns an array."),
            new RecapCard("1.8.7.c3", "A method changes its array parameter's elements. What happens to the caller's array?", "It changes too: the method was handed the same array, not a copy."),
            new RecapCard("1.8.7.c4", "A method changes its int parameter. What happens to the caller's variable?", "Nothing: an int parameter is a copy of the caller's value."),
        ],
    };

    private static LessonContent SortReverseAndIndexOf() => new()
    {
        LessonId = "1.8.8",
        Concept = """
            C# comes with ready-made methods for the jobs every program does with arrays. Three of the most useful: `Array.Sort` **sorts** an array, putting its elements in order; `Array.Reverse` turns it back to front; and `Array.IndexOf` finds where a value is.

            Why you'd want them: a leaderboard shows the best scores first, a shop lists its prices from cheapest to dearest, and a bag needs to know which slot the map is in. You could write each of those with loops, like lesson 1.8.6's algorithms, but these are already written, tested and fast, so professional code uses them.

            Think of a library trolley full of returned books. You don't put them in order yourself: you hand the trolley to the librarian, and it comes back sorted.

            **Sorting:**

            ```
            int[] prices = [12, 5, 30, 8];
            Array.Sort(prices);
            foreach (int price in prices)
            {
                Console.WriteLine(price);
            }
            ```

            ```text
            5
            8
            12
            30
            ```

            **Piece by piece:**

            - `Array` is C#'s name for arrays in general, and these methods belong to it, just as WriteLine belongs to Console.
            - `Array.Sort(prices)` puts the elements of `prices` in order, smallest first. Numbers go from smallest to biggest, and strings go in alphabetical order.
            - Sort doesn't give back a new array. It changes the array you hand it, the way `HealAll` did in lesson 1.8.7, and gives nothing back. The old order is gone.

            **Reversing.** `Array.Reverse(prices);` turns the array back to front, so the last element comes first. Sort and then Reverse gives you biggest first, which is just what a leaderboard needs.

            **Finding.** `Array.IndexOf(bag, "map")` gives back the index of the first element equal to `"map"`. If there isn't one, it gives back -1, just like the search in lesson 1.8.6. Always check for -1 before using the answer as an index:

            ```
            string[] bag = ["rope", "map", "torch"];
            int mapAt = Array.IndexOf(bag, "map");
            if (mapAt == -1)
            {
                Console.WriteLine("No map.");
            }
            else
            {
                Console.WriteLine($"The map is in slot {mapAt + 1}.");
            }
            ```

            **Sorting two arrays together.** If names and levels line up, sorting just the levels would separate each hero from their level. Hand Sort both: `Array.Sort(levels, party);` sorts `levels`, and moves the elements of `party` in exactly the same way, so they still line up.

            **The rules:**

            1. `Array.Sort(array)` sorts the array itself, smallest first or A first.
            2. `Array.Reverse(array)` turns the array itself back to front.
            3. `Array.IndexOf(array, value)` gives the first index holding the value, or -1.
            4. Sort and Reverse give nothing back; IndexOf gives back an int.

            **Common mistakes:**

            - `int[] sorted = Array.Sort(prices);`. Sort gives nothing back, so there's nothing to store: **CS0029**, Cannot implicitly convert type 'void' to 'int[]'. Sort the array, then use the array.
            - Using IndexOf's answer without checking for -1. `bag[-1]` stops the program with an IndexOutOfRangeException.
            - Sorting one of two arrays that line up. Use `Array.Sort(keys, items)` to keep them together.
            - Expecting IndexOf to ignore capitals. To IndexOf, `"Map"` and `"map"` are different strings.
            """,
        UnderTheHood = """
            Array.Sort uses an algorithm called introsort, which mixes three ways of sorting and switches between them depending on the data. It can sort a million numbers in a fraction of a second. The simplest sorts, the kind people write with two loops, one inside the other, can take minutes on the same million, because their work grows with the square of the array's size.

            Array.IndexOf is the search from lesson 1.8.6, written for you: it checks the elements from index 0 upwards and stops at the first match. For strings it compares exactly, letter by letter, which is why capitals matter.

            Sorting strings compares them the way a dictionary does for a language, so everyday names like these come out in plain alphabetical order. Unit 1.9 shows how to compare text in exactly the way you choose.

            When you sort two arrays together, the first one decides the order and is called the keys; the second just follows along. Only the keys are compared.
            """,
        Words =
        [
            new GlossaryWord("sort", "To put values in order, such as smallest to biggest, or A to Z."),
        ],
        Examples =
        [
            new WorkedExample(
                "Cheapest first",
                """
                int[] prices = [12, 5, 30, 8];
                Array.Sort(prices);
                foreach (int price in prices)
                {
                    Console.WriteLine($"{price} gold");
                }
                """,
                """
                This prints the prices from cheapest to dearest: `5 gold`, `8 gold`, `12 gold` and `30 gold`.

                `Array.Sort(prices)` is a statement of its own: it changes `prices` and gives nothing back. After that line, the array is in order, and the loop reads it like any other.

                **Try this:** sort an array of names, such as `["Dara", "Ayla", "Cole", "Bram"]`.
                """),
            new WorkedExample(
                "The leaderboard",
                """
                int[] scores = [340, 910, 120, 655];
                Array.Sort(scores);
                Array.Reverse(scores);
                for (int i = 0; i < scores.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {scores[i]}");
                }
                """,
                """
                This prints:

                ```text
                1. 910
                2. 655
                3. 340
                4. 120
                ```

                Sort puts the scores smallest first: 120, 340, 655, 910. Reverse turns that back to front, so the best is at index 0.

                **Try this:** take out the Reverse line, and the worst score comes first.
                """),
            new WorkedExample(
                "Where is it?",
                """
                string[] bag = ["rope", "map", "torch"];
                int mapAt = Array.IndexOf(bag, "map");
                int lampAt = Array.IndexOf(bag, "lamp");
                Console.WriteLine($"map: {mapAt}");
                Console.WriteLine($"lamp: {lampAt}");
                if (lampAt == -1)
                {
                    Console.WriteLine("No lamp. Better light the torch.");
                }
                """,
                """
                This prints:

                ```text
                map: 1
                lamp: -1
                No lamp. Better light the torch.
                ```

                The map is at index 1. There's no lamp, so IndexOf gives back -1, and the if catches it before anything uses -1 as an index.

                **Try this:** search for `"Map"` with a capital M. IndexOf compares exactly, so it gives back -1.
                """),
            new WorkedExample(
                "Sorting two arrays together",
                """
                string[] party = ["Ayla", "Bram", "Cole"];
                int[] levels = [5, 2, 4];
                Array.Sort(levels, party);
                for (int i = 0; i < party.Length; i++)
                {
                    Console.WriteLine($"{party[i]}: level {levels[i]}");
                }
                """,
                """
                This prints:

                ```text
                Bram: level 2
                Cole: level 4
                Ayla: level 5
                ```

                `levels` is sorted, and every time Sort moves one of its elements, it moves the element at the same index in `party` too. So each hero stays with their level.

                **Try this:** change it to `Array.Sort(party, levels);`. Now the names decide the order, and the levels follow them.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] party = ["Cole", "Ayla", "Bram"];
                Array.Sort(party);
                Console.WriteLine(party[0]);
                """,
                "What does this print?",
                ["Ayla", "Cole", "Bram", "Nothing: Sort gives back a new array that isn't stored"],
                0,
                "Sort changes party itself, putting the names in alphabetical order, so index 0 now holds Ayla."),
            new PredictQuestion(
                """
                int[] rolls = [3, 9, 1];
                Array.Sort(rolls);
                Array.Reverse(rolls);
                Console.WriteLine($"{rolls[0]} {rolls[1]} {rolls[2]}");
                """,
                "What does this print?",
                ["9 3 1", "1 3 9", "1 9 3", "3 9 1"],
                0,
                "Sort makes it 1 3 9, and Reverse turns that round to 9 3 1."),
            new PredictQuestion(
                """
                string[] bag = ["rope", "torch"];
                Console.WriteLine(Array.IndexOf(bag, "map"));
                """,
                "What does this print?",
                ["-1", "0", "2", "It stops with an IndexOutOfRangeException"],
                0,
                "There's no map in the bag, so IndexOf gives back -1. It's only a number, so printing it is fine; using it as an index is not."),
            new PredictQuestion(
                """
                string[] bag = ["rope", "torch", "rope"];
                Console.WriteLine(Array.IndexOf(bag, "rope"));
                """,
                "What does this print?",
                ["0", "2", "1", "-1"],
                0,
                "IndexOf gives back the first index that matches, so the second rope at index 2 is never reached."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.8.e1",
                Tier = ExerciseTier.Core,
                Title = "The price list",
                Prompt = """
                    Write a program with `int[] prices = [15, 4, 22, 9];`. Sort it with Array.Sort, then print each price, cheapest first:

                    ```text
                    4 gold
                    9 gold
                    15 gold
                    22 gold
                    ```
                    """,
                ExpectedOutput = "4 gold\n9 gold\n15 gold\n22 gold",
                MustContain = ["Array.Sort("],
                MustNotContain = ["[4, 9"],
                Hint = "Array.Sort(prices); on a line of its own, then a foreach loop that prints each price.",
                Solution = """
                    int[] prices = [15, 4, 22, 9];
                    Array.Sort(prices);
                    foreach (int price in prices)
                    {
                        Console.WriteLine($"{price} gold");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e2",
                Tier = ExerciseTier.Core,
                Title = "In alphabetical order",
                Prompt = """
                    Write a program with an array called `party` holding `"Dara"`, `"Ayla"`, `"Cole"` and `"Bram"`, in that order. Sort it, then print the names:

                    ```text
                    Ayla
                    Bram
                    Cole
                    Dara
                    ```
                    """,
                ExpectedOutput = "Ayla\nBram\nCole\nDara",
                MustContain = ["Array.Sort(party)", "[\"Dara\""],
                Hint = "Sort works on strings too: Array.Sort(party); puts them in alphabetical order.",
                Solution = """
                    string[] party = ["Dara", "Ayla", "Cole", "Bram"];
                    Array.Sort(party);
                    foreach (string hero in party)
                    {
                        Console.WriteLine(hero);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Which index?",
                Prompt = """
                    Write a program with `string[] bag = ["rope", "bread", "map", "torch"];`. Use Array.IndexOf to find the map, and print its index:

                    ```text
                    The map is at index 2.
                    ```
                    """,
                ExpectedOutput = "The map is at index 2.",
                MustContain = ["Array.IndexOf("],
                MustNotContain = ["index 2"],
                Hint = "Array.IndexOf(bag, \"map\") gives back an int. Store it in a variable and print it.",
                Solution = """
                    string[] bag = ["rope", "bread", "map", "torch"];
                    int mapAt = Array.IndexOf(bag, "map");
                    Console.WriteLine($"The map is at index {mapAt}.");
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Sort gives nothing back",
                Prompt = """
                    This should print the dice rolls from lowest to highest, but the compiler stops with `CS0029: Cannot implicitly convert type 'void' to 'int[]'`. Fix it so it prints:

                    ```text
                    1
                    3
                    4
                    6
                    ```
                    """,
                StarterCode = """
                    int[] rolls = [4, 6, 1, 3];
                    int[] sorted = Array.Sort(rolls);
                    foreach (int roll in sorted)
                    {
                        Console.WriteLine(roll);
                    }
                    """,
                ExpectedOutput = "1\n3\n4\n6",
                MustContain = ["Array.Sort(rolls);"],
                MustNotContain = ["= Array.Sort"],
                Hint = "Sort changes rolls itself and gives nothing back. Call it on its own line, then loop over rolls.",
                Solution = """
                    int[] rolls = [4, 6, 1, 3];
                    Array.Sort(rolls);
                    foreach (int roll in rolls)
                    {
                        Console.WriteLine(roll);
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the top three",
                Prompt = """
                    Without looking back, write a program with `int[] scores = [120, 450, 300, 75, 610];` that puts the scores biggest first, with Sort and then Reverse, and prints only the top three, numbered:

                    ```text
                    1. 610
                    2. 450
                    3. 300
                    ```
                    """,
                ExpectedOutput = "1. 610\n2. 450\n3. 300",
                MustContain = ["Array.Sort(", "Array.Reverse("],
                MustNotContain = ["1. 610"],
                Hint = "After Sort and Reverse, the top three are at indexes 0, 1 and 2. A for loop with i < 3 prints just those.",
                Solution = """
                    int[] scores = [120, 450, 300, 75, 610];
                    Array.Sort(scores);
                    Array.Reverse(scores);
                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine($"{i + 1}. {scores[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Check for -1",
                Prompt = """
                    There's no lamp in this bag, and the program stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` Check IndexOf's answer before using it, so it prints:

                    ```text
                    There's no lamp in your bag.
                    ```

                    If there were a lamp, it should still print `You take the lamp from your bag.`
                    """,
                StarterCode = """
                    string[] bag = ["rope", "bread", "torch"];
                    int lampAt = Array.IndexOf(bag, "lamp");
                    Console.WriteLine($"You take the {bag[lampAt]} from your bag.");
                    """,
                ExpectedOutput = "There's no lamp in your bag.",
                MustContain = ["Array.IndexOf(", "-1"],
                Hint = "IndexOf gives back -1 when the item isn't there. Put an if around the WriteLine: if lampAt is -1, print the other message instead.",
                Solution = """
                    string[] bag = ["rope", "bread", "torch"];
                    int lampAt = Array.IndexOf(bag, "lamp");
                    if (lampAt == -1)
                    {
                        Console.WriteLine("There's no lamp in your bag.");
                    }
                    else
                    {
                        Console.WriteLine($"You take the {bag[lampAt]} from your bag.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Strongest first",
                Prompt = """
                    Write a program with two arrays that line up: `party` holding `"Ayla"`, `"Bram"`, `"Cole"` and `"Dara"`, and `levels` holding 5, 2, 7 and 4. Sort them together with `Array.Sort(levels, party)`, then reverse both, so the highest level comes first. Print each hero with their level:

                    ```text
                    Cole: level 7
                    Ayla: level 5
                    Dara: level 4
                    Bram: level 2
                    ```
                    """,
                ExpectedOutput = "Cole: level 7\nAyla: level 5\nDara: level 4\nBram: level 2",
                MustContain = ["Array.Sort(levels, party)", "Array.Reverse(levels)", "Array.Reverse(party)"],
                MustNotContain = ["Cole: level"],
                Hint = "Sort moves both arrays together, but Reverse works on one array at a time, so reverse each of them.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [5, 2, 7, 4];
                    Array.Sort(levels, party);
                    Array.Reverse(levels);
                    Array.Reverse(party);
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i]}: level {levels[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The general store",
                Prompt = """
                    Write a shop with two arrays that line up: `items` holding `"rope"`, `"lantern"`, `"bread"` and `"map"`, and `prices` holding 3, 12, 2 and 8. Sort them together by price with `Array.Sort(prices, items)`, and print the price list. Then ask what the player would like, find it with Array.IndexOf, and say what it costs, or `We don't sell that.` if it isn't there.

                    If the player types `lantern`:

                    ```text
                    bread: 2 gold
                    rope: 3 gold
                    map: 8 gold
                    lantern: 12 gold
                    What would you like?
                    The lantern costs 12 gold.
                    ```
                    """,
                Input = ["lantern"],
                ExpectedOutput = "bread: 2 gold\nrope: 3 gold\nmap: 8 gold\nlantern: 12 gold\nWhat would you like?\nThe lantern costs 12 gold.",
                MustContain = ["Array.Sort(prices, items)", "Array.IndexOf(", "-1"],
                MustNotContain = ["12 gold", "bread: 2"],
                Hint = "After sorting, IndexOf on items gives the index of the player's choice, and the price at the same index in prices is its price.",
                Solution = """
                    string[] items = ["rope", "lantern", "bread", "map"];
                    int[] prices = [3, 12, 2, 8];
                    Array.Sort(prices, items);
                    for (int i = 0; i < items.Length; i++)
                    {
                        Console.WriteLine($"{items[i]}: {prices[i]} gold");
                    }
                    Console.WriteLine("What would you like?");
                    string wanted = Console.ReadLine() ?? "";
                    int at = Array.IndexOf(items, wanted);
                    if (at == -1)
                    {
                        Console.WriteLine("We don't sell that.");
                    }
                    else
                    {
                        Console.WriteLine($"The {items[at]} costs {prices[at]} gold.");
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.8.d1",
                Prompt = """
                    The map is in the bag, but this prints `No map.` Fix it so it prints:

                    ```text
                    The map is in slot 2.
                    ```
                    """,
                BrokenCode = """
                    string[] bag = ["rope", "map", "torch"];
                    int mapAt = Array.IndexOf(bag, "Map");
                    if (mapAt == -1)
                    {
                        Console.WriteLine("No map.");
                    }
                    else
                    {
                        Console.WriteLine($"The map is in slot {mapAt + 1}.");
                    }
                    """,
                ExpectedOutput = "The map is in slot 2.",
                Hint = "IndexOf compares exactly. Look closely at the capitals in what it searches for.",
                Solution = """
                    string[] bag = ["rope", "map", "torch"];
                    int mapAt = Array.IndexOf(bag, "map");
                    if (mapAt == -1)
                    {
                        Console.WriteLine("No map.");
                    }
                    else
                    {
                        Console.WriteLine($"The map is in slot {mapAt + 1}.");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "1.8.8.d2",
                Prompt = """
                    This should list the party in alphabetical order with their levels, but it prints `Ayla: level 4`, and Ayla is level 5. Only the names were sorted, so they no longer line up with their levels. Fix it so it prints:

                    ```text
                    Ayla: level 5
                    Bram: level 2
                    Cole: level 4
                    ```
                    """,
                BrokenCode = """
                    string[] party = ["Cole", "Ayla", "Bram"];
                    int[] levels = [4, 5, 2];
                    Array.Sort(party);
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i]}: level {levels[i]}");
                    }
                    """,
                ExpectedOutput = "Ayla: level 5\nBram: level 2\nCole: level 4",
                Hint = "Sort can take two arrays: the first decides the order, and the second moves with it. Which one should decide the order here?",
                Solution = """
                    string[] party = ["Cole", "Ayla", "Bram"];
                    int[] levels = [4, 5, 2];
                    Array.Sort(party, levels);
                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i]}: level {levels[i]}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does Array.Sort(prices) do?",
                null,
                ["Puts the elements of prices in order, smallest first, changing that array", "Gives back a sorted copy and leaves prices alone", "Finds the smallest price", "Turns prices back to front"],
                0,
                "Sort changes the array you hand it and gives nothing back."),
            new QuizQuestion(
                "What does Array.IndexOf give back when the value isn't in the array?",
                null,
                ["-1", "0", "The array's Length", "It stops the program with an exception"],
                0,
                "-1 can never be a real index, so it means \"not found\". Check for it before using the answer as an index."),
            new QuizQuestion(
                "How do you put an array biggest first?",
                null,
                ["Array.Sort, then Array.Reverse", "Array.Reverse on its own", "Array.Reverse, then Array.Sort", "Array.Sort on its own"],
                0,
                "Sort gives smallest first, and Reverse turns that round. Reverse on its own only flips whatever order it was in."),
            new QuizQuestion(
                "Why won't this compile?",
                """
                int[] rolls = [4, 1, 3];
                int[] sorted = Array.Sort(rolls);
                """,
                ["Sort gives nothing back, so there's nothing to put in sorted: CS0029", "rolls must be sorted with a loop", "Sort only works on strings", "sorted needs to be made with new first"],
                0,
                "Sort changes rolls itself and gives back nothing (void). Call it on its own line, then use rolls."),
            new QuizQuestion(
                "What does this print?",
                """
                string[] bag = ["torch", "rope", "rope"];
                Console.WriteLine(Array.IndexOf(bag, "rope"));
                """,
                ["1", "2", "0", "-1"],
                0,
                "IndexOf gives back the first index that matches. The first rope is at index 1."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.8.c1", "How do you sort an array called prices?", "Array.Sort(prices); It changes that array, smallest first, and gives nothing back."),
            new RecapCard("1.8.8.c2", "What does Array.IndexOf give back?", "The index of the first element equal to the value, or -1 if there isn't one."),
            new RecapCard("1.8.8.c3", "How do you put an array biggest first?", "Array.Sort it, then Array.Reverse it."),
            new RecapCard("1.8.8.c4", "How do you sort two arrays that line up?", "Array.Sort(keys, items): it sorts keys, and moves the elements of items in the same way."),
        ],
    };

    private static LessonContent PartyRosterProject() => new()
    {
        LessonId = "1.8.9",
        Concept = """
            Time to put the whole unit to work. In this project you'll build the party roster: the quartermaster's record of who's in the party, how strong each hero is, and who's the strongest of all.

            **What you'll build.** The party is four heroes, with their names in one array and their levels in another, lined up. The program reads commands until the player types `quit`:

            - `roster` shows every hero, numbered, with their level.
            - `train` asks for a hero's number and raises their level by 1.
            - `find` asks for a name and says where that hero is in the roster.
            - `rank` sorts the roster so the highest level comes first.
            - Anything else gets a puzzled reply from the quartermaster.

            When the player quits, the party makes camp, and the program reports the party's strength (all the levels added up), how many veterans there are (heroes at level 5 or more), and who's strongest.

            **A sample run.** If you type `roster`, `train`, `2`, `rank`, `find`, `Ayla`, `dance` and then `quit`, the program prints:

            ```text
            THE PARTY ROSTER
            Command? (roster, train, find, rank or quit)
            1. Ayla, level 3
            2. Bram, level 5
            3. Cole, level 4
            4. Dara, level 2
            Command? (roster, train, find, rank or quit)
            Train who? (1 to 4)
            Bram trains hard and reaches level 6.
            Command? (roster, train, find, rank or quit)
            1. Bram, level 6
            2. Cole, level 4
            3. Ayla, level 3
            4. Dara, level 2
            Command? (roster, train, find, rank or quit)
            Find who?
            Ayla is number 3, level 3.
            Command? (roster, train, find, rank or quit)
            The quartermaster doesn't know that command.
            Command? (roster, train, find, rank or quit)
            The party makes camp.
            Party strength: 15
            Veterans (level 5 or more): 1
            Strongest: Bram
            ```

            **The plan.** You'll build it in eight steps, running it after each one:

            1. Make the two arrays, and show the roster with a for loop.
            2. Move the roster into a method, and add the party's strength with a Total method.
            3. Count the veterans with a method.
            4. Find the strongest hero with a method that gives back an index.
            5. Wrap it in a command loop, with `roster`, `quit` and a reply for anything else.
            6. Add `train`, with a method that checks the number is in bounds.
            7. Add `find`, with Array.IndexOf.
            8. Add `rank`, sorting both arrays together.

            Every step uses something from this unit or earlier, and nothing new. If a step goes wrong, the lesson it comes from is the place to look.
            """,
        UnderTheHood = """
            This project is built the way programmers build real programs: the smallest piece that runs, then one change at a time, running it after every change.

            **Data first.** The two arrays come before anything else, because every other part reads them. Once the roster shows the right names and levels, you know the data is right, and everything after can trust it.

            **Pull jobs into methods.** Showing the roster is needed in two places by the end: for `roster` and after `rank`. A method means writing it once. Methods that take the arrays as parameters, such as Total, work on any array you hand them.

            **One command at a time.** The loop starts with just `roster` and `quit`. Each later step adds one command and leaves the rest alone, so if a step breaks something, the mistake is almost certainly in the code you just added.

            **Test the bad answers too.** The checks for `train` type 9 as well as 2, and the checks for `find` look for Eli, who isn't in the party. A program that only works for good answers isn't finished.

            **Equal values.** Array.Sort makes no promise about the order of two equal values. If Bram and Cole were both level 5, either could come first after `rank`. That's why the checks use levels that are all different.

            **What arrays can't do.** You might want a `recruit` command that adds a fifth hero. An array's size is fixed, so that would mean making a new, bigger array and copying everyone across. The lists of unit 3.1 grow by themselves, which is why they're used for collections that change size.
            """,
        Examples =
        [
            new WorkedExample(
                "The supply tent",
                """
                string[] supplies = ["arrows", "bandages", "rations"];
                int[] counts = [40, 6, 12];

                ShowSupplies(supplies, counts);
                Use(supplies, counts, "bandages");
                Use(supplies, counts, "rope");
                ShowSupplies(supplies, counts);

                void ShowSupplies(string[] items, int[] amounts)
                {
                    for (int i = 0; i < items.Length; i++)
                    {
                        Console.WriteLine($"{items[i]}: {amounts[i]}");
                    }
                }

                void Use(string[] items, int[] amounts, string wanted)
                {
                    int at = Array.IndexOf(items, wanted);
                    if (at == -1)
                    {
                        Console.WriteLine($"The tent has no {wanted}.");
                    }
                    else
                    {
                        amounts[at]--;
                        Console.WriteLine($"You take one of the {wanted}.");
                    }
                }
                """,
                """
                A smaller program with some of the project's parts: two arrays that line up, a method that shows them, and a method that finds an item with IndexOf and changes the matching count.

                This prints the supplies, takes a bandage, finds no rope, and prints the supplies again, with 5 bandages left.

                `Use` changes `amounts`, and the change shows up in `counts`, because the method was handed the same array.

                **Try this:** add a method that gives back the total number of supplies, and print it at the end.
                """),
            new WorkedExample(
                "Songs by the fire",
                """
                string[] songs = ["The Ember Road", "Wolves at the Gate", "Home Fires"];
                int sung = 0;
                Console.WriteLine("Command? (sing or done)");
                string command = Console.ReadLine() ?? "";
                while (command != "done" && command != "")
                {
                    if (command == "sing" && sung < songs.Length)
                    {
                        Console.WriteLine($"The bard sings {songs[sung]}.");
                        sung++;
                    }
                    else if (command == "sing")
                    {
                        Console.WriteLine("The bard has no songs left.");
                    }
                    else
                    {
                        Console.WriteLine("The bard shrugs.");
                    }
                    Console.WriteLine("Command? (sing or done)");
                    command = Console.ReadLine() ?? "";
                }
                Console.WriteLine($"The fire burns low. Songs sung: {sung}");
                """,
                """
                The shape of the project's command loop: ask, read, decide what the command means, and go round again until the player is done.

                `sung` is both a count and an index: it says how many songs have been sung, and which one is next. Checking `sung < songs.Length` keeps it in bounds when the songs run out.

                The loop also stops on an empty answer. When you tap Run here, nobody types, so it stops at once and prints `Songs sung: 0`. In a program of your own, type `sing` a few times and watch the songs run out.

                **Try this:** add a `list` command that prints every song with foreach.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Bram", "Cole"];
                int[] levels = [3, 5, 4];
                Array.Sort(levels, names);
                Array.Reverse(levels);
                Array.Reverse(names);
                Console.WriteLine($"{names[0]} {levels[0]}");
                """,
                "What does this print?",
                ["Bram 5", "Ayla 3", "Cole 4", "Ayla 5"],
                0,
                "Sorting by level gives 3, 4, 5 with Ayla, Cole, Bram. Reversing both puts Bram and his 5 first, still together."),
            new PredictQuestion(
                """
                int[] levels = [3, 5, 5, 2];
                int best = 0;
                for (int i = 1; i < levels.Length; i++)
                {
                    if (levels[i] > levels[best])
                    {
                        best = i;
                    }
                }
                Console.WriteLine(best);
                """,
                "What does this print?",
                ["1", "2", "5", "0"],
                0,
                "Index 1 beats index 0. Index 2 is also 5, but 5 > 5 is false, so the first of the two equal levels is kept."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                int number = 4;
                if (number >= 1 && number <= names.Length)
                {
                    Console.WriteLine(names[number - 1]);
                }
                else
                {
                    Console.WriteLine("No such hero.");
                }
                """,
                "What does this print?",
                ["Dara", "No such hero.", "It stops with an IndexOutOfRangeException", "Cole"],
                0,
                "4 is from 1 to 4, so it passes, and the index is 4 - 1 = 3: Dara. Players count from 1; the code takes 1 away."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "1.8.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the roster",
                Prompt = """
                    Without looking back, start the roster. Make two arrays that line up: `names` holding `"Ayla"`, `"Bram"`, `"Cole"` and `"Dara"`, and `levels` holding 3, 5, 4 and 2. Print the title, then each hero, numbered from 1, with a for loop:

                    ```text
                    THE PARTY ROSTER
                    1. Ayla, level 3
                    2. Bram, level 5
                    3. Cole, level 4
                    4. Dara, level 2
                    ```
                    """,
                ExpectedOutput = "THE PARTY ROSTER\n1. Ayla, level 3\n2. Bram, level 5\n3. Cole, level 4\n4. Dara, level 2",
                MustContain = ["for (", ".Length"],
                MustNotContain = ["1. Ayla", "level 3"],
                Hint = "One loop, one i, both arrays: names[i] and levels[i]. Show i + 1 as the number.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {names[i]}, level {levels[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: methods for the roster",
                Prompt = """
                    Move the roster loop into a method, `void ShowRoster(string[] heroes, int[] heroLevels)`, and call it with the two arrays. Then write `int Total(int[] values)`, which adds up an array, and use it to print the party's strength after the roster:

                    ```text
                    THE PARTY ROSTER
                    1. Ayla, level 3
                    2. Bram, level 5
                    3. Cole, level 4
                    4. Dara, level 2
                    Party strength: 14
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {names[i]}, level {levels[i]}");
                    }
                    """,
                ExpectedOutput = "THE PARTY ROSTER\n1. Ayla, level 3\n2. Bram, level 5\n3. Cole, level 4\n4. Dara, level 2\nParty strength: 14",
                MustContain = ["void ShowRoster(string[] ", "int Total(int[] "],
                MustNotContain = ["14"],
                Hint = "Inside ShowRoster, the loop uses the parameters, heroes and heroLevels, in place of names and levels. Methods go at the bottom of the file.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    ShowRoster(names, levels);
                    Console.WriteLine($"Party strength: {Total(levels)}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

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
                Id = "1.8.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the veterans",
                Prompt = """
                    Write `int CountAtLeast(int[] values, int minimum)`, which gives back how many elements are at least `minimum`. Use it after the party's strength to count the heroes at level 5 or more:

                    ```text
                    THE PARTY ROSTER
                    1. Ayla, level 3
                    2. Bram, level 5
                    3. Cole, level 4
                    4. Dara, level 2
                    Party strength: 14
                    Veterans (level 5 or more): 1
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    ShowRoster(names, levels);
                    Console.WriteLine($"Party strength: {Total(levels)}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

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
                ExpectedOutput = "THE PARTY ROSTER\n1. Ayla, level 3\n2. Bram, level 5\n3. Cole, level 4\n4. Dara, level 2\nParty strength: 14\nVeterans (level 5 or more): 1",
                MustContain = ["int CountAtLeast(int[] ", "CountAtLeast(levels, 5)"],
                MustNotContain = ["more): 1"],
                Hint = "It's the count algorithm in a method: a count from 0, and ++ when value >= minimum. Call it with levels and 5.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    ShowRoster(names, levels);
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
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
                Id = "1.8.9.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the strongest",
                Prompt = """
                    Write `int IndexOfBest(int[] values)`, which gives back the index of the biggest element. Use it on the levels, and print the strongest hero's name last:

                    ```text
                    THE PARTY ROSTER
                    1. Ayla, level 3
                    2. Bram, level 5
                    3. Cole, level 4
                    4. Dara, level 2
                    Party strength: 14
                    Veterans (level 5 or more): 1
                    Strongest: Bram
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    ShowRoster(names, levels);
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }
                    """,
                ExpectedOutput = "THE PARTY ROSTER\n1. Ayla, level 3\n2. Bram, level 5\n3. Cole, level 4\n4. Dara, level 2\nParty strength: 14\nVeterans (level 5 or more): 1\nStrongest: Bram",
                MustContain = ["int IndexOfBest(int[] ", "names["],
                MustNotContain = ["Strongest: Bram"],
                Hint = "A best that remembers an index: start at 0, loop from 1, and move to i when values[i] beats values[best]. The index it gives back reads the name from names.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    ShowRoster(names, levels);
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");
                    int strongest = IndexOfBest(levels);
                    Console.WriteLine($"Strongest: {names[strongest]}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
                            }
                        }
                        return best;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the command loop",
                Prompt = """
                    Now make it a program the player drives. After the title, don't show the roster straight away. Instead, loop until the player types `quit`: print `Command? (roster or quit)`, read the answer, and show the roster for `roster`. For anything except `quit`, print `The quartermaster doesn't know that command.` After the loop, print `The party makes camp.` and then the three report lines.

                    The check types `roster`, `dance` and then `quit`:

                    ```text
                    THE PARTY ROSTER
                    Command? (roster or quit)
                    1. Ayla, level 3
                    2. Bram, level 5
                    3. Cole, level 4
                    4. Dara, level 2
                    Command? (roster or quit)
                    The quartermaster doesn't know that command.
                    Command? (roster or quit)
                    The party makes camp.
                    Party strength: 14
                    Veterans (level 5 or more): 1
                    Strongest: Bram
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    ShowRoster(names, levels);
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");
                    int strongest = IndexOfBest(levels);
                    Console.WriteLine($"Strongest: {names[strongest]}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
                            }
                        }
                        return best;
                    }
                    """,
                Input = ["roster", "dance", "quit"],
                ExpectedOutput = "THE PARTY ROSTER\nCommand? (roster or quit)\n1. Ayla, level 3\n2. Bram, level 5\n3. Cole, level 4\n4. Dara, level 2\nCommand? (roster or quit)\nThe quartermaster doesn't know that command.\nCommand? (roster or quit)\nThe party makes camp.\nParty strength: 14\nVeterans (level 5 or more): 1\nStrongest: Bram",
                MustContain = ["while (", "ReadLine"],
                Hint = "Declare string command = \"\"; before a while loop that runs while command != \"quit\". Inside: the prompt, the ReadLine, then an if for roster and an else if (command != \"quit\") for the reply.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    string command = "";
                    while (command != "quit")
                    {
                        Console.WriteLine("Command? (roster or quit)");
                        command = Console.ReadLine() ?? "";
                        if (command == "roster")
                        {
                            ShowRoster(names, levels);
                        }
                        else if (command != "quit")
                        {
                            Console.WriteLine("The quartermaster doesn't know that command.");
                        }
                    }

                    Console.WriteLine("The party makes camp.");
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");
                    int strongest = IndexOfBest(levels);
                    Console.WriteLine($"Strongest: {names[strongest]}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
                            }
                        }
                        return best;
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: training",
                Prompt = """
                    Add a `train` command, and change the prompt to `Command? (roster, train or quit)`. Write `void Train(string[] heroes, int[] heroLevels)`: it asks `Train who? (1 to 4)`, using the array's Length for the 4, and reads the answer with int.TryParse. If it's a number from 1 to the Length, that hero's level goes up by 1, and it says so. Otherwise it prints `There's no hero with that number.`

                    The check types `train`, `2`, `train`, `9`, `roster` and then `quit`:

                    ```text
                    THE PARTY ROSTER
                    Command? (roster, train or quit)
                    Train who? (1 to 4)
                    Bram trains hard and reaches level 6.
                    Command? (roster, train or quit)
                    Train who? (1 to 4)
                    There's no hero with that number.
                    Command? (roster, train or quit)
                    1. Ayla, level 3
                    2. Bram, level 6
                    3. Cole, level 4
                    4. Dara, level 2
                    Command? (roster, train or quit)
                    The party makes camp.
                    Party strength: 15
                    Veterans (level 5 or more): 1
                    Strongest: Bram
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    string command = "";
                    while (command != "quit")
                    {
                        Console.WriteLine("Command? (roster or quit)");
                        command = Console.ReadLine() ?? "";
                        if (command == "roster")
                        {
                            ShowRoster(names, levels);
                        }
                        else if (command != "quit")
                        {
                            Console.WriteLine("The quartermaster doesn't know that command.");
                        }
                    }

                    Console.WriteLine("The party makes camp.");
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");
                    int strongest = IndexOfBest(levels);
                    Console.WriteLine($"Strongest: {names[strongest]}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
                            }
                        }
                        return best;
                    }
                    """,
                Input = ["train", "2", "train", "9", "roster", "quit"],
                ExpectedOutput = "THE PARTY ROSTER\nCommand? (roster, train or quit)\nTrain who? (1 to 4)\nBram trains hard and reaches level 6.\nCommand? (roster, train or quit)\nTrain who? (1 to 4)\nThere's no hero with that number.\nCommand? (roster, train or quit)\n1. Ayla, level 3\n2. Bram, level 6\n3. Cole, level 4\n4. Dara, level 2\nCommand? (roster, train or quit)\nThe party makes camp.\nParty strength: 15\nVeterans (level 5 or more): 1\nStrongest: Bram",
                MustContain = ["void Train(string[] ", "TryParse", ".Length"],
                MustNotContain = ["(1 to 4)"],
                Hint = "Inside Train: check the number is from 1 to heroes.Length, then the index is number - 1, and heroLevels[index]++ changes the party's own array.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    string command = "";
                    while (command != "quit")
                    {
                        Console.WriteLine("Command? (roster, train or quit)");
                        command = Console.ReadLine() ?? "";
                        if (command == "roster")
                        {
                            ShowRoster(names, levels);
                        }
                        else if (command == "train")
                        {
                            Train(names, levels);
                        }
                        else if (command != "quit")
                        {
                            Console.WriteLine("The quartermaster doesn't know that command.");
                        }
                    }

                    Console.WriteLine("The party makes camp.");
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");
                    int strongest = IndexOfBest(levels);
                    Console.WriteLine($"Strongest: {names[strongest]}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
                            }
                        }
                        return best;
                    }

                    void Train(string[] heroes, int[] heroLevels)
                    {
                        Console.WriteLine($"Train who? (1 to {heroes.Length})");
                        string answer = Console.ReadLine() ?? "";
                        if (int.TryParse(answer, out int number) && number >= 1 && number <= heroes.Length)
                        {
                            int index = number - 1;
                            heroLevels[index]++;
                            Console.WriteLine($"{heroes[index]} trains hard and reaches level {heroLevels[index]}.");
                        }
                        else
                        {
                            Console.WriteLine("There's no hero with that number.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: finding a hero",
                Prompt = """
                    Add a `find` command, and change the prompt to `Command? (roster, train, find or quit)`. Write `void Find(string[] heroes, int[] heroLevels)`: it asks `Find who?`, reads a name and looks for it with Array.IndexOf. If the name is there, it prints its number in the roster and its level; if not, `There's no Eli in the party.`, with the name typed.

                    The check types `find`, `Cole`, `find`, `Eli` and then `quit`:

                    ```text
                    THE PARTY ROSTER
                    Command? (roster, train, find or quit)
                    Find who?
                    Cole is number 3, level 4.
                    Command? (roster, train, find or quit)
                    Find who?
                    There's no Eli in the party.
                    Command? (roster, train, find or quit)
                    The party makes camp.
                    Party strength: 14
                    Veterans (level 5 or more): 1
                    Strongest: Bram
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    string command = "";
                    while (command != "quit")
                    {
                        Console.WriteLine("Command? (roster, train or quit)");
                        command = Console.ReadLine() ?? "";
                        if (command == "roster")
                        {
                            ShowRoster(names, levels);
                        }
                        else if (command == "train")
                        {
                            Train(names, levels);
                        }
                        else if (command != "quit")
                        {
                            Console.WriteLine("The quartermaster doesn't know that command.");
                        }
                    }

                    Console.WriteLine("The party makes camp.");
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");
                    int strongest = IndexOfBest(levels);
                    Console.WriteLine($"Strongest: {names[strongest]}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
                            }
                        }
                        return best;
                    }

                    void Train(string[] heroes, int[] heroLevels)
                    {
                        Console.WriteLine($"Train who? (1 to {heroes.Length})");
                        string answer = Console.ReadLine() ?? "";
                        if (int.TryParse(answer, out int number) && number >= 1 && number <= heroes.Length)
                        {
                            int index = number - 1;
                            heroLevels[index]++;
                            Console.WriteLine($"{heroes[index]} trains hard and reaches level {heroLevels[index]}.");
                        }
                        else
                        {
                            Console.WriteLine("There's no hero with that number.");
                        }
                    }
                    """,
                Input = ["find", "Cole", "find", "Eli", "quit"],
                ExpectedOutput = "THE PARTY ROSTER\nCommand? (roster, train, find or quit)\nFind who?\nCole is number 3, level 4.\nCommand? (roster, train, find or quit)\nFind who?\nThere's no Eli in the party.\nCommand? (roster, train, find or quit)\nThe party makes camp.\nParty strength: 14\nVeterans (level 5 or more): 1\nStrongest: Bram",
                MustContain = ["void Find(string[] ", "Array.IndexOf(", "-1"],
                MustNotContain = ["Cole is", "no Eli"],
                Hint = "Array.IndexOf(heroes, name) gives the index, or -1. The number in the roster is the index + 1, and heroLevels at the same index is the level.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    string command = "";
                    while (command != "quit")
                    {
                        Console.WriteLine("Command? (roster, train, find or quit)");
                        command = Console.ReadLine() ?? "";
                        if (command == "roster")
                        {
                            ShowRoster(names, levels);
                        }
                        else if (command == "train")
                        {
                            Train(names, levels);
                        }
                        else if (command == "find")
                        {
                            Find(names, levels);
                        }
                        else if (command != "quit")
                        {
                            Console.WriteLine("The quartermaster doesn't know that command.");
                        }
                    }

                    Console.WriteLine("The party makes camp.");
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");
                    int strongest = IndexOfBest(levels);
                    Console.WriteLine($"Strongest: {names[strongest]}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
                            }
                        }
                        return best;
                    }

                    void Train(string[] heroes, int[] heroLevels)
                    {
                        Console.WriteLine($"Train who? (1 to {heroes.Length})");
                        string answer = Console.ReadLine() ?? "";
                        if (int.TryParse(answer, out int number) && number >= 1 && number <= heroes.Length)
                        {
                            int index = number - 1;
                            heroLevels[index]++;
                            Console.WriteLine($"{heroes[index]} trains hard and reaches level {heroLevels[index]}.");
                        }
                        else
                        {
                            Console.WriteLine("There's no hero with that number.");
                        }
                    }

                    void Find(string[] heroes, int[] heroLevels)
                    {
                        Console.WriteLine("Find who?");
                        string name = Console.ReadLine() ?? "";
                        int index = Array.IndexOf(heroes, name);
                        if (index == -1)
                        {
                            Console.WriteLine($"There's no {name} in the party.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} is number {index + 1}, level {heroLevels[index]}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "1.8.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: ranking the party",
                Prompt = """
                    Last step: add a `rank` command, and change the prompt to `Command? (roster, train, find, rank or quit)`. Write `void Rank(string[] heroes, int[] heroLevels)`, which sorts both arrays together by level and then reverses both, so the highest level comes first. After ranking, show the roster.

                    The check types `roster`, `train`, `2`, `rank`, `find`, `Ayla`, `dance` and then `quit`, so the output is the sample run from the brief:

                    ```text
                    THE PARTY ROSTER
                    Command? (roster, train, find, rank or quit)
                    1. Ayla, level 3
                    2. Bram, level 5
                    3. Cole, level 4
                    4. Dara, level 2
                    Command? (roster, train, find, rank or quit)
                    Train who? (1 to 4)
                    Bram trains hard and reaches level 6.
                    Command? (roster, train, find, rank or quit)
                    1. Bram, level 6
                    2. Cole, level 4
                    3. Ayla, level 3
                    4. Dara, level 2
                    Command? (roster, train, find, rank or quit)
                    Find who?
                    Ayla is number 3, level 3.
                    Command? (roster, train, find, rank or quit)
                    The quartermaster doesn't know that command.
                    Command? (roster, train, find, rank or quit)
                    The party makes camp.
                    Party strength: 15
                    Veterans (level 5 or more): 1
                    Strongest: Bram
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    string command = "";
                    while (command != "quit")
                    {
                        Console.WriteLine("Command? (roster, train, find or quit)");
                        command = Console.ReadLine() ?? "";
                        if (command == "roster")
                        {
                            ShowRoster(names, levels);
                        }
                        else if (command == "train")
                        {
                            Train(names, levels);
                        }
                        else if (command == "find")
                        {
                            Find(names, levels);
                        }
                        else if (command != "quit")
                        {
                            Console.WriteLine("The quartermaster doesn't know that command.");
                        }
                    }

                    Console.WriteLine("The party makes camp.");
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");
                    int strongest = IndexOfBest(levels);
                    Console.WriteLine($"Strongest: {names[strongest]}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
                            }
                        }
                        return best;
                    }

                    void Train(string[] heroes, int[] heroLevels)
                    {
                        Console.WriteLine($"Train who? (1 to {heroes.Length})");
                        string answer = Console.ReadLine() ?? "";
                        if (int.TryParse(answer, out int number) && number >= 1 && number <= heroes.Length)
                        {
                            int index = number - 1;
                            heroLevels[index]++;
                            Console.WriteLine($"{heroes[index]} trains hard and reaches level {heroLevels[index]}.");
                        }
                        else
                        {
                            Console.WriteLine("There's no hero with that number.");
                        }
                    }

                    void Find(string[] heroes, int[] heroLevels)
                    {
                        Console.WriteLine("Find who?");
                        string name = Console.ReadLine() ?? "";
                        int index = Array.IndexOf(heroes, name);
                        if (index == -1)
                        {
                            Console.WriteLine($"There's no {name} in the party.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} is number {index + 1}, level {heroLevels[index]}.");
                        }
                    }
                    """,
                Input = ["roster", "train", "2", "rank", "find", "Ayla", "dance", "quit"],
                ExpectedOutput = "THE PARTY ROSTER\nCommand? (roster, train, find, rank or quit)\n1. Ayla, level 3\n2. Bram, level 5\n3. Cole, level 4\n4. Dara, level 2\nCommand? (roster, train, find, rank or quit)\nTrain who? (1 to 4)\nBram trains hard and reaches level 6.\nCommand? (roster, train, find, rank or quit)\n1. Bram, level 6\n2. Cole, level 4\n3. Ayla, level 3\n4. Dara, level 2\nCommand? (roster, train, find, rank or quit)\nFind who?\nAyla is number 3, level 3.\nCommand? (roster, train, find, rank or quit)\nThe quartermaster doesn't know that command.\nCommand? (roster, train, find, rank or quit)\nThe party makes camp.\nParty strength: 15\nVeterans (level 5 or more): 1\nStrongest: Bram",
                MustContain = ["void Rank(string[] ", "Array.Sort(", "Array.Reverse("],
                Hint = "Inside Rank: Array.Sort(heroLevels, heroes) sorts by level and keeps the names lined up. Reverse works on one array at a time, so reverse both. In the loop, call Rank and then ShowRoster.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole", "Dara"];
                    int[] levels = [3, 5, 4, 2];

                    Console.WriteLine("THE PARTY ROSTER");
                    string command = "";
                    while (command != "quit")
                    {
                        Console.WriteLine("Command? (roster, train, find, rank or quit)");
                        command = Console.ReadLine() ?? "";
                        if (command == "roster")
                        {
                            ShowRoster(names, levels);
                        }
                        else if (command == "train")
                        {
                            Train(names, levels);
                        }
                        else if (command == "find")
                        {
                            Find(names, levels);
                        }
                        else if (command == "rank")
                        {
                            Rank(names, levels);
                            ShowRoster(names, levels);
                        }
                        else if (command != "quit")
                        {
                            Console.WriteLine("The quartermaster doesn't know that command.");
                        }
                    }

                    Console.WriteLine("The party makes camp.");
                    Console.WriteLine($"Party strength: {Total(levels)}");
                    Console.WriteLine($"Veterans (level 5 or more): {CountAtLeast(levels, 5)}");
                    int strongest = IndexOfBest(levels);
                    Console.WriteLine($"Strongest: {names[strongest]}");

                    void ShowRoster(string[] heroes, int[] heroLevels)
                    {
                        for (int i = 0; i < heroes.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {heroes[i]}, level {heroLevels[i]}");
                        }
                    }

                    int Total(int[] values)
                    {
                        int sum = 0;
                        foreach (int value in values)
                        {
                            sum += value;
                        }
                        return sum;
                    }

                    int CountAtLeast(int[] values, int minimum)
                    {
                        int count = 0;
                        foreach (int value in values)
                        {
                            if (value >= minimum)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    int IndexOfBest(int[] values)
                    {
                        int best = 0;
                        for (int i = 1; i < values.Length; i++)
                        {
                            if (values[i] > values[best])
                            {
                                best = i;
                            }
                        }
                        return best;
                    }

                    void Train(string[] heroes, int[] heroLevels)
                    {
                        Console.WriteLine($"Train who? (1 to {heroes.Length})");
                        string answer = Console.ReadLine() ?? "";
                        if (int.TryParse(answer, out int number) && number >= 1 && number <= heroes.Length)
                        {
                            int index = number - 1;
                            heroLevels[index]++;
                            Console.WriteLine($"{heroes[index]} trains hard and reaches level {heroLevels[index]}.");
                        }
                        else
                        {
                            Console.WriteLine("There's no hero with that number.");
                        }
                    }

                    void Find(string[] heroes, int[] heroLevels)
                    {
                        Console.WriteLine("Find who?");
                        string name = Console.ReadLine() ?? "";
                        int index = Array.IndexOf(heroes, name);
                        if (index == -1)
                        {
                            Console.WriteLine($"There's no {name} in the party.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} is number {index + 1}, level {heroLevels[index]}.");
                        }
                    }

                    void Rank(string[] heroes, int[] heroLevels)
                    {
                        Array.Sort(heroLevels, heroes);
                        Array.Reverse(heroLevels);
                        Array.Reverse(heroes);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "1.8.9.d1",
                Prompt = """
                    This ranking puts the right levels in order, but the names are wrong: it prints `1. Ayla, level 5`, and Ayla is level 3. Fix Rank so it prints:

                    ```text
                    1. Bram, level 5
                    2. Cole, level 4
                    3. Ayla, level 3
                    ```
                    """,
                BrokenCode = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] levels = [3, 5, 4];
                    Rank(names, levels);
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {names[i]}, level {levels[i]}");
                    }

                    void Rank(string[] heroes, int[] heroLevels)
                    {
                        Array.Sort(heroLevels, heroes);
                        Array.Reverse(heroLevels);
                    }
                    """,
                ExpectedOutput = "1. Bram, level 5\n2. Cole, level 4\n3. Ayla, level 3",
                Hint = "Sort moved both arrays together. Then only one of them was turned back to front.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] levels = [3, 5, 4];
                    Rank(names, levels);
                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {names[i]}, level {levels[i]}");
                    }

                    void Rank(string[] heroes, int[] heroLevels)
                    {
                        Array.Sort(heroLevels, heroes);
                        Array.Reverse(heroLevels);
                        Array.Reverse(heroes);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why build the roster one step at a time, running it after each?",
                null,
                ["If it worked before a change and doesn't now, the mistake is almost certainly in that change", "Because the compiler can only check a few lines at once", "Because methods must be written before loops", "So the program runs faster"],
                0,
                "Small steps keep the search for a mistake short: the newest change is the first place to look."),
            new QuizQuestion(
                "Train changes heroLevels[index]. Why does the roster show the new level afterwards?",
                null,
                ["Train was handed the same array as levels, not a copy", "Train returns the new array", "ShowRoster reads the level from Train", "Because heroLevels is declared at the top of the file"],
                0,
                "An array parameter is the caller's own array, so a change to an element is a change to levels."),
            new QuizQuestion(
                "In Rank, why must both arrays be reversed?",
                null,
                ["Reverse works on one array at a time, and reversing only one separates names from levels", "Because Sort reverses the other one already", "Because Reverse needs two arrays to work", "It doesn't matter: reversing one is enough"],
                0,
                "Sort with two arrays moves them together, but Reverse doesn't. Each array needs its own Reverse to stay lined up."),
            new QuizQuestion(
                "Why does Find check whether IndexOf gave back -1?",
                null,
                ["-1 means the name isn't there, and using it as an index would stop the program", "Because -1 is the last hero", "Because IndexOf counts from -1", "So the hero's number can be shown from 1"],
                0,
                "IndexOf gives back -1 when nothing matches, and heroLevels[-1] would throw an IndexOutOfRangeException."),
        ],
        RecapCards =
        [
            new RecapCard("1.8.9.c1", "How does the roster keep each hero's name and level together?", "With two arrays that line up: names[i] and levels[i] belong to the same hero, so loops use one i for both, and Sort moves both together."),
            new RecapCard("1.8.9.c2", "How do you sort two lined-up arrays highest first?", "Array.Sort(keys, items), then Array.Reverse on each of them."),
            new RecapCard("1.8.9.c3", "How do programmers build a program like the roster?", "The smallest piece that runs first, then one change at a time, running it after each and testing bad answers as well as good ones."),
        ],
    };
}
