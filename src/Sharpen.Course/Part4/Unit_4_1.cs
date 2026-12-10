namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 4.1, Exceptions: what an exception is and how it travels back through the calls; try and catch; catching the
/// exceptions you expect, by name, with a catch-all only at the edge; finally for tidying up that must never be skipped;
/// the exception hierarchy and what each catch block catches; throw, for stopping on purpose; custom exception classes;
/// exception filters with when; rethrowing, and wrapping one exception in another as its inner exception; and reading a
/// stack trace, ending with a command reader that nothing the player types can crash. It's for someone who has finished
/// Parts 1 to 3. Until lesson 4.1.6 teaches throw, every exception comes from .NET itself. Programs never print a stack
/// trace, which depends on how Sharpen builds the code, and no program ends with an uncaught exception: crash reports
/// are shown in the text, never run.
/// </summary>
internal static class Unit_4_1
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhenAProgramCantGoOn(),
        TryAndCatch(),
        CatchingTheExceptionYouExpect(),
        FinallyCodeThatAlwaysRuns(),
        TheExceptionFamilyTree(),
        ThrowStoppingOnPurpose(),
        YourOwnExceptionTypes(),
        FiltersCatchWhen(),
        RethrowingAndInnerExceptions(),
        ReadingAStackTrace(),
        ProjectTheSturdyCommandReader(),
    ];

    private static LessonContent WhenAProgramCantGoOn() => new()
    {
        LessonId = "4.1.1",
        Concept = """
            Since lesson 1.3.5 you've met plenty of crash reports: a FormatException when int.Parse was handed a word, an IndexOutOfRangeException for reading past the end of an array, a KeyNotFoundException for a key a dictionary didn't have, a NullReferenceException for using null. Each one is an **exception**: an error that happens while the program is running. This unit is about dealing with them, and it starts with what really happens when one appears.

            **What an exception is.** Some jobs can't be done with what a method was given. int.Parse can't make a number out of `three`. Dividing a whole number by 0 has no answer. An array of 3 has no element 5. The method could make something up, such as 0, but then the program would carry on with a wrong value and go wrong later, somewhere else, where the cause is hard to find. So instead it stops, and hands the problem back as an exception: an object that says what kind of problem it is, by its class, such as FormatException, and what went wrong, in its message.

            **Why that's good for a game.** A wrong number saved into a hero's gold can spoil hours of play before anyone notices. An exception stops at the line that went wrong, with a report that says what.

            **It travels back through the calls.** When a method stops with an exception, the method that called it doesn't carry on either: it stops at the call. So does the method that called that one, and so on back through the call stack (lesson 1.14.3), until something deals with the exception.

            Think of a building site. A bricklayer finds the bricks are the wrong size. He can't fix that, so he stops work and tells his foreman. If she can't fix it either, she stops too and tells the site manager. Someone up the line may deal with it; if nobody can, the whole site shuts for the day.

            **The smallest program:**

            ```
            Console.WriteLine("Ayla packs for the road.");
            int days = DaysOfFood("three");
            Console.WriteLine($"Food for {days} days.");

            int DaysOfFood(string typed)
            {
                Console.WriteLine("Counting the bread...");
                int number = int.Parse(typed);
                Console.WriteLine("Counted.");
                return number;
            }
            ```

            It prints two lines:

            ```text
            Ayla packs for the road.
            Counting the bread...
            ```

            Then it stops, and Sharpen shows THE PROGRAM CRASHED with the exception's report:

            ```text
            FormatException: The input string 'three' was not in a correct format.
            ```

            **Step by step:**

            1. The first line prints.
            2. The second line calls DaysOfFood, which prints `Counting the bread...`.
            3. int.Parse can't read `three`, so it stops with a FormatException.
            4. DaysOfFood stops on that line. `Counted.` is never printed, and nothing is returned.
            5. The top-level code stops at the call: days never gets a value, and the last line never runs.
            6. Nothing dealt with the exception, so the program ends. What it printed before stays printed.

            **Unhandled.** An exception that nothing deals with, all the way back to the top of the program, is an **unhandled exception**, and it ends the program. Every exception you've met so far was unhandled, because you had no way to catch one. The next lesson gives you that way.

            **Two ways to stop a crash:**

            1. Check first, so the problem can't happen: TryParse instead of Parse (lesson 1.4.8), Length or Count before an index, TryGetValue before a dictionary lookup (lesson 3.2.3), a null check before using a reference (unit 2.5).
            2. Catch the exception when it happens, and do something sensible instead. That's lesson 4.1.2.

            This lesson practises the first, with an eye on which exception each check prevents. These are the ones you'll meet most:

            - FormatException: Parse was handed text it can't read.
            - OverflowException: a number too big for its type, from Parse or from checked maths (lesson 1.10.7).
            - DivideByZeroException: a whole number divided by 0.
            - IndexOutOfRangeException: an array index below 0 or past the end. A List<T> stops with an ArgumentOutOfRangeException for the same mistake.
            - KeyNotFoundException: a dictionary asked for a key it doesn't have.
            - NullReferenceException: a member used through null.
            - InvalidOperationException: an object asked for something it can't do right now, such as Dequeue on an empty queue.

            **The rules:**

            1. An exception stops the method it happens in, at that line.
            2. It carries on back through the calls, stopping each one, until something deals with it.
            3. If nothing does, it's an unhandled exception: the program ends, and nothing after it runs.
            4. Where a cheap check can stop the problem happening, check first.

            **Common mistakes:**

            - Thinking a program that compiles can't crash. The compiler checks the code, not the values it will meet: `int.Parse(typed)` compiles whatever the player will type.
            - Checking after the risky line instead of before it.
            - Checking `index <= items.Length`. The last index is Length − 1, so the check must be `<`.
            - Dividing by a count that can be 0, such as the number of hits before the first hit lands.
            """,
        UnderTheHood = """
            **An exception is an object.** It's made from a class, like any other object, and the class's name always ends in Exception. Its Message property holds the text after the colon in the report, and it also records where it happened, which lesson 4.1.10 reads.

            **Thrown and caught.** Programmers say that int.Parse throws an exception, and that code which deals with it catches it. Lesson 4.1.2 catches, and lesson 4.1.6 shows how your own code throws one.

            **Back through the stack.** Each method that's running has a stack frame on the call stack (lesson 1.14.3). When an exception travels back, each method's frame is taken off in turn, as if the method had returned, but with no return value. That's why nothing after the risky line runs: the method is no longer running at all.

            **Why not give back -1?** A stand-in value like -1 or 0 is a sentinel value (unit 2.5), and callers forget to check for it. An exception can't be ignored: if nothing deals with it, the program stops and says what went wrong.

            **The one you can't catch.** A stack overflow (lesson 1.14.4) isn't like these. .NET ends the program on the spot, and nothing can catch it. Every other exception in this unit can be caught.
            """,
        Examples =
        [
            new WorkedExample(
                "Checking before the risky line",
                """
                Console.WriteLine("Ayla packs for the road.");
                int days = DaysOfFood("three");
                Console.WriteLine($"Food for {days} days.");

                int DaysOfFood(string typed)
                {
                    Console.WriteLine("Counting the bread...");
                    if (!int.TryParse(typed, out int number))
                    {
                        Console.WriteLine($"'{typed}' isn't a number, so two days it is.");
                        return 2;
                    }

                    Console.WriteLine("Counted.");
                    return number;
                }
                """,
                """
                This prints:

                ```text
                Ayla packs for the road.
                Counting the bread...
                'three' isn't a number, so two days it is.
                Food for 2 days.
                ```

                The program from the Concept, made safe. int.TryParse asks whether the text is a whole number instead of insisting that it is. For `three` it gives back false, so the if returns 2 days straight away, as a guard clause (lesson 1.12.5). int.Parse never meets text it can't read, so there's no FormatException, and the top-level code carries on to its last line.

                **Try this:** change `"three"` to `"5"`. TryParse gives back true, `Counted.` is printed, and you get food for 5 days.
                """),
            new WorkedExample(
                "A check for every risky step",
                """
                int[] quivers = [12, 0, 7];
                Dictionary<string, int> prices = new()
                {
                    ["rope"] = 3,
                    ["torch"] = 2,
                };
                int hits = 0;

                int number = 5;
                if (number < quivers.Length)
                {
                    Console.WriteLine($"Quiver {number} holds {quivers[number]} arrows.");
                }
                else
                {
                    Console.WriteLine($"There's no quiver {number}.");
                }

                if (prices.TryGetValue("saddle", out int price))
                {
                    Console.WriteLine($"A saddle costs {price} gold.");
                }
                else
                {
                    Console.WriteLine("The trader doesn't sell saddles.");
                }

                if (hits > 0)
                {
                    Console.WriteLine($"Average damage: {45 / hits}");
                }
                else
                {
                    Console.WriteLine("No hits yet.");
                }
                """,
                """
                This prints:

                ```text
                There's no quiver 5.
                The trader doesn't sell saddles.
                No hits yet.
                ```

                Each if stands guard in front of a line that could throw:

                - `quivers[5]` would stop with an IndexOutOfRangeException, so the index is checked against Length first. The indexes of an array of 3 are 0, 1 and 2.
                - `prices["saddle"]` would stop with a KeyNotFoundException, so TryGetValue asks and reads in one go.
                - `45 / hits` would stop with a DivideByZeroException, so the division only happens once there's been a hit.

                Every check runs before the line it protects. Put any of them after, and the exception would already have happened.

                **Try this:** change number to 2, add `["saddle"] = 40` to the prices, and set hits to 3. All three risky lines run now: 7 arrows, 40 gold and an average of 15.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine("Ayla draws her bow.");
                int arrows = Count("a dozen");
                Console.WriteLine($"{arrows} arrows ready.");

                int Count(string text)
                {
                    Console.WriteLine("Counting...");
                    int number = int.Parse(text);
                    Console.WriteLine("Done counting.");
                    return number;
                }
                """,
                "What does this print before it stops?",
                ["\"Ayla draws her bow.\" and \"Counting...\", then it stops with a FormatException", "\"Ayla draws her bow.\", \"Counting...\" and \"Done counting.\", then it stops", "All four lines, with 0 arrows ready", "Nothing: a program with an exception in it never starts"],
                0,
                "int.Parse stops Count on its line, so Done counting. never prints. Then the top-level code stops at the call, so the last line never runs either. The two lines printed before the exception stay printed."),
            new PredictQuestion(
                """
                int[] gold = [5, 10, 15];
                int total = 0;
                for (int i = 0; i <= gold.Length; i++)
                {
                    total += gold[i];
                    Console.WriteLine(total);
                }

                Console.WriteLine("Counted.");
                """,
                "What happens?",
                ["It prints 5, 15 and 30, then stops with an IndexOutOfRangeException, and Counted. never prints", "It prints 5, 15, 30 and Counted.", "It stops at once with an IndexOutOfRangeException, printing nothing", "It doesn't compile, because i can reach 3"],
                0,
                "The loop runs for i = 0, 1, 2 and 3, because of <=. The first three are fine and print the running total. gold[3] is past the end, so the program stops there, and the line after the loop never runs. The compiler can't see the values i will have, so it compiles."),
            new PredictQuestion(
                """
                Dictionary<string, int> stock = new()
                {
                    ["rope"] = 4,
                };

                Console.WriteLine($"Rope: {stock["rope"]}");
                Console.WriteLine($"Torches: {stock["torch"]}");
                Console.WriteLine("Stock checked.");
                """,
                "What does this print?",
                ["Rope: 4, then it stops with a KeyNotFoundException", "Rope: 4, Torches: 0 and Stock checked.", "Rope: 4, Torches: and Stock checked.", "It doesn't compile, because the dictionary has no torch"],
                0,
                "Reading a key that isn't there throws a KeyNotFoundException. It's unhandled, so the program ends after the first line. A dictionary never makes up a 0 for a missing key, and the compiler can't know which keys will be there when the program runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Fair shares",
                Prompt = """
                    The party splits its gold. Write a method `int Share(int gold, int people)` that gives back gold / people, but gives back 0 when people is 0, so it never stops with a DivideByZeroException.

                    Use it for 90 gold among 3 people, then 90 gold among 0 people, and print:

                    ```text
                    3 people: 30 gold each
                    0 people: 0 gold each
                    ```
                    """,
                ExpectedOutput = "3 people: 30 gold each\n0 people: 0 gold each",
                MustContain = ["int Share(int gold, int people)"],
                MustNotContain = ["30 gold"],
                Hint = "Check people before you divide. If it's 0, return 0 straight away, as a guard clause; the division after it only runs when it's safe.",
                Solution = """
                    Console.WriteLine($"3 people: {Share(90, 3)} gold each");
                    Console.WriteLine($"0 people: {Share(90, 0)} gold each");

                    int Share(int gold, int people)
                    {
                        if (people == 0)
                        {
                            return 0;
                        }

                        return gold / people;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Past the end of the quivers",
                Prompt = """
                    This prints two lines, then stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` There's no quiver 3. Check each number against the array's Length before reading it, so it prints:

                    ```text
                    Quiver 0: 12 arrows
                    Quiver 2: 7 arrows
                    There's no quiver 3.
                    ```
                    """,
                StarterCode = """
                    int[] quivers = [12, 0, 7];
                    int[] asked = [0, 2, 3];

                    foreach (int number in asked)
                    {
                        Console.WriteLine($"Quiver {number}: {quivers[number]} arrows");
                    }
                    """,
                ExpectedOutput = "Quiver 0: 12 arrows\nQuiver 2: 7 arrows\nThere's no quiver 3.",
                MustContain = [".Length"],
                Hint = "Inside the loop, an if decides first: when number is less than quivers.Length, read the quiver; otherwise, print the other line. The indexes of an array of 3 are 0, 1 and 2.",
                Solution = """
                    int[] quivers = [12, 0, 7];
                    int[] asked = [0, 2, 3];

                    foreach (int number in asked)
                    {
                        if (number >= 0 && number < quivers.Length)
                        {
                            Console.WriteLine($"Quiver {number}: {quivers[number]} arrows");
                        }
                        else
                        {
                            Console.WriteLine($"There's no quiver {number}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Days of food",
                Prompt = """
                    Write a program that asks `How many days?` and reads the answer. Use int.TryParse, so a word can't stop it with a FormatException. For a number, print `Food for N days.`. For anything else, print the text in quotes and `isn't a number. Food for 1 day.`

                    The check types `three`:

                    ```text
                    How many days?
                    'three' isn't a number. Food for 1 day.
                    ```
                    """,
                ExpectedOutput = "How many days?\n'three' isn't a number. Food for 1 day.",
                Input = ["three"],
                MustContain = ["int.TryParse("],
                MustNotContain = ["int.Parse("],
                Hint = "Read the line with Console.ReadLine() ?? \"\", then if (int.TryParse(typed, out int days)) picks between the two lines.",
                Solution = """
                    Console.WriteLine("How many days?");
                    string typed = Console.ReadLine() ?? "";

                    if (int.TryParse(typed, out int days))
                    {
                        Console.WriteLine($"Food for {days} days.");
                    }
                    else
                    {
                        Console.WriteLine($"'{typed}' isn't a number. Food for 1 day.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.1.e4",
                Tier = ExerciseTier.Core,
                Title = "No saddles here",
                Prompt = """
                    This prints one line, then stops with `KeyNotFoundException: The given key 'saddle' was not present in the dictionary.` Use TryGetValue instead of reading `prices[item]`, so it prints:

                    ```text
                    A torch costs 2 gold.
                    The trader doesn't sell a saddle.
                    A rope costs 3 gold.
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                        ["torch"] = 2,
                    };

                    string[] wanted = ["torch", "saddle", "rope"];
                    foreach (string item in wanted)
                    {
                        Console.WriteLine($"A {item} costs {prices[item]} gold.");
                    }
                    """,
                ExpectedOutput = "A torch costs 2 gold.\nThe trader doesn't sell a saddle.\nA rope costs 3 gold.",
                MustContain = ["TryGetValue("],
                MustNotContain = ["prices[item]"],
                Hint = "if (prices.TryGetValue(item, out int price)) asks and reads in one go. The price line goes in the if, and the other line in the else.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                        ["torch"] = 2,
                    };

                    string[] wanted = ["torch", "saddle", "rope"];
                    foreach (string item in wanted)
                    {
                        if (prices.TryGetValue(item, out int price))
                        {
                            Console.WriteLine($"A {item} costs {price} gold.");
                        }
                        else
                        {
                            Console.WriteLine($"The trader doesn't sell a {item}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the inn's queue",
                Prompt = """
                    Without looking back, write a program with a `Queue<string>` of guests waiting at the inn: Enqueue `Bram`, then `Cole`. Serve three times with a for loop. Each time, if anyone is waiting, Dequeue them and print `Serving NAME.`; otherwise print `No one is waiting.`, instead of letting Dequeue stop the program with an InvalidOperationException.

                    ```text
                    Serving Bram.
                    Serving Cole.
                    No one is waiting.
                    ```
                    """,
                ExpectedOutput = "Serving Bram.\nServing Cole.\nNo one is waiting.",
                MustContain = ["Queue<string>", ".Dequeue()", ".Count"],
                MustNotContain = ["Serving Bram", "Serving Cole"],
                Hint = "Check waiting.Count > 0 before each Dequeue. Dequeue on an empty queue is what throws, so it must only run when someone is there.",
                Solution = """
                    Queue<string> waiting = new();
                    waiting.Enqueue("Bram");
                    waiting.Enqueue("Cole");

                    for (int turn = 1; turn <= 3; turn++)
                    {
                        if (waiting.Count > 0)
                        {
                            Console.WriteLine($"Serving {waiting.Dequeue()}.");
                        }
                        else
                        {
                            Console.WriteLine("No one is waiting.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Which exception?",
                Prompt = """
                    Write a method `string WhatParseDoes(string text)` that says what int.Parse would do with some text, without calling int.Parse:

                    - `fine: N` when it can read it, with the number;
                    - `OverflowException` when the text is a whole number too big for an int;
                    - `FormatException` for anything else.

                    Use int.TryParse first. When that fails, long.TryParse (lesson 1.11.5) spots a whole number too big for an int, because a long holds much bigger ones.

                    Loop over `string[] samples = ["42", "forty", "9999999999", "2.5", ""];` and print each in quotes, then what int.Parse would do:

                    ```text
                    "42" -> fine: 42
                    "forty" -> FormatException
                    "9999999999" -> OverflowException
                    "2.5" -> FormatException
                    "" -> FormatException
                    ```
                    """,
                ExpectedOutput = "\"42\" -> fine: 42\n\"forty\" -> FormatException\n\"9999999999\" -> OverflowException\n\"2.5\" -> FormatException\n\"\" -> FormatException",
                MustContain = ["string WhatParseDoes(string text)", "long.TryParse("],
                MustNotContain = ["int.Parse("],
                Hint = "Return as soon as you know: if int.TryParse works, return the number; if long.TryParse works, it's a whole number that's too big; otherwise it's a FormatException. \\\" puts a quote mark inside a string.",
                Solution = """
                    string[] samples = ["42", "forty", "9999999999", "2.5", ""];
                    foreach (string text in samples)
                    {
                        Console.WriteLine($"\"{text}\" -> {WhatParseDoes(text)}");
                    }

                    string WhatParseDoes(string text)
                    {
                        if (int.TryParse(text, out int number))
                        {
                            return $"fine: {number}";
                        }

                        if (long.TryParse(text, out _))
                        {
                            return "OverflowException";
                        }

                        return "FormatException";
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No hits yet",
                Prompt = """
                    This prints Ayla's line, then stops with `DivideByZeroException: Attempted to divide by zero.` Bram hasn't landed a hit yet, so his array is empty. Fix Average itself, not the calls: the average of no hits is 0. It should print:

                    ```text
                    Ayla's average hit: 12
                    Bram's average hit: 0
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"Ayla's average hit: {Average([12, 15, 9])}");
                    Console.WriteLine($"Bram's average hit: {Average([])}");

                    int Average(int[] hits) => hits.Sum() / hits.Length;
                    """,
                ExpectedOutput = "Ayla's average hit: 12\nBram's average hit: 0",
                MustContain = ["int Average(int[] hits)"],
                Hint = "The conditional operator (lesson 1.12.1) can check first: when hits.Length is 0, give back 0; otherwise divide.",
                Solution = """
                    Console.WriteLine($"Ayla's average hit: {Average([12, 15, 9])}");
                    Console.WriteLine($"Bram's average hit: {Average([])}");

                    int Average(int[] hits) => hits.Length == 0 ? 0 : hits.Sum() / hits.Length;
                    """,
            },
            new Exercise
            {
                Id = "4.1.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The careful trader",
                Prompt = """
                    Write a trader's counter that can't crash, whatever the player types. Gold starts at 20, and the prices are a `Dictionary<string, int>`: rope 3, torch 2, arrows 1.

                    In a loop, write `> ` with Console.Write, and read a line with `Console.ReadLine() ?? "done"`. Then, in this order:

                    1. `done` ends the loop.
                    2. Split the line into words. Anything that isn't exactly two words prints `Type an item and a number, such as rope 3.` (Reading the second word of a one-word line would be an IndexOutOfRangeException.)
                    3. An item the trader doesn't sell prints `The trader doesn't sell ITEM.` (a KeyNotFoundException, unchecked).
                    4. A count that isn't a whole number prints the text in quotes and `isn't a number.` (a FormatException, unchecked).
                    5. A count below 1 prints `Buy at least 1.`
                    6. A cost above your gold prints `N ITEM cost C gold. You have G.`
                    7. Otherwise take the gold, and print `You buy N ITEM for C gold. G gold left.`

                    After the loop, print `You leave with G gold.` The check types `rope 3`, `saddle 1`, `torch`, `torch lots`, `torch 0`, `arrows 20`, `torch 4` and `done`:

                    ```text
                    > You buy 3 rope for 9 gold. 11 gold left.
                    > The trader doesn't sell saddle.
                    > Type an item and a number, such as rope 3.
                    > 'lots' isn't a number.
                    > Buy at least 1.
                    > 20 arrows cost 20 gold. You have 11.
                    > You buy 4 torch for 8 gold. 3 gold left.
                    > You leave with 3 gold.
                    ```
                    """,
                ExpectedOutput = "> You buy 3 rope for 9 gold. 11 gold left.\n> The trader doesn't sell saddle.\n> Type an item and a number, such as rope 3.\n> 'lots' isn't a number.\n> Buy at least 1.\n> 20 arrows cost 20 gold. You have 11.\n> You buy 4 torch for 8 gold. 3 gold left.\n> You leave with 3 gold.",
                Input = ["rope 3", "saddle 1", "torch", "torch lots", "torch 0", "arrows 20", "torch 4", "done"],
                MustContain = ["TryGetValue(", "int.TryParse(", ".Length"],
                MustNotContain = ["int.Parse(", "prices[item]"],
                Hint = "A while (true) loop with a check for each step, in order, each ending with continue when it fails. Only the line that survives every check spends gold. Split with StringSplitOptions.RemoveEmptyEntries, so extra spaces don't make empty words.",
                Solution = """
                    int gold = 20;
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                        ["torch"] = 2,
                        ["arrows"] = 1,
                    };

                    while (true)
                    {
                        Console.Write("> ");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (words.Length != 2)
                        {
                            Console.WriteLine("Type an item and a number, such as rope 3.");
                            continue;
                        }

                        string item = words[0];
                        if (!prices.TryGetValue(item, out int price))
                        {
                            Console.WriteLine($"The trader doesn't sell {item}.");
                            continue;
                        }

                        if (!int.TryParse(words[1], out int count))
                        {
                            Console.WriteLine($"'{words[1]}' isn't a number.");
                            continue;
                        }

                        if (count < 1)
                        {
                            Console.WriteLine("Buy at least 1.");
                            continue;
                        }

                        int cost = price * count;
                        if (cost > gold)
                        {
                            Console.WriteLine($"{count} {item} cost {cost} gold. You have {gold}.");
                            continue;
                        }

                        gold -= cost;
                        Console.WriteLine($"You buy {count} {item} for {cost} gold. {gold} gold left.");
                    }

                    Console.WriteLine($"You leave with {gold} gold.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.1.1.d1",
                Prompt = """
                    The party is empty, so this stops with `NullReferenceException: Object reference not set to an instance of an object.` Sharpen warned first, with **CS8602**, Dereference of a possibly null reference. Check leader for null before using it, so the program prints:

                    ```text
                    No one leads the party.
                    ```
                    """,
                BrokenCode = """
                    List<string> party = [];
                    string? leader = party.FirstOrDefault();
                    Console.WriteLine($"Leader: {leader.ToUpper()}");
                    """,
                ExpectedOutput = "No one leads the party.",
                Hint = "FirstOrDefault gives back null for an empty list. An if with `leader is null` goes before the line that uses it.",
                Solution = """
                    List<string> party = [];
                    string? leader = party.FirstOrDefault();
                    if (leader is null)
                    {
                        Console.WriteLine("No one leads the party.");
                    }
                    else
                    {
                        Console.WriteLine($"Leader: {leader.ToUpper()}");
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.1.1.d2",
                Prompt = """
                    This should print `The deepest room is the Vault.`, but it stops with `IndexOutOfRangeException: Index was outside the bounds of the array.` Fix the index.
                    """,
                BrokenCode = """
                    string[] rooms = ["Gate", "Hall", "Vault"];
                    Console.WriteLine($"The deepest room is the {rooms[rooms.Length]}.");
                    """,
                ExpectedOutput = "The deepest room is the Vault.",
                Hint = "An array of 3 has the indexes 0, 1 and 2. Length is 3, one past the last. ^1 (lesson 1.15.2) also means the last element.",
                Solution = """
                    string[] rooms = ["Gate", "Hall", "Vault"];
                    Console.WriteLine($"The deepest room is the {rooms[^1]}.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an unhandled exception?",
                null,
                ["An exception that nothing deals with, so the program ends and shows its report", "An error the compiler finds before the program runs", "An exception that's ignored, so the program carries on", "A warning that something might go wrong"],
                0,
                "An exception travels back through the calls looking for something to deal with it. When it reaches the top of the program and nothing has, it's unhandled, and the program ends. Compiler errors come before the program runs at all."),
            new QuizQuestion(
                "A method stops with an exception halfway through. What happens to the method that called it?",
                null,
                ["It stops too, at the call, unless it deals with the exception", "It carries on with the next line, using 0 for the answer", "It runs the method again", "Nothing: only the method with the exception stops"],
                0,
                "The exception travels back through the calls. Each caller stops at its call, in turn, until something deals with it. No caller ever gets a made-up answer."),
            new QuizQuestion(
                "Which exception does this cause?",
                "int[] potions = [3, 1];\nConsole.WriteLine(potions[2]);",
                ["IndexOutOfRangeException", "KeyNotFoundException", "ArgumentException", "None: it prints 0"],
                0,
                "An array of 2 has the indexes 0 and 1. Index 2 is past the end, so reading it throws an IndexOutOfRangeException. A KeyNotFoundException comes from a dictionary."),
            new QuizQuestion(
                "Why does int.Parse throw for text it can't read, rather than give back 0?",
                null,
                ["A made-up 0 would let the program carry on with a wrong value, hiding the problem", "Because 0 isn't a whole number", "To make programs shorter", "Because the compiler can't make a 0"],
                0,
                "If Parse gave back 0, the program would carry on as if the player had typed 0, and the mistake would turn up later, somewhere else. An exception stops right where the problem is, and says what it is."),
            new QuizQuestion(
                "After these two lines, which line doesn't throw?",
                "int zero = 0;\ndouble ten = 10.0;",
                ["double half = ten / zero;", "int half = 10 / zero;", "int level = int.Parse(\"ten\");", "string end = \"sword\".Substring(9);"],
                0,
                "Dividing a double by zero gives infinity (lesson 1.10.6) and carries on. Integer division by zero throws a DivideByZeroException, Parse throws a FormatException, and Substring throws an ArgumentOutOfRangeException for a start past the end of the text."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.1.c1", "What is an exception, really?", "An object, made from a class whose name ends in Exception, that says what kind of problem stopped a method and, in its message, what went wrong."),
            new RecapCard("4.1.1.c2", "What happens when a method stops with an exception?", "Nothing after that line runs, and each method that called it stops at its call, in turn, until something deals with the exception."),
            new RecapCard("4.1.1.c3", "What is an unhandled exception?", "An exception that nothing deals with, all the way back to the top. The program ends, and Sharpen shows its report."),
            new RecapCard("4.1.1.c4", "What are the two ways to stop an exception crashing a program?", "Check first, so the problem can't happen, as TryParse does; or catch the exception and do something sensible instead."),
        ],
    };

    private static LessonContent TryAndCatch() => new()
    {
        LessonId = "4.1.2",
        Concept = """
            Checking first works when the check is easy. Sometimes it isn't: the step that can fail is deep inside methods you call, or no Try method exists for it, or the check would repeat all the work. So C# gives you a second way: let the code try, and catch the exception if it comes.

            A **try block** is code inside `try { }` that C# watches. A **catch block** comes straight after it and names a kind of exception. If the try block throws that kind, the rest of the try block is skipped and the catch block runs instead. Then the program carries on after them, as if nothing had stopped.

            **Why you'd want it.** A player who types nonsense mustn't end the game. With a catch block, the game says what was wrong and carries on.

            Think of an acrobat's net. If the act goes well, nobody touches the net. If she falls, the net catches her: that act is over, but the show goes on with the next one.

            **The smallest program:**

            ```
            string typed = "twelve";
            try
            {
                int arrows = int.Parse(typed);
                Console.WriteLine($"You buy {arrows} arrows.");
            }
            catch (FormatException)
            {
                Console.WriteLine($"'{typed}' isn't a number.");
            }

            Console.WriteLine("The fletcher waves you off.");
            ```

            ```text
            'twelve' isn't a number.
            The fletcher waves you off.
            ```

            **Piece by piece:**

            - `try` and its braces make the try block. Everything inside is watched.
            - int.Parse can't read `twelve`, so it throws a FormatException. The rest of the try block, the WriteLine about buying, is skipped.
            - `catch (FormatException)` starts the catch block, with the kind of exception it deals with in brackets. It matches, so its block runs.
            - After the catch block, the program carries on with the next line, as normal. Nothing crashed.

            With `typed` set to `"12"`, the try block runs to the end and prints `You buy 12 arrows.`, the catch block is skipped, and the fletcher still waves you off.

            **Caught from further down.** An exception travels back through the calls (lesson 4.1.1) until it reaches a try block that can catch it. So a try block around a call catches what the called method throws, however deep it was:

            ```
            try
            {
                Console.WriteLine($"Level {ReadLevel("ten")}");
            }
            catch (FormatException)
            {
                Console.WriteLine("That level isn't a number.");
            }

            int ReadLevel(string text) => int.Parse(text);
            ```

            **Only the kind it names.** A catch block catches the kind of exception in its brackets, and no other. An IndexOutOfRangeException goes straight past `catch (FormatException)`, exactly as if the try weren't there, and if nothing else catches it, the program still crashes.

            **The rules:**

            1. Write `try`, then braces around the code that can fail.
            2. Straight after, write `catch`, the exception's class in brackets, and braces around what to do instead.
            3. The braces are needed even around a single line.
            4. If the try block throws that kind of exception, the rest of it is skipped and the catch block runs. If it doesn't, the catch block is skipped.
            5. Either way, the program carries on after the catch block.

            **Variables and try.** A variable declared inside the try block lives only there, like any block's (lesson 1.4.4). Do the work that needs it inside the try block. Or declare it before the try, with a starting value, and change it inside.

            **Common mistakes:**

            - A try with nothing after it: **CS1524**, Expected catch or finally.
            - Using a variable declared inside the try block after it: **CS0103**, The name 'arrows' does not exist in the current context.
            - Declaring it before the try without a starting value, setting it only inside, and using it after: **CS0165**, Use of unassigned local variable 'arrows'. The compiler knows the try block might not get that far.
            - Catching the wrong kind. The exception isn't caught, and the program still stops.
            - One try block around the whole program. Keep each try block around the step that can fail, so the catch block knows what went wrong.
            """,
        UnderTheHood = """
            **Looking for a catch.** When an exception is thrown, .NET looks for a catch block that matches it: first around the line that threw, then around the call in the method that called it, and so on back through the call stack. The first one that matches wins. Every method in between stops, and the program carries on after that catch block.

            **What it costs.** A try block costs almost nothing when nothing goes wrong. Throwing and catching an exception is much slower than an if, so exceptions are for problems, not for ordinary choices such as which way the player walks.

            **TryParse or catch?** For text the player types, int.TryParse (lesson 1.4.8) is simpler and quicker, and it's what you should usually reach for. This lesson uses int.Parse so you can watch a catch block at work. Catching is the right tool when there's no easy check: when the exception comes from deep inside other calls, from checked maths, or from something like `new DateOnly(2026, 2, 30)`, which has no Try version.

            **Not for compile errors.** A try block catches exceptions while the program runs. It can't do anything about errors the compiler finds, because a program with errors never starts.
            """,
        Examples =
        [
            new WorkedExample(
                "Twelve arrows, or twelve?",
                """
                string[] orders = ["12", "twelve", "7"];
                int total = 0;

                foreach (string order in orders)
                {
                    try
                    {
                        int arrows = int.Parse(order);
                        total += arrows;
                        Console.WriteLine($"Added {arrows} arrows.");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine($"Skipped '{order}': not a number.");
                    }
                }

                Console.WriteLine($"Total: {total} arrows");
                """,
                """
                This prints:

                ```text
                Added 12 arrows.
                Skipped 'twelve': not a number.
                Added 7 arrows.
                Total: 19 arrows
                ```

                The try block sits inside the loop, so each order gets its own chance. For `"12"`, the try block runs to the end: the arrows are added and the line printed. For `"twelve"`, int.Parse throws, the two lines after it in the try block are skipped, and the catch block prints its line. Then the loop moves on to `"7"` as if nothing had happened.

                Notice that total is declared before the loop, outside the try block, so it's still there for the last line. arrows lives only inside the try block, which is the only place it's needed.

                **Try this:** move the try and catch outside the foreach, so the whole loop is inside the try block. Now `"twelve"` ends the whole loop, and the 7 arrows are never added.
                """),
            new WorkedExample(
                "Caught from further down",
                """
                int[] foes = [3, 8, 5];
                Console.WriteLine(Describe(foes, 1));
                Console.WriteLine(Describe(foes, 4));

                string Describe(int[] rooms, int room)
                {
                    try
                    {
                        return $"Room {room}: {Count(rooms, room)} foes";
                    }
                    catch (IndexOutOfRangeException)
                    {
                        return $"Room {room}: no such room";
                    }
                }

                int Count(int[] rooms, int room) => rooms[room];
                """,
                """
                This prints:

                ```text
                Room 1: 8 foes
                Room 4: no such room
                ```

                Count reads `rooms[room]` with no check. For room 4, that throws an IndexOutOfRangeException inside Count. Count has no try block, so it stops, and the exception travels back to Describe, where the call to Count sits inside a try block. The catch block matches, and Describe gives back the other line instead.

                A catch block can return, like any other code in a method. So Describe always gives back a line, one way or the other.

                **Try this:** change `catch (IndexOutOfRangeException)` to `catch (FormatException)`. Room 1 still works, but room 4 now crashes the program: the catch block doesn't name the right kind, so the exception goes straight past it.
                """),
            new WorkedExample(
                "Asking until it makes sense",
                """
                string[] answers = ["", "lots", "4"];
                int next = 0;
                int potions = 0;
                bool done = false;

                while (!done)
                {
                    string typed = answers[next];
                    next++;
                    try
                    {
                        potions = int.Parse(typed);
                        done = true;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine($"'{typed}' isn't a number. Try again.");
                    }
                }

                Console.WriteLine($"You pack {potions} potions.");
                """,
                """
                This prints:

                ```text
                '' isn't a number. Try again.
                'lots' isn't a number. Try again.
                You pack 4 potions.
                ```

                The answers come from an array here, so the example runs on its own; in a game they'd come from Console.ReadLine. potions and done are declared before the loop with starting values, so the lines after the try block can use them.

                When int.Parse throws, `done = true;` is skipped, so the loop goes round again. Only an answer that parses reaches that line and ends the loop. An empty line is just more text int.Parse can't read.

                **Try this:** swap the order of the two lines in the try block, so `done = true;` comes first. Now the loop ends after the first answer, even though it wasn't a number, and potions stays 0.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                try
                {
                    Console.WriteLine("A");
                    Console.WriteLine(int.Parse("ten"));
                    Console.WriteLine("B");
                }
                catch (FormatException)
                {
                    Console.WriteLine("C");
                }

                Console.WriteLine("D");
                """,
                "What does this print?",
                ["A, C, D", "A, B, C, D", "A, C", "C, D"],
                0,
                "A prints. int.Parse throws, so the rest of the try block, including B, is skipped. The catch block prints C, and then the program carries on after it and prints D."),
            new PredictQuestion(
                """
                try
                {
                    int[] gold = [5, 10];
                    Console.WriteLine(gold[2]);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Not a number.");
                }

                Console.WriteLine("Done.");
                """,
                "What happens?",
                ["It stops with an IndexOutOfRangeException and prints nothing", "It prints Not a number. and Done.", "It prints Done.", "It prints 0 and Done."],
                0,
                "gold[2] throws an IndexOutOfRangeException. The only catch block deals with FormatException, so it doesn't match, and the exception goes straight past it. Nothing else catches it, so the program crashes before printing anything."),
            new PredictQuestion(
                """
                try
                {
                    Console.WriteLine(int.Parse("7") * 2);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Oops");
                }

                Console.WriteLine("End");
                """,
                "What does this print?",
                ["14, then End", "14, Oops, then End", "Oops, then End", "End"],
                0,
                "\"7\" parses, so nothing is thrown: the try block runs to the end and prints 14, and the catch block is skipped. The program carries on and prints End."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first catch",
                Prompt = """
                    Write a program that starts with `string typed = "seven";`. In a try block, parse it with int.Parse and print `You buy N apples.`. Catch the FormatException and print the text in quotes and `isn't a whole number.` instead. After the catch block, print `Back to the market.`

                    ```text
                    'seven' isn't a whole number.
                    Back to the market.
                    ```
                    """,
                ExpectedOutput = "'seven' isn't a whole number.\nBack to the market.",
                MustContain = ["try", "catch (FormatException)", "int.Parse("],
                MustNotContain = ["TryParse"],
                Hint = "Copy the shape of the smallest program: try and braces, then catch (FormatException) and braces. The last line goes after both blocks, so it runs either way.",
                Solution = """
                    string typed = "seven";
                    try
                    {
                        int count = int.Parse(typed);
                        Console.WriteLine($"You buy {count} apples.");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine($"'{typed}' isn't a whole number.");
                    }

                    Console.WriteLine("Back to the market.");
                    """,
            },
            new Exercise
            {
                Id = "4.1.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The auction",
                Prompt = """
                    This prints two bids, then stops with `FormatException: The input string 'forty' was not in a correct format.` Keep int.Parse, and add a try and catch inside the loop, so a bad bid is skipped and the auction carries on:

                    ```text
                    A bid of 30 gold.
                    A bid of 35 gold.
                    'forty' isn't a bid.
                    A bid of 50 gold.
                    The auction ends.
                    ```
                    """,
                StarterCode = """
                    string[] bids = ["30", "35", "forty", "50"];
                    foreach (string bid in bids)
                    {
                        int gold = int.Parse(bid);
                        Console.WriteLine($"A bid of {gold} gold.");
                    }

                    Console.WriteLine("The auction ends.");
                    """,
                ExpectedOutput = "A bid of 30 gold.\nA bid of 35 gold.\n'forty' isn't a bid.\nA bid of 50 gold.\nThe auction ends.",
                MustContain = ["catch (FormatException)", "int.Parse("],
                MustNotContain = ["TryParse"],
                Hint = "The try block goes inside the foreach, around the two lines that parse and print. Then each bid gets its own chance.",
                Solution = """
                    string[] bids = ["30", "35", "forty", "50"];
                    foreach (string bid in bids)
                    {
                        try
                        {
                            int gold = int.Parse(bid);
                            Console.WriteLine($"A bid of {gold} gold.");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"'{bid}' isn't a bid.");
                        }
                    }

                    Console.WriteLine("The auction ends.");
                    """,
            },
            new Exercise
            {
                Id = "4.1.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Too much gold to count",
                Prompt = """
                    The royal jeweller sells crowns at 600,000,000 gold each, kept in `const int CrownPrice = 600_000_000;`. An int can't hold more than 2,147,483,647, and checked maths (lesson 1.10.7) throws an OverflowException instead of giving a wrong answer. There's no Try version of checked, so catching is the way.

                    Loop over `int[] counts = [2, 5];`. In a try block, work out `checked(CrownPrice * count)` and print it with `:N0`. Catch the OverflowException and print the other line:

                    ```text
                    2 crowns: 1,200,000,000 gold
                    5 crowns: too much gold to count
                    ```
                    """,
                ExpectedOutput = "2 crowns: 1,200,000,000 gold\n5 crowns: too much gold to count",
                MustContain = ["checked(", "catch (OverflowException)"],
                MustNotContain = ["1,200,000,000"],
                Hint = "The try and catch go inside the foreach. {cost:N0} puts the commas in. 5 × 600,000,000 is 3,000,000,000, too big for an int, so checked throws.",
                Solution = """
                    const int CrownPrice = 600_000_000;
                    int[] counts = [2, 5];

                    foreach (int count in counts)
                    {
                        try
                        {
                            int cost = checked(CrownPrice * count);
                            Console.WriteLine($"{count} crowns: {cost:N0} gold");
                        }
                        catch (OverflowException)
                        {
                            Console.WriteLine($"{count} crowns: too much gold to count");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.2.e4",
                Tier = ExerciseTier.Core,
                Title = "No such day",
                Prompt = """
                    February 2026 has 28 days, so this prints two festival dates, then stops with an ArgumentOutOfRangeException from `new DateOnly(2026, 2, 30)`. A DateOnly has no Try version for making one from numbers, so catch the ArgumentOutOfRangeException inside the loop, and print:

                    ```text
                    Festival on 2026-02-14
                    Festival on 2026-02-28
                    February 2026 has no day 30.
                    ```
                    """,
                StarterCode = """
                    int[] days = [14, 28, 30];
                    foreach (int day in days)
                    {
                        DateOnly festival = new DateOnly(2026, 2, day);
                        Console.WriteLine($"Festival on {festival:yyyy-MM-dd}");
                    }
                    """,
                ExpectedOutput = "Festival on 2026-02-14\nFestival on 2026-02-28\nFebruary 2026 has no day 30.",
                MustContain = ["catch (ArgumentOutOfRangeException)"],
                Hint = "Wrap the two lines in the loop in a try block, and add catch (ArgumentOutOfRangeException) with the new line.",
                Solution = """
                    int[] days = [14, 28, 30];
                    foreach (int day in days)
                    {
                        try
                        {
                            DateOnly festival = new DateOnly(2026, 2, day);
                            Console.WriteLine($"Festival on {festival:yyyy-MM-dd}");
                        }
                        catch (ArgumentOutOfRangeException)
                        {
                            Console.WriteLine($"February 2026 has no day {day}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: skip the bad ones",
                Prompt = """
                    Without looking back, write a program that loops over `string[] typed = ["3", "three", "", "5"];` and adds up the numbers. Parse each with int.Parse in a try block. When one isn't a number, catch the FormatException and print `Skipped 'TEXT'.`. At the end, print the total:

                    ```text
                    Skipped 'three'.
                    Skipped ''.
                    Total: 8
                    ```
                    """,
                ExpectedOutput = "Skipped 'three'.\nSkipped ''.\nTotal: 8",
                MustContain = ["try", "catch (FormatException)", "int.Parse("],
                MustNotContain = ["TryParse", "Total: 8"],
                Hint = "The total is declared before the loop with 0, so it's still there after it. Inside the loop, the try block parses and adds; the catch block prints the skip.",
                Solution = """
                    string[] typed = ["3", "three", "", "5"];
                    int total = 0;

                    foreach (string text in typed)
                    {
                        try
                        {
                            total += int.Parse(text);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"Skipped '{text}'.");
                        }
                    }

                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new Exercise
            {
                Id = "4.1.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A catch further up",
                Prompt = """
                    Write a program with a price list, `Dictionary<string, int> prices` holding torch 2 and rope 3, and two methods:

                    - `int Price(string item)`, which reads `prices[item]` with no check at all;
                    - `string Quote(string item)`, which calls Price inside a try block and gives back `A ITEM costs N gold.`, or, when Price throws a KeyNotFoundException, catches it and gives back `No price for ITEM.`

                    Print the quotes for a torch and a saddle:

                    ```text
                    A torch costs 2 gold.
                    No price for saddle.
                    ```
                    """,
                ExpectedOutput = "A torch costs 2 gold.\nNo price for saddle.",
                MustContain = ["int Price(string item)", "string Quote(string item)", "catch (KeyNotFoundException)"],
                MustNotContain = ["TryGetValue", "ContainsKey"],
                Hint = "Price can be one line with =>. In Quote, both the try block and the catch block return a string. The exception thrown in Price travels back to the try block in Quote.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["torch"] = 2,
                        ["rope"] = 3,
                    };

                    Console.WriteLine(Quote("torch"));
                    Console.WriteLine(Quote("saddle"));

                    string Quote(string item)
                    {
                        try
                        {
                            return $"A {item} costs {Price(item)} gold.";
                        }
                        catch (KeyNotFoundException)
                        {
                            return $"No price for {item}.";
                        }
                    }

                    int Price(string item) => prices[item];
                    """,
            },
            new Exercise
            {
                Id = "4.1.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hours that outlive the try",
                Prompt = """
                    This doesn't compile: **CS0103**, The name 'hours' does not exist in the current context. hours is declared inside the try block, so it's gone by the last line. Declare it before the try instead, with a starting value of 8, and only change it inside. It should print:

                    ```text
                    Not a number. Resting the night.
                    You rest for 8 hours.
                    ```
                    """,
                StarterCode = """
                    string typed = "six";
                    try
                    {
                        int hours = int.Parse(typed);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Not a number. Resting the night.");
                    }

                    Console.WriteLine($"You rest for {hours} hours.");
                    """,
                ExpectedOutput = "Not a number. Resting the night.\nYou rest for 8 hours.",
                MustContain = ["int hours = 8;", "catch (FormatException)"],
                Hint = "Move the declaration up: int hours = 8; before try. Inside the try block, hours = int.Parse(typed); changes it without declaring it again.",
                Solution = """
                    string typed = "six";
                    int hours = 8;
                    try
                    {
                        hours = int.Parse(typed);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Not a number. Resting the night.");
                    }

                    Console.WriteLine($"You rest for {hours} hours.");
                    """,
            },
            new Exercise
            {
                Id = "4.1.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Packing for the dungeon",
                Prompt = """
                    Write a method `int AskCount(string thing)` that prints `How many THING?` and keeps reading answers until one is a whole number, which it gives back. Read with `Console.ReadLine() ?? "0"`, parse with int.Parse inside a try block, and when that throws, catch the FormatException and print the text in quotes, `isn't a whole number.` and the question again.

                    Ask for potions, torches and rations, in that order. A potion and a ration weigh 1, and a torch weighs 2. Print what's packed and its weight. The check types `two`, `2`, an empty line, `3` and `1`:

                    ```text
                    How many potions?
                    'two' isn't a whole number. How many potions?
                    How many torches?
                    '' isn't a whole number. How many torches?
                    How many rations?
                    Potions: 2, torches: 3, rations: 1. Weight: 9.
                    ```
                    """,
                ExpectedOutput = "How many potions?\n'two' isn't a whole number. How many potions?\nHow many torches?\n'' isn't a whole number. How many torches?\nHow many rations?\nPotions: 2, torches: 3, rations: 1. Weight: 9.",
                Input = ["two", "2", "", "3", "1"],
                MustContain = ["int AskCount(string thing)", "catch (FormatException)", "int.Parse("],
                MustNotContain = ["TryParse"],
                Hint = "Inside AskCount, a while (true) loop reads an answer and tries `return int.Parse(typed);`. When it works, the return leaves the loop and the method. When it throws, the catch block prints its line and the loop goes round again.",
                Solution = """
                    int potions = AskCount("potions");
                    int torches = AskCount("torches");
                    int rations = AskCount("rations");
                    int weight = potions + torches * 2 + rations;
                    Console.WriteLine($"Potions: {potions}, torches: {torches}, rations: {rations}. Weight: {weight}.");

                    int AskCount(string thing)
                    {
                        Console.WriteLine($"How many {thing}?");
                        while (true)
                        {
                            string typed = Console.ReadLine() ?? "0";
                            try
                            {
                                return int.Parse(typed);
                            }
                            catch (FormatException)
                            {
                                Console.WriteLine($"'{typed}' isn't a whole number. How many {thing}?");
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
                Id = "4.1.2.d1",
                Prompt = """
                    This doesn't compile: **CS0165**, Use of unassigned local variable 'arrows'. The compiler knows int.Parse might throw before arrows gets a value, and then the last line would read nothing. Give arrows a starting value of 0, so it prints:

                    ```text
                    12 arrows in the quiver.
                    ```
                    """,
                BrokenCode = """
                    string typed = "12";
                    int arrows;
                    try
                    {
                        arrows = int.Parse(typed);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Not a number.");
                    }

                    Console.WriteLine($"{arrows} arrows in the quiver.");
                    """,
                ExpectedOutput = "12 arrows in the quiver.",
                Hint = "int arrows = 0; gives it a value on every path, whether the try block finishes or not.",
                Solution = """
                    string typed = "12";
                    int arrows = 0;
                    try
                    {
                        arrows = int.Parse(typed);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Not a number.");
                    }

                    Console.WriteLine($"{arrows} arrows in the quiver.");
                    """,
            },
            new DebugDrill
            {
                Id = "4.1.2.d2",
                Prompt = """
                    This should print `There's no third quiver.`, but it crashes with `IndexOutOfRangeException: Index was outside the bounds of the array.` The try block is in the right place. Look at what the catch block catches.
                    """,
                BrokenCode = """
                    int[] quivers = [12, 8];
                    try
                    {
                        Console.WriteLine(quivers[2]);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("There's no third quiver.");
                    }
                    """,
                ExpectedOutput = "There's no third quiver.",
                Hint = "A catch block only catches the kind it names. Which kind does reading past the end of an array throw?",
                Solution = """
                    int[] quivers = [12, 8];
                    try
                    {
                        Console.WriteLine(quivers[2]);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        Console.WriteLine("There's no third quiver.");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A line in a try block throws, and the catch block matches. What happens to the lines after it in the try block?",
                null,
                ["They're skipped; the catch block runs instead", "They run after the catch block", "They run before the catch block", "The program stops"],
                0,
                "Once a line throws, the rest of the try block is skipped. The catch block runs, and then the program carries on after the catch block."),
            new QuizQuestion(
                "When does a catch block run?",
                null,
                ["Only when its try block throws the kind of exception it names", "Always, after the try block", "Whenever any exception is thrown anywhere in the program", "Only when the try block finishes without a problem"],
                0,
                "A catch block is skipped when nothing is thrown, and an exception of another kind goes straight past it. It runs only for the kind in its brackets."),
            new QuizQuestion(
                "What does the compiler say about this?",
                "try\n{\n    Console.WriteLine(int.Parse(\"5\"));\n}\n\nConsole.WriteLine(\"Done\");",
                ["CS1524, Expected catch or finally", "Nothing: it prints 5 and Done", "CS0165, Use of unassigned local variable", "CS0103, The name 'try' does not exist in the current context"],
                0,
                "A try block on its own isn't allowed: something must come straight after it. Lesson 4.1.4 shows the other thing that can follow, finally."),
            new QuizQuestion(
                "ReadLevel calls int.Parse, and has no try block. The call to ReadLevel is inside a try block with catch (FormatException). What happens when int.Parse throws?",
                null,
                ["ReadLevel stops, and the catch block around the call catches the exception", "The program crashes, because the try block isn't in ReadLevel", "ReadLevel gives back 0", "The catch block runs, and then ReadLevel carries on"],
                0,
                "The exception travels back through the calls until it reaches a try block that can catch it. ReadLevel stops for good; the catch block around the call runs, and the program carries on after it."),
            new QuizQuestion(
                "Why keep a try block around just the step that can fail?",
                null,
                ["So the catch block knows what went wrong, and the rest of the work isn't skipped with it", "Because a try block can only hold one line", "Because big try blocks are slower to compile", "So that the compiler can check the exception's type"],
                0,
                "Everything after the failing line in a try block is skipped. A small try block skips only the step that failed, and its catch block can say exactly what that was."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.2.c1", "What is a try block?", "Code inside try { } that C# watches. If it throws an exception a catch block names, the rest of it is skipped and that catch block runs."),
            new RecapCard("4.1.2.c2", "What is a catch block?", "Code after a try block, written catch (SomeException) { }, that runs when the try block throws that kind of exception, so the program can carry on."),
            new RecapCard("4.1.2.c3", "Where does the program carry on after a catch block?", "With the line after the catch block, as if nothing had stopped. The rest of the try block stays skipped."),
            new RecapCard("4.1.2.c4", "Can a try block catch an exception thrown inside a method it calls?", "Yes. The exception travels back through the calls until it reaches a try block whose catch block matches."),
        ],
    };

    private static LessonContent CatchingTheExceptionYouExpect() => new()
    {
        LessonId = "4.1.3",
        Concept = """
            One try block can fail in more than one way. int.Parse throws a FormatException for `twelve`, and an OverflowException for `99999999999`, a whole number too big for an int. Those are different problems, and the player deserves a different message for each. So a try block can have several catch blocks, one for each kind of exception you expect, and a catch block can look inside the exception it caught.

            **Why you'd want it.** "That's not a number" is the wrong thing to say to someone who typed a number that's too big. Naming each exception you expect lets you say exactly what went wrong, and lets the ones you didn't expect stand out.

            Think of the gate guards at a town. One deals with travellers without papers, another with merchants carrying weapons. Each knows what to do about one problem. What none of them expects, a dragon at the gate, goes straight to the captain.

            **Several catch blocks:**

            ```
            string[] typed = ["12", "twelve", "99999999999"];
            foreach (string text in typed)
            {
                try
                {
                    int arrows = int.Parse(text);
                    Console.WriteLine($"{arrows} arrows");
                }
                catch (FormatException)
                {
                    Console.WriteLine($"'{text}' isn't a number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine($"{text} is far too many arrows.");
                }
            }
            ```

            ```text
            12 arrows
            'twelve' isn't a number.
            99999999999 is far too many arrows.
            ```

            C# checks the catch blocks from the top down, and runs the first one that matches. Only one ever runs.

            **Looking inside.** Put a name after the class in the brackets, and the catch block gets the exception object itself:

            ```
            try
            {
                Console.WriteLine(int.Parse("ten"));
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Problem: {ex.Message}");
            }
            ```

            ```text
            Problem: The input string 'ten' was not in a correct format.
            ```

            - `ex` is a variable, like a parameter, that holds the exception. `ex`, short for exception, is the usual name.
            - `ex.Message` is its message: the text after the colon in a crash report.
            - `ex.GetType().Name` (lesson 2.8.9) is its class's name, such as `FormatException`.

            Leave the name out when the block doesn't use it, as in the first program. A name that's never used gets warning **CS0168**, The variable 'ex' is declared but never used.

            **The catch-all.** Every exception's class comes from one class, Exception (lesson 4.1.5 shows the family), so `catch (Exception ex)` catches everything. That's a **catch-all**. It sounds safe, but it catches the exceptions you didn't expect too, including the ones that mean your program has a bug, such as a NullReferenceException. A catch-all that prints "That isn't a number" for a bug is lying, and the bug hides behind the lie.

            So a catch-all belongs only at the edge of a program: around a whole command in a game's loop, say, so that one broken command can't end the game. There, it should say honestly that something unexpected happened, and what. Inside your code, catch the exceptions you expect, by name. You'll also meet `catch` on its own, with no brackets, in older code. It's a catch-all too, without a variable.

            **The rules:**

            1. Give each exception you expect its own catch block, with the message that fits.
            2. Catch blocks are checked from the top; the first match runs, and only that one.
            3. Name the exception, `catch (FormatException ex)`, when the block needs its Message or type.
            4. A catch-all goes last, and only at the edge of the program.
            5. Keep the try block around the lines that can throw what you catch.

            **Common mistakes:**

            - A catch-all above another catch block. It would catch everything first, so the block below could never run, and C# refuses: **CS0160**, A previous catch clause already catches all exceptions of this or of a super type.
            - A catch-all deep inside the code, saying something that's only true for one kind of exception.
            - Naming the exception and not using it: warning **CS0168**.
            - Putting a message in the catch block that guesses. If you can't say what went wrong, you've caught too much.
            """,
        UnderTheHood = """
            **Super type.** The words in CS0160 come from lesson 2.8: a "super type" is a base class. Exception is the base class of every exception, so `catch (Exception)` above another catch block leaves that block nothing to catch. The next lessons show the whole family, and how the same rule applies inside it.

            **Messages are for people.** An exception's Message is written for a programmer to read, in English. Use it to show what went wrong, but never write code that makes decisions by comparing its text: a different .NET version, or a different language, can word it differently. Decide by the exception's class.

            **Why the edge?** A catch-all at the edge is the last line of defence: whatever went wrong in one command, the game can say so and carry on with the next. Deep inside, the same catch-all would quietly hide a bug, and the program would carry on with wrong values. Lesson 4.2.7 builds one handler for a whole program.

            **ex is just a name.** Like any variable, it can be called anything, and it only exists inside its catch block. Two catch blocks can each have their own `ex`, because each lives in its own block.
            """,
        Examples =
        [
            new WorkedExample(
                "One Parse, two problems",
                """
                string[] typed = ["12", "twelve", "99999999999"];
                foreach (string text in typed)
                {
                    try
                    {
                        int arrows = int.Parse(text);
                        Console.WriteLine($"{arrows} arrows");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine($"'{text}' isn't a number.");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine($"{text} is far too many arrows.");
                    }
                }
                """,
                """
                This prints:

                ```text
                12 arrows
                'twelve' isn't a number.
                99999999999 is far too many arrows.
                ```

                The program from the Concept. For `"12"`, nothing is thrown, so neither catch block runs. For `"twelve"`, int.Parse throws a FormatException: C# checks the first catch block, it matches, and that block runs. For `"99999999999"`, int.Parse throws an OverflowException: the first catch block doesn't match, so C# checks the second, which does.

                Each message is true for its problem. Neither block needs the exception's details, so neither names it.

                **Try this:** add `"-5"` to the array. It's a whole number that fits, so it prints `-5 arrows`. Catching it isn't the job of a catch block: if negative arrows are wrong, that's a check with an if.
                """),
            new WorkedExample(
                "A catch-all at the edge",
                """
                string[] commands = ["gold 50", "gold fifty", "gold"];
                foreach (string command in commands)
                {
                    try
                    {
                        string[] words = command.Split(' ');
                        int amount = int.Parse(words[1]);
                        Console.WriteLine($"You find {amount} gold.");
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine($"Bad number: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Something unexpected: {ex.GetType().Name}");
                    }
                }
                """,
                """
                This prints:

                ```text
                You find 50 gold.
                Bad number: The input string 'fifty' was not in a correct format.
                Something unexpected: IndexOutOfRangeException
                ```

                The loop is the edge of this little program: one try block around each whole command. `gold fifty` throws the FormatException that was expected, and its catch block shows the exception's Message.

                `gold` is one word, so `words[1]` throws an IndexOutOfRangeException. Nobody planned for that, and the catch-all, last in the list, caught it. It didn't pretend to know what went wrong: it named the exception, so the problem is easy to see. The loop carried on, but the program still has a bug to fix, with a check of `words.Length` before reading words[1].

                **Try this:** move the catch-all above the FormatException block. The program no longer compiles: CS0160, because the block below it could never run.
                """),
            new WorkedExample(
                "A catch-all that lies",
                """
                List<string> party = ["Ayla", "Bram"];
                string[] picks = ["1", "one", "5"];

                foreach (string pick in picks)
                {
                    try
                    {
                        int number = int.Parse(pick);
                        Console.WriteLine($"You pick {party[number]}.");
                    }
                    catch (Exception)
                    {
                        Console.WriteLine($"'{pick}' isn't a number.");
                    }
                }
                """,
                """
                This prints:

                ```text
                You pick Bram.
                'one' isn't a number.
                '5' isn't a number.
                ```

                The last line is wrong: 5 is a number. The real problem is that there's no hero 5, so `party[number]` threw an ArgumentOutOfRangeException, the List's version of a bad index. The catch-all caught it, along with the FormatException it was written for, and told the same story for both.

                Change `catch (Exception)` to `catch (FormatException)`, and the problem shows itself: the program crashes with the real exception, which tells you a check of `party.Count` is missing. A crash that names the problem is more use than a message that hides it.

                **Try this:** make that change, then add the check: an if that prints `There's no hero 5.` when number isn't less than party.Count.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                try
                {
                    Console.WriteLine(int.Parse("99999999999"));
                }
                catch (FormatException)
                {
                    Console.WriteLine("Not a number");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Too big");
                }
                catch (Exception)
                {
                    Console.WriteLine("Something else");
                }
                """,
                "What does this print?",
                ["Too big", "Too big, then Something else", "Not a number", "Something else"],
                0,
                "int.Parse throws an OverflowException. The first catch block doesn't match, the second does, so it runs. Only one catch block ever runs, so the catch-all below is skipped."),
            new PredictQuestion(
                """
                try
                {
                    Console.WriteLine(int.Parse("ten"));
                }
                catch (Exception)
                {
                    Console.WriteLine("Something went wrong.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Not a number.");
                }
                """,
                "What happens?",
                ["It doesn't compile: CS0160, because the catch-all comes first", "It prints Something went wrong.", "It prints Not a number.", "It prints both lines"],
                0,
                "A catch-all above another catch block would catch everything first, so the FormatException block could never run. C# refuses to compile a catch block that can never run."),
            new PredictQuestion(
                """
                try
                {
                    Console.WriteLine(int.Parse(""));
                }
                catch (FormatException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                """,
                "What does this print?",
                ["The input string '' was not in a correct format.", "FormatException", "FormatException: The input string '' was not in a correct format.", "Nothing: an empty string parses as 0"],
                0,
                "Message is just the message, the part after the colon in a crash report. The class's name would need ex.GetType().Name. Empty text isn't a number, so int.Parse throws."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Two ways to fail",
                Prompt = """
                    Write a program that loops over `string[] purses = ["40", "forty", "4000000000"];` and parses each with int.Parse. Give the try block two catch blocks, one for each problem, so it prints:

                    ```text
                    40 gold
                    'forty' isn't a number.
                    4000000000 won't fit in a purse.
                    ```
                    """,
                ExpectedOutput = "40 gold\n'forty' isn't a number.\n4000000000 won't fit in a purse.",
                MustContain = ["catch (FormatException)", "catch (OverflowException)"],
                MustNotContain = ["TryParse"],
                Hint = "Copy the shape of the first example: a try block inside the foreach, then catch (FormatException) and catch (OverflowException), each with its own line.",
                Solution = """
                    string[] purses = ["40", "forty", "4000000000"];
                    foreach (string purse in purses)
                    {
                        try
                        {
                            int gold = int.Parse(purse);
                            Console.WriteLine($"{gold} gold");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"'{purse}' isn't a number.");
                        }
                        catch (OverflowException)
                        {
                            Console.WriteLine($"{purse} won't fit in a purse.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.3.e2",
                Tier = ExerciseTier.Core,
                Title = "What the exception says",
                Prompt = """
                    Write a program that tries `int.Parse("lots")`, catches the FormatException with a name, and prints `Couldn't read it:` and the exception's Message:

                    ```text
                    Couldn't read it: The input string 'lots' was not in a correct format.
                    ```
                    """,
                ExpectedOutput = "Couldn't read it: The input string 'lots' was not in a correct format.",
                MustContain = ["catch (FormatException ex)", "ex.Message"],
                MustNotContain = ["correct format"],
                Hint = "catch (FormatException ex) gives the catch block the exception, and ex.Message is its message. Put it inside $\"...\" after the words.",
                Solution = """
                    try
                    {
                        Console.WriteLine(int.Parse("lots"));
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine($"Couldn't read it: {ex.Message}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The lying catch",
                Prompt = """
                    This catch-all says every problem is a word that isn't a number, but `7` is a number: the party just has no hero 7. Catch only the FormatException, and check the number against the party's Count before reading the list, so it prints:

                    ```text
                    You pick Cole.
                    'two' isn't a number.
                    There's no hero 7.
                    ```
                    """,
                StarterCode = """
                    List<string> party = ["Ayla", "Bram", "Cole"];
                    string[] picks = ["2", "two", "7"];

                    foreach (string pick in picks)
                    {
                        try
                        {
                            int number = int.Parse(pick);
                            Console.WriteLine($"You pick {party[number]}.");
                        }
                        catch (Exception)
                        {
                            Console.WriteLine($"'{pick}' isn't a number.");
                        }
                    }
                    """,
                ExpectedOutput = "You pick Cole.\n'two' isn't a number.\nThere's no hero 7.",
                MustContain = ["catch (FormatException)", ".Count"],
                MustNotContain = ["catch (Exception)"],
                Hint = "Inside the try block, after the parse, an if decides: when number is less than party.Count, pick the hero; otherwise print the other line. Then the catch block only has the FormatException left to deal with.",
                Solution = """
                    List<string> party = ["Ayla", "Bram", "Cole"];
                    string[] picks = ["2", "two", "7"];

                    foreach (string pick in picks)
                    {
                        try
                        {
                            int number = int.Parse(pick);
                            if (number >= 0 && number < party.Count)
                            {
                                Console.WriteLine($"You pick {party[number]}.");
                            }
                            else
                            {
                                Console.WriteLine($"There's no hero {number}.");
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"'{pick}' isn't a number.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Put the catch-all last",
                Prompt = """
                    This doesn't compile: **CS0160**, A previous catch clause already catches all exceptions of this or of a super type. Put the catch blocks in the right order, so it prints:

                    ```text
                    You rest for 6 hours.
                    Rest for how many hours?
                    Unexpected: IndexOutOfRangeException
                    ```
                    """,
                StarterCode = """
                    string[] lines = ["rest 6", "rest six", "rest"];
                    foreach (string line in lines)
                    {
                        try
                        {
                            string[] words = line.Split(' ');
                            int hours = int.Parse(words[1]);
                            Console.WriteLine($"You rest for {hours} hours.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Unexpected: {ex.GetType().Name}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Rest for how many hours?");
                        }
                    }
                    """,
                ExpectedOutput = "You rest for 6 hours.\nRest for how many hours?\nUnexpected: IndexOutOfRangeException",
                MustContain = ["catch (Exception ex)", "catch (FormatException)"],
                Hint = "C# checks catch blocks from the top. The one that catches everything must come after the one that catches only FormatException.",
                Solution = """
                    string[] lines = ["rest 6", "rest six", "rest"];
                    foreach (string line in lines)
                    {
                        try
                        {
                            string[] words = line.Split(' ');
                            int hours = int.Parse(words[1]);
                            Console.WriteLine($"You rest for {hours} hours.");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Rest for how many hours?");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Unexpected: {ex.GetType().Name}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: name it and read it",
                Prompt = """
                    Without looking back, write a program that loops over `string[] amounts = ["7", "seven", "77777777777"];` and prints each parsed with int.Parse. Give it two catch blocks that each name the exception and print its Message, after `Not a number:` for a FormatException and `Too big:` for an OverflowException:

                    ```text
                    7
                    Not a number: The input string 'seven' was not in a correct format.
                    Too big: Value was either too large or too small for an Int32.
                    ```
                    """,
                ExpectedOutput = "7\nNot a number: The input string 'seven' was not in a correct format.\nToo big: Value was either too large or too small for an Int32.",
                MustContain = ["catch (FormatException ex)", "catch (OverflowException ex)", ".Message"],
                MustNotContain = ["correct format", "too large"],
                Hint = "Each catch block has its own ex, which only lives inside that block. $\"Too big: {ex.Message}\" puts the message after the words.",
                Solution = """
                    string[] amounts = ["7", "seven", "77777777777"];
                    foreach (string amount in amounts)
                    {
                        try
                        {
                            Console.WriteLine(int.Parse(amount));
                        }
                        catch (FormatException ex)
                        {
                            Console.WriteLine($"Not a number: {ex.Message}");
                        }
                        catch (OverflowException ex)
                        {
                            Console.WriteLine($"Too big: {ex.Message}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The journal reader",
                Prompt = """
                    Write a method `string ReadPage(string[] pages, string command)` that takes a command such as `read 3`, splits it, parses the page number with int.Parse and gives back `pages[page - 1]`, with no checks at all.

                    The journal is `["Day 1: We set out.", "Day 2: Rain all day.", "Day 3: The ring was taken north."]`. Loop over the commands `read 3`, `read three` and `read 9`, printing what ReadPage gives back, inside a try block with two catch blocks:

                    - the FormatException you expect, which prints `Read which page? Try read 2.`;
                    - a catch-all at the edge, last, which prints `Something went wrong:`, the exception's class name, a colon and its Message.

                    ```text
                    Day 3: The ring was taken north.
                    Read which page? Try read 2.
                    Something went wrong: IndexOutOfRangeException: Index was outside the bounds of the array.
                    ```
                    """,
                ExpectedOutput = "Day 3: The ring was taken north.\nRead which page? Try read 2.\nSomething went wrong: IndexOutOfRangeException: Index was outside the bounds of the array.",
                MustContain = ["string ReadPage(string[] pages, string command)", "catch (FormatException)", "catch (Exception ex)", "ex.GetType().Name", "ex.Message"],
                MustNotContain = ["bounds of the array"],
                Hint = "ReadPage is three lines: split, parse words[1], and return pages[page - 1]. Page 9 is past the end, and the catch-all names what went wrong.",
                Solution = """
                    string[] journal = ["Day 1: We set out.", "Day 2: Rain all day.", "Day 3: The ring was taken north."];
                    string[] commands = ["read 3", "read three", "read 9"];

                    foreach (string command in commands)
                    {
                        try
                        {
                            Console.WriteLine(ReadPage(journal, command));
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Read which page? Try read 2.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Something went wrong: {ex.GetType().Name}: {ex.Message}");
                        }
                    }

                    string ReadPage(string[] pages, string command)
                    {
                        string[] words = command.Split(' ');
                        int page = int.Parse(words[1]);
                        return pages[page - 1];
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A smaller try block",
                Prompt = """
                    The try block here is around the whole loop, so the first bad stat ends the adding, and 9 is never counted. Move the try block inside the loop, around the line that can fail, so each stat gets its own chance, and print:

                    ```text
                    Running total: 12
                    Skipped 'x'.
                    Running total: 21
                    Total: 21
                    ```
                    """,
                StarterCode = """
                    string[] stats = ["12", "x", "9"];
                    int total = 0;
                    try
                    {
                        foreach (string stat in stats)
                        {
                            total += int.Parse(stat);
                            Console.WriteLine($"Running total: {total}");
                        }
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("A stat wasn't a number.");
                    }

                    Console.WriteLine($"Total: {total}");
                    """,
                ExpectedOutput = "Running total: 12\nSkipped 'x'.\nRunning total: 21\nTotal: 21",
                MustContain = ["catch (FormatException)"],
                Hint = "The foreach goes on the outside, and the try and catch inside it. The catch block needs the stat for its message, and inside the loop it has it.",
                Solution = """
                    string[] stats = ["12", "x", "9"];
                    int total = 0;
                    foreach (string stat in stats)
                    {
                        try
                        {
                            total += int.Parse(stat);
                            Console.WriteLine($"Running total: {total}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"Skipped '{stat}'.");
                        }
                    }

                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new Exercise
            {
                Id = "4.1.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The vault",
                Prompt = """
                    Write a vault that takes deposits and never crashes. It starts empty, with `int vault = 0;`. In a loop, write `> ` with Console.Write, and read a line with `Console.ReadLine() ?? "done"`:

                    1. `done` ends the loop.
                    2. Anything that isn't `deposit` and one more word prints `Type deposit and an amount, such as deposit 50.` Check this with an if, before any parsing.
                    3. Otherwise, in a try block, parse the amount with int.Parse, add it with `checked(vault + amount)`, and print `The vault holds N gold.` with `:N0`.
                    4. Catch a FormatException with the text in quotes and `isn't a number.`
                    5. Catch an OverflowException, from a number too big to parse or a total too big for an int, with `The vault can't hold that much.`
                    6. Last, a catch-all at the edge prints `Something unexpected went wrong:` and the exception's class name.

                    After the loop, print `The vault is locked with N gold inside.` The check types `deposit 500`, `deposit lots`, `deposit 2000000000`, `deposit 2000000000`, `deposit 99999999999`, `deposit` and `done`:

                    ```text
                    > The vault holds 500 gold.
                    > 'lots' isn't a number.
                    > The vault holds 2,000,000,500 gold.
                    > The vault can't hold that much.
                    > The vault can't hold that much.
                    > Type deposit and an amount, such as deposit 50.
                    > The vault is locked with 2,000,000,500 gold inside.
                    ```
                    """,
                ExpectedOutput = "> The vault holds 500 gold.\n> 'lots' isn't a number.\n> The vault holds 2,000,000,500 gold.\n> The vault can't hold that much.\n> The vault can't hold that much.\n> Type deposit and an amount, such as deposit 50.\n> The vault is locked with 2,000,000,500 gold inside.",
                Input = ["deposit 500", "deposit lots", "deposit 2000000000", "deposit 2000000000", "deposit 99999999999", "deposit", "done"],
                MustContain = ["catch (FormatException)", "catch (OverflowException)", "catch (Exception ex)", "checked("],
                MustNotContain = ["TryParse"],
                Hint = "The word check is an if with continue, before the try. When checked throws, the line that would change vault never finishes, so vault keeps its old value. The catch-all goes last.",
                Solution = """
                    int vault = 0;

                    while (true)
                    {
                        Console.Write("> ");
                        string line = Console.ReadLine() ?? "done";
                        if (line == "done")
                        {
                            break;
                        }

                        string[] words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        if (words.Length != 2 || words[0] != "deposit")
                        {
                            Console.WriteLine("Type deposit and an amount, such as deposit 50.");
                            continue;
                        }

                        try
                        {
                            int amount = int.Parse(words[1]);
                            vault = checked(vault + amount);
                            Console.WriteLine($"The vault holds {vault:N0} gold.");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"'{words[1]}' isn't a number.");
                        }
                        catch (OverflowException)
                        {
                            Console.WriteLine("The vault can't hold that much.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Something unexpected went wrong: {ex.GetType().Name}");
                        }
                    }

                    Console.WriteLine($"The vault is locked with {vault:N0} gold inside.");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.1.3.d1",
                Prompt = """
                    The quartermaster has no bolts, but this says `bolts: not a number`, which is nonsense: the catch-all caught a KeyNotFoundException and guessed. Catch exactly the exception that a missing key throws, with a message that's true, so it prints:

                    ```text
                    arrows: 40
                    bolts: none in stock
                    ```
                    """,
                BrokenCode = """
                    Dictionary<string, int> stock = new()
                    {
                        ["arrows"] = 40,
                    };

                    string[] wanted = ["arrows", "bolts"];
                    foreach (string item in wanted)
                    {
                        try
                        {
                            Console.WriteLine($"{item}: {stock[item]}");
                        }
                        catch (Exception)
                        {
                            Console.WriteLine($"{item}: not a number");
                        }
                    }
                    """,
                ExpectedOutput = "arrows: 40\nbolts: none in stock",
                Hint = "Reading a key a dictionary doesn't have throws a KeyNotFoundException. Name it in the catch block, and change the line to say what really happened.",
                Solution = """
                    Dictionary<string, int> stock = new()
                    {
                        ["arrows"] = 40,
                    };

                    string[] wanted = ["arrows", "bolts"];
                    foreach (string item in wanted)
                    {
                        try
                        {
                            Console.WriteLine($"{item}: {stock[item]}");
                        }
                        catch (KeyNotFoundException)
                        {
                            Console.WriteLine($"{item}: none in stock");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A try block has three catch blocks, and two of them match the exception. Which runs?",
                null,
                ["The first one that matches, from the top", "Both, in order", "The last one that matches", "The one with the shortest class name"],
                0,
                "C# checks the catch blocks from the top down and runs the first that matches. Only one catch block ever runs for one exception."),
            new QuizQuestion(
                "In catch (FormatException ex), what is ex.Message?",
                null,
                ["The exception's message: the text after the colon in a crash report", "The name of the exception's class", "The text the player typed", "The line number where it happened"],
                0,
                "Message is the exception's own words about what went wrong. ex.GetType().Name gives the class's name. The text the player typed only appears if the message includes it, as FormatException's does."),
            new QuizQuestion(
                "Why is catch (Exception) risky deep inside a program?",
                null,
                ["It catches bugs too, such as a NullReferenceException, and hides them behind a message meant for something else", "It's slower than other catch blocks", "It doesn't compile unless it's the only catch block", "It can't catch exceptions from .NET's own methods"],
                0,
                "A catch-all catches every exception, expected or not. Deep inside, it turns a bug that would have been reported into a wrong message and a program that carries on with bad values."),
            new QuizQuestion(
                "Where does a catch-all belong?",
                null,
                ["At the edge of the program, such as around one whole command in the game's loop, saying honestly what went wrong", "Around every line that calls a .NET method", "First, above the other catch blocks", "Nowhere: C# doesn't allow one"],
                0,
                "At the edge, a catch-all stops one broken command ending the whole game, and it should name what it caught. It must come after any other catch blocks, or the code doesn't compile."),
            new QuizQuestion(
                "What does the compiler say about this catch block?",
                "try\n{\n    Console.WriteLine(int.Parse(\"7\"));\n}\ncatch (FormatException ex)\n{\n    Console.WriteLine(\"Not a number.\");\n}",
                ["Warning CS0168: the variable 'ex' is declared but never used", "Error CS0160", "Nothing at all", "Error CS0103: the name 'ex' does not exist"],
                0,
                "The block names the exception but never uses it, so the compiler warns. Leave the name out, catch (FormatException), when the block doesn't need it."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.3.c1", "How does C# choose between several catch blocks?", "It checks them from the top down and runs the first one that matches. Only one runs."),
            new RecapCard("4.1.3.c2", "How do you read an exception's message in a catch block?", "Name it, as in catch (FormatException ex), and read ex.Message. ex.GetType().Name gives its class's name."),
            new RecapCard("4.1.3.c3", "What is a catch-all?", "A catch block that catches every exception, written catch (Exception). It hides bugs too, so it belongs only at the edge of a program."),
            new RecapCard("4.1.3.c4", "What is CS0160?", "A catch block below one that already catches everything it could, such as below a catch-all. It could never run, so the code doesn't compile."),
        ],
    };

    private static LessonContent FinallyCodeThatAlwaysRuns() => new()
    {
        LessonId = "4.1.4",
        Concept = """
            Some work must be tidied up however it ends. Light a torch to search a room, and it must go out afterwards, whether you found the key, found nothing, or ran from a trap. A line after the try and catch blocks isn't enough: an exception the catch blocks don't name skips it, and so does a return inside the try block.

            A **finally block** comes after the try block and any catch blocks, and always runs: when the try block finishes, when it throws, whether that exception is caught here or not, and when it returns early.

            **Why you'd want it.** Tidying up that's skipped leaves the game in a broken state: a torch that's still lit, a door left unlocked, a shop that thinks it's still busy serving you, a turn that never ends. A finally block makes that impossible to forget. Unit 4.6 uses it for things you must give back, such as open files.

            Think of a shop closing at night. Whatever the day brought, good sales, a thief, an early close for a storm, the shutters come down.

            **The smallest program:**

            ```
            Dictionary<string, string> finds = new()
            {
                ["cellar"] = "an old key",
            };

            Search("cellar");
            Search("crypt");

            void Search(string room)
            {
                Console.WriteLine($"You light a torch in the {room}.");
                try
                {
                    Console.WriteLine($"You find {finds[room]}.");
                }
                catch (KeyNotFoundException)
                {
                    Console.WriteLine("There's nothing here.");
                }
                finally
                {
                    Console.WriteLine("The torch goes out.");
                }
            }
            ```

            ```text
            You light a torch in the cellar.
            You find an old key.
            The torch goes out.
            You light a torch in the crypt.
            There's nothing here.
            The torch goes out.
            ```

            **Piece by piece:**

            - `finally` and its braces come last, after the catch block.
            - In the cellar, the try block finishes, the catch block is skipped, and then the finally block runs.
            - In the crypt, `finds["crypt"]` throws, the catch block runs, and then the finally block runs.

            **Three ways out, one finally.** A try block can end in three ways, and the finally block runs in each:

            1. It finishes. The finally block runs next.
            2. It throws. If a catch block here matches, it runs first, then the finally block. If none matches, the finally block runs, and then the exception carries on back through the calls, as before.
            3. It returns. The finally block runs before the method hands its answer back.

            **Without catch.** `try { } finally { }` with no catch block at all is allowed. It doesn't deal with exceptions; it only makes sure the tidying happens on the way out, and the exception carries on to a caller that can catch it.

            **The rules:**

            1. Write try, then any catch blocks, then `finally` and braces, in that order.
            2. A try statement has at most one finally block.
            3. Put the tidying up in it, and nothing else.
            4. A finally block can't return or break out: **CS0157**, Control cannot leave the body of a finally clause.
            5. Keep a catch somewhere up the calls. If nothing anywhere catches the exception, C# doesn't promise the finally block runs before the program ends.

            **Common mistakes:**

            - Tidying up after the catch blocks instead of in finally. It works until an exception the catch blocks don't name, or a return, skips it.
            - `return` inside finally: **CS0157**.
            - Doing new work in finally, such as starting the next turn. If that throws, it replaces the exception that was already on its way.
            """,
        UnderTheHood = """
            **When it runs.** The finally block runs as the try block is left, however it's left. When a catch block matches, it runs first. When the exception is caught further up instead, .NET runs the finally blocks of the methods in between, newest first, on the way back to the catch.

            **Return and finally.** With `return CountGold();` inside the try block, CountGold runs first and its answer is kept. Then the finally block runs, and then the kept answer is handed back. So a finally block's line is printed before the caller prints the answer.

            **Unhandled exceptions.** Microsoft's documentation says that when an exception is handled, its finally blocks are guaranteed to run, but when nothing catches it, whether they run depends on how the program is ending. Never rely on a finally block in a program that's crashing.

            **The professional shape.** Unit 4.6 meets objects that must be given back, such as open files, and the using statement, which writes the finally block for you. Underneath, it's exactly this.
            """,
        Examples =
        [
            new WorkedExample(
                "The torch always goes out",
                """
                Dictionary<string, string> finds = new()
                {
                    ["cellar"] = "an old key",
                };

                Search("cellar");
                Search("crypt");

                void Search(string room)
                {
                    Console.WriteLine($"You light a torch in the {room}.");
                    try
                    {
                        Console.WriteLine($"You find {finds[room]}.");
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("There's nothing here.");
                    }
                    finally
                    {
                        Console.WriteLine("The torch goes out.");
                    }
                }
                """,
                """
                This prints:

                ```text
                You light a torch in the cellar.
                You find an old key.
                The torch goes out.
                You light a torch in the crypt.
                There's nothing here.
                The torch goes out.
                ```

                The program from the Concept. In the cellar, the dictionary has the room, so the try block finishes and the finally block runs straight after it. In the crypt, reading `finds["crypt"]` throws a KeyNotFoundException: the catch block runs, and then the finally block. Both searches end the same way.

                **Try this:** delete the catch block, keeping try and finally, and wrap the second call in a try block with `catch (KeyNotFoundException)` that prints `You flee the crypt.`. The torch still goes out, and then the caller's catch block runs.
                """),
            new WorkedExample(
                "Early returns",
                """
                Console.WriteLine(CheckGate("Ayla"));
                Console.WriteLine(CheckGate("Stranger"));

                string CheckGate(string visitor)
                {
                    Console.WriteLine("The guard opens the hatch.");
                    try
                    {
                        if (visitor == "Stranger")
                        {
                            return "Go away.";
                        }

                        return $"Welcome, {visitor}.";
                    }
                    finally
                    {
                        Console.WriteLine("The guard shuts the hatch.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The guard opens the hatch.
                The guard shuts the hatch.
                Welcome, Ayla.
                The guard opens the hatch.
                The guard shuts the hatch.
                Go away.
                ```

                CheckGate has two returns inside the try block, and no catch block at all. Whichever return runs, the finally block runs on the way out, so the hatch is always shut.

                Look at the order. The return's answer is worked out, then the finally block prints its line, and only then does CheckGate hand its answer back to the top-level code, which prints it. That's why each `shuts the hatch` line comes before the answer.

                **Try this:** add a third visitor, `Console.WriteLine(CheckGate("Bram"));`, and work out his three lines, in order, before you run it.
                """),
            new WorkedExample(
                "Passing through",
                """
                Dictionary<string, int> hoursToForge = new()
                {
                    ["iron"] = 3,
                    ["steel"] = 5,
                };
                bool busy = false;

                try
                {
                    Forge("iron");
                    Forge("glass");
                    Forge("steel");
                }
                catch (KeyNotFoundException)
                {
                    Console.WriteLine("The smith can't forge that.");
                }

                Console.WriteLine($"Busy: {busy}");

                void Forge(string metal)
                {
                    busy = true;
                    try
                    {
                        Console.WriteLine($"Forging {metal}: {hoursToForge[metal]} hours.");
                    }
                    finally
                    {
                        busy = false;
                        Console.WriteLine("The forge cools.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Forging iron: 3 hours.
                The forge cools.
                The forge cools.
                The smith can't forge that.
                Busy: False
                ```

                Forge has try and finally, but no catch: it can't do anything sensible about a metal it doesn't know, so it leaves that to its caller. What it can do is make sure the smith is never left busy.

                For glass, reading the dictionary throws. Forge's finally block runs, setting busy back to false and printing its line, and then the exception carries on to the top-level try block, whose catch block prints the last message. The steel is never forged, because the exception skipped the rest of that try block.

                **Try this:** in Forge, delete the words `try` and `finally` and their braces, keeping the lines inside them in the same order. Now the glass throws before `busy = false;` is reached, and the program ends with `Busy: True`: the smith is left busy for ever.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                try
                {
                    Console.WriteLine("A");
                    Console.WriteLine(int.Parse("x"));
                }
                catch (FormatException)
                {
                    Console.WriteLine("B");
                }
                finally
                {
                    Console.WriteLine("C");
                }

                Console.WriteLine("D");
                """,
                "What does this print?",
                ["A, B, C, D", "A, C, B, D", "A, B, D", "A, C, D"],
                0,
                "A prints, then int.Parse throws. The catch block matches and prints B. The finally block runs after it and prints C. Then the program carries on with D."),
            new PredictQuestion(
                """
                Console.WriteLine(Count());

                int Count()
                {
                    try
                    {
                        return 3;
                    }
                    finally
                    {
                        Console.WriteLine("Counted.");
                    }
                }
                """,
                "What does this print?",
                ["Counted., then 3", "3, then Counted.", "3", "Counted."],
                0,
                "The return's answer, 3, is kept, then the finally block runs and prints Counted. Only then does Count hand back 3, and the top-level code prints it."),
            new PredictQuestion(
                """
                try
                {
                    Open();
                }
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine("Caught.");
                }

                void Open()
                {
                    try
                    {
                        int[] keys = [1];
                        Console.WriteLine(keys[3]);
                    }
                    finally
                    {
                        Console.WriteLine("Door shut.");
                    }
                }
                """,
                "What does this print?",
                ["Door shut., then Caught.", "Caught., then Door shut.", "Caught.", "It crashes, because Open has no catch block"],
                0,
                "keys[3] throws inside Open. Open has no catch block, but its finally block runs on the way out and prints Door shut. Then the exception carries on to the try block around the call, whose catch block prints Caught."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Light, search, put out",
                Prompt = """
                    Write a program with `Dictionary<string, int> goldIn = new()` holding `["chest"] = 30`, and a method `void Open(string thing)` that:

                    - prints `You light a lantern.`;
                    - in a try block, prints `The THING holds N gold.`, reading the dictionary with `goldIn[thing]`;
                    - catches the KeyNotFoundException with `The THING is empty.`;
                    - in a finally block, prints `You put the lantern out.`

                    Open the chest, then the barrel:

                    ```text
                    You light a lantern.
                    The chest holds 30 gold.
                    You put the lantern out.
                    You light a lantern.
                    The barrel is empty.
                    You put the lantern out.
                    ```
                    """,
                ExpectedOutput = "You light a lantern.\nThe chest holds 30 gold.\nYou put the lantern out.\nYou light a lantern.\nThe barrel is empty.\nYou put the lantern out.",
                MustContain = ["void Open(string thing)", "catch (KeyNotFoundException)", "finally"],
                Hint = "Copy the shape of the torch example: try, catch, then finally, each with its braces. The finally block holds the one line that must always print.",
                Solution = """
                    Dictionary<string, int> goldIn = new()
                    {
                        ["chest"] = 30,
                    };

                    Open("chest");
                    Open("barrel");

                    void Open(string thing)
                    {
                        Console.WriteLine("You light a lantern.");
                        try
                        {
                            Console.WriteLine($"The {thing} holds {goldIn[thing]} gold.");
                        }
                        catch (KeyNotFoundException)
                        {
                            Console.WriteLine($"The {thing} is empty.");
                        }
                        finally
                        {
                            Console.WriteLine("You put the lantern out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Shut the hatch every time",
                Prompt = """
                    Write a method `string Ask(string question)` that prints `The sage looks up.` and then, in a try block, returns `"Yes."` when the question is `"Is it far?"` and `"I don't know."` for anything else. A finally block prints `The sage looks down.` however it returns.

                    Print the answers to `Is it far?` and `Is it safe?`:

                    ```text
                    The sage looks up.
                    The sage looks down.
                    Yes.
                    The sage looks up.
                    The sage looks down.
                    I don't know.
                    ```
                    """,
                ExpectedOutput = "The sage looks up.\nThe sage looks down.\nYes.\nThe sage looks up.\nThe sage looks down.\nI don't know.",
                MustContain = ["string Ask(string question)", "finally"],
                MustNotContain = ["catch"],
                Hint = "This needs no catch block: try and finally on their own. The finally block's line prints before the caller prints the answer, because the answer is handed back only after finally runs.",
                Solution = """
                    Console.WriteLine(Ask("Is it far?"));
                    Console.WriteLine(Ask("Is it safe?"));

                    string Ask(string question)
                    {
                        Console.WriteLine("The sage looks up.");
                        try
                        {
                            if (question == "Is it far?")
                            {
                                return "Yes.";
                            }

                            return "I don't know.";
                        }
                        finally
                        {
                            Console.WriteLine("The sage looks down.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The door left open",
                Prompt = """
                    Visit catches FormatException, but a room that isn't on the map throws an IndexOutOfRangeException, which goes past it to the caller. The line that closes the door is after the catch block, so for room 5 it's skipped, and the door is left open. Move it into a finally block, so it prints:

                    ```text
                    You open the door.
                    Room 1: the armoury
                    You close the door.
                    You open the door.
                    You close the door.
                    There's no such room.
                    ```
                    """,
                StarterCode = """
                    string[] rooms = ["the hall", "the armoury", "the well"];

                    try
                    {
                        Visit("1");
                        Visit("5");
                    }
                    catch (IndexOutOfRangeException)
                    {
                        Console.WriteLine("There's no such room.");
                    }

                    void Visit(string typed)
                    {
                        Console.WriteLine("You open the door.");
                        try
                        {
                            int room = int.Parse(typed);
                            Console.WriteLine($"Room {room}: {rooms[room]}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("That isn't a room number.");
                        }

                        Console.WriteLine("You close the door.");
                    }
                    """,
                ExpectedOutput = "You open the door.\nRoom 1: the armoury\nYou close the door.\nYou open the door.\nYou close the door.\nThere's no such room.",
                MustContain = ["finally"],
                Hint = "Add finally and braces straight after the catch block in Visit, and move the closing line inside. Then it runs on the way out, even while the exception carries on to the caller.",
                Solution = """
                    string[] rooms = ["the hall", "the armoury", "the well"];

                    try
                    {
                        Visit("1");
                        Visit("5");
                    }
                    catch (IndexOutOfRangeException)
                    {
                        Console.WriteLine("There's no such room.");
                    }

                    void Visit(string typed)
                    {
                        Console.WriteLine("You open the door.");
                        try
                        {
                            int room = int.Parse(typed);
                            Console.WriteLine($"Room {room}: {rooms[room]}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("That isn't a room number.");
                        }
                        finally
                        {
                            Console.WriteLine("You close the door.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The shop that stayed busy",
                Prompt = """
                    Serve returns early for a customer with no order, and the line that sets serving back to false is skipped, so the last line says the shop is still serving. Put the work in a try block, and the line that resets serving in a finally block, so it prints:

                    ```text
                    Serving Ayla: bread
                    Nothing for Bram.
                    Serving: False
                    ```
                    """,
                StarterCode = """
                    bool serving = false;
                    Serve("Ayla", "bread");
                    Serve("Bram", "");
                    Console.WriteLine($"Serving: {serving}");

                    void Serve(string customer, string order)
                    {
                        serving = true;
                        if (order == "")
                        {
                            Console.WriteLine($"Nothing for {customer}.");
                            return;
                        }

                        Console.WriteLine($"Serving {customer}: {order}");
                        serving = false;
                    }
                    """,
                ExpectedOutput = "Serving Ayla: bread\nNothing for Bram.\nServing: False",
                MustContain = ["try", "finally"],
                Hint = "After serving = true;, wrap the if and the Serving line in a try block, and move serving = false; into the finally block. The return then can't skip it.",
                Solution = """
                    bool serving = false;
                    Serve("Ayla", "bread");
                    Serve("Bram", "");
                    Console.WriteLine($"Serving: {serving}");

                    void Serve(string customer, string order)
                    {
                        serving = true;
                        try
                        {
                            if (order == "")
                            {
                                Console.WriteLine($"Nothing for {customer}.");
                                return;
                            }

                            Console.WriteLine($"Serving {customer}: {order}");
                        }
                        finally
                        {
                            serving = false;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: every turn ends",
                Prompt = """
                    Without looking back, write a program that loops over the moves `string[] moves = ["3", "x", "2"];`, where each move is a number of steps. Keep a turn number, starting at 1. For each move, in a try block, parse it and print `Turn N: you walk S steps.`; catch the FormatException with `Turn N: you stumble.`; and in a finally block, add 1 to the turn number, so the turn ends however the move went. At the end, print the next turn's number:

                    ```text
                    Turn 1: you walk 3 steps.
                    Turn 2: you stumble.
                    Turn 3: you walk 2 steps.
                    Next turn: 4
                    ```
                    """,
                ExpectedOutput = "Turn 1: you walk 3 steps.\nTurn 2: you stumble.\nTurn 3: you walk 2 steps.\nNext turn: 4",
                MustContain = ["catch (FormatException)", "finally", "int.Parse("],
                MustNotContain = ["Turn 1:", "Turn 2:", "Turn 3:"],
                Hint = "Declare turn = 1 before the loop. The turn++ goes in the finally block, so neither a good move nor a stumble can skip it.",
                Solution = """
                    string[] moves = ["3", "x", "2"];
                    int turn = 1;

                    foreach (string move in moves)
                    {
                        try
                        {
                            int steps = int.Parse(move);
                            Console.WriteLine($"Turn {turn}: you walk {steps} steps.");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"Turn {turn}: you stumble.");
                        }
                        finally
                        {
                            turn++;
                        }
                    }

                    Console.WriteLine($"Next turn: {turn}");
                    """,
            },
            new Exercise
            {
                Id = "4.1.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Tidy up, then hand it on",
                Prompt = """
                    Write a method `void Brew(string[] herbs, int count)` that prints `The cauldron bubbles.`, then, in a try block, prints `You add HERB.` for each of the first count herbs, reading `herbs[i]` in a for loop with no check. It has no catch block: a finally block prints `The fire is put out.`

                    At the top, with `string[] garden = ["sage", "nettle"];`, call `Brew(garden, 2)`, then `Brew(garden, 3)`, both inside one try block whose catch block catches the IndexOutOfRangeException and prints `You ran out of herbs.`

                    ```text
                    The cauldron bubbles.
                    You add sage.
                    You add nettle.
                    The fire is put out.
                    The cauldron bubbles.
                    You add sage.
                    You add nettle.
                    The fire is put out.
                    You ran out of herbs.
                    ```
                    """,
                ExpectedOutput = "The cauldron bubbles.\nYou add sage.\nYou add nettle.\nThe fire is put out.\nThe cauldron bubbles.\nYou add sage.\nYou add nettle.\nThe fire is put out.\nYou ran out of herbs.",
                MustContain = ["void Brew(string[] herbs, int count)", "finally", "catch (IndexOutOfRangeException)"],
                Hint = "Brew's try block has the for loop, and its finally block the fire line; no catch. The third herb throws inside Brew, the finally block runs on the way out, and the catch block at the top deals with it.",
                Solution = """
                    string[] garden = ["sage", "nettle"];

                    try
                    {
                        Brew(garden, 2);
                        Brew(garden, 3);
                    }
                    catch (IndexOutOfRangeException)
                    {
                        Console.WriteLine("You ran out of herbs.");
                    }

                    void Brew(string[] herbs, int count)
                    {
                        Console.WriteLine("The cauldron bubbles.");
                        try
                        {
                            for (int i = 0; i < count; i++)
                            {
                                Console.WriteLine($"You add {herbs[i]}.");
                            }
                        }
                        finally
                        {
                            Console.WriteLine("The fire is put out.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No way out of finally",
                Prompt = """
                    This doesn't compile: **CS0157**, Control cannot leave the body of a finally clause. A finally block is for tidying up, not for deciding the answer. Move the return out of the finally block, to the end of the try block, so it prints:

                    ```text
                    The chest creaks shut.
                    You count 45 gold.
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"You count {CountChest([20, 25])} gold.");

                    int CountChest(int[] piles)
                    {
                        int total = 0;
                        try
                        {
                            total = piles.Sum();
                        }
                        finally
                        {
                            Console.WriteLine("The chest creaks shut.");
                            return total;
                        }
                    }
                    """,
                ExpectedOutput = "The chest creaks shut.\nYou count 45 gold.",
                MustContain = ["finally"],
                Hint = "The try block can return piles.Sum() straight away; the finally block still runs before the answer reaches the caller. Then total isn't needed at all.",
                Solution = """
                    Console.WriteLine($"You count {CountChest([20, 25])} gold.");

                    int CountChest(int[] piles)
                    {
                        try
                        {
                            return piles.Sum();
                        }
                        finally
                        {
                            Console.WriteLine("The chest creaks shut.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The pack mule",
                Prompt = """
                    Write a class `Pack` with a `bool IsOpen` property that only the class can set, and a private `Stack<string>` of items. Its constructor takes the items as a `string[]` and pushes them in order, so the last one is on top. It has one method, `string TakeTop()`, which:

                    - sets IsOpen to true and prints `You open the pack.`;
                    - in a try block, gives back `items.Pop()`, which throws an InvalidOperationException when the stack is empty;
                    - in a finally block, sets IsOpen to false and prints `You close the pack.`

                    At the top, make a pack with `["lantern", "rope"]`. Take from it three times in a for loop. Each time, inside a try block, print `You take the ITEM.`; catch the InvalidOperationException with `The pack is empty.` After the loop, print whether the pack is open:

                    ```text
                    You open the pack.
                    You close the pack.
                    You take the rope.
                    You open the pack.
                    You close the pack.
                    You take the lantern.
                    You open the pack.
                    You close the pack.
                    The pack is empty.
                    Pack open: False
                    ```
                    """,
                ExpectedOutput = "You open the pack.\nYou close the pack.\nYou take the rope.\nYou open the pack.\nYou close the pack.\nYou take the lantern.\nYou open the pack.\nYou close the pack.\nThe pack is empty.\nPack open: False",
                MustContain = ["class Pack", "string TakeTop()", "finally", "catch (InvalidOperationException)", ".Pop()"],
                Hint = "public bool IsOpen { get; private set; } lets only Pack change it. In TakeTop, try { return _items.Pop(); } and the finally block that closes the pack. The pack prints that it's closed before the caller prints what was taken, because finally runs before the answer is handed back.",
                Solution = """
                    Pack pack = new Pack(["lantern", "rope"]);

                    for (int take = 1; take <= 3; take++)
                    {
                        try
                        {
                            Console.WriteLine($"You take the {pack.TakeTop()}.");
                        }
                        catch (InvalidOperationException)
                        {
                            Console.WriteLine("The pack is empty.");
                        }
                    }

                    Console.WriteLine($"Pack open: {pack.IsOpen}");

                    class Pack
                    {
                        private readonly Stack<string> _items = new();

                        public Pack(string[] items)
                        {
                            foreach (string item in items)
                            {
                                _items.Push(item);
                            }
                        }

                        public bool IsOpen { get; private set; }

                        public string TakeTop()
                        {
                            IsOpen = true;
                            Console.WriteLine("You open the pack.");
                            try
                            {
                                return _items.Pop();
                            }
                            finally
                            {
                                IsOpen = false;
                                Console.WriteLine("You close the pack.");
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
                Id = "4.1.4.d1",
                Prompt = """
                    The guard should always lock the gate, but for the wolf, the exception skips the line that locks it, so the program ends with `Gate locked: False`. It should print:

                    ```text
                    The gate opens for the cart.
                    The gate is locked.
                    The gate is locked.
                    Something is wrong at the gate.
                    Gate locked: True
                    ```
                    """,
                BrokenCode = """
                    string[] allowed = ["cart"];
                    bool locked = true;

                    try
                    {
                        Admit("cart");
                        Admit("wolf");
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine("Something is wrong at the gate.");
                    }

                    Console.WriteLine($"Gate locked: {locked}");

                    void Admit(string visitor)
                    {
                        locked = false;
                        string match = allowed.Single(name => name == visitor);
                        Console.WriteLine($"The gate opens for the {match}.");
                        locked = true;
                        Console.WriteLine("The gate is locked.");
                    }
                    """,
                ExpectedOutput = "The gate opens for the cart.\nThe gate is locked.\nThe gate is locked.\nSomething is wrong at the gate.\nGate locked: True",
                Hint = "Single throws an InvalidOperationException when nothing matches. Put the risky lines in a try block, and the two locking lines in a finally block.",
                Solution = """
                    string[] allowed = ["cart"];
                    bool locked = true;

                    try
                    {
                        Admit("cart");
                        Admit("wolf");
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine("Something is wrong at the gate.");
                    }

                    Console.WriteLine($"Gate locked: {locked}");

                    void Admit(string visitor)
                    {
                        locked = false;
                        try
                        {
                            string match = allowed.Single(name => name == visitor);
                            Console.WriteLine($"The gate opens for the {match}.");
                        }
                        finally
                        {
                            locked = true;
                            Console.WriteLine("The gate is locked.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When does a finally block run?",
                null,
                ["Whenever its try block is left: after it finishes, after it throws, and when it returns early", "Only when the try block throws", "Only when no exception is thrown", "Only when a catch block has run"],
                0,
                "That's the whole point of finally: however the try block ends, the finally block runs as it's left. Keep a catch somewhere up the calls, so the program isn't crashing."),
            new QuizQuestion(
                "Why put tidying up in finally, rather than on the line after the catch blocks?",
                null,
                ["An exception the catch blocks don't name, or a return, would skip the line after them", "Because a line after a catch block never runs", "Because finally runs faster", "Because only finally can change variables"],
                0,
                "A line after the try statement only runs when the program carries on normally. An uncaught exception or an early return leaves before it; a finally block runs on the way out either way."),
            new QuizQuestion(
                "What does the compiler say about this?",
                "int Count()\n{\n    try\n    {\n        return 1;\n    }\n    finally\n    {\n        return 2;\n    }\n}",
                ["CS0157, Control cannot leave the body of a finally clause", "Nothing: Count gives back 2", "Nothing: Count gives back 1", "CS1524, Expected catch or finally"],
                0,
                "A finally block can't return, break or jump out. It's for tidying up as the try block is left, not for deciding where the program goes next."),
            new QuizQuestion(
                "A method has try and finally, but no catch block, and the try block throws. What happens?",
                null,
                ["The finally block runs, and then the exception carries on back to the caller", "The finally block catches the exception", "The finally block is skipped", "It doesn't compile without a catch block"],
                0,
                "try and finally on their own are allowed. The finally block tidies up on the way out, but doesn't deal with the exception, which carries on looking for a catch block further up."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.4.c1", "What is a finally block?", "Code after try and any catch blocks that always runs as the try block is left: when it finishes, when it throws, and when it returns."),
            new RecapCard("4.1.4.c2", "What goes in a finally block?", "Tidying up that must never be skipped, such as putting out a torch, locking a door or setting busy back to false."),
            new RecapCard("4.1.4.c3", "Does try need a catch block?", "No: try with only finally is allowed. The tidying happens, and the exception carries on to a caller that can catch it."),
            new RecapCard("4.1.4.c4", "Why can't a finally block return?", "It's for tidying up on the way out, not for deciding the answer. return in finally is error CS0157."),
        ],
    };

    private static LessonContent TheExceptionFamilyTree() => new()
    {
        LessonId = "4.1.5",
        Concept = """
            Exceptions are classes, and like the monsters of unit 2.8, they're related by **inheritance**. DivideByZeroException is derived from ArithmeticException, which is derived from SystemException, which is derived from Exception. The whole family tree of exception classes is the **exception hierarchy**, and it decides what each catch block catches.

            **Why it matters.** Dividing by 0 and a number too big for an int are both problems with a sum, and you may want to deal with them the same way. One catch block for their shared base class catches both. And it explains the catch-all: Exception is at the top, so catching it catches everything.

            Think of the signs on an inn's door. "No animals" keeps out wolves, horses and dogs alike. "No wolves" lets the horse in. A catch block is a sign: the higher up the tree its class is, the more it keeps out.

            **The part of the tree you've met:**

            ```text
            Exception
              SystemException
                ArgumentException
                  ArgumentNullException
                  ArgumentOutOfRangeException
                ArithmeticException
                  DivideByZeroException
                  OverflowException
                FormatException
                IndexOutOfRangeException
                InvalidOperationException
                KeyNotFoundException
                NullReferenceException
            ```

            Each class is derived from the one it's indented under. So a DivideByZeroException is an ArithmeticException, a SystemException and an Exception, all at once, just as a Wolf is a Monster (lesson 2.8.1).

            **Catching a family:**

            ```
            int[] parties = [4, 0, 1];
            foreach (int size in parties)
            {
                try
                {
                    int share = 2_000_000_000 / size;
                    int doubled = checked(share * 2);
                    Console.WriteLine($"Party of {size}: {doubled:N0} gold each after the bonus");
                }
                catch (ArithmeticException ex)
                {
                    Console.WriteLine($"Party of {size}: {ex.GetType().Name}");
                }
            }
            ```

            ```text
            Party of 4: 1,000,000,000 gold each after the bonus
            Party of 0: DivideByZeroException
            Party of 1: OverflowException
            ```

            One catch block, two kinds of exception. `ex` is declared as an ArithmeticException, but GetType gives its runtime type (lesson 2.9.3): the exception's real class.

            **Specific first.** Catch blocks are checked from the top, so a block for a derived class must come before the block for its base class. The other way round, the base class's block catches everything first, and the compiler refuses the block below it with **CS0160**, the same error as a catch-all above another block.

            **Seeing the family in code.**

            - `ex is ArithmeticException` is true for a DivideByZeroException or an OverflowException, and for any other class derived from ArithmeticException (lesson 2.9.4).
            - `ex.GetType()` gives back a Type: an object describing the exception's class. Its Name is the class's name, and its BaseType is the class it's derived from, or null at the very top.

            **The rules:**

            1. Catching a class catches every class derived from it.
            2. Put derived classes' catch blocks above their base classes'.
            3. Catch the narrowest class that covers what you can deal with: FormatException, not SystemException.
            4. Catch a base class when the same answer fits the whole family.

            **Common mistakes:**

            - A base class's catch block above a derived one's: **CS0160**.
            - Catching a class too high up the tree, such as SystemException, which catches nearly every bug .NET can report.
            - Catching ArgumentOutOfRangeException and expecting it to catch an ArgumentException. A base class's catch catches derived classes, never the other way round.
            """,
        UnderTheHood = """
            **SystemException.** Most of .NET's own exceptions are derived from SystemException. The exceptions you'll write yourself, in lesson 4.1.7, are derived from Exception or from a class below it, not from SystemException.

            **Above Exception.** Exception itself is derived from object, like every class. That's why the BaseType chain ends with Object, and then null.

            **Only exceptions.** C# only lets you throw and catch classes derived from Exception. A catch block for any other class is error **CS0155**, The type caught or thrown must be derived from System.Exception.

            **Where they live.** Most of these classes are in the System namespace. KeyNotFoundException is in System.Collections.Generic, next to Dictionary. Sharpen's implicit usings (lesson 1.18.6) bring in both, so every name in the tree works without a using directive.

            **Reading the documentation.** Every class's page in .NET's documentation lists its inheritance, from object down to the class itself. When you meet a new exception, that line tells you which catch blocks will catch it.
            """,
        Examples =
        [
            new WorkedExample(
                "One catch for a family",
                """
                int[] parties = [4, 0, 1];
                foreach (int size in parties)
                {
                    try
                    {
                        int share = 2_000_000_000 / size;
                        int doubled = checked(share * 2);
                        Console.WriteLine($"Party of {size}: {doubled:N0} gold each after the bonus");
                    }
                    catch (ArithmeticException ex)
                    {
                        Console.WriteLine($"Party of {size}: {ex.GetType().Name}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Party of 4: 1,000,000,000 gold each after the bonus
                Party of 0: DivideByZeroException
                Party of 1: OverflowException
                ```

                The program from the Concept. A party of 4 shares 2,000,000,000 as 500,000,000 each, and doubling that fits in an int. A party of 0 throws a DivideByZeroException at the division. A party of 1 gets the whole 2,000,000,000, and doubling it is too big for an int, so checked throws an OverflowException.

                Both are derived from ArithmeticException, so the one catch block catches both, and GetType tells them apart.

                **Try this:** add a party of -1 to the array, and predict its line before you run it. 2,000,000,000 shared by -1 is -2,000,000,000, and doubling that is too far below 0 for an int.
                """),
            new WorkedExample(
                "Climbing the tree",
                """
                ShowFamily(() => Console.WriteLine(int.Parse("ten")));
                ShowFamily(() => Console.WriteLine(Share(10, 0)));
                ShowFamily(() => Console.WriteLine(new DateOnly(2026, 2, 30)));

                int Share(int gold, int people) => gold / people;

                void ShowFamily(Action risky)
                {
                    try
                    {
                        risky();
                    }
                    catch (Exception ex)
                    {
                        List<string> names = [];
                        Type? type = ex.GetType();
                        while (type is not null)
                        {
                            names.Add(type.Name);
                            type = type.BaseType;
                        }

                        Console.WriteLine(string.Join(" -> ", names));
                    }
                }
                """,
                """
                This prints:

                ```text
                FormatException -> SystemException -> Exception -> Object
                DivideByZeroException -> ArithmeticException -> SystemException -> Exception -> Object
                ArgumentOutOfRangeException -> ArgumentException -> SystemException -> Exception -> Object
                ```

                ShowFamily takes an Action (lesson 3.5.4), runs it, and catches whatever it throws. Catching everything is right here: this program's whole job is to look at exceptions, not to carry on after them.

                The loop starts at the exception's own class and climbs. type is a `Type?`, because BaseType gives back null once it passes object, the top of every tree. Each class's name goes into the list, and string.Join puts arrows between them.

                **Try this:** add `ShowFamily(() => Console.WriteLine(new Dictionary<string, int>()["gold"]));`, and predict its line before you run it.
                """),
            new WorkedExample(
                "Specific first, family after",
                """
                string[] amounts = ["40", "0", "99999999999", "x"];
                foreach (string text in amounts)
                {
                    try
                    {
                        int count = int.Parse(text);
                        Console.WriteLine($"{120 / count} gold each");
                    }
                    catch (DivideByZeroException)
                    {
                        Console.WriteLine("Nobody to pay.");
                    }
                    catch (ArithmeticException ex)
                    {
                        Console.WriteLine($"Bad sum: {ex.GetType().Name}");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine($"'{text}' isn't a number.");
                    }
                }
                """,
                """
                This prints:

                ```text
                3 gold each
                Nobody to pay.
                Bad sum: OverflowException
                'x' isn't a number.
                ```

                Dividing by 0 gets a message of its own, so its catch block comes first. The ArithmeticException block below catches the rest of the family: here, the OverflowException int.Parse throws for a number too big for an int. FormatException is in a different branch of the tree, so its block can go anywhere in the list.

                **Try this:** swap the first two catch blocks. The program no longer compiles: CS0160, because the ArithmeticException block would catch every DivideByZeroException before the block below it had a chance.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int zero = 0;
                try
                {
                    Console.WriteLine(10 / zero);
                }
                catch (ArithmeticException)
                {
                    Console.WriteLine("Bad sum");
                }
                """,
                "What does this print?",
                ["Bad sum", "It crashes with a DivideByZeroException", "0", "Infinity"],
                0,
                "Dividing an int by 0 throws a DivideByZeroException, which is derived from ArithmeticException. Catching a class catches every class derived from it, so the catch block runs."),
            new PredictQuestion(
                """
                List<string> party = ["Ayla"];
                try
                {
                    Console.WriteLine(party[3]);
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("argument");
                }
                catch (Exception)
                {
                    Console.WriteLine("something else");
                }
                """,
                "What does this print?",
                ["argument", "something else", "argument, then something else", "It crashes with an ArgumentOutOfRangeException"],
                0,
                "A List throws an ArgumentOutOfRangeException for a bad index, and that's derived from ArgumentException. The first catch block matches, so it runs, and only it."),
            new PredictQuestion(
                """
                try
                {
                    Console.WriteLine(int.Parse("ten"));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"{ex is SystemException} {ex is ArithmeticException}");
                }
                """,
                "What does this print?",
                ["True False", "False False", "True True", "False True"],
                0,
                "A FormatException is derived from SystemException, so the first is True. It's in a different branch from ArithmeticException, so the second is False. is checks the exception's real class, not the variable's declared type."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The king's carts",
                Prompt = """
                    The king sends 1,800,000,000 gold out in carts, shared equally, and then doubles each cart's load. Loop over `int[] carts = [3, 0, 1];`. In a try block, work out each cart's share by dividing, then double it with checked. Catch the whole arithmetic family with one catch block, `catch (ArithmeticException ex)`, and print the exception's class name:

                    ```text
                    Carts: 3 -> 1,200,000,000 gold each
                    Carts: 0 -> DivideByZeroException
                    Carts: 1 -> OverflowException
                    ```
                    """,
                ExpectedOutput = "Carts: 3 -> 1,200,000,000 gold each\nCarts: 0 -> DivideByZeroException\nCarts: 1 -> OverflowException",
                MustContain = ["catch (ArithmeticException ex)", "checked("],
                MustNotContain = ["catch (DivideByZeroException", "catch (OverflowException", "1,200,000,000"],
                Hint = "1_800_000_000 / count is the share; checked(share * 2) doubles it. ex.GetType().Name tells you which member of the family was caught.",
                Solution = """
                    int[] carts = [3, 0, 1];
                    foreach (int count in carts)
                    {
                        try
                        {
                            int share = 1_800_000_000 / count;
                            int doubled = checked(share * 2);
                            Console.WriteLine($"Carts: {count} -> {doubled:N0} gold each");
                        }
                        catch (ArithmeticException ex)
                        {
                            Console.WriteLine($"Carts: {count} -> {ex.GetType().Name}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Climb the tree",
                Prompt = """
                    Write a program that tries `int.Parse("dragon")` and catches the FormatException with a name. In the catch block, climb its family tree: start with `Type? type = ex.GetType();`, and in a while loop, add each type's Name to a list and move to its BaseType, until type is null. Print the names joined with ` -> `:

                    ```text
                    FormatException -> SystemException -> Exception -> Object
                    ```
                    """,
                ExpectedOutput = "FormatException -> SystemException -> Exception -> Object",
                MustContain = ["catch (FormatException ex)", "BaseType", "while ("],
                MustNotContain = ["SystemException ->"],
                Hint = "while (type is not null) { names.Add(type.Name); type = type.BaseType; }. Then string.Join(\" -> \", names).",
                Solution = """
                    try
                    {
                        Console.WriteLine(int.Parse("dragon"));
                    }
                    catch (FormatException ex)
                    {
                        List<string> names = [];
                        Type? type = ex.GetType();
                        while (type is not null)
                        {
                            names.Add(type.Name);
                            type = type.BaseType;
                        }

                        Console.WriteLine(string.Join(" -> ", names));
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The family's order",
                Prompt = """
                    This doesn't compile: **CS0160**, A previous catch clause already catches all exceptions of this or of a super type. The DivideByZeroException block sits under the block for its base class, so it could never run. Put the catch blocks in an order that works, so it prints:

                    ```text
                    30 gold each
                    Nobody to pay.
                    'x' isn't a number.
                    ```
                    """,
                StarterCode = """
                    string[] sizes = ["4", "0", "x"];
                    foreach (string size in sizes)
                    {
                        try
                        {
                            int each = 120 / int.Parse(size);
                            Console.WriteLine($"{each} gold each");
                        }
                        catch (ArithmeticException)
                        {
                            Console.WriteLine("Bad sum.");
                        }
                        catch (DivideByZeroException)
                        {
                            Console.WriteLine("Nobody to pay.");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"'{size}' isn't a number.");
                        }
                    }
                    """,
                ExpectedOutput = "30 gold each\nNobody to pay.\n'x' isn't a number.",
                MustContain = ["catch (ArithmeticException)", "catch (DivideByZeroException)", "catch (FormatException)"],
                Hint = "A derived class's catch block must come above its base class's. DivideByZeroException is derived from ArithmeticException.",
                Solution = """
                    string[] sizes = ["4", "0", "x"];
                    foreach (string size in sizes)
                    {
                        try
                        {
                            int each = 120 / int.Parse(size);
                            Console.WriteLine($"{each} gold each");
                        }
                        catch (DivideByZeroException)
                        {
                            Console.WriteLine("Nobody to pay.");
                        }
                        catch (ArithmeticException)
                        {
                            Console.WriteLine("Bad sum.");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"'{size}' isn't a number.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Which family?",
                Prompt = """
                    Write a method `string Family(Exception ex)` with a switch expression on ex and type patterns: `argument` for an ArgumentException, `arithmetic` for an ArithmeticException, and `other` for anything else.

                    Then run these three traps, each inside a try block with `catch (Exception ex)` that prints the exception's class name and its family:

                    ```
                    int zero = 0;
                    List<string> party = ["Ayla"];
                    List<Action> traps =
                    [
                        () => Console.WriteLine(10 / zero),
                        () => Console.WriteLine(party[3]),
                        () => Console.WriteLine(int.Parse("x"))
                    ];
                    ```

                    ```text
                    DivideByZeroException: arithmetic
                    ArgumentOutOfRangeException: argument
                    FormatException: other
                    ```
                    """,
                ExpectedOutput = "DivideByZeroException: arithmetic\nArgumentOutOfRangeException: argument\nFormatException: other",
                MustContain = ["string Family(Exception ex)", "ArgumentException =>", "ArithmeticException =>"],
                MustNotContain = [": arithmetic\"", ": argument\""],
                Hint = "A type pattern matches the class or anything derived from it, so ArgumentException => catches the ArgumentOutOfRangeException too. foreach over traps, and call trap() inside the try block.",
                Solution = """
                    int zero = 0;
                    List<string> party = ["Ayla"];
                    List<Action> traps =
                    [
                        () => Console.WriteLine(10 / zero),
                        () => Console.WriteLine(party[3]),
                        () => Console.WriteLine(int.Parse("x"))
                    ];

                    foreach (Action trap in traps)
                    {
                        try
                        {
                            trap();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"{ex.GetType().Name}: {Family(ex)}");
                        }
                    }

                    string Family(Exception ex) => ex switch
                    {
                        ArgumentException => "argument",
                        ArithmeticException => "arithmetic",
                        _ => "other",
                    };
                    """,
            },
            new Exercise
            {
                Id = "4.1.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: specific first",
                Prompt = """
                    Without looking back, write a program that loops over `string[] counts = ["10", "0", "x", "99999999999"];` and prints 100 divided by each, parsed with int.Parse. Give it three catch blocks, in an order that compiles:

                    - DivideByZeroException prints `No one to share with.`;
                    - the rest of the arithmetic family prints `Bad sum:` and the class name;
                    - FormatException prints the text in quotes and `isn't a number.`

                    ```text
                    10 each
                    No one to share with.
                    'x' isn't a number.
                    Bad sum: OverflowException
                    ```
                    """,
                ExpectedOutput = "10 each\nNo one to share with.\n'x' isn't a number.\nBad sum: OverflowException",
                MustContain = ["catch (DivideByZeroException)", "catch (ArithmeticException ex)", "catch (FormatException)"],
                MustNotContain = ["catch (OverflowException"],
                Hint = "The DivideByZeroException block must come above the ArithmeticException block. A number too big for an int makes int.Parse throw an OverflowException, which the ArithmeticException block catches.",
                Solution = """
                    string[] counts = ["10", "0", "x", "99999999999"];
                    foreach (string text in counts)
                    {
                        try
                        {
                            Console.WriteLine($"{100 / int.Parse(text)} each");
                        }
                        catch (DivideByZeroException)
                        {
                            Console.WriteLine("No one to share with.");
                        }
                        catch (ArithmeticException ex)
                        {
                            Console.WriteLine($"Bad sum: {ex.GetType().Name}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"'{text}' isn't a number.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Caught as, really",
                Prompt = """
                    Write a method `void Check(string label, Action risky)` that runs risky inside a try block, with two catch blocks for two families. Each prints the label, the family it was caught as, and the exception's real class:

                    - `catch (ArgumentException ex)` prints `LABEL: caught as an ArgumentException (really CLASS)`;
                    - `catch (ArithmeticException ex)` prints `LABEL: caught as an ArithmeticException (really CLASS)`.

                    Check these three, with `List<string> party = ["Ayla", "Bram"];` and `int zero = 0;`:

                    ```
                    Check("hero 5", () => Console.WriteLine(party[5]));
                    Check("month 13", () => Console.WriteLine(new DateOnly(2026, 13, 1)));
                    Check("share among 0", () => Console.WriteLine(10 / zero));
                    ```

                    ```text
                    hero 5: caught as an ArgumentException (really ArgumentOutOfRangeException)
                    month 13: caught as an ArgumentException (really ArgumentOutOfRangeException)
                    share among 0: caught as an ArithmeticException (really DivideByZeroException)
                    ```
                    """,
                ExpectedOutput = "hero 5: caught as an ArgumentException (really ArgumentOutOfRangeException)\nmonth 13: caught as an ArgumentException (really ArgumentOutOfRangeException)\nshare among 0: caught as an ArithmeticException (really DivideByZeroException)",
                MustContain = ["void Check(string label, Action risky)", "catch (ArgumentException ex)", "catch (ArithmeticException ex)", "GetType().Name"],
                MustNotContain = ["really ArgumentOutOfRangeException", "really DivideByZeroException"],
                Hint = "Call risky() inside the try block. In each catch block, ex is declared as the family's class, but ex.GetType().Name is the real class's name.",
                Solution = """
                    List<string> party = ["Ayla", "Bram"];
                    int zero = 0;

                    Check("hero 5", () => Console.WriteLine(party[5]));
                    Check("month 13", () => Console.WriteLine(new DateOnly(2026, 13, 1)));
                    Check("share among 0", () => Console.WriteLine(10 / zero));

                    void Check(string label, Action risky)
                    {
                        try
                        {
                            risky();
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"{label}: caught as an ArgumentException (really {ex.GetType().Name})");
                        }
                        catch (ArithmeticException ex)
                        {
                            Console.WriteLine($"{label}: caught as an ArithmeticException (really {ex.GetType().Name})");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The narrowest net",
                Prompt = """
                    Both of these try blocks catch Exception, which is far too wide: each catches every bug as well as the one problem it expects. Replace each `catch (Exception)` with the narrowest class that catches what its try block can throw. The output stays the same:

                    ```text
                    No price for a saddle.
                    That's more gold than an int can hold.
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                    };

                    try
                    {
                        Console.WriteLine(prices["saddle"]);
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("No price for a saddle.");
                    }

                    int hoard = 2_000_000_000;
                    try
                    {
                        Console.WriteLine(checked(hoard + hoard));
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("That's more gold than an int can hold.");
                    }
                    """,
                ExpectedOutput = "No price for a saddle.\nThat's more gold than an int can hold.",
                MustContain = ["catch (KeyNotFoundException)", "catch (OverflowException)"],
                MustNotContain = ["catch (Exception)"],
                Hint = "A missing dictionary key throws a KeyNotFoundException. checked maths that's too big throws an OverflowException. Nothing in the family above either is needed.",
                Solution = """
                    Dictionary<string, int> prices = new()
                    {
                        ["rope"] = 3,
                    };

                    try
                    {
                        Console.WriteLine(prices["saddle"]);
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("No price for a saddle.");
                    }

                    int hoard = 2_000_000_000;
                    try
                    {
                        Console.WriteLine(checked(hoard + hoard));
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("That's more gold than an int can hold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The trap workshop",
                Prompt = """
                    The dungeon's builder tests her traps before they go in. Write a record `Trap(string Name, Action Spring)` and this list, after `int depth = 0;`, `int[] doors = [1, 2, 3];` and `int big = 2_000_000_000;`:

                    ```
                    List<Trap> traps =
                    [
                        new Trap("pit", () => Console.WriteLine(10 / depth)),
                        new Trap("rune", () => Console.WriteLine(int.Parse("rune"))),
                        new Trap("door", () => Console.WriteLine(doors[4])),
                        new Trap("bridge", () => Console.WriteLine(checked(big + big))),
                        new Trap("calendar", () => Console.WriteLine(new DateOnly(2026, 2, 31))),
                        new Trap("statue", () => { })
                    ];
                    ```

                    Spring each trap inside a try block. A trap that throws nothing prints `NAME: safe`. Otherwise sort it by family, with three catch blocks: the arithmetic family, the argument family, and, last, a catch-all for the rest. Each prints the name, the family and the real class, such as `pit: arithmetic (DivideByZeroException)`, and adds 1 to that family's count. At the end, print the counts:

                    ```text
                    pit: arithmetic (DivideByZeroException)
                    rune: other (FormatException)
                    door: other (IndexOutOfRangeException)
                    bridge: arithmetic (OverflowException)
                    calendar: argument (ArgumentOutOfRangeException)
                    statue: safe
                    Arithmetic 2, argument 1, other 2, safe 1
                    ```
                    """,
                ExpectedOutput = "pit: arithmetic (DivideByZeroException)\nrune: other (FormatException)\ndoor: other (IndexOutOfRangeException)\nbridge: arithmetic (OverflowException)\ncalendar: argument (ArgumentOutOfRangeException)\nstatue: safe\nArithmetic 2, argument 1, other 2, safe 1",
                MustContain = ["record Trap(string Name, Action Spring)", "catch (ArithmeticException ex)", "catch (ArgumentException ex)", "catch (Exception ex)"],
                MustNotContain = ["Arithmetic 2", "(DivideByZeroException)"],
                Hint = "Four counters before the loop. In the try block, call trap.Spring(), then print the safe line and count it: that line is only reached when nothing was thrown. The catch-all goes last.",
                Solution = """
                    int depth = 0;
                    int[] doors = [1, 2, 3];
                    int big = 2_000_000_000;

                    List<Trap> traps =
                    [
                        new Trap("pit", () => Console.WriteLine(10 / depth)),
                        new Trap("rune", () => Console.WriteLine(int.Parse("rune"))),
                        new Trap("door", () => Console.WriteLine(doors[4])),
                        new Trap("bridge", () => Console.WriteLine(checked(big + big))),
                        new Trap("calendar", () => Console.WriteLine(new DateOnly(2026, 2, 31))),
                        new Trap("statue", () => { })
                    ];

                    int arithmetic = 0;
                    int argument = 0;
                    int other = 0;
                    int safe = 0;

                    foreach (Trap trap in traps)
                    {
                        try
                        {
                            trap.Spring();
                            Console.WriteLine($"{trap.Name}: safe");
                            safe++;
                        }
                        catch (ArithmeticException ex)
                        {
                            Console.WriteLine($"{trap.Name}: arithmetic ({ex.GetType().Name})");
                            arithmetic++;
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"{trap.Name}: argument ({ex.GetType().Name})");
                            argument++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"{trap.Name}: other ({ex.GetType().Name})");
                            other++;
                        }
                    }

                    Console.WriteLine($"Arithmetic {arithmetic}, argument {argument}, other {other}, safe {safe}");

                    record Trap(string Name, Action Spring);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.1.5.d1",
                Prompt = """
                    The jeweller's two sums can each go wrong in a different way, but the catch block only catches dividing by zero, so the second sum crashes the program with `OverflowException: Arithmetic operation resulted in an overflow.` Both are problems with a sum. Catch the family they share, so it prints:

                    ```text
                    Bad sum: DivideByZeroException
                    Bad sum: OverflowException
                    ```
                    """,
                BrokenCode = """
                    int rings = 0;
                    int price = 1_500_000_000;

                    try
                    {
                        Console.WriteLine(3000 / rings);
                    }
                    catch (DivideByZeroException ex)
                    {
                        Console.WriteLine($"Bad sum: {ex.GetType().Name}");
                    }

                    try
                    {
                        Console.WriteLine(checked(price * 2));
                    }
                    catch (DivideByZeroException ex)
                    {
                        Console.WriteLine($"Bad sum: {ex.GetType().Name}");
                    }
                    """,
                ExpectedOutput = "Bad sum: DivideByZeroException\nBad sum: OverflowException",
                Hint = "DivideByZeroException and OverflowException are both derived from ArithmeticException. A catch block for that class catches either.",
                Solution = """
                    int rings = 0;
                    int price = 1_500_000_000;

                    try
                    {
                        Console.WriteLine(3000 / rings);
                    }
                    catch (ArithmeticException ex)
                    {
                        Console.WriteLine($"Bad sum: {ex.GetType().Name}");
                    }

                    try
                    {
                        Console.WriteLine(checked(price * 2));
                    }
                    catch (ArithmeticException ex)
                    {
                        Console.WriteLine($"Bad sum: {ex.GetType().Name}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does catch (ArgumentException) catch?",
                null,
                ["An ArgumentException, and every exception derived from it, such as ArgumentOutOfRangeException", "Only exceptions whose class is exactly ArgumentException", "Every exception", "Only exceptions thrown with a parameter's name"],
                0,
                "Catching a class catches every class derived from it, just as a Monster variable can hold a Wolf. ArgumentNullException and ArgumentOutOfRangeException are both derived from ArgumentException."),
            new QuizQuestion(
                "Which class are DivideByZeroException and OverflowException both derived from?",
                null,
                ["ArithmeticException", "FormatException", "ArgumentException", "InvalidOperationException"],
                0,
                "Both are problems with a sum, so .NET puts them in the arithmetic family. One catch (ArithmeticException) block catches either."),
            new QuizQuestion(
                "Why doesn't this compile?",
                "try\n{\n    Console.WriteLine(10 / int.Parse(\"0\"));\n}\ncatch (ArithmeticException)\n{\n    Console.WriteLine(\"Bad sum.\");\n}\ncatch (DivideByZeroException)\n{\n    Console.WriteLine(\"Nobody to pay.\");\n}",
                ["CS0160: the ArithmeticException block catches every DivideByZeroException first, so the block below could never run", "CS0155: DivideByZeroException isn't an exception", "Two catch blocks can't both be in the arithmetic family", "int.Parse can't be used inside a try block"],
                0,
                "Catch blocks are checked from the top. A base class's block above a derived class's leaves the derived one nothing to catch, and C# refuses to compile a block that can never run. Put DivideByZeroException first."),
            new QuizQuestion(
                "Why catch FormatException rather than SystemException around int.Parse?",
                null,
                ["SystemException also catches nearly every bug .NET can report, which the catch block would then hide", "SystemException can't be caught", "FormatException is faster to catch", "Because int.Parse only throws SystemException"],
                0,
                "SystemException is high up the tree, so it catches NullReferenceException, IndexOutOfRangeException and many more. Catch the narrowest class that covers what you expect and can deal with."),
            new QuizQuestion(
                "What's at the top of every exception's family tree, just below object?",
                null,
                ["Exception", "SystemException", "ArgumentException", "ErrorException"],
                0,
                "Every exception class is derived from Exception, directly or through others, which is why catch (Exception) is the catch-all. Exception itself is derived from object, like every class."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.5.c1", "What is the exception hierarchy?", "The family tree of exception classes, all derived from Exception. Catching a class catches every class derived from it."),
            new RecapCard("4.1.5.c2", "What does catch (ArithmeticException) catch?", "DivideByZeroException and OverflowException, and any other exception derived from ArithmeticException."),
            new RecapCard("4.1.5.c3", "In what order do catch blocks for related classes go?", "Derived classes first, base classes after. A base class's block above a derived one's is error CS0160."),
            new RecapCard("4.1.5.c4", "How do you find an exception's base class in code?", "ex.GetType().BaseType gives the Type of the class it's derived from, or null above object."),
        ],
    };

    private static LessonContent ThrowStoppingOnPurpose() => new()
    {
        LessonId = "4.1.6",
        Concept = """
            Every exception so far came from .NET. Your own methods can throw them too. To **throw** is to stop a method on purpose with an exception: `throw new InvalidOperationException("The flask is empty.");`. The method stops on that line, and the exception travels back through the calls exactly like one of .NET's, to be caught or to end the program.

            **Why you'd want it.** Earlier units promised this. A method handed negative damage (unit 2.2), a setter handed nonsense (unit 2.3), a constructor that should refuse to make an object (unit 2.4), a switch arm for a case nobody planned for (unit 2.18): each can only happen if some code has a bug. Quietly clamping or ignoring the value hides that bug. Throwing stops right there, and says what was wrong and with what value.

            Think of a referee's whistle. Play stops at once, and everyone hears why.

            **The smallest program:**

            ```
            Flask flask = new Flask(1);
            flask.Drink();
            try
            {
                flask.Drink();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"You can't: {ex.Message}");
            }

            class Flask(int sips)
            {
                public int Sips { get; private set; } = sips;

                public void Drink()
                {
                    if (Sips == 0)
                    {
                        throw new InvalidOperationException("The flask is empty.");
                    }

                    Sips--;
                    Console.WriteLine($"You drink. Sips left: {Sips}");
                }
            }
            ```

            ```text
            You drink. Sips left: 0
            You can't: The flask is empty.
            ```

            **Piece by piece:**

            - `new InvalidOperationException("The flask is empty.")` makes an exception object, with its message, like making any other object.
            - `throw` hands it back. The method stops there, like a return, but with an exception instead of an answer: `Sips--` and the WriteLine never run.
            - The caller catches it like any exception from .NET, and its Message is the text you gave it.

            **Which class to throw.** Pick the .NET class that says what kind of problem it is:

            - ArgumentException: an argument the method can't use, such as a blank name.
            - ArgumentOutOfRangeException: a number outside what's allowed, such as negative damage. Its constructor takes the parameter's name first, then the message: `new ArgumentOutOfRangeException("damage", "Damage can't be negative.")`. Its Message ends with the name: `Damage can't be negative. (Parameter 'damage')`.
            - InvalidOperationException: the object can't do it right now, such as drinking from an empty flask or attacking a foe that's already down.
            - NotImplementedException: a stub (lesson 1.19.3) that isn't written yet.

            Never throw Exception itself, which is too vague for anyone to catch sensibly. And never throw NullReferenceException or IndexOutOfRangeException: Microsoft's guidelines keep those for .NET, which throws them when it finds a bug.

            **A good message.** It's a sentence that says what was wrong, with the value that caused it: `$"Damage can't be negative: {damage}."`.

            **throw in an expression.** A throw can also stand where a value is expected, in three places: after `??`, as one side of `? :`, and as the body of `=>`, including a switch arm:

            ```
            string name = typed ?? throw new ArgumentException("No name was typed.");

            int Bonus(string rank) => rank switch
            {
                "squire" => 1,
                "knight" => 3,
                _ => throw new ArgumentException($"Unknown rank: {rank}."),
            };
            ```

            **Throw for bugs, not for play.** Throw when something should never happen if the code is right: negative damage, a rank that isn't in your own data, a stub. Don't throw for what happens all the time in normal play, such as not having enough gold: a bool, a Try method or a result (lesson 2.18.4) suits that better. A method handed text it can't read is in between: int.Parse throws, and so can a command reader of your own, as long as something catches it. Unit 4.2 goes deeper.

            **The rules:**

            1. Write `throw new`, the exception's class, and a message in brackets.
            2. Pick the class that names the problem.
            3. Say what was wrong, and with what value.
            4. Throw for what can only be a bug; answer ordinary failures with a bool or a result.

            **Common mistakes:**

            - Throwing something that isn't an exception, such as `throw "The flask is empty.";`: **CS0155**, The type caught or thrown must be derived from System.Exception.
            - `new ArgumentOutOfRangeException("Damage can't be negative.")`, with one string. That string is taken as the parameter's name, so the Message is `Specified argument was out of the range of valid values. (Parameter 'Damage can't be negative.')`.
            - Code after a throw in the same block. It can never run: warning **CS0162**, Unreachable code detected.
            - Throwing for ordinary play, so every caller needs a try block for something that isn't a problem.
            """,
        UnderTheHood = """
            **Like .NET's own.** int.Parse does exactly this inside: when the text isn't a number, it makes a FormatException and throws it. There's nothing special about .NET's exceptions; yours travel, get caught, and run finally blocks on the way, just the same.

            **A constructor that throws.** If a constructor throws, `new` never gives back an object, so nothing gets a half-made hero. That's how a class makes sure every object it makes follows its rules.

            **Where it started.** The exception remembers where it was thrown. That's the top of its stack trace, which lesson 4.1.10 reads, so the line with your throw is the first place it points to.

            **throw as an expression.** It came in C# 7. Before that, `typed ?? throw ...` had to be an if and a throw statement. You'll meet both in real code.

            **Not yet: throw on its own.** Inside a catch block, `throw;` with no exception after it does something different, and lesson 4.1.9 explains it.
            """,
        Examples =
        [
            new WorkedExample(
                "The empty flask",
                """
                Flask flask = new Flask(1);
                flask.Drink();
                try
                {
                    flask.Drink();
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"You can't: {ex.Message}");
                }

                class Flask(int sips)
                {
                    public int Sips { get; private set; } = sips;

                    public void Drink()
                    {
                        if (Sips == 0)
                        {
                            throw new InvalidOperationException("The flask is empty.");
                        }

                        Sips--;
                        Console.WriteLine($"You drink. Sips left: {Sips}");
                    }
                }
                """,
                """
                This prints:

                ```text
                You drink. Sips left: 0
                You can't: The flask is empty.
                ```

                The program from the Concept. The first Drink finds a sip, drinks it and prints. The second finds Sips is 0, so it throws: the method stops on that line, and Sips stays 0. The caller's catch block catches the InvalidOperationException, and its Message is the text written in the throw.

                InvalidOperationException fits because there's nothing wrong with what Drink was given: it was given nothing. The flask just can't do it now.

                **Try this:** take the try and catch away, leaving the second `flask.Drink();` on its own. The program crashes with `InvalidOperationException: The flask is empty.`: your message, in Sharpen's crash report.
                """),
            new WorkedExample(
                "A constructor that refuses",
                """
                try
                {
                    Item sword = new Item("Sword", 40);
                    Console.WriteLine($"{sword.Name}: {sword.Price} gold");

                    Item cursed = new Item("Cursed ring", -5);
                    Console.WriteLine($"{cursed.Name}: {cursed.Price} gold");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Not added: {ex.Message}");
                }

                class Item
                {
                    public Item(string name, int price)
                    {
                        if (price < 0)
                        {
                            throw new ArgumentOutOfRangeException("price", $"A price can't be negative: {price}.");
                        }

                        Name = name;
                        Price = price;
                    }

                    public string Name { get; }
                    public int Price { get; }
                }
                """,
                """
                This prints:

                ```text
                Sword: 40 gold
                Not added: A price can't be negative: -5. (Parameter 'price')
                ```

                The constructor checks its price first. 40 is fine, so the sword is made. For the cursed ring, the constructor throws before setting anything, so `new` never gives back an object: cursed never gets a value, and the line that would print it never runs.

                ArgumentOutOfRangeException takes the parameter's name first, then the message, and its Message puts the two together, with the name in brackets at the end.

                **Try this:** delete the first argument, `"price", `, so only the message is left. The Message turns into `Specified argument was out of the range of valid values.`, with your sentence in the brackets where the parameter's name should be.
                """),
            new WorkedExample(
                "A switch arm that stops",
                """
                Console.WriteLine(Bonus("squire"));
                Console.WriteLine(Bonus("knight"));

                try
                {
                    Console.WriteLine(Bonus("dragon"));
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                int Bonus(string rank) => rank switch
                {
                    "squire" => 1,
                    "knight" => 3,
                    _ => throw new ArgumentException($"Unknown rank: {rank}."),
                };
                """,
                """
                This prints:

                ```text
                1
                3
                Unknown rank: dragon.
                ```

                The ranks come from the game's own data, so a rank that isn't in the switch means the data has a mistake. Instead of making up a bonus of 0, the `_` arm throws, naming the rank it didn't expect.

                The throw stands where a value would go, so it's a throw expression. A switch expression must give back an int from every arm, and a throw counts, because an arm that throws never needs to give back anything.

                **Try this:** add a `"lord" => 5,` arm above `_`, and call `Bonus("lord")`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Half(10));
                Console.WriteLine(Half(-4));
                Console.WriteLine("Done");

                int Half(int gold)
                {
                    if (gold < 0)
                    {
                        throw new ArgumentException("Gold can't be negative.");
                    }

                    return gold / 2;
                }
                """,
                "What happens?",
                ["It prints 5, then crashes with ArgumentException: Gold can't be negative.", "It prints 5, -2 and Done", "It prints 5 and Done", "It crashes before printing anything"],
                0,
                "Half(10) gives back 5. Half(-4) throws, nothing catches it, and so the program ends with your message in the report. Done never prints."),
            new PredictQuestion(
                """
                Item? found = null;
                try
                {
                    found = new Item(-5);
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("Refused.");
                }

                Console.WriteLine(found is null);

                class Item
                {
                    public Item(int price)
                    {
                        if (price < 0)
                        {
                            throw new ArgumentException("No negative prices.");
                        }
                    }
                }
                """,
                "What does this print?",
                ["Refused., then True", "Refused., then False", "True", "Refused."],
                0,
                "The constructor throws, so new never gives back an object, and found keeps its null. The catch block prints Refused., and then the last line prints True."),
            new PredictQuestion(
                """
                string Speed(string mount) => mount switch
                {
                    "horse" => "fast",
                    "mule" => "steady",
                    _ => throw new ArgumentException($"No such mount: {mount}."),
                };

                try
                {
                    Console.WriteLine(Speed("mule"));
                    Console.WriteLine(Speed("griffin"));
                    Console.WriteLine(Speed("horse"));
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                """,
                "What does this print?",
                ["steady, then No such mount: griffin.", "steady, No such mount: griffin. and fast", "steady and fast", "No such mount: griffin."],
                0,
                "The mule is fine. The griffin hits the _ arm, which throws, so the rest of the try block, the horse, is skipped. The catch block prints the message."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.6.e1",
                Tier = ExerciseTier.Core,
                Title = "An empty quiver",
                Prompt = """
                    Write a class `Quiver` with an `int Arrows` property that only the class can set, given by its constructor, and a method `void Shoot()`. Shoot throws an InvalidOperationException with the message `The quiver is empty.` when there are no arrows; otherwise it takes one away and prints `You shoot. Arrows left: N`.

                    Make a quiver with 2 arrows, and shoot three times in a for loop, each inside a try block that catches the InvalidOperationException and prints `Can't shoot:` and its Message:

                    ```text
                    You shoot. Arrows left: 1
                    You shoot. Arrows left: 0
                    Can't shoot: The quiver is empty.
                    ```
                    """,
                ExpectedOutput = "You shoot. Arrows left: 1\nYou shoot. Arrows left: 0\nCan't shoot: The quiver is empty.",
                MustContain = ["class Quiver", "void Shoot()", "throw new InvalidOperationException(", "catch (InvalidOperationException ex)"],
                Hint = "Copy the shape of the flask: an if at the top of Shoot that throws when Arrows is 0, then the work. The message you throw is the one the catch block prints.",
                Solution = """
                    Quiver quiver = new Quiver(2);
                    for (int shot = 1; shot <= 3; shot++)
                    {
                        try
                        {
                            quiver.Shoot();
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"Can't shoot: {ex.Message}");
                        }
                    }

                    class Quiver(int arrows)
                    {
                        public int Arrows { get; private set; } = arrows;

                        public void Shoot()
                        {
                            if (Arrows == 0)
                            {
                                throw new InvalidOperationException("The quiver is empty.");
                            }

                            Arrows--;
                            Console.WriteLine($"You shoot. Arrows left: {Arrows}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.6.e2",
                Tier = ExerciseTier.Core,
                Title = "No negative damage",
                Prompt = """
                    Write a method `int HealthAfter(int health, int damage)` that throws an ArgumentException with the message `Damage can't be negative: N.` when damage is below 0, and otherwise gives back health minus damage, never below 0.

                    Print the health after 12 damage and after -5 damage, both from 30, inside one try block that catches the ArgumentException and prints its Message:

                    ```text
                    Health: 18
                    Damage can't be negative: -5.
                    ```
                    """,
                ExpectedOutput = "Health: 18\nDamage can't be negative: -5.",
                MustContain = ["int HealthAfter(int health, int damage)", "throw new ArgumentException("],
                MustNotContain = ["Health: 18", "negative: -5"],
                Hint = "A guard at the top: if (damage < 0), throw new ArgumentException($\"Damage can't be negative: {damage}.\"). After it, return Math.Max(0, health - damage).",
                Solution = """
                    try
                    {
                        Console.WriteLine($"Health: {HealthAfter(30, 12)}");
                        Console.WriteLine($"Health: {HealthAfter(30, -5)}");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    int HealthAfter(int health, int damage)
                    {
                        if (damage < 0)
                        {
                            throw new ArgumentException($"Damage can't be negative: {damage}.");
                        }

                        return Math.Max(0, health - damage);
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A setter that speaks up",
                Prompt = """
                    Levels run from 1 to 60, and this setter quietly ignores anything else, so the bug that tried to set level 99 goes unnoticed. Make the setter throw an ArgumentOutOfRangeException instead, with the parameter's name `value` first and the message `Levels run from 1 to 60, not N.` second. Then it prints:

                    ```text
                    Level 12
                    Levels run from 1 to 60, not 99. (Parameter 'value')
                    Level 12
                    ```
                    """,
                StarterCode = """
                    Hero ayla = new Hero();
                    ayla.Level = 12;
                    Console.WriteLine($"Level {ayla.Level}");

                    try
                    {
                        ayla.Level = 99;
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    Console.WriteLine($"Level {ayla.Level}");

                    class Hero
                    {
                        private int _level = 1;

                        public int Level
                        {
                            get => _level;
                            set
                            {
                                if (value >= 1 && value <= 60)
                                {
                                    _level = value;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Level 12\nLevels run from 1 to 60, not 99. (Parameter 'value')\nLevel 12",
                MustContain = ["throw new ArgumentOutOfRangeException(\"value\","],
                Hint = "Turn the check round into a guard: if value is below 1 or above 60, throw. The line after it sets _level, and only runs for a good value.",
                Solution = """
                    Hero ayla = new Hero();
                    ayla.Level = 12;
                    Console.WriteLine($"Level {ayla.Level}");

                    try
                    {
                        ayla.Level = 99;
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    Console.WriteLine($"Level {ayla.Level}");

                    class Hero
                    {
                        private int _level = 1;

                        public int Level
                        {
                            get => _level;
                            set
                            {
                                if (value < 1 || value > 60)
                                {
                                    throw new ArgumentOutOfRangeException("value", $"Levels run from 1 to 60, not {value}.");
                                }

                                _level = value;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.6.e4",
                Tier = ExerciseTier.Core,
                Title = "No such mount",
                Prompt = """
                    Write a method `int Speed(string mount)` with a switch expression: `horse` is 8, `mule` is 5, and any other mount throws an ArgumentException with the message `No such mount: MOUNT.` from the `_` arm.

                    Loop over `string[] mounts = ["horse", "griffin", "mule"];`, printing each speed inside a try block that catches the ArgumentException and prints its Message:

                    ```text
                    horse: 8
                    No such mount: griffin.
                    mule: 5
                    ```
                    """,
                ExpectedOutput = "horse: 8\nNo such mount: griffin.\nmule: 5",
                MustContain = ["int Speed(string mount)", "_ => throw new ArgumentException("],
                MustNotContain = ["No such mount: griffin"],
                Hint = "The _ arm can be a throw expression: _ => throw new ArgumentException($\"No such mount: {mount}.\"). Put the try block inside the loop, so the mule still gets its turn.",
                Solution = """
                    string[] mounts = ["horse", "griffin", "mule"];
                    foreach (string mount in mounts)
                    {
                        try
                        {
                            Console.WriteLine($"{mount}: {Speed(mount)}");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }

                    int Speed(string mount) => mount switch
                    {
                        "horse" => 8,
                        "mule" => 5,
                        _ => throw new ArgumentException($"No such mount: {mount}."),
                    };
                    """,
            },
            new Exercise
            {
                Id = "4.1.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the locked door",
                Prompt = """
                    Without looking back, write a class `Door` with a `bool IsLocked` property that only the class can set, starting as true, and two methods:

                    - `void Open()` throws an InvalidOperationException with the message `The door is locked.` while it's locked, and otherwise prints `The door swings open.`;
                    - `void Unlock()` sets IsLocked to false and prints `Click.`

                    Try to open a door, unlock it, then open it again. Each Open goes in a try block that catches the InvalidOperationException and prints its Message:

                    ```text
                    The door is locked.
                    Click.
                    The door swings open.
                    ```
                    """,
                ExpectedOutput = "The door is locked.\nClick.\nThe door swings open.",
                MustContain = ["class Door", "void Open()", "void Unlock()", "throw new InvalidOperationException("],
                MustNotContain = ["Console.WriteLine(\"The door is locked.\")"],
                Hint = "public bool IsLocked { get; private set; } = true;. Open starts with a guard that throws while IsLocked is true. The message comes out through ex.Message in the catch block.",
                Solution = """
                    Door door = new Door();
                    try
                    {
                        door.Open();
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    door.Unlock();

                    try
                    {
                        door.Open();
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    class Door
                    {
                        public bool IsLocked { get; private set; } = true;

                        public void Open()
                        {
                            if (IsLocked)
                            {
                                throw new InvalidOperationException("The door is locked.");
                            }

                            Console.WriteLine("The door swings open.");
                        }

                        public void Unlock()
                        {
                            IsLocked = false;
                            Console.WriteLine("Click.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A hero needs a name",
                Prompt = """
                    Console.ReadLine gives back null when there's nothing left to read. Write a class `Hero` whose constructor takes a `string? name` and sets a `string Name` property with `name ?? throw new ArgumentException("A hero needs a name.")`, so a hero without a name can't exist.

                    Read two heroes with `new Hero(Console.ReadLine())`, printing `NAME joins the party.` after each, all inside one try block that catches the ArgumentException and prints its Message. The check types `Ayla` and then nothing more:

                    ```text
                    Ayla joins the party.
                    A hero needs a name.
                    ```
                    """,
                ExpectedOutput = "Ayla joins the party.\nA hero needs a name.",
                Input = ["Ayla"],
                MustContain = ["class Hero", "string? name", "?? throw new ArgumentException("],
                Hint = "In the constructor, Name = name ?? throw new ArgumentException(\"A hero needs a name.\");. ?? gives back name when it isn't null, and throws when it is.",
                Solution = """
                    try
                    {
                        Hero first = new Hero(Console.ReadLine());
                        Console.WriteLine($"{first.Name} joins the party.");

                        Hero second = new Hero(Console.ReadLine());
                        Console.WriteLine($"{second.Name} joins the party.");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    class Hero
                    {
                        public Hero(string? name)
                        {
                            Name = name ?? throw new ArgumentException("A hero needs a name.");
                        }

                        public string Name { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The name goes first",
                Prompt = """
                    This prints `Specified argument was out of the range of valid values. (Parameter 'Gold can't be negative.')`. The one string was taken as the parameter's name. Give the constructor the name `amount` first and the message second, so it prints:

                    ```text
                    Gold can't be negative. (Parameter 'amount')
                    ```
                    """,
                StarterCode = """
                    try
                    {
                        Spend(-10);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    void Spend(int amount)
                    {
                        if (amount < 0)
                        {
                            throw new ArgumentOutOfRangeException("Gold can't be negative.");
                        }

                        Console.WriteLine($"You spend {amount} gold.");
                    }
                    """,
                ExpectedOutput = "Gold can't be negative. (Parameter 'amount')",
                MustContain = ["throw new ArgumentOutOfRangeException(\"amount\","],
                Hint = "ArgumentOutOfRangeException(\"amount\", \"Gold can't be negative.\"): the parameter's name, a comma, then the message.",
                Solution = """
                    try
                    {
                        Spend(-10);
                    }
                    catch (ArgumentOutOfRangeException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    void Spend(int amount)
                    {
                        if (amount < 0)
                        {
                            throw new ArgumentOutOfRangeException("amount", "Gold can't be negative.");
                        }

                        Console.WriteLine($"You spend {amount} gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The duel's referee",
                Prompt = """
                    Write a class `Duel` with a primary constructor `(string first, int firstHealth, string second, int secondHealth)`, keeping each fighter's health in a private field, and:

                    - `bool IsOver`, true once either fighter's health is 0;
                    - `string State()`, which gives back a line such as `Ayla 30, Bram 15`;
                    - `void Strike(string attacker, int damage)`, which takes the damage off the other fighter, never below 0. It checks, in this order: a duel that's over throws an InvalidOperationException, `The duel is over.`; negative damage throws an ArgumentOutOfRangeException for `damage`, `Damage can't be negative: N.`; and an attacker who isn't in the duel throws an ArgumentException, `NAME isn't in this duel.`

                    Ayla starts with 30 and Bram with 25. Run these strikes in a foreach, printing State() after each that works:

                    ```
                    (string Attacker, int Damage)[] strikes = [("Ayla", 10), ("Cole", 5), ("Bram", -3), ("Bram", 12), ("Ayla", 20), ("Bram", 4)];
                    ```

                    Catch the argument family with `Foul:` and the Message, and the InvalidOperationException with `Too late:` and the Message:

                    ```text
                    Ayla 30, Bram 15
                    Foul: Cole isn't in this duel.
                    Foul: Damage can't be negative: -3. (Parameter 'damage')
                    Ayla 18, Bram 15
                    Ayla 18, Bram 0
                    Too late: The duel is over.
                    ```
                    """,
                ExpectedOutput = "Ayla 30, Bram 15\nFoul: Cole isn't in this duel.\nFoul: Damage can't be negative: -3. (Parameter 'damage')\nAyla 18, Bram 15\nAyla 18, Bram 0\nToo late: The duel is over.",
                MustContain = ["class Duel", "void Strike(string attacker, int damage)", "throw new InvalidOperationException(", "throw new ArgumentOutOfRangeException(\"damage\",", "throw new ArgumentException(", "catch (ArgumentException ex)"],
                MustNotContain = ["Ayla 30, Bram 15", "Foul: Cole"],
                Hint = "One catch (ArgumentException ex) catches the ArgumentOutOfRangeException too, because it's in the same family. In Strike, the guards come first; then an if and else if for each fighter, and an else that throws for anyone else.",
                Solution = """
                    Duel duel = new Duel("Ayla", 30, "Bram", 25);
                    (string Attacker, int Damage)[] strikes = [("Ayla", 10), ("Cole", 5), ("Bram", -3), ("Bram", 12), ("Ayla", 20), ("Bram", 4)];

                    foreach ((string attacker, int damage) in strikes)
                    {
                        try
                        {
                            duel.Strike(attacker, damage);
                            Console.WriteLine(duel.State());
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Foul: {ex.Message}");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"Too late: {ex.Message}");
                        }
                    }

                    class Duel(string first, int firstHealth, string second, int secondHealth)
                    {
                        private int _firstHealth = firstHealth;
                        private int _secondHealth = secondHealth;

                        public bool IsOver => _firstHealth == 0 || _secondHealth == 0;

                        public string State() => $"{first} {_firstHealth}, {second} {_secondHealth}";

                        public void Strike(string attacker, int damage)
                        {
                            if (IsOver)
                            {
                                throw new InvalidOperationException("The duel is over.");
                            }

                            if (damage < 0)
                            {
                                throw new ArgumentOutOfRangeException("damage", $"Damage can't be negative: {damage}.");
                            }

                            if (attacker == first)
                            {
                                _secondHealth = Math.Max(0, _secondHealth - damage);
                            }
                            else if (attacker == second)
                            {
                                _firstHealth = Math.Max(0, _firstHealth - damage);
                            }
                            else
                            {
                                throw new ArgumentException($"{attacker} isn't in this duel.");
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
                Id = "4.1.6.d1",
                Prompt = """
                    This crashes with `NotImplementedException: The method or operation is not implemented.`. Damage is a stub that was never finished. Write its body: might × 2 − armour, but never less than 1. It should print:

                    ```text
                    Ayla deals 14 damage.
                    Bram deals 1 damage.
                    ```
                    """,
                BrokenCode = """
                    Console.WriteLine($"Ayla deals {Damage(9, 4)} damage.");
                    Console.WriteLine($"Bram deals {Damage(3, 10)} damage.");

                    int Damage(int might, int armour)
                    {
                        throw new NotImplementedException();
                    }
                    """,
                ExpectedOutput = "Ayla deals 14 damage.\nBram deals 1 damage.",
                Hint = "Replace the throw with the real rule: Math.Max(1, might * 2 - armour).",
                Solution = """
                    Console.WriteLine($"Ayla deals {Damage(9, 4)} damage.");
                    Console.WriteLine($"Bram deals {Damage(3, 10)} damage.");

                    int Damage(int might, int armour) => Math.Max(1, might * 2 - armour);
                    """,
            },
            new DebugDrill
            {
                Id = "4.1.6.d2",
                Prompt = """
                    This doesn't compile: **CS0155**, The type caught or thrown must be derived from System.Exception. A string isn't an exception. Throw an InvalidOperationException with the same message, so it prints:

                    ```text
                    You drink.
                    The flask is empty.
                    ```
                    """,
                BrokenCode = """
                    Flask flask = new Flask();
                    try
                    {
                        flask.Drink();
                        flask.Drink();
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    class Flask
                    {
                        private int _sips = 1;

                        public void Drink()
                        {
                            if (_sips == 0)
                            {
                                throw "The flask is empty.";
                            }

                            _sips--;
                            Console.WriteLine("You drink.");
                        }
                    }
                    """,
                ExpectedOutput = "You drink.\nThe flask is empty.",
                Hint = "throw needs an exception object: throw new InvalidOperationException(\"The flask is empty.\");.",
                Solution = """
                    Flask flask = new Flask();
                    try
                    {
                        flask.Drink();
                        flask.Drink();
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    class Flask
                    {
                        private int _sips = 1;

                        public void Drink()
                        {
                            if (_sips == 0)
                            {
                                throw new InvalidOperationException("The flask is empty.");
                            }

                            _sips--;
                            Console.WriteLine("You drink.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does throw new InvalidOperationException(\"The flask is empty.\") do?",
                null,
                ["Stops the method there, and sends the exception back through the calls until something catches it", "Prints The flask is empty. and carries on", "Gives back null from the method", "Only works inside a try block"],
                0,
                "throw ends the method on that line, like a return with an exception instead of an answer. The exception travels back like any of .NET's, to a catch block or to the end of the program."),
            new QuizQuestion(
                "The hero tries to drink from an empty flask. Which exception fits best?",
                null,
                ["InvalidOperationException", "ArgumentException", "NullReferenceException", "Exception"],
                0,
                "Nothing is wrong with what Drink was given; the flask just can't do it now. That's what InvalidOperationException means. Never throw NullReferenceException or plain Exception yourself."),
            new QuizQuestion(
                "What's wrong with this?",
                "throw new ArgumentOutOfRangeException(\"Damage can't be negative.\");",
                ["The one string is taken as the parameter's name, so the message isn't yours", "Nothing: the message is Damage can't be negative.", "It doesn't compile without a second argument", "ArgumentOutOfRangeException can't be thrown by your own code"],
                0,
                "ArgumentOutOfRangeException's constructor takes the parameter's name first. With one string, the Message is the default sentence with your text in the brackets. Write the name, then the message."),
            new QuizQuestion(
                "When should a method not throw?",
                null,
                ["When the failure is a normal part of play, such as not having enough gold", "When the value can only have come from a bug", "When a constructor is handed a negative price", "When a stub isn't written yet"],
                0,
                "Throw for what should never happen if the code is right. Ordinary failures, like a player short of gold, are better answered with a bool or a result, so the game just carries on."),
            new QuizQuestion(
                "Which line uses throw as an expression?",
                null,
                ["string name = typed ?? throw new ArgumentException(\"No name.\");", "throw new ArgumentException(\"No name.\");", "catch (ArgumentException ex)", "return new ArgumentException(\"No name.\");"],
                0,
                "After ??, the throw stands where a value would be: if typed is null, there's no value to give, and the exception is thrown instead. The second line is an ordinary throw statement, and the last makes an exception without throwing it."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.6.c1", "What does it mean to throw?", "To stop a method on purpose with an exception, written throw new SomeException(\"why\"), handing the problem to whoever called it."),
            new RecapCard("4.1.6.c2", "Which exception fits an object that can't do something right now?", "InvalidOperationException, such as for drinking from an empty flask. A bad argument is an ArgumentException, or ArgumentOutOfRangeException for a number."),
            new RecapCard("4.1.6.c3", "Where can throw stand in for a value?", "After ??, as one side of ? :, and as the body of =>, including a switch arm such as _ => throw new ArgumentException(...)."),
            new RecapCard("4.1.6.c4", "When should you throw, and when not?", "Throw for what can only be a bug, such as negative damage. Answer ordinary failures, such as not enough gold, with a bool or a result."),
        ],
    };

    private static LessonContent YourOwnExceptionTypes() => new()
    {
        LessonId = "4.1.7",
        Concept = """
            .NET's exceptions name problems in general terms: an argument was wrong, a key wasn't there, an object couldn't do something. Your game has problems of its own: an item id the item table doesn't have, a quest that can't be found, a save from a newer version of the game. A **custom exception** is an exception class of your own, derived from Exception, whose name says exactly what went wrong, and which can carry the details with it.

            **Why you'd want it.** Emberfall keeps its content in master tables, joined by ids (Part 3's project). When a loot table names an item id that the item table doesn't have, that's a mistake in the game's data. A KeyNotFoundException from deep inside says only that some key wasn't there. An UnknownItemException says what kind of thing is missing, and carries the id, so the code that catches it can say exactly which row to fix.

            Think of a doctor's note. "Unwell" tells the school nothing it can act on. "Broken wrist, no writing for a month" tells it what happened and what to do.

            **The smallest program:**

            ```
            Dictionary<string, string> items = new()
            {
                ["I-001"] = "Iron sword",
                ["I-002"] = "Healing draught",
            };

            try
            {
                Console.WriteLine(Find("I-001"));
                Console.WriteLine(Find("I-042"));
            }
            catch (UnknownItemException ex)
            {
                Console.WriteLine($"Data error: {ex.Message}");
                Console.WriteLine($"Look for {ex.ItemId} in the loot tables.");
            }

            string Find(string id)
            {
                if (!items.TryGetValue(id, out string? name))
                {
                    throw new UnknownItemException(id);
                }

                return name;
            }

            class UnknownItemException : Exception
            {
                public UnknownItemException(string itemId)
                    : base($"No item has the id {itemId}.")
                {
                    ItemId = itemId;
                }

                public string ItemId { get; }
            }
            ```

            ```text
            Iron sword
            Data error: No item has the id I-042.
            Look for I-042 in the loot tables.
            ```

            **Piece by piece:**

            - `class UnknownItemException : Exception` makes a class derived from Exception (lesson 2.8.1). That's what makes it an exception: something you can throw and catch.
            - The name ends in Exception. Every exception in .NET does, and everyone reading C# expects it.
            - The constructor hands the message to Exception's own constructor with `: base(...)` (lesson 2.8.4). That's where Message comes from.
            - ItemId is a read-only property holding the detail. The catch block reads it directly, instead of picking it out of the message.
            - It's thrown with `throw new`, and caught by its own name, like any exception.

            **A family of your own.** Your exceptions can have a base class of their own, just like .NET's (lesson 4.1.5). With `class QuestException : Exception`, and `QuestNotFoundException` and `QuestLockedException` both derived from it, `catch (QuestException)` catches every quest problem, and a catch block above it can pick out one of them.

            **A shorter way to write one.** A primary constructor (lesson 2.4.7) can pass the message straight to the base class:

            ```
            class UnknownItemException(string itemId) : Exception($"No item has the id {itemId}.")
            {
                public string ItemId { get; } = itemId;
            }
            ```

            **When to write one.** When code that catches it needs to tell it apart from other exceptions, or needs details from it. When a .NET exception already says it, such as ArgumentException for a bad argument, use that. Don't write a class for every method.

            **The rules:**

            1. Derive from Exception, or from a .NET exception whose meaning yours narrows, such as InvalidOperationException.
            2. End the name in Exception, and make it say what went wrong.
            3. Pass a message to the base class that says what happened, with the values.
            4. Put the details a catcher needs in read-only properties.

            **Common mistakes:**

            - Leaving out `: Exception`. Then it isn't an exception, and throwing or catching it is **CS0155**, The type caught or thrown must be derived from System.Exception.
            - Not passing a message to the base class. Message is then the dull `Exception of type 'UnknownItemException' was thrown.`
            - Putting the details only in the message, so a catcher has to pick them out of the text, which breaks the moment the wording changes.
            - A property of your own called Message. Exception already has one, and yours would hide it.
            """,
        UnderTheHood = """
            **Microsoft's guidelines.** Exceptions that other people's code will use, such as in a library, usually have three constructors: one with no parameters, one with a message, and one with a message and an inner exception, which lesson 4.1.9 explains. In your own game, write the constructors you use.

            **The default message.** Exception's constructor with no message makes Message from the class's full name, which is why a forgotten message reads `Exception of type '...' was thrown.`.

            **Choosing the base class.** Derived from InvalidOperationException, an exception is caught by `catch (InvalidOperationException)` too. That's right when it really is a kind of invalid operation, and wrong when it isn't: someone else's catch block would catch it by accident.

            **The same in Unity.** From Part 5, Emberfall's rules live in plain C# classes, apart from Unity, so the exceptions you write for them work there exactly as they do here.
            """,
        Examples =
        [
            new WorkedExample(
                "An item that isn't there",
                """
                Dictionary<string, string> items = new()
                {
                    ["I-001"] = "Iron sword",
                    ["I-002"] = "Healing draught",
                };

                try
                {
                    Console.WriteLine(Find("I-001"));
                    Console.WriteLine(Find("I-042"));
                }
                catch (UnknownItemException ex)
                {
                    Console.WriteLine($"Data error: {ex.Message}");
                    Console.WriteLine($"Look for {ex.ItemId} in the loot tables.");
                }

                string Find(string id)
                {
                    if (!items.TryGetValue(id, out string? name))
                    {
                        throw new UnknownItemException(id);
                    }

                    return name;
                }

                class UnknownItemException : Exception
                {
                    public UnknownItemException(string itemId)
                        : base($"No item has the id {itemId}.")
                    {
                        ItemId = itemId;
                    }

                    public string ItemId { get; }
                }
                """,
                """
                This prints:

                ```text
                Iron sword
                Data error: No item has the id I-042.
                Look for I-042 in the loot tables.
                ```

                The program from the Concept. Find looks the id up with TryGetValue. I-001 is there, so its name is returned. I-042 isn't, so Find throws an UnknownItemException, made with the id.

                Its constructor does two jobs: `: base(...)` hands Exception the message, and the body keeps the id in ItemId. The catch block uses both: the Message to say what went wrong, and ItemId to say where to look.

                **Try this:** delete `: base($"No item has the id {itemId}.")`. It still compiles and runs, but the first catch line now says `Data error: Exception of type 'UnknownItemException' was thrown.`
                """),
            new WorkedExample(
                "A family of quest problems",
                """
                Journal journal = new Journal();
                string[] wanted = ["Q-001", "Q-002", "Q-009"];

                foreach (string id in wanted)
                {
                    try
                    {
                        Console.WriteLine(journal.Start(id, 3));
                    }
                    catch (QuestLockedException ex)
                    {
                        Console.WriteLine($"{ex.QuestId} opens at level {ex.RequiredLevel}.");
                    }
                    catch (QuestException ex)
                    {
                        Console.WriteLine($"Journal problem: {ex.Message}");
                    }
                }

                class Journal
                {
                    private readonly Dictionary<string, (string Title, int Level)> _quests = new()
                    {
                        ["Q-001"] = ("Wolves at the mill", 1),
                        ["Q-002"] = ("The drowned bell", 5),
                    };

                    public string Start(string id, int heroLevel)
                    {
                        if (!_quests.TryGetValue(id, out var quest))
                        {
                            throw new QuestNotFoundException(id);
                        }

                        if (heroLevel < quest.Level)
                        {
                            throw new QuestLockedException(id, quest.Level);
                        }

                        return $"You begin: {quest.Title}.";
                    }
                }

                class QuestException : Exception
                {
                    public QuestException(string questId, string message)
                        : base(message)
                    {
                        QuestId = questId;
                    }

                    public string QuestId { get; }
                }

                class QuestNotFoundException : QuestException
                {
                    public QuestNotFoundException(string questId)
                        : base(questId, $"No quest has the id {questId}.")
                    {
                    }
                }

                class QuestLockedException : QuestException
                {
                    public QuestLockedException(string questId, int requiredLevel)
                        : base(questId, $"{questId} needs level {requiredLevel}.")
                    {
                        RequiredLevel = requiredLevel;
                    }

                    public int RequiredLevel { get; }
                }
                """,
                """
                This prints:

                ```text
                You begin: Wolves at the mill.
                Q-002 opens at level 5.
                Journal problem: No quest has the id Q-009.
                ```

                QuestException is the family's base class, derived from Exception. It holds what every quest problem has, the quest's id. Its two derived classes each pass their own message up through `: base(...)`, and QuestLockedException adds the level the quest needs.

                The loop catches the locked quest first, because it wants that exception's RequiredLevel. Every other quest problem falls to `catch (QuestException ex)`, which catches the whole family. The two catch blocks are in the order lesson 4.1.5 needs: derived class first.

                **Try this:** call `journal.Start(id, 5)` instead. Now the drowned bell begins too, and only Q-009 is a problem.
                """),
            new WorkedExample(
                "The shorter way",
                """
                string[] save = ["name=Ayla", "level=7", "gold=lots", "potions=3"];

                try
                {
                    for (int i = 0; i < save.Length; i++)
                    {
                        string[] parts = save[i].Split('=');
                        if (parts[0] == "name")
                        {
                            Console.WriteLine($"Name: {parts[1]}");
                        }
                        else if (int.TryParse(parts[1], out int number))
                        {
                            Console.WriteLine($"{parts[0]}: {number}");
                        }
                        else
                        {
                            throw new BadSaveLineException(i + 1, save[i]);
                        }
                    }
                }
                catch (BadSaveLineException ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine($"Loading stopped at line {ex.LineNumber}.");
                }

                class BadSaveLineException(int lineNumber, string line)
                    : Exception($"Line {lineNumber} of the save is damaged: {line}")
                {
                    public int LineNumber { get; } = lineNumber;
                }
                """,
                """
                This prints:

                ```text
                Name: Ayla
                level: 7
                Line 3 of the save is damaged: gold=lots
                Loading stopped at line 3.
                ```

                A save kept as lines of text, checked line by line. Line 3's gold isn't a number, so the loop throws a BadSaveLineException with the line's number, counting from 1 as people do, and its text. Line 4 is never read.

                The exception is written with a primary constructor. Its parameters go straight to Exception's constructor, in the brackets after `: Exception`, and LineNumber is set from one of them. It's the same class as the longer way would make, in fewer lines.

                **Try this:** change `gold=lots` to `gold=120`. All four lines load, and nothing is thrown.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                try
                {
                    throw new NoMapException("Ashvale");
                }
                catch (NoMapException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                class NoMapException : Exception
                {
                    public NoMapException(string zone)
                    {
                        Zone = zone;
                    }

                    public string Zone { get; }
                }
                """,
                "What does this print?",
                ["Exception of type 'NoMapException' was thrown.", "Ashvale", "NoMapException: Ashvale", "Nothing: Message is empty"],
                0,
                "The constructor never passes a message to Exception, so Message is the default sentence made from the class's name. Zone holds Ashvale, but Message doesn't know about it. Add : base(...) to fix it."),
            new PredictQuestion(
                """
                try
                {
                    throw new QuestLockedException();
                }
                catch (QuestException)
                {
                    Console.WriteLine("A quest problem.");
                }

                class QuestException : Exception
                {
                }

                class QuestLockedException : QuestException
                {
                }
                """,
                "What does this print?",
                ["A quest problem.", "Nothing: it crashes, because the catch names a different class", "It doesn't compile: CS0160", "It doesn't compile: CS0155"],
                0,
                "QuestLockedException is derived from QuestException, so catching the base class catches it, exactly as with .NET's own families."),
            new PredictQuestion(
                """
                try
                {
                    throw new DragonAwakeException();
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.GetType().Name);
                }

                class DragonAwakeException : InvalidOperationException
                {
                }
                """,
                "What does this print?",
                ["DragonAwakeException", "InvalidOperationException", "It crashes: DragonAwakeException isn't an InvalidOperationException", "It doesn't compile: custom exceptions must be derived from Exception"],
                0,
                "A custom exception can be derived from any exception class. This one is an InvalidOperationException, so that catch block catches it, and GetType gives its real class."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.7.e1",
                Tier = ExerciseTier.Core,
                Title = "An unknown zone",
                Prompt = """
                    Write a custom exception `UnknownZoneException`, derived from Exception, whose constructor takes a `string zoneId` and passes the message `No zone has the id ID.` to the base class.

                    Then write `string ZoneName(string id)`, which looks the id up in `zones`, a dictionary holding Z01 Ashvale and Z02 Saltmarsh, with TryGetValue, and throws an UnknownZoneException when it isn't there. Print Z01 and Z09 inside a try block that catches the UnknownZoneException and prints its Message:

                    ```text
                    Z01: Ashvale
                    No zone has the id Z09.
                    ```
                    """,
                ExpectedOutput = "Z01: Ashvale\nNo zone has the id Z09.",
                MustContain = ["class UnknownZoneException : Exception", ": base(", "catch (UnknownZoneException ex)"],
                MustNotContain = ["No zone has the id Z09"],
                Hint = "Copy the shape of UnknownItemException, without a property: public UnknownZoneException(string zoneId) : base($\"No zone has the id {zoneId}.\") and an empty body.",
                Solution = """
                    Dictionary<string, string> zones = new()
                    {
                        ["Z01"] = "Ashvale",
                        ["Z02"] = "Saltmarsh",
                    };

                    try
                    {
                        Console.WriteLine($"Z01: {ZoneName("Z01")}");
                        Console.WriteLine($"Z09: {ZoneName("Z09")}");
                    }
                    catch (UnknownZoneException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    string ZoneName(string id)
                    {
                        if (!zones.TryGetValue(id, out string? name))
                        {
                            throw new UnknownZoneException(id);
                        }

                        return name;
                    }

                    class UnknownZoneException : Exception
                    {
                        public UnknownZoneException(string zoneId)
                            : base($"No zone has the id {zoneId}.")
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A recipe that names a ghost",
                Prompt = """
                    Every ingredient a recipe needs must be in the item list. Write a custom exception `UnknownIngredientException` with two read-only properties, `string Recipe` and `string Ingredient`, set by its constructor, which also passes the message `RECIPE needs INGREDIENT, which isn't an item.` to the base class.

                    Write `void CheckRecipe(Potion potion)`, which throws one for the first ingredient that isn't in `items`. Use this data, with `record Potion(string Name, string[] Needs);`:

                    ```
                    List<string> items = ["nettle", "honey", "river water", "salt"];
                    List<Potion> potions =
                    [
                        new Potion("Healing draught", ["nettle", "honey"]),
                        new Potion("Firewater", ["river water", "dragon pepper"]),
                        new Potion("Brine", ["salt", "river water"])
                    ];
                    ```

                    Check each potion inside a try block. A good one prints `NAME: fine`; a bad one is caught, and the catch block uses the properties to print `Fix RECIPE: 'INGREDIENT' isn't an item.`:

                    ```text
                    Healing draught: fine
                    Fix Firewater: 'dragon pepper' isn't an item.
                    Brine: fine
                    ```
                    """,
                ExpectedOutput = "Healing draught: fine\nFix Firewater: 'dragon pepper' isn't an item.\nBrine: fine",
                MustContain = ["class UnknownIngredientException : Exception", "public string Recipe { get; }", "public string Ingredient { get; }", "ex.Recipe", "ex.Ingredient"],
                MustNotContain = ["dragon pepper' isn't", "Firewater: '"],
                Hint = "The constructor takes (string recipe, string ingredient), passes the message with : base(...), and sets both properties in its body. CheckRecipe loops over potion.Needs and throws when !items.Contains(ingredient).",
                Solution = """
                    List<string> items = ["nettle", "honey", "river water", "salt"];
                    List<Potion> potions =
                    [
                        new Potion("Healing draught", ["nettle", "honey"]),
                        new Potion("Firewater", ["river water", "dragon pepper"]),
                        new Potion("Brine", ["salt", "river water"])
                    ];

                    foreach (Potion potion in potions)
                    {
                        try
                        {
                            CheckRecipe(potion);
                            Console.WriteLine($"{potion.Name}: fine");
                        }
                        catch (UnknownIngredientException ex)
                        {
                            Console.WriteLine($"Fix {ex.Recipe}: '{ex.Ingredient}' isn't an item.");
                        }
                    }

                    void CheckRecipe(Potion potion)
                    {
                        foreach (string ingredient in potion.Needs)
                        {
                            if (!items.Contains(ingredient))
                            {
                                throw new UnknownIngredientException(potion.Name, ingredient);
                            }
                        }
                    }

                    record Potion(string Name, string[] Needs);

                    class UnknownIngredientException : Exception
                    {
                        public UnknownIngredientException(string recipe, string ingredient)
                            : base($"{recipe} needs {ingredient}, which isn't an item.")
                        {
                            Recipe = recipe;
                            Ingredient = ingredient;
                        }

                        public string Recipe { get; }
                        public string Ingredient { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A message that says something",
                Prompt = """
                    Ids are never reused, so registering I-001 twice is a mistake in the data. This catches it, but prints `Exception of type 'DuplicateIdException' was thrown.`, because the constructor never passes a message to the base class. Give it one, so it prints:

                    ```text
                    The id I-001 is used twice. Ids are never reused.
                    2 items registered.
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, string> items = new();

                    try
                    {
                        Register("I-001", "Iron sword");
                        Register("I-002", "Oak shield");
                        Register("I-001", "Copper ring");
                    }
                    catch (DuplicateIdException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    Console.WriteLine($"{items.Count} items registered.");

                    void Register(string id, string name)
                    {
                        if (items.ContainsKey(id))
                        {
                            throw new DuplicateIdException(id);
                        }

                        items[id] = name;
                    }

                    class DuplicateIdException : Exception
                    {
                        public DuplicateIdException(string id)
                        {
                            Id = id;
                        }

                        public string Id { get; }
                    }
                    """,
                ExpectedOutput = "The id I-001 is used twice. Ids are never reused.\n2 items registered.",
                MustContain = [": base("],
                Hint = "Between the constructor's brackets and its body, add : base($\"The id {id} is used twice. Ids are never reused.\").",
                Solution = """
                    Dictionary<string, string> items = new();

                    try
                    {
                        Register("I-001", "Iron sword");
                        Register("I-002", "Oak shield");
                        Register("I-001", "Copper ring");
                    }
                    catch (DuplicateIdException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    Console.WriteLine($"{items.Count} items registered.");

                    void Register(string id, string name)
                    {
                        if (items.ContainsKey(id))
                        {
                            throw new DuplicateIdException(id);
                        }

                        items[id] = name;
                    }

                    class DuplicateIdException : Exception
                    {
                        public DuplicateIdException(string id)
                            : base($"The id {id} is used twice. Ids are never reused.")
                        {
                            Id = id;
                        }

                        public string Id { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Not an exception yet",
                Prompt = """
                    This doesn't compile: **CS0155**, The type caught or thrown must be derived from System.Exception. BrokenExitException is an ordinary class. Derive it from Exception, pass the message to the base class with `: base(message)`, and take away its own Message property, which Exception already has. Then it prints:

                    ```text
                    You go north to the hall.
                    The east exit of the hall leads to crypt, which isn't on the map.
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, string> exits = new()
                    {
                        ["gate:north"] = "hall",
                        ["hall:east"] = "crypt",
                    };
                    string[] rooms = ["gate", "hall"];

                    try
                    {
                        Console.WriteLine(Follow("gate", "north"));
                        Console.WriteLine(Follow("hall", "east"));
                    }
                    catch (BrokenExitException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    string Follow(string room, string direction)
                    {
                        string next = exits[$"{room}:{direction}"];
                        if (!rooms.Contains(next))
                        {
                            throw new BrokenExitException($"The {direction} exit of the {room} leads to {next}, which isn't on the map.");
                        }

                        return $"You go {direction} to the {next}.";
                    }

                    class BrokenExitException
                    {
                        public BrokenExitException(string message)
                        {
                            Message = message;
                        }

                        public string Message { get; }
                    }
                    """,
                ExpectedOutput = "You go north to the hall.\nThe east exit of the hall leads to crypt, which isn't on the map.",
                MustContain = ["class BrokenExitException : Exception", ": base(message)"],
                MustNotContain = ["public string Message"],
                Hint = "class BrokenExitException : Exception, then the constructor with : base(message) and an empty body. Exception's own Message gives back what you passed.",
                Solution = """
                    Dictionary<string, string> exits = new()
                    {
                        ["gate:north"] = "hall",
                        ["hall:east"] = "crypt",
                    };
                    string[] rooms = ["gate", "hall"];

                    try
                    {
                        Console.WriteLine(Follow("gate", "north"));
                        Console.WriteLine(Follow("hall", "east"));
                    }
                    catch (BrokenExitException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    string Follow(string room, string direction)
                    {
                        string next = exits[$"{room}:{direction}"];
                        if (!rooms.Contains(next))
                        {
                            throw new BrokenExitException($"The {direction} exit of the {room} leads to {next}, which isn't on the map.");
                        }

                        return $"You go {direction} to the {next}.";
                    }

                    class BrokenExitException : Exception
                    {
                        public BrokenExitException(string message)
                            : base(message)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a missing quest",
                Prompt = """
                    Without looking back, write a custom exception `QuestNotFoundException` with a read-only `string QuestId` property, whose constructor takes the id, sets the property, and passes the message `No quest has the id ID.` to the base class.

                    Write `string Title(string id)`, which looks the id up in a dictionary holding `Z01-Q001`, `Wolves at the mill`, and throws your exception when it isn't there. Print the titles of Z01-Q001 and Z01-Q009 inside a try block. The catch block prints the Message, then uses QuestId to print `Check the quest tables for ID.`:

                    ```text
                    Wolves at the mill
                    No quest has the id Z01-Q009.
                    Check the quest tables for Z01-Q009.
                    ```
                    """,
                ExpectedOutput = "Wolves at the mill\nNo quest has the id Z01-Q009.\nCheck the quest tables for Z01-Q009.",
                MustContain = ["class QuestNotFoundException : Exception", "public string QuestId { get; }", ": base(", "ex.QuestId"],
                MustNotContain = ["for Z01-Q009", "id Z01-Q009"],
                Hint = "The constructor: public QuestNotFoundException(string questId) : base($\"No quest has the id {questId}.\"), with QuestId = questId; in its body.",
                Solution = """
                    Dictionary<string, string> quests = new()
                    {
                        ["Z01-Q001"] = "Wolves at the mill",
                    };

                    try
                    {
                        Console.WriteLine(Title("Z01-Q001"));
                        Console.WriteLine(Title("Z01-Q009"));
                    }
                    catch (QuestNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine($"Check the quest tables for {ex.QuestId}.");
                    }

                    string Title(string id)
                    {
                        if (!quests.TryGetValue(id, out string? title))
                        {
                            throw new QuestNotFoundException(id);
                        }

                        return title;
                    }

                    class QuestNotFoundException : Exception
                    {
                        public QuestNotFoundException(string questId)
                            : base($"No quest has the id {questId}.")
                        {
                            QuestId = questId;
                        }

                        public string QuestId { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A family of save problems",
                Prompt = """
                    A save starts with the line `EMBERFALL`, then a line such as `version=2`. This game reads versions up to 2. Write a family of exceptions:

                    - `SaveException`, derived from Exception, with a constructor that takes a message and passes it on;
                    - `SaveTooNewException`, derived from SaveException, with a read-only `int Version` property, and the message `This save is from version N, newer than the game.`;
                    - `SaveDamagedException`, derived from SaveException, whose constructor takes a reason, with the message `The save is damaged: REASON.`

                    Write `void CheckSave(string[] lines)`: a first line that isn't `EMBERFALL` throws a SaveDamagedException with the reason `no header`; a version above 2, read with `int.Parse(lines[1].Split('=')[1])`, throws a SaveTooNewException. Check these saves, printing `Save is fine.` for a good one:

                    ```
                    List<string[]> saves = [["EMBERFALL", "version=2"], ["EMBERFALL", "version=5"], ["EMBRFALL", "version=1"]];
                    ```

                    Catch the SaveTooNewException first, printing `Update the game to load a version N save.` from its property, and then the whole family, printing the Message:

                    ```text
                    Save is fine.
                    Update the game to load a version 5 save.
                    The save is damaged: no header.
                    ```
                    """,
                ExpectedOutput = "Save is fine.\nUpdate the game to load a version 5 save.\nThe save is damaged: no header.",
                MustContain = ["class SaveException : Exception", "class SaveTooNewException : SaveException", "class SaveDamagedException : SaveException", "catch (SaveTooNewException ex)", "catch (SaveException ex)", "ex.Version"],
                MustNotContain = ["version 5 save.\"", "damaged: no header.\""],
                Hint = "SaveTooNewException's constructor takes (int version) and calls : base($\"This save is from version {version}, newer than the game.\"), which goes to SaveException's constructor, and on to Exception's.",
                Solution = """
                    List<string[]> saves = [["EMBERFALL", "version=2"], ["EMBERFALL", "version=5"], ["EMBRFALL", "version=1"]];

                    foreach (string[] save in saves)
                    {
                        try
                        {
                            CheckSave(save);
                            Console.WriteLine("Save is fine.");
                        }
                        catch (SaveTooNewException ex)
                        {
                            Console.WriteLine($"Update the game to load a version {ex.Version} save.");
                        }
                        catch (SaveException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }

                    void CheckSave(string[] lines)
                    {
                        if (lines[0] != "EMBERFALL")
                        {
                            throw new SaveDamagedException("no header");
                        }

                        int version = int.Parse(lines[1].Split('=')[1]);
                        if (version > 2)
                        {
                            throw new SaveTooNewException(version);
                        }
                    }

                    class SaveException : Exception
                    {
                        public SaveException(string message)
                            : base(message)
                        {
                        }
                    }

                    class SaveTooNewException : SaveException
                    {
                        public SaveTooNewException(int version)
                            : base($"This save is from version {version}, newer than the game.")
                        {
                            Version = version;
                        }

                        public int Version { get; }
                    }

                    class SaveDamagedException : SaveException
                    {
                        public SaveDamagedException(string reason)
                            : base($"The save is damaged: {reason}.")
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Details in properties, not in words",
                Prompt = """
                    The catch block picks the foe's name out of the message by splitting it at spaces, so the Cave troll comes out as `Cave`. Give BadStatException a constructor that takes `(string foe, int armour)`, builds the same message itself, and sets a read-only `string Foe` property. Throw it with those two values, and use `ex.Foe` in the catch block, so it prints:

                    ```text
                    Wolf: armour 2
                    Fix the Cave troll row in the foe table.
                    Knight: armour 9
                    ```
                    """,
                StarterCode = """
                    (string Foe, int Armour)[] foes = [("Wolf", 2), ("Cave troll", -1), ("Knight", 9)];

                    foreach ((string foe, int armour) in foes)
                    {
                        try
                        {
                            CheckArmour(foe, armour);
                            Console.WriteLine($"{foe}: armour {armour}");
                        }
                        catch (BadStatException ex)
                        {
                            string name = ex.Message.Split(' ')[0];
                            Console.WriteLine($"Fix the {name} row in the foe table.");
                        }
                    }

                    void CheckArmour(string foe, int armour)
                    {
                        if (armour < 0)
                        {
                            throw new BadStatException($"{foe} has armour {armour}, below 0.");
                        }
                    }

                    class BadStatException : Exception
                    {
                        public BadStatException(string message)
                            : base(message)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "Wolf: armour 2\nFix the Cave troll row in the foe table.\nKnight: armour 9",
                MustContain = ["public string Foe { get; }", "ex.Foe"],
                MustNotContain = ["ex.Message.Split"],
                Hint = "public BadStatException(string foe, int armour) : base($\"{foe} has armour {armour}, below 0.\"), with Foe = foe; in the body. The throw becomes new BadStatException(foe, armour).",
                Solution = """
                    (string Foe, int Armour)[] foes = [("Wolf", 2), ("Cave troll", -1), ("Knight", 9)];

                    foreach ((string foe, int armour) in foes)
                    {
                        try
                        {
                            CheckArmour(foe, armour);
                            Console.WriteLine($"{foe}: armour {armour}");
                        }
                        catch (BadStatException ex)
                        {
                            Console.WriteLine($"Fix the {ex.Foe} row in the foe table.");
                        }
                    }

                    void CheckArmour(string foe, int armour)
                    {
                        if (armour < 0)
                        {
                            throw new BadStatException(foe, armour);
                        }
                    }

                    class BadStatException : Exception
                    {
                        public BadStatException(string foe, int armour)
                            : base($"{foe} has armour {armour}, below 0.")
                        {
                            Foe = foe;
                        }

                        public string Foe { get; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Checking the loot tables",
                Prompt = """
                    Before a build, the game checks every loot table against the item table. Write a family of exceptions:

                    - `LootTableException`, derived from Exception, whose constructor takes `(string foe, string message)`, passes the message on, and sets a read-only `string Foe` property;
                    - `EmptyLootTableException`, derived from it, for a foe that drops nothing, with the message `FOE drops nothing.`;
                    - `MissingItemException`, derived from it, with a read-only `string ItemId` property too, and the message `FOE drops ID, which isn't in the item table.`

                    Use this data, with `record LootTable(string Foe, string[] ItemIds);`:

                    ```
                    Dictionary<string, string> items = new()
                    {
                        ["I-001"] = "Wolf pelt",
                        ["I-002"] = "Bone charm",
                        ["I-003"] = "Rusty blade",
                    };

                    List<LootTable> tables =
                    [
                        new LootTable("Wolf", ["I-001"]),
                        new LootTable("Ghoul", ["I-002", "I-007"]),
                        new LootTable("Bandit", []),
                        new LootTable("Skeleton", ["I-002", "I-003"])
                    ];
                    ```

                    Write `void Check(LootTable table)` that throws the right exception for an empty table or the first missing id. For each table, inside a try block, check it, then print the foe and its items' names joined with commas. Catch the MissingItemException first, printing `FOE: missing ID` from its properties, then the rest of the family, printing `FOE:` and the Message. Count the problems, and print the count last:

                    ```text
                    Wolf: Wolf pelt
                    Ghoul: missing I-007
                    Bandit: Bandit drops nothing.
                    Skeleton: Bone charm, Rusty blade
                    2 problems found.
                    ```
                    """,
                ExpectedOutput = "Wolf: Wolf pelt\nGhoul: missing I-007\nBandit: Bandit drops nothing.\nSkeleton: Bone charm, Rusty blade\n2 problems found.",
                MustContain = ["class LootTableException : Exception", "class EmptyLootTableException : LootTableException", "class MissingItemException : LootTableException", "catch (MissingItemException ex)", "catch (LootTableException ex)", "ex.ItemId", "ex.Foe"],
                MustNotContain = ["missing I-007", "2 problems"],
                Hint = "Each derived class's constructor calls : base(foe, $\"...\"), which reaches LootTableException's constructor. In the loop, the line that joins the names only runs when Check didn't throw: table.ItemIds.Select(id => items[id]) gives the names.",
                Solution = """
                    Dictionary<string, string> items = new()
                    {
                        ["I-001"] = "Wolf pelt",
                        ["I-002"] = "Bone charm",
                        ["I-003"] = "Rusty blade",
                    };

                    List<LootTable> tables =
                    [
                        new LootTable("Wolf", ["I-001"]),
                        new LootTable("Ghoul", ["I-002", "I-007"]),
                        new LootTable("Bandit", []),
                        new LootTable("Skeleton", ["I-002", "I-003"])
                    ];

                    int problems = 0;
                    foreach (LootTable table in tables)
                    {
                        try
                        {
                            Check(table);
                            Console.WriteLine($"{table.Foe}: {string.Join(", ", table.ItemIds.Select(id => items[id]))}");
                        }
                        catch (MissingItemException ex)
                        {
                            Console.WriteLine($"{ex.Foe}: missing {ex.ItemId}");
                            problems++;
                        }
                        catch (LootTableException ex)
                        {
                            Console.WriteLine($"{ex.Foe}: {ex.Message}");
                            problems++;
                        }
                    }

                    Console.WriteLine($"{problems} problems found.");

                    void Check(LootTable table)
                    {
                        if (table.ItemIds.Length == 0)
                        {
                            throw new EmptyLootTableException(table.Foe);
                        }

                        foreach (string id in table.ItemIds)
                        {
                            if (!items.ContainsKey(id))
                            {
                                throw new MissingItemException(table.Foe, id);
                            }
                        }
                    }

                    record LootTable(string Foe, string[] ItemIds);

                    class LootTableException : Exception
                    {
                        public LootTableException(string foe, string message)
                            : base(message)
                        {
                            Foe = foe;
                        }

                        public string Foe { get; }
                    }

                    class EmptyLootTableException : LootTableException
                    {
                        public EmptyLootTableException(string foe)
                            : base(foe, $"{foe} drops nothing.")
                        {
                        }
                    }

                    class MissingItemException : LootTableException
                    {
                        public MissingItemException(string foe, string itemId)
                            : base(foe, $"{foe} drops {itemId}, which isn't in the item table.")
                        {
                            ItemId = itemId;
                        }

                        public string ItemId { get; }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.1.7.d1",
                Prompt = """
                    This should print `Look for I-009 in the loot tables.`, but the id is missing: it prints `Look for  in the loot tables.` The exception's ItemId property is never given the id. Fix the class.
                    """,
                BrokenCode = """
                    try
                    {
                        Console.WriteLine(Price("I-009"));
                    }
                    catch (UnknownItemException ex)
                    {
                        Console.WriteLine($"Look for {ex.ItemId} in the loot tables.");
                    }

                    int Price(string id) => id == "I-001" ? 40 : throw new UnknownItemException(id);

                    class UnknownItemException : Exception
                    {
                        public UnknownItemException(string itemId)
                            : base($"No item has the id {itemId}.")
                        {
                        }

                        public string ItemId { get; } = "";
                    }
                    """,
                ExpectedOutput = "Look for I-009 in the loot tables.",
                Hint = "The constructor passes the message on, but its body is empty. Set ItemId = itemId; there, and the starting value of \"\" isn't needed any more.",
                Solution = """
                    try
                    {
                        Console.WriteLine(Price("I-009"));
                    }
                    catch (UnknownItemException ex)
                    {
                        Console.WriteLine($"Look for {ex.ItemId} in the loot tables.");
                    }

                    int Price(string id) => id == "I-001" ? 40 : throw new UnknownItemException(id);

                    class UnknownItemException : Exception
                    {
                        public UnknownItemException(string itemId)
                            : base($"No item has the id {itemId}.")
                        {
                            ItemId = itemId;
                        }

                        public string ItemId { get; }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a custom exception?",
                null,
                ["An exception class of your own, derived from Exception, whose name says exactly what went wrong", "Any exception thrown by your own code", "An exception with a message you wrote", "An exception that can't be caught"],
                0,
                "Throwing .NET's InvalidOperationException with your own message doesn't make it custom. A custom exception is a class you write, derived from Exception, such as UnknownItemException."),
            new QuizQuestion(
                "How does a custom exception's constructor set its Message?",
                null,
                ["By passing the message to Exception's constructor with : base(message)", "By setting Message = message; in its body", "By overriding ToString", "It can't: Message is always the class's name"],
                0,
                "Message belongs to Exception, and comes from what its constructor was given. Pass yours with : base(...). Without it, Message is the default Exception of type '...' was thrown."),
            new QuizQuestion(
                "Why give a custom exception properties, such as ItemId?",
                null,
                ["So code that catches it can use the details directly, without picking them out of the message", "Because exceptions can't have messages", "So it can be thrown without new", "Because the compiler needs them to tell exceptions apart"],
                0,
                "The message is for people to read. Properties are for code: a catch block can read ex.ItemId and act on it, and nothing breaks if the message's wording changes."),
            new QuizQuestion(
                "When is a custom exception worth writing?",
                null,
                ["When code needs to catch that problem apart from others, or needs details from it", "For every method that can fail", "Whenever you throw, instead of using .NET's exceptions", "Only in very large programs"],
                0,
                "If ArgumentException or InvalidOperationException already says it, use that. Write your own when the catcher needs to tell your problem apart, or needs its details."),
            new QuizQuestion(
                "What does the compiler say about this?",
                "try\n{\n    throw new TrapException();\n}\ncatch (TrapException)\n{\n    Console.WriteLine(\"Snap!\");\n}\n\nclass TrapException\n{\n}",
                ["CS0155, The type caught or thrown must be derived from System.Exception", "Nothing: it prints Snap!", "CS0160", "CS0103, The name 'TrapException' does not exist in the current context"],
                0,
                "The name ends in Exception, but that's only a name. Without : Exception, TrapException is an ordinary class, and only classes derived from Exception can be thrown or caught."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.7.c1", "What is a custom exception?", "An exception class of your own, derived from Exception, whose name says exactly what went wrong, such as UnknownItemException."),
            new RecapCard("4.1.7.c2", "How does a custom exception get its message?", "Its constructor passes it to Exception's with : base(...). Without that, Message is Exception of type '...' was thrown."),
            new RecapCard("4.1.7.c3", "Where should a custom exception keep its details?", "In read-only properties, set by its constructor, so a catch block can use them without reading the message."),
            new RecapCard("4.1.7.c4", "How do you make a family of your own exceptions?", "Derive a base class from Exception, such as QuestException, and derive the others from it. catch (QuestException) then catches them all."),
        ],
    };

    private static LessonContent FiltersCatchWhen() => new()
    {
        LessonId = "4.1.8",
        Concept = """
            A catch block chooses exceptions by their class. Sometimes the class isn't enough. int.Parse's FormatException and OverflowException need the same answer, but they aren't one family, and catching their shared base class would catch far too much. A locked quest needs one message when the hero is a level away, and another when she's twenty away. An **exception filter** is a `when` condition on a catch block: the block catches the exception only when the condition is true.

            **Why you'd want it.** One catch block for exactly the exceptions you mean, and no others. And a choice made by the exception's details, such as its properties, before anything is caught.

            Think of the doorman at a feast. The door is for guests: that's the class. His list says which guests tonight: that's the filter. A guest who isn't on the list is turned away, and tries another door.

            **The smallest program:**

            ```
            string[] typed = ["12", "twelve", "99999999999"];
            foreach (string text in typed)
            {
                try
                {
                    Console.WriteLine($"{int.Parse(text)} arrows");
                }
                catch (Exception ex) when (ex is FormatException or OverflowException)
                {
                    Console.WriteLine($"'{text}' isn't a number of arrows.");
                }
            }
            ```

            ```text
            12 arrows
            'twelve' isn't a number of arrows.
            '99999999999' isn't a number of arrows.
            ```

            **Piece by piece:**

            - `catch (Exception ex)` would be a catch-all on its own.
            - `when` follows the brackets, and the condition goes in brackets of its own, as with if.
            - The condition can use ex and any variable the catch block could. Here it's an is with an or pattern (lesson 1.12.3), true for exactly two classes.
            - When it's true, the block catches the exception. When it's false, the block is skipped, as if it weren't there.

            **The same class, twice.** Filters let a class have more than one catch block, each with its own condition. The filtered ones go first, and an unfiltered one last catches the rest:

            ```
            catch (QuestLockedException ex) when (ex.RequiredLevel - heroLevel <= 2)
            {
                Console.WriteLine("Nearly ready for it.");
            }
            catch (QuestLockedException ex)
            {
                Console.WriteLine($"Come back at level {ex.RequiredLevel}.");
            }
            ```

            **A filter or an if?** An if inside a catch block runs after the exception has been caught. If the if decides it can't deal with it after all, the exception is already caught, and it's lost unless the block throws it again. A false filter never catches it in the first place: it carries on to the next catch block, or back to the caller, untouched.

            **The rules:**

            1. Write `when` and a condition in brackets after the catch's brackets.
            2. True catches the exception; false skips the block.
            3. Filtered blocks for a class come before an unfiltered block for the same class.
            4. Decide by the exception's class and properties, and keep the condition a plain question.

            **Common mistakes:**

            - An unfiltered block above a filtered one for the same class. It catches everything first, so the filtered one can never run: **CS0160**.
            - Filtering on the message's text, such as `when (ex.Message.Contains("negative"))`. Messages are for people, and their wording can change. Use the class or a property.
            - A catch-all with an if inside that only deals with one kind. Every other kind is caught and quietly dropped.
            - Changing things inside the condition. A filter should only ask.
            """,
        UnderTheHood = """
            **When the filter runs.** .NET checks filters while it's still looking for a catch block, before it leaves any of the methods the exception is travelling through. A false filter changes nothing, and the search carries on exactly as if that catch block weren't there. That's why a filter is better than catching, checking and throwing again: lesson 4.1.9 shows what throwing again costs.

            **The same word as a switch.** `when` does the same job as in a switch's when clause (unit 2.17): a pattern or class first, then a condition that must also be true.

            **Since C# 6.** Exception filters arrived in C# 6, so older code does the job with an if inside the catch block. Now you know why the filter is the better way.

            **Keep it pure.** A filter that prints or changes a variable does it at a moment that's hard to picture: while .NET is still searching for a catch block. Treat it like a pure function (lesson 3.10.1): a question about values, and nothing else.
            """,
        Examples =
        [
            new WorkedExample(
                "Two classes, one catch block",
                """
                string[] typed = ["12", "twelve", "99999999999"];
                foreach (string text in typed)
                {
                    try
                    {
                        Console.WriteLine($"{int.Parse(text)} arrows");
                    }
                    catch (Exception ex) when (ex is FormatException or OverflowException)
                    {
                        Console.WriteLine($"'{text}' isn't a number of arrows.");
                    }
                }
                """,
                """
                This prints:

                ```text
                12 arrows
                'twelve' isn't a number of arrows.
                '99999999999' isn't a number of arrows.
                ```

                The program from the Concept. `twelve` throws a FormatException and `99999999999` an OverflowException. Both are Exceptions, so the class matches, and the filter is true for both, so the block catches both.

                Without the filter, this block would be a catch-all, catching bugs too. With it, anything else, such as an IndexOutOfRangeException, finds the filter false and carries on as if this catch block weren't there.

                **Try this:** change the filter to `when (ex is FormatException)`. Now the huge number's OverflowException isn't caught, and the program crashes after the second line.
                """),
            new WorkedExample(
                "Deciding by a property",
                """
                int heroLevel = 4;
                Dictionary<string, int> requiredLevels = new()
                {
                    ["Q-001"] = 1,
                    ["Q-002"] = 5,
                    ["Q-003"] = 12,
                };

                string[] wanted = ["Q-002", "Q-003", "Q-001"];
                foreach (string id in wanted)
                {
                    try
                    {
                        Start(id);
                        Console.WriteLine($"You begin {id}.");
                    }
                    catch (QuestLockedException ex) when (ex.RequiredLevel - heroLevel <= 2)
                    {
                        Console.WriteLine($"{id} is nearly in reach: level {ex.RequiredLevel}.");
                    }
                    catch (QuestLockedException ex)
                    {
                        Console.WriteLine($"{id} needs level {ex.RequiredLevel}. Come back much later.");
                    }
                }

                void Start(string id)
                {
                    int required = requiredLevels[id];
                    if (heroLevel < required)
                    {
                        throw new QuestLockedException(id, required);
                    }
                }

                class QuestLockedException(string questId, int requiredLevel)
                    : Exception($"{questId} needs level {requiredLevel}.")
                {
                    public int RequiredLevel { get; } = requiredLevel;
                }
                """,
                """
                This prints:

                ```text
                Q-002 is nearly in reach: level 5.
                Q-003 needs level 12. Come back much later.
                You begin Q-001.
                ```

                Both catch blocks are for QuestLockedException. For Q-002, the first block's filter works out 5 − 4, which is 1, so it's true and that block catches it. For Q-003, 12 − 4 is 8, so the filter is false: the first block is skipped, and the unfiltered block below catches it instead.

                The filter reads the exception's property and a variable from outside, heroLevel. A filter can use anything the block itself could.

                **Try this:** set heroLevel to 10. Q-002 can begin now, and Q-003, two levels away, is nearly in reach.
                """),
            new WorkedExample(
                "Three tries, then let it go",
                """
                string[] answers = ["lots", "many", "heaps", "7"];
                int next = 0;

                try
                {
                    int count = AskCount();
                    Console.WriteLine($"You pack {count} torches.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Three tries are enough. You pack 1 torch.");
                }

                int AskCount()
                {
                    int attempts = 0;
                    while (true)
                    {
                        string typed = answers[next];
                        next++;
                        attempts++;
                        try
                        {
                            return int.Parse(typed);
                        }
                        catch (FormatException) when (attempts < 3)
                        {
                            Console.WriteLine($"'{typed}' isn't a number. Try again.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                'lots' isn't a number. Try again.
                'many' isn't a number. Try again.
                Three tries are enough. You pack 1 torch.
                ```

                AskCount keeps asking, but its filter only catches while attempts is below 3. After the first and second answers it's true, so the block asks again. After `heaps`, attempts is 3 and the filter is false, so AskCount doesn't catch it at all: the exception leaves AskCount, and the top-level catch block deals with it. The 7 is never read.

                The answers come from an array so the example runs on its own; in a game they'd come from Console.ReadLine.

                **Try this:** change `"heaps"` to `"3"`. The third answer parses, and you pack 3 torches.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                bool strict = true;
                try
                {
                    Console.WriteLine(int.Parse("lots"));
                }
                catch (FormatException) when (!strict)
                {
                    Console.WriteLine("A");
                }
                catch (FormatException)
                {
                    Console.WriteLine("B");
                }
                """,
                "What does this print?",
                ["B", "A", "A, then B", "It doesn't compile: two catch blocks for one class"],
                0,
                "strict is true, so !strict is false and the first block is skipped as if it weren't there. The second block, with no filter, catches the FormatException and prints B."),
            new PredictQuestion(
                """
                try
                {
                    int[] gold = [5];
                    Console.WriteLine(gold[3]);
                }
                catch (Exception ex) when (ex is FormatException or OverflowException)
                {
                    Console.WriteLine("Not a number.");
                }

                Console.WriteLine("Done.");
                """,
                "What happens?",
                ["It crashes with an IndexOutOfRangeException, printing nothing", "It prints Not a number. and Done.", "It prints Done.", "It doesn't compile: the filter can't use is"],
                0,
                "The class, Exception, matches, but the filter is false for an IndexOutOfRangeException. So the block doesn't catch it, nothing else does, and the program crashes before Done."),
            new PredictQuestion(
                """
                int tries = 0;
                foreach (string text in new[] { "x", "y", "z" })
                {
                    tries++;
                    try
                    {
                        Console.WriteLine(int.Parse(text));
                    }
                    catch (FormatException) when (tries < 3)
                    {
                        Console.WriteLine($"Try {tries} failed.");
                    }
                }
                """,
                "What happens?",
                ["It prints Try 1 failed. and Try 2 failed., then crashes with a FormatException", "It prints Try 1 failed., Try 2 failed. and Try 3 failed.", "It prints nothing, then crashes", "It prints Try 1 failed. three times"],
                0,
                "On the third text, tries is 3, so the filter is false and nothing catches the FormatException. A false filter doesn't swallow the exception: it lets it go."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.8.e1",
                Tier = ExerciseTier.Core,
                Title = "One block for two classes",
                Prompt = """
                    Write a program that loops over `string[] purses = ["30", "thirty", "30000000000"];` and prints each parsed with int.Parse and ` gold`. Give the try block one catch block, `catch (Exception ex)`, with a filter that's true only for a FormatException or an OverflowException. It prints the text in quotes and `won't do.`:

                    ```text
                    30 gold
                    'thirty' won't do.
                    '30000000000' won't do.
                    ```
                    """,
                ExpectedOutput = "30 gold\n'thirty' won't do.\n'30000000000' won't do.",
                MustContain = ["catch (Exception ex) when (", "FormatException or OverflowException"],
                MustNotContain = ["catch (FormatException", "catch (OverflowException"],
                Hint = "After the catch's brackets: when (ex is FormatException or OverflowException).",
                Solution = """
                    string[] purses = ["30", "thirty", "30000000000"];
                    foreach (string purse in purses)
                    {
                        try
                        {
                            Console.WriteLine($"{int.Parse(purse)} gold");
                        }
                        catch (Exception ex) when (ex is FormatException or OverflowException)
                        {
                            Console.WriteLine($"'{purse}' won't do.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Nearly there, or far off",
                Prompt = """
                    Write a custom exception `ZoneLockedException(string zone, int requiredLevel)`, with a primary constructor, the message `ZONE opens at level N.`, and a read-only `int RequiredLevel` property.

                    The hero is level 8, in `int heroLevel = 8;`. Write `void Enter(string zone, int requiredLevel)`, which throws one when heroLevel is below requiredLevel, and otherwise prints `You enter ZONE.` Try Ashvale at level 1, Saltmarsh at 10 and Ember Peaks at 30. Catch with two blocks for ZoneLockedException: the first, filtered to a gap of 3 levels or less, prints `Nearly ready: ` and the Message; the second, unfiltered, prints `Far off: ` and the Message:

                    ```text
                    You enter Ashvale.
                    Nearly ready: Saltmarsh opens at level 10.
                    Far off: Ember Peaks opens at level 30.
                    ```
                    """,
                ExpectedOutput = "You enter Ashvale.\nNearly ready: Saltmarsh opens at level 10.\nFar off: Ember Peaks opens at level 30.",
                MustContain = ["class ZoneLockedException", "public int RequiredLevel { get; }", "catch (ZoneLockedException ex) when (", "ex.RequiredLevel - heroLevel <= 3"],
                MustNotContain = ["opens at level 10", "opens at level 30"],
                Hint = "Put each Enter call in its own try block, or loop over the zones with a tuple array. The filtered block comes first: when (ex.RequiredLevel - heroLevel <= 3).",
                Solution = """
                    int heroLevel = 8;
                    (string Zone, int Level)[] zones = [("Ashvale", 1), ("Saltmarsh", 10), ("Ember Peaks", 30)];

                    foreach ((string zone, int level) in zones)
                    {
                        try
                        {
                            Enter(zone, level);
                        }
                        catch (ZoneLockedException ex) when (ex.RequiredLevel - heroLevel <= 3)
                        {
                            Console.WriteLine($"Nearly ready: {ex.Message}");
                        }
                        catch (ZoneLockedException ex)
                        {
                            Console.WriteLine($"Far off: {ex.Message}");
                        }
                    }

                    void Enter(string zone, int requiredLevel)
                    {
                        if (heroLevel < requiredLevel)
                        {
                            throw new ZoneLockedException(zone, requiredLevel);
                        }

                        Console.WriteLine($"You enter {zone}.");
                    }

                    class ZoneLockedException(string zone, int requiredLevel)
                        : Exception($"{zone} opens at level {requiredLevel}.")
                    {
                        public int RequiredLevel { get; } = requiredLevel;
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Two blocks, one answer",
                Prompt = """
                    These two catch blocks do exactly the same thing. Replace them with one `catch (Exception ex)` block whose filter catches both classes and nothing else. The output stays the same:

                    ```text
                    Level 12
                    That isn't a level.
                    That isn't a level.
                    ```
                    """,
                StarterCode = """
                    string[] typed = ["12", "twelve", "12000000000"];
                    foreach (string text in typed)
                    {
                        try
                        {
                            Console.WriteLine($"Level {int.Parse(text)}");
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("That isn't a level.");
                        }
                        catch (OverflowException)
                        {
                            Console.WriteLine("That isn't a level.");
                        }
                    }
                    """,
                ExpectedOutput = "Level 12\nThat isn't a level.\nThat isn't a level.",
                MustContain = ["catch (Exception ex) when (ex is FormatException or OverflowException)"],
                MustNotContain = ["catch (FormatException)", "catch (OverflowException)"],
                Hint = "One block: catch (Exception ex) when (ex is FormatException or OverflowException), with the line from either of the old ones.",
                Solution = """
                    string[] typed = ["12", "twelve", "12000000000"];
                    foreach (string text in typed)
                    {
                        try
                        {
                            Console.WriteLine($"Level {int.Parse(text)}");
                        }
                        catch (Exception ex) when (ex is FormatException or OverflowException)
                        {
                            Console.WriteLine("That isn't a level.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Filtered first",
                Prompt = """
                    This doesn't compile: **CS0160**, A previous catch clause already catches all exceptions of this or of a super type. The unfiltered block catches every DivideByZeroException, so the filtered one below it could never run. Put them in the right order, so it prints:

                    ```text
                    Each gets 25.
                    The party hasn't gathered yet.
                    ```
                    """,
                StarterCode = """
                    bool gathering = true;
                    int[] parties = [4, 0];

                    foreach (int size in parties)
                    {
                        try
                        {
                            Console.WriteLine($"Each gets {100 / size}.");
                        }
                        catch (DivideByZeroException)
                        {
                            Console.WriteLine("There's nobody to share with.");
                        }
                        catch (DivideByZeroException) when (gathering)
                        {
                            Console.WriteLine("The party hasn't gathered yet.");
                        }
                    }
                    """,
                ExpectedOutput = "Each gets 25.\nThe party hasn't gathered yet.",
                MustContain = ["catch (DivideByZeroException) when (gathering)"],
                Hint = "C# checks catch blocks from the top. The block with when must come first, so it gets its chance before the one that catches the rest.",
                Solution = """
                    bool gathering = true;
                    int[] parties = [4, 0];

                    foreach (int size in parties)
                    {
                        try
                        {
                            Console.WriteLine($"Each gets {100 / size}.");
                        }
                        catch (DivideByZeroException) when (gathering)
                        {
                            Console.WriteLine("The party hasn't gathered yet.");
                        }
                        catch (DivideByZeroException)
                        {
                            Console.WriteLine("There's nobody to share with.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three tries",
                Prompt = """
                    Without looking back, write `int AskGold()`, which reads answers with `Console.ReadLine() ?? ""` until one parses with int.Parse, which it gives back. Count the attempts. Its catch block for FormatException has a filter, so it only catches while attempts is below 3, printing the text in quotes and `isn't a number. Try again.`; on the third failure, the exception leaves AskGold.

                    At the top, print `How much gold?`, then call AskGold inside a try block that prints `You offer N gold.`, and catches the FormatException that gets out with `The merchant loses patience.`. The check types `some`, `plenty` and `all of it`:

                    ```text
                    How much gold?
                    'some' isn't a number. Try again.
                    'plenty' isn't a number. Try again.
                    The merchant loses patience.
                    ```
                    """,
                ExpectedOutput = "How much gold?\n'some' isn't a number. Try again.\n'plenty' isn't a number. Try again.\nThe merchant loses patience.",
                Input = ["some", "plenty", "all of it"],
                MustContain = ["int AskGold()", "catch (FormatException) when (attempts < 3)"],
                MustNotContain = ["TryParse"],
                Hint = "In a while (true) loop: read, add 1 to attempts, then try { return int.Parse(typed); }. The filtered catch block prints the line; when its filter is false, nothing in AskGold catches the exception.",
                Solution = """
                    Console.WriteLine("How much gold?");
                    try
                    {
                        Console.WriteLine($"You offer {AskGold()} gold.");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("The merchant loses patience.");
                    }

                    int AskGold()
                    {
                        int attempts = 0;
                        while (true)
                        {
                            string typed = Console.ReadLine() ?? "";
                            attempts++;
                            try
                            {
                                return int.Parse(typed);
                            }
                            catch (FormatException) when (attempts < 3)
                            {
                                Console.WriteLine($"'{typed}' isn't a number. Try again.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A filter that asks a method",
                Prompt = """
                    The bestiary is loaded from rows such as `Wolf,40`: a name, a comma, and its health. A row with a bad number throws a FormatException, and a row with no comma throws an IndexOutOfRangeException when the health is read. Both are problems with the data.

                    Write `bool IsBadRow(Exception ex)`, true for those two classes. Loop over `string[] rows = ["Wolf,40", "Ghoul,sixty", "Bat"];`, and print each foe's health inside a try block whose one catch block is `catch (Exception ex) when (IsBadRow(ex))`, printing `Bad row 'ROW':` and the class name:

                    ```text
                    Wolf: 40 health
                    Bad row 'Ghoul,sixty': FormatException
                    Bad row 'Bat': IndexOutOfRangeException
                    ```
                    """,
                ExpectedOutput = "Wolf: 40 health\nBad row 'Ghoul,sixty': FormatException\nBad row 'Bat': IndexOutOfRangeException",
                MustContain = ["bool IsBadRow(Exception ex)", "when (IsBadRow(ex))"],
                MustNotContain = ["Bad row 'Ghoul"],
                Hint = "IsBadRow can be one line: => ex is FormatException or IndexOutOfRangeException;. In the try block, split the row on ',' and parse parts[1].",
                Solution = """
                    string[] rows = ["Wolf,40", "Ghoul,sixty", "Bat"];
                    foreach (string row in rows)
                    {
                        try
                        {
                            string[] parts = row.Split(',');
                            Console.WriteLine($"{parts[0]}: {int.Parse(parts[1])} health");
                        }
                        catch (Exception ex) when (IsBadRow(ex))
                        {
                            Console.WriteLine($"Bad row '{row}': {ex.GetType().Name}");
                        }
                    }

                    bool IsBadRow(Exception ex) => ex is FormatException or IndexOutOfRangeException;
                    """,
            },
            new Exercise
            {
                Id = "4.1.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The swallowed row",
                Prompt = """
                    This catch-all has an if inside that only deals with a FormatException. The Bat row throws an IndexOutOfRangeException, which is caught too and then quietly dropped, so the Bat row vanishes without a word.

                    Catch only the FormatException, with no if inside the catch block. Then check that the row has two parts before reading the health, with an if that prints `Missing health in 'ROW'.` It should print:

                    ```text
                    Wolf: 40 health
                    Bad number in 'Ghoul,sixty'.
                    Missing health in 'Bat'.
                    Loaded.
                    ```
                    """,
                StarterCode = """
                    string[] rows = ["Wolf,40", "Ghoul,sixty", "Bat"];
                    foreach (string row in rows)
                    {
                        try
                        {
                            string[] parts = row.Split(',');
                            Console.WriteLine($"{parts[0]}: {int.Parse(parts[1])} health");
                        }
                        catch (Exception ex)
                        {
                            if (ex is FormatException)
                            {
                                Console.WriteLine($"Bad number in '{row}'.");
                            }
                        }
                    }

                    Console.WriteLine("Loaded.");
                    """,
                ExpectedOutput = "Wolf: 40 health\nBad number in 'Ghoul,sixty'.\nMissing health in 'Bat'.\nLoaded.",
                MustContain = [".Length"],
                MustNotContain = ["if (ex is"],
                Hint = "catch (FormatException) on its own is enough for one class. Inside the try block, after the split, an if checks parts.Length before parts[1] is read.",
                Solution = """
                    string[] rows = ["Wolf,40", "Ghoul,sixty", "Bat"];
                    foreach (string row in rows)
                    {
                        try
                        {
                            string[] parts = row.Split(',');
                            if (parts.Length < 2)
                            {
                                Console.WriteLine($"Missing health in '{row}'.");
                            }
                            else
                            {
                                Console.WriteLine($"{parts[0]}: {int.Parse(parts[1])} health");
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine($"Bad number in '{row}'.");
                        }
                    }

                    Console.WriteLine("Loaded.");
                    """,
            },
            new Exercise
            {
                Id = "4.1.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The lock picker",
                Prompt = """
                    Your thief's lock-picking skill starts at 4. Write a custom exception `LockTooHardException(int lockLevel, int skill)`, with a primary constructor, the message `A level L lock is too hard for skill S.`, and a read-only `int Gap` property set to `lockLevel - skill`. Write `void PickLock(int lockLevel, int thiefSkill)`, which throws one when lockLevel is above thiefSkill.

                    Go through `string[] chests = ["Oak chest:2", "Iron chest:5", "Rune chest:6", "Dragon hoard:12", "Old box:x"];`. Split each at the colon; in a try block, parse the lock's level, pick it, and print `NAME: open.` Then catch, in this order:

                    1. LockTooHardException when the Gap is 1: add 1 to the skill and print `NAME: so close. Your skill rises to S.`
                    2. LockTooHardException when the Gap is 3 or less: `NAME: too hard for now, by G.`
                    3. Any other LockTooHardException: `NAME: beyond any thief you know.`
                    4. A FormatException or OverflowException, with one filtered catch block: `NAME: the lock's level is unreadable.`

                    At the end, print the final skill:

                    ```text
                    Oak chest: open.
                    Iron chest: so close. Your skill rises to 5.
                    Rune chest: so close. Your skill rises to 6.
                    Dragon hoard: beyond any thief you know.
                    Old box: the lock's level is unreadable.
                    Final skill: 6
                    ```
                    """,
                ExpectedOutput = "Oak chest: open.\nIron chest: so close. Your skill rises to 5.\nRune chest: so close. Your skill rises to 6.\nDragon hoard: beyond any thief you know.\nOld box: the lock's level is unreadable.\nFinal skill: 6",
                MustContain = ["class LockTooHardException", "public int Gap { get; }", "when (ex.Gap == 1)", "when (ex.Gap <= 3)", "when (ex is FormatException or OverflowException)"],
                MustNotContain = ["rises to 5", "Final skill: 6"],
                Hint = "The catch blocks for LockTooHardException go from the narrowest filter to none: Gap == 1, then Gap <= 3, then unfiltered. A filter only asks; the skill is raised inside the first block, not in its filter.",
                Solution = """
                    int skill = 4;
                    string[] chests = ["Oak chest:2", "Iron chest:5", "Rune chest:6", "Dragon hoard:12", "Old box:x"];

                    foreach (string chest in chests)
                    {
                        string[] parts = chest.Split(':');
                        string name = parts[0];
                        try
                        {
                            PickLock(int.Parse(parts[1]), skill);
                            Console.WriteLine($"{name}: open.");
                        }
                        catch (LockTooHardException ex) when (ex.Gap == 1)
                        {
                            skill++;
                            Console.WriteLine($"{name}: so close. Your skill rises to {skill}.");
                        }
                        catch (LockTooHardException ex) when (ex.Gap <= 3)
                        {
                            Console.WriteLine($"{name}: too hard for now, by {ex.Gap}.");
                        }
                        catch (LockTooHardException)
                        {
                            Console.WriteLine($"{name}: beyond any thief you know.");
                        }
                        catch (Exception ex) when (ex is FormatException or OverflowException)
                        {
                            Console.WriteLine($"{name}: the lock's level is unreadable.");
                        }
                    }

                    Console.WriteLine($"Final skill: {skill}");

                    void PickLock(int lockLevel, int thiefSkill)
                    {
                        if (lockLevel > thiefSkill)
                        {
                            throw new LockTooHardException(lockLevel, thiefSkill);
                        }
                    }

                    class LockTooHardException(int lockLevel, int skill)
                        : Exception($"A level {lockLevel} lock is too hard for skill {skill}.")
                    {
                        public int Gap { get; } = lockLevel - skill;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.1.8.d1",
                Prompt = """
                    The hero should get three tries, but the very first bad answer ends the asking. The filter's condition is the wrong way round. It should print:

                    ```text
                    'lots' isn't a number. Try again.
                    'many' isn't a number. Try again.
                    You pack 4 torches.
                    ```
                    """,
                BrokenCode = """
                    string[] answers = ["lots", "many", "4"];
                    int next = 0;

                    try
                    {
                        Console.WriteLine($"You pack {AskCount()} torches.");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Three tries are enough. You pack 1 torch.");
                    }

                    int AskCount()
                    {
                        int attempts = 0;
                        while (true)
                        {
                            string typed = answers[next];
                            next++;
                            attempts++;
                            try
                            {
                                return int.Parse(typed);
                            }
                            catch (FormatException) when (attempts >= 3)
                            {
                                Console.WriteLine($"'{typed}' isn't a number. Try again.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "'lots' isn't a number. Try again.\n'many' isn't a number. Try again.\nYou pack 4 torches.",
                Hint = "The filter should be true, and so catch the exception, while there are tries left: while attempts is below 3.",
                Solution = """
                    string[] answers = ["lots", "many", "4"];
                    int next = 0;

                    try
                    {
                        Console.WriteLine($"You pack {AskCount()} torches.");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Three tries are enough. You pack 1 torch.");
                    }

                    int AskCount()
                    {
                        int attempts = 0;
                        while (true)
                        {
                            string typed = answers[next];
                            next++;
                            attempts++;
                            try
                            {
                                return int.Parse(typed);
                            }
                            catch (FormatException) when (attempts < 3)
                            {
                                Console.WriteLine($"'{typed}' isn't a number. Try again.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an exception filter?",
                null,
                ["A when condition on a catch block, so it catches the exception only when the condition is true", "A catch block that catches every exception", "A method that removes exceptions from a list", "The part of a stack trace that shows your own code"],
                0,
                "catch (SomeException ex) when (condition) checks the class first and then the condition. Both must fit for the block to catch the exception."),
            new QuizQuestion(
                "A catch block's filter is false. What happens to the exception?",
                null,
                ["It carries on as if that catch block weren't there: to the next one, or back to the caller", "It's caught and dropped", "The program stops at once", "The filter is checked again until it's true"],
                0,
                "A false filter never catches the exception. C# checks the catch blocks below, and if none fits, the exception carries on back through the calls."),
            new QuizQuestion(
                "Why write catch (Exception ex) when (ex is FormatException or OverflowException) rather than catch (Exception ex)?",
                null,
                ["It catches only those two classes, and lets everything else, including bugs, carry on", "It's shorter", "catch (Exception ex) doesn't compile without a filter", "It catches more kinds of exception"],
                0,
                "On its own, catch (Exception ex) is a catch-all. The filter narrows it to exactly the two classes int.Parse throws, with one block for both."),
            new QuizQuestion(
                "Two catch blocks for QuestLockedException, one with a filter. Which order compiles?",
                null,
                ["The filtered one first, then the unfiltered one", "The unfiltered one first, then the filtered one", "Either order", "Neither: one class can only have one catch block"],
                0,
                "An unfiltered block catches every QuestLockedException, so a block below it for the same class could never run: CS0160. The filtered block goes first and gets its chance."),
            new QuizQuestion(
                "What's wrong with catch (ArgumentException ex) when (ex.Message.Contains(\"negative\"))?",
                null,
                ["Messages are written for people and can be worded differently, so the filter can stop matching without any error", "Filters can't use Message", "It doesn't compile: Contains can't be used in a filter", "Nothing: it's the best way to filter"],
                0,
                "Decide by the exception's class or its properties. A message can change between versions, or be reworded by whoever wrote it, and the filter would quietly stop working."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.8.c1", "What is an exception filter?", "A when condition on a catch block, as in catch (FormatException) when (attempts < 3). The block catches the exception only when the condition is true."),
            new RecapCard("4.1.8.c2", "What happens when a filter is false?", "The catch block is skipped as if it weren't there. The exception goes on to the next catch block, or back to the caller."),
            new RecapCard("4.1.8.c3", "How do you catch exactly two unrelated classes in one block?", "catch (Exception ex) when (ex is FormatException or OverflowException)."),
            new RecapCard("4.1.8.c4", "Why is a filter better than an if inside a catch block?", "A false filter never catches the exception, so it carries on untouched. An if runs after it's caught, and anything it doesn't deal with is lost unless thrown again."),
        ],
    };

    private static LessonContent RethrowingAndInnerExceptions() => new()
    {
        LessonId = "4.1.9",
        Concept = """
            Sometimes a catch block can do something useful with an exception, but can't finish dealing with it. It can note what it was doing, or add what it knows, and then the exception has to carry on to code that can deal with it. There are two ways to pass it on.

            **The same exception, again.** To **rethrow** is to throw the exception you caught again, written `throw;` on its own inside the catch block. The caller gets exactly the exception that happened, with its stack trace (lesson 4.1.10) intact.

            **A new exception, wrapping the old.** Or throw a new exception that says what was being done, with the one you caught kept inside it. The one inside is the **inner exception**, and the new one's InnerException property holds it:

            ```
            catch (FormatException ex)
            {
                throw new SaveLoadException("Slot 2 couldn't be loaded.", ex);
            }
            ```

            **Why you'd want it.** A FormatException about `x7` means little to the menu that asked to load a save. "Slot 2 couldn't be loaded" means something there, and the FormatException inside still says exactly why. Each layer of the program adds what it knows, and nothing is lost.

            Think of a report passed up the ranks. A scout writes "the bridge is out". The captain can't fix that, so he writes "we can't reach the fort tonight" for the general, and pins the scout's note behind it. The general reads the top page; anyone who wants the details turns it over.

            **The smallest program:**

            ```
            string[] saves = ["Ayla,7", "Bram,x7"];
            foreach (string save in saves)
            {
                try
                {
                    Console.WriteLine(Load(save));
                }
                catch (SaveLoadException ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine($"  because: {ex.InnerException?.Message}");
                }
            }

            string Load(string save)
            {
                string[] parts = save.Split(',');
                try
                {
                    return $"{parts[0]} is level {int.Parse(parts[1])}.";
                }
                catch (FormatException ex)
                {
                    throw new SaveLoadException($"The save '{save}' couldn't be loaded.", ex);
                }
            }

            class SaveLoadException : Exception
            {
                public SaveLoadException(string message, Exception inner)
                    : base(message, inner)
                {
                }
            }
            ```

            ```text
            Ayla is level 7.
            The save 'Bram,x7' couldn't be loaded.
              because: The input string 'x7' was not in a correct format.
            ```

            **Piece by piece:**

            - Exception has a constructor that takes a message and an inner exception. SaveLoadException's constructor passes both to it with `: base(message, inner)`.
            - Load catches the FormatException and throws a new SaveLoadException, handing it ex as the inner exception.
            - The caller catches the SaveLoadException, and reads the FormatException back from InnerException. It's an `Exception?`, null when there's no inner exception, so `?.` (lesson 2.5.7) reads its Message safely.

            **Rethrowing.** When you only want to note what happened, and let the exception carry on as it was:

            ```
            catch (KeyNotFoundException)
            {
                Console.WriteLine("The smith frowns at the plans.");
                throw;
            }
            ```

            **throw; or throw ex;?** `throw ex;` throws the same exception object, but starts its stack trace again from that line, so the trace no longer shows where the problem really happened. Always write `throw;`.

            **The rules:**

            1. `throw;` on its own, inside a catch block, passes on the exception you caught, unchanged.
            2. To add meaning, throw a new exception with the caught one as its inner exception.
            3. A custom exception that wraps takes `(string message, Exception inner)` and passes both on with `: base(message, inner)`.
            4. Read the cause with InnerException, which may be null.

            **Common mistakes:**

            - `throw ex;` instead of `throw;`. It compiles, but the stack trace is cut short.
            - Wrapping without passing ex along. The new exception's InnerException is null, and the real cause is gone.
            - `throw;` outside a catch block: **CS0156**, A throw statement with no arguments is not allowed outside of a catch clause.
            - A catch block that only rethrows, with nothing else in it. It does nothing; leave the try out.
            """,
        UnderTheHood = """
            **A chain.** The inner exception can have an inner exception of its own, and so on, as deep as the layers that wrapped it. A for loop walks it from the top: `for (Exception? e = ex; e is not null; e = e.InnerException)`.

            **Set once.** InnerException is given to the constructor and can't be changed afterwards, like Message.

            **.NET wraps too.** An exception thrown inside a static constructor (lesson 2.6.4) reaches your code wrapped in a TypeInitializationException, with the real one as its InnerException. When an exception's message seems to say little, look inside it.

            **In the crash report.** Sharpen's report names only the outermost exception and its message, so make that message say what was being done. On a PC, .NET's full report lists the inner exceptions too, each after an arrow, `--->`.

            **Filter or rethrow?** If all you want is to decide whether to catch, a filter (lesson 4.1.8) is better: a false filter never catches at all. Catch and rethrow when the catch block has real work to do first, such as noting what was happening.
            """,
        Examples =
        [
            new WorkedExample(
                "Wrapping a save that won't load",
                """
                string[] saves = ["Ayla,7", "Bram,x7"];
                foreach (string save in saves)
                {
                    try
                    {
                        Console.WriteLine(Load(save));
                    }
                    catch (SaveLoadException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine($"  because: {ex.InnerException?.Message}");
                    }
                }

                string Load(string save)
                {
                    string[] parts = save.Split(',');
                    try
                    {
                        return $"{parts[0]} is level {int.Parse(parts[1])}.";
                    }
                    catch (FormatException ex)
                    {
                        throw new SaveLoadException($"The save '{save}' couldn't be loaded.", ex);
                    }
                }

                class SaveLoadException : Exception
                {
                    public SaveLoadException(string message, Exception inner)
                        : base(message, inner)
                    {
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla is level 7.
                The save 'Bram,x7' couldn't be loaded.
                  because: The input string 'x7' was not in a correct format.
                ```

                The program from the Concept. Ayla's save loads. Bram's level is `x7`, so int.Parse throws a FormatException inside Load. Load knows which save it was loading, so it catches the FormatException and throws a SaveLoadException that says so, with the FormatException inside.

                The loop at the top only knows about saves, so it catches SaveLoadException. Its Message says which save failed, and its InnerException says why.

                **Try this:** change Bram's save to `"Bram,9"`. Both saves load, and nothing is wrapped or caught.
                """),
            new WorkedExample(
                "Noting it, and passing it on",
                """
                Dictionary<string, int> hours = new()
                {
                    ["dagger"] = 2,
                    ["axe"] = 4,
                };

                try
                {
                    Craft("axe");
                    Craft("lance");
                }
                catch (KeyNotFoundException)
                {
                    Console.WriteLine("The smith has no plans for that.");
                }

                void Craft(string item)
                {
                    Console.WriteLine($"The smith starts on the {item}.");
                    try
                    {
                        Console.WriteLine($"It takes {hours[item]} hours.");
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("The smith frowns at the plans.");
                        throw;
                    }
                }
                """,
                """
                This prints:

                ```text
                The smith starts on the axe.
                It takes 4 hours.
                The smith starts on the lance.
                The smith frowns at the plans.
                The smith has no plans for that.
                ```

                There are no plans for a lance, so `hours["lance"]` throws a KeyNotFoundException in Craft. Craft's catch block does what it can, a line in the story, and then `throw;` passes the very same exception on. The top-level catch block catches it as if Craft had never touched it.

                In a real game, Craft's line would more likely be a note in a log (unit 4.9), so that when something goes wrong, you can read what was happening.

                **Try this:** delete the `throw;`. Now Craft swallows the exception, the top-level catch block never runs, and nobody tells the player there are no plans.
                """),
            new WorkedExample(
                "Walking the chain",
                """
                try
                {
                    LoadGame(["name=Ayla", "level=seven"]);
                }
                catch (GameLoadException ex)
                {
                    int depth = 0;
                    for (Exception? e = ex; e is not null; e = e.InnerException)
                    {
                        Console.WriteLine($"{"".PadLeft(depth * 2)}{e.GetType().Name}: {e.Message}");
                        depth++;
                    }
                }

                void LoadGame(string[] lines)
                {
                    try
                    {
                        LoadHero(lines);
                    }
                    catch (HeroLoadException ex)
                    {
                        throw new GameLoadException("The game couldn't be loaded.", ex);
                    }
                }

                void LoadHero(string[] lines)
                {
                    try
                    {
                        int level = int.Parse(lines[1].Split('=')[1]);
                        Console.WriteLine($"Level {level}");
                    }
                    catch (FormatException ex)
                    {
                        throw new HeroLoadException("The hero's level is damaged.", ex);
                    }
                }

                class GameLoadException(string message, Exception inner) : Exception(message, inner)
                {
                }

                class HeroLoadException(string message, Exception inner) : Exception(message, inner)
                {
                }
                """,
                """
                This prints:

                ```text
                GameLoadException: The game couldn't be loaded.
                  HeroLoadException: The hero's level is damaged.
                    FormatException: The input string 'seven' was not in a correct format.
                ```

                Two layers each wrap what they caught. LoadHero turns the FormatException into a HeroLoadException; LoadGame turns that into a GameLoadException. The top catches the outermost one.

                The for loop starts at ex and moves to each InnerException in turn, until it reaches null below the FormatException. `"".PadLeft(depth * 2)` makes two spaces for each layer down (lesson 1.9.11), so the output shows the chain's shape.

                The two exception classes use primary constructors that hand everything straight to Exception, so their bodies are empty.

                **Try this:** change `"level=seven"` to `"level=7"`. Nothing is thrown, and it prints `Level 7`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                try
                {
                    Count();
                }
                catch (FormatException ex)
                {
                    Console.WriteLine($"Top: {ex.Message}");
                }

                void Count()
                {
                    try
                    {
                        Console.WriteLine(int.Parse("ten"));
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Count saw it.");
                        throw;
                    }
                }
                """,
                "What does this print?",
                ["Count saw it., then Top: The input string 'ten' was not in a correct format.", "Count saw it.", "Top: The input string 'ten' was not in a correct format.", "It doesn't compile: throw; needs an exception"],
                0,
                "Count's catch block prints its line, then throw; passes the same FormatException on. The top-level catch block catches it and prints its message."),
            new PredictQuestion(
                """
                try
                {
                    throw new InvalidOperationException("The bridge is out.");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"[{ex.InnerException?.Message}]");
                }
                """,
                "What does this print?",
                ["[]", "[The bridge is out.]", "It crashes with a NullReferenceException", "[null]"],
                0,
                "This exception wasn't given an inner exception, so InnerException is null. ?. gives back null instead of reading Message, and null in an interpolated string prints nothing."),
            new PredictQuestion(
                """
                try
                {
                    Load("x");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Bad number.");
                }

                void Load(string text)
                {
                    try
                    {
                        Console.WriteLine(int.Parse(text));
                    }
                    catch (FormatException ex)
                    {
                        throw new InvalidOperationException("Load failed.", ex);
                    }
                }
                """,
                "What happens?",
                ["It crashes with InvalidOperationException: Load failed.", "It prints Bad number.", "It prints Load failed.", "It prints Bad number., then crashes"],
                0,
                "Load wraps the FormatException in an InvalidOperationException. The FormatException is now inside it, not travelling on its own, so catch (FormatException) doesn't match the InvalidOperationException, and nothing else catches it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.9.e1",
                Tier = ExerciseTier.Core,
                Title = "A damaged price",
                Prompt = """
                    Write a custom exception `BadPriceException`, whose constructor takes `(string message, Exception inner)` and passes both on with `: base(message, inner)`.

                    Write `int ReadPrice(string line)` for lines such as `rope:3`: it splits at the colon and parses the price. When int.Parse throws a FormatException, ReadPrice catches it and throws a BadPriceException with the message `The price in 'LINE' is damaged.` and the FormatException inside.

                    Loop over `string[] lines = ["rope:3", "torch:two"];`, printing `ITEM costs N.` inside a try block. The catch block prints the Message, and then `  Cause:` and the class name of the inner exception:

                    ```text
                    rope costs 3.
                    The price in 'torch:two' is damaged.
                      Cause: FormatException
                    ```
                    """,
                ExpectedOutput = "rope costs 3.\nThe price in 'torch:two' is damaged.\n  Cause: FormatException",
                MustContain = ["class BadPriceException : Exception", ": base(message, inner)", "int ReadPrice(string line)", "InnerException"],
                MustNotContain = ["Cause: FormatException", "'torch:two' is"],
                Hint = "In ReadPrice's catch block: throw new BadPriceException($\"The price in '{line}' is damaged.\", ex);. At the top, ex.InnerException?.GetType().Name gives the cause's class.",
                Solution = """
                    string[] lines = ["rope:3", "torch:two"];
                    foreach (string line in lines)
                    {
                        try
                        {
                            string item = line.Split(':')[0];
                            Console.WriteLine($"{item} costs {ReadPrice(line)}.");
                        }
                        catch (BadPriceException ex)
                        {
                            Console.WriteLine(ex.Message);
                            Console.WriteLine($"  Cause: {ex.InnerException?.GetType().Name}");
                        }
                    }

                    int ReadPrice(string line)
                    {
                        try
                        {
                            return int.Parse(line.Split(':')[1]);
                        }
                        catch (FormatException ex)
                        {
                            throw new BadPriceException($"The price in '{line}' is damaged.", ex);
                        }
                    }

                    class BadPriceException : Exception
                    {
                        public BadPriceException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.9.e2",
                Tier = ExerciseTier.Core,
                Title = "The lock that won't turn",
                Prompt = """
                    Write a program with `Dictionary<string, string> keys = new()` holding `["cellar"] = "iron key"`, and a method `void Unlock(string door)` that prints `You try the DOOR door.`, then, in a try block, prints `The KEY turns.`, reading `keys[door]`. Its catch block for KeyNotFoundException prints `The lock doesn't turn.` and then rethrows with `throw;`.

                    Unlock the cellar, then the tower, inside one try block whose catch block for KeyNotFoundException prints `You'll need another way in.`:

                    ```text
                    You try the cellar door.
                    The iron key turns.
                    You try the tower door.
                    The lock doesn't turn.
                    You'll need another way in.
                    ```
                    """,
                ExpectedOutput = "You try the cellar door.\nThe iron key turns.\nYou try the tower door.\nThe lock doesn't turn.\nYou'll need another way in.",
                MustContain = ["void Unlock(string door)", "throw;"],
                MustNotContain = ["throw ex;"],
                Hint = "Copy the shape of the smith: Unlock's catch block prints its line and then throw; on its own. The top-level catch block gets the same KeyNotFoundException.",
                Solution = """
                    Dictionary<string, string> keys = new()
                    {
                        ["cellar"] = "iron key",
                    };

                    try
                    {
                        Unlock("cellar");
                        Unlock("tower");
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("You'll need another way in.");
                    }

                    void Unlock(string door)
                    {
                        Console.WriteLine($"You try the {door} door.");
                        try
                        {
                            Console.WriteLine($"The {keys[door]} turns.");
                        }
                        catch (KeyNotFoundException)
                        {
                            Console.WriteLine("The lock doesn't turn.");
                            throw;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.9.e3",
                Tier = ExerciseTier.Core,
                Title = "The cause that went missing",
                Prompt = """
                    This wraps the FormatException, but doesn't keep it, so the cause line is empty: `  because:` and nothing more. Give MapLoadException a second constructor parameter, `Exception inner`, pass both to the base class, and hand ex over in the throw, so it prints:

                    ```text
                    The map row 'B4:deep' couldn't be read.
                      because: The input string 'deep' was not in a correct format.
                    ```
                    """,
                StarterCode = """
                    try
                    {
                        Console.WriteLine(Depth("B4:deep"));
                    }
                    catch (MapLoadException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine($"  because: {ex.InnerException?.Message}");
                    }

                    int Depth(string row)
                    {
                        try
                        {
                            return int.Parse(row.Split(':')[1]);
                        }
                        catch (FormatException)
                        {
                            throw new MapLoadException($"The map row '{row}' couldn't be read.");
                        }
                    }

                    class MapLoadException : Exception
                    {
                        public MapLoadException(string message)
                            : base(message)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "The map row 'B4:deep' couldn't be read.\n  because: The input string 'deep' was not in a correct format.",
                MustContain = [": base(message, inner)", "catch (FormatException ex)"],
                Hint = "Three changes: catch (FormatException ex), so there's something to hand over; the constructor takes (string message, Exception inner) and calls : base(message, inner); and the throw passes ex as its second argument.",
                Solution = """
                    try
                    {
                        Console.WriteLine(Depth("B4:deep"));
                    }
                    catch (MapLoadException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine($"  because: {ex.InnerException?.Message}");
                    }

                    int Depth(string row)
                    {
                        try
                        {
                            return int.Parse(row.Split(':')[1]);
                        }
                        catch (FormatException ex)
                        {
                            throw new MapLoadException($"The map row '{row}' couldn't be read.", ex);
                        }
                    }

                    class MapLoadException : Exception
                    {
                        public MapLoadException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Nothing to rethrow",
                Prompt = """
                    This doesn't compile: **CS0156**, A throw statement with no arguments is not allowed outside of a catch clause. `throw;` only means something inside a catch block, where there's an exception to pass on. Here there isn't one: throw a new InvalidOperationException with the message `The bridge is out.` instead, so it prints:

                    ```text
                    You cross the ford.
                    Can't cross: The bridge is out.
                    ```
                    """,
                StarterCode = """
                    string[] crossings = ["ford", "bridge"];
                    foreach (string crossing in crossings)
                    {
                        try
                        {
                            Cross(crossing);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"Can't cross: {ex.Message}");
                        }
                    }

                    void Cross(string crossing)
                    {
                        if (crossing == "bridge")
                        {
                            throw;
                        }

                        Console.WriteLine($"You cross the {crossing}.");
                    }
                    """,
                ExpectedOutput = "You cross the ford.\nCan't cross: The bridge is out.",
                MustContain = ["throw new InvalidOperationException(\"The bridge is out.\");"],
                Hint = "Outside a catch block, a throw needs an exception after it: throw new InvalidOperationException(\"The bridge is out.\");.",
                Solution = """
                    string[] crossings = ["ford", "bridge"];
                    foreach (string crossing in crossings)
                    {
                        try
                        {
                            Cross(crossing);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"Can't cross: {ex.Message}");
                        }
                    }

                    void Cross(string crossing)
                    {
                        if (crossing == "bridge")
                        {
                            throw new InvalidOperationException("The bridge is out.");
                        }

                        Console.WriteLine($"You cross the {crossing}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: wrap it",
                Prompt = """
                    Without looking back, write a custom exception `RecipeException` whose constructor takes a message and an inner exception and passes both on. Write `string Ingredient(string recipe, int step)`, which reads `recipes[recipe][step]` from `Dictionary<string, string[]> recipes = new()` holding `["stew"] = ["water", "turnip", "salt"]`. It catches an IndexOutOfRangeException and wraps it in a RecipeException with the message `The stew has no step N.`

                    Print step 1 and step 5 of the stew inside a try block. The catch block prints the Message, then `  Inner:` and the inner exception's Message:

                    ```text
                    Step 1: turnip
                    The stew has no step 5.
                      Inner: Index was outside the bounds of the array.
                    ```
                    """,
                ExpectedOutput = "Step 1: turnip\nThe stew has no step 5.\n  Inner: Index was outside the bounds of the array.",
                MustContain = ["class RecipeException : Exception", ": base(message, inner)", "catch (IndexOutOfRangeException ex)", "InnerException"],
                MustNotContain = ["no step 5", "bounds of the array"],
                Hint = "In Ingredient, try { return recipes[recipe][step]; } and catch (IndexOutOfRangeException ex) { throw new RecipeException($\"The {recipe} has no step {step}.\", ex); }.",
                Solution = """
                    Dictionary<string, string[]> recipes = new()
                    {
                        ["stew"] = ["water", "turnip", "salt"],
                    };

                    try
                    {
                        Console.WriteLine($"Step 1: {Ingredient("stew", 1)}");
                        Console.WriteLine($"Step 5: {Ingredient("stew", 5)}");
                    }
                    catch (RecipeException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine($"  Inner: {ex.InnerException?.Message}");
                    }

                    string Ingredient(string recipe, int step)
                    {
                        try
                        {
                            return recipes[recipe][step];
                        }
                        catch (IndexOutOfRangeException ex)
                        {
                            throw new RecipeException($"The {recipe} has no step {step}.", ex);
                        }
                    }

                    class RecipeException : Exception
                    {
                        public RecipeException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Down the chain",
                Prompt = """
                    Write two custom exceptions with primary constructors that pass a message and an inner exception straight on: `JourneyException` and `StageException`.

                    Write `void Travel(string[] stages)`, which calls `Walk` for each stage and wraps any StageException in a JourneyException with the message `The journey to the coast failed.` Write `void Walk(string stage)`, for stages such as `hills:12`, which parses the miles and prints `You walk N miles through the PLACE.`, and wraps a FormatException in a StageException with the message `The PLACE stage is unreadable.`

                    Call `Travel(["hills:12", "marsh:far", "coast:5"])` inside a try block. Its catch block walks the chain with a for loop and prints each exception's Message, numbered from 1:

                    ```text
                    You walk 12 miles through the hills.
                    1. The journey to the coast failed.
                    2. The marsh stage is unreadable.
                    3. The input string 'far' was not in a correct format.
                    ```
                    """,
                ExpectedOutput = "You walk 12 miles through the hills.\n1. The journey to the coast failed.\n2. The marsh stage is unreadable.\n3. The input string 'far' was not in a correct format.",
                MustContain = ["class JourneyException", "class StageException", "e = e.InnerException", "for ("],
                MustNotContain = ["1. The journey", "2. The marsh"],
                Hint = "for (Exception? e = ex; e is not null; e = e.InnerException) visits each layer, top first. Keep a counter beside it for the numbers.",
                Solution = """
                    try
                    {
                        Travel(["hills:12", "marsh:far", "coast:5"]);
                    }
                    catch (JourneyException ex)
                    {
                        int number = 1;
                        for (Exception? e = ex; e is not null; e = e.InnerException)
                        {
                            Console.WriteLine($"{number}. {e.Message}");
                            number++;
                        }
                    }

                    void Travel(string[] stages)
                    {
                        try
                        {
                            foreach (string stage in stages)
                            {
                                Walk(stage);
                            }
                        }
                        catch (StageException ex)
                        {
                            throw new JourneyException("The journey to the coast failed.", ex);
                        }
                    }

                    void Walk(string stage)
                    {
                        string[] parts = stage.Split(':');
                        try
                        {
                            Console.WriteLine($"You walk {int.Parse(parts[1])} miles through the {parts[0]}.");
                        }
                        catch (FormatException ex)
                        {
                            throw new StageException($"The {parts[0]} stage is unreadable.", ex);
                        }
                    }

                    class JourneyException(string message, Exception inner) : Exception(message, inner)
                    {
                    }

                    class StageException(string message, Exception inner) : Exception(message, inner)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the trace",
                Prompt = """
                    This works, but Sell's catch block passes the exception on with `throw ex;`, which starts its stack trace again from that line and hides where the problem really was. Pass it on properly, with a rethrow. The output stays the same:

                    ```text
                    The merchant checks his ledger.
                    No such item in the ledger.
                    ```
                    """,
                StarterCode = """
                    Dictionary<string, int> ledger = new()
                    {
                        ["wool"] = 4,
                    };

                    try
                    {
                        Sell("silk");
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("No such item in the ledger.");
                    }

                    void Sell(string item)
                    {
                        try
                        {
                            Console.WriteLine($"You sell the {item} for {ledger[item]} gold.");
                        }
                        catch (KeyNotFoundException ex)
                        {
                            Console.WriteLine("The merchant checks his ledger.");
                            throw ex;
                        }
                    }
                    """,
                ExpectedOutput = "The merchant checks his ledger.\nNo such item in the ledger.",
                MustContain = ["throw;"],
                MustNotContain = ["throw ex;"],
                Hint = "throw; on its own passes on the exception you caught, trace and all. Then the catch block doesn't need the name ex either: catch (KeyNotFoundException).",
                Solution = """
                    Dictionary<string, int> ledger = new()
                    {
                        ["wool"] = 4,
                    };

                    try
                    {
                        Sell("silk");
                    }
                    catch (KeyNotFoundException)
                    {
                        Console.WriteLine("No such item in the ledger.");
                    }

                    void Sell(string item)
                    {
                        try
                        {
                            Console.WriteLine($"You sell the {item} for {ledger[item]} gold.");
                        }
                        catch (KeyNotFoundException)
                        {
                            Console.WriteLine("The merchant checks his ledger.");
                            throw;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The save slots",
                Prompt = """
                    A save slot holds the party, one hero to a line: `name,role,level`. Write:

                    - `record Hero(string Name, string Role, int Level);`
                    - `HeroLoadException`, whose constructor takes `(int lineNumber, string line, Exception inner)` and passes on the message `Line N is damaged: 'LINE'.` and the inner exception;
                    - `SaveSlotException`, whose constructor takes `(string slot, Exception inner)` and passes on the message `Slot S couldn't be loaded.` and the inner exception;
                    - `Hero LoadHero(string line, int lineNumber)`, which wraps a FormatException from parsing the level in a HeroLoadException;
                    - `List<Hero> LoadSlot(string slot, string[] lines)`, which loads every line, numbering them from 1, and wraps a HeroLoadException in a SaveSlotException.

                    Load these two slots in a loop. A slot that loads prints `Slot S:` and each hero's name and level. A slot that doesn't is caught as a SaveSlotException, and its chain is printed with a for loop, two more spaces in for each layer down:

                    ```
                    (string Slot, string[] Lines)[] slots =
                    [
                        ("1", ["Ayla,ranger,7", "Cole,bard,5"]),
                        ("2", ["Bram,knight,6", "Dain,warden,x"])
                    ];
                    ```

                    ```text
                    Slot 1: Ayla 7, Cole 5
                    Slot 2 couldn't be loaded.
                      Line 2 is damaged: 'Dain,warden,x'.
                        The input string 'x' was not in a correct format.
                    ```
                    """,
                ExpectedOutput = "Slot 1: Ayla 7, Cole 5\nSlot 2 couldn't be loaded.\n  Line 2 is damaged: 'Dain,warden,x'.\n    The input string 'x' was not in a correct format.",
                MustContain = ["record Hero(string Name, string Role, int Level)", "class HeroLoadException", "class SaveSlotException", "Hero LoadHero(string line, int lineNumber)", "List<Hero> LoadSlot(string slot, string[] lines)", "e = e.InnerException"],
                MustNotContain = ["Slot 2 couldn't", "Line 2 is damaged"],
                Hint = "LoadSlot's for loop calls LoadHero(lines[i], i + 1) inside a try block, and its catch (HeroLoadException ex) throws new SaveSlotException(slot, ex). At the top, \"\".PadLeft(depth * 2) gives the indent.",
                Solution = """
                    (string Slot, string[] Lines)[] slots =
                    [
                        ("1", ["Ayla,ranger,7", "Cole,bard,5"]),
                        ("2", ["Bram,knight,6", "Dain,warden,x"])
                    ];

                    foreach ((string slot, string[] lines) in slots)
                    {
                        try
                        {
                            List<Hero> party = LoadSlot(slot, lines);
                            IEnumerable<string> names = party.Select(hero => $"{hero.Name} {hero.Level}");
                            Console.WriteLine($"Slot {slot}: {string.Join(", ", names)}");
                        }
                        catch (SaveSlotException ex)
                        {
                            int depth = 0;
                            for (Exception? e = ex; e is not null; e = e.InnerException)
                            {
                                Console.WriteLine($"{"".PadLeft(depth * 2)}{e.Message}");
                                depth++;
                            }
                        }
                    }

                    Hero LoadHero(string line, int lineNumber)
                    {
                        string[] parts = line.Split(',');
                        try
                        {
                            return new Hero(parts[0], parts[1], int.Parse(parts[2]));
                        }
                        catch (FormatException ex)
                        {
                            throw new HeroLoadException(lineNumber, line, ex);
                        }
                    }

                    List<Hero> LoadSlot(string slot, string[] lines)
                    {
                        List<Hero> party = [];
                        try
                        {
                            for (int i = 0; i < lines.Length; i++)
                            {
                                party.Add(LoadHero(lines[i], i + 1));
                            }
                        }
                        catch (HeroLoadException ex)
                        {
                            throw new SaveSlotException(slot, ex);
                        }

                        return party;
                    }

                    record Hero(string Name, string Role, int Level);

                    class HeroLoadException : Exception
                    {
                        public HeroLoadException(int lineNumber, string line, Exception inner)
                            : base($"Line {lineNumber} is damaged: '{line}'.", inner)
                        {
                        }
                    }

                    class SaveSlotException : Exception
                    {
                        public SaveSlotException(string slot, Exception inner)
                            : base($"Slot {slot} couldn't be loaded.", inner)
                        {
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.1.9.d1",
                Prompt = """
                    LoadLevel used to let its FormatException out, and the top caught it. Since it started wrapping it, the program crashes with `LevelLoadException: Ayla's level couldn't be read.`: the FormatException now travels inside the LevelLoadException, and nothing catches that. Catch the LevelLoadException at the top instead, and print its Message, then the inner exception's Message after `  because: `, so it prints:

                    ```text
                    Ayla's level couldn't be read.
                      because: The input string 'seven' was not in a correct format.
                    ```
                    """,
                BrokenCode = """
                    try
                    {
                        Console.WriteLine(LoadLevel("Ayla", "seven"));
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine($"Bad number: {ex.Message}");
                    }

                    int LoadLevel(string name, string text)
                    {
                        try
                        {
                            return int.Parse(text);
                        }
                        catch (FormatException ex)
                        {
                            throw new LevelLoadException($"{name}'s level couldn't be read.", ex);
                        }
                    }

                    class LevelLoadException(string message, Exception inner) : Exception(message, inner)
                    {
                    }
                    """,
                ExpectedOutput = "Ayla's level couldn't be read.\n  because: The input string 'seven' was not in a correct format.",
                Hint = "The exception that reaches the top is a LevelLoadException now. catch (LevelLoadException ex), then ex.Message and ex.InnerException?.Message.",
                Solution = """
                    try
                    {
                        Console.WriteLine(LoadLevel("Ayla", "seven"));
                    }
                    catch (LevelLoadException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine($"  because: {ex.InnerException?.Message}");
                    }

                    int LoadLevel(string name, string text)
                    {
                        try
                        {
                            return int.Parse(text);
                        }
                        catch (FormatException ex)
                        {
                            throw new LevelLoadException($"{name}'s level couldn't be read.", ex);
                        }
                    }

                    class LevelLoadException(string message, Exception inner) : Exception(message, inner)
                    {
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does throw; on its own, inside a catch block, do?",
                null,
                ["Throws the exception that was caught again, unchanged, with its stack trace intact", "Ends the program", "Throws a new, empty exception", "Catches the exception a second time"],
                0,
                "throw; is a rethrow: the very same exception carries on to the callers, as if the catch block had only looked at it on the way past."),
            new QuizQuestion(
                "What's the difference between throw; and throw ex; in a catch block?",
                null,
                ["throw ex; starts the stack trace again from that line, hiding where the problem really was", "throw ex; throws a copy of the exception", "throw; doesn't compile inside a catch block", "There's no difference"],
                0,
                "Both pass on the same exception object, but throw ex; treats that line as where it was thrown, so the trace loses its real starting point. Always write throw;."),
            new QuizQuestion(
                "What is an inner exception?",
                null,
                ["The exception that caused this one, kept in its InnerException property when one exception is wrapped in another", "An exception thrown inside a try block", "An exception that only exists inside a method", "The first catch block's exception"],
                0,
                "Wrapping passes the caught exception to the new one's constructor. The new one says what was being done; its InnerException says why it failed."),
            new QuizQuestion(
                "Why wrap a FormatException in a SaveLoadException?",
                null,
                ["So the caller learns what was being done, a save being loaded, while the FormatException inside still says why", "Because FormatException can't be caught", "To make the program faster", "Because only custom exceptions have messages"],
                0,
                "Each layer adds what it knows. The menu that loads saves understands a SaveLoadException; the FormatException inside keeps the detail."),
            new QuizQuestion(
                "What does the compiler say about this method?",
                "void Cross()\n{\n    throw;\n}",
                ["CS0156, A throw statement with no arguments is not allowed outside of a catch clause", "Nothing: it rethrows the last exception", "CS0155", "CS1524, Expected catch or finally"],
                0,
                "throw; passes on the exception a catch block caught. Outside a catch block there's no such exception, so it doesn't compile."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.9.c1", "What does it mean to rethrow?", "To throw the exception you caught again, written throw; on its own, so it carries on to the caller with its stack trace intact."),
            new RecapCard("4.1.9.c2", "What is an inner exception?", "The exception that caused this one, kept in its InnerException property when one exception is wrapped in another."),
            new RecapCard("4.1.9.c3", "How does a custom exception keep an inner exception?", "Its constructor takes (string message, Exception inner) and passes both on with : base(message, inner)."),
            new RecapCard("4.1.9.c4", "Why write throw; and never throw ex;?", "throw ex; restarts the stack trace from the catch block, hiding where the problem really happened."),
        ],
    };

    private static LessonContent ReadingAStackTrace() => new()
    {
        LessonId = "4.1.10",
        Concept = """
            An exception's message says what went wrong. Its **stack trace** says where, and how the program got there: it's the list of method calls that were running when the exception was thrown, newest first. It's the call stack (lesson 1.14.3) at that moment, written down.

            **Why you'd want it.** In a program with hundreds of methods, "The bag is full." could have come from anywhere. The stack trace names the method that threw, the method that called it, and so on back to the start. A crash doesn't wait for you to set a breakpoint: the stack trace is the record of the calls it leaves behind. (Unit 4.3 shows the debugger's own view of the call stack, while a program is paused.)

            Think of footprints in the snow, followed backwards from where the traveller fell: they show exactly which way she came.

            **Where you see it.** When you check an exercise and the program crashes, Sharpen's report shows the exception's class and message, and the stack trace under them. The Run screen shows just the first line.

            **A program that crashes:**

            ```
            Bag bag = new Bag();
            Shop shop = new Shop();
            shop.Buy(bag, "rope");
            shop.Buy(bag, "torch");
            shop.Buy(bag, "lantern");

            class Shop
            {
                public void Buy(Bag bag, string item)
                {
                    Console.WriteLine($"You buy a {item}.");
                    bag.Add(item);
                }
            }

            class Bag
            {
                private readonly List<string> _items = [];

                public void Add(string item)
                {
                    if (_items.Count == 2)
                    {
                        throw new InvalidOperationException("The bag is full.");
                    }

                    _items.Add(item);
                }
            }
            ```

            It prints three lines, then crashes, and the report reads:

            ```text
            InvalidOperationException: The bag is full.
            at Bag.Add(String item)
            at Shop.Buy(Bag bag, String item)
            at Program.<Main>$(String[] args)
            ```

            **Reading it, line by line:**

            1. The first line is the exception's class and message: what went wrong.
            2. Each `at` line is one method that was running, with its class, its name, and its parameters' types and names. .NET writes types by their .NET names: String for string, and Int32 for int.
            3. The top `at` line is where the exception was thrown: Bag.Add.
            4. Each line called the one above it. Shop.Buy called Bag.Add, and the top-level statements called Shop.Buy.
            5. The bottom line is where everything started: `Program.<Main>$`, the method the compiler makes from your top-level statements (lesson 1.18.3).

            **.NET's own lines.** When .NET throws the exception, the top lines are .NET's own methods, all starting with `System.`. A crash in int.Parse looks something like this; the exact lines inside .NET can differ between versions:

            ```text
            FormatException: The input string 'ten' was not in a correct format.
            at System.Number.ThrowFormatException[TChar](ReadOnlySpan`1 value)
            at System.Int32.Parse(String s)
            at Hero.SetLevel(String text)
            at Program.<Main>$(String[] args)
            ```

            .NET is reporting your mistake, not making its own. Skip down to the first line that's your code, `Hero.SetLevel`: that's where your program did the risky thing.

            **Methods among top-level statements.** They get a name the compiler makes, with yours inside it, something like `Program.<<Main>$>g__DaysOfFood|0_0(String typed)`. Look for your method's name after `g__`.

            **No line numbers here.** On a PC, each `at` line usually ends with the file and the line it had reached, such as `Program.cs:line 14`. Sharpen builds programs without that information, so its traces name the methods but not the lines. Find the method, then look in it for what could throw that exception.

            **Using a trace:**

            1. Read the first line: what went wrong.
            2. Find the first `at` line of your own code: where it went wrong.
            3. Read down from there: how the program got there, and what each caller handed in. The bug is often in a caller that passed a bad value, not in the method that threw. Here, Bag.Add was right to refuse; Shop.Buy should have checked the bag first.
            4. To see the values, put a breakpoint in that method (lesson 1.6.2) and run again.

            **Common mistakes:**

            - Starting at the bottom. The top is where it happened; the bottom is just where the program began.
            - Stopping at the first `System.` line, as if .NET had a bug.
            - Fixing the method that threw when the bad value came from its caller.
            - Rethrowing with `throw ex;`, which restarts the trace at the catch block and hides the real top (lesson 4.1.9).
            """,
        UnderTheHood = """
            **How it's made.** As an exception travels back through the calls, .NET notes each method it passes through. So a trace runs from where the exception was thrown back to where it was caught. A crash's trace goes all the way back to the program's start; an exception you catch has a shorter one, back to the method with the catch block. Sharpen's report shows the first six `at` lines, which is nearly always enough to reach your own code.

            **In code.** An exception's StackTrace property holds the trace as text. It's a `string?`, null for an exception that was never thrown. It's useful in a report you read later, such as a log (unit 4.9). Never write code that depends on its exact text, which changes with how the program was built: decide by the exception's class and properties, as always.

            **Why the odd names.** Your top-level statements become a method called `<Main>$`, and methods written among them become local functions inside it, with names like `<<Main>$>g__Average|0_0`. The angle brackets and the dollar sign are there so the names can never clash with one you'd write.

            **In Unity.** From Part 5, Unity's Console shows a stack trace like these under every error, with the file and line of each call. Reading them quickly is one of the most useful habits a game programmer has.
            """,
        Examples =
        [
            new WorkedExample(
                "The full bag, caught",
                """
                Bag bag = new Bag();
                Shop shop = new Shop();

                try
                {
                    shop.Buy(bag, "rope");
                    shop.Buy(bag, "torch");
                    shop.Buy(bag, "lantern");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Caught: {ex.Message}");
                }

                class Shop
                {
                    public void Buy(Bag bag, string item)
                    {
                        Console.WriteLine($"You buy a {item}.");
                        bag.Add(item);
                    }
                }

                class Bag
                {
                    private readonly List<string> _items = [];

                    public void Add(string item)
                    {
                        if (_items.Count == 2)
                        {
                            throw new InvalidOperationException("The bag is full.");
                        }

                        _items.Add(item);
                    }
                }
                """,
                """
                This prints:

                ```text
                You buy a rope.
                You buy a torch.
                You buy a lantern.
                Caught: The bag is full.
                ```

                The program from the Concept, with a catch block, so it runs to the end. Take the try and catch away, and it crashes with the trace from the Concept:

                ```text
                InvalidOperationException: The bag is full.
                at Bag.Add(String item)
                at Shop.Buy(Bag bag, String item)
                at Program.<Main>$(String[] args)
                ```

                Read it from the top: the bag refused the lantern, inside Add; Buy had called Add; and the top-level statements had called Buy. Notice that the shop already printed `You buy a lantern.` before the bag refused it. That's the real bug, in the caller: Buy should check the bag before selling.

                **Try this:** move `Console.WriteLine($"You buy a {item}.");` below `bag.Add(item);` in Buy. Now nothing is promised until the bag has taken it.
                """),
            new WorkedExample(
                "Watching the stack unwind",
                """
                try
                {
                    Round();
                }
                catch (KeyNotFoundException ex)
                {
                    Console.WriteLine($"Caught in the top-level code: {ex.GetType().Name}");
                }

                void Round()
                {
                    Console.WriteLine("enter Round");
                    try
                    {
                        Cast();
                    }
                    finally
                    {
                        Console.WriteLine("leave Round");
                    }
                }

                void Cast()
                {
                    Console.WriteLine("enter Cast");
                    try
                    {
                        Find("ember");
                    }
                    finally
                    {
                        Console.WriteLine("leave Cast");
                    }
                }

                void Find(string spell)
                {
                    Console.WriteLine("enter Find");
                    Dictionary<string, int> spellbook = new()
                    {
                        ["frost"] = 3,
                    };

                    try
                    {
                        Console.WriteLine(spellbook[spell]);
                    }
                    finally
                    {
                        Console.WriteLine("leave Find");
                    }
                }
                """,
                """
                This prints:

                ```text
                enter Round
                enter Cast
                enter Find
                leave Find
                leave Cast
                leave Round
                Caught in the top-level code: KeyNotFoundException
                ```

                Each method prints when it starts, and its finally block prints as it's left (lesson 4.1.4). The calls go down: Round, Cast, Find. The spellbook has no ember, so Find throws, and the methods are left in the opposite order: Find, Cast, Round.

                The leave lines are in the same order as a stack trace's lines: newest first. Without the catch block, the crash report would list Find at the top and Round below it, under the KeyNotFoundException's message, then the top-level statements, each with the odd name the compiler gives a method written among them.

                **Try this:** add `["ember"] = 5,` to the spellbook. Now Find prints 5, and every method leaves normally, in the same order.
                """),
            new WorkedExample(
                "The bug in the caller",
                """
                Hero wolf = new Hero("Wolf", 30);

                Combat.Strike(wolf, 9, 4);
                Combat.Strike(wolf, 3, 7);

                static class Combat
                {
                    public static void Strike(Hero target, int might, int armour)
                    {
                        int damage = Math.Max(1, might - armour);
                        target.TakeDamage(damage);
                        Console.WriteLine($"{target.Name} takes {damage}. Health: {target.Health}");
                    }
                }

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount)
                    {
                        if (amount < 0)
                        {
                            throw new ArgumentException($"Damage can't be negative: {amount}.");
                        }

                        Health = Math.Max(0, Health - amount);
                    }
                }
                """,
                """
                This prints:

                ```text
                Wolf takes 5. Health: 25
                Wolf takes 1. Health: 24
                ```

                This is the fixed version. Before the fix, Strike worked out `might - armour` with no floor, and the second blow, 3 − 7, crashed with:

                ```text
                ArgumentException: Damage can't be negative: -4.
                at Hero.TakeDamage(Int32 amount)
                at Combat.Strike(Hero target, Int32 might, Int32 armour)
                at Program.<Main>$(String[] args)
                ```

                The top line is TakeDamage, but TakeDamage was right: negative damage is nonsense, and it said so. The trace's next line says who handed it the -4: Strike. That's where the fix belongs, with Math.Max making every blow do at least 1.

                **Try this:** call `Combat.Strike(wolf, 20, 0);` four more times, and watch the health stop at 0.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Lantern lantern = new Lantern();
                Camp.Settle(lantern);

                static class Camp
                {
                    public static void Settle(Lantern lantern)
                    {
                        lantern.Light();
                    }
                }

                class Lantern
                {
                    public void Light()
                    {
                        throw new InvalidOperationException("The lantern has no oil.");
                    }
                }
                """,
                "Which line comes first under the message in the stack trace?",
                ["at Lantern.Light()", "at Camp.Settle(Lantern lantern)", "at Program.<Main>$(String[] args)", "at System.InvalidOperationException()"],
                0,
                "The top at line is where the exception was thrown: Lantern.Light. Camp.Settle, which called it, comes next, and the top-level statements are at the bottom."),
            new PredictQuestion(
                """
                Inn.CheckIn("ten");

                static class Inn
                {
                    public static void CheckIn(string nights)
                    {
                        Console.WriteLine($"Staying {int.Parse(nights)} nights.");
                    }
                }
                """,
                "In the crash's stack trace, which is the first line of your own code?",
                ["at Inn.CheckIn(String nights)", "at System.Int32.Parse(String s)", "at Program.<Main>$(String[] args)", "FormatException: The input string 'ten' was not in a correct format."],
                0,
                "The lines starting with System. are .NET's own, inside int.Parse. Below them, the first line that's yours is Inn.CheckIn, the method that handed int.Parse the text."),
            new PredictQuestion(
                """
                int[] two = [1, 2];
                A();

                void A() => B();
                void B() => C();
                void C() => Console.WriteLine(two[5]);
                """,
                "How many at lines of your own code does the crash's stack trace have?",
                ["4: C, B, A and the top-level statements", "1: just C", "3: A, B and C", "None: an IndexOutOfRangeException has no stack trace"],
                0,
                "C threw, B called C, A called B, and the top-level statements called A. Each running method is a line, and the local functions appear with the odd names the compiler gives them."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.10.e1",
                Tier = ExerciseTier.Core,
                Title = "The program behind the trace",
                Prompt = """
                    A crash report gave this stack trace:

                    ```text
                    InvalidOperationException: The quiver is empty.
                    at Quiver.Draw()
                    at Archer.Shoot(Quiver quiver)
                    at Program.<Main>$(String[] args)
                    ```

                    Write a program that would give it. A `Quiver` has a private count of arrows, starting at 1, and a method `public void Draw()` that throws an InvalidOperationException with the message `The quiver is empty.` when there are none, and otherwise takes one away. An `Archer` has a method `public void Shoot(Quiver quiver)` that draws an arrow and prints `Thwip.`

                    The top-level code makes a quiver and an archer, and shoots twice inside a try block, whose catch block prints the exception's class name, a colon and its Message:

                    ```text
                    Thwip.
                    InvalidOperationException: The quiver is empty.
                    ```
                    """,
                ExpectedOutput = "Thwip.\nInvalidOperationException: The quiver is empty.",
                MustContain = ["class Quiver", "public void Draw()", "class Archer", "public void Shoot(Quiver quiver)", "throw new InvalidOperationException(\"The quiver is empty.\")"],
                Hint = "Read the trace from the bottom up to see the calls: the top-level code calls archer.Shoot(quiver), and Shoot calls quiver.Draw(). Draw is at the top, so it's the one that throws.",
                Solution = """
                    Quiver quiver = new Quiver();
                    Archer archer = new Archer();

                    try
                    {
                        archer.Shoot(quiver);
                        archer.Shoot(quiver);
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
                    }

                    class Quiver
                    {
                        private int _arrows = 1;

                        public void Draw()
                        {
                            if (_arrows == 0)
                            {
                                throw new InvalidOperationException("The quiver is empty.");
                            }

                            _arrows--;
                        }
                    }

                    class Archer
                    {
                        public void Shoot(Quiver quiver)
                        {
                            quiver.Draw();
                            Console.WriteLine("Thwip.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Follow the trace to the bug",
                Prompt = """
                    This crashes, and the report says:

                    ```text
                    IndexOutOfRangeException: Index was outside the bounds of the array.
                    at Party.Leader()
                    at Program.<Main>$(String[] args)
                    ```

                    The top line names the method. Fix it, so the leader is the first member, and the program prints:

                    ```text
                    Leader: Ayla
                    ```
                    """,
                StarterCode = """
                    Party party = new Party(["Ayla", "Bram", "Cole"]);
                    Console.WriteLine($"Leader: {party.Leader()}");

                    class Party(string[] members)
                    {
                        private readonly string[] _members = members;

                        public string Leader() => _members[_members.Length];
                    }
                    """,
                ExpectedOutput = "Leader: Ayla",
                MustContain = ["public string Leader()"],
                Hint = "Party.Leader is at the top, so the bad index is in it. The first member is at index 0; Length is one past the last.",
                Solution = """
                    Party party = new Party(["Ayla", "Bram", "Cole"]);
                    Console.WriteLine($"Leader: {party.Leader()}");

                    class Party(string[] members)
                    {
                        private readonly string[] _members = members;

                        public string Leader() => _members[0];
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Not the method that threw",
                Prompt = """
                    This crashes on the second blow, with:

                    ```text
                    ArgumentException: Damage can't be negative: -3.
                    at Hero.TakeDamage(Int32 amount)
                    at Combat.Strike(Hero target, Int32 might, Int32 armour)
                    at Program.<Main>$(String[] args)
                    ```

                    TakeDamage is right to refuse negative damage. The trace's next line shows who handed it the -3. Fix that method, so every blow does at least 1 damage, and the program prints:

                    ```text
                    Bram takes 6. Health: 34
                    Bram takes 1. Health: 33
                    ```
                    """,
                StarterCode = """
                    Hero bram = new Hero("Bram", 40);
                    Combat.Strike(bram, 10, 4);
                    Combat.Strike(bram, 2, 5);

                    static class Combat
                    {
                        public static void Strike(Hero target, int might, int armour)
                        {
                            int damage = might - armour;
                            target.TakeDamage(damage);
                            Console.WriteLine($"{target.Name} takes {damage}. Health: {target.Health}");
                        }
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount)
                        {
                            if (amount < 0)
                            {
                                throw new ArgumentException($"Damage can't be negative: {amount}.");
                            }

                            Health = Math.Max(0, Health - amount);
                        }
                    }
                    """,
                ExpectedOutput = "Bram takes 6. Health: 34\nBram takes 1. Health: 33",
                MustContain = ["throw new ArgumentException(", "Math.Max(1,"],
                Hint = "The fix is in Combat.Strike, the caller: Math.Max(1, might - armour). Leave TakeDamage's check alone; it caught the bug.",
                Solution = """
                    Hero bram = new Hero("Bram", 40);
                    Combat.Strike(bram, 10, 4);
                    Combat.Strike(bram, 2, 5);

                    static class Combat
                    {
                        public static void Strike(Hero target, int might, int armour)
                        {
                            int damage = Math.Max(1, might - armour);
                            target.TakeDamage(damage);
                            Console.WriteLine($"{target.Name} takes {damage}. Health: {target.Health}");
                        }
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount)
                        {
                            if (amount < 0)
                            {
                                throw new ArgumentException($"Damage can't be negative: {amount}.");
                            }

                            Health = Math.Max(0, Health - amount);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Your code under .NET's",
                Prompt = """
                    Write the program behind this trace, shortened here to the .NET line that matters:

                    ```text
                    FormatException: The input string 'ten' was not in a correct format.
                    at System.Int32.Parse(String s)
                    at Hero.SetLevel(String text)
                    at Program.<Main>$(String[] args)
                    ```

                    A `Hero` has an `int Level` property that only the class can set, and a method `public void SetLevel(string text)` that sets it with int.Parse. The top-level code makes a hero, sets the level from `"7"` and prints it, then sets it from `"ten"`, all inside a try block whose catch block for FormatException prints `Caught at the top:` and the Message:

                    ```text
                    Level 7
                    Caught at the top: The input string 'ten' was not in a correct format.
                    ```
                    """,
                ExpectedOutput = "Level 7\nCaught at the top: The input string 'ten' was not in a correct format.",
                MustContain = ["class Hero", "public void SetLevel(string text)", "int.Parse(text)", "catch (FormatException ex)"],
                MustNotContain = ["correct format.\""],
                Hint = "SetLevel has no try block: the trace shows the exception travelling out of it, through to the top-level code. public int Level { get; private set; } and Level = int.Parse(text);.",
                Solution = """
                    Hero hero = new Hero();
                    try
                    {
                        hero.SetLevel("7");
                        Console.WriteLine($"Level {hero.Level}");
                        hero.SetLevel("ten");
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine($"Caught at the top: {ex.Message}");
                    }

                    class Hero
                    {
                        public int Level { get; private set; }

                        public void SetLevel(string text)
                        {
                            Level = int.Parse(text);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three calls deep",
                Prompt = """
                    Without looking back, write the program behind this trace:

                    ```text
                    KeyNotFoundException: The given key 'ember' was not present in the dictionary.
                    at Spellbook.Find(String name)
                    at Mage.Cast(String spell)
                    at Duel.Round(Mage mage, String spell)
                    at Program.<Main>$(String[] args)
                    ```

                    - `Spellbook` holds a private dictionary of spells and their mana costs, with just frost at 3, and `public int Find(string name)` reads it with `[name]`, unchecked.
                    - `Mage` holds a Spellbook, and `public void Cast(string spell)` prints `You cast SPELL for N mana.`, using Find.
                    - `static class Duel` has `public static void Round(Mage mage, string spell)`, which prints `A new round.` and then casts.

                    The top-level code runs a round with frost, then one with ember, inside a try block that catches the KeyNotFoundException and prints its Message:

                    ```text
                    A new round.
                    You cast frost for 3 mana.
                    A new round.
                    The given key 'ember' was not present in the dictionary.
                    ```
                    """,
                ExpectedOutput = "A new round.\nYou cast frost for 3 mana.\nA new round.\nThe given key 'ember' was not present in the dictionary.",
                MustContain = ["class Spellbook", "public int Find(string name)", "class Mage", "public void Cast(string spell)", "static class Duel", "public static void Round(Mage mage, string spell)", "catch (KeyNotFoundException ex)"],
                MustNotContain = ["was not present"],
                Hint = "Work up from the bottom of the trace: the top-level code calls Duel.Round, Round calls mage.Cast, and Cast calls the spellbook's Find. The Mage can make its own Spellbook in a field: private readonly Spellbook _book = new Spellbook();.",
                Solution = """
                    Mage mage = new Mage();
                    try
                    {
                        Duel.Round(mage, "frost");
                        Duel.Round(mage, "ember");
                    }
                    catch (KeyNotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    static class Duel
                    {
                        public static void Round(Mage mage, string spell)
                        {
                            Console.WriteLine("A new round.");
                            mage.Cast(spell);
                        }
                    }

                    class Mage
                    {
                        private readonly Spellbook _book = new Spellbook();

                        public void Cast(string spell)
                        {
                            Console.WriteLine($"You cast {spell} for {_book.Find(spell)} mana.");
                        }
                    }

                    class Spellbook
                    {
                        private readonly Dictionary<string, int> _costs = new()
                        {
                            ["frost"] = 3,
                        };

                        public int Find(string name) => _costs[name];
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The order of the leaving",
                Prompt = """
                    Write three methods that call each other, `Gate()`, then `Hall()`, then `Vault()`, each printing `enter NAME` at its start. Each puts the rest of its work in a try block with a finally block that prints `leave NAME`. Vault throws an InvalidOperationException with the message `The vault is sealed.`

                    Call Gate inside a try block at the top, whose catch block prints `Caught: ` and the Message. The leave lines come out in the order a stack trace lists them, newest first:

                    ```text
                    enter Gate
                    enter Hall
                    enter Vault
                    leave Vault
                    leave Hall
                    leave Gate
                    Caught: The vault is sealed.
                    ```
                    """,
                ExpectedOutput = "enter Gate\nenter Hall\nenter Vault\nleave Vault\nleave Hall\nleave Gate\nCaught: The vault is sealed.",
                MustContain = ["void Gate()", "void Hall()", "void Vault()", "finally", "throw new InvalidOperationException(\"The vault is sealed.\")"],
                Hint = "Each method is the same shape: print enter, then try { call the next one } finally { print leave }. Vault's try block holds the throw.",
                Solution = """
                    try
                    {
                        Gate();
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine($"Caught: {ex.Message}");
                    }

                    void Gate()
                    {
                        Console.WriteLine("enter Gate");
                        try
                        {
                            Hall();
                        }
                        finally
                        {
                            Console.WriteLine("leave Gate");
                        }
                    }

                    void Hall()
                    {
                        Console.WriteLine("enter Hall");
                        try
                        {
                            Vault();
                        }
                        finally
                        {
                            Console.WriteLine("leave Hall");
                        }
                    }

                    void Vault()
                    {
                        Console.WriteLine("enter Vault");
                        try
                        {
                            throw new InvalidOperationException("The vault is sealed.");
                        }
                        finally
                        {
                            Console.WriteLine("leave Vault");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A name the compiler made",
                Prompt = """
                    This crashes, and its trace's top lines read something like this:

                    ```text
                    DivideByZeroException: Attempted to divide by zero.
                    at Program.<<Main>$>g__Average|0_1(Int32[] hits)
                    at Program.<<Main>$>g__Report|0_0(String name, Int32[] hits)
                    ```

                    The method names are inside the compiler's names, after `g__`: Average threw, and Report called it. Fix the method that divides, so an empty array of hits averages 0, and the program prints:

                    ```text
                    Ayla: 11
                    Bram: 0
                    ```
                    """,
                StarterCode = """
                    Report("Ayla", [12, 10]);
                    Report("Bram", []);

                    void Report(string name, int[] hits)
                    {
                        Console.WriteLine($"{name}: {Average(hits)}");
                    }

                    int Average(int[] hits) => hits.Sum() / hits.Length;
                    """,
                ExpectedOutput = "Ayla: 11\nBram: 0",
                MustContain = ["int Average(int[] hits)"],
                Hint = "Average is the method after g__ on the top line. Check hits.Length before dividing, with the conditional operator.",
                Solution = """
                    Report("Ayla", [12, 10]);
                    Report("Bram", []);

                    void Report(string name, int[] hits)
                    {
                        Console.WriteLine($"{name}: {Average(hits)}");
                    }

                    int Average(int[] hits) => hits.Length == 0 ? 0 : hits.Sum() / hits.Length;
                    """,
            },
            new Exercise
            {
                Id = "4.1.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A crash-report reader",
                Prompt = """
                    Write a small tool that reads a crash report for you. The report is given as lines of text:

                    ```
                    string[] report =
                    [
                        "FormatException: The input string 'x' was not in a correct format.",
                        "at System.Number.ThrowFormatException[TChar](ReadOnlySpan`1 value)",
                        "at System.Int32.Parse(String s)",
                        "at Hero.SetLevel(String text)",
                        "at Inn.CheckIn(Hero guest, String level)",
                        "at Program.<Main>$(String[] args)"
                    ];
                    ```

                    Write these methods:

                    - `string What(string[] lines)`: the exception's class, everything before the first colon of the first line;
                    - `string MethodOf(string line)`: the method in an `at` line, everything between `at ` and the first `(`;
                    - `bool IsOwn(string line)`: true when an `at` line isn't .NET's own, which means it doesn't start with `at System.`;
                    - `string Where(string[] lines)`: the method of the first `at` line that's your own code;
                    - `string CallPath(string[] lines)`: the methods of your own lines in the order they were called, which is bottom to top, joined with ` -> `.

                    Print what, where and the path:

                    ```text
                    What: FormatException
                    Where: Hero.SetLevel
                    Path: Program.<Main>$ -> Inn.CheckIn -> Hero.SetLevel
                    ```
                    """,
                ExpectedOutput = "What: FormatException\nWhere: Hero.SetLevel\nPath: Program.<Main>$ -> Inn.CheckIn -> Hero.SetLevel",
                MustContain = ["string What(string[] lines)", "string MethodOf(string line)", "bool IsOwn(string line)", "string Where(string[] lines)", "string CallPath(string[] lines)"],
                MustNotContain = ["What: FormatException", "Where: Hero", "-> Inn.CheckIn ->"],
                Hint = "IndexOf finds the colon and the bracket, and Substring cuts between them: MethodOf is line.Substring(3, line.IndexOf('(') - 3). For CallPath, a for loop from the last line down to line 1 adds each own line's method to a list.",
                Solution = """
                    string[] report =
                    [
                        "FormatException: The input string 'x' was not in a correct format.",
                        "at System.Number.ThrowFormatException[TChar](ReadOnlySpan`1 value)",
                        "at System.Int32.Parse(String s)",
                        "at Hero.SetLevel(String text)",
                        "at Inn.CheckIn(Hero guest, String level)",
                        "at Program.<Main>$(String[] args)"
                    ];

                    Console.WriteLine($"What: {What(report)}");
                    Console.WriteLine($"Where: {Where(report)}");
                    Console.WriteLine($"Path: {CallPath(report)}");

                    string What(string[] lines) => lines[0].Substring(0, lines[0].IndexOf(':'));

                    string MethodOf(string line) => line.Substring(3, line.IndexOf('(') - 3);

                    bool IsOwn(string line) => !line.StartsWith("at System.");

                    string Where(string[] lines) => MethodOf(lines.Skip(1).First(IsOwn));

                    string CallPath(string[] lines)
                    {
                        List<string> calls = [];
                        for (int i = lines.Length - 1; i >= 1; i--)
                        {
                            if (IsOwn(lines[i]))
                            {
                                calls.Add(MethodOf(lines[i]));
                            }
                        }

                        return string.Join(" -> ", calls);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.1.10.d1",
                Prompt = """
                    This crashes with:

                    ```text
                    NullReferenceException: Object reference not set to an instance of an object.
                    at Hero.Describe()
                    at Program.<Main>$(String[] args)
                    ```

                    Bram has no weapon, and the `!` in Describe silenced the warning that would have said so. Make Describe handle a hero with no weapon, so it prints:

                    ```text
                    Ayla wields a longbow.
                    Bram fights bare-handed.
                    ```
                    """,
                BrokenCode = """
                    Hero[] party = [new Hero("Ayla", new Weapon("longbow")), new Hero("Bram", null)];
                    foreach (Hero hero in party)
                    {
                        Console.WriteLine(hero.Describe());
                    }

                    record Weapon(string Name);

                    class Hero(string name, Weapon? weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon? Weapon { get; } = weapon;

                        public string Describe() => $"{Name} wields a {Weapon!.Name}.";
                    }
                    """,
                ExpectedOutput = "Ayla wields a longbow.\nBram fights bare-handed.",
                Hint = "The top line names Describe, and the only reference it follows is Weapon. Check it for null with the conditional operator, and take the ! away.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", new Weapon("longbow")), new Hero("Bram", null)];
                    foreach (Hero hero in party)
                    {
                        Console.WriteLine(hero.Describe());
                    }

                    record Weapon(string Name);

                    class Hero(string name, Weapon? weapon)
                    {
                        public string Name { get; } = name;
                        public Weapon? Weapon { get; } = weapon;

                        public string Describe() => Weapon is null ? $"{Name} fights bare-handed." : $"{Name} wields a {Weapon.Name}.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a stack trace?",
                null,
                ["The list of method calls that were running when an exception was thrown, newest first", "A list of every line the program has run", "The exception's message", "A list of the variables in each method"],
                0,
                "It's the call stack at the moment of the throw, written down: the method that threw at the top, then the one that called it, and so on back to the start."),
            new QuizQuestion(
                "Which at line shows where the exception was thrown?",
                null,
                ["The top one", "The bottom one", "The middle one", "The one starting with Program"],
                0,
                "Newest first: the top at line is the method that was running when the exception was thrown. The bottom line is where the program started."),
            new QuizQuestion(
                "What is Program.<Main>$ in a stack trace?",
                null,
                ["The method the compiler makes from your top-level statements", "A method inside .NET", "A sign that the trace is damaged", "The Run button"],
                0,
                "Your top-level statements become a method called <Main>$, in a class called Program (lesson 1.18.3). It's at the bottom of every crash's trace in a top-level program."),
            new QuizQuestion(
                "The top lines of a trace start with System. What do they mean?",
                null,
                ["They're .NET's own methods, reporting a problem with what your code gave them; your first line below them is where to look", ".NET has a bug, and there's nothing you can do", "The exception was thrown by the System class you wrote", "They can be ignored, along with everything below them"],
                0,
                "int.Parse and friends throw when handed something they can't use. Skip past their lines to the first line of your own code: that's the call that handed over the bad value."),
            new QuizQuestion(
                "TakeDamage throws because it was handed -4. The next line of the trace is Strike. Where does the fix most likely belong?",
                null,
                ["In Strike, which worked out the -4 and handed it over", "In TakeDamage, by taking its check away", "In the top-level statements", "Nowhere: the check should be turned into a catch block"],
                0,
                "TakeDamage was right to refuse nonsense. The trace shows who called it: the bad value came from Strike, so that's where to look first."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.10.c1", "What is a stack trace?", "The list of method calls that were running when an exception was thrown, newest first. On a PC each line usually has the line it had reached; Sharpen's name the methods only."),
            new RecapCard("4.1.10.c2", "How do you read a stack trace?", "First line: what went wrong. Top at line: where it was thrown. Each line below called the one above it, back to Program.<Main>$ at the bottom."),
            new RecapCard("4.1.10.c3", "What do you do with the System. lines at the top of a trace?", "Skip down past them to the first line of your own code: that's where your program handed .NET something it couldn't use."),
            new RecapCard("4.1.10.c4", "Is the bug always in the method at the top?", "No. That method may have rightly refused a bad value. Read down the trace to the caller that worked it out."),
        ],
    };

    private static LessonContent ProjectTheSturdyCommandReader() => new()
    {
        LessonId = "4.1.11",
        Concept = """
            **What you'll build:** the camp on the Ember Road again (lesson 2.17.9), this time with a command reader that nothing the player types can crash. The player looks around, buys from a pedlar, rests, and drinks potions. Every command takes a turn, and the campfire burns down a little each turn, whether the command worked or not. Anything wrong with what was typed is refused with a message that says what to try, and the game carries on.

            It puts the whole unit to work: a custom exception, CommandException, thrown for anything wrong with the typing; numbers read with int.Parse, whose two exceptions are caught by one filtered catch block and wrapped as the inner exception of a CommandException; a finally block that ends the turn however a command ends; and, around each command, catch blocks for what's expected and a catch-all at the edge for anything that isn't. Not having enough gold, or having no potions, is normal play, so those are ordinary messages, never exceptions.

            **The camp.** You start with 20 gold, 1 potion and 10 health out of 50, and the fire burns at 20. The pedlar sells potions at 8 gold, torches at 2 and rope at 3.

            **The commands:**

            - `look` shows your gold, potions and health, and the fire.
            - `buy ITEM COUNT` buys 1 to 99 of something the pedlar sells. Potions go in your pack.
            - `rest HOURS` rests 1 to 8 hours, healing 5 an hour, up to 50.
            - `drink` drinks a potion, healing 20, up to 50.
            - `quit` breaks camp, and says how many turns passed. Capitals don't matter in any command.

            **A sample run.** The program asks with `> `, written with Write, so the sample shows only what it prints. If the player types `look`, `buy rope 2`, `buy potion lots`, `buy potion 99999999999`, `buy potion 3`, `buy saddle 1`, `buy potion 1`, `rest`, `rest 12`, `rest 2`, `drink`, `drink`, `drink`, an empty line, `dance`, `look` and `quit`, it prints:

            ```text
            THE EMBER ROAD
            Type look, buy, rest, drink or quit.
            > Gold 20, potions 1, health 10/50. The fire burns at 20.
            > You buy rope x2 for 6 gold.
            > 'lots' isn't a number I can use.
            > '99999999999' isn't a number I can use. It's far too big.
            > potion x3 costs 24 gold. You have 14.
            > The pedlar doesn't sell saddle.
            > You buy potion x1 for 8 gold.
            > Rest how long? Type rest and a number of hours, such as rest 4.
            > You can rest 1 to 8 hours.
            > You rest 2 hours. Health 20/50.
            > You drink a potion. Health 40/50.
            > You drink a potion. Health 50/50.
            > You have no potions.
            > Type look, buy, rest, drink or quit.
            > I don't know how to 'dance'. Type look, buy, rest, drink or quit.
            > Gold 6, potions 0, health 50/50. The fire burns at 5.
            > You break camp after 16 turns, with 6 gold.
            ```

            **The pieces:**

            - Camp: the rules. It knows nothing about typing, and throws nothing.
            - CommandException: anything wrong with what the player typed.
            - Commands: a static class whose Run turns a line of typing into a call on the camp, or throws a CommandException saying what's wrong. ReadNumber reads a number, and wraps int.Parse's exceptions.
            - The loop: the edge of the program. It reads each line, runs it, and catches.

            **The plan:**

            1. The camp.
            2. The camp's rules.
            3. The reader and its exception.
            4. Reading numbers.
            5. Buying and resting.
            6. Every command takes a turn.
            7. The loop.
            8. Far too big.

            Steps 1 to 6 test the program with a few lines after the camp's two heading lines, which stay from step 1 on. Each step replaces the test lines before it. Steps 7 and 8 swap the test lines for the player. Each step starts from your code for the step before.

            **One detail to know first.** As in lesson 2.17.9, read each command with `Console.ReadLine() ?? "quit"`. When the checks run out of lines to type, ReadLine gives back null, and treating that as quit ends the loop.
            """,
        UnderTheHood = """
            **Decide what's exceptional first.** Before writing a line, sort the problems the camp can meet into three kinds. Not enough gold, or no potions left, happens all the time in play: those are plain messages from the camp. Typing the camp can't understand is refused by the reader, which throws a CommandException for the loop to catch. And a bug in your own code shouldn't be caught quietly by anything: the catch-all at the edge names it honestly, and the game carries on.

            **Layers, each catching only what it can deal with.** Camp knows the rules, Commands knows typing, and the loop is the edge. ReadNumber catches int.Parse's two exceptions, because it can add what it was doing: reading a number the player typed. Run catches nothing, but its finally block ends the turn on the way out, whatever happened. Only the loop catches everything, because only the loop can carry on with the next command.

            **Test the edges.** The sample run tries what should be refused, not only what should work: a word where a number goes, a number too big for an int, a missing number, an empty line, something the pedlar doesn't sell, too long a rest, and a drink with no potions left. Step 3's tests try capitals, and step 5's a count of 0. Bugs live at the edges.

            **A step at a time.** Run the program after every step. Each step's test lines call what that step added, so when something prints the wrong thing, it's in the code you just wrote.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller reader: the ferryman",
                """
                string[] typed = ["board", "pay 2", "pay lots", "pay 5", "board", "sing"];
                bool paid = false;

                foreach (string line in typed)
                {
                    Console.Write($"> {line}: ");
                    try
                    {
                        Console.WriteLine(Answer(line));
                    }
                    catch (FerryException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                string Answer(string line)
                {
                    string[] words = line.Split(' ');
                    return words switch
                    {
                        ["board"] when paid => "The ferry pushes off into the mist.",
                        ["board"] => "\"Fare first,\" says the ferryman.",
                        ["pay", var amount] => Pay(amount),
                        _ => throw new FerryException($"The ferryman doesn't understand '{line}'."),
                    };
                }

                string Pay(string amount)
                {
                    int coins;
                    try
                    {
                        coins = int.Parse(amount);
                    }
                    catch (FormatException ex)
                    {
                        throw new FerryException($"'{amount}' isn't a number of coins.", ex);
                    }

                    if (coins < 3)
                    {
                        return "\"Three silver, no less.\"";
                    }

                    paid = true;
                    return "He bites the coins and nods.";
                }

                class FerryException : Exception
                {
                    public FerryException(string message)
                        : base(message)
                    {
                    }

                    public FerryException(string message, Exception inner)
                        : base(message, inner)
                    {
                    }
                }
                """,
                """
                This prints:

                ```text
                > board: "Fare first," says the ferryman.
                > pay 2: "Three silver, no less."
                > pay lots: 'lots' isn't a number of coins.
                > pay 5: He bites the coins and nods.
                > board: The ferry pushes off into the mist.
                > sing: The ferryman doesn't understand 'sing'.
                ```

                The shape of steps 3 and 4, for a ferryman instead of a camp. Answer recognises a command by its words, as in unit 2.17, and its `_` arm throws a FerryException for anything else. Pay wraps int.Parse's FormatException in a FerryException, so the message says what was being read, and the cause rides along as its inner exception.

                Being short of silver isn't an exception: it's an answer, because it's part of crossing a river. Only words the ferryman can't understand at all are thrown.

                **Try this:** add `"pay 99999999999"` to the commands. It crashes with an OverflowException, which Pay doesn't catch. Lesson 4.1.8's filter would let Pay's catch block take both.
                """),
            new WorkedExample(
                "Every action burns oil",
                """
                int oil = 5;
                string[] actions = ["read", "search", "sleep"];

                foreach (string action in actions)
                {
                    try
                    {
                        Console.WriteLine(Act(action));
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                Console.WriteLine($"Oil left: {oil}");

                string Act(string action)
                {
                    try
                    {
                        return action switch
                        {
                            "read" => "You read the old map by lantern light.",
                            "search" => "You find a loose stone in the wall.",
                            _ => throw new ArgumentException($"You can't {action} by lantern light."),
                        };
                    }
                    finally
                    {
                        oil--;
                    }
                }
                """,
                """
                This prints:

                ```text
                You read the old map by lantern light.
                You find a loose stone in the wall.
                You can't sleep by lantern light.
                Oil left: 2
                ```

                The shape of step 6. Act has try and finally, but no catch: it can't do anything about an action it doesn't know, so it throws and leaves that to its caller. But its finally block burns a drop of oil on the way out, whether the action worked or was refused, so all three actions cost oil.

                **Try this:** move `oil--;` out of the finally block, to just before the try, and delete `finally` and its braces, keeping the try's return. It won't compile, because a try needs a catch or a finally. Put it back: the finally is what makes the cost certain.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] words = ["rest"];
                string answer = words switch
                {
                    ["rest", var hours] => $"Rest {hours}",
                    ["rest", ..] => "Rest how long?",
                    [] => "Type something.",
                    _ => "Unknown.",
                };
                Console.WriteLine(answer);
                """,
                "What does this print?",
                ["Rest how long?", "Rest ", "Type something.", "Unknown."],
                0,
                "[\"rest\", var hours] needs exactly two words, so it doesn't match a single word. The slice in [\"rest\", ..] matches any number of words after rest, even none, so that arm runs. That's how step 5 tells a missing number from a whole command."),
            new PredictQuestion(
                """
                int fire = 20;
                string[] lines = ["look", "dance"];

                foreach (string line in lines)
                {
                    try
                    {
                        Console.WriteLine(Run(line));
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                Console.WriteLine($"Fire: {fire}");

                string Run(string line)
                {
                    try
                    {
                        return line == "look" ? "The fire crackles." : throw new InvalidOperationException("Refused.");
                    }
                    finally
                    {
                        fire--;
                    }
                }
                """,
                "What does this print?",
                ["The fire crackles., Refused., then Fire: 18", "The fire crackles., Refused., then Fire: 19", "The fire crackles., then Fire: 19", "Refused., then Fire: 20"],
                0,
                "Run's finally block runs as Run is left, whether it returned or threw, so both commands burn the fire: 20 − 2 is 18. The refused command's exception is caught at the top, after the finally block has already run."),
            new PredictQuestion(
                """
                try
                {
                    try
                    {
                        Console.WriteLine(int.Parse("99999999999"));
                    }
                    catch (Exception ex) when (ex is FormatException or OverflowException)
                    {
                        throw new InvalidOperationException("Can't read that number.", ex);
                    }
                }
                catch (InvalidOperationException ex) when (ex.InnerException is OverflowException)
                {
                    Console.WriteLine("Far too big.");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                """,
                "What does this print?",
                ["Far too big.", "Can't read that number.", "Far too big., then Can't read that number.", "It crashes with an OverflowException"],
                0,
                "int.Parse throws an OverflowException, the inner filter is true, and it's wrapped in an InvalidOperationException. The outer filter looks inside: the inner exception is an OverflowException, so the first block catches it, and only that one runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "4.1.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the camp",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The sturdy command reader`, makes a Camp in `Camp camp = new Camp();`, and prints the two heading lines `THE EMBER ROAD` and `Type look, buy, rest, drink or quit.`. Those three things stay in every step from now on.

                    Write the class `Camp`, with:

                    - `private const int MaxHealth = 50;`
                    - `Gold`, `Potions`, `Health`, `Fire` and `Turns`, int properties that only the class can set, starting at 20, 1, 10, 20 and 0;
                    - `public string Look()`, which gives back a line such as `Gold 20, potions 1, health 10/50. The fire burns at 20.`;
                    - `public void EndTurn()`, which adds 1 to Turns, and takes 1 off the fire, never below 0.

                    After the heading lines, test it with these lines:

                    ```
                    Console.WriteLine(camp.Look());
                    camp.EndTurn();
                    camp.EndTurn();
                    Console.WriteLine($"After {camp.Turns} turns: {camp.Look()}");
                    ```

                    It should print:

                    ```text
                    THE EMBER ROAD
                    Type look, buy, rest, drink or quit.
                    Gold 20, potions 1, health 10/50. The fire burns at 20.
                    After 2 turns: Gold 20, potions 1, health 10/50. The fire burns at 18.
                    ```
                    """,
                ExpectedOutput = "THE EMBER ROAD\nType look, buy, rest, drink or quit.\nGold 20, potions 1, health 10/50. The fire burns at 20.\nAfter 2 turns: Gold 20, potions 1, health 10/50. The fire burns at 18.",
                MustContain = ["// The sturdy command reader", "class Camp", "private const int MaxHealth = 50;", "public string Look()", "public void EndTurn()"],
                MustNotContain = ["burns at 20.\"", "burns at 18"],
                Hint = "public int Fire { get; private set; } = 20; for each property. Look is one line with => and an interpolated string that uses MaxHealth. EndTurn uses Math.Max(0, Fire - 1).",
                Solution = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    Console.WriteLine(camp.Look());
                    camp.EndTurn();
                    camp.EndTurn();
                    Console.WriteLine($"After {camp.Turns} turns: {camp.Look()}");

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the camp's rules",
                Prompt = """
                    Now the camp's rules. Add the pedlar's prices to Camp, after MaxHealth, as `private readonly Dictionary<string, int> _prices` holding potion 8, torch 2 and rope 3. Then add, after Look:

                    - `public bool Sells(string item)`, true when the item has a price;
                    - `public string Buy(string item, int count)`, which works out the cost. When it's more than your gold, it gives back `ITEM xCOUNT costs C gold. You have G.` Otherwise it takes the gold, adds the count to Potions when the item is `potion`, and gives back `You buy ITEM xCOUNT for C gold.`;
                    - `public string Rest(int hours)`, which heals 5 an hour, up to MaxHealth, and gives back `You rest H hours. Health N/50.`;
                    - `public string Drink()`, which gives back `You have no potions.` when there are none, and otherwise uses one, heals 20, up to MaxHealth, and gives back `You drink a potion. Health N/50.`

                    None of these throws: each problem is part of normal play, so each is a message. Buy can assume the reader has checked the item and the count; step 5 makes sure of that. Replace the test lines with these:

                    ```
                    Console.WriteLine(camp.Buy("rope", 2));
                    Console.WriteLine(camp.Buy("potion", 3));
                    Console.WriteLine(camp.Rest(2));
                    Console.WriteLine(camp.Drink());
                    Console.WriteLine(camp.Drink());
                    Console.WriteLine($"Sells torches: {camp.Sells("torch")}, saddles: {camp.Sells("saddle")}");
                    Console.WriteLine(camp.Look());
                    ```

                    It should print:

                    ```text
                    THE EMBER ROAD
                    Type look, buy, rest, drink or quit.
                    You buy rope x2 for 6 gold.
                    potion x3 costs 24 gold. You have 14.
                    You rest 2 hours. Health 20/50.
                    You drink a potion. Health 40/50.
                    You have no potions.
                    Sells torches: True, saddles: False
                    Gold 14, potions 0, health 40/50. The fire burns at 20.
                    ```
                    """,
                StarterCode = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    Console.WriteLine(camp.Look());
                    camp.EndTurn();
                    camp.EndTurn();
                    Console.WriteLine($"After {camp.Turns} turns: {camp.Look()}");

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }
                    """,
                ExpectedOutput = "THE EMBER ROAD\nType look, buy, rest, drink or quit.\nYou buy rope x2 for 6 gold.\npotion x3 costs 24 gold. You have 14.\nYou rest 2 hours. Health 20/50.\nYou drink a potion. Health 40/50.\nYou have no potions.\nSells torches: True, saddles: False\nGold 14, potions 0, health 40/50. The fire burns at 20.",
                MustContain = ["private readonly Dictionary<string, int> _prices", "public bool Sells(string item)", "public string Buy(string item, int count)", "public string Rest(int hours)", "public string Drink()"],
                MustNotContain = ["You buy rope x2", "costs 24", "Health 40/50", "throw"],
                Hint = "Sells is one line: _prices.ContainsKey(item). Buy reads _prices[item] and checks the cost against Gold before spending. Math.Min(MaxHealth, ...) keeps health from going over 50.",
                Solution = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    Console.WriteLine(camp.Buy("rope", 2));
                    Console.WriteLine(camp.Buy("potion", 3));
                    Console.WriteLine(camp.Rest(2));
                    Console.WriteLine(camp.Drink());
                    Console.WriteLine(camp.Drink());
                    Console.WriteLine($"Sells torches: {camp.Sells("torch")}, saddles: {camp.Sells("saddle")}");
                    Console.WriteLine(camp.Look());

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the reader and its exception",
                Prompt = """
                    Now the reader. Write a custom exception `CommandException`, derived from Exception, with a constructor that takes a message and passes it on.

                    Then write `static class Commands`, with `private const string Help = "Type look, buy, rest, drink or quit.";` and a method `public static string Run(Camp camp, string line)`. Run trims the line, makes it lower case, and splits it into words with `StringSplitOptions.RemoveEmptyEntries`. Then a switch expression with list patterns gives back:

                    - `camp.Look()` for `look`, and `camp.Drink()` for `drink`;
                    - for no words at all, a throw of a CommandException with the Help text;
                    - for anything else, a throw of a CommandException saying `I don't know how to 'WORD'.`, a space, and the Help text.

                    Put Commands before Camp, and CommandException after it. Replace the test lines with these:

                    ```
                    string[] tests = ["look", "drink", "DRINK", "", "dance"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Commands.Run(camp, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }
                    ```

                    It should print:

                    ```text
                    THE EMBER ROAD
                    Type look, buy, rest, drink or quit.
                    Gold 20, potions 1, health 10/50. The fire burns at 20.
                    You drink a potion. Health 30/50.
                    You have no potions.
                    Refused: Type look, buy, rest, drink or quit.
                    Refused: I don't know how to 'dance'. Type look, buy, rest, drink or quit.
                    ```
                    """,
                StarterCode = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    Console.WriteLine(camp.Buy("rope", 2));
                    Console.WriteLine(camp.Buy("potion", 3));
                    Console.WriteLine(camp.Rest(2));
                    Console.WriteLine(camp.Drink());
                    Console.WriteLine(camp.Drink());
                    Console.WriteLine($"Sells torches: {camp.Sells("torch")}, saddles: {camp.Sells("saddle")}");
                    Console.WriteLine(camp.Look());

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }
                    """,
                ExpectedOutput = "THE EMBER ROAD\nType look, buy, rest, drink or quit.\nGold 20, potions 1, health 10/50. The fire burns at 20.\nYou drink a potion. Health 30/50.\nYou have no potions.\nRefused: Type look, buy, rest, drink or quit.\nRefused: I don't know how to 'dance'. Type look, buy, rest, drink or quit.",
                MustContain = ["class CommandException : Exception", "static class Commands", "public static string Run(Camp camp, string line)", "throw new CommandException(", "[] =>"],
                MustNotContain = ["Refused: I don't know", "how to 'dance'"],
                Hint = "The arms are [\"look\"] => camp.Look(), [\"drink\"] => camp.Drink(), [] => throw new CommandException(Help), and _ => throw ... with $\"I don't know how to '{words[0]}'. {Help}\". The empty arm must come before _.",
                Solution = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    string[] tests = ["look", "drink", "DRINK", "", "dance"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Commands.Run(camp, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => camp.Look(),
                                ["drink"] => camp.Drink(),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.11.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: reading numbers",
                Prompt = """
                    Buying and resting need numbers. Give CommandException a second constructor, taking `(string message, Exception inner)` and passing both on.

                    Then add `public static int ReadNumber(string text)` to Commands, after Run. It gives back `int.Parse(text)`. When int.Parse throws a FormatException or an OverflowException, one catch block with a filter catches either, and throws a CommandException with the message `'TEXT' isn't a number I can use.` and the caught exception inside it. Replace the test lines with these:

                    ```
                    string[] numbers = ["4", "four", "99999999999"];
                    foreach (string number in numbers)
                    {
                        try
                        {
                            Console.WriteLine($"Read {Commands.ReadNumber(number)}");
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"{ex.Message} (cause: {ex.InnerException?.GetType().Name})");
                        }
                    }
                    ```

                    It should print:

                    ```text
                    THE EMBER ROAD
                    Type look, buy, rest, drink or quit.
                    Read 4
                    'four' isn't a number I can use. (cause: FormatException)
                    '99999999999' isn't a number I can use. (cause: OverflowException)
                    ```
                    """,
                StarterCode = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    string[] tests = ["look", "drink", "DRINK", "", "dance"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Commands.Run(camp, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => camp.Look(),
                                ["drink"] => camp.Drink(),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "THE EMBER ROAD\nType look, buy, rest, drink or quit.\nRead 4\n'four' isn't a number I can use. (cause: FormatException)\n'99999999999' isn't a number I can use. (cause: OverflowException)",
                MustContain = ["public static int ReadNumber(string text)", "when (ex is FormatException or OverflowException)", ": base(message, inner)", "throw new CommandException($\"'{text}' isn't a number I can use.\", ex);"],
                MustNotContain = ["'four' isn't", "(cause: FormatException)"],
                Hint = "catch (Exception ex) when (ex is FormatException or OverflowException) catches exactly those two. Inside it, throw new CommandException(..., ex); keeps the cause as the inner exception.",
                Solution = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    string[] numbers = ["4", "four", "99999999999"];
                    foreach (string number in numbers)
                    {
                        try
                        {
                            Console.WriteLine($"Read {Commands.ReadNumber(number)}");
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"{ex.Message} (cause: {ex.InnerException?.GetType().Name})");
                        }
                    }

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => camp.Look(),
                                ["drink"] => camp.Drink(),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        public static int ReadNumber(string text)
                        {
                            try
                            {
                                return int.Parse(text);
                            }
                            catch (Exception ex) when (ex is FormatException or OverflowException)
                            {
                                throw new CommandException($"'{text}' isn't a number I can use.", ex);
                            }
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }

                        public CommandException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: buying and resting",
                Prompt = """
                    Now Run can buy and rest. Add these arms to its switch, after drink and before the empty arm:

                    - `["buy", var item, var count]` calls `Buy(camp, item, count)`;
                    - `["buy", ..]`, any other buy, throws a CommandException with `Buy what? Type buy, an item and a number, such as buy rope 2.`;
                    - `["rest", var hours]` calls `Rest(camp, hours)`;
                    - `["rest", ..]` throws a CommandException with `Rest how long? Type rest and a number of hours, such as rest 4.`

                    And add two private methods to Commands, after Run:

                    - `private static string Buy(Camp camp, string item, string countText)` throws a CommandException with `The pedlar doesn't sell ITEM.` when the camp doesn't sell it, reads the count with ReadNumber, throws `You can buy 1 to 99 at a time.` for a count outside that, and otherwise gives back `camp.Buy(item, count)`;
                    - `private static string Rest(Camp camp, string hoursText)` reads the hours with ReadNumber, throws `You can rest 1 to 8 hours.` for hours outside that, and otherwise gives back `camp.Rest(hours)`.

                    Replace the test lines with these:

                    ```
                    string[] tests = ["buy rope 2", "buy potion 3", "buy saddle 1", "buy potion 0", "buy rope", "rest 12", "rest 2", "rest"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Commands.Run(camp, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }
                    ```

                    It should print:

                    ```text
                    THE EMBER ROAD
                    Type look, buy, rest, drink or quit.
                    You buy rope x2 for 6 gold.
                    potion x3 costs 24 gold. You have 14.
                    Refused: The pedlar doesn't sell saddle.
                    Refused: You can buy 1 to 99 at a time.
                    Refused: Buy what? Type buy, an item and a number, such as buy rope 2.
                    Refused: You can rest 1 to 8 hours.
                    You rest 2 hours. Health 20/50.
                    Refused: Rest how long? Type rest and a number of hours, such as rest 4.
                    ```
                    """,
                StarterCode = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    string[] numbers = ["4", "four", "99999999999"];
                    foreach (string number in numbers)
                    {
                        try
                        {
                            Console.WriteLine($"Read {Commands.ReadNumber(number)}");
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"{ex.Message} (cause: {ex.InnerException?.GetType().Name})");
                        }
                    }

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => camp.Look(),
                                ["drink"] => camp.Drink(),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        public static int ReadNumber(string text)
                        {
                            try
                            {
                                return int.Parse(text);
                            }
                            catch (Exception ex) when (ex is FormatException or OverflowException)
                            {
                                throw new CommandException($"'{text}' isn't a number I can use.", ex);
                            }
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }

                        public CommandException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "THE EMBER ROAD\nType look, buy, rest, drink or quit.\nYou buy rope x2 for 6 gold.\npotion x3 costs 24 gold. You have 14.\nRefused: The pedlar doesn't sell saddle.\nRefused: You can buy 1 to 99 at a time.\nRefused: Buy what? Type buy, an item and a number, such as buy rope 2.\nRefused: You can rest 1 to 8 hours.\nYou rest 2 hours. Health 20/50.\nRefused: Rest how long? Type rest and a number of hours, such as rest 4.",
                MustContain = ["[\"buy\", var item, var count]", "[\"rest\", var hours]", "private static string Buy(Camp camp, string item, string countText)", "private static string Rest(Camp camp, string hoursText)"],
                MustNotContain = ["Refused: The pedlar", "Refused: You can"],
                Hint = "Each arm with a slice, [\"buy\", ..], comes after the exact one, [\"buy\", var item, var count], or the slice would catch them all. In Buy, check camp.Sells(item) before reading the number, so a bad item is reported first.",
                Solution = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    string[] tests = ["buy rope 2", "buy potion 3", "buy saddle 1", "buy potion 0", "buy rope", "rest 12", "rest 2", "rest"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Commands.Run(camp, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => camp.Look(),
                                ["drink"] => camp.Drink(),
                                ["buy", var item, var count] => Buy(camp, item, count),
                                ["buy", ..] => throw new CommandException("Buy what? Type buy, an item and a number, such as buy rope 2."),
                                ["rest", var hours] => Rest(camp, hours),
                                ["rest", ..] => throw new CommandException("Rest how long? Type rest and a number of hours, such as rest 4."),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        private static string Buy(Camp camp, string item, string countText)
                        {
                            if (!camp.Sells(item))
                            {
                                throw new CommandException($"The pedlar doesn't sell {item}.");
                            }

                            int count = ReadNumber(countText);
                            if (count < 1 || count > 99)
                            {
                                throw new CommandException("You can buy 1 to 99 at a time.");
                            }

                            return camp.Buy(item, count);
                        }

                        private static string Rest(Camp camp, string hoursText)
                        {
                            int hours = ReadNumber(hoursText);
                            if (hours < 1 || hours > 8)
                            {
                                throw new CommandException("You can rest 1 to 8 hours.");
                            }

                            return camp.Rest(hours);
                        }

                        public static int ReadNumber(string text)
                        {
                            try
                            {
                                return int.Parse(text);
                            }
                            catch (Exception ex) when (ex is FormatException or OverflowException)
                            {
                                throw new CommandException($"'{text}' isn't a number I can use.", ex);
                            }
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }

                        public CommandException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: every command takes a turn",
                Prompt = """
                    Every command, refused or not, should take a turn and burn the fire. Wrap everything inside Run in a try block, and add a finally block that calls `camp.EndTurn();`. Run needs no catch block: a CommandException still goes on to the caller, after the finally block has ended the turn. Replace the test lines with these:

                    ```
                    string[] tests = ["look", "dance", "rest 2", "rest x"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Commands.Run(camp, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    Console.WriteLine($"Turns: {camp.Turns}. {camp.Look()}");
                    ```

                    It should print:

                    ```text
                    THE EMBER ROAD
                    Type look, buy, rest, drink or quit.
                    Gold 20, potions 1, health 10/50. The fire burns at 20.
                    Refused: I don't know how to 'dance'. Type look, buy, rest, drink or quit.
                    You rest 2 hours. Health 20/50.
                    Refused: 'x' isn't a number I can use.
                    Turns: 4. Gold 20, potions 1, health 20/50. The fire burns at 16.
                    ```
                    """,
                StarterCode = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    string[] tests = ["buy rope 2", "buy potion 3", "buy saddle 1", "buy potion 0", "buy rope", "rest 12", "rest 2", "rest"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Commands.Run(camp, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                            return words switch
                            {
                                ["look"] => camp.Look(),
                                ["drink"] => camp.Drink(),
                                ["buy", var item, var count] => Buy(camp, item, count),
                                ["buy", ..] => throw new CommandException("Buy what? Type buy, an item and a number, such as buy rope 2."),
                                ["rest", var hours] => Rest(camp, hours),
                                ["rest", ..] => throw new CommandException("Rest how long? Type rest and a number of hours, such as rest 4."),
                                [] => throw new CommandException(Help),
                                _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                            };
                        }

                        private static string Buy(Camp camp, string item, string countText)
                        {
                            if (!camp.Sells(item))
                            {
                                throw new CommandException($"The pedlar doesn't sell {item}.");
                            }

                            int count = ReadNumber(countText);
                            if (count < 1 || count > 99)
                            {
                                throw new CommandException("You can buy 1 to 99 at a time.");
                            }

                            return camp.Buy(item, count);
                        }

                        private static string Rest(Camp camp, string hoursText)
                        {
                            int hours = ReadNumber(hoursText);
                            if (hours < 1 || hours > 8)
                            {
                                throw new CommandException("You can rest 1 to 8 hours.");
                            }

                            return camp.Rest(hours);
                        }

                        public static int ReadNumber(string text)
                        {
                            try
                            {
                                return int.Parse(text);
                            }
                            catch (Exception ex) when (ex is FormatException or OverflowException)
                            {
                                throw new CommandException($"'{text}' isn't a number I can use.", ex);
                            }
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }

                        public CommandException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "THE EMBER ROAD\nType look, buy, rest, drink or quit.\nGold 20, potions 1, health 10/50. The fire burns at 20.\nRefused: I don't know how to 'dance'. Type look, buy, rest, drink or quit.\nYou rest 2 hours. Health 20/50.\nRefused: 'x' isn't a number I can use.\nTurns: 4. Gold 20, potions 1, health 20/50. The fire burns at 16.",
                MustContain = ["finally", "camp.EndTurn();"],
                MustNotContain = ["Turns: 4."],
                Hint = "Run's whole body, the split and the return, goes inside try { }. Then finally { camp.EndTurn(); } straight after. A return inside try still runs the finally block before Run hands its answer back.",
                Solution = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    string[] tests = ["look", "dance", "rest 2", "rest x"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Commands.Run(camp, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    Console.WriteLine($"Turns: {camp.Turns}. {camp.Look()}");

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            try
                            {
                                string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                                return words switch
                                {
                                    ["look"] => camp.Look(),
                                    ["drink"] => camp.Drink(),
                                    ["buy", var item, var count] => Buy(camp, item, count),
                                    ["buy", ..] => throw new CommandException("Buy what? Type buy, an item and a number, such as buy rope 2."),
                                    ["rest", var hours] => Rest(camp, hours),
                                    ["rest", ..] => throw new CommandException("Rest how long? Type rest and a number of hours, such as rest 4."),
                                    [] => throw new CommandException(Help),
                                    _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                                };
                            }
                            finally
                            {
                                camp.EndTurn();
                            }
                        }

                        private static string Buy(Camp camp, string item, string countText)
                        {
                            if (!camp.Sells(item))
                            {
                                throw new CommandException($"The pedlar doesn't sell {item}.");
                            }

                            int count = ReadNumber(countText);
                            if (count < 1 || count > 99)
                            {
                                throw new CommandException("You can buy 1 to 99 at a time.");
                            }

                            return camp.Buy(item, count);
                        }

                        private static string Rest(Camp camp, string hoursText)
                        {
                            int hours = ReadNumber(hoursText);
                            if (hours < 1 || hours > 8)
                            {
                                throw new CommandException("You can rest 1 to 8 hours.");
                            }

                            return camp.Rest(hours);
                        }

                        public static int ReadNumber(string text)
                        {
                            try
                            {
                                return int.Parse(text);
                            }
                            catch (Exception ex) when (ex is FormatException or OverflowException)
                            {
                                throw new CommandException($"'{text}' isn't a number I can use.", ex);
                            }
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }

                        public CommandException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.11.e7",
                Tier = ExerciseTier.Challenge,
                Title = "Step 7: the loop",
                Prompt = """
                    Now the player. Replace the test lines with a loop that runs until the player quits:

                    1. Write `> ` with Console.Write, and read a line with `Console.ReadLine() ?? "quit"`.
                    2. If the line, trimmed and in lower case, is `quit`, leave the loop.
                    3. Otherwise, in a try block, print what `Commands.Run(camp, line)` gives back.
                    4. Catch a CommandException, printing its Message.
                    5. Last, at the edge, a catch-all prints `Something went wrong (CLASS). The camp carries on.`, with the exception's class name.

                    After the loop, print `You break camp after N turns, with G gold.` The check types `look`, `buy rope 2`, `buy potion lots`, `dance`, `look` and `quit`:

                    ```text
                    THE EMBER ROAD
                    Type look, buy, rest, drink or quit.
                    > Gold 20, potions 1, health 10/50. The fire burns at 20.
                    > You buy rope x2 for 6 gold.
                    > 'lots' isn't a number I can use.
                    > I don't know how to 'dance'. Type look, buy, rest, drink or quit.
                    > Gold 14, potions 1, health 10/50. The fire burns at 16.
                    > You break camp after 5 turns, with 14 gold.
                    ```
                    """,
                StarterCode = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    string[] tests = ["look", "dance", "rest 2", "rest x"];
                    foreach (string test in tests)
                    {
                        try
                        {
                            Console.WriteLine(Commands.Run(camp, test));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine($"Refused: {ex.Message}");
                        }
                    }

                    Console.WriteLine($"Turns: {camp.Turns}. {camp.Look()}");

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            try
                            {
                                string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                                return words switch
                                {
                                    ["look"] => camp.Look(),
                                    ["drink"] => camp.Drink(),
                                    ["buy", var item, var count] => Buy(camp, item, count),
                                    ["buy", ..] => throw new CommandException("Buy what? Type buy, an item and a number, such as buy rope 2."),
                                    ["rest", var hours] => Rest(camp, hours),
                                    ["rest", ..] => throw new CommandException("Rest how long? Type rest and a number of hours, such as rest 4."),
                                    [] => throw new CommandException(Help),
                                    _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                                };
                            }
                            finally
                            {
                                camp.EndTurn();
                            }
                        }

                        private static string Buy(Camp camp, string item, string countText)
                        {
                            if (!camp.Sells(item))
                            {
                                throw new CommandException($"The pedlar doesn't sell {item}.");
                            }

                            int count = ReadNumber(countText);
                            if (count < 1 || count > 99)
                            {
                                throw new CommandException("You can buy 1 to 99 at a time.");
                            }

                            return camp.Buy(item, count);
                        }

                        private static string Rest(Camp camp, string hoursText)
                        {
                            int hours = ReadNumber(hoursText);
                            if (hours < 1 || hours > 8)
                            {
                                throw new CommandException("You can rest 1 to 8 hours.");
                            }

                            return camp.Rest(hours);
                        }

                        public static int ReadNumber(string text)
                        {
                            try
                            {
                                return int.Parse(text);
                            }
                            catch (Exception ex) when (ex is FormatException or OverflowException)
                            {
                                throw new CommandException($"'{text}' isn't a number I can use.", ex);
                            }
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }

                        public CommandException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "THE EMBER ROAD\nType look, buy, rest, drink or quit.\n> Gold 20, potions 1, health 10/50. The fire burns at 20.\n> You buy rope x2 for 6 gold.\n> 'lots' isn't a number I can use.\n> I don't know how to 'dance'. Type look, buy, rest, drink or quit.\n> Gold 14, potions 1, health 10/50. The fire burns at 16.\n> You break camp after 5 turns, with 14 gold.",
                Input = ["look", "buy rope 2", "buy potion lots", "dance", "look", "quit"],
                MustContain = ["Console.ReadLine() ?? \"quit\"", "catch (CommandException ex)", "catch (Exception ex)", "camp.Turns"],
                MustNotContain = ["string[] tests", "after 5 turns"],
                Hint = "A while (true) loop with break for quit, like lesson 2.17.9's. The catch-all must come after the CommandException block, or the code doesn't compile. Nothing in the sample reaches the catch-all: it's there for bugs.",
                Solution = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    while (true)
                    {
                        Console.Write("> ");
                        string line = Console.ReadLine() ?? "quit";
                        if (line.Trim().ToLower() == "quit")
                        {
                            break;
                        }

                        try
                        {
                            Console.WriteLine(Commands.Run(camp, line));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Something went wrong ({ex.GetType().Name}). The camp carries on.");
                        }
                    }

                    Console.WriteLine($"You break camp after {camp.Turns} turns, with {camp.Gold} gold.");

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            try
                            {
                                string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                                return words switch
                                {
                                    ["look"] => camp.Look(),
                                    ["drink"] => camp.Drink(),
                                    ["buy", var item, var count] => Buy(camp, item, count),
                                    ["buy", ..] => throw new CommandException("Buy what? Type buy, an item and a number, such as buy rope 2."),
                                    ["rest", var hours] => Rest(camp, hours),
                                    ["rest", ..] => throw new CommandException("Rest how long? Type rest and a number of hours, such as rest 4."),
                                    [] => throw new CommandException(Help),
                                    _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                                };
                            }
                            finally
                            {
                                camp.EndTurn();
                            }
                        }

                        private static string Buy(Camp camp, string item, string countText)
                        {
                            if (!camp.Sells(item))
                            {
                                throw new CommandException($"The pedlar doesn't sell {item}.");
                            }

                            int count = ReadNumber(countText);
                            if (count < 1 || count > 99)
                            {
                                throw new CommandException("You can buy 1 to 99 at a time.");
                            }

                            return camp.Buy(item, count);
                        }

                        private static string Rest(Camp camp, string hoursText)
                        {
                            int hours = ReadNumber(hoursText);
                            if (hours < 1 || hours > 8)
                            {
                                throw new CommandException("You can rest 1 to 8 hours.");
                            }

                            return camp.Rest(hours);
                        }

                        public static int ReadNumber(string text)
                        {
                            try
                            {
                                return int.Parse(text);
                            }
                            catch (Exception ex) when (ex is FormatException or OverflowException)
                            {
                                throw new CommandException($"'{text}' isn't a number I can use.", ex);
                            }
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }

                        public CommandException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "4.1.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: far too big",
                Prompt = """
                    The last touch. A number too big for an int gets the same message as a word, which doesn't help the player much. Add a catch block above the plain CommandException one, filtered to a CommandException whose inner exception is an OverflowException, which prints the Message, a space and `It's far too big.`

                    That's the finished project. The check types the whole sample run: `look`, `buy rope 2`, `buy potion lots`, `buy potion 99999999999`, `buy potion 3`, `buy saddle 1`, `buy potion 1`, `rest`, `rest 12`, `rest 2`, `drink`, `drink`, `drink`, an empty line, `dance`, `look` and `quit`:

                    ```text
                    THE EMBER ROAD
                    Type look, buy, rest, drink or quit.
                    > Gold 20, potions 1, health 10/50. The fire burns at 20.
                    > You buy rope x2 for 6 gold.
                    > 'lots' isn't a number I can use.
                    > '99999999999' isn't a number I can use. It's far too big.
                    > potion x3 costs 24 gold. You have 14.
                    > The pedlar doesn't sell saddle.
                    > You buy potion x1 for 8 gold.
                    > Rest how long? Type rest and a number of hours, such as rest 4.
                    > You can rest 1 to 8 hours.
                    > You rest 2 hours. Health 20/50.
                    > You drink a potion. Health 40/50.
                    > You drink a potion. Health 50/50.
                    > You have no potions.
                    > Type look, buy, rest, drink or quit.
                    > I don't know how to 'dance'. Type look, buy, rest, drink or quit.
                    > Gold 6, potions 0, health 50/50. The fire burns at 5.
                    > You break camp after 16 turns, with 6 gold.
                    ```
                    """,
                StarterCode = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    while (true)
                    {
                        Console.Write("> ");
                        string line = Console.ReadLine() ?? "quit";
                        if (line.Trim().ToLower() == "quit")
                        {
                            break;
                        }

                        try
                        {
                            Console.WriteLine(Commands.Run(camp, line));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Something went wrong ({ex.GetType().Name}). The camp carries on.");
                        }
                    }

                    Console.WriteLine($"You break camp after {camp.Turns} turns, with {camp.Gold} gold.");

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            try
                            {
                                string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                                return words switch
                                {
                                    ["look"] => camp.Look(),
                                    ["drink"] => camp.Drink(),
                                    ["buy", var item, var count] => Buy(camp, item, count),
                                    ["buy", ..] => throw new CommandException("Buy what? Type buy, an item and a number, such as buy rope 2."),
                                    ["rest", var hours] => Rest(camp, hours),
                                    ["rest", ..] => throw new CommandException("Rest how long? Type rest and a number of hours, such as rest 4."),
                                    [] => throw new CommandException(Help),
                                    _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                                };
                            }
                            finally
                            {
                                camp.EndTurn();
                            }
                        }

                        private static string Buy(Camp camp, string item, string countText)
                        {
                            if (!camp.Sells(item))
                            {
                                throw new CommandException($"The pedlar doesn't sell {item}.");
                            }

                            int count = ReadNumber(countText);
                            if (count < 1 || count > 99)
                            {
                                throw new CommandException("You can buy 1 to 99 at a time.");
                            }

                            return camp.Buy(item, count);
                        }

                        private static string Rest(Camp camp, string hoursText)
                        {
                            int hours = ReadNumber(hoursText);
                            if (hours < 1 || hours > 8)
                            {
                                throw new CommandException("You can rest 1 to 8 hours.");
                            }

                            return camp.Rest(hours);
                        }

                        public static int ReadNumber(string text)
                        {
                            try
                            {
                                return int.Parse(text);
                            }
                            catch (Exception ex) when (ex is FormatException or OverflowException)
                            {
                                throw new CommandException($"'{text}' isn't a number I can use.", ex);
                            }
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }

                        public CommandException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
                ExpectedOutput = "THE EMBER ROAD\nType look, buy, rest, drink or quit.\n> Gold 20, potions 1, health 10/50. The fire burns at 20.\n> You buy rope x2 for 6 gold.\n> 'lots' isn't a number I can use.\n> '99999999999' isn't a number I can use. It's far too big.\n> potion x3 costs 24 gold. You have 14.\n> The pedlar doesn't sell saddle.\n> You buy potion x1 for 8 gold.\n> Rest how long? Type rest and a number of hours, such as rest 4.\n> You can rest 1 to 8 hours.\n> You rest 2 hours. Health 20/50.\n> You drink a potion. Health 40/50.\n> You drink a potion. Health 50/50.\n> You have no potions.\n> Type look, buy, rest, drink or quit.\n> I don't know how to 'dance'. Type look, buy, rest, drink or quit.\n> Gold 6, potions 0, health 50/50. The fire burns at 5.\n> You break camp after 16 turns, with 6 gold.",
                Input = ["look", "buy rope 2", "buy potion lots", "buy potion 99999999999", "buy potion 3", "buy saddle 1", "buy potion 1", "rest", "rest 12", "rest 2", "drink", "drink", "drink", "", "dance", "look", "quit"],
                MustContain = ["catch (CommandException ex) when (ex.InnerException is OverflowException)"],
                MustNotContain = ["string[] tests", "after 16 turns"],
                Hint = "when (ex.InnerException is OverflowException) looks inside the CommandException at its cause. The filtered block must come first: below the plain CommandException block, it could never run.",
                Solution = """
                    // The sturdy command reader

                    Camp camp = new Camp();

                    Console.WriteLine("THE EMBER ROAD");
                    Console.WriteLine("Type look, buy, rest, drink or quit.");

                    while (true)
                    {
                        Console.Write("> ");
                        string line = Console.ReadLine() ?? "quit";
                        if (line.Trim().ToLower() == "quit")
                        {
                            break;
                        }

                        try
                        {
                            Console.WriteLine(Commands.Run(camp, line));
                        }
                        catch (CommandException ex) when (ex.InnerException is OverflowException)
                        {
                            Console.WriteLine($"{ex.Message} It's far too big.");
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Something went wrong ({ex.GetType().Name}). The camp carries on.");
                        }
                    }

                    Console.WriteLine($"You break camp after {camp.Turns} turns, with {camp.Gold} gold.");

                    static class Commands
                    {
                        private const string Help = "Type look, buy, rest, drink or quit.";

                        public static string Run(Camp camp, string line)
                        {
                            try
                            {
                                string[] words = line.Trim().ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                                return words switch
                                {
                                    ["look"] => camp.Look(),
                                    ["drink"] => camp.Drink(),
                                    ["buy", var item, var count] => Buy(camp, item, count),
                                    ["buy", ..] => throw new CommandException("Buy what? Type buy, an item and a number, such as buy rope 2."),
                                    ["rest", var hours] => Rest(camp, hours),
                                    ["rest", ..] => throw new CommandException("Rest how long? Type rest and a number of hours, such as rest 4."),
                                    [] => throw new CommandException(Help),
                                    _ => throw new CommandException($"I don't know how to '{words[0]}'. {Help}"),
                                };
                            }
                            finally
                            {
                                camp.EndTurn();
                            }
                        }

                        private static string Buy(Camp camp, string item, string countText)
                        {
                            if (!camp.Sells(item))
                            {
                                throw new CommandException($"The pedlar doesn't sell {item}.");
                            }

                            int count = ReadNumber(countText);
                            if (count < 1 || count > 99)
                            {
                                throw new CommandException("You can buy 1 to 99 at a time.");
                            }

                            return camp.Buy(item, count);
                        }

                        private static string Rest(Camp camp, string hoursText)
                        {
                            int hours = ReadNumber(hoursText);
                            if (hours < 1 || hours > 8)
                            {
                                throw new CommandException("You can rest 1 to 8 hours.");
                            }

                            return camp.Rest(hours);
                        }

                        public static int ReadNumber(string text)
                        {
                            try
                            {
                                return int.Parse(text);
                            }
                            catch (Exception ex) when (ex is FormatException or OverflowException)
                            {
                                throw new CommandException($"'{text}' isn't a number I can use.", ex);
                            }
                        }
                    }

                    class Camp
                    {
                        private const int MaxHealth = 50;

                        private readonly Dictionary<string, int> _prices = new()
                        {
                            ["potion"] = 8,
                            ["torch"] = 2,
                            ["rope"] = 3,
                        };

                        public int Gold { get; private set; } = 20;
                        public int Potions { get; private set; } = 1;
                        public int Health { get; private set; } = 10;
                        public int Fire { get; private set; } = 20;
                        public int Turns { get; private set; }

                        public string Look() => $"Gold {Gold}, potions {Potions}, health {Health}/{MaxHealth}. The fire burns at {Fire}.";

                        public bool Sells(string item) => _prices.ContainsKey(item);

                        public string Buy(string item, int count)
                        {
                            int cost = _prices[item] * count;
                            if (cost > Gold)
                            {
                                return $"{item} x{count} costs {cost} gold. You have {Gold}.";
                            }

                            Gold -= cost;
                            if (item == "potion")
                            {
                                Potions += count;
                            }

                            return $"You buy {item} x{count} for {cost} gold.";
                        }

                        public string Rest(int hours)
                        {
                            Health = Math.Min(MaxHealth, Health + hours * 5);
                            return $"You rest {hours} hours. Health {Health}/{MaxHealth}.";
                        }

                        public string Drink()
                        {
                            if (Potions == 0)
                            {
                                return "You have no potions.";
                            }

                            Potions--;
                            Health = Math.Min(MaxHealth, Health + 20);
                            return $"You drink a potion. Health {Health}/{MaxHealth}.";
                        }

                        public void EndTurn()
                        {
                            Turns++;
                            Fire = Math.Max(0, Fire - 1);
                        }
                    }

                    class CommandException : Exception
                    {
                        public CommandException(string message)
                            : base(message)
                        {
                        }

                        public CommandException(string message, Exception inner)
                            : base(message, inner)
                        {
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "4.1.11.d1",
                Prompt = """
                    This doesn't compile: **CS0160**, A previous catch clause already catches all exceptions of this or of a super type. The catch-all at the edge is in the wrong place. Fix the order, so it prints:

                    ```text
                    The fire crackles.
                    I don't know how to 'dance'.
                    ```
                    """,
                BrokenCode = """
                    string[] lines = ["look", "dance"];
                    foreach (string line in lines)
                    {
                        try
                        {
                            Console.WriteLine(Run(line));
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Something went wrong ({ex.GetType().Name}).");
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }

                    string Run(string line) => line == "look" ? "The fire crackles." : throw new CommandException($"I don't know how to '{line}'.");

                    class CommandException(string message) : Exception(message)
                    {
                    }
                    """,
                ExpectedOutput = "The fire crackles.\nI don't know how to 'dance'.",
                Hint = "The catch-all catches everything, so it must come last. The CommandException block goes above it.",
                Solution = """
                    string[] lines = ["look", "dance"];
                    foreach (string line in lines)
                    {
                        try
                        {
                            Console.WriteLine(Run(line));
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Something went wrong ({ex.GetType().Name}).");
                        }
                    }

                    string Run(string line) => line == "look" ? "The fire crackles." : throw new CommandException($"I don't know how to '{line}'.");

                    class CommandException(string message) : Exception(message)
                    {
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "4.1.11.d2",
                Prompt = """
                    A number too big for an int should be refused like any other bad number, but this prints `Something went wrong (OverflowException).`: ReadNumber only catches the FormatException, so the OverflowException gets past it to the catch-all. Catch both in ReadNumber with one filtered catch block, so it prints:

                    ```text
                    Read 4
                    '99999999999' isn't a number I can use.
                    ```
                    """,
                BrokenCode = """
                    string[] amounts = ["4", "99999999999"];
                    foreach (string amount in amounts)
                    {
                        try
                        {
                            Console.WriteLine($"Read {ReadNumber(amount)}");
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Something went wrong ({ex.GetType().Name}).");
                        }
                    }

                    int ReadNumber(string text)
                    {
                        try
                        {
                            return int.Parse(text);
                        }
                        catch (FormatException ex)
                        {
                            throw new CommandException($"'{text}' isn't a number I can use.", ex);
                        }
                    }

                    class CommandException(string message, Exception inner) : Exception(message, inner)
                    {
                    }
                    """,
                ExpectedOutput = "Read 4\n'99999999999' isn't a number I can use.",
                Hint = "catch (Exception ex) when (ex is FormatException or OverflowException) catches exactly int.Parse's two exceptions, and nothing else.",
                Solution = """
                    string[] amounts = ["4", "99999999999"];
                    foreach (string amount in amounts)
                    {
                        try
                        {
                            Console.WriteLine($"Read {ReadNumber(amount)}");
                        }
                        catch (CommandException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Something went wrong ({ex.GetType().Name}).");
                        }
                    }

                    int ReadNumber(string text)
                    {
                        try
                        {
                            return int.Parse(text);
                        }
                        catch (Exception ex) when (ex is FormatException or OverflowException)
                        {
                            throw new CommandException($"'{text}' isn't a number I can use.", ex);
                        }
                    }

                    class CommandException(string message, Exception inner) : Exception(message, inner)
                    {
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is not having enough gold a message from the camp, and not an exception?",
                null,
                ["It's a normal part of play, so the game just answers and carries on", "Because exceptions can't hold numbers", "Because Camp isn't allowed to throw", "Because the loop has no catch block for it"],
                0,
                "Throw for what can't be dealt with where it happens, or what can only be a bug. A player short of gold is ordinary play, so Buy answers with a line, like any other."),
            new QuizQuestion(
                "Run has try and finally, but no catch. Why?",
                null,
                ["Run can't do anything about bad typing, so the CommandException goes on to the loop, but the finally block still ends the turn on the way out", "Because a catch block would stop the turn ending", "Because CommandException can't be caught inside Commands", "It's a mistake: every try needs a catch"],
                0,
                "Each layer catches only what it can deal with. Run's job is to run a command and end the turn; dealing with the refusal, by printing it and carrying on, is the loop's."),
            new QuizQuestion(
                "Where does the catch-all belong in this program, and why?",
                null,
                ["In the loop, last, so a bug in one command is named and the camp carries on with the next", "In ReadNumber, so no exception ever leaves it", "In Camp, around every rule", "First in the loop, so it catches everything before the others"],
                0,
                "The loop is the edge of the program. A catch-all there can honestly say something unexpected happened, and carry on. Anywhere deeper, it would hide bugs; first in the list, the blocks below it would never run."),
            new QuizQuestion(
                "What does ReadNumber's catch block do with the FormatException it catches?",
                null,
                ["Throws a CommandException that says what was being read, with the FormatException inside it as the inner exception", "Prints the message and gives back 0", "Rethrows it unchanged with throw;", "Swallows it, so the turn carries on"],
                0,
                "Wrapping adds what ReadNumber knows: it was reading a number the player typed. The loop catches CommandException, and can still look inside at the cause."),
            new QuizQuestion(
                "Why must the filtered CommandException block come before the plain one?",
                null,
                ["The plain block catches every CommandException, so a filtered one below it could never run: CS0160", "Filters only work on the first catch block", "The plain block would catch OverflowException directly", "It doesn't matter: either order works"],
                0,
                "C# checks catch blocks from the top. A plain block for a class leaves nothing of that class for a block below it, so the more particular one goes first."),
        ],
        RecapCards =
        [
            new RecapCard("4.1.11.c1", "How was the sturdy command reader split into layers?", "Camp held the rules and threw nothing; Commands turned typing into calls and threw CommandException; the loop, at the edge, caught everything and carried on."),
            new RecapCard("4.1.11.c2", "How did ReadNumber deal with int.Parse's exceptions?", "One catch block filtered to FormatException or OverflowException threw a CommandException with the caught exception as its inner exception."),
            new RecapCard("4.1.11.c3", "Why did every command burn the fire, even refused ones?", "Run called camp.EndTurn() in a finally block, which runs whether Run returns or throws."),
            new RecapCard("4.1.11.c4", "What did the loop's catch-all do?", "Caught anything unexpected, last, at the edge, and named its class, so a bug in one command couldn't end the game or hide."),
        ],
    };
}
